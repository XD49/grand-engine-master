using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Shepherd.Tests
{
    // SHEPHERD-FIGHT-1: the rollers' moves against a world of boxes. The movement before 2 Jan (roller.ball 0); the ball is in BallTests.cs
    public partial class SwarmMovesTests
    {
        const float Dt = 0.02f;
        sealed class Box { public float X0, X1, Z0, Z1, Top; public BarrierKind Kind; public int Piece; public float Health = 300f; public bool Gone; public bool In(float x, float z, float m = 0f) => !Gone && x > X0 - m && x < X1 + m && z > Z0 - m && z < Z1 + m; }
        sealed class World : IRollerWorld
        {
            public readonly List<Box> B = new List<Box>();
            public float Ground(Vector3 at, float over) { float g = 0f; foreach (var b in B) if (b.In(at.x, at.z) && b.Top <= at.y + over + 1e-3f) g = Mathf.Max(g, b.Top); return g; }
            public bool Ahead(Vector3 feet, Vector3 dir, float reach, float over, out Barrier b)
            {
                b = default; for (float s = 0f; s <= reach; s += 0.05f) { var p = feet + dir * s; foreach (var x in B) if (x.In(p.x, p.z, 0.3f) && x.Top > feet.y + over && !x.In(feet.x, feet.z)) { float l = p.x - x.X0, r = x.X1 - p.x, d = p.z - x.Z0, u = x.Z1 - p.z, m = Mathf.Min(Mathf.Min(l, r), Mathf.Min(d, u)); var o = m == l ? Vector3.left : m == r ? Vector3.right : m == d ? Vector3.back : Vector3.forward; if (s == 0f && Vector3.Dot(dir, o) > -0.1f) continue; b = new Barrier { At = new Vector3(o == Vector3.left ? x.X0 : o == Vector3.right ? x.X1 : p.x, feet.y, o == Vector3.back ? x.Z0 : o == Vector3.forward ? x.Z1 : p.z), Out = o, Top = x.Top, Kind = x.Kind, Piece = x.Piece }; return true; } }
                return false;
            }
            public bool Gnaw(int piece, float harm) { foreach (var b in B) if (b.Piece == piece && !b.Gone && (b.Health -= harm) <= 0f) { b.Gone = true; return true; } return false; }
        }
        static Roller R(int id, float x, float z) => new Roller { Id = id, At = new Vector3(x, 0f, z), Face = Vector3.forward, State = RollerState.Free, Prey = 0 };
        static List<Seen> Him(float x, float y, float z) => new List<Seen> { new Seen { Player = 0, At = new Vector3(x, y, z), There = true, RangeM = 200f, TallM = 1.8f } };
        static Box Block(float top, BarrierKind k, int piece = 0) => new Box { X0 = -2f, X1 = 2f, Z0 = -2f, Z1 = 2f, Top = top, Kind = k, Piece = piece };
        static List<Roller> Many(int c) => Enumerable.Range(0, c).Select(i => R(i + 1, -6f + i * 1.1f, -9f)).ToList();
        static void Run(SwarmMoves m, List<Roller> r, List<Seen> p, float s, Action<float> each = null) { for (float t = 0f; t < s; t += Dt) { foreach (var q in r) q.Goal = p[0].At; m.Step(Dt, r, p); each?.Invoke(t); } }

        [Test] public void OnTheLevelItRollsWindsUpLeapsAndBitesOnce()
        {
            var n = new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }; var m = new SwarmMoves(n, new World()); var r = new List<Roller> { R(1, 0f, -12f) }; float wind = -1f, leap = -1f, bite = -1f; int bites = 0;
            Run(m, r, Him(0f, 0f, 0f), 6f, t => { foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.WindUp && wind < 0f) wind = t; if (e.Kind == SwarmEventKind.Leap && leap < 0f) leap = t; if (e.Kind == SwarmEventKind.Bite) { bites++; if (bite < 0f) bite = t; Assert.AreEqual(14f, e.Harm); Assert.AreEqual(0, e.Player); } } });
            Assert.AreEqual(8f / 2.4f, wind, 0.1f); Assert.AreEqual(0.8f, leap - wind, 0.05f); Assert.That(bite - leap, Is.InRange(0.1f, 0.6f)); Assert.AreEqual(1, bites); // the second leap is not due before 6 s
        }
        [Test] public void AStepAsideInTheLeapSavesHim()
        {
            var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, new World()); var r = new List<Roller> { R(1, 0f, -5f) }; var p = Him(0f, 0f, 0f); int b = 0, l = 0;
            Run(m, r, p, 3f, t => { foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.Leap) { l++; var s = p[0]; s.At += Vector3.right * 2f; p[0] = s; } if (e.Kind == SwarmEventKind.Bite) b++; } }); Assert.AreEqual(1, l); Assert.AreEqual(0, b);
        }
        [Test] public void ARollOnTheMomentSavesHimFromABite()
        {
            foreach (var (since, bites, dodged) in new[] { (0.15f, 0, 1), (0.01f, 0, 1), (0.4f, 1, 0) })
            {
                var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, new World()); var r = new List<Roller> { R(1, 0f, -5f) }; var p = Him(0f, 0f, 0f); var q = p[0]; q.RolledS = since; p[0] = q; int b = 0, d = 0; Run(m, r, p, 3f, t => { b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); d += m.Events.Count(e => e.Kind == SwarmEventKind.Dodged); }); Assert.AreEqual(bites, b, since + " s"); Assert.AreEqual(dodged, d, since + " s");
            }
        }
        [Test] public void NeverMoreThanFiveLeapAtOnce()
        {
            var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, new World()); var r = Many(16); int most = 0; Run(m, r, Him(0f, 0f, 0f), 20f, t => most = Mathf.Max(most, r.Count(q => m.ActOf(q.Id) == RollerAct.WindsUp || m.ActOf(q.Id) == RollerAct.Leaps))); Assert.AreEqual(5, most);
        }
        [Test] public void TheyGoRoundAWallAndDoNotPile()
        {
            foreach (var k in new[] { BarrierKind.Wood, BarrierKind.Stone })
            {
                var w = new World(); w.B.Add(new Box { X0 = -3f, X1 = 3f, Z0 = -0.15f, Z1 = 0.15f, Top = 2.4f, Kind = k, Piece = 7 }); var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, w); var r = Many(8); int bites = 0, piles = 0;
                Run(m, r, Him(0f, 0f, 1.5f), 20f, t => { bites += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); piles += m.Events.Count(e => e.Kind == SwarmEventKind.Pile); }); Assert.Greater(bites, 0, k.ToString()); Assert.AreEqual(0, piles, k.ToString()); Assert.AreEqual(300f, w.B[0].Health);
            }
        }
        [Test] public void HeStandsHighTheHeightComesFromTheNumber()
        {
            foreach (var (c, gets) in new[] { (3, false), (5, false), (6, true), (9, true) })
            {
                var w = new World(); w.B.Add(Block(2.4f, BarrierKind.Stone)); var n = new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }; var m = new SwarmMoves(n, w); var r = Many(c); float over = -1f, high = 0f, first = -1f;
                Run(m, r, Him(0f, 2.4f, 0f), 60f, t => { foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.Over && over < 0f) over = t; if (e.Kind == SwarmEventKind.Joined && first < 0f) first = t; } foreach (var h in m.Heaps) high = Mathf.Max(high, m.HeightOf(h)); });
                Assert.AreEqual(gets, over > 0f, c + " rollers"); if (!gets) Assert.AreEqual(Pile.HeightOf(c, n), high, 0.01f, c + " rollers"); else Assert.GreaterOrEqual(over - first, 5 * 1.5f - 0.1f);
                if (gets) TestContext.Progress.WriteLine($"{c} rollers: the first joins at {first:0.0} s, one is over at {over:0.0} s");
            }
        }
        [Test] public void OverTheTopItBitesHim()
        {
            var w = new World(); w.B.Add(Block(2.4f, BarrierKind.Stone)); var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, w); var r = Many(9); int b = 0; Run(m, r, Him(0f, 2.4f, 0f), 60f, t => b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite)); Assert.Greater(b, 0);
        }
        [Test] public void AKilledLowOneDropsThoseAbove()
        {
            var w = new World(); w.B.Add(Block(4f, BarrierKind.Stone)); var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, w); var r = Many(6); var p = Him(0f, 4f, 0f); for (float t = 0f; t < 40f && (m.Heaps.Count == 0 || m.Heaps[0].Count < 6); t += Dt) Run(m, r, p, Dt);
            Assert.AreEqual(6, m.Heaps[0].Count); r.Remove(r.First(q => q.At.y < 0.1f && m.ActOf(q.Id) == RollerAct.InPile)); int fell = 0; Run(m, r, p, Dt * 2f, t => fell += m.Events.Where(e => e.Kind == SwarmEventKind.PileFell).Sum(e => (int)e.Harm)); Assert.Greater(fell, 0); Assert.AreEqual(5 - fell, m.Heaps[0].Count);
        }
        [Test] public void OntoMetalTheySnapAndNeedNoPile()
        {
            var w = new World(); w.B.Add(Block(2.4f, BarrierKind.Metal)); var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, w); var r = new List<Roller> { R(1, 0f, -6f) }; int b = 0, s = 0; Run(m, r, Him(0f, 2.4f, 0f), 20f, t => { b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); s += m.Events.Count(e => e.Kind == SwarmEventKind.Snapped); Assert.IsEmpty(m.Heaps); }); Assert.Greater(s, 0); Assert.Greater(b, 0);
        }
        [Test] public void WoodUnderHimIsEatenAndThePileFallsWithIt()
        {
            var w = new World(); w.B.Add(Block(6f, BarrierKind.Wood, 9)); var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, w); var r = Many(5); float broke = -1f, two = -1f; bool fell = false;
            Run(m, r, Him(0f, 6f, 0f), 60f, t => { if (two < 0f && m.Events.Count(e => e.Kind == SwarmEventKind.Gnaw) == 2) two = t; Assert.LessOrEqual(m.Events.Count(e => e.Kind == SwarmEventKind.Gnaw), 2); foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.Broke) broke = t; if (e.Kind == SwarmEventKind.PileFell) fell = true; } });
            Assert.Greater(broke, 0f); Assert.IsTrue(fell); Assert.That(broke - two, Is.InRange(20f, 25.1f)); // 300 health, two at 6 a second, one of them some seconds earlier
        }
        [Test] public void ShutInHeIsPiledAtAfterThreeSeconds()
        {
            var w = new World(); foreach (var (x0, x1, z0, z1, k) in new[] { (-3f, 3f, -3f, -2.7f, 1), (-3f, 3f, 2.7f, 3f, 2), (-3f, -2.7f, -3f, 3f, 3), (2.7f, 3f, -3f, 3f, 4) }) w.B.Add(new Box { X0 = x0, X1 = x1, Z0 = z0, Z1 = z1, Top = 2.4f, Kind = BarrierKind.Wood, Piece = k });
            var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, w); var r = Many(8); int b = 0; float pile = -1f; Run(m, r, Him(0f, 0f, 0f), 60f, t => { b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); if (pile < 0f && m.Heaps.Count > 0) pile = t; }); Assert.Greater(pile, 3f); Assert.Less(pile, 25f); Assert.Greater(b, 0);
        }
        static World Shut() { var w = new World(); foreach (var (x0, x1, z0, z1, k) in new[] { (-3f, 3f, -3f, -2.7f, 1), (-3f, 3f, 2.7f, 3f, 2), (-3f, -2.7f, -3f, 3f, 3), (2.7f, 3f, -3f, 3f, 4) }) w.B.Add(new Box { X0 = x0, X1 = x1, Z0 = z0, Z1 = z1, Top = 2.4f, Kind = BarrierKind.Wood, Piece = k }); return w; }
        [Test] public void WithPilesOffTheyEatTheirWayInAndNeverPile()
        {
            var w = Shut(); var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, clipSpeed = 1f, walkMs = 1.2f, pileOn = 0f }, w); var r = Many(8); float broke = -1f, bite = -1f; int most = 0;
            Run(m, r, Him(0f, 0f, 0f), 90f, t => { Assert.IsEmpty(m.Heaps); foreach (var g in m.Events.Where(e => e.Kind == SwarmEventKind.Gnaw).GroupBy(e => e.Piece)) most = Mathf.Max(most, g.Count()); foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.Broke && broke < 0f) broke = t; if (e.Kind == SwarmEventKind.Bite && bite < 0f) bite = t; } });
            Assert.Greater(broke, 25f); Assert.Less(broke, 70f); Assert.Greater(bite, broke); Assert.LessOrEqual(most, 2); TestContext.Progress.WriteLine($"piles off: through the wood after {broke:0} s");
        }
        [Test] public void NobodyKnownNoWoodIsEaten()
        {
            foreach (float on in new[] { 0f, 1f })
            {
                var w = Shut(); var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, clipSpeed = 1f, walkMs = 1.2f, pileOn = on }, w); var r = Many(8); Run(m, r, Him(0f, 0f, 0f), 25f); var was = w.B.Select(b => b.Health).ToArray(); int ate = 0;
                for (float t = 0f; t < 30f; t += Dt) { foreach (var q in r) { q.Prey = -1; q.Goal = Vector3.zero; } m.Step(Dt, r, new List<Seen>()); ate += m.Events.Count(e => e.Kind == SwarmEventKind.Gnaw); }
                Assert.AreEqual(0, ate); CollectionAssert.AreEqual(was, w.B.Select(b => b.Health).ToArray());
            }
        }
        [Test] public void WhenHeLeavesThePileComesApart()
        {
            var w = new World(); w.B.Add(Block(6f, BarrierKind.Stone)); var m = new SwarmMoves(new ShepherdNumbers { rollerBall = 0f, pileOn = 1f, clipSpeed = 1f, walkMs = 1.2f }, w); var r = Many(8); Run(m, r, Him(0f, 6f, 0f), 20f); Assert.Greater(m.Heaps[0].Count, 3); Run(m, r, Him(0f, 0f, 25f), 8f); Assert.IsEmpty(m.Heaps); Run(m, r, Him(0f, 0f, 25f), 20f); foreach (var q in r) Assert.Less(Vector3.Distance(q.At, new Vector3(0f, 0f, 25f)), 8f);
        }
    }
}
