using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Anim
{
    // The ANIM-1 scene glue: puts the reference body on the valley's Walker (in place of the grey capsule), keeps it fed with
    // the ground, switches the layers (F1 stride, F2 feet, F3 snow, F4 lean, F5 stride length vs cadence only, F6 foot locking), cycles the test bodies (F7) and measures foot slide while you walk.
    [DefaultExecutionOrder(100)]
    public sealed class AnimRig : MonoBehaviour
    {
        [SerializeField] AnimSettings settings;
        [SerializeField] SurvivalValley valley;
        public void EditorSet(AnimSettings s, SurvivalValley v) { settings = s; valley = v; }

        public AnimSettings Settings => settings;
        public SurvivalValley Valley => valley;
        public BodyRig Body { get; private set; }
        public FootSlideMeter Meter { get; private set; }
        public bool ShowHud = true;

        // the bodies F7 cycles through: the reference body first, then the settings' test bodies (same controller, same code)
        public int BodyCount => 1 + (settings && settings.bodies != null ? settings.bodies.Length : 0);
        public int BodyIndex { get; private set; }
        public string BodyName => BodyIndex == 0 ? "reference (UAL1 mannequin)" : settings.bodies[BodyIndex - 1].name;
        GameObject BodyPrefab(int i) => i == 0 ? settings.bodyPrefab : settings.bodies[i - 1].prefab;

        void Start()
        {
            if (!settings || !valley || !settings.bodyPrefab) { Debug.LogError("AnimRig: settings, valley or body prefab missing"); enabled = false; return; }
            settings = Instantiate(settings); // a Play copy: the F-key switches never write into the asset (Play twice = same)
            var capsule = valley.Player.transform.Find("Body"); if (capsule) capsule.gameObject.SetActive(false);
            SetBody(0);
        }

        // puts body i on the Walker in place of the one there (the mover is not touched)
        public void SetBody(int i)
        {
            if (i < 0 || i >= BodyCount || !BodyPrefab(i)) { Debug.LogError($"AnimRig: no body {i}"); return; }
            if (Body) { Body.gameObject.SetActive(false); Destroy(Body.gameObject); }
            BodyIndex = i;
            var player = valley.Player;
            var body = Instantiate(BodyPrefab(i), player.transform, false); body.name = "Body: " + BodyName;
            body.transform.localPosition = Vector3.zero; body.transform.localRotation = Quaternion.identity;
            var a = body.GetComponent<Animator>(); if (!a) a = body.AddComponent<Animator>();
            a.runtimeAnimatorController = settings.controller; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            Body = body.AddComponent<BodyRig>(); Body.Settings = settings; Body.Walker = player; Body.Ground = valley.Ground;
            Body.Pressed = Pressed; Body.Press = Press;
            float toeBase = Meter != null ? Meter.ToeBase : 0.03f;
            Meter = new FootSlideMeter(a) { ToeBase = toeBase };
        }

        // foot prints: the grid vertex nearest a planted foot is pressed down once (Core GroundData.ChangeSnow); a pressed
        // vertex is packed snow, the foot no longer sinks there. The grid is 0.5 m, so a print is a 1 m wide dip around the leg.
        readonly System.Collections.Generic.HashSet<long> pressed = new System.Collections.Generic.HashSet<long>();
        public int Prints => pressed.Count;
        long Key(float x, float z) { valley.Ground.Nearest(x, z, out int i, out int j); return ((long)i << 32) | (uint)j; }
        public bool Pressed(float x, float z) => pressed.Contains(Key(x, z));
        public void Press(Vector3 p, float depth)
        {
            var g = valley.Ground; g.Nearest(p.x, p.z, out int i, out int j); long k = ((long)i << 32) | (uint)j;
            if (!pressed.Add(k)) return;
            float take = Mathf.Min(depth, g.SnowAt(i, j)); if (take > 0.005f) g.ChangeSnow(i, j, -take);
        }
        public void ClearPrints() => pressed.Clear();

        // the height a sole should be at here: the surface, minus the snow a foot sinks into (when the snow layer is on)
        public float SoleGround(float x, float z)
        {
            var g = valley.Ground; float y = g.SurfaceHeight(x, z);
            if (settings.layers.snow && !Pressed(x, z)) y -= LocoMath.Sink(g.SnowDepth(x, z), settings.snow);
            return y;
        }

        void Update()
        {
            if (!Body) return;
            Body.Ground = valley.Ground; // a rebuilt valley is a new ground
            var k = Keyboard.current; if (k == null) return;
            var L = settings.layers;
            if (k.f1Key.wasPressedThisFrame) L.stride = !L.stride;
            if (k.f2Key.wasPressedThisFrame) L.feet = !L.feet;
            if (k.f3Key.wasPressedThisFrame) L.snow = !L.snow;
            if (k.f4Key.wasPressedThisFrame) L.lean = !L.lean;
            if (k.f5Key.wasPressedThisFrame) settings.stride.strideLength = !settings.stride.strideLength;
            if (k.f6Key.wasPressedThisFrame) L.lockFeet = !L.lockFeet;
            if (k.f7Key.wasPressedThisFrame) SetBody((BodyIndex + 1) % BodyCount);
            if (k.hKey.wasPressedThisFrame) ShowHud = !ShowHud;
        }

        void LateUpdate()
        {
            if (Body && valley.Ready && valley.Player.Speed > 0.3f) { Meter.Forward = valley.Player.transform.forward; Meter.Sample(SoleGround, Time.deltaTime); }
        }

        void OnGUI()
        {
            if (!ShowHud || !Body) return;
            var L = settings.layers;
            string On(bool b) => b ? "on" : "off";
            GUI.Label(new Rect(12, 10, 1300, 22), $"F1 stride {On(L.stride)}   F2 feet {On(L.feet)}   F3 snow {On(L.snow)}   F4 lean {On(L.lean)}   F5 stride length {On(settings.stride.strideLength)} (off = cadence only)   F6 foot lock {On(L.lockFeet)}   F7 body: {BodyName}   H hides this");
            GUI.Label(new Rect(12, 30, 900, 22), $"speed {valley.Player.Speed:0.0} m/s   gait {Body.GaitParam:0.00}   cadence x{Body.Rate:0.00}   stride x{Body.Warp:0.00}   hips -{Body.HipDrop:0.00} m   sink {Body.SinkHere:0.00} m   lean {Body.LeanDeg:0}°   foot slide {Meter.MeanSlide:0.00} m/s");
        }
    }
}
