using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene
{
    // HEADLAMP (Lead 12-13): a lamp on the head, V on / off. It shines where the head looks: at what the crosshair is on (looking
    // level or up, a pool flashFarM out along the heading), from the forehead, so the hands stay free for the tool bar. The light is
    // the look test's hand torch (J) in a different place: with a LookTest in the scene it takes the torch's numbers, so the two
    // compare as like for like. The pool's brightness is capped as the torch's is (looking down at the feet must not burn the
    // snow white). It adds itself to any scene with a OneRig; the light is made the first time it is switched on.
    public sealed class HeadLamp : MonoBehaviour
    {
        [System.Serializable]
        public sealed class HeadLampSettings
        {
            [Tooltip("Brightness (the look test's torch: 2000)")] public float intensity = 2000f;
            [Tooltip("Reach, m")] public float range = 42f;
            [Tooltip("Cone, deg")] public float angle = 24f;
            [Tooltip("Inner cone as a share of the cone (a soft edge)")] [Range(0f, 1f)] public float inner = 0.12f;
            [Tooltip("The most light any surface gets (intensity x cos / distance^2): the torch's 1.2 is bright snow, not white")] public float capE = 1.2f;
            [Tooltip("Never dimmer than this share by the near cap")] [Range(0f, 1f)] public float nearMin = 0.02f;
            [Tooltip("Looking level or up, the pool lands at most this far out, m")] public float farM = 30f;
            [Tooltip("The lamp tipped down from the aim line, deg (a head lamp sits on the brow, its hot centre a little low)")] public float down = 2f;
            [Tooltip("The wide faint spill round the feet, its brightest spot as a share")] [Range(0f, 0.5f)] public float spill = 0.07f;
            public float spillAngle = 90f, spillRange = 24f;
            [Tooltip("From the head bone: up, forward, m (on the brow)")] public Vector2 brow = new Vector2(0.09f, 0.11f);
            [Tooltip("No head bone (a body without a humanoid rig): this high over the feet, m")] public float headY = 1.68f;
        }

        public HeadLampSettings settings = new HeadLampSettings();
        public bool On { get; private set; }
        public bool InputOn = true;
        public float CapNow { get; private set; } = 1f;
        public Light Lamp => lamp;
        public bool HeadBone => head;
        public static HeadLamp I { get; private set; }

        OneRig one; Light lamp, spillL; Transform head; bool tookLook;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; AddIfOne(); }
        static void Loaded(Scene s, LoadSceneMode m) => AddIfOne();
        static void AddIfOne()
        {
            var o = FindAnyObjectByType<OneRig>(); if (!o || o.GetComponent<HeadLamp>()) return;
            o.gameObject.AddComponent<HeadLamp>();
        }

        void OnEnable() { I = this; }
        void OnDisable() { if (lamp) lamp.enabled = false; if (spillL) spillL.enabled = false; if (I == this) I = null; }

        public void Set(bool on)
        {
            On = on;
            if (on && !lamp) { lamp = Spot("Head lamp"); spillL = Spot("Head lamp spill"); }
            if (lamp) lamp.enabled = on; if (spillL) spillL.enabled = on;
        }

        Light Spot(string name)
        {
            var l = new GameObject(name).AddComponent<Light>(); l.transform.SetParent(transform, false);
            l.type = LightType.Spot; l.shadows = LightShadows.None; l.color = new Color(1f, 0.985f, 0.95f); l.enabled = false; return l;
        }

        // the look test's torch numbers, once (like for like with the hand torch)
        void TakeLook()
        {
            if (tookLook || !LookTest.I) return; tookLook = true;
            var t = LookTest.I.settings; var s = settings;
            s.intensity = t.flashIntensity; s.range = t.flashRange; s.angle = t.flashAngle; s.inner = t.flashInner; s.capE = t.flashCapE;
            s.nearMin = t.flashNearMin; s.farM = t.flashFarM; s.spill = t.flashSpill; s.spillAngle = t.flashSpillAngle; s.spillRange = t.flashSpillRange;
        }

        void Update()
        {
            if (!InputOn) return;
            var kb = Keyboard.current; if (kb != null && kb.vKey.wasPressedThisFrame) Set(!On);
        }

        void LateUpdate()
        {
            if (!On || !lamp) return;
            if (!one) one = FindAnyObjectByType<OneRig>(); var v = one ? one.Valley : null; if (!v || !v.Ready || !v.Player) return;
            var cam = v.Camera ? v.Camera.Cam : null; if (!cam) return;
            TakeLook();
            if (FakeBounce.GroundY == null) FakeBounce.GroundY = (x, z) => v.Ground.SurfaceHeight(x, z);
            var s = settings; var p = v.Player.transform;
            if (!head) { var an = v.Player.GetComponentInChildren<Animator>(); head = an && an.isHuman ? an.GetBoneTransform(HumanBodyBones.Head) : null; }
            var fwd = p.forward; var at = head ? head.position + Vector3.up * s.brow.x + fwd * s.brow.y : p.position + Vector3.up * s.headY + fwd * s.brow.y;
            // where the head looks: what the crosshair is on, or farM out along the heading
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); var hd = ray.direction; hd.y = 0f; hd = hd.sqrMagnitude > 1e-4f ? hd.normalized : fwd;
            var aimAt = at + hd * s.farM; aimAt.y = p.position.y;
            if (FakeBounce.Hit(ray.origin, ray.direction, 80f, out var hit) && Vector3.Distance(at, hit) < s.farM) aimAt = hit;
            var dir = aimAt - at; if (dir.sqrMagnitude < 0.25f) dir = ray.direction;
            lamp.transform.SetPositionAndRotation(at, Quaternion.LookRotation(dir.normalized) * Quaternion.Euler(s.down, 0f, 0f));
            lamp.range = s.range; lamp.spotAngle = s.angle; lamp.innerSpotAngle = s.angle * s.inner;
            // the near cap, as the hand torch does it: by the most light any surface in the cone gets (cos / distance squared), so
            // looking down at the feet does not burn the snow white and a grazing pool on flat snow is not dimmed for nothing
            var t = lamp.transform;
            CapNow = Mathf.Clamp(s.capE * CapByLight(t, s.angle, s.inner, s.range) / Mathf.Max(1f, s.intensity), s.nearMin, 1f);
            lamp.intensity = s.intensity * CapNow;
            if (spillL)
            {
                spillL.transform.SetPositionAndRotation(t.position, t.rotation); spillL.range = s.spillRange; spillL.spotAngle = s.spillAngle; spillL.innerSpotAngle = s.spillAngle * 0.3f;
                spillL.intensity = s.spill * CapByLight(spillL.transform, s.spillAngle, 0.3f, s.spillRange);
            }
        }

        // the look test's cap (LookTest.CapByLight, copied: that file is shared): 1 / the most light any surface in the cone gets
        public static float CapByLight(Transform fT, float angle, float inner, float range)
        {
            float half = angle * 0.5f, inHalf = angle * inner * 0.5f, worst = 1e-6f;
            for (int ring = 0; ring < 4; ring++)
            {
                float a = ring == 0 ? 0f : Mathf.Lerp(inHalf * 0.5f, half * 0.95f, (ring - 1) / 2f);
                float fall = Mathf.Clamp01(Mathf.InverseLerp(Mathf.Cos(half * Mathf.Deg2Rad), Mathf.Cos(inHalf * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad))); fall *= fall;
                for (int k = 0; k < (ring == 0 ? 1 : 8); k++)
                {
                    var d = Quaternion.AngleAxis(k * 45f, fT.forward) * (Quaternion.AngleAxis(a, fT.right) * fT.forward);
                    if (!FakeBounce.Hit(fT.position, d, range, out var hit)) continue;
                    float dist = Mathf.Max(0.3f, Vector3.Distance(fT.position, hit)); var n = Vector3.up;
                    if (FakeBounce.GroundY != null) { float e = 0.5f, hx = FakeBounce.GroundY(hit.x + e, hit.z) - FakeBounce.GroundY(hit.x - e, hit.z), hz = FakeBounce.GroundY(hit.x, hit.z + e) - FakeBounce.GroundY(hit.x, hit.z - e); n = new Vector3(-hx, 2f * e, -hz).normalized; }
                    worst = Mathf.Max(worst, fall * Mathf.Max(0.05f, Vector3.Dot(-d, n)) / (dist * dist));
                }
            }
            return 1f / worst;
        }
    }
}
