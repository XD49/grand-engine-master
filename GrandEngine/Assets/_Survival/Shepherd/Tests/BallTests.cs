using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Shepherd.Tests
{
    // ROLLER-FEEL-1: the roller as a ball. His words of 2 Jan, one test each
    public partial class SwarmMovesTests
    {
        static ShepherdNumbers B() => new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f };
        static Vector3 Eye(Roller r) => r.Turn * Vector3.forward;
        static List<Vector3> Path(SwarmMoves m, Roller r, List<Seen> p, float s, Action<float> each = null, List<Roller> all = null) { var l = new List<Vector3> { r.At }; Run(m, all ?? new List<Roller> { r }, p, s, t => { l.Add(r.At); each?.Invoke(t); }); return l; }
        static float Ms(List<Vector3> l, int i) => Vector3.Distance(l[i], l[i - 1]) / Dt;

        [Test] public void BallItStartsSlowGetsFasterAndRunsDownToAStop()
        {
            var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -20f); float look = -1f, still = -1f; var l = Path(m, r, Him(0f, 0f, 0f), 10f, t => { if (m.Events.Any(e => e.Kind == SwarmEventKind.WindUp)) look = t; if (look >= 0f && still < 0f && m.VelocityOf(1).magnitude < 0.01f) still = t; if (m.Events.Any(e => e.Kind == SwarmEventKind.Locks)) still = Mathf.Max(still, 0f); });
            float half = 0f, full = 0f; for (int i = 1; i < l.Count; i++) { float v = Ms(l, i); if (half == 0f && v > 1.2f) half = i * Dt; if (full == 0f && v > 2.3f) full = i * Dt; if (i * Dt < look + 0.02f) Assert.Less(Mathf.Abs(v - Ms(l, Mathf.Max(1, i - 1))), 0.06f, "no jump in its speed"); }
            Assert.Less(Ms(l, 5), 0.15f); Assert.Greater(half, 0.8f); Assert.Less(full - half, half, "the second half of its speed comes faster"); Assert.Greater(still - look, 1f, "it runs down"); float stop = Flat.Dist(l[(int)(still / Dt) + 1], Vector3.zero); Assert.AreEqual(n.rollerStopM, stop, 0.5f); TestContext.Progress.WriteLine($"half speed after {half:0.0} s, full after {full:0.0}; runs down in {still - look:0.0} s and stands {stop:0.0} m from him");
        }
        [Test] public void BallItTurnsAsFarAsItWentAndItsEyeRollsWithIt()
        {
            var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -30f); r.Prey = -1; var p = new List<Seen>(); float least = 1f, most = -1f; var all = new List<Roller> { r }; for (float t = 0f; t < 8f; t += Dt) { r.Goal = Vector3.zero; var was = r.At; var q = r.Turn; m.Step(Dt, all, p); float d = Flat.Dist(was, r.At), deg = Vector3.Angle(q * Vector3.up, r.Turn * Vector3.up); Assert.AreEqual(d / 0.45f * Mathf.Rad2Deg, deg, 0.2f); least = Mathf.Min(least, Eye(r).y); most = Mathf.Max(most, Eye(r).y); }
            Assert.Less(least, -0.95f); Assert.Greater(most, 0.95f); // the eye goes under it and over it
        }
        [Test] public void BallItLooksASecondLocksChargesAndLeapsToThePlace()
        {
            var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -9f); var p = Him(0f, 0f, 0f); float stand = -1f, locks = -1f, leap = -1f, land = -1f, bite = -1f, off = 0f; int bites = 0; Vector3 at = default;
            Path(m, r, p, 7f, t => { if (stand < 0f && m.ActOf(1) == RollerAct.Aims && m.VelocityOf(1).magnitude < 0.01f && Vector3.Angle(Eye(r), (Vector3.up * 1.08f - r.At - Vector3.up * 0.45f)) < 16f) stand = t; if (stand >= 0f && locks < 0f && t > stand + 0.2f && m.ActOf(1) == RollerAct.Aims) off = Mathf.Max(off, Vector3.Angle(Eye(r), Vector3.up * 1.08f - r.At - Vector3.up * 0.45f)); foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.Locks && locks < 0f) { locks = t; at = m.Marks.Single().At; } if (e.Kind == SwarmEventKind.Leap && leap < 0f) leap = t; if (e.Kind == SwarmEventKind.Landed && land < 0f) land = t; if (e.Kind == SwarmEventKind.Bite) { bites++; bite = t; Assert.AreEqual(14f, e.Harm); Assert.AreEqual(0, e.Player); } } });
            Assert.AreEqual(1f, locks - stand, 0.06f); Assert.AreEqual(0.8f, leap - locks, 0.04f); Assert.Less(at.magnitude, 0.01f); Assert.Less(off, 2f, "the eye is held still on him"); Assert.AreEqual(1, bites); Assert.That(bite - leap, Is.InRange(0.3f, 0.8f));
        }
        [Test] public void BallWithTheOldLockWhoWalksAwayInTheChargeIsMissedWhoStaysIsHit()
        {
            foreach (var (ms, hit) in new[] { (0f, true), (1.0f, true), (2.2f, false) }) foreach (float side in new[] { -90f, 90f, 0f })
            {
                if (ms == 1f) continue; var n = B(); n.rollerLockAtLeap = 0f; var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -7f); var p = Him(0f, 0f, 0f); int b = 0; bool moves = false, done = false; var place = Vector3.zero; Path(m, r, p, 6f, t => { if (done) return; b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); if (m.Events.Any(e => e.Kind == SwarmEventKind.Locks)) moves = true; if (m.Events.Any(e => e.Kind == SwarmEventKind.Landed || e.Kind == SwarmEventKind.Bite)) { done = true; if (!hit) Assert.Less(Flat.Dist(r.At, place), 0.35f, "it lands in the locked place"); } if (moves) { var q = p[0]; q.At += Flat.Turned(Vector3.forward, side) * ms * Dt; p[0] = q; } });
                Assert.IsTrue(done); Assert.AreEqual(hit ? 1 : 0, b, $"{ms} m/s, {side}");
            }
        }
        [Test] public void BallItAimsUntilItLeapsOnlyInTheAirHeCanDodge()
        {
            // he walks all through its spin: it comes down on him all the same; he begins to walk as it leaves the ground: fast enough, it misses. The mark goes with him and stands still from the leap on
            foreach (float side in new[] { -90f, 90f, 0f, 180f }) foreach (var (spin, air, hit) in new[] { (2.2f, 0f, true), (4f, 0f, true), (0f, 0f, true), (0f, 3.5f, false), (2.2f, 3.5f, false) })
            {
                bool under = side == 180f && air > 0f; // he runs at it, under its leap: it meets him in the air
                var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -7f); var p = Him(0f, 0f, 0f); int b = 0; bool done = false, flies = false; float off = 0f; Vector3 place = default; var p2 = p[0]; Path(m, r, p, 7f, t =>
                {
                    if (done) return; b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); var act = m.ActOf(1); if (act == RollerAct.Charges && m.Marks.Count > 0) off = Mathf.Max(off, Flat.Dist(m.Marks[0].At, p[0].At)); if (m.Events.Any(e => e.Kind == SwarmEventKind.Leap)) { flies = true; place = m.Marks.Single().At; Assert.Less(Flat.Dist(place, p[0].At), 0.01f, "it leaps to where he is as it leaves the ground"); } else if (act == RollerAct.Leaps) Assert.AreEqual(0f, Vector3.Distance(place, m.Marks.Single().At), 1e-4f);
                    if (flies && act != RollerAct.Leaps) { done = true; return; } float v = act == RollerAct.Charges ? spin : flies ? air : 0f; var q = p[0]; q.At += Flat.Turned(Vector3.forward, side) * v * Dt; p[0] = q;
                });
                Assert.IsTrue(done); Assert.Less(off, 0.1f); Assert.AreEqual(hit || under ? 1 : 0, b, $"spin {spin}, air {air} m/s, {side}");
            }
            // from standing, how fast must he go from the take-off on, and how late may he still begin at a run
            bool Hit(float side, float ms, float late) { var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -7f); var p = Him(0f, 0f, 0f); int b = 0; float air = -1f; bool done = false; Path(m, r, p, 7f, t => { if (done) return; b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); if (m.Events.Any(e => e.Kind == SwarmEventKind.Leap)) air = 0f; else if (air >= 0f) { if (m.ActOf(1) != RollerAct.Leaps) { done = true; return; } air += Dt; } if (air >= late) { var q = p[0]; q.At += Flat.Turned(Vector3.forward, side) * ms * Dt; p[0] = q; } }); return b > 0; }
            foreach (float side in new[] { 90f, 0f }) { float v = 0.5f; while (v < 8f && Hit(side, v, 0f)) v += 0.1f; float late = 0f; while (late < 0.7f && !Hit(side, 5f, late)) late += 0.02f; TestContext.Progress.WriteLine($"DODGE {(side == 90f ? "sideways" : "straight back")}: from {v:0.0} m/s on it misses him; at 5 m/s he may begin {late:0.00} s after the take-off"); }
        }
        [Test] public void BallItLeapsAtTheOneItLookedAtNotAtAnother()
        {
            var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -7f); var all = new List<Roller> { r }; var p = new List<Seen> { new Seen { Player = 4, At = Vector3.zero, There = true, TallM = 1.8f }, new Seen { Player = 9, At = new Vector3(3f, 0f, -6f), There = true, TallM = 1.8f } }; r.Prey = 4; Vector3 to = default; bool leapt = false;
            for (float t = 0f; t < 7f && !leapt; t += Dt) { r.Goal = p[0].At; if (m.ActOf(1) == RollerAct.Charges) { var q = p[0]; q.At += Vector3.left * 2f * Dt; p[0] = q; } m.Step(Dt, all, p); if (m.Events.Any(e => e.Kind == SwarmEventKind.Leap)) { leapt = true; to = m.Marks.Single().At; } } Assert.IsTrue(leapt); Assert.Less(to.x, -1.2f);
            // he goes behind a wall in its spin: it leaps to where it saw him last, not through the wall after him
            m = new SwarmMoves(n, new World()); r = R(1, 0f, -7f); all = new List<Roller> { r }; p = Him(0f, 0f, 0f); leapt = false; for (float t = 0f; t < 7f && !leapt; t += Dt) { r.Goal = Vector3.zero; if (m.ActOf(1) == RollerAct.Charges) { var q = p[0]; q.At = new Vector3(5f, 0f, 0f); p[0] = q; } m.Step(Dt, all, p); if (m.Events.Any(e => e.Kind == SwarmEventKind.Leap)) { leapt = true; to = m.Marks.Single().At; } } Assert.IsTrue(leapt); Assert.Less(to.magnitude, 0.01f);
        }
        [Test] public void BallAnEyeRoundTurnsNothingTillTheStunEndsAndThenItGoesOnWithoutASnap()
        {
            foreach (float when in new[] { 2.2f, 1f, 3.3f }) foreach (float side in new[] { 0f, 60f })
            {
                var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -7f); var all = new List<Roller> { r }; var p = Him(0f, 0f, 0f); Run(m, all, p, when); if (m.ActOf(1) == RollerAct.Leaps || m.ActOf(1) == RollerAct.Bounces) continue; var q0 = r.Turn; var at = r.At; var from = Flat.Turned(Flat.Turned(Vector3.forward, 0f), side) * 8f + at; m.Hit(r, true, 0, from); float turned = 0f, jump = 0f; var q = r.Turn;
                Run(m, all, p, 2.5f, t => { float d = Vector3.Angle(q * Vector3.forward, r.Turn * Vector3.forward); if (m.StunOf(1) > 0f) turned = Mathf.Max(turned, Vector3.Angle(q0 * Vector3.forward, r.Turn * Vector3.forward)); else jump = Mathf.Max(jump, d); q = r.Turn; if (m.StunOf(1) > 0f && m.StunOf(1) < 0.1f) { var way = Flat.Dist(at, r.At); Assert.AreEqual(1.5f, way, 0.2f); var d1 = r.At - at; var d2 = at - from; d1.y = d2.y = 0f; Assert.Less(Vector3.Angle(d1, d2), 2f, "along the shot"); } });
                Assert.Less(turned, 0.01f, $"at {when} s, from {side}"); Assert.Less(jump, 10f, "no snap after it");
            }
            var old = B(); old.rollerEyeHolds = 0f; var m2 = new SwarmMoves(old, new World()); var r2 = R(1, 0f, -7f); var a2 = new List<Roller> { r2 }; Run(m2, a2, Him(0f, 0f, 0f), 2.2f); var was = r2.Turn; m2.Hit(r2, true, 0, Vector3.zero); Run(m2, a2, Him(0f, 0f, 0f), 0.8f); Assert.Greater(Vector3.Angle(was * Vector3.forward, r2.Turn * Vector3.forward), 30f);
        }
        [Test] public void BallABodyRoundStopsItHalfASecondAndNothingAddsUp()
        {
            var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -20f); var all = new List<Roller> { r }; var p = Him(0f, 0f, 0f); Run(m, all, p, 3f); Assert.Greater(m.VelocityOf(1).magnitude, 2f);
            var at = r.At; for (int i = 0; i < 3; i++) m.Hit(r, false, 0, Vector3.zero); Assert.AreEqual(0.5f, m.StunOf(1)); Run(m, all, p, 0.3f); Assert.Less(m.VelocityOf(1).magnitude, 0.01f); Assert.Less(Flat.Dist(at, r.At), 0.3f); m.Hit(r, false, 0, Vector3.zero); Assert.AreEqual(0.5f, m.StunOf(1)); Run(m, all, p, 0.44f); Assert.AreEqual(RollerAct.Stunned, m.ActOf(1)); Run(m, all, p, 0.12f); Assert.AreEqual(RollerAct.Rolls, m.ActOf(1));
        }
        [Test] public void BallAnEyeRoundPushesItBackAndStunsItASecond()
        {
            var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -7f); var all = new List<Roller> { r }; var p = Him(0f, 0f, 0f); Run(m, all, p, 2.2f); Assert.AreEqual(RollerAct.Aims, m.ActOf(1)); var at = r.At; m.Hit(r, true, 0, Vector3.zero); m.Hit(r, false, 0, Vector3.zero); Assert.AreEqual(1f, m.StunOf(1)); int locks = 0, told = 0; Run(m, all, p, 0.9f, t => { told += m.Events.Count(e => e.Kind == SwarmEventKind.PushedBack || e.Kind == SwarmEventKind.Stopped); locks += m.Events.Count(e => e.Kind == SwarmEventKind.Locks); }); Assert.AreEqual(2, told); Assert.AreEqual(RollerAct.Stunned, m.ActOf(1)); Assert.AreEqual(1.5f, at.z - r.At.z, 0.15f); Assert.AreEqual(0, locks); Assert.IsEmpty(m.Marks);
        }
        [Test] public void BallWithTheRowOffARoundOnlyHoldsItUp()
        {
            foreach (bool core in new[] { false, true }) foreach (bool spins in new[] { false, true })
            {
                float Leaps(bool shot, float breaks) { var n = B(); n.rollerHitBreaks = breaks; var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -7f); float at = -1f, t0 = -1f; Path(m, r, Him(0f, 0f, 0f), 14f, t => { if (t0 < 0f && (spins ? m.ChargeOf(1) > 0.4f : m.AimOf(1) > 0.4f)) { t0 = t; if (shot) m.Hit(r, core, 0, Vector3.zero); } if (at < 0f && m.Events.Any(e => e.Kind == SwarmEventKind.Leap)) at = t; }); return at; }
                float free = Leaps(false, 1f); Assert.AreEqual(free + (core ? 1f : 0.5f), Leaps(true, 0f), core ? 0.5f : 0.06f); Assert.Greater(Leaps(true, 1f), free + 0.9f);
            }
        }
        [Test] public void BallAfterTheLeapItsSpeedRunsDownFirst()
        {
            foreach (bool hit in new[] { true, false })
            {
                var n = B(); var m = new SwarmMoves(n, new World()); var r = R(1, 0f, -7f); var p = Him(0f, 0f, 0f); float end = -1f, hunts = -1f, slow = 9f; Vector3 from = default; Path(m, r, p, 9f, t => { if (end < 0f && !hit && m.ActOf(1) == RollerAct.Leaps) { var q = p[0]; q.At = new Vector3(6f, 0f, 0f); p[0] = q; } if (end < 0f && m.Events.Any(e => e.Kind == (hit ? SwarmEventKind.Bite : SwarmEventKind.Landed))) { end = t; from = r.At; Assert.Greater(m.VelocityOf(1).magnitude, 3f); } else if (end >= 0f && hunts < 0f) { slow = m.VelocityOf(1).magnitude; if (m.ActOf(1) == RollerAct.Rolls) hunts = t; } });
                Assert.Greater(hunts, end + 0.8f); Assert.That(Flat.Dist(from, hunts > 0f ? r.At : from), Is.GreaterThan(0f)); TestContext.Progress.WriteLine($"{(hit ? "hit" : "missed")}: it hunts again {hunts - end:0.0} s later"); Assert.Less(hunts, end + 4f);
            }
        }
        [Test] public void BallTwelveNeverOverlapAndNeverLeapInOneInstant()
        {
            for (int seed = 0; seed < 4; seed++)
            {
                var n = B(); var m = new SwarmMoves(n, new World()); var g = new System.Random(seed); var r = Enumerable.Range(0, 12).Select(i => R(i + 1, -7f + i * 1.25f, -12f + (float)g.NextDouble() * 0.5f)).ToList(); var p = Him(0f, 0f, 0f); float worst = 0f, far = 0f; var leaps = new List<float>(); int most = 0, clash = 0; float a = 0f;
                Run(m, r, p, 60f, t => { a += Dt * 0.3f; var q = p[0]; q.At = new Vector3(Mathf.Sin(a) * 6f, 0f, Mathf.Cos(a) * 6f); p[0] = q; for (int i = 0; i < 12; i++) { far = Mathf.Max(far, Flat.Dist(r[i].At, q.At)); for (int j = i + 1; j < 12; j++) worst = Mathf.Max(worst, 0.9f - Vector3.Distance(r[i].At, r[j].At)); } foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.Leap) leaps.Add(t); if (e.Kind == SwarmEventKind.Clash) clash++; } most = Mathf.Max(most, r.Count(x => m.AimsAt(x.Id) == 0)); });
                int same = 0; for (int i = 1; i < leaps.Count; i++) if (leaps[i] - leaps[i - 1] < 0.05f) same++; TestContext.Progress.WriteLine($"seed {seed}: {leaps.Count} leaps, {same} nearly together, deepest overlap {worst * 100f:0.0} cm, {clash} clashes, farthest {far:0} m"); Assert.Less(worst, 0.05f); Assert.AreEqual(5, most); Assert.Greater(leaps.Count, 30); Assert.Less(same, leaps.Count / 6); 
            }
        }
        [Test] public void BallTwoPlayersEachHasHisOwnAttackers()
        {
            var n = B(); n.rollerLeapMost = 2f; var m = new SwarmMoves(n, new World()); var r = Enumerable.Range(0, 8).Select(i => R(i + 1, i * 1.5f - 6f, 0f)).ToList(); var p = new List<Seen> { new Seen { Player = 3, At = new Vector3(0f, 0f, 9f), There = true, TallM = 1.8f }, new Seen { Player = 7, At = new Vector3(0f, 0f, -9f), There = true, TallM = 1.8f } }; int a = 0, b = 0;
            for (float t = 0f; t < 6f; t += Dt) { for (int i = 0; i < 8; i++) { r[i].Prey = i < 4 ? 3 : 7; r[i].Goal = p[i < 4 ? 0 : 1].At; } m.Step(Dt, r, p); a = Mathf.Max(a, r.Count(x => m.AimsAt(x.Id) == 3)); b = Mathf.Max(b, r.Count(x => m.AimsAt(x.Id) == 7)); foreach (var k in m.Marks) Assert.AreEqual(k.Player == 3 ? 9f : -9f, k.At.z, 0.01f); } Assert.AreEqual(2, a); Assert.AreEqual(2, b);
        }
        [Test] public void BallBehindAWallItGoesRoundAndBitesAndEatsThroughAHut()
        {
            var w = new World(); w.B.Add(new Box { X0 = -3f, X1 = 3f, Z0 = -0.15f, Z1 = 0.15f, Top = 2.4f, Kind = BarrierKind.Stone }); var m = new SwarmMoves(B(), w); var r = Many(8); int bites = 0; Run(m, r, Him(0f, 0f, 1.5f), 40f, t => { bites += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); foreach (var q in r) Assert.IsFalse(w.B[0].In(q.At.x, q.At.z), "in the wall"); }); Assert.Greater(bites, 3);
            var h = Shut(); m = new SwarmMoves(B(), h); r = Many(8); float broke = -1f, bite = -1f; Run(m, r, Him(0f, 0f, 0f), 90f, t => { foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.Broke && broke < 0f) broke = t; if (e.Kind == SwarmEventKind.Bite && bite < 0f) bite = t; } }); Assert.Greater(broke, 20f); Assert.Less(broke, 75f); Assert.Greater(bite, broke); TestContext.Progress.WriteLine($"through the wood after {broke:0} s, bites after {bite:0} s");
        }
        [Test] public void BallARollSavesHim()
        {
            foreach (var (since, bites, dodged) in new[] { (0.15f, 0, 1), (0.4f, 1, 0) }) { var m = new SwarmMoves(B(), new World()); var p = Him(0f, 0f, 0f); var q = p[0]; q.RolledS = since; p[0] = q; int b = 0, d = 0; Path(m, R(1, 0f, -7f), p, 5f, t => { b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite); d += m.Events.Count(e => e.Kind == SwarmEventKind.Dodged); }); Assert.AreEqual(bites, b); Assert.AreEqual(dodged, d); }
        }
        [Test] public void TheRowTakenAwayInTheMiddleDoesNotStopThem()
        {
            var n = B(); var m = new SwarmMoves(n, new World()); var r = Many(6); int b = 0; for (int i = 0; i < 12; i++) { n.rollerBall = i % 2; Run(m, r, Him(0f, 0f, 0f), 3.3f, t => b += m.Events.Count(e => e.Kind == SwarmEventKind.Bite)); } Assert.Greater(b, 3); foreach (var q in r) Assert.Less(Mathf.Abs(q.At.y), 2f);
        }
    }
    // the shield that flows: the rules and the moves together, on ground that is not level
    public class ShieldFlowTests
    {
        const float Dt = 0.02f;
        sealed class Hills : IRollerWorld { public static float H(Vector3 p) => 0.35f * Mathf.Sin(p.x * 0.5f) + 0.25f * Mathf.Cos(p.z * 0.6f); public float Ground(Vector3 at, float over) => H(at); public bool Ahead(Vector3 f, Vector3 d, float r, float o, out Barrier b) { b = default; return false; } public bool Gnaw(int p, float h) => false; }
        static List<Seen> At(float deg, float m) { var d = Flat.Turned(Vector3.forward, deg); return new List<Seen> { new Seen { Player = 2, At = d * m, There = true, TallM = 1.8f } }; }
        sealed class Scene
        {
            public readonly ShepherdNumbers N = new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }; public readonly GuardWall W; public readonly SwarmMoves M; public readonly List<Roller> R = new List<Roller>(); public float Deg; public int Most = 10;
            public Scene(int c) { W = new GuardWall(N) { Ground = Hills.H }; M = new SwarmMoves(N, new Hills()); W.Sees = id => Flat.Turned(Vector3.forward, Deg) * 30f; for (int i = 0; i < c; i++) R.Add(new Roller { Id = i + 1, State = RollerState.Free, At = Flat.Turned(Vector3.forward, i * 360f / c) * 5f, Face = Vector3.forward, Prey = -1 }); }
            public void Go(float s, bool shoots, Action each = null) { for (float t = 0f; t < s; t += Dt) { var p = At(Deg, 30f); if (shoots) W.ShotAtShepherd(2, p[0].At, 1f); W.Step(Dt, Vector3.zero, true, Most, R, p); foreach (var r in R) if (r.State == RollerState.Free) r.Goal = r.At; M.Step(Dt, R, p); each?.Invoke(); } }
            public List<Roller> Sits => R.Where(r => M.ActOf(r.Id) == RollerAct.Sits).ToList();
            /// <summary>How far the worst one is from what should bear it; how deep the worst two are in one another</summary>
            public (float floats, float into) Held() { float f = 0f, into = 0f; var l = Sits; foreach (var r in l) { float gap = r.Layer == 0 ? Mathf.Abs(r.At.y - Hills.H(r.At)) : l.Where(x => x.Layer == r.Layer - 1).Select(x => Vector3.Distance(x.At, r.At) - 0.9f).DefaultIfEmpty(9f).Min(); f = Mathf.Max(f, gap); foreach (var q in l) if (q.Id > r.Id) into = Mathf.Max(into, 0.9f - Vector3.Distance(q.At, r.At)); } return (f, into); }
        }
        [Test] public void EveryOneTouchesWhatBearsItAlsoWhileItGoesRound()
        {
            var s = new Scene(16); s.Go(25f, true); Assert.AreEqual(10, s.Sits.Count); Assert.AreEqual(4, s.Sits.Max(r => r.Layer) + 1); float f = 0f, into = 0f, jump = 0f, fast = 0f; var was = s.R.ToDictionary(r => r.Id, r => r.At); var all = new HashSet<int>(s.Sits.Select(r => r.Id));
            s.Deg = 120f; float there = -1f, t = 0f; s.Go(8f, true, () => { t += Dt; var (a, b) = s.Held(); f = Mathf.Max(f, a); into = Mathf.Max(into, b); foreach (var r in s.Sits) { jump = Mathf.Max(jump, Vector3.Distance(r.At, was[r.Id])); } foreach (var r in s.R) was[r.Id] = r.At; fast = Mathf.Max(fast, Mathf.Abs(s.W.FlowDegS)); if (there < 0f && Mathf.Abs(Mathf.DeltaAngle(Flat.Yaw(s.W.Eye), 120f)) < 10f) there = t; });
            TestContext.Progress.WriteLine($"120 degrees round in {there:0.0} s, {fast:0} degrees/s at most; the worst hangs {f * 100f:0.0} cm off, {into * 100f:0.0} cm in one another, {jump / Dt:0.0} m/s at most"); Assert.Less(f, 0.02f); Assert.Less(into, 0.03f); Assert.Less(jump / Dt, 4.5f); Assert.That(there, Is.InRange(3.2f, 5f)); Assert.LessOrEqual(fast, 35.01f); Assert.AreEqual(10, s.Sits.Count);
            foreach (var r in s.Sits) Assert.Less(Flat.Dist(r.At, Vector3.zero), 3.3f);
        }
        [Test] public void EachIsSeenToJumpFromTheGround()
        {
            var s = new Scene(12); int jumps = 0, seated = 0; var from = new List<float>(); var top = new Dictionary<int, float>(); s.Go(25f, true, () => { foreach (var e in s.M.Events) { if (e.Kind == SwarmEventKind.Jumps) { jumps++; from.Add(e.At.y - Hills.H(e.At)); top[e.Roller] = 0f; } if (e.Kind == SwarmEventKind.Seated) seated++; } foreach (var r in s.R) if (s.M.ActOf(r.Id) == RollerAct.Jumps) top[r.Id] = Mathf.Max(top[r.Id], r.At.y - Hills.H(r.At)); }); Assert.AreEqual(10, jumps); Assert.AreEqual(10, seated); Assert.Less(from.Max(), 0.05f); Assert.Greater(top.Values.Min(), 0.3f);
        }
        [Test] public void ALowOneDiesThoseAboveFallAndTheHoleIsFilled()
        {
            var s = new Scene(16); s.Go(25f, true); var low = s.Sits.Where(r => r.Layer == 0).OrderBy(r => r.Seat).ElementAt(1); s.R.Remove(low); int fell = s.W.Lost(low.Id, s.R); Assert.Greater(fell, 0); s.Go(0.1f, true); Assert.AreEqual(9 - fell, s.Sits.Count); Assert.AreEqual(fell, s.R.Count(r => s.M.ActOf(r.Id) == RollerAct.Bounces)); s.Go(25f, true); Assert.AreEqual(10, s.Sits.Count); var (f, into) = s.Held(); Assert.Less(f, 0.02f); Assert.Less(into, 0.03f);
        }
        [Test] public void NobodyShootsItComesApartAndTheyTumbleDown() { var s = new Scene(16); s.Go(25f, true); s.Go(6f + 10 * 1.5f + 3f, false); Assert.AreEqual(0, s.Sits.Count); Assert.IsFalse(s.W.Up); foreach (var r in s.R) Assert.AreEqual(Hills.H(r.At), r.At.y, 0.05f); }
    }
}
namespace GE.Survival.Shepherd.Tests
{
    static class Flat { static float Yaw0(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; public static float Yaw(Vector3 d) => Yaw0(d); public static float Dist(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); } public static Vector3 Turned(Vector3 d, float deg) { float a = (Yaw0(d) + deg) * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); } }
}
