using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // BEAM-1, the office's tip 52deb7a07 (the Lead 2 Jan 2027): a floor beside a bare beam, aimed at the empty place. On the slab and on blocks.
    // Near, from 4 m, from a floor at beam height; the look at the snow under the square; two beam levels over each other.
    // Same switches, same real and FORCED parts as HudBeamWalk.cs. FORCED here too: he is put on the floor he stands on; the upper level is
    // built by call, not by mouse.
    public static partial class HudGate
    {
        public static void BeamSide()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-liftStills");
            bwDir = i >= 0 && i + 1 < args.Length ? args[i + 1] : "";
            if (bwDir != "")
                Directory.CreateDirectory(bwDir);
            bool block = Array.IndexOf(args, "-beamBlock") >= 0;
            Begin(block ? "beam_side_block.txt" : "beam_side_slab.txt", RunBeamSide(block));
        }

        static int bsRight, bsNone, bsOther, bsAll;
        static readonly List<string> bsWords = new();

        static void BsNew()
        {
            bsRight = bsNone = bsOther = bsAll = 0;
            bsWords.Clear();
        }

        // he stands on the ground, or at a height over the slab (up), and looks at a point; what does the floor in his hand say
        static IEnumerator BsAim(Vector2 stand, Vector3 look, Vector2Int want, int level, float up = -1f)
        {
            var g = fdG;
            bsOff = false;
            if (up >= 0f)
                yield return BsUp(stand, look, up);
            else
                yield return BwGo(stand, look, 0.1f);
            bsAll++;
            if (!bsOff && g.AimOk && g.AimK == want && g.AimLevel == level)
                bsRight++;
            else if (g.AimOk)
            {
                bsOther++;
                bsWords.Add($"from ({stand.x:0.0}, {stand.y:0.0}) meant {want} level {level}, got {g.AimK} level {g.AimLevel}");
            }
            else
            {
                bsNone++;
                bsWords.Add($"from ({stand.x:0.0}, {stand.y:0.0}) meant {want}: '{g.AimWhy}'");
            }
        }

        static void BsTell(string what, bool must)
        {
            string s = $"{what}: right {bsRight} of {bsAll}, another square green {bsOther}, no square {bsNone}{(bsWords.Count > 0 ? "; " + string.Join("; ", bsWords) : "")}";
            if (must)
                Say(bsRight == bsAll && bsAll > 0, s);
            else
                Log("   COUNT " + s);
            BsNew();
        }

        // the crosshair on the top of a floor that lies on a beam: which of the two would the right mouse take (only the look, no click)
        static IEnumerator BsTake(string what, Vector2Int k, float top, float up, params Vector2[] stands)
        {
            yield return BwPick(GridBuild.Piece.Floor);
            int beam = 0;
            int beamMid = 0;
            int all = 0;
            int mid = 0;
            foreach (var st in stands)
                foreach (float x in new[] { -0.3f, -0.1f, 0.1f, 0.3f })
                    foreach (float y in new[] { -0.35f, 0f, 0.35f })
                    {
                        // the cross axis of the row is not known here: both are walked
                        var look = BwAt((Vector2)k + new Vector2(x, y), top);
                        if (up >= 0f)
                            yield return BsUp(st, look, up);
                        else
                            yield return BwGo(st, look, 0.1f);
                        bool takes = fdG.AimedBeam() != null;
                        all++;
                        if (takes)
                            beam++;
                        if (Mathf.Abs(x) < 0.15f && y == 0f)
                        {
                            mid++;
                            if (takes)
                                beamMid++;
                        }
                    }
            Log($"   COUNT {what}: the BEAM would go instead of the floor in {beam} of {all} looks; aimed at the floor's middle: {beamMid} of {mid}; the eye is {O.Valley.Camera.transform.position.y - bwS.Level0 - top:0.00} m over the floor's top{(bsWords.Count > 0 ? "; " + bsWords[0] : "")}");
            BsNew();
        }

        // put on a floor at that height over the slab; true when he stands on it
        static IEnumerator BsUp(Vector2 stand, Vector3 look, float up)
        {
            var at = BwAt(stand, up + 0.1f);
            var d = look - at;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Valley.Player.Teleport(at, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.7);
            yield return GateInput.LookAt(O.Valley.Camera, look, 0.1f, 200);
            yield return Frames(4);
            float off = O.Valley.Player.transform.position.y - at.y;
            bsOff = Mathf.Abs(off) > 0.4f;
            if (bsOff)
                bsWords.Add($"HE IS {off:0.0} m OFF THE FLOOR");
        }

        static bool bsOff;

        static Vector3 BsSnow(Vector2Int k) => Ground(fdG.CellWorld(bwS, (Vector2)k));

        static IEnumerator BsBuild(bool block, Vector3 site)
        {
            fdG.ClearBuilds();
            yield return Kept(1);
            yield return BwPlaceSlab(site, block ? GridBuild.Piece.Slab : GridBuild.Piece.BigSlab);
        }

        static IEnumerator RunBeamSide(bool block)
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            Say(g && fdBag && GridBuild.BeamOn && GridBuild.FoundOn == block, $"grid.beam {GridBuild.BeamOn}, grid.foundation {GridBuild.FoundOn} (wanted {block})");
            if (!g || !fdBag || !GridBuild.BeamOn || GridBuild.FoundOn != block)
                yield break;
            yield return ForestCalm();
            BwHook();
            GridBuild.GateLocked = true;
            FdStock();
            var inv = fdBag.Inv;
            if (inv.CountOf(GridBuild.HammerId) == 0)
                inv.AddToBar(GridBuild.HammerId, GridBuild.HammerId);
            int hs = Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
            if (inv.Selected != hs)
                yield return GateInput.Tap(GateInput.Digit(hs));
            yield return Kept(1);
            Say(g.HammerInHand, $"the hammer is in the hand (place {hs + 1})");

            // on the slab square (0, 0) is its own stone
            var o = block ? V2(0, 0) : V2(-1, -1);
            var hiAt = o + V2(4, 0);
            var site = BwSpots(7f, 1).First();
            if (!block)
            {
                bool found = false;
                foreach (var p in BwSpots(8f, 25))
                {
                    var t = g.SetSlab(p, 0f, g.bigSlabR);
                    yield return Frames(2);
                    found = new[] { o, hiAt }.All(k => g.ColumnOk(t, k, GridBuild.Piece.ColumnTall, out _, out _, out _));
                    g.ClearBuilds();
                    yield return Frames(2);
                    site = p;
                    if (found)
                        break;
                }
                Say(found, $"a level open place: ({site.x:0}, {site.z:0})");
            }

            foreach (int a in new[] { 0, 1 })
            {
                string name = a == 0 ? "row along x" : "row along z";
                Log($"--- {name}: a bare row of beams, 4 squares");
                yield return BsBuild(block, site);
                if (bwS == null)
                    yield break;
                // r along the row, q across it
                Vector2Int At(int r, int q) => o + (a == 0 ? V2(r, q) : V2(q, r));
                Vector2 Put(float r, float q) => (Vector2)o + (a == 0 ? new Vector2(r, q) : new Vector2(q, r));
                yield return BwColumn(o);
                float top = BwTop(o);
                int lv = BwCol(o).Level + 2;
                yield return BwFirst("beam 1", o, a, 1, true);
                yield return BwNext("beam 2", At(1, 0), a, 1, top, true);
                yield return BwPick(GridBuild.Piece.Floor);
                BsNew();
                foreach (int q in new[] { 1, -1 })
                    foreach (int r in new[] { 1, 2, 3 })
                        yield return BsAim(Put(r, q * 3f), BwAt(At(r, q), top), At(r, q), lv);
                BsTell($"{name}: the empty place beside the beam, he stands near, on that side", true);
                foreach (int q in new[] { 1, -1 })
                    foreach (int r in new[] { 1, 2, 3 })
                        yield return BsAim(Put(r, q * 5f), BwAt(At(r, q), top), At(r, q), lv);
                BsTell($"{name}: the same from 4 m", true);
                foreach (float q in new[] { 1.45f, 1.35f, 1.25f, 1.15f, 1.05f, 0.95f, 0.85f, 0.75f, 0.65f, 0.55f })
                    yield return BsAim(Put(2f, 5f), BwAt(Put(2f, q), top), At(2, 1), lv);
                BsTell($"{name}: from 4 m, ten points over the depth of the place, its near edge first", false);
                foreach (int q in new[] { 1, -1 })
                    foreach (int r in new[] { 1, 2, 3 })
                        yield return BsAim(Put(r, q * -2.2f), BwAt(At(r, q), top), At(r, q), lv);
                BsTell($"{name}: across the beam, he stands near, on the other side", false);
                foreach (int q in new[] { 1, -1 })
                    yield return BsAim(Put(6f, q * 1.2f), BwAt(At(2, q), top), At(2, q), lv);
                BsTell($"{name}: along the row, from past its end", false);
                foreach (int q in new[] { 1, -1 })
                    foreach (int r in new[] { 1, 2, 3 })
                        yield return BsAim(Put(r, q * 3f), BsSnow(At(r, q)), At(r, q), lv);
                BsTell($"{name}: at the SNOW under the place, he stands near, on that side", false);
                foreach (int q in new[] { 1, -1 })
                    foreach (int r in new[] { 1, 2, 3 })
                        yield return BsAim(Put(r, q * -2.2f), BsSnow(At(r, q)), At(r, q), lv);
                BsTell($"{name}: at the SNOW under the place, from the other side of the beam", false);
                foreach (int q in new[] { 1, -1 })
                    foreach (int r in new[] { 1, 3 })
                        yield return BsAim(Put(r, q * 5f), BsSnow(At(r, q * 3)), At(99, 99), lv);
                Log("   (the next count: no square is the right answer)");
                BsTell($"{name}: at the snow 3 squares from the beam", false);
                yield return BhWindow($"{name}: the place beside the beam, near", Put(2f, 3f), BwAt(At(2, 1), top), At(2, 1));
                yield return BhWindow($"{name}: the place beside the beam, 4 m", Put(2f, 5f), BwAt(At(2, 1), top), At(2, 1));

                Log($"--- {name}: he lays them");
                yield return BwSet("a floor beside the bare beam", GridBuild.Piece.Floor, At(2, 1), BwAt(At(2, 1), top), true, a == 0 ? "1_floor_beside_a_bare_beam" : "", -1, 9, Put(2f, 3f), Put(2.4f, 3.6f));
                yield return BwSet("one further out: refused", GridBuild.Piece.Floor, At(2, 2), BwAt(At(2, 2), top), false, "", -1, 9, Put(2f, 4.2f), Put(2.4f, 4.8f));
                yield return BwPick(GridBuild.Piece.Floor);
                yield return BsAim(Put(2f, 1f), BwAt(At(2, -1), top), At(2, -1), lv, top);
                yield return BsAim(Put(2f, 1f), BwAt(At(1, -1), top), At(1, -1), lv, top);
                yield return BsAim(Put(2f, 1f), BwAt(At(3, -1), top), At(3, -1), lv, top);
                yield return BsAim(Put(2f, 1f), BwAt(At(3, 1), top), At(3, 1), lv, top);
                BsTell($"{name}: from the floor he stands on, across the beam and beside him", true);
                if (a == 0)
                    yield return BwView("2_standing_on_the_floor");
                yield return BwSet("the other side too", GridBuild.Piece.Floor, At(2, -1), BwAt(At(2, -1), top), true, "", -1, 9, Put(2f, -3f), Put(2.4f, -3.6f));
                Log($"   the build: {BwCount()}");
                yield return BwFloorOn("a floor on the beam itself", At(2, 0), top, true);
                yield return BsTake($"{name}: right mouse on the floor that lies on the beam", At(2, 0), top, -1f, Put(2f, 3f), Put(2f, -3f), Put(1.2f, 4f), Put(2f, 5f));
                yield return BsTake($"{name}: the same, he stands on the floors", At(2, 0), top, top, Put(2f, 1.2f), Put(2f, -1.2f));
                Log($"   the build before the right mouse: {BwCount()}");
                yield return BsUp(Put(2f, 1.2f), BwAt(At(2, 0), top), top);
                yield return RightFor(0, 0.8);
                yield return Frames(4);
                Log($"   REAL CLICK: on the floors, right mouse held on the middle of the floor that lies on the beam: he reads '{g.LastLine}'; the build: {BwCount()}");
                if (a == 0)
                    yield return BwSee("3_floors_beside_a_bare_beam", Put(6f, -5f), 3f, Put(2f, 0f), 1.4f);
            }

            foreach (int storeys in new[] { 1, 2 })
            {
                string name = storeys == 1 ? "two levels 1 m apart" : "two levels 2 m apart, a storey";
                Log($"--- {name}, the upper row right over the lower");
                yield return BsBuild(block, site);
                if (bwS == null)
                    yield break;
                if (block)
                    foreach (int r in new[] { 2, 4 })
                        yield return BwStep($"a block at {o + V2(r, 0)}", o + V2(r, 0));
                var cl = g.SetColumn(bwS, o, block && storeys == 1 ? GridBuild.Piece.Column : GridBuild.Piece.ColumnTall);
                var ch = g.SetColumn(bwS, hiAt, GridBuild.Piece.ColumnTall);
                if (!cl || !ch)
                {
                    Say(false, $"the two columns ({g.LastLine})");
                    continue;
                }
                int lo = cl.Level + 2;
                int hi = ch.Level + 2;
                // wall pieces on the column until the upper row is that much higher
                for (int i = 0; i < 5 && hi < lo + 2 * storeys; i++)
                    if (g.SetWall(bwS, hiAt, hi) is GridWall w && w)
                        hi = w.Level + 2;
                Say(hi >= lo + 2 * storeys, $"the two supports: tops at level {lo} and {hi}");
                float yl = g.BaseY(bwS, o, lo) - bwS.Level0;
                float yh = g.BaseY(bwS, hiAt, hi) - bwS.Level0;
                foreach (var (k, d, lv) in new[] { (o, 1, lo), (o + V2(2, 0), 1, lo), (hiAt, -1, hi), (hiAt - V2(2, 0), -1, hi) })
                {
                    bool ok = g.BeamOk(bwS, k, 0, d, lv, out string why, k == o + V2(2, 0) && d == 1 ? 1 : 2);
                    if (ok)
                        g.SetBeam(bwS, k, 0, d, lv, k == o + V2(2, 0) && d == 1 ? 1 : 2);
                    Say(ok, $"a beam from {k}, level {lv}: {(ok ? "set" : why)}");
                }
                yield return Kept(1);
                Log($"   the lower top is {yl:0.0} m up, the upper {yh:0.0} m; his eye is {O.Valley.Camera.transform.position.y - bwS.Level0:0.0} m up");
                yield return BwPick(GridBuild.Piece.Floor);
                BsNew();
                foreach (bool snow in new[] { false, true })
                    foreach (bool up in new[] { false, true })
                    {
                        if (snow && up)
                            continue;
                        foreach (float off in new[] { 3f, 5f })
                        {
                            foreach (int q in new[] { 1, -1 })
                                foreach (int r in new[] { 1, 2 })
                                {
                                    var k = o + V2(r, q);
                                    yield return BsAim((Vector2)o + new Vector2(r, q * off), snow ? BsSnow(k) : BwAt(k, up ? yh : yl), k, up ? hi : lo);
                                }
                            BsTell($"{name}: he means the {(up ? "UPPER" : "LOWER")} level, {(snow ? "looks at the snow under it" : "looks at the place")}, {off - 1f:0} m off", false);
                        }
                    }
                yield return BwSee(storeys == 1 ? "4_two_levels_1m" : "4_two_levels_2m", (Vector2)o + new Vector2(7f, -6f), 3f, (Vector2)o + new Vector2(2f, 0f), 1.4f);
            }
            Log($"WORDS of the refusals: {string.Join("; ", bwWords.Select(x => $"{x.Value} x '{x.Key}'"))}");
            Say(errors.Count == err0, $"no error was logged during the walk ({errors.Count - err0}){(errors.Count > err0 ? ": " + errors[err0] : "")}");
        }
    }
}
