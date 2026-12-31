using System.Collections;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    /// <summary>JOINT-16 (the Lead 1 Jan): the foundation and the pack meet at the stones, a storage box on a block or a floor stays up, and a thing let go there lands on it.
    /// Part 1: with pack.pickups_to_pack on, a block takes its 2 stones from the bar and the pack, and taken up gives them back to the pack, the bar as it was.
    /// Part 2: a storage box on a block and one on a floor, 10 s: neither moves (first with today's rule, to see whether it sank before the mend);
    /// the floor taken away, its box comes down to the snow</summary>
    public static partial class HudGate
    {
        public static void FoundBox()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("found_box.txt", RunFoundBox());
        }

        static string FbBar(GE.Survival.Inventory.Inventory inv)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < inv.BarSlots; i++) sb.Append(inv.Slots[i].Empty ? "-" : $"{inv.Slots[i].Id}x{inv.Slots[i].Count}").Append(' ');
            return sb.ToString().Trim();
        }
        static int FbCount(GE.Survival.Inventory.Inventory inv, string id, bool bar)
        {
            int n = 0; for (int i = bar ? 0 : inv.BarSlots; i < (bar ? inv.BarSlots : inv.Slots.Length); i++) if (!inv.Slots[i].Empty && inv.Slots[i].Id == id) n += inv.Slots[i].Count;
            return n;
        }

        // JOINT-16 (FoundBox a1: a floor laid alone on the snow "lost its hold" and fell before the box was tried): a floor as he builds one,
        // on a wall piece of its own square. Both are the check's (FORCED); the wall goes with the floor when the check takes it away
        static GridFloor FbFloor(GridBuild g, GridBuild.Slab s, Vector2Int k, out GridWall wall, out string why)
        {
            wall = null; why = "";
            for (int lv = 0; lv < 2 && !wall; lv++) if (g.PieceOk(s, k, lv, out why)) wall = g.SetWall(s, k, lv);
            if (!wall) return null;
            for (int lv = wall.Level + 1; lv <= wall.Level + 3; lv++) { float t = g.BaseY(s, k, lv); if (g.FloorOk(s, k, lv, t, out why)) return g.SetFloor(s, k, lv, t); }
            return null;
        }
        static void FbGone(GridBuild.Slab s, GridFloor f, GridWall w)
        {
            if (f) { s.Floors.Remove(f); Object.Destroy(f.gameObject); }
            if (w) { s.Walls.Remove(w); Object.Destroy(w.gameObject); }
        }

        // he stands on the solid thing at top, lets one stone go out of the window (DropOut), the bundle must lie on it; he looks at it and takes it back with F
        // JOINT-16 (Lead, b1): the game lays a bundle 1 m ahead of him (DropOut). The claim is "the bundle lies on the top of what is under its
        // spot" (the first solid straight down from above, or the snow), not "on the piece he stands on": on a one-cell floor 1 m ahead is past
        // its edge, and there the snow beside is right. toward: he faces it, so the spot lies over it
        // stand: he is set there and falls onto what is under him (Move.Place sets him on the snow, under a raised floor: c1 "-1.11 m over its top")
        static IEnumerator FbDrop(string name, Vector3 top, Vector3? toward = null, bool stand = false)
        {
            var inv = fdBag.Inv;
            float yaw = toward.HasValue ? Mathf.Atan2(toward.Value.x - top.x, toward.Value.z - top.z) * Mathf.Rad2Deg : 0f;
            if (stand) { O.Valley.Player.Teleport(top + Vector3.up * 0.15f, yaw); O.Valley.Camera.ResetView(yaw); } else O.Move.Place(top + Vector3.up * 0.15f, yaw);
            yield return Kept(1.2);
            var pl = O.Valley.Player.transform;
            Log($"--- dropped {name}: he stands {pl.position.y - top.y:0.00} m over its top (he moved {Vector3.Distance(new Vector3(pl.position.x, 0f, pl.position.z), new Vector3(top.x, 0f, top.z)):0.00} m from where he was set) (the snow {top.y - FdH(top.x, top.z):0.00} m under it)");
            if (inv.CountOf("cobble") == 0) inv.Add("cobble", "cobble"); // as one picked from the land holds it
            int place = System.Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == "cobble"), c0 = inv.CountOf("cobble"), b0 = fdBag.Bundles.Count;
            fdBag.DropOut(place, 1); yield return Frames(3);
            var bun = fdBag.Bundles.Count > b0 ? fdBag.Bundles[fdBag.Bundles.Count - 1] : null;
            if (bun == null || !bun.Go) { Say(false, $"{name}: a stone let go makes a bundle"); yield break; }
            float at = bun.Go.position.y - 0.12f, snow = FdH(bun.Go.position.x, bun.Go.position.z);
            var bp = bun.Go.position; float under = snow; string what = "the snow";
            foreach (var h in Physics.RaycastAll(new Vector3(bp.x, pl.position.y + 2.5f, bp.z), Vector3.down, 6f, ~0, QueryTriggerInteraction.Ignore))
                if (!h.collider.transform.IsChildOf(pl) && h.point.y > under + 0.01f && h.point.y < pl.position.y + 2.4f) { under = h.point.y; what = h.collider.name; }
            Say(Mathf.Abs(at - under) <= 0.06f, $"{name}: the bundle lies on the top of what is under its spot: {at - snow:0.00} m over the snow, the top there ({what}) {under - snow:0.00} m");
            { var near = new System.Collections.Generic.List<string>(); foreach (var ob in fdBag.Bundles) if (ob != bun && ob.Go) near.Add($"{Vector3.Distance(ob.Go.position, pl.position):0.0} m"); Log($"   other bundles in the world: {near.Count} ({string.Join(", ", near.GetRange(0, Mathf.Min(5, near.Count)))}); this one {Vector3.Distance(bun.Go.position, pl.position):0.0} m from him"); }
            yield return GateInput.LookAt(O.Valley.Camera, bun.Go.position, 0.8f, 160); yield return Frames(5);
            yield return GateInput.Tap(UnityEngine.InputSystem.Key.F); yield return Frames(6);
            bool byF = !fdBag.Bundles.Contains(bun);
            if (!byF) { fdBag.TakeBundle(bun); fdForced++; Log($"   FORCED: {name}: F did not take it (he read '{fdBag.LastSay}'), the check took it"); }
            Say(byF, $"{name}: F takes the bundle back");
            Say(inv.CountOf("cobble") == c0, $"{name}: the stones as before ({c0} -> {inv.CountOf("cobble")})");
        }

        static IEnumerator RunFoundBox()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            var g = fdG = GridBuild.Live; fdBag = Object.FindAnyObjectByType<LoopInventory>(); fdForced = fdReal = fdMoved = 0; fdWords.Clear();
            Say(g && fdBag && fdBag.Inv != null, "the builder is in the world and he has a pack");
            if (!g || !fdBag || fdBag.Inv == null) yield break;
            var inv = fdBag.Inv;
            Say(GridBuild.FoundOn && GE.Survival.Loop.PackFirst.On && inv.PackFirst, $"grid.foundation and pack.pickups_to_pack are on (foundation {GridBuild.FoundOn}, pack first {GE.Survival.Loop.PackFirst.On})");
            if (!GridBuild.FoundOn) yield break;
            yield return ForestCalm();
            var he = forestHe;
            if (inv.CountOf(GridBuild.HammerId) == 0) inv.AddToBar(GridBuild.HammerId, GridBuild.HammerId);
            int hs = System.Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
            if (hs >= inv.BarSlots) { Log($"   FORCED: the hammer lay in the pack (place {hs + 1}); the check moves it to the bar"); inv.Swap(hs, inv.BarSlots - 1); hs = inv.BarSlots - 1; }
            if (hs >= 0 && hs < inv.BarSlots) { yield return GateInput.Tap(GateInput.Digit(hs)); yield return Frames(4); }
            if (!g.HammerInHand && hs >= 0 && hs < inv.BarSlots) { inv.Selected = hs; Log("   FORCED: the hammer was put in his hand by the check"); yield return Frames(4); }
            Say(g.HammerInHand, $"the hammer is in his hand (place {hs + 1}); the block reads '{g.BlockName}', '{g.BlockCost}'");
            if (!g.HammerInHand) yield break;

            // ---- part 1: the stones ----
            int took = 0; while (inv.CountOf("cobble") > 0 && took++ < 200) fdBag.TakeOne("cobble");
            int onBar = inv.AddToBar("cobble", null);
            int inPack = -1; for (int i = inv.BarSlots; i < inv.Slots.Length; i++) if (inv.Slots[i].Empty) { inPack = inv.AddAt(i, "cobble", null); break; }
            string bar0 = FbBar(inv);
            Say(onBar >= 0 && onBar < inv.BarSlots && inPack >= inv.BarSlots && inv.CountOf("cobble") == 2, $"FORCED: one stone on the bar (place {onBar + 1}) and one in the pack (place {inPack + 1}); the bar: {bar0}");
            var p0 = Ground(he + new Vector3(3f, 0f, 0f));
            O.Move.Place(Ground(p0 - new Vector3(2.6f, 0f, 0f)), 90f); yield return Kept(1);
            yield return FdHold(GridBuild.Piece.Slab);
            int builds0 = g.Slabs.Count;
            yield return FdClick(null, default, p0);
            var s = g.Slabs.Count > builds0 ? g.Slabs[g.Slabs.Count - 1] : null;
            Say(s != null && s.Found && g.BlockOn(s, Vector2Int.zero), $"the first block is set; he read '{g.LastLine}'");
            if (s == null) yield break;
            Say(inv.CountOf("cobble") == 0 && FbCount(inv, "cobble", true) == 0, $"the block took both stones, the bar's and the pack's: {inv.CountOf("cobble")} left; the bar: {FbBar(inv)}");
            var top = g.CellWorld(s, Vector2.zero); top.y = g.BaseY(s, Vector2Int.zero, g.Foot(s, Vector2Int.zero)) + 0.02f;
            yield return FdClick(s, Vector2.zero, top, true);
            Say(!g.Slabs.Contains(s), $"right mouse on the block takes it up; he read '{g.LastLine}'");
            int barStones = FbCount(inv, "cobble", true), packStones = FbCount(inv, "cobble", false);
            Say(packStones == 2 && barStones == 0, $"the 2 stones came back to the pack first: {packStones} in the pack, {barStones} on the bar; the bar before {bar0}, now {FbBar(inv)}");

            // ---- part 2: a storage box on a block and on a floor ----
            var boxes = StorageBoxes.I;
            Say(boxes != null, "the storage boxes are in the world (gear.storage_box)");
            if (boxes == null) yield break;
            for (int i = 0; i < 12; i++) inv.Add("cobble", "cobble");
            var p1 = Ground(he + new Vector3(-3f, 0f, 3f));
            O.Move.Place(Ground(p1 - new Vector3(2.6f, 0f, 0f)), 90f); yield return Kept(1);
            yield return FdHold(GridBuild.Piece.Slab);
            builds0 = g.Slabs.Count;
            yield return FdClick(null, default, p1);
            var sb = g.Slabs.Count > builds0 ? g.Slabs[g.Slabs.Count - 1] : null;
            Say(sb != null && sb.Found, $"a block for the box is set; he read '{g.LastLine}'");
            if (sb == null) yield break;
            var kf = new Vector2Int(2, 0); var fm = g.CellWorld(sb, kf);
            var floor = FbFloor(g, sb, kf, out var fWall, out string fWhy); fdForced++;
            Say(floor, floor ? "a floor on a wall piece two squares from the block (FORCED: set by the check)" : $"a floor on a wall piece: refused '{fWhy}'");
            if (!floor) yield break;
            float fTop = floor.Col ? floor.Col.bounds.max.y : floor.transform.position.y;
            Log($"   FORCED: its top {fTop - FdH(fm.x, fm.z):0.00} m over the snow");
            yield return Frames(3);
            var blockTop = sb.Cells[Vector2Int.zero].Block.position;
            var floorTop = new Vector3(fm.x, floor.Col ? floor.Col.bounds.max.y : fTop, fm.z);
            O.Move.Place(Ground(p1 + new Vector3(0f, 0f, -4f)), 0f); yield return Kept(0.5);
            foreach (var old in new[] { true, false })
            {
                StorageBoxes.GateOldSettle = old;
                var b1 = boxes.Build(blockTop, 0f); var b2 = boxes.Build(floorTop, 0f);
                Say(b1 != null && b2 != null, $"{(old ? "today's rule" : "the mend")}: a box set on the block (snow {blockTop.y - FdH(blockTop.x, blockTop.z):0.00} m under it) and one on the floor (snow {floorTop.y - FdH(floorTop.x, floorTop.z):0.00} m under it)");
                if (b1 == null || b2 == null) yield break;
                float y1 = b1.At.y, y2 = b2.At.y;
                yield return Kept(10);
                float d1 = y1 - b1.At.y, d2 = y2 - b2.At.y;
                if (old) Log($"   today's rule (StorageBox.cs before the mend): in 10 s the box on the block went down {d1:0.00} m, the one on the floor {d2:0.00} m{(d1 > 0.05f && d2 > 0.05f ? ": the reading was right, both sank" : ": the reading does not hold here")}");
                else
                {
                    Say(Mathf.Abs(d1) < 0.01f, $"the mend: the box on the block stayed in 10 s (moved {d1:0.000} m)");
                    Say(Mathf.Abs(d2) < 0.01f, $"the mend: the box on the floor stayed in 10 s (moved {d2:0.000} m)");
                    Say(floor, "the floor still stands after 10 s"); FbGone(sb, floor, fWall); fdForced++;
                    Log("   FORCED: the floor and its wall taken away by the check (as the hammer's right mouse takes them)");
                    yield return Kept(2.5);
                    float snow = FdH(b2.At.x, b2.At.z);
                    Say(Mathf.Abs(b2.At.y - snow) < 0.03f, $"the floor gone, its box came down to the snow ({b2.At.y - snow:0.00} m over it)");
                    Say(Mathf.Abs(y1 - b1.At.y) < 0.01f, $"the box on the block still stands on it ({y1 - b1.At.y:0.000} m)");
                }
                foreach (var b in new[] { b1, b2 }) { boxes.All.Remove(b); Object.Destroy(b.Root.gameObject); } yield return Frames(3);
            }
            StorageBoxes.GateOldSettle = false;

            // ---- part 3: a thing dropped on a floor, on a block and in the hull lands on it, and is taken back ----
            var kd = new Vector2Int(0, 2); var dm = g.CellWorld(sb, kd);
            var floor2 = FbFloor(g, sb, kd, out _, out string f2Why); fdForced++; yield return Frames(3);
            Say(floor2, floor2 ? "a second floor on a wall piece (FORCED)" : $"a second floor on a wall piece: refused '{f2Why}'");
            if (!floor2) yield break; float dTop = floor2.transform.position.y;
            float f2 = floor2.Col ? floor2.Col.bounds.max.y : dTop;
            Log($"   FORCED: a second floor laid by the check, its top {f2 - FdH(dm.x, dm.z):0.00} m over the snow");
            var ke = new Vector2Int(0, 3); var em = g.CellWorld(sb, ke); var floor3 = FbFloor(g, sb, ke, out _, out string f3Why); fdForced++; yield return Frames(3);
            Say(floor3, floor3 ? "a third floor beside it, 1 m on (FORCED): he stands on the one and drops onto the other" : $"a third floor: refused '{f3Why}'");
            // he stands on the second floor 0.25 m in from its edge, so the drop spot 1 m on lies 0.75 m past that edge: over the third floor, or the snow
            var fdir = new Vector3(em.x - dm.x, 0f, em.z - dm.z).normalized; float half = floor2.Col ? Mathf.Abs(Vector3.Dot(floor2.Col.bounds.extents, new Vector3(Mathf.Abs(fdir.x), 0f, Mathf.Abs(fdir.z)))) : 0.5f;
            Log($"   the second floor is {2f * half:0.00} m across that way, the third lies {Vector3.Distance(new Vector3(dm.x, 0f, dm.z), new Vector3(em.x, 0f, em.z)):0.00} m on");
            var sOn = new Vector3(dm.x, f2, dm.z) + fdir * (half - 0.25f); var sOff = new Vector3(dm.x, f2, dm.z) - fdir * (half - 0.25f);
            if (floor3) yield return FbDrop("on the floor", sOn, sOn + fdir, true);
            yield return FbDrop("over the floor's edge", sOff, sOff - fdir, true);
            var bt = sb.Cells[Vector2Int.zero].Block.position;
            yield return FbDrop("from the block over its edge", bt);
            var patrol = Object.FindAnyObjectByType<GE.Survival.CrashWatch.CrashWatchPatrol>();
            var over = GE.Survival.FireScene.WoodFireRig.FloorOver;
            if (patrol && over != null && patrol.RifleAt != Vector3.zero)
            {
                // JOINT-16 (c1, c2, d1: in the hull F did nothing to the bundle): while the rifle lies within its reach of him (1.6 m, flat), the
                // rifle owns F (CrashWatchPatrol's claim), as it should; the drop is now made 1 m past that reach, on the hull's floor
                var hp = patrol.RifleAt; float away = GE.Survival.CrashWatch.CrashWatchPatrol.RifleReachM + 1f; for (int a = 0; a < 8; a++) { var q = patrol.RifleAt + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward * away; if (over(q.x, q.z) > FdH(q.x, q.z) + 0.1f) { hp = q; Log($"   the hull drop {away:0.0} m from the rifle's place, at {a * 45} deg"); break; } }
                float ht = over(hp.x, hp.z);
                if (ht > FdH(hp.x, hp.z)) yield return FbDrop("in the hull", new Vector3(hp.x, ht, hp.z));
                else Log($"   NO hull part: the hull's floor at the rifle's place is not over the snow ({ht - FdH(hp.x, hp.z):0.00} m)");
                // LOOK-AT-1 (look.aim_outline on): F takes what is outlined, so a bundle he looks at 1 m from the lying rifle is his to take
                if (GE.Survival.Core.FPick.On) { var lp = hp; for (int a = 0; a < 8; a++) { var q = patrol.RifleAt + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward * 1f; if (over(q.x, q.z) > FdH(q.x, q.z) + 0.1f) { lp = q; break; } }
                    if (lp != hp) yield return FbDrop("in the hull, 1 m from the lying rifle, the bundle outlined", new Vector3(lp.x, over(lp.x, lp.z), lp.z)); else Log("   NO outlined hull part: no hull floor 1 m from the rifle"); }
            }
            else Log($"   NO hull part: patrol {(bool)patrol}, the hull's floor rule {over != null}");

            Say(errors.Count == err0, errors.Count == err0 ? "no new error" : $"new errors: {errors[err0]}");
            Log($"   forced steps: {fdForced}");
        }
    }
}
