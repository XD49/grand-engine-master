using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Anim
{
    // The ANIM-1 scene glue: puts the reference body on the valley's Walker (in place of the grey capsule), keeps it fed with
    // the ground, switches the layers (F1 stride, F2 feet, F3 snow, F4 lean, F5 stride length vs cadence only, F6 foot locking, F9 arms
    // clear the coat), cycles the test bodies (F7), switches the neutral review light (F8) and measures foot slide while you walk.
    // Snow: the Walker stands on Core's firm support and sinks into its loose snow (S0-MOVE-2) when settings.snow.coreFirm is on.
    [DefaultExecutionOrder(100)]
    public sealed class AnimRig : MonoBehaviour
    {
        [SerializeField] AnimSettings settings;
        [SerializeField] SurvivalValley valley;
        public void EditorSet(AnimSettings s, SurvivalValley v) { settings = s; valley = v; }
        // LOOP-A (12-17): a guest body on any ground host (the river land's TerrainOne): set before Start; the host's player may come
        // later (the land builds first), the body goes on when it is there
        [System.NonSerialized] IGroundHost guestHost; bool waitHost;
        public void SetGuestHost(AnimSettings s, IGroundHost h) { settings = s; valley = null; guestHost = h; }
        IGroundHost H => valley ? valley : guestHost;

        public AnimSettings Settings => settings;
        public SurvivalValley Valley => valley;
        public BodyRig Body { get; private set; }
        public FootSlideMeter Meter { get; private set; }
        public GE.Survival.Move.MoveBody Move { get; private set; } // S0-MOVE's rules on the walker (null when off or it has its own)
        public bool ShowHud = true;
        // COLD-1: a guest body on another scene's player (Survival_Cold1): that scene's mover, keys and snow stay its own (no firm
        // switch, no S0-MOVE add, no F keys, no prints); only the body, its clips and its feet. GuestBody picks the body by name.
        [System.NonSerialized] public bool Guest; [System.NonSerialized] public string GuestBody;

        // the bodies F7 cycles through: the reference body first, then the settings' test bodies (same controller, same code)
        public int BodyCount => 1 + (settings && settings.bodies != null ? settings.bodies.Length : 0);
        public int BodyIndex { get; private set; }
        public string BodyName => BodyIndex == 0 ? "reference (UAL1 mannequin)" : settings.bodies[BodyIndex - 1].name;
        // the body Play starts with: the settings' default by name (the director's pick), else the reference body
        int GuestIndex() { if (settings.bodies != null && !string.IsNullOrEmpty(GuestBody)) for (int i = 0; i < settings.bodies.Length; i++) if (settings.bodies[i].name == GuestBody && settings.bodies[i].prefab) return i + 1; return DefaultIndex; }
        public int DefaultIndex { get { if (settings && settings.bodies != null) for (int i = 0; i < settings.bodies.Length; i++) if (settings.bodies[i].name == settings.defaultBody && settings.bodies[i].prefab) return i + 1; return 0; } }
        GameObject BodyPrefab(int i) => i == 0 ? settings.bodyPrefab : settings.bodies[i - 1].prefab;

        void Start()
        {
            if (!settings || H == null || (!Guest && !valley) || !settings.bodyPrefab) { Debug.LogError("AnimRig: settings, valley or body prefab missing"); enabled = false; return; }
            if (H.Player == null) { waitHost = true; return; } // a guest on a host still building: Update starts it
            Begin();
        }
        void Begin()
        {
            settings = Instantiate(settings); // a Play copy: the F-key switches never write into the asset (Play twice = same)
            baseRunClipSpeed = settings.stride.runClipSpeed;
            var capsule = H.Player.transform.Find("Body"); if (capsule) capsule.gameObject.SetActive(false);
            look = H is Component hc ? hc.GetComponentInChildren<SurvivalLook>() : null;
            if (Guest) { ShowHud = false; SetBody(GuestIndex()); return; }
            SyncFirm();
            BindPrints();
            SyncMove();
            SetBody(DefaultIndex);
            if (settings.density) { Density = gameObject.AddComponent<DensityRow>(); Density.Set = settings.density; Density.Rig = this; }
        }
        public DensityRow Density { get; private set; } // TEX-2 part 2 (K)

        // puts body i on the Walker in place of the one there (the mover is not touched)
        public void SetBody(int i)
        {
            if (i < 0 || i >= BodyCount || !BodyPrefab(i)) { Debug.LogError($"AnimRig: no body {i}"); return; }
            if (Body) { Body.gameObject.SetActive(false); Destroy(Body.gameObject); }
            BodyIndex = i;
            var player = H.Player;
            var body = Instantiate(BodyPrefab(i), player.transform, false); body.name = "Body: " + BodyName;
            body.transform.localPosition = Vector3.zero; body.transform.localRotation = Quaternion.identity;
            var a = body.GetComponent<Animator>(); if (!a) a = body.AddComponent<Animator>();
            a.runtimeAnimatorController = settings.controller; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            Body = body.AddComponent<BodyRig>(); Body.Settings = settings; Body.Walker = player; Body.Ground = H.Ground;
            if (Guest) { Body.Pressed = (x, z) => false; Body.Press = (p, q) => { }; Body.PloughPress = (p, q, y) => { }; }
            else { Body.Pressed = Pressed; Body.Press = Press; Body.PloughPress = PloughPress; }
            ApplyTexture();
            // the torso from this body's own mesh, before the Animator first runs (the rest pose): the arms clear it (no typed
            // per-body number)
            Body.Torso = TorsoShape.Measure(a, settings.arms.bandTop, settings.arms.bandBottom, settings.arms.percentile);
            if (!Body.Torso.Valid) Debug.LogWarning($"AnimRig: body {BodyName}: torso not measured (mesh not readable or no torso weights): arms not cleared");
            float toeBase = Meter != null ? Meter.ToeBase : 0.03f;
            Meter = new FootSlideMeter(a) { ToeBase = toeBase };
            SetRun(RunChoice);
        }

        // COLD-1 (C): R cycles the run clip: 0 the current one (UAL Jog_Fwd_Loop, the controller's own), 1 Tripo A (put in its place
        // by an override controller). The stride rules get the shown clip's own ground speed, so cadence x stride = the walker's speed
        // and the feet layers keep the planted foot still, as with any clip. Walk, idle and sprint stay the controller's.
        public static readonly string[] RunNames = { "current (UAL Jog_Fwd_Loop)", "Tripo A" };
        public int RunChoice { get; private set; }
        float baseRunClipSpeed;
        public string RunName => RunNames[RunChoice];
        public void SetRun(int i)
        {
            if (i == 1 && !settings.tripoRunA) { Debug.LogWarning("AnimRig: no Tripo A run clip in the settings"); i = 0; }
            RunChoice = i; if (!Body) return; var a = Body.Anim;
            Body.enabled = false; Body.enabled = true; // the foot locks learn each clip's lowest toe afresh (else a higher-stepping clip never plants)
            settings.stride.switchRunClipSpeed = 0f;
            if (i == 0) { a.runtimeAnimatorController = settings.controller; settings.stride.runClipSpeed = baseRunClipSpeed; return; }
            var oc = new AnimatorOverrideController(settings.controller) { name = "run: Tripo A" }; AnimationClip run = null;
            foreach (var c in oc.animationClips) { var n = c.name.Substring(c.name.LastIndexOf('|') + 1); if (n == "Jog_Fwd_Loop" || n == "Jog_Loop" || n == "Run_Loop") run = c; }
            if (!run) { Debug.LogWarning("AnimRig: the controller has no run clip to replace"); RunChoice = 0; return; }
            oc[run] = settings.tripoRunA; a.runtimeAnimatorController = oc;
            settings.stride.runClipSpeed = settings.tripoRunAClipSpeed > 0.2f ? settings.tripoRunAClipSpeed : 2.12f / Mathf.Max(0.1f, a.humanScale);
            settings.stride.switchRunClipSpeed = baseRunClipSpeed; // the run still takes over and hands over at the same speeds
        }


        // S0-MOVE-2: the mover stands on Core's firm support and sinks into the loose snow (its collider on the firm heights)
        void SyncFirm()
        {
            bool on = settings.snow.coreFirm;
            if (valley.Player.SinkInLooseSnow != on) valley.Player.SinkInLooseSnow = on;
            if (valley.Chunks && valley.Chunks.CollideOnFirm != on) valley.Chunks.SetCollideOnFirm(on);
        }

        // S0-MOVE-4's rules on the walker (Coder 4's list): the speed in loose snow under the footprint, the plough drag, effort and
        // stamina, packing the path. The player's spec is a copy of MoveSettings' with this body's own hip height as its leg (no
        // typed number). The fine layer is Anim's own: Move does not get it (its disc cut would wipe the foot prints; the plough
        // trench is cut by the feet here)
        GE.Survival.Move.MovePack movePack;
        void SyncMove()
        {
            if (Move == null && settings.snow.moveRules && settings.move && valley.Player.Rules == null)
            {
                Move = valley.Player.GetComponent<GE.Survival.Move.MoveBody>(); if (!Move) Move = valley.Player.gameObject.AddComponent<GE.Survival.Move.MoveBody>();
                Move.Settings = settings.move; Move.Spec = settings.move.player.Copy(); Move.ResetStamina();
                valley.Player.Rules = Move;
            }
            if (Move == null) return;
            if (Move.Data != valley.Ground) { Move.Data = valley.Ground; Move.Pack = movePack = new GE.Survival.Move.MovePack(valley.Ground); } // a rebuilt valley is a new ground
            if (Body && Body.LegLength > 0f) Move.Spec.leg = Body.LegLength + Body.AnkleHeight;
            if (Body && Body.PushLoose == null) { var m = Move; Body.PushLoose = () => m && m.enabled ? m.Loose : 0f; }
        }
        // a fresh pass for the checks: no packed path, full stamina
        public void ResetMove()
        {
            if (Move == null) return;
            Move.Pack = movePack = new GE.Survival.Move.MovePack(valley.Ground); Move.ResetStamina();
        }

        // F8: the neutral review light (bright overcast, light grey ground, no fog) or the valley's own dusk look
        SurvivalLook look; public bool ReviewLight { get; private set; }
        public void SetReviewLight(bool on)
        {
            ReviewLight = on; if (!look) return;
            look.Settings = on ? settings.reviewLook : valley.Settings.look; look.Apply();
            pressed.Clear(); PrintCount = 0; BindPrints(); // the prints are drawn in the look's snow colour: start them again
            // the ground's colours are in its vertices: rebuild the chunks with the new tints
            if (valley.Chunks) valley.Chunks.Build(valley.Ground, valley.Settings.generation.chunkSize, look.Settings, valley.Settings.groundMaterial);
            Physics.SyncTransforms();
        }

        // Foot prints (S0-MOVE-3): each planted sole presses a box into Core's fine snow layer (SnowPrints.PressBox), from the
        // heel to past the ball of the foot, down to the ground the sole stands on (Core's firm support). The legs then stand in
        // a real trench with walls; the layer only draws (the ground's snow and the mover's support are not changed). Sizes
        // come from this body's own foot (ankle -> ball), not typed numbers. Without the layer: the old way, the nearest 0.5 m
        // grid point's loose snow is taken out (GroundData.ChangeSnow), which reads as a dip, not a print.
        public SnowPrints Prints { get; private set; }
        readonly System.Collections.Generic.HashSet<long> pressed = new System.Collections.Generic.HashSet<long>();
        public int PrintCount { get; private set; }
        long Key(float x, float z) { valley.Ground.Nearest(x, z, out int i, out int j); return ((long)i << 32) | (uint)j; }
        public bool Pressed(float x, float z) => pressed.Contains(Key(x, z));
        public void Press(Vector3 ankle, Vector3 toe)
        {
            var s = settings.snow; var g = valley.Ground;
            if (s.finePrints && Prints && Prints.Data == g)
            {
                var along = toe - ankle; along.y = 0f; float len = along.magnitude;
                if (len < 0.03f) { along = valley.Player.transform.forward; along.y = 0f; along.Normalize(); len = 0.12f; } else along /= len;
                var heel = ankle - along * len * s.printHeelShare; var tip = toe + along * len * s.printTipShare;
                var centre = (heel + tip) * 0.5f; var h = tip - heel; h.y = 0f;
                if (Prints.PressBox(centre, along, h.magnitude * 0.5f, len * s.printWidthShare, SoleGround(centre.x, centre.z)) > 0) PrintCount++;
                pressed.Add(Key(ankle.x, ankle.z));
                return;
            }
            g.Nearest(ankle.x, ankle.z, out int i, out int j); long k = ((long)i << 32) | (uint)j;
            if (!pressed.Add(k)) return;
            float take = Mathf.Min(Body ? Body.SnowSink(ankle.x, ankle.z) : 0f, g.LooseAt(i, j)); if (take > 0.005f) { g.ChangeSnow(i, j, -take); PrintCount++; }
        }
        // 3b: a ploughing foot drags through the snow: it cuts a trench (a box from heel to toe, as wide as the shin pushes the
        // snow aside) down to the sole it drags at, never below the firm support. Sizes from this body's foot, no typed numbers
        public void PloughPress(Vector3 ankle, Vector3 toe, float soleY)
        {
            var s = settings.snow; if (!s.finePrints || !Prints || Prints.Data != valley.Ground) return;
            var along = toe - ankle; along.y = 0f; float len = along.magnitude;
            if (len < 0.03f) { along = valley.Player.transform.forward; along.y = 0f; along.Normalize(); len = 0.12f; } else along /= len;
            var heel = ankle - along * len * s.printHeelShare; var tip = toe + along * len * s.printTipShare;
            var centre = (heel + tip) * 0.5f; var h = tip - heel; h.y = 0f;
            if (Prints.PressBox(centre, along, h.magnitude * 0.5f, len * s.ploughWidthShare, soleY) > 0) TrenchPresses++;
        }
        public int TrenchPresses { get; private set; }
        // all prints and trenches gone: the ground chunks get back the points the fine layer drew, then the layer starts empty
        public void ClearPrints()
        {
            if (Prints) Prints.SetDrawn(false);
            pressed.Clear(); PrintCount = 0; TrenchPresses = 0; BindPrints(); ResetMove();
            if (Prints) Prints.SetDrawn(true);
        }
        // the fine layer on the valley's ground, in the look shown now (a new ground or a new look starts it empty)
        void BindPrints()
        {
            if (!settings.snow.finePrints) { if (Prints) Prints.Clear(); return; }
            if (!Prints) Prints = valley.gameObject.AddComponent<SnowPrints>();
            Prints.Bind(valley.Ground, valley.Chunks, look ? look.Settings : valley.Settings.look, valley.Settings.groundMaterial, settings.snow.printDiv, settings.snow.printSqueeze);
        }

        // the height a sole should be at here (the body's rule: Core's firm support, or the surface minus its own sink)
        public float SoleGround(float x, float z) => Body ? Body.SoleY(x, z) : valley.Ground.SurfaceHeight(x, z);

        void Update()
        {
            if (waitHost) { if (H != null && H.Player != null) { waitHost = false; Begin(); } return; }
            if (!Body) return;
            Body.Ground = H.Ground; // a rebuilt valley is a new ground
            if (Guest) return;
            if (settings.snow.finePrints && (!Prints || Prints.Data != valley.Ground)) { pressed.Clear(); PrintCount = 0; BindPrints(); }
            SyncFirm(); SyncMove();
            var k = Keyboard.current; if (k == null) return;
            var L = settings.layers;
            if (k.f1Key.wasPressedThisFrame) L.stride = !L.stride;
            if (k.f2Key.wasPressedThisFrame) L.feet = !L.feet;
            if (k.f3Key.wasPressedThisFrame) L.snow = !L.snow;
            if (k.f4Key.wasPressedThisFrame) L.lean = !L.lean;
            if (k.f5Key.wasPressedThisFrame) settings.stride.strideLength = !settings.stride.strideLength;
            if (k.f6Key.wasPressedThisFrame) L.lockFeet = !L.lockFeet;
            if (k.f7Key.wasPressedThisFrame) SetBody((BodyIndex + 1) % BodyCount);
            if (k.f8Key.wasPressedThisFrame) SetReviewLight(!ReviewLight);
            if (k.f9Key.wasPressedThisFrame) L.arms = !L.arms;
            if (k.tKey.wasPressedThisFrame) { settings.lightTexture = !settings.lightTexture; ApplyTexture(); }
            if (k.xKey.wasPressedThisFrame) SetTexLevel((TexLevel + 1) % (TexLevels + 1));
            if (k.vKey.wasPressedThisFrame) ViewStep = (ViewStep + 1) % 3;
            if (k.f12Key.wasPressedThisFrame) L.ploughClip = !L.ploughClip;
            if (k.f10Key.wasPressedThisFrame) L.plough = !L.plough;
            if (k.f11Key.wasPressedThisFrame) L.heavyRun = !L.heavyRun;
            if (k.minusKey.wasPressedThisFrame) settings.feel.load = Mathf.Clamp01(Mathf.Round(settings.feel.load * 4f - 1f) / 4f);
            if (k.equalsKey.wasPressedThisFrame) settings.feel.load = Mathf.Clamp01(Mathf.Round(settings.feel.load * 4f + 1f) / 4f);
            if (k.kKey.wasPressedThisFrame && Density) Density.Cycle();
            if (k.yKey.wasPressedThisFrame) { var t = settings.torso; if (!t.on) { t.on = true; t.strong = false; } else if (!t.strong) t.strong = true; else t.on = false; } // off -> calm (about half) -> calmer (about a quarter)
            if (k.hKey.wasPressedThisFrame) ShowHud = !ShowHud;
            if (k.rKey.wasPressedThisFrame) SetRun((RunChoice + 1) % RunNames.Length);
        }

        // the body's base colour: the lighter map when it has one and T is on, else Art's own (instance materials, Play only)
        public void ApplyTexture()
        {
            if (!Body || BodyIndex == 0) return; var c = settings.bodies[BodyIndex - 1];
            bool light = settings.lightTexture && c.light; var tex = light ? c.light : c.dark; if (!tex) return;
            // TEX-1: a smaller size of the lighter map (X); the original at the top level
            if (light && c.lightSizes != null && TexLevel < c.lightSizes.Length && c.lightSizes[TexLevel]) tex = c.lightSizes[TexLevel];
            CurrentTexture = tex;
            foreach (var r in Body.GetComponentsInChildren<Renderer>()) foreach (var m in r.materials) if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        }
        // TEX-1: X cycles the body's base colour through its sizes, smallest first, then the original (the default)
        public int TexLevel { get; private set; } = int.MaxValue;
        public int TexLevels => BodyIndex == 0 ? 0 : settings.bodies[BodyIndex - 1].lightSizes?.Length ?? 0;
        public Texture2D CurrentTexture { get; private set; }
        public void SetTexLevel(int level) { TexLevel = Mathf.Clamp(level, 0, TexLevels); ApplyTexture(); }
        // the level whose texture is px wide (the original when none is): TEX-2's character at 1024
        public void SetTexPx(int px)
        {
            int lv = TexLevels; if (BodyIndex > 0) { var ls = settings.bodies[BodyIndex - 1].lightSizes; if (ls != null) for (int i = 0; i < ls.Length; i++) if (ls[i] && ls[i].width == px) lv = i; }
            SetTexLevel(lv);
        }
        // what the texture takes on the GPU: every mip level in its real (shipped) format
        public static long GpuBytes(Texture t)
        {
            if (!t) return 0; long sum = 0; var f = t.graphicsFormat;
            for (int m = 0; m < t.mipmapCount; m++) sum += UnityEngine.Experimental.Rendering.GraphicsFormatUtility.ComputeMipmapSize(Mathf.Max(1, t.width >> m), Mathf.Max(1, t.height >> m), f);
            return sum;
        }
        public string TextureSizeText => CurrentTexture ? $"{CurrentTexture.width}px, {GpuBytes(CurrentTexture) / (1024f * 1024f):0.00} MB GPU ({CurrentTexture.graphicsFormat}, {CurrentTexture.mipmapCount} mips)" : "-";
        // TEX-1: V steps the camera: 0 the play camera (close, over the shoulder), 1 normal third person, 2 far; the same direction
        public int ViewStep { get; set; }
        public string ViewName => ViewStep == 0 ? "close (play camera)" : ViewStep == 1 ? $"normal {settings.view.normalBack:0.#} m" : $"far {settings.view.farBack:0.#} m";

        public string TextureName => BodyIndex == 0 ? "-" : settings.lightTexture && settings.bodies[BodyIndex - 1].light ? "light" : "Art's own";

        void LateUpdate()
        {
            // review light: the sun from over the camera's shoulder, so the side we look at is lit (the look sets the sun every
            // frame before this runs)
            if (ReviewLight && settings.reviewSunFromCamera && look && look.Sun && H.Camera)
            {
                var f = Vector3.ProjectOnPlane(H.Camera.Cam.transform.forward, Vector3.up); if (f.sqrMagnitude < 1e-4f) f = Vector3.forward;
                look.Sun.transform.rotation = Quaternion.Euler(settings.reviewSunPitch, Quaternion.LookRotation(f).eulerAngles.y + settings.reviewSunYaw, 0f);
            }
            if (ViewStep > 0 && H != null && H.Camera && H.Player)
            {
                var cam = H.Camera.transform; float d = ViewStep == 1 ? settings.view.normalBack : settings.view.farBack;
                cam.position = H.Player.transform.position + Vector3.up * settings.view.aimHeight - cam.forward * d;
            }
            if (Body && H.Ready && H.Player.Speed > 0.3f) { Meter.Forward = H.Player.transform.forward; Meter.Sample(SoleGround, Time.deltaTime); }
        }

        void OnGUI()
        {
            if (!ShowHud || !Body) return;
            var L = settings.layers;
            string On(bool b) => b ? "on" : "off";
            GUI.Label(new Rect(12, 10, 1300, 22), $"F1 stride {On(L.stride)}   F2 feet {On(L.feet)}   F3 snow {On(L.snow)}   F4 lean {On(L.lean)}   F5 stride length {On(settings.stride.strideLength)} (off = cadence only)   F6 foot lock {On(L.lockFeet)}");
            GUI.Label(new Rect(12, 150, 1300, 22), $"R run clip: {RunName} (its speed {settings.stride.runClipSpeed * Body.Anim.humanScale:0.00} m/s)");
            GUI.Label(new Rect(12, 30, 1300, 22), $"F7 body: {BodyName}   F8 review light {On(ReviewLight)}   F9 arms clear the coat {On(L.arms)} (upper arms out {Body.ArmL:0} / {Body.ArmR:0}°)   H hides this");
            if (Density) GUI.Label(new Rect(12, 130, 1300, 22), $"K texture density row: {Density.ModeName}");
            GUI.Label(new Rect(12, 110, 1300, 22), $"Y torso twist: {(!settings.torso.on ? "OFF (the clips' own swing)" : settings.torso.strong ? "CALMER (about a quarter of the swing)" : "CALM (about half the swing)")}, slowed {settings.torso.twistSmooth:0.##} s; twist now {Body.TwistRaw:0} deg as the clip has it, {Body.TwistShown:0} shown)");
            GUI.Label(new Rect(12, 90, 1300, 22), $"X texture size: {TextureSizeText}   V view: {ViewName}   (F8 = the play look's fog and grading vs the review light)");
            GUI.Label(new Rect(12, 70, 1300, 22), $"F10 deep snow gait {On(L.plough)} (plough {Body.Plough:0.00}, loose {Body.SinkHere / Mathf.Max(0.01f, Body.LegLength):0.00} of the leg)   F11 heavy run {On(L.heavyRun)}   - / = load {settings.feel.load:0.00}   F12 plough clip (UAL 2 zombie walk) {On(L.ploughClip)}   T texture: {TextureName}{(Move != null ? $"   S0-MOVE speed x{Move.SpeedShare:0.00}, plough drag {Move.Plough:0.00}, stamina {Move.Stamina:0}" : "")}");
            GUI.Label(new Rect(12, 50, 1100, 22), $"speed {valley.Player.Speed:0.0} m/s   gait {Body.GaitParam:0.00}   cadence x{Body.Rate:0.00}   stride x{Body.Warp:0.00}   hips -{Body.HipDrop:0.00} m   sink {Body.SinkHere:0.00} m{(Body.CoreFirm ? " (Core loose snow)" : "")}   lean {Body.LeanDeg:0}°   foot slide {Meter.MeanSlide:0.00} m/s");
        }
    }
}
