using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // ROOF-1 (director 12-26): a fire with something solid overhead takes no falling snow; under an edge each part of the wood for itself
    public sealed class SnowOverheadTests
    {
        const float Dt = 0.1f, Fall = 9f; // 3 cm/h x burnSpeed 3, as over a snow ground
        readonly List<GameObject> made = new List<GameObject>();
        [TearDown] public void Away() { foreach (var g in made) if (g) Object.DestroyImmediate(g); made.Clear(); Physics.SyncTransforms(); }

        // a slab 10 cm thick, 3 m up, from x0 to x1
        GameObject Slab(float x0, float x1) { var g = new GameObject("slab"); made.Add(g); var b = g.AddComponent<BoxCollider>(); b.size = new Vector3(x1 - x0, 0.1f, 8f); g.transform.position = new Vector3((x0 + x1) * 0.5f, 3f, 0f); Physics.SyncTransforms(); return g; }
        // one branch alight, along x, its middle at x = 0
        static WoodFire One() { var w = FireWordsTests.AllAlight(1); return w; }
        static float Burn(WoodFire w, float fall) { float t = 0f, last = 0f; while (t < last + 30f && t < 7200f) { w.Step(Dt, Vector2.zero, 0f, fall); t += Dt; foreach (var p in w.Pieces) if (p.AnyBurning) { last = t; break; } } return last; }
        static float Count(WoodFire w, float fall)
        {
            var go = new GameObject("rig"); go.SetActive(false);
            try { var rig = go.AddComponent<WoodFireRig>(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); rig.TonightFallCmH = () => fall; return rig.LastWhole(FireWordsTests.Big(w), 0f, 7200f, Dt).FlameS; }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void UnderASlabTheFireBurnsAsIfNoSnowFellAndTheCountSaysSo()
        {
            float dry = Burn(One(), 0f), open = Burn(One(), Fall); Slab(-4f, 4f);
            var w = One(); w.Overhead = new SnowOverhead(null).At; float said = Count(w, Fall), real = Burn(w, Fall);
            Debug.Log($"ROOF1 one branch: dry {dry:0.0} s, in the snow {open:0.0} s, under a slab {real:0.0} s; the count {said:0.0} s");
            Assert.Greater(dry, open + 5f, "the snow makes no difference: the case proves nothing"); Assert.AreEqual(dry, real, 0.11f, "under the slab"); Assert.AreEqual(real, said, 1f, "the count");
        }

        // the edge over the fire's middle: the parts under it take none, the parts outside take all of it
        [TestCase(1)] [TestCase(2)] [TestCase(4)]
        public void HalfUnderTheEdgeEachPartIsForItself(int n)
        {
            Slab(-4f, 0f); var ray = new SnowOverhead(null); var w = FireWordsTests.AllAlight(n); w.Overhead = ray.At; int under = 0, outside = 0;
            foreach (var p in w.Pieces) foreach (var g in p.S) { if (Mathf.Abs(g.At.x) < 0.01f) continue; Assert.AreEqual(g.At.x < 0f, w.NoFallOn(p, g), $"a part at x {g.At.x:0.00}"); if (g.At.x < 0f) under++; else outside++; }
            Assert.Greater(under, 0); Assert.Greater(outside, 0);
            float said = Count(w, Fall), real = Burn(w, Fall), dry = Burn(FireWordsTests.AllAlight(n), 0f), open = Burn(FireWordsTests.AllAlight(n), Fall);
            Debug.Log($"ROOF1 {n} branches half under the edge: {under} parts under, {outside} outside; no snow {dry:0.0} s, all in the snow {open:0.0} s, half under {real:0.0} s; the count {said:0.0} s; {ray.Rays} rays");
            Assert.AreEqual(real, said, 1f, "the count"); Assert.LessOrEqual(real, dry + 1f); Assert.GreaterOrEqual(real, open - 1f);
        }

        // no DRY-1 roof: wet wood lying cold under the slab, away from any fire, gathers snow as it did and does not dry
        [Test]
        public void ColdWoodUnderTheSlabIsLeftAsItWas()
        {
            Slab(-4f, 4f); WoodPiece Lone(bool roof, out WoodFire w) { w = new WoodFire(null); if (roof) w.Overhead = new SnowOverhead(null).At; var p = w.Make("branch", 0.5f, new Vector3(-0.5f, 0.05f, 0f), new Vector3(0.5f, 0.05f, 0f)); w.Pieces.Add(p); for (int i = 0; i < 6000; i++) w.Step(Dt, Vector2.zero, 0f, Fall); return p; }
            var a = Lone(false, out _); var b = Lone(true, out _); Assert.Greater(a.SnowKg, 0f, "no snow landed: the case proves nothing");
            for (int i = 0; i < a.S.Length; i++) { Assert.AreEqual(a.S[i].SnowKg, b.S[i].SnowKg, "snow on it"); Assert.AreEqual(a.S[i].Water, b.S[i].Water, "water in it"); Assert.IsFalse(b.S[i].Roofed); }
        }

        [Test]
        public void WhatMovesIsNoRoof()
        {
            var at = new Vector3(0.1f, 0.1f, 0.1f); var g = Slab(-4f, 4f); Assert.IsTrue(new SnowOverhead(null).At(at), "a still slab"); Assert.IsFalse(new SnowOverhead(g.transform).At(at), "he himself, or what he carries");
            var rb = g.AddComponent<Rigidbody>(); Physics.SyncTransforms(); Assert.IsFalse(new SnowOverhead(null).At(at), "a loose body"); rb.isKinematic = true; Assert.IsTrue(new SnowOverhead(null).At(at), "a body held still");
            g.AddComponent<Animator>(); Assert.IsFalse(new SnowOverhead(null).At(at), "a monster");
        }
    }
}
