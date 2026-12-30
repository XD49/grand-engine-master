using System.Collections.Generic;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using NUnit.Framework;
using UnityEngine;
using Sig = GE.Survival.Signals.Signals;

namespace GE.Survival.Signals.Tests
{
    public class SignalsTests
    {
        readonly object a = new object(), b = new object(); readonly List<Signal> got = new List<Signal>();
        [SetUp] public void Up() { Sig.Clear(); FireSignals.Clear(); }
        [TearDown] public void Down() { Sig.Clear(); FireSignals.Clear(); }
        List<Signal> Near(SignalKind k, Vector3 at, float m, float now) { Sig.Near(k, at, m, now, got); return got; }
        static WoodGroup G(float x, float kw, bool held = false) => new WoodGroup { At = new Vector3(x, 0f, 0f), Kw = kw, Held = held };

        [Test] public void OffAsTheGameStands() => Assert.IsFalse(Sig.On);

        [Test] public void TwoShotsInOneFrameAreTwo()
        {
            int seen = Sig.Made(SignalKind.Shot);
            Sig.Once(SignalKind.Shot, a, Vector3.zero, 1f, 5f, 3f); Sig.Once(SignalKind.Shot, a, Vector3.zero, 1f, 5f, 3f);
            Assert.AreEqual(2, Sig.Made(SignalKind.Shot) - seen); Assert.AreEqual(2, Near(SignalKind.Shot, Vector3.zero, 1f, 5f).Count); Assert.AreNotEqual(got[0].Id, got[1].Id);
        }
        [Test] public void AShotEndsInTimeButIsStillCounted()
        {
            Sig.Once(SignalKind.Shot, a, Vector3.zero, 1f, 5f, 3f);
            Assert.AreEqual(1, Near(SignalKind.Shot, Vector3.zero, 1f, 7.9f).Count); Assert.AreEqual(0, Near(SignalKind.Shot, Vector3.zero, 1f, 8.1f).Count); Assert.AreEqual(1, Sig.Made(SignalKind.Shot));
        }
        [Test] public void NothingIsKeptForEver()
        {
            for (int i = 0; i < 1000; i++) Sig.Once(SignalKind.Shot, a, new Vector3(i, 0f, 0f), 1f, i * 0.1f, 3f);
            Assert.LessOrEqual(Sig.Live, 32); Assert.AreEqual(1000, Sig.Made(SignalKind.Shot));
        }
        [Test] public void ReachIsMeasuredFlat()
        {
            Sig.Once(SignalKind.Shot, a, new Vector3(3f, 50f, 4f), 1f, 0f, 3f);
            Assert.AreEqual(1, Near(SignalKind.Shot, Vector3.zero, 5.1f, 0f).Count); Assert.AreEqual(0, Near(SignalKind.Shot, Vector3.zero, 4.9f, 0f).Count); Assert.AreEqual(0, Near(SignalKind.Fire, Vector3.zero, 99f, 0f).Count);
        }

        [Test] public void AFireStaysTheSameOneAndLeavesWhenItDies()
        {
            var fires = new List<WoodGroup> { G(0f, 2f), G(10f, 5f) };
            FireSignals.Tell(a, fires, 0f); int id = Near(SignalKind.Fire, Vector3.zero, 2f, 0f).Single().Id;
            fires[0].At = new Vector3(0.4f, 0f, 0f); fires[0].Kw = 3f; FireSignals.Tell(a, fires, 1f);
            var s = Near(SignalKind.Fire, Vector3.zero, 2f, 1f).Single(); Assert.AreEqual(id, s.Id); Assert.AreEqual(3f, s.Strength); Assert.AreEqual(0f, s.From); Assert.AreEqual(2, Sig.Made(SignalKind.Fire));
            fires.RemoveAt(0); FireSignals.Tell(a, fires, 2f);
            Assert.AreEqual(0, Near(SignalKind.Fire, Vector3.zero, 2f, 2f).Count); Assert.AreEqual(1, Sig.Live);
        }
        [Test] public void FiresAreWrittenOnceASecond()
        {
            var fires = new List<WoodGroup> { G(0f, 2f) }; FireSignals.Tell(a, fires, 0f); fires[0].Kw = 9f;
            FireSignals.Tell(a, fires, 0.9f); Assert.AreEqual(2f, Sig.Sum(SignalKind.Fire, Vector3.zero, 2f, 0.9f));
            FireSignals.Tell(a, fires, 1f); Assert.AreEqual(9f, Sig.Sum(SignalKind.Fire, Vector3.zero, 2f, 1f));
        }
        [Test] public void AWriterThatStopsLeavesNoFire()
        {
            FireSignals.Tell(a, new List<WoodGroup> { G(0f, 2f) }, 0f); Assert.AreEqual(0f, Sig.Sum(SignalKind.Fire, Vector3.zero, 2f, 2.6f));
        }
        [Test] public void OneWritersEndLeavesTheOthersAlone()
        {
            Sig.Begin(SignalKind.Fire, a, 0f); Sig.Keep(SignalKind.Fire, a, Vector3.zero, 1f, false, 0f, 9f); Sig.End(SignalKind.Fire, a);
            Sig.Begin(SignalKind.Fire, b, 0f); Sig.End(SignalKind.Fire, b); Assert.AreEqual(1, Sig.Live);
        }
        // the patrol adds up all burning wood within 2 m of a fire's place, a torch in his hand too: the list must give the same sum
        [Test] public void TheSumIsThePatrolsOwnSum()
        {
            var rnd = new System.Random(7);
            for (int t = 0; t < 200; t++)
            {
                var fires = Enumerable.Range(0, 12).Select(_ => new WoodGroup { At = new Vector3((float)rnd.NextDouble() * 6f, (float)rnd.NextDouble(), (float)rnd.NextDouble() * 6f), Kw = (float)rnd.NextDouble() * 3f, Held = rnd.Next(4) == 0 }).ToList();
                float want = 0f; foreach (var g in fires) { var d = g.At - new Vector3(3f, 0f, 3f); d.y = 0f; if (d.magnitude < 2f) want += g.Kw; }
                FireSignals.Tell(a, fires, t); Assert.AreEqual(want, Sig.Sum(SignalKind.Fire, new Vector3(3f, 0f, 3f), 2f, t), 1e-3f); Assert.AreEqual(12, Sig.Live);
            }
        }
        [Test] public void WhatThirtyFiresCost()
        {
            var fires = Enumerable.Range(0, 30).Select(i => G(i * 3f, 2f, i == 0)).ToList(); for (int i = 0; i < 50; i++) FireSignals.Tell(a, fires, i);
            const int N = 5000; long m0 = System.GC.GetAllocatedBytesForCurrentThread(); var w = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < N; i++) FireSignals.Tell(a, fires, 100 + i); w.Stop(); long mem = System.GC.GetAllocatedBytesForCurrentThread() - m0;
            double us = w.Elapsed.TotalMilliseconds * 1000.0 / N; Debug.Log($"SIGNALS cost: 30 fires written in {us:0.0} us, once a second; {mem} bytes of garbage in {N} writes");
            Assert.AreEqual(30, Sig.Live); Assert.Less(us, 500.0);
        }
    }
}
