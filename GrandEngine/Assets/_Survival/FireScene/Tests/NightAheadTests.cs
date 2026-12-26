using System;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-WORDS-1 (Lead 12-26): the night's weather asked ahead, and the count that burns through it
    public sealed class NightAheadTests
    {
        // the rule, second by second, as MildWeather runs it (it keeps the night's start in real time), against the rule asked ahead from every 20 s
        [TestCase(1f)] [TestCase(3f)]
        public void AskedAheadItIsTheWeatherThatComes(float scale)
        {
            var st = ScriptableObject.CreateInstance<NightSettings>(); var cs = new DayClockSettings();
            try
            {
                float cyc = DayClock.CycleS(cs), from = DayClock.DayS(cs) - 400f; int n = (int)((cyc - from + 200f) / scale);
                var kind = new WeatherKind[n]; var wind = new float[n]; var fall = new float[n]; var night = new bool[n]; var into = new float[n]; bool was = false; float start = 0f; int blizzard = 0;
                for (int i = 0; i < n; i++) // MildWeather's own lines
                {
                    var m = st.mild; kind[i] = m.kind; wind[i] = m.windMs; night[i] = DayClock.IsNight(cs, from + i * scale); if (night[i] && !was) start = i; was = night[i]; into[i] = i - start;
                    if (night[i] && into[i] < st.duskCalmMin * 60f) { kind[i] = st.duskKind; wind[i] = st.duskWindMs; }
                    else if (night[i]) { kind[i] = st.nightKind; wind[i] = Mathf.Lerp(st.duskWindMs, st.nightWindMs, Mathf.Clamp01((into[i] - st.duskCalmMin * 60f) / Mathf.Max(1f, st.windRiseS))); blizzard++; }
                    fall[i] = kind[i] == m.kind ? m.fallCmH : kind[i] == st.nightKind ? st.nightFallCmH : 0f;
                }
                Assert.Greater(blizzard, 10, "no night in this stretch: the case proves nothing"); int asked = 0, off = 0; float worst = 0f;
                for (int a = 0; a < n; a += 20) for (int b = a; b < n; b++)
                {
                    NightScene.RuleAt(st, cs, Mathf.Repeat(from + a * scale, cyc), scale, night[a], into[a], b - a, out var k, out float w, out float f); asked++;
                    if (k != kind[b] || Mathf.Abs(f - fall[b]) > 1e-4f) off++; else worst = Mathf.Max(worst, Mathf.Abs(w - wind[b]));
                }
                Debug.Log($"FIREWORDS weather ahead, clock x{scale}: asked {asked} times, wrong kind or snow {off} times, wind off by at most {worst:0.00} m/s; {blizzard} s of blizzard");
                Assert.LessOrEqual(off, asked / 200, "asked ahead, the weather is another"); Assert.LessOrEqual(worst, 0.3f, "wind, m/s"); // the frame the night begins in may differ by a second
            }
            finally { UnityEngine.Object.DestroyImmediate(st); }
        }

        sealed class Turns : ITonightWeather { public float At, Wind, Fall; public bool Known = true; public bool Ahead(float inS, out float w, out float f) { w = inS >= At ? Wind : 0f; f = inS >= At ? Fall : 0f; return Known; } }

        // a small fire in a calm that turns to snow after 40 s: the count, made in the calm, against the fire that burns through it
        [Test]
        public void TheCountBurnsThroughTheWeatherToCome()
        {
            const float Dt = 0.1f; float most = 0f;
            foreach (int n in new[] { 1, 2, 3, 4, 6 })
            {
                var go = new GameObject("fire words"); go.SetActive(false);
                try
                {
                    var rig = go.AddComponent<WoodFireRig>(); var w = FireWordsTests.AllAlight(n); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); Assert.IsNotNull(FireWordsTests.Big(w), $"{n} branches: no fire");
                    float Count(ITonightWeather sky) { rig.Tonight = sky; var sim = rig.LastStart(FireWordsTests.Big(w), 0f, 7200f, "test", true); sim.StepS = Dt; rig.LastRun(sim, float.MaxValue); return sim.FlameS; }
                    var turns = new Turns { At = 40f, Fall = 9f }; float calm = Count(null), knows = Count(turns), unknown = Count(new Turns { At = 0f, Fall = 9f, Known = false });
                    float t = 0f, last = 0f; while (t < last + 30f && t < 7200f) { w.Step(Dt, Vector2.zero, 0f, t >= turns.At ? turns.Fall : 0f); t += Dt; foreach (var p in w.Pieces) if (p.AnyBurning) { last = t; break; } }
                    Debug.Log($"FIREWORDS snow in 40 s on {n} branches alight: the count of now {calm:0.0} s, the count that knows it {knows:0.0} s; the fire {last:0.0} s"); most = Mathf.Max(most, calm - knows);
                    Assert.AreEqual(last, knows, 1f, $"{n} branches: the count through the coming snow against the fire"); Assert.AreEqual(calm, unknown, 0.01f, "not known ahead: the weather of now");
                }
                finally { UnityEngine.Object.DestroyImmediate(go); }
            }
            Assert.Greater(most, 5f, "the snow makes no difference to any of them: the case proves nothing");
        }
    }
}
