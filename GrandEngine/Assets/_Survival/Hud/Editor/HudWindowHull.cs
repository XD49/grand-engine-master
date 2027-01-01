using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Core;
using GE.Survival.Snow;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // HULL-OPEN-1: may the machines come in through the open side of the hull (crash.hull_open)? One play, any seed (-hoSeed n), the rows from -mySwitches.
    // On: the stored map is what the rule says now; they bite him at the bench; with a wall between, no bite; the same after a loaded save and after a restart.
    // Off (the same check without the row): the box is never read again, and the numbers are printed to be laid beside the run of the game before this change.
    // Every place is found from this world. Reads only, but for the machines it sends.
    public static partial class HudGate
    {
        const string LandAsset = "Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset"; // LoopSceneTools.Land() is out of this assembly's reach
        public static void HullOpen()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-hoSeed"); int seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed; hullProof = true; ThroughSteel = 0;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1500;
            Begin("hull_open.txt", RunWindowBites());
        }

        static int hullSeed = 1; static GE.Survival.Terrain.TerrainSettings heldLand;
        /// <summary>A restart loads the world anew and the land's settings with it, from the disk, where the seed is 1: the check holds them and sets its seed again, or every restart shows seed 1</summary>
        static void HoldSeed() { heldLand = UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset); heldLand.seed = hullSeed; }

        static int benchCells;
        /// <summary>The stored map beside the rule as it answers now, cell by cell, without writing it: how many differ, and whether he stands on an open cell</summary>
        static int MapDiffers(string when, CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; T Of<T>(string f) => (T)typeof(SwarmRig).GetField(f, Hidden).GetValue(sw);
            var open = Of<byte[]>("open"); if (open == null) { Log($"   --   {when}: the map is not laid yet"); return -1; }
            var fo = Of<Vector2>("fo"); float fc = Of<float>("fc"); var gc = (SwarmGround)typeof(SwarmRig).GetProperty("GroundCall", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(sw); var feet = (GroundFeet)typeof(SwarmRig).GetProperty("Feet", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(sw);
            int nx = sw.Nx, late = 0, shut = 0, closed = 0, bench = 0, logs = 0, fells = 0; string where = "", fellAt = "", counted = ""; var high = Of<float[]>("hgt"); Physics.SyncTransforms(); uint sum = 2166136261; var him = O.Valley.Player.transform.position;
            for (int c = 0; c < open.Length; c++)
            {
                bool now = !gc.Closed(fo.x + (c % nx + 0.5f) * fc, fo.y + (c / nx + 0.5f) * fc, feet, sw.Blocked); bool was = open[c] != 0; if (!was) closed++; sum = (sum ^ open[c]) * 16777619;
                if (now == was) continue;
                // the bench he built is a wall to a body, and by design their map is not read again for it (BENCH-SPOT): its cells are counted apart
                float x = fo.x + (c % nx + 0.5f) * fc, z = fo.y + (c / nx + 0.5f) * fc; bool his1 = false, log1 = false, fell1 = false; string what = "";
                foreach (var col in Physics.OverlapBox(new Vector3(x, Mathf.Max(CrashWatchRig.I.GroundY(x, z), CrashWatchRig.I.FloorTop(x, z)) + 0.7f, z), new Vector3(fc * 0.5f + CrashWatchPatrol.BodyRoundM, 0.6f, fc * 0.5f + CrashWatchPatrol.BodyRoundM), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) { if (col.name.StartsWith("Bench at the wake hull")) his1 = true; if (col.name == "trunk") log1 = true; if (col.name == "felled trunk") fell1 = true; what += " " + col.name + ";"; }
                if (!his1) foreach (var col in Physics.OverlapBox(new Vector3(x, CrashWatchRig.I.GroundY(x, z) + 0.7f, z), new Vector3(fc * 0.5f + CrashWatchPatrol.BodyRoundM, 0.6f, fc * 0.5f + CrashWatchPatrol.BodyRoundM), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) if (col.name.StartsWith("Bench at the wake hull")) { his1 = true; what += " (under the bench's top) " + col.name + ";"; } // in the bench's middle its own top is the floor, and the search above looks over it
                if (where.Length < 1500) where += $" [({x:0.0}, {z:0.0}) {FlatM(new Vector3(x, 0f, z), him):0.0} m from him, {(was ? "open, the rule closes it" : "closed, the rule opens it")}, by it:{what}]";
                if (his1 && was) bench++; else if (was && fell1) { fells++; fellAt += $" ({x:0.0}, {z:0.0})"; } else if (now && log1) logs++; /* a felled trunk of the wreck near him has become a real log: its old shape is gone, the map is not read again for it, with the switch off too */ else if (now) late++; else shut++;
                // every cell that makes the line red and every trunk cell, whole: the list above is cut. An open cell keeps the ground's height of the reading, so a cell that closed because the ground sank shows it
                if (!his1 && (was || !log1)) counted += $" [({x:0.0}, {z:0.0}) {(was ? $"open, the rule closes it; the ground there was {high[c]:0.000} m when it was read and is {O.Valley.Ground.SurfaceHeight(x, z):0.000} m now" : "closed, the rule opens it")}, by it:{(what == "" ? " nothing" : what)}{(was && fell1 ? " (a trunk cell, counted apart)" : " COUNTED")}]";
            }
            int h = Mathf.FloorToInt((him.z - fo.y) / fc) * nx + Mathf.FloorToInt((him.x - fo.x) / fc); bool his = h >= 0 && h < open.Length && open[h] != 0;
            Log($"   --   {when}: the stored map has {closed} closed cells (mark {sum:x8}); the rule says otherwise in {late} closed and {shut} open ones; his own cell is {(his ? "open" : "CLOSED")}; read again after the floor heights {patrol.HullReads} time(s){(patrol.HullOpenNote == "" ? "" : ": " + patrol.HullOpenNote)}");
            Log($"   --   {when}: FELLED TRUNK CELLS {fells}: open on the map where a felled trunk of the wreck lies now, counted apart:{(fellAt == "" ? " none" : fellAt)}");
            if (logs > 0) Log($"   --   {when}: {logs} more cells are closed where a felled trunk of the wreck has become a real log"); float hx = fo.x + (h % nx + 0.5f) * fc, hz = fo.y + (h / nx + 0.5f) * fc; string shutBy = ""; foreach (var col in Physics.OverlapBox(new Vector3(hx, Mathf.Max(CrashWatchRig.I.GroundY(hx, hz), CrashWatchRig.I.FloorTop(hx, hz)) + 0.7f, hz), new Vector3(fc * 0.5f + CrashWatchPatrol.BodyRoundM, 0.6f, fc * 0.5f + CrashWatchPatrol.BodyRoundM), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) shutBy += " " + col.name + ";";
            Log($"   --   {when}: his cell's middle is ({hx:0.0}, {hz:0.0}); closed by the wreck {Asked<bool>(patrol, "WreckAt", hx, hz)}, by rocks, banks or the wreck {Asked<bool>(patrol, "RockAt", hx, hz)}, by water {gc.WaterCloses(hx, hz, feet)}; round it:{shutBy}"); foreach (var line in sw.MapRound(him, 10).Split('\n')) Log("          " + line); benchCells = bench; if (counted != "") Log($"   --   {when}: THE CELLS THAT COUNT AND THE TRUNK CELLS:{counted}"); if (where != "") Log($"   --   {when}: the cells that differ, {bench} of them only by the bench he built:{where}");
            return late + shut;
        }

        /// <summary>From where four are sent at him: 12 m off, on an open cell, the first of eight ways round</summary>
        static Vector3 SendFrom(CrashWatchPatrol patrol, Vector3 me)
        {
            for (int a = 90; a < 450; a += 45) { var p = Ground(me + Quaternion.Euler(0f, a, 0f) * Vector3.forward * BiteFromM); if (O.Valley.Ground.Contains(p.x, p.z) && Mathf.Abs(p.y - me.y) < 3f && !Asked<bool>(patrol, "Blocked", p) && !Asked<bool>(patrol, "BodyIn", p.x, p.z, CrashWatchPatrol.BodyRoundM)) return p; }
            return Ground(me + Vector3.right * BiteFromM);
        }

        // every frame of the hull check: is a machine it sent inside steel (a core of 7 cm: a shoulder may brush), a rock or a standing built wall, and for how long
        static readonly Dictionary<int, float> inSince = new Dictionary<int, float>(); static float inLongest; static string inWhere = ""; static int inNow;
        static SwarmRig fitOf; static double fitSeen; static int fitOver, fitFrames; static string fitSaid = "";
        static void WatchBodies()
        {
            var patrol = CrashWatchPatrol.I; var sw = patrol.Swarm; inNow = 0;
            double ms = sw.FitMs - fitSeen; if (sw != fitOf || ms < 0) { fitOf = sw; fitOver = 0; fitFrames = 0; ms = 0; } fitSeen = sw.FitMs; if (ms > 0) fitFrames++; if (ms > 0.5) { fitOver++; fitSaid += $" {ms:0.00} ms at {Time.time:0} s (its frame {fitFrames});"; }
            var hims = O.Valley.Player.transform.position;
            for (int k = 0; k < SwarmRig.Max; k++) // every machine within 10 m of him, not only the four it sent
            {
                if (!sw.IsAlive(k) || FlatM(sw.Pos[k], hims) > 10f) { inSince.Remove(k); continue; } var p = sw.Pos[k]; string by = Asked<bool>(patrol, "BodyIn", p.x, p.z, 0.07f) ? "steel" : Asked<bool>(patrol, "UnderRock", p.x, p.z) ? "a rock" : "";
                foreach (var c in BreakCells.All) if (by == "" && c != null && c.Blocking && InWall(c, p + Vector3.up * 0.5f)) by = "a built wall";
                if (by == "") { inSince.Remove(k); continue; } inNow++; if (!inSince.TryGetValue(k, out float since)) inSince[k] = since = Time.time;
                if (Time.time - since > inLongest) { inLongest = Time.time - since; inWhere = $" (machine {k} in {by} at ({p.x:0.0}, {p.z:0.0}))"; }
            }
        }
        static bool InWall(IBreakCell c, Vector3 at) { if (!c.Bounds.Contains(at)) return false; if (!(c is Component w)) return true; foreach (var col in w.GetComponentsInChildren<Collider>()) if (col.enabled && !col.isTrigger && !(col is MeshCollider mc && !mc.convex) && (col.ClosestPoint(at) - at).sqrMagnitude < 1e-8f) return true; return false; } // the wall's own shape: the box round a turned wall is far wider
        static string FineSaid(SwarmRig sw) => $"{sw.FineMade} fine maps made over {sw.FineFrames} frames, {sw.FitMs:0.0} ms in all, the most in one frame {sw.FitMost:0.00} ms, over 0.5 ms in {fitOver} of them:{(fitSaid == "" ? " none" : fitSaid)} the longest {sw.FineTook:0.00} s from its start till whole; the flood for the ways in, once for each reading of the map: {sw.ReachMade} so far, at most {sw.ReachMost:0.00} ms";
        static void SayBodies(string when) { Say(inNow == 0 && inLongest < 1f, $"{when}: no machine ends inside steel, a rock or a built wall ({inNow} now; the longest any was {inLongest:0.0} s{inWhere})"); inLongest = 0f; inWhere = ""; inSince.Clear(); }

        /// <summary>He stands where their map has no way to him. A closed hut of built walls stands round him (3.2 m, a roof on it): nobody goes straight in, nobody is inside, nobody bites; the walls hold any gnawing</summary>
        static IEnumerator Hut(CrashWatchPatrol patrol, Vector3 at, bool shut)
        {
            var life = patrol.Life; var sw = patrol.Swarm; TakeAway(life); O.Move.Place(at, 0f); yield return Kept(1.5); var me = O.Valley.Player.transform.position;
            string name = shut ? "a shut hut round him" : "one built wall before him"; var made = new List<GameObject>(); const float half = 1.6f;
            var end = sw.WayEndNow(me); var toEnd = end - me; toEnd.y = 0f; toEnd = toEnd.sqrMagnitude > 0.01f ? toEnd.normalized : Vector3.right;
            void Slab(Vector3 mid, Quaternion turn, Vector3 size, bool cell) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "built wall of the check"; g.transform.SetPositionAndRotation(mid, turn); g.transform.localScale = size; made.Add(g); if (cell) g.AddComponent<SwarmWallCell>().hp = 1e7f; }
            if (shut) { for (int a = 0; a < 360; a += 90) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; Slab(me + d * half + Vector3.up * 0.35f, Quaternion.Euler(0f, a, 0f), new Vector3(half * 2f + 0.2f, 4.5f, 0.2f), true); } Slab(me + Vector3.up * 2.7f, Quaternion.identity, new Vector3(half * 2f + 0.4f, 0.2f, half * 2f + 0.4f), false); }
            else Slab(me + toEnd * 1.2f + Vector3.up * 0.35f, Quaternion.LookRotation(toEnd), new Vector3(3f, 4.5f, 0.2f), true);
            int gone = 0; for (int k = 0; k < SwarmRig.Max; k++) if (sw.IsAlive(k) && FlatM(sw.Pos[k], me) < 8f) { sw.Remove(k); gone++; } Log($"   --   {name}: {gone} machines of the world's own that stood within 8 m of him were taken away as the walls went up");
            yield return Kept(1); foreach (var line in sw.MapRound(me, 6).Split('\n')) Log("          " + line);
            bool beside = !shut && FlatM(end, me) >= 1.8f; if (!shut && !beside) Log($"   --   {name}: the way to him ends {FlatM(end, me):0.0} m off, on his side of the wall, so they are sent from further off"); var from = beside ? end : SendFrom(patrol, me); sent.Clear(); sentGen.Clear(); for (int i = 0; i < 4; i++) { int k = sw.Spawn(from + Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * (i == 0 ? 0f : 0.9f), 0f); if (k >= 0) { sent.Add(k); sentGen.Add(sw.Gen[k]); } }
            life.enabled = true; yield return Frames(2); double ms0 = sw.FitMs; int b0 = life.Bites, l0 = sw.LastWays, f0 = sw.FitAsked, inside = 0, crossed = 0; float t0 = Time.time, near = 99f; var was = new Dictionary<int, float>();
            while (Time.time - t0 < 25f)
            {
                Keep(); WatchBodies(); var him = O.Valley.Player.transform.position; if (life.Hunters == 0) life.Call(him, 60f);
                for (int k = 0; k < SwarmRig.Max; k++) // all of them, the world's own too
                {
                    if (!sw.IsAlive(k)) { was.Remove(k); continue; } var q = sw.Pos[k] - me; near = Mathf.Min(near, FlatM(sw.Pos[k], him));
                    if (shut) { if (Mathf.Abs(q.x) < half - 0.1f && Mathf.Abs(q.z) < half - 0.1f) inside++; }
                    else { float s = Vector3.Dot(q, toEnd) - 1.2f, side = Vector3.Dot(q, Vector3.Cross(Vector3.up, toEnd)); if (was.TryGetValue(k, out float s0) && s0 > 0f && s <= 0f && Mathf.Abs(side) < 1.4f) crossed++; was[k] = s; }
                }
                yield return null;
            }
            float took = Time.time - t0; Log($"   --   {name}: his place cut off on their map {sw.HisShut}; {sent.Count} sent; straight in for {sw.LastWays - l0} machine-frames; bites {life.Bites - b0}; the nearest came {near:0.00} m; {(sw.FitAsked - f0) / took:0.0} body tests a second, {(sw.FitMs - ms0) / took:0.00} ms of them a second");
            Log($"   --   {name}: {FineSaid(sw)}"); if (shut) Say(inside == 0 && life.Bites == b0 && sw.LastWays == l0, $"{name}: nobody goes straight in ({sw.LastWays - l0} machine-frames), nobody is inside ({inside}), no bite ({life.Bites - b0})"); else Say(crossed == 0, $"{name}: nobody goes through it ({crossed})");
            SayBodies(name); foreach (var g in made) Object.Destroy(g); TakeAway(life); life.enabled = false; yield return Kept(1);
        }

        static bool WallFound; static Vector3 WallHim, WallIt;
        /// <summary>A place at the hull where he and a machine both have room, 1.0 to 1.2 m apart, with a wall of the wreck between them</summary>
        static void FindWall(CrashWatchPatrol patrol, bool closedToo = false)
        {
            WallFound = false; var r = CrashWatchRig.I; var mid = r.HullBodyAt; float best = float.MaxValue; int tried = 0;
            bool Room(Vector3 p) => O.Valley.Ground.Contains(p.x, p.z) && !Asked<bool>(patrol, "BodyIn", p.x, p.z, 0.35f);
            for (float x = -14f; x <= 14f; x += 0.4f) for (float z = -14f; z <= 14f; z += 0.4f)
            {
                var p = mid + new Vector3(x, 0f, z); p.y = Mathf.Max(r.GroundY(p.x, p.z), r.FloorTop(p.x, p.z)); float d = FlatM(p, mid); if (d >= best || !r.InCrashBox(p) || !Room(p)) continue; tried++;
                for (int a = 0; a < 360; a += 30)
                {
                    var q = p + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 1.1f; q.y = Mathf.Max(r.GroundY(q.x, q.z), r.FloorTop(q.x, q.z));
                    if (Mathf.Abs(q.y - p.y) > 0.8f || !Room(q) || (!closedToo && Asked<bool>(patrol, "Blocked", q)) || !patrol.SteelBetween(q, p)) continue; // on a cell closed to it, it would leave at once
                    best = d; WallHim = p; WallIt = q; WallFound = true; break;
                }
            }
            if (!WallFound && !closedToo) { FindWall(patrol, true); return; }
            Log($"   --   a wall between: {(WallFound ? $"he at ({WallHim.x:0.0}, {WallHim.z:0.0}), {best:0.0} m from where he wakes, the machine at ({WallIt.x:0.0}, {WallIt.z:0.0})" : "no place found")} ({tried} places looked at)");
        }

        static IEnumerator Attack(string name, bool must)
        {
            var patrol = CrashWatchPatrol.I; var life = patrol.Life; var me = O.Valley.Player.transform.position;
            yield return SendFour(name, SendFrom(patrol, me), life, "hull_" + name.Substring(0, 1));
            if (must) Say(FoundBites, $"{name}: they reach him and bite"); else Log($"   --   {name}: {(FoundBites ? "bitten" : "not bitten")}");
            TakeAway(life); life.enabled = false; yield return Kept(1);
        }

        /// <summary>The four of A are in the hull or at it. He is gone, 40 m or more off and out of their sight, so they lose him. Where does each go in 150 s, and does one stay stuck inside?</summary>
        static IEnumerator WayOut(CrashWatchPatrol patrol)
        {
            bool noRoof = false;
            var r = CrashWatchRig.I; var sw = patrol.Swarm; var life = patrol.Life;
            bool In(Vector3 p) => r.InCrashBox(p) && r.FloorTop(p.x, p.z) > r.GroundY(p.x, p.z) - 0.05f && !r.OpenSky(p.x, p.z); // on the hull's floor and under its skin
            float extra = Time.time + 6f; while (Time.time < extra) { Keep(); yield return null; } // the others come in too
            int n = sent.Count, inAtStart = 0; var was = new Vector3[n]; var wasIn = new bool[n]; var last = new Vector3[n]; var held = new float[n]; var ever = new bool[n];
            for (int i = 0; i < n; i++) if (StillMine(sw, i)) { was[i] = last[i] = sw.Pos[sent[i]]; wasIn[i] = ever[i] = In(was[i]); if (wasIn[i]) inAtStart++; }
            if (inAtStart == 0)
            {
                // he was bitten where the hull has no roof: he goes to the nearest roofed place that is open to him and on their map, and they come after him
                var fo = (Vector2)typeof(SwarmRig).GetField("fo", Hidden).GetValue(sw); float fc = (float)typeof(SwarmRig).GetField("fc", Hidden).GetValue(sw); var open = (byte[])typeof(SwarmRig).GetField("open", Hidden).GetValue(sw); var mid = r.HullBodyAt; float near = float.MaxValue; var roofed = mid; int places = 0;
                for (float x = -20f; x <= 20f; x += 0.5f) for (float z = -20f; z <= 20f; z += 0.5f)
                {
                    var p = mid + new Vector3(x, 0f, z); if (!O.Valley.Ground.Contains(p.x, p.z) || !In(p) || Asked<bool>(patrol, "BodyIn", p.x, p.z, 0.35f)) continue;
                    int cell = Mathf.FloorToInt((p.z - fo.y) / fc) * sw.Nx + Mathf.FloorToInt((p.x - fo.x) / fc); if (cell < 0 || cell >= open.Length || open[cell] == 0) continue; places++;
                    float d = FlatM(p, mid); if (d < near) { near = d; roofed = p; }
                }
                Log($"   --   the way in: {places} places under the hull's roof are open to him and on their map{(places == 0 ? "" : $"; the nearest at ({roofed.x:0.0}, {roofed.z:0.0}), {near:0.0} m from where he wakes")}");
                if (places > 0)
                {
                    roofed.y = Mathf.Max(r.GroundY(roofed.x, roofed.z), r.FloorTop(roofed.x, roofed.z)); O.Move.Place(roofed + Vector3.up * 0.05f, 0f); yield return Frames(2); life.Call(O.Valley.Player.transform.position, 60f); float t1 = Time.time;
                    while (Time.time - t1 < 20f && inAtStart < n) { Keep(); yield return null; inAtStart = 0; for (int i = 0; i < n; i++) if (StillMine(sw, i) && In(sw.Pos[sent[i]])) { ever[i] = true; inAtStart++; } }
                    for (int i = 0; i < n; i++) if (StillMine(sw, i)) last[i] = sw.Pos[sent[i]]; Log($"   --   the way in: after {Time.time - t1:0.0} s {inAtStart} of {n} are inside, {FlatM(O.Valley.Player.transform.position, roofed):0.0} m he moved");
                }
                else noRoof = true;
            }
            Log($"   --   the way out: {inAtStart} of {n} stand inside the hull as he leaves");
            var from = O.Valley.Player.transform.position; Vector3 to = from; float bestHid = -1f; int lost0 = patrol.SearchLost; float half = sw.settings.windowM * 0.5f - 6f;
            for (float m = 40f; m <= 60f; m += 5f) for (int a = 0; a < 360; a += 15)
            {
                var p = from + Quaternion.Euler(0f, a, 0f) * Vector3.forward * m; if (Mathf.Abs(p.x - sw.Site.x) > half || Mathf.Abs(p.z - sw.Site.z) > half || !O.Valley.Ground.Contains(p.x, p.z) || Asked<bool>(patrol, "Blocked", p)) continue; p.y = r.GroundY(p.x, p.z);
                int hid = 0; for (int i = 0; i < n; i++) if (StillMine(sw, i) && !LineTo(patrol, sw.Pos[sent[i]], p, out _)) hid++; if (hid + m * 0.001f > bestHid) { bestHid = hid + m * 0.001f; to = p; }
            }
            O.Move.Place(to + Vector3.up * 0.1f, 0f); var he = to; float t0 = Time.time, next = 0f, longest = 0f; Log($"   --   the way out: he is at ({to.x:0}, {to.z:0}), {FlatM(to, from):0} m off, hidden from {(int)bestHid} of them");
            while (Time.time - t0 < 150f)
            {
                Keep(); WatchBodies(); he = O.Valley.Player.transform.position; yield return null; if (Time.time - t0 < next) continue; next += 5f; string row = ""; int inside = 0;
                for (int i = 0; i < n; i++)
                {
                    if (!StillMine(sw, i)) { row += $" [{sent[i]} gone]"; continue; }
                    var p = sw.Pos[sent[i]]; bool now = In(p); now |= sw.CutOff(p); ever[i] |= now; if (now) inside++; // under its skin, or on ground the wreck cuts off
                    float went = FlatM(p, last[i]); last[i] = p; held[i] = now && went < 0.5f ? held[i] + 5f : 0f; longest = Mathf.Max(longest, held[i]);
                    row += $" [{sent[i]} ({p.x:0.0}, {p.z:0.0}) {(now ? "INSIDE" : "out")}, went {went:0.0} m, {FlatM(p, he):0} m from him, {sw.FlowNote(sent[i])}]";
                }
                Log($"   --   the way out {Time.time - t0:0} s: {inside} inside, {patrol.HuntNow}, hunting {life.Hunters}, lost him so far {patrol.SearchLost - lost0};{row}");
            }
            int stay = 0, stuck = 0, came = 0; for (int i = 0; i < n; i++) { if (ever[i]) came++; if (!StillMine(sw, i) || !(In(sw.Pos[sent[i]]) || sw.CutOff(sw.Pos[sent[i]]))) continue; stay++; if (held[i] >= 30f) stuck++; }
            if (noRoof) Log("   --   this wreck has no roofed place open to them, so none can be stuck under it"); else Say(inAtStart > 0, $"some were inside when he left ({inAtStart}; {came} were in at some time)");
            Say(patrol.SearchLost > lost0, $"they lost him ({patrol.SearchLost - lost0} of them)");
            Say(stuck == 0, $"none stays stuck inside: after 150 s {stay} inside, {stuck} of them still for 30 s or more; the longest any stood still inside was {longest:0} s");
        }

        static bool AfterFloors(CrashWatchPatrol patrol) => patrol.WreckOnMap > 0 && Held<int>(patrol, "floorsOnMap") == CrashWatchRig.I.FloorsRead;

        static int savedDiffers;
        static IEnumerator SavedLoaded(float began)
        {
            MapDiffers($"before the save, {Time.time - began:0} s after the first look", CrashWatchPatrol.I); var save = Path.Combine(Path.GetTempPath(), "hull_open_check.sav");
            Log("   --   " + O.SaveDebug(save)); yield return Kept(1); Log("   --   " + O.LoadDebug(save)); yield return Kept(7); File.Delete(save);
            CrashWatchPatrol.I.EnsureSwarm(); yield return Kept(1); savedDiffers = MapDiffers("a save loaded", CrashWatchPatrol.I);
        }

        static IEnumerator HullAsked(CrashWatchPatrol patrol, LoopInventory bag)
        {
            callAgain = true; eachFrame = WatchBodies; bool on = CrashWatchPatrol.HullOpenOn; Log($"   --   crash.hull_open is {(on ? "ON" : "off")}, seed {CrashWatchRig.I.T.Seed}");
            int d = MapDiffers("the first start", patrol); if (on) Say(d == 0 && AfterFloors(patrol), $"the machines' map is what the rule says now, read after the last of the hull's floor heights ({(patrol.HullReads > 0 ? "once more" : "its first reading came after them, so none more was due")}; {benchCells} cells differ only by the bench he built)"); else Say(patrol.HullReads == 0, "off: nothing is read again");
            if (on && patrol.HullReads > 0) Say(patrol.HullOpenNote.Contains("behind the black"), "that reading lay behind the black");
            float began = Time.time;
            if (!on)
            {   // the switch off: the same length of play as with it on (about 5 minutes), then the save and the load, for the cells a felled trunk lies on
                yield return Attack("A, at the bench", false); while (Time.time - began < 300f) { Keep(); yield return null; }
                yield return SavedLoaded(began); yield break;
            }
            var bench = O.Valley.Player.transform.position; yield return SendFour("A, at the bench", SendFrom(patrol, bench), patrol.Life, "hull_A"); bool shutThere = patrol.Swarm.HisShut; int fits = patrol.Swarm.FitAsked, inPocket = 0; for (int i = 0; i < sent.Count; i++) if (StillMine(patrol.Swarm, i) && patrol.Swarm.CutOff(patrol.Swarm.Pos[sent[i]])) inPocket++;
            Log($"   --   A, at the bench: his place cut off on their map {shutThere}; straight in for {patrol.Swarm.LastWays} machine-frames; {inPocket} stand on cut-off ground now; {fits} body tests in all, {FineSaid(patrol.Swarm)}; a fine way {patrol.Swarm.FineWay}; {patrol.Life.Hunters} hunt now"); SayBodies("on the way in"); Say(FoundBites, "A, at the bench: they reach him and bite");
            yield return WayOut(patrol); SayBodies("on the way out");
            TakeAway(patrol.Life); patrol.Life.enabled = false; yield return Kept(1); O.Move.Place(bench, 270f); yield return Kept(1.5);

            FindWall(patrol); Say(WallFound, "a place with the hull's wall between him and a machine");
            if (WallFound)
            {
                var sw = patrol.Swarm; var life = patrol.Life; O.Move.Place(WallHim, 0f); yield return Kept(1.5); var me = O.Valley.Player.transform.position;
                sent.Clear(); sentGen.Clear(); int k = sw.Spawn(WallIt, 0f); if (k >= 0) { sent.Add(k); sentGen.Add(sw.Gen[k]); }
                life.enabled = true; yield return Frames(2); life.Call(me, 60f);
                int b0 = life.Bites, s0 = life.BitesBlocked, w0 = life.WindUps, heard = b0, through = 0, close = 0; float t0 = Time.time, first = -1f, say = 0f; Log($"          the machine is {k}, {life.Hunters} hunt, blocked {Asked<bool>(patrol, "Blocked", WallIt)}"); foreach (var line in sw.MapRound(me, 6).Split('\n')) Log("          " + line); string way = "";
                bool heldOver = false; while (k >= 0 && Time.time - t0 < 19f && life.Bites == b0)
                {
                    Keep(); yield return null; var him = O.Valley.Player.transform.position; if (!StillMine(sw, 0)) break;
                    if (Time.time - t0 < 4f) { sw.Pos[k] = WallIt; if (life.HuntOf(k) < 0) life.Call(him, 60f); } // held against the wall 4 s, in biting reach (by its map it may not stand there and would leave at once); then let go
                    else if (!heldOver) { heldOver = true; Log($"          held against the wall 4 s: {close} frames in biting reach with steel between, {life.WindUps - w0} wind-ups, {life.BitesBlocked - s0} stopped by it, {life.Bites - b0} bites"); }
                    bool steel = patrol.SteelBetween(sw.Pos[k], him); if (Time.time - t0 >= say) { say += 1f; Log($"          {Time.time - t0:0} s: {FlatM(sw.Pos[k], him):0.00} m off at ({sw.Pos[k].x:0.0}, {sw.Pos[k].z:0.0}), {sw.Pos[k].y - him.y:+0.00;-0.00} m high, steel between {steel}, {sw.FlowNote(k)}, hunts {life.HuntOf(k) >= 0}, holds a bite {life.BiteOf(k) >= 0}"); }
                    if (steel && FlatM(sw.Pos[k], him) <= life.settings.meleeM) close++;
                    if (life.Bites > heard) { heard = life.Bites; first = Time.time - t0; int bit = life.LastBiter; bool st = bit >= 0 && patrol.SteelBetween(sw.Pos[bit], him); if (st) through++; way = bit < 0 ? "" : $"by machine {bit}{(bit == k ? "" : ", not the one sent")}, {FlatM(sw.Pos[bit], him):0.0} m off, steel between {st}"; }
                }
                Say(k >= 0 && FlatM(me, WallHim) < 0.6f && heldOver && close > 60, $"he stood {FlatM(me, WallHim):0.00} m from that place; for {close} frames it was in biting reach with the wall between");
                Say(through == 0, $"no bite through the wall: {life.BitesBlocked - s0} stopped by it, {life.WindUps - w0} wind-ups, {life.Bites - b0} bite(s){(first < 0f ? "" : $" after {first:0.0} s, {way}")}");
                TakeAway(life); life.enabled = false; yield return Kept(1);
            }

            if (shutThere || WallFound) { var at = shutThere ? bench : WallHim; yield return Hut(patrol, at, false); yield return Hut(patrol, at, true); O.Move.Place(bench, 270f); yield return Kept(1.5); }

            yield return SavedLoaded(began); patrol = CrashWatchPatrol.I;
            Say(savedDiffers == 0 && AfterFloors(patrol), "after the load the map is what the rule says");

            if (Win && Win.Open) yield return Shut(bag);
            HoldSeed(); int runs = CrashWatchRestart.Count; Say(CrashWatchRestart.Go("the hull check"), "a restart is asked for"); keepWell = false;
            yield return Until(() => CrashWatchRestart.Count > runs && !CrashWatchRestart.BlackUp && (O = Object.FindAnyObjectByType<OneRig>()) && O.Ready && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid, 400);
            Wood = Object.FindAnyObjectByType<WoodFireRig>(); H = Object.FindAnyObjectByType<GameHud>(); Cold = Object.FindAnyObjectByType<ColdBody>(); keepWell = true;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            patrol = CrashWatchPatrol.I; yield return Kept(2); Say(patrol.EnsureSwarm(), "restarted: the swarm is in this world"); yield return Kept(7);
            foreach (var l in Object.FindObjectsByType<SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            d = MapDiffers("restarted", patrol); Say(CrashWatchRig.I.T.Seed == hullSeed, $"the restarted world is seed {CrashWatchRig.I.T.Seed}"); Say(d == 0 && AfterFloors(patrol), "after the restart the map is what the rule says");
            if (patrol.HullReads > 0) Say(patrol.HullOpenNote.Contains("behind the black"), "that reading lay behind the black");
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Move.Place(CrashWatchRig.I.HullBodyAt, 0f); yield return Kept(1.5);
            yield return Attack("W, restarted, where he wakes", true);
            Say(ThroughSteel == 0, $"in the whole run no bite came through steel ({ThroughSteel})");
        }
    }
}
