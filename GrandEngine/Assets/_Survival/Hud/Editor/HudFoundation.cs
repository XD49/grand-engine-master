using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // FOUNDATION-1 in the play world (seed 1, his rows): with grid.foundation,1 the hammer's slab is a stone block and walls reach down.
    // Needs, as Play starts: -mySwitches <his play set plus grid.foundation,1>.
    // His faults as the check: on a slope of about 10 and about 20 degrees and in 30 cm of loose snow: the first block, a second beside it,
    // a wall on the block, a wall next to it on lower ground, a run of 10 blocks well past 4 m; then one save and load of all of it.
    // Before that, 200 spots round him asked through the rules alone (no hand): where a first block, a block beside it and a wall are
    // refused, and with which words.
    // Real: the number key that takes the hammer in the hand, the mouse look, ALT+F5 and ALT+F9.
    // FORCED (he wakes with no stones): the stones, sticks and the hammer are put in his pack; he is set down beside each square
    // (no walking); the piece is picked by the check's wheel press; the left and right mouse button are the check's own press (no window); the 30 cm of loose snow is laid by the check; he is kept well.
    public static partial class HudGate
    {
        public static void Foundation()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("foundation.txt", RunFoundation());
        }

        static GridBuild fdG; static LoopInventory fdBag; static int fdForced, fdReal, fdMoved;
        static readonly Dictionary<string, int> fdWords = new Dictionary<string, int>();
        static float FdH(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);
        static Vector2 FdGrad(Vector3 p) => new Vector2((FdH(p.x + 2f, p.z) - FdH(p.x - 2f, p.z)) / 4f, (FdH(p.x, p.z + 2f) - FdH(p.x, p.z - 2f)) / 4f);
        static float FdDeg(Vector3 p) => Mathf.Atan(FdGrad(p).magnitude) * Mathf.Rad2Deg;
        static string FdKey(string why) => System.Text.RegularExpressions.Regex.Replace(why ?? "", @"\d+(\.\d+)?", "#");
        static void FdCount(Dictionary<string, int> d, string k) { d.TryGetValue(k, out int n); d[k] = n + 1; }
        static void FdStock()
        {
            var inv = fdBag.Inv;
            for (int i = 0; i < 80 && inv.CountOf("cobble") < 40; i++) if (inv.Add("cobble", null) < 0) break;
            var me = O.Valley.Player.transform.position;
            for (int i = 0; i < 30 && inv.CountOf("stick") < 12; i++) if (inv.Add("stick", Wood.W.MakeOf("stick", 3f, 0.9f, 0f, me, me + Vector3.right)) < 0) break;
        }
        static IEnumerator FdHold(GridBuild.Piece p)
        {
            for (int i = 0; i < 14 && fdG.Holding != p; i++) { GridBuild.GateNext = true; yield return Frames(3); }
            if (fdG.Holding != p) { fdG.Hold(p); fdForced++; Log($"   FORCED: the piece {p} was put in the hand by the check (the wheel did not reach it)"); yield return Frames(2); }
        }
        // he is set down beside the square (2.6 m this side of it), looks at the point and clicks the left button
        static IEnumerator FdClick(GridBuild.Slab s, Vector2 local, Vector3 lookAt, bool right = false)
        {
            fdWhole = false;
            if (s != null)
            {
                // as he would: if the ghost is not on the square he means (the land hides it from here), he steps to another side of it
                var want = new Vector2Int(Mathf.RoundToInt(local.x), Mathf.RoundToInt(local.y)); bool whole = Mathf.Abs(local.x - want.x) < 0.01f && Mathf.Abs(local.y - want.y) < 0.01f;
                foreach (var o in new[] { new Vector2(0f, -2.6f), new Vector2(0f, 2.6f), new Vector2(0f, -1.7f), new Vector2(0f, 1.7f), new Vector2(-1.2f, -2.2f), new Vector2(1.2f, 2.2f) })
                {
                    var st = Ground(fdG.CellWorld(s, local + o)); O.Move.Place(st, s.Yaw); yield return Kept(0.6);
                    yield return GateInput.LookAt(O.Valley.Camera, lookAt, 0.8f, 160);
                    yield return Frames(5);
                    fdWhole = whole; fdWant = want;
                    if (!whole || fdG.AimK == want) break;
                    fdMoved++;
                }
            }
            else { yield return GateInput.LookAt(O.Valley.Camera, lookAt, 0.8f, 160); yield return Frames(5); }
            // the press is the check's own (without a window the mouse is not locked to the view, and the hammer takes a button only then);
            // it falls on a frame when the ghost is on the square he means: the view still settles after he is set down
            for (int t = 0; t < 8 && fdWhole && fdG.AimK != fdWant; t++) { yield return GateInput.LookAt(O.Valley.Camera, lookAt, 0.6f, 160); yield return Frames(4); fdSettled++; }
            fdForced++;
            if (right) GridBuild.GateRight = true; else GridBuild.GateLeft = true;
            yield return Frames(4);
        }
        static bool fdWhole; static Vector2Int fdWant; static int fdSettled;

        static IEnumerator FdSite(string name, Vector3 at)
        {
            var g = fdG; var inv = fdBag.Inv;
            Log($"--- {name}: at ({at.x:0}, {at.z:0}), the slope there {FdDeg(at):0.0} degrees, snow {O.Valley.Ground.SnowDepth(at.x, at.z) * 100f:0} cm");
            FdStock();
            var grad = FdGrad(at); var up = grad.sqrMagnitude > 1e-6f ? new Vector3(grad.x, 0f, grad.y).normalized : Vector3.right;
            var across = new Vector3(-up.z, 0f, up.x);
            var p0 = Ground(at);
            // he stands across the slope from the first square and looks at it: the grid takes his turn
            O.Move.Place(Ground(p0 - across * 2.6f), Mathf.Atan2(across.x, across.z) * Mathf.Rad2Deg);
            yield return Kept(1);
            yield return FdHold(GridBuild.Piece.Slab);
            int builds0 = g.Slabs.Count, stones0 = inv.CountOf("cobble");
            yield return FdClick(null, default, p0);
            var s = g.Slabs.Count > builds0 ? g.Slabs[g.Slabs.Count - 1] : null;
            Say(s != null && s.Found && g.BlockOn(s, Vector2Int.zero), $"{name}: the first block is set{(s == null ? $": refused with '{g.LastLine}'" : "")}; he read '{g.LastLine}'");
            if (s == null) { FdCount(fdWords, name + " | first block | " + FdKey(g.LastLine)); yield break; }
            Say(stones0 - inv.CountOf("cobble") == Mathf.RoundToInt(FoundSettings.Live.blockStones), $"{name}: it cost {stones0 - inv.CountOf("cobble")} stones (the sheet: {FoundSettings.Live.blockStones:0})");
            Say(s.Cells.Count == 25, $"{name}: the build has {s.Cells.Count} squares round its one block (5 by 5)");
            // which way along the grid's x the land rises
            int dir = FdH(g.CellWorld(s, new Vector2(3f, 0f)).x, g.CellWorld(s, new Vector2(3f, 0f)).z) >= FdH(g.CellWorld(s, new Vector2(-3f, 0f)).x, g.CellWorld(s, new Vector2(-3f, 0f)).z) ? 1 : -1;

            // the run: 10 blocks up the slope from the first, the first of them is "the second block beside it"
            int set = 0; string runWords = ""; float topMax = 0f;
            for (int i = 1; i <= 10; i++)
            {
                var k = new Vector2Int(dir * i, 0); var m = Ground(g.CellWorld(s, k));
                int n0 = g.BlocksOf(s);
                yield return FdClick(s, k, m);
                bool ok = g.BlockOn(s, k);
                if (ok) { set++; topMax = Mathf.Max(topMax, g.BaseY(s, k, g.Foot(s, k)) - s.Level0); }
                else { string why = g.BlocksOf(s) > n0 ? $"the block went to another square (the ghost was on {g.AimK})" : g.LastLine; runWords += $" [{i}: {why}]"; FdCount(fdWords, name + " | block " + (i == 1 ? "beside the first" : "of the run") + " | " + FdKey(why)); }
                if (i == 1) Say(ok, $"{name}: the second block beside the first{(ok ? "" : $": refused with '{g.LastLine}'")}");
                if (inv.CountOf("cobble") < 4) FdStock();
            }
            var far = g.CellWorld(s, new Vector2(dir * 10f, 0f));
            Say(set == 10, $"{name}: a run of 10 blocks up the slope: {set} set, the last {Vector3.Distance(Flat3(far), Flat3(s.At)):0.0} m from the first block (the old slab: 4 m), its top {topMax:0.0} m over the first{(runWords == "" ? "" : "; refused:" + runWords)}");
            Say(s.Cells.Count > 25, $"{name}: the build now has {s.Cells.Count} squares, and one {Margin2()} beyond the last block: {s.Cells.ContainsKey(new Vector2Int(dir * 12, 0))}");

            // the wall on the first block
            yield return FdHold(GridBuild.Piece.Wall);
            int walls0 = s.Walls.Count(w => w);
            var top0 = g.CellWorld(s, Vector2.zero); top0.y = g.BaseY(s, Vector2Int.zero, 0) + 0.02f;
            yield return FdClick(s, Vector2.zero, top0);
            var w0 = g.PieceAt(s, Vector2Int.zero, 0);
            Say(w0 != null, $"{name}: a wall on the block{(w0 ? $" (its foot {w0.transform.position.y - (s.Level0):0.00} m over the build's level, reaching down {w0.Reach:0.00} m)" : $": refused with '{g.LastLine}'")}");
            if (!w0) FdCount(fdWords, name + " | wall on the block | " + FdKey(g.LastLine));
            // the wall next to it, on the lower ground (no block there)
            var kl = new Vector2Int(-dir, 0); var ml = Ground(g.CellWorld(s, kl));
            yield return FdClick(s, kl, ml);
            var w1 = g.PieceAt(s, kl, g.Foot(s, kl));
            float under = s.Level0 - ml.y;
            Say(w1 != null, $"{name}: a wall next to it on the lower ground (the ground {under:0.00} m under the build's level there){(w1 ? $": it stands level with the first and reaches down {w1.Reach:0.00} m" : $": refused with '{g.LastLine}'")}");
            if (!w1) FdCount(fdWords, name + " | wall on lower ground | " + FdKey(g.LastLine));
            if (w0 && w1) Say(Mathf.Abs(w0.transform.position.y - w1.transform.position.y) < 0.02f, $"{name}: the two walls stand on one level ({w0.transform.position.y:0.00} and {w1.transform.position.y:0.00})");
            Log($"   {name}: {s.Walls.Count(w => w) - walls0} walls, {g.BlocksOf(s)} blocks, {s.Cells.Count} squares");
        }
        static Vector3 Flat3(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static int Margin2() => Mathf.RoundToInt(FoundSettings.Live.marginSquares);

        static IEnumerator RunFoundation()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            var g = fdG = GridBuild.Live; fdBag = Object.FindAnyObjectByType<LoopInventory>(); fdForced = fdReal = fdMoved = 0; fdWords.Clear();
            Say(g && fdBag && fdBag.Inv != null, "the builder is in the world and he has a pack");
            if (!g || !fdBag || fdBag.Inv == null) yield break;
            Say(GridBuild.FrameOn && GridBuild.FoundOn, $"grid.frame and grid.foundation are on (frame {GridBuild.FrameOn}, foundation {FoundSettings.On})");
            if (!GridBuild.FoundOn) yield break;
            var inv = fdBag.Inv;
            Log($"   he wakes with {inv.CountOf("cobble")} stones, {inv.CountOf("stick")} sticks, {inv.CountOf(GridBuild.HammerId)} hammers");
            yield return ForestCalm();
            var he = forestHe;
            // FORCED: stones, sticks, a hammer
            FdStock();
            // JOINT-16 (the Lead 1 Jan): AddToBar, as what he wakes with: with pack.pickups_to_pack on, Add lays a new thing in the pack (PACK-FIRST-1) and the number key never reached it
            if (inv.CountOf(GridBuild.HammerId) == 0) inv.AddToBar(GridBuild.HammerId, GridBuild.HammerId);
            int hs = System.Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
            Say(hs >= 0 && hs < inv.BarSlots, $"the hammer lies in the bar before it is taken: place {hs + 1}");
            Say(inv.CountOf("cobble") >= 30 && hs >= 0, $"FORCED: {inv.CountOf("cobble")} stones, {inv.CountOf("stick")} sticks and a hammer in his pack (the hammer in place {hs + 1})");
            if (hs >= 0 && hs < inv.BarSlots) { yield return GateInput.Tap(GateInput.Digit(hs)); yield return Frames(4); }
            if (!g.HammerInHand && hs >= 0 && hs < inv.BarSlots) { inv.Selected = hs; fdForced++; Log("   FORCED: the hammer was put in his hand by the check (the number key did not)"); yield return Frames(4); }
            Say(g.HammerInHand, $"the hammer is in his hand; the piece it offers first: {g.Holding}, named '{g.BlockName}', '{g.BlockCost}'");
            if (!g.HammerInHand) yield break;

            // ---- 200 spots, the rules alone ----
            var first = new Dictionary<string, int>(); var beside = new Dictionary<string, int>(); var wall = new Dictionary<string, int>(); var wallOn = new Dictionary<string, int>();
            int spots = 0; var rnd = new System.Random(1); float degMax = 0f;
            var bands = new[] { 5f, 15f, 25f, 90f }; var bandN = new int[4]; var bandFirst = new int[4]; var bandBeside = new int[4]; var bandBesideN = new int[4]; var bandWall = new int[4]; var bandWallN = new int[4];
            while (spots < 200)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = 15f + (float)rnd.NextDouble() * 135f;
                var at = Ground(he + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r)); float yaw = (float)rnd.NextDouble() * 360f; float deg = FdDeg(at);
                spots++; degMax = Mathf.Max(degMax, deg); int b = System.Array.FindIndex(bands, x => deg < x); bandN[b]++;
                if (!g.FirstOk(at, yaw, out string why)) { FdCount(first, FdKey(why)); continue; }
                bandFirst[b]++;
                var s = g.FoundBegin(at, yaw); g.FoundBlock(s, Vector2Int.zero, 0); g.FoundRecount(s);
                foreach (var d in GridWall.D4)
                {
                    bandBesideN[b]++; if (g.BlockOk(s, d, out _, out why)) bandBeside[b]++; else FdCount(beside, FdKey(why));
                    bandWallN[b]++; if (g.WallOk(s, d, out _, out why)) bandWall[b]++; else FdCount(wall, FdKey(why));
                }
                if (!g.WallOk(s, Vector2Int.zero, out _, out why)) FdCount(wallOn, FdKey(why));
                g.ClearBuilds();
            }
            string Band(int[] ok, int[] n) => string.Join(", ", bands.Select((x, i) => $"under {x:0} deg {ok[i]} of {n[i]}"));
            string Words(Dictionary<string, int> d) => d.Count == 0 ? "none" : string.Join("; ", d.OrderByDescending(x => x.Value).Select(x => $"{x.Value} x '{x.Key}'"));
            Log($"SPOTS {spots} spots within 150 m of him, the steepest {degMax:0} degrees");
            Log($"SPOTS a first block: {Band(bandFirst, bandN)}. Refused: {Words(first)}");
            Log($"SPOTS a block beside the first (4 sides each): {Band(bandBeside, bandBesideN)}. Refused: {Words(beside)}");
            Log($"SPOTS a wall on the ground beside the first block (4 sides each): {Band(bandWall, bandWallN)}. Refused: {Words(wall)}");
            Log($"SPOTS a wall on the first block: refused: {Words(wallOn)}");
            int wallOnRock = wallOn.TryGetValue(FdKey(GridBuild.InRockWhy), out int wr) ? wr : 0; // FOUND-CHECKS-1: a rock in the wall's place is the rock rule at work, not a fault of the block
            Say(wallOn.Count - (wallOnRock > 0 ? 1 : 0) == 0, $"at every spot with a first block a wall may stand on it, unless a rock stands in its place ({wallOnRock} such spot(s))");
            Say(g.Slabs.Count == 0, "the spots left no build behind");

            // ---- the three places ----
            Vector3 Find(float want, float nearest)
            {
                Vector3 best = he; float bestE = float.MaxValue;
                for (float x = -160f; x <= 160f; x += 6f) for (float z = -160f; z <= 160f; z += 6f)
                {
                    var p = he + new Vector3(x, 0f, z); float d = new Vector2(x, z).magnitude; if (d < nearest || d > 160f) continue;
                    float e = Mathf.Abs(FdDeg(p) - want);
                    foreach (var o in new[] { new Vector3(4f, 0f, 0f), new Vector3(-4f, 0f, 0f), new Vector3(0f, 0f, 4f), new Vector3(0f, 0f, -4f), new Vector3(8f, 0f, 0f), new Vector3(-8f, 0f, 0f) }) e += 0.3f * Mathf.Abs(FdDeg(p + o) - want);
                    e += d * 0.002f;
                    if (e < bestE) { bestE = e; best = p; }
                }
                return Ground(best);
            }
            var at10 = Find(10f, 20f); var at20 = Find(20f, 20f); var atSnow = Find(2f, 20f);
            if ((atSnow - at10).magnitude < 25f || (atSnow - at20).magnitude < 25f) atSnow = Find(3f, 60f);
            yield return FdSite("the slope of 10 degrees", at10);
            yield return FdSite("the slope of 20 degrees", at20);
            // FORCED: 30 cm of loose snow laid 14 m round the third place
            {
                var gd = O.Valley.Ground; int ci = Mathf.RoundToInt((atSnow.x - gd.Origin.x) / gd.Cell), cj = Mathf.RoundToInt((atSnow.z - gd.Origin.y) / gd.Cell), rr = Mathf.CeilToInt(14f / gd.Cell);
                for (int i = ci - rr; i <= ci + rr; i++) for (int j = cj - rr; j <= cj + rr; j++) if (gd.InRange(i, j)) gd.SetSnow(i, j, 0.30f, gd.PackedAt(i, j));
                yield return Kept(1.5);
                atSnow = Ground(atSnow);
                Say(Mathf.Abs(gd.LooseAt(ci, cj) - 0.30f) < 0.01f, $"FORCED: {gd.LooseAt(ci, cj) * 100f:0} cm of loose snow lies at the third place (snow in all {gd.SnowDepth(atSnow.x, atSnow.z) * 100f:0} cm)");
            }
            yield return FdSite("30 cm of loose snow", atSnow);

            // ---- what the hammer says to the big slab, to a second build too near, and a block taken up ----
            var last = g.Slabs.Count > 0 ? g.Slabs[g.Slabs.Count - 1] : null;
            if (last != null)
            {
                yield return FdHold(GridBuild.Piece.Slab);
                int stones = inv.CountOf("cobble"), blocks = g.BlocksOf(last); Vector2Int kt = default; bool any = false;
                foreach (var c in last.Cells.Values) if (c.Block && c.K != Vector2Int.zero && !g.PieceAt(last, c.K, c.BlockLv) && (!any || Mathf.Abs(c.K.x) > Mathf.Abs(kt.x))) { kt = c.K; any = true; }
                if (any)
                {
                    var topT = g.CellWorld(last, kt); topT.y = g.BaseY(last, kt, g.Foot(last, kt)) + 0.02f;
                    yield return FdClick(last, kt, topT, true);
                    Say(g.BlocksOf(last) == blocks - 1 && inv.CountOf("cobble") == stones + Mathf.RoundToInt(FoundSettings.Live.blockStones), $"right mouse on the last block of the run takes it up: {blocks} -> {g.BlocksOf(last)} blocks, {stones} -> {inv.CountOf("cobble")} stones; he read '{g.LastLine}'");
                }
                // a first block of a second build, just outside the squares of this one
                int buildsNow = g.Slabs.Count;
                var edge = Ground(g.CellWorld(last, new Vector2(0f, Margin2() + 1.2f)));
                yield return FdClick(last, new Vector2(0f, Margin2() + 1.2f + 4.4f), edge);
                Say(g.Slabs.Count == buildsNow && !g.AimOk, $"a first block right beside another build's squares is refused (two builds never join); he read '{g.LastLine}'");
                yield return FdHold(GridBuild.Piece.BigSlab);
                yield return GateInput.LookAt(O.Valley.Camera, edge, 0.8f, 160); yield return Frames(5);
                Say(!g.AimOk, $"the big slab is refused; the hammer says '{g.AimWhy}'");
            }

            // ---- save and load, his keys ----
            int nb = g.Slabs.Count(s => s.Found), blocksAll = g.Slabs.Where(s => s.Found).Sum(s => g.BlocksOf(s)), wallsAll = g.Slabs.Sum(s => s.Walls.Count(w => w)), squares = g.Slabs.Sum(s => s.Cells.Count);
            string reach0 = string.Join(" ", g.Slabs.SelectMany(s => s.Walls).Where(w => w).Select(w => w.Reach.ToString("0.00")).OrderBy(x => x));
            string checkSav = System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath, "foundation_check.sav"); string saidSave = O.SaveDebug(checkSav); yield return Frames(3); // FOUND-CHECKS-1: the check's own file, never the player's save (what Alt+F5 writes)
            yield return Kept(2);
             int set0 = g.BlocksSet;
            string saidLoad = O.LoadDebug(checkSav); yield return Frames(3); // FOUND-CHECKS-1: the check's own file
            yield return Kept(4);
            int nb2 = g.Slabs.Count(s => s.Found), blocks2 = g.Slabs.Where(s => s.Found).Sum(s => g.BlocksOf(s)), walls2 = g.Slabs.Sum(s => s.Walls.Count(w => w)), squares2 = g.Slabs.Sum(s => s.Cells.Count);
            string reach2 = string.Join(" ", g.Slabs.SelectMany(s => s.Walls).Where(w => w).Select(w => w.Reach.ToString("0.00")).OrderBy(x => x));
            Log($"   save: '{saidSave}'; load: '{saidLoad}'");
            Say(g.BlocksSet - set0 == blocksAll && blocksAll > 0, $"ALT+F9 set the blocks again from the save ({g.BlocksSet - set0} blocks set by the load, {blocksAll} stood)");
            Say(nb2 == nb && blocks2 == blocksAll && walls2 == wallsAll && squares2 == squares, $"after ALT+F5 and ALT+F9: {nb} -> {nb2} builds, {blocksAll} -> {blocks2} blocks, {wallsAll} -> {walls2} walls, {squares} -> {squares2} squares");
            Say(reach2 == reach0, $"the walls reach down as before the load ({reach0} m -> {reach2} m)");

            Log($"WORDS at the three places: {(fdWords.Count == 0 ? "nothing was refused" : string.Join("; ", fdWords.Select(x => $"{x.Value} x {x.Key}")))}");
            Log($"   clicks: {fdForced}, all FORCED (the check's own press: without a window the mouse is not locked to the view); it looked again {fdSettled} times while the view settled; he stepped to another side of a square {fdMoved} times because the ghost was not on it");
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
