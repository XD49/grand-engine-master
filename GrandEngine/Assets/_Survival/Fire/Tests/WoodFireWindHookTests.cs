using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // WIND-1 (home 12-29): the live fire's step can read the wind at each place through WoodFire.WindHook. Unset: today's values bit for bit
    // (here: the same as a hook that gives the one wind everywhere, to the last bit). A hook with a calm at one fire and a gale at another
    // gives each its own wind, where today both share one.
    public class WoodFireWindHookTests
    {
        const float Dt = 0.1f;
        static WoodFire TwoFires()
        {
            var f = new WoodFire(new WoodFireSettings());
            foreach (var x in new[] { 0f, 30f })
                for (int k = 0; k < 3; k++)
                {
                    var mid = new Vector3(x + (k - 1) * 0.12f, 0.09f, 0f); var d = Vector3.forward * 0.45f;
                    var p = f.Make(k == 1 ? "branch" : "log", 0.1f, mid - d, mid + d); f.Pieces.Add(p);
                    for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; }
                }
            return f;
        }
        static List<float> Burn(WoodFire f, float s, float wind)
        {
            for (float t = 0f; t < s; t += Dt) f.Step(Dt, Vector2.right, wind);
            var o = new List<float>(); foreach (var p in f.Pieces) foreach (var g in p.S) { o.Add(g.Kg); o.Add(g.Kw); o.Add(g.Heat); o.Add(g.Water); } return o;
        }
        static float KgNear(WoodFire f, float x) { float k = 0f; foreach (var p in f.Pieces) if (Mathf.Abs(p.Mid.x - x) < 5f) k += p.Kg; return k; }

        [Test]
        public void UnsetTheStepIsAsTodayToTheLastBit()
        {
            var today = Burn(TwoFires(), 120f, 4f);
            var hooked = TwoFires(); hooked.WindHook = _ => (Vector2.right, 4f);
            var same = Burn(hooked, 120f, 4f);
            Assert.That(same.Count, Is.EqualTo(today.Count));
            for (int i = 0; i < today.Count; i++) Assert.That(same[i], Is.EqualTo(today[i]), $"value {i}: a hook giving the one wind changes nothing");
            var unset = TwoFires(); unset.WindHook = null; var again = Burn(unset, 120f, 4f);
            for (int i = 0; i < today.Count; i++) Assert.That(again[i], Is.EqualTo(today[i]), $"value {i}: unset");
        }

        [Test]
        public void EachFireTakesTheWindAtItsOwnPlace()
        {
            var one = TwoFires(); Burn(one, 300f, 10f); var calm = TwoFires(); Burn(calm, 300f, 0f);
            var hooked = TwoFires(); hooked.WindHook = q => (Vector2.right, q.x < 15f ? 0f : 10f); Burn(hooked, 300f, 10f);
            Assert.That(KgNear(hooked, 30f), Is.EqualTo(KgNear(one, 30f)).Within(1e-4f), "the windy fire: as with the one wind of 10");
            Assert.That(KgNear(hooked, 0f), Is.EqualTo(KgNear(calm, 0f)).Within(1e-4f), "the calm fire: as with the one wind of 0");
            Assert.That(Mathf.Abs(KgNear(hooked, 0f) - KgNear(one, 0f)), Is.GreaterThan(0.01f), "and not as in the shared gale (the gale cools a fire as much as it feeds it, so no side is asked)");
            foreach (var g in hooked.Groups) if (g.At.x < 15f) Assert.That(g.WindMs, Is.EqualTo(0f), "its fire's wind is its own");
        }
    }
}
