using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Dig2;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // GROUND-PRESS-1: he digs beside a pressed floor: where the land was cut, where it was raised, and on land nothing moved.
    //   REAL: the number key that takes the shovel, the look by the mouse, the swing, its reach and its strike.
    //   FORCED: where he stands, the shovel in his pack, the held button (a batch run has no locked mouse).
    //   THE PICK IS NOT IN THE GAME YET: no thing of the pack digs as a pick. The check puts it in his hands; the swing and the strike are the game's.
    public static partial class HudGate
    {
        public static void GroundPressDig()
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
            Begin("ground_press_dig.txt", RunGroundPressDig());
        }

        static IEnumerator RunGroundPressDig()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            Say(g && fdBag && fdBag.Inv != null && GridBuild.PressOn && O.Dig && O.Dig.Ready, "the builder and the digging are in the world and the blocks press");
            if (!g || !fdBag || fdBag.Inv == null || !GridBuild.PressOn || !O.Dig)
                yield break;
            yield return ForestCalm();
            FdStock();
            var at = GpFind(10f, 20f);
            float yaw = GpDownhill(at);
            yield return GpFloor(g, at, yaw, "the slope of 10 degrees", "s_10deg", false);
            var s = gpLast;
            if (s == null)
                yield break;
            var turn = Quaternion.Euler(0f, s.Yaw, 0f);
            var spots = new (string name, Vector3 off)[]
            {
                ("cut", new Vector3(0f, 0f, -3.4f)),
                ("raised", new Vector3(0f, 0f, 3.4f)),
                ("unmoved", new Vector3(9f, 0f, 0f)),
            };
            var depth = new Dictionary<string, float>();
            foreach (bool pick in new[] { false, true })
            {
                if (!pick)
                    yield return PdShovelOut();
                else
                    yield return PdShovelAway();
                foreach (var (name, off) in spots)
                {
                    // the pick beside the shovel's hole, not in it
                    var spot = PdClear(s.At + turn * (off + new Vector3(pick ? 1.3f : -1.3f, 0f, 0f)), turn);
                    yield return PdDig(s, name, spot, pick, depth);
                }
            }
            foreach (string t in new[] { "shovel", "pick" })
            {
                bool have = spots.All(x => depth.ContainsKey(t + x.name));
                if (!have)
                {
                    Say(false, $"DIG the {t} dug on all three");
                    continue;
                }
                float a = depth[t + "cut"];
                float b = depth[t + "raised"];
                float c = depth[t + "unmoved"];
                Say(Mathf.Min(a, Mathf.Min(b, c)) > 0.02f, $"DIG the {t} goes in: cut side {a * 100f:0} cm, raised side {b * 100f:0} cm, unmoved {c * 100f:0} cm");
            }

            // one more block beside the holes presses the land anew: what he dug stays dug
            var gd = O.Valley.Ground;
            var was = new Dictionary<Vector2Int, float>();
            for (int j = 0; j < gd.Nz; j++)
                for (int i = 0; i < gd.Nx; i++)
                    if (gd.EditAt(i, j).Ground != 0f)
                        was[new Vector2Int(i, j)] = gd.EditAt(i, j).Ground;
            int had = g.BlocksOf(s);
            string why = "";
            foreach (var k in new[] { new Vector2Int(3, 1), new Vector2Int(3, 0), new Vector2Int(-3, 1), new Vector2Int(-3, 0) })
                if (g.BlocksOf(s) == had && g.BlockOk(s, k, out _, out why))
                    g.FoundSet(0, s, k, s.At, s.Yaw);
            yield return Kept(1.5);
            Say(g.BlocksOf(s) == had + 1, $"DIG one more block goes down beside the dug floor ({(g.BlocksOf(s) == had + 1 ? "set" : why)})");
            int lost = was.Count(x => Mathf.Abs(gd.EditAt(x.Key.x, x.Key.y).Ground - x.Value) > 0.001f);
            Say(was.Count > 0 && lost == 0, $"DIG what he dug is still dug after the land was pressed anew ({was.Count} dug points, {lost} changed)");
            FlStillFrom("s_dug_all", s.At, s.At + turn * new Vector3(8f, 6f, -7f));
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }

        // the nearest place to the one asked for with no trunk, stone or wood on it and an open stand beside it
        static Vector3 PdClear(Vector3 want, Quaternion turn)
        {
            foreach (float o in new[] { 0f, 0.5f, -0.5f, 1f, -1f })
            {
                var p = Ground(want + turn * Vector3.right * o);
                if (!Physics.CheckSphere(p + Vector3.up * 1.1f, 0.8f, ~0, QueryTriggerInteraction.Ignore))
                    return p;
            }
            return Ground(want);
        }

        static IEnumerator PdShovelOut()
        {
            var inv = fdBag.Inv;
            if (inv.CountOf(ShovelTool.ThingId) == 0)
                inv.AddToBar(ShovelTool.ThingId, ShovelTool.ThingId);
            int at = Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == ShovelTool.ThingId);
            if (at >= 0 && at < inv.BarSlots && inv.Selected != at)
                yield return GateInput.Tap(GateInput.Digit(at));
            yield return Frames(6);
            Say(ShovelTool.InHand && O.Dig.Tool == Dig2Tool.Shovel, $"DIG the shovel is in his hand by the number key (place {at + 1})");
        }

        static IEnumerator PdShovelAway()
        {
            fdBag.Inv.Selected = Array.FindIndex(fdBag.Inv.Slots, x => x.Empty);
            yield return Frames(6);
            O.Dig.SelectTool(Dig2Tool.Pick);
            Say(!ShovelTool.InHand && O.Dig.Tool == Dig2Tool.Pick, "DIG FORCED: the pick is in his hands (the game has no pick yet)");
        }

        static IEnumerator PdDig(GridBuild.Slab s, string name, Vector3 spot, bool pick, Dictionary<string, float> depth)
        {
            var d = O.Dig;
            var gd = O.Valley.Ground;
            string tool = pick ? "pick" : "shovel";
            string key = tool + name;
            var away = name == "unmoved" ? Vector3.Cross(Vector3.up, Flat3(spot - s.At).normalized) : Flat3(spot - s.At).normalized;
            var stand = Ground(spot + away * 1.5f);
            float yaw = Mathf.Atan2(spot.x - stand.x, spot.z - stand.z) * Mathf.Rad2Deg;
            O.Valley.Player.Teleport(stand + Vector3.up * 0.05f, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(1.5);
            gd.Nearest(spot.x, spot.z, out int pi, out int pj);
            float moved = gd.LandAt(pi, pj);
            float[] Read(bool ground)
            {
                var a = new float[225];
                for (int j = 0; j < 15; j++)
                    for (int i = 0; i < 15; i++)
                    {
                        float x = spot.x + (i - 7) * 0.2f;
                        float z = spot.z + (j - 7) * 0.2f;
                        a[j * 15 + i] = ground ? d.Fine.GroundHeight(x, z) : d.Fine.SurfaceHeight(x, z);
                    }
                return a;
            }
            var top0 = Read(false);
            var gr0 = Read(true);
            float snow = top0[112] - gr0[112];
            int st0 = d.Strikes;
            int sw0 = d.Swings;
            var eye = spot + away * 2.6f + Quaternion.Euler(0f, 90f, 0f) * away * 1.6f + Vector3.up * 1.9f;
            FlStillFrom($"s_{tool}_{name}_1", spot - Vector3.up * 0.4f, eye);
            yield return GateInput.LookAt(O.Valley.Camera, spot, 0.6f, 160);
            string said = "";
            float heap = 0f;
            for (int n = 0; n < (pick ? 1 : 3); n++)
            {
                float until = Time.time + (pick ? 8f : 1.2f);
                while (Time.time < until && (!pick || d.Strikes - st0 < 6))
                {
                    if (pick)
                    {
                        d.Stowed = false;
                        d.Hold = true;
                    }
                    else
                        ShovelTool.GateHold = true;
                    Keep();
                    yield return null;
                }
                ShovelTool.GateHold = false;
                d.Hold = false;
                if (pick)
                    break;
                // the load goes to the side, so the hole stays open to see
                yield return GateInput.LookAt(O.Valley.Camera, spot + Quaternion.Euler(0f, 90f, 0f) * away * 4f, 0.4f, 100);
                yield return Kept(1.0);
                yield return GateInput.LookAt(O.Valley.Camera, spot, 0.4f, 100);
            }
            yield return Kept(1.2);
            said = d.Status;
            var top1 = Read(false);
            var gr1 = Read(true);
            float deep = 0f;
            float soil = 0f;
            for (int i = 0; i < 225; i++)
            {
                deep = Mathf.Max(deep, top0[i] - top1[i]);
                soil = Mathf.Max(soil, gr0[i] - gr1[i]);
                heap = Mathf.Max(heap, top1[i] - top0[i]);
            }
            depth[key] = deep;
            var feet = O.Valley.Player.transform.position;
            // his feet are a ball of 0.35 m: in a narrow pit it rests on the walls, so the nearest firm snow under it is asked
            float over = 9f;
            for (float x = -0.3f; x <= 0.31f; x += 0.1f)
                for (float z = -0.3f; z <= 0.31f; z += 0.1f)
                {
                    float r2 = x * x + z * z;
                    if (r2 <= 0.1225f)
                        over = Mathf.Min(over, feet.y + 0.35f - Mathf.Sqrt(0.1225f - r2) - gd.FirmHeight(feet.x + x, feet.z + z));
                }
            Log($"   DIG {tool}, {name}: the land here was moved {moved:+0.00;-0.00;0.00} m and {snow:0.00} m of snow lies on it; {d.Swings - sw0} swings, {d.Strikes - st0} strikes: the top went down {deep:0.00} m at most, the soil {soil:0.00} m, a heap of {heap:0.00} m; he stands {over * 100f:0} cm over the firm snow{(said == "" ? "" : $"; it says '{said}'")}");
            bool rightLand = name == "cut" ? moved < -0.05f : name == "raised" ? moved > 0.05f : Mathf.Abs(moved) < 0.005f;
            Say(rightLand, $"DIG {tool}, {name}: this is {name} land ({moved:+0.00;-0.00;0.00} m)");
            Say(Mathf.Abs(over) < 0.15f, $"DIG {tool}, {name}: he neither hangs nor sinks");
            FlStillFrom($"s_{tool}_{name}_2", spot - Vector3.up * 0.4f, eye);
        }
    }
}
