using System.Collections;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    /// <summary>JOINT-16 (the Lead 1 Jan): the foundation and the pack meet at the stones, and a storage box on a block or a floor stays up.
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
            for (int i = 0; i < 12; i++) inv.Add("cobble", null);
            var p1 = Ground(he + new Vector3(-3f, 0f, 3f));
            O.Move.Place(Ground(p1 - new Vector3(2.6f, 0f, 0f)), 90f); yield return Kept(1);
            yield return FdHold(GridBuild.Piece.Slab);
            builds0 = g.Slabs.Count;
            yield return FdClick(null, default, p1);
            var sb = g.Slabs.Count > builds0 ? g.Slabs[g.Slabs.Count - 1] : null;
            Say(sb != null && sb.Found, $"a block for the box is set; he read '{g.LastLine}'");
            if (sb == null) yield break;
            var kf = new Vector2Int(2, 0); var fm = g.CellWorld(sb, kf); float fTop = FdH(fm.x, fm.z) + 0.6f;
            var floor = g.SetFloor(sb, kf, 1, fTop); fdForced++;
            Log($"   FORCED: a floor laid by the check two squares from the block, its top {fTop - FdH(fm.x, fm.z):0.00} m over the snow");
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
                    sb.Floors.Remove(floor); Object.Destroy(floor.gameObject); fdForced++;
                    Log("   FORCED: the floor taken away by the check (as the hammer's right mouse takes it)");
                    yield return Kept(2.5);
                    float snow = FdH(b2.At.x, b2.At.z);
                    Say(Mathf.Abs(b2.At.y - snow) < 0.03f, $"the floor gone, its box came down to the snow ({b2.At.y - snow:0.00} m over it)");
                    Say(Mathf.Abs(y1 - b1.At.y) < 0.01f, $"the box on the block still stands on it ({y1 - b1.At.y:0.000} m)");
                }
                foreach (var b in new[] { b1, b2 }) { boxes.All.Remove(b); Object.Destroy(b.Root.gameObject); } yield return Frames(3);
            }
            StorageBoxes.GateOldSettle = false;
            Say(errors.Count == err0, errors.Count == err0 ? "no new error" : $"new errors: {errors[err0]}");
            Log($"   forced steps: {fdForced}");
        }
    }
}
