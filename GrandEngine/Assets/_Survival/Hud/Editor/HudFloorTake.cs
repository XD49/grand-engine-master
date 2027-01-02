using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // PLAY-FIX-17, mend 1, in the play world with the director's rows plus grid.take_floor_on_wall,1: a floor on a wall is taken by the
    // right mouse held, from the side, from above and from below. Every take is a real right mouse hold (the check's virtual mouse, read by
    // the game's own lines) and what went is read from the pieces themselves.
    // FORCED: the builds are set by call; he is set down at each standing place; sticks, stones and the hammer in his pack; a piece that was
    // taken is put back by call before the next hold; the switch is turned by call for the OFF lines.
    public static partial class HudGate
    {
        public static void FloorTake()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            PfDir();
            Begin("floor_take.txt", RunFloorTake());
        }

        // ---- stills of his own view, drawn where the game draws ----
        static string pfDir = "";
        static readonly List<Action> pfDue = new List<Action>();

        struct PfLate { }

        static void PfDir()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-liftStills");
            pfDir = i >= 0 && i + 1 < args.Length ? args[i + 1] : "";
            if (pfDir != "")
                Directory.CreateDirectory(pfDir);
        }

        static void PfHook()
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int i = 0; i < loop.subSystemList.Length; i++)
            {
                if (loop.subSystemList[i].type != typeof(UnityEngine.PlayerLoop.PostLateUpdate))
                    continue;
                var list = loop.subSystemList[i].subSystemList.ToList();
                list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(PfLate), updateDelegate = PfTake });
                loop.subSystemList[i].subSystemList = list.ToArray();
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop);
        }

        static void PfTake()
        {
            foreach (var a in pfDue)
                a();
            pfDue.Clear();
        }

        static IEnumerator PfShot(string name)
        {
            if (pfDir == "" || name == "")
                yield break;
            pfDue.Add(() => PfWrite(name));
            while (pfDue.Count > 0)
                yield return null;
        }

        static bool pfNoCross;

        static void PfWrite(string name)
        {
            var cam = O.Valley.Camera.GetComponent<Camera>();
            var rt = RenderTexture.GetTemporary(1600, 900, 24);
            var old = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = old;
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
            // the crosshair, drawn by the check: the game's own is on the screen only
            for (int k = -14; k <= 14 && !pfNoCross; k++)
                for (int w = -1; w <= 1; w++)
                {
                    t.SetPixel(800 + k, 450 + w, Color.red);
                    t.SetPixel(800 + w, 450 + k, Color.red);
                }
            t.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(pfDir, name + ".png"), t.EncodeToPNG());
            Object.DestroyImmediate(t);
            Log($"   still: {name}.png");
        }

        // ---- the build and his hold ----
        static GridBuild.Slab pfS;
        static int pfRight, pfAll, pfOnWall, pfOffRefused;

        static (int floors, int walls) PfCount() => (pfS.Floors.Count(f => f && f.Standing), pfS.Walls.Count(w => w));

        static Vector3 PfAt(Vector2 k, float y)
        {
            var p = fdG.CellWorld(pfS, k);
            p.y = y;
            return p;
        }

        // one hold of the right mouse at a point. want: "floor", "wall" or "none" (the words say why)
        static IEnumerator PfHold(string what, Vector2 stand, Vector3 look, Vector2Int fk, int flv, string want, string shot = "", bool counted = true)
        {
            var g = fdG;
            if (want != "wall" && !g.FloorAt(pfS, fk, flv))
                g.SetFloor(pfS, fk, flv, g.BaseY(pfS, fk, flv));
            yield return Frames(3);
            var at = Ground(g.CellWorld(pfS, stand));
            var d = look - at;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.5);
            yield return GateInput.LookAt(O.Valley.Camera, look, 0.1f, 200);
            yield return Frames(4);
            yield return GateInput.LookAt(O.Valley.Camera, look, 0.1f, 60);
            yield return Frames(3);
            var fl = g.AimedFloor(out float fd);
            var w = g.AimedWall(fd);
            string on = w ? "the wall" : fl ? "the floor" : "nothing";
            if (w)
                pfOnWall++;
            var before = PfCount();
            int refused = g.Refused;
            yield return PfShot(shot == "" ? "" : shot + "_before");
            yield return RightFor(0, 0.8);
            yield return Frames(6);
            var after = PfCount();
            string went = before.floors - after.floors == 1 && before.walls == after.walls ? "floor" : before.walls - after.walls == 1 && before.floors == after.floors ? "wall" : before.Equals(after) ? "none" : $"{before} -> {after}";
            // with the switch off: on the wall it must be REFUSED in words (a hold that never arrived is no proof), on the floor the floor goes
            bool ok = want == "off" ? (w ? went == "none" && g.Refused > refused && g.LastLine.Contains("a floor rests on it") : went == "floor") : want == "none" ? went == "none" && g.Refused > refused : went == want;
            if (want == "off" && w && ok)
                pfOffRefused++;
            if (counted)
            {
                pfAll++;
                pfRight += ok ? 1 : 0;
            }
            Say(ok, $"REAL HOLD {what}: the crosshair is on {on}; wanted {want}, went {went}; he reads '{g.LastLine}'{(g.Refused > refused ? " (refused)" : "")}");
            yield return PfShot(shot == "" ? "" : shot + "_after");
        }

        static IEnumerator PfSides(string name, Vector2Int k, int lv, string want, bool shots)
        {
            float top = fdG.BaseY(pfS, k, lv);
            float reach = 2.2f;
            foreach (var (n, o) in new[] { ("north", new Vector2(0.3f, 1f)), ("east", new Vector2(1f, 0.3f)), ("south", new Vector2(-0.3f, -1f)), ("west", new Vector2(-1f, -0.3f)) })
            {
                var st = (Vector2)k + o * reach;
                yield return PfHold($"{name}, {n} side, the wall 30 cm under the floor", st, PfAt(k, top - 0.3f), k, lv, want, shots && n == "north" ? name.Replace(' ', '_') + "_side" : "");
                yield return PfHold($"{name}, {n} side, the wall 12 cm under the floor's top", st, PfAt(k, top - 0.12f), k, lv, want);
            }
        }

        static IEnumerator RunFloorTake()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            Say(g && fdBag && GridBuild.FrameOn, $"the builder is there, grid.frame {GridBuild.FrameOn}, grid.foundation {GridBuild.FoundOn}, grid.take_floor_on_wall {FloorOnWall.On} (as the rows say)");
            if (!g || !fdBag || !GridBuild.FrameOn)
                yield break;
            yield return ForestCalm();
            PfHook();
            // no window in batch: the mouse counts as his
            GridBuild.GateLocked = true;
            FdStock();
            var inv = fdBag.Inv;
            if (inv.CountOf(GridBuild.HammerId) == 0)
                inv.AddToBar(GridBuild.HammerId, GridBuild.HammerId);
            int hs = Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
            yield return GateInput.Tap(GateInput.Digit(hs));
            yield return Frames(4);
            Say(g.HammerInHand, "the hammer is in his hand");

            // the flattest free place near him
            var site = forestHe;
            float best = float.MaxValue;
            for (float x = -60f; x <= 60f; x += 4f)
                for (float z = -60f; z <= 60f; z += 4f)
                {
                    var p = Ground(forestHe + new Vector3(x, 0f, z));
                    if (Physics.CheckBox(p + Vector3.up * 1.5f, new Vector3(4f, 1.2f, 4f)))
                        continue;
                    float lo = float.MaxValue, hi = float.MinValue;
                    for (int i = 0; i < 9; i++)
                    {
                        float h = FdH(p.x + (i % 3 - 1) * 3f, p.z + (i / 3 - 1) * 3f);
                        lo = Mathf.Min(lo, h);
                        hi = Mathf.Max(hi, h);
                    }
                    if (hi - lo < best)
                    {
                        best = hi - lo;
                        site = p;
                    }
                }
            pfS = g.FoundBegin(site, 0f);
            g.FoundBlock(pfS, Vector2Int.zero, 0);
            g.FoundRecount(pfS);
            Log($"   the place: {best:0.00} m of relief over 6 m");

            // LOW: one wall on the snow beside the block, one floor on it, as his was
            var k0 = new Vector2Int(1, 0);
            int foot = g.Foot(pfS, k0);
            var low = g.SetWall(pfS, k0, foot);
            int lv = foot + 2;
            Say(low, $"the low wall is set ({g.LastLine}); its top is {g.BaseY(pfS, k0, lv) - Ground(g.CellWorld(pfS, k0)).y:0.00} m over the snow");
            var kAbove = PfAt(k0, g.BaseY(pfS, k0, lv));
            yield return Kept(1);

            Log("--- the switch OFF (his play): the same holds");
            FloorOnWall.On = false;
            yield return PfSides("off low", k0, lv, "off", true);
            foreach (var o in new[] { Vector2.zero, new Vector2(0.2f, 0f), new Vector2(-0.4f, 0f) })
                yield return PfHold($"off low, from above, {o.magnitude * 100f:0} cm off the middle", k0 + new Vector2(0.2f, 1.3f), kAbove + new Vector3(o.x, 0f, o.y), k0, lv, "off");
            Say(pfOffRefused > 0, $"his fault is seen here: {pfOffRefused} holds refused with 'a floor rests on it'");
            var offSum = (pfRight, pfAll, pfOnWall);

            Log("--- the switch ON");
            FloorOnWall.On = true;
            pfRight = pfAll = pfOnWall = 0;
            yield return PfSides("low", k0, lv, "floor", true);
            foreach (var (n, o, s) in new[]
            {
                ("the middle", Vector2.zero, "low_above"), ("20 cm off the middle", new Vector2(0.2f, 0f), ""), ("20 cm off, other way", new Vector2(0f, -0.2f), ""),
                ("40 cm off", new Vector2(-0.4f, 0f), ""), ("the corner", new Vector2(0.42f, 0.42f), ""),
            })
                foreach (var st in new[] { new Vector2(0.2f, 1.3f), new Vector2(1.3f, -0.2f) })
                    yield return PfHold($"low, from above, {n}", k0 + st, kAbove + new Vector3(o.x, 0f, o.y), k0, lv, "floor", st.x < 1f ? s : "");

            // the next hold takes the wall
            var bare = g.FloorAt(pfS, k0, lv);
            if (!bare)
                g.SetFloor(pfS, k0, lv, g.BaseY(pfS, k0, lv));
            yield return PfHold("low, two holds: the first", k0 + new Vector2(0.3f, 2.2f), PfAt(k0, kAbove.y - 0.3f), k0, lv, "floor");
            yield return PfHold("low, two holds: the second", k0 + new Vector2(0.3f, 2.2f), PfAt(k0, kAbove.y - 0.3f), k0, lv, "wall");

            // HIGH: three walls, a floor on top, one more floor beside it; from below
            var k1 = new Vector2Int(0, 1);
            int f1 = g.Foot(pfS, k1);
            for (int i = 0; i < 3; i++)
                g.SetWall(pfS, k1, f1 + 2 * i);
            int hv = f1 + 6;
            yield return Kept(1);
            yield return PfSides("high", k1, hv, "floor", false);
            float hy = g.BaseY(pfS, k1, hv);
            foreach (var (n, o, s) in new[]
            {
                ("the post just under it", new Vector3(0f, -0.15f, 0f), "high_below"), ("the floor's underside", new Vector3(0.3f, -0.08f, 0.3f), ""), ("the floor's edge", new Vector3(0f, -0.04f, 0.46f), ""),
            })
                foreach (var st in new[] { new Vector2(0.9f, 0.9f), new Vector2(-0.9f, 0.9f) })
                    yield return PfHold($"high, from below, {n}", k1 + st, PfAt(k1, hy) + o, k1, hv, "floor", st.x > 0f ? s : "");

            Log("--- what must still be refused, or go");
            yield return PfHold("high, the wall in the middle of three (a wall is on it)", k1 + new Vector2(0.3f, 2.2f), PfAt(k1, g.BaseY(pfS, k1, f1 + 2) + 0.5f), k1, hv, "none");
            var beside = k1 + new Vector2Int(0, 1);
            g.SetFloor(pfS, k1, hv, hy);
            var far = g.SetFloor(pfS, beside, hv, hy);
            Say(far, "a second floor beside it, held by the first");
            yield return PfHold("high, the top wall: a floor beyond hangs on the first floor", k1 + new Vector2(2.2f, 0.2f), PfAt(k1, hy - 0.3f), k1, hv, "none", "refused_floor_beyond");
            yield return PfHold("high, the floor beyond goes first", k1 + new Vector2(0.5f, 2.4f), PfAt(beside, hy - 0.08f) + new Vector3(0.1f, 0f, 0.1f), k1, hv, "floor");
            yield return PfHold("high, then the wall gives the first floor", k1 + new Vector2(2.2f, 0.2f), PfAt(k1, hy - 0.3f), k1, hv, "floor");

            // a stair with a floor on its top step
            var ks = new Vector2Int(-1, 0);
            int fs = g.Foot(pfS, ks);
            var stair = g.SetWall(pfS, ks, fs, 2);
            if (stair && stair.Stair)
            {
                var kt = ks + GridWall.D4[stair.Face];
                int tv = fs + 2;
                var tf = g.SetFloor(pfS, kt, tv, g.BaseY(pfS, kt, tv));
                bool rests = tf && g.FloorRestingOn(stair) == tf;
                Say(rests, $"a floor on a stair's top step is known to rest on it ({(tf ? "set" : g.LastLine)}, dist {(tf ? tf.Dist : -9)})");
                if (rests)
                {
                    var mid = stair.Mid;
                    yield return PfHold("the stair: its floor goes first", (Vector2)ks + new Vector2(0.4f, 2.2f), mid, kt, tv, "floor", "stair");
                    yield return PfHold("the stair: then the stair", (Vector2)ks + new Vector2(0.4f, 2.2f), mid, kt, tv, "wall");
                }
            }
            else
                Log($"   NOT CHECKED: no stair stood here ({g.LastLine})");

            Log($"   SUM: switch OFF, {offSum.pfRight} of {offSum.pfAll} holds as his play has it ({pfOffRefused} refused, the crosshair on the wall); switch ON, {pfRight} of {pfAll} holds did what was wanted ({pfOnWall} of them with the crosshair on the wall, {FloorOnWall.Taken} floors taken through it)");
            Say(errors.Count == err0, $"no errors in play ({errors.Count - err0}): {string.Join(" | ", errors.Skip(err0).Take(3))}");
        }
    }
}
