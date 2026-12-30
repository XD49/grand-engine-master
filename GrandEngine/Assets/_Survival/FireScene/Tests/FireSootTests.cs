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
        // the soot on the snow at a place, by the layer's own rule: full to half a mark's radius, thinning out to nothing at it
        float Soot(Vector2 at)
        {
            at = new Vector2(Mathf.Round(at.x * 4f) / 4f, Mathf.Round(at.y * 4f) / 4f);
            float sum = 0f;
            foreach (var m in marks)
            {
                float f = Mathf.Clamp01((1f - (m.at - at).magnitude / m.r) * 2f);
                sum += m.a * f * f * (3f - 2f * f);
            }
            return sum;
        }
        float Ring(Vector2 mid, float r)
        {
            float sum = 0f;
            for (int k = 0; k < 24; k++) sum += Soot(mid + r * new Vector2(Mathf.Cos(k * Mathf.PI / 12f), Mathf.Sin(k * Mathf.PI / 12f)));
            return sum / 24f;
        }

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
        public void ANightOfTenMinutesIsTheFullLookJustPastTheEdgeOfTheHole()
        {
            var w = Fire3(out _);
            var c = Count();
            c.From(w);
            Burning(w, w.Pits, c, 600f);
            var pit = w.Pits.Pits[0];
            Assert.Greater(pit.R, 0.8f, "the hole has grown");
            Debug.Log($"hole {pit.R:0.00} m; soot past its edge: " + string.Join("  ", new[] { 0.15f, 0.3f, 0.5f, 0.8f, 1.1f, 1.5f }.Select(d => $"+{d:0.00} m {Ring(pit.At, pit.R + d):0.00}")));
            Assert.Greater(Ring(pit.At, pit.R + 0.15f), 0.85f);
            Assert.Less(Ring(pit.At, pit.R + 0.15f), 1.05f, "no cell is told twice");
            Assert.Greater(Ring(pit.At, pit.R + 0.15f), Ring(pit.At, pit.R + 0.5f) + 0.2f);
            Assert.Greater(Ring(pit.At, pit.R + 0.4f), 0.3f);
            Assert.Less(Ring(pit.At, pit.R + 0.9f), 0.12f);
            Assert.AreEqual(0f, Ring(pit.At, pit.R + 1.6f), 1e-4f);
        }

        static FireSootSettings Rows() => new FireSootSettings { perMin = 0.075f, most = 0.75f, edgeM = 2f };

        // SOOT-RING-1, the Lead's ruling: one night leaves dark grey, never solid black, and more nights no more
        [Test]
        public void ANightLeavesDarkGreyAndThreeNightsNoMore()
        {
            var w = Fire3(out _);
            var c = new FireSootCount(Rows(), (at, r, a) => marks.Add((at, r, a)), Soot);
            c.From(w);
            Burning(w, w.Pits, c, 600f);
            var pit = w.Pits.Pits[0];
            Assert.AreEqual(0.73f, Ring(pit.At, pit.R + 0.15f), 0.06f);
            Burning(w, w.Pits, c, 1200f);
            for (float d = 0f; d < 3f; d += 0.25f) Assert.Less(Ring(pit.At, pit.R + d), 0.77f, $"{d:0.00} m out");
        }

        // new snow hides it: a fire that burns on brings it back, at its own pace
        [Test]
        public void WhatNewSnowHidComesBackSlowly()
        {
            var w = Fire3(out _);
            var c = new FireSootCount(Rows(), (at, r, a) => marks.Add((at, r, a)), Soot);
            c.From(w);
            Burning(w, w.Pits, c, 900f);
            marks.Clear();
            Burning(w, w.Pits, c, 120f);
            var pit = w.Pits.Pits[0];
            Assert.That(Ring(pit.At, pit.R + 0.15f), Is.InRange(0.08f, 0.35f), "two minutes");
            Burning(w, w.Pits, c, 600f);
            Assert.AreEqual(0.73f, Ring(pit.At, pit.R + 0.15f), 0.08f);
        }

        // the ring is round, no corners: how far the grey reaches is about the same every way, in calm air
        [Test]
        public void TheRingIsRound()
        {
            var w = Fire3(out _);
            var c = new FireSootCount(Rows(), (at, r, a) => marks.Add((at, r, a)), Soot);
            c.From(w);
            Burning(w, w.Pits, c, 600f);
            var pit = w.Pits.Pits[0];
            var far = new List<float>();
            for (int k = 0; k < 12; k++)
            {
                // a sector of 30 degrees: its mean reach
                float sum = 0f;
                for (int j = 0; j < 6; j++)
                {
                    float a = (k * 30f + j * 5f) * Mathf.Deg2Rad;
                    float d = 0f;
                    while (d < 4f && Soot(pit.At + (pit.R + d) * new Vector2(Mathf.Cos(a), Mathf.Sin(a))) > 0.3f) d += 0.05f;
                    sum += d;
                }
                far.Add(sum / 6f);
            }
            Assert.Less(far.Max() - far.Min(), 0.6f, string.Join(" ", far.Select(x => x.ToString("0.00"))));
        }

        // SOOT-RING-1: five minutes at twice that pace leave a grey ring that is gone at about 3 m, darker downwind
        [Test]
        public void FiveMinutesLeaveAGreyRingThatFadesOutToThreeMetres()
        {
            var w = Fire3(out _);
            var c = new FireSootCount(new FireSootSettings { perMin = 0.15f, edgeM = 2f }, (at, r, a) => marks.Add((at, r, a)));
            Burning(w, w.Pits, c, 300f);
            var mid = w.Pits.Pits[0].At;
            Assert.AreEqual(0.73f, Ring(mid, 1f), 0.1f);
            Assert.AreEqual(0.46f, Ring(mid, 2f), 0.1f);
            Assert.Less(Ring(mid, 3f), 0.05f);
            marks.Clear();
            w = Fire3(out _);
            c.From(w);
            c.Wind = Vector2.right;
            Burning(w, w.Pits, c, 300f);
            var pit = w.Pits.Pits[0];
            Assert.Greater(Side(pit, 1f, 1f), 1.5f * Side(pit, -1f, 1f));
        }

        // at every minute the snow just past the edge is the darkest there is outside the hole
        [Test]
        public void TheRingGoesOutWithTheHole()
        {
            var w = Fire3(out _);
            var c = Count();
            float first = 0f;
            for (int min = 1; min <= 10; min++)
            {
                Burning(w, w.Pits, c, 60f);
                var pit = w.Pits.Pits[0];
                if (min == 1) first = pit.R;
                float edge = Ring(pit.At, pit.R + 0.15f);
                Assert.Greater(edge, 0.8f * (0.1f * min - 0.05f), $"minute {min}");
                for (float d = 0.4f; d < 1.6f; d += 0.2f) Assert.Less(Ring(pit.At, pit.R + d), edge, $"minute {min}, {d:0.0} m out");
            }
            Assert.Greater(w.Pits.Pits[0].R, first + 0.1f);
        }

        [Test]
        public void TheRingIsRaggedAndReachesFurtherDownwind()
        {
            var w = Fire3(out _);
            var c = Count();
            Burning(w, w.Pits, c, 600f);
            var pit = w.Pits.Pits[0];
            var round = new List<float>();
            for (int k = 0; k < 24; k++) round.Add(Soot(pit.At + (pit.R + 0.5f) * new Vector2(Mathf.Cos(k * Mathf.PI / 12f), Mathf.Sin(k * Mathf.PI / 12f))));
            Assert.Greater(round.Max() - round.Min(), 0.25f);
            float calm = Side(pit, 1f) - Side(pit, -1f);
            marks.Clear();
            w = Fire3(out _);
            c = Count();
            c.Wind = Vector2.right;
            Burning(w, w.Pits, c, 600f);
            Assert.Greater(Side(w.Pits.Pits[0], 1f) - Side(w.Pits.Pits[0], -1f), calm + 0.1f);
        }
        // the mean on one side of the hole, this far past its edge
        float Side(FirePits.Pit pit, float x, float past = 0.5f)
        {
            float sum = 0f;
            for (int k = -4; k <= 4; k++) sum += Soot(pit.At + (pit.R + past) * new Vector2(x * Mathf.Cos(k * 0.15f), Mathf.Sin(k * 0.15f)));
            return sum / 9f;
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
            foreach (var m in marks) Assert.AreEqual(1.5f, m.a);
            var pit = w.Pits.Pits[0];
            Assert.Greater(Ring(pit.At, pit.R + 0.1f), 0.8f, "black past the hole the stick has melted");
            Assert.AreEqual(0f, Ring(pit.At, pit.R + 1f), 1e-4f);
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
            Assert.AreEqual(1.5f, marks[0].a);
            Assert.AreEqual(0.5f, marks[0].r);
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
        public void WoodBurntThroughInAFireDarkensItsRing()
        {
            var w = Fire3(out var last);
            var c = Count();
            w.Pits.Step(w, 1f, true);
            c.Look(w);
            for (int k = 0; k < 10; k++) foreach (var g in last.S) c.Burnt(last, g);
            Assert.AreEqual(0, marks.Count, "told at the next look");
            c.Look(w);
            var pit = w.Pits.Pits[0];
            Assert.AreEqual(10f * 0.98f * last.S.Sum(g => g.Kg0) / 12f, Ring(pit.At, pit.R + 0.1f), 0.1f);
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
                Assert.AreEqual(min * 0.1f, Soot(new Vector2(0.35f, 0.09f)), 0.02f, $"died at {dies}, back at {now}");
                if (min == 0f) Assert.AreEqual(0, marks.Count);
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
