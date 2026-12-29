using System.Collections.Generic;
using System.Linq;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // SOOT-1: what a fire tells the soot layer, and that listening changes nothing in the fire
    public class FireSootTests
    {
        // Unity keeps one object for the whole class: each test starts with no marks of the one before
        [SetUp]
        public void Clean()
        {
            marks.Clear();
            AshOut.Hook = null;
        }

        [TearDown] public void Off() => AshOut.Hook = null;

        readonly List<(Vector2 at, float r, float a)> marks = new List<(Vector2, float, float)>();
        FireSootCount Count() => new FireSootCount(new FireSootSettings(), (at, r, a) => marks.Add((at, r, a)));
        float Sum => marks.Sum(m => m.a);

        static WoodPiece Lay(WoodFire w, string kind, float cm, float len, Vector3 at, bool alight)
        {
            var p = w.MakeOf(kind, cm, len, 0f, at, at + Vector3.right * len);
            for (int i = 0; alight && i < p.S.Length; i++)
            {
                p.S[i].S = SegState.Burning;
                p.S[i].Heat = 1f;
                p.S[i].Charred = true;
            }
            if (!w.Pieces.Contains(p)) w.Pieces.Add(p);
            return p;
        }

        // the wood does not burn down here: only the minutes are looked at
        static void Burning(WoodFire w, FirePits pits, FireSootCount c, float s)
        {
            for (float t = 0f; t < s; t += 1f)
            {
                pits.Step(w, 1f, true);
                c.Look(w);
            }
        }

        static WoodFire Fire3(out WoodPiece last)
        {
            var w = new WoodFire(new WoodFireSettings { throwP = 0f }) { Snow = new NoSnow() };
            last = null;
            for (int k = 0; k < 3; k++) last = Lay(w, "log", 8f, 0.7f, new Vector3(0f, 0.05f, 0.09f * k), true);
            w.Step(0.1f, Vector2.right, 0f);
            return w;
        }

        sealed class NoSnow : IWoodSnow
        {
            public float SurfaceAt(Vector2 xz) => 0f;
            public float Melt(Vector2 xz, float radius, float metres) => 0f;
            public float ShelterAt(Vector2 xz) => 0f;
        }

        [Test]
        public void ANightOfTenMinutesIsTheFullLookInARingWiderThanTheFire()
        {
            var w = Fire3(out _);
            float r = w.Groups.Max(g => g.Radius);
            Assert.Greater(r, 0f);
            var c = Count();
            c.From(w);
            Burning(w, w.Pits, c, 600f);
            Assert.AreEqual(1f, Sum, 0.06f);
            Assert.GreaterOrEqual(marks.Min(m => m.r), 1.5f * r - 1e-3f);
            Assert.AreEqual(1.5f * Mathf.Max(r, w.Pits.Pits[0].R), marks.Last().r, 0.05f, "past the edge of the hole it has melted");
        }

        [Test]
        public void WhatBurntBeforeIsNotToldTwice()
        {
            var w = Fire3(out _);
            var c = Count();
            Burning(w, w.Pits, c, 300f);
            marks.Clear();
            c.From(w);
            c.Look(w);
            Assert.AreEqual(0, marks.Count);
        }

        [Test]
        public void AStickThatBurnsAloneLeavesASmallMarkPastItsHole()
        {
            var w = new WoodFire(new WoodFireSettings { throwP = 0f }) { Snow = new NoSnow() };
            var p = Lay(w, "stick", 2f, 0.7f, new Vector3(0f, 0.02f, 0f), true);
            w.Step(0.1f, Vector2.right, 0f);
            Assert.AreEqual(1, w.Groups.Count);
            var c = Count();
            Burning(w, w.Pits, c, 300f);
            foreach (var g in p.S) c.Burnt(p, g);
            Assert.Less(marks.Count, 5);
            foreach (var m in marks) Assert.AreEqual(0.6f, m.a);
            Assert.Greater(marks.Last().r, 1.15f * w.Pits.Pits[0].R, "it shows past the hole the stick has melted");
        }

        // burnt in the hand, then only its last part is left, dead
        static WoodPiece Stub(WoodFire w, FireSootCount c, Vector3 at, int left)
        {
            var p = Lay(w, "stick", 2f, 0.7f, at, true);
            p.Held = true;
            c.Look(w);
            for (int i = 0; i < p.S.Length; i++)
            {
                p.S[i].S = i < left ? SegState.Cold : SegState.Ash;
                p.S[i].Kg = i < left ? p.S[i].Kg0 : 0f;
                p.S[i].Heat = 0f;
            }
            c.Look(w);
            p.Held = false;
            return p;
        }

        [Test]
        public void ATorchBurntDownToTheHandLeavesTheMarkOfOnePutDownOnce()
        {
            var w = new WoodFire(new WoodFireSettings { throwP = 0f }) { Snow = new NoSnow() };
            var c = Count();
            var p = Stub(w, c, new Vector3(5f, 0.02f, 0f), 1);
            Assert.AreEqual(0, marks.Count, "none while he holds it");
            var down = Vector3.down * 0.5f;
            p.A += down;
            p.B += down;
            p.Layout();
            c.Look(w);
            Assert.AreEqual(0, marks.Count, "none in the air");
            for (int k = 0; k < 5; k++) c.Look(w);
            Assert.AreEqual(1, marks.Count);
            Assert.AreEqual(0.6f, marks[0].a);
            Assert.AreEqual(0.35f, marks[0].r);
            Assert.AreEqual(p.S[0].At.x, marks[0].at.x, 1e-3f, "where its charred end lies");
        }

        [Test]
        public void AStickTheWindBlewOutOrAStubLaidInAFireLeavesNoMarkOfATorch()
        {
            var w = new WoodFire(new WoodFireSettings { throwP = 0f }) { Snow = new NoSnow() };
            var c = Count();
            var p = Stub(w, c, new Vector3(5f, 0.02f, 0f), 99);
            Assert.Greater(p.Kg, 0f);
            c.Look(w);
            Assert.AreEqual(0, marks.Count, "blown out, whole");
            w = Fire3(out _);
            c = Count();
            c.From(w);
            Stub(w, c, new Vector3(0.2f, 0.2f, 0.09f), 1);
            c.Look(w);
            Assert.AreEqual(0, marks.Count, "in a fire");
        }

        [Test]
        public void WoodBurntThroughAddsUpByItsWeightAndWoodInTheHandLeavesNone()
        {
            var w = new WoodFire(new WoodFireSettings());
            var c = Count();
            float kg = 0f;
            for (int k = 0; k < 6; k++)
            {
                var p = Lay(w, "log", 8f, 0.7f, new Vector3(0f, 0.05f, 0.1f * k), false);
                foreach (var g in p.S)
                {
                    c.Burnt(p, g);
                    kg += g.Kg0;
                }
            }
            Assert.AreEqual(0.98f * kg / 12f, Sum, 0.051f);
            Assert.Greater(Sum, 0f);
            marks.Clear();
            var held = Lay(w, "log", 8f, 0.7f, Vector3.zero, false);
            held.Held = true;
            for (int k = 0; k < 20; k++) foreach (var g in held.S) c.Burnt(held, g);
            Assert.AreEqual(0, marks.Count);
        }

        [Test]
        public void AFireFarAwayCountsUntilItDiedOrUntilNow()
        {
            foreach (var (dies, now, min) in new[] { (400.0, 1000.0, 5f), (4000.0, 700.0, 10f), (100.0, 900.0, 0f) })
            {
                marks.Clear();
                var w = Fire3(out _);
                var page = new WoodFireRig.FrozenPage { FrozenAt = 100.0 };
                page.Pieces.AddRange(w.Pieces);
                page.Fires.Add(new WoodFireRig.FrozenFire { At = new Vector3(0.35f, 0f, 0.09f) - Vector3.one * 5f, DiesAt = dies });
                Count().Back(page, Vector3.one * 5f, now);
                Assert.AreEqual(min * 0.1f, Sum, 1e-4f, $"died at {dies}, back at {now}");
                if (min > 0f) Assert.AreEqual(new Vector2(0.35f, 0.09f).x, marks[0].at.x, 1e-3f);
            }
        }

        // the same fire with and without a listener: every number the same, bit for bit
        [Test]
        public void ListeningChangesNothingInTheFire()
        {
            float told = 0f;
            var a = Burn(null, out int sa);
            var b = Burn((w, p, g) => told += g.Kg, out int sb);
            Assert.AreEqual(a, b);
            Assert.AreEqual(sa, sb);
            Assert.Greater(told, 0f, "the weight is read before it is set to 0");
        }

        static string Burn(System.Action<WoodFire, WoodPiece, WoodSeg> hook, out int steps)
        {
            AshOut.Hook = hook;
            var w = new WoodFire(new WoodFireSettings { throwP = 0f });
            for (int k = 0; k < 5; k++)
            {
                var at = new Vector3(0f, 0.03f + 0.025f * (k / 3), 0.03f * (k % 3));
                var p = w.MakeOf("stick", 2f, 0.7f, 0f, at, at + Vector3.right * 0.7f);
                for (int i = 0; i < p.S.Length; i++)
                {
                    p.S[i].S = SegState.Burning;
                    p.S[i].Heat = 1f;
                }
                if (!w.Pieces.Contains(p)) w.Pieces.Add(p);
            }
            var o = new System.Text.StringBuilder();
            for (steps = 0; steps < 60000 && w.Pieces.Count > 0; steps++)
            {
                w.Step(0.1f, Vector2.right, 0f);
                if (steps % 50 != 0) continue;
                foreach (var p in w.Pieces)
                    foreach (var g in p.S) o.Append((int)g.S).Append(g.Kg.ToString("R")).Append(g.Heat.ToString("R")).Append(' ');
            }
            return o.ToString();
        }
    }
}
