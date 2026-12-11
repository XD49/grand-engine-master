using GE.Survival.Core;
using GE.Survival.Snow;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Haul.Tests
{
    // TRUNK-1: the drag rules, the groove, the trunk as an obstacle in the snow.
    public class TrunkTests
    {
        // a plane tilted `deg` rising toward +x, 60 x 60 m at 0.5 m; `loose` and `packed` snow on it (or bare when both 0)
        static GroundData Plane(float deg, float loose, float packed, GroundKind k = GroundKind.FrozenSoil)
        {
            int n = 121; var g = new GroundData(new Vector2(-30f, -30f), n, n, 0.5f); float tan = Mathf.Tan(deg * Mathf.Deg2Rad);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                g.SetGenerated(i, j, (-30f + i * 0.5f) * tan, loose + packed, k);
                g.SetGeneratedPacked(i, j, packed);
            }
            return g;
        }
        static TrunkSettings S => new TrunkSettings();
        static Trunk Lying(GroundData g, Vector2 head, Vector2 dir, float len = 5f, float r = 0.14f, bool held = true)
        {
            var s = S; var tail = head - dir.normalized * len;
            var t = Trunk.Make(new Vector3(head.x, 0f, head.y), new Vector3(tail.x, 0f, tail.y), r, s); t.Held = held;
            t.Head.y = TrunkRules.Lie(s, g, head, r); t.Tail.y = TrunkRules.Lie(s, g, tail, r); return t;
        }
        // walk the body along `dir` at `speed` for `secs`, the trunk held; returns the last step and the distance the head went
        static TrunkStep Drag(GroundData g, ref Trunk t, Vector2 dir, float speed, float secs, out float went, TrunkSettings s = null)
        {
            s ??= S; dir.Normalize(); var head0 = new Vector2(t.Head.x, t.Head.z);
            var body = head0 + dir * s.reachM; var r = new TrunkStep(); const float dt = 1f / 50f;
            for (float tt = 0f; tt < secs; tt += dt)
            {
                body += dir * speed * dt;
                r = TrunkRules.Step(s, g, ref t, new Vector3(body.x, 0f, body.y), dt);
                body += r.BodyFix;
            }
            went = Vector2.Distance(head0, new Vector2(t.Head.x, t.Head.z)); return r;
        }

        [Test]
        public void TheMassComesFromTheSize()
        {
            Assert.AreEqual(Mathf.PI * 0.14f * 0.14f * 5f * 360f * 1.12f, Trunk.Mass(5f, 0.14f, 360f, 0.12f), 1e-3f);
            Assert.AreEqual(124.1f, Trunk.Mass(5f, 0.14f, 360f, 0.12f), 0.1f);   // dry dead spruce, ~403 kg/m3
            Assert.AreEqual(194.6f, Trunk.Mass(6f, 0.16f, 360f, 0.12f), 0.1f);
            Assert.AreEqual(354.6f, Trunk.Mass(7f, 0.20f, 360f, 0.12f), 0.1f);   // the fire scene's dead tree
            Assert.Greater(Trunk.Mass(5f, 0.14f, 360f, 0.6f), Trunk.Mass(5f, 0.14f, 360f, 0.12f), "wet wood is heavier by rule");
            var t = Trunk.Make(Vector3.zero, new Vector3(5f, 0f, 0f), 0.14f, S); Assert.AreEqual(S.spawnWet, t.Wet); Assert.AreEqual(124.1f, t.Kg, 0.1f);
        }

        [Test]
        public void AFlatPullOnPackedSnowIsKgTimesGTimesMu()
        {
            var g = Plane(0f, 0f, 0.3f); var t = Lying(g, Vector2.zero, Vector2.right);
            var r = Drag(g, ref t, Vector2.right, 1f, 3f, out float went);
            Assert.AreEqual(t.Kg * S.groundShare * TrunkRules.G * S.muPacked, r.PullN, 1f, "flat pull on packed snow, on the ground's share");
            Assert.AreEqual(TrunkState.Pulled, r.State);
            Assert.Greater(went, 1.5f, "it came along");
            Assert.AreEqual(t.Kg * (1f - S.groundShare), r.LoadKg, 1e-3f, "the hands carry the lifted end");
        }

        // one end lifted: the hands carry its share (the walker's load), capped; the ground bears the rest, friction acts on that
        [Test]
        public void TheHandsCarryTheLiftedEnd()
        {
            var s = S; var g = Plane(0f, 0f, 0.3f);
            var t = Lying(g, Vector2.zero, Vector2.right); // 124 kg
            Assert.AreEqual(t.Kg * (1f - s.groundShare), t.LiftKg(s), 0.5f);
            Assert.AreEqual(t.Kg - t.LiftKg(s), t.GroundKg(s), 1e-3f);
            var heavy = Lying(g, Vector2.zero, Vector2.right, 6f, 0.2f); // 304 kg: the end is too heavy to lift its share
            Assert.AreEqual(s.maxLiftKg, heavy.LiftKg(s), 1e-3f);
            t.Held = false; Assert.AreEqual(0f, t.LiftKg(s)); Assert.AreEqual(t.Kg, t.GroundKg(s));
        }

        // the director's real-world targets for one person dragging by one end (body at the loaded walk, 1.5 m/s x 0.5)
        static float Feel(float len, float r, float deg, float loose, float packed, Vector2 dir)
        {
            var g = Plane(deg, loose, packed); var t = Lying(g, new Vector2(-8f, 0f) + Vector2.zero, dir, len, r);
            Drag(g, ref t, dir, 0.75f, 6f, out float a); Drag(g, ref t, dir, 0.75f, 6f, out float b);
            return b / 6f;
        }
        [Test]
        public void TheFeelTableMatchesTheRealWorld()
        {
            var right = Vector2.right; var left = Vector2.left;
            var rows = new (string what, float v, float lo, float hi)[]
            {
                // hand sums (lift = min(0.42 kg, 70); ground = the rest; F = ground g (mu cos + sin); v = min(55 W / F, the 0.75 walk);
                // stuck when the static pull (mu x 1.3) passes 270 N). Dry dead spruce, 403 kg/m3 at 12 % water
                ("124 kg (5 m x 28 cm), packed trail, flat",   Feel(5f, 0.14f, 0f, 0f, 0.3f, right),   0.70f, 0.78f), // F 71 N -> the walk
                ("124 kg, 4 cm loose on crust, flat",          Feel(5f, 0.14f, 0f, 0.04f, 0.2f, right), 0.55f, 0.65f), // mu .13: 92 N
                ("124 kg, 15 cm loose on crust, flat",         Feel(5f, 0.14f, 0f, 0.15f, 0.2f, right), 0.45f, 0.56f), // ploughs: mu .15
                ("124 kg, 40 cm powder, flat",                 Feel(5f, 0.14f, 0f, 0.4f, 0f, right),    0.30f, 0.42f), // mu .21
                ("124 kg, bare frozen ground, flat",           Feel(5f, 0.14f, 0f, 0f, 0f, right),      0f, 0.02f),    // mu .45: 413 N static
                ("124 kg, packed, up 8 deg",                   Feel(5f, 0.14f, 8f, 0f, 0.3f, right),   0.28f, 0.40f), // 168 N
                ("124 kg, packed, up 13 deg",                  Feel(5f, 0.14f, 13f, 0f, 0.3f, right),  0.18f, 0.30f), // 227 N, static 248
                ("124 kg, packed, up 16 deg",                  Feel(5f, 0.14f, 16f, 0f, 0.3f, right),  0f, 0.02f),    // static 283 N: stuck
                ("195 kg (6 m x 32 cm), packed trail, flat",   Feel(6f, 0.16f, 0f, 0f, 0.3f, right),   0.40f, 0.50f), // hands lift 70: 122 N
                ("195 kg, 4 cm loose on crust, flat",          Feel(6f, 0.16f, 0f, 0.04f, 0.2f, right), 0.30f, 0.40f), // 159 N
                ("195 kg, 40 cm powder, flat",                 Feel(6f, 0.16f, 0f, 0.4f, 0f, right),    0f, 0.02f),    // static 330 N: stuck
                ("195 kg, 4 cm loose, down 6 deg",             Feel(6f, 0.16f, 6f, 0.04f, 0.2f, left),  0.30f, 0.80f),
                ("the dead tree, 355 kg (7 m x 40 cm), packed", Feel(7f, 0.20f, 0f, 0f, 0.3f, right),  0f, 0.02f),    // static 363 N: cut it first
                ("1.5 m cut off, 279 kg (5.5 m), packed",      Feel(5.5f, 0.20f, 0f, 0f, 0.3f, right), 0.22f, 0.32f), // static 265: just moves
                ("1.5 m cut off, 279 kg, 4 cm loose",          Feel(5.5f, 0.20f, 0f, 0.04f, 0.2f, right), 0f, 0.02f), // static 345: stuck
                ("2.5 m cut off, 228 kg (4.5 m), 4 cm loose", Feel(4.5f, 0.20f, 0f, 0.04f, 0.2f, right), 0.25f, 0.36f), // static 261: moves
            };
            var sb = new System.Text.StringBuilder("TRUNK feel table (m/s):\n"); bool ok = true;
            foreach (var row in rows) { bool inside = row.v >= row.lo && row.v <= row.hi; ok &= inside; sb.AppendLine($"{(inside ? "ok  " : "OFF ")} {row.what,-38} {row.v:0.00}   (target {row.lo:0.00}-{row.hi:0.00})"); }
            Debug.Log(sb.ToString());
            Assert.IsTrue(ok, sb.ToString());
        }

        // TRUNK5: a trunk already moving still needs no more than the person can pull. 228 kg comes along a packed trail
        // (155 N) and then meets 40 cm powder (321 N kinetic, more than 270 N): it stops there, it does not plough on at 321 N.
        [Test]
        public void AMovingTrunkStopsWhereThePullPassesTheMost()
        {
            var s = S; int n = 121; var g = new GroundData(new Vector2(-30f, -30f), n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { float x = -30f + i * 0.5f; bool powder = x >= 2f; g.SetGenerated(i, j, 0f, powder ? 0.4f : 0.3f, GroundKind.FrozenSoil); g.SetGeneratedPacked(i, j, powder ? 0f : 0.3f); }
            var t = Lying(g, new Vector2(-4f, 0f), Vector2.right, 4.5f, 0.2f);
            var r = Drag(g, ref t, Vector2.right, 0.75f, 4f, out float went);
            Assert.AreEqual(TrunkState.Pulled, r.State, "it comes along the trail"); Assert.Greater(went, 1.0f);
            r = Drag(g, ref t, Vector2.right, 0.75f, 20f, out _);
            Assert.AreEqual(TrunkState.Stuck, r.State, $"in the powder it needs {r.NeedN:0} N: stuck");
            Assert.Less(t.Head.x, 3.5f, "it stopped near the powder's edge");
        }

        // an end never outruns the puller: a body jumping 2 m in one step, a 0.5 m height step on the way: the ends move at most
        // the pull's top speed (flat ground below the friction angle: the slide rule allows nothing more) and climb at most easeYMs
        [Test]
        public void TheEndsNeverOutrunThePuller()
        {
            var s = S; int n = 121; var g = new GroundData(new Vector2(-30f, -30f), n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { float x = -30f + i * 0.5f; g.SetGenerated(i, j, x >= 3f ? 0.5f : 0f, 0.3f, GroundKind.FrozenSoil); g.SetGeneratedPacked(i, j, 0.3f); }
            var t = Lying(g, Vector2.zero, Vector2.right); var body = new Vector2(s.reachM, 0f); const float dt = 0.02f;
            float worstFlat = 0f, worstY = 0f, worstOver = 0f;
            for (int k = 0; k < 900; k++)
            {
                body += new Vector2(1.5f * dt, 0f);
                if (k == 300) body += new Vector2(0f, 2f);   // the walker is placed 2 m aside
                if (k == 600) body -= new Vector2(1.5f, 0f); // and walks back into it
                var h0 = t.Head; var t0 = t.Tail; var bodyWas = t.BodyPrev;
                var r = TrunkRules.Step(s, g, ref t, new Vector3(body.x, 0f, body.y), dt);
                if (k > 0) worstOver = Mathf.Max(worstOver, Vector2.Distance(new Vector2(h0.x, h0.z), new Vector2(t.Head.x, t.Head.z)) / dt - Vector2.Distance(body, bodyWas) / dt);
                body += r.BodyFix;
                foreach (var (a, b) in new[] { (h0, t.Head), (t0, t.Tail) })
                {
                    worstFlat = Mathf.Max(worstFlat, Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z)) / dt);
                    worstY = Mathf.Max(worstY, Mathf.Abs(b.y - a.y) / dt);
                }
            }
            Assert.LessOrEqual(worstFlat, s.pullTopMs + 0.05f, "no end moved faster than a pull can take it");
            Assert.LessOrEqual(worstY, s.easeYMs + 1e-3f, "the height step was eased, not snapped");
            Assert.LessOrEqual(worstOver, s.outrunMs + 1e-3f, "flat, below the friction angle: the held end never outran the body");
            Assert.Greater(t.Head.x, 3.5f, "and it went up the step");
            // walking into the held end pushes it no faster than the person can push (the same power as a pull)
            var g2 = Plane(0f, 0f, 0.3f); var t2 = Lying(g2, Vector2.zero, Vector2.right); var b2 = new Vector2(0.7f, 0f); float fastest = 0f;
            for (int k = 0; k < 150; k++)
            {
                b2.x -= 1.5f * dt; var h0 = t2.Head; var r = TrunkRules.Step(s, g2, ref t2, new Vector3(b2.x, 0f, b2.y), dt); b2 += r.BodyFix;
                fastest = Mathf.Max(fastest, Vector2.Distance(new Vector2(h0.x, h0.z), new Vector2(t2.Head.x, t2.Head.z)) / dt);
            }
            float pushTop = s.pullPowerW / (t2.GroundKg(s) * TrunkRules.G * s.muPacked);
            Assert.LessOrEqual(fastest, pushTop * 1.05f + 0.02f, "pushed at the person's power, not the walk");
            // put in the hands on a slope steep enough to slide by itself: it settles at rest and, for the settle time, comes
            // only as fast as the body leads it (the spawn overshoot); standing still, it does not move at all
            foreach (float walk in new[] { 0f, 0.75f })
            {
                var g3 = Plane(8f, 0f, 0.3f); var t3 = Lying(g3, Vector2.zero, Vector2.left); var b3 = new Vector2(-s.reachM - 0.02f, 0f);
                TrunkRules.TakeHold(s, ref t3, new Vector3(b3.x, 0f, b3.y)); float over = 0f, moved = 0f; var start = t3.Head;
                for (int k = 0; k < Mathf.RoundToInt(0.95f / dt); k++)
                {
                    var bw = b3; b3.x -= walk * dt; var h0 = t3.Head;
                    var r = TrunkRules.Step(s, g3, ref t3, new Vector3(b3.x, 0f, b3.y), dt); b3 += r.BodyFix;
                    over = Mathf.Max(over, Vector2.Distance(new Vector2(h0.x, h0.z), new Vector2(t3.Head.x, t3.Head.z)) / dt - Vector2.Distance(bw, b3) / dt);
                }
                moved = Vector2.Distance(new Vector2(start.x, start.z), new Vector2(t3.Head.x, t3.Head.z));
                Assert.LessOrEqual(over, s.outrunMs + 1e-3f, $"settling after the spawn (walk {walk}): never ahead of the body");
                if (walk == 0f) Assert.Less(moved, 0.01f, "put in still hands on a slope: it stays put");
            }
        }

        // walking into the held end at any angle: the body is never thrown (each step's fix is small), it only goes round or pushes
        [Test]
        public void WalkingIntoTheEndNeverThrowsTheBody()
        {
            var s = S; const float dt = 0.02f; string worstAt = ""; float worst = 0f;
            foreach (float slope in new[] { 0f, 5f })
            for (int a = 0; a < 360; a += 15)
            {
                var g = Plane(slope, 0f, 0.3f); var t = Lying(g, Vector2.zero, Vector2.left); var body = new Vector2(s.reachM, 0f);
                TrunkRules.TakeHold(s, ref t, new Vector3(body.x, 0f, body.y));
                var dir = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));
                for (int k = 0; k < 300; k++)
                {
                    body += dir * 0.75f * dt; var r = TrunkRules.Step(s, g, ref t, new Vector3(body.x, 0f, body.y), dt); body += r.BodyFix;
                    if (r.BodyFix.magnitude > worst) { worst = r.BodyFix.magnitude; worstAt = $"slope {slope} walk {a} deg step {k} {r.State}"; }
                }
            }
            Assert.LessOrEqual(worst, 0.05f, "largest fix in one step: " + worstAt);
        }

        // too heavy: one state while the body strains (no stuck/still flicker), until the body really lets the pull go
        [Test]
        public void StuckIsOneStateWhileStraining()
        {
            var s = S; var g = Plane(0f, 0f, 0f); var t = Lying(g, Vector2.zero, Vector2.right); // bare ground: too heavy
            var body = new Vector2(s.reachM, 0f); int notStuck = 0;
            for (int k = 0; k < 300; k++)
            {
                // a walker that pushes on and sometimes eases off a little (stamina): the body comes back inside the reach
                body.x += (k / 40) % 2 == 0 ? 0.02f : -0.006f; // eases off 0.24 m
                var r = TrunkRules.Step(s, g, ref t, new Vector3(body.x, 0f, body.y), 0.02f); body += r.BodyFix;
                if (k > 5 && r.State != TrunkState.Stuck) notStuck++;
            }
            Assert.AreEqual(0, notStuck, "stuck, the one state, the whole time");
            body.x -= 0.6f; var still = TrunkRules.Step(s, g, ref t, new Vector3(body.x, 0f, body.y), 0.02f);
            Assert.AreNotEqual(TrunkState.Stuck, still.State, "stepping back lets the pull go");
        }

        [Test]
        public void UpIsHarderThanAcrossWhichIsHarderThanDown()
        {
            var g = Plane(10f, 0f, 0.3f); var s = S; // down 10 deg on packed snow (mu 0.10) it goes by itself
            var t = Lying(g, Vector2.zero, Vector2.right);
            float up = TrunkRules.Need(s, g, t, Vector2.right, out _, out float upDeg);
            float across = TrunkRules.Need(s, g, t, Vector2.up, out _, out _);
            float down = TrunkRules.Need(s, g, t, Vector2.left, out _, out _);
            Assert.Greater(up, across); Assert.Greater(across, down);
            Assert.AreEqual(10f, upDeg, 0.3f);
            Assert.Less(down, 0f, "down 10 deg on packed snow it goes by itself");
        }

        [Test]
        public void PackedIsEasierThanLooseWhichIsEasierThanBare()
        {
            var s = S; float Pull(GroundData g) { var t = Lying(g, Vector2.zero, Vector2.right); return TrunkRules.Need(s, g, t, Vector2.right, out _, out _); }
            float packed = Pull(Plane(0f, 0f, 0.3f)), loose = Pull(Plane(0f, 0.1f, 0.2f)), deep = Pull(Plane(0f, 0.5f, 0f)), bare = Pull(Plane(0f, 0f, 0f));
            Assert.Less(packed, loose); Assert.Less(loose, bare);
            Assert.Greater(deep, loose, "deep loose snow ploughs");
        }

        [Test]
        public void TooHeavyUphillIsStuck()
        {
            var g = Plane(15f, 0.3f, 0f); var t = Lying(g, Vector2.zero, Vector2.right, 7f, 0.2f); // 355 kg: the fire scene's dead tree
            var r = Drag(g, ref t, Vector2.right, 1f, 2f, out float went);
            Assert.AreEqual(TrunkState.Stuck, r.State); Assert.AreEqual(S.maxPullN, r.PullN, 1e-3f);
            Assert.Less(went, 0.05f, "it did not move");
            Assert.AreNotEqual(Vector2.zero, r.BodyFix, "the trunk holds the body back");
        }

        // still: static friction holds it below mu_s; past it, it starts by itself
        [Test]
        public void ItSlidesOnlyPastTheFrictionAngle()
        {
            var s = S; float muS = s.muPacked * s.staticFactor;
            float holds = Mathf.Atan(s.muPacked * 0.8f) * Mathf.Rad2Deg, between = Mathf.Atan((s.muPacked + muS) * 0.5f) * Mathf.Rad2Deg, runs = Mathf.Atan(muS * 1.3f) * Mathf.Rad2Deg;
            foreach (var (deg, moves) in new[] { (holds, false), (between, false), (runs, true) })
            {
                var g = Plane(deg, 0f, 0.3f); var t = Lying(g, Vector2.zero, Vector2.up, 5f, 0.14f, false); var start = t.Head;
                for (int k = 0; k < 100; k++) TrunkRules.Step(s, g, ref t, new Vector3(20f, 0f, 20f), 0.02f);
                Assert.AreEqual(moves, Vector3.Distance(start, t.Head) > 0.05f, $"{deg:0.0} deg");
            }
        }

        // between the kinetic and the static angle: still it stays; dragged along the slope it drifts down and keeps going after
        // the pull stops. Before that the pull needed goes slack, and it starts slow (creeping): a danger you can read.
        [Test]
        public void BetweenTheAnglesADraggedTrunkCreepsOnAndThePullGoesSlackFirst()
        {
            var s = S; float muS = s.muPacked * s.staticFactor; float deg = Mathf.Atan((s.muPacked + muS) * 0.5f) * Mathf.Rad2Deg;
            var g = Plane(deg, 0f, 0.3f); // rises toward +x: down is -x
            var t = Lying(g, Vector2.zero, Vector2.left); // head at 0, the trunk lies uphill of it
            // the body walks downhill dragging it: the pull needed is small (slack)
            var r = Drag(g, ref t, Vector2.left, 0.8f, 1.5f, out _);
            float flat = t.Kg * TrunkRules.G * s.muPacked;
            Assert.Less(r.NeedN, s.slackShare * flat, "dragging it down the slope the pull goes slack");
            // let go: it keeps moving by itself, slowly at first
            t.Held = false; var at = t.Head; var first = TrunkRules.Step(s, g, ref t, new Vector3(50f, 0f, 50f), 0.02f);
            Assert.That(first.State == TrunkState.Creeping || first.State == TrunkState.Sliding, "moving on by itself, got " + first.State);
            for (int k = 0; k < 150; k++) TrunkRules.Step(s, g, ref t, new Vector3(50f, 0f, 50f), 0.02f);
            Assert.Greater(Vector3.Distance(at, t.Head), 0.5f, "it crept on down the slope");
        }

        // too steep to hold: the grip goes, and a trunk running into the body shoves it
        [Test]
        public void TooSteepToHoldTheGripGoesAndItShovesTheBody()
        {
            var s = S; var g = Plane(25f, 0f, 0.3f); // down = -x
            var t = Lying(g, new Vector2(-1.2f, 0f), Vector2.left, 6f, 0.18f, true); // 246 kg: head at x -1.2, the tail uphill at x 4.8
            // the body just below the held end
            bool lost = false, shoved = false; var body = new Vector2(-2.0f, 0f);
            for (int k = 0; k < 200; k++)
            {
                var r = TrunkRules.Step(s, g, ref t, new Vector3(body.x, 0f, body.y), 0.02f);
                lost |= r.LostGrip; if (r.BodyFix.x < -1e-3f) shoved = true; body += r.BodyFix;
            }
            Assert.IsTrue(lost, "the grip went"); Assert.IsFalse(t.Held);
            Assert.IsTrue(shoved, "the running trunk shoved the body downhill");
        }

        [Test]
        public void TheSameInputsGiveTheSameEnds()
        {
            Trunk Run() { var g = Plane(6f, 0.05f, 0.1f); var t = Lying(g, Vector2.zero, Vector2.right); Drag(g, ref t, new Vector2(1f, 0.6f), 1.2f, 4f, out _); return t; }
            var a = Run(); var b = Run();
            Assert.AreEqual(a.Head, b.Head); Assert.AreEqual(a.Tail, b.Tail); Assert.AreEqual(a.Vel, b.Vel);
        }

        [Test]
        public void TheTailFollowsAtTheTrunksLength()
        {
            var g = Plane(0f, 0f, 0.3f); var t = Lying(g, Vector2.zero, Vector2.right); float len = t.Length;
            Drag(g, ref t, new Vector2(0.3f, 1f), 1f, 12f, out _);
            Assert.AreEqual(len, t.Length, 1e-3f);
            var d = new Vector2(t.Head.x - t.Tail.x, t.Head.z - t.Tail.z).normalized;
            Assert.Greater(Vector2.Dot(d, new Vector2(0.3f, 1f).normalized), 0.9f, "it swung round to trail behind");
        }

        // the groove: loose snow pushed aside into berms (kept), part pressed into the bed (the only loss, as a footprint)
        [Test]
        public void TheGrooveKeepsTheSnowAndShows()
        {
            var g = Plane(0f, 0.4f, 0.1f); var ts = new TrunkSnowSettings { pressShare = 0f };
            double Total() { double s = 0; for (int n = 0; n < g.LooseLayer.Length; n++) s += g.LooseLayer[n] + g.PackedLayer[n]; return s * g.Cell * g.Cell; }
            double before = Total(); var snow = new TrunkSnow(g); var t = Lying(g, Vector2.zero, Vector2.right);
            var s = S; var body = new Vector2(s.reachM, 0f);
            for (int k = 0; k < 250; k++) { body.x += 0.02f; var r = TrunkRules.Step(s, g, ref t, new Vector3(body.x, 0f, body.y), 0.02f); body += r.BodyFix; snow.Groove(ts, t); }
            Assert.AreEqual(before, Total(), before * 1e-6, "pushed aside, not lost");
            Assert.Greater(snow.Pushed, 0.5, "it ploughed");
            g.Nearest(0f, 0f, out int i, out int j);
            Assert.LessOrEqual(g.LooseAt(i, j), ts.leaveM + 1e-4f, "the groove is down to the bed");
            g.Nearest(0f, 0.14f + ts.bermOutM, out int bi, out int bj); g.Nearest(0f, -0.14f - ts.bermOutM, out int ci, out int cj);
            Assert.Greater(g.LooseAt(bi, bj), 0.5f, "a berm on one side"); Assert.Greater(g.LooseAt(ci, cj), 0.5f, "and on the other");

            // with pressing: the only loss is the squeeze
            var g2 = Plane(0f, 0.4f, 0.1f); var ts2 = new TrunkSnowSettings(); g = g2; double b2 = Total(); var snow2 = new TrunkSnow(g2);
            var t2 = Lying(g2, Vector2.zero, Vector2.right); snow2.Stamp(ts2, t2);
            Assert.AreEqual(b2 - snow2.Squeezed, Total(), b2 * 1e-6);
            Assert.Greater(snow2.Squeezed, 0.0);
        }

        // dragged at an angle to the grid, the groove is one unbroken furrow along the path, not a row of pits
        [Test]
        public void TheGrooveIsAFurrowNotPits()
        {
            var g = Plane(0f, 0.4f, 0.1f); var ts = new TrunkSnowSettings { pressShare = 0f }; var snow = new TrunkSnow(g);
            var dir = new Vector2(Mathf.Cos(0.5f), Mathf.Sin(0.5f)); var t = Lying(g, Vector2.zero, dir); var s = S; var body = dir * s.reachM;
            for (int k = 0; k < 400; k++) { body += dir * 0.02f; var r = TrunkRules.Step(s, g, ref t, new Vector3(body.x, 0f, body.y), 0.02f); body += r.BodyFix; snow.Groove(ts, t); }
            int pits = 0, n = 0;
            float headAt = Vector2.Dot(new Vector2(t.Head.x, t.Head.z), dir); Assert.Greater(headAt, 1.5f, "it was dragged");
            for (float d = -4.5f; d <= headAt - 0.2f; d += 0.1f) // the path the trunk has covered
            {
                var p = dir * d; g.Nearest(p.x, p.y, out int i, out int j); n++;
                if (g.LooseAt(i, j) > ts.leaveM + 0.05f) pits++;
            }
            Assert.AreEqual(0, pits, $"{pits} of {n} points along the path still hold the snow: the groove has gaps");
        }

        // lying still it is an obstacle: snow falls onto it and does not lift it (buried), and its top shelters the window drift
        [Test]
        public void LyingStillItGetsBuriedAndSheltersTheWind()
        {
            var g = Plane(0f, 0.3f, 0.1f); var f = new SnowField(g, 2, 20f); f.SetFocus(Vector3.zero);
            var s = S; var t = Lying(g, Vector2.zero, Vector2.up, 5f, 0.14f, false); var ts = new TrunkSnowSettings();
            var snow = new TrunkSnow(g, f.WallAt); snow.Groove(ts, t, true); TrunkRules.Settle(s, g, ref t);
            float y0 = t.Head.y;
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++) g.AddSnow(i, j, 0.4f); // a night of snowfall
            for (int k = 0; k < 20; k++) TrunkRules.Step(s, g, ref t, new Vector3(20f, 0f, 20f), 0.02f);
            Assert.AreEqual(y0, t.Head.y, 1e-5f, "it did not rise with the new snow");
            Assert.Greater(g.SurfaceHeight(t.Head.x, t.Head.z), t.Head.y + t.Radius, "buried");

            snow.Shelter(ts, f, t);
            Assert.Greater(snow.ShelterCells, 3, "its cells carry its top");
            int set = 0; for (int c = 0; c < f.Drift.ObstacleTop.Length; c++) if (!float.IsNaN(f.Drift.ObstacleTop[c])) { set++; Assert.IsFalse(f.Drift.Blocked[c]); }
            Assert.AreEqual(snow.ShelterCells, set);
            snow.ClearShelter(f); for (int c = 0; c < f.Drift.ObstacleTop.Length; c++) Assert.IsTrue(float.IsNaN(f.Drift.ObstacleTop[c]));
        }

        // a trunk standing out of the snow shelters the cells downwind: the window drift carries less there
        [Test]
        public void ItsTopShieldsTheCellsDownwind()
        {
            var g = Plane(0f, 0.05f, 0.05f); var f = new SnowField(g, 2, 20f); f.SetFocus(Vector3.zero);
            var t = Lying(g, Vector2.zero, Vector2.up, 6f, 0.3f, false); var ts = new TrunkSnowSettings(); var snow = new TrunkSnow(g, f.WallAt);
            snow.Shelter(ts, f, t);
            var p = DriftParams.Default; var d = f.Drift; var wind = new Vector2(1f, 0f);
            d.Grid.ShelterAndCarry(p, wind, 15f, 0, d.Nz);
            int lx = Mathf.FloorToInt((1.6f - g.Origin.x + g.Cell * 0.5f) / d.Cell) - f.WinX0, lz = Mathf.FloorToInt((-g.Origin.y - 2f + g.Cell * 0.5f) / d.Cell) - f.WinZ0;
            int lee = d.Index(lx, lz), open = d.Index(lx - 6, lz);
            Assert.Greater(d.Shelter[lee], d.Shelter[open], "the lee of the trunk is sheltered");
        }

        // the axe: every round's kg plus what is left is the trunk; a full round weighs what its own length would; the last rest goes whole
        [Test]
        public void CuttingRoundsKeepsTheMass()
        {
            var s = S; var g = Plane(4f, 0.1f, 0.2f);
            var t = Lying(g, Vector2.zero, Vector2.right, 7f, 0.2f, held: false); t.Wet = 0.12f; t.Kg = Trunk.Mass(7f, 0.2f, s.dryKgM3, t.Wet);
            float before = t.Kg, sum = 0f; int cuts = 0; bool whole = false; bool head = true;
            while (!whole && cuts < 100)
            {
                float len0 = t.Length;
                float kg = TrunkRules.CutEnd(s, ref t, head, s.cutM, out whole, out var at); sum += kg; cuts++;
                if (!whole)
                {
                    Assert.AreEqual(Trunk.Mass(s.cutM, 0.2f, s.dryKgM3, 0.12f), kg, 1e-2f, "a round weighs what its length does");
                    Assert.AreEqual(len0 - s.cutM, t.Length, 1e-3f, "the trunk is one round shorter");
                    TrunkRules.Settle(s, g, ref t);
                    Assert.AreEqual(TrunkRules.Lie(s, g, new Vector2(t.Head.x, t.Head.z), t.Radius), t.Head.y, 1e-3f, "the cut end lies on the ground");
                    Assert.AreEqual(t.Kg, Trunk.Mass(t.Length, 0.2f, s.dryKgM3, 0.12f), 0.05f, "what is left still weighs its length");
                }
                head = !head; // from both ends
            }
            Assert.IsTrue(whole); Assert.AreEqual(0f, t.Kg, 1e-4f);
            Assert.AreEqual(before, sum, 1e-2f, "every kg of the trunk came off in rounds");
            Assert.AreEqual(Mathf.CeilToInt((7f - s.minLengthM) / s.cutM), cuts, 1, "about length / cut rounds");
        }

        // F: a release before 0.3 s is a tap, acted on at the release; past 0.3 s the axe starts and the release does nothing
        [Test]
        public void FTapAndHoldSplitAtTheLine()
        {
            var s = S; const float dt = 0.02f;
            Press Run(float heldS, out bool holdStarted)
            {
                var p = new TapHold(); holdStarted = false; var last = Press.None;
                p.Update(true, dt, s.holdS); // the press frame
                for (float t = 0f; t < heldS - 1e-4f; t += dt) { var r = p.Update(true, dt, s.holdS); if (r == Press.HoldStart) holdStarted = true; Assert.AreNotEqual(Press.Tap, r, "no tap while down"); }
                last = p.Update(false, dt, s.holdS); return last;
            }
            Assert.AreEqual(Press.Tap, Run(0.04f, out bool h1)); Assert.IsFalse(h1, "a quick tap never swings the axe");
            Assert.AreEqual(Press.Tap, Run(0.28f, out bool h2)); Assert.IsFalse(h2, "0.28 s is still a tap");
            Assert.AreEqual(Press.None, Run(0.32f, out bool h3)); Assert.IsTrue(h3, "0.32 s is the axe: the release does nothing");
            Assert.AreEqual(Press.None, Run(2f, out bool h4)); Assert.IsTrue(h4);
            var q = new TapHold(); q.Update(true, dt, s.holdS); int starts = 0; for (int k = 0; k < 100; k++) if (q.Update(true, dt, s.holdS) == Press.HoldStart) starts++;
            Assert.AreEqual(1, starts, "the hold starts once");
        }
        // TRUNK6: 4 of 13 re-grabs failed at 1.3 m: the body stands where the axe cut, the trunk's collider keeps it off the new end
        [Test]
        public void TheEndJustCutIsStillInGrabReach()
        {
            var s = S; var g = Plane(0f, 0.3f, 0f); var t = Lying(g, Vector2.zero, Vector2.right, 6f, 0.2f, false);
            var body = new Vector2(t.Head.x, t.Head.z) + new Vector2(-0.6f, 1.3f); // where the axe stood: 0.6 m in from the end, 1.3 m off it (the play-through: the collider kept the body there)
            TrunkRules.CutEnd(s, ref t, true, s.cutM, out bool whole, out _); Assert.IsFalse(whole);
            float d = Vector2.Distance(body, new Vector2(t.Head.x, t.Head.z));
            Assert.Greater(d, 1.2f, "the old 1.2 m reach would miss it (the bug)");
            Assert.LessOrEqual(d, TrunkRules.GrabReachM(s), "the new end is in reach from where the axe stood");
        }

        // TRUNK6: the stuck line names the length that starts here, rounded down to 0.5 m
        [Test]
        public void TheStuckLineNamesALengthThatStarts()
        {
            var s = S;
            Assert.AreEqual(6.3f, TrunkRules.StartableM(s, 6.3f, s.maxPullN), 1e-4f, "it starts: keep it all");
            Assert.AreEqual(2.0f, TrunkRules.StartableM(s, 6.3f, 760f), 1e-4f, "6.3 m x 270 / 760 = 2.24 -> 2.0");
            Assert.AreEqual(0f, TrunkRules.StartableM(s, 2f, 5000f), 1e-4f, "not even half a metre");
            Assert.LessOrEqual(TrunkRules.StartableM(s, 6.3f, 760f) * 760f / 6.3f, s.maxPullN, "the named length starts with the hands' most");
        }
    }
}
