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
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // BEAM-1, the third home walk (the Lead 2 Jan 2027): the 1 m beam from both its ends, in all four ways a row can run; the hints for R and for
    // a floor; a save with a 1 m beam in the middle of a row. Same switches, same real and FORCED parts as HudBeamWalk.cs.
    // FORCED here too: each row stands in a build of its own, the one before is cleared away.
    public static partial class HudGate
    {
        public static void BeamOne()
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
            Begin(block ? "beam_one_block.txt" : "beam_one_slab.txt", RunBeamOne(block));
        }

        static string BoList() => string.Join(" ", fdG.BeamsOf(bwS).Select(b => $"{(b.Brace ? "brace" : b.Len + "m")}{b.K0}").OrderBy(x => x));

        static GridBeam BoAt(Vector2Int k, int a) => fdG.BeamsOf(bwS).FirstOrDefault(b => !b.Brace && b.A == a && (b.K0 == k || b.K1 == k));

        // one row: a beam behind the column, 2 m forward, the last bare 1 m; refused; then the brace, and on
        static IEnumerator BoRow(string what, Vector2Int c, int a, int d)
        {
            var g = fdG;
            var run = a == 0 ? V2(d, 0) : V2(0, d);
            yield return BwColumn(c);
            float top = BwTop(c);
            yield return BwFirst($"{what}: a beam behind the column", c, a, -d, true);
            yield return BwNext($"{what}: 2 m forward", c, a, d, top, true);
            yield return BwNext($"{what}: the bare row ends in 1 m", c + run * 2, a, d, top, true);
            var one = BoAt(c + run * 3, a);
            Say(one && one.Len == 1, $"{what}: that last piece is 1 m long ({(one ? one.Len : 0)} m)");
            yield return BwNext($"{what}: no brace, past the 1 m beam", c + run * 3, a, d, top, false, a == 0 && d == 1 ? "1_past_the_1m_no_brace" : "");
            Say(g.LastLine.Contains("won't hold"), $"{what}: it is refused in the count's words ('{g.LastLine}')");
            var side = a == 0 ? new Vector2(0f, 1f) : new Vector2(1f, 0f);
            yield return BwGo((Vector2)(c + run * 3) - side * 3f, BwAt((Vector2)(c + run * 3) - (Vector2)run * 0.25f, top - 0.1f));
            Say(g.AimK == c + run * 2 && g.AimBeamWay == -d, $"{what}: the near half of the 1 m beam points back into the row ({BhNow()}, at {g.AimK})");
            yield return BwBrace($"{what}: he adds the brace", c, a, d, top, true);
            yield return BwNext($"{what}: and goes on past the 1 m beam", c + run * 3, a, d, top, true, a == 0 && d == 1 ? "2_past_the_1m_with_a_brace" : "");
            yield return BwNext($"{what}: one more is too far", c + run * 4, a, d, top, false);
            Log($"   the row: {BoList()}");
        }

        // the hint line must name R where R does something, and only there
        static IEnumerator BoTurn(string what, GridBuild.Piece p, Vector2 stand, Vector3 look, bool want, string shot = "")
        {
            var g = fdG;
            yield return BwPick(GridBuild.Piece.Floor);
            yield return BwPick(p);
            yield return BwGo(stand, look);
            bool says = g.BuildLine.Contains("R: turn");
            string before = $"{BhNow()} {g.AimK} {g.AimBeamAxis} {g.AimBeamWay}";
            if (shot != "")
                yield return BwView(shot);
            yield return GateInput.Tap(Key.R);
            yield return Frames(4);
            string after = $"{BhNow()} {g.AimK} {g.AimBeamAxis} {g.AimBeamWay}";
            Say(says == want && (before != after) == want, $"HINT {what}: 'R: turn' {(says ? "shows" : "does not show")}, R {(before != after ? "turns it" : "changes nothing")} ({before} -> {after})");
        }

        static IEnumerator BoFloorHint(string what, Vector2 stand, Vector3 look)
        {
            yield return BwPick(GridBuild.Piece.Floor);
            yield return BwGo(stand, look);
            Say(!fdG.AimOk && fdG.AimWhy.Contains("a beam"), $"HINT a floor aimed at {what}: '{fdG.AimWhy}'");
        }

        // a beam of the bridge taken away and laid again from the 1 m beam between
        static IEnumerator BoAgain(string what, Vector2Int one, int d, float top)
        {
            var k = one + V2(d, 0);
            yield return BwHold($"{what}: the beam beside the 1 m one taken away", (Vector2)k + new Vector2(0.3f * d, -2.8f), BwAt((Vector2)k + new Vector2(0.3f * d, 0f), top - 0.1f), true);
            Say(!BoAt(k, 0), $"{what}: square {k} is open");
            yield return BwNext($"{what}: laid again, aimed at the 1 m beam's end", one, 0, d, top, true);
        }

        static IEnumerator BoBuild(bool block, Vector3 site)
        {
            fdG.ClearBuilds();
            yield return Kept(1);
            yield return BwPlaceSlab(site, block ? GridBuild.Piece.Slab : GridBuild.Piece.BigSlab);
        }

        static IEnumerator RunBeamOne(bool block)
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
            // a slab has its own stone in square (0, 0), where nothing may stand: there all goes 2 squares aside
            var o = block ? V2(0, 0) : V2(0, -2);
            Vector2Int From(int a, int d) => block ? V2(0, 0) : a == 0 ? V2(-2 * d, 2) : V2(2, -2 * d);
            var site = BwSpots(7f, 1).First();
            if (!block)
            {
                var need = new[] { From(0, 1), From(0, -1), From(1, 1), From(1, -1), o, o + V2(4, 0), o + V2(0, 4) };
                bool found = false;
                foreach (var p in BwSpots(8f, 25))
                {
                    var t = g.SetSlab(p, 0f, g.bigSlabR);
                    yield return Frames(2);
                    found = need.All(k => g.ColumnOk(t, k, GridBuild.Piece.ColumnTall, out _, out _, out _));
                    g.ClearBuilds();
                    yield return Frames(2);
                    site = p;
                    if (found)
                        break;
                }
                Say(found, $"a level open place: ({site.x:0}, {site.z:0})");
            }

            foreach (int a in new[] { 0, 1 })
                foreach (int d in new[] { 1, -1 })
                {
                    string what = $"row along {(a == 0 ? "x" : "z")}{(d > 0 ? "+" : "-")}";
                    Log($"--- 1. {what}");
                    yield return BoBuild(block, site);
                    if (bwS == null)
                        yield break;
                    yield return BoRow(what, From(a, d), a, d);
                }

            Log("--- 2. a 4 m bridge with 1 m in the middle, and a row with 1 m in the middle, in one build");
            yield return BoBuild(block, site);
            if (bwS == null)
                yield break;
            var cl = o;
            var cr = o + V2(4, 0);
            var mid = o + V2(2, 0);
            if (block)
                foreach (var k in new[] { V2(2, 0), cr, V2(0, 2), V2(0, 4) })
                    yield return BwStep($"a block at {k}", k);
            yield return BwColumn(cl);
            yield return BwColumn(cr);
            float top = BwTop(cl);
            yield return BwFirst("the bridge from the left", cl, 0, 1, true);
            yield return BwFirst("the bridge from the right", cr, 0, -1, true);
            yield return BwNext("the 1 m in the middle", o + V2(1, 0), 0, 1, top, true);
            yield return BoAgain("the 1 m beam's far end", mid, 1, top);
            yield return BoAgain("the 1 m beam's near end", mid, -1, top);
            yield return BhWindow("the far half of a 1 m beam, both neighbours there: no green wanted", o + new Vector2(2.3f, -4f), BwAt(o + new Vector2(2.3f, 0f), top - 0.1f), o + V2(3, 0));
            yield return BoRow("the row beside the bridge", o + V2(0, 4), 0, 1);

            Log("--- 3. the hints");
            yield return BoTurn("a beam aimed at a column", GridBuild.Piece.Beam, o + new Vector2(6.8f, 0.3f), BwAt(cr, top * 0.6f), true, "3_hint_beam_on_a_column");
            yield return BoTurn("a beam aimed at a beam's end", GridBuild.Piece.Beam, o + new Vector2(4.3f, 1.3f), BwAt(o + new Vector2(4.3f, 4f), top - 0.1f), false, "3_hint_beam_on_a_beam");
            yield return BoTurn("a beam aimed at the 1 m beam", GridBuild.Piece.Beam, o + new Vector2(2.2f, -3f), BwAt(o + new Vector2(2.2f, 0f), top - 0.1f), false);
            yield return BoTurn("a beam aimed at the snow", GridBuild.Piece.Beam, o + new Vector2(2f, -5f), Ground(g.CellWorld(bwS, o + new Vector2(2f, -8f))), false);
            yield return BoTurn("a brace aimed at a beam", GridBuild.Piece.Brace, o + new Vector2(2f, -3f), BwAt(o + new Vector2(1.2f, 0f), top - 0.1f), true, "3_hint_brace_on_a_beam");
            yield return BoTurn("a brace aimed at the snow", GridBuild.Piece.Brace, o + new Vector2(2f, -5f), Ground(g.CellWorld(bwS, o + new Vector2(2f, -8f))), false);
            if (block)
            {
                var b = V2(2, 0);
                var on = g.CellWorld(bwS, (Vector2)b);
                on.y = g.BaseY(bwS, b, g.Foot(bwS, b)) + 0.01f;
                yield return BoTurn("a beam aimed at a stone block's top", GridBuild.Piece.Beam, o + new Vector2(2.3f, -2.2f), on, true);
            }
            yield return BoFloorHint("the snow", o + new Vector2(2f, -5f), Ground(g.CellWorld(bwS, o + new Vector2(2f, -8f))));
            yield return BwView("3_hint_floor_on_the_snow");
            yield return BoFloorHint("a column's side", o + new Vector2(6.8f, 0.3f), BwAt(cr, top * 0.5f));
            yield return BoFloorHint("the empty place beside the beam", o + new Vector2(2f, -3f), BwAt(o + new Vector2(2f, -1f), top));
            yield return BwFloorOn("he does what the hint says: a floor on the 1 m beam", mid, top, true, "3_floor_on_the_1m");

            Log("--- 4. save and load with 1 m beams in the middle of a row");
            string before = string.Join(" ", g.BeamsOf(bwS).Select(b => $"{b.K0}a{b.A}d{b.D}L{(b.Brace ? 0 : b.Len)}").OrderBy(x => x));
            Say(g.BeamsOf(bwS).Count(b => !b.Brace && b.Len == 1) >= 2, $"1 m beams in the build before the save: {g.BeamsOf(bwS).Count(b => !b.Brace && b.Len == 1)}");
            yield return BwSaves(block ? "one_block" : "one_slab");
            string after = string.Join(" ", g.BeamsOf(bwS).Select(b => $"{b.K0}a{b.A}d{b.D}L{(b.Brace ? 0 : b.Len)}").OrderBy(x => x));
            Say(before == after, $"every length, axis and way is as it was: {after}");
            yield return Kept(1);
            // aimed beside the beam's line: right over the beam the look may take the beam (HudBeamSide counts that)
            yield return BwHold("after the load: the floor on the 1 m beam taken up", o + new Vector2(2f, -3f), BwAt((Vector2)mid + new Vector2(0.3f, -0.35f), top), true);
            yield return BoAgain("after the load, the far end", mid, 1, top);
            yield return BoAgain("after the load, the near end", mid, -1, top);
            yield return BwNext("after the load, past the row's end: still too far", o + V2(4, 4), 0, 1, top, false);
            yield return BwSee("4_after_the_load", o + new Vector2(8f, -5f), 3f, o + new Vector2(2f, 2f), 1.2f);
            Log($"WORDS of the refusals: {string.Join("; ", bwWords.Select(x => $"{x.Value} x '{x.Key}'"))}");
            Say(errors.Count == err0, $"no error was logged during the walk ({errors.Count - err0}){(errors.Count > err0 ? ": " + errors[err0] : "")}");
        }
    }
}
