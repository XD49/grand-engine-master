using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WALK-MS-1 (Coder 5): what a frame costs while he goes through the forest, with a drawn 1920x1080 picture: -cw31 -cw38 -cwWalkMs -cwSeed 1.
    // The same line at the same speed each time, so runs with different -mySwitches files can be laid side by side. No pass mark.
    // FORCED: midday, calm, no machines, he is moved along the line (no key), kept warm.
    public static partial class CwProbe
    {
        static bool CwWalkMs => Arg("-cwWalkMs");

        // how busy the other programs of this PC are, and the processor time of this thread alone: a frame time by itself can not tell the game from a neighbour
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern System.IntPtr GetCurrentThread();
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool GetThreadTimes(System.IntPtr thread, out long made, out long ended, out long kernel, out long user);
        static (double pc, double own, double thread) BusySeconds()
        {
            GetSystemTimes(out long i, out long k, out long u); GetThreadTimes(GetCurrentThread(), out _, out _, out long tk, out long tu);
            using var me = System.Diagnostics.Process.GetCurrentProcess();
            return ((k + u - i) * 1e-7, me.TotalProcessorTime.TotalSeconds, (tk + tu) * 1e-7);
        }

        // which fire switch the script time goes to: he walks the line six times and one switch after the other is off for a second (-cwFireParts),
        // so every switch is measured on the same ground in the same minutes. The time is that of all Update calls, not of the frame.
        static IEnumerator FireParts(System.Action<float> put)
        {
            var sw = new (string name, System.Action<bool> set)[] {
                ("fire.rocks", v => GE.Survival.FireScene.FireRocks.On = v), ("fire.hot_stones", v => GE.Survival.FireScene.HotStones.On = v),
                ("fire.words", v => GE.Survival.FireScene.WoodFireRig.FireWordsOn = v), ("fire.log_turn", v => GE.Survival.FireScene.WoodBodies.LogTurnOn = v),
                ("fire.fat_sticks", v => GE.Survival.Fire.WoodFire.FatSticksOn = v), ("fire.burn_signs", v => GE.Survival.FireScene.BurnSigns.On = v),
                ("fire.torch", v => GE.Survival.Loop.LoopTorch.On = v), ("fire.charcoal", v => GE.Survival.Loop.LoopCharcoal.On = v) };
            int n = sw.Length + 2; var ms = new List<double>[n]; for (int i = 0; i < n; i++) ms[i] = new List<double>();
            var set = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); Check22(set != null, $"the wood's rig is there: {(set ? set.W.Pieces.Count : 0)} pieces, {(set ? set.W.Groups.Count : 0)} fires, cold wood sleeps {(set ? set.W.Set.coldWoodSleeps : false)}, cobbles near {GE.Survival.FireScene.FireRocks.Near.Count}");
            put(40f); float w = Time.realtimeSinceStartup + 8f; while (Time.realtimeSinceStartup < w) { put(40f); yield return null; }
            using var upd = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Scripts, "BehaviourUpdate", 1);
            int most = 0, slot0 = -1, since = 0;
            for (int pass = 0; pass < 6; pass++)
            {
                float t0 = Time.realtimeSinceStartup, s;
                while ((s = Time.realtimeSinceStartup - t0) < 40f)
                {
                    int slot = (int)s, v = (slot * 3 + pass * 7) % n; // 0: all on, 1: all off, then one off at a time
                    if (slot != slot0) { slot0 = slot; since = 0; for (int i = 0; i < sw.Length; i++) sw[i].set(v == 0 || v > 1 && v - 2 != i); }
                    put(40f + s * 5f); yield return null; since++; most = Mathf.Max(most, GE.Survival.FireScene.FireRocks.Near.Count);
                    if (since > 3) ms[v].Add(upd.LastValue * 1e-6);
                }
            }
            foreach (var x in sw) x.set(true);
            for (int i = 0; i < n; i++) { ms[i].Sort(); Say($"  FIREPART {(i == 0 ? "all on" : i == 1 ? "all eight off" : sw[i - 2].name + " off")}: Update calls mean {ms[i].Average():0.00} ms, middle {ms[i][ms[i].Count / 2]:0.00}, quiet tenth under {ms[i][ms[i].Count / 10]:0.00}, frames {ms[i].Count}"); }
            Say($"  most cobbles near him on the way {most}");
        }

        static IEnumerator WalkMsRun()
        {
            Say($"=== WALK-MS-1, seed {T.Seed} ===");
            float tw = Time.realtimeSinceStartup;
            while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null;
            CrashWatchPatrol.ProbeHold = true;
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; Time.captureFramerate = 0;
            var cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>();
            var cam = Cam(); var old = cam.targetTexture;
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.RGB111110Float); cam.targetTexture = rt;
            var forest = T.Gen.Valley.Forest;
            var from = new Vector2(T.Player.transform.position.x, T.Player.transform.position.z);
            var way = ((forest != null ? forest.Centre : from + Vector2.up * 300f) - from).normalized;
            Check22(forest != null, $"a forest on this land; the line goes from {from} along {way}, {rt.width}x{rt.height} drawn on {SystemInfo.graphicsDeviceName}");
            float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            void Put(float m)
            {
                var at = from + way * m;
                T.Player.Teleport(new Vector3(at.x, T.Player.SupportHeight(at.x, at.y) + 0.1f, at.y), yaw);
                T.Player.Controller.Move(Vector3.down * 0.3f);
                T.Camera.Yaw = yaw; T.Camera.Pitch = 8f;
                if (cold) cold.Warmth = 100f;
                if (CrashWatchPatrol.I && CrashWatchPatrol.I.Swarm && CrashWatchPatrol.I.Swarm.Alive > 0) CrashWatchPatrol.I.Swarm.Clear();
            }
            var watched = new List<(string name, Unity.Profiling.ProfilerRecorder rec)>(); double[] sums = null;
            IEnumerator Leg(string name, float seconds, float start, float speed)
            {
                Put(start);
                float settle = Time.realtimeSinceStartup + 8f; while (Time.realtimeSinceStartup < settle) { Put(start); yield return null; }
                var ms = new List<float>(); float t0 = Time.realtimeSinceStartup, s;
                var b0 = BusySeconds();
                while ((s = Time.realtimeSinceStartup - t0) < seconds)
                {
                    Put(start + s * speed); yield return null; ms.Add(Time.unscaledDeltaTime * 1000f);
                    for (int i = 0; i < watched.Count; i++) sums[i] += watched[i].rec.LastValue;
                }
                var b1 = BusySeconds(); double took = Time.realtimeSinceStartup - t0, own = b1.own - b0.own;
                ms.Sort();
                Say($"  WALKMS {name}: mean {ms.Average():0.00} ms, middle {ms[ms.Count / 2]:0.00}, 95 of 100 under {ms[(int)(ms.Count * 0.95f)]:0.0}, slowest {ms[ms.Count - 1]:0}, frames {ms.Count}, over 50 ms {ms.Count(m => m > 50f)}; quiet tenth under {ms[ms.Count / 10]:0.00}, main thread at work {(b1.thread - b0.thread) * 1000.0 / ms.Count:0.00} ms, cores in use by other programs {(b1.pc - b0.pc - own) / took:0.0}");
                for (int i = 0; i < watched.Count; i++) sums[i] /= ms.Count;
            }
            if (Arg("-cwFireParts")) { yield return FireParts(Put); cam.targetTexture = old; rt.Release(); yield break; }
            yield return Leg("standing", 10f, 40f, 0f);
            yield return Leg("walk first time", 40f, 40f, 5f);
            yield return Leg("walk again", 40f, 40f, 5f);
            // a third walk that names what the time goes into; the watching itself costs time, so its frame time is not for comparing
            var hs = new List<Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle>(); Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetAvailable(hs);
            foreach (var h in hs)
            {
                var d = Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetDescription(h);
                bool time = d.UnitType == Unity.Profiling.ProfilerMarkerDataUnit.TimeNanoseconds, count = d.Category.Name == "Render" && d.Name.EndsWith("Count");
                if (!time && !count) continue;
                var o = Unity.Profiling.ProfilerRecorderOptions.Default; if (time) o |= Unity.Profiling.ProfilerRecorderOptions.CollectOnlyOnCurrentThread;
                var rc = new Unity.Profiling.ProfilerRecorder(h, 1, o); rc.Start(); watched.Add(((time ? "ms " : "n ") + d.Name, rc));
            }
            sums = new double[watched.Count];
            yield return Leg("walk watched", 40f, 40f, 5f);
            for (int i = 0; i < watched.Count; i++) { double v = watched[i].name.StartsWith("ms ") ? sums[i] * 1e-6 : sums[i]; if (v > 0.005) Say($"  WALKPART {v:0.000} {watched[i].name}"); watched[i].rec.Dispose(); }
            watched.Clear();
            // proof that the picture was really drawn
            RenderTexture.active = rt; var tex = new Texture2D(1920, 1080, TextureFormat.RGBAFloat, false); tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); RenderTexture.active = null;
            float lo = 9f, hi = 0f; foreach (var c in tex.GetPixels32()) { float g = c.g / 255f; lo = Mathf.Min(lo, g); hi = Mathf.Max(hi, g); }
            Check22(hi - lo > 0.2f, $"the picture is drawn: from {lo:0.00} to {hi:0.00} bright");
            Object.DestroyImmediate(tex); cam.targetTexture = old; rt.Release();
        }
    }
}
