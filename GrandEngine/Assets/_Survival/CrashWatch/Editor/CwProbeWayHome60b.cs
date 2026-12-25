using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw60home, seed 1, point 3: bare hands on the face east of camp (the face runs along x 21; he comes from the low side, east, going west).
    //   y -145 (61 deg in the carry scan) and y -142 (57.1 deg), first with nothing there, then with a felled trunk dragged on foot to the face's foot.
    //   Keys as the game says (FreeClimber, CLIMB-1): the move key held into a face too steep for his feet takes hold after about 0.35 s; Space lunges up.
    public static partial class CwProbe
    {
        static readonly float[] Rows60 = { -145f, -142f };
        static IEnumerator Climb60(float z, string tag)
        {
            var pl = T.Player.transform; var cam = T.Camera; var mb = pl.GetComponent<GE.Survival.Move.MoveBody>();
            var fc = Object.FindAnyObjectByType<GE.Survival.AnimMix.FreeClimber>();
            var foot = new Vector3(22.8f, pl.position.y, z);
            yield return GoF55(foot, 0.3f, 40f);
            Say($"  3 CLIMB {tag} y {z:0}: at the face's foot ({pl.position.x:0.0}, {pl.position.y:0.00}, {pl.position.z:0.0}): {(go30Ok ? "there" : "NOT there: " + go30Why)}; {Warm60()}; the climber {(fc ? $"found, gear on {fc.Gear}" : "NOT FOUND")}");
            if (!fc || Dead30) yield break;
            yield return GateInput.LookAt(cam, pl.position + Vector3.left * 4f + Vector3.up * 1.5f, 1.0f, 200); yield return Seconds(0.3f);
            float y0 = pl.position.y, yMax = y0; int at0 = fc.Attaches, lu0 = fc.Lunges; string last = "";
            void Look(string when)
            {
                yMax = Mathf.Max(yMax, pl.position.y);
                string s = $"mode {fc.Now}, on the wall {fc.OnWall}, the game's note '{fc.Note}', way '{fc.Way}', face {(fc.OnWall ? fc.FaceDeg.ToString("0") : "-")} deg; the walk: slope {(mb ? mb.SlopeDeg.ToString("0.0") : "-")} deg, refused {(mb && mb.Refused)}, hands {(mb && mb.Hands)}; up {pl.position.y - y0:0.00} m";
                if (s != last) { last = s; Say($"  3 CLIMB {tag} y {z:0} {when}: {s}"); }
            }
            GateInput.Hold(Key.W, true);
            for (float t = Time.time; Time.time - t < 2.5f && !Dead30;) { Look($"W held {Time.time - t:0.0} s"); yield return Seconds(0.25f); }
            yield return Snap55($"climb_{tag.Replace(' ', '_')}_y{-z:0}_W", $"3: W held 2.5 s into the face at y {z:0} ({tag}); mode {fc.Now}; note '{fc.Note}'");
            for (int k = 1; k <= 4 && !Dead30; k++)
            {
                yield return GateInput.Tap(Key.Space);
                for (float t = Time.time; Time.time - t < 1.2f;) { Look($"W held, Space {k}"); yield return Seconds(0.2f); }
            }
            yield return Snap55($"climb_{tag.Replace(' ', '_')}_y{-z:0}_space", $"3: after 4 Space with W held at y {z:0} ({tag}); mode {fc.Now}; note '{fc.Note}'; up {pl.position.y - y0:0.00} m");
            GateInput.Hold(Key.W, false); yield return Seconds(0.5f); Look("W let go");
            Say($"  3 CLIMB {tag} y {z:0} RESULT: took hold {fc.Attaches - at0} times, lunges {fc.Lunges - lu0}; highest {yMax - y0:0.00} m above where he stood; now {pl.position.y - y0:0.00} m, mode {fc.Now}; last exit '{fc.LastExit}'; the top of the face is about {StandTop60(z) - y0:0.00} m above his start");
            if (fc.OnWall) { yield return GateInput.Tap(Key.LeftCtrl); yield return Seconds(1.0f); Say($"  3: Left Ctrl to let go: mode {fc.Now}, at y {pl.position.y:0.00}"); }
        }
        static float StandTop60(float z) { var r = CrashWatchRig.I; return r ? r.StandY(19.5f, z) : 0f; }

        static IEnumerator Point3_60(List<WoodAxe.Standing> trees)
        {
            var pl = T.Player.transform; var cam = T.Camera; var r = CrashWatchRig.I; var hb = r.HullBodyAt;
            var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>();
            Say("  3: the climb rule (FreeClimber, CLIMB-1, read first): the move key held into a face too steep for his feet takes hold (about 0.35 s); Space lunges up; bare hands hold to bareTo 60 deg (FreeClimbSettings); over that the game's note is 'too steep for bare hands (N deg)'; climbing slopes is on without gear (slope 1, slopeNeedsGear 0)");
            if (Dead30) yield return AfterDeath60();
            // warm first, then down to the face's foot by the grid (from the camp side he goes DOWN the face)
            yield return Home3_60("before the bare-hand climbs");
            foreach (var z in Rows60) { yield return To60(new Vector3(23.5f, 0f, z), "to the face's foot"); if (Dead30) yield break; yield return Climb60(z, "bare hands, no tree"); if (Dead30) { Say("  3: DIED; a test limit"); yield break; } }

            // the tree: the nearest standing tree to the face's foot that is in an axe list; felled with the axe, the trunk dragged on foot
            yield return Fresh60("point 3, the tree: from the same start as every line (warmth 100), the axe where the game lays it");
            pl = T.Player.transform; r = CrashWatchRig.I; cam = T.Camera; inv = Object.FindAnyObjectByType<LoopInventory>(); craft = Object.FindAnyObjectByType<LoopCraft>();
            var foot = new Vector3(22.8f, 0f, -145f);
            trees = AllTrees56(out string how3); Say($"  3: trees now: {how3}; live {trees.Count(t => t.Go)}, in an axe list {trees.Count(t => AxeOf56(t) != null)}");
            var tree = trees.Where(t => !t.Falling && AxeOf56(t) != null).OrderBy(t => Flat(t.At - foot).magnitude).FirstOrDefault();
            if (tree == null) { Say("  3: NO standing tree in an axe list; the climb with a tree not done"); yield break; }
            var axe = AxeOf56(tree); var W0 = W;
            Say($"  3: the tree for the face: ({tree.At.x:0.0}, {tree.At.z:0.0}), {Flat(tree.At - foot).magnitude:0} m from the face's foot at y -145, {tree.ButtCm:0} cm, '{tree.Name}'");
            yield return Home3_60("before the tree");
            if (!r.AxeTaken)
            {
                yield return To60(r.AxeAt, "to the axe");
                for (int k = 0; k < 3 && !r.AxeTaken && !Dead30; k++) { yield return GoF55(r.AxeAt + Quaternion.Euler(0f, k * 120f, 0f) * Vector3.forward, 0.4f, 20f); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return GateInput.Tap(Key.F); yield return Seconds(0.5f); }
                Say($"  3: the axe taken {r.AxeTaken}");
            }
            int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
            if (axeSlot < 0) { Say("  3: the axe is not on his bar; the climb with a tree not done"); yield break; }
            yield return To60(tree.At + Flat(pl.position - tree.At).normalized * 1.5f, "to the tree");
            var before = new HashSet<WoodPiece>(W0.W.Pieces); float tF = Time.time; int sw0 = axe.SwingsFell;
            while (!Dead30 && Time.time - tF < 150f && axe.Trees.Contains(tree) && !tree.Falling)
            {
                yield return GoF55(tree.At, 1.7f, 30f); if (!go30Ok) break;
                if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200);
                GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                while (!Dead30 && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 60f) { Aim30(cam, notch, 1.5f); if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; yield return null; }
                GateInput.Mouse(false); yield return Seconds(0.3f); if (axe.SwingsFell == swHere) break;
            }
            { float t = Time.time; while (tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.8f);
            var log = W0.W.Pieces.Where(p => !before.Contains(p) && p.Kind == "log").OrderByDescending(p => p.Len).FirstOrDefault();
            Say($"  3: the axe: {axe.SwingsFell - sw0} strikes in {Time.time - tF:0} s, felled {!axe.Trees.Contains(tree)}; the trunk {(log != null ? $"'{log.Name}' {log.Len:0.0} m, {log.Kg:0} kg" : "NONE")}; {Warm60()}");
            if (log == null || Dead30) yield break;
            if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
            yield return TakeEnd58(log, pl, cam, inv);
            Say($"  3: took the trunk by its end: dragged {(W0.Dragged != null ? W0.Dragged.Name : "none")}; '{W0.LastSay}'");
            if (W0.Dragged != log) yield break;
            foreach (var z in Rows60)
            {
                // drag it to the face's foot at this row: lying along the face (north-south), 1 m out from it
                yield return To60(new Vector3(23.5f, 0f, z + 2.5f), $"dragging the trunk to the face at y {z:0}");
                yield return GoF55(new Vector3(22.6f, pl.position.y, z - 1.5f), 0.4f, 20f);
                if (W0.Dragged == log) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.6f); }
                Say($"  3: Q let the trunk go at y {z:0}: it lies ({log.A.x:0.0}, {log.A.y:0.0}, {log.A.z:0.0}) to ({log.B.x:0.0}, {log.B.y:0.0}, {log.B.z:0.0}); {Warm60()}");
                yield return Snap55($"trunk_at_face_y{-z:0}", $"3: the trunk dragged on foot to the face's foot at y {z:0}");
                yield return GoF55(new Vector3(24.5f, pl.position.y, z), 0.4f, 15f);
                yield return Climb60(z, "bare hands, the trunk at the foot"); if (Dead30) { Say("  3: DIED; a test limit"); yield break; }
                if (z == Rows60[Rows60.Length - 1]) break;
                yield return TakeEnd58(log, pl, cam, inv); if (W0.Dragged != log) { Say("  3: the trunk NOT taken again; the next row not done with it"); yield break; }
            }
        }
        static IEnumerator To60(Vector3 to, string why)
        {
            var pl = T.Player.transform; int c0 = Near60(pl.position, null, 2f); float[] dW = null; int[] pW = null; int c = -1; if (c0 >= 0) { Out60(c0, out dW, out pW); c = Near60(to, dW, 3f); }
            if (c < 0) { Say($"  3: {why}: no grid way from ({pl.position.x:0.0}, {pl.position.z:0.0}); the game's own way instead"); var s0 = pl.position; float t0w = Time.time; yield return Way55(to, 0.8f, 150f); pl = T.Player.transform; Say($"  3: {why} by the game's own way: {(Dead30 ? "he died" : go30Ok ? "there" : "NOT there")}, {Flat(pl.position - s0).magnitude:0} m from where he set out in {Time.time - t0w:0} s, {Flat(to - pl.position).magnitude:0} m short; {State55()}"); yield break; }
            yield return Walk60(Points60(PathOut60(c, pW)), 180f);
            Say($"  3: {why}: {(go30Ok ? "there" : "NOT there: " + held60)}, {walkM60:0} m in {walkS60:0} s; {Warm60()}");
        }
        static IEnumerator Home3_60(string why)
        {
            var pl = T.Player.transform; var hb = CrashWatchRig.I.HullBodyAt;
            if (Flat(pl.position - hb).magnitude > 1.5f) yield return To60(hb, "home " + why);
            float w0 = cb30.Warmth, t = Time.time; while (!Dead30 && cb30.Warmth < 95f && Time.time - t < 90f) yield return null;
            Say($"  3: by the hull fire {Time.time - t:0} s {why}: warmth {w0:0} to {cb30.Warmth:0}");
        }
    }
}
