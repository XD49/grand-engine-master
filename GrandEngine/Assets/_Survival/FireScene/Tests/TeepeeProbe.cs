using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // PILE-1 teepee (director 12-12): measures only, prints PROBE lines; run it by name (Explicit: not in the suite)
    [Explicit]
    public class TeepeeProbe
    {
        static FireSceneSettings S => ScriptableObject.CreateInstance<FireSceneSettings>();
        static readonly FireWeather Calm = new FireWeather(1f, 0.5f);

        static Burn Lit(BurnSettings B, FireSceneSettings s, int twigs, int logs, float secs)
        {
            var b = new Burn(Vector2.zero, true);
            for (int k = 0; k < twigs; k++) b.Add(FuelPiece.Wood(s.twig.x, s.twig.y, s.deadWet));
            for (int k = 0; k < logs; k++) b.Add(FuelPiece.Wood(s.log.x, s.log.y, s.deadWet));
            int m = 3; b.Strike(B, ref m, Calm); for (float t = 0f; t < secs; t += 1f / 30f) b.Step(B, 1f / 30f, Calm, null);
            return b;
        }

        [Test]
        public void LagFromXToAChange()
        {
            var s = S;
            var kinds = new (string, FuelPiece)[]
            {
                ("twig", FuelPiece.Wood(s.twig.x, s.twig.y, s.deadWet)), ("branch", FuelPiece.Wood(s.branch.x, s.branch.y, s.deadWet)),
                ("log", FuelPiece.Wood(s.log.x, s.log.y, s.deadWet)), ("pole round", FuelPiece.Wood(1.06f, 11f, s.deadWet)),
                ("round 15 kg", FuelPiece.Wood(s.round.x, s.round.y, s.deadWet)), ("damp branch", FuelPiece.Wood(s.branch.x, s.branch.y, s.dampWet)),
            };
            foreach (var (fire, tw, lg, secs) in new[] { ("small", 3, 0, 8f), ("steady", 6, 2, 30f), ("big", 6, 4, 60f) })
                foreach (var (name, p) in kinds)
                {
                    var B = new BurnSettings { DayS = 1800f }; var b = Lit(B, s, tw, lg, secs); float kw0 = b.Kw; b.Add(p); int i = b.Pieces.Count - 1;
                    float tLit = -1f, tKw = -1f, t = 0f;
                    for (; t < 120f && (tLit < 0f || tKw < 0f); t += 1f / 30f)
                    {
                        b.Step(B, 1f / 30f, Calm, null);
                        if (tLit < 0f && i < b.Pieces.Count && b.Pieces[i].Lit) tLit = t;
                        if (tKw < 0f && b.Kw >= kw0 * 1.1f + 0.3f) tKw = t;
                    }
                    Debug.Log($"PROBE lag {fire} ({kw0:0.0} kW) + {name}: lit after {(tLit < 0 ? ">120" : tLit.ToString("0.00"))} s, output +10% after {(tKw < 0 ? ">120" : tKw.ToString("0.00"))} s");
                }
        }

        // the draw proposal: an upright open pile burns its wood faster (burnPerS x draw) and the flame stands taller (view)
        [Test]
        public void DrawFactorBurnTimes()
        {
            var s = S;
            foreach (float draw in new[] { 1f, 1.25f, 1.5f })
            {
                var B = new BurnSettings { DayS = 1800f }; B.burnPerS *= draw; var b = Lit(B, s, 6, 4, 60f);
                for (int i = 0; i < 24; i++)
                {
                    int k = i % 10; var p = k == 9 ? FuelPiece.Wood(s.round.x, s.round.y, s.deadWet) : k % 4 == 0 ? FuelPiece.Wood(s.twig.x, s.twig.y, s.deadWet)
                        : k % 4 == 1 ? FuelPiece.Wood(s.branch.x, s.branch.y, s.deadWet) : k % 4 == 2 ? FuelPiece.Wood(s.log.x, s.log.y, s.deadWet) : FuelPiece.Wood(1.06f, 11f, s.deadWet);
                    b.Add(p); for (float t = 0f; t < 1f; t += 1f / 30f) b.Step(B, 1f / 30f, Calm, null);
                }
                float kg0 = 0f; foreach (var p in b.Pieces) kg0 += p.Kg;
                float t90 = -1f, kwSum = 0f, kwMax = 0f; int n = 0; float tt = 0f;
                for (; tt < 3600f; tt += 1f / 30f)
                {
                    b.Step(B, 1f / 30f, Calm, null); float kg = 0f; foreach (var p in b.Pieces) kg += p.Kg;
                    kwSum += b.Kw; n++; kwMax = Mathf.Max(kwMax, b.Kw);
                    if (kg <= kg0 * 0.1f) { t90 = tt; break; }
                }
                Debug.Log($"PROBE draw x{draw:0.00}: 30-piece feed ({kg0:0.0} kg in the fire) 90% burned after {(t90 < 0 ? ">3600" : (t90 / 60f).ToString("0.0"))} real min, mean {kwSum / Mathf.Max(1, n):0.0} kW, peak {kwMax:0.0} kW");
            }
        }

        // PILE-2: the draw in the rule (burn x max(windFeed, draw)) for 10/30/60 pieces fed one a second in the teepee order
        // (twig, branch, log, pole round; every tenth a round) onto 6 twigs + 4 logs; drawMax 1 = before, 1.5 = after; calm and 8 m/s
        [Test]
        public void DrawInTheRule()
        {
            var s = S;
            foreach (float wind in new[] { 0f, 8f })
            foreach (int feed in new[] { 10, 30, 60 })
            foreach (float dm in new[] { 1f, 1.5f })
            {
                var B = new BurnSettings { DayS = 1800f, drawMax = dm }; var b = Lit(B, s, 6, 4, 60f);
                var wx = wind <= 0f ? Calm : new FireWeather(wind);
                float drawSum = 0f; int dn = 0;
                for (int i = 0; i < feed; i++)
                {
                    int k = i % 10; var p = k == 9 ? FuelPiece.Wood(s.round.x, s.round.y, s.deadWet) : k % 4 == 0 ? FuelPiece.Wood(s.twig.x, s.twig.y, s.deadWet)
                        : k % 4 == 1 ? FuelPiece.Wood(s.branch.x, s.branch.y, s.deadWet) : k % 4 == 2 ? FuelPiece.Wood(s.log.x, s.log.y, s.deadWet) : FuelPiece.Wood(1.06f, 11f, s.deadWet);
                    b.Add(p); for (float t = 0f; t < 1f; t += 1f / 30f) b.Step(B, 1f / 30f, wx, null);
                }
                float kg0 = 0f; foreach (var p in b.Pieces) kg0 += p.Kg;
                float t90 = -1f, kwSum = 0f, kwMax = 0f; int n = 0; float tt = 0f;
                for (; tt < 3600f; tt += 1f / 30f)
                {
                    b.Step(B, 1f / 30f, wx, null); float kg = 0f; foreach (var p in b.Pieces) kg += p.Kg;
                    kwSum += b.Kw; n++; kwMax = Mathf.Max(kwMax, b.Kw); if (n % 30 == 0) { drawSum += b.DrawOf(B); dn++; }
                    if (kg <= kg0 * 0.1f) { t90 = tt; break; }
                }
                Debug.Log($"PROBE rule wind {wind:0} m/s, {feed} fed, drawMax {dm:0.0}: {kg0:0.0} kg in the fire, 90% burned after {(t90 < 0 ? ">60" : (t90 / 60f).ToString("0.0"))} real min, mean {kwSum / Mathf.Max(1, n):0.0} kW, peak {kwMax:0.0} kW, mean draw {drawSum / Mathf.Max(1, dn):0.00}");
            }
        }
    }
}
