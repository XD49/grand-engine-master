using System.Collections.Generic;
using GE.Survival.Anim;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix
{
    // ANIM-1 bench (Survival_AnimMix), by the playground standard: the game's walker, the game's move rules (MoveRig, one-scene
    // mode) and the game's camera with CAM-CLIP, on firm flat ground with ramps (10 / 20 / 30 deg), a stair of 0.2 m steps up to a
    // 2 m platform (walk off it: the fall), and 0.5 / 1.0 m ledges (Space climbs, as in the game). The body is the new mannequin
    // on the Mixamo rifle set (MixBody). Nothing here is in the main game scene.
    // Keys: WASD / Shift / mouse as the game; RMB aim (V keeps it); C crouch; J hop; K die / up (next death each time);
    //       F body faces the aim / the way it goes; T turn steps; G rifle; ` sliders; Tab readout; Home back to the start.
    public sealed class MixPlayHost : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings;
        [SerializeField] MoveSettings move;
        [SerializeField] MixSettings mix;
#if UNITY_EDITOR
        public void EditorSet(ValleySettings s, MoveSettings m, MixSettings x) { settings = s; move = m; mix = x; }
#endif
        public const float Half = 40f, Cell = 0.5f, Snow = 0.05f;
        public static readonly float[] RampDeg = { 10f, 20f, 30f };
        public const float RampX = 16f, RampW = 5f, RampZ = 8f, RampTop = 2f, RampFlat = 5f;
        public static readonly Vector3 StairAt = new Vector3(-18f, 0f, 8f); public const int Steps = 10; public const float StepH = 0.2f, StepD = 0.4f, StairW = 3f, Deck = 3.5f;
        public static readonly Vector3 LedgeAt = new Vector3(-28f, 0f, 8f);

        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public WalkerInput Input { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public bool Ready { get; private set; }
        public LookSettings Look => move && move.reviewLightOnStart && move.reviewLook != null ? move.reviewLook : settings.look;
        public Material GroundMaterial => settings.groundMaterial;
        event System.Action IGroundHost.WindowMoved { add { } remove { } }

        public MoveSettings MoveCopy { get; private set; }
        public MixSettings MixCopy { get; private set; }
        public MixBody Mix { get; private set; }
        public MixPlayTune Tune { get; private set; }
        public MoveRig Rig { get; private set; }
        public MoveBody Body { get; private set; }
        public bool ShowReadout = true, AimLock;
        public string SlideSaid { get; private set; } = "-";
        float slideT; int death = -1;

        public static float RampHeight(float x, float z)
        {
            for (int k = 0; k < RampDeg.Length; k++)
            {
                float x0 = RampX + k * (RampW + 1.5f); if (x < x0 || x > x0 + RampW) continue;
                float tn = Mathf.Tan(RampDeg[k] * Mathf.Deg2Rad), run = RampTop / tn, d = z - RampZ;
                if (d <= 0f) return 0f; if (d < run) return d * tn; if (d < run + RampFlat) return RampTop; return Mathf.Max(0f, RampTop - (d - run - RampFlat) * tn);
            }
            return 0f;
        }
        public static Vector3 RampStart(int k) => new Vector3(RampX + k * (RampW + 1.5f) + RampW * 0.5f, 0f, RampZ - 2f);
        public static Vector3 DeckTop => StairAt + new Vector3(0f, Steps * StepH, Steps * StepD + Deck * 0.5f);

        void Awake()
        {
            if (!settings || !move || !mix || !mix.body) { Debug.LogError("MixPlayHost: settings missing (run Survival/ANIM-1 build first)"); enabled = false; return; }
            MoveCopy = Instantiate(move); MoveCopy.name = move.name + " (Play copy)";
            MixCopy = Instantiate(mix); MixCopy.name = mix.name + " (Play copy)";
            var walkerCopy = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(settings.walker));
            var camCopy = JsonUtility.FromJson<CameraSettings>(JsonUtility.ToJson(settings.camera));

            var camGo = new GameObject("Camera"); camGo.transform.SetParent(transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>(); cam.farClipPlane = 1500f;
            Camera = camGo.AddComponent<FollowCamera>(); Camera.Settings = camCopy; Camera.Clip = new CamClip();
            camGo.AddComponent<AudioListener>();
            var lookC = new GameObject("Look").AddComponent<SurvivalLook>(); lookC.transform.SetParent(transform, false);
            lookC.Settings = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(Look)); lookC.Cam = cam; lookC.Sun = SurvivalLook.MakeSun(lookC.transform); lookC.Apply();

            var body = new GameObject("Player"); body.transform.SetParent(transform, false);
            body.AddComponent<CharacterController>();
            Player = body.AddComponent<Walker>(); Player.Settings = walkerCopy; Player.ApplyBody();
            var shape = GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body";
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(body.transform, false);
            shape.transform.localPosition = new Vector3(0f, walkerCopy.height * 0.5f, 0f);
            shape.transform.localScale = new Vector3(walkerCopy.radius * 2f, walkerCopy.height * 0.5f, walkerCopy.radius * 2f);
            shape.GetComponent<Renderer>().enabled = false; // the mannequin stands in it
            Camera.Target = Player;
            Input = gameObject.AddComponent<WalkerInput>(); Input.Walker = Player; Input.Cam = Camera;

            int n = Mathf.RoundToInt(Half * 2f / Cell) + 1;
            Ground = new GroundData(new Vector2(-Half, -Half), n, n, Cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                Ground.SetGenerated(i, j, RampHeight(-Half + i * Cell, -Half + j * Cell), Snow, GroundKind.FrozenSoil);
                Ground.SetGeneratedPacked(i, j, Snow); // firm all over: a thin packed cover, nothing loose
            }
            var root = new GameObject("World").transform; root.SetParent(transform, false);
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>(); Chunks.transform.SetParent(root, false);
            Chunks.Build(Ground, settings.generation.chunkSize, Look, settings.groundMaterial);
            Player.Ground = Ground;
            Boxes(root);
            Camera.SnowTop = (x, z) => Ground.SurfaceHeight(x, z);
            StartPoint = new Vector3(0f, Ground.SurfaceHeight(0f, 0f), 0f);
            Player.Place(StartPoint, 0f); Camera.ResetView(0f);

            var go = Instantiate(mix.body, body.transform, false); go.name = "Mannequin_v03";
            var rifleMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "MixRifleProxy" }; rifleMat.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.21f));
            Mix = go.AddComponent<MixBody>(); Mix.Bind(MixCopy, Player, Camera, rifleMat);
            Climber = gameObject.AddComponent<MixClimber>(); Climber.S = MixCopy; Climber.Mix = Mix; Climber.Player = Player; Climber.Input = Input; Climber.GroundY = (x, z) => Ground.SurfaceHeight(x, z); Climber.TurnView = d => Camera.Yaw += d; Climber.ViewYaw = () => Camera.Yaw;
            Mix.Meter = new FootSlideMeter(Mix.Anim); Mix.MeterGround = (x, z) => Ground.SurfaceHeight(x, z); Mix.Ground = (x, z) => Ground.SurfaceHeight(x, z);
            Ready = true;
            Debug.Log($"ANIM1 bench: ground {n}x{n} points, body {go.name}, {MixCopy.clips.Count} clips in the table");
        }

        Material boxMat, signMat; Font font;
        void Boxes(Transform root)
        {
            boxMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "MixBenchBox" }; boxMat.SetColor("_BaseColor", new Color(0.42f, 0.42f, 0.44f));
            void Box(string name, Vector3 centre, Vector3 size)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.name = name; b.transform.SetParent(root, false);
                b.transform.position = centre; b.transform.localScale = size; b.GetComponent<Renderer>().sharedMaterial = boxMat;
            }
            for (int k = 0; k < Steps; k++) { float h = (k + 1) * StepH; Box($"Step {k + 1}", StairAt + new Vector3(0f, h * 0.5f, (k + 0.5f) * StepD), new Vector3(StairW, h, StepD)); }
            float top = Steps * StepH; Box("Deck 2 m", StairAt + new Vector3(0f, top * 0.5f, Steps * StepD + Deck * 0.5f), new Vector3(StairW, top, Deck));
            Box("Ledge 0.5 m", LedgeAt + new Vector3(0f, 0.25f, 1.5f), new Vector3(3f, 0.5f, 3f));
            Box("Ledge 1.0 m", LedgeAt + new Vector3(-4f, 0.5f, 1.5f), new Vector3(3f, 1f, 3f));
            Text(root, "steps 0.2 m, deck 2 m", StairAt + new Vector3(0f, top + 1.6f, Steps * StepD + Deck), 0.5f);
            Text(root, "ledges 0.5 / 1.0 m (Space)", LedgeAt + new Vector3(-2f, 2.2f, 3f), 0.5f);
            for (int k = 0; k < RampDeg.Length; k++) Text(root, $"{RampDeg[k]:0}°", RampStart(k) + new Vector3(0f, RampTop + 1.6f, 2f + RampTop / Mathf.Tan(RampDeg[k] * Mathf.Deg2Rad) + RampFlat * 0.5f), 0.9f);
        }
        void Text(Transform root, string s, Vector3 at, float heightM)
        {
            if (!font)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                signMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "MixBenchSign" };
                signMat.SetFloat("_AlphaClip", 1f); signMat.EnableKeyword("_ALPHATEST_ON"); signMat.SetFloat("_Cutoff", 0.4f);
                signMat.SetFloat("_Cull", 0f); signMat.SetColor("_BaseColor", new Color(0.08f, 0.08f, 0.1f));
                Font.textureRebuilt += OnFontRebuilt;
            }
            var go = new GameObject("Sign " + s); go.transform.SetParent(root, false); go.transform.position = at;
            var t = go.AddComponent<TextMesh>(); t.text = s; t.font = font; t.fontSize = 64; t.characterSize = heightM / 6.4f;
            t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center; t.color = Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = signMat;
            signMat.SetTexture("_BaseMap", font.material.mainTexture);
        }
        void OnFontRebuilt(Font f) { if (f == font && signMat) signMat.SetTexture("_BaseMap", f.material.mainTexture); }
        void OnDestroy() { Font.textureRebuilt -= OnFontRebuilt; }

        // ANIM-1e: B plays the next climb clip at its own stand (the clip's surface built as grey blocks, no colliders: a look, not a walk)
        public static readonly Vector3 ClimbAt = new Vector3(14f, 0f, -22f);
        public int ClimbIndex { get; private set; } = -1; GameObject stand;
        public void ClimbStop() { if (Mix.Climbing) Mix.EndClimb(); if (stand) Destroy(stand); }
        public void ClimbStand(int i, int loops = 2)
        {
            ClimbStop(); if (MixCopy.climbs.Count == 0) return; ClimbIndex = i; var c = MixCopy.climbs[i];
            var at = ClimbAt; at.y = Ground.SurfaceHeight(at.x, at.z); GoTo(at, 0f); AimLock = false;
            stand = new GameObject("Climb stand: " + c.name); stand.transform.position = Player.transform.position;
            float top = Mathf.Min(c.top, 6f), bottom = c.name == "climb freehang" ? -0.3f : Mathf.Max(c.bottom, -0.3f); // ANIM-1q: the free hang tops out braced on a wall like the others: its block goes down to the ground
            var b = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(b.GetComponent<Collider>()); b.transform.SetParent(stand.transform, false);
            b.transform.localPosition = c.into * (c.face + Deep * 0.5f) + Vector3.up * (top + bottom) * 0.5f; b.transform.localRotation = Quaternion.LookRotation(c.into);
            b.transform.localScale = new Vector3(3f, top - bottom, Deep); var m = b.GetComponent<Renderer>(); m.sharedMaterial = new Material(m.sharedMaterial) { color = new Color(0.42f, 0.45f, 0.5f) };
            Climber.ResetChain(Player.transform.position.y + (c.loop ? 0f : c.name == "climb box" ? c.top : c.end.y + 0.01f));
            if (c.loop && c.rise < 0f) Mix.Climb(c, loops, Player.transform.position + Vector3.up * (-c.rise * (loops - 1) - MixCopy.climbDownDy), 0f, 0.1f, Cut(c)); // the wall climb down begins up the wall and ends hanging, his hands 2.5 m over the ground
            else if (c.name == "climb drop to freehang") { var R = MixCopy.ledge; Mix.Climb(c, loops, Player.transform.position, 0f, 0.02f, c.top < R.hangFreeFrom ? c.length - R.hangTurnCutS : R.hangTailCutS); } // 2c: the same tail cut as on real ground. The bench stands him on the ground under a block that is not there yet: the clip begins by a cut onto its top (a blend lifted him 2.4 m through the air)
            else Mix.Climb(c, loops, Player.transform.position, 0f, 0.1f, Cut(c));
            var over = Part("climb braced to crouch");
            if (c.loop && c.rise > 0f && over != null) { float topY = c.rise * (loops - 1) + MixCopy.climbUpDy + over.top; b.transform.localPosition = c.into * (c.face + Deep * 0.5f) + Vector3.up * (topY + bottom) * 0.5f; b.transform.localScale = new Vector3(3f, topY - bottom, Deep); }
            standBlock = b; Mix.CamSnapNext();
        }
        // ANIM-2: the climb driver is its own component (MixClimber); the bench keeps the stand and these names for the gate
        public MixClimber Climber { get; private set; }
        const float Deep = 2.6f; // the stands' blocks, front to back: room to stand up and take a step on top
        GameObject standBlock { get => Climber.StandBlock; set => Climber.StandBlock = value; }
        float chainY { get => Climber.ChainY; set => Climber.ChainY = value; }
        public List<string> Chain => Climber.Chain; public int LiftedSteps => Climber.LiftedSteps; public float ChainY => Climber.ChainY;
        public string ExitNote { get => Climber.ExitNote; set => Climber.ExitNote = value; } public bool ExitsOn { get => Climber.ExitsOn; set => Climber.ExitsOn = value; } public int ExitCount => Climber.ExitCount; public float ExitBlend => Climber.ExitBlend;
        public bool DropOK => Climber.DropOK; public bool CutOK => Climber.CutOK; public bool TestDrop { get => Climber.TestDrop; set => Climber.TestDrop = value; } public bool TestCut { get => Climber.TestCut; set => Climber.TestCut = value; }
        public int Drops => Climber.Drops; public int Cuts => Climber.Cuts; public string OutNote => Climber.OutNote; public float ClearedCm { get => Climber.ClearedCm; set => Climber.ClearedCm = value; } public bool InBlock() => Climber.InBlock();
        MixSettings.Climb Part(string n) => Climber.Part(n); float Cut(MixSettings.Climb c) => Climber.Cut(c);
        // ANIM-1p: the walker put on the stand's top near its front edge, no climb (for the plain walk off the far side)
        public bool PutOnTop(float yaw)
        {
            if (!standBlock) return false; if (Mix.Climbing) Mix.EndClimb(); if (!standBlock.GetComponent<Collider>()) standBlock.AddComponent<BoxCollider>();
            var b = standBlock.GetComponent<Renderer>().bounds; var f = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; float ext = Mathf.Abs(f.x) * b.extents.x + Mathf.Abs(f.z) * b.extents.z;
            var p = b.center - f * (ext - 0.5f); p.y = b.max.y + 0.02f; Physics.SyncTransforms(); Player.Teleport(p, yaw); Camera.ResetView(yaw); Camera.ResetClip(); Mix.Snap(yaw); Mix.CamReset(); return true;
        }
        public void GoTo(Vector3 p, float yaw)
        {
            p.y = Mathf.Max(p.y, Ground.SurfaceHeight(p.x, p.z));
            Player.Place(p, yaw); Camera.ResetView(yaw); Camera.ResetClip(); Mix.Snap(yaw); Mix.CamReset(); if (Body) Body.ResetStamina();
        }

        void Hook()
        {
            if (Body) return;
            if (!Rig) Rig = FindAnyObjectByType<MoveRig>();
            if (!Rig || !Rig.Ready || !Rig.PlayerBody) return;
            Body = Rig.PlayerBody; Body.Settings = MoveCopy; Body.Spec = MoveCopy.player; Body.ResetStamina();
            Tune = gameObject.AddComponent<MixPlayTune>(); Tune.Host = this; Tune.Build(MixCopy, MoveCopy, Player.Settings, Camera.Settings);
            Debug.Log($"ANIM1 bench hooked: {Tune.All.Count} sliders, {Tune.Said}");
        }

        void Update()
        {
            if (Mix && MoveCopy) Mix.WalkSpeed = MoveCopy.player.walkSpeed * MoveCopy.climb.walkSpeedMul;
            if (!Ready) return;
            if (!Tune) Hook();
            var kb = Keyboard.current; var ms = Mouse.current; bool play = Input.enabled;
            if (kb != null)
            {
                if (kb.backquoteKey.wasPressedThisFrame && Tune) SetPanel(!Tune.Open);
                if (play)
                {
                    if (kb.cKey.wasPressedThisFrame) Mix.Crouched = !Mix.Crouched;
                    if (kb.vKey.wasPressedThisFrame) AimLock = !AimLock;
                    if (kb.jKey.wasPressedThisFrame) Mix.Hop();
                    if (kb.fKey.wasPressedThisFrame) Mix.FaceAim = !Mix.FaceAim;
                    if (kb.tKey.wasPressedThisFrame) Mix.TurnSteps = !Mix.TurnSteps;
                    if (kb.gKey.wasPressedThisFrame) Mix.RifleOn = !Mix.RifleOn;
                    if (kb.kKey.wasPressedThisFrame) { if (Mix.Dead) Mix.Revive(); else { death = (death + 1) % 6; Mix.Die(death); } }
                    if (kb.homeKey.wasPressedThisFrame) { ClimbStop(); GoTo(StartPoint, 0f); }
                    if (kb.bKey.wasPressedThisFrame && MixCopy.climbs.Count > 0) { int n = ClimbIndex; do n = (n + 1) % MixCopy.climbs.Count; while (MixCopy.climbs[n].part && n != ClimbIndex); ClimbStand(n); }
                    if (kb.tabKey.wasPressedThisFrame) ShowReadout = !ShowReadout;
                }
            }
            if (!Climber.Tick()) { ClimbStop(); var back = ClimbAt; back.y = Ground.SurfaceHeight(back.x, back.z); GoTo(back, 0f); }
            Mix.Aiming = AimLock || (play && ms != null && ms.rightButton.isPressed);
            // the live foot slide: the planted foot's speed over the ground, over the last 2 s of moving
            slideT += Time.deltaTime;
            if (slideT > 2f)
            {
                if (Mix.Speed > 0.3f && Mix.Meter.ContactFrames > 20) SlideSaid = $"{Mix.Meter.MeanSlide:0.00} m/s = {Mix.Meter.MeanSlide / Mathf.Max(0.1f, Mix.Speed) * 100f:0}% of the speed";
                Mix.Meter.Reset(); slideT = 0f;
            }
        }

        public void SetPanel(bool open)
        {
            Tune.Open = open; Input.enabled = !open;
            if (open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; Player.Move = Vector2.zero; Player.Sprint = false; }
        }

        public string Readout()
        {
            if (!Mix) return "";
            string gait = Mix.Crouched ? "crouch" : Mix.Gait < 0.05f ? "walk" : Mix.Gait < 0.95f ? $"walk>run {Mix.Gait * 100f:0}%" : Mix.Gait < 1.05f ? "run" : Mix.Gait < 1.95f ? $"run>sprint {(Mix.Gait - 1f) * 100f:0}%" : "sprint";
            return $"speed <b>{Mix.Speed:0.00} m/s</b>   state <b>{Mix.State}</b>   gait <b>{gait}</b>   playback <b>x{Mix.Rate:0.00}</b> (clips cover {Mix.Natural:0.00} m/s)   going {Mix.DirDeg:+0;-0;0}° from the aim" +
                   $"\nfoot slide: <b>{SlideSaid}</b>   twist {Mix.Twist:+0;-0;0}°   pitch {Camera.Pitch:+0;-0;0}°   aim {Mix.AimW * 100f:0}%{(AimLock ? " (kept)" : "")}   left hand off the fore-end {Mix.LeftHandError * 100f:0.0} cm" +
                   $"\nbody faces {(Mix.FaceAim ? "the aim" : "the way it goes")}   turn steps {(Mix.TurnSteps ? "on" : "off")} ({Mix.Turns})   rifle {(Mix.RifleOn ? "on" : "off")}{(Mix.Dead ? "   DEAD (K: up)" : "")}";
        }

        void OnGUI()
        {
            if (!Ready) return;
            GUI.color = Color.white; bool full = ShowReadout && !(Tune && Tune.Open);
            string help = "ANIM-1   WASD Shift mouse   RMB aim (V keeps)   C crouch   J hop   K die/up   F facing   T turn steps   G rifle   Space climb   B climb clips (S lets go, a move key cuts the end)   ` sliders   Tab   Home";
            GUI.Box(new Rect(10, 10, 980, full ? 100 : 26), GUIContent.none);
            GUI.Label(new Rect(16, 13, 970, 22), help);
            if (full) GUI.Label(new Rect(16, 33, 970, 70), Readout(), new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true });
        }
    }
}
