using System;
using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // GROUND-PRESS-1, the bank behind a cut near 2 m in real play: how steep, can he walk out, and what it looks like, eased out over
    // grid.press_blend_m as before and over grid.press_blend_deep_m. Two rows are FORCED onto the floor's level up the hill, which no player can do:
    // a real cut this deep is rare, and only the bank is asked here.
    public static partial class HudGate
    {
        public static void GroundPressBank()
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
            Begin("ground_press_bank.txt", RunGroundPressBank());
        }

        static IEnumerator RunGroundPressBank()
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
            float live = PressSettings.Live.blendDeepM;
            // the looks first, on snow nobody has trodden; then the walks
            foreach (var (blend, walk) in new[] { (live, false), (PressSettings.Live.blendM, false), (live, true), (PressSettings.Live.blendM, true) })
            {
                PressSettings.Live.blendDeepM = blend;
                g.FoundSet(0, null, default, at, yaw);
                yield return null;
                var s = g.Slabs[g.Slabs.Count - 1];
                for (int j = 2; j >= -4; j--)
                    for (int i = -2; i <= 2; i++)
                    {
                        var k = new Vector2Int(i, j);
                        if (k == Vector2Int.zero)
                            continue;
                        g.FoundBlock(s, k, 0);
                        g.PressSquare(s, k);
                        g.FoundRecount(s);
                        yield return null;
                    }
                // he stands on the floor, as in play: the snow at the trees' feet is drawn again only near him
                O.Valley.Player.Teleport(g.CellWorld(s, new Vector2Int(0, 1)) + Vector3.up * 0.1f, s.Yaw);
                yield return Kept(6.0);
                yield return walk ? PbWalk(g, s, blend) : PbLook(g, s, blend);
                g.ClearBuilds();
                yield return Kept(1.5);
            }
            PressSettings.Live.blendDeepM = live;
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }

        static IEnumerator PbLook(GridBuild g, GridBuild.Slab s, float blend)
        {
            var hill = PrDir(s, Vector2Int.down);
            var side = PrDir(s, Vector2Int.right);
            var mid = g.CellWorld(s, new Vector2Int(0, -4));
            mid.y = s.Level0;
            var gd = O.Valley.Ground;
            float cut = 0f;
            Log($"   BANK eased over {blend:0.#} m. Each place: the land's move / the snow against the seed's / the surface over the floor, cm. Across: to the side of the middle; down: up the hill");
            for (float z = 0f; z <= 6f; z += 0.5f)
            {
                string line = $"   {z:0.0} m:";
                for (float x = -5f; x <= 5f; x += 0.5f)
                {
                    var p = mid + hill * z + side * x;
                    gd.Nearest(p.x, p.z, out int i, out int j);
                    float land = gd.LandAt(i, j);
                    float snow = gd.SurfaceAt(i, j) - LandPress.Natural(gd, i, j) - land;
                    cut = Mathf.Min(cut, land);
                    line += $" {land * 100f:0}/{snow * 100f:0}/{(FdH(p.x, p.z) - s.Level0) * 100f:0}";
                }
                Log(line);
            }
            float steep = 0f;
            for (int i = -2; i <= 2; i++)
                steep = Mathf.Max(steep, PrSteep(g, s, new Vector2Int(i, -4), hill, out _));
            Log($"   BANK eased over {blend:0.#} m: cut {-cut:0.00} m at most, {steep:0} degrees at its steepest (his limit {O.Valley.Player.Controller.slopeLimit:0})");
            if (blend > PressSettings.Live.blendM)
                Say(steep < 57f, $"the bank of a cut {-cut:0.0} m deep is no steeper than 57 degrees ({steep:0})");
            PsDue($"bank_{blend:0}m_side", mid + hill, mid + side * 6f - hill + Vector3.up * 2.5f, ("bank", mid + hill));
            PsDue($"bank_{blend:0}m_front", mid + hill, mid - hill * 5f + Vector3.up * 1.8f, ("bank", mid + hill));
            yield return PsTaken();
        }

        static IEnumerator PbWalk(GridBuild g, GridBuild.Slab s, float blend)
        {
            var hill = PrDir(s, Vector2Int.down);
            foreach (int i in new[] { 0, 1, -1, 2, -2 })
            {
                var from = g.CellWorld(s, new Vector2Int(i, -4));
                from.y = s.Level0 + 0.1f;
                yield return PrWalk(from, hill, 5f, $"eased over {blend:0.#} m, from the block ({i}, -4) out up the hill");
            }
        }
    }
}
