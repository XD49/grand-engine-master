using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // CHARCOAL-1's one line in WoodFire.Step: FuelHeat.Of null is the step as before to the last bit; a kind worth 2 gives twice the heat
    // from the same wood and burns its wood away at the same pace (the heat counts once: not again through Rate)
    public class FuelHeatLineTests
    {
        [TearDown] public void End() => FuelHeat.Of = null;
        static WoodFire Pile()
        {
            var f = new WoodFire(new WoodFireSettings());
            for (int k = 0; k < 3; k++)
            {
                var mid = new Vector3((k - 1) * 0.12f, 0.09f, 0f); var d = Vector3.forward * 0.45f;
                var p = f.Make(k == 1 ? "branch" : "log", 0.1f, mid - d, mid + d); f.Pieces.Add(p);
                for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; }
            }
            return f;
        }
        static List<float> Run(WoodFire f, float secs) { for (float t = 0f; t < secs; t += 0.1f) f.Step(0.1f, Vector2.right, 2f); var o = new List<float>(); foreach (var p in f.Pieces) foreach (var g in p.S) { o.Add(g.Kg); o.Add(g.Kw); o.Add(g.Heat); } return o; }

        [Test]
        public void NullIsAsBeforeAndOneChangesNothing()
        {
            var a = Run(Pile(), 60f); FuelHeat.Of = _ => 1f; var b = Run(Pile(), 60f);
            for (int i = 0; i < a.Count; i++) Assert.That(b[i], Is.EqualTo(a[i]), $"value {i}");
        }

        [Test]
        public void TwiceTheHeatTheSameBurnOff()
        {
            var f1 = Pile(); f1.Step(0.1f, Vector2.right, 2f); float kg1 = 0f, kw1 = 0f; foreach (var p in f1.Pieces) foreach (var g in p.S) { kg1 += g.Kg; kw1 += g.Kw; }
            FuelHeat.Of = _ => 2f;
            var f2 = Pile(); f2.Step(0.1f, Vector2.right, 2f); float kg2 = 0f, kw2 = 0f; foreach (var p in f2.Pieces) foreach (var g in p.S) { kg2 += g.Kg; kw2 += g.Kw; }
            Assert.That(kw2, Is.EqualTo(2f * kw1).Within(1e-3f * kw1), "twice the heat out");
            Assert.That(kg2, Is.EqualTo(kg1).Within(1e-6f), "the wood burns away at the same pace in the step");
        }
    }
}
