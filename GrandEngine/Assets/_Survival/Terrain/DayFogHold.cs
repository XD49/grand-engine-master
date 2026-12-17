using UnityEngine;

namespace GE.Survival.Terrain
{
    // FOG-DAY (Lead 12-17): the land's set day sight wins by day. It writes after the weather's day look (DayLook 6000, the snow
    // ladder 6100) and before the night look (LookTest 6200), which blends from it to the night's own shorter fog at dusk and dawn.
    // Off (TerrainSettings.dayFogEndM 0) = the weather's sight as before. F8's Night1 step writes 4-38 m here too.
    [DefaultExecutionOrder(6150)]
    public sealed class DayFogHold : MonoBehaviour
    {
        public TerrainOne Land;
        void LateUpdate()
        {
            if (!Land || !Land.Ready || !Land.DayFogOn || !RenderSettings.fog) return;
            var f = Land.DayFogNow; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = f.x; RenderSettings.fogEndDistance = Mathf.Max(f.x + 1f, f.y);
        }
    }
}
