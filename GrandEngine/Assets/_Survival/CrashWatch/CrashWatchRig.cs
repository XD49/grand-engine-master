using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GE.Survival.CrashWatch
{
    // WORLD-CW-1 (Lead 12-20): a first crash site at the world spawn and a first Watcher on the highest mountain the
    // generator makes, in the one world. ONE switch (CrashWatchSettings.on, or -crashWatch on the command line, or ForceOn
    // from a probe). Off: Attach returns before anything is made - the world is as before.
    // A scale test: grey-box models (LD CrashSite_v02, Art Watcher_v04), no gaze, no head turn, no gameplay.
    [DefaultExecutionOrder(7000)]
    public sealed partial class CrashWatchRig : MonoBehaviour
    {
        public static bool ProbeKeepBank; public static bool ProbeHearthOff; /* a probe (the fire-alone night): the hull fire's wood is carried into the open, so the rule that holds it where it lies in the hull must let go (it pulled the wood back 58 m every step: the Checker's find, 12-25) */
        public static bool ForceOn;                 // a probe's switch (the asset on disk stays off)
        public static bool ProbeClearAir;            // a probe: a truly clear day (the land's own fog pushed out past the far clip)
        public static float ShowOverride = -1f;     // a probe: the body's show share, whatever the hour (-1 = the settings)
        public static CrashWatchRig I { get; private set; }
        static bool hooked;
        static int AskSeed(TerrainOne t) { var s = I ? I.S : Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); return SwitchedOn(s) ? SeedFor(s, t.Land12kOn, t.Seed) : t.Seed; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { TerrainOne.SeedAsk = AskSeed; hooked = false; I = null; BanksRemoved = 0; NanCaught = 0; /* 12-25: these two counted on through a second Play and a restart, so the rock bank was looked for only every 30th frame there */ }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (!hooked) { hooked = true; SceneManager.sceneLoaded += (s, m) => Attach(); }
            Attach();
        }
        public static float DayStartHour = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwNoon") >= 0 ? 12f : 0f; /* Lead 12-25: the sleeper world starts at the crash's own 20:00; noon is for tests (the menu tick, or -cwNoon on a gate's command line) */ bool dayStartDone;
        public static bool PlayOn;                  // WORLD-CW-4: on for one Play only (the editor menu 'Play the Watcher walk'); the asset on disk stays off
        public static bool SwitchedOn(CrashWatchSettings s) => ForceOn || PlayOn || (s && s.on) || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-crashWatch") >= 0;
        static void Attach()
        {
            var s = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings");
            if (!SwitchedOn(s)) return; // OFF: nothing is made
            if (I) return;
            var t = FindAnyObjectByType<TerrainOne>(); if (!t) return;
            if (!s) s = ScriptableObject.CreateInstance<CrashWatchSettings>();
            var go = new GameObject("CrashWatch (WORLD-CW-1)"); var r = go.AddComponent<CrashWatchRig>(); r.Defaults = s; r.S = Instantiate(s); r.S.name = "CrashWatchSettings (Play copy)"; r.T = t; I = r; CrashWatchSheet.Begin(r); /* SHEET-LOAD-1: the balance sheet's numbers, before anything copies them */ go.AddComponent<CrashWatchPanel>().R = r; go.AddComponent<CrashWatchDeath>(); // the sliders change the Play copy only
            Debug.Log("CW: the switch is ON - crash site + Watcher (WORLD-CW-1)");
        }

        public CrashWatchSettings S, Defaults; public TerrainOne T;
        // ---- WORLD-CW-4: the look check (the panel's calls) ----
        public static readonly float[] SpotsM = { -1f, 2000f, 820f, 300f }; public static readonly string[] SpotNames = { "crash site", "2 km", "820 m", "300 m" };
        public int SpotNow { get; private set; }
        public Vector3 SpotAt(int i)
        {
            if (i <= 0 || SpotsM[i] < 0f) return SpawnAt;
            var back = Flat(SpawnAt - SeatAt).normalized; var at = SeatAt + back * SpotsM[i]; at.y = T.Gen.Height(at.x, at.z); return at;
        }
        // put him at a spot, facing the Watcher (0 the crash site, 1 2 km, 2 820 m, 3 300 m from its seat, on the line to the crash site)
        public void Jump(int i)
        {
            if (!Built || !one || one.Move == null || !T || !T.Player) return; i = ((i % SpotsM.Length) + SpotsM.Length) % SpotsM.Length; SpotNow = i;
            if (jumpCo != null) StopCoroutine(jumpCo); jumpCo = StartCoroutine(JumpTo(SpotAt(i)));
        }
        // ---- WORLD-CW-9 (director's play: the jump dropped him from high above and the fall killed him) ----
        // The old jump put his feet on the ground data's height at the target BEFORE the ground window had moved there (the old
        // window's edge height), so he fell from that to the real ground. Now: he is held at the generator's own height there (no
        // gravity, no walking) until the window has moved and the ground under the spot stands still, then his feet are put on it.
        // No fall counts while he is held and for JumpGraceS after (the fall tracker is cleared every frame).
        public const float JumpGraceS = 2f, JumpHoldMaxS = 8f;
        public bool Jumping { get; private set; }             // held, waiting for the ground
        public int JumpsDone { get; private set; }
        public float JumpGraceUntil { get; private set; } = -1f;
        public string LastJumpLine { get; private set; } = "";
        public bool FallTrackerFound => fallTopF != null && fallGroundF != null;
        Coroutine jumpCo; Core.Walker heldW; Move.MoveBody jumpBody;
        static readonly System.Reflection.FieldInfo fallTopF = typeof(Move.MoveBody).GetField("fallTop", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance),
            fallGroundF = typeof(Move.MoveBody).GetField("fallGround", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        // nothing stands over the spot (a rock, a tree, the hull): a ray from 30 m up reaches the ground's own surface
        bool SpotClear(Core.Walker w, Vector3 at, float ground)
        {
            float top = Mathf.Max(ground, T.Ground != null ? T.Ground.SurfaceHeight(at.x, at.z) : ground) + 0.45f;
            foreach (var h in Physics.RaycastAll(new Vector3(at.x, top + 30f, at.z), Vector3.down, 30f, ~0, QueryTriggerInteraction.Ignore))
                if (!(h.collider is CharacterController) && h.collider.name != "body keep-out" && !h.collider.transform.IsChildOf(w.transform)) return false; // (his own body and the hold's keep-out capsule that follows him are not things)
            return true;
        }
        IEnumerator JumpTo(Vector3 at)
        {
            var w = T.Player; var f = Flat(SeatAt - at); float yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
            float oldWay = w.SupportHeight(at.x, at.z), gen = T.Gen.Height(at.x, at.z); // where the old jump put his feet; the land's own height there
            Jumping = true; heldW = w; w.enabled = false; // held: nothing walks him and nothing pulls him down
            var hold = new Vector3(at.x, gen + 0.05f, at.z); w.Teleport(hold, yaw); if (T.Camera) T.Camera.ResetView(yaw);
            float t0 = Time.unscaledTime, last = float.NaN, h = gen; int steady = 0, frames = 0; bool timedOut = false;
            while (true)
            {
                yield return null; frames++;
                if (!w) { Jumping = false; heldW = null; yield break; }
                w.transform.position = hold; // nothing may carry him off while he waits
                h = w.SupportHeight(at.x, at.z); steady = !float.IsNaN(last) && Mathf.Abs(h - last) < 0.005f ? steady + 1 : 0; last = h;
                // ready: the ground's height at the spot has stood still for 6 frames (the window moved in the first frame) and a ray
                // down finds the land's collider there (its chunk is drawn and baked)
                bool solid = Physics.Raycast(new Vector3(at.x, h + 6f, at.z), Vector3.down, out var hit, 12f, ~0, QueryTriggerInteraction.Ignore);
                if (frames >= 3 && steady >= 6 && solid) break;
                if (Time.unscaledTime - t0 > JumpHoldMaxS && frames >= 90) { timedOut = true; break; } // (both: one long frame is not a wait) // the walker's own floor still holds him at the ground's height
            }
            // not inside a rock, a tree or the hull: the nearest clear point on rings of 1.5 m around the spot
            var put = at; float moved = 0f;
            if (!SpotClear(w, at, h))
            {
                bool found = false;
                for (int ring = 1; ring <= 8 && !found; ring++) for (int k = 0; k < 12 && !found; k++)
                {
                    float a = k * Mathf.PI / 6f, r = ring * 1.5f; var c = new Vector3(at.x + Mathf.Sin(a) * r, 0f, at.z + Mathf.Cos(a) * r);
                    if (SpotClear(w, c, w.SupportHeight(c.x, c.z))) { put = c; moved = r; found = true; }
                }
            }
            w.enabled = true; one.Move.Place(put, yaw); if (T.Camera) T.Camera.Yaw = yaw; // feet on the ground there (+0.05 m), speed zero, the view behind him
            Jumping = false; heldW = null; JumpGraceUntil = Time.time + JumpGraceS; JumpsDone++; jumpCo = null; ClearFall();
            float feet = w.transform.position.y;
            LastJumpLine = $"held {frames} frames ({Time.unscaledTime - t0:0.00} s){(timedOut ? ", TIMED OUT waiting for the ground" : "")}; the land's own height {gen:0.00}, the ground under the spot {h:0.00}, feet put at {feet:0.00}; the old jump would have put his feet at {oldWay:0.00} ({oldWay - h:+0.00;-0.00} m against the ground){(moved > 0f ? $"; the spot was under something, moved {moved:0.0} m aside" : "")}";
            Debug.Log("CW jump: " + LastJumpLine);
        }
        // the fall tracker forgets (MoveBody's own fields; Move/ is not ours to edit, so by reflection: FallTrackerFound says it works)
        void ClearFall()
        {
            if (!jumpBody && T && T.Player) jumpBody = T.Player.GetComponent<Move.MoveBody>();
            if (!jumpBody || !FallTrackerFound) return;
            fallTopF.SetValue(jumpBody, float.NaN); fallGroundF.SetValue(jumpBody, float.NaN);
        }
        void JumpLate() { if (Jumping || Time.time < JumpGraceUntil) ClearFall(); }
        public bool ClearAirOn { get; private set; } int fogWas;
        // no fog at all by day, to compare (the game has no weather that does this): the day fog off and the land's own haze pushed out
        public void ClearAir(bool on)
        {
            if (on == ClearAirOn || !T) return; ClearAirOn = on;
            if (on) { fogWas = T.FogMode; T.SetFog(2); ProbeClearAir = true; } else { ProbeClearAir = false; T.SetFog(fogWas); }
        }
        void OnDestroy() { if (benchRig == this) benchRig = null; TmSay("at the end of this life"); if (sootFloorRoot) Destroy(sootFloorRoot); if (plates.Count > 0 || floorChunks.Count > 0) WoodFireRig.FloorOver = null; /* HULL-SOLID-1: the plate floor goes with the rig */ ZoneWindBack(); if (ClearAirOn) ProbeClearAir = false; DropHullWalls(); if (heldW) heldW.enabled = true; }
        public OneRig One => one; public WoodFireRig Fire => fire; // THAW-1 reads these
        OneRig one; NightScene ns; WoodFireRig fire;
        // THE WOOD CONTRACT (the Lead 12-28): the crash lays, moves, lights and takes wood through this one call (Fire/WoodAsk.cs) and writes into no piece itself; the gate CwProbe.WoodWrites counts the places that do (0)
        WoodAsks asks; WoodFireRig asksOf; WoodPiece Wood(in WoodAsk k) { if (asks == null || asksOf != fire) { var f = fire; asksOf = f; asks = new WoodAsks(() => f.W, f.PlaceAt, (p, settle) => f.Bodies?.Put(p, settle), f.PlacedAt, f.CaughtAfter); } return asks.Ask(k); }
        WoodFire laidW; int laidRestarts = -1; Vector3 pinAt; int pinSeed = int.MinValue;

        // ---- facts for the probe ----
        public readonly Dictionary<string, float> HullTiltDeg = new Dictionary<string, float>(), HullSlopeDeg = new Dictionary<string, float>(); // how far each hull leans with the ground
        public bool Built { get; private set; }             // the Watcher is seated
        public bool CrashLaid { get; private set; }
        public string StartFace { get; private set; } = "-";  // the clock's face as the start was laid
        public Vector3 SpawnAt { get; private set; }
        public Vector3 PeakAt { get; private set; }         // the highest ground within the search radius
        public float PeakAbove => PeakAt.y - SpawnAt.y;
        public float PeakDist => Flat(PeakAt - SpawnAt).magnitude;
        public Vector3 SeatAt { get; private set; }         // the ground under its seat
        public float SeatDropGot { get; private set; }      // how far below the peak the seat came to lie, m
        public float SeatDropWanted { get; private set; }
        public Vector3 EyeAt { get; private set; }
        public float HeadTopY { get; private set; }
        public Vector3 MidAt { get; private set; }          // the middle of the figure (a look-at point)
        public float FigureH { get; private set; }
        public float CrashYaw { get; private set; } static readonly Dictionary<(int, int, int), float> yawLaid = new Dictionary<(int, int, int), float>(); public static int YawKept { get; private set; } // lays that took the first lay's turn
        /// <summary>a new Play is a fresh first lay (the Checker 12-25: the editor keeps statics between Plays). NOT called by the restart inside a Play</summary>
        public static void ForgetLays() { yawLaid.Clear(); hullLaid.Clear(); YawKept = 0; HullKept = 0; }
        (int, int, int) LayKey => (T.Seed, Mathf.RoundToInt(SpawnAt.x * 10f), Mathf.RoundToInt(SpawnAt.z * 10f));
        // the same for his hull place, the hull fire and the wood pile: they are picked by the ground and the things as they lie, so a later start in the same Play picked others (seed 7: the pile 5.4 m off, his place 2.6 m)
        static readonly Dictionary<(int, int, int), (Vector3 body, Vector3 fire, string part, Vector3 pile, float turn)> hullLaid = new Dictionary<(int, int, int), (Vector3, Vector3, string, Vector3, float)>(); public static int HullKept { get; private set; }
        public Vector2 CrashGround { get; private set; }    // lowest / highest ground under the site's points, about the spawn, m
        public float CrashSteepest { get; private set; }
        public readonly List<Vector3> FirePoints = new List<Vector3>();   // the fires as laid (the plan's, or the model's with planFires off)
        public readonly List<string> FireNames = new List<string>();
        public string FireName(int i) => i >= 0 && i < FireNames.Count ? FireNames[i] : "F" + (i + 1); public int FireIndex(string name) => FireNames.IndexOf(name);
        public Vector3 HullMid { get; private set; }
        public int FarTris { get; private set; }
        public string ModelNote = "";

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        float G(float x, float z) => T.Ground.SurfaceHeight(x, z);

        void OnEnable() { RenderPipelineManager.beginCameraRendering += OnCam; }
        void OnDisable() { if (fire && fire.LandsOn == LandsOnFire) fire.LandsOn = null; catchWait.Clear(); RenderPipelineManager.beginCameraRendering -= OnCam; if (I == this) I = null; }

        // SLEEPER-FIX-1 (director 12-24: "it felt off, you can remove it"): the camp's rock bank upwind of the start fire (WIND-1, a row of grey domes by the hull)
        // does not stand in the crash world. Taken out here, the camp's own code is not touched: its pieces leave the snow rig's shelter walls and the bank is switched off
        GE.Survival.Camp.WindShelter bankWs; public static int BanksRemoved { get; private set; }
        // the old PULL-1 test's boulder maze (Camp/Expedition.Maze: boulders set by hand, members 970000 and up) does not ask where the wreck lies
        public int MazeRemoved { get; private set; } GE.Survival.Items.ItemsRig mazeItems; public static bool ProbeKeepMaze;
        void MazeOffTick()
        {
            if (ProbeKeepMaze || !S.startMazeOff) return; if (MazeRemoved > 0 && Time.frameCount % 30 != 0) return;
            if (!mazeItems) { mazeItems = FindAnyObjectByType<GE.Survival.Items.ItemsRig>(); if (!mazeItems) return; }
            int n = 0; Vector3 at = default;
            foreach (var t in mazeItems.ByHand)
            {
                if (!t || !t.gameObject.activeSelf || t.Id != "boulder" || t.Member < 970000 || t.Member >= 970100) continue;
                foreach (var c in t.GetComponentsInChildren<Collider>(true)) { one.Snow.ExtraWalls.Remove(c); one.Snow.ExtraShare.Remove(c); }
                t.gameObject.SetActive(false); n++; at += t.transform.position;
            }
            if (n == 0) return; MazeRemoved += n; at /= n;
            Debug.Log($"CW crash: the old test's boulder maze is taken out (CrashWatchSettings.startMazeOff), {n} boulders round ({at.x:0}, {at.z:0}), in frame {Time.frameCount}, {Time.timeSinceLevelLoad:0.00} s after the scene loaded");
        }
        void BankOffTick()
        { if (ProbeKeepBank) return; /* a probe: the night with the bank standing, to compare */
            if (!S.startBankOff) return; if (!bankWs) { if (BanksRemoved > 0 && Time.frameCount % 30 != 0) return; bankWs = FindAnyObjectByType<GE.Survival.Camp.WindShelter>(); if (!bankWs) return; } // Lead 12-25: looked for every frame (and again before the frame is drawn) until the first one is out, so it never stands in view
            var b = bankWs.Bank; if (!b || !b.gameObject.activeSelf) return;
            foreach (var c in b.GetComponentsInChildren<Collider>(true)) { one.Snow.ExtraWalls.Remove(c); one.Snow.ExtraShare.Remove(c); }
            b.gameObject.SetActive(false); BanksRemoved++; Debug.Log($"CW crash: the camp's rock bank by the start fire is taken out (CrashWatchSettings.startBankOff), {b.childCount} pieces at ({b.position.x:0}, {b.position.z:0}), in frame {Time.frameCount}, {Time.timeSinceLevelLoad:0.00} s after the scene loaded");
        }
        public static readonly int[] BadCrashSeeds = { 8, 12, 20, 21, 25, 26, 30, 35, 38, 40 }; public static int SeedRefused { get; private set; }
        /// <summary>The seed the land is to be made from: a listed seed becomes seed 1 while the crash stands on its old fixed point (rebuild off, today's land). Says so in one plain line. Asked before the land is built (TerrainOne.SeedAsk), and once more by the rig</summary>
        public static int SeedFor(CrashWatchSettings s, bool land12k, int seed)
        {
            if (RebuildOn(s, land12k) || System.Array.IndexOf(BadCrashSeeds, seed) < 0) return seed; /* the rebuild finds its own dry place per seed: the list is about the old fixed point only */
            SeedRefused = seed; Debug.LogWarning($"CW crash: seed {seed} refused, using seed 1 (the old crash point there is open water or a steep slope)"); return 1;
        }
        void Update()
        {
            if (PlayOn && !firstAsked) { firstAsked = true; CrashWatchRestart.FirstStart(); } // the Lead 12-25: the first start of a Play is black until the world is ready, as after a death
            if (!one) one = FindAnyObjectByType<OneRig>(); if (!ns) ns = FindAnyObjectByType<NightScene>(); if (!fire) fire = FindAnyObjectByType<WoodFireRig>();
            if (!T || !T.Ready || !one || !one.Ready || !ns || !ns.Done || !fire || !fire.Ready || fire.W == null) return;
            // Lead 12-24 (the Level Designer's fault list): the crash is the fixed point on every seed, and on these ten it is open water or a 22 to 38 degree slope. Until a crash place per seed is in (LD-CRASH-PLACE-1) such a seed is refused: the world is seed 1
            { int sd = SeedFor(S, T.Land12kOn, T.Seed); if (sd != T.Seed) { T.NewSeed(sd); return; } } // the safety net: a land made without the early question
            // the night scene laid its start (first frame, a restart, a new seed): lay mine over it
            if (laidW != fire.W || laidRestarts != ns.Restarts) { laidW = fire.W; laidRestarts = ns.Restarts; LayStart(); dayStartDone = false; /* SLEEPER-FIX-1: a new start (Alt+R, a new seed) lays 20:00 again, so the noon switch is applied again */ }
            // Lead 12-24 (the director's first play): the start line begins by day. The decided first night (the hull with a fed fire) is not in this play: at 20:00 the walk to the sleeper freezes him 190 m out. Once per start (SLEEPER-FIX-1: also after Alt+R), live switch DayStartHour (0 = the 20:00 wake as before)
            if (PlayOn && DayStartHour > 0f && !dayStartDone && one.Clock != null && one.DaySettings) { dayStartDone = true; one.Clock.Set(HourToT(one.DaySettings.clock, DayStartHour)); Debug.Log($"CW crash: the start line begins by day, the clock set to {one.Clock.Face} (CrashWatchRig.DayStartHour {DayStartHour:0.#})"); }
            if (S.watcherOn && builtFor != T.Gen && !building) StartCoroutine(BuildWatcher());
            CrashWatchSleepers.Tick(this); CrashWatchThaw.Tick(this); CrashWatchRocks.Tick(this); CrashWatchRocks.Late(this); // the cover rocks need the crash laid and the Watcher's eye placed
            if (fire && !GE.Survival.Core.OldHud.Tests && fire.SayNow.StartsWith("(test caption)")) { TestCaptionsOff++; fire.Say("", 0f); } // the office 12-25: the night scene's test caption stood on the player's screen (FireScene/Night/NightScene.cs 116 says it at every lay)
            { float fd = Time.unscaledDeltaTime; frameSum += fd; frameN++; if (fd > frameWorst) frameWorst = fd; CrashWatchRestart.LongFrame(fd); }
            FlakeRoofTick(); HullNightTick(); GapsLateTick(); AxeTick(); HullWoodTick(); FireLogTick(); TreeZoneTick(); FireHourTick(); FeedTick(); BankOffTick(); MazeOffTick();
            if (Built && (!Mathf.Approximately(seatedH, S.heightM) || seatedArt != S.artSeat || !Mathf.Approximately(seatedDrop, S.seatDrop))) Seat();
        }

        // ================= the start: 20:00, the wreck, the fires =================
        Transform crashRoot; readonly List<WoodPiece> myWood = new List<WoodPiece>(); public IReadOnlyList<WoodPiece> MyWood => myWood;
        public Transform CrashRoot => crashRoot;
        // for the probe's stills: a spot on a soot lane under open sky, and a spot on top of a drift bank, both near the hull fire
        public bool SootPoint(out Vector3 at)
        {
            at = Vector3.zero; float best = 1e9f; foreach (var (b, _, _, st, _) in topMeshes) { if (!st) continue; for (float z = Mathf.Floor(b.min.z); z <= b.max.z; z += 1f) for (float x = Mathf.Floor(b.min.x); x <= b.max.x; x += 1f) { float d = 1e9f; for (int fi = 0; fi < FirePoints.Count && fi < FireWood.Count; fi++) if (FireWood[fi].Count > 0) d = Mathf.Min(d, Flat(FirePoints[fi] - new Vector3(x, 0f, z)).magnitude); if (d < 2.2f || d > 7f || d >= best || !OpenSky(x, z)) continue; float f = FloorTop(x, z) - G(x, z); if (f < 0.005f || f > 0.08f) continue; best = d; at = new Vector3(x, G(x, z), z); } }
            return best < 1e8f;
        }
        public bool BankPoint(out Vector3 at)
        {
            at = Vector3.zero; float best = 1e9f; if (!crashRoot) return false;
            foreach (var c in crashRoot.GetComponentsInChildren<Collider>()) { if (!WalkBank(c) || c.isTrigger) continue; var m = c.bounds.center; float d = Flat(m - HullFireAt).magnitude; for (int fi = 0; fi < FirePoints.Count && fi < FireWood.Count; fi++) if (FireWood[fi].Count > 0) d = Mathf.Min(d, Flat(FirePoints[fi] - m).magnitude); if (d < 2f || d > 9f || d >= best) continue; if (c.Raycast(new Ray(new Vector3(m.x, c.bounds.max.y + 2f, m.z), Vector3.down), out var h, 10f) && h.point.y - G(m.x, m.z) > 0.25f) { best = d; at = h.point; } }
            return best < 1e8f;
        }
        public readonly List<List<WoodPiece>> FireWood = new List<List<WoodPiece>>();   // each fire's own pieces (the probe's hour-by-hour read)
        public readonly List<Collider> HullWalls = new List<Collider>();               // WORLD-CW-6: the hull in the wind-shelter rays
        void DropHullWalls() { if (one && one.Snow) foreach (var c in HullWalls) { one.Snow.ExtraWalls.Remove(c); one.Snow.ExtraShare.Remove(c); } HullWalls.Clear(); }
        public static float HourToT(DayClockSettings c, float hour)
        {
            hour = Mathf.Repeat(hour, 24f); float day = DayClock.DayS(c), night = DayClock.NightS(c);
            return hour >= 7f && hour < 19f ? (hour - 7f) / 12f * day : day + Mathf.Repeat(hour - 19f, 24f) / 12f * night;
        }
        readonly Dictionary<string, (double ms, int n)> tm = new Dictionary<string, (double ms, int n)>();
        void TmAdd(string k, System.Diagnostics.Stopwatch w) { tm.TryGetValue(k, out var v); tm[k] = (v.ms + w.Elapsed.TotalMilliseconds, v.n + 1); }
        public void TmSay(string when) { if (tm.Count == 0) return; string o = ""; foreach (var kv in tm) o += $" {kv.Key} {kv.Value.ms:0} ms in {kv.Value.n} call(s);"; tm.Clear(); Debug.Log($"CW timing ({when}): the crash rig's start steps, real ms on the main thread (LayStart holds LayCrash and SolidFloors if they ran inside it; steps spread over frames are not in here):{o}"); }
        // the crash's own place: with the rebuild on, where the layout wakes him (the calm zone, the patrols, the sleepers and the Watcher's mountain are measured from it); off, the old wake spot as before
        Vector3 Home(Vector3 old) { var l = Rebuilt && S.crashOn ? CrashLayout.Current : null; return l != null && l.Ok && l.Seed == T.Seed && l.WakePut != null ? new Vector3(l.Stand.x, T.Gen.Height(l.Stand.x, l.Stand.y), l.Stand.y) : old; }
        void LayStart() { var tmS = System.Diagnostics.Stopwatch.StartNew(); LayStartIn(); TmAdd("LayStart", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void LayStartIn()
        {
            // ONE-WORLD-1: a new start in the same world lays the SAME crash world. The night scene takes its start place from where he stands at that moment;
            // 1.33 m off his first place gave a world 1.33 m off and 69 cover rocks for 73 (cw31, check 7). The crash world keeps the first start place of its seed.
            if (pinSeed != T.Seed) { pinSeed = T.Seed; pinAt = ns.StartAt; }
            SpawnAt = Home(pinAt); CrashLaid = false; HullNightLaid = false; HullNightGivenUp = false; WokeAtHull = false; WakeNote = ""; wakeWay = null; axeBundle = null; axeNone = false; AxeLaid = false; AxeNote = ""; HullFireWood.Clear(); PileWood.Clear(); FirePoints.Clear(); myWood.Clear(); FireWood.Clear(); FillPlaces(); DropHullWalls();
            if (charRoot) Destroy(charRoot.gameObject); charRoot = null; TreesCleared = CharredStumps = CharredSnags = CharredTrunks = 0;
            if (crashRoot) Destroy(crashRoot.gameObject);
            if (one.Clock != null && one.DaySettings) one.Clock.Set(HourToT(one.DaySettings.clock, S.startHour));
            if (S.crashOn) LayCrash(); CrashWatchPatrol.Lay(this); CrashWatchSearch.Lay(this);
            StartFace = one.Clock != null ? one.Clock.Face : "-";
            Debug.Log($"CW start: the clock {(one.Clock != null ? one.Clock.Face : "-")}, spawn {SpawnAt:0.0}, crash {(CrashLaid ? $"laid at yaw {CrashYaw:0}, {FirePoints.Count} fires" : "not laid")}");
        }

        static Transform Find(Transform root, string name) { foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t; return null; }
        readonly Dictionary<string, Quaternion> hullQ = new Dictionary<string, Quaternion>();
        public readonly Dictionary<string, string> HullFitNote = new Dictionary<string, string>();
        static readonly RaycastHit[] fitHits = new RaycastHit[32];
        // The Lead 12-24: no hull sits on top of the snow; each end of its floor lies 10 to 30 cm under the snow outside.
        // The floor is measured (lines from above, as the gate does), then the hull group pitches along its length and sinks until both ends lie hullEndUnderM under.
        void FitHull(Transform[] all, string k)
        {
            Transform h = null; foreach (var t in all) if (t.name == "HULL_" + k) h = t; var mc = h ? h.GetComponent<MeshCollider>() : null; var mf = h ? h.GetComponent<MeshFilter>() : null; if (!mc || !mf || !mf.sharedMesh) return;
            var group = new List<Transform>(); foreach (var t in all) if (HullGroup(t.name) == k) group.Add(t);
            string note = "";
            for (int pass = 0; pass < 3; pass++)
            {
                Physics.SyncTransforms(); var b = mc.bounds; var m = mf.sharedMesh; var ax = Vector3.right; float best = 0f;
                foreach (var a in new[] { h.right, h.up, h.forward }) { var f = new Vector3(a.x, 0f, a.z); var loc = h.InverseTransformDirection(a); float len = (Mathf.Abs(loc.x) * m.bounds.size.x + Mathf.Abs(loc.y) * m.bounds.size.y + Mathf.Abs(loc.z) * m.bounds.size.z) * f.magnitude; if (len > best) { best = len; ax = f.normalized; } }
                var cells = new List<Vector2>(); float sMin = 1e9f, sMax = -1e9f;
                for (float x = b.min.x; x <= b.max.x; x += 0.4f) for (float z = b.min.z; z <= b.max.z; z += 0.4f)
                {
                    float top = -99f; var from = new Vector3(x, b.max.y + 1f, z); float left = b.size.y + 4f;
                    for (int n = 0; n < 16 && left > 0f && mc.Raycast(new Ray(from, Vector3.down), out var fh, left); n++)
                    {
                        if (fh.normal.y > 0.8f && mc.Raycast(new Ray(fh.point + Vector3.up * 0.1f, Vector3.up), out _, 12f)) top = fh.point.y; // an up-facing face with the hull over it; the lowest one is the floor
                        left -= fh.distance + 0.02f; from = fh.point + Vector3.down * 0.02f;
                    }
                    if (top < -90f) continue; float over = top - G(x, z); if (over > 1f) continue; // a torn ledge, not the floor
                    float s = (x - b.center.x) * ax.x + (z - b.center.z) * ax.z; cells.Add(new Vector2(s, over)); sMin = Mathf.Min(sMin, s); sMax = Mathf.Max(sMax, s);
                }
                float a0 = 0f, a1 = 0f, s0 = 0f, s1 = 0f; int n0 = 0, n1 = 0;
                foreach (var c in cells) { if (c.x < sMin + 1.5f) { a0 += c.y; s0 += c.x; n0++; } else if (c.x > sMax - 1.5f) { a1 += c.y; s1 += c.x; n1++; } }
                if (n0 == 0 || n1 == 0 || sMax - sMin < 3f) { note = "no floor found to fit"; break; }
                a0 /= n0; a1 /= n1; s0 /= n0; s1 /= n1;
                float deg = Mathf.Clamp(Mathf.Atan2(a1 - a0, s1 - s0) * Mathf.Rad2Deg, -S.hullFitMaxDeg, S.hullFitMaxDeg); // positive: the far end tips down
                var q = Quaternion.AngleAxis(deg, Vector3.Cross(Vector3.up, ax)); var pivot = new Vector3(b.center.x, b.center.y, b.center.z) + ax * ((s0 + s1) * 0.5f);
                float drop = -S.hullEndUnderM - (a0 + a1) * 0.5f;
                var pos = new Vector3[group.Count]; var rot = new Quaternion[group.Count];
                for (int i = 0; i < group.Count; i++) { pos[i] = pivot + q * (group[i].position - pivot) + Vector3.up * drop; rot[i] = q * group[i].rotation; }
                for (int i = 0; i < group.Count; i++) group[i].SetPositionAndRotation(pos[i], rot[i]); // parents first (the list is in that order)
                hullQ[k] = q * hullQ[k]; note = $"ends {-a0 * 100f:0} and {-a1 * 100f:0} cm under before pass {pass + 1}, pitched {deg:0.0} degrees, moved {drop * 100f:0} cm";
                if (Mathf.Abs(deg) < 0.3f && Mathf.Abs(drop) < 0.03f) break;
            }
            Physics.SyncTransforms(); HullTiltDeg[k] = Quaternion.Angle(Quaternion.identity, hullQ[k]); HullFitNote[k] = note; if (k == "Mid") HullMid = mc.bounds.center;
        }
        static string HullGroup(string n)
        {
            foreach (var k in new[] { "Mid", "Nose", "Tail" }) if (n.StartsWith("HULL_" + k) || n.StartsWith("MRK_" + k + "_")) return k;
            return null;
        }
        static Material Mat(string name, Color c, float smooth = 0.15f, float metal = 0f)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal); return m;
        }
        float MeanGround(Bounds b)
        {
            float s = 0f; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) s += G(b.center.x + i * b.extents.x * 0.7f, b.center.z + j * b.extents.z * 0.7f);
            return s / 9f;
        }
        // the model's own faces, readable from both sides (a ray from inside the hull meets the skin too): the same shape, no new geometry
        // HULL-SOLID-1 (the director 12-28: "the stick seem to fall uunder the hull"): the hull's floor plates are sheets with no thickness, lying 2 to 5 cm over the ground, solid from both sides.
        // A stick whose middle got under the sheet was held UNDER it, on the ground. Mend to the solid only: under every near-flat face of a HULL_ part that lies within floorFillOverM of the
        // ground, a solid wedge of the same outline goes floorFillDeepM down. Nothing can lie under such a plate now; the plate's own top is where it was. Wood is not placed, held or lifted
        // HULL-SOLID-1 part 2 (Lead grant 12-28): the wood fire's rest rule knew only the terrain as floor, so it settled wood onto the ground UNDER a hull floor plate.
        // Round each crash fire and the hull fire (plateFloorM, 2.5 m, on a 10 cm grid) the top of a near-flat HULL_ plate that lies up to floorFillOverM over the ground is read once,
        // when the wreck stands whole, and given to the wood fire as floor there (WoodFireRig.FloorOver). Only what counts as floor changes: nothing is placed, held or lifted
        readonly List<(Vector2 min, int n, float[] top)> plates = new List<(Vector2, int, float[])>(); const float PlateCellM = 0.1f; public int PlateCells { get; private set; }
        float PlateTop(float x, float z)
        {
            float best = -1e9f;
            for (int i = 0; i < plates.Count; i++) { var (min, n, top) = plates[i]; int cx = Mathf.RoundToInt((x - min.x) / PlateCellM), cz = Mathf.RoundToInt((z - min.y) / PlateCellM); if (cx < 0 || cz < 0 || cx >= n || cz >= n) continue; best = Mathf.Max(best, top[cx + cz * n]); }
            if (floorChunks.Count > 0) { int gx = Mathf.RoundToInt(x / PlateCellM), gz = Mathf.RoundToInt(z / PlateCellM); if (floorChunks.TryGetValue(ChunkKey(gx >> 5, gz >> 5), out var ch)) best = Mathf.Max(best, ch[(gx & 31) + (gz & 31) * 32]); }
            return best;
        }
        // HULL-NIGHT-BUGS-1 A (the director 12-28: 'stick falling under the black lane'). Two causes, measured by -cwStickDrop (212 of 636 dropped pieces under a drawn face):
        // 1. the soot is drawn 3 cm over the solid and is not solid, and wood rests 0.8 cm IN its floor: every twig and stick on a lane lay under the black;
        // 2. a thin piece let go from a hand's height can pass a thin solid in one physics step, and the rest rule then knows only the ground as floor (plates were floor only within 2.5 m of a fire).
        // Mend, to the solid only: the top of every low solid of the wreck is floor for the rest rule on a 10 cm grid everywhere (near-flat hull faces up to floorFillOverM over the ground, drift
        // banks, low near-flat debris), and each soot sheet is solid sootSolidOverM over its drawn face (and floor there). Nothing is placed, held or lifted by this code; free wood is as it was
        readonly Dictionary<long, float[]> floorChunks = new Dictionary<long, float[]>(); GameObject sootFloorRoot; public string SolidFloorNote { get; private set; } = "";
        static long ChunkKey(int cx, int cz) => ((long)cx << 32) ^ (uint)cz;
        void FloorCell(int gx, int gz, float y) { long key = ChunkKey(gx >> 5, gz >> 5); if (!floorChunks.TryGetValue(key, out var ch)) { ch = new float[1024]; for (int i = 0; i < 1024; i++) ch[i] = -1e9f; floorChunks[key] = ch; } int k = (gx & 31) + (gz & 31) * 32; if (y > ch[k]) ch[k] = y; }
        int FloorTri(Vector3 a, Vector3 b, Vector3 c, float add)
        {
            float den = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z); if (Mathf.Abs(den) < 1e-9f) return 0; int n = 0; const float e = 0.03f;
            int x0 = Mathf.CeilToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) / PlateCellM - 0.5f), x1 = Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) / PlateCellM + 0.5f), z0 = Mathf.CeilToInt(Mathf.Min(a.z, Mathf.Min(b.z, c.z)) / PlateCellM - 0.5f), z1 = Mathf.FloorToInt(Mathf.Max(a.z, Mathf.Max(b.z, c.z)) / PlateCellM + 0.5f);
            if ((x1 - x0) * (z1 - z0) > 40000) return 0;
            for (int gz = z0; gz <= z1; gz++) for (int gx = x0; gx <= x1; gx++)
            {
                float x = gx * PlateCellM, z = gz * PlateCellM, u = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / den, w = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / den, q = 1f - u - w; if (u < -e || w < -e || q < -e) continue;
                FloorCell(gx, gz, u * a.y + w * b.y + q * c.y + add); n++;
            }
            return n;
        }
        public float FloorTop(float x, float z) => floorChunks.Count > 0 || plates.Count > 0 ? PlateTop(x, z) : -1e9f; Bounds crashBox; public bool InCrashBox(Vector3 p) => crashBox.size.x > 0f && p.x > crashBox.min.x && p.x < crashBox.max.x && p.z > crashBox.min.z && p.z < crashBox.max.z;
        /// <summary>HULL-OPEN-1: how often the heights of the hull's floor were worked out in this world; the machines' map must be read after the last of them</summary>
        public int FloorsRead { get; private set; }
        void SolidFloors() { var tmS = System.Diagnostics.Stopwatch.StartNew(); SolidFloorsIn(); TmAdd("SolidFloors", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void SolidFloorsIn()
        {
            if (!S.solidFloors || !crashRoot) return; var sw = System.Diagnostics.Stopwatch.StartNew(); int hull = 0, bank = 0, deb = 0, soot = 0, sheets = 0;
            foreach (var mc in crashRoot.GetComponentsInChildren<MeshCollider>())
            {
                string n = mc.name; var m = mc.sharedMesh; if (!m || !m.isReadable || mc.isTrigger || n == "HULL_floor_fill") continue; bool isBank = WalkBank(mc), isHull = n.StartsWith("HULL_"), isDeb = n.StartsWith("DEB_") || n.StartsWith("WING_") || n.StartsWith("ENG_"); if (!isBank && !isHull && !isDeb) continue;
                var v = m.vertices; var tr = m.triangles; var tm = mc.transform.localToWorldMatrix; for (int i = 0; i < v.Length; i++) v[i] = tm.MultiplyPoint3x4(v[i]);
                for (int i = 0; i + 2 < tr.Length; i += 3)
                {
                    Vector3 a = v[tr[i]], b = v[tr[i + 1]], c = v[tr[i + 2]]; float ny = Mathf.Abs(Vector3.Cross(b - a, c - a).normalized.y);
                    if (isBank) { if (ny < 0.2f) continue; bank += FloorTri(a, b, c, 0f); continue; }
                    if (ny < 0.7f) continue; var mid = (a + b + c) / 3f; if (T.Ground == null || !T.Ground.Contains(mid.x, mid.z)) continue; float over = Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - G(mid.x, mid.z); if (over < 0.005f || over > S.floorFillOverM) continue;
                    if (isHull) hull += FloorTri(a, b, c, 0f); else deb += FloorTri(a, b, c, 0f);
                }
            }
            { bool first = true; foreach (var mc in crashRoot.GetComponentsInChildren<Collider>()) { if (first) { crashBox = mc.bounds; first = false; } else crashBox.Encapsulate(mc.bounds); } crashBox.Expand(2f); }
            // the Lead 12-28: a piece rests on the bank's snow as he sees it: the drawn bank's top is floor too (it lies 1 to 8 cm over its solid in places)
            foreach (var mf in crashRoot.GetComponentsInChildren<MeshFilter>())
            {
                if (!mf.name.StartsWith("BERM_") || !mf.sharedMesh || !mf.sharedMesh.isReadable) continue; var mr0 = mf.GetComponent<MeshRenderer>(); if (!mr0 || !mr0.enabled) continue; var v = mf.sharedMesh.vertices; var tr = mf.sharedMesh.triangles; var tm = mf.transform.localToWorldMatrix; for (int i = 0; i < v.Length; i++) v[i] = tm.MultiplyPoint3x4(v[i]);
                for (int i = 0; i + 2 < tr.Length; i += 3) { Vector3 a = v[tr[i]], b = v[tr[i + 1]], c = v[tr[i + 2]]; if (Mathf.Abs(Vector3.Cross(b - a, c - a).normalized.y) < 0.2f) continue; bank += FloorTri(a, b, c, 0f); }
            }
            sootFloorRoot = new GameObject("CW soot floor (solid, not drawn)");
            foreach (var mf in crashRoot.GetComponentsInChildren<MeshFilter>())
            {
                if (!mf.name.StartsWith("SCORCH_") || !mf.sharedMesh || !mf.sharedMesh.isReadable) continue; var m = mf.sharedMesh; var v = m.vertices; var tr = m.triangles; if (tr.Length < 3) continue; var tm = mf.transform.localToWorldMatrix;
                for (int i = 0; i < v.Length; i++) { v[i] = tm.MultiplyPoint3x4(v[i]); v[i].y += S.sootSolidOverM; }
                for (int i = 0; i + 2 < tr.Length; i += 3) soot += FloorTri(v[tr[i]], v[tr[i + 1]], v[tr[i + 2]], 0f);
                var cm = new Mesh { name = mf.name + " solid", indexFormat = v.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; cm.vertices = v; cm.triangles = tr; cm.RecalculateBounds();
                var go = new GameObject("SOOT_solid_" + mf.name); go.transform.SetParent(sootFloorRoot.transform, false); go.layer = mf.gameObject.layer; go.AddComponent<MeshCollider>().sharedMesh = cm; sheets++;
            }
            Physics.SyncTransforms(); sw.Stop(); FloorsRead++; /* HULL-OPEN-1 */
            { var home = HullNightLaid ? HullBodyAt : SpawnAt; string o = ""; var lit = new List<int>(); for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++) if (FireWood[i].Count > 0) lit.Add(i);
              foreach (int i in lit) { float nn = 1e9f; foreach (int j in lit) if (j != i) nn = Mathf.Min(nn, Flat(FirePoints[i] - FirePoints[j]).magnitude); if (HullNightLaid) nn = Mathf.Min(nn, Flat(FirePoints[i] - HullFireAt).magnitude); o += $" [{FireName(i)}: {Flat(FirePoints[i] - home).magnitude:0} m from where he wakes, {nn:0} m to the nearest other fire, {FireWood[i].Count} pieces, {(i < FirePlan.Count ? FirePlan[i] : "")}]"; }
              int t15 = 0, t40 = 0; float tn = 1e9f; foreach (var t in hullTrees) { if (t == null) continue; float d = Flat(t.At - home).magnitude; tn = Mathf.Min(tn, d); if (d <= 15f) t15++; if (d <= 40f) t40++; }
              Debug.Log($"CW layout: {lit.Count} site fires laid plus the hull fire ({Flat(HullFireAt - home).magnitude:0.0} m from where he wakes); the pile {Flat(PileAt - home).magnitude:0.0} m; the axe {Flat(AxeAt - home).magnitude:0.0} m; trees for wood: {hullTrees.Count}, {t15} within 15 m, {t40} within 40 m, the nearest {tn:0} m; the old wake spot {Flat(SpawnAt - home).magnitude:0} m.{o}"); }
            { string o = ""; foreach (var t in crashRoot.GetComponentsInChildren<MeshFilter>()) { string n = t.name; if (!(n == "HULL_Mid" || n == "HULL_Nose" || n == "HULL_Tail") || !t.sharedMesh) continue; var lb = t.sharedMesh.bounds; var ls = t.transform.lossyScale; o += $" [{n}: mesh box {lb.size.x * ls.x:0.00} x {lb.size.y * ls.y:0.00} x {lb.size.z * ls.z:0.00} m (x, y, z of the model), scale on it {ls.x:0.###}, {t.sharedMesh.triangles.Length / 3} faces]"; } int faces = 0, cols = 0; foreach (var mc in crashRoot.GetComponentsInChildren<MeshCollider>()) if (mc.sharedMesh) { faces += mc.sharedMesh.triangles.Length / 3; cols++; } Debug.Log($"CW hull sizes:{o}; all solid shapes of the wreck: {cols} with {faces} faces"); }
            // B: every drawn part of the wreck that is not soot, a mark or drawn snow, and has no solid shape on itself
            var bare = new SortedDictionary<string, int>(); int drawn = 0; foreach (var mr in crashRoot.GetComponentsInChildren<MeshRenderer>()) { string n = mr.name; if (!mr.enabled || n.StartsWith("SCORCH_") || n.StartsWith("MRK_") || n.StartsWith("BERM_") || n.StartsWith("COL_")) continue; drawn++; if (mr.GetComponent<Collider>()) continue; bare[n] = 1; }
            Debug.Log($"CW solid parts: {drawn} drawn parts of the wreck (soot, marks and drawn snow aside); {bare.Count} of them have no solid shape{(bare.Count > 0 ? ": " + string.Join(", ", bare.Keys) : "")}");
            SolidFloorNote = $"the wood's floor now knows the top of the wreck's low solids everywhere, on a 10 cm grid: {hull} spots of hull plate, {bank} of drift bank, {deb} of low debris, {soot} of soot sheet ({floorChunks.Count} blocks of 3.2 m); {sheets} soot sheets are solid {S.sootSolidOverM * 100f:0} cm over their drawn face; read in {sw.Elapsed.TotalMilliseconds:0} ms"; Debug.Log("CW solid floor: " + SolidFloorNote);
        }
        void PlateFloors() { var tmS = System.Diagnostics.Stopwatch.StartNew(); PlateFloorsIn(); TmAdd("PlateFloors", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void PlateFloorsIn()
        {
            floorChunks.Clear(); if (sootFloorRoot) Destroy(sootFloorRoot); plates.Clear(); PlateCells = 0; WoodFireRig.FloorOver = null; if (!S.plateFloor || !crashRoot || fire == null) return; Physics.SyncTransforms(); string by = "";
            var at = new List<Vector3>(FirePoints); if (HullNightLaid) at.Add(HullFireAt);
            foreach (var f in at)
            {
                int n = Mathf.RoundToInt(S.plateFloorM * 2f / PlateCellM) + 1; var min = new Vector2(f.x - S.plateFloorM, f.z - S.plateFloorM); var top = new float[n * n]; int have = 0; float most = 0f;
                for (int cz = 0; cz < n; cz++) for (int cx = 0; cx < n; cx++)
                {
                    float x = min.x + cx * PlateCellM, z = min.y + cz * PlateCellM, gy = G(x, z), best = -1e9f;
                    foreach (var h in Physics.RaycastAll(new Vector3(x, gy + S.floorFillOverM, z), Vector3.down, S.floorFillOverM + 0.3f, ~0, QueryTriggerInteraction.Ignore))
                    { if (!h.collider.name.StartsWith("HULL_") || h.collider.name == "HULL_floor_fill" || Mathf.Abs(h.normal.y) < 0.7f || h.point.y < gy + 0.005f) continue; best = Mathf.Max(best, h.point.y); }
                    top[cx + cz * n] = best; if (best > -1e8f) { have++; most = Mathf.Max(most, best - gy); }
                }
                if (have == 0) continue; plates.Add((min, n, top)); PlateCells += have; by += $" ({f.x:0}, {f.z:0}){(HullNightLaid && f == HullFireAt ? " the hull fire" : "")}: {have} spots, the plate up to {most * 100f:0} cm over the ground;";
            }
            SolidFloors(); if (plates.Count > 0 || floorChunks.Count > 0) WoodFireRig.FloorOver = PlateTop;
            Debug.Log($"CW hull floor: a hull floor plate lies over the ground at {plates.Count} of {at.Count} fires (within {S.plateFloorM:0.0} m, 10 cm grid):{by} {(plates.Count > 0 ? "the wood fire rests wood on the plate there now, not on the ground under it" : "nothing changes for the wood")}");
        }
        Transform fillRoot; public int FloorFillN { get; private set; }
        void FloorFill() { var tmS = System.Diagnostics.Stopwatch.StartNew(); FloorFillIn(); TmAdd("FloorFill", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void FloorFillIn()
        {
            if (!S.floorFill || !crashRoot) return; if (fillRoot) Destroy(fillRoot.gameObject); fillRoot = new GameObject("HULL floor fill (HULL-SOLID-1)").transform; fillRoot.SetParent(crashRoot, false); fillRoot.position = Vector3.zero; fillRoot.rotation = Quaternion.identity; fillRoot.localScale = Vector3.one; FloorFillN = 0; int parts = 0; float deep = S.floorFillDeepM; string by = "";
            foreach (var mf in crashRoot.GetComponentsInChildren<MeshFilter>())
            {
                if (!mf.name.StartsWith("HULL_") || !mf.sharedMesh || !mf.sharedMesh.isReadable || !mf.GetComponent<MeshCollider>()) continue; var v = mf.sharedMesh.vertices; var t = mf.sharedMesh.triangles; var tm = mf.transform.localToWorldMatrix; int n0 = FloorFillN;
                for (int k = 0; k + 2 < t.Length && FloorFillN < 4000; k += 3)
                {
                    Vector3 a = tm.MultiplyPoint3x4(v[t[k]]), b = tm.MultiplyPoint3x4(v[t[k + 1]]), c = tm.MultiplyPoint3x4(v[t[k + 2]]); var nrm = Vector3.Cross(b - a, c - a); float area = nrm.magnitude * 0.5f; if (area < 0.002f || Mathf.Abs(nrm.y) / (area * 2f) < 0.7f) continue;
                    var mid = (a + b + c) / 3f; float over = mid.y - G(mid.x, mid.z); if (over > S.floorFillOverM || over < -0.5f) continue;
                    var go = new GameObject("HULL_floor_fill"); go.transform.SetParent(fillRoot, false); var m = new Mesh { vertices = new[] { a, b, c, a + Vector3.down * deep, b + Vector3.down * deep, c + Vector3.down * deep }, triangles = new[] { 0, 1, 2, 3, 5, 4, 0, 3, 4, 0, 4, 1, 1, 4, 5, 1, 5, 2, 2, 5, 3, 2, 3, 0 } };
                    var mc = go.AddComponent<MeshCollider>(); mc.convex = true; mc.sharedMesh = m; FloorFillN++;
                }
                if (FloorFillN > n0) { parts++; by += $" '{mf.name}' {FloorFillN - n0};"; }
            }
            Physics.SyncTransforms(); Debug.Log($"CW hull floor: {FloorFillN} floor faces of {parts} hull parts (near flat, within {S.floorFillOverM:0.0} m of the ground) are solid {deep * 100f:0} cm down now:{by} nothing lies under a floor plate");
        }
        static Mesh BothSides(Mesh m)
        {
            if (!m || !m.isReadable) return m; var tr = m.triangles; var both = new int[tr.Length * 2]; tr.CopyTo(both, 0);
            for (int i = 0; i < tr.Length; i += 3) { both[tr.Length + i] = tr[i]; both[tr.Length + i + 1] = tr[i + 2]; both[tr.Length + i + 2] = tr[i + 1]; }
            var o = new Mesh { name = m.name + " (both sides, collider)", indexFormat = IndexFormat.UInt32 }; o.SetVertices(m.vertices); o.SetTriangles(both, 0); o.RecalculateBounds(); return o;
        }
        public readonly List<string> FirePlan = new List<string>(); // each fire as laid: big, or small with its wood and its planned hour
        // CRASH-REBUILD-1, THE ONE SWITCH (Lead 12-29). OFF (default): the crash site he has played, laid from the Level Designer's model as before, the land uncut.
        // ON: the rebuild: the land is cut by the layout (CrashLayout) and Art's pieces are laid once from it. On by the settings' crashRebuild, by -crashRebuild on the command line, or by a probe.
        public static bool ForceRebuild; static readonly bool rebuildArg = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-crashRebuild") >= 0;
        public static bool RebuildOn(CrashWatchSettings s, bool land12k) => ForceRebuild || rebuildArg || (s && s.crashRebuild) || land12k; /* Lead 12-29: on the 12 km land the crash place is always the rule's: the played place and its refused seeds belong to today's land */ bool Rebuilt => RebuildOn(S, T && T.Land12kOn);
        public CrashLayout Lay { get; private set; } public readonly List<CrashPiece> Pieces = new List<CrashPiece>(); // the rebuild's layout and pieces; null and empty with the switch off
        void LayCrash() { var tmS = System.Diagnostics.Stopwatch.StartNew(); LayCrashIn(); TmAdd("LayCrash", tmS); }
        // the rebuild's lay: Art's eight pieces, laid ONCE from the layout the land was cut by, and the fires at the layout's places. Nothing after this moves a piece.
        bool LayPieces()
        {
            var L0 = CrashLayout.Current; Lay = null; Pieces.Clear();
            if (L0 == null || L0.Seed != T.Seed || L0.WakePut == null) { Debug.LogError($"CW crash: the land of seed {T.Seed} was made without the crash's layout: nothing laid"); return false; }
            if (!L0.Ok) Debug.LogError("CW crash: the layout is out of the rule's ranges: " + L0.Describe());
            Lay = L0; crashRoot = new GameObject("Crash site (hauler pieces, CRASH-REBUILD-1)").transform; HullTiltDeg.Clear(); HullSlopeDeg.Clear(); float steep = 0f; var said = new System.Text.StringBuilder();
            float Snow(float x, float z) => Mathf.Max(0f, G(x, z) - T.Gen.Height(x, z));
            foreach (var p in L0.Puts)
            {
                var pc = CrashPieces.Make(p.Name, crashRoot, out string why, p.Side != null); if (pc == null) { Debug.LogError($"CW crash: {p.Name} not laid: {why}"); continue; }
                string key = p.Name.Substring(p.Name.IndexOf('_') + 1); var rot = Quaternion.Euler(0f, p.Yaw, 0f); float y, slope, snow; Quaternion lean;
                if (p.BedA != p.BedB)
                {   // a hull on its bed: the bed's own lean, sunk under the snow that lies on the bed
                    var ax = new Vector3(p.Axis.x, 0f, p.Axis.y); float pr = p.PitchDeg * Mathf.Deg2Rad; lean = Quaternion.FromToRotation(ax, ax * Mathf.Cos(pr) + Vector3.up * Mathf.Sin(pr)); slope = Mathf.Abs(p.PitchDeg);
                    snow = (Snow(p.BedA.x, p.BedA.z) + Snow(p.BedB.x, p.BedB.z) + Snow(p.At.x, p.At.y)) / 3f; y = p.PivotY + snow;
                }
                else
                {   // a scatter piece: on the cut land as it lies, leaning with it inside Art's limit
                    float r = Mathf.Max(1f, 0.35f * Mathf.Max(p.F.AlongHi - p.F.AlongLo, p.F.AcrossHi - p.F.AcrossLo)), gx = (G(p.At.x + r, p.At.y) - G(p.At.x - r, p.At.y)) / (2f * r), gz = (G(p.At.x, p.At.y + r) - G(p.At.x, p.At.y - r)) / (2f * r);
                    var n = new Vector3(-gx, 1f, -gz).normalized; slope = Vector3.Angle(Vector3.up, n); lean = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, n), p.F.Rule.TiltAlong); snow = Snow(p.At.x, p.At.y); y = G(p.At.x, p.At.y) - p.Sink;
                }
                // a hull on its side (Art's own model for it): turned about its length by the layout's roll, before its heading and its bed's lean
                if (p.Side != null) rot = rot * Quaternion.AngleAxis(p.Side.RollDeg, p.Side.Length);
                pc.Root.SetPositionAndRotation(new Vector3(p.At.x, y, p.At.y), lean * rot);
                // the names the rest of the rig reads a solid by: a walk-in hull is HULL_, every other piece DEB_
                pc.Solid.gameObject.name = (p.WalkIn ? "HULL_" : "DEB_") + key;
                if (p.WalkIn && S.hullShelter) { pc.Solid.sharedMesh = BothSides(pc.Solid.sharedMesh); if (one.Snow) { HullWalls.Add(pc.Solid); one.Snow.ExtraWalls.Add(pc.Solid); one.Snow.ExtraShare[pc.Solid] = 1f; } }
                HullTiltDeg[key] = Quaternion.Angle(Quaternion.identity, lean); HullSlopeDeg[key] = slope; if (key == "Mid") HullMid = pc.Root.position; SolidParts++; Pieces.Add(pc); steep = Mathf.Max(steep, T.Gen.SlopeDeg(p.At.x, p.At.y, 2f));
                said.Append(p.Side != null ? $" {key} ON ITS SIDE ({p.Side.Rule.SideDown} down, roll {Mathf.Abs(p.Side.RollDeg):0}), sunk {p.Side.SinkM * 100f:0} cm under {snow * 100f:0} cm of snow, leans {HullTiltDeg[key]:0.0};" : $" {key} sunk {p.Sink * 100f:0} cm under {snow * 100f:0} cm of snow, leans {HullTiltDeg[key]:0.0} of {p.F.Rule.TiltLimit(0f):0.#};");
            }
            Physics.SyncTransforms(); CrashYaw = L0.SlideDeg; CrashGround = Vector2.zero; CrashSteepest = steep;
            Debug.Log($"CW crash: {Pieces.Count} of {L0.Puts.Count} pieces laid from the layout (wind toward {L0.WindToward:0}, the snow's wind toward {(one.Snow ? one.Snow.WindDeg : -1f):0}):{said}");

            // the fires: the layout's places, laid once. Names as the sheet and the probes know them: F7 the near one, F6 the second, F8 the far one, F1 to F5 the ring
            FirePlan.Clear(); FireSpotNotes.Clear(); FireNames.Clear(); ModelFires.Clear(); fireOut.Clear(); FiresHeld = 0;
            var names = new List<string>(); for (int i = 1; i < L0.Fires.Count; i++) names.Add(L0.Fires[i].Name); // each row's own name
            // PLAY-FIX-6 (1, 2; the director 12-28: "yes longer fires", "other fire around the wreck survive longer"): by start wood only. The fire named nearFireName flames for its own hours;
            // the others end at hours spread evenly between two hours, which fire gets which hour by the seed, so the site does not go dark in one minute. Sheet rows zone.start.*_flame_h
            var longH = new Dictionary<string, float>();
            if (S.longFires)
            {
                var rest = new List<string>(); foreach (var nm in names) if (nm != S.nearFireName) rest.Add(nm); rest.Sort(string.CompareOrdinal);
                var lr = new System.Random(T.Seed * 7919 + 606); for (int i = rest.Count - 1; i > 0; i--) { int j = lr.Next(i + 1); (rest[i], rest[j]) = (rest[j], rest[i]); }
                for (int i = 0; i < rest.Count; i++) longH[rest[i]] = Mathf.Lerp(S.firesFlameMinH, S.firesFlameMaxH, rest.Count > 1 ? i / (float)(rest.Count - 1) : 0.5f);
                longH[S.nearFireName] = S.nearFireFlameH;
            }
            for (int i = 0; i < names.Count; i++)
            {
                var f2 = L0.Fires[i + 1].At; var at = new Vector3(f2.x, G(f2.x, f2.y), f2.y); ModelFires.Add(at);
                CrashWatchSettings.CrashFire cf = null; if (S.crashFires != null) foreach (var c in S.crashFires) if (c != null && c.name == names[i]) cf = c;
                float size = cf != null ? cf.size : 1f, outHour = longH.TryGetValue(names[i], out float lh) ? Mathf.Repeat(S.startHour + lh, 24f) : cf != null ? cf.outHour : 24f;
                FirePoints.Add(at); FireNames.Add(names[i]); fireOut.Add(outHour);
                int n = Mathf.Clamp(Mathf.RoundToInt(S.firePiecesBase + S.firePiecesPerSize * size), 2, 10);
                float cm = BuildSmallFire(at, outHour, n); FirePlan.Add($"{n} pieces of {cm:0.0} cm: flames planned to {Mathf.FloorToInt(outHour):00}:{Mathf.RoundToInt((outHour - Mathf.Floor(outHour)) * 60f):00}");
            }
            // layer 7: the trees the hauler felled in the dead forest, laid once with the pieces; no wood in them
            if (L0.Lane != null) { L0.Lane.Build(crashRoot, (x, z) => T.Ground.Contains(x, z) ? T.Ground.SurfaceHeight(x, z) : T.Gen.Height(x, z) + T.Gen.BornSnowM, CharMat()); Physics.SyncTransforms(); if (CrashLogs.On) { var ln = L0.Lane; foreach (var d in ln.Lying) { var q = d; RealLogs().Add("felled trunk", q.A, q.B, q.ButtCm, q.TopCm, on => ln.Show(q, on)); } } }
            return true;
        } // the timing probe (the Lead 12-28): black-start time by step
        void LayCrashIn()
        {
            Lay = null; Pieces.Clear();
            if (Rebuilt) { if (!LayPieces()) return; LdFitWorstM = 0f; LdFitNote = "the plan is laid in the crash's own frame (no fit)"; LayCrashEnd(); return; }
            var prefab = Resources.Load<GameObject>("CrashWatch/CrashSite_v02");
            if (!prefab) { Debug.LogError("CW: CrashSite_v02 model missing (Resources/CrashWatch)"); return; }
            crashRoot = new GameObject("Crash site (LD grey box CrashSite_v02)").transform;
            var inst = Instantiate(prefab).transform; inst.name = "CrashSite_v02";
            bool colShapes = false; if (S.banksSolid && S.banksAsSnow) { var colPrefab = Resources.Load<GameObject>("CrashWatch/CrashDrifts_col"); if (colPrefab) { var ci = Instantiate(colPrefab, inst, false); ci.name = "CrashDrifts_col"; colShapes = true; } } // ART-BANK-1: Art's closed shapes, one COL_ for each BERM_, not drawn
            var sp = Find(inst, "PT_Spawn"); inst.position -= sp ? sp.position : inst.position; // the model's spawn point on the origin
            inst.SetParent(crashRoot, true);

            // the points the site must stand on: its fires and its hull parts (offsets from the spawn, before the turn)
            var offs = new List<Vector3>();
            foreach (var t in inst.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.StartsWith("PT_Fire_")) offs.Add(Flat(t.position));
                else if (t.name == "HULL_Mid" || t.name == "HULL_Nose" || t.name == "HULL_Tail") { var r = t.GetComponent<Renderer>(); if (r) offs.Add(Flat(r.bounds.center)); }
            }
            float baseY = G(SpawnAt.x, SpawnAt.z);
            float Range(float yaw, out float lo, out float hi)
            {
                lo = float.MaxValue; hi = float.MinValue; var q = Quaternion.Euler(0f, yaw, 0f);
                foreach (var o in offs) { var p = SpawnAt + q * o; float y = G(p.x, p.z) - baseY; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); }
                return hi - lo;
            }
            float best = S.crashYawDeg, bl, bh;
            // 12-25 (the office, seed 7: 240 degrees at the start, 225 after a new start in the same Play): the turn is picked by the ground WITH its snow, and the snow has changed by a later start.
            // The same seed must give the same world: the turn of the first lay is kept for this seed and wake spot, and every later lay uses it.
            var yawKey = LayKey; bool kept = false;
            if (best < 0f && yawLaid.TryGetValue(yawKey, out float was)) { best = was; kept = true; YawKept++; }
            if (best < 0f) { float br = float.MaxValue; for (float yaw = 0f; yaw < 359f; yaw += 15f) { float r = Range(yaw, out bl, out bh); if (r < br) { br = r; best = yaw; } } }
            if (S.crashYawDeg < 0f && !kept) yawLaid[yawKey] = best;
            if (kept) { float br2 = float.MaxValue, now = best; for (float yaw = 0f; yaw < 359f; yaw += 15f) { float r2 = Range(yaw, out bl, out bh); if (r2 < br2) { br2 = r2; now = yaw; } } Debug.Log($"CW crash: this lay keeps the first lay's turn, {best:0} degrees; the ground as it lies now would have picked {now:0}{(Mathf.Abs(Mathf.DeltaAngle(now, best)) > 0.01f ? " (ANOTHER turn: the fault the office saw)" : "")}"); }
            Range(best, out bl, out bh); CrashYaw = best; CrashGround = new Vector2(bl, bh);
            crashRoot.position = new Vector3(SpawnAt.x, baseY, SpawnAt.z); crashRoot.rotation = Quaternion.Euler(0f, best, 0f);

            // the fire points, read before anything moves
            var firesAt = new List<Vector3>();
            for (int i = 1; i <= 8; i++) { var p = Find(inst, $"PT_Fire_{i:00}"); if (p) firesAt.Add(p.position); }

            // every part down onto the snow: hull parts as three rigid groups, small parts one by one, the scorch and the banks draped
            Material steel = Mat("CW hull (grey box)", new Color(0.30f, 0.31f, 0.33f), 0.3f, 0.4f), deb = Mat("CW debris (grey box)", new Color(0.24f, 0.245f, 0.25f), 0.25f, 0.3f),
                bank = Mat("CW snow bank (grey box)", new Color(0.86f, 0.88f, 0.9f), 0.05f), scorch = Mat("CW scorch (grey box)", new Color(0.05f, 0.05f, 0.055f), 0.05f),
                mark = Mat("CW MARKER - stand-in (grey box)", new Color(0.85f, 0.45f, 0.1f), 0.1f);
            var all = inst.GetComponentsInChildren<Transform>(true);
            Material snowMat = null; MaterialPropertyBlock snowBlock = null;
            if (S.banksAsSnow && T.Chunks) { var gr = T.Chunks.GetComponentInChildren<MeshRenderer>(); if (gr) { snowMat = gr.sharedMaterial; snowBlock = new MaterialPropertyBlock(); gr.GetPropertyBlock(snowBlock); } }
            var shift = new Dictionary<string, float>();
            var tilt = new Dictionary<string, Quaternion>(); var pivot = new Dictionary<string, Vector3>(); HullTiltDeg.Clear();
            foreach (var k in new[] { "Mid", "Nose", "Tail" })
            {
                var h = Find(inst, "HULL_" + k); var r = h ? h.GetComponent<Renderer>() : null; if (!r) continue; var hb = r.bounds;
                shift[k] = MeanGround(hb) - baseY - S.hullSinkM - (k == "Mid" ? S.hullMoreSinkM.x : k == "Nose" ? S.hullMoreSinkM.y : S.hullMoreSinkM.z); if (k == "Mid") HullMid = hb.center;
                // the Lead 12-24: no hull sits on top of the snow. Each hull leans with the ground under it, so no end stands in the air
                float ex = hb.extents.x * 0.7f, ez = hb.extents.z * 0.7f, gx = (G(hb.center.x + ex, hb.center.z) - G(hb.center.x - ex, hb.center.z)) / (2f * ex), gz = (G(hb.center.x, hb.center.z + ez) - G(hb.center.x, hb.center.z - ez)) / (2f * ez);
                var q = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, new Vector3(-gx, 1f, -gz).normalized), S.hullTiltMaxDeg); HullSlopeDeg[k] = Vector3.Angle(Vector3.up, new Vector3(-gx, 1f, -gz));
                tilt[k] = q; pivot[k] = new Vector3(hb.center.x, baseY, hb.center.z); HullTiltDeg[k] = Quaternion.Angle(Quaternion.identity, q);
            }
            var target = new Dictionary<Transform, Vector3>(); var targetR = new Dictionary<Transform, Quaternion>(); var drape = new List<Transform>(); float steep = 0f;
            foreach (var t in all)
            {
                var mr = t.GetComponent<MeshRenderer>(); if (!mr) continue; string n = t.name;
                if (n.StartsWith("COL_")) { mr.enabled = false; drape.Add(t); continue; }
                mr.sharedMaterial = n.StartsWith("MRK_") ? mark : n.StartsWith("SCORCH_") ? scorch : n.StartsWith("BERM_") ? bank : n.StartsWith("DEB_") ? deb : steel; if (n.StartsWith("BERM_") && snowMat) { mr.sharedMaterial = snowMat; mr.SetPropertyBlock(snowBlock); } // ART-BANK-1: the ground's own snow
                if (n.StartsWith("SCORCH_")) { mr.shadowCastingMode = ShadowCastingMode.Off; }
                if (n.StartsWith("SCORCH_") || n.StartsWith("BERM_")) { drape.Add(t); continue; }
                string g = HullGroup(n); var c = mr.bounds.center;
                float sh = g != null && shift.TryGetValue(g, out float gs) ? gs : G(c.x, c.z) - baseY;
                target[t] = t.position + Vector3.up * sh; if (g != null && tilt.TryGetValue(g, out var tq)) { target[t] = pivot[g] + tq * (t.position - pivot[g]) + Vector3.up * sh; targetR[t] = tq * t.rotation; }
                steep = Mathf.Max(steep, T.Gen.SlopeDeg(c.x, c.z, 2f));
                if (Solid(n)) { var mfS = t.GetComponent<MeshFilter>(); if (mfS && mfS.sharedMesh) { t.gameObject.AddComponent<MeshCollider>().sharedMesh = mfS.sharedMesh; SolidParts++; } } // CW-18: the bench stack he can climb
                if (n.StartsWith("HULL_") || n.StartsWith("WING_") || n.StartsWith("ENG_") || n.StartsWith("DEB_")) { var mf = t.GetComponent<MeshFilter>(); if (mf && mf.sharedMesh) { var mc = t.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = n.StartsWith("HULL_") && S.hullShelter ? BothSides(mf.sharedMesh) : mf.sharedMesh; if (S.hullShelter && n.StartsWith("HULL_") && one.Snow) { HullWalls.Add(mc); one.Snow.ExtraWalls.Add(mc); one.Snow.ExtraShare[mc] = 1f; } } }
            }
            foreach (var t in all) if (target.TryGetValue(t, out var p)) { if (targetR.TryGetValue(t, out var pr)) t.rotation = pr; t.position = p; } // parents first (the list is in that order)
            if (S.hullEndUnderM > 0f) { foreach (var k in new[] { "Mid", "Nose", "Tail" }) { hullQ[k] = tilt.TryGetValue(k, out var q0) ? q0 : Quaternion.identity; FitHull(all, k); } }
            foreach (var t in drape)
            {
                var mf = t.GetComponent<MeshFilter>(); if (!mf || !mf.sharedMesh || !mf.sharedMesh.isReadable) { if (t.name.StartsWith("COL_")) Debug.LogError("CRASHWATCH solid drift shape cannot be read: " + t.name); continue; }
                float lift = t.name.StartsWith("SCORCH_") ? 0.06f : 0f;
                // the model's faces are far wider than the ground's bumps: cut each face in four until its edges are short, then lay every corner on the snow
                var vl = new List<Vector3>(mf.sharedMesh.vertices); var tl = new List<int>(mf.sharedMesh.triangles);
                bool isBank = t.name.StartsWith("BERM_"); int v0 = vl.Count;
                for (int pass = 0; pass < 6 && tl.Count < 150000 && !(isBank && S.banksAsSnow); pass++)
                {
                    float longest = 0f; for (int i = 0; i < tl.Count; i += 3) { Vector3 a = t.TransformPoint(vl[tl[i]]), b = t.TransformPoint(vl[tl[i + 1]]), c = t.TransformPoint(vl[tl[i + 2]]); longest = Mathf.Max(longest, (a - b).magnitude, (b - c).magnitude, (c - a).magnitude); }
                    if (longest <= (lift > 0f ? 1f : 2f)) break; // the scorch in faces of 1 m, so its soot can fade in bands
                    var nt = new List<int>(tl.Count * 4);
                    for (int i = 0; i < tl.Count; i += 3)
                    {
                        int a = tl[i], b = tl[i + 1], c = tl[i + 2], ab = vl.Count, bc = ab + 1, ca = ab + 2;
                        vl.Add((vl[a] + vl[b]) * 0.5f); vl.Add((vl[b] + vl[c]) * 0.5f); vl.Add((vl[c] + vl[a]) * 0.5f);
                        nt.Add(a); nt.Add(ab); nt.Add(ca); nt.Add(ab); nt.Add(b); nt.Add(bc); nt.Add(ca); nt.Add(bc); nt.Add(c); nt.Add(ab); nt.Add(bc); nt.Add(ca);
                    }
                    tl = nt;
                }
                for (int i = 0; i < vl.Count; i++) { var w = t.TransformPoint(vl[i]); w.y = G(w.x, w.z) + (w.y - baseY) + lift; vl[i] = t.InverseTransformPoint(w); }
                var m = new Mesh { name = mf.sharedMesh.name + " (draped)", indexFormat = IndexFormat.UInt32 }; m.SetVertices(vl); m.SetTriangles(tl, 0); if (vl.Count == v0) { var src = mf.sharedMesh; if (src.uv.Length == v0) m.uv = src.uv; if (src.uv2.Length == v0) m.uv2 = src.uv2; if (src.colors32.Length == v0) m.colors32 = src.colors32; } else if (isBank) Debug.LogWarning("CRASHWATCH bank cut into smaller faces, its snow marks are lost: " + t.name); m.RecalculateBounds(); m.RecalculateNormals(); mf.sharedMesh = m;
                if (lift > 0f) SootBands(t, m, vl, tl);
                if (t.name.StartsWith("COL_") || ((Solid(t.name) || (isBank && S.banksSolid)) && !(isBank && colShapes))) { var mc = t.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = m; SolidParts++; } // CW-18: a bank he can stand on
            }
            CrashSteepest = steep;

            // the fires. WORLD-CW-18 (director 12-22: heat stops across the field that burn a good while and die one by one): the Level
            // Designer's own places, each with its own hour, no log fire that lasts the night. Off: the model's points as before
            int smallN = 0; FirePlan.Clear(); FireSpotNotes.Clear(); FireNames.Clear(); ModelFires.Clear(); fireOut.Clear(); FiresHeld = 0;
            foreach (var f in firesAt) { var m = f; m.y = G(m.x, m.z); ModelFires.Add(m); }
            FitPlan();
            if (S.planFires && LdOk && S.crashFires != null && S.crashFires.Length > 0)
            {
                // PLAY-FIX-6 (1, 2; the director 12-28: "yes longer fires", "other fire around the wreck survive longer"): by start wood only. The fire by the hull flames for its own hours;
                // the others end at hours spread evenly between two hours, which fire gets which hour by the seed, so the site does not go dark in one minute. Sheet rows zone.start.*_flame_h
                var longH = new Dictionary<string, float>();
                if (S.longFires)
                {
                    var rest = new List<string>(); foreach (var cf in S.crashFires) if (cf.name != S.nearFireName) rest.Add(cf.name);
                    var lr = new System.Random(T.Seed * 7919 + 606); for (int i = rest.Count - 1; i > 0; i--) { int j = lr.Next(i + 1); (rest[i], rest[j]) = (rest[j], rest[i]); }
                    for (int i = 0; i < rest.Count; i++) longH[rest[i]] = Mathf.Lerp(S.firesFlameMinH, S.firesFlameMaxH, rest.Count > 1 ? i / (float)(rest.Count - 1) : 0.5f);
                    longH[S.nearFireName] = S.nearFireFlameH;
                }
                foreach (var cf0 in S.crashFires)
                {
                    var cf = cf0; if (longH.TryGetValue(cf0.name, out float lh)) cf = new CrashWatchSettings.CrashFire { name = cf0.name, at = cf0.at, size = cf0.size, outHour = Mathf.Repeat(S.startHour + lh, 24f) };
                    var at = Ld(cf.at); FirePoints.Add(at); FireNames.Add(cf.name); fireOut.Add(cf.outHour);
                    int n = Mathf.Clamp(Mathf.RoundToInt(S.firePiecesBase + S.firePiecesPerSize * cf.size), 2, 10);
                    float cm = BuildSmallFire(at, cf.outHour, n); FirePlan.Add($"{n} pieces of {cm:0.0} cm: flames planned to {Mathf.FloorToInt(cf.outHour):00}:{Mathf.RoundToInt((cf.outHour - Mathf.Floor(cf.outHour)) * 60f):00}");
                }
            }
            else
            for (int i = 0; i < firesAt.Count && i < S.fires; i++)
            {
                var at = firesAt[i]; at.y = G(at.x, at.z); FirePoints.Add(at); FireNames.Add("F" + (i + 1));
                int n = Mathf.Min(firesAt.Count, S.fires), big = Mathf.Clamp(S.bigFires, 0, n); bool isBig = false;
                for (int k = 0; k < big; k++) if (i == (big <= 1 ? 0 : Mathf.RoundToInt(k * (n - 1) / (float)(big - 1)))) isBig = true;
                if (isBig) { BuildFire(at, i == 0 ? 2 : 1); FirePlan.Add(i == 0 ? "big (4 logs): to the morning" : "big (2 logs): to the morning"); }
                else
                {
                    float hour = S.smallOutHours != null && S.smallOutHours.Length > 0 ? S.smallOutHours[smallN % S.smallOutHours.Length] : 0f; smallN++;
                    float cm = BuildSmallFire(at, hour); FirePlan.Add($"small (4 pieces of {cm:0.0} cm): flames planned to {Mathf.FloorToInt(hour):00}:{Mathf.RoundToInt((hour - Mathf.Floor(hour)) * 60f):00}");
                }
            }
            LayCrashEnd();
        }
        void LayCrashEnd()
        {
            // he wakes facing the first fire
            if (ModelFires.Count > 0)
            {
                var d = Flat(ModelFires[0] - SpawnAt); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                one.Move.Place(SpawnAt, yaw); if (T.Camera) T.Camera.Yaw = yaw;
            }
            CrashLaid = true; FillPlaces();
            if (S.hullNight) { if (hullCo != null) StopCoroutine(hullCo); hullCo = StartCoroutine(LayHullNight()); }
        }

        // ================= the Level Designer's plan against the laid model (plan metres from the wake spot) =================
        public readonly List<Vector3> ModelFires = new List<Vector3>();   // the model's own eight fire points, on the ground
        // the plan's own points: the wake spot (its origin) and the eight fires F1..F8
        static readonly Vector2[] LdRef = { Vector2.zero, new Vector2(7.2f, -2.4f), new Vector2(16.88f, -3.79f), new Vector2(10.8f, -20f), new Vector2(25f, -16.5f), new Vector2(16.52f, -53.61f), new Vector2(27f, 10f), new Vector2(24.24f, 27.77f), new Vector2(17f, -60f) };
        Vector2 ldC, wC; float ldCos = 1f, ldSin; bool ldFlip; public float LdFitWorstM { get; private set; } public string LdFitNote { get; private set; } = "";

        // CW-18 (Lead 12-23): a crash fire's hour holds. On a slope a few segments of a fire could keep a small flame for an hour or two past
        // its plan hour (seed 2: F10 to 23:53 against 22:15). fireLateMin game minutes past its hour, what still flames of the wood it was
        // LAID with burns down to embers (its glow and warm ring run on by the fire's own rule). Wood he puts on it is his: never touched
        readonly List<float> fireOut = new List<float>(); float fireHourT; public int FiresHeld { get; private set; }
        void FireHourTick()
        {
            if (!CrashLaid || !S.planFires || S.fireLateMin < 0f || fireOut.Count == 0 || one.Clock == null || Time.time - fireHourT < 1f) return; fireHourT = Time.time;
            float h = one.Clock.HourNow; if (h < 12f) h += 24f; if (h < S.startHour) return;
            for (int i = 0; i < fireOut.Count && i < FireWood.Count; i++)
            {
                float o = fireOut[i]; if (o < 12f) o += 24f; if (h < o + S.fireLateMin / 60f) continue; bool any = false;
                foreach (var p in FireWood[i]) if (Wood(WoodAsk.Embers(p)) != null) any = true;
                if (any) FiresHeld++;
            }
        }
        // CW-19 (Lead 12-23: "every piece lands on the fire on every seed"): the hand let a fed lath go 3 cm over the bare floor beside the hot
        // wood, and the hull floor falls up to 43 cm per metre, so the round lath rolled 60-140 cm off while the game said "on the fire".
        // A piece the game has just counted as fed is laid along the floor across the hot wood under the crosshair and frozen there (the wood's own rest
        // rule moves it on when what holds it burns away)
        readonly List<WoodPiece> handsWere = new List<WoodPiece>(); int fedWas; public int FeedsLaid { get; private set; } public float FeedGapM { get; private set; } = -1f;
        readonly List<(Vector3 a, Vector3 b, float r, float left)> hotSegs = new List<(Vector3, Vector3, float, float)>(); public Vector3 FeedMid { get; private set; }
        int feedSaid = -1, topCalls; float frameSum, frameWorst; int frameN; // FEED-LAG-1, logging only
        void FeedTick()
        {
            fire.LandsOn = LandsOnFire;
            foreach (var p in handsWere) if (CrashLaid && !fire.Hands.Contains(p) && fire.W.Pieces.Contains(p) && !p.AnyHot) catchWait[p] = Time.time;
            if (feedSaid >= 0 && Time.frameCount > feedSaid) { Debug.Log($"CW feed: the frame after the feed lasted {Time.unscaledDeltaTime * 1000f:0} ms"); feedSaid = -1; } // FEED-LAG-1, logging only
            // FREE-WOOD-1 (the director 12-28: "but I like the rolling.. who tell you to change the wood mechanism ?", "Yes, free wood"): wood he lets go over or near a fire is a free body from that frame.
            // Nothing here moves, turns, eases or holds it. It is only watched: where it lies 1 s after, and how far that is from hot wood
            if (S.freeFedWood) { if (CrashLaid) foreach (var p in handsWere) if (!fire.Hands.Contains(p) && fire.W.Pieces.Contains(p) && NearFire(p.Mid, 3f, out _)) freed[p] = (Time.time, p.Mid, p.Mid); FreeTick(); }
            else if (S.feedLays && CrashLaid && fire.Fed > fedWas)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew(); int tc = topCalls, n = 0; Vector3 was = Vector3.zero, now = Vector3.zero;
                foreach (var p in handsWere) if (!fire.Hands.Contains(p) && fire.W.Pieces.Contains(p)) { was = p.Mid; bool ok = LayOnFire(p); n++; now = p.Mid; if (ok) { now = FeedMid; Debug.Log($"CW feed: the {p.Name} goes {Flat(now - was).magnitude * 100f:0} cm sideways, {(now.y - was.y) * 100f:+0;-0} cm up from where his hand let it go, eased over {S.feedEaseS:0.00} s; it comes to rest {FeedAimOffM * 100f:0} cm from his aim point"); } }
                sw.Stop(); feedSaid = Time.frameCount;
                Debug.Log($"CW feed: {sw.Elapsed.TotalMilliseconds:0.0} ms to work out the resting place of {n} fed piece(s): {topCalls - tc} reads of the drawn crash model's faces, {hotSegs.Count} hot parts near, {(Flat(now - HullFireAt).magnitude < 3f ? "at the hull fire (the seen-top rule)" : "not at the hull fire (the fine ground)")}; the frame before it lasted {Time.unscaledDeltaTime * 1000f:0} ms");
            }
            fedWas = fire.Fed; handsWere.Clear(); handsWere.AddRange(fire.Hands); EaseTick(); HearthTick(); CatchTick();
        }
        readonly Dictionary<WoodPiece, (float t, Vector3 at, Vector3 last)> freed = new Dictionary<WoodPiece, (float, Vector3, Vector3)>(); readonly List<WoodPiece> freedDone = new List<WoodPiece>(); public int FreedN { get; private set; } public int FreedUnder { get; private set; } public int FreedOff { get; private set; }
        public bool NearFire(Vector3 at, float m, out string name) { name = ""; float bd = m; if (HullNightLaid && Flat(at - HullFireAt).magnitude < bd) { bd = Flat(at - HullFireAt).magnitude; name = "the hull fire"; } for (int i = 0; i < FirePoints.Count; i++) { float d = Flat(FirePoints[i] - at).magnitude; if (d < bd) { bd = d; name = FireName(i); } } return name != ""; }
        void FreeTick()
        {
            if (freed.Count == 0) return; freedDone.Clear(); var keys = new List<WoodPiece>(freed.Keys);
            foreach (var p in keys)
            {
                var f = freed[p]; if (fire.Hands.Contains(p) || p == fire.Dragged || !fire.W.Pieces.Contains(p)) { freedDone.Add(p); continue; }
                if (Time.time - f.t < 1f) { freed[p] = (f.t, f.at, p.Mid); continue; }
                float gap = 9f; foreach (var o in fire.W.Pieces) { if (o == p || o.Held || !o.AnyHot) continue; for (int i = 0; i < o.S.Length; i++) { if (o.S[i].S != SegState.Burning && o.S[i].S != SegState.Ember) continue; WoodFire.SegEnds(o, i, out var a, out var b); WoodFire.Closest(a, b, p.A, p.B, out var c1, out var c2); gap = Mathf.Min(gap, Mathf.Max(0f, (c2 - c1).magnitude - o.R - p.R)); } }
                float r = WoodFireRig.VisR(p), over = -1f; string on = ""; foreach (var q in new[] { p.A, p.Mid, p.B }) { float top = ModelTop(q.x, q.z, q.y + 1.5f, true); if (top > -1e8f && top - (q.y + r) > over) { over = top - (q.y + r); on = topName; } }
                bool under = over > 0.01f, off = gap > S.feedOnM, moving = (p.Mid - f.last).magnitude > 0.002f; NearFire(f.at, 3f, out string fn); FreedN++; if (under) FreedUnder++; if (off) FreedOff++;
                Debug.Log($"CW feed: the {p.Name} let go by {fn} came to rest at ({p.Mid.x:0.00}, {p.Mid.y:0.00}, {p.Mid.z:0.00}) 1 s after he let go{(moving ? " (STILL MOVING then)" : "")}: {Flat(p.Mid - f.at).magnitude * 100f:0} cm sideways and {(p.Mid.y - f.at.y) * 100f:+0;-0} cm up from his hand, {gap * 100f:0} cm from the nearest hot wood{(off ? " (OFF the fire: further than " + (S.feedOnM * 100f).ToString("0") + " cm)" : "")}{(under ? $"; UNDER a drawn face: {on} {over * 100f:0} cm over its top" : "")}. Free wood so far: {FreedN} let go by a fire, {FreedUnder} under a drawn face, {FreedOff} off the fire");
                freedDone.Add(p);
            }
            foreach (var p in freedDone) freed.Remove(p);
        }
        // CW-19: a thin lath that burns thinner is woken by the shared rest rule and creeps down the hull floor: after some hours the whole hull
        // fire lay 1 m from where he feeds it (seed 2). The hull fire's own wood and what is laid on it burns down where it lies: sideways it
        // stays, down it goes as what holds it burns away. Taken into the hand it is free again
        readonly Dictionary<WoodPiece, (Vector3 a, Vector3 b)> hearth = new Dictionary<WoodPiece, (Vector3, Vector3)>(); readonly List<WoodPiece> hearthGone = new List<WoodPiece>(), hearthMoved = new List<WoodPiece>(); bool hearthSeen; public int HearthHolds { get; private set; }
        public static bool ProbeHoldStart; readonly Dictionary<WoodPiece, Vector3> startWas = new Dictionary<WoodPiece, Vector3>(); float startLogT; float startMaxSaid = -1f;
        // FREE-WOOD-2, logging only: how far the hull fire's free start pieces have moved from where they were laid, and where they lie
        // HULL-SOLID-1 (measure only): the highest solid at a spot (any still collider under fromY: the wreck's, the ground's; never wood, never his body), and what it is
        static readonly RaycastHit[] solidHits = new RaycastHit[32]; bool floorSaid; float floorAt = 20f;
        public float SolidTop(float x, float z, float fromY, out string name)
        {
            name = "nothing"; float top = -1e9f; int n = Physics.RaycastNonAlloc(new Vector3(x, fromY, z), Vector3.down, solidHits, 6f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { var c = solidHits[i].collider; if (!c || c is CharacterController || c.name == "body keep-out" || c.name == "look" || c.attachedRigidbody || c.GetComponentInParent<GE.Survival.Hold.HoldPiece>()) continue; if (solidHits[i].point.y > top) { top = solidHits[i].point.y; name = c.name; } }
            return top;
        }
        // the hull fire's floor on a 10 cm grid, 1.2 m round the fire: where the solid and what he sees disagree
        void FloorSay()
        {
            int n = 0, holes = 0, sootOver5 = 0, steelOver = 0, steelUnder = 0; float sootMax = 0f, steelMax = 0f, steelMin = 0f, solMin = 1e9f, solMax = -1e9f; string sootAt = "", steelAt = "", holeAt = ""; var names = new Dictionary<string, int>(); float y0 = HullFireAt.y + 1.2f;
            for (float dx = -1.2f; dx <= 1.21f; dx += 0.1f) for (float dz = -1.2f; dz <= 1.21f; dz += 0.1f)
            {
                if (dx * dx + dz * dz > 1.45f) continue; float x = HullFireAt.x + dx, z = HullFireAt.z + dz; n++;
                float sol = SolidTop(x, z, y0, out string sn); names[sn] = names.TryGetValue(sn, out int c) ? c + 1 : 1; if (sol < -1e8f) { holes++; holeAt = $"({x:0.0}, {z:0.0})"; continue; } solMin = Mathf.Min(solMin, sol); solMax = Mathf.Max(solMax, sol);
                float steel = ModelTop(x, z, y0, false); string dn = topName; float soot = ModelTop(x, z, y0, true); string so = topName;
                if (steel > -1e8f) { float g = steel - sol; if (g > 0.01f) steelOver++; if (g < -0.01f) steelUnder++; if (g > steelMax) { steelMax = g; steelAt = $"'{dn}' at ({x:0.0}, {z:0.0})"; } steelMin = Mathf.Min(steelMin, g); }
                if (soot > -1e8f) { float g = soot - sol; if (g > 0.05f) sootOver5++; if (g > sootMax) { sootMax = g; sootAt = $"'{so}' at ({x:0.0}, {z:0.0})"; } }
            }
            string ns = ""; foreach (var kv in names) ns += $" '{kv.Key}' {kv.Value};";
            Debug.Log($"CW hull floor: {n} spots on a 10 cm grid within 1.2 m of the hull fire. The solid under them:{ns} its top from {solMin:0.00} to {solMax:0.00}; {holes} spots with no solid at all{(holes > 0 ? " (one at " + holeAt + ")" : "")}. Drawn steel higher than the solid by over 1 cm at {steelOver} spots (most {steelMax * 100f:0.0} cm, {steelAt}), lower at {steelUnder} (most {-steelMin * 100f:0.0} cm). The soot sheet over 5 cm above the solid at {sootOver5} spots (most {sootMax * 100f:0.0} cm, {sootAt})");
        }
        void StartWoodLog()
        {
            if (startWas.Count == 0 || Time.time < startLogT) return; startLogT = Time.time + 5f;
            float side = 0f, down = 0f; int under = 0, off = 0, left = 0; string who = "";
            foreach (var kv in startWas)
            {
                var p = kv.Key; if (p.AllAsh || !fire.W.Pieces.Contains(p) || fire.Hands.Contains(p) || p == fire.Dragged) continue; left++;
                float sd = Flat(p.Mid - kv.Value).magnitude; if (sd > side) { side = sd; who = p.Name; } down = Mathf.Max(down, kv.Value.y - p.Mid.y);
                float r = WoodFireRig.VisR(p), over = -1f; foreach (var q in new[] { p.A, p.Mid, p.B }) { float top = ModelTop(q.x, q.z, q.y + 1.5f, true); if (top > -1e8f) over = Mathf.Max(over, top - (q.y + r)); } if (over > 0.01f) under++;
                if (Flat(p.Mid - HullFireAt).magnitude > 1.2f || p.Mid.y < SeenY(p.Mid.x, p.Mid.z) - 0.1f) off++;
            }
            bool say = Mathf.Abs(side - startMaxSaid) > 0.02f || Time.time > startSaidT + 60f; if (!say) return; startMaxSaid = side; startSaidT = Time.time;
            Debug.Log($"CW hull wood (clock {(one && one.Clock != null ? one.Clock.Face : "-")}): {left} of {startWas.Count} start pieces left; moved at most {side * 100f:0} cm sideways ({who}) and {down * 100f:0} cm down from where they were laid; {under} under a drawn face; {off} off the fire's floor (over 1.2 m from its middle or under the floor he sees)");
            // HULL-SOLID-1 (measure): each start piece's underside against the solid under it, the drawn steel over or under it, and the soot sheet
            foreach (var kv in startWas)
            {
                var p = kv.Key; if (p.AllAsh || !fire.W.Pieces.Contains(p)) continue; float r = WoodFireRig.VisR(p); var m = p.Mid; float sol = SolidTop(m.x, m.z, m.y + 1f, out string sn), drawn = ModelTop(m.x, m.z, 1e9f, false); string dn = topName; float soot = ModelTop(m.x, m.z, 1e9f, true); string so = topName;
                Debug.Log($"CW hull floor: {p.Name} at ({m.x:0.00}, {m.z:0.00}), {r * 200f:0.0} cm thick: its underside {m.y - r:0.000}; the solid under it {sol:0.000} ('{sn}'), underside {(m.y - r - sol) * 100f:+0.0;-0.0} cm from it; the highest drawn steel there {drawn:0.000} ('{dn}'), {(drawn - sol) * 100f:+0.0;-0.0} cm from the solid; the highest drawn face with the soot {soot:0.000} ('{so}'), {(soot - sol) * 100f:+0.0;-0.0} cm over the solid");
            }
            foreach (var kv in startWas)
            {
                var p = kv.Key; if (p.AllAsh || !fire.W.Pieces.Contains(p)) continue; var m = p.Mid; string st = ""; var hs = Physics.RaycastAll(new Vector3(m.x, m.y + 1f, m.z), Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore); System.Array.Sort(hs, (a, b) => a.distance.CompareTo(b.distance));
                foreach (var h in hs) { var c = h.collider; if (c is CharacterController || c.name == "body keep-out") continue; st += $" '{c.name}'{(c.attachedRigidbody ? (c.attachedRigidbody.isKinematic ? " (wood, held still)" : " (wood, free)") : "")} {(h.point.y - m.y) * 100f:+0.0;-0.0} cm;"; }
                Debug.Log($"CW hull floor: every solid face over and under the middle of {p.Name} ({WoodFireRig.VisR(p) * 200f:0.0} cm thick as drawn), top down, against its middle:{st} the fine ground {(G(m.x, m.z) - m.y) * 100f:+0.0;-0.0} cm");
            }
            if (!floorSaid && Time.time > floorAt) { floorSaid = true; FloorSay(); }
        }
        float startSaidT;
        void HearthTick()
        {
            if (!S.feedLays || !HullNightLaid || ProbeHearthOff) { StartWoodLog(); return; }
            if (!hearthSeen) { hearthSeen = true; for (int pass = 0; pass < 2; pass++) foreach (var p in HullFireWood) { if (pass == 1 && p == HullFireWood[0]) continue; Vector3 a = p.A, b = p.B; if (pass == 0) a.y = b.y = -1e6f; /* first all on the bare floor, then each over the ones before */ RestLine(p, ref a, ref b, pass == 0); LayStill(p, a, b); hearth[p] = (a, b); }
                // FREE-WOOD-2 (the director 12-28: "rule 1 take out"): laid on the floor he sees, as before; from here the hull fire's start wood is free wood like any other, not held as it burns down
                if (S.freeStartWood && !ProbeHoldStart) { startWas.Clear(); foreach (var p in HullFireWood) startWas[p] = p.Mid; hearth.Clear(); Debug.Log($"CW hull wood: the hull fire's {HullFireWood.Count} start pieces are laid and left free (FREE-WOOD-2)"); } }
            StartWoodLog();
            hearthGone.Clear(); hearthMoved.Clear();
            foreach (var kv in hearth)
            {
                var p = kv.Key; if (p.AllAsh || p.Held || p == fire.Dragged || fire.Hands.Contains(p) || !fire.W.Pieces.Contains(p)) { hearthGone.Add(p); continue; }
                if (Flat(p.A - kv.Value.a).magnitude > 0.01f || Flat(p.B - kv.Value.b).magnitude > 0.01f) hearthMoved.Add(p);
            }
            foreach (var p in hearthGone) hearth.Remove(p);
            foreach (var p in hearthMoved)
            {
                var h = hearth[p]; Vector3 a = h.a, b = h.b; RestLine(p, ref a, ref b, true); if (a.y + b.y > h.a.y + h.b.y) { a = h.a; b = h.b; } // down as what holds it burns away, never up
                hearth[p] = (a, b); LayStill(p, a, b); HearthHolds++;
            }
        }
        // a stick at rest on uneven ground: each end on the floor under it, lifted just enough to clear a hump and to lie on the wood it crosses
        // (underOnly: only the wood that lies lower than it does now, not what lies on it)
        void RestLine(WoodPiece p, ref Vector3 a, ref Vector3 b, bool underOnly)
        {
            var g = one.Valley.Ground; float r = WoodFireRig.VisR(p), y0 = a.y, y1 = b.y, lift = 0f; a.y = RestBase(a.x, a.z) + r; b.y = RestBase(b.x, b.z) + r;
            for (int k = 1; k < 8; k++) { var q = Vector3.Lerp(a, b, k / 8f); lift = Mathf.Max(lift, RestBase(q.x, q.z) + r - q.y); }
            Vector3 fa = Flat(a), fb = Flat(b); float len = Mathf.Max(1e-4f, (fb - fa).magnitude);
            foreach (var o in fire.W.Pieces)
            {
                if (o == p || o.Held || o.AllAsh) continue; Vector3 oa = Flat(o.A), ob = Flat(o.B); WoodFire.Closest(fa, fb, oa, ob, out var c1, out var c2); float rr = r + WoodFireRig.VisR(o), d = (c2 - c1).magnitude; if (d >= rr) continue;
                float s = (c1 - fa).magnitude / len, ol = (ob - oa).magnitude, oy = Mathf.Lerp(o.A.y, o.B.y, ol > 1e-4f ? (c2 - oa).magnitude / ol : 0.5f); if (underOnly && oy > Mathf.Lerp(y0, y1, s)) continue;
                lift = Mathf.Max(lift, oy + Mathf.Sqrt(rr * rr - d * d) - Mathf.Lerp(a.y, b.y, s));
            }
            a.y += lift; b.y += lift;
        }
        void LayStill(WoodPiece p, Vector3 a, Vector3 b) => Wood(WoodAsk.Still(p, a, b)); // it was not laid anew
        // the hot part of any fire's wood nearest the crosshair, m from it (its point, or its line of sight); fills hotSegs
        Vector3? probeAim; public float HotNear(WoodPiece p, out Vector3 at)
        {
            var aim = probeAim ?? fire.AimPoint; var eye = one.Valley.Camera.Cam.transform; float near = float.MaxValue; at = aim; hotSegs.Clear();
            foreach (var o in fire.W.Pieces)
            {
                if (o == p || o.Held) continue;
                for (int i = 0; i < o.S.Length; i++)
                {
                    if (o.S[i].S != SegState.Burning && o.S[i].S != SegState.Ember) continue;
                    WoodFire.SegEnds(o, i, out var a, out var b); hotSegs.Add((a, b, o.R, (o.S[i].S == SegState.Burning ? 1f : 0.5f) * Mathf.Clamp01(o.S[i].Kg0 > 0f ? o.S[i].Kg / o.S[i].Kg0 : 0f))); WoodFire.Closest(eye.position, eye.position + eye.forward * 8f, a, b, out var l1, out var l2);
                    float d = Mathf.Min(Flat((a + b) * 0.5f - aim).magnitude, probeAim != null ? 9f : (l2 - l1).magnitude * S.feedOnM / Mathf.Max(0.05f, S.feedLookM)); if (d < near) { near = d; at = (a + b) * 0.5f; }
                }
            }
            return near;
        }
        // CW-20 (Lead 12-23): the words "on the fire" are said only for wood the crash lays on the hot wood (the same test, S.feedOnM)
        bool LandsOnFire(WoodPiece p) => !S.feedLays || !CrashLaid || HotNear(p, out _) <= S.feedOnM;
        // probe only: a piece laid as his hand lays it with the crosshair on this point
        public bool ProbeLay(WoodPiece p, Vector3 aim) { if (S.freeFedWood) { Wood(WoodAsk.Again(p, aim, p.B - p.A)); freed[p] = (Time.time, p.Mid, p.Mid); catchWait[p] = Time.time; return true; } probeAim = aim; var sw = System.Diagnostics.Stopwatch.StartNew(); int tc = topCalls; bool ok = LayOnFire(p); sw.Stop(); Debug.Log($"CW feed: {sw.Elapsed.TotalMilliseconds:0.0} ms to work out the resting place of 1 fed piece(s) (the bot's lay): {topCalls - tc} reads of the drawn crash model's faces, {hotSegs.Count} hot parts near"); probeAim = null; catchWait[p] = Time.time; return ok; }
        // CW-20 (Lead 12-23, "every action answers"): cold wood he put by a crash fire that will not catch says so. The rule itself is the fire's:
        // fresh wood on a flame or an ember catches; a fire with no ember left is dead and needs a flame brought to it
        readonly Dictionary<WoodPiece, float> catchWait = new Dictionary<WoodPiece, float>(); readonly List<WoodPiece> catchDone = new List<WoodPiece>(); readonly Dictionary<WoodPiece, (Vector3 at, float t)> catchRest = new Dictionary<WoodPiece, (Vector3, float)>(); public string CatchSaid { get; private set; } = "";
        void CatchTick()
        {
            if (catchWait.Count == 0) return; catchDone.Clear();
            foreach (var kv in catchWait)
            {
                var p = kv.Key; float t = Time.time - kv.Value; if (p == fire.Dragged || fire.Hands.Contains(p) || !fire.W.Pieces.Contains(p) || t > 120f) { catchDone.Add(p); continue; } if (p.Held && t < 3f) continue; /* still falling: the hold counts it as held until it rests; on hard ground it can creep for many seconds, so he is answered after 3 */
                if (p.AnyHot) { catchDone.Add(p); if (t > 3f) Told($"the {p.Name} caught"); continue; }
                if (t < 1.2f) continue; // it comes to rest first
                // the 'will not catch' fault (the director's play 12-28: 22 of 80 pieces told so, many 4 to 6 cm from hot wood): free wood was judged 1.2 s after he let go, still rolling. It is judged once it has lain still (1 cm) for 2 s
                if (!catchRest.TryGetValue(p, out var cr) || (p.Mid - cr.at).magnitude > 0.01f) { catchRest[p] = (p.Mid, Time.time); continue; } if (Time.time - cr.t < 2f) continue;
                float gap = 9f, place = 9f; foreach (var o in fire.W.Pieces) { if (o == p || o.Held || !o.AnyHot) continue; for (int i = 0; i < o.S.Length; i++) { if (o.S[i].S != SegState.Burning && o.S[i].S != SegState.Ember) continue; WoodFire.SegEnds(o, i, out var a, out var b); WoodFire.Closest(a, b, p.A, p.B, out var c1, out var c2); gap = Mathf.Min(gap, Mathf.Max(0f, (c2 - c1).magnitude - o.R - p.R)); } }
                if (gap <= fire.W.Set.contactGapM) { if (t < S.noCatchSayS) continue; catchDone.Add(p); if (Flat(p.Mid - one.Valley.Player.transform.position).magnitude < 8f) Told($"the {p.Name} has not caught: it needs a flame"); continue; }
                void Near(Vector3 f) { WoodFire.Closest(p.A, p.B, f, f + Vector3.up * 0.01f, out var e1, out _); place = Mathf.Min(place, Flat(e1 - f).magnitude); }
                for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++) if (FireWood[i].Count > 0) Near(FirePoints[i]); if (HullNightLaid) Near(HullFireAt);
                Debug.Log($"CW wood: the {p.Name} at rest cold ({t:0.0} s after he let go, still for 2 s), {gap:0.00} m from hot wood, {place:0.00} m from a crash fire's middle"); catchDone.Add(p); if (gap <= S.feedOnM) Told($"the {p.Name} lies beside the fire: it will not catch there"); else if (place <= S.feedOnM) Told($"the fire is out: the {p.Name} will not catch, it needs a flame");
            }
            foreach (var p in catchDone) { catchWait.Remove(p); catchRest.Remove(p); }
        }
        void Told(string m) { CatchSaid = m; fire.Say(m, 5f); Debug.Log($"CW told (clock {(one && one.Clock != null ? one.Clock.T : -1f):0}): {m}"); }
        // NIGHT-DEATH-2 (Lead 12-28, logging only): what each fire near him does. Every 10 s a line for the hull fire and for every crash fire within 15 m of him; a line the second a fire's
        // flames die and the second its last ember dies; a line for every piece he fed, the second it catches or 60 s on if it has not. A fire = the wood within 1.2 m of its place.
        float fireLogAt, fireLog10At; readonly Dictionary<string, int> fireLogState = new Dictionary<string, int>(); readonly Dictionary<WoodPiece, float> fedLog = new Dictionary<WoodPiece, float>(); readonly List<WoodPiece> fedDone = new List<WoodPiece>();
        public string FireRead(Vector3 at, out int state, out float kw)
        {
            int burn = 0, ember = 0, cold = 0, pieces = 0; kw = 0f; float kg = 0f, kg0 = 0f, thick = 0f;
            foreach (var p in fire.W.Pieces) { if (p == null || p.Held || Flat(p.Mid - at).magnitude > 1.2f) continue; pieces++; thick = Mathf.Max(thick, p.Cm); foreach (var g in p.S) { kg += g.Kg; kg0 += g.Kg0; if (g.S == SegState.Burning) { burn++; kw += g.Kw; } else if (g.S == SegState.Ember) { ember++; kw += g.Kw; } else if (g.S == SegState.Cold) cold++; } }
            state = burn > 0 ? 2 : ember > 0 ? 1 : 0;
            return $"{(state == 2 ? "FLAMES" : state == 1 ? "EMBERS only" : "OUT")}, {kw:0.0} kW, {pieces} pieces (thickest {thick:0.0} cm), parts burning {burn} / ember {ember} / cold {cold}, wood left {(kg0 > 0f ? kg / kg0 * 100f : 0f):0} % ({kg:0.00} kg)";
        }
        // PLAY-FIX-3 (log only): everything DRAWN over or round the hull fire, whatever it belongs to: its name, whether it is solid, its highest face over the fire's place
        void HullOverLog()
        {
            var f = HullFireAt; float wood = -1e9f; foreach (var p in HullFireWood) if (p != null) wood = Mathf.Max(wood, (p.A.y + p.B.y) * 0.5f); string o = "";
            var pts = new[] { Vector3.zero, new Vector3(0.3f, 0f, 0f), new Vector3(-0.3f, 0f, 0f), new Vector3(0f, 0f, 0.3f), new Vector3(0f, 0f, -0.3f) };
            foreach (var mr in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (!mr.enabled) continue; var b = mr.bounds; if (f.x < b.min.x - 0.3f || f.x > b.max.x + 0.3f || f.z < b.min.z - 0.3f || f.z > b.max.z + 0.3f || b.min.y > f.y + 3f || b.max.y < f.y - 1f) continue;
                var mf = mr.GetComponent<MeshFilter>(); var m = mf ? mf.sharedMesh : null; if (!m) continue; string tops = "not readable";
                if (m.isReadable)
                {
                    var v = m.vertices; var t = m.triangles; var tm = mr.transform.localToWorldMatrix; for (int i = 0; i < v.Length; i++) v[i] = tm.MultiplyPoint3x4(v[i]); tops = ""; bool any = false;
                    foreach (var d in pts)
                    {
                        float x = f.x + d.x, z = f.z + d.z, top = -1e9f, low = 1e9f;
                        for (int i = 0; i + 2 < t.Length; i += 3)
                        {
                            Vector3 a = v[t[i]], c = v[t[i + 1]], e = v[t[i + 2]]; float den = (c.z - e.z) * (a.x - e.x) + (e.x - c.x) * (a.z - e.z); if (Mathf.Abs(den) < 1e-9f) continue;
                            float u = ((c.z - e.z) * (x - e.x) + (e.x - c.x) * (z - e.z)) / den, w = ((e.z - a.z) * (x - e.x) + (a.x - e.x) * (z - e.z)) / den, q = 1f - u - w; if (u < 0f || w < 0f || q < 0f) continue;
                            float y = u * a.y + w * c.y + q * e.y; if (y > f.y + 3f) continue; top = Mathf.Max(top, y); low = Mathf.Min(low, y);
                        }
                        tops += top < -1e8f ? " -" : $" {(top - wood) * 100f:0}" + (low < top - 0.01f ? $"({(low - wood) * 100f:0})" : ""); any |= top > -1e8f;
                    }
                    if (!any) continue;
                }
                var col = mr.GetComponent<Collider>(); string path = mr.name; for (var t2 = mr.transform.parent; t2 && path.Length < 90; t2 = t2.parent) path = t2.name + "/" + path;
                o += $"\n   {path}: {(col ? (col.enabled ? "SOLID" : "collider off") : "NOT solid")}, shader {(mr.sharedMaterial && mr.sharedMaterial.shader ? mr.sharedMaterial.shader.name : "none")}; its highest (lowest) face under 3 m, cm over the wood's middle, at the fire and 0.3 m east/west/north/south:{tops}";
            }
            Debug.Log($"CW hull over: the hull fire at ({f.x:0.00}, {f.z:0.00}), wood's middle {wood:0.00} m, fine ground {G(f.x, f.z):0.00}, coarse ground {T.Gen.Height(f.x, f.z):0.00}; drawn over or round it:" + (o == "" ? " nothing" : o));
        }
        // PLAY-FIX-4 (Lead 12-28): no soot sheet hangs over the solid under it. Every point of every SCORCH_ sheet is pressed down to SootOverM over the highest solid thing under it
        // (a collider of the crash model, or the fine ground); points that lie lower stay. The soot is not made solid. Done 2 s after he wakes, behind the black, when the model is whole.
        public const float SootOverM = 0.03f, SootCutM = 0.6f; public string SootNote { get; private set; } = "";
        void SootPress() { var tmS = System.Diagnostics.Stopwatch.StartNew(); SootPressIn(); TmAdd("SootPress", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void SootPressIn()
        {
            if (!crashRoot) return; Physics.SyncTransforms(); int sheets = 0, moved = 0, pts = 0, cut = 0;
            var cutAt = new List<Vector3>(); for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++) if (FireWood[i].Count > 0) cutAt.Add(FirePoints[i]); if (HullNightLaid) cutAt.Add(HullFireAt);
            float SegD(Vector3 p0, Vector3 a0, Vector3 b0) { Vector2 pp = new Vector2(p0.x, p0.z), aa = new Vector2(a0.x, a0.z), bb = new Vector2(b0.x, b0.z); var ab = bb - aa; float tt = ab.sqrMagnitude > 1e-9f ? Mathf.Clamp01(Vector2.Dot(pp - aa, ab) / ab.sqrMagnitude) : 0f; return (pp - (aa + ab * tt)).magnitude; } float most = 0f; string worst = "";
            foreach (var mf in crashRoot.GetComponentsInChildren<MeshFilter>())
            {
                if (!mf.name.StartsWith("SCORCH_") || !mf.sharedMesh || !mf.sharedMesh.isReadable) continue; var m = mf.mesh; var v = m.vertices; var t = mf.transform; bool any = false; sheets++;
                for (int i = 0; i < v.Length; i++)
                {
                    var w = t.TransformPoint(v[i]); pts++; if (T.Ground == null || !T.Ground.Contains(w.x, w.z)) continue; float solid = G(w.x, w.z);
                    foreach (var h in Physics.RaycastAll(new Vector3(w.x, w.y + 0.05f, w.z), Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.transform.IsChildOf(crashRoot) && h.point.y > solid) solid = h.point.y;
                    float over = w.y - solid; if (over <= SootOverM + 0.001f) continue;
                    if (over > most) { most = over; worst = $"{mf.name} at ({w.x:0.0}, {w.z:0.0})"; }
                    w.y = solid + SootOverM; v[i] = t.InverseTransformPoint(w); moved++; any = true;
                }
                // its faces are a metre wide and bridge the dips between their corners (seed 1, F5: 12 cm over thin sticks): at each fire's wood the soot is cut away, the fire lies on the bare floor
                var tr = m.triangles; var keep = new List<int>(tr.Length); var wv = new Vector3[v.Length]; for (int i = 0; i < v.Length; i++) wv[i] = t.TransformPoint(v[i]);
                for (int i = 0; i + 2 < tr.Length; i += 3)
                {
                    Vector3 a = wv[tr[i]], b = wv[tr[i + 1]], c = wv[tr[i + 2]]; bool drop = false;
                    foreach (var f in cutAt)
                    {
                        if (f.x < Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - SootCutM || f.x > Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + SootCutM || f.z < Mathf.Min(a.z, Mathf.Min(b.z, c.z)) - SootCutM || f.z > Mathf.Max(a.z, Mathf.Max(b.z, c.z)) + SootCutM) continue;
                        float den = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z); bool inside = false; if (Mathf.Abs(den) > 1e-9f) { float u = ((b.z - c.z) * (f.x - c.x) + (c.x - b.x) * (f.z - c.z)) / den, w2 = ((c.z - a.z) * (f.x - c.x) + (a.x - c.x) * (f.z - c.z)) / den; inside = u >= 0f && w2 >= 0f && u + w2 <= 1f; }
                        float dmin = Mathf.Min(SegD(f, a, b), Mathf.Min(SegD(f, b, c), SegD(f, c, a))); if (inside || dmin < SootCutM) { drop = true; break; }
                    }
                    if (drop) cut++; else { keep.Add(tr[i]); keep.Add(tr[i + 1]); keep.Add(tr[i + 2]); }
                }
                if (keep.Count != tr.Length) { m.vertices = v; m.triangles = keep.ToArray(); any = true; }
                if (any) { m.vertices = v; m.RecalculateNormals(); m.RecalculateBounds(); }
            }
            SootNote = $"{moved} of {pts} points of {sheets} soot sheets hung more than {SootOverM * 100f:0} cm over the solid under them and are pressed down to it; the worst hung {most * 100f:0} cm ({worst}); {cut} soot faces within {SootCutM:0.0} m of the {cutAt.Count} fires are cut away"; Debug.Log("CW soot: " + SootNote);
        }
        // PLAY-FIX-4 (2, the director 12-28: "it seem all wood are under the wreck 3D"): after the soot is pressed, every group of start wood (each crash fire, the pile, each lying piece) with a drawn
        // face over it: under a plate (the face over 35 cm above the ground) the pile or the lying piece goes sideways to open sky within 3 m; then, what a low face still covers is lifted onto it and held
        void WoodOntoSeen() { var tmS = System.Diagnostics.Stopwatch.StartNew(); WoodOntoSeenIn(); TmAdd("WoodOntoSeen", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void WoodOntoSeenIn()
        {
            var groups = new List<(string name, List<WoodPiece> w, bool isFire)>(); var taken = new HashSet<WoodPiece>(HullFireWood);
            for (int i = 0; i < FireWood.Count; i++) if (FireWood[i].Count > 0) { groups.Add((i < FireNames.Count ? FireNames[i] : "F?", FireWood[i], true)); taken.UnionWith(FireWood[i]); }
            if (PileWood.Count > 0) { groups.Add(("pile", PileWood, false)); taken.UnionWith(PileWood); }
            foreach (var p in myWood) if (p != null && !taken.Contains(p)) groups.Add(("lying wood", new List<WoodPiece> { p }, false));
            int lifted = 0, movedN = 0; string o = "";
            foreach (var (name, w, isFire) in groups)
            {
                string over = "";
                void Read(out float need, out float high, out Vector3 mid)
                {
                    need = 0f; high = 0f; mid = Vector3.zero; int k = 0;
                    foreach (var p in w) { if (p == null || p.Held || !fire.W.Pieces.Contains(p)) continue; float r = WoodFireRig.VisR(p); mid += p.Mid; k++; foreach (var q in new[] { p.A, p.Mid, p.B }) { float top = ModelTop(q.x, q.z, q.y + 1.5f, true); if (top < -1e8f) continue; need = Mathf.Max(need, top - (q.y - r)); if (top - SeenY(q.x, q.z) > 0.08f) { high = Mathf.Max(high, top - G(q.x, q.z)); over = topName; } } } /* high: a drawn face with nothing solid under it (a plate, a sheet); a snow bank has its solid twin and is no cover: the wood is laid on it */
                    if (k > 0) mid /= k;
                }
                Read(out float need, out float high, out var c); if (need <= 0.005f) continue;
                if (isFire) continue; /* the soot is cut away at the fires (SootPress); a fire under a plate was moved by FireSpot */
                if (high > 0.12f)
                {
                    bool found = false; var to = c;
                    bool Wide(Vector3 q0) { for (int j = 0; j < 9; j++) { float x = q0.x + (j == 0 ? 0f : Mathf.Sin(j * Mathf.PI / 4f) * 0.65f), z = q0.z + (j == 0 ? 0f : Mathf.Cos(j * Mathf.PI / 4f) * 0.65f); if (ModelTop(x, z, 1e9f, true) > SeenY(x, z) + 0.04f) return false; } return true; } /* nothing drawn over the solid ground for the whole length of a 1.1 m piece */
                    for (float r = 0.5f; r <= 5f + 0.01f && !found; r += 0.5f) for (int k = 0; k < 16 && !found; k++) { float an = k * Mathf.PI / 8f; var q = c + new Vector3(Mathf.Sin(an), 0f, Mathf.Cos(an)) * r; if (!Wide(q) || !SpotClear(null, q, G(q.x, q.z)) || Mathf.Abs(G(q.x, q.z) - G(c.x, c.z)) > 1.2f || (HullNightLaid && (Flat(q - HullFireAt).magnitude < 1.2f || Flat(q - HullBodyAt).magnitude < 1f))) continue; bool hot = false; foreach (var f in FirePoints) if (Flat(q - f).magnitude < 1.5f) hot = true; if (hot) continue; to = q; found = true; }
                    if (found)
                    {
                        var d = Flat(to - c); d.y = G(to.x, to.z) - G(c.x, c.z); foreach (var p in w) { if (p == null || p.Held) continue; Wood(WoodAsk.Shift(p, d)); }
                        movedN++; o += $" [{name}: under a drawn face of {over} {high * 100f:0} cm over the ground, MOVED {Flat(to - c).magnitude:0.0} m to open sky at ({to.x:0.0}, {to.z:0.0})]"; if (w == PileWood) { to.y = G(to.x, to.z); PileAt = to; }
                        Read(out need, out high, out c); if (need <= 0.005f) continue;
                    }
                    else o += $" [{name}: under a drawn face of {over} {high * 100f:0} cm over the ground and NO open spot within 5 m]";
                }
                int k2 = 0; bool heldAny = false; float upMost = 0f;
                foreach (var p in w)
                {
                    if (p == null || p.Held) continue; float r = WoodFireRig.VisR(p), y = -1e9f; bool drawnOnly = false;
                    foreach (var q in new[] { p.A, p.Mid, p.B }) { float sd = SeenY(q.x, q.z), top = ModelTop(q.x, q.z, q.y + 1.5f, true); if (top > sd + 0.08f) drawnOnly = true; y = Mathf.Max(y, Mathf.Max(sd, top)); }
                    y += r + 0.01f + k2 * 2f * r * 0.5f; k2++; upMost = Mathf.Max(upMost, y - p.Mid.y); Wood(WoodAsk.Put(p, new Vector3(p.A.x, y, p.A.z), new Vector3(p.B.x, y, p.B.z), !drawnOnly, true)); heldAny |= drawnOnly;
                }
                lifted++; o += $" [{name}: laid again on the top over it, up to {upMost * 100f:0} cm higher{(heldAny ? ", HELD (nothing solid under that face)" : ", on solid")}]";
            }
            Debug.Log($"CW wood onto the seen top: {groups.Count} groups of start wood read; {movedN} moved to open sky, {lifted} lifted" + (o == "" ? "" : ":" + o));
        }
        // PLAY-FIX-4 (3): the watchdog. Every piece of start wood with a drawn face of the crash model (soot too) over its middle or an end is named
        void WoodUnderLog()
        {
            int n = 0, under = 0; string o = "";
            string Group(WoodPiece p) { if (HullFireWood.Contains(p)) return "hull fire"; if (PileWood.Contains(p)) return "pile"; for (int i = 0; i < FireWood.Count; i++) if (FireWood[i].Contains(p)) return i < FireNames.Count ? FireNames[i] : "F?"; return "lying wood"; }
            foreach (var p in myWood)
            {
                if (p == null || p.Held || !fire.W.Pieces.Contains(p)) continue; n++; float r = WoodFireRig.VisR(p), worst = 0f; string wn = "";
                foreach (var q in new[] { p.A, (p.A + p.B) * 0.5f, p.B }) { float top = ModelTop(q.x, q.z, q.y + 1.5f, true); if (top > -1e8f && top - (q.y + r) > worst) { worst = top - (q.y + r); wn = topName; } }
                if (worst > 0.005f) { under++; if (under <= 30) o += $" [{Group(p)}: {p.Name} {p.Cm:0.0} cm at ({p.Mid.x:0.0}, {p.Mid.z:0.0}), a drawn face of {wn} {worst * 100f:0} cm over its top]"; }
            }
            Debug.Log($"CW wood under: {under} of {n} pieces of start wood have a drawn face of the crash model over their top" + (under == 0 ? "" : ":" + o));
        }
        GE.Survival.Camp.WindShelter feltWs;
        public string FireNameOf(Vector3 at)
        {
            string n = "a fire he made"; float best = 1.5f; if (HullNightLaid && Flat(at - HullFireAt).magnitude < best) { best = Flat(at - HullFireAt).magnitude; n = "hull fire"; }
            for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++) { float d = Flat(at - FirePoints[i]).magnitude; if (FireWood[i].Count > 0 && d < best) { best = d; n = i < FireNames.Count ? FireNames[i] : "F?"; } }
            return n;
        }
        void FireLogTick()
        {
            if (!CrashLaid || fire == null || fire.W == null || one == null || one.Valley == null || !one.Valley.Player || Time.time < fireLogAt) return; fireLogAt = Time.time + 1f;
            GE.Survival.Camp.PlayLog.FireNameAt = FireNameOf; GE.Survival.Camp.PlayLog.HullFireRead = () => { if (!HullNightLaid) return (-1f, ""); FireRead(HullFireAt, out int hs, out float hk); return (hk, hs == 2 ? "flames" : hs == 1 ? "embers" : "out"); };
            var he = one.Valley.Player.transform.position; bool ten = Time.time >= fireLog10At; if (ten) fireLog10At = Time.time + 10f; float clock = one.Clock != null ? one.Clock.T : -1f; string line = "";
            void One(string name, Vector3 at)
            {
                float d = Flat(at - he).magnitude; bool near = d <= 15f || name == "hull fire"; if (!near && !fireLogState.ContainsKey(name)) return;
                string r = FireRead(at, out int st, out _);
                if (fireLogState.TryGetValue(name, out int was) && st < was) Debug.Log($"CW fire log (clock {clock:0}): {name} {(st == 1 ? "FLAMES DIED, embers left" : was == 2 ? "FLAMES DIED and no ember left: OUT" : "LAST EMBER DIED: OUT")}; he is {d:0.0} m from it; now {r}");
                else if (fireLogState.ContainsKey(name) && st > was) Debug.Log($"CW fire log (clock {clock:0}): {name} {(st == 2 ? "FLAMES AGAIN" : "embers again")}; now {r}");
                fireLogState[name] = st; if (ten && near) line += $" [{name}, {d:0.0} m from him: {r}]";
            }
            if (HullNightLaid) One("hull fire", HullFireAt);
            for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++) if (FireWood[i].Count > 0) One(i < FireNames.Count ? FireNames[i] : "F?", FirePoints[i]);
            if (ten && line != "") Debug.Log($"CW fire log (clock {clock:0}):" + line);
            if (ten && one && one.Snow && one.Snow.Weather != null && T && T.Player)
            { // WARMTH-SWING-1 (Lead 12-28, logging only): every number the felt number is made of, where he stands
                var rd = one.Snow.Now; if (!feltWs) feltWs = FindAnyObjectByType<GE.Survival.Camp.WindShelter>(); var wk = T.Player.GetComponent<Core.Walker>(); var pp = T.Player.transform.position;
                Debug.Log($"CW felt log (clock {clock:0}): he at ({pp.x:0.0}, {pp.z:0.0}) feels {rd.FeltC:0.0} C = air {rd.AirC:0.0} - wind chill {rd.ChillC:0.0} + fire heat {rd.HeatC:0.0} + clothes {rd.ClothesC:0.0} - wet {rd.WetC:0.0}; the weather's open wind {one.Snow.Weather.WindMs:0.0} m/s (its own added part {one.Snow.Weather.WindAdd:0.0}), the zone's night wind now {ZoneWindNow:0.0} m/s (zone share {ZoneShare:0.00}, on {ZoneWindOn}), the wind at his body {rd.WindMs:0.0} m/s, his shelter {rd.Shelter:0.00}; the fire heat's share kept in the wind {(feltWs ? feltWs.KeepNow : -1f):0.00}{(feltWs && feltWs.RawHeat(pp + Vector3.up * 1.2f) is float raw ? $" (before the wind {raw:0.0} C)" : "")}; wet {(wk ? wk.Wet : 0f):0.00}; phase {(ns ? ns.Phase : "?")}; frames since the last row: mean {(frameN > 0 ? frameSum / frameN * 1000f : 0f):0.0} ms, worst {frameWorst * 1000f:0} ms, {frameN} frames; {SeenLine(pp)}");
                frameSum = frameWorst = 0f; frameN = 0;
            }
            foreach (var p in hearth.Keys) if (!fedLog.ContainsKey(p)) { if (HullFireWood.Contains(p)) { fedLog[p] = float.MaxValue; continue; } fedLog[p] = Time.time; string fn = FireNameOf(p.Mid); FireRead(p.Mid, out int fs, out float fk); Debug.Log($"CW fire log (clock {clock:0}): FED the {p.Name}, {p.Cm:0.0} cm x {p.Len:0.00} m, water {p.Wet * 100f:0} % of its wood, {(p.AnyHot ? "already hot" : "cold")}, at ({p.Mid.x:0.0}, {p.Mid.z:0.0}), {Flat(p.Mid - HullFireAt).magnitude:0.0} m from the hull fire's place; laid on: {fn}, which then had {(fs == 2 ? "FLAMES" : fs == 1 ? "EMBERS only" : "NOTHING HOT")} ({fk:0.0} kW with this piece)"); }
            fedDone.Clear();
            foreach (var kv in fedLog)
            {
                var p = kv.Key; float t = Time.time - kv.Value; if (t < 0f) continue; if (!fire.W.Pieces.Contains(p)) { fedDone.Add(p); continue; }
                bool hot = p.AnyHot; if (!hot && t < 60f) continue;
                float gap = 9f; int touchFlame = 0, touchEmber = 0; float heat = 0f; bool can = false; foreach (var g in p.S) { heat = Mathf.Max(heat, g.Heat); can |= g.CanCatch; if (g.HotTouch == 1) touchFlame++; else if (g.HotTouch == 2) touchEmber++; }
                foreach (var o in fire.W.Pieces) { if (o == p || o.Held || !o.AnyHot) continue; for (int i = 0; i < o.S.Length; i++) { if (o.S[i].S != SegState.Burning && o.S[i].S != SegState.Ember) continue; WoodFire.SegEnds(o, i, out var a, out var b); WoodFire.Closest(a, b, p.A, p.B, out var c1, out var c2); gap = Mathf.Min(gap, Mathf.Max(0f, (c2 - c1).magnitude - GE.Survival.Core.SizeLook.Wood * (o.R + p.R))); } }
                Debug.Log(hot ? $"CW fire log (clock {clock:0}): the fed {p.Name} on {FireNameOf(p.Mid)} CAUGHT {t:0} s after it was laid" : $"CW fire log (clock {clock:0}): the fed {p.Name} on {FireNameOf(p.Mid)} has NOT CAUGHT 60 s after it was laid: its hottest part is at {heat * 100f:0} % of catching, water {p.Wet * 100f:0} %, {(gap > 8f ? "no hot wood is left anywhere near it" : $"the nearest hot wood is {gap * 100f:0.0} cm from it (touching = {fire.W.Set.sureGapM * 100f:0} cm or less)")}, parts a flame touches {touchFlame}, parts an ember touches {touchEmber}, {(can ? "can catch" : "cannot catch (nothing hot within reach)")}");
                fedDone.Add(p);
            }
            foreach (var p in fedDone) fedLog[p] = float.MaxValue; // said once
        }
        bool LayOnFire(WoodPiece p)
        {
            var aim = probeAim ?? fire.AimPoint; var eye = one.Valley.Camera.Cam.transform; float near = HotNear(p, out var at);
            if (near > S.feedOnM)
            {
                float ad = float.MaxValue, rd = float.MaxValue; Vector3 hm = Vector3.zero; foreach (var h in hotSegs) { var c = (h.a + h.b) * 0.5f; hm += c / hotSegs.Count; ad = Mathf.Min(ad, Flat(c - aim).magnitude); WoodFire.Closest(eye.position, eye.position + eye.forward * 8f, h.a, h.b, out var l1, out var l2); rd = Mathf.Min(rd, (l2 - l1).magnitude); }
                Debug.Log($"CW feed: NOT laid, the {p.Name} was let go too far from the flames: crosshair point {ad * 100f:0} cm, line of sight {rd * 100f:0} cm from the nearest of {hotSegs.Count} hot parts; the fire's middle as counted {Flat(fire.FedAt - aim).magnitude * 100f:0} cm from the crosshair; hot wood's middle {Flat(hm - HullFireAt).magnitude * 100f:0} cm from where the fire was laid, crosshair {Flat(aim - HullFireAt).magnitude * 100f:0} cm"); return false;
            }
            // FEED-LAG-2 (b; the director 12-28: "it didnt land where I want it to land.. and it snap to some place else"): the piece comes to rest ON his aim point, not on the best hot part some way off.
            // His aim point: the crosshair's point; if that lies past the fire (his line of sight crosses the hot wood and meets the floor beyond), the point of his line nearest the hot wood.
            // It keeps the way he held it, or the smallest of five turns from that which makes it touch hot wood and lie level. Heights: the floor he sees and the wood it crosses (RestLine)
            { float adAim = float.MaxValue, rdMin = float.MaxValue; Vector3 onRay = aim; foreach (var h in hotSegs) { adAim = Mathf.Min(adAim, Flat((h.a + h.b) * 0.5f - aim).magnitude); WoodFire.Closest(eye.position, eye.position + eye.forward * 8f, h.a, h.b, out var l1, out var l2); float rdd = (l2 - l1).magnitude; if (rdd < rdMin) { rdMin = rdd; onRay = l1; } }
              if (probeAim == null && adAim > S.feedOnM && rdMin < float.MaxValue) aim = onRay; }
            hotSegs.RemoveAll(h => Flat((h.a + h.b) * 0.5f - aim).magnitude > 1.5f);
            var held = Flat(p.B - p.A); Vector3 d0 = held.sqrMagnitude > 1e-4f ? held.normalized : Vector3.forward; float sure = fire.W.Set.sureGapM, best = float.MaxValue, gapB = 9f; Vector3 bA = aim, bB = aim;
            foreach (float turn in FeedTurns)
            {
                var dir = Quaternion.Euler(0f, turn, 0f) * d0; var a = aim - dir * (p.Len * 0.5f); var b = aim + dir * (p.Len * 0.5f); a.y = b.y = aim.y; RestLine(p, ref a, ref b, false);
                float gap = 9f; float touch = 0f; foreach (var q in hotSegs) { WoodFire.Closest(q.a, q.b, a, b, out var c1, out var c2); float g = Mathf.Max(0f, (c2 - c1).magnitude - q.r - p.R); gap = Mathf.Min(gap, g); if (g <= sure) touch += q.left; }
                // it touches hot wood if a turn can make it; as much of it as can be; level; turned as little as can be from the way he holds it
                float score = (gap > sure ? 10f + gap * 10f : 0f) - 0.3f * Mathf.Min(touch, 2f) + Mathf.Abs(a.y - b.y) + 0.4f * Mathf.Abs(turn) / 90f;
                if (score < best) { best = score; bA = a; bB = b; gapB = gap; }
            }
            if (best == float.MaxValue) return false;
            if (Vector3.Dot(Flat(bB - bA), held) < 0f) { var sw = bA; bA = bB; bB = sw; } // the same end stays the same end
            FeedAimOffM = Flat((bA + bB) * 0.5f - aim).magnitude; FeedsLaid++; FeedGapM = gapB; FeedMid = (bA + bB) * 0.5f;
            // (c): eased from his hand to that place over feedEaseS, held all the way (no free fall, no one-frame snap). The bot's lay is set at once
            if ((probeAim != null && !probeEase) || S.feedEaseS <= 0.01f) { LayStill(p, bA, bB); TwinTo(p); hearth[p] = (bA, bB); }
            else { easing.RemoveAll(e => e.p == p); easing.Add((p, p.A, p.B, bA, bB, Time.time)); LayStill(p, p.A, p.B); TwinTo(p); }
            Debug.Log($"CW feed: the {p.Name} laid on his aim point ({FeedAimOffM * 100f:0} cm from it), {gapB * 100f:0.0} cm from hot wood{(gapB > sure ? " (it does NOT touch hot wood there: it catches or not by the fire's own rule)" : "")}, crosshair {near * 100f:0} cm from hot wood");
            return true;
        }
        // probe only (never in play; -cwFeedOnce): FEED-LAG-2's own measure. 3 s after the wreck stands whole a cold wreck piece is let go 1 m up and 0.6 m aside of an aim point 12 cm off the hull fire's
        // middle, then of one at the nearest crash fire, laid by the same rule as his hand's, eased; the ms, where it came to rest and whether it is held are written
        IEnumerator ProbeFeedOnce()
        {
            yield return new WaitForSeconds(3f);
            for (int n = 0; n < 2; n++)
            {
                Vector3 f = HullFireAt; string name = "the hull fire"; if (n == 1) { float bd = 1e9f; for (int i = 0; i < FirePoints.Count; i++) { float d = Flat(FirePoints[i] - HullFireAt).magnitude; if (d < bd) { bd = d; f = FirePoints[i]; name = FireNames[i]; } } }
                var aim = f + new Vector3(0.1f, 0f, 0.07f); aim.y = RestBase(aim.x, aim.z) + 0.05f; var p = WreckWood(false, aim + new Vector3(0.6f, 1f, 0.3f), Vector3.right, false);
                if (S.freeFedWood) { Debug.Log($"CW feed probe, {name}: a cold piece let go over ({aim.x:0.00}, {aim.z:0.00}), {Flat(aim - f).magnitude * 100f:0} cm from the fire's middle (FREE-WOOD-1: it drops and settles by the wood's own physics)"); ProbeLay(p, aim); yield return new WaitForSeconds(4f); Debug.Log($"CW feed probe, {name}: 5 s after, it lies at ({p.Mid.x:0.00}, {p.Mid.y:0.00}, {p.Mid.z:0.00}), {Flat(p.Mid - aim).magnitude * 100f:0} cm from where it was let go; hot {p.AnyHot}"); continue; }
                probeAim = aim; var sw = System.Diagnostics.Stopwatch.StartNew(); int tc = topCalls; var was = p.Mid;
                // as his hand's lay: eased (the bot's own lay is set at once)
                bool ok; { probeEase = true; ok = LayOnFire(p); probeEase = false; } sw.Stop(); probeAim = null; int frame = Time.frameCount;
                Debug.Log($"CW feed probe, {name}: laid {ok}; {sw.Elapsed.TotalMilliseconds:0.00} ms to work out the resting place, {topCalls - tc} reads of the drawn crash model, {hotSegs.Count} hot parts near; let go {Flat(was - aim).magnitude * 100f:0} cm aside and {(was.y - aim.y) * 100f:0} cm over his aim point; its resting place is {FeedAimOffM * 100f:0} cm from his aim point, {FeedGapM * 100f:0.0} cm from hot wood");
                yield return null; float d1 = Flat(p.Mid - was).magnitude; yield return new WaitForSeconds(0.1f); float dh = Flat(p.Mid - aim).magnitude; yield return new WaitForSeconds(0.4f);
                Debug.Log($"CW feed probe, {name}: one frame after it had moved {d1 * 100f:0} cm; 0.1 s after it was {dh * 100f:0} cm from the aim point; 0.5 s after {Flat(p.Mid - aim).magnitude * 100f:0} cm sideways from the aim point, its middle {(p.Mid.y - RestBase(p.Mid.x, p.Mid.z)) * 100f:0} cm over the floor he sees, held by the hearth rule {hearth.ContainsKey(p)}");
                yield return new WaitForSeconds(1f);
            }
        }
        bool probeEase;
        // HULL-NIGHT-BUGS-1 A (probe only, never in play; -cwStickDrop): twigs, sticks, branches and logs are let go 1 m up over a 1 m grid on every soot sheet within 15 m of a fire
        // and in a ring round every fire; 6 s later each piece that rests with a drawn face of the crash model over its top is counted, by face and by place
        static bool stickDropRan; public static bool StickDropDone { get; private set; } public static int StickDropUnder { get; private set; } = -1;
        IEnumerator ProbeStickDrop()
        {
            yield return new WaitForSeconds(3f); ModelTop(0f, 0f);
            var fires = new List<(Vector3 at, string name)>(); for (int i = 0; i < FirePoints.Count; i++) fires.Add((FirePoints[i], i < FireNames.Count ? FireNames[i] : "F?")); if (HullNightLaid) fires.Add((HullFireAt, "the hull fire"));
            string Place(Vector3 q) { float bd = 15f; string n = "a lane over 15 m from a fire"; foreach (var (at, name) in fires) { float d = Flat(at - q).magnitude; if (d < bd) { bd = d; n = name; } } return n; }
            var pts = new List<Vector3>(); var all = new Bounds(HullFireAt, Vector3.zero); foreach (var (b, _, _, st, _) in topMeshes) if (st) all.Encapsulate(b);
            for (float z = Mathf.Floor(all.min.z); z <= all.max.z; z += 1f) for (float x = Mathf.Floor(all.min.x); x <= all.max.x; x += 1f)
            { float t = ModelTop(x, z, 1e9f, true); if (t < -1e8f || !topName.StartsWith("SCORCH_")) continue; var q = new Vector3(x, 0f, z); bool near = false; foreach (var (at, _) in fires) if (Flat(at - q).magnitude < 15f) near = true; if (near) pts.Add(q); }
            int sootPts = pts.Count; foreach (var (at, _) in fires) for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f; pts.Add(new Vector3(at.x + Mathf.Sin(a) * 0.9f, 0f, at.z + Mathf.Cos(a) * 0.9f)); }
            string[] kinds = { "stick", "twig", "log", "branch" }; int under = 0, n = 0, moved = 0, roofed = 0; var byFace = new SortedDictionary<string, int>(); var byPlace = new SortedDictionary<string, int>(); var byKind = new SortedDictionary<string, int>(); var dropAt = new SortedDictionary<string, int>(); string detail = ""; float fell = 0f;
            Debug.Log($"CW stick drop: {pts.Count} places ({sootPts} on a 1 m grid over the soot sheets within 15 m of a fire, 8 round each of {fires.Count} fires); a piece is let go 1 m over each");
            bool digOnly = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwDigOnly") >= 0;
            for (int i0 = 0; i0 < pts.Count && !digOnly; i0 += 40)
            {
                var batch = new List<(WoodPiece p, Vector3 at)>();
                for (int i = i0; i < pts.Count && i < i0 + 40; i++)
                {
                    var q = pts[i]; if (T.Ground == null || !T.Ground.Contains(q.x, q.z)) continue; string kind = kinds[i % 4]; float len = 0.7f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
                    float ang = (i * 37 % 180) * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Sin(ang), 0f, Mathf.Cos(ang)); q.y = LayY(q.x, q.z);
                    var p = Wood(WoodAsk.Lay(kind, 0f, len, q, dir, true));
                    var b = fire.Bodies != null ? fire.Bodies.Of(p) : null; if (b != null) { b.Lift(1f); b.Settle(); } batch.Add((p, q));
                }
                yield return new WaitForFixedUpdate(); yield return new WaitForFixedUpdate(); foreach (var (p, q) in batch) fell = Mathf.Max(fell, p.Mid.y - q.y);
                yield return new WaitForSeconds(6f);
                foreach (var (p, q) in batch)
                {
                    if (!fire.W.Pieces.Contains(p)) continue; n++; float r = WoodFireRig.VisR(p), worst = 0f; string wn = ""; Vector3 wq = p.Mid; if (Flat(p.Mid - q).magnitude > 1f) moved++;
                    foreach (var c in new[] { p.A, (p.A + p.B) * 0.5f, p.B }) { float top = ModelTop(c.x, c.z, c.y + 1.5f, true); if (top > -1e8f && top - (c.y + r) > worst) { worst = top - (c.y + r); wn = topName; wq = c; } }
                    string pl = Place(p.Mid); dropAt[pl] = (dropAt.TryGetValue(pl, out int d0) ? d0 : 0) + 1;
                    if (worst > 0.3f) { float gy0 = G(wq.x, wq.z), sol0 = gy0; foreach (var h in Physics.RaycastAll(new Vector3(wq.x, wq.y + 2f, wq.z), Vector3.down, 6f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.attachedRigidbody && h.point.y > sol0 && h.point.y < wq.y + 0.5f) sol0 = h.point.y; if (wq.y - r - sol0 > -0.03f) { roofed++; worst = 0f; } } // lying on the solid in the open air under a roof or a leaning panel: not under a face
                    if (worst > 0.005f)
                    {
                        under++; byFace[wn] = (byFace.TryGetValue(wn, out int a0) ? a0 : 0) + 1; byPlace[pl] = (byPlace.TryGetValue(pl, out int a1) ? a1 : 0) + 1; byKind[p.Kind] = (byKind.TryGetValue(p.Kind, out int a2) ? a2 : 0) + 1;
                        if (under <= 40) { float gy = G(wq.x, wq.z), sol = gy; foreach (var h in Physics.RaycastAll(new Vector3(wq.x, wq.y + 2f, wq.z), Vector3.down, 6f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.attachedRigidbody && h.point.y > sol && h.point.y < wq.y + 0.5f) sol = h.point.y;
                          detail += $" [{pl}: {p.Kind} {p.Cm:0} cm at ({wq.x:0.0}, {wq.z:0.0}): {wn} {worst * 100f:0.0} cm over its top; its underside {(wq.y - r - sol) * 100f:0.0} cm over the solid under it, the face {(worst + 2f * r + wq.y - r - sol) * 100f:0.0} cm over that solid, the ground {(sol - gy) * 100f:0} cm under that solid]"; }
                    }
                    Wood(WoodAsk.Take(p));
                }
                yield return null;
            }
            string J(SortedDictionary<string, int> d) { string o = ""; foreach (var kv in d) o += $" {kv.Key} {kv.Value};"; return o.Length > 0 ? o : " none"; }
            // the director 12-28: 'wood should fall again when the snow under it is dug away or melt'. A stick and a log at rest on open snow; the snow under them is taken away; do they drop?
            { object go = T.Ground; var gd = go as GE.Survival.Core.GroundData; Vector3 at = Vector3.zero; bool found = false;
              for (float rr = 8f; rr < 30f && !found; rr += 2f) for (int a8 = 0; a8 < 12 && !found; a8++) { var q = HullFireAt + Quaternion.Euler(0f, a8 * 30f, 0f) * Vector3.forward * rr; if (T.Ground.Contains(q.x, q.z) && OpenSky(q.x, q.z) && ModelTop(q.x, q.z, 1e9f, true) < -1e8f && NearFire(q, 5f, out _) == false) { at = q; found = true; } }
              if (gd == null || !found) Debug.Log("CW dig drop: no open spot or no ground data, not run");
              else
              {
                var made = new List<WoodPiece>(); int ki = 0; foreach (string kind in new[] { "stick", "log", "stick", "twig", "stick", "branch", "stick", "log", "stick", "twig" }) { float len = 0.7f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len; var q = at + Vector3.right * ((ki % 5) * 0.5f - 1f) + Vector3.forward * ((ki / 5) * 1.0f - 0.5f); ki++; q.y = G(q.x, q.z); var p = Wood(WoodAsk.Lay(kind, 0f, len, q, Vector3.forward, true)); var b = fire.Bodies != null ? fire.Bodies.Of(p) : null; if (b != null) { b.Lift(0.2f); b.Settle(); } made.Add(p); }
                yield return new WaitForSeconds(8f); var y0 = new List<float>(); var fz = new List<bool>(); foreach (var p in made) { y0.Add(p.Mid.y); var b0 = fire.Bodies != null ? fire.Bodies.Of(p) : null; fz.Add(b0 != null && b0.Frozen); } float g0 = G(at.x, at.z); var gp = new List<float>(); foreach (var p in made) gp.Add(G(p.Mid.x, p.Mid.z)); var lowGap = new List<float>(); foreach (var p in made) { var b1 = fire.Bodies != null ? fire.Bodies.Of(p) : null; float lg = 9f; if (b1 != null) for (int k = 0; k < 7; k++) { var q7 = Vector3.Lerp(b1.A, b1.B, k / 6f); lg = Mathf.Min(lg, q7.y - b1.RadiusM - G(q7.x, q7.z)); } lowGap.Add(lg); } var overF = new List<float>(); var underF = new List<float>(); foreach (var p in made) { var b1 = fire.Bodies != null ? fire.Bodies.Of(p) : null; float of = -9f, uf = 9f; if (b1 != null) for (int k = 0; k < 7; k++) { var q7 = Vector3.Lerp(b1.A, b1.B, k / 6f); float ft = FloorTop(q7.x, q7.z); of = Mathf.Max(of, ft - G(q7.x, q7.z)); if (ft > -1e8f) uf = Mathf.Min(uf, q7.y - b1.RadiusM - ft); } overF.Add(of); underF.Add(uf); } var wl = new List<string>(); int held0 = 0; if (fire.Bodies != null) { fire.Bodies.Rest.WakeLog = wl; held0 = fire.Bodies.Rest.HeldBySnow; }
                int ci = Mathf.RoundToInt((at.x - gd.Origin.x) / gd.Cell), cj = Mathf.RoundToInt((at.z - gd.Origin.y) / gd.Cell), span = Mathf.CeilToInt(2.5f / gd.Cell); float took = 0f; for (int j = cj - span; j <= cj + span; j++) for (int i = ci - span; i <= ci + span; i++) took += -gd.AddSnow(i, j, -0.25f);
                yield return new WaitForSeconds(8f); string o = ""; for (int i = 0; i < made.Count; i++) o += $" {made[i].Kind} {(y0[i] - made[i].Mid.y) * 100f:0.0} cm ({(fz[i] ? "at rest" : "NOT yet at rest")} when dug; the snow under its middle went down {(gp[i] - G(made[i].Mid.x, made[i].Mid.z)) * 100f:0.0} cm; before the dig the lowest of the 7 points the rule keeps along it was {lowGap[i] * 100f:0.0} cm over the snow (the rule wakes it only if one was under 3 cm); {(overF[i] > -8f ? $"the wreck floor read lies up to {overF[i] * 100f:0.0} cm over the snow along it and its lowest point is {underF[i] * 100f:0.0} cm over that floor" : "no wreck floor read along it")}; its underside now {(made[i].Mid.y - WoodFireRig.VisR(made[i]) - G(made[i].Mid.x, made[i].Mid.z)) * 100f:0.0} cm over the snow)"; 
                Debug.Log($"CW dig drop: at ({at.x:0.0}, {at.z:0.0}) the snow went down {(g0 - G(at.x, at.z)) * 100f:0.0} cm under ten pieces let go 8 s before; they dropped:{o}. Wakes the rest rule logged: {wl.Count} [{string.Join(" | ", wl)}]; held back as buried by snow: {(fire.Bodies != null ? fire.Bodies.Rest.HeldBySnow - held0 : -1)}; bury rule {(fire.Bodies != null && fire.Bodies.Rest.Bury ? "on" : "off")}"); if (fire.Bodies != null) fire.Bodies.Rest.WakeLog = null; foreach (var p in made) Wood(WoodAsk.Take(p));
              } }
            StickDropUnder = under; StickDropDone = true;
            Debug.Log($"CW stick drop RESULT: {under} of {n} pieces rest with a drawn face over their top (more than 0.5 cm; {roofed} more lie on the solid in the open air under a roof or leaning part over 30 cm up, not counted); let go {fell:0.00} m up; {moved} came to rest over 1 m from where they were let go. By face:{J(byFace)} By place:{J(byPlace)} By kind:{J(byKind)} Pieces counted by place:{J(dropAt)}");
            if (detail.Length > 0) Debug.Log("CW stick drop detail:" + detail);
        }
        // SLOW-SPOT-1 (logging only): what was there when the frames fell. Lamps, flakes, robots, the nearest fire, and the memory (Windows' own count of free memory, and what Unity holds)
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)] struct MemStat { public uint len, load; public ulong totalPhys, availPhys, totalPage, availPage, totalVirt, availVirt, availExt; }
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MemStat m);
        FireLampShadows seenFls; GE.Survival.Swarm.SwarmRig seenSwarm;
        string SeenLine(Vector3 pp)
        {
            try
            {
                if (!seenFls) seenFls = FindAnyObjectByType<FireLampShadows>(); if (!seenSwarm) seenSwarm = FindAnyObjectByType<GE.Survival.Swarm.SwarmRig>();
                int lit = 0, near = 0; foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.enabled && l.intensity > 0.01f) { lit++; if ((l.transform.position - pp).magnitude < l.range + 20f) near++; }
                int flakes = 0; foreach (var ps in flakeRoofDone) if (ps) flakes += ps.particleCount;
                int nf = -1; float nd = 1e9f; for (int i = 0; i < FirePoints.Count; i++) { float d = Flat(FirePoints[i] - pp).magnitude; if (d < nd) { nd = d; nf = i; } }
                float kw = 0f; if (nf >= 0 && fire) foreach (var g in fire.W.Groups) if (Flat(g.At - FirePoints[nf]).magnitude < 2f) kw += g.Kw;
                string mem = "free memory not read"; if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) { var m = new MemStat { len = 64 }; if (GlobalMemoryStatusEx(ref m)) mem = $"free memory {m.availPhys / 1073741824.0:0.00} GB of {m.totalPhys / 1073741824.0:0.0} GB ({m.load} % in use)"; }
                return $"seen: lights lit {lit} ({near} in reach of him), fire lamps {(seenFls ? seenFls.Lamps : -1)}, casting shadows {(seenFls ? seenFls.Shadowed : -1)}; flakes alive {flakes}; robots alive {(seenSwarm ? seenSwarm.Alive : -1)}, dead or gone {(seenSwarm ? seenSwarm.Count - seenSwarm.Alive : -1)}; nearest fire {(nf >= 0 ? $"{FireName(nf)} {nd:0.0} m, {kw:0.0} kW" : "none")}; {mem}, Unity holds {UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / 1073741824.0:0.00} GB, graphics {UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / 1073741824.0:0.00} GB";
            }
            catch (System.Exception e) { return "seen: not read (" + e.GetType().Name + ")"; }
        }
        // probe only (never in play; -cwSlowSpot, with the night probe holding him between F3 and F5): SLOW-SPOT-1's measure. From 205 s of play (his slow spot was clock 1453 to 1474) four states are held 12 s each,
        // three rounds: plain, the flakes' solid test off, the fire lamps' shadows off, both off. Mean and worst frame ms of each, the first 2 s of a state left out
        public static bool SlowSpotDone; public static Vector3 SlowSpotAt; public static float SlowSpotYaw;
        public void ProbeSlowSpot() { var a = FirePoints[Mathf.Max(0, FireIndex("F3"))]; var b = FirePoints[Mathf.Max(0, FireIndex("F5"))]; var m = (a + b) * 0.5f; var f4 = FirePoints[Mathf.Max(0, FireIndex("F4"))]; var d = Flat(f4 - m); if (d.magnitude < 1f) d = Flat(a - m); SlowSpotAt = m; SlowSpotYaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; StartCoroutine(SlowSpotRun()); }
        IEnumerator SlowSpotRun()
        {
            float t0 = Time.time; while (Time.time - t0 < 200f) yield return null;
            var fls = FindAnyObjectByType<GE.Survival.FireScene.FireLampShadows>(); string[] names = { "plain", "flakes test OFF", "fire shadows OFF", "both OFF" }; var sum = new double[4]; var n = new int[4]; var worst = new float[4];
            string fires = ""; for (int i = 0; i < FirePoints.Count; i++) { float dm = Flat(FirePoints[i] - SlowSpotAt).magnitude; if (dm < 40f) { float kw = 0f; foreach (var g in fire.W.Groups) if (Flat(g.At - FirePoints[i]).magnitude < 2f) kw += g.Kw; fires += $" {FireName(i)} {dm:0} m {kw:0.0} kW;"; } }
            int flakes = 0; foreach (var ps in flakeRoofDone) if (ps) flakes += ps.particleCount;
            Debug.Log($"CW slow spot: he stands at ({SlowSpotAt.x:0.0}, {SlowSpotAt.z:0.0}) between F3 and F5 looking at F4, {Time.time - t0:0} s of play; fires within 40 m:{fires} fire lamps {(fls ? fls.Lamps : -1)}, casting shadows {(fls ? fls.Shadowed : -1)} (at most {(fls ? fls.maxShadowed : -1)}); flakes alive {flakes}");
            for (int round = 0; round < 3; round++) for (int k = 0; k < 4; k++)
            {
                bool fl = k == 0 || k == 2, sh = k == 0 || k == 1; foreach (var ps in flakeRoofDone) if (ps) { var c = ps.collision; c.enabled = fl; } if (fls) fls.shadowsOn = sh;
                float ts = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - ts < 12f) { yield return null; if (Time.realtimeSinceStartup - ts > 2f) { float ms = Time.unscaledDeltaTime * 1000f; sum[k] += ms; n[k]++; worst[k] = Mathf.Max(worst[k], ms); } }
            }
            foreach (var ps in flakeRoofDone) if (ps) { var c = ps.collision; c.enabled = true; } if (fls) fls.shadowsOn = true; flakes = 0; foreach (var ps in flakeRoofDone) if (ps) flakes += ps.particleCount;
            for (int k = 0; k < 4; k++) Debug.Log($"CW slow spot: {names[k]}: mean {sum[k] / Mathf.Max(1, n[k]):0.00} ms, worst {worst[k]:0} ms, {n[k]} frames in 30 s");
            Debug.Log($"CW slow spot: at the end {Time.time - t0:0} s of play, flakes alive {flakes}, fire lamps casting shadows {(fls ? fls.Shadowed : -1)}"); SlowSpotDone = true;
        }
        static readonly float[] FeedTurns = { 0f, 30f, -30f, 60f, -60f, 90f }; public float FeedAimOffM { get; private set; } = -1f;
        readonly List<(WoodPiece p, Vector3 a0, Vector3 b0, Vector3 a1, Vector3 b1, float t0)> easing = new List<(WoodPiece, Vector3, Vector3, Vector3, Vector3, float)>();
        void TwinTo(WoodPiece p) { var t = fire.TwinOf(p); if (t == null) return; t.Thaw(); var rot = Quaternion.FromToRotation(Vector3.up, p.B - p.A); var mid = (p.A + p.B) * 0.5f; t.transform.SetPositionAndRotation(mid, rot); if (t.Body) { t.Body.position = mid; t.Body.rotation = rot; } t.Freeze(); } // the hand's own twin of it: the same place, still
        void EaseTick()
        {
            for (int i = easing.Count - 1; i >= 0; i--)
            {
                var e = easing[i]; var p = e.p; if (p.Held || p == fire.Dragged || fire.Hands.Contains(p) || !fire.W.Pieces.Contains(p)) { easing.RemoveAt(i); continue; } // taken up again: free
                float k = Mathf.Clamp01((Time.time - e.t0) / Mathf.Max(0.02f, S.feedEaseS)), sm = k * k * (3f - 2f * k); LayStill(p, Vector3.Lerp(e.a0, e.a1, sm), Vector3.Lerp(e.b0, e.b1, sm)); TwinTo(p);
                if (k >= 1f) { hearth[p] = (e.a1, e.b1); easing.RemoveAt(i); }
            }
        }
        // probe only (never in play): -cwF7 <m> lays F7 this far from the hull fire, on the line it lies on, for the Lead's question
        static float ProbeF7M { get { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-cwF7"); return i >= 0 && i + 1 < a.Length && float.TryParse(a[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float f) ? f : -1f; } }
        public float F7FromHullM { get; private set; } = -1f;
        public int SolidParts { get; private set; }
        bool Solid(string n) { if (S.solidParts != null) foreach (var s in S.solidParts) if (!string.IsNullOrEmpty(s) && n.StartsWith(s)) return true; return false; }
        public bool LdOk => Lay != null || (!Rebuilt && ModelFires.Count >= 8);
        static readonly Vector2 LdWake = new Vector2(24.06f, 31.9f); // the rebuild: his hull place in plan metres, as seed 1 was played. Plan north = the way the hauler slid
        // the plan laid on the world: the best turn-and-shift (no stretch) of the plan's wake spot and fires onto where they were laid
        public void FitPlan()
        {
            if (!LdOk) return; int n = LdRef.Length; var w = new Vector2[n]; w[0] = new Vector2(SpawnAt.x, SpawnAt.z); for (int i = 1; i < n; i++) w[i] = new Vector2(ModelFires[i - 1].x, ModelFires[i - 1].z);
            int skip = -1;
            for (int pass = 0; pass < 2; pass++)
            {
            int m = 0; ldC = wC = Vector2.zero; for (int i = 0; i < n; i++) { if (i == skip) continue; ldC += LdRef[i]; wC += w[i]; m++; } ldC /= m; wC /= m; float best = float.MaxValue;
            foreach (bool flip in new[] { false, true })
            {
                float dot = 0f, cross = 0f; for (int i = 0; i < n; i++) { if (i == skip) continue; var a = LdRef[i] - ldC; if (flip) a.y = -a.y; var b = w[i] - wC; dot += a.x * b.x + a.y * b.y; cross += a.x * b.y - a.y * b.x; }
                float ang = Mathf.Atan2(cross, dot), c = Mathf.Cos(ang), sn = Mathf.Sin(ang), worst = 0f, sum = 0f;
                for (int i = 0; i < n; i++) { if (i == skip) continue; var a = LdRef[i] - ldC; if (flip) a.y = -a.y; var q = new Vector2(a.x * c - a.y * sn, a.x * sn + a.y * c) + wC; float e = (q - w[i]).magnitude; worst = Mathf.Max(worst, e); sum += e * e; }
                if (sum < best) { best = sum; ldCos = c; ldSin = sn; ldFlip = flip; LdFitWorstM = worst; }
            }
            // one point far off the rest (the plan and the model differ there): fit again without it
            if (pass == 0) { float far = 0f; int fi = -1; for (int i = 0; i < n; i++) { var q = Ld(LdRef[i]); float e = (new Vector2(q.x, q.z) - w[i]).magnitude; if (e > far) { far = e; fi = i; } } if (far > 3f) skip = fi; else break; }
            }
            var sb = new System.Text.StringBuilder(); for (int i = 0; i < n; i++) { var q = Ld(LdRef[i]); sb.Append($"{(i == 0 ? "wake" : "F" + i)} {(new Vector2(q.x, q.z) - w[i]).magnitude:0.0}  "); }
            LdFitNote = $"the plan against the laid site, m off per point: {sb}(worst of the fitted points {LdFitWorstM:0.0}{(skip >= 0 ? $"; {(skip == 0 ? "wake" : "F" + skip)} left out of the fit, the plan and the model differ there" : "")})";
        }
        public Vector3 Ld(Vector2 p)
        {
            if (Lay != null) { var w = Lay.Stand - Lay.RightUp * (p.x - LdWake.x) - Lay.UpSlide * (p.y - LdWake.y); return new Vector3(w.x, G(w.x, w.y), w.y); } // the rebuild: the plan in the crash's own frame, no fit
            if (!LdOk) return SpawnAt; var a = p - ldC; if (ldFlip) a.y = -a.y;
            float x = a.x * ldCos - a.y * ldSin + wC.x, z = a.x * ldSin + a.y * ldCos + wC.y; return new Vector3(x, G(x, z), z);
        }

        // ================= WORLD-CW-11: the hull night =================
        // The hull-side fire (thin wreck wood, alight) in the nose, the pile of the same wood a short walk off, no log fire and no loose
        // dead wood near. All of it is the game's own wood: real pieces he hauls, one a trip (over the one-hand length).
        Coroutine hullCo;
        /// <summary>no standing spot in the hull had room: the hull night is given up for this life (the Checker 12-26: the black must not wait for it for good). He plays from where he wakes, by the start fire</summary>
        public bool HullNightGivenUp { get; private set; } /// <summary>a gate only, FORCED: no hull spot is found</summary>
        public static bool ProbeNoHullSpot;
        public bool HullNightLaid { get; private set; } public int TestCaptionsOff { get; private set; }
        public Vector3 HullBodyAt { get; private set; }   // where he sits or stands, 1.3 m from the fire
        public Vector3 HullFireAt { get; private set; }
        public Vector3 PileAt { get; private set; } public float PileTurnDeg { get; private set; }
        public string HullPart { get; private set; } = "-";
        public string HullNightNote { get; private set; } = "";
        public readonly List<WoodPiece> HullFireWood = new List<WoodPiece>(), PileWood = new List<WoodPiece>();
        public int LooseTaken { get; private set; }
        GE.Survival.Loop.LoopRig loop; int looseSeen;
        // PLAY-FIX-6 (1): the hull fire's lit wood is as thick as its flames must last (the wood fire's own burn rule, no trim); off = the wreck wood's own thickness
        public float HullFireCm { get { if (!S.longFires || fire == null || fire.W == null) return S.wreckWoodCm; var W = fire.W.Set; float playS = S.hullFireFlameH / 12f * DayClock.NightS(one.DaySettings.clock), share = 1f - Mathf.Sqrt(Mathf.Clamp01(W.emberShare)); return Mathf.Clamp(Mathf.Pow(Mathf.Max(1f, playS * W.burnSpeed / Mathf.Max(0.1f, W.fuelLastsMul) / (share * Mathf.Max(1f, W.lifeS))), 1f / Mathf.Max(0.5f, W.lifePow)), S.wreckWoodCm, 11f); } }
        public WoodPiece WreckWood(bool lit, Vector3 at, Vector3 dir, bool settle = true)
        {
            var p = Wood(WoodAsk.Lay("branch", lit ? HullFireCm : S.wreckWoodCm, S.wreckWoodLenM, at, dir, true, settle)); // carried one at a time (ArmfulSettings.CostOf)
            if (lit) Wood(WoodAsk.Light(p));
            myWood.Add(p); return p;
        }
        // PLAY-FIX-2 (the director's second play, 12-27: "these light seem to be under the model of the crash site"): the fires were laid on the fine ground, and Art's DRAWN model (plates, drifts,
        // most of it with no collider) covered them. ModelTop = the highest drawn face of the crash model over a spot (the soot and the marks left out), read from the meshes themselves.
        // A crash fire whose spot has any drawn face over the ground is moved sideways to the nearest spot with open sky (within fireOpenM, 3 m), by rule, every seed.
        const float TopCellM = 0.5f; Vector2 topMin; int topW, topH; List<int>[] topCells = new List<int>[0]; // FEED-LAG-2 (a): the drawn model's faces filed by 0.5 m cell
        Transform topFor; readonly List<(Bounds b, Vector3[] v, int[] t, bool soot, string name)> topMeshes = new List<(Bounds, Vector3[], int[], bool, string)>(); string topName = ""; public const float FireOpenM = 3f; public readonly List<string> FireSpotNotes = new List<string>();
        public float HullLaidRealT { get; private set; } public bool StartSettled { get; private set; } // START-FREEZE (the Lead 12-28): true once the work done 2 s after the hull night is laid (model reads, soot press, wood onto the seen top, floor plates) is over
        public int ModelWholeN { get; private set; } // counts each time the wreck stood whole and the start wood was laid on it (the search's extra finds wait for it)
        // PLAY-FIX-6 (3; the director 12-28: "inside the hull doesnt have snow flew in ? so we feel really shelter"): look only. The falling snow is the snow rig's one particle system; its flakes now die
        // on the first solid they meet (the hull's plates, any wreck part, rock, the ground), so none is seen under a roof. Set from here, on the snow rig's own object, once; nothing in the snow's rules changes
        float flakeRoofT; readonly List<ParticleSystem> flakeRoofDone = new List<ParticleSystem>();
        void FlakeRoofTick()
        {
            if (!S.flakesDieOnSolids || Time.time < flakeRoofT) return; flakeRoofT = Time.time + 1f; flakeRoofDone.RemoveAll(x => !x);
            foreach (var ps in FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
            {
                if (ps.name != "Falling snow" || flakeRoofDone.Contains(ps)) continue; flakeRoofDone.Add(ps);
                var c = ps.collision; c.enabled = true; c.type = ParticleSystemCollisionType.World; c.mode = ParticleSystemCollisionMode.Collision3D; c.quality = ParticleSystemCollisionQuality.Medium; c.voxelSize = 0.5f;
                c.collidesWith = ~0; c.lifetimeLoss = 1f; c.bounce = 0f; c.dampen = 1f; c.radiusScale = 0.1f; c.minKillSpeed = 1000f; c.enableDynamicColliders = false; c.maxCollisionShapes = 256; c.sendCollisionMessages = false;
                Debug.Log("CW flakes: the falling snow's flakes now die on the first solid they meet (still solids only, 0.5 m cells): none is drawn under a roof");
            }
        }
        public float ModelTop(float x, float z, float below = 1e9f, bool soot = false)
        {
            if (!crashRoot) return -1e9f; topCalls++;
            if (topFor != crashRoot)
            {
                topFor = crashRoot; topMeshes.Clear();
                foreach (var mf in crashRoot.GetComponentsInChildren<MeshFilter>())
                {
                    if (CrashWatchRocks.IsRock(mf.transform)) continue; // MODEL-TOP-1: the cover rocks hang under the crash out to 500 m and made the grid 950 m wide (29 MB, three times a start); they are asked by their own solids below
                    var mr = mf.GetComponent<MeshRenderer>(); var m = mf.sharedMesh; if (!mr || !mr.enabled || !m || !m.isReadable || mf.name.StartsWith("MRK_") || mf.name.StartsWith("PT_")) continue;
                    var v = m.vertices; var tm = mf.transform.localToWorldMatrix; for (int i = 0; i < v.Length; i++) v[i] = tm.MultiplyPoint3x4(v[i]); topMeshes.Add((mr.bounds, v, m.triangles, mf.name.StartsWith("SCORCH_"), mf.name));
                }
                { int tris = 0; var all = new Bounds(crashRoot.position, Vector3.zero); foreach (var (b, v, t, _, _) in topMeshes) { tris += t.Length / 3; all.Encapsulate(b); }
                  topMin = new Vector2(all.min.x - 1f, all.min.z - 1f); topW = Mathf.Clamp(Mathf.CeilToInt((all.size.x + 2f) / TopCellM), 1, 2000); topH = Mathf.Clamp(Mathf.CeilToInt((all.size.z + 2f) / TopCellM), 1, 2000); topCells = new List<int>[topW * topH];
                  for (int mi = 0; mi < topMeshes.Count && mi < 2048; mi++) { var (_, v, t, _, _) = topMeshes[mi]; for (int k = 0; k + 2 < t.Length && k / 3 <= 0xFFFFF; k += 3) { Vector3 a = v[t[k]], c = v[t[k + 1]], d = v[t[k + 2]];
                      int x0 = Mathf.Clamp(Mathf.FloorToInt((Mathf.Min(a.x, Mathf.Min(c.x, d.x)) - topMin.x) / TopCellM), 0, topW - 1), x1 = Mathf.Clamp(Mathf.FloorToInt((Mathf.Max(a.x, Mathf.Max(c.x, d.x)) - topMin.x) / TopCellM), 0, topW - 1), z0 = Mathf.Clamp(Mathf.FloorToInt((Mathf.Min(a.z, Mathf.Min(c.z, d.z)) - topMin.y) / TopCellM), 0, topH - 1), z1 = Mathf.Clamp(Mathf.FloorToInt((Mathf.Max(a.z, Mathf.Max(c.z, d.z)) - topMin.y) / TopCellM), 0, topH - 1);
                      for (int zz = z0; zz <= z1; zz++) for (int xx = x0; xx <= x1; xx++) { var l = topCells[xx + zz * topW]; if (l == null) topCells[xx + zz * topW] = l = new List<int>(8); l.Add((mi << 20) | (k / 3)); } } }
                  Debug.Log($"CW fire spot: the drawn crash model read: {topMeshes.Count} meshes, {tris} faces, from ({all.min.x:0}, {all.min.z:0}) to ({all.max.x:0}, {all.max.z:0}), heights {all.min.y:0.0} to {all.max.y:0.0}"); }
            }
            topName = ""; float top = CrashWatchRocks.TopAt(this, x, z, below, ref topName);
            // FEED-LAG-2 (a): only the faces filed under this point's 0.5 m cell are tested (filed once when the model is read), not every face of every mesh over it: a read cost 0.25 ms, and a feed at the hull fire made 432 to 864 of them
            int cx = Mathf.FloorToInt((x - topMin.x) / TopCellM), cz = Mathf.FloorToInt((z - topMin.y) / TopCellM); if (cx < 0 || cz < 0 || cx >= topW || cz >= topH) return top;
            var cell = topCells[cx + cz * topW]; if (cell == null) return top;
            foreach (int e in cell)
            {
                var (_, v, t, st, nm) = topMeshes[e >> 20]; if (st && !soot) continue; int i = (e & 0xFFFFF) * 3;
                Vector3 a = v[t[i]], c = v[t[i + 1]], d = v[t[i + 2]];
                if ((a.x < x && c.x < x && d.x < x) || (a.x > x && c.x > x && d.x > x) || (a.z < z && c.z < z && d.z < z) || (a.z > z && c.z > z && d.z > z)) continue;
                float den = (c.z - d.z) * (a.x - d.x) + (d.x - c.x) * (a.z - d.z); if (Mathf.Abs(den) < 1e-9f) continue;
                float u = ((c.z - d.z) * (x - d.x) + (d.x - c.x) * (z - d.z)) / den, w = ((d.z - a.z) * (x - d.x) + (a.x - d.x) * (z - d.z)) / den, q = 1f - u - w; if (u < 0f || w < 0f || q < 0f) continue;
                float y = u * a.y + w * c.y + q * d.y; if (y < below && y > top) { top = y; topName = nm; }
            }
            return top;
        }
        // PLAY-FIX-3 (the director 12-28: "the fire at the hull seam to still be under the hull"): the hull is solid already (its own drawn mesh, both sides). What lay over the hull fire is the SOOT:
        // SCORCH_Strip and SCORCH_Gouge, drawn sheets that hang 20 to 35 cm over the hull floor there, not solid; and the hearth's own lay put the wood back on the fine ground.
        // LayY = the top he sees: the solid floor, or a drawn face (soot too) up to 1 m over it. By the hull fire the wood (the fire's own and what he feeds) is laid on that and held there
        public float LayY(float x, float z) { float sd = SeenY(x, z); return Mathf.Max(sd, ModelTop(x, z, sd + 1f, true)); }
        float RestBase(float x, float z) => HullNightLaid || hullLaying ? (Flat(new Vector3(x, 0f, z) - HullFireAt).magnitude < 3f ? LayY(x, z) : G(x, z)) : G(x, z); bool hullLaying;
        public bool OpenSky(float x, float z) { if (T.Ground == null || !T.Ground.Contains(x, z)) return false; float g = G(x, z); if (ModelTop(x, z) > g + 0.04f) return false; foreach (var (dx, dz) in new[] { (0.35f, 0f), (-0.35f, 0f), (0f, 0.35f), (0f, -0.35f) }) if (ModelTop(x + dx, z + dz) > G(x + dx, z + dz) + 0.04f) return false; return true; }
        /// <summary>FIRE-LIE-1, for the checks: every lit site fire's wood against its place: the farthest piece from it, the height of the highest over it, and how many of its pieces are in flames; "" on the list "off" = it lies at its fire (within 1 m to the side)</summary>
        public List<(string name, float outM, float upM, int alight, int pieces)> FireWoodLies() { var o = new List<(string, float, float, int, int)>(); for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++) { if (FireWood[i].Count == 0) continue; float far = 0f, up = -1e9f; int hot = 0, n = 0; foreach (var p in FireWood[i]) { if (p == null) continue; n++; var m = (p.A + p.B) * 0.5f; far = Mathf.Max(far, Flat(m - FirePoints[i]).magnitude); up = Mathf.Max(up, m.y - G(FirePoints[i].x, FirePoints[i].z)); if (p.AnyHot) hot++; } if (n > 0) o.Add((FireName(i), far, up, hot, n)); } return o; }
        // FIRE-LIE-1: the steepest way from a fire's middle to the edge of its wood and a step past it, on the ground he stands on
        float FireSteep(float x, float z) { float h = G(x, z), w = 0f; for (int i = 0; i < 16; i++) { float m = i < 8 ? 0.7f : 1.5f, an = i * Mathf.PI / 4f; w = Mathf.Max(w, Mathf.Abs(G(x + Mathf.Sin(an) * m, z + Mathf.Cos(an) * m) - h) / m); } return Mathf.Atan(w) * Mathf.Rad2Deg; }
        Vector3 FireSpot(Vector3 at, string name)
        {
            float g0 = G(at.x, at.z), over0 = ModelTop(at.x, at.z) - g0; string note;
            string overS = over0 < -1e6f ? "beside (within 0.35 m of)" : (over0 * 100f).ToString("0") + " cm over the ground at";
            // the director 12-28 ("we should spawn the wood after the hull"): the spot is read over the whole lay of the wood (0.6 m round it), not only its middle, so no piece is laid under a drawn bank
            bool OpenWide(float x, float z) { if (!OpenSky(x, z)) return false; for (int j = 0; j < 8; j++) if (!OpenSky(x + Mathf.Sin(j * Mathf.PI / 4f) * 0.6f, z + Mathf.Cos(j * Mathf.PI / 4f) * 0.6f)) return false; return true; }
            if (OpenWide(at.x, at.z)) note = $"{name}: open sky at its place, not moved";
            else
            {
                bool found = false; var best = at;
                for (float r = 0.5f; r <= FireOpenM + 0.01f && !found; r += 0.5f) for (int k = 0; k < 16 && !found; k++) { float an = k * Mathf.PI / 8f; var c = at + new Vector3(Mathf.Sin(an), 0f, Mathf.Cos(an)) * r; if (!OpenWide(c.x, c.z) || Mathf.Abs(G(c.x, c.z) - g0) > 1.2f || (CrashLayout.FiresAtWreckOn && FireSteep(c.x, c.z) > CrashLayout.R.FireLieDeg) || (HullNightLaid && (Flat(c - PileAt).magnitude < 1.5f || Flat(c - HullBodyAt).magnitude < 1.5f || (AxeLaid && Flat(c - AxeAt).magnitude < 1.5f)))) continue; c.y = G(c.x, c.z); best = c; found = true; }
                note = found ? $"{name}: the drawn model stood {overS} its place; MOVED {Flat(best - at).magnitude:0.0} m to open sky at ({best.x:0.0}, {best.z:0.0})" : $"{name}: the drawn model stands {over0 * 100f:0} cm over the ground at its place and NO open spot lies within {FireOpenM:0} m: left where it was";
                at = best;
            }
            FireSpotNotes.Add(note); Debug.Log("CW fire spot: " + note + $"; the wood is laid on the fine ground there, {Mathf.Max(0f, ModelTop(at.x, at.z) - G(at.x, at.z)) * 100f:0} cm of drawn model over it"); return at;
        }
        // PLAY-FIX-1 (1): the fire's own PlaceAt lays wood on the fine ground alone, so in the hull the fire lay under the hull floor (the director's play, seed 1: the glow came from under the floor).
        // The hull fire's wood is laid on the surface he sees: the hull floor or the fine ground, whichever is higher, and on the wood under it.
        public float SeenY(float x, float z) => Mathf.Max(StandY(x, z), G(x, z));
        public string HullFireNote { get; private set; } = "";
        WoodPiece HullWood(Vector3 at, Vector3 dir)
        {
            var p = WreckWood(true, at, dir); dir.y = 0f; dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector3.forward;
            var a = at - dir * (p.Len * 0.5f); var b = at + dir * (p.Len * 0.5f); float r = WoodFireRig.VisR(p);
            float solid = Mathf.Max(SeenY(a.x, a.z), Mathf.Max(SeenY(b.x, b.z), SeenY(at.x, at.z))), lim = solid + 1f, seen = Mathf.Max(solid, Mathf.Max(ModelTop(a.x, a.z, lim, true), Mathf.Max(ModelTop(b.x, b.z, lim, true), ModelTop(at.x, at.z, lim, true)))), was = (p.A.y + p.B.y) * 0.5f - r - WoodBodies.DropM;
            float y = Mathf.Max(fire.RestY(a, b, r, p), seen + r) + WoodBodies.DropM;
            bool drawnOnly = seen > solid + 0.02f; /* PLAY-FIX-2: a drawn face with nothing solid under the wood (a drift drawn over a gap): the piece is held where it is laid, or it would fall through */ if (y > p.A.y + 0.005f) Wood(WoodAsk.Put(p, new Vector3(p.A.x, y, p.A.z), new Vector3(p.B.x, y, p.B.z), !drawnOnly, false));
            HullFireNote += $"{(HullFireNote == "" ? "" : "; ")}piece {HullFireWood.Count + 1}: the surface he sees {seen:0.00} m (ground {G(at.x, at.z):0.00}, solid floor {solid:0.00}{(drawnOnly ? ", a DRAWN face over it: the piece is held, not dropped" : "")}), laid on the ground alone its underside was {(was - seen) * 100f:+0;-0} cm from it, laid now {((p.A.y + p.B.y) * 0.5f - r - seen) * 100f:+0;-0} cm";
            return p;
        }
        // PLAY-FIX-1 (5), the director 12-27: "at the hull there is no tree ... we need to have plenty of tree so it is easy to learn about tending fire ... procedural generated through seed".
        // Standing dead trees and lying deadwood round his hull place, by rule and seed: the world's own kinds (the axe rig's dead tree with its deadfall; sticks and logs of the fire's own kinds).
        // Clear of the hull, both fires, the pile, the axe, the bench and his way out; on the fine ground. The numbers are the sheet's zone.start.* rows (Lead stand-ins).
        readonly List<WoodAxe.Standing> hullTrees = new List<WoodAxe.Standing>(); bool hullWoodDone; float hullWoodT = -1f; public string HullWoodNote { get; private set; } = ""; public int HullTreesN => hullTrees.Count;
        void HullWoodReset() { var ax = axe13 ? axe13 : FindAnyObjectByType<WoodAxe>(); foreach (var t in hullTrees) { if (t == null) continue; if (ax) ax.Trees.Remove(t); if (t.Go) Destroy(t.Go.gameObject); t.Go = null; } hullTrees.Clear(); hullWoodDone = false; hullWoodT = -1f; HullWoodNote = ""; }
        void HullWoodTick()
        {
            if (hullWoodDone || !HullNightLaid || !CrashLaid || !T || !T.Player || !ns || fire == null || fire.W == null) return;
            if (hullWoodT < 0f) hullWoodT = Time.time; if (!AxeLaid && Time.time - hullWoodT < 4f) return; // after the axe has its place (or 4 s)
            hullWoodDone = true; if (!axe13) axe13 = FindAnyObjectByType<WoodAxe>(); if (!axe13) { HullWoodNote = "no axe rig: no trees planted"; Debug.LogWarning("CW hull wood: " + HullWoodNote); return; }
            var rng = new System.Random(T.Seed * 9176 + 431); var home = HullBodyAt; var NS = ns.Settings; var lying = new List<Vector3>(); var bench = Core.CraftAsk.BenchAt; if (bench == Vector3.zero && BenchSpotSet) bench = BenchSpotAt; // the reserved bench spot is kept clear of lying wood before a bench stands
            float WayDist(Vector3 c) { float best = 1e9f; if (wakeWay != null) for (int k = 1; k < wakeWay.Count; k++) { var a = Flat(wakeWay[k - 1]); var b = Flat(wakeWay[k]) - a; float L2 = b.sqrMagnitude, t = L2 > 1e-4f ? Mathf.Clamp01(Vector3.Dot(Flat(c) - a, b) / L2) : 0f; best = Mathf.Min(best, (Flat(c) - a - b * t).magnitude); } return best; }
            bool Free(Vector3 c, float fromFire, float fromWay, float fromThings, float gap, float half, float high) // half as wide and as high as the thing: it may not lie on a find or hide one
            {
                if (T.Ground == null || !T.Ground.Contains(c.x, c.z) || !SpotClear(T.Player, c, G(c.x, c.z))) return false;
                if (Mathf.Abs(G(c.x + 0.7f, c.z) - G(c.x - 0.7f, c.z)) > 1f || Mathf.Abs(G(c.x, c.z + 0.7f) - G(c.x, c.z - 0.7f)) > 1f) return false; // not on a bank side
                if (Flat(c - HullFireAt).magnitude < fromFire) return false; foreach (var f in FirePoints) if (Flat(c - f).magnitude < fromFire) return false;
                if (Flat(c - PileAt).magnitude < fromThings || (AxeLaid && Flat(c - AxeAt).magnitude < fromThings) || (bench != Vector3.zero && Flat(c - bench).magnitude < fromThings) || Flat(c - home).magnitude < fromThings) return false;
                if (WayDist(c) < fromWay) return false; if (CrashFinds.Spoils(c, half, high)) return false; // FINDS-VIEW-1
                foreach (var t in hullTrees) if (Flat(t.At - c).magnitude < gap) return false; foreach (var l in lying) if (Flat(l - c).magnitude < 1f) return false;
                if (Lay?.Lane is CrashLane ln) { var c2 = new Vector2(c.x, c.z); foreach (var d in ln.Lying) if (CrashLane.Seg(c2, new Vector2(d.A.x, d.A.z), new Vector2(d.B.x, d.B.z)) < 0.5f) return false; foreach (var s in ln.Stubs) if (Vector2.Distance(s.At, c2) < 0.5f) return false; } // nor in a felled trunk of the lane or its stump
                return true;
            }
            Vector3 Ring(float lo, float hi) { float d = Mathf.Sqrt(Mathf.Lerp(lo * lo, hi * hi, (float)rng.NextDouble())), an = (float)rng.NextDouble() * Mathf.PI * 2f; var c = home + new Vector3(Mathf.Sin(an), 0f, Mathf.Cos(an)) * d; c.y = T.Ground != null && T.Ground.Contains(c.x, c.z) ? G(c.x, c.z) : c.y; return c; }
            int want = Mathf.RoundToInt(S.hullTreesN), nearN = Mathf.Min(want, Mathf.RoundToInt(S.hullTreesNearN)), near = 0; float lo = S.hullTreeMinM, hi = Mathf.Max(lo + 1f, S.hullTreeMaxM), nearM = Mathf.Clamp(S.hullTreesNearM, lo + 1f, hi);
            for (int i = 0; i < want; i++)
                for (int t = 0; t < 60; t++)
                {
                    var c = i < nearN ? Ring(lo, nearM) : Ring(lo, hi); if (!Free(c, 4f, 2f, 2f, 2.5f, 0.35f, 50f)) continue;
                    var tree = axe13.PlantAt(c, NS.snagCm * Mathf.Lerp(0.85f, 1.1f, (float)rng.NextDouble()), NS.snagTopCm, NS.snagH * Mathf.Lerp(0.85f, 1.15f, (float)rng.NextDouble()), "dead tree");
                    hullTrees.Add(tree); if (ns.Fall != null) ns.Fall.Add(tree, true); if (Flat(c - home).magnitude <= nearM) near++; break;
                }
            int lieN = Mathf.RoundToInt(S.hullLyingN), laid = 0;
            for (int i = 0; i < lieN; i++)
                for (int t = 0; t < 60; t++)
                {
                    var c = Ring(S.hullLyingMinM, Mathf.Max(S.hullLyingMinM + 1f, S.hullLyingMaxM)); string kind = i % 2 == 0 ? "stick" : "log"; float len = 0.7f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
                    if (!Free(c, 2.5f, 1f, 1.2f, 1f, 0.5f * len, 0.5f)) continue;
                    var dir = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f) * Vector3.forward; var p = Wood(WoodAsk.Lay(kind, 0f, len, c, dir, true)); myWood.Add(p);
                    lying.Add(c); laid++; break;
                }
            float nearest = 1e9f; foreach (var t in hullTrees) nearest = Mathf.Min(nearest, Flat(t.At - home).magnitude);
            HullWoodNote = $"{hullTrees.Count} of {want} dead trees stand {lo:0} to {hi:0} m from his hull place ({near} within {nearM:0} m, the nearest at {(hullTrees.Count > 0 ? nearest : -1f):0.0} m); {laid} of {lieN} sticks and logs lie {S.hullLyingMinM:0} to {S.hullLyingMaxM:0} m from it; seed {T.Seed}";
            Debug.Log("CW hull wood: " + HullWoodNote);
        }
        // the standable, roofed floor of the three hull parts, 0.25 m cells (reached from outside on foot); tall = 1.8 m of head room
        public string HullCellsNote { get; private set; } = "";
        public List<(string part, Vector3 at, bool tall)> HullCells()
        {
            var res = new List<(string, Vector3, bool)>(); const float cell = 0.25f; HullCellsNote = "";
            foreach (var col in HullWalls)
            {
                var rr = col.GetComponent<Renderer>(); if ((!rr && Lay == null) || (col.name != "HULL_Mid" && col.name != "HULL_Nose" && col.name != "HULL_Tail")) continue;
                var b = rr ? rr.bounds : col.bounds; int nx = Mathf.CeilToInt(b.size.x / cell) + 8, nz = Mathf.CeilToInt(b.size.z / cell) + 8; var free = new bool[nx * nz]; var roof = new bool[nx * nz]; var tall = new bool[nx * nz];
                float x0 = b.min.x - 4 * cell, z0 = b.min.z - 4 * cell;
                bool Bank(Collider c) => c && (c.name.StartsWith("COL_") || c.name.StartsWith("BERM_")); bool Hit(Collider c) => c && crashRoot && c.transform.IsChildOf(crashRoot) && !Bank(c); var onBank = new bool[nx * nz]; var ys = new float[nx * nz];
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
                {
                    float x = x0 + i * cell, z = z0 + j * cell, y = T.Gen.Height(x, z);
                    // ART-BANK-1: a solid drift wedge in a hull end is ground he walks over, not a wall; no fire and no seat is put on one
                    { float wy = y; foreach (var hit in Physics.RaycastAll(new Vector3(x, y + 6f, z), Vector3.down, 7f, ~0, QueryTriggerInteraction.Ignore)) if (Bank(hit.collider) && hit.point.y > wy) wy = hit.point.y; onBank[j * nx + i] = wy > y + 0.05f; y = wy; }
                    // the Lead 12-24: the steel floor may stand bare over the snow in the middle of a hull: he stands on it there
                    if (Physics.Raycast(new Vector3(x, y + 1f, z), Vector3.down, out var fl, 1.3f, ~0, QueryTriggerInteraction.Ignore) && Hit(fl.collider) && fl.normal.y > 0.7f && fl.point.y > y) y = fl.point.y; ys[j * nx + i] = y;
                    bool Free(float top) { foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.45f, z), new Vector3(x, y + top - 0.3f, z), 0.3f)) if (Hit(c)) return false; return true; }
                    bool rf = false; foreach (var hit in Physics.RaycastAll(new Vector3(x, y + 0.3f, z), Vector3.up, 12f)) if (Hit(hit.collider) && hit.collider.name.StartsWith("HULL_")) { rf = true; break; }
                    bool cr = Free(1.1f); free[j * nx + i] = cr; tall[j * nx + i] = cr && Free(1.8f); roof[j * nx + i] = rf;
                }
                var seen = new bool[nx * nz]; var q = new Queue<int>();
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) if ((i == 0 || j == 0 || i == nx - 1 || j == nz - 1) && tall[j * nx + i]) { seen[j * nx + i] = true; q.Enqueue(j * nx + i); }
                while (q.Count > 0) { int k = q.Dequeue(), j = k / nx; foreach (var d in new[] { 1, -1, nx, -nx }) { int n = k + d; if (n < 0 || n >= nx * nz || seen[n] || !tall[n]) continue; /* WORLD-CW-12: reached STANDING (1.8 m of head room all the way; it was 1.1 m, a gap he cannot walk through) */ if ((d == 1 || d == -1) && n / nx != j) continue; seen[n] = true; q.Enqueue(n); } }
                { int nr = 0, nt = 0, ns = 0, nb = 0; for (int k = 0; k < nx * nz; k++) if (roof[k]) { nr++; if (tall[k]) nt++; if (seen[k]) ns++; if (onBank[k]) nb++; } HullCellsNote += $"{rr.name}: {nr} roofed cells, {nt} with standing room, {ns} reached from outside, {nb} on a snow wedge. "; }
                for (int k = 0; k < nx * nz; k++) if (seen[k] && roof[k] && !onBank[k]) { float x = x0 + (k % nx) * cell, z = z0 + (k / nx) * cell; res.Add((rr.name, new Vector3(x, ys[k], z), tall[k])); }
            }
            return res;
        }
        // ONE-WORLD-1: where a body stands at (x, z) about the wreck, and whether it has room there: HullCells' own rule, for every way search.
        // A solid drift bank or wedge (COL_ / BERM_) is ground he walks over; the steel floor bare over the snow is floor; every other part of the wreck is in his way.
        // (WayOnFoot took the banks for walls and stood him on the bare ground under them: after the banks were made solid it found no way out of the nose, and the night bot walked into the hull wall.)
        public static bool WalkBank(Collider c) => c && (c.name.StartsWith("COL_") || c.name.StartsWith("BERM_"));
        public bool WalkHit(Collider c) => c && !c.isTrigger && crashRoot && c.transform.IsChildOf(crashRoot) && !WalkBank(c) && !Fill(c); /* the drawn drift over closed gaps: the tests read its solid boxes, not its skirt */ bool Fill(Collider c) => plugFill && c.gameObject == plugFill;
        public float StandY(float x, float z)
        {
            float y = T.Gen.Height(x, z), wy = y; foreach (var hit in Physics.RaycastAll(new Vector3(x, y + 6f, z), Vector3.down, 7f, ~0, QueryTriggerInteraction.Ignore)) if (WalkBank(hit.collider) && hit.point.y > wy) wy = hit.point.y; y = wy;
            { RaycastHit fl = default; bool got = false; foreach (var h in Physics.RaycastAll(new Vector3(x, y + 1f, z), Vector3.down, 1.3f, ~0, QueryTriggerInteraction.Ignore)) { if (Fill(h.collider)) continue; if (!got || h.distance < fl.distance) { fl = h; got = true; } } /* the nearest thing under him, the drawn drift over closed gaps left out */ if (got && WalkHit(fl.collider) && fl.normal.y > 0.7f && fl.point.y > y) y = fl.point.y; }
            return y;
        }
        // 12-25 (the office's find, Coder 6's numbers): his real body. The controller is 0.35 m round with 0.04 m of skin and steps up 0.30 m. The old test took 0.30 m and took every bank for ground,
        // so the search sent him into gaps of 0.70 m and up bank sides he cannot step. Here a bank counts like any other part of the wreck from his step height up: a side steeper than about 55 degrees is a wall.
        public const float BodyR = 0.39f, BodyStep = 0.30f; public static bool WayOldBody;
        public bool BodyFree(float x, float y, float z, float head, float rad, out Collider by, float step = BodyStep) { by = null; float lo = y + step + rad, hi = Mathf.Max(lo, y + head - rad); foreach (var c in Physics.OverlapCapsule(new Vector3(x, lo, z), new Vector3(x, hi, z), rad, ~0, QueryTriggerInteraction.Ignore)) if (c && !c.isTrigger && crashRoot && c.transform.IsChildOf(crashRoot) && !Fill(c)) { by = c; return false; } return true; }
        public bool StandFree(float x, float y, float z, float head, out Collider by) { by = null; foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.45f, z), new Vector3(x, y + head - 0.3f, z), 0.3f)) if (WalkHit(c)) { by = c; return false; } return true; }
        // ONE-WORLD-1 (12-25, the night gate): the way ran through a lone boulder of the world 8 m from the wake spot (seed 1, at (1.5, -135.7)) and the bot pushed against it for 80 s. The way now also goes round the world's own fixed things (rocks, trees); loose wood, the ground and his own body are not things
        public static bool WayIgnoresWorld; // tests only: the old route rule (the wreck's own colliders alone), to repeat the creep of 12-25
        public bool WorldThingAt(Vector3 p, float head = 1.8f) => WorldThing(p.x, p.y, p.z, head);
        bool WorldThing(float x, float y, float z, float head) => WorldThingC(x, y, z, head);
        Collider WorldThingC(float x, float y, float z, float head)
        {
            float wr = WayOldBody ? 0.3f : BodyR; foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.3f + wr, z), new Vector3(x, y + head - wr, z), wr, ~0, QueryTriggerInteraction.Ignore))
            {
                if (c is CharacterController || c.GetComponentInParent<CharacterController>() || c.name == "body keep-out" || c.attachedRigidbody && !c.attachedRigidbody.isKinematic && c.attachedRigidbody.mass < 200f || c.name.StartsWith("Chunk") || c.GetComponentInParent<GE.Survival.Core.GroundChunks>()) continue; // (the world's rocks are MeshColliders under the terrain too: only the ground itself is left out)
                if (crashRoot && c.transform.IsChildOf(crashRoot)) continue; // the wreck's own: StandFree's rule
                // 12-25, the Lead's point 8, the cause of a grid that read differently with him near: things that MOVE were read as walls. The patrol's machines (their hit boxes and eyes) walk up when he is at the hull. They are not a wall of a gap or of his way.
                // Two more causes are real things and stay: loose wood he moves, and the terrain's edge rocks (edge_rock under Terrain1b), which exist only near him.
                if (c.transform.root.name.StartsWith("Swarm")) continue;
                // the Lead 12-25: loose wood is not a wall (a standing tree, under the axe's stand, is)
                if (c.GetComponentInParent<GE.Survival.FireScene.WoodFireRig>()) { bool tree = false; for (var t = c.transform; t; t = t.parent) if (t.name.StartsWith("Axe stand")) { tree = true; break; } if (!tree) continue; }
                return c;
            }
            return null;
        }
        // 12-25, the Lead's point 8 (the gap grid reads differently with him near): the grid's two inputs, cell by cell, as they were at the last lay (him at the wake spot) against now.
        // A cell's input is its standing height and what stops the thin body there. GridDiff names what changed, so the cause can be read and not guessed.
        readonly Dictionary<(int, int), (float y, string by)> gridSnap = new Dictionary<(int, int), (float, string)>(); public Vector3 GridSnapHim;
        string CellBy(float x, float z, out float y) { y = StandY(x, z); if (!BodyFree(x, y, z, 1.8f, 0.25f, out var by)) return by ? $"{by.name} [{by.GetType().Name}, the wreck's]" : "?"; var w = WorldThingC(x, y, z, 1.8f); return w ? $"{w.name} [{w.GetType().Name}] under {w.transform.root.name}" : null; }
        void GridCells(System.Action<int, int, float, float> f) { const float cell = 0.25f, reach = 15f; var mid = HullBodyAt; int i0 = Mathf.RoundToInt((mid.x - reach) * 4f), j0 = Mathf.RoundToInt((mid.z - reach) * 4f), n = Mathf.CeilToInt(2f * reach / cell); for (int j = 0; j <= n; j++) for (int i = 0; i <= n; i++) f(i0 + i, j0 + j, (i0 + i) * cell, (j0 + j) * cell); }
        public void GridSnap() { gridSnap.Clear(); Physics.SyncTransforms(); GridCells((i, j, x, z) => { string by = CellBy(x, z, out float y); gridSnap[(i, j)] = (y, by); }); GridSnapHim = T && T.Player ? T.Player.transform.position : Vector3.zero; }
        public string GridDiff()
        {
            if (gridSnap.Count == 0) return "no reading was kept at the lay"; Physics.SyncTransforms(); int same = 0, yCh = 0; float yMost = 0f; var shut = new SortedDictionary<string, int>(); var freed = new SortedDictionary<string, int>(); var other = new SortedDictionary<string, int>();
            GridCells((i, j, x, z) => { if (!gridSnap.TryGetValue((i, j), out var was)) return; string by = CellBy(x, z, out float y); bool ch = false;
                if (Mathf.Abs(y - was.y) > 0.05f) { yCh++; yMost = Mathf.Max(yMost, Mathf.Abs(y - was.y)); ch = true; }
                if (by != was.by) { ch = true; if (was.by == null) { shut.TryGetValue(by, out int c); shut[by] = c + 1; } else if (by == null) { freed.TryGetValue(was.by, out int c); freed[was.by] = c + 1; } else { string k = was.by + " -> " + by; other.TryGetValue(k, out int c); other[k] = c + 1; } }
                if (!ch) same++; });
            string L(SortedDictionary<string, int> d) { if (d.Count == 0) return "none"; var l = new List<string>(); foreach (var kv in d) l.Add($"{kv.Value} by {kv.Key}"); return string.Join("; ", l); }
            return $"{gridSnap.Count} cells of the grid, {same} unchanged. Standing height changed by over 5 cm at {yCh} cells (the most {yMost:0.00} m). Free at the lay and stopped now: {L(shut)}. Stopped at the lay and free now: {L(freed)}. Stopped by another thing now: {L(other)}";
        }
        // WORLD-CW-12: a way on foot between two points round the wreck's own colliders (0.25 m cells, a standing body: head room `head`, radius 0.3 m), or null
        // tests: why the way rule finds no way: free standing cells within 0.75 m of each end (by the wreck's rule, then with the world's fixed things), and what stands on each end
        public string WayWhy(Vector3 from, Vector3 to, float head = 1.8f)
        {
            string One(string nm, Vector3 p)
            {
                int a = 0, b = 0; var names = new HashSet<string>();
                for (float dz = -0.75f; dz <= 0.75f; dz += 0.25f) for (float dx = -0.75f; dx <= 0.75f; dx += 0.25f)
                {
                    if (dx * dx + dz * dz > 0.5626f) continue; float x = p.x + dx, z = p.z + dz, y = StandY(x, z);
                    bool f = StandFree(x, y, z, head, out var by); if (f) a++; else if (by) names.Add("wreck rule: " + by.name);
                    if (f && !WorldThing(x, y, z, head)) b++;
                    else if (f) foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.6f, z), new Vector3(x, y + head - 0.3f, z), 0.3f, ~0, QueryTriggerInteraction.Ignore)) names.Add("world rule: " + c.name + (c.transform.parent ? " under " + c.transform.parent.name : ""));
                }
                return $"{nm} ({p.x:0.0}, {p.z:0.0}): free cells within 0.75 m: {a} by the wreck's rule, {b} with the world's fixed things too; in the way: {(names.Count > 0 ? string.Join(", ", names) : "nothing")}";
            }
            bool keep = WayIgnoresWorld; WayIgnoresWorld = true; var w0 = WayOnFoot(from, to, head); WayIgnoresWorld = keep;
            return One("from", from) + " | " + One("to", to) + $" | by the wreck's rule alone there is {(w0 != null ? "a way of " + w0.Count * 0.25f + " m or so" : "NO way either")}";
        }
        // ================= 12-25, the Lead's order: no gap between 0.5 and 1.0 m wide within 15 m of the hull; close them so they read as a wall =================
        // By rule for every seed (the wreck is one model, turned; the ground and the banks differ). The ground is read on a 0.25 m grid with a thin body (0.25 m round: a 0.5 m gap lets it through),
        // flooded from the wood pile. A GAP CELL has a block on both sides across it within 1.0 m and a way on along it both ways (so an inside corner or a wall's foot is not one).
        // Each gap cell gets a solid snow heap 1.3 m high ("PLUG_snow": a wall to the way search, a stand-in look for Art). Not within 1.0 m of his place, the hull fire, the pile, a case or a search spot.
        public readonly List<Vector3> PlugAt = new List<Vector3>();
        public static float GapFootM = BodyStep; /* tried at 0.12 m (a steep bank foot as a wall): 670 cells closed on seed 1 and his way into the nose shut; left at his step height */ public static bool GapsOff; public int GapsClosed { get; private set; } public int GapsLeft { get; private set; } public int GapsGuarded { get; private set; } Transform plugRoot;
        public List<Vector3> NarrowGaps(float reach = 15f)
        {
            const float cell = 0.25f; var mid = HullBodyAt; float x0 = Mathf.Round((mid.x - reach - 2f) * 4f) / 4f, z0 = Mathf.Round((mid.z - reach - 2f) * 4f) / 4f; int n = Mathf.CeilToInt((2f * reach + 4f) / cell); var list = new List<Vector3>();
            var hy = new float[n * n]; var thin = new bool[n * n]; var low = new bool[n * n]; /* low: free at his feet too (0.12 m up): a steep bank foot is a wall across a gap, as his body finds it (the nose on seed 1: 0.70 m at his feet, 0.78 to 0.90 m at 0.3 m up) */ for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { float x = x0 + i * cell, z = z0 + j * cell, y = StandY(x, z); hy[j * n + i] = y; thin[j * n + i] = BodyFree(x, y, z, 1.8f, 0.25f, out _) && !WorldThing(x, y, z, 1.8f); low[j * n + i] = thin[j * n + i] && BodyFree(x, y, z, 1.8f, 0.25f, out _, GapFootM); }
            bool Pass(int a, int b) => thin[b] && Mathf.Abs(hy[b] - hy[a]) <= 0.3f;
            int start = -1; { float bd = 2f * 2f; for (int k = 0; k < n * n; k++) { if (!thin[k]) continue; float dx = x0 + (k % n) * cell - PileAt.x, dz = z0 + (k / n) * cell - PileAt.z, d = dx * dx + dz * dz; if (d < bd) { bd = d; start = k; } } }
            if (start < 0) return list; var seen = new bool[n * n]; var q = new Queue<int>(); seen[start] = true; q.Enqueue(start);
            while (q.Count > 0) { int k = q.Dequeue(), ki = k % n, kj = k / n; for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { if (di == 0 && dj == 0) continue; int ni = ki + di, nj = kj + dj; if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue; int m = nj * n + ni; if (seen[m] || !Pass(k, m)) continue; seen[m] = true; q.Enqueue(m); } }
            // across: free cells till a WALL (a thing in the way, or ground rising more than his step); a drop is no wall (a bank's crest is not a gap)
            int Run(int k, int di, int dj) { int c = 0, cur = k; for (int st = 0; st < 4; st++) { int ni = cur % n + di, nj = cur / n + dj; if (ni < 0 || nj < 0 || ni >= n || nj >= n) return 4; int m = nj * n + ni; if (!low[m] || hy[m] - hy[cur] > 0.3f) break; if (hy[cur] - hy[m] > 0.3f) return 4; c++; cur = m; } return c; }
            bool Step(int k, int di, int dj) { int ni = k % n + di, nj = k / n + dj; return ni >= 0 && nj >= 0 && ni < n && nj < n && Pass(k, nj * n + ni); }
            bool On(int k, int pi, int pj, int di, int dj) => Step(k, pi, pj) || Step(k, System.Math.Sign(pi + di), System.Math.Sign(pj + dj)) || Step(k, System.Math.Sign(pi - di), System.Math.Sign(pj - dj));
            for (int k = 0; k < n * n; k++)
            {
                if (!seen[k]) continue; float x = x0 + (k % n) * cell, z = z0 + (k / n) * cell; if ((x - mid.x) * (x - mid.x) + (z - mid.z) * (z - mid.z) > reach * reach) continue;
                foreach (var (di, dj, most) in new[] { (1, 0, 1), (0, 1, 1), (1, 1, 0), (1, -1, 0) })
                {
                    if (Run(k, di, dj) + Run(k, -di, -dj) > most) continue; // across: the free band is 1 or 2 cells, the gap itself under about 1.0 m (tried at 1.2 m on seed 1: it shut his only way into the nose)
                    if (On(k, -dj, di, di, dj) && On(k, dj, -di, di, dj)) { list.Add(new Vector3(x, hy[k], z)); break; }
                }
            }
            return list;
        }
        readonly HashSet<(int, int)> plugCells = new HashSet<(int, int)>(); readonly Dictionary<(int, int), float> plugYs = new Dictionary<(int, int), float>(); GameObject plugFill;
        // what is never closed: within 1.0 m of his place, the hull fire, the pile, a case or a search spot
        public List<Vector3> GapKeep() { var keep = new List<Vector3> { HullBodyAt, HullFireAt, PileAt }; var pat = CrashWatchPatrol.I; if (pat) foreach (var c in pat.Cases) keep.Add(c.At); var se = CrashWatchSearch.I; if (se) foreach (var sp in se.Spots) keep.Add(sp.At); keep.AddRange(WayKept); return keep; }
        // the gap cells as they read NOW: open ones (returned) and the guarded ones (counted, and listed if asked)
        public List<Vector3> GapsOpenNow(out int guarded, List<Vector3> guardedAt = null) { var keep = GapKeep(); var open = new List<Vector3>(); guarded = 0; foreach (var g in NarrowGaps()) { bool near = false; foreach (var kp in keep) if (Flat(kp - g).sqrMagnitude < 1f) { near = true; break; } if (near) { guarded++; guardedAt?.Add(g); } else open.Add(g); } return open; }
        // called at the hull lay (the way search needs it) and AGAIN after the search spots lie (the Checker, 819bd9abf: the spots were not there yet, and what is laid later opened new gaps). It only ever adds cells.
        public readonly List<Vector3> GapsLate = new List<Vector3>(); public string GapsLateBy = "";
        public bool GapsSettled => GapsOff || GapsLaidLife; bool firstAsked;
        // the Lead 12-25: the gap rule's LAST reading is at the moment the black screen lifts (the world near him is whole then), once per life, and never again in that life.
        // The two readings before it (at the hull lay and after the search spots) stay, behind the black: the search spots and the rifle's place are chosen against them. They only ever add cells.
        public bool GapsLaidLife { get; private set; } public float GapsLaidAtS { get; private set; } = -1f;
        public void GapsFinal(string when) { if (GapsLaidLife || !HullNightLaid) return; GapsLaidLife = true; GapsLaidAtS = Time.timeSinceLevelLoad; int before = plugCells.Count; LayPlugs(true); Debug.Log($"CW gaps: the last reading of this life, {when}, {GapsLaidAtS:0.0} s after the scene loaded, him {(T && T.Player ? Flat(T.Player.transform.position - HullBodyAt).magnitude : -1f):0.0} m from his hull place: {plugCells.Count - before} cells more than the readings behind the black ({plugCells.Count} in all). The rule is not read again in this life. His hull place ({HullBodyAt.x:0.00}, {HullBodyAt.y:0.00}, {HullBodyAt.z:0.00}), the hull fire ({HullFireAt.x:0.00}, {HullFireAt.y:0.00}, {HullFireAt.z:0.00}), the pile ({PileAt.x:0.00}, {PileAt.y:0.00}, {PileAt.z:0.00})"); }
        int gapLate; float gapLateT = -1f;
        void GapsLateTick()
        {
            if (!HullNightLaid || GapsOff || gapLate >= 2 || GapsLaidLife) return; if (gapLateT < 0f) gapLateT = Time.time + 3f; if (Time.time < gapLateT) return; gapLate++; gapLateT = Time.time + 5f;
            // only with him far off, as at the lay: with him 3 m from the hull the same reading found 159 more cells on seed 3 (a gate had set him down there; cw44, 12-25), and closing those ran on to 234 cells
            if (T && T.Player && Flat(T.Player.transform.position - HullBodyAt).magnitude < 10f) { Debug.Log($"CW gaps late ({gapLate}): not read, he stands {Flat(T.Player.transform.position - HullBodyAt).magnitude:0.0} m from his hull place (read only from 10 m off or more)"); return; }
            var open = GapsOpenNow(out _); if (open.Count == 0) return; GapsLate.Clear(); GapsLate.AddRange(open); var names = new SortedSet<string>(); foreach (var g in open) foreach (var c in Physics.OverlapSphere(g + Vector3.up * 0.9f, 0.75f, ~0, QueryTriggerInteraction.Ignore)) if (WalkHit(c)) names.Add(c.name);
            Debug.Log($"CW gaps late ({gapLate}): {open.Count} gap cells opened after the lay, {Time.timeSinceLevelLoad:0.0} s after the scene loaded; the things beside them: {string.Join(", ", names)}. NOT closed, only listed (closing them late was tried once with the drift's collider still on, which itself shut his way on seed 2; not tried again since)"); GapsLateBy = string.Join(", ", names);
        }
        /// <summary>wide ground behind a narrow gap, m2, that the rule could not fill (a guarded spot lies in it), and what it filled</summary>
        public float PocketLeftM2 { get; private set; } public int PocketCellsFilled { get; private set; } public string PocketNote { get; private set; } = "";
        // the Lead 12-25 late (seed 2: 1.8 m2 behind a gap of 0.5 to 1.0 m that the wall-on-both-sides grid does not find): the gate's own measure, laid by the rule.
        // Wide ground that a thin body reaches from the pile and a body 1.0 m wide does not is a pocket; a pocket of 0.5 m2 or more with no guarded spot in it is filled with snow.
        /// <summary>does a body 1.0 m wide get from the pile to his hull place, on the gate's own grid (cw44 reads the same cells)</summary>
        public bool WideReach()
        {
            const float cell = 0.25f, reach = 15f; var mid = HullBodyAt; float x0 = mid.x - reach - 3f, z0 = mid.z - reach - 3f; int n = Mathf.CeilToInt((2f * reach + 6f) / cell); Physics.SyncTransforms();
            var hy = new float[n * n]; var f = new bool[n * n]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { float y = StandY(x0 + i * cell, z0 + j * cell); hy[j * n + i] = y; f[j * n + i] = BodyFree(x0 + i * cell, y, z0 + j * cell, 1.8f, 0.5f, out _); }
            int Cell(Vector3 p) { int best = -1; float bd = 1.5f * 1.5f; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { if (!f[j * n + i]) continue; float dx = x0 + i * cell - p.x, dz = z0 + j * cell - p.z, d = dx * dx + dz * dz; if (d < bd) { bd = d; best = j * n + i; } } return best; }
            int a = Cell(PileAt), b = Cell(mid); if (a < 0 || b < 0) return false; var seen = new bool[n * n]; var q = new Queue<int>(); seen[a] = true; q.Enqueue(a);
            while (q.Count > 0) { int k = q.Dequeue(), ki = k % n, kj = k / n; if (k == b) return true; for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { if (di == 0 && dj == 0) continue; int ni = ki + di, nj = kj + dj; if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue; int m = nj * n + ni; if (seen[m] || !f[m] || Mathf.Abs(hy[m] - hy[k]) > 0.3f) continue; if (di != 0 && dj != 0 && (!f[kj * n + ni] || !f[nj * n + ki])) continue; seen[m] = true; q.Enqueue(m); } }
            return false;
        }
        public int ScorchBanded { get; private set; }
        /// <summary>the Lead 12-26: the model's burn scar was one pure black cut-out on the snow (Coder 2's build stills). It now reads as a scar: char black in its middle, soot fading out to its edge in four bands of its own 1 m faces (each face by its distance from the scar's edge). Plain opaque materials, no new shader</summary>
        void SootBands(Transform t, Mesh m, List<Vector3> vl, List<int> tl)
        {
            var w = new Vector3[vl.Count]; for (int i = 0; i < w.Length; i++) w[i] = t.TransformPoint(vl[i]);
            (int, int) K(Vector3 p) => (Mathf.RoundToInt(p.x * 50f), Mathf.RoundToInt(p.z * 50f));
            var edge = new Dictionary<((int, int), (int, int)), (int n, Vector3 a, Vector3 b)>();
            for (int i = 0; i < tl.Count; i += 3) for (int e = 0; e < 3; e++) { Vector3 a = w[tl[i + e]], b = w[tl[i + (e + 1) % 3]]; var ka = K(a); var kb = K(b); var key = ka.CompareTo(kb) < 0 ? (ka, kb) : (kb, ka); edge[key] = edge.TryGetValue(key, out var o) ? (o.n + 1, a, b) : (1, a, b); }
            var rim = new List<(Vector2 a, Vector2 b)>(); foreach (var kv in edge) if (kv.Value.n == 1) rim.Add((new Vector2(kv.Value.a.x, kv.Value.a.z), new Vector2(kv.Value.b.x, kv.Value.b.z)));
            if (rim.Count == 0) return;
            float Dist(Vector3 p) { var q = new Vector2(p.x, p.z); float best = 1e9f; foreach (var (a, b) in rim) { var ab = b - a; float u = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(q - a, ab) / ab.sqrMagnitude) : 0f; float d = (q - (a + ab * u)).sqrMagnitude; if (d < best) best = d; } return Mathf.Sqrt(best); }
            float[] lim = { 0.55f, 1.25f, 2.1f }; float[] grey = { 0.5f, 0.27f, 0.12f, 0.05f }; var sub = new List<int>[4]; for (int k = 0; k < 4; k++) sub[k] = new List<int>();
            for (int i = 0; i < tl.Count; i += 3) { float d = Dist((w[tl[i]] + w[tl[i + 1]] + w[tl[i + 2]]) / 3f); int k = d < lim[0] ? 0 : d < lim[1] ? 1 : d < lim[2] ? 2 : 3; sub[k].Add(tl[i]); sub[k].Add(tl[i + 1]); sub[k].Add(tl[i + 2]); }
            m.subMeshCount = 4; var mats = new Material[4]; var mr = t.GetComponent<MeshRenderer>(); var basis = mr.sharedMaterial;
            for (int k = 0; k < 4; k++) { m.SetTriangles(sub[k], k); mats[k] = new Material(basis) { name = $"CW scorch soot band {k} (grey box)", color = new Color(grey[k], grey[k], grey[k] * 1.04f) }; }
            m.RecalculateBounds(); m.RecalculateNormals(); mr.sharedMaterials = mats; ScorchBanded++;
            Debug.Log($"CW scorch: {t.name} reads as a burn scar: {tl.Count / 3} faces in four bands by their distance from its edge (under 0.55 m {sub[0].Count / 3}, to 1.25 m {sub[1].Count / 3}, to 2.1 m {sub[2].Count / 3}, the char middle {sub[3].Count / 3}); greys {grey[0]}, {grey[1]}, {grey[2]}, {grey[3]}");
        }
        // THE ONE BERM (director 12-29): in the rebuild no snow is laid beside the ground's own. A gap out in the open stays open (the walk test shows he is not held in it); under a hull's steel it is still closed, by debris that is drawn where it is solid.
        const string SnowBox = "PLUG_snow", DebrisBox = "PLUG_debris"; string PlugName => Lay != null ? DebrisBox : SnowBox; static bool IsPlug(string n) => n == SnowBox || n == DebrisBox;
        bool MayClose(Vector3 g) => Lay == null || UnderSteel(g.x, g.y, g.z);
        public string PocketCount = "";
        void FillPockets(List<Vector3> keep) { var tmS = System.Diagnostics.Stopwatch.StartNew(); FillPocketsIn(keep); TmAdd("FillPockets", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void FillPocketsIn(List<Vector3> keep)
        {
            const float cell = 0.25f, reach = 15f; var mid = HullBodyAt; float x0 = mid.x - reach - 3f, z0 = mid.z - reach - 3f; /* the gate's own grid, to the centimetre: 2 to 9 cm apart, one grid let a body 1.0 m wide through seed 7's way in and the other did not */ int n = Mathf.CeilToInt((2f * reach + 6f) / cell); float w0 = Time.realtimeSinceStartup;
            PocketLeftM2 = 0f; var notes = new List<string>();
            for (int round = 0; round < 3; round++)
            {
                Physics.SyncTransforms(); var hy = new float[n * n]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) hy[j * n + i] = StandY(x0 + i * cell, z0 + j * cell);
                bool[] Free(float rad) { var f = new bool[n * n]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) f[j * n + i] = BodyFree(x0 + i * cell, hy[j * n + i], z0 + j * cell, 1.8f, rad, out _); return f; }
                int Cell(Vector3 p, bool[] f) { int best = -1; float bd = 1.5f * 1.5f; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { if (!f[j * n + i]) continue; float dx = x0 + i * cell - p.x, dz = z0 + j * cell - p.z, d = dx * dx + dz * dz; if (d < bd) { bd = d; best = j * n + i; } } return best; }
                bool[] Flood(bool[] f, int a) { var seen = new bool[n * n]; if (a < 0) return seen; var q = new Queue<int>(); seen[a] = true; q.Enqueue(a); while (q.Count > 0) { int k = q.Dequeue(), ki = k % n, kj = k / n; for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { if (di == 0 && dj == 0) continue; int ni = ki + di, nj = kj + dj; if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue; int m = nj * n + ni; if (seen[m] || !f[m] || Mathf.Abs(hy[m] - hy[k]) > 0.3f) continue; if (di != 0 && dj != 0 && (!f[kj * n + ni] || !f[nj * n + ki])) continue; seen[m] = true; q.Enqueue(m); } } return seen; }
                var thin = Free(0.25f); var wide = Free(0.5f); var rThin = Flood(thin, Cell(PileAt, thin)); var rWide = Flood(wide, Cell(PileAt, wide));
                var gap = new bool[n * n]; for (int k = 0; k < n * n; k++) { float dx = x0 + (k % n) * cell - mid.x, dz = z0 + (k / n) * cell - mid.z; if (dx * dx + dz * dz > reach * reach) continue; if (wide[k] && rThin[k] && !rWide[k]) gap[k] = true; }
                { int cT = 0, cW = 0, cRT = 0, cRW = 0, cG = 0; for (int k = 0; k < n * n; k++) { if (thin[k]) cT++; if (wide[k]) cW++; if (rThin[k]) cRT++; if (rWide[k]) cRW++; if (gap[k]) cG++; } PocketCount = $"thin free {cT}, wide free {cW}, thin reach {cRT}, wide reach {cRW}, gap cells {cG}; pile cell thin {Cell(PileAt, thin)}, wide {Cell(PileAt, wide)}; grid from ({x0:0.00}, {z0:0.00})"; }
                var done = new bool[n * n]; int added = 0; PocketLeftM2 = 0f; notes.Clear();
                for (int k = 0; k < n * n; k++)
                {
                    if (!gap[k] || done[k]) continue; var q = new Queue<int>(); var piece = new List<int>(); q.Enqueue(k); done[k] = true;
                    while (q.Count > 0) { int c = q.Dequeue(); piece.Add(c); for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { int ni = c % n + di, nj = c / n + dj; if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue; int m = nj * n + ni; if (gap[m] && !done[m]) { done[m] = true; q.Enqueue(m); } } }
                    float area = piece.Count * cell * cell; if (area < 0.5f) continue; Vector3 sum = Vector3.zero; bool guarded = false;
                    foreach (int c in piece) { var p = new Vector3(x0 + (c % n) * cell, hy[c], z0 + (c / n) * cell); sum += p; if (!guarded) foreach (var kp in keep) if (Flat(kp - p).sqrMagnitude < 1f) { guarded = true; break; } if (!guarded && !MayClose(p)) guarded = true; }
                    sum /= piece.Count;
                    if (guarded) { PocketLeftM2 += area; notes.Add($"{area:0.0} m2 round ({sum.x:0.0}, {sum.z:0.0}) NOT filled (a guarded spot lies in it{(Lay != null ? ", or it is open ground" : "")})"); continue; }
                    foreach (int c in piece)
                    {
                        var p = new Vector3(x0 + (c % n) * cell, hy[c], z0 + (c / n) * cell); var key = (Mathf.RoundToInt(p.x * 4f), Mathf.RoundToInt(p.z * 4f)); if (!plugCells.Add(key)) continue; plugYs[key] = p.y; added++;
                        var bx = new GameObject(PlugName).transform; bx.SetParent(plugRoot, false); bx.position = new Vector3(p.x, p.y + 0.5f, p.z); var bc = bx.gameObject.AddComponent<BoxCollider>(); bc.size = new Vector3(0.25f, 1.6f, 0.25f);
                    }
                    notes.Add($"{area:0.0} m2 round ({sum.x:0.0}, {sum.z:0.0}) filled");
                }
                PocketCellsFilled += added; if (added == 0) break;
            }
            Physics.SyncTransforms(); PocketNote = notes.Count == 0 ? "none" : string.Join("; ", notes);
            Debug.Log($"CW gaps pockets: wide ground behind a gap under 1.0 m, 0.5 m2 or more, within {reach:0} m of his hull place: {PocketNote}; {PocketCellsFilled} cells filled so far in this life; {PocketLeftM2:0.0} m2 left ({(Time.realtimeSinceStartup - w0) * 1000f:0} ms); counts: {PocketCount}");
        }
        /// <summary>gap cells the rule left open because closing them shut his way from the pile to his hull place</summary>
        public readonly List<Vector3> WayKept = new List<Vector3>();
        public void LayPlugs(bool last = false) { var tmS = System.Diagnostics.Stopwatch.StartNew(); LayPlugsIn(last); TmAdd("LayPlugs", tmS); }
        void LayPlugsIn(bool last)
        {
            if (GapsOff || !crashRoot) { GapsClosed = GapsLeft = GapsGuarded = 0; return; } Physics.SyncTransforms();
            if (!plugRoot) { noseDone = false; NoseClosed = 0; NoseNote = ""; plugRoot = new GameObject(PlugName + " (gaps under 1.0 m closed)").transform; plugRoot.SetParent(crashRoot, false); plugRoot.position = Vector3.zero; plugRoot.rotation = Quaternion.identity; plugCells.Clear(); plugYs.Clear(); WayKept.Clear(); PocketCellsFilled = 0; plugFill = null; }
            if (plugFill) { DestroyImmediate(plugFill); plugFill = null; Physics.SyncTransforms(); }
            var keep = GapKeep();
            // 12-26: the pockets' snow is new wall, and on seed 2 it left one new gap cell at (41.3, -112.0) with no reading after it (the pockets are filled at the last reading only since 3427b01ba). The gap rounds run once more after the pockets
            for (int lap = 0; lap < 2; lap++)
            {
            for (int pass = 0; pass < 6; pass++)
            {
                var gaps = NarrowGaps(); int add = 0; var passNew = new List<((int, int) key, GameObject go)>();
                float wayR = PileAt != Vector3.zero && WideReach() ? WayWideR : BodyR; bool WayStill() => wayR == WayWideR ? WideReach() : WayOnFootR(PileAt, HullBodyAt, 1.8f, BodyR) != null; /* the Lead 12-25 late: where a way 1.0 m wide exists, that is the way kept (seed 7's way in was left 0.78 m) */ bool hadWay = PileAt != Vector3.zero && (wayR == WayWideR || WayOnFootR(PileAt, HullBodyAt, 1.8f, BodyR) != null); // seed 7 with Art's nose v05 (12-25): the rule's snow shut his only way from the pile to his place. The rule never takes that way
                foreach (var g in gaps)
                {
                    bool near = false; foreach (var kp in keep) if (Flat(kp - g).sqrMagnitude < 1f) { near = true; break; } if (near || !MayClose(g)) continue;
                    var key = (Mathf.RoundToInt(g.x * 4f), Mathf.RoundToInt(g.z * 4f)); if (!plugCells.Add(key)) continue; plugYs[key] = g.y; add++;
                    var bx = new GameObject(PlugName).transform; bx.SetParent(plugRoot, false); bx.position = new Vector3(g.x, g.y + 0.5f, g.z); var bc = bx.gameObject.AddComponent<BoxCollider>(); bc.size = new Vector3(0.25f, 1.6f, 0.25f); passNew.Add((key, bx.gameObject));
                }
                if (add == 0) break; Physics.SyncTransforms();
                if (hadWay && !WayStill())
                {   // this round shut it: its cells come out and go back one at a time, and a cell that shuts the way stays open
                    float w0 = Time.realtimeSinceStartup; foreach (var pn in passNew) pn.go.SetActive(false); Physics.SyncTransforms(); int kept = 0;
                    foreach (var pn in passNew)
                    {
                        pn.go.SetActive(true); Physics.SyncTransforms();
                        if (!WayStill()) { pn.go.SetActive(false); DestroyImmediate(pn.go); plugCells.Remove(pn.key); plugYs.Remove(pn.key); WayKept.Add(new Vector3(pn.key.Item1 * 0.25f, 0f, pn.key.Item2 * 0.25f)); kept++; }
                    }
                    int beside = 0; foreach (var pn in passNew) { if (!pn.go) continue; var at = new Vector3(pn.key.Item1 * 0.25f, 0f, pn.key.Item2 * 0.25f); bool near = false; foreach (var k in WayKept) if (Flat(k - at).sqrMagnitude <= 0.55f * 0.55f) { near = true; break; } if (near) { DestroyImmediate(pn.go); plugCells.Remove(pn.key); plugYs.Remove(pn.key); beside++; } } /* 12-26: the cells left closed right beside the way pinched it (seed 7: the night bot stuck 16 times there). The round's cells touching an open one stay open too */ if (beside > 0) { foreach (var pn in passNew) if (!pn.go) { var at = new Vector3(pn.key.Item1 * 0.25f, 0f, pn.key.Item2 * 0.25f); if (!WayKept.Contains(at)) WayKept.Add(at); } Debug.Log($"CW gaps: {beside} more of that round's cells, touching an open one, are left open too"); }
                    Physics.SyncTransforms(); Debug.Log($"CW gaps: the rule's snow shut his way from the pile to his hull place in round {pass + 1}; {kept} of its {passNew.Count} cells are left open so the way stays, for a body {wayR * 2f:0.00} m wide ({(Time.realtimeSinceStartup - w0) * 1000f:0} ms): {string.Join(" ", WayKept.ConvertAll(v => $"({v.x:0.00}, {v.z:0.00})"))}"); break;
                }
            }
            if (lap > 0 || PileAt == Vector3.zero || !last) break; int pc0 = plugCells.Count; FillPockets(keep); Physics.SyncTransforms(); if (plugCells.Count == pc0) break; // at the life's last reading only (as the black lifts): run at every reading behind the black it made the black about twice as long (seed 2: 10 s -> 22 s after a restart)
            }
            if (last) NoseGap(keep); // after the last gap reading only: the grid must not read the nose's closed cells as new walls and go a second round (tried: 9 more cells, his way from the pile shut)
            GapsClosed = plugCells.Count; if (plugCells.Count > 0) { PlugMesh(); Debug.Log($"CW drift look: {PlugRuns.Count} low banks outside ({DriftHighM} m high, {DriftWideM} m wide) over {plugCells.Count - PlugsInHull} cells; {PlugsInHull} cells under the wreck's steel each get a dark strut (the stand-in); cells with a collider and no picture: {NoPictureCells}{(DriftArt != null ? "; Art's piece is set" : "")}"); } Physics.SyncTransforms(); PlugAt.Clear(); foreach (var (i, j) in plugCells) PlugAt.Add(new Vector3(i * 0.25f, plugYs[(i, j)], j * 0.25f));
            GapsLeft = GapsOpenNow(out int gd).Count; GapsGuarded = gd; if (last) GridSnap(); // the grid as it stands after the last lay: GridDiff compares against this
            Debug.Log($"CW gaps: {GapsClosed} cells of 0.25 m closed with snow within 15 m of his hull place; {GapsLeft} gap cells left; {GapsGuarded} left open by rule (within 1.0 m of his place, the fire, the pile, a case or a search spot{(CrashWatchSearch.I && CrashWatchSearch.I.Spots.Count > 0 ? "" : "; the search spots do not lie yet")})");
        }
        // 12-25, the Lead: the ONE proven gap, the nose against its snow wedge (seed 1 (-23.25, -151.63): 0.70 m at his feet, his body needs 0.78; the grid above reads 0.3 m up, where it is wider).
        // By rule on every seed, for this pair of pieces only: a cell the thin body stands in, where his REAL body (0.39 m round, from 0.12 m above his feet) touches the bank COL_BERM_Wedge_Nose_Open AND the steel HULL_Nose at once (tried with every nose wedge against every wreck piece: 10 cells on seed 1, the grid then closed 9 more beside them and his way from the pile was shut).
        // Those cells are closed like the others. Not within 1.0 m of a guarded spot. Taken back if his way from the pile to his place is lost or grows by 3 m or more, or if it would be more than NoseMost cells (it must not grow).
        // RESULT 12-25 (cw44 seed 1): OFF. The one pair closes 7 cells and his way stays (12.1 -> 12.2 m), but it walls off 1.8 m2 of ground inside the nose behind a narrow gap and the grid then reads 7 new gap cells
        // beside the closed ones: a second round. So by the Lead's rule it is dropped, left here switched off. In 21 walks with it on and 13 with it off he was held 0 times.
        public static bool NoseOff = true; public const int NoseMost = 40; public int NoseClosed { get; private set; } public string NoseNote { get; private set; } = "";
        void NoseGap(List<Vector3> keep) { var tmS = System.Diagnostics.Stopwatch.StartNew(); NoseGapIn(keep); TmAdd("NoseGap", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void NoseGapIn(List<Vector3> keep)
        {
            if (NoseOff || noseDone) return; noseDone = true; Physics.SyncTransforms(); const float cell = 0.25f, reach = 15f; var mid = HullBodyAt; var cells = new List<Vector3>(); var names = new SortedSet<string>();
            for (float z = Mathf.Round((mid.z - reach) * 4f) / 4f; z <= mid.z + reach; z += cell) for (float x = Mathf.Round((mid.x - reach) * 4f) / 4f; x <= mid.x + reach; x += cell)
            {
                if ((x - mid.x) * (x - mid.x) + (z - mid.z) * (z - mid.z) > reach * reach || plugCells.Contains((Mathf.RoundToInt(x * 4f), Mathf.RoundToInt(z * 4f)))) continue; float y = StandY(x, z);
                if (!BodyFree(x, y, z, 1.8f, 0.25f, out _) || WorldThing(x, y, z, 1.8f)) continue; bool bank = false, steel = false; string bn = "", sn = "";
                foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.12f + BodyR, z), new Vector3(x, y + 1.8f - BodyR, z), BodyR, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (c.isTrigger || Fill(c) || IsPlug(c.name)) continue;
                    if (c.name == "COL_BERM_Wedge_Nose_Open") { bank = true; bn = c.name; } else if (c.name == "HULL_Nose" && WalkHit(c)) { steel = true; sn = c.name + (c.transform.parent ? " under " + c.transform.parent.name : ""); }
                }
                if (!bank || !steel) continue; bool near = false; foreach (var kp in keep) if (Flat(kp - new Vector3(x, 0f, z)).sqrMagnitude < 1f) { near = true; break; } if (near) continue;
                cells.Add(new Vector3(x, y, z)); names.Add(bn + " against " + sn);
            }
            if (cells.Count == 0) { NoseNote = "the nose against its wedge: no cell where his real body touches both at his feet"; Debug.Log("CW gaps, the nose: " + NoseNote); return; }
            if (cells.Count > NoseMost) { NoseNote = $"the nose against its wedge: {cells.Count} cells would close, more than {NoseMost}: NOT closed (the rule must not grow)"; Debug.LogWarning("CW gaps, the nose: " + NoseNote); return; }
            float Len(List<Vector3> w) { if (w == null) return -1f; float m = 0f; for (int i = 1; i < w.Count; i++) m += Flat(w[i] - w[i - 1]).magnitude; return m; }
            float before = Len(WayOnFoot(PileAt, HullBodyAt)); var made = new List<GameObject>(); var keys = new List<(int, int)>();
            foreach (var g in cells) { var key = (Mathf.RoundToInt(g.x * 4f), Mathf.RoundToInt(g.z * 4f)); if (!plugCells.Add(key)) continue; plugYs[key] = g.y; keys.Add(key); var bx = new GameObject(PlugName).transform; bx.SetParent(plugRoot, false); bx.position = new Vector3(g.x, g.y + 0.5f, g.z); var bc = bx.gameObject.AddComponent<BoxCollider>(); bc.size = new Vector3(0.25f, 1.6f, 0.25f); made.Add(bx.gameObject); }
            Physics.SyncTransforms(); float after = Len(WayOnFoot(PileAt, HullBodyAt));
            if (before >= 0f && (after < 0f || after > before + 3f))
            {
                foreach (var go in made) DestroyImmediate(go); foreach (var k in keys) { plugCells.Remove(k); plugYs.Remove(k); } Physics.SyncTransforms();
                NoseNote = $"the nose against its wedge: {cells.Count} cells found, NOT closed: his way from the pile to his place would be {(after < 0f ? "lost" : $"{after - before:0.0} m longer")} ({string.Join("; ", names)})"; Debug.LogWarning("CW gaps, the nose: " + NoseNote); return;
            }
            NoseClosed = keys.Count; var c0 = cells[0]; NoseNote = $"the nose against its wedge: {keys.Count} cells closed round ({c0.x:0.0}, {c0.z:0.0}); his way from the pile to his place {before:0.0} m before, {after:0.0} m after ({string.Join("; ", names)})"; Debug.Log("CW gaps, the nose: " + NoseNote);
        }
        bool noseDone;
        // 12-25 evening, the Lead's ruling on the look (the tall stumps read as tombstones, the white heaps glowed inside the dark hull):
        //  - outside: ONE low bank over each run of closed cells, wider than tall (0.75 m high, 3 m wide), a round top, its rim 0.3 m under the ground so its ends sink into the snow;
        //  - under the wreck's steel: no snow at all. Dark leaning struts in the hull's own material stand in the closed cells (a stand-in for torn debris);
        //  - swappable: Art's real drift piece sets DriftArt. It gets this rig (PlugRuns: each run's cells; PlugAt) and the root to build under, returns true, and my stand-in is not drawn.
        public static System.Func<CrashWatchRig, Transform, bool> DriftArt; public readonly List<List<Vector3>> PlugRuns = new List<List<Vector3>>(); public int PlugsInHull { get; private set; } public readonly List<Vector3> HullPlugCells = new List<Vector3>(); public int NoPictureCells { get; private set; } public const float DriftHighM = 0.75f, DriftWideM = 3.0f;
        public bool UnderSteel(float x, float y, float z) { foreach (var h in Physics.RaycastAll(new Vector3(x, y + 0.4f, z), Vector3.up, 8f, ~0, QueryTriggerInteraction.Ignore)) if (!IsPlug(h.collider.name) && !WalkBank(h.collider) && WalkHit(h.collider)) return true; return false; }
        void PlugMesh() { var tmS = System.Diagnostics.Stopwatch.StartNew(); PlugMeshIn(); TmAdd("PlugMesh", tmS); } // the timing probe (the Lead 12-28): black-start time by step
        void PlugMeshIn()
        {
            const float cell = 0.125f, R = DriftWideM * 0.5f, H = DriftHighM; var top = new Dictionary<(int, int), float>(); var outC = new List<Vector3>(); var inC = new List<(int, int)>(); PlugRuns.Clear();
            plugFill = new GameObject(PlugName + " fill"); plugFill.transform.SetParent(plugRoot, false);
            foreach (var (ci, cj) in plugCells) { float cy = plugYs[(ci, cj)]; if (UnderSteel(ci * 0.25f, cy, cj * 0.25f)) inC.Add((ci, cj)); else outC.Add(new Vector3(ci * 0.25f, cy, cj * 0.25f)); }
            PlugsInHull = inC.Count;
            { var left = new List<Vector3>(outC); while (left.Count > 0) { var run = new List<Vector3> { left[0] }; left.RemoveAt(0); for (int k = 0; k < run.Count; k++) for (int j = left.Count - 1; j >= 0; j--) if (Flat(left[j] - run[k]).sqrMagnitude <= 0.4f * 0.4f) { run.Add(left[j]); left.RemoveAt(j); } PlugRuns.Add(run); } }
            HullPlugCells.Clear(); foreach (var (ci, cj) in inC) HullPlugCells.Add(new Vector3(ci * 0.25f, plugYs[(ci, cj)], cj * 0.25f)); NoPictureCells = 0; // the Checker 12-26: the hull's cells are listed BEFORE Art's hook is called (it was handed an empty list)
            if (DriftArt != null && DriftArt(this, plugFill.transform)) return;
            // the Lead 12-25 late: no wall without a picture. Until Art's piece is on the hook, every closed cell under the wreck's steel gets a dark leaning strut in the hull's own material (the stand-in)
            if (inC.Count > 0)
            {
                Material hm = null; foreach (var hr in crashRoot.GetComponentsInChildren<MeshRenderer>()) if (hr.name.StartsWith("HULL_") && hr.sharedMaterial) { hm = hr.sharedMaterial; break; } if (!hm) hm = Mat("CW debris (grey box)", new Color(0.07f, 0.075f, 0.08f), 0.2f);
                foreach (var (ci, cj) in inC)
                {
                    var rg = new System.Random(ci * 73856093 ^ cj * 19349663); float R1() => (float)rg.NextDouble(); float hh = Mathf.Lerp(0.8f, 1.5f, R1());
                    var d = GameObject.CreatePrimitive(PrimitiveType.Cube); DestroyImmediate(d.GetComponent<Collider>()); d.name = "PLUG_debris (stand-in strut)"; d.transform.SetParent(plugFill.transform, false);
                    float lean = Lay != null ? 4f : 16f; /* the rebuild: a tall strut leaning 16 deg stood out past its cell's box at the top (gate -cwBerm, seed 5): drawn, not solid */ d.transform.rotation = Quaternion.Euler(Mathf.Lerp(-lean, lean, R1()), R1() * 360f, Mathf.Lerp(-lean, lean, R1())); d.transform.localScale = new Vector3(Mathf.Lerp(0.12f, 0.24f, R1()), hh, Mathf.Lerp(0.2f, 0.3f, R1()));
                    d.transform.position = new Vector3(ci * 0.25f, plugYs[(ci, cj)] + hh * 0.5f - 0.08f, cj * 0.25f); d.GetComponent<MeshRenderer>().sharedMaterial = hm;
                }
            }
            if (outC.Count == 0) return;
            int nR = Mathf.CeilToInt(R / cell);
            foreach (var c in outC) { int ci2 = Mathf.RoundToInt(c.x / cell), cj2 = Mathf.RoundToInt(c.z / cell); for (int b = -nR; b <= nR; b++) for (int a = -nR; a <= nR; a++) { float d = Mathf.Sqrt(a * a + b * b) * cell; if (d >= R) continue; float f = (R - d) / R; f = f * f * (3f - 2f * f); var k = (ci2 + a, cj2 + b); float t = c.y - 0.3f + (H + 0.3f) * f; if (!top.TryGetValue(k, out var t0) || t > t0) top[k] = t; } }
            var idx = new Dictionary<(int, int), int>(); var vs = new List<Vector3>(); foreach (var kv in top) { float x = kv.Key.Item1 * cell, z = kv.Key.Item2 * cell, sy = StandY(x, z); if (UnderSteel(x, sy, z)) continue; /* no snow drawn under the wreck's steel */ idx[kv.Key] = vs.Count; vs.Add(new Vector3(x, Mathf.Max(sy - 0.2f, kv.Value), z)); }
            var tr = new List<int>(); foreach (var kv in idx) { var (a, b) = kv.Key; if (idx.TryGetValue((a + 1, b), out int v1) && idx.TryGetValue((a, b + 1), out int v2) && idx.TryGetValue((a + 1, b + 1), out int v3)) { int v0 = kv.Value; tr.Add(v0); tr.Add(v2); tr.Add(v1); tr.Add(v1); tr.Add(v2); tr.Add(v3); } }
            var m = new Mesh { name = PlugName + " fill", indexFormat = IndexFormat.UInt32 }; m.SetVertices(vs); m.SetTriangles(tr, 0);
            Material sm = null; MaterialPropertyBlock blk = null; if (S.banksAsSnow && T.Chunks) { var gr = T.Chunks.GetComponentInChildren<MeshRenderer>(); if (gr) { sm = gr.sharedMaterial; blk = new MaterialPropertyBlock(); gr.GetPropertyBlock(blk); } }
            if (!sm) sm = Mat("CW snow bank (grey box)", new Color(0.86f, 0.88f, 0.9f), 0.05f);
            // a bank's own snow marks, from its corner that faces up the most
            foreach (var bf in crashRoot.GetComponentsInChildren<MeshFilter>()) { if (!bf.name.StartsWith("BERM_") || !bf.sharedMesh) continue; var bm = bf.sharedMesh; var ns = bm.normals; if (ns.Length == 0) continue; int bestV = 0; float by = -2f; for (int k = 0; k < ns.Length; k++) { float ny = bf.transform.TransformDirection(ns[k]).y; if (ny > by) { by = ny; bestV = k; } }
                if (bm.uv.Length == ns.Length) { var u = new Vector2[vs.Count]; for (int k = 0; k < u.Length; k++) u[k] = bm.uv[bestV]; m.uv = u; } if (bm.uv2.Length == ns.Length) { var u = new Vector2[vs.Count]; for (int k = 0; k < u.Length; k++) u[k] = bm.uv2[bestV]; m.uv2 = u; } if (bm.colors32.Length == ns.Length) { var c = new Color32[vs.Count]; for (int k = 0; k < c.Length; k++) c[k] = bm.colors32[bestV]; m.colors32 = c; } break; }
            m.RecalculateNormals(); m.RecalculateBounds();
            plugFill.AddComponent<MeshFilter>().sharedMesh = m; var mr = plugFill.AddComponent<MeshRenderer>(); mr.sharedMaterial = sm; if (blk != null) mr.SetPropertyBlock(blk); /* no collider on the drift: with one, its skirt stood in the way the search had given him (cw34 on seed 2 went red). The cells' own boxes are the collision */
        }
        // 12-25: first a way that is 1.0 m wide all along (a gap under 1.0 m looks open and may hold him: the nose and bank on seed 1 took 0.70 m at his feet where this test reads 0.78 m); only if there is none, the way his real body fits
        public const float WayWideR = 0.5f; public static float WayRUsed;
        public List<Vector3> WayOnFoot(Vector3 from, Vector3 to, float head = 1.8f) { if (WayOldBody) { WayRUsed = 0.3f; return WayOnFootR(from, to, head, BodyR); } WayRUsed = WayWideR; var w = WayOnFootR(from, to, head, WayWideR); if (w == null) { WayRUsed = BodyR; w = WayOnFootR(from, to, head, BodyR); } return w; }
        public List<Vector3> WayOnFootR(Vector3 from, Vector3 to, float head, float rad)
        {
            const float cell = 0.25f; float pad = WayOldBody ? 5f : 9f; int cap = WayOldBody ? 240 : 320; /* 12-25: the box 4 m wider each way (seed 2's way round lay outside it) */ float x0 = Mathf.Min(from.x, to.x) - pad, z0 = Mathf.Min(from.z, to.z) - pad; int nx = Mathf.Min(cap, Mathf.CeilToInt((Mathf.Abs(from.x - to.x) + 2f * pad) / cell)), nz = Mathf.Min(cap, Mathf.CeilToInt((Mathf.Abs(from.z - to.z) + 2f * pad) / cell));
            var free = new bool[nx * nz]; var hy = new float[nx * nz];
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                float x = x0 + i * cell, z = z0 + j * cell, y = StandY(x, z); hy[j * nx + i] = y; free[j * nx + i] = (WayOldBody ? StandFree(x, y, z, head, out _) : BodyFree(x, y, z, head, rad, out _)) && (WayIgnoresWorld || !WorldThing(x, y, z, head));
            }
            int Near(Vector3 p) { int best = -1; float bd = 0.75f * 0.75f; for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { if (!free[j * nx + i]) continue; float dx = x0 + i * cell - p.x, dz = z0 + j * cell - p.z, d = dx * dx + dz * dz; if (d < bd) { bd = d; best = j * nx + i; } } return best; }
            int a = Near(from), b = Near(to); if (a < 0 || b < 0) return null;
            var prev = new int[nx * nz]; for (int k = 0; k < prev.Length; k++) prev[k] = -2; var q = new Queue<int>(); prev[a] = -1; q.Enqueue(a);
            while (q.Count > 0)
            {
                int k = q.Dequeue(); if (k == b) break; int ki = k % nx, kj = k / nx;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue; int ni = ki + di, nj = kj + dj; if (ni < 0 || nj < 0 || ni >= nx || nj >= nz) continue; int n = nj * nx + ni;
                    if (prev[n] != -2 || !free[n] || Mathf.Abs(hy[n] - hy[k]) > 0.3f) continue; if (di != 0 && dj != 0 && (!free[kj * nx + ni] || !free[nj * nx + ki])) continue;
                    prev[n] = k; q.Enqueue(n);
                }
            }
            if (prev[b] == -2) return null; var way = new List<Vector3>(); for (int k = b; k >= 0; k = prev[k]) way.Add(new Vector3(x0 + (k % nx) * cell, hy[k], z0 + (k / nx) * cell)); way.Reverse(); return way;
        }
        // the best-sheltered standing spot in the nose with room for a fire 1.3 m away (the CW-8 pick, kept to the nose)
        bool PickHullSpot(out Vector3 body, out Vector3 fireAt, out string part, bool anyPart = false)
        {
            if (ProbeNoHullSpot) { body = fireAt = Vector3.zero; part = ""; return false; }
            if (Lay != null)
            {   // the rebuild: his place and the hull fire are the wake hull's own points (Art's PLACE_Stand and PLACE_Fire), laid once by the layout. No search over the hull's cells
                var st = Lay.Stand; var hf = Lay.HullFire; body = new Vector3(st.x, StandY(st.x, st.y), st.y); fireAt = new Vector3(hf.x, StandY(hf.x, hf.y), hf.y); part = "HULL_" + CrashLayout.R.WakeHull.Substring(CrashLayout.R.WakeHull.IndexOf('_') + 1);
                HullFloorTiltM = Mathf.Abs(fireAt.y - body.y); HullFloorNote = $"his place and the hull fire are the wake hull's own points; the fire lies {(fireAt.y - body.y) * 100f:+0;-0} cm against his feet; his shelter {(one.Snow ? one.Snow.ShelterAt(body, 1f) : 1f):0.00}"; return true;
            }
            body = fireAt = SpawnAt; part = "-"; var sn = one.Snow; var all = HullCells(); var cells = anyPart ? all : all.FindAll(c => c.part == "HULL_Nose"); if (cells.Count == 0) cells = all;
            float bestSh = -1f, pick = -1f, pickTilt = 9f, bandTilt = 9f, pickSh = -1f, pickClear = 0f, pickBelow = 0f; int pickRank = -1; bool pickLevel = false, pickOk = false;
            // WORLD-CW-12: the way out = toward the site fire point nearest the nose (where the pile is laid)
            Vector3 mid = Vector3.zero; foreach (var c in cells) mid += c.at; if (cells.Count > 0) mid /= cells.Count; Vector3 outAt = mid; float od = 1e9f; foreach (var fp in ModelFires) { float d2 = Flat(fp - mid).magnitude; if (d2 < od) { od = d2; outAt = fp; } } var shOf = new float[cells.Count];
            for (int i = 0; i < cells.Count; i++) { shOf[i] = cells[i].tall ? (sn ? sn.ShelterAt(cells[i].at, 1f) /* 12-24: the body's own rays (the second number is his height over 1.8 m, not metres) */ : 1f) : -1f; bestSh = Mathf.Max(bestSh, shOf[i]); }
            // ONE-WORLD-1 (the night of 12-25: his place was a 3.6 m2 pocket shut in by the rack, the bulkhead and the hull wall; the bot stuck 3.2 m short of the pile and froze): his place must be one a standing body can WALK to from the way out, by the same rule as WayOnFoot
            var walk = WalkReach(outAt, all); int shut = 0;
            var disc = new int[cells.Count]; for (int i = 0; i < cells.Count; i++) disc[i] = -1;
            for (int i = 0; i < cells.Count; i++)
            {
                if (shOf[i] < bestSh - 0.15f) continue;
                if (HullSpotMustBeWalked && !walk(cells[i].at)) { shut++; continue; }
                for (int f = 0; f < cells.Count; f++)
                {
                    if (cells[f].part != cells[i].part) continue; float d = Flat(cells[f].at - cells[i].at).magnitude; if (d < 1.15f || d > 1.45f) continue;
                    if (disc[f] < 0) { int n = 0; foreach (var c in cells) if (Flat(c.at - cells[f].at).sqrMagnitude <= 0.2501f) n++; disc[f] = n; }
                    if (disc[f] < 13) continue;
                    // a level floor under the fire, and his place not downhill of it: burning wood must not roll off the fire or to his feet (seed 2 did both)
                    float lo = 1e9f, hi = -1e9f; foreach (var c in cells) if (Flat(c.at - cells[f].at).sqrMagnitude <= 0.2501f) { lo = Mathf.Min(lo, c.at.y); hi = Mathf.Max(hi, c.at.y); }
                    float tilt = (hi - lo) + Mathf.Max(0f, cells[f].at.y - cells[i].at.y);
                    // WORLD-CW-12: a level spot always wins over a tilted one; among level spots the best sheltered, among tilted ones the most level
                    bool level = tilt <= S.fireFloorTiltM; if (tilt < bandTilt) { bandTilt = tilt; } float score = shOf[i] + 0.2f * (sn ? sn.FireShelterAt(cells[f].at) : 1f) - (level ? 0f : 3f * (tilt - S.fireFloorTiltM));
                    // the fire beside or behind him as he leaves, never in his way: how far the straight line from his place to the way out passes from the fire
                    var toOut = Flat(outAt - cells[i].at); var toF = Flat(cells[f].at - cells[i].at); float dotO = toOut.sqrMagnitude > 0.01f ? Vector3.Dot(toF, toOut.normalized) : 0f; float clear = dotO <= 0f ? toF.magnitude : Mathf.Sqrt(Mathf.Max(0f, toF.sqrMagnitude - dotO * dotO));
                    bool ok = clear >= S.fireClearOfWayM; if (!ok) score -= 2f * (S.fireClearOfWayM - clear);
                    // ...and he never stands downhill of the fire (wood that rolls off rolls away from him, or along the slope past him): first both, then not downhill, then a clear way
                    float below = cells[f].at.y - cells[i].at.y; int rank = (below <= 0.03f ? 2 : 0) + (ok ? 1 : 0);
                    if (rank > pickRank || (rank == pickRank && ((level && !pickLevel) || (level == pickLevel && score > pick)))) { pick = score; pickRank = rank; pickBelow = below; pickOk = ok; pickClear = clear; pickLevel = level; pickTilt = tilt; pickSh = shOf[i]; body = cells[i].at; fireAt = cells[f].at; part = cells[i].part; }
                }
            }
            // WORLD-CW-12, measure only: the most level 0.5 m disc of roofed floor in each hull part, whatever its shelter (is there a level floor anywhere?)
            var flat = new Dictionary<string, float>(); foreach (var c in all) { int n = 0; float lo2 = 1e9f, hi2 = -1e9f; foreach (var o in all) if (o.part == c.part && Flat(o.at - c.at).sqrMagnitude <= 0.2501f) { n++; lo2 = Mathf.Min(lo2, o.at.y); hi2 = Mathf.Max(hi2, o.at.y); } if (n < 13) continue; if (!flat.TryGetValue(c.part, out float b) || hi2 - lo2 < b) flat[c.part] = hi2 - lo2; }
            string flats = ""; foreach (var kv in flat) flats += (flats.Length > 0 ? ", " : "") + $"{kv.Key} {kv.Value * 100f:0} cm";
            HullSpotsShut = shut;             HullFloorTiltM = pickTilt; HullFloorNote = $"the most level 1 m disc of roofed floor in each hull part: {flats}; his way out passes {pickClear:0.00} m from the fire; the fire lies {(pickBelow <= 0f ? $"{-pickBelow * 100f:0} cm below" : $"{pickBelow * 100f:0} cm ABOVE")} his feet; his shelter {pickSh:0.00} (best in the nose {bestSh:0.00}); most level spot among the well sheltered {bandTilt * 100f:0} cm"; return pick >= 0f || pickLevel || pickOk;
        }
        // live switch (ON): his hull place is only taken where a standing body can walk to it from the way out. HullSpotsShut: well sheltered spots passed over for that
        public static bool HullSpotMustBeWalked = true; public int HullSpotsShut { get; private set; }
        // the ground a standing body can walk to from a point, about the given cells (+8 m): WayOnFoot's own test (0.25 m cells, a 0.3 m wide body with 1.8 m of head room clear of the wreck's colliders, a step of at most 0.3 m)
        System.Func<Vector3, bool> WalkReach(Vector3 from, List<(string part, Vector3 at, bool tall)> about)
        {
            float xa = from.x, xb = from.x, za = from.z, zb = from.z; foreach (var c in about) { xa = Mathf.Min(xa, c.at.x); xb = Mathf.Max(xb, c.at.x); za = Mathf.Min(za, c.at.z); zb = Mathf.Max(zb, c.at.z); }
            const float cell = 0.25f; float x0 = xa - 8f, z0 = za - 8f; int nx = Mathf.Min(400, Mathf.CeilToInt((xb - xa + 16f) / cell)), nz = Mathf.Min(400, Mathf.CeilToInt((zb - za + 16f) / cell));
            var free = new bool[nx * nz]; var hy = new float[nx * nz]; var got = new bool[nx * nz];
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                float x = x0 + i * cell, z = z0 + j * cell, y = StandY(x, z); hy[j * nx + i] = y; free[j * nx + i] = StandFree(x, y, z, 1.8f, out _);
            }
            int Near(Vector3 p) { int best = -1; float bd = 0.75f * 0.75f; int ci = Mathf.RoundToInt((p.x - x0) / cell), cj = Mathf.RoundToInt((p.z - z0) / cell); for (int j = Mathf.Max(0, cj - 3); j <= Mathf.Min(nz - 1, cj + 3); j++) for (int i = Mathf.Max(0, ci - 3); i <= Mathf.Min(nx - 1, ci + 3); i++) { if (!free[j * nx + i]) continue; float dx = x0 + i * cell - p.x, dz = z0 + j * cell - p.z, d = dx * dx + dz * dz; if (d < bd) { bd = d; best = j * nx + i; } } return best; }
            int a = Near(from); var q = new Queue<int>(); if (a >= 0) { got[a] = true; q.Enqueue(a); }
            while (q.Count > 0)
            {
                int k = q.Dequeue(), ki = k % nx, kj = k / nx;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue; int ni = ki + di, nj = kj + dj; if (ni < 0 || nj < 0 || ni >= nx || nj >= nz) continue; int n = nj * nx + ni;
                    if (got[n] || !free[n] || Mathf.Abs(hy[n] - hy[k]) > 0.3f) continue; if (di != 0 && dj != 0 && (!free[kj * nx + ni] || !free[nj * nx + ki])) continue;
                    got[n] = true; q.Enqueue(n);
                }
            }
            return p => { int k = Near(p); return k >= 0 && got[k]; };
        }
        // NIGHT-FIX-1 (director 12-27: "starting zone should have lower wind as standard. only have higher wind in other zone"): the night's wind by zone.
        // The game's land has no zones or tiers of its own yet, so the starting zone is a DISTANCE from the crash (S.startZoneM, flat; over S.startZoneEdgeM more it rises to the world's night wind).
        // The night scene (not this folder's) reads one number, NightSettings.nightWindMs, when it sets the night's wind; this writes the zone's wind there each frame and puts the world's own back when the rig goes.
        // WindOutMs = the world's night wind (the sheet's world.wind_night_ms), the wind of every other zone.
        public static bool ZoneWindOn { get; private set; } public static float WindOutMs { get; private set; } public float ZoneWindNow { get; private set; } public float ZoneShare { get; private set; } float zoneWrote = float.NaN; public static bool ProbeZoneWindOff;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetZone() { ZoneWindOn = false; WindOutMs = 0f; }
        void ZoneWindTick()
        {
            if (!S || !ns || !ns.Settings || !T || !T.Player || !PlayOn || !S.startZoneOn || ProbeZoneWindOff) { ZoneWindBack(); return; }
            var st = ns.Settings; if (!ZoneWindOn) { WindOutMs = st.nightWindMs; ZoneWindOn = true; zoneSt = st; Debug.Log($"CW zone wind: on; the world's night wind {WindOutMs:0.0} m/s, the starting zone's {S.startZoneNightWindMs:0.0} m/s within {S.startZoneM:0} m of the crash, rising over {S.startZoneEdgeM:0} m more"); }
            float d = Flat(T.Player.transform.position - SiteAt).magnitude; ZoneShare = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((d - S.startZoneM) / Mathf.Max(1f, S.startZoneEdgeM)));
            ZoneWindNow = Mathf.Lerp(WindOutMs, Mathf.Min(WindOutMs, S.startZoneNightWindMs), ZoneShare); st.nightWindMs = zoneWrote = ZoneWindNow;
        }
        IEnumerator WakeFires(Vector3 body)
        {
            yield return new WaitForSeconds(2f); if (!fire || fire.W == null) yield break; float a = 0f, b = 0f; var sb = new System.Text.StringBuilder();
            foreach (var g in fire.W.Groups) { if (g.Held || g.Kw < 0.05f) continue; float da = Flat(g.At - body).magnitude, db = Flat(g.At - SpawnAt).magnitude; if (da < 8f) { a += g.Kw; sb.Append($" [{g.Kw:0.0} kW at {da:0.0} m]"); } if (db < 8f) b += g.Kw; }
            // PLAY-FIX-2: the crash fires go to open sky here, 2 s after he wakes and behind the start's black: read at the lay itself or as the hull night is laid, the drawn model was not yet whole (seed 1: the plate over F6 was not there yet) and nothing was found
            topFor = null; FireSpotNotes.Clear();
            for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++)
            {
                if (FireWood[i].Count == 0) continue; var was = FirePoints[i]; var now = FireSpot(was, i < FireNames.Count ? FireNames[i] : "F?"); var d = Flat(now - was); if (d.sqrMagnitude < 1e-4f) continue;
                d.y = G(now.x, now.z) - G(was.x, was.z); foreach (var pw in FireWood[i]) { if (pw == null || pw.Held) continue; Wood(WoodAsk.Shift(pw, d)); }
                now.y = G(now.x, now.z); FirePoints[i] = now;
            }
            FillPlaces(); /* the fires moved */ SootPress(); topFor = null; if (HullNightLaid) { hearthSeen = false; HearthTick(); } // PLAY-FIX-3: the hull fire's wood is laid again now that the drawn model is whole
            { string hs = ""; foreach (var p in HullFireWood) { if (p == null) continue; float r = WoodFireRig.VisR(p); var m = (p.A + p.B) * 0.5f; hs += $" [{(m.y - r - LayY(m.x, m.z)) * 100f:+0;-0} cm over the top he sees, {(m.y - r - SeenY(m.x, m.z)) * 100f:+0;-0} over the solid floor]"; } Debug.Log($"CW hull fire height, 2 s on: the underside of each lit piece over the top he sees (solid floor, or a drawn face or soot sheet up to 1 m over it):{hs}; as laid: {HullFireNote}"); }
            if (HullNightLaid) HullOverLog();
            FloorFill(); WallSolid(); PlateFloors(); WoodOntoSeen(); WoodUnderLog(); ModelWholeN++; if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwFeedOnce") >= 0) StartCoroutine(ProbeFeedOnce()); if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwStickDrop") >= 0 && !stickDropRan) { stickDropRan = true; StartCoroutine(ProbeStickDrop()); }
            { topFor = null; string fs = ""; for (int i = 0; i < FirePoints.Count; i++) { var f = FirePoints[i]; float mt = ModelTop(f.x, f.z); float wy = -1e9f; if (i < FireWood.Count) foreach (var p in FireWood[i]) wy = Mathf.Max(wy, (p.A.y + p.B.y) * 0.5f); string fn = i < FireNames.Count ? FireNames[i] : "?", ms = mt < -1e8f ? "none" : mt.ToString("0.00"), ws = wy < -1e8f ? "none" : wy.ToString("0.00"); fs += $" [{fn}: ground {G(f.x, f.z):0.00}, drawn model {ms}, wood top {ws}]"; } Debug.Log("CW fire spot, 2 s on (the model read again):" + fs); string ls = ""; foreach (var (nm, far, up, hot, n) in FireWoodLies()) ls += $" [{nm}: {far:0.0} m out, top {up:+0.00;-0.00} m, {hot} of {n} hot]"; Debug.Log("CW fire wood lies:" + ls); }
            Debug.Log($"CW wake fires, 2 s on: {a:0.0} kW burns within 8 m of his hull place:{sb}; {b:0.0} kW within 8 m of the old wake spot");
            // what lies ahead of him as he wakes (a body-wide sweep at knee and at chest height, 4 m): the first thing W would walk him into
            var w = T && T.Player ? T.Player : null; var from = w ? w.transform.position : body; string Ahead(Vector3 dir, float up) { float best = 4f; string what = "nothing within 4 m"; foreach (var h in Physics.SphereCastAll(from + Vector3.up * up, 0.25f, dir, 4f, ~0, QueryTriggerInteraction.Ignore)) { if (h.distance <= 0f || (w && h.collider.transform.IsChildOf(w.transform)) || h.collider is CharacterController || h.collider.name == "body keep-out") continue; if (h.distance < best) { best = h.distance; what = $"'{h.collider.name}' at {h.distance:0.00} m"; } } return what; }
            var toFire = Flat(HullFireAt - from).normalized; float wayLen = 0f; if (wakeWay != null) for (int k = 1; k < wakeWay.Count; k++) wayLen += Flat(wakeWay[k] - wakeWay[k - 1]).magnitude;
            Debug.Log($"CW wake view: he faces {(w ? w.transform.eulerAngles.y : -1f):0} deg; ahead of him (his way out): at the knee {Ahead(WakeView, 0.45f)}, at the chest {Ahead(WakeView, 1.2f)}; toward the hull fire: at the knee {Ahead(toFire, 0.45f)}, at the chest {Ahead(toFire, 1.2f)}; his way out to the pile is {(wakeWay != null && wakeWay.Count > 1 ? $"{wayLen:0.0} m in {wakeWay.Count} points" : "NOT FOUND")}"); StartSettled = true; // START-FREEZE: the wreck's heavy start work is done (the black waits for it)
        }
        static NightSettings zoneSt;
        void ZoneWindBack() { if (!ZoneWindOn) return; if (zoneSt && Mathf.Approximately(zoneSt.nightWindMs, zoneWrote)) { zoneSt.nightWindMs = WindOutMs; Debug.Log($"CW zone wind: the world's night wind is put back, {WindOutMs:0.0} m/s"); } ZoneWindOn = false; } // by the settings object itself (it outlives the night scene on a scene reload; the Checker 12-27)
        // NIGHT-FIX-1 (director 12-27: "START AT THE HULL"): he wakes at his place in the hull, facing the hull fire; the plan's wake fire out in the open is not laid, so one fire burns at the start.
        // The crash keeps its place (SpawnAt is still where the wreck is laid from); only his body is put in the hull, once the hull night lies. No hull spot (given up): he wakes where he did, by the wake fire.
        /// <summary>the middle of the crash as the zones and the patrol measure it: with the rebuild his place in the wake hull, which lies up to 200 m off the start centre; else the old start place</summary>
        public Vector3 SiteAt { get { var l = Lay; return l != null && l.WakePut != null ? new Vector3(l.Stand.x, SpawnAt.y, l.Stand.y) : SpawnAt; } }
        public Vector3 WakeAt => WokeAtHull ? HullBodyAt : SpawnAt; public Vector3 WakeView { get; private set; } = Vector3.forward; List<Vector3> wakeWay; /* where he wakes; things laid "round the wake spot" follow it */
        public static bool ProbeWakeAtSpawn; public bool WokeAtHull { get; private set; } public string WakeNote { get; private set; } = "";
        void WakeAtHull(Vector3 body, Vector3 fAt)
        {
            int taken = 0; int i1 = FireIndex(S.wakeFireName);
            if (i1 >= 0 && i1 < FireWood.Count) { taken = FireWood[i1].Count; foreach (var p in FireWood[i1]) { Wood(WoodAsk.Take(p)); myWood.Remove(p); } FireWood[i1].Clear(); if (i1 < FirePlan.Count) FirePlan[i1] = "none (NIGHT-FIX-1: he wakes at the hull; no fire burns at the old wake spot)"; }
            int camp = 0; if (ns) foreach (var p in new[] { ns.Torch, ns.EmberBed }) if (p != null && Wood(WoodAsk.Take(p)) != null) camp++; // the night scene's own dying fire at the old wake spot (an ember bed and a burning stick)
            // he faces his way out (the Lead 12-27: W walks him out, never at a wall): the point 1.5 m along his own way to the pile; no way found: the fire
            var d = Flat(fAt - body); string faces = "the hull fire (no way out was found)"; wakeWay = PileAt != Vector3.zero ? WayOnFoot(body, PileAt) : null;
            if (wakeWay != null && wakeWay.Count > 1) { foreach (var q in wakeWay) { var o = Flat(q - body); if (o.magnitude >= 1.5f) { faces = $"his way out to the pile ({Vector3.Angle(o, d):0} deg off the hull fire)"; d = o; break; } } }
            WakeView = d.sqrMagnitude > 0.0001f ? d.normalized : Vector3.forward; FillPlaces(); /* its opening faces his way out */ float yaw = Mathf.Atan2(WakeView.x, WakeView.z) * Mathf.Rad2Deg;
            if (T && T.Player) { T.Player.Teleport(body + Vector3.up * 0.05f, yaw); if (T.Camera) T.Camera.ResetView(yaw); ClearFall(); JumpGraceUntil = Time.time + JumpGraceS; }
            WokeAtHull = true; WakeNote = $"he wakes at his hull place ({body.x:0.0}, {body.z:0.0}), {Flat(body - SpawnAt).magnitude:0.0} m from the old wake spot, {Flat(fAt - body).magnitude:0.0} m from the hull fire, facing {faces}; the wake fire {S.wakeFireName} is not laid ({taken} pieces taken), nor the camp's dying fire ({camp} pieces taken)";
            Debug.Log("CW wake: " + WakeNote); StartCoroutine(WakeFires(body));
        }
        public float HullFloorTiltM { get; private set; }
        public string HullFloorNote { get; private set; } = "";
        // ================= BENCH-SPOT (the Lead 12-28) =================
        // He builds the bench by hand; in the first slice it goes on ONE reserved spot at the wake hull. The spot is picked in the hull
        // night lay, with his place and the hull fire: 2 to 4 m from his place, on his floor, in his sight, clear of the hull fire, the
        // pile, the axe (if it lies already), every laid site fire and his way out, with standing room on it and in front of it; under
        // the hull's roof if any such spot has room. Nothing is placed and his place, the fire, the pile and the axe are not moved.
        // Read: CrashWatchRig.BenchSpot(out at, out yawDeg) (the bench faces him). When the bench is built: CrashWatchRig.BenchStands(its
        // solid) puts its top into the wood's floor read and makes it a wall to machine bodies and to a bite (steel protects).
        public bool BenchSpotSet { get; private set; } public Vector3 BenchSpotAt { get; private set; } public float BenchSpotYaw { get; private set; } public string BenchSpotNote { get; private set; } = "";
        public readonly List<Collider> BenchSolids = new List<Collider>();
        static CrashWatchRig benchRig; static readonly Dictionary<(int, int, int), (Vector3 at, float yaw)> benchLaid = new Dictionary<(int, int, int), (Vector3, float)>();
        public static bool BenchSpot(out Vector3 at, out float yawDeg) { at = default; yawDeg = 0f; if (!benchRig || !benchRig.BenchSpotSet) return false; at = benchRig.BenchSpotAt; yawDeg = benchRig.BenchSpotYaw; return true; }
        public static void BenchStands(Collider solid) { if (benchRig) benchRig.BenchStandsIn(solid); }
        // GROUND-PRESS-1: the bench rode with the land by dy: the wood's floor on it (which only ever rises) goes with it, down too
        public static void BenchRode(Collider c, float dy)
        {
            if (!benchRig || !c || !benchRig.BenchSolids.Contains(c))
                return;
            Physics.SyncTransforms();
            var b = c.bounds;
            for (int gz = Mathf.CeilToInt(b.min.z / PlateCellM); gz <= Mathf.FloorToInt(b.max.z / PlateCellM); gz++)
                for (int gx = Mathf.CeilToInt(b.min.x / PlateCellM); gx <= Mathf.FloorToInt(b.max.x / PlateCellM); gx++)
                {
                    int k = (gx & 31) + (gz & 31) * 32;
                    if (!benchRig.floorChunks.TryGetValue(ChunkKey(gx >> 5, gz >> 5), out var ch) || !c.Raycast(new Ray(new Vector3(gx * PlateCellM, b.max.y + 0.5f, gz * PlateCellM), Vector3.down), out var hit, b.size.y + 1f))
                        continue;
                    if (Mathf.Abs(ch[k] + dy - hit.point.y) < 0.02f)
                        ch[k] = hit.point.y;
                }
        }
        void BenchStandsIn(Collider c)
        {
            if (!c || BenchSolids.Contains(c)) return; BenchSolids.Add(c); Physics.SyncTransforms(); var b = c.bounds; int n = 0;
            for (int gz = Mathf.CeilToInt(b.min.z / PlateCellM); gz <= Mathf.FloorToInt(b.max.z / PlateCellM); gz++) for (int gx = Mathf.CeilToInt(b.min.x / PlateCellM); gx <= Mathf.FloorToInt(b.max.x / PlateCellM); gx++)
                if (c.Raycast(new Ray(new Vector3(gx * PlateCellM, b.max.y + 0.5f, gz * PlateCellM), Vector3.down), out var hit, b.size.y + 1f)) { FloorCell(gx, gz, hit.point.y); n++; }
            if (n > 0 && WoodFireRig.FloorOver == null) WoodFireRig.FloorOver = PlateTop;
            Debug.Log($"CW bench stands: its solid '{c.name}' is now a wall to machine bodies and to a bite, and its top is floor to wood at {n} spots of the 10 cm grid; {Flat(c.bounds.center - BenchSpotAt).magnitude:0.00} m from the reserved spot");
        }
        void PickBenchSpot(Vector3 body, Vector3 fAt)
        {
            benchRig = this; BenchSolids.Clear(); BenchSpotSet = false;
            if (benchLaid.TryGetValue(LayKey, out var kept)) { BenchSpotAt = kept.at; BenchSpotYaw = kept.yaw; BenchSpotSet = true; BenchSpotNote = $"kept from this seed's first lay at ({kept.at.x:0.0}, {kept.at.z:0.0})"; Debug.Log("CW bench spot: " + BenchSpotNote); return; }
            float WayD(Vector3 c) { float bestD = 1e9f; if (wakeWay != null) for (int k = 1; k < wakeWay.Count; k++) { var a = Flat(wakeWay[k - 1]); var bb = Flat(wakeWay[k]) - a; float L2 = bb.sqrMagnitude, t = L2 > 1e-4f ? Mathf.Clamp01(Vector3.Dot(Flat(c) - a, bb) / L2) : 0f; bestD = Mathf.Min(bestD, (Flat(c) - a - bb * t).magnitude); } return bestD; }
            // the axe is laid a moment later (AxeTick): on his way out, or beside him at 2.2 m, or at the model's own axe point if that is near: all three are kept clear here
            Vector3 axeA = WokeAtHull ? WakeAt + Quaternion.Euler(0f, 25f, 0f) * WakeView * Mathf.Min(2.2f, S.axeWithinM) : body, axeB = body; { Transform pt = Find(crashRoot, "PT_Axe"), haft = Find(crashRoot, "MRK_Axe_Haft"), head = Find(crashRoot, "MRK_Axe_Head"); if (pt || haft || head) axeB = pt ? pt.position : (haft ? haft : head).position; }
            float best = 1e9f; Vector3 at = default; int tried = 0, noFloor = 0, nearThing = 0, onWay = 0, noRoom = 0, noFront = 0, unseen = 0, ok = 0; bool roofed = false;
            for (float rr = 2f; rr <= 4.01f; rr += 0.5f) for (int k = 0; k < 24; k++)
            {
                var q = body + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * rr; if (T.Ground == null || !T.Ground.Contains(q.x, q.z)) continue; q.y = StandY(q.x, q.z); tried++;
                if (Mathf.Abs(q.y - body.y) > 0.5f) { noFloor++; continue; }
                bool near = Flat(q - fAt).magnitude < 1.8f || Flat(q - PileAt).magnitude < 1.8f || (AxeLaid && Flat(q - AxeAt).magnitude < 1.2f) || Flat(q - axeA).magnitude < 1.2f || Flat(q - axeB).magnitude < 1.2f; for (int i = 0; i < FirePoints.Count && i < FireWood.Count && !near; i++) if (FireWood[i].Count > 0 && Flat(FirePoints[i] - q).magnitude < 2.5f) near = true;
                if (near) { nearThing++; continue; }
                if (WayD(q) < 1.2f) { onWay++; continue; }
                if (!StandFree(q.x, q.y, q.z, 1.8f, out _)) { noRoom++; continue; }
                var front = q + Flat(body - q).normalized * 0.9f; front.y = StandY(front.x, front.z); if (Mathf.Abs(front.y - q.y) > 0.35f || !StandFree(front.x, front.y, front.z, 1.8f, out _)) { noFront++; continue; }
                if (Physics.Linecast(body + Vector3.up * 1.0f, q + Vector3.up * 1.0f, ~0, QueryTriggerInteraction.Ignore)) { unseen++; continue; }
                ok++; bool sky = OpenSky(q.x, q.z); float score = (sky ? 10f : 0f) + Mathf.Abs(rr - 3f) + k * 0.001f; if (score < best) { best = score; at = q; roofed = !sky; }
            }
            string counts = $"{tried} spots tried 2 to 4 m from his place: {ok} fit; refused: not on his floor {noFloor}, near the hull fire, the pile, the axe or a site fire {nearThing}, on his way out {onWay}, no room for it {noRoom}, no standing room in front {noFront}, a wall between it and him {unseen}";
            if (best > 1e8f) { BenchSpotNote = "NO bench spot found. " + counts; Debug.LogWarning("CW bench spot: " + BenchSpotNote); return; }
            // the Lead 12-28 (Coder 5's find: 14 cm under the floor he sees on seed 1): the spot's height is the floor he STANDS on there: the higher of the solid floor and the fine ground (the old read started from the coarse land). A drawn face over it is only named in the note
            float ySolid = at.y, yFine = G(at.x, at.z), yBase = Mathf.Max(ySolid, yFine), yDrawn = ModelTop(at.x, at.z, yBase + 0.6f, true); at.y = yBase;
            string hNote = $"; its height is the floor he stands on: {(at.y - ySolid) * 100f:0} cm over the old read (the fine ground lies {(yFine - ySolid) * 100f:0} cm over it; {(yDrawn > -1e8f ? $"a drawn face of the model lies {(yDrawn - at.y) * 100f:0} cm over the spot" : "no drawn face over it")}), {(at.y - body.y) * 100f:0} cm against his own feet";
            var to = Flat(body - at); BenchSpotAt = at; BenchSpotYaw = Mathf.Repeat(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 360f); BenchSpotSet = true; benchLaid[LayKey] = (at, BenchSpotYaw);
            BenchSpotNote = $"reserved at ({at.x:0.0}, {at.z:0.0}), {Flat(at - body).magnitude:0.0} m from his place, {Flat(at - fAt).magnitude:0.0} m from the hull fire, {Flat(at - PileAt).magnitude:0.0} m from the pile, {WayD(at):0.0} m off his way out, {(roofed ? "under the hull's roof" : "under open sky (no roofed spot had room)")}, facing him ({BenchSpotYaw:0} degrees){(AxeLaid ? $", {Flat(at - AxeAt).magnitude:0.0} m from the axe" : ", the axe not laid yet")}{hNote}. {counts}";
            Debug.Log("CW bench spot: " + BenchSpotNote);
        }
        IEnumerator LayHullNight()
        {
            HullNightLaid = false; HullNightGivenUp = false; StartSettled = false; hearth.Clear(); hearthSeen = false; HullFireWood.Clear(); PileWood.Clear(); LooseTaken = 0; looseSeen = 0; HullNightNote = ""; HullFireNote = ""; HullWoodReset(); FillPlaces();
            var w0 = fire.W; yield return null; yield return new WaitForFixedUpdate(); Physics.SyncTransforms();
            if (fire.W != w0 || !CrashLaid) yield break;
            if (!PickHullSpot(out var body, out var fAt, out var part) && !PickHullSpot(out body, out fAt, out part, true)) { /* no spot in the nose: any hull part */ HullNightNote = "no standing spot in the hull has room for a fire 1.3 m away: nothing laid. " + HullCellsNote; Debug.LogWarning("CW hull night: " + HullNightNote); HullNightGivenUp = true; yield break; }
            bool hullKept = Lay == null && S.crashYawDeg < 0f && hullLaid.TryGetValue(LayKey, out var hk); if (hullKept) { hk = hullLaid[LayKey]; if ((hk.body - body).magnitude > 0.01f || (hk.fire - fAt).magnitude > 0.01f) Debug.Log($"CW hull night: this lay keeps the first lay's places; the world as it lies now would have picked his place {(hk.body - body).magnitude:0.00} m and the hull fire {(hk.fire - fAt).magnitude:0.00} m away"); body = hk.body; fAt = hk.fire; part = hk.part; HullKept++; }
            HullBodyAt = body; HullFireAt = fAt; HullPart = part;
            { int i7 = FireIndex("F7"); if (i7 >= 0 && i7 < FireWood.Count) { float m = ProbeF7M; if (m > 0f && FireWood[i7].Count > 0)
              { var dir = Flat(FirePoints[i7] - fAt); dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector3.forward; var at7 = fAt + dir * m; at7.y = G(at7.x, at7.z); int n7 = FireWood[i7].Count - 2;
                foreach (var p in FireWood[i7]) { Wood(WoodAsk.Take(p)); myWood.Remove(p); } FireWood.RemoveAt(i7); FirePoints[i7] = at7; BuildSmallFire(at7, i7 < fireOut.Count ? fireOut[i7] : 24f, n7); var l7 = FireWood[FireWood.Count - 1]; FireWood.RemoveAt(FireWood.Count - 1); FireWood.Insert(i7, l7); Debug.Log($"CW probe: F7 laid {m:0} m from the hull fire"); }
              F7FromHullM = Flat(FirePoints[i7] - fAt).magnitude; } }
            // a site fire this near the hull fire is not laid: its place stays in the lists, with no wood
            float taken = 0;
            for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++)
            {
                float d = Flat(FirePoints[i] - fAt).magnitude; if (d > S.noLogsWithinM) continue;
                foreach (var p in FireWood[i]) { Wood(WoodAsk.Take(p)); myWood.Remove(p); } FireWood[i].Clear(); taken++;
                if (i < FirePlan.Count) FirePlan[i] = $"none (the hull night: no site fire within {S.noLogsWithinM:0} m of the hull fire)";
            }
            // the pile's place goes by the model's own fire points, as before (the way out of the hull was searched toward them)
            int near = -1; float nd = 1e9f; for (int i = 0; i < ModelFires.Count; i++) { float d = Flat(ModelFires[i] - fAt).magnitude; if (d < nd) { nd = d; near = i; } }
            // the fire: lit pieces crossed at the fire's place
            // laid across his line of sight (side on to him), so no end of a burning piece points at his feet
            var tanF = Flat(fAt - body).sqrMagnitude > 0.01f ? Vector3.Cross(Vector3.up, Flat(fAt - body).normalized) : Vector3.forward;
            for (int k = 0; k < S.hullFireLit; k++) HullFireWood.Add(HullWood(fAt, Quaternion.Euler(0f, k % 2 == 0 ? -12f : 12f, 0f) * tanF));
            // the pile: at the nearest fire point if it is near enough, else on the way to it
            var pile = fAt + Flat(body - fAt).normalized * S.pileMaxM;
            if (near >= 0) { var to = Flat(ModelFires[near] - fAt); pile = nd <= S.pileMaxM && nd >= S.pileMinM ? ModelFires[near] : fAt + to.normalized * Mathf.Clamp(6.5f, S.pileMinM, Mathf.Max(S.pileMinM, S.pileMaxM)); }
            // WORLD-CW-18: never beside a burning site fire: the same distance from the hull fire, turned the least that clears every laid fire
            PileTurnDeg = 0f;
            if (Lay != null) pile = new Vector3(Lay.Pile.x, 0f, Lay.Pile.y); // the rebuild: the layout's own place, laid once
            else
            {
                float Clear(Vector3 q) { float m = 1e9f; for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++) if (FireWood[i].Count > 0) m = Mathf.Min(m, Flat(FirePoints[i] - q).magnitude); return m; }
                bool OnBank(Vector3 q) { foreach (var hit in Physics.RaycastAll(new Vector3(q.x, G(q.x, q.z) + 6f, q.z), Vector3.down, 6f - 0.05f, ~0, QueryTriggerInteraction.Ignore)) if (hit.collider.name.StartsWith("COL_") || hit.collider.name.StartsWith("BERM_")) return true; return false; } // ART-BANK-1: the pile never lies under a drift
                if (Clear(pile) < S.pileFromFireM || OnBank(pile))
                {
                    var arm = Flat(pile - fAt); bool ok = false;
                    for (int k = 1; k <= 12 && !ok; k++) foreach (float sg in new[] { 1f, -1f })
                    {
                        var q = fAt + Quaternion.Euler(0f, sg * k * 15f, 0f) * arm; q.y = G(q.x, q.z);
                        if (Clear(q) < S.pileFromFireM || OnBank(q) || Physics.CheckSphere(q + Vector3.up * 0.9f, 0.5f, ~0, QueryTriggerInteraction.Ignore) || Physics.Linecast(fAt + Vector3.up * 0.9f, q + Vector3.up * 0.9f, ~0, QueryTriggerInteraction.Ignore) && Flat(q - body).magnitude > Flat(fAt - body).magnitude + arm.magnitude) continue;
                        pile = q; PileTurnDeg = sg * k * 15f; ok = true; break;
                    }
                }
            }
            if (hullKept) { var hk2 = hullLaid[LayKey]; if (Flat(hk2.pile - pile).magnitude > 0.01f) Debug.Log($"CW hull night: the wood pile keeps the first lay's place; now it would have lain {Flat(hk2.pile - pile).magnitude:0.00} m away"); pile = hk2.pile; PileTurnDeg = hk2.turn; }
            pile.y = hullKept ? pile.y : G(pile.x, pile.z); PileAt = pile; if (!hullKept && Lay == null && S.crashYawDeg < 0f) hullLaid[LayKey] = (body, fAt, part, pile, PileTurnDeg);
            var along = Flat(pile - fAt).sqrMagnitude > 0.01f ? Vector3.Cross(Vector3.up, Flat(pile - fAt).normalized) : Vector3.forward;
            for (int k = 0; k < S.pilePieces; k++) PileWood.Add(WreckWood(false, pile + Flat(pile - fAt).normalized * ((k % 4) * 0.06f - 0.09f), along));
            LayPlugs();
            HullNightLaid = true; HullLaidRealT = Time.realtimeSinceStartup; FillPlaces();
            if (S.wakeAtHull && !ProbeWakeAtSpawn) WakeAtHull(body, fAt);
            PickBenchSpot(body, fAt);
            HullNightNote = $"hull fire in {part} (floor under it and the step to his place: {HullFloorTiltM * 100f:0} cm; {HullFloorNote}): {S.hullFireLit} lit pieces of {HullFireCm:0.0} cm x {S.wreckWoodLenM} m; pile of {S.pilePieces} at {Flat(pile - fAt).magnitude:0.0} m from the hull fire, {Flat(pile - body).magnitude:0.0} m from his place{(near >= 0 ? $" (the model's fire point {near + 1}, {nd:0.0} m from the hull fire{(Mathf.Abs(PileTurnDeg) > 0.1f ? $"; turned {PileTurnDeg:0} degrees about the hull fire to stay {S.pileFromFireM:0} m clear of a burning site fire" : "")})" : "")}; {taken:0} site fires within {S.noLogsWithinM:0} m not laid";
            Debug.Log("CW hull night: " + HullNightNote);
        }
        // ================= WORLD-CW-11: the axe by the wake spot (story v5, director 12-19) =================
        // The Loop's own axe (a plain "axe": no wear since 12-29) lies as one of the Loop's dropped bundles: F takes it, as after a
        // death. Its look is the LD model's own axe marker (MRK_Axe_*), brought to within axeWithinM of the wake spot, in his first
        // view, when the model has it farther off. No new item, no new rule. A new run lays it again.
        GE.Survival.Loop.LoopInventory inv11; GE.Survival.Loop.LoopInventory.Bundle axeBundle; bool axeNone;
        public bool AxeLaid { get; private set; }
        public Vector3 AxeAt { get; private set; }
        public string AxeNote { get; private set; } = "";
        public bool AxeTaken => axeBundle != null && axeBundle.Things != null && axeBundle.Things.Count == 0;
        void AxeTick()
        {
            if (!CrashLaid || !crashRoot || S.axeWithinM <= 0f || axeNone || AxeTaken) return;
            if (axeBundle != null && axeBundle.Go) return;
            if (S.hullNight && S.wakeAtHull && !ProbeWakeAtSpawn && !HullNightLaid && !HullNightGivenUp) return; // NIGHT-FIX-1: it lies by where he wakes, and that is known once the hull night lies
            if (!inv11) inv11 = FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); if (!inv11 || inv11.settings == null || inv11.Inv == null) return;
            if (axeBundle != null) inv11.Bundles.Remove(axeBundle); // the Loop cleared its bundles (a new run): lay it again
            Transform pt = Find(crashRoot, "PT_Axe"), haft = Find(crashRoot, "MRK_Axe_Haft"), head = Find(crashRoot, "MRK_Axe_Head");
            if (!haft && !head) { axeNone = true; AxeNote = "the model has no axe marker (MRK_Axe_*): no axe laid"; Debug.LogWarning("CW axe: " + AxeNote); return; }
            if (CrashFinds.Active(this)) { axeNone = true; if (haft) haft.gameObject.SetActive(false); if (head) head.gameObject.SetActive(false); AxeNote = "no axe is given: he makes it from a stick and a hand rock (crash.finds_by_rule)"; Debug.Log("CW axe: " + AxeNote); return; } // the director's ladder, step 3; the model's own drawn axe goes too, so none is seen that cannot be taken
            Vector3 src = pt ? pt.position : (haft ? haft : head).position; Vector3 wake = WakeAt; float d0 = Flat(src - wake).magnitude;
            Vector3 view = WokeAtHull ? WakeView : ModelFires.Count > 0 && Flat(ModelFires[0] - SpawnAt).sqrMagnitude > 0.01f ? Flat(ModelFires[0] - SpawnAt).normalized : Vector3.forward;
            Vector3 at = d0 <= S.axeWithinM ? src : wake + Quaternion.Euler(0f, 25f, 0f) * view * Mathf.Min(2.2f, S.axeWithinM); bool onWay = false;
            // NIGHT-FIX-1 (the Lead 12-27): he wakes in the hull: the axe lies on his own way out (walkable by the way's own rule), 1.2 m or more from him, within S.axeWithinM, clear of every fire
            if (WokeAtHull && d0 > S.axeWithinM && wakeWay != null) { float len = 0f; for (int k = 1; k < wakeWay.Count && !onWay; k++) { len += Flat(wakeWay[k] - wakeWay[k - 1]).magnitude; var q = wakeWay[k]; float dq = Flat(q - wake).magnitude; if (dq < 1.2f || dq > S.axeWithinM) continue; float near = Flat(HullFireAt - q).magnitude; foreach (var f in FirePoints) near = Mathf.Min(near, Flat(f - q).magnitude); if (near >= S.axeFromFireM) { at = q; onWay = true; } } }
            // CW-18: never in a crash fire (the plan's wake fire F1 burns right by him): turned about him until it is clear
            for (int k = 1; k <= 12 && !onWay; k++) { float near = WokeAtHull ? Flat(HullFireAt - at).magnitude : 1e9f; foreach (var f in FirePoints) near = Mathf.Min(near, Flat(f - at).magnitude); if (near >= S.axeFromFireM) break; float a = (k % 2 == 1 ? 1f : -1f) * 30f * ((k + 1) / 2); at = wake + Quaternion.Euler(0f, 25f + a, 0f) * view * Mathf.Min(2.2f, S.axeWithinM); }
            at.y = WokeAtHull ? Mathf.Max(StandY(at.x, at.z), G(at.x, at.z)) : G(at.x, at.z); float lift = at.y - G(at.x, at.z); /* never under the fine ground (the Checker 12-27: StandY starts from the coarse land height, 35 cm under the fine ground on seed 1) */
            var go = new GameObject("Axe on the snow (CW-11: the Loop's axe as a dropped bundle; look = the LD marker MRK_Axe)").transform; go.SetParent(crashRoot, true); go.position = at;
            foreach (var m in new[] { haft, head })
            {
                if (!m) continue; var c = Instantiate(m.gameObject, go, true); c.SetActive(true); m.gameObject.SetActive(false);
                Vector3 o = Flat(m.position - src), q = at + o; c.transform.position = new Vector3(q.x, G(q.x, q.z) + lift + Mathf.Max(0.02f, m.position.y - G(m.position.x, m.position.z)), q.z);
            }
            axeBundle = new GE.Survival.Loop.LoopInventory.Bundle { Go = go, Things = new List<object> { GE.Survival.Loop.LoopCraft.NewAxe() } }; inv11.Bundles.Add(axeBundle);
            AxeAt = at; AxeLaid = true;
            AxeNote = $"the axe lies at ({at.x:0.0}, {at.z:0.0}), {Flat(at - wake).magnitude:0.0} m from where he wakes{(WokeAtHull ? $" (his hull place; {(onWay ? "on his way out" : "beside him, not on his way out")}; {Flat(HullFireAt - at).magnitude:0.0} m from the hull fire; {lift * 100f:0} cm above the ground)" : "")}, {Vector3.Angle(view, Flat(at - wake)):0} deg off his first view{(d0 <= S.axeWithinM ? " (at the model's own axe point)" : $" (brought in: the model's axe point is {d0:0.0} m from the wake spot)")}; F takes it (the Loop's dropped bundle, reach {inv11.settings.gatherReachM} m)";
            Debug.Log("CW axe: " + AxeNote);
        }
        // WORLD-CW-13a (director 12-22): no tree he can fell stands near the crash: the crash burnt and flattened the stand; trees are the day-two
        // resource. A standing tree inside the zone goes as it is made real (never one he has struck), and a charred stump, snag or flattened trunk
        // stands in its place: the axe rig's own tree shape, cut short or laid down, black (a STAND-IN look, listed for Art). They are not wood
        // pieces and not trees: no rule reads them (the axe, the hands and the fire find nothing in them).
        public int TreesCleared { get; private set; }
        public int CharredStumps { get; private set; }
        public int CharredSnags { get; private set; }
        public int CharredTrunks { get; private set; }
        public float ZoneDist(Vector3 p)
        {
            float d = Flat(p - SiteAt).magnitude; foreach (var f in ModelFires) d = Mathf.Min(d, Flat(p - f).magnitude);
            if (HullNightLaid) d = Mathf.Min(d, Flat(p - HullFireAt).magnitude); return d;
        }
        // 12-30 (the director 12-28: the wreck crashes INTO the forest, wood is easy near it): in the dead forest the crash's lane says what is burnt (crash_lanes.csv: its rings), and the forest plants no live tree there. Its trees are never taken away here.
        // Any other tree near the crash (the camp's own stand, the land's scatter) still goes, or it would stand among the forest's in a place nobody asked for; on burnt ground it leaves a charred part, in the live forest nothing
        CrashLane LaneNow => Lay != null ? Lay.Lane : null; readonly HashSet<WoodAxe.Standing> forestTrees = new HashSet<WoodAxe.Standing>();
        Transform charRoot; Material charMat; WoodAxe axe13; float treeT; readonly List<Vector3> charredAt = new List<Vector3>(); public int CharredTwice { get; private set; } bool charSaid;
        // CRASH-LOGS-1 (crash.real_logs): the felled and burnt trunks as real wood, the burnt trees that stand as the axe's own; made with the crash, gone with it
        CrashLogs logs; public CrashLogs LogsNow => logs; CrashLogs RealLogs() { if (!logs) { logs = crashRoot.gameObject.AddComponent<CrashLogs>(); if (!fire) fire = FindAnyObjectByType<WoodFireRig>(); logs.Begin(k => Wood(k), () => T ? T.Ground : null, fire, T.Player.transform); } return logs; }
        public bool HullTree(WoodAxe.Standing t) => hullTrees.Contains(t); // one of the few trees the hull night plants for him to cut
        void TreeZoneTick()
        {
            if (!CrashLaid || S.noTreeM <= 0f || Time.time < treeT) return; treeT = Time.time + 0.25f;
            if (!charSaid && Time.timeSinceLevelLoad > 15f) { charSaid = true; Debug.Log($"CW charred stand settled 15 s after the scene loaded: {TreesCleared} trees cleared, {CharredStumps} stumps, {CharredSnags} snags, {CharredTrunks} trunks, {(charRoot ? charRoot.childCount : 0)} parts under its root; {CharredTwice} second lays taken away"); }
            if (!axe13) axe13 = FindAnyObjectByType<WoodAxe>(); if (!axe13) return;
            var lane = LaneNow; forestTrees.Clear(); if (lane != null && GE.Survival.Camp.ForestWood.I) foreach (var s in GE.Survival.Camp.ForestWood.I.Standing) forestTrees.Add(s);
            for (int i = axe13.Trees.Count - 1; i >= 0; i--)
            {
                var t = axe13.Trees[i]; if (forestTrees.Contains(t) || (logs && logs.Has(t))) continue; if (t == null || t.Falling || !t.Go || t.Swings > 0 || hullTrees.Contains(t) || ZoneDist(t.At) > S.noTreeM) continue;
                if (t.Stump) continue; // tree.stump
                var go = t.Go; axe13.Trees.RemoveAt(i); t.Go = null; Destroy(go.gameObject);
                // a tree laid AGAIN at a charred place: taken away, nothing new. After a restart the camp planted twice (Camp/CampRig.cs:105 through Loop/LoopRig.NewForest: this clearing took the list's first tree away, which reads there as a new forest), and each lay left its charred parts: 10 parts more than at a first start (the office, 044c93a59)
                bool twice = false; foreach (var c in charredAt) if (Flat(c - t.At).sqrMagnitude < 0.01f) { twice = true; break; } if (twice) { CharredTwice++; Debug.Log($"CW charred stand: a '{t.Name}' laid again at ({t.At.x:0.0}, {t.At.z:0.0}), {Time.timeSinceLevelLoad:0.0} s after the scene loaded: taken away, no second charred part ({CharredTwice} so far)"); continue; }
                charredAt.Add(t.At); TreesCleared++; if (lane != null && !lane.Burnt(t.At.x, t.At.z)) continue;
                Charred(t);
            }
        }
        Material CharMat() { if (!charMat) { charMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Charred wood (CW-13a stand-in)", color = new Color(0.045f, 0.04f, 0.038f) }; charMat.SetFloat("_Smoothness", 0.04f); } return charMat; }
        void Charred(WoodAxe.Standing t)
        {
            if (!charRoot) { charRoot = new GameObject("Charred stand (CW-13a, stand-in look)").transform; charRoot.SetParent(crashRoot ? crashRoot : transform, true); }
            CharMat();
            Vector3 mid = SiteAt; if (FirePoints.Count > 0) { mid = Vector3.zero; foreach (var f in FirePoints) mid += f; mid /= FirePoints.Count; }
            var away = Flat(t.At - mid); away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward;
            int hx = Mathf.RoundToInt(t.At.x * 7f) * 73856093 ^ Mathf.RoundToInt(t.At.z * 7f) * 19349663; float u = Mathf.Abs(hx % 1000) / 1000f, v = Mathf.Abs(hx / 1000 % 1000) / 1000f;
            Vector3 a = SiteAt, b = HullNightLaid ? HullFireAt : mid, ab = Flat(b - a); float k = ab.sqrMagnitude > 0.01f ? Mathf.Clamp01(Vector3.Dot(Flat(t.At - a), ab) / ab.sqrMagnitude) : 0f;
            bool sight = Flat(t.At - (a + ab * k)).magnitude < S.sightLineM;   // the clear sight line from the wake spot to the nose: low stumps only
            bool lie = !sight && u < 0.2f && t.ButtCm >= 15f;
            float h = lie ? t.H : sight || u < 0.6f ? Mathf.Min(0.3f + 0.5f * v, t.H * 0.5f) : Mathf.Min(1.3f + 1.7f * v, t.H * 0.7f);
            float top = lie ? t.TopCm : Mathf.Lerp(t.ButtCm, t.TopCm, h / Mathf.Max(0.1f, t.H));
            var st = axe13.PlantAt(t.At, t.ButtCm, top, h, lie ? "charred trunk" : h < 0.9f ? "charred stump" : "charred snag"); axe13.Trees.Remove(st);
            bool real = CrashLogs.On && crashRoot, stands = real && !lie && h >= 0.9f; var go = st.Go; if (!stands) st.Go = null; if (!go) return; go.SetParent(charRoot, true);
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = charMat;
            if (lie)
            {
                var tip = t.At + away * t.H; tip.y = T.Gen.Height(tip.x, tip.z); var dir = (tip - t.At).normalized;
                go.rotation = Quaternion.FromToRotation(Vector3.up, dir); go.position = t.At + Vector3.up * (t.ButtCm * 0.004f); CharredTrunks++; if (real) { var pic = go.gameObject; RealLogs().Add("burnt trunk", go.position, go.position + dir * h * GE.Survival.Core.SizeLook.Tall, t.ButtCm, t.TopCm, on => { if (pic) pic.SetActive(on); }); }
            }
            else if (h >= 0.9f) { go.rotation = Quaternion.AngleAxis(3f + 9f * u, Vector3.Cross(Vector3.up, away)); CharredSnags++;
                if (stands) { var lean = go.rotation; RealLogs().AddTree(st, () => { var s2 = axe13.PlantAt(t.At, t.ButtCm, top, h, "charred snag"); s2.Go.SetParent(charRoot, true); s2.Go.rotation = lean; foreach (var r in s2.Go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = charMat; return s2; }); axe13.Trees.Add(st); } }
            else { CharredStumps++; if (TreeHarm.On && TreeHarm.StumpOn) { st.Go = go; if (!axe13.TakeBurnt(st, WoodCut.FellSwings(axe13.Cut, t.ButtCm * 0.01f))) { st.Go = null; Destroy(go.gameObject); } } } // tree.stump: a real one, not a picture
        }
        // the world's own loose dead wood near the hull fire goes as it is made real; wood he has had in his hands is never touched
        void HullNightTick()
        {
            if (!HullNightLaid || S.noLooseWoodM <= 0f) return;
            if (!loop) loop = FindAnyObjectByType<GE.Survival.Loop.LoopRig>(); var sc = loop ? loop.TheScatter : null; if (sc == null) return;
            if (sc.Pieces.Count < looseSeen) looseSeen = 0;
            for (; looseSeen < sc.Pieces.Count; looseSeen++)
            {
                var p = sc.Pieces[looseSeen]; if (p == null || p.Held || p.Carried || p.AnyHot) continue;
                if (Flat((p.A + p.B) * 0.5f - HullFireAt).magnitude <= S.noLooseWoodM && Wood(WoodAsk.Take(p)) != null) LooseTaken++;
            }
        }
        // a small fire: four pieces of one thickness, chosen by the wood fire's own burn rule so the flames die near the hour, on two sticks
        float BuildSmallFire(Vector3 at, float outHour, int pieces = 4)
        {
            var W = fire.W.Set; var c = one.DaySettings.clock; float hoursOn = Mathf.Repeat(outHour - S.startHour, 24f), playS = hoursOn / 12f * DayClock.NightS(c);
            float flameShare = 1f - Mathf.Sqrt(Mathf.Clamp01(W.emberShare)); // the flame dies at emberShare of the wood left (a square-root burn-down)
            float cm = Mathf.Pow(Mathf.Max(1f, playS * W.burnSpeed / Mathf.Max(0.1f, W.fuelLastsMul) / (flameShare * Mathf.Max(1f, W.lifeS)) * S.smallBurnTrim), 1f / Mathf.Max(0.5f, W.lifePow));
            cm = Mathf.Clamp(cm, 0.8f, 11f); float bed = Mathf.Min(2f, cm); // the two sticks under it are no thicker, or they would outlast the plan
            var list = new List<WoodPiece>(); at.y = fire.RestY(at, at, 0f, null);
            void Put(string k, float thick, float len, float yaw, Vector3 off)
            {
                list.Add(Wood(WoodAsk.Lay(k, thick, len, at + off, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, false)));
            }
            for (int k = 0; k < pieces; k++) Put(cm >= 8f ? "log" : "branch", cm, cm >= 8f ? 0.45f : 0.7f, k < 4 ? (k % 2 == 0 ? 0f : 90f) : 45f + 90f * (k % 2) + 22f * (k / 2 - 2), k < 4 ? new Vector3((k % 2 - 0.5f) * 0.12f, 0f, (k / 2 - 0.5f) * 0.12f) : Vector3.zero);
            Put(bed < 1.5f ? "twig" : "stick", bed, 0.7f, 45f, Vector3.zero); Put(bed < 1.5f ? "twig" : "stick", bed, 0.7f, 135f, Vector3.zero);
            foreach (var p in list) Wood(WoodAsk.Light(p));
            myWood.AddRange(list); FireWood.Add(list); return cm;
        }
        // size 2 = the big one (4 logs), 1 = a camp fire (2 logs), 0 = the small one (1 log); all alight (the wood fire gate's own way)
        void BuildFire(Vector3 at, int size)
        {
            var list = new List<WoodPiece>(); at.y = fire.RestY(at, at, 0f, null);
            void Put(string k, float yaw, Vector3 off)
            {
                float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == k) len = x.len;
                list.Add(Wood(WoodAsk.Lay(k, 0f, len, at + off, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, false)));
            }
            if (size >= 2) { for (int k = 0; k < 4; k++) Put("log", k % 2 == 0 ? 0f : 90f, new Vector3((k % 2 - 0.5f) * 0.2f, 0f, (k / 2 - 0.5f) * 0.2f)); for (int k = 0; k < 3; k++) Put("branch", 60f * k, Vector3.zero); for (int k = 0; k < 3; k++) Put("stick", 60f * k + 30f, Vector3.zero); }
            else if (size == 1) { Put("log", 0f, new Vector3(-0.09f, 0f, 0f)); Put("log", 0f, new Vector3(0.09f, 0f, 0f)); Put("branch", 90f, Vector3.zero); Put("stick", 45f, Vector3.zero); Put("stick", 135f, Vector3.zero); }
            else { Put("log", 0f, Vector3.zero); Put("stick", 45f, Vector3.zero); Put("stick", 135f, Vector3.zero); }
            foreach (var p in list) Wood(WoodAsk.Light(p));
            myWood.AddRange(list); FireWood.Add(list);
        }

        // ================= the Watcher =================
        const float FarHoleFrom = 0.8f; // of the near ground's ring: nothing of my far land nearer than this, all of it from the ring's edge on
        TerrainGen builtFor; bool building; Transform watcherRoot, model, artMountain, eyeNode, glow; Mesh farMesh; GameObject farLand;
        Material bodyMat, haloMat, eyeMat, landMat, glowMat; float seatedH = -1f, seatedDrop = -1f; bool seatedArt;
        float figH0 = 304f, bottom0 = 107f, eyeD0 = 5f; Vector3 facing0 = Vector3.forward; bool hideWatcher;

        IEnumerator BuildWatcher()
        {
            building = true; Built = false; var g = T.Gen; var sw = System.Diagnostics.Stopwatch.StartNew(); var t0 = Time.realtimeSinceStartup;
            Vector3 sp = Home(ns.StartAt); float cell = Mathf.Max(16f, S.farCellM), R = S.searchRadiusM + 1000f, edge = T.LandEdgeM; var lm = T.LandMiddle; // the land's own middle and edge (today: home and 5 km edge, as before)
            float x0 = Mathf.Max(lm.x - edge, sp.x - R), x1 = Mathf.Min(lm.x + edge, sp.x + R), z0 = Mathf.Max(lm.y - edge, sp.z - R), z1 = Mathf.Min(lm.y + edge, sp.z + R);
            int nx = Mathf.FloorToInt((x1 - x0) / cell) + 1, nz = Mathf.FloorToInt((z1 - z0) / cell) + 1; var h = new float[nx * nz];
            for (int j = 0; j < nz; j++)
            {
                for (int i = 0; i < nx; i++) h[j * nx + i] = g.Height(x0 + i * cell, z0 + j * cell);
                if (sw.ElapsedMilliseconds >= 4) { yield return null; if (T.Gen != g) { building = false; yield break; } sw.Restart(); }
            }
            // the mountain: the highest ground within the search radius (not on top of the start)
            float bestY = float.MinValue; Vector3 peak = sp;
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                float x = x0 + i * cell, z = z0 + j * cell, d = new Vector2(x - sp.x, z - sp.z).magnitude; if (d > S.searchRadiusM || d < 500f) continue;
                if (h[j * nx + i] > bestY) { bestY = h[j * nx + i]; peak = new Vector3(x, bestY, z); }
            }
            { var c = peak; for (float dz = -cell; dz <= cell; dz += 8f) for (float dx = -cell; dx <= cell; dx += 8f) { float y = g.Height(c.x + dx, c.z + dz); if (y > peak.y) peak = new Vector3(c.x + dx, y, c.z + dz); } }
            yield return null; if (T.Gen != g) { building = false; yield break; }
            SpawnAt = new Vector3(sp.x, g.Height(sp.x, sp.z), sp.z); PeakAt = peak;

            // my own coarse far land (the game's far land ends at 1 km: without this the mountain is not there at all)
            var vs = new Vector3[nx * nz]; var cs = new Color[nx * nz]; var tri = new List<int>(nx * nz * 6);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                int k = j * nx + i; float x = x0 + i * cell, z = z0 + j * cell; vs[k] = new Vector3(x, h[k] - 2f, z);
                float hx = (h[j * nx + Mathf.Min(nx - 1, i + 1)] - h[j * nx + Mathf.Max(0, i - 1)]) / (2f * cell), hz = (h[Mathf.Min(nz - 1, j + 1) * nx + i] - h[Mathf.Max(0, j - 1) * nx + i]) / (2f * cell);
                float slope = Mathf.Atan(Mathf.Sqrt(hx * hx + hz * hz)) * Mathf.Rad2Deg, tone = Mathf.Lerp(0.9f, 0.42f, Mathf.InverseLerp(30f, 45f, slope));
                float d = new Vector2(x - sp.x, z - sp.z).magnitude; cs[k] = new Color(tone, tone, tone * 1.03f, Mathf.Clamp01((R - d) / 600f));
            }
            const float Inner = 960f; var fm = T.Far ? T.Far.Middle : Vector2.zero; // the game's own far land covers about +-1024 m of its Middle (FAR-LAND-1: (0, 0) on today's land)
            for (int j = 0; j < nz - 1; j++) for (int i = 0; i < nx - 1; i++)
            {
                int a = j * nx + i, b = a + 1, c = a + nx, d = c + 1;
                if (cs[a].a <= 0f && cs[b].a <= 0f && cs[c].a <= 0f && cs[d].a <= 0f) continue;
                bool In(Vector3 p) => Mathf.Abs(p.x - fm.x) < Inner && Mathf.Abs(p.z - fm.y) < Inner;
                if (In(vs[a]) && In(vs[b]) && In(vs[c]) && In(vs[d])) continue;
                tri.Add(a); tri.Add(c); tri.Add(b); tri.Add(b); tri.Add(c); tri.Add(d);
            }
            if (farMesh) Destroy(farMesh);
            farMesh = new Mesh { name = "CW far land", indexFormat = IndexFormat.UInt32 }; farMesh.vertices = vs; farMesh.colors = cs; farMesh.SetTriangles(tri, 0); farMesh.RecalculateNormals(); farMesh.RecalculateBounds(); FarTris = tri.Count / 3;
            if (!watcherRoot) MakeWatcher();
            if (!farLand)
            {
                farLand = new GameObject("CW far land (coarse, my own)"); farLand.transform.SetParent(transform, false); farLand.AddComponent<MeshFilter>();
                var mr = farLand.AddComponent<MeshRenderer>(); mr.sharedMaterial = landMat; mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
            }
            farLand.GetComponent<MeshFilter>().sharedMesh = farMesh;
            builtFor = g; building = false; Built = watcherRoot; if (Built) Seat();
            Debug.Log($"CW Watcher: seed {T.Seed}, peak {PeakAt:0} = {PeakAbove:0} m above the spawn, {PeakDist:0} m away; far land {nx}x{nz} cells of {cell:0} m, {FarTris} tris, built in {Time.realtimeSinceStartup - t0:0.0} s. {ModelNote}");
        }
        void MakeWatcher()
        {
            var sh = Shader.Find("GE/WatcherBody"); if (!sh) { Debug.LogError("CW: GE/WatcherBody shader missing"); return; }
            bodyMat = new Material(sh) { name = "CW Watcher body" }; haloMat = new Material(sh) { name = "CW Watcher halo" }; eyeMat = new Material(sh) { name = "CW Watcher eye" }; landMat = new Material(sh) { name = "CW far land" };
            landMat.SetColor("_Color", Color.white); landMat.SetFloat("_Dark", 0.55f);
            var prefab = Resources.Load<GameObject>("CrashWatch/Watcher_v04_greybox");
            if (!prefab) { Debug.LogError("CW: Watcher_v04_greybox model missing (Resources/CrashWatch)"); return; }
            watcherRoot = new GameObject("Watcher (Art grey box v04, scale test)").transform; watcherRoot.SetParent(transform, false);
            model = Instantiate(prefab).transform; model.name = "Watcher_v04_greybox"; model.position = Vector3.zero; model.SetParent(watcherRoot, true);
            // MODEL FAULT (for Art): the parts parented under Watcher_Body (head, halo, and the eye under the head) come in on Blender's
            // axes (up = z) while the body itself comes in upright. Detected here and turned upright as a group; no shape is changed.
            bool reseated = false;
            { Transform bodyT = null, headT = null; foreach (var t in model.GetComponentsInChildren<Transform>(true)) { if (t.name.Contains("Body")) bodyT = t; else if (t.name.Contains("Head")) headT = t; }
              var br = bodyT ? bodyT.GetComponent<Renderer>() : null; var hr = headT ? headT.GetComponent<Renderer>() : null;
              if (br && hr && hr.bounds.max.y < br.bounds.max.y * 0.5f)
              { var q = Quaternion.Euler(-90f, 0f, 0f); foreach (Transform c in bodyT) { c.position = q * c.position; c.rotation = q * c.rotation; } reseated = true; } }
            Bounds body = new Bounds(), head = new Bounds(), eye = new Bounds(); bool hb = false, hh = false, he = false;
            foreach (var r in model.GetComponentsInChildren<MeshRenderer>(true))
            {
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; string n = r.name;
                if (n.Contains("Mountain")) { artMountain = r.transform; r.sharedMaterial = landMat; }
                else if (n.Contains("Eye")) { eyeNode = r.transform; r.sharedMaterial = eyeMat; eye = r.bounds; he = true; }
                else if (n.Contains("Halo")) r.sharedMaterial = haloMat;
                else if (n.Contains("Head")) { r.sharedMaterial = bodyMat; head = r.bounds; hh = true; }
                else if (n.Contains("Body")) { r.sharedMaterial = bodyMat; body = r.bounds; hb = true; }
                else r.sharedMaterial = bodyMat;
            }
            if (hb && hh) { bottom0 = body.min.y; figH0 = head.max.y - body.min.y; }
            if (he && hh) { var f = Flat(eye.center - head.center); if (f.sqrMagnitude > 1e-4f) facing0 = f.normalized; eyeD0 = Mathf.Max(eye.size.x, eye.size.y, eye.size.z); }
            ModelNote = $"Model: figure {figH0:0} m feet to head top, seat base at {bottom0:0} m, eye {eyeD0:0.0} m, faces {facing0:0.00}{(hb && hh && he ? "" : " (PARTS MISSING)")}{(reseated ? "; MODEL FAULT: head/halo/eye came in on the wrong axis, turned upright in code" : "")}";
            var gsh = Shader.Find("GE/WatcherGlow");
            if (gsh)
            {
                glowMat = new Material(gsh) { name = "CW Watcher eye glow" };
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Watcher eye glow (no fog)"; Destroy(q.GetComponent<Collider>()); glow = q.transform; glow.SetParent(transform, false);
                var mr = q.GetComponent<MeshRenderer>(); mr.sharedMaterial = glowMat; mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
            }
        }
        // sit it on the flank that faces the spawn: walk from the peak toward the spawn until the ground has dropped by seatDrop x its height
        public void Seat()
        {
            if (!watcherRoot || builtFor == null) return; var g = builtFor;
            float H = Mathf.Max(10f, S.heightM), k = H / figH0, want = S.seatDrop * H; seatedH = S.heightM; seatedArt = S.artSeat; seatedDrop = S.seatDrop;
            var dir = Flat(SpawnAt - PeakAt).normalized; Vector3 seat = PeakAt; float got = 0f, reach = Mathf.Min(PeakDist - 300f, Mathf.Max(600f, 0.9f * H)); // it stays on its mountain's flank (never walks down the valley to the player)
            for (float s = 0f; s <= reach; s += 8f)
            {
                var p = PeakAt + dir * s; float y = g.Height(p.x, p.z), drop = PeakAt.y - y;
                if (drop > got) { got = drop; seat = new Vector3(p.x, y, p.z); }
                if (drop >= want) break;
            }
            SeatAt = seat; SeatDropGot = got; SeatDropWanted = want; FigureH = H;
            watcherRoot.localScale = Vector3.one * k;
            watcherRoot.rotation = Quaternion.Euler(0f, (Mathf.Atan2(dir.x, dir.z) - Mathf.Atan2(facing0.x, facing0.z)) * Mathf.Rad2Deg, 0f);
            watcherRoot.position = new Vector3(seat.x, seat.y - bottom0 * k, seat.z);
            if (artMountain) artMountain.gameObject.SetActive(S.artSeat);
            HeadTopY = seat.y + H; MidAt = new Vector3(seat.x, seat.y + H * 0.5f, seat.z);
            if (eyeNode) { var r = eyeNode.GetComponent<Renderer>(); EyeAt = r ? r.bounds.center : eyeNode.position; }
            Debug.Log($"CW seat: height {H:0} m (x{k:0.00}), seat {got:0} m below the peak (wanted {want:0}), {Flat(seat - PeakAt).magnitude:0} m out from it, {Flat(seat - SpawnAt).magnitude:0} m from the spawn; head top {HeadTopY - PeakAt.y:+0;-0} m against the peak, {HeadTopY - SpawnAt.y:0} m above the spawn; from the spawn it stands {Mathf.Atan2(H, Flat(seat - SpawnAt).magnitude) * Mathf.Rad2Deg:0.0} deg tall");
        }
        // is the straight line from a to b clear of the generator's ground? (false: where it first goes under, m from a)
        public bool Sight(Vector3 a, Vector3 b, out float blockedAt)
        {
            blockedAt = -1f; var g = T.Gen; float len = Vector3.Distance(a, b); int n = Mathf.Max(8, Mathf.CeilToInt(len / 12f));
            for (int i = 1; i < n; i++) { var p = Vector3.Lerp(a, b, (float)i / n); if (g.Height(p.x, p.z) > p.y + 1f) { blockedAt = len * i / n; return false; } }
            return true;
        }
        // a probe: take the Watcher (and my far land and far clip) or the crash site (and its fires) away, to weigh each in ms
        public void Hide(bool watcher, bool crash)
        {
            hideWatcher = watcher; if (watcherRoot) watcherRoot.gameObject.SetActive(!watcher); if (beamGo && watcher) beamGo.SetActive(false); if (farLand) farLand.SetActive(!watcher); if (glow) glow.gameObject.SetActive(!watcher);
            if (crash) { if (crashRoot) crashRoot.gameObject.SetActive(false); if (fire && fire.W != null) foreach (var p in myWood) Wood(WoodAsk.Take(p)); myWood.Clear(); }
        }
        public float ShowNow { get; private set; }   // the body's extra show share through the fog (0 = the fog's own rule)
        public static bool HideBeam, HideGlow, HideBody; // a probe: one part away for one drawn frame, to measure what it adds
        public Vector3 BeamLandAt { get; private set; }   // where the gaze meets the ground (the generator's ground)
        public bool BeamLands { get; private set; }
        public float BeamLen { get; private set; }
        public double BeamMarchMs { get; private set; }
        Transform landGlow; Material landGlowMat; Renderer[] bodyRends; Renderer beamRend, glowRend, landRend;
        public Vector3 BeamDir { get; private set; }
        GE.Survival.Camp.DayFog dayFog; Texture2D fogLut; Color32[] lutPx; const int LutN = 256; const float LutMaxM = 8000f;
        Mesh beamMesh; Material beamMat; GameObject beamGo; Vector3[] beamV; const int BeamSegs = 24;

        // the fog share (0 clear .. 1 gone) the world draws at a distance right now: the day fog's own curve, else Unity's fog
        public float FogShare(float d)
        {
            if (!RenderSettings.fog) return 0f;
            if (!dayFog) dayFog = FindAnyObjectByType<GE.Survival.Camp.DayFog>();
            if (RenderSettings.fogMode == FogMode.Linear)
            {
                if (dayFog && dayFog.On) return Mathf.Clamp01(dayFog.ShareAt(d));
                return Mathf.Clamp01((d - RenderSettings.fogStartDistance) / Mathf.Max(0.01f, RenderSettings.fogEndDistance - RenderSettings.fogStartDistance));
            }
            float k = RenderSettings.fogDensity * d;
            return 1f - (RenderSettings.fogMode == FogMode.ExponentialSquared ? Mathf.Exp(-k * k) : Mathf.Exp(-k));
        }
        // the nearest distance at which the fog share reaches `share` (-1: never within 8 km)
        public float FogReach(float share) { for (float d = 5f; d <= LutMaxM; d += 5f) if (FogShare(d) >= share) return d; return -1f; }

        // SLEEPER-FIX-1 (director 12-24: "the whole screen turned black"): in his first Play the body's warmth became NaN (the play log: 84, then NaN, 17.7 m from a fire
        // that had just gone down to embers). A NaN warmth makes the cold look's colour strength NaN and the whole picture goes black, and it never comes back.
        // Where the bad number is made is NOT found yet. Until it is: the last good warmth and health are kept here and put back the same frame, and every input is written once to the log
        GE.Survival.FireScene.ColdBody nanBody; float nanSaidT = -99f; int nanSeenWas; public static int NanCaught { get; private set; }
        // the NaN's cure is in ColdBody (it does not take a reading that is not a number, and counts it); here only the one red log line, with every reading, so the source can be named
        void NanGuard()
        {
            if (!nanBody) { if (Time.frameCount % 30 != 0) return; nanBody = FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); if (!nanBody) return; nanSeenWas = nanBody.NanSeen; }
            if (nanBody.NanSeen == nanSeenWas) return; NanCaught += nanBody.NanSeen - nanSeenWas; nanSeenWas = nanBody.NanSeen;
            if (Time.time - nanSaidT < 5f) return; nanSaidT = Time.time;
            var pl = one != null && one.Valley != null ? one.Valley.Player : null; var w = pl ? pl.GetComponent<GE.Survival.Core.Walker>() : null; var p = pl ? pl.transform.position : nanBody.transform.position;
            Debug.LogError($"CW NaN: a cold reading was not a number and was not taken (warmth stays {nanBody.Warmth:0.0}, health {nanBody.Health:0.0}) at ({p.x:0.0}, {p.y:0.0}, {p.z:0.0}), frame {Time.frameCount}, dt {Time.deltaTime}; felt {nanBody.FeltNow}, eff {nanBody.EffNow}, heat {nanBody.HeatNow}"
                + (w ? $"; walker: fed {w.Env.Fed}, air {w.Env.AirC}, chill {w.Env.ChillC}, heat {w.Env.HeatC}, felt {w.Env.FeltC}, wind {w.Env.WindMs}, shelter {w.Env.Shelter}, wet {w.Wet}, speed {w.Speed}" : "; no walker on the body")
                + $" ({NanCaught} times so far)");
        }
        void LateUpdate()
        {
            if (PlayOn && one != null && S && BanksRemoved == 0) BankOffTick();
            ZoneWindTick();
            if (PlayOn && one != null && S && MazeRemoved == 0) MazeOffTick();
            JumpLate(); WallOutLate(); NanGuard();
            if (ProbeClearAir) { RenderSettings.fogStartDistance = 4000f; RenderSettings.fogEndDistance = 30000f; }
            if (!Built || hideWatcher) return;
            float day = one && one.Clock != null ? one.Clock.Light : 1f;
            float show = ShowOverride >= 0f ? ShowOverride : Mathf.Lerp(S.bodyShowNight, S.bodyShowFog, day); ShowNow = show;
            var cam = T.Camera ? T.Camera.Cam : Camera.main;
            Color air = cam && cam.clearFlags == CameraClearFlags.SolidColor ? cam.backgroundColor : RenderSettings.fogColor;
            // the fog as the world draws it, by distance, for the body and my far land (they are drawn after the fog veil)
            if (!fogLut) { fogLut = new Texture2D(LutN, 1, TextureFormat.RGBA32, false, true) { name = "CW fog by distance", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; lutPx = new Color32[LutN]; }
            for (int i = 0; i < LutN; i++) { byte b = (byte)Mathf.RoundToInt(255f * FogShare((i + 0.5f) / LutN * LutMaxM)); lutPx[i] = new Color32(b, b, b, 255); }
            fogLut.SetPixels32(lutPx); fogLut.Apply(false);
            float lit = Mathf.Lerp(0.07f, 1f, day) * GE.Survival.WeatherLook.DayDim.Light; var sun = RenderSettings.sun; Vector4 sd = sun ? -sun.transform.forward : new Vector3(0.3f, 0.8f, 0.3f);
            void Set(Material m, Color c, float sh, float li) { if (!m) return; m.SetColor("_Color", c); m.SetColor("_Air", air); m.SetFloat("_Show", sh); m.SetFloat("_Lit", li); m.SetVector("_SunDir", sd); m.SetTexture("_FogLut", fogLut); m.SetFloat("_LutMax", LutMaxM); }
            Set(bodyMat, S.bodyColour, show, lit); Set(haloMat, S.haloColour, show, lit);
            // FAR-SHEET-1: on the 12 km land he wakes and walks outside the hole left in my far land round the world's middle, and its 64 m cells rose through the snow round him. There it is not drawn where the near ground is: a round hole that goes with him. Today's land: no such hole, as before
            if (landMat && T.Player) { var him = T.Player.transform.position; float ring = T.Settings.drawRadius; landMat.SetVector("_Hole", T.Land12kOn ? new Vector4(him.x, him.z, ring * FarHoleFrom, ring) : Vector4.zero); }
            Set(landMat, Color.white, show * S.landShowMul, lit); Set(eyeMat, S.eyeColour, 1f, 1f);
            if (eyeMat) eyeMat.SetFloat("_Dark", 1f);
            if (glowMat) { var c = S.eyeColour; c.a = Mathf.Lerp(S.eyeNight, S.eyeDay, day); glowMat.SetColor("_Color", c); }
            if (cam) cam.farClipPlane = Mathf.Max(cam.farClipPlane, S.farClipM);

            // the gaze: a slow search over the land in front of it (about the line to the spawn)
            bool beam = S.beamOn; if (beam && !beamGo) MakeBeam(); if (beamGo) beamGo.SetActive(beam);
            if (beam && beamGo)
            {
                float t = Time.time / Mathf.Max(1f, S.beamSweepS) * Mathf.PI * 2f;
                var to = SpawnAt - EyeAt; float reach = Flat(to).magnitude * (1f + S.beamReachSwing * Mathf.Sin(t * 0.37f + 1.3f));
                var flat = Quaternion.Euler(0f, S.beamSweepDeg * Mathf.Sin(t), 0f) * Flat(to).normalized;
                SwingDir = (new Vector3(flat.x * reach, to.y, flat.z * reach)).normalized; BeamDir = GazeAim.HasValue ? (GazeAim.Value - EyeAt).normalized : SwingDir;
                var c = S.beamColour; c.a = Mathf.Lerp(S.beamNight, S.beamDay, day) * GazeShare; beamMat.SetColor("_Color", c);
                // where it lands: walk the line over the generator's ground, then halve in
                var sw = System.Diagnostics.Stopwatch.StartNew();
                if (GazeAim.HasValue) { BeamLands = true; BeamLen = Vector3.Distance(EyeAt, GazeAim.Value); } // WATCH-GAZE: the gaze has found the ground itself
                else { BeamLands = March(BeamDir, out float len); BeamLen = len; }
                BeamLandAt = EyeAt + BeamDir * BeamLen; BeamMarchMs = sw.Elapsed.TotalMilliseconds;
                beamMat.SetFloat("_Open", BeamLands ? 0f : 1f);
                if (landGlowMat) { var lc = S.beamColour; lc.a = Mathf.Lerp(S.beamNight, S.beamDay, day) * S.beamLandGlow * GazeShare; landGlowMat.SetColor("_Color", lc); }
            }
        }
        // WATCH-GAZE (Lead 12-24): the Watcher's mind lives in _Survival/WatchGaze/. It hands a landing point here and the approved search
        // ribbon runs to it; null = my own slow swing, as before. SwingLandAt: where that swing lands now (the gaze turns back to it)
        [System.NonSerialized] public Vector3? GazeAim;
        [System.NonSerialized] public float GazeShare = 1f; // WATCH-GAZE: the ribbon keeps this share of its strength (the eye blind); 1 = as approved
        public Vector3 SwingDir { get; private set; }
        public Vector3 SwingLandAt { get { if (SwingDir == Vector3.zero) return SpawnAt; March(SwingDir, out float len); return EyeAt + SwingDir * len; } }
        // the height of the ground the player can stand on: the real snow where it is loaded, the generator's land beyond
        public float GroundY(float x, float z) => T.Ground != null && T.Ground.Contains(x, z) ? T.Ground.SurfaceHeight(x, z) : T.Gen.Height(x, z);
        // where a line from the eye meets the ground: walk it, then halve in
        bool March(Vector3 dir, out float len)
        {
            float maxL = Mathf.Max(100f, S.beamLengthM), step = 32f, a = 0f, b = -1f;
            for (float d = step; d <= maxL; d += step) { var q = EyeAt + dir * d; if (q.y <= GroundY(q.x, q.z)) { b = d; break; } a = d; }
            if (b <= 0f) { len = maxL; return false; }
            for (int i = 0; i < 7; i++) { float m = (a + b) * 0.5f; var q = EyeAt + dir * m; if (q.y <= GroundY(q.x, q.z)) b = m; else a = m; }
            len = b; return true;
        }
        void MakeBeam()
        {
            var sh = Shader.Find("GE/WatcherBeam"); if (!sh) { Debug.LogError("CW: GE/WatcherBeam shader missing"); S.beamOn = false; return; }
            beamMat = new Material(sh) { name = "CW Watcher gaze beam" };
            beamGo = new GameObject("Watcher gaze beam (no fog, no light)"); beamGo.transform.SetParent(transform, false);
            beamMesh = new Mesh { name = "CW gaze beam" }; beamMesh.MarkDynamic(); int n = BeamSegs + 1; beamV = new Vector3[n * 2]; var uv = new Vector2[n * 2]; var tri = new int[BeamSegs * 6];
            for (int i = 0; i < n; i++) { uv[i * 2] = new Vector2(0f, (float)i / BeamSegs); uv[i * 2 + 1] = new Vector2(1f, (float)i / BeamSegs); }
            for (int i = 0; i < BeamSegs; i++) { int a = i * 2, k = i * 6; tri[k] = a; tri[k + 1] = a + 2; tri[k + 2] = a + 1; tri[k + 3] = a + 1; tri[k + 4] = a + 2; tri[k + 5] = a + 3; }
            beamMesh.vertices = beamV; beamMesh.uv = uv; beamMesh.triangles = tri; beamMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 40000f);
            beamGo.AddComponent<MeshFilter>().sharedMesh = beamMesh; var mr = beamGo.AddComponent<MeshRenderer>(); mr.sharedMaterial = beamMat; mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false; beamRend = mr;
            var gsh = Shader.Find("GE/WatcherGlow");
            if (gsh)
            {
                landGlowMat = new Material(gsh) { name = "CW gaze landing glow" };
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Watcher gaze landing glow (no fog, no light)"; Destroy(q.GetComponent<Collider>()); landGlow = q.transform; landGlow.SetParent(beamGo.transform, false);
                landRend = q.GetComponent<MeshRenderer>(); landRend.sharedMaterial = landGlowMat; landRend.shadowCastingMode = ShadowCastingMode.Off; landRend.receiveShadows = false;
            }
        }
        // just before each game camera draws: the far clip (others set it short, the night look to 45 m), the eye's glow and the beam's ribbon facing it
        void OnCam(ScriptableRenderContext ctx, Camera cam)
        {
            if (!Built || hideWatcher || !cam || cam.cameraType != CameraType.Game) return;
            cam.farClipPlane = Mathf.Max(cam.farClipPlane, S.farClipM);
            var c = cam.transform.position;
            if (bodyRends == null && watcherRoot) { var l = new System.Collections.Generic.List<Renderer>(); foreach (var rr in watcherRoot.GetComponentsInChildren<Renderer>(true)) if (rr.sharedMaterial == bodyMat || rr.sharedMaterial == haloMat) l.Add(rr); bodyRends = l.ToArray(); }
            if (bodyRends != null) foreach (var rr in bodyRends) if (rr) rr.enabled = !HideBody;
            if (glow) { if (!glowRend) glowRend = glow.GetComponent<Renderer>(); if (glowRend) glowRend.enabled = !HideGlow; }
            if (beamRend) beamRend.enabled = !HideBeam; if (landRend) landRend.enabled = !HideBeam && BeamLands && S.beamLandGlow > 0f;
            if (glow)
            {
                var d = EyeAt - c; float dist = d.magnitude;
                if (dist >= 1f)
                {
                    float size = Mathf.Max(eyeD0 * watcherRoot.localScale.x * S.eyeGlowMul, 2f * dist * Mathf.Tan(S.eyeMinDeg * 0.5f * Mathf.Deg2Rad));
                    float put = Mathf.Min(Mathf.Max(1f, dist - size * 0.25f), cam.farClipPlane * 0.9f);
                    glow.position = c + d / dist * put; glow.rotation = Quaternion.LookRotation(d); glow.localScale = Vector3.one * size * (put / dist);
                }
            }
            if (beamGo && beamGo.activeSelf && beamV != null && BeamDir != Vector3.zero)
            {
                // one ribbon along the gaze, turned about its own line to face this camera; never thinner than a set angle on screen
                float L = Mathf.Max(10f, BeamLen);
                for (int i = 0; i <= BeamSegs; i++)
                {
                    float u = (float)i / BeamSegs; var p = EyeAt + BeamDir * (L * u); var toCam = c - p; var side = Vector3.Cross(BeamDir, toCam);
                    side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.up;
                    float w = Mathf.Max(Mathf.Lerp(S.beamWidthM, S.beamEndWidthM, u), 2f * toCam.magnitude * Mathf.Tan(S.beamMinDeg * 0.5f * Mathf.Deg2Rad)) * 0.5f;
                    beamV[i * 2] = p - side * w; beamV[i * 2 + 1] = p + side * w;
                }
                beamMesh.vertices = beamV;
                if (landGlow && BeamLands)
                {
                    // the pool where it lands: a soft round glow just off the ground toward the camera (the ground cuts its lower half)
                    var d = BeamLandAt - c; float dist = d.magnitude; float size = Mathf.Max(S.beamEndWidthM * S.beamLandSizeMul, 2f * dist * Mathf.Tan(S.beamMinDeg * Mathf.Deg2Rad));
                    if (dist > 1f) { landGlow.position = BeamLandAt - d / dist * Mathf.Min(dist * 0.5f, size * 0.15f); landGlow.rotation = Quaternion.LookRotation(d); landGlow.localScale = Vector3.one * size; }
                }
            }
        }
    }
}
