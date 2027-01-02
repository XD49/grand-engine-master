using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // GROUND-PRESS-1, the director's two decisions of 2 Jan in real play: the land is raised 1.1 m, and a cut deeper than 1 m goes only
    // where three sides are foundation. On the slope of 20 degrees, the floor of the earlier checks:
    //   begun in the MIDDLE: what goes, what refuses; the deep block's bank, can he walk out of it and back; a neighbour taken up by the
    //   right button; two players at one square (the call is FORCED, it is the one the hammer makes); snow after a blizzard.
    //   begun at the UPHILL EDGE: is the whole floor laid.
    public static partial class HudGate
    {
        public static void GroundPressRule()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            var args = Environment.GetCommandLineArgs();
            int ai = Array.IndexOf(args, "-liftStills");
            flDir = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : "";
            if (flDir != "")
                Directory.CreateDirectory(flDir);
            Environment.SetEnvironmentVariable("GE_START_SAVE", Path.Combine(Path.GetTempPath(), "ground_press_none.sav"));
            CrashWatch.CrashWatchSheet.FlameMs = 1f;
            Begin("ground_press_rule.txt", RunGroundPressRule());
        }

        static IEnumerator RunGroundPressRule()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            Say(g && fdBag && fdBag.Inv != null && GridBuild.PressOn, "the builder is in the world and the blocks press");
            if (!g || !fdBag || fdBag.Inv == null || !GridBuild.PressOn)
                yield break;
            yield return ForestCalm();
            FdStock();
            psDue.Clear();
            PsHook();
            var at = GpFind(20f, 20f);
            float yaw = GpDownhill(at);
            yield return GpFloor(g, at, yaw, "20 degrees, begun in the middle, by rows", "w_rows", false);
            if (gpLast != null)
                PrLevels(g, gpLast, false);
            g.ClearBuilds();
            yield return Kept(1.5);
            yield return GpFloor(g, at, yaw, "20 degrees, begun in the middle, steps last", "x_middle", false, -2, true);
            var s = gpLast;
            if (s == null)
                yield break;
            PrLevels(g, s, true);
            PrStills("middle", s, Vector2.zero);
            yield return PsTaken();
            var deep = s.Cells.Values.Where(c => c.Block && c.BlockLv == 0 && c.K != Vector2Int.zero && PrAlone(g, s, c.K) > 0).Select(c => c.K).ToList();
            Log($"   DEEP blocks that stand with a cut deeper than {PressSettings.Live.downM:0.#} m: {(deep.Count == 0 ? "none" : string.Join(", ", deep))}");
            if (deep.Count > 0)
            {
                yield return PrDeep(g, s, deep[0]);
                yield return PrTwo(g, s, deep[0]);
                yield return PrSnow(g, s, deep[0]);
            }
            else
                Log("   DEEP NOT ASKED: no such block on this floor");

            // the same place from its uphill edge: the first block two squares up the hill, every other one downhill of it
            var up = Ground(s.At - Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.forward * 2f);
            float turn = s.Yaw;
            g.ClearBuilds();
            yield return Kept(1.5);
            yield return GpFloor(g, up, turn, "20 degrees, begun at the uphill edge", "y_uphill", false, 0, true);
            if (gpLast != null)
            {
                PrLevels(g, gpLast, true);
                PrStills("uphill", gpLast, new Vector2(0f, 2f));
                yield return PsTaken();
            }
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }

        static void PrLevels(GridBuild g, GridBuild.Slab s, bool want)
        {
            var up = s.Cells.Values.Where(c => c.Block && c.BlockLv != 0).Select(c => $"{c.K} {c.BlockLv * GridBuild.StepM:0} m").ToList();
            string line = $"LEVEL {g.BlocksOf(s) - up.Count} of {g.BlocksOf(s)} blocks lie on the floor's first level; off it: {(up.Count == 0 ? "none" : string.Join(", ", up))}";
            if (want)
                Say(up.Count == 0, line);
            else
                Log("   " + line);
        }

        // the level this square would take without the deep cut (the row is turned and turned back in the same breath)
        static int PrAlone(GridBuild g, GridBuild.Slab s, Vector2Int k)
        {
            float was = PressSettings.Live.deepM;
            PressSettings.Live.deepM = 0f;
            int lv = g.PressFoot(s, k, out _);
            PressSettings.Live.deepM = was;
            return lv;
        }

        static void PrStills(string name, GridBuild.Slab s, Vector2 middle)
        {
            var turn = Quaternion.Euler(0f, s.Yaw, 0f);
            var mid = s.At + turn * new Vector3(middle.x, 0f, middle.y);
            mid.y = s.Level0;
            for (int a = 0; a < 8; a++)
                foreach (float high in new[] { 1.8f, 4f })
                {
                    var eye = Ground(mid + turn * Quaternion.Euler(0f, a * 45f + 22f, 0f) * Vector3.forward * 7f);
                    eye.y = Mathf.Max(eye.y, s.Level0) + high;
                    PsDue($"{name}_floor_{a}_{(high > 2f ? "high" : "eye")}", mid, eye, ("middle", mid));
                }
        }

        static Vector3 PrDir(GridBuild.Slab s, Vector2Int k) => Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(k.x, 0f, k.y);

        // he walks by W; told: how far he came along dir, and how high
        static IEnumerator PrWalk(Vector3 from, Vector3 dir, float metres, string what)
        {
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            var pl = O.Valley.Player;
            pl.Teleport(from, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(1.0);
            var p0 = pl.transform.position;
            float Came() => Vector3.Dot(Flat3(pl.transform.position) - Flat3(p0), dir);
            float t0 = Time.time;
            GateInput.Hold(Key.W, true);
            while (Time.time - t0 < 10f && Came() < metres)
                yield return null;
            bool there = Came() >= metres;
            float came = Came();
            string jump = "";
            if (!there)
            {
                yield return GateInput.Tap(Key.Space);
                float t1 = Time.time;
                while (Time.time - t1 < 4f && Came() < metres)
                    yield return null;
                jump = Came() >= metres ? "; one JUMP and he is out" : $"; a jump brings him to {Came():0.0} m";
            }
            GateInput.Hold(Key.W, false);
            Log($"   WALK {what}: {(there ? $"{metres:0.0} m in {Time.time - t0:0.0} s" : $"STOPPED after {came:0.0} of {metres:0.0} m{jump}")}, {pl.transform.position.y - p0.y:+0.00;-0.00} m");
            yield return Kept(0.3);
        }

        static float PrSteep(GridBuild g, GridBuild.Slab s, Vector2Int k, Vector3 dir, out float high)
        {
            var mid = g.CellWorld(s, k);
            float steep = 0f;
            high = 0f;
            for (float d = 0.5f; d < 3.5f; d += 0.25f)
            {
                var a = mid + dir * d;
                var b = mid + dir * (d + 0.25f);
                float rise = FdH(b.x, b.z) - FdH(a.x, a.z);
                steep = Mathf.Max(steep, Mathf.Atan2(rise, 0.25f) * Mathf.Rad2Deg);
                high = Mathf.Max(high, FdH(b.x, b.z) - s.Level0);
            }
            return steep;
        }

        // ---------------- the deep block: its bank, the way out, a neighbour taken ----------------

        static IEnumerator PrDeep(GridBuild g, GridBuild.Slab s, Vector2Int k)
        {
            var hill = PrDir(s, Vector2Int.down);
            var mid = g.CellWorld(s, k);
            mid.y = s.Level0;
            float steep = PrSteep(g, s, k, hill, out float high);
            var gd = O.Valley.Ground;
            float cut = 0f;
            for (float x = -1f; x <= 1f; x += 0.25f)
                for (float z = -1f; z <= 1f; z += 0.25f)
                {
                    gd.Nearest(mid.x + x, mid.z + z, out int i, out int j);
                    cut = Mathf.Min(cut, gd.LandAt(i, j));
                }
            Log($"   DEEP {k}: its land is cut {-cut:0.00} m at most; the bank behind it is {steep:0} degrees at its steepest and stands {high:0.0} m over the floor within 3.5 m (his limit {O.Valley.Player.Controller.slopeLimit:0} degrees, step {O.Valley.Player.Controller.stepOffset * 100f:0} cm)");
            foreach (int o in new[] { 0, 1, -1 })
            {
                var q = k + new Vector2Int(o, 0);
                if (!g.BlockOn(s, q))
                    continue;
                var from = g.CellWorld(s, q);
                from.y = s.Level0 + 0.1f;
                yield return PrWalk(from, hill, 3.5f, $"from the block {q} out up the hill");
                var top = Ground(from + hill * 4f) + Vector3.up * 0.1f;
                yield return PrWalk(top, -hill, 4f, $"from the hill down onto the block {q}");
            }

            // a side of the deep block, by the right button: refused while that one stands, free when it is gone, free with the switch off
            var side = new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up }.Select(d => k + d).First(q => g.BlockOn(s, q) && PrAlone(g, s, q) <= s.Cells[q].BlockLv);
            float lay = FdH(mid.x, mid.z);
            int had = g.BlocksOf(s);
            yield return GpHammer(g);
            yield return PrRight(g, s, side, hill);
            Say(g.BlocksOf(s) == had && g.BlockOn(s, side) && g.LastLine.Contains("needs this side"), $"SIDE {side} of the deep block {k} by the right button: refused ({had} blocks before, {g.BlocksOf(s)} now; '{g.LastLine}')");
            yield return PrRight(g, s, k, hill);
            Say(g.BlocksOf(s) == had - 1 && !g.BlockOn(s, k), $"SIDE the deep block {k} itself by the right button: taken up ('{g.LastLine}')");
            yield return PrRight(g, s, side, hill);
            Say(g.BlocksOf(s) == had - 2 && !g.BlockOn(s, side), $"SIDE {side} again, the deep block gone: taken up ('{g.LastLine}')");

            // both set again, then the same click with the switch off: as it was before this rule, the side goes and the deep block stays
            g.FoundSet(0, s, side, s.At, s.Yaw);
            g.FoundSet(0, s, k, s.At, s.Yaw);
            yield return Kept(1.0);
            Say(g.BlocksOf(s) == had && s.Cells[k].BlockLv == 0 && g.FoundLoad(s, side) != "", $"SIDE both set again: the deep block on level {s.Cells[k].BlockLv}, its side held again ('{g.FoundLoad(s, side)}')");
            PressSettings.Live.on = false;
            var said = s.Cells.Values.Where(c => c.Block && g.PressNeeds(s, c.K) != "").Select(c => c.K).ToList();
            Say(said.Count == 0, $"OFF the question is silent for all {had} blocks ({said.Count} held)");
            yield return PrRight(g, s, side, hill);
            PressSettings.Live.on = true;
            Say(g.BlocksOf(s) == had - 1 && !g.BlockOn(s, side), $"OFF the side {side} by the right button: taken up as before ({had} blocks before, {g.BlocksOf(s)} now; '{g.LastLine}')");
            Say(g.BlockOn(s, k) && Mathf.Abs(FdH(mid.x, mid.z) - lay) < 0.01f, $"OFF the deep block {k} stays and the land under it stays cut ({(FdH(mid.x, mid.z) - lay) * 100f:0.0} cm moved)");
            float over = -9f;
            var hole = g.CellWorld(s, side);
            for (float x = -0.4f; x <= 0.41f; x += 0.2f)
                for (float z = -0.4f; z <= 0.41f; z += 0.2f)
                    over = Mathf.Max(over, FdH(hole.x + x, hole.z + z) - s.Level0);
            Log($"   TAKEN the land in the hole lies {over * 100f:0} cm against the floor at its highest");
            PsDue("deep_side_taken", mid, mid - hill * 4f + PrDir(s, Vector2Int.right) * 2f + Vector3.up * 2f, ("deep", mid));
            yield return PsTaken();
            psHole = side;
        }

        static Vector2Int psHole;

        // the right button held on the block of this square, as he takes one up
        static IEnumerator PrRight(GridBuild g, GridBuild.Slab s, Vector2Int q, Vector3 hill)
        {
            GridBuild.GateLocked = true;
            var aim = g.CellWorld(s, q);
            aim.y = s.Level0;
            var stand = aim - hill * 2f;
            stand.y = s.Level0 + 0.1f;
            float yaw = Mathf.Atan2(hill.x, hill.z) * Mathf.Rad2Deg;
            O.Valley.Player.Teleport(stand, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(1.0);
            yield return GateInput.LookAt(O.Valley.Camera, aim, 0.6f, 160);
            yield return Frames(6);
            // held: a tap of the right button opens the menu of pieces
            GateInput.Right(true);
            float held = Time.unscaledTime + HammerSettings.Live.takeHoldS + 0.15f;
            while (Time.unscaledTime < held)
                yield return null;
            GateInput.Right(false);
            yield return Frames(3);
            GridBuild.GateLocked = false;
            yield return Kept(1.0);
        }

        // ---------------- two players ----------------

        static IEnumerator PrTwo(GridBuild g, GridBuild.Slab s, Vector2Int k)
        {
            var far = s.At + PrDir(s, new Vector2Int(0, 1)) * 1f;
            far.y = s.Level0 + 0.1f;
            O.Valley.Player.Teleport(far, s.Yaw);
            yield return Kept(1.0);
            // the side taken before is still open, so the notch has two sides or less. Player 1 asks before player 0 has set that side
            PrTake(g, s, k);
            yield return Kept(0.5);
            g.BlockOk(s, k, out int early, out _);
            g.FoundSet(1, s, k, s.At, s.Yaw);
            int stood = s.Cells[k].BlockLv;
            g.FoundSet(0, s, psHole, s.At, s.Yaw);
            yield return Kept(0.5);
            Say(early == 2 && stood == 2 && s.Cells[k].BlockLv == 2, $"TWO the notch first, its third side after: that block stands {stood * GridBuild.StepM:0} m up and stays there");
            PrTake(g, s, k);
            g.FoundSet(1, s, k, s.At, s.Yaw);
            Say(s.Cells[k].BlockLv == 0, $"TWO taken up and set again with the side standing: level {s.Cells[k].BlockLv}");
            int had = g.BlocksOf(s);
            g.FoundSet(0, s, k, s.At, s.Yaw);
            Say(g.BlocksOf(s) == had, "TWO at one square: the second call makes no second block");
            yield return Kept(1.0);
        }

        // FORCED: a block is taken from the build without his hand
        static void PrTake(GridBuild g, GridBuild.Slab s, Vector2Int k)
        {
            if (!s.Cells.TryGetValue(k, out var c) || !c.Block)
                return;
            Object.DestroyImmediate(c.Block.gameObject);
            c.Block = null;
            g.PressSquare(s, k);
            g.FoundRecount(s);
        }

        // ---------------- snow in the cut ----------------

        static IEnumerator PrSnow(GridBuild g, GridBuild.Slab s, Vector2Int k)
        {
            float Over()
            {
                float most = -9f;
                var m = g.CellWorld(s, k);
                for (float x = -0.4f; x <= 0.41f; x += 0.2f)
                    for (float z = -0.4f; z <= 0.41f; z += 0.2f)
                        most = Mathf.Max(most, FdH(m.x + x, m.z + z) - s.Level0);
                return most;
            }
            float was = Over();
            O.Snow.SetWeatherNow(WeatherKind.Blizzard);
            float t0 = Time.time;
            yield return Kept(60.0);
            float storm = Over();
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            yield return Kept(3.0);
            Log($"   SNOW on the deep block: {was * 100f:0} cm against its top before, {storm * 100f:0} after {Time.time - t0:0} s of blizzard");
        }
    }
}
