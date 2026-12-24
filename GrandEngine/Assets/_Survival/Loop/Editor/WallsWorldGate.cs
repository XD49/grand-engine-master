using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Items;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // WALLS-CW-1: walls, floors and stairs in the crash world, at the first sleeper's place (seed, offset from the crash: the Level
    // Designer's list, first_sleepers.txt). -executeMethod GE.Survival.Loop.EditorTools.LoopTools.WallsWorldProbe [-wallsSeed N]
    public static partial class LoopTools
    {
        static readonly Dictionary<int, Vector2> firstSleeper = new Dictionary<int, Vector2> { [1] = new Vector2(20f, 360f), [2] = new Vector2(100f, 350f), [3] = new Vector2(20f, -400f), [4] = new Vector2(320f, -310f), [5] = new Vector2(-330f, 200f) };
        static int wallsSeed, wallsSeedWas; static float wallsDeg = 10f; static bool wallsUphill; // -wallsUp: the box that gets the floor, the stair and the attack is begun at its uphill side
        static TerrainSettings wallsLand;
        static void WallsMake()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-wallsSeed"); wallsSeed = i >= 0 ? int.Parse(a[i + 1]) : 1;
            wallsUphill = System.Array.IndexOf(a, "-wallsUp") >= 0; i = System.Array.IndexOf(a, "-wallsDeg"); wallsDeg = i >= 0 ? float.Parse(a[i + 1], System.Globalization.CultureInfo.InvariantCulture) : 10f;
            wallsLand = AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset"); wallsSeedWas = wallsLand.seed; wallsLand.seed = wallsSeed; // in memory only
            SleeperStart.Set(true); GridWorld.ForceOn = true;
        }
        static void WallsEnd() { SleeperStart.Set(false); GridWorld.ForceOn = false; if (wallsLand) wallsLand.seed = wallsSeedWas; GateInput.End(); Done(); }
        public static void WallsWorldProbe() => GateGo(WallsProbeRun(), SleeperStart.LoopScene, WallsMake);

        // two Plays in one Unity without a domain reload, as the director plays: Play 1 leaves a slab, walls, a floor and a stair standing;
        // Play 2 must start clean and build the same. -executeMethod GE.Survival.Loop.EditorTools.LoopTools.WallsWorldTwice
        static int wtPlay; static bool wtStop; static Dictionary<string, string> wtFirst; static string wtDid;
        public static void WallsWorldTwice()
        {
            wtPlay = 1; wtStop = false; wtFirst = null; WallsTune.GateKey = "GE.WallsTune.gate"; PlayerPrefs.DeleteKey(WallsTune.GateKey); GateGo(WallsTwiceRun(), SleeperStart.LoopScene, WallsMake); EditorApplication.update -= Step; EditorApplication.update += WallsTwiceStep;
            Check(EditorSettings.enterPlayModeOptionsEnabled && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0, "T0: Play starts without a domain reload (else this proves nothing)");
        }
        static void WallsTwiceStep()
        {
            if (!running) { EditorApplication.update -= WallsTwiceStep; return; }
            if (wtStop)
            {
                if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
                wtStop = false; wtPlay = 2; SleeperStart.Set(true); jobs.Clear(); jobs.Push(WallsTwiceRun()); EditorApplication.isPlaying = true; return;
            }
            Step(); if (!running || jobs.Count > 0 || !EditorApplication.isPlaying) return;
            if (wtPlay == 1) { GateInput.End(); wtStop = true; EditorApplication.isPlaying = false; } else { PlayerPrefs.DeleteKey(WallsTune.GateKey); WallsTune.GateKey = null; WallsEnd(); }
        }
        static Dictionary<string, string> GridStatics()
        {
            var all = new Dictionary<string, string>();
            foreach (var t in typeof(GridBuild).Assembly.GetTypes()) if (t.Namespace == "GE.Survival.Loop.Grid" && !t.ContainsGenericParameters && !t.Name.Contains("<"))
                foreach (var f in t.GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly))
                { if (f.IsLiteral) continue; var v = f.GetValue(null); all[t.Name + "." + f.Name] = v is Object o ? (o ? "an object" : "null") : v == null ? "null" : v is ICollection c ? c.Count + " entries" : v.ToString(); }
            return all;
        }
        static IEnumerator WallsTwiceRun()
        {
            yield return WallsUp(); var g = GridWorld.Grid; if (!g) yield break; Time.captureFramerate = 30; var now = GridStatics();
            Check(g.Slabs.Count == 0 && I.Inv.CountOf("stick") == 0 && I.Inv.CountOf("cobble") == 0 && Object.FindObjectsByType<GridWall>(FindObjectsSortMode.None).Length == 0, $"T{wtPlay}: Play {wtPlay} starts with no slab, no wall and nothing given");
            if (wtPlay == 1) wtFirst = now;
            else { string left = ""; foreach (var k in now) if (!wtFirst.TryGetValue(k.Key, out var w) || (w != k.Value && !(w == "null" && k.Value == "an object"))) left += $" {k.Key}: {w} -> {k.Value};"; Check(left == "", $"T2: the grid's {now.Count} statics start both Plays the same{left}"); }
            var tune = g.GetComponent<WallsTune>(); Check(tune, $"T{wtPlay}: the Walls panel is there"); if (!tune) yield break; var asMade = tune.Take();
            if (wtPlay == 2) { Check(Mathf.Approximately(g.stepCapM, 0.2f), $"T2: WALLS-STEP-1: the biggest step set in Play 1 is kept: {g.stepCapM:0.00} m"); asMade.stepCapM = 0.3f; Check(!g.wallStarts && Mathf.Approximately(g.joinM, 6f), $"T2: what the panel was set to in Play 1 is kept: the slab first {!g.wallStarts}, joins within {g.joinM:0.0} m"); asMade.wallStarts = true; asMade.joinM = 8f; tune.Put(asMade); yield return Frames(3); }
            var o = firstSleeper.TryGetValue(wallsSeed, out var v) ? v : new Vector2(0f, 400f); yield return WallsGoTo(O.Valley.Player.transform.position + new Vector3(o.x, 0f, o.y));
            var pl = O.Valley.Player; var at = pl.transform.position + Vector3.forward * 6f; at.y = Gy(at); Check(g.wallStarts, $"T{wtPlay}: Play {wtPlay}: the first wall starts the grid"); var s = g.StartGrid(at, 0f); yield return Frames(5); int walls = 0, floors = 0; string why, said = "";
            for (int x = -1; x <= 1; x++) { var k = new Vector2Int(x, 2); if (g.PieceOk(s, k, 0, out why)) { g.SetWall(s, k, 0); walls++; } else said += $" {k}: {why};"; }
            yield return Frames(3); foreach (var k in new[] { new Vector2Int(0, 2), new Vector2Int(0, 3) }) { float top = g.BaseY(s, new Vector2Int(0, 2), 1); if (g.FloorOk(s, k, 1, top, out why)) { g.SetFloor(s, k, 1, top); floors++; } else said += $" floor {k}: {why};"; }
            yield return Seconds(1f); var w0 = g.PieceAt(s, new Vector2Int(0, 2), 0); bool cell = w0 && BreakCells.All.Contains(w0); if (w0) w0.Damage(9999f); yield return Seconds(4f);
            string did = $"{walls} walls, {floors} floors, a machine can find the wall: {cell}, broken: {!w0 || !w0.Blocking}, floors left {s.Floors.Count(f => f && f.Standing)}{said}";
            {   // the slab turned back on, live, in the crash world: B holds the slab, 3 stones set it, B stays on and goes to the wall
                foreach (var q in g.Slabs.ToList()) { foreach (var w in q.Walls.ToList()) if (w) Object.Destroy(w.gameObject); foreach (var f in q.Floors.ToList()) if (f) Object.Destroy(f.gameObject); g.Slabs.Remove(q); if (q.View) Object.Destroy(q.View.gameObject); }
                var k = tune.Take(); k.wallStarts = false; k.joinM = 6f; k.stepCapM = 0.2f; tune.Put(k); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return Frames(3); for (int i = 0; i < 3; i++) I.Inv.Add("cobble", null); int st = I.Inv.CountOf("cobble");
                g.Hold(GridBuild.Piece.None); yield return GateInput.Tap(Key.B); yield return Frames(4); var held = g.Holding; string why2 = "";
                foreach (var way in new[] { Vector3.right, Vector3.back, Vector3.left, Vector3.forward }) // as he would: something stands there, he looks another way
                {
                    var p2 = pl.transform.position + way * 4f; p2.y = Gy(p2); yield return GateInput.LookAt(O.Valley.Camera, p2, 0.5f); yield return Frames(4); why2 = g.AimWhy; if (why2 == "") break;
                    var cam2 = O.Valley.Camera.transform; string hits = ""; foreach (var h in Physics.RaycastAll(cam2.position, cam2.forward, 12f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance)) hits += $" {h.collider.name} (of {h.collider.transform.root.name}) {h.distance:0.0} m;"; Debug.Log($"LOOPC     looking {way}: '{why2}':{hits}");
                } yield return GateInput.Click(); yield return Frames(6);
                Check(held == GridBuild.Piece.Slab && g.Slabs.Count == 1 && !g.Slabs[0].Free && st - I.Inv.CountOf("cobble") == 3 && g.Holding == GridBuild.Piece.Wall, $"T{wtPlay}: the slab turned back on in the panel: B holds {held}, {g.Slabs.Count} slab for {st - I.Inv.CountOf("cobble")} stones, then {g.Holding} ('{why2}')"); g.Hold(GridBuild.Piece.None); GateInput.End();
            }
            if (wtPlay == 1) wtDid = did; Check(walls == 3 && floors == 2 && cell && did == wtDid, $"T{wtPlay}: Play {wtPlay} builds and breaks: {did}{(did == wtDid ? "" : " (Play 1: " + wtDid + ")")}");
        }

        static TerrainOne WT => Object.FindAnyObjectByType<TerrainOne>();
        static float Gy(Vector3 p) => O.Dig && O.Dig.Fine != null ? O.Dig.Fine.SurfaceHeight(p.x, p.z) : O.Valley.Ground.SurfaceHeight(p.x, p.z);
        static float Firm(Vector3 p) => O.Dig && O.Dig.Fine != null ? O.Dig.Fine.GroundHeight(p.x, p.z) : O.Valley.Ground.GroundHeight(p.x, p.z);
        static void KeepHim() { var c = C; if (c) { c.Warmth = 100f; c.Health = 100f; } }
        static IEnumerator WallsUp()
        {
            float t = Time.time, say = Time.realtimeSinceStartup + 15f; WorldPlayer wp = null;
            while (((wp = WorldPlayer.I) == null || !wp.Rig || !wp.Rig.Mix || wp.Gun == null || !wp.Gun.Ready || !GridWorld.Grid) && Time.time - t < 240f)
            {
                if (Time.realtimeSinceStartup > say) { say = Time.realtimeSinceStartup + 15f; Debug.Log($"LOOPC WALLS waiting: player {(bool)wp}, rig {wp && wp.Rig}, body {wp && wp.Rig && wp.Rig.Mix}, gun {(wp && wp.Gun ? "there, ready " + wp.Gun.Ready : "none")}, land ready {WT && WT.Ready}, grid {(bool)GridWorld.Grid}; the clock {Time.time:0.0}, scale {Time.timeScale}, guns in the scene {Object.FindObjectsByType<LoopGun>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length}"); }
                yield return null;
            }
            Check(wp != null && wp.Rig && GridWorld.Grid, $"0: the crash world is up with the one player and the grid ({Time.time - t:0} s, seed {(WT ? WT.Seed : -1)})");
            yield return Seconds(6f);
        }
        static IEnumerator WallsGoTo(Vector3 at)
        {
            at.y = WT.Gen.Height(at.x, at.z) + 1.5f; O.Valley.Player.Place(at, 0f); float t = Time.time;
            while (Time.time - t < 60f) { KeepHim(); var g = WT.Ground; if (Time.time - t > 6f && g.Contains(at.x - 25f, at.z - 25f) && g.Contains(at.x + 25f, at.z + 25f) && O.Valley.Player.Grounded) break; yield return null; }
            yield return Seconds(2f);
        }
        static string LandUnder(GridBuild g, Vector3 c, string name)
        {
            int slabs = 0, flat = 0, land = 0, landBox = 0, cells = 0, boxes = 0, boxTry = 0; var spreads = new List<float>(); var snow = new List<float>(); var solid = new List<float>();
            for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) for (int y = 0; y < 2; y++)
            {
                var s = g.SetSlab(c + new Vector3(i * 5f, 0f, j * 5f), y * 45f, 4f); slabs++;
                foreach (var q in s.Cells.Values) { cells++; if (q.Valid) flat++; if (g.PieceOk(s, q.K, 0, out _) || (q.K == Vector2Int.zero && g.WallGround(q))) land++; spreads.Add(q.Spread); snow.Add(q.At.y - Firm(q.At)); if (Physics.Raycast(q.At + Vector3.up * 8f, Vector3.down, out var h, 9f, ~0, QueryTriggerInteraction.Ignore) && h.point.y > q.At.y + 0.08f) solid.Add(h.point.y - q.At.y); }
                bool all = true; for (int a = -2; a <= 2; a++) for (int b = -2; b <= 2; b++) if (Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)) == 2 && s.Cells.TryGetValue(new Vector2Int(a, b), out var q2) && !q2.Valid) all = false;
                boxTry++; if (all) boxes++;
                bool allL = true; for (int a = -2; a <= 2; a++) for (int b = -2; b <= 2; b++) if (Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)) == 2 && !g.PieceOk(s, new Vector2Int(a, b), 0, out _)) allL = false; if (allL) landBox++;
                g.Slabs.Remove(s); if (s.View) Object.Destroy(s.View.gameObject); Object.Destroy(s.Root.gameObject);
            }
            spreads.Sort(); snow.Sort(); float P(List<float> l, float k) => l.Count == 0 ? 0f : l[Mathf.Min(l.Count - 1, (int)(l.Count * k))];
            return $"{name}: {flat * 100f / cells:0} % of cells flat enough; a whole 5 x 5 box fits at {boxes} of {boxTry} slabs; BY THE LAND RULE {land * 100f / cells:0} % of cells hold a wall (rocks and trees counted out), a box fits at {landBox} of {boxTry}; spread middle {P(spreads, 0.5f):0.00}, 90 % {P(spreads, 0.9f):0.00} m; snow under a cell middle {P(snow, 0.5f):0.00}, 90 % {P(snow, 0.9f):0.00} m; something solid over {solid.Count * 100f / cells:0} % of cells";
        }
        static IEnumerator WallsProbeRun()
        {
            yield return WallsUp(); var g = GridWorld.Grid; if (!g) { WallsEnd(); yield break; }
            var crash = O.Valley.Player.transform.position; Debug.Log("LOOPC WALLS " + LandUnder(g, crash, $"seed {wallsSeed}, the crash"));
            Debug.Log($"LOOPC WALLS pack at the start: {I.Inv.CountOf("stick")} sticks, {I.Inv.CountOf("cobble")} stones; stocked {g.StockedStones} / {g.StockedSticks}");
            var o = firstSleeper.TryGetValue(wallsSeed, out var v) ? v : new Vector2(0f, 400f); var at = crash + new Vector3(o.x, 0f, o.y);
            yield return WallsGoTo(at); at = O.Valley.Player.transform.position;
            float worst = 0f; for (int a = 0; a < 16; a++) { var d = Quaternion.Euler(0f, a * 22.5f, 0f) * Vector3.forward; worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(Gy(at + d * 5f) - Gy(at - d * 5f)) / 10f) * Mathf.Rad2Deg); }
            Debug.Log("LOOPC WALLS " + LandUnder(g, at, $"seed {wallsSeed}, the sleeper {Vector2.Distance(new Vector2(at.x, at.z), new Vector2(crash.x, crash.z)):0} m out, slope over 10 m {worst:0.0} deg"));
            yield return Seconds(8f);
            var it = Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None); float near = 1e9f; int stones = 0; foreach (var x in it) if (x.Id == "cobble") { stones++; near = Mathf.Min(near, Vector3.Distance(x.transform.position, at)); }
            var trees = TerrainTrees.TreesNear(WT.Gen, at.x, at.z, 150f); float tn = 1e9f; foreach (var q in trees) tn = Mathf.Min(tn, Vector2.Distance(q.Pos, new Vector2(at.x, at.z)));
            Debug.Log($"LOOPC WALLS at the sleeper: {stones} stones among {it.Length} land things, the nearest {near:0} m; trees within 150 m {trees.Count()}, the nearest {tn:0} m");
            WallsEnd();
        }

        // the gate: a small box on a 10 degree slope at the sleeper, by the real B key, the real aim and left mouse for one of each
        // piece (the rest by the same rules, PieceOk / FloorOk), its costs, its feet, the crumble, rocks and hulls, then machines at it.
        // In a window: -executeMethod GE.Survival.Loop.EditorTools.LoopTools.WallsWorldGate -wallsSeed 3
        public static void WallsWorldGate() => GateGo(WallsGateRun(), SleeperStart.LoopScene, WallsMake);
        static IEnumerator WallsGateRun()
        {
            yield return WallsUp(); var g = GridWorld.Grid; if (!g) { WallsEnd(); yield break; } System.IO.Directory.CreateDirectory(Out + "walls_cw"); string pic = $"walls_cw/s{wallsSeed}_{wallsDeg:0}deg{(wallsUphill ? "_up" : "")}_";
            var pl = O.Valley.Player; var cam = O.Valley.Camera; var crash = pl.transform.position; Time.captureFramerate = 30;
            Check(g.onLand && I.Inv.CountOf("stick") == 0 && I.Inv.CountOf("cobble") == 0, $"0: the land rules are on and nothing is given ({I.Inv.CountOf("stick")} sticks, {I.Inv.CountOf("cobble")} stones)");
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;

            // ===== 1. the crash site: no piece inside a hull or a rock; the drifts are ground =====
            {
                int inside = 0, refused = 0, free = 0, freeOk = 0, onDrift = 0, driftOk = 0; string sample = "";
                for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++)
                {
                    var c = crash + new Vector3(i * 9f, 0f, j * 9f); if (!O.Valley.Ground.Contains(c.x - 6f, c.z - 6f) || !O.Valley.Ground.Contains(c.x + 6f, c.z + 6f)) continue;
                    var s = g.SetSlab(c, 0f, 4f);
                    foreach (var q in s.Cells.Values)
                    {
                        if (q.K == Vector2Int.zero || !g.WallGround(q)) continue; var b = g.PieceBase(s, q.K, 0);
                        Collider hit = null; foreach (var h in Physics.OverlapBox(b + Vector3.up * 0.6f, new Vector3(0.1f, 0.2f, 0.1f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) if (h.name.StartsWith("HULL_") || h.name.StartsWith("WING_") || h.name.StartsWith("ENG_") || h.name.StartsWith("DEB_") || h.name.ToLower().Contains("rock")) hit = h;
                        bool ok = g.PieceOk(s, q.K, 0, out var why);
                        if (hit) { inside++; if (!ok) refused++; if (sample == "") sample = $"{hit.name}: {why}"; } else { free++; if (ok) freeOk++; }
                        if (q.At.y > Gy(q.At) + 0.05f) { onDrift++; if (ok) driftOk++; }
                    }
                    g.Slabs.Remove(s); if (s.View) Object.Destroy(s.View.gameObject); Object.Destroy(s.Root.gameObject);
                }
                Check(inside > 0 && refused == inside, $"1: at the crash {inside} cells lie in a hull part or a rock, {refused} refused ({sample})");
                Check(free > 0 && freeOk > free * 0.8f, $"1: of the {free} other cells not too steep, {freeOk} take a wall");
                Debug.Log($"LOOPC WALLS drifts: {onDrift} cells read a solid drift as their ground, {driftOk} of them take a wall");
            }

            // ===== 2. the slope: the spot nearest to wallsDeg (10) degrees over 10 m within 100 m of the sleeper, no tree or rock in it =====
            var o = firstSleeper.TryGetValue(wallsSeed, out var v) ? v : new Vector2(0f, 400f); var sl = crash + new Vector3(o.x, 0f, o.y);
            yield return WallsGoTo(sl); sl = pl.transform.position;
            Vector3 spot = sl, up = Vector3.forward; float deg = 0f, bestOff = 99f;
            for (int i = -12; i <= 12; i++) for (int j = -12; j <= 12; j++)
            {
                var c = sl + new Vector3(i * 8f, 0f, j * 8f); if (!O.Valley.Ground.Contains(c.x - 14f, c.z - 14f) || !O.Valley.Ground.Contains(c.x + 14f, c.z + 14f)) continue;
                var gr = new Vector3(Gy(c + Vector3.right * 5f) - Gy(c + Vector3.left * 5f), 0f, Gy(c + Vector3.forward * 5f) - Gy(c + Vector3.back * 5f)) / 10f; float a = Mathf.Atan(gr.magnitude) * Mathf.Rad2Deg;
                c.y = Gy(c); if (Physics.OverlapBox(c + Vector3.up * 2.5f, new Vector3(6f, 1f, 6f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore).Any(h => !(h is MeshCollider) && !h.transform.IsChildOf(pl.transform))) continue;
                if (Gy(c) - Firm(c) < 0.25f) continue; // real snow on it
                if (Mathf.Abs(a - wallsDeg) < bestOff) { bestOff = Mathf.Abs(a - wallsDeg); deg = a; spot = c; up = gr.normalized; }
            }
            Check(bestOff < 1.5f, $"2: the slope: {deg:0.0} degrees over 10 m, {Vector3.Distance(spot, sl):0} m from the sleeper's place, {Gy(spot) - Firm(spot):0.00} m of snow (seed {wallsSeed})");

            { var ck = O.Clock; float bt = 0f, bo = 99f; for (float q = 0f; q < 7200f; q += 5f) { float off = Mathf.Abs(GE.Survival.One.DayClock.Hour(ck.S, q) - 13f); if (off < bo) { bo = off; bt = q; } } ck.Set(bt); yield return Seconds(1f); Debug.Log($"LOOPC WALLS the clock: {ck.HourNow:0.0}"); }

            // ===== 3. by hand: no slab, the first wall starts the grid (WALLS-CW-2), the costs =====
            void Give(string id, int n) { for (int i = 0; i < n; i++) I.Inv.Add(id, id == "stick" ? (object)Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>().W.MakeOf("stick", 3f, 0.9f, 0f, spot, spot + Vector3.right) : null); }
            int Sticks() => I.Inv.CountOf("stick"); Give("stick", 30);
            var stand = spot - up * 5.5f; stand.y = Gy(stand) + 0.2f; pl.Place(stand, 0f); yield return Frames(20); KeepHim();
            var post = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).FirstOrDefault(m => m.GetType().Name == "PostWall"); bool PostOn() => post && post.isActiveAndEnabled && (bool)post.GetType().GetProperty("Building").GetValue(post); bool postWas = PostOn();
            yield return GateInput.Tap(Key.B); yield return Frames(4);
            Check(g.wallStarts && g.Holding == GridBuild.Piece.Wall, $"3: the real B key holds the wood wall at once, no slab ({g.Holding}: '{g.LastLine}')");
            Check(PostOn() == postWas, "3: B did not also start the old post wall");
            var low = spot - up * 2f; low.y = Gy(low); cam.ResetView(Quaternion.LookRotation(up).eulerAngles.y); yield return Frames(10);
            yield return GateInput.LookAt(cam, low, 0.5f); yield return Frames(4); int n0 = g.Slabs.Count, st = Sticks(); string aimW = g.AimWhy; Vector3 eye = cam.transform.position, eyeF = cam.transform.forward;
            Shot(pic + "first_ghost", null, null, "WALLS-CW-2: his view: B, and the first wall's ghost, no slab"); yield return GateInput.Click(); yield return Frames(6);
            Check(g.Slabs.Count == n0 + 1 && g.Slabs[g.Slabs.Count - 1].Free && g.Slabs[g.Slabs.Count - 1].Walls.Count == 1 && st - Sticks() == 3 && I.Inv.CountOf("cobble") == 0, $"3: the first wall by the real aim and left mouse starts the grid: {g.Slabs.Count - n0} grid, {st - Sticks()} sticks (3), no stone ('{aimW}' '{g.LastLine}')");
            if (g.Slabs.Count == n0) { var fs0 = g.StartGrid(low, Quaternion.LookRotation(up).eulerAngles.y); g.SetWall(fs0, Vector2Int.zero, 0); }
            var slab = g.Slabs[g.Slabs.Count - 1]; yield return Frames(4);
            { var ca = System.Environment.GetCommandLineArgs(); int ci = System.Array.IndexOf(ca, "-wallsCap"); if (ci >= 0) { g.stepCapM = float.Parse(ca[ci + 1], System.Globalization.CultureInfo.InvariantCulture); Debug.Log($"LOOPC WALLS the TEST sets the step cap to {g.stepCapM:0.00} m"); } }
            bool closedRun = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-wallsClosed") >= 0; Check(!g.closedShelters, "3: CLOSED-BOX-1: the switch is off by default"); // -wallsClosed: the closed-box rule on for this run
            g.closedShelters = closedRun; Debug.Log($"LOOPC WALLS CLOSED-BOX-1: the closed-box rule is {(closedRun ? "ON (the TEST switched it on)" : "off (the default)")} in this run");
            Debug.Log($"LOOPC WALLS grid: {slab.Cells.Values.Count(q => q.Valid)} of {slab.Cells.Count} cells flat by the old rule, {slab.Cells.Values.Count(q => g.WallGround(q))} by the land rule; its rows run {Mathf.Abs(Mathf.DeltaAngle(slab.Yaw, Quaternion.LookRotation(up).eulerAngles.y)):0} deg off the slope");
            Check(g.Holding == GridBuild.Piece.Wall, $"3: the build mode stays on after the first piece ({g.Holding})");
            // the box: 5 x 5, the first wall in the middle of its downhill side
            var mid = new Vector2Int(0, 2); var ring = new List<Vector2Int>(); for (int a = -2; a <= 2; a++) for (int b = -2; b <= 2; b++) if (Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)) == 2) ring.Add(mid + new Vector2Int(a, b));
            var first = Vector2Int.zero; var next = new Vector2Int(1, 0);
            st = Sticks(); yield return GateInput.LookAt(cam, slab.Cells[next].At, 0.5f); yield return Frames(4); aimW = g.AimWhy; yield return GateInput.Click(); yield return Frames(6);
            var w0 = g.PieceAt(slab, next, 0); Check(w0 && st - Sticks() == 3, $"3: the second wall joins it by the real aim, B not pressed again: {(w0 ? "set, " + w0.ShapeName : "NOT set: " + aimW)}, {st - Sticks()} sticks (3)");
            // the grid's edge: a wall 6 m off joins the same rows; one 20 m off starts its own grid; taken back, that grid is gone
            {
                int g0 = g.Slabs.Count; var side6 = g.CellWorld(slab, new Vector2(6f, 0f)); side6.y = Gy(side6); st = Sticks();
                var by = side6 - up * 3f; by.y = Gy(by) + 0.2f; pl.Place(by, 0f); yield return Frames(20); yield return GateInput.LookAt(cam, side6, 0.5f); yield return Frames(4); aimW = g.AimWhy; yield return GateInput.Click(); yield return Frames(6);
                var far6 = slab.Walls.FirstOrDefault(w => w && w.K.x >= 5); Check(g.Slabs.Count == g0 && far6, $"3: a wall 6 m along joins the same rows: {(far6 ? "cell " + far6.K : "NOT: " + aimW + " " + g.LastLine)}, {g.Slabs.Count} grid, {slab.Cells.Count} cells now");
                if (far6) { g.Hold(GridBuild.Piece.Wall); st = Sticks(); yield return GateInput.LookAt(cam, far6.Mid, 0.3f); yield return Frames(4); GridBuild.GateRight = true; yield return Frames(4); Check(Sticks() - st == 3, $"3: right mouse takes it back, {Sticks() - st} sticks (3)"); foreach (var w in slab.Walls.ToList()) if (w && w.K.x >= 5) { Object.DestroyImmediate(w.gameObject); } slab.Walls.RemoveAll(w => !w); }
                var off = spot + up * 22f; off.y = Gy(off); by = off - up * 3f; by.y = Gy(by) + 0.2f; pl.Place(by, 0f); yield return Frames(20); yield return GateInput.LookAt(cam, off, 0.5f); yield return Frames(4); aimW = g.AimWhy; yield return GateInput.Click(); yield return Frames(6);
                int g1 = g.Slabs.Count; var own = g.Slabs[g1 - 1]; bool made2 = g1 == g0 + 1 && own.Walls.Count == 1;
                Check(made2, $"3: a wall {Vector3.Distance(off, spot):0} m off starts its own grid: {g1} grids ('{aimW}' '{g.LastLine}')");
                if (made2) { yield return GateInput.LookAt(cam, own.Walls[0].Mid, 0.3f); yield return Frames(4); GridBuild.GateRight = true; yield return Frames(4); st = Sticks(); yield return GateInput.LookAt(cam, off + Vector3.Cross(Vector3.up, up), 0.3f); yield return Frames(4); yield return GateInput.Click(); yield return Frames(6);
                    Check(g.Slabs.Count == g1 && !g.Slabs.Contains(own), $"3: its only wall taken back, that grid is gone and the next wall starts a new one ({g.Slabs.Count} grids)");
                    var gone = g.Slabs[g.Slabs.Count - 1]; if (gone != slab) { foreach (var w in gone.Walls.ToList()) if (w) Object.Destroy(w.gameObject); g.Slabs.Remove(gone); if (gone.View) Object.Destroy(gone.View.gameObject); } }
                pl.Place(stand, 0f); yield return Frames(20);
            }
            void HisEye(string name, string note)
            {   // his eye, 1.65 m over the snow, downhill and a little to the side: where he comes home from
                var sd = Vector3.Cross(Vector3.up, up); var e = spot - up * 7f + sd * 4f; e.y = Gy(e) + 1.65f; Shot(pic + name, e, spot - up * 1f + Vector3.up * 0.4f, note); e = spot + sd * 7.5f - up * 1f; e.y = Gy(e) + 1.65f; Shot(pic + name + "_side", e, spot + Vector3.up * 0.4f, note + ", from its side"); cam.enabled = true;
            }
            int refusedWalls = 0; string whyW = ""; pl.Place(stand, 0f);
            if (wallsUphill) { Bare(); yield return Seconds(1f); } Debug.Log($"LOOPC WALLS the box that gets the floor, the stair and the attack is begun {(wallsUphill ? "UPHILL" : "DOWNHILL")}");
            foreach (var k in wallsUphill ? ring.OrderByDescending(k => Vector3.Dot(g.CellWorld(slab, k) - spot, up)) : ring.OrderBy(k => Vector2Int.Distance(k, first))) if (!g.PieceAt(slab, k, 0)) { if (g.PieceOk(slab, k, 0, out var why)) g.SetWall(slab, k, 0); else { refusedWalls++; whyW = why; } }
            yield return Seconds(1f);
            Check(refusedWalls == 0, $"3: the 5 x 5 box closes on the slope: {ring.Count(k => g.PieceAt(slab, k, 0))} of 16 walls ({whyW})");
            // the trace (Lead 12-24): at which height over his feet a ray still meets the wall, by moving the low ray for a moment (the set height is put back at once), and what he gets inside the box
            void Trace(int wayN, Vector3 from, Vector3 dirN, string box)
            {
                var sn = O.Snow; var ft = sn.Settings.felt; float low0 = ft.bodyRayLowM; string tag = $"LOOPC WALLS trace, box {box} ({slab.Walls.Count(w => w && w.Blocking)} of 16 walls), wind {wayN}";
                string Scan(Vector3 at) { string z = ""; foreach (float h in new[] { 0.15f, 0.25f, 0.35f, 0.4f, 0.45f, 0.48f, 0.5f, 0.52f, 0.55f, 0.6f }) { ft.bodyRayLowM = h; z += $" {h:0.00}:{sn.ShelterAt(at, 1f):0.00}"; } ft.bodyRayLowM = low0; return z; }
                foreach (float m in new[] { 0.6f, 0.8f, 1f, 1.25f, 1.5f }) { var q = from + dirN * m; q.y = Gy(q); var bw = g.PieceAt(slab, new Vector2Int(0, 4), 0); Debug.Log($"{tag}, {m:0.00} m behind{(wayN == 1 && bw ? $", the wall's top {bw.Top.y - q.y:0.00} m over his snow" : "")}: body with the low ray at (m):{Scan(q)}; fire {sn.FireShelterAt(q):0.00}"); }
                string ins = ""; foreach (var kI in new[] { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(0, 1) }) { var q = g.CellWorld(slab, mid + kI); q.y = Gy(q); float b1 = sn.ShelterAt(q, 1f), f1 = sn.FireShelterAt(q); ft.bodyRayLowM = 0.35f; float b35 = sn.ShelterAt(q, 1f); ft.bodyRayLowM = low0; var keep = new List<Collider>(sn.ExtraWalls); sn.ExtraWalls.Clear(); ins += $" {kI}: body {sn.ShelterAt(q, 1f):0.00} -> {b1:0.00} (ray at 0.35: {b35:0.00}), fire {sn.FireShelterAt(q):0.00} -> {f1:0.00};"; sn.ExtraWalls.AddRange(keep); }
                Debug.Log($"{tag}, INSIDE on the snow, cell from the middle (no wall -> wall):{ins}");
            }
            // CLOSED-BOX-1: he and a fire at five places inside, the switch off and on; other winds; a box with a gap; what lies outside. The wind blows up the slope
            var five = new[] { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(0, 1) };
            var wood = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>();
            Vector3 On(Vector2 local) { var q = g.CellWorld(slab, local); q.y = Gy(q); return q; }
            (float body, float fire, float wood, string line) Five()
            {
                float b = 9f, f = 9f, wd = 9f; string z = "";
                foreach (var kI in five) { var q = On(mid + kI); float b1 = O.Snow.ShelterAt(q, 1f), f1 = O.Snow.FireShelterAt(q), w1 = wood.W.Snow.ShelterAt(new Vector2(q.x, q.z)); b = Mathf.Min(b, b1); f = Mathf.Min(f, f1); wd = Mathf.Min(wd, w1); z += $" {kI}: body {b1:0.00}, fire {f1:0.00}, burning wood {w1:0.00};"; }
                return (b, f, wd, z);
            }
            // every 0.25 m over the box and 2 m round it: the value there with the switch as it is now
            List<(Vector2 at, float body, float fire)> Map() { var l = new List<(Vector2, float, float)>(); for (float x = -4f; x <= 4.001f; x += 0.25f) for (float y = -4f; y <= 4.001f; y += 0.25f) { var q = On(mid + new Vector2(x, y)); l.Add((new Vector2(x, y), O.Snow.ShelterAt(q, 1f), O.Snow.FireShelterAt(q))); } return l; }
            IEnumerator Switch(bool on) { g.closedShelters = on; yield return Seconds(2.3f); } // the burning wood reads its rays again every 2 s
            IEnumerator ClosedTest()
            {
                string begun = wallsUphill ? "UPHILL" : "DOWNHILL"; yield return Switch(false); var off = Five(); var offMap = Map(); yield return Switch(true); var on = Five(); var onMap = Map();
                Debug.Log($"LOOPC CLOSED the first box, begun {begun}, wind up the slope, switch OFF:{off.line}"); Debug.Log($"LOOPC CLOSED the first box, begun {begun}, wind up the slope, switch ON:{on.line}");
                int outside = 0, changed = 0, inside = 0, bare = 0; for (int i = 0; i < onMap.Count; i++)
                {
                    float m = Mathf.Max(Mathf.Abs(onMap[i].at.x), Mathf.Abs(onMap[i].at.y)); // the planks' faces lie 2 -+ 0.19 m from the middle
                    if (m < 1.8f) { inside++; if (onMap[i].body < 0.5f || onMap[i].fire < 0.5f) bare++; } else if (m >= 2f) { outside++; if (Mathf.Abs(onMap[i].body - offMap[i].body) > 0.001f || Mathf.Abs(onMap[i].fire - offMap[i].fire) > 0.001f) changed++; }
                }
                Check(bare == 0 && inside > 100, $"3c: CLOSED-BOX-1: switch on: of {inside} points inside, up to the planks, {bare} are without shelter for him or a fire");
                Check(changed == 0 && outside > 100, $"3c: CLOSED-BOX-1: switch on: of {outside} points on the walls and outside, {changed} changed");
                { var q = On(mid); var up1 = q + Vector3.up * 1.2f; bool ground = g.InClosedBox(q), air = g.InClosedBox(up1); var wt = g.PieceAt(slab, new Vector2Int(0, 4), 0).Top; Check(ground && !air && !g.InClosedBox(wt), $"3c: CLOSED-BOX-1: inside counts on the ground ({ground}), not 1.2 m over it as on a floor ({air}), not on a wall's top ({g.InClosedBox(wt)})"); }
                float wd0 = O.Snow.WindDeg, lowB = 9f, lowF = 9f; for (int k = 0; k < 8; k++) { O.Snow.WindDeg = Mathf.Repeat(wd0 + k * 45f, 360f); yield return Seconds(2.3f); var w8 = Five(); lowB = Mathf.Min(lowB, w8.body); lowF = Mathf.Min(lowF, Mathf.Min(w8.fire, w8.wood)); } O.Snow.WindDeg = wd0; yield return Seconds(2.3f);
                Check(lowB >= 0.5f && lowF >= 0.5f, $"3c: CLOSED-BOX-1: switch on, eight winds: the least at the five places {lowB:0.00} for him, {lowF:0.00} for a fire");
                // a gap: one wall lifted out (its colliders too), then set back as it was
                foreach (var (name, gapK) in new[] { ("a gap in the downhill side", first + Vector2Int.right), ("a corner missing", mid + new Vector2Int(2, -2)) })
                {
                    var gw = g.PieceAt(slab, gapK, 0); if (!gw) { Check(false, $"3c: no wall at {gapK} to take out"); continue; } int at = slab.Walls.IndexOf(gw); slab.Walls.RemoveAt(at); gw.gameObject.SetActive(false); g.ReshapeAround(slab, gapK, 0);
                    yield return Switch(false); var g0 = Five(); yield return Switch(true); var g1 = Five();
                    Debug.Log($"LOOPC CLOSED {name}, 15 of 16 walls, switch OFF:{g0.line}"); Debug.Log($"LOOPC CLOSED {name}, 15 of 16 walls, switch ON:{g1.line}");
                    Check(g0.line == g1.line && !g.InClosedBox(On(mid)), $"3c: CLOSED-BOX-1: {name}: the box does not count, the switch changes nothing at the five places");
                    slab.Walls.Insert(at, gw); gw.gameObject.SetActive(true); g.ReshapeAround(slab, gapK, 0); yield return Frames(4);
                }
                yield return Switch(closedRun); var now = Five();
                Check(now.body >= 0.5f && now.fire >= 0.5f, $"3c: the first box, begun {begun}, wind up the slope, the switch {(closedRun ? "ON" : "off")}: the least shelter at five places inside: {now.body:0.00} for him, {now.fire:0.00} for a fire (0.50 at least)");
            }
            // -wallsStills: only the stills, then the run ends. His own screen, he stands in the middle of the box behind a fire. FORCED by the TEST: his place, the hour (23:00, set anew for each still: the wind is the game's own night), the wind's way, the lit fire (8 sticks, laid new for each still)
            IEnumerator ClosedStills()
            {
                var ck = O.Clock; float bt = 0f, bo = 99f; for (float q = 0f; q < 7200f; q += 5f) { float o3 = Mathf.Abs(GE.Survival.One.DayClock.Hour(ck.S, q) - 23f); if (o3 < bo) { bo = o3; bt = q; } } float wd = O.Snow.WindDeg; ck.Set(bt); { float tn = Time.time; while (Time.time - tn < 420f && O.Snow.Weather.WindMs < 5.5f) { KeepHim(); yield return null; } Debug.Log($"LOOPC CLOSED stills: the night's own wind has risen to {O.Snow.Weather.WindMs:0.0} m/s after {Time.time - tn:0} s"); } g.Hold(GridBuild.Piece.None); var gapK = first + Vector2Int.right; var laid = new List<GE.Survival.Fire.WoodPiece>();
                foreach (var (name, on, gap) in new[] { ("closed_off", false, false), ("closed_on", true, false), ("gap_on", true, true) })
                {
                    foreach (var q in laid) wood.W.Pieces.Remove(q); laid.Clear(); g.closedShelters = on; ck.Set(bt);
                    if (gap) { var gw = g.PieceAt(slab, gapK, 0); slab.Walls.Remove(gw); gw.gameObject.SetActive(false); g.ReshapeAround(slab, gapK, 0); }
                    pl.Teleport(On(mid + new Vector2(0f, 0.95f)) + Vector3.up * 0.05f, 0f); var fire = On(mid);
                    for (int k = 0; k < 8; k++)
                    {
                        var d = Quaternion.Euler(0f, k * 45f + 10f, 0f) * Vector3.forward; var pc = wood.W.MakeOf("stick", 3f, 0.9f, 0f, fire - d * 0.45f, fire + d * 0.45f); wood.W.Pieces.Add(pc); laid.Add(pc); wood.PlaceAt(pc, fire + Quaternion.Euler(0f, 90f, 0f) * d * 0.08f, d, false);
                        for (int n = 0; n < pc.S.Length; n++) { var sg = pc.S[n]; sg.S = GE.Survival.Fire.SegState.Burning; sg.Heat = 1f; sg.Charred = true; pc.S[n] = sg; }
                    }
                    cam.ResetView(Quaternion.LookRotation(-up).eulerAngles.y); cam.Pitch = 20f; float ts = Time.time, kw = 0f, fl = 0f, sh = 0f, on1 = 0f, op = 0f, heat = 0f; int c = 0;
                    while (Time.time - ts < 14f) { KeepHim(); O.Snow.WindDeg = wd; if (Time.time - ts > 8f) { var rd = O.Snow.Now; c++; fl += rd.FeltC; sh += rd.Shelter; on1 += rd.WindMs; op += rd.OpenWindMs; heat += rd.HeatC; var gr = wood.W.Groups.OrderBy(q => (q.At - fire).sqrMagnitude).FirstOrDefault(); if (gr != null) kw += gr.Kw; } yield return null; }
                    Debug.Log($"LOOPC CLOSED still {name}: the switch {(on ? "ON" : "OFF")}, {slab.Walls.Count(w => w && w.Blocking)} of 16 walls, FORCED: 23:00, the wind up the slope, a lit fire of 8 sticks; {O.Snow.Weather.Kind}; the middle of the last 6 s: open wind {op / c:0.0} m/s, on him {on1 / c:0.0} m/s, shelter {sh / c:0.00}, the fire's shelter {O.Snow.FireShelterAt(fire):0.00}, the fire {kw / c:0.0} kW, its heat on him {heat / c:0.0} C, feels like {fl / c:0.0} C");
                    ScreenCapture.CaptureScreenshot(System.IO.Path.GetFullPath(Out + pic + name + ".png")); yield return Seconds(0.5f);
                }
            }
            // the first box, on snow nobody has touched yet: the wind up the slope, then as it was
            { float wasT = O.Snow.WindDeg; O.Snow.WindDeg = Mathf.Repeat(Quaternion.LookRotation(-up).eulerAngles.y + 180f, 360f); yield return Seconds(1f); var tw = O.Snow.WindToward; Trace(1, g.CellWorld(slab, new Vector2Int(0, 4)), new Vector3(tw.x, 0f, tw.y).normalized, $"1 begun {(wallsUphill ? "UPHILL" : "DOWNHILL")}, untouched snow"); if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-wallsStills") >= 0) { yield return ClosedStills(); WallsEnd(); yield break; } yield return ClosedTest(); O.Snow.WindDeg = wasT; yield return Seconds(0.3f); }
            float gapMost = 0f, stepMost = 0f, footMost = 0f, legMost = 0f; int joints = 0, steps = 0;
            foreach (var w in slab.Walls)
            {
                foreach (var c in new[] { new Vector2(-.5f, -.5f), new Vector2(.5f, -.5f), new Vector2(-.5f, .5f), new Vector2(.5f, .5f) }) gapMost = Mathf.Max(gapMost, w.transform.position.y - w.FootM - Firm(g.CellWorld(slab, w.K + c)));
                footMost = Mathf.Max(footMost, w.FootM); legMost = Mathf.Max(legMost, w.LegM);
                foreach (var d in new[] { Vector2Int.right, Vector2Int.up }) { var q = g.PieceAt(slab, w.K + d, 0); if (!q) continue; joints++; float dy = Mathf.Abs(q.transform.position.y - w.transform.position.y); stepMost = Mathf.Max(stepMost, dy); if (dy > 0.02f) steps++; }
            }
            Check(gapMost <= 0f, $"3: no piece's foot ends over the firm ground (the worst {gapMost:+0.00;-0.00} m; the longest foot {footMost:0.00} m, the most over the snow {legMost:0.00} m)");
            Debug.Log($"LOOPC WALLS tops: {joints - steps} of {joints} joints level, the biggest step {stepMost:0.00} m");
            float buriedMost = 0f, lowTop = 99f; foreach (var w in slab.Walls) { float sn = Gy(w.transform.position); buriedMost = Mathf.Max(buriedMost, sn - w.transform.position.y); lowTop = Mathf.Min(lowTop, w.Top.y - sn); }
            Check(g.stepCapM <= 0f || stepMost <= g.stepCapM + 0.005f, $"3: WALLS-STEP-1: no step between two walls over the cap: the biggest {stepMost:0.00} m ({g.stepCapM:0.00} at most)");
            Debug.Log($"LOOPC STEP walls: the biggest step {stepMost:0.00} m, the longest foot in sight {legMost:0.00} m, the deepest in the snow {buriedMost:0.00} m, the lowest wall top {lowTop:0.00} m over the snow at its middle");
            if (!wallsUphill) HisEye("begun_downhill", "WALLS-CW-2: the box begun DOWNHILL, from his eye height, 7 m off");

            // ===== 4. a floor and a stair by hand; the floor across the box; the crumble =====
            // the floor from the uphill side, close (from downhill he sees no wall top: the wall is at his eyes)
            var fk = ring.OrderByDescending(k => Vector3.Dot(g.CellWorld(slab, k) - spot, up)).First(); var fw = g.PieceAt(slab, fk, 0); var fs = g.CellWorld(slab, fk) + up * 2.2f; fs.y = Gy(fs) + 0.2f; pl.Place(fs, 0f); yield return Frames(20);
            g.Hold(GridBuild.Piece.Floor); st = Sticks(); yield return GateInput.LookAt(cam, (fw ? fw.Top : spot) - Vector3.up * 0.01f, 0.3f); yield return Frames(4); aimW = g.AimWhy; yield return GateInput.Click(); yield return Frames(6);
            Check(g.FloorAt(slab, fk, 1) && st - Sticks() == 2, $"4: a floor on the wall by the real aim and left mouse: {(g.FloorAt(slab, fk, 1) ? "set" : "NOT set: " + aimW)}, {st - Sticks()} sticks (2)");
            var all = new List<Vector2Int>(); for (int a = -2; a <= 2; a++) for (int b = -2; b <= 2; b++) all.Add(mid + new Vector2Int(a, b));
            string whyF = ""; for (int pass = 0; pass < 6; pass++) foreach (var k in all) if (!g.FloorAt(slab, k, 1)) { float top = g.PieceAt(slab, k, 0) ? g.BaseY(slab, k, 1) : float.NaN; if (float.IsNaN(top)) foreach (var d in GridWall.D4) { var f = g.FloorAt(slab, k + d, 1); if (f) { top = f.TopY; break; } } if (float.IsNaN(top)) continue; top = g.FloorTop(slab, k, 1, top); if (g.FloorOk(slab, k, 1, top, out var why)) g.SetFloor(slab, k, 1, top); else whyF = why; }
            int floors = slab.Floors.Count(f => f && f.Standing); Check(floors == 25, $"4: the floor across the box: {floors} of 25 units ({whyF})");
            var outK = first + Vector2Int.down;
            g.Hold(GridBuild.Piece.Stair); stand = g.CellWorld(slab, outK + (outK - first) * 3); stand.y = Gy(stand) + 0.2f; pl.Place(stand, 0f); yield return Frames(20);
            st = Sticks(); yield return GateInput.LookAt(cam, slab.Cells.TryGetValue(outK, out var oc) ? oc.At : g.CellWorld(slab, outK), 0.5f); yield return Frames(4); aimW = g.AimWhy; yield return GateInput.Click(); yield return Frames(6);
            var stair = g.PieceAt(slab, outK, 0); Check(stair && stair.Stair && st - Sticks() == 3, $"4: a stair by the real aim and left mouse: {(stair ? "set" : "NOT set: " + aimW)}, {st - Sticks()} sticks (3)");
            g.Hold(GridBuild.Piece.None);
            if (stair) Debug.Log($"LOOPC WALLS the stair: its bottom {stair.transform.position.y - Gy(stand):+0.00;-0.00} m from the snow where he stands, his feet {pl.transform.position.y - Gy(pl.transform.position):+0.00;-0.00} m, {stair.Steps} steps");
            if (stair) { var goal = g.CellWorld(slab, first); var ff = g.FloorAt(slab, first, 1); goal.y = ff ? ff.TopY : goal.y; yield return GateInput.LookAt(cam, goal + Vector3.up * 1.4f, 2f); GateInput.Hold(Key.W, true); float tw = Time.time; float nextS = 0f; while (Time.time - tw < 8f && Mathf.Abs(pl.transform.position.y - goal.y) > 0.15f) { KeepHim(); if (Time.time > nextS) { nextS = Time.time + 1f; Debug.Log($"LOOPC     up the stair: {pl.transform.position.y - goal.y:+0.00;-0.00} m off the floor, {Vector2.Distance(new Vector2(pl.transform.position.x, pl.transform.position.z), new Vector2(goal.x, goal.z)):0.0} m from its middle"); } yield return null; } GateInput.Hold(Key.W, false); yield return Frames(10); Check(Mathf.Abs(pl.transform.position.y - goal.y) < 0.3f, $"4: he walks up the stair with W only onto the floor ({pl.transform.position.y - goal.y:+0.00;-0.00} m off it)"); }
            float fStep = 0f; int fJoints = 0; foreach (var f in slab.Floors) if (f && f.Standing) foreach (var d in new[] { Vector2Int.right, Vector2Int.up }) { var q = g.FloorAt(slab, f.K + d, f.Level); if (!q) continue; fJoints++; fStep = Mathf.Max(fStep, Mathf.Abs(q.TopY - f.TopY)); }
            Check(g.stepCapM <= 0f || fStep <= g.stepCapM + 0.005f, $"4: WALLS-STEP-1: no step between two floors over the cap: the biggest {fStep:0.00} m over {fJoints} joints");
            // he walks with W only over the floors, each way: straight up, straight down, across, corner to corner
            foreach (var (way, kA, kB) in new[] { ("uphill", first, first + new Vector2Int(0, 4)), ("downhill", first + new Vector2Int(0, 4), first), ("across", first + new Vector2Int(-2, 2), first + new Vector2Int(2, 2)), ("corner to corner, up", first + new Vector2Int(-2, 0), first + new Vector2Int(2, 4)) })
            {
                var a0 = g.CellWorld(slab, kA); var f0 = g.FloorAt(slab, kA, 1); a0.y = (f0 ? f0.TopY : Gy(a0)) + 0.1f; var b0 = g.CellWorld(slab, kB); var f1 = g.FloorAt(slab, kB, 1); b0.y = f1 ? f1.TopY : Gy(b0); pl.Teleport(a0, 0f); yield return Frames(20);
                pl.Teleport(a0, 0f); cam.ResetView(Quaternion.LookRotation(new Vector3(b0.x - a0.x, 0f, b0.z - a0.z)).eulerAngles.y); yield return Frames(10); GateInput.Hold(Key.W, true); float t9 = Time.time, best9 = 99f; while (Time.time - t9 < 10f && best9 > 0.25f) { KeepHim(); var q9 = pl.transform.position; best9 = Mathf.Min(best9, Vector2.Distance(new Vector2(q9.x, q9.z), new Vector2(b0.x, b0.z))); yield return null; }
                float took = Time.time - t9, off9 = pl.transform.position.y - b0.y; GateInput.Hold(Key.W, false);
                Check(best9 <= 0.25f && Mathf.Abs(off9) < 0.2f, $"4: WALLS-STEP-1: W only over the floors, {way}: {(best9 <= 0.25f ? "he gets to the middle of the last floor" : $"he stops {best9:0.0} m short")} in {took:0.0} s, {off9:+0.00;-0.00} m from that floor's top"); yield return Frames(5);
            }
            var side = Vector3.Cross(Vector3.up, up); Shot(pic + "slope_box", spot + side * 9f + Vector3.up * 2.2f, spot + Vector3.up * 0.7f, $"WALLS-CW-1: the 5 x 5 box with its floor and stair on a {deg:0} degree slope, from the side"); cam.enabled = true;
            Shot(pic + "slope_box_downhill", spot - up * 9f + side * 3f + Vector3.up * 1.7f, spot + Vector3.up * 0.7f, "WALLS-CW-1: the same box from downhill: the feet"); cam.enabled = true; yield return Frames(4);
            // the snow under the downhill wall goes: the feet show, no gap
            {
                var dw = slab.Walls.OrderByDescending(w => w ? w.LegM : 0f).First(); float leg = dw.LegM; var F = O.Dig ? O.Dig.Fine : null;
                if (F != null) { for (float x = -1.5f; x <= 1.5f; x += F.Fine) for (float z = -1.5f; z <= 1.5f; z += F.Fine) F.AddS(Mathf.RoundToInt((dw.transform.position.x + x - F.Data.Origin.x) / F.Fine), Mathf.RoundToInt((dw.transform.position.z + z - F.Data.Origin.y) / F.Fine), -2f); F.Commit(); }
                yield return Seconds(1.5f); float worst = -9f; foreach (var c in new[] { new Vector2(-.5f, -.5f), new Vector2(.5f, -.5f), new Vector2(-.5f, .5f), new Vector2(.5f, .5f) }) worst = Mathf.Max(worst, dw.transform.position.y - dw.FootM - Firm(g.CellWorld(slab, dw.K + c)));
                Check(dw.LegM > leg + 0.1f && worst <= 0f, $"4: the snow round the downhill wall taken away: {leg:0.00} to {dw.LegM:0.00} m of foot in sight, the gap under it {worst:+0.00;-0.00} m");
                Shot(pic + "snow_gone", dw.transform.position - up * 5f + side * 2f + Vector3.up * 1.2f, dw.transform.position + Vector3.up * 0.3f, "the TEST took the snow away here: the wall's feet stand on the ground"); cam.enabled = true; yield return Frames(4);
            }

            // ===== 5. machines: 16 from downhill at him in the box; then the crumble is counted =====
            // -wallsPatrol: the crash patrol stays ON and the game alone says where the swarm's map lies and what it goes for; the run ends after the attack
            bool patrolOn = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-wallsPatrol") >= 0;
            if (!patrolOn) foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (m.GetType().Name == "CrashWatchPatrol") m.enabled = false; // the crash's own patrol takes the swarm's map back every frame: off for this test
            if (patrolOn) { float tp = Time.time; while (!Object.FindAnyObjectByType<SwarmRig>() && Time.time - tp < 60f) { KeepHim(); yield return null; } yield return Seconds(2f); }
            var rig = Object.FindAnyObjectByType<SwarmRig>(); SwarmLife life; if (patrolOn && !rig) { Check(false, "5: patrol ON: the game made no swarm"); WallsEnd(); yield break; }
            string MapLine() => $"the map's middle is {new Vector2(rig.Site.x - spot.x, rig.Site.z - spot.z).magnitude:0} m from the box, the goal {new Vector2(rig.Target.x - spot.x, rig.Target.z - spot.z).magnitude:0} m from it, follows him {rig.FollowPlayer}, alive {rig.Alive}, clock {O.Clock.Face}";
            if (rig) { if (patrolOn) Debug.Log("LOOPC WALLS patrol ON, before: " + MapLine()); rig.Clear(); }
            if (!rig) { var go = new GameObject("Swarm (walls gate)"); rig = go.AddComponent<SwarmRig>(); life = go.AddComponent<SwarmLife>(); rig.Host = WT; } else life = rig.GetComponent<SwarmLife>();
            if (!patrolOn) { rig.FollowPlayer = true; rig.SetSite(spot); } var inBox = g.CellWorld(slab, mid); inBox.y = Gy(inBox) + 0.1f; pl.Teleport(inBox, 0f); yield return Frames(10); if (!patrolOn) { rig.Target = inBox; rig.ReadGround(); } yield return Seconds(1f);
            Debug.Log($"LOOPC WALLS he stands on the box, {pl.transform.position.y - Gy(inBox):+0.00;-0.00} m over the snow under him");
            var from = spot - up * 24f; from.y = Gy(from); int made = rig.SpawnGroup(from, spot - from, 16, SwarmRig.Shape.Clump);
            float real = Time.realtimeSinceStartup, t1 = Time.time, near = 99f, firstBreak = -1f, firstBite = -1f; int up0 = slab.Walls.Count(w => w && w.Blocking), fall0 = g.FloorsFallen, bites0 = life.Bites; bool shot = false; float under = 0f, sayMap = -1f;
            while (Time.time - t1 < 90f)
            {
                KeepHim(); if (WorldPlayer.I.Gun) WorldPlayer.I.Gun.GateHeal(); int stand2 = slab.Walls.Count(w => w && w.Blocking); if (stand2 < up0 && firstBreak < 0f) firstBreak = Time.time - t1; if (life.Bites > bites0 && firstBite < 0f) firstBite = Time.time - t1;
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { near = Mathf.Min(near, Vector3.Distance(rig.Pos[k], spot)); under = Mathf.Min(under, rig.Pos[k].y - Gy(rig.Pos[k])); }
                if (patrolOn && Time.time - t1 > sayMap) { sayMap = Time.time - t1 + 10f; Debug.Log($"LOOPC WALLS patrol ON, {Time.time - t1:0} s: {MapLine()}, pieces up {stand2} of {up0}, bites {life.Bites - bites0}, gnaws {life.Gnaws}, nearest so far {near:0.0} m"); }
                if (!shot && Time.time - t1 > 12f) { shot = true; Shot(pic + "machines", spot - up * 8f + side * 7f + Vector3.up * 3.5f, spot + Vector3.up * 0.5f, "16 machines at the box, 12 s in; the crash patrol is " + (patrolOn ? "ON" : "OFF for this test")); cam.enabled = true; }
                if (firstBreak >= 0f && Time.time - t1 > firstBreak + 20f) break; if (Time.realtimeSinceStartup - real > 400f) { Debug.Log("LOOPC WALLS the attack cut at 400 real seconds"); break; } yield return null;
            }
            int left = slab.Walls.Count(w => w && w.Blocking);
            Check(made == 16 && near < 5f, $"5: {made} machines came up the slope to the box (the nearest {near:0.0} m from its middle)");
            Check(life.Gnaws > 0 && firstBreak > 0f, $"5: they gnaw it: the first wall broke after {firstBreak:0} s, {up0 - left} of {up0} pieces down in {Time.time - t1:0} s");
            Check(firstBite < 0f || firstBite > firstBreak, $"5: nobody bit him through a whole box (the first bite at {firstBite:0} s, -1 = none)");
            Check(under > -0.6f, $"5: none sank under the snow top (the lowest {under:0.00} m)");
            if (patrolOn) { Debug.Log("LOOPC WALLS patrol ON, after: " + MapLine()); WallsEnd(); yield break; }
            rig.Clear();
            // the crumble rule on land: every wall but one corner goes; what nothing holds within 3 falls
            foreach (var w in slab.Walls.ToList()) if (w && w.Blocking && w.K != mid + new Vector2Int(2, 2)) w.Damage(9999f);
            yield return Seconds(8f); int hold = slab.Floors.Count(f => f && f.Standing); bool corner = g.PieceAt(slab, mid + new Vector2Int(2, 2), 0);
            int far = slab.Floors.Count(f => f && f.Standing && Mathf.Abs(f.K.x - 2) + Mathf.Abs(f.K.y - 4) > 3);
            Check(g.FloorsFallen > fall0 && far == 0 && (corner || hold == 0), $"5: the crumble: {g.FloorsFallen - fall0} units fell, {hold} stand round the one wall left ({(corner ? "standing" : "gone")}), {far} of them out of its reach");

            // ===== 5b. the same box begun at its uphill side: every top at one height =====
            void Bare() { foreach (var w in slab.Walls.ToList()) if (w) Object.DestroyImmediate(w.gameObject); slab.Walls.Clear(); foreach (var f in slab.Floors.ToList()) if (f) Object.DestroyImmediate(f.gameObject); slab.Floors.Clear(); }
            Bare(); pl.Place(stand, 0f); yield return Seconds(1f);
            foreach (var k in ring.OrderByDescending(k => Vector3.Dot(g.CellWorld(slab, k) - spot, up))) { if (g.PieceOk(slab, k, 0, out var whyU)) g.SetWall(slab, k, 0); else Debug.Log($"LOOPC WALLS begun uphill, cell {k} refused: {whyU}"); }
            yield return Seconds(1f);
            { float lo = 1e9f, hi = -1e9f, leg = 0f; int n = 0; foreach (var w in slab.Walls) if (w && w.Blocking) { n++; lo = Mathf.Min(lo, w.transform.position.y); hi = Mathf.Max(hi, w.transform.position.y); leg = Mathf.Max(leg, w.LegM); }
              HisEye("begun_uphill", "WALLS-CW-2: the same box begun UPHILL, from his eye height, 7 m off");
              Check(n == 16 && (hi - lo < 0.02f || wallsDeg > 13f), $"5b: begun uphill, the box{(hi - lo < 0.02f ? " is level" : " steps down once a foot would pass " + g.legM.ToString("0.0") + " m")}: {n} of 16 walls, {hi - lo:0.00} m between the highest and the lowest, {leg:0.00} m of foot in sight downhill");
              Shot(pic + "slope_box_level", spot + side * 9f + Vector3.up * 2.2f, spot + Vector3.up * 0.7f, "WALLS-CW-1: the same box begun at its uphill side: level"); cam.enabled = true; yield return Frames(4); }

            // ===== 5c. the wind behind the box's downhill side, its feet included (the wind comes down the slope, he stands below) =====
            {
                var sn = O.Snow; float was = sn.WindDeg; float down = Quaternion.LookRotation(-up).eulerAngles.y; var F2 = O.Dig ? O.Dig.Fine : null;
                foreach (int way3 in new[] { 0, 1, 2 }) // down the slope, up the slope, across it
                {
                    var sideW = g.CellWorld(slab, new Vector2(1f, 0f)) - g.CellWorld(slab, Vector2.zero); sideW.y = 0f; float across = Quaternion.LookRotation(sideW).eulerAngles.y;
                    sn.WindDeg = way3 == 0 ? down : way3 == 1 ? Mathf.Repeat(down + 180f, 360f) : across; yield return Seconds(0.3f); var tw = sn.WindToward; var way = new Vector3(tw.x, 0f, tw.y).normalized;
                    var behind = g.CellWorld(slab, way3 == 0 ? first : way3 == 1 ? new Vector2Int(0, 4) : mid + new Vector2Int(2, 0)); string line = ""; bool less = false, much = false, feetTell = false;
                    foreach (float m in new[] { 1f, 2f, 3f, 5f })
                    {
                        var p = behind + way * m; p.y = Gy(p); var off2 = new List<Collider>();
                        float body = sn.ShelterAt(p, 1f), fire = sn.FireShelterAt(p); foreach (var w in slab.Walls) if (w) foreach (var c in w.Colliders) if (c.enabled && c.name.StartsWith("col foot")) { c.enabled = false; off2.Add(c); }
                        float bodyF = sn.ShelterAt(p, 1f), fireF = sn.FireShelterAt(p); foreach (var c in off2) c.enabled = true;
                        var keep = new List<Collider>(sn.ExtraWalls); sn.ExtraWalls.Clear(); float body0 = sn.ShelterAt(p, 1f), fire0 = sn.FireShelterAt(p); sn.ExtraWalls.AddRange(keep);
                        line += $"  {m:0} m: body {body0:0.00} -> {body:0.00} (no feet {bodyF:0.00}), fire {fire0:0.00} -> {fire:0.00} (no feet {fireF:0.00});";
                        if (body < body0 - 0.001f || fire < fire0 - 0.001f) less = true; if (m == 1f && body > body0 + 0.25f && fire > fire0 + 0.25f) much = true; if (fire > fireF + 0.005f || body > bodyF + 0.005f) feetTell = true;
                    }
                    { var bw = g.PieceAt(slab, new Vector2Int(0, 4), 0); var p1 = behind + way; if (way3 == 1 && bw) Debug.Log($"LOOPC WALLS above the box: 1 m behind the wall its top stands {bw.Top.y - Gy(p1):0.00} m over the snow he stands on"); }
                    Trace(way3, behind, way, "2 begun UPHILL");
                    Debug.Log($"LOOPC WALLS wind {(way3 == 0 ? "down the slope, he is below the box" : way3 == 1 ? "up the slope, he is above the box" : "across the slope, he is beside the box")} (the share of the wind stopped, no wall -> wall):{line}");
                    Check(!less, $"5c: wind {way3}: the walls never stop less of it than the bare slope does"); if (way3 == 0) Check(feetTell, "5c: below the box the feet stop some of it themselves"); else Check(much, $"5c: wind {way3}: 1 m behind the wall it stops a quarter more, for his body and for a fire");
                }
                sn.WindDeg = was;
                // CLOSED-BOX-1: a broken wall opens the box
                bool keepOn = g.closedShelters; g.closedShelters = true; yield return Frames(4); int stood = slab.Walls.Count(w => w && w.Blocking); bool whole = g.InClosedBox(On(mid)); var hit = slab.Walls.FirstOrDefault(w => w && w.Blocking); if (hit) hit.Damage(9999f); yield return Frames(4);
                Check(hit && whole == (stood == 16) && !g.InClosedBox(On(mid)), $"5d: CLOSED-BOX-1: the second box, {stood} of 16 walls: it counts only if whole ({whole}), not once a wall is broken ({g.InClosedBox(On(mid))})"); g.closedShelters = keepOn;
            }

            // ===== 6. a breaker at a fresh wall =====
            foreach (var w in slab.Walls.ToList()) if (w) Object.Destroy(w.gameObject); slab.Walls.Clear(); foreach (var f in slab.Floors.ToList()) if (f) Object.Destroy(f.gameObject); slab.Floors.Clear(); yield return Seconds(1f);
            int row = 0; for (int a = -2; a <= 2; a++) if (g.PieceOk(slab, new Vector2Int(a, 0), 0, out _)) { g.SetWall(slab, new Vector2Int(a, 0), 0); row++; }
            var rowAt = g.CellWorld(slab, first); var outward = (rowAt - g.CellWorld(slab, mid)); outward.y = 0f; outward.Normalize(); var bat = rowAt + outward * 20f; bat.y = Gy(bat);
            var br = SwarmBreaker.Make(bat, -outward); float t2 = Time.time; int rowUp = row; while (Time.time - t2 < 60f) { KeepHim(); if (WorldPlayer.I.Gun) WorldPlayer.I.Gun.GateHeal(); rowUp = slab.Walls.Count(w => w && w.Blocking); if (rowUp < row) break; yield return null; }
            Check(rowUp < row, $"6: a wall breaker breaks the row on the slope: {row - rowUp} of {row} pieces after {Time.time - t2:0} s"); if (br) Object.Destroy(br.gameObject);
            WallsEnd();
        }
    }
}
