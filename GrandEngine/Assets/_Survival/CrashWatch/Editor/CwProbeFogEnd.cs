using System.Collections;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // FOG-END-1 (office, 12-27): what Unity's fog end is at noon in Survival_Loop, right after DayFog (order 6150) and at frame end, beside
    // DayFog's own tail end and the numbers of its last two lines (the start site's haze, the far shut). Run with -cw40 -cwFogEnd1.
    public static partial class CwProbe
    {
        static bool CwFogEnd1 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwFogEnd1") >= 0;

        [DefaultExecutionOrder(6151)] sealed class FogAfterDayFog : MonoBehaviour { public static float St, En; public static int Frame; void LateUpdate() { St = RenderSettings.fogStartDistance; En = RenderSettings.fogEndDistance; Frame = Time.frameCount; } }
        [DefaultExecutionOrder(32000)] sealed class FogFrameEnd : MonoBehaviour { public static float St, En; public static int Frame; void LateUpdate() { St = RenderSettings.fogStartDistance; En = RenderSettings.fogEndDistance; Frame = Time.frameCount; } }

        static IEnumerator RunFogEnd1()
        {
            fails22 = 0; stuck30 = 0; walked30 = 0f; phase30 = "FOG-END-1";
            yield return Up6(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((r == null || !r.CrashLaid || !T || !T.Ready) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; } }
            var fog = Object.FindAnyObjectByType<DayFog>(); cb30 = Object.FindAnyObjectByType<ColdBody>();
            Say($"=== FOG-END-1, Survival_Loop seed {(T ? T.Seed : -1)}: Unity's fog at noon, clock held ===");
            if (!fog || !T) { Say($"no day fog ({fog != null}) or no world ({T != null})"); End32("NO RUN", "", ""); yield break; }
            var go = new GameObject("FOG-END-1 readers"); go.AddComponent<FogAfterDayFog>(); go.AddComponent<FogFrameEnd>();
            var s = T.Settings; float noon = CrashWatchRig.HourToT(O.DaySettings.clock, 12f);
            Say($"  the land's settings: {s.name}; startSiteOn {s.startSiteOn}, siteHazeM {s.siteHazeM.x:0}/{s.siteHazeM.y:0} m, farRadius {s.farRadius:0} m x farFogShut {s.farFogShut:0.00} = shut {s.farRadius * s.farFogShut:0} m; tail {s.tailNearM:0}-{s.tailFarM:0} m, siteSightMul {s.siteSightMul:0.0}");
            for (int i = 0; i < 6; i++)
            {
                for (float w = 0f; w < 1.5f; w += Time.deltaTime) { O.Clock.Paused = true; O.Clock.Set(noon); if (cb30) cb30.Hold = true; yield return null; }
                Say($"  sample {i + 1} (frame {FogFrameEnd.Frame}): day fog on {fog.On}, night weight {fog.NightW:0.00}, drift {fog.Drift:0.00}, lift {fog.Lift:0.00}, TailEndM {fog.TailEndM:0.0} m; " +
                    $"right after DayFog {FogAfterDayFog.St:0.0}-{FogAfterDayFog.En:0.0} m; at frame end {FogFrameEnd.St:0.0}-{FogFrameEnd.En:0.0} m; " +
                    $"{(Mathf.Approximately(FogAfterDayFog.En, FogFrameEnd.En) && Mathf.Approximately(FogAfterDayFog.St, FogFrameEnd.St) ? "nothing writes after DayFog" : "WRITTEN AFTER DayFog")}");
            }
            Object.Destroy(go);
            End32("FOG READ", "", "");
        }
    }
}
