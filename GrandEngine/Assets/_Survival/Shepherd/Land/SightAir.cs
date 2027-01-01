using GE.Survival.Camp;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>How far a machine sees through the air of the moment: the patrol's rows, and what the drawn fog hides at the day's range (the same sum the crash world's patrol makes)</summary>
    public sealed class SightAir
    {
        public SightRows Rows = new SightRows { DayM = 35f, NightM = 18f, ForestDayM = 20f, ForestNightM = 10f, FogShare = 0.6f }; DayFog fog;
        public float Hides(float d)
        {
            if (!RenderSettings.fog) return 0f; if (!fog) fog = Object.FindAnyObjectByType<DayFog>();
            if (RenderSettings.fogMode == FogMode.Linear) return fog && fog.On ? Mathf.Clamp01(fog.ShareAt(d)) : Mathf.Clamp01((d - RenderSettings.fogStartDistance) / Mathf.Max(0.01f, RenderSettings.fogEndDistance - RenderSettings.fogStartDistance));
            float k = RenderSettings.fogDensity * d; return 1f - (RenderSettings.fogMode == FogMode.ExponentialSquared ? Mathf.Exp(-k * k) : Mathf.Exp(-k));
        }
        public float Range(bool night, bool inForest) => Rows.Range(night, Hides(Rows.DayM), inForest);
    }
}
