using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Rig;
using UnityEngine;

namespace GE.Survival.Playground
{
    // PLAY-1: the ground host of Survival_Playground. Makes the look and the bench ground; the player (camera, walker, keys, body,
    // climbs) is the one PlayerRig (ONE-1 sha 2), built from the one PlayerRigSettings asset. MoveRig (one-scene mode, the game's
    // MoveSettings) puts the game's move rules on the walker untouched.
    // Readout (top left): slope under the feet, speed along the ground, climb rate, stamina, state.
    // Keys: WASD/Shift/mouse as the game; 1..9, 0 jump to a lane foot (next/prev lane with ] and [); Home = overview start.
    public sealed class PlaygroundHost : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings;
        [SerializeField] MoveSettings move; // only for its review look (the bright daylight the move bench uses), when reviewLightOnStart
        [SerializeField] MixSettings mix;        // ANIM-2: the player's body (the Mixamo set) and its climbs
        [SerializeField] PlaygroundPatch patch;  // ANIM-2: the baked square of generated land
        /// <summary>ONE-1 sha 2: the one player. What follows (Mix, Climber, Player, Camera, Input) is read from it</summary>
        public PlayerRig Rig { get; private set; }
        public MixBody Mix => Rig ? Rig.Mix : null; public MixClimber Climber => Rig ? Rig.Climber : null; public MixSettings MixCopy => Rig ? Rig.MixCopy : null;
        public float PatchWalk, PatchHands, PatchRefused;
#if UNITY_EDITOR
        public void EditorSet(ValleySettings s, MoveSettings m) { settings = s; move = m; }
        public void EditorSetClimb(MixSettings x, PlaygroundPatch p) { mix = x; patch = p; }
#endif
        LookSettings Look => move && move.reviewLightOnStart && move.reviewLook != null ? move.reviewLook : settings.look;
        public ValleySettings Settings => settings;
        public PlaygroundCourse Course { get; private set; }
        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player => Rig ? Rig.Player : null;
        public FollowCamera Camera => Rig ? Rig.Cam : null;
        public WalkerInput Input => Rig ? Rig.Input : null;
        public Vector3 StartPoint { get; private set; }
        public bool Ready { get; private set; }
        event System.Action IGroundHost.WindowMoved { add { } remove { } }
        LookSettings IGroundHost.Look => settings ? Look : null;
        Material IGroundHost.GroundMaterial => settings ? settings.groundMaterial : null;

        public MoveBody Body => Player ? Player.GetComponent<MoveBody>() : null;
        public int LaneAt { get; private set; }
        public float ClimbRate { get; private set; }   // m/min, smoothed
        public float GroundSpeed { get; private set; } // m/s along the ground (3D), smoothed
        public bool ShowReadout = true;
        /// <summary>PLAY-INV-1: the number keys are the pack's bar; they jump to the lanes only while the test panel is open</summary>
        [System.NonSerialized] public bool DigitsTaken;
        /// <summary>ONE-1 sha 3: the world's rigs stand here: 1 to 0 are the item bar's, G throws, C strikes a match; the lane keys need the readout (backquote)</summary>
        [System.NonSerialized] public bool WorldKeys;
        float lastY, lastT; Vector3 lastP;

        void Awake()
        {
            if (!settings) { Debug.LogError("PlaygroundHost: no ValleySettings asset"); enabled = false; return; }
            var rs = PlayerRigSettings.Load();
            if (!rs) { Debug.LogError("PlaygroundHost: no PlayerRigSettings asset (menu Survival > Player Rig)"); enabled = false; return; }
            if (mix && mix != rs.mix) Debug.LogError("PlaygroundHost: the scene names another body than the player's settings; the player's settings are used");
            Rig = GE.Survival.Loop.WorldPlayer.Build(gameObject, this, rs, 1500f); // ONE-PLAYGROUND-1 piece 1: the world's body maker
            var look = new GameObject("Look").AddComponent<SurvivalLook>(); look.transform.SetParent(transform, false);
            look.Settings = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(Look)); look.Cam = Rig.Cam.Cam; look.Sun = SurvivalLook.MakeSun(look.transform); look.Apply();

            float t0 = Time.realtimeSinceStartup;
            Course = new PlaygroundCourse { Patch = patch }; Ground = Course.Build();
            var root = new GameObject("World").transform; root.SetParent(transform, false);
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>(); Chunks.transform.SetParent(root, false);
            Chunks.Build(Ground, settings.generation.chunkSize, Look, settings.groundMaterial);
            Signs(root);
            PlaygroundYard.Build(root, (s, at, rot, h) => Text(root, s, at, rot, h));
            { int gl = Course.Lanes.FindIndex(l => l.Name == FirstLane); if (gl >= 0) PlaygroundYard.Gaps(root, Course.Lanes[gl].X, (x, z) => Course.Data.SurfaceHeight(x, z), (s, at, rot, h) => Text(root, s, at, rot, h)); }
            Fence(root);
            signMat.SetTexture("_BaseMap", font.material.mainTexture);
            Rig.World(Ground, (x, z) => Ground.SurfaceHeight(x, z), (x, z) => Ground.FirmHeight(x, z));
            StartPoint = PlaygroundYard.Start; // ANIM-2: he starts in the climb yard (Home / 1-9 still go to the lanes; C comes back here)
            Player.Place(StartPoint, 0f); Camera.ResetView(0f);
            // CLIMB-2: Play begins at the foot of a rock slope, where walking forward shows the climbing (C still goes to the yard)
            int first = Course.Lanes.FindIndex(l => l.Name == FirstLane);
            if (first >= 0) { LaneAt = first; LaneT = Time.time; Rig.Enter(Course.At(Course.Lanes[first], -3f), 0f); }
            else Rig.Enter(StartPoint, 0f);
            var cr = move ? move.climb : null; if (cr != null) Course.PatchShares(cr.handsFromDeg, cr.handsToDeg, out PatchWalk, out PatchHands, out PatchRefused);
            Debug.Log($"PLAY yard: {PlaygroundYard.Blocks.Count} blocks, {PlaygroundYard.Shapes.Count} real-shape places, missing: {(PlaygroundYard.Missing.Count == 0 ? "nothing" : string.Join("; ", PlaygroundYard.Missing))}; generated land {(patch ? patch.note : "not baked")}: walk {PatchWalk:P0}, hands {PatchHands:P0}, refused {PatchRefused:P0}");
            Ready = true;
            Debug.Log($"PLAY ground {Ground.Nx}x{Ground.Nz} points, {Course.Lanes.Count} lanes, built in {(Time.realtimeSinceStartup - t0) * 1000f:0} ms");
        }

        // big angle numbers and the ground name: a sign over each lane foot, and the number painted flat on the run-up.
        // Legacy TextMesh's own font material does not draw in URP: the glyphs go through a URP Unlit material, alpha-clipped
        Material signMat; Font font;
        void Signs(Transform root)
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            signMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "PlaygroundSign" };
            signMat.SetFloat("_AlphaClip", 1f); signMat.EnableKeyword("_ALPHATEST_ON"); signMat.SetFloat("_Cutoff", 0.4f);
            signMat.SetFloat("_Cull", 0f); signMat.SetColor("_BaseColor", new Color(0.08f, 0.08f, 0.1f));
            Font.textureRebuilt += OnFontRebuilt;
            foreach (var l in Course.Lanes)
            {
                string big = l.Ground == Footing.Ledge ? $"{l.LedgeM:0.#} m" : $"{l.Deg:0}°";
                string small = l.Ground == Footing.Ledge ? "ledge" : l.Ground == Footing.Deep ? $"deep {l.SnowM * 100f:0} cm" : l.LengthM > 30f ? $"packed {l.LengthM:0} m" : l.Ground switch
                { Footing.Packed => "packed", Footing.Rock => "rock", Footing.Ice => "ICE", _ => "scree" };
                Text(root, big, new Vector3(l.X, 4.6f, -3f), Quaternion.identity, 1.6f);
                Text(root, small, new Vector3(l.X, 3.3f, -3f), Quaternion.identity, 0.6f);
                Text(root, big, new Vector3(l.X, Ground.SurfaceHeight(l.X, -8f) + 0.03f, -8f), Quaternion.Euler(90f, 0f, 0f), 2.2f);
            }
            signMat.SetTexture("_BaseMap", font.material.mainTexture);
        }
        void OnFontRebuilt(Font f) { if (f == font && signMat) signMat.SetTexture("_BaseMap", f.material.mainTexture); }
        void OnDestroy() { Font.textureRebuilt -= OnFontRebuilt; }
        void Text(Transform root, string s, Vector3 at, Quaternion rot, float heightM)
        {
            var go = new GameObject("Sign " + s); go.transform.SetParent(root, false); go.transform.SetPositionAndRotation(at, rot);
            var t = go.AddComponent<TextMesh>(); t.text = s; t.font = font; t.fontSize = 64; t.characterSize = heightM / 6.4f;
            t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center; t.color = Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = signMat;
        }

        // ---------------- keys, readout numbers ----------------
        // CLIMB-2: the ground ends on all four sides (4 m behind the yard's start he walked off the world): a wall he cannot pass, 1 m inside each edge, and a low kerb to see it by
        public Rect Inside { get; private set; }
        void Fence(Transform root)
        {
            float maxEnd = 0f;
            foreach (var l in Course.Lanes) maxEnd = Mathf.Max(maxEnd, l.EndZ);
            float x0 = -PlaygroundCourse.Pitch + 1f, x1 = Course.Lanes.Count * PlaygroundCourse.Pitch - 1f;
            float z0 = PlaygroundYard.ZMin + 1f, z1 = maxEnd + 5f;
            Inside = Rect.MinMaxRect(x0, z0, x1, z1);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "playground kerb" };
            mat.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.22f));
            void Side(string n, float cx, float cz, float sx, float sz)
            {
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = "Edge wall " + n;
                wall.transform.SetParent(root, false);
                wall.transform.position = new Vector3(cx, 90f, cz);
                wall.transform.localScale = new Vector3(sx, 200f, sz);
                wall.GetComponent<Renderer>().enabled = false;
                var kerb = GameObject.CreatePrimitive(PrimitiveType.Cube);
                kerb.name = "Edge kerb " + n;
                kerb.transform.SetParent(root, false);
                kerb.transform.position = new Vector3(cx, 0.6f, cz);
                kerb.transform.localScale = new Vector3(sx, 1.2f, sz);
                Destroy(kerb.GetComponent<Collider>());
                kerb.GetComponent<Renderer>().sharedMaterial = mat;
            }
            float mx = (x0 + x1) * 0.5f, mz = (z0 + z1) * 0.5f;
            Side("south", mx, z0 - 0.5f, x1 - x0 + 2f, 1f);
            Side("north", mx, z1 + 0.5f, x1 - x0 + 2f, 1f);
            Side("west", x0 - 0.5f, mz, 1f, z1 - z0);
            Side("east", x1 + 0.5f, mz, 1f, z1 - z0);
        }

        // CLIMB-2: the number keys go to the rock slopes first (bare hands hold on rock; on packed snow he slides), packed snow on the last keys
        public const string FirstLane = "50 rock";
        public static readonly string[] NumberLanes = { "40 rock", "45 rock", "50 rock", "55 rock", "60 rock", "70 rock", "45 packed", "50 packed", "55 packed" };
        public float LaneT { get; private set; } = -99f;
        public void GoToLane(int k, float z = -8f)
        {
            k = Mathf.Clamp(k, 0, Course.Lanes.Count - 1); LaneAt = k; LaneT = Time.time;
            Player.Place(Course.At(Course.Lanes[k], z), 0f); Camera.ResetView(0f);
            var b = Body; if (b) b.ResetStamina();
        }

        public void GoTo(Vector3 p, float yaw = 0f) { Player.Place(p, yaw); Camera.ResetView(yaw); var b = Body; if (b) b.ResetStamina(); }

        void Update()
        {
            if (!Ready) return;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            // ONE-PLAYGROUND-1 piece 2: with the world's rigs in, the test panel and every test key are F12's (the world's one switch of the
            // test lines, OldHud.ShowTests, kept by the world's HUD): nothing but the one HUD on the screen until F12
            if (WorldKeys) ShowReadout = GE.Survival.Core.OldHud.ShowTests;
            if (kb != null && Input.enabled)
            {
                bool tests = ShowReadout || !WorldKeys; // with the world's rigs in the test keys need the readout
                if (tests && kb.rightBracketKey.wasPressedThisFrame) GoToLane(LaneAt + 1);
                if (tests && kb.leftBracketKey.wasPressedThisFrame) GoToLane(LaneAt - 1);
                if (tests && kb.homeKey.wasPressedThisFrame) GoToLane(0);
                if (!WorldKeys && kb.cKey.wasPressedThisFrame && !(Mix && Mix.Climbing)) GoTo(StartPoint);
                bool lanes = !WorldKeys && (ShowReadout || !DigitsTaken); // with the world's rigs in C strikes a match and 1-0 are the bar: lanes by [ ] and Home
                for (int n = 1; lanes && n <= 9; n++)
                {
                    if (!kb[UnityEngine.InputSystem.Key.Digit1 + (n - 1)].wasPressedThisFrame) continue;
                    int to = Course.Lanes.FindIndex(l => l.Name == NumberLanes[n - 1]);
                    if (to >= 0) GoToLane(to, -3f);
                }
                if (tests && kb.gKey.wasPressedThisFrame && Body) Body.Snowshoes = !Body.Snowshoes; // PLAY-1: snowshoes test key
            if (lanes && kb.digit0Key.wasPressedThisFrame) GoToLane(Course.Lanes.Count - PlaygroundCourse.LongAngles.Length);
                // PLAY-INV-1 (Lead 12-23): Tab is the pack, as in the game; the test panel has the key it has on the animation bench
                if (!WorldKeys && kb.backquoteKey.wasPressedThisFrame) ShowReadout = !ShowReadout; // with the world's rigs in: F12
            }
            var p = Player.transform.position; float dt = Time.time - lastT;
            if (dt > 0f && lastT > 0f)
            {
                float a = 1f - Mathf.Exp(-dt / 0.6f), dist = (p - lastP).magnitude;
                if (dist < 3f) { ClimbRate = Mathf.Lerp(ClimbRate, (p.y - lastY) / dt * 60f, a); GroundSpeed = Mathf.Lerp(GroundSpeed, dist / dt, a); }
            }
            lastY = p.y; lastP = p; lastT = Time.time;
        }

        public string State(MoveBody b) => b == null ? "-" : b.Sliding ? "slide" : b.Refused ? "refused" : b.Hands ? "hands" : b.Scramble ? "scramble" : b.Exhausted ? "walk (exhausted)" : b.Sprinting ? "run" : "walk";

        void OnGUI()
        {
            var b = Body; if (!ShowReadout || !Ready || b == null) return;
            GUI.color = Color.white; GUI.Box(new Rect(10, 10, 400, 204), GUIContent.none);
            float y = 14; void Line(string s) { GUI.Label(new Rect(18, y, 390, 20), s); y += 18; }
            var l = Course.Lanes[Mathf.Clamp(Mathf.RoundToInt(Player.transform.position.x / PlaygroundCourse.Pitch), 0, Course.Lanes.Count - 1)];
            Line($"lane {l.Name}   ({PlaygroundCourse.GroundName(l)})");
            Line($"slope under the feet {b.FallDeg:0} deg   along the way {b.SlopeDeg:0} deg");
            Line($"speed along the ground {GroundSpeed:0.00} m/s");
            Line($"climb rate {ClimbRate:0} m/min");
            Line($"stamina {b.Stamina:0} / {b.Top:0}{(b.Exhausted ? "  EXHAUSTED" : "")}");
            Line($"state {State(b).ToUpperInvariant()}");
            if (move)
            {
                var c = move.climb;
                Line($"climb: free under {c.freeDeg:0} deg, full cost {c.staminaPerMetreUp:0.00}/m up from {c.fullCostDeg:0} deg");
                Line($"hands {c.handsFromDeg:0}-{c.handsToDeg:0} deg (x{c.handsStaminaMul:0.#} cost)   walk x{c.walkSpeedMul:0.00}");
                Line(b == null || !b.Snowshoes ? $"snowshoes OFF (G)" : $"snowshoes ON (G): snow depth x{c.snowshoeDepthMul:0.##} up to {c.snowshoeSlopeMaxDeg:0} deg" + (b.SnowshoesHelp ? "" : "  - too steep, no help"));
            }
            Line("] [ next/prev lane   1-6 rock 40-70   7-9 packed 45-55   0 long slopes   G snowshoes   ` hide");
            if (Climber)
            {
                GUI.Box(new Rect(10, 220, 620, 84), GUIContent.none); y = 224;
                Line("CLIMB YARD (C): Space climbs up or down what is in front of him. S lets go, a move key cuts the end short.");
                Line(Climber.WorldNote == "" ? "-" : Climber.WorldNote);
                Line($"slope here {Climber.SlopeDeg:0} deg   hands state {Climber.HandsW:P0}   generated land: walk {PatchWalk:P0}, hands {PatchHands:P0}, refused {PatchRefused:P0}");
                if (PlaygroundYard.Missing.Count > 0) Line("not in the project yet: " + string.Join("; ", PlaygroundYard.Missing));
                if ((Climber.HandsW > 0.02f || b.Hands) && !(Mix && Mix.HandsLayer))
                {
                    var st = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; GUI.color = new Color(1f, 0.75f, 0.2f);
                    GUI.Label(new Rect(0, Screen.height * 0.16f, Screen.width, 34), "HANDS POSE MISSING - the walk stands in for it (clips not in yet)", st); GUI.color = Color.white;
                }
            }
        }
    }
}
