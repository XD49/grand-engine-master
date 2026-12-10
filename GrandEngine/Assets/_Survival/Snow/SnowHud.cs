using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Snow
{
    // SNOW-UI-1: how the Survival_Snow HUD shows the cold. Display only: nothing here changes a rule. Pure; the tests read it.
    [Serializable]
    public sealed class SnowHudSettings
    {
        [Tooltip("'Feels like' and the wind readout are the average of this many real seconds (0 = the raw number every frame)")] [Min(0f)] public float averageSeconds = 3f;
        [Tooltip("The shown whole degree only changes once the average is this far past the half-way point (stops -12/-13 flicker)")] [Min(0f)] public float holdBand = 0.3f;
        [Tooltip("Below this open wind (m/s) the readout says calm and shelter is not shown")] [Min(0f)] public float calmMs = 1.5f;
        [Tooltip("Shelter is shown (wind before -> after) only when it takes at least this much wind away, m/s")] [Min(0f)] public float shelterShowMs = 1f;
        [Tooltip("... and at least this share of the open wind (so 15 -> 13 is not shown)")] [Range(0f, 1f)] public float shelterShowShare = 0.2f;
        [Tooltip("Show the wind readout beside 'feels like' (easy to remove later)")] public bool showWind = true;
    }

    // the time-weighted average of the last `Window` seconds (each sample counts for its frame time)
    public sealed class TimeAverage
    {
        public float Window;
        readonly Queue<(float t, float v, float dt)> q = new Queue<(float, float, float)>();
        double sum, weight; float last = float.NaN;
        public TimeAverage(float window) { Window = window; }
        public void Reset() { q.Clear(); sum = weight = 0; last = float.NaN; }
        public float Add(float now, float value, float dt)
        {
            last = value;
            if (Window <= 0f) { Reset(); last = value; return value; }
            if (dt <= 0f) return Value;
            q.Enqueue((now, value, dt)); sum += value * dt; weight += dt;
            while (q.Count > 1 && now - q.Peek().t >= Window) { var o = q.Dequeue(); sum -= o.v * o.dt; weight -= o.dt; }
            return Value;
        }
        public float Value => weight > 1e-6 ? (float)(sum / weight) : (float.IsNaN(last) ? 0f : last);
    }

    public static class SnowHud
    {
        // the whole number to show: keeps `shown` until `value` is more than half a step plus `band` away from it
        public static int Hold(int shown, float value, float band) => Mathf.Abs(value - shown) > 0.5f + band ? Mathf.RoundToInt(value) : shown;

        // where the wind comes FROM, said from where the view looks (yaw in deg, the wind's "toward" in deg, same frame)
        public static string From(float towardDeg, float viewYawDeg)
        {
            float rel = Mathf.DeltaAngle(viewYawDeg, towardDeg + 180f); // 0 = it comes from ahead (into your face)
            int k = Mathf.RoundToInt(Mathf.Repeat(rel, 360f) / 45f) % 8;
            switch (k)
            {
                case 0: return "from ahead";
                case 1: return "from ahead right";
                case 2: return "from the right";
                case 3: return "from behind right";
                case 4: return "from behind";
                case 5: return "from behind left";
                case 6: return "from the left";
                default: return "from ahead left";
            }
        }

        // the wind readout: calm / wind 8 m/s from the left / wind 8 -> 3 m/s from the left (the shelter cut it)
        public static string Wind(SnowHudSettings s, float openMs, float hereMs, string from)
        {
            if (openMs < s.calmMs) return "no wind"; // LEVEL-PACK2/JOB 3: not "calm", which read as the weather preset
            int o = Mathf.RoundToInt(openMs), h = Mathf.RoundToInt(hereMs);
            if (openMs - hereMs >= Mathf.Max(s.shelterShowMs, s.shelterShowShare * openMs) && o != h) return $"wind {o} → {h} m/s {from}";
            return $"wind {h} m/s {from}";
        }
    }
}
