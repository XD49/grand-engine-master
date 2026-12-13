using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Weather
{
    // WX-SIM: which climate where, by distance from the start (m). Now one entry: the mild start zone. Later harsher zones further
    // out, with no code change. Between two entries the profile is the nearer-below one (a front keeps the profile it started with).
    [CreateAssetMenu(menuName = "Survival/Climate map", fileName = "ClimateMap")]
    public sealed class ClimateMap : ScriptableObject
    {
        [System.Serializable] public struct Zone { [Tooltip("From this distance from the start, m")] public float fromM; public ClimateProfile profile; }
        public List<Zone> zones = new List<Zone>();

        public ClimateProfile At(float distanceM)
        {
            ClimateProfile best = null; float bestFrom = float.MinValue;
            foreach (var z in zones) if (z.profile && z.fromM <= distanceM && z.fromM >= bestFrom) { best = z.profile; bestFrom = z.fromM; }
            if (!best) foreach (var z in zones) if (z.profile) { best = z.profile; break; }
            return best;
        }
    }
}
