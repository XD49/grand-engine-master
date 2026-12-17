using GE.Survival.Anim;
using GE.Survival.Core;
using GE.Survival.Items;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.WalkPlay
{
    // WALK-PLAY (Lead 12-17, director: "walking in snow is a chore"): Survival_WalkPlay's ground host. The game's walker with the
    // game's move rules (MoveRig, one-scene mode) on a hand-built course, the plain grey mannequin (AnimRig guest, body
    // "Mannequin"), CAM-CLIP on. Every number comes from a Play copy of the game's assets, changed live by the slider panel.
    // Keys: WASD / Shift / mouse as the game; ` sliders; 1..9, 0 lane starts; Home back to this lane's start; L carry 0/20/35 kg;
    // Tab hides the readout.
    public sealed class WalkPlayHost : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings;
        [SerializeField] MoveSettings move;
        [SerializeField] AnimSettings anim;
#if UNITY_EDITOR
        public void EditorSet(ValleySettings s, MoveSettings m, AnimSettings a) { settings = s; move = m; anim = a; }
#endif
        public const string BodyName = "Mannequin"; // Mannequin_Grey_mat, 0.8 grey
        public const float RockLook = 2.5f;          // SIZE-C rock look (the loop land's sizeCRock)

        public WalkPlayCourse Course { get; private set; }
        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public WalkerInput Input { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public bool Ready { get; private set; }
        public LookSettings Look => move && move.reviewLightOnStart && move.reviewLook != null ? move.reviewLook : settings.look; // the bench daylight, as Survival_Playground
        public Material GroundMaterial => settings.groundMaterial;
        event System.Action IGroundHost.WindowMoved { add { } remove { } }

        public MoveSettings MoveCopy { get; private set; }
        public WalkFeel Feel { get; private set; } = new WalkFeel();
        public WalkPlayTune Tune { get; private set; }
        public WalkPlaySound Sound { get; private set; }
        public AnimRig Anim { get; private set; }
        public MoveRig Rig { get; private set; }
        public MoveBody Body { get; private set; }
        public int Lane { get; private set; }
        public bool ShowReadout = true;
        public int Boulders { get; private set; }
        WalkPlayRules rules; float lastT; Vector3 lastP; public float GroundSpeed { get; private set; }

        void Awake()
        {
            if (!settings || !move) { Debug.LogError("WalkPlayHost: settings missing"); enabled = false; return; }
            MoveCopy = Instantiate(move); MoveCopy.name = move.name + " (Play copy)";
            var walkerCopy = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(settings.walker));
            var camCopy = JsonUtility.FromJson<CameraSettings>(JsonUtility.ToJson(settings.camera));

            var camGo = new GameObject("Camera"); camGo.transform.SetParent(transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>(); cam.farClipPlane = 1500f;
            Camera = camGo.AddComponent<FollowCamera>(); Camera.Settings = camCopy;
            Camera.Clip = new CamClip(); // CAM-CLIP on, as the loop has it
            camGo.AddComponent<AudioListener>();
            var lookC = new GameObject("Look").AddComponent<SurvivalLook>(); lookC.transform.SetParent(transform, false);
            lookC.Settings = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(Look)); lookC.Cam = cam; lookC.Sun = SurvivalLook.MakeSun(lookC.transform); lookC.Apply();

            var body = new GameObject("Player"); body.transform.SetParent(transform, false);
            body.AddComponent<CharacterController>();
            Player = body.AddComponent<Walker>(); Player.Settings = walkerCopy; Player.ApplyBody();
            var shape = GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body"; // hidden when the mannequin goes on
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(body.transform, false);
            shape.transform.localPosition = new Vector3(0f, walkerCopy.height * 0.5f, 0f);
            shape.transform.localScale = new Vector3(walkerCopy.radius * 2f, walkerCopy.height * 0.5f, walkerCopy.radius * 2f);
            if (settings.bodyMaterial) shape.GetComponent<Renderer>().sharedMaterial = settings.bodyMaterial;
            Camera.Target = Player;
            Input = gameObject.AddComponent<WalkerInput>(); Input.Walker = Player; Input.Cam = Camera;

            float t0 = Time.realtimeSinceStartup;
            Course = new WalkPlayCourse(); Ground = Course.Build();
            var root = new GameObject("World").transform; root.SetParent(transform, false);
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>(); Chunks.transform.SetParent(root, false);
            Chunks.Build(Ground, settings.generation.chunkSize, Look, settings.groundMaterial);
            Player.Ground = Ground;
            Ledges(root); BouldersMake(root); Signs(root);
            Camera.SnowTop = (x, z) => Ground.SurfaceHeight(x, z);
            StartPoint = Course.Start(0);
            Player.Place(StartPoint, 0f); Camera.ResetView(0f);

            if (anim)
            {
                Anim = gameObject.AddComponent<AnimRig>(); Anim.Guest = true; Anim.GuestBody = BodyName; Anim.SetGuestHost(anim, this);
            }
            Sound = gameObject.AddComponent<WalkPlaySound>(); Sound.Feel = Feel; Sound.Player = Player;
            var wc = camGo.AddComponent<WalkPlayCam>(); wc.Feel = Feel; wc.Player = Player; wc.StepPhase = () => Sound.Phase;
            Ready = true;
            Debug.Log($"WALKPLAY ground {Ground.Nx}x{Ground.Nz} points, {Course.Lanes.Count} lanes, {Boulders} boulders, built in {(Time.realtimeSinceStartup - t0) * 1000f:0} ms");
        }

        // ledges: grey boxes across the whole lane, so the way on is over them
        void Ledges(Transform root)
        {
            var l = Course.Lanes.Find(q => q.K == WalkPlayCourse.Kind.Ledges); if (l == null) return;
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "WalkPlayLedge" }; mat.SetColor("_BaseColor", new Color(0.42f, 0.42f, 0.44f));
            for (int k = 0; k < WalkPlayCourse.Ledges.Length; k++)
            {
                float h = WalkPlayCourse.Ledges[k], z = WalkPlayCourse.LedgeZ[k];
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.name = $"Ledge {h:0.0} m"; b.transform.SetParent(root, false);
                float y0 = Ground.SurfaceHeight(l.X, z);
                b.transform.position = new Vector3(l.X, y0 + h * 0.5f, z + WalkPlayCourse.LedgeDepth * 0.5f);
                b.transform.localScale = new Vector3(WalkPlayCourse.Half * 2f, h, WalkPlayCourse.LedgeDepth);
                b.GetComponent<Renderer>().sharedMaterial = mat;
                Text(root, $"{h:0.0} m", new Vector3(l.X, y0 + h + 0.8f, z), Quaternion.identity, 0.6f);
            }
        }

        // two boulders as the Items table draws them, at the SIZE-C rock look (x2.5, collider with it)
        void BouldersMake(Transform root)
        {
            var l = Course.Lanes.Find(q => q.K == WalkPlayCourse.Kind.Boulders); if (l == null) return;
            var table = Resources.Load<ItemTable>("ItemTable"); if (!table) table = ItemTable.CreateDefault();
            var row = table.rows.Find(r => r.id == "boulder"); if (row == null) { Debug.LogWarning("WALKPLAY: no boulder row"); return; }
            float keepRock = SizeLook.Rock; SizeLook.Rock = RockLook;
            try
            {
                for (int k = 0; k < WalkPlayCourse.BoulderZ.Length; k++)
                {
                    float x = l.X + (k == 0 ? -1.2f : 1.4f), z = WalkPlayCourse.BoulderZ[k], y = Ground.SurfaceHeight(x, z);
                    var it = new PlacedItem { Id = row.id, At = new Vector3(x, y, z), Yaw = k * 70f + 20f, K = k };
                    var go = ItemShapes.Make(row, it, y, new Vector3(x, y, z)); go.transform.SetParent(root, true);
                    Boulders++;
                }
            }
            finally { SizeLook.Rock = keepRock; }
        }

        Material signMat; Font font;
        void Signs(Transform root)
        {
            foreach (var l in Course.Lanes)
            {
                float y = WalkPlayCourse.Top(l) + 0.05f;
                Text(root, l.Big, new Vector3(l.X, y + 4.4f, -10f), Quaternion.identity, 1.4f);
                Text(root, $"{l.Small}   key {(Course.Lanes.IndexOf(l) + 1) % 10}", new Vector3(l.X, y + 3.2f, -10f), Quaternion.identity, 0.5f);
            }
        }
        void Text(Transform root, string s, Vector3 at, Quaternion rot, float heightM)
        {
            if (!font)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                signMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "WalkPlaySign" };
                signMat.SetFloat("_AlphaClip", 1f); signMat.EnableKeyword("_ALPHATEST_ON"); signMat.SetFloat("_Cutoff", 0.4f);
                signMat.SetFloat("_Cull", 0f); signMat.SetColor("_BaseColor", new Color(0.08f, 0.08f, 0.1f));
                Font.textureRebuilt += OnFontRebuilt;
            }
            var go = new GameObject("Sign " + s); go.transform.SetParent(root, false); go.transform.SetPositionAndRotation(at, rot);
            var t = go.AddComponent<TextMesh>(); t.text = s; t.font = font; t.fontSize = 64; t.characterSize = heightM / 6.4f;
            t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center; t.color = Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = signMat;
            signMat.SetTexture("_BaseMap", font.material.mainTexture);
        }
        void OnFontRebuilt(Font f) { if (f == font && signMat) signMat.SetTexture("_BaseMap", f.material.mainTexture); }
        void OnDestroy() { Font.textureRebuilt -= OnFontRebuilt; }

        public void GoToLane(int k)
        {
            Lane = Mathf.Clamp(k, 0, Course.Lanes.Count - 1);
            Player.Place(Course.Start(Lane), 0f); Camera.ResetView(0f);
            if (Body) Body.ResetStamina();
        }

        // once MoveRig has bound the player: its rules read the Play copy, and the stop time goes around them
        void Hook()
        {
            if (Body) return;
            if (!Rig) Rig = FindAnyObjectByType<MoveRig>();
            if (!Rig || !Rig.Ready || !Rig.PlayerBody) return;
            Body = Rig.PlayerBody; Body.Settings = MoveCopy; Body.Spec = MoveCopy.player; Body.ResetStamina();
            rules = new WalkPlayRules { Inner = Body, Feel = Feel }; Player.Rules = rules;
            Sound.Body = Body; Sound.Prints = Rig.Prints;
            Tune = gameObject.AddComponent<WalkPlayTune>(); Tune.Host = this;
            Tune.Build(MoveCopy, Player.Settings, Camera.Settings, Anim && Anim.Body ? Anim.Settings : null, Feel);
            Debug.Log($"WALKPLAY hooked: {Tune.All.Count} sliders, {Tune.Said}");
        }

        void Update()
        {
            if (!Ready) return;
            if (!Tune && (!Anim || Anim.Body || !Anim.enabled)) Hook(); // the body first: the sliders take its Play copy of AnimSettings
            if (Body && Player.Rules != rules) Player.Rules = rules;
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.backquoteKey.wasPressedThisFrame && Tune) SetPanel(!Tune.Open);
                if (Input.enabled || (Tune && Tune.Open))
                {
                    for (int n = 1; n <= 9; n++) if (kb[Key.Digit1 + (n - 1)].wasPressedThisFrame) GoToLane(n - 1);
                    if (kb.digit0Key.wasPressedThisFrame) GoToLane(9);
                    if (kb.homeKey.wasPressedThisFrame) GoToLane(Lane);
                    if (kb.lKey.wasPressedThisFrame) Feel.loadKg = Feel.loadKg < 10f ? 20f : Feel.loadKg < 30f ? 35f : 0f;
                    if (kb.tabKey.wasPressedThisFrame) ShowReadout = !ShowReadout;
                }
            }
            var p = Player.transform.position; float dt = Time.time - lastT;
            if (dt > 0f && lastT > 0f) { float a = 1f - Mathf.Exp(-dt / 0.4f), d = Vector3.Distance(p, lastP); if (d < 3f) GroundSpeed = Mathf.Lerp(GroundSpeed, d / dt, a); }
            lastP = p; lastT = Time.time;
        }

        public void SetPanel(bool open)
        {
            Tune.Open = open; Input.enabled = !open;
            if (open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; Player.Move = Vector2.zero; Player.Sprint = false; }
        }

        public string State => Body == null ? "-" : Body.Sliding ? "slide" : Body.Refused ? "refused" : Body.Hands ? "hands" : Body.Scramble ? "scramble" : Body.Exhausted ? "walk (exhausted)" : Body.Sprinting ? "run" : Player.Speed > 0.1f ? "walk" : "stand";
        public string Readout()
        {
            if (!Body) return "binding...";
            var p = Player.transform.position; float max = MoveCopy.stamina.max;
            return $"speed <b>{GroundSpeed:0.00} m/s</b> (rules top {Body.SpeedShare * Body.Spec.walkSpeed * MoveCopy.climb.walkSpeedMul:0.00})   loose under foot <b>{Body.Loose * 100f:0} cm</b>, packed {Body.Packed * 100f:0} cm   slope <b>{Body.SlopeDeg:+0;-0;0}°</b> (fall line {Body.FallDeg:0}°)   stamina <b>{Body.Stamina:0}/{max:0}</b>   {State}" +
                   $"\nsnow x{Body.SnowShare:0.00}  load x{Body.LoadShare:0.00} ({Player.CarriedKg:0} kg)   step: {Sound.LastStep} ({Sound.Steps})   breath: {Sound.LastBreath}   lane {Lane + 1}: {Course.Lanes[Course.LaneOf(p.x)].Big} {Course.Lanes[Course.LaneOf(p.x)].Small}";
        }

        void OnGUI()
        {
            if (!Ready) return;
            GUI.color = Color.white;
            string help = "WALK-PLAY   ` sliders   1-9, 0 lanes   Home lane start   L carry 0/20/35 kg   Tab readout   WASD Shift mouse";
            GUI.Box(new Rect(10, 10, 760, ShowReadout && !(Tune && Tune.Open) ? 84 : 26), GUIContent.none);
            GUI.Label(new Rect(16, 13, 750, 22), help);
            if (ShowReadout && !(Tune && Tune.Open)) GUI.Label(new Rect(16, 33, 750, 60), Readout(), new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true });
        }
    }
}
