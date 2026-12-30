using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // SMOKE-COLOUR-1: the firelight on the smoke's foot at night. The switch changes only what was cut off at 1
    public class SmokeHueTests
    {
        [TearDown] public void Off() => SmokeLight.KeepsHue = false;

        // the night's grey smoke: 0.85 of the night air (LookTest: air x night)
        static readonly Color Night = new Color(0.40f, 0.46f, 0.50f) * 0.513f * 0.85f;
        static float FireAt(float kw) => 0.9f * Mathf.Sqrt(Mathf.Min(kw, 40f) / 14f);

        static (Color head, GradientColorKey[] keys) Smoke(bool on, Color b, float kw, float t0)
        {
            SmokeLight.KeepsHue = on;
            var keys = new GradientColorKey[5];
            var head = SmokeLight.Head(b, FireAt(kw), t0);
            SmokeLight.Keys(keys, b, head, FireAt(kw), t0);
            return (head, keys);
        }
        static bool Same(float kw, Color b, float t0)
        {
            var off = Smoke(false, b, kw, t0);
            var on = Smoke(true, b, kw, t0);
            bool same = off.head.r == on.head.r && off.head.g == on.head.g && off.head.b == on.head.b && off.head.a == on.head.a;
            for (int n = 0; n < 5; n++)
            {
                var p = off.keys[n].color;
                var q = on.keys[n].color;
                same &= p.r == q.r && p.g == q.g && p.b == q.b && off.keys[n].time == on.keys[n].time;
            }
            return same;
        }

        [Test]
        public void ASmallFiresSmokeIsTheSameToTheLastBit()
        {
            int asked = 0;
            float first = 0f;
            for (float kw = 0.1f; kw <= 40f; kw += 0.1f)
            {
                foreach (float t0 in new[] { 0.04f, 0.08f, 0.15f, 0.25f })
                {
                    bool same = Same(kw, Night, t0);
                    if (kw < 11.5f) Assert.IsTrue(same, $"{kw:0.0} kW, foot {t0}");
                    if (kw < 11.5f) asked++;
                    if (!same && first == 0f) first = kw;
                }
            }
            System.Console.WriteLine($"SMOKE-COLOUR: {asked} fires under 11.5 kW the same to the last bit; the first that differs has {first:0.0} kW");
            Assert.Greater(first, 11.5f);
        }

        // steam starts from the whole night air, so it is a little brighter and reaches 1 a little sooner
        [Test]
        public void ASmallFiresSteamIsTheSameToTheLastBit()
        {
            var steam = Night / 0.85f;
            float first = 0f;
            for (float kw = 0.1f; kw <= 40f && first == 0f; kw += 0.1f)
            {
                foreach (float t0 in new[] { 0.04f, 0.08f, 0.15f, 0.25f })
                {
                    if (!Same(kw, steam, t0) && first == 0f) first = kw;
                }
            }
            System.Console.WriteLine($"SMOKE-COLOUR: steam, the first fire that differs has {first:0.0} kW");
            Assert.Greater(first, 10.5f);
        }

        [Test]
        public void ABigFiresSmokeStaysOrangeAllTheWayUp()
        {
            foreach (float kw in new[] { 15f, 20f, 30f, 40f })
            {
                var (head, keys) = Smoke(true, Night, kw, 0.15f);
                string line = $"SMOKE-COLOUR {kw:0} kW, green to red up the smoke, on:";
                for (int n = 0; n < 5; n++)
                {
                    var k = keys[n].color;
                    Assert.LessOrEqual(Mathf.Max(k.r, Mathf.Max(k.g, k.b)), 1f, "a key is a share of the start colour");
                    var c = head * k;
                    var raw = Night + new Color(1f, 0.55f, 0.25f) * FireAt(kw) * (1f / (1f + Mathf.Pow(keys[n].time / 0.15f, 2f)));
                    Assert.AreEqual(raw.g / raw.r, c.g / c.r, 0.002f, $"{kw} kW, key {n}");
                    Assert.AreEqual(raw.b / raw.r, c.b / c.r, 0.002f, $"{kw} kW, key {n}");
                    line += $" {c.g / c.r:0.00}";
                }
                var old = Smoke(false, Night, kw, 0.15f).head;
                System.Console.WriteLine(line + $"; its foot off: {old.g / old.r:0.00}");
            }
        }

        [Test]
        public void OffIsTheOldCut()
        {
            var c = SmokeLight.Lit(new Color(0.15f, 0.16f, 0.19f, 0.5f), 1.52f);
            Assert.AreEqual(1f, c.r);
            Assert.AreEqual(0.16f + 0.55f * 1.52f, c.g, 1e-4f);
            Assert.AreEqual(0.5f, c.a);
        }
    }
}
