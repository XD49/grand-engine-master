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
    // BEAM-1, the second home walk (the Lead 2 Jan 2027): what a player would try next, and how wide the places are that his crosshair must hit.
    // A square room frame, a T and a cross on one column; a beam's end from 2.5, 4 and 6 m, in mouse steps; a floor beside a beam, aimed
    // the ways a player would aim. Same switches, same real and FORCED parts as HudBeamWalk.cs.
    public static partial class HudGate
    {
        public static void BeamHand()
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
            Begin(block ? "beam_hand_block.txt" : "beam_hand_slab.txt", RunBeamHand(block));
        }

        // what the crosshair gives now, in a few words
        static string BhNow()
        {
            var g = fdG;
            bool frame = GridBuild.IsFramePiece(g.Holding);
            string way = frame ? $" axis {g.AimBeamAxis} way {g.AimBeamWay} {(g.Holding == GridBuild.Piece.Beam ? g.AimBeamLen + " m" : "")}" : "";
            return g.AimOk ? $"green at {g.AimK}{way}" : g.AimWhy == "" ? "no ghost and no words" : $"'{g.AimWhy}'";
        }

        // the mouse moved one step at a time, up, down, left and right of the point aimed at: how many steps stay on the wanted square
        static IEnumerator BhWindow(string what, Vector2 stand, Vector3 look, Vector2Int want)
        {
            yield return BwGo(stand, look, 0.1f);
            var g = fdG;
            var cam = O.Valley.Camera;
            float far = Vector3.Distance(cam.transform.position, look);
            bool start = g.AimOk && g.AimK == want;
            string at = BhNow();
            var steps = new int[4];
            var words = new string[4];
            var ways = new[] { new Vector2(0f, 1f), new Vector2(0f, -1f), new Vector2(-1f, 0f), new Vector2(1f, 0f) };
            for (int w = 0; w < 4; w++)
            {
                yield return GateInput.LookAt(cam, look, 0.1f, 120);
                yield return Frames(4);
                words[w] = "still on it after 120 steps";
                for (int n = 0; n < 120; n++)
                {
                    GateInput.MoveDelta(ways[w]);
                    yield return Frames(3);
                    if (!g.AimOk || g.AimK != want)
                    {
                        words[w] = BhNow();
                        break;
                    }
                    steps[w]++;
                }
            }
            float deg = cam.Settings.mouseSens;
            float px = 1080f / cam.GetComponent<Camera>().fieldOfView;
            int high = steps[0] + steps[1];
            int wide = steps[2] + steps[3];
            Log($"   WINDOW {what}: his eye {far:0.0} m off, aimed at the middle: {(start ? "right" : "NOT on it")} ({at}); {high} mouse steps high ({high * deg:0.0} degrees, about {high * deg * px:0} pixels of a 1080 screen), {wide} steps wide ({wide * deg:0.0} degrees); past it: up {words[0]}; down {words[1]}; left {words[2]}; right {words[3]}");
        }

        // he aims at a point the way a player would; only the look, no click
        static IEnumerator BhTry(string what, GridBuild.Piece p, Vector2Int want, Vector3 look, params Vector2[] stands)
        {
            yield return BwPick(p);
            int good = 0;
            var words = new List<string>();
            foreach (var st in stands)
            {
                yield return BwGo(st, look);
                if (fdG.AimOk && fdG.AimK == want)
                    good++;
                words.Add(BhNow());
            }
            Log($"   AIM {what}: on the wanted square {want} from {good} of {stands.Length} places; {string.Join("; ", words.GroupBy(x => x).Select(x => $"{x.Count()} x {x.Key}"))}");
        }

        static IEnumerator RunBeamHand(bool block)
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

            var c0 = V2(-4, -2);
            var c1 = V2(0, -2);
            var c2 = V2(0, 2);
            var c3 = V2(-4, 2);
            var cx = V2(4, 0);
            var columns = new[] { c0, c1, c2, c3, cx };
            if (block)
            {
                yield return BwPlaceSlab(BwSpots(6f, 1).First(), GridBuild.Piece.Slab);
                if (bwS == null)
                    yield break;
                foreach (var k in new[] { V2(0, 2), V2(-2, 2), c3, V2(-4, 0), c0, V2(-2, -2), c1, V2(2, 0), cx })
                    yield return BwStep($"a block at {k}", k);
            }
            else
            {
                var site = Vector3.zero;
                bool found = false;
                foreach (var p in BwSpots(8f, 25))
                {
                    var t = g.SetSlab(p, 0f, g.bigSlabR);
                    yield return Frames(2);
                    found = columns.All(k => g.ColumnOk(t, k, GridBuild.Piece.ColumnTall, out _, out _, out _));
                    g.ClearBuilds();
                    yield return Frames(2);
                    site = p;
                    if (found)
                        break;
                }
                Say(found, $"a level open place: ({site.x:0}, {site.z:0})");
                yield return BwPlaceSlab(site, GridBuild.Piece.BigSlab);
                if (bwS == null)
                    yield break;
            }
            foreach (var k in columns)
                yield return BwColumn(k);
            float top = BwTop(c0);
            Say(columns.All(k => BwCol(k) && Mathf.Abs(BwTop(k) - top) < 0.01f), $"all column tops at one height ({string.Join(", ", columns.Select(k => BwTop(k).ToString("0.00")))})");

            Log("--- A. a square room frame, columns 4 m apart: from each column along both its sides, then what is left open between");
            yield return BwFirst("side 1 from its first column", c0, 0, 1, true);
            yield return BwFirst("side 1 from its second column", c1, 0, -1, true);
            yield return BwNext("side 1 closed", V2(-3, -2), 0, 1, top, true);
            yield return BwFirst("side 2 from its first column (the corner)", c1, 1, 1, true, "a1_corner_ghost");
            yield return BwFirst("side 2 from its second column", c2, 1, -1, true);
            yield return BwNext("side 2 closed", V2(0, -1), 1, 1, top, true);
            yield return BwFirst("side 3 from its first column", c2, 0, -1, true);
            yield return BwFirst("side 3 from its second column", c3, 0, 1, true);
            yield return BwNext("side 3 closed", V2(-1, 2), 0, -1, top, true);
            yield return BwFirst("side 4 from its first column", c3, 1, -1, true);
            yield return BwFirst("side 4 from its second column", c0, 1, 1, true);
            yield return BwNext("side 4 closed", V2(-4, 1), 1, -1, top, true);
            yield return BwSee("a2_room_frame", new Vector2(-7.5f, -7f), 3.2f, new Vector2(-2f, 0f), 1.2f);
            Log("--- A2. a T where no column stands: from the middle of side 1 into the room");
            yield return BwPick(GridBuild.Piece.Beam);
            yield return BwGo(new Vector2(-2f, -5f), BwAt(new Vector2(-2f, -2f), top - 0.12f));
            string before = BhNow();
            string hint = g.BuildLine;
            yield return GateInput.Tap(Key.R);
            yield return Frames(4);
            string one = BhNow();
            yield return GateInput.Tap(Key.R);
            yield return Frames(4);
            Log($"   T FROM A BEAM: aimed at the middle of the side: {before}; after R: {one}; after R again: {BhNow()}; the hint says 'R: turn': {hint.Contains("R: turn")}");
            yield return BwPick(GridBuild.Piece.Floor);
            yield return BwPick(GridBuild.Piece.Beam);
            Log("--- A3. floors over the room: all 25 squares, from the sides inwards (asked by rule, then the middle by hand)");
            yield return BwFloorOn("a floor on side 1", V2(-2, -2), top, true);
            yield return BwFloorBeside("a floor 1 square in", V2(-2, -1), top, true);
            yield return BwFloorBeside("the middle of the room, 2 squares from every side", V2(-2, 0), top, false, "a3_middle_of_the_room");

            Log("--- B. a beam's end: how wide is it for the crosshair");
            yield return BwFirst("the cross column, the first beam", cx, 0, 1, true);
            yield return BwPick(GridBuild.Piece.Beam);
            var end = BwAt(new Vector2(5.35f, 0f), top - 0.1f);
            var next = V2(6, 0);
            foreach (float r in new[] { 2.5f, 4f, 6f })
            {
                yield return BhWindow($"the end from the side, {r:0.0} m", new Vector2(5.3f, -r), end, next);
                yield return BhWindow($"the end at 45 degrees, {r:0.0} m", new Vector2(5.3f + r * 0.7f, -r * 0.7f), end, next);
                yield return BhWindow($"the end from in front, {r:0.0} m", new Vector2(5.3f + r, 0.3f), end, next);
            }
            yield return BwPick(GridBuild.Piece.Beam);
            yield return BwGo(new Vector2(5.3f, -4f), end);
            yield return BwView("b1_beam_end_from_4m");
            yield return BhWindow("to compare: a column from the side, 4.0 m", new Vector2(4f, 4f), BwAt(cx, top * 0.5f), cx);
            yield return BwPick(GridBuild.Piece.Floor);
            yield return BhWindow("a floor on the end, from the side, 4.0 m", new Vector2(5f, -4f), BwAt(new Vector2(5f, 0f), top - 0.1f), V2(5, 0));

            Log("--- C. a T and a cross on one column");
            yield return BwNext("the row goes on, squares 6 and 7", V2(5, 0), 0, 1, top, true);
            yield return BwFirst("the T: a beam at a right angle", cx, 1, 1, true, "c1_t_ghost");
            yield return BwNext("the other way, back over the column", cx, 0, -1, top, true);
            yield return BwNext("the cross closed, back over the column", cx, 1, -1, top, true);
            yield return BwSee("c2_cross", new Vector2(8.5f, -5.5f), 3f, new Vector2(4.5f, 0f), 1.2f);

            Log("--- D. a floor beside a beam, aimed the ways a player would");
            var far = V2(7, 0);
            var by = V2(7, 1);
            var near = new[] { new Vector2(7f, -3f), new Vector2(7.5f, 3.4f), new Vector2(9.5f, 2f), new Vector2(6.3f, 3.4f) };
            yield return BhTry("no floor yet: at the beam's side", GridBuild.Piece.Floor, by, BwAt(new Vector2(7f, 0.1f), top - 0.1f), near);
            yield return BhTry("no floor yet: at the empty place beside the beam", GridBuild.Piece.Floor, by, BwAt(new Vector2(7f, 1f), top), near);
            yield return BhTry("no floor yet: at the snow under that place", GridBuild.Piece.Floor, by, Ground(g.CellWorld(bwS, new Vector2(7f, 1f))), near);
            yield return BwFloorOn("a floor on the beam's far end", far, top, true, "d1_floor_on_far_end");
            yield return Kept(1);
            yield return BhTry("with a floor: at the floor's middle", GridBuild.Piece.Floor, by, BwAt(far, top), near);
            yield return BhTry("with a floor: on the floor, near its edge", GridBuild.Piece.Floor, by, BwAt(new Vector2(7f, 0.4f), top + 0.02f), near);
            yield return BhTry("with a floor: at the empty place beside it", GridBuild.Piece.Floor, by, BwAt(by, top), near);
            yield return BhTry("with a floor: at the snow under that place", GridBuild.Piece.Floor, by, Ground(g.CellWorld(bwS, (Vector2)by)), near);
            yield return BwGo(near[0], BwAt(by, top));
            yield return BwView("d2_aim_past_the_edge");
            yield return BwPick(GridBuild.Piece.Floor);
            yield return BhWindow("the empty place past the floor's edge, from 3 m", near[0], BwAt(by, top), by);
            yield return BwFloorBeside("the floor beside the far end", by, top, true, "d3_floor_beside_the_far_end");
            yield return BwSee("d4_floors", new Vector2(10f, -4.5f), 3f, new Vector2(6f, 0f), 1.2f);

            yield return BwSaves(block ? "hand_block" : "hand_slab");
            Log($"WORDS of the refusals: {string.Join("; ", bwWords.Select(x => $"{x.Value} x '{x.Key}'"))}");
            Say(errors.Count == err0, $"no error was logged during the walk ({errors.Count - err0}){(errors.Count > err0 ? ": " + errors[err0] : "")}");
        }
    }
}
