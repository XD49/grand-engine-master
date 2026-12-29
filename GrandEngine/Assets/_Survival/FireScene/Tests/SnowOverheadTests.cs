using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // ROOF-1 (director 12-26): a fire with something solid overhead takes no falling snow; under an edge each part of the wood for itself
    public sealed class SnowOverheadTests
    {
        sealed class Shot : MonoBehaviour, GE.Survival.Core.IHit { public void Hit(float dmg, Vector3 point, bool weakPoint) { } }
        const float Dt = 0.1f, Fall = 9f; // 3 cm/h x burnSpeed 3, as over a snow ground
        readonly List<GameObject> made = new List<GameObject>();
        [TearDown] public void Away() { foreach (var g in made) if (g) Object.DestroyImmediate(g); made.Clear(); Physics.SyncTransforms(); }

        // a slab 10 cm thick, 3 m up, from x0 to x1
        GameObject Slab(float x0, float x1, float deep = 8f) { var g = new GameObject("slab"); made.Add(g); var b = g.AddComponent<BoxCollider>(); b.size = new Vector3(x1 - x0, 0.1f, deep); g.transform.position = new Vector3((x0 + x1) * 0.5f, 3f, 0f); Physics.SyncTransforms(); return g; }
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

        // stored wood (director 12-26: a roof keeps the falling snow off everything under it): cold wood under the slab gathers none, wood beside it gathers as it did; many pieces are asked over some frames, not all at once
        [Test]
        public void StoredWoodUnderARoofGathersNoSnow()
        {
            Slab(-4f, 4f); float t = 0f; var ray = new SnowOverhead(null) { Clock = () => t }; WoodPiece Lay(WoodFire w, float x, float z) { var p = w.Make("branch", 0.5f, new Vector3(x - 0.5f, 0.05f, z), new Vector3(x + 0.5f, 0.05f, z)); w.Pieces.Add(p); return p; }
            var r = new WoodFire(null) { Overhead = ray.At, OverheadStored = ray.AtStored }; var o = new WoodFire(null); var under = new List<WoodPiece>(); for (int k = 0; k < 12; k++) under.Add(Lay(r, -2f + 0.3f * k, -3f + 0.5f * k)); var beside = Lay(r, 7f, 0f); var was = Lay(o, 7f, 0f); int most = 0;
            for (int i = 0; i < 6000; i++) { int n = ray.Rays; t += Dt; r.Step(Dt, Vector2.zero, 0f, Fall); o.Step(Dt, Vector2.zero, 0f, Fall); most = Mathf.Max(most, ray.Rays - n); }
            float worst = 0f; foreach (var p in under) worst = Mathf.Max(worst, p.SnowKg); Debug.Log($"ROOF1 stored wood, 10 min of snow: beside the roof {beside.SnowKg * 1000f:0.0} g on it (no roof function {was.SnowKg * 1000f:0.0}), the most on 12 pieces under it {worst * 1000f:0.00} g; {ray.Rays} looks, at most {most} in a step");
            Assert.Greater(was.SnowKg, 0.01f); Assert.AreEqual(was.SnowKg, beside.SnowKg, was.SnowKg * 20f / 6000f, "beside the roof (TRUNK-MERGE-1: cold wood sleeps and takes its snow every 16 steps, its turn set by its id: up to one turn apart)"); Assert.Less(worst, 0.02f * was.SnowKg); Assert.LessOrEqual(most, SnowOverhead.StoredLooks);
        }

        // more stored wood than the answers once kept (4096 squares): once each is known to lie under the roof, none is told otherwise again
        [Test]
        public void MuchStoredWoodStaysUnderItsRoof()
        {
            Slab(-20f, 20f, 40f); float t = 0f; var ray = new SnowOverhead(null) { Clock = () => t }; const int N = 5000; int known = 0, lost = 0, most = 0; var yes = new bool[N];
            for (int f = 0; f < 1200; f++) { t += 1f / 60f; int n = ray.Rays; for (int i = 0; i < N; i++) { bool v = ray.AtStored(new Vector3(-9f + 0.25f * (i % 72), 0.05f, -9f + 0.25f * (i / 72))); if (v && !yes[i]) { yes[i] = true; known++; } else if (!v && yes[i]) lost++; } most = Mathf.Max(most, ray.Rays - n); }
            Debug.Log($"ROOF1 much stored wood: {known} of {N} squares known under the roof, lost again {lost} times, at most {most} looks a frame, {ray.Rays} looks in 20 s"); Assert.AreEqual(N, known); Assert.AreEqual(0, lost); Assert.LessOrEqual(most, SnowOverhead.StoredLooks);
        }

        // the roof goes while the fire burns (taken down, or burnt away): the fire is snowed on from then, and a count made after says so
        [Test]
        public void TheRoofGoesAndTheFireAndTheCountFollow()
        {
            float t = 0f; var slab = Slab(-4f, 4f); var w = One(); w.Overhead = new SnowOverhead(null) { Clock = () => t }.At; float before = Count(w, Fall);
            for (; t < 20f; t += Dt) w.Step(Dt, Vector2.zero, 0f, Fall); Assert.IsTrue(w.Pieces[0].AnyBurning, "out under the roof"); float still = Count(w, Fall);
            Object.DestroyImmediate(slab); Physics.SyncTransforms(); t += SnowOverhead.KeepS; float after = Count(w, Fall), gone = t, last = t;
            for (; t < last + 30f && t < 7200f; t += Dt) { w.Step(Dt, Vector2.zero, 0f, Fall); if (w.Pieces[0].AnyBurning) last = t + Dt; }
            Debug.Log($"ROOF1 the roof goes at 20 s: the count at the start {before:0.0} s, just before {still:0.0} s, after {after:0.0} s; the fire burnt {last - gone:0.0} s more");
            Assert.Greater(still, after + 5f, "the roof made no difference: the case proves nothing"); Assert.AreEqual(last - gone, after, 1f, "the count without the roof");
        }

        // a fire just outside the mouth: the edge 20 cm from its nearest end
        [Test]
        public void JustOutsideTheMouthItTakesAllTheSnow()
        {
            float open = Burn(One(), Fall), dry = Burn(One(), 0f); Slab(-4f, -0.5f); var w = One(); w.Overhead = new SnowOverhead(null).At; foreach (var g in w.Pieces[0].S) Assert.IsFalse(w.NoFallOn(w.Pieces[0], g), $"a part at x {g.At.x:0.00}");
            float said = Count(w, Fall), real = Burn(w, Fall); Debug.Log($"ROOF1 just outside the mouth: {real:0.0} s, in the open {open:0.0} s, dry {dry:0.0} s; the count {said:0.0} s"); Assert.AreEqual(open, real, 0.01f); Assert.AreEqual(real, said, 1f);
        }

        // the count's copy holds only the wood near the fire: a roof whose wood lies far outside it is still a roof for the count
        [Test]
        public void ABuiltRoofOutsideTheCountsCopyStillCounts()
        {
            var w = One(); for (int k = 0; k < 9; k++) { var p = w.MakeOf("log", 20f, 6f, 0.1f, new Vector3(-3f, 6f, -0.8f + 0.2f * k), new Vector3(3f, 6f, -0.8f + 0.2f * k)); p.Fixed = true; w.Pieces.Add(p); } w.Overhead = new SnowOverhead(null) { Wood = w }.At;
            var go = new GameObject("rig"); go.SetActive(false); int inCopy = 0; float said;
            try { var rig = go.AddComponent<WoodFireRig>(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); rig.TonightFallCmH = () => Fall; rig.Last.coldCounts = true; var sim = rig.LastWhole(FireWordsTests.Big(w), 0f, 7200f, Dt); said = sim.FlameS; foreach (var p in sim.F.Pieces) if (p.Fixed) inCopy++; }
            finally { Object.DestroyImmediate(go); }
            float dry = Burn(One(), 0f), open = Burn(One(), Fall), real = Burn(w, Fall); Debug.Log($"ROOF1 a built roof 6 m up: {inCopy} of its 9 logs in the count's copy; the count {said:0.0} s, the fire {real:0.0} s, dry {dry:0.0} s, in the snow {open:0.0} s");
            Assert.AreEqual(0, inCopy, "the roof is in the copy: the case proves nothing"); Assert.Greater(dry, open + 5f); Assert.AreEqual(dry, real, 0.11f); Assert.AreEqual(real, said, 1f);
        }

        // built wood is a roof, loose wood is none: the lean-to's own 21 pieces, built and then all let loose where they are
        [Test]
        public void ABuiltLeanToIsARoofAndLooseWoodIsNone([Values(0f, 20f, 45f, 70f)] float yaw)
        {
            var lt = new Build.LeanTo(Vector3.zero, yaw, (x, z) => 0f); var turn = Quaternion.Euler(0f, yaw, 0f); var w = new WoodFire(null); foreach (var s in lt.Slots) { var p = w.MakeOf("log", s.MinCm, s.LenM, 0.1f, s.A, s.B); p.Fixed = true; w.Pieces.Add(p); }
            string Map(out int under, out int all) { var o = new SnowOverhead(null) { Wood = w }; var sb = new System.Text.StringBuilder(); under = all = 0; for (float z = 1.125f; z > -0.6f; z -= 0.25f) { for (float x = -1.375f; x < 1.5f; x += 0.25f) { bool u = o.At(turn * new Vector3(x, 0.05f, z)); bool inside = Mathf.Abs(x) < 1f && z > 0.2f && z < 0.8f; if (inside) { all++; if (u) under++; } sb.Append(u ? '#' : '.'); } sb.Append('\n'); } return sb.ToString(); }
            string built = Map(out int n, out int of); foreach (var p in w.Pieces) if (p.Cm <= Build.LeanTo.CoverCm + 0.01f) p.Fixed = false; Map(out int bare, out _); foreach (var p in w.Pieces) p.Fixed = false; string loose = Map(out int none, out _);
            Debug.Log($"ROOF1 a lean-to turned {yaw}: {n} of {of} squares inside are under it, {bare} with no cover on the poles, {none} when all its wood is loose\n{built}");
            Assert.AreEqual(of, n, "inside a finished lean-to"); Assert.AreEqual(0, none); Assert.IsFalse(loose.Contains("#"), "loose wood is no roof");
        }

        [Test]
        public void WhatMovesIsNoRoof()
        {
            var at = new Vector3(0.1f, 0.1f, 0.1f); var g = Slab(-4f, 4f); Assert.IsTrue(new SnowOverhead(null).At(at), "a still slab"); var box = g.GetComponent<BoxCollider>(); box.isTrigger = true; Physics.SyncTransforms(); Assert.IsFalse(new SnowOverhead(null).At(at), "a trigger: the wind boxes, an item's box"); box.isTrigger = false; Physics.SyncTransforms(); Assert.IsFalse(new SnowOverhead(g.transform).At(at), "he himself, or what he carries");
            var rb = g.AddComponent<Rigidbody>(); Physics.SyncTransforms(); Assert.IsFalse(new SnowOverhead(null).At(at), "a loose body"); rb.isKinematic = true; Assert.IsFalse(new SnowOverhead(null).At(at), "a body moved by hand: a raider's box"); Object.DestroyImmediate(rb); Physics.SyncTransforms(); Assert.IsTrue(new SnowOverhead(null).At(at), "the still slab again");
            var hit = g.AddComponent<Shot>(); Assert.IsFalse(new SnowOverhead(null).At(at), "what the gun can hit: a breaker (the real one is in the walk)"); Object.DestroyImmediate(hit); Assert.IsTrue(new SnowOverhead(null).At(at), "the still slab again");
            g.AddComponent<Animator>(); Assert.IsFalse(new SnowOverhead(null).At(at), "an animated body");
        }
    }
}
