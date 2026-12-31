using System.Collections;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.BuildPlay;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-1 step 1 (switch grid.frame): the build grid with the switch off and on, side by side on Survival_GridPlay.
    // GridFrameGate runs without a window. It sets the pieces through GridBuild's own calls (not by aim: the aim is the
    // old gates' part), so what is shown here is the rule: where a piece stands, what holds it, what it costs.
    //   A (switch off): a build of today: every square on its own ground, levels of 1 m.
    //   B (switch on): a frame build: one level for the build, levels counted in half metres, values from Tables/pieces.csv.
    //   C (switch on): the same build with the ground 1 m over and 1 m under its level 0 (the level is moved, not the land).
    //   D (switch off again): a new build is a build of today; A and B keep what they were set as.
    public static partial class LoopTools
    {
        public static void GridFrameGate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            MakeGridPlay(); UnityEditor.SceneManagement.EditorSceneManager.OpenScene(GridPlayScenePath);
            jobs.Clear(); jobs.Push(GridFrameRun()); t0 = UnityEditor.EditorApplication.timeSinceStartup;
            UnityEditor.EditorApplication.update += Step;
            UnityEditor.EditorApplication.delayCall += () => UnityEditor.EditorApplication.isPlaying = true;
        }
        static void FrameSwitchSet(bool on)
        {
            var h = SheetRows.switches.Find(x => x.Name == "grid.frame");
            if (h == null) { Check(false, "the switch grid.frame is in the list"); return; }
            h.Set(SheetRows.StaticSwitch.One, on ? 1f : 0f);
        }

        static IEnumerator GridFrameRun()
        {
            PadSnowStart();
            float t = Time.time; LoopGun gun = null; GridBuild g = null; BuildPlayRules bp = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (bp = Object.FindAnyObjectByType<BuildPlayRules>()) == null || bp.Relaid < 3 || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null) && Time.time - t < 60f) yield return null;
            if (g == null || gun == null) { Check(false, "the grid pad did not come up"); Done(); yield break; }
            var o = O; var pl = o.Valley.Player; gun.SetRush(false);
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            Vector3 On(float x, float z) => new Vector3(x, o.Valley.Ground.SurfaceHeight(x, z), z);
            pl.Place(On(0f, -30f) + Vector3.up * 0.2f, 0f); yield return Frames(4); // away from every square used below
            var K = new Vector2Int(1, 0); var K2 = new Vector2Int(2, 0); var K3 = new Vector2Int(3, 0);
            bool Near(float a, float b) => Mathf.Abs(a - b) < 0.002f;

            // ===== A. the switch off: a build of today =====
            Check(!GridBuild.FrameOn, "A: the switch grid.frame is off as the scene starts");
            var A = g.SetSlab(On(-12f, -12f), 0f, g.slabR);
            float gA = A.Cells[K].At.y;
            var a0 = g.SetWall(A, K, 0); var a1 = g.SetWall(A, K, 1);
            Check(!A.Frame && Near(a0.transform.position.y, gA - 0.03f) && Near(a1.transform.position.y, gA - 0.03f + 1f) && a0.Level == 0 && a1.Level == 1,
                $"A: off: a piece stands on its own square's ground ({a0.transform.position.y - gA:0.000} m), the next 1 m up, levels 0 and 1");
            Check(a0.MaxHp == g.wallHp && g.CostOf(GridBuild.Piece.Wall) == g.wallSticks && g.CostOf(GridBuild.Piece.Floor) == g.floorSticks && g.CostOf(GridBuild.Piece.Stair) == g.stairSticks && g.PayOf(GridBuild.Piece.Wall) == "stick",
                $"A: off: health {a0.MaxHp} and costs {g.CostOf(GridBuild.Piece.Wall)} / {g.CostOf(GridBuild.Piece.Floor)} / {g.CostOf(GridBuild.Piece.Stair)} sticks from the component, as today");
            var af = g.SetFloor(A, K, 2, g.BaseY(A, K, 2)); yield return null;
            Check(af.Dist == 0 && Near(af.TopY, gA - 0.03f + 2f) && g.Hanging(A) == 0 && g.PiecesHigh(a0.transform.position, out _) == 2 && a0.RowId == "" && !a0.Grounded,
                $"A: off: a floor on the stack's top at {af.TopY - gA:0.00} m, held; the swarm's height here {g.PiecesHigh(a0.transform.position, out _)}");

            // ===== B. the switch on: a frame build =====
            FrameSwitchSet(true);
            Check(GridBuild.FrameOn, "B: the switch grid.frame is on");
            var rows = TableReader.Get("pieces");
            Check(rows != null && rows["wall"] != null && rows["floor"] != null && rows["stair"] != null, "B: Tables/pieces.csv is read and has the rows wall, floor, stair");
            if (rows == null) { FrameSwitchSet(false); Done(); yield break; }
            var B = g.SetSlab(On(12f, -12f), 0f, g.slabR);
            var c0 = B.Cells[Vector2Int.zero];
            Check(B.Frame && Near(B.Level0, c0.Lo + c0.Spread - 0.03f), $"B: on: the first piece fixes level 0 at the highest ground under its square, sunk 3 cm ({B.Level0:0.000})");
            int foot = g.Foot(B, K);
            Check(foot == 0 && g.PieceOk(B, K, 0, out _), $"B: on flat ground a square's foot is level 0 (foot {foot})");
            var b0 = g.SetWall(B, K, 0);
            Check(Near(b0.transform.position.y, B.Level0) && b0.Grounded && b0.Level == 0 && b0.High == 2 && b0.RowId == "wall" && b0.MaxHp == rows["wall"].Number("health"),
                $"B: on: the piece stands on the build's level ({b0.transform.position.y - B.Level0:0.000} m off it), is 2 half-metre steps high, health {b0.MaxHp} from the sheet");
            bool half = g.PieceOk(B, K, 1, out string whyHalf); bool top = g.PieceOk(B, K, 2, out _);
            Check(!half && top, $"B: on: the next piece goes 2 steps up (level 2), not 1 ('{whyHalf}')");
            var b1 = g.SetWall(B, K, 2);
            Check(Near(b1.transform.position.y, B.Level0 + 1f) && !b1.Grounded && g.Hanging(B) == 0, $"B: on: it stands 1 m over level 0 and is held ({g.Hanging(B)} hanging)");
            Check(g.PiecesHigh(b0.transform.position, out var topB) == 2 && (Object)topB == b1, $"B: on: the swarm's height here is still counted in pieces: {g.PiecesHigh(b0.transform.position, out _)}");
            bool f3 = g.FloorOk(B, K, 3, g.BaseY(B, K, 3), out _); bool f4 = g.FloorOk(B, K, 4, g.BaseY(B, K, 4), out string whyF);
            Check(!f3 && f4, $"B: on: a floor goes on the wall top at level 4 (2 m), not at 3 ('{whyF}')");
            var bf = g.SetFloor(B, K, 4, g.BaseY(B, K, 4)); var bf2 = g.SetFloor(B, K2, 4, g.BaseY(B, K2, 4)); yield return null;
            Check(bf.Dist == 0 && bf2.Dist == 1 && Near(bf.TopY, B.Level0 + 2f) && b1.Capped && bf.RowId == "floor", $"B: on: the floor's top {bf.TopY - B.Level0:0.00} m over level 0, on the wall top; the unit beside it 1 away");
            Check(!g.CanTake(b0, out string whyTake), $"B: on: the lower piece is not taken from under the upper one ('{whyTake}')");
            Check(g.StairOk(B, K3, 0, out _), "B: on: a stair goes on the ground");
            var bs = g.SetWall(B, K3, 0, 0);
            Check(bs.Stair && bs.RowId == "stair" && bs.Grounded && Near(bs.transform.position.y, B.Level0), "B: on: the stair stands on the build's level");
            Check(g.CostOf(GridBuild.Piece.Wall) == rows["wall"].Whole("cost") && g.CostOf(GridBuild.Piece.Floor) == rows["floor"].Whole("cost") && g.CostOf(GridBuild.Piece.Stair) == rows["stair"].Whole("cost") && g.PayOf(GridBuild.Piece.Wall) == rows["wall"].Text("pay") && g.CostOf(GridBuild.Piece.Slab) == g.slabStones,
                $"B: on: costs from the sheet: wall {g.CostOf(GridBuild.Piece.Wall)}, floor {g.CostOf(GridBuild.Piece.Floor)}, stair {g.CostOf(GridBuild.Piece.Stair)} {g.PayOf(GridBuild.Piece.Wall)}s; the slab still {g.CostOf(GridBuild.Piece.Slab)} stones");
            // a broken lower piece: the upper one drops, as today
            b0.Damage(b0.MaxHp * 10f); yield return Frames(3);
            Check(!b1.Blocking, "B: on: the lower piece broken, the upper one drops (no hold)");
            // A is still a build of today while the switch is on
            var a2 = g.SetWall(A, K2, 0);
            Check(!A.Frame && a2.Level == 0 && Near(a2.transform.position.y, A.Cells[K2].At.y - 0.03f) && a2.RowId == "", "B: on: the build set before the switch keeps today's rules (its own ground, no row)");

            // ===== C. the ground over and under the build's level =====
            var C = g.SetSlab(On(12f, 4f), 0f, g.slabR);
            float real0 = C.Level0;
            C.Level0 = real0 - 1f; // as if the first piece stood 1 m downhill of this square
            int footUp = g.Foot(C, K); bool sunk = g.PieceOk(C, K, 0, out string whySunk); bool onIt = g.PieceOk(C, K, footUp, out _);
            Check(footUp == 2 && !sunk && onIt, $"C: the ground 1 m over level 0: the square's foot is level {footUp}; level 0 is refused ('{whySunk}')");
            var cu = g.SetWall(C, K, footUp);
            Check(cu.Grounded && Near(cu.transform.position.y, C.Level0 + 1f) && g.Hanging(C) == 0 && g.PiecesHigh(cu.transform.position, out _) == 1, $"C: uphill the piece stands one level up, on the ground, held; '{g.LastLine}'");
            C.Level0 = real0 + 1f; // as if the first piece stood 1 m uphill of this square
            int footDown = g.Foot(C, K2); bool low = g.PieceOk(C, K2, footDown, out string whyLow);
            Check(footDown == -2 && !low && whyLow.Contains("under the build's level"), $"C: the ground 1 m under level 0: nothing stands on it yet ('{whyLow}')");
            // ===== step 4: columns, with the ground still 1 m under level 0 at K2 =====
            {
                var P1 = GridBuild.Piece.Column; var P2 = GridBuild.Piece.ColumnTall; int w0 = C.Walls.Count; float snowC = real0 + 1f - 1f - g.EarthLo(C, K2);
                C.Level0 = g.EarthLo(C, K2) + 1f; // the earth, not the snow's top, exactly 1 m under level 0
                bool c1 = g.ColumnOk(C, K2, P1, out int lvc1, out _, out string whyC1); bool c2 = g.ColumnOk(C, K2, P2, out int lvc2, out float sinkC, out string whyC2);
                Check(!c1 && lvc1 == -2 && whyC1.Contains("too short") && c2 && lvc2 == 0 && sinkC >= 0f && sinkC < 1f, $"K: the ground 1 m under level 0: the 1 m column is too short ('{whyC1}'), the 2 m column fits with its top on level 1 (sink {sinkC:0.00} m; the snow lies {snowC:0.00} m deep on the earth there) '{whyC2}'");
                var col = g.SetColumn(C, K2, P2); yield return Frames(2);
                float earthC = g.EarthLo(C, K2);
                Check(col && col.Column && col.Grounded && col.High == 4 && col.Down == 2 && Near(col.Top.y, C.Level0 + 1f) && col.Bounds.min.y <= earthC + 0.02f && col.Bounds.size.y < 3.05f && g.Hanging(C) == 0 && g.PieceAt(C, K2, 0) == col && C.Walls.Count == w0 + 1,
                    $"K: it stands: top at level 0 + 1 m ({(col ? col.Top.y - C.Level0 : 0f):0.00}), its foot at the earth or under it ({(col ? col.Bounds.min.y - earthC : 0f):0.00} m), {(col ? col.Bounds.size.y : 0f):0.00} m long with its sink, held; '{g.LastLine}'");
                Check(col && col.MaxHp == 240f && g.CostOf(P2) == 2 && g.PayOf(P2) == "log" && g.CostOf(P1) == 1 && g.PieceOf(col) == P2, $"K: its row: {(col ? col.MaxHp : 0f):0} health, {g.CostOf(P2)} {g.PayOf(P2)}s (the 1 m column: {g.CostOf(P1)})");
                bool again = g.ColumnOk(C, K2, P2, out _, out _, out string whyAgain); bool wallIn = g.PieceOk(C, K2, 0, out string whyIn);
                Check(!again && !wallIn, $"K: nothing more goes into its square ('{whyAgain}'; a wall: '{whyIn}')");
                bool fOk = g.FloorOk(C, K2, 2, g.BaseY(C, K2, 2), out string whyFl); var cf = fOk ? g.SetFloor(C, K2, 2, g.BaseY(C, K2, 2)) : null; yield return Frames(3);
                Check(fOk && cf && cf.Standing && cf.Dist == 0 && col.Capped, $"K: its top holds a floor (dist {(cf ? cf.Dist : -1)}, the column capped: {col && col.Capped}) '{whyFl}'");
                var sv = g.Capture(Vector3.zero); int k4 = 0; for (int q = 3; q + 8 < sv.Length;) { int n = Mathf.RoundToInt(sv[q + 7]); q += 8; for (int i = 0; i < n; i++, q += 10) if (Mathf.RoundToInt(sv[q]) == 4 && Near(sv[q + 6], 2f) && Near(sv[q + 7], col.Sink)) k4++; }
                Check(k4 == 1, $"K: the save holds it with its length and its sink ({k4} column of 2 m, sink {col.Sink:0.00})");
                int wp1 = W.W.Pieces.Count; int tb0 = g.TakenBack, tl0 = g.TakenLost; bool fullHp = Near(col.Hp, col.MaxHp); col.Damage(col.MaxHp * 0.6f); int back = g.BackOf(col); g.GiveBack(col); yield return Frames(2);
                Check(fullHp && back == 1 && W.W.Pieces.Count == wp1 + 1 && g.LogsLaidBack == 1, $"K: set at full health ({fullHp}); taken down at four tenths of its health it gives {back} of 2 logs, laid on the ground ({W.W.Pieces.Count - wp1} more wood piece)");
                if (cf) { C.Floors.Remove(cf); Object.Destroy(cf.gameObject); } C.Walls.Remove(col); Object.Destroy(col.gameObject); W.W.Pieces.RemoveAt(W.W.Pieces.Count - 1); g.TakenBack = tb0; g.TakenLost = tl0; C.Level0 = real0 + 1f; yield return Frames(2);
            }
            C.Level0 = real0;

            // ===== C2. step 3: the hammer (the switch still on) =====
            var bag = g.GetComponent<LoopInventory>(); var pack = bag.Inv; var none = GridBuild.Piece.None;
            Check(g.Hammers == 0 && g.Holding == none && !g.HammerInHand, "H: on: no hammer yet, no build mode");
            int hs0 = pack.CountOf("stick"), hc0 = pack.CountOf("cobble");
            GridBuild.GateB = true; yield return Frames(3);
            Check(g.HammersMade == 1 && g.Hammers == 1 && pack.CountOf("stick") == hs0 - 1 && pack.CountOf("cobble") == hc0 - 1 && g.Holding == none, $"H: on: B with no hammer makes one from its recipe row (1 stick, 1 rock taken: sticks {hs0} -> {pack.CountOf("stick")}, rocks {hc0} -> {pack.CountOf("cobble")}); not yet in the hand, so no build mode ('{g.LastLine}')");
            int hslot = -1; for (int i = 0; i < pack.Slots.Length; i++) if (!pack.Slots[i].Empty && pack.Slots[i].Id == GridBuild.HammerId) hslot = i;
            Check(hslot >= 0 && hslot < pack.BarSlots, $"H: on: the hammer lies on the bar (place {hslot + 1})");
            if (hslot >= 0)
            {
                bag.Select(hslot); yield return Frames(3);
                Check(g.HammerInHand && g.Holding != none, $"H: on: the hammer in the hand is build mode (holding {g.Holding}; '{g.LastLine}')");
                var held0 = g.Holding; GridBuild.GateNext = true; yield return Frames(3); var held1 = g.Holding; GridBuild.GatePrev = true; yield return Frames(3);
                Check(held1 != held0 && held1 != none && g.Holding == held0, $"H: on: the wheel walks the pieces ({held0} -> {held1} -> {g.Holding})");
                GridBuild.GateB = true; yield return Frames(3);
                Check(g.HammersMade == 1 && g.Holding == held0, "H: on: B with the hammer in the hand makes no second one and changes no piece");
                var HS = g.SetSlab(On(12f, -8f), 0f, g.slabR); var hw = g.SetWall(HS, K, 0); int hcost = g.CostOf(GridBuild.Piece.Wall); float add = HammerSettings.Live.mendHp;
                hw.Damage(hw.MaxHp * 0.5f); yield return Frames(2);
                Check(Near(hw.Hp, hw.MaxHp * 0.5f) && g.BackOf(hw) == GE.Survival.Frame.HammerRule.Back(hcost, hw.Hp, hw.MaxHp) && g.BackOf(hw) < hcost, $"H: on: a piece at {hw.Hp:0} of {hw.MaxHp:0} holds {g.BackOf(hw)} of its {hcost}");
                int st = pack.CountOf("stick"), held = g.BackOf(hw), hits = 0, paidAll = 0;
                while (hw.Hp < hw.MaxHp && hits < 40) { float before = hw.Hp; int s0 = pack.CountOf("stick"); if (!g.MendHit(hw)) break; hits++; paidAll += s0 - pack.CountOf("stick"); if (hw.Hp > before + add + 0.01f) break; }
                Check(Near(hw.Hp, hw.MaxHp) && paidAll == hcost - held && st - pack.CountOf("stick") == paidAll && g.MendPaid == paidAll, $"H: on: mended to full in {hits} hits of {add:0}; it took {paidAll} stick(s), what the piece no longer held ({hcost} - {held}); '{g.LastMend}'");
                hw.Damage(hw.MaxHp * 0.8f); yield return Frames(2); int back = g.BackOf(hw); st = pack.CountOf("stick");
                g.GiveBack(hw); HS.Walls.Remove(hw); Object.Destroy(hw.gameObject); yield return Frames(2);
                Check(back >= 1 && back < hcost && pack.CountOf("stick") == st + back && g.TakenBack == back && g.TakenLost == hcost - back, $"H: on: taken down damaged: {back} of {hcost} sticks back, {g.TakenLost} lost ('{g.LastMend}')");
                // ---- step 3, second part: the menu, F, the health line, paying from near ----
                string Col(string f) => string.Join(",", g.MenuColumn(f));
                Check(Col("frame") == "Slab,Column,ColumnTall,BigSlab" && Col("walls") == "Wall,Stair" && Col("floors") == "Floor" && Col("camp") == "Box", $"H2: the menu's four columns: frame [{Col("frame")}], walls [{Col("walls")}], floors [{Col("floors")}], camp [{Col("camp")}]");
                var mh = g.Holding; int ref0 = g.Refused, pl0 = g.Placed;
                g.OpenMenu(); GridBuild.GateLeft = true; GridBuild.GateNext = true; yield return Frames(3);
                Check(g.MenuOpen && g.Holding == mh && g.Refused == ref0 && g.Placed == pl0, "H2: with the menu up nothing is set and the wheel walks no piece");
                bool picked = g.MenuPick(GridBuild.Piece.Floor); yield return Frames(2);
                Check(picked && !g.MenuOpen && g.Holding == GridBuild.Piece.Floor && g.MenuPicks == 1, $"H2: a pick in the menu is the piece in the hammer ({g.Holding}; '{g.LastLine}')");
                g.OpenMenu(); yield return Frames(2); bag.Select(hslot); yield return Frames(3);
                Check(!g.MenuOpen && g.Holding == none, "H2: the hammer out of the hand closes the menu");
                bag.Select(hslot); yield return Frames(3);
                var hw2 = g.SetWall(HS, K, 0); yield return Frames(2); GridBuild.GateAim = hw2; yield return Frames(2);
                Check(g.FHooked && LoopInventory.FClaimed != null && !g.MendClaims && !g.HealthLineOf(hw2).Contains("mend") && g.HealthLine == g.HealthLineOf(hw2), $"H2: a whole piece under the crosshair: nothing to mend, F stays the pack's ('{g.HealthLine}')");
                hw2.Damage(hw2.MaxHp * 0.5f); yield return Frames(2);
                Check(g.MendClaims && LoopInventory.FClaimed() && g.HealthLine.Contains($"{hw2.Hp:0} of {hw2.MaxHp:0} health, holds {g.BackOf(hw2)} of {hcost}") && g.HealthLine.Contains("hold F: mend"), $"H2: a damaged piece under the crosshair: F is the hammer's, the pack is told so ('{g.HealthLine}')");
                int mh0 = g.MendHits; float hp0 = hw2.Hp; GridBuild.GateMend = true; yield return Seconds(HammerSettings.Live.mendS * 2.6f); GridBuild.GateMend = false; yield return Frames(2);
                int st1 = hw2.Hp < hw2.MaxHp * 0.4f ? 2 : hw2.Hp < hw2.MaxHp * 0.7f ? 1 : 0; Check(g.MendHits >= mh0 + 2 && hw2.Hp > hp0 + add && hw2.Stage == st1, $"H2: F held on it for {HammerSettings.Live.mendS * 2.6f:0.0} s mends it hit by hit ({g.MendHits - mh0} hits, {hp0:0} -> {hw2.Hp:0}), and its look follows (stage {hw2.Stage}, by its health {st1})");
                if (FPick.On)
                {
                    // LOOK-AT-1: the real key, not the gate's hold. The piece is still under the crosshair by GateAim
                    hw2.Damage(hw2.MaxHp * 0.3f); bool lockWas = GridBuild.GateLocked; GridBuild.GateLocked = true; yield return Frames(3);
                    bool outlined = ReferenceEquals(FPick.What, hw2); int mh1 = g.MendHits; float hp1 = hw2.Hp;
                    bool keysWere = GateInput.On; GateInput.Begin(); GateInput.Hold(UnityEngine.InputSystem.Key.F, true); float fEnd = Time.time + HammerSettings.Live.mendS * 1.6f;
                    while (Time.time < fEnd) { GateInput.Tick(); yield return null; }
                    GateInput.Hold(UnityEngine.InputSystem.Key.F, false); GateInput.Tick(); yield return Frames(3); if (!keysWere) GateInput.End(); GridBuild.GateLocked = lockWas;
                    Check(outlined && g.MendHits > mh1 && hw2.Hp > hp1, $"H2 look: with look.aim_outline on the damaged piece is the arbiter's pick ({outlined}; it has '{FPick.What}') and the real F held on it mends it ({g.MendHits - mh1} hits, {hp1:0} -> {hw2.Hp:0})");
                }
                GridBuild.GateAim = null; HS.Walls.Remove(hw2); Object.Destroy(hw2.gameObject); yield return Frames(2);
                g.NearForget(); int n0 = g.NearCount("stick"); var mp = pl.transform.position; var laid = new System.Collections.Generic.List<GE.Survival.Fire.WoodPiece>();
                for (int i = 0; i < 5; i++)
                {
                    var a = new Vector3(mp.x + (i < 4 ? 2f : 9f), mp.y + 0.06f, mp.z + i * 0.3f); // at his feet' height: the pad is level here (On gave no height at this spot)
                    var q = W.W.MakeOf("stick", 3f, 0.9f, 0f, a - Vector3.forward * 0.45f, a + Vector3.forward * 0.45f); W.W.Pieces.Add(q); laid.Add(q); // lying where it was made, with no body: the rig's rest rule reads no snow height at this far spot of the pad
                }
                yield return Frames(3); g.NearForget();
                Check(g.NearCount("stick") == n0 + 4, $"H2: 4 sticks laid 2 m from him count, the one at 9 m does not (near {n0} -> {g.NearCount("stick")}; grid.near_m {HammerSettings.Live.nearM:0}; he stands at height {mp.y:0.00}, the ground 2 m beside him reads {On(mp.x + 2f, mp.z).y:0.00})");
                var keptS = new System.Collections.Generic.List<object>(); while (pack.CountOf("stick") > 0) keptS.Add(bag.TakeOne("stick"));
                yield return Frames(3); g.NearForget(); int nearS = g.NearCount("stick");
                Check(g.HammerInHand && g.HaveOf("stick") == nearS && nearS >= 4 && g.PayOf(g.Holding) == "stick" && g.NearMarked == g.CostOf(g.Holding), $"H2: the pack empty of sticks: he has what lies near ({nearS}); {g.NearMarked} marked for the {g.Holding} ('{g.PayLine(g.Holding)}')");
                int pn0 = g.PaidNear, wp0 = W.W.Pieces.Count; var tookN = g.PayNow(GridBuild.Piece.Wall); g.NearForget();
                Check(tookN != null && tookN.Count == hcost && !tookN.Contains(null) && g.PaidNear == pn0 + hcost && g.NearCount("stick") == nearS - hcost && W.W.Pieces.Count == wp0 - hcost, $"H2: a wall paid from the ground: {hcost} sticks taken from what lay near ({nearS} -> {g.NearCount("stick")})");
                pack.Add("stick", keptS[0]); pack.Add("stick", keptS[1]); g.NearForget(); pn0 = g.PaidNear; nearS = g.NearCount("stick");
                var tookM = g.PayNow(GridBuild.Piece.Wall); g.NearForget();
                Check(tookM != null && tookM.Count == hcost && !tookM.Contains(null) && pack.CountOf("stick") == 0 && g.PaidNear == pn0 + hcost - 2 && g.NearCount("stick") == nearS - (hcost - 2), $"H2: 2 sticks in the pack: those first, the missing {hcost - 2} from the ground (near {nearS} -> {g.NearCount("stick")})");
                Check(g.PayNow(GridBuild.Piece.Wall) == null, $"H2: nothing in the pack and {g.NearCount("stick")} near: a wall of {hcost} is not paid");
                for (int i = 2; i < keptS.Count; i++) pack.Add("stick", keptS[i]); foreach (var q in laid) W.W.Pieces.Remove(q); g.NearForget();
                yield return GridExtrasChecks(g, o); // the pieces of other files (GridExtrasCheck.cs)
                bag.Select(hslot); yield return Frames(3);
                Check(!g.HammerInHand && g.Holding == none && !g.MendClaims && g.NearMarked == 0, $"H: on: the hammer out of the hand ends build mode ('{g.LastLine}')");
            }

            // ===== D. the switch off again =====
            FrameSwitchSet(false);
            var D = g.SetSlab(On(-12f, 4f), 0f, g.slabR); var d0 = g.SetWall(D, K, 0);
            Check(!GridBuild.FrameOn && !D.Frame && Near(d0.transform.position.y, D.Cells[K].At.y - 0.03f) && g.CostOf(GridBuild.Piece.Wall) == g.wallSticks, "D: off again: a new build is a build of today");
            var b2 = g.SetWall(B, K2, 0);
            Check(B.Frame && b2.Grounded && Near(b2.transform.position.y, B.Level0), "D: off again: the frame build keeps its one level");
            Debug.Log("LOOPC GRIDFRAME heights: A wall " + (a0.transform.position.y - gA).ToString("0.000") + " over its ground; B level 0 " + B.Level0.ToString("0.000") + ", ground of its squares " + string.Join(" ", B.Cells.Values.Where(c => c.K.y == 0).OrderBy(c => c.K.x).Select(c => (c.At.y - B.Level0).ToString("0.000"))));
            PadSnowEnd(g);
            Done();
        }
    }
}
