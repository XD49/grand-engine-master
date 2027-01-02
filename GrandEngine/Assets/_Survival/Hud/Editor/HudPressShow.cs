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
    // GROUND-PRESS-1, for the director: the two problems of the floor on 20 degrees, seen with the player beside them.
    //   THE EDGE: he walks at the downhill edge by W in every open lane, three times over, with grid.press_up_m as it is or as -pressUp says.
    //   THE LONE CUBE: he stands beside the block that stepped a whole metre up (FORCED: put there).
    //   Every still writes where the marked heights lie in the picture, so the labels are put on the measured places.
    public static partial class HudGate
    {
        public static void GroundPressShow()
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
            Begin("ground_press_show.txt", RunGroundPressShow());
        }

        static IEnumerator RunGroundPressShow()
        {
            yield return Play(true);
            yield return ForestBegin();
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            Say(g && fdBag && fdBag.Inv != null && GridBuild.PressOn, "the builder is in the world and the blocks press");
            if (!g || !fdBag || fdBag.Inv == null || !GridBuild.PressOn)
                yield break;
            yield return ForestCalm();
            FdStock();
            var at = GpFind(20f, 20f);
            yield return GpFloor(g, at, GpDownhill(at), "the slope of 20 degrees", "w_20deg", false);
            var s = gpLast;
            if (s == null)
                yield break;
            var turn = Quaternion.Euler(0f, s.Yaw, 0f);
            psDue.Clear();
            PsHook();
            yield return PsLone(g, s, turn);

            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-pressBody") >= 0)
            {
                yield return PsBody(s, turn);
                yield break;
            }
            // one value in one start of the game: the first walk in every lane is on snow no one trod, the second and third on his own trail
            float asItIs = PressSettings.Live.upM;
            var args = Environment.GetCommandLineArgs();
            int ui = Array.IndexOf(args, "-pressUp");
            float up = ui >= 0 ? float.Parse(args[ui + 1], System.Globalization.CultureInfo.InvariantCulture) : asItIs;
            PressSettings.Live.upM = up;
            yield return Kept(2.0);
            for (int walk = 1; walk <= 3; walk++)
                yield return PsEdge(g, s, turn, up);
            PressSettings.Live.upM = asItIs;
        }

        // ---------------- the downhill edge ----------------

        static int psTry;

        static IEnumerator PsEdge(GridBuild g, GridBuild.Slab s, Quaternion turn, float up)
        {
            psTry++;
            var dir = turn * Vector3.forward;
            var across = turn * Vector3.right;
            foreach (float o in new[] { 0f, 1f, -1f, 2f, -2f })
            {
                var goal = s.At + across * o;
                var from = Ground(goal + dir * 6.5f);
                var key = new Vector2Int(Mathf.RoundToInt(o), 2);
                if (!s.Cells.Values.Any(c => c.Block && c.K == key))
                {
                    Log($"   EDGE walk {psTry}, up {up:0.00}, lane {o:0}: no block at the edge here");
                    continue;
                }
                if (!GpClear(from, goal + dir * 1.9f, out string inWay))
                {
                    Log($"   EDGE walk {psTry}, up {up:0.00}, lane {o:0}: NOT ASKED, in the way: {inWay}");
                    continue;
                }
                float yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
                O.Valley.Player.Teleport(from + Vector3.up * 0.1f, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Kept(1.0);
                float Out() => Vector3.Dot(Flat3(O.Valley.Player.transform.position) - Flat3(s.At), dir);
                var edge = goal + dir * 2.5f;
                edge.y = s.Level0;
                string still = $"e{psTry}_up{up * 100f:000}_lane{o:0}";
                bool shot = false;
                float t0 = Time.time;
                GateInput.Hold(Key.W, true);
                while (Time.time - t0 < 8f && Out() > 1.9f)
                {
                    if (!shot && Out() < 3.4f)
                    {
                        shot = true;
                        PsSides(still + "_walks", edge, dir, across, O.Valley.Player.transform.position);
                    }
                    yield return null;
                }
                bool on = Out() <= 1.9f;
                var stood = O.Valley.Player.transform.position;
                float took = Time.time - t0;
                PsSides(still + (on ? "_on" : "_stopped"), edge, dir, across, stood);
                yield return PsTaken();
                GateInput.Hold(Key.W, false);
                yield return Kept(0.6);
                PsSides(still + "_stands", edge, dir, across, O.Valley.Player.transform.position);
                yield return PsTaken();
                Log($"   EDGE walk {psTry}, up {up:0.00}, lane {o:0}: {(on ? $"WALKS ON in {took:0.0} s" : $"STOPPED {Out() - 2.5f:0.00} m before the edge, feet {(s.Level0 - stood.y) * 100f:0} cm under the floor")}; the snow at the edge {(s.Level0 - FdH(edge.x + dir.x * 0.1f, edge.z + dir.z * 0.1f)) * 100f:0} cm under it");
            }
        }

        // the stills are taken after every LateUpdate, where the game draws: before it his body is not yet put in its place
        static readonly List<Action> psDue = new List<Action>();

        struct PsLate { }

        static void PsHook()
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int i = 0; i < loop.subSystemList.Length; i++)
            {
                if (loop.subSystemList[i].type != typeof(UnityEngine.PlayerLoop.PostLateUpdate))
                    continue;
                var list = loop.subSystemList[i].subSystemList.ToList();
                list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(PsLate), updateDelegate = PsTake });
                loop.subSystemList[i].subSystemList = list.ToArray();
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop);
        }

        static void PsTake()
        {
            if (psDue.Count == 0)
                return;
            foreach (var a in psDue)
                a();
            psDue.Clear();
        }

        static IEnumerator PsTaken()
        {
            while (psDue.Count > 0)
                yield return null;
        }

        static void PsSides(string name, Vector3 edge, Vector3 dir, Vector3 across, Vector3 feet)
        {
            var mid = edge + dir * 0.2f;
            foreach (float side in new[] { 1f, -1f })
                foreach (float far in new[] { 3.2f, 5f })
                {
                    var from = mid + across * side * far;
                    from.y = Mathf.Max(edge.y + 0.9f, FdH(from.x, from.z) + 0.7f);
                    var low = edge;
                    low.y = feet.y;
                    PsDue($"{name}_{(side > 0f ? "r" : "l")}{far:0}", mid + Vector3.up * 0.5f, from, ("edge_top", edge), ("edge_feet", low), ("feet", feet), ("head", feet + Vector3.up * 1.8f));
                }
        }

        // where his body is drawn against his feet, frame by frame: on the floor, on far land and up the bank
        static IEnumerator PsBody(GridBuild.Slab s, Quaternion turn)
        {
            var mix = Object.FindAnyObjectByType<AnimMix.MixBody>();
            var pl = O.Valley.Player;
            var dir = turn * Vector3.forward;
            var across = turn * Vector3.right;
            string Line()
            {
                float y = pl.transform.position.y;
                float B(HumanBodyBones b) => (mix.Anim.GetBoneTransform(b).position.y - y) * 100f;
                var clip = mix.Anim.GetCurrentAnimatorClipInfo(0);
                return $"head {B(HumanBodyBones.Head):0} hips {B(HumanBodyBones.Hips):0} toes {B(HumanBodyBones.LeftToes):0}/{B(HumanBodyBones.RightToes):0} body {mix.transform.localPosition.y * 100f:0} hipdrop {mix.HipDrop * 100f:0} lift {mix.Lift * 100f:0} climb {mix.Climbing} crouch {mix.Crouched} hunch {mix.HunchNow:0} {(clip.Length > 0 ? clip[0].clip.name : "-")}";
            }
            foreach (var (name, from) in new[] { ("far land", s.At + across * 14f + dir * 4f), ("the bank", s.At - across * 2f + dir * 6.5f) })
            {
                var g0 = Ground(from);
                float yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
                pl.Teleport(g0 + Vector3.up * 0.1f, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Kept(1.5);
                string got = "";
                psDue.Add(() => got = Line());
                yield return PsTaken();
                Log($"   BODY {name}, standing: {got}");
                GateInput.Hold(Key.W, true);
                float t0 = Time.time;
                float next = 0f;
                while (Time.time - t0 < 6f)
                {
                    if (Time.time - t0 >= next)
                    {
                        next += 0.25f;
                        float at = Time.time - t0;
                        psDue.Add(() => got = Line());
                        yield return PsTaken();
                        Log($"   BODY {name}, {at:0.0} s, {Vector3.Dot(Flat3(pl.transform.position) - Flat3(s.At), dir):0.0} m: {got}");
                    }
                    yield return null;
                }
                GateInput.Hold(Key.W, false);
                yield return Kept(0.5);
            }
        }

        // ---------------- the lone cube ----------------

        static IEnumerator PsLone(GridBuild g, GridBuild.Slab s, Quaternion turn)
        {
            var c = s.Cells.Values.Where(x => x.Block).OrderByDescending(x => x.BlockLv).First();
            var mid = g.CellWorld(s, c.K);
            float top = g.BaseY(s, c.K, c.BlockLv);
            Say(Mathf.Abs(top - s.Level0 - 1f) < 0.01f, $"LONE the block {c.K} stands {top - s.Level0:0.00} m over the floor");
            int n = 0;
            foreach (var k in new[] { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) })
            {
                var nk = c.K + k;
                if (!s.Cells.Values.Any(x => x.Block && x.K == nk && x.BlockLv == 0))
                    continue;
                var stand = g.CellWorld(s, nk);
                stand.y = s.Level0 + 0.1f;
                var look = Flat3(mid) - Flat3(stand);
                float yaw = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg;
                O.Valley.Player.Teleport(stand, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Kept(1.2);
                n++;
                var feet = O.Valley.Player.transform.position;
                var aim = (mid + stand) * 0.5f;
                aim.y = s.Level0 + 0.8f;
                for (int a = 0; a < 8 && Array.IndexOf(Environment.GetCommandLineArgs(), "-pressUp") < 0; a++)
                {
                    var off = turn * Quaternion.Euler(0f, a * 45f + 20f, 0f) * Vector3.forward * 4.2f;
                    var eye = Ground(aim + off);
                    eye.y = Mathf.Max(eye.y, s.Level0) + 1.65f;
                    // the corner of the cube that is nearest to the eye, top and foot
                    var corner = mid;
                    float best = float.MaxValue;
                    foreach (var q in new[] { new Vector3(0.5f, 0f, 0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, -0.5f) })
                    {
                        var p = mid + turn * q;
                        float d = (Flat3(p) - Flat3(eye)).magnitude;
                        if (d >= best)
                            continue;
                        best = d;
                        corner = p;
                    }
                    var hi = corner;
                    hi.y = top;
                    var lo = corner;
                    lo.y = s.Level0;
                    PsDue($"cube_{n}_{a}", aim, eye, ("cube_top", hi), ("cube_foot", lo), ("feet", feet), ("head", feet + Vector3.up * 1.8f));
                }
                yield return PsTaken();
            }
        }

        static void PsDue(string name, Vector3 at, Vector3 from, params (string name, Vector3 p)[] marks) => psDue.Add(() => PsStill(name, at, from, marks));

        // a still, and where the named points lie in it (pixels from the top left)
        static void PsStill(string name, Vector3 at, Vector3 from, params (string name, Vector3 p)[] marks)
        {
            if (flDir == "" || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                return;
            const int w = 1600;
            const int h = 1200;
            var cam = O.Valley.Camera.Cam;
            var tp = cam.transform;
            var p0 = tp.position;
            var r0 = tp.rotation;
            float f0 = cam.fieldOfView;
            tp.position = from;
            tp.rotation = Quaternion.LookRotation(at - from, Vector3.up);
            cam.fieldOfView = 50f;
            var rt = RenderTexture.GetTemporary(w, h, 24);
            var old = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            string told = "";
            foreach (var m in marks)
            {
                var v = cam.WorldToViewportPoint(m.p);
                told += $" {m.name}={v.x * w:0},{(1f - v.y) * h:0}";
            }
            cam.targetTexture = old;
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(w, h, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            t.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(flDir, name + ".png"), t.EncodeToPNG());
            Object.DestroyImmediate(t);
            tp.position = p0;
            tp.rotation = r0;
            cam.fieldOfView = f0;
            Log($"   STILL {name}{told}");
        }
    }
}
