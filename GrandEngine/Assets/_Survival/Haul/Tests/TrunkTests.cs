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
            Assert.AreEqual(Mathf.PI * 0.14f * 0.14f * 5f * 500f, Trunk.Mass(5f, 0.14f, 500f), 1e-3f);
            Assert.AreEqual(153.9f, Trunk.Mass(5f, 0.14f, 500f), 0.1f);
            Assert.AreEqual(241.3f, Trunk.Mass(6f, 0.16f, 500f), 0.1f);
        }

        [Test]
        public void AFlatPullOnPackedSnowIsKgTimesGTimesMu()
        {
            var g = Plane(0f, 0f, 0.3f); var t = Lying(g, Vector2.zero, Vector2.right);
            var r = Drag(g, ref t, Vector2.right, 1f, 3f, out float went);
            Assert.AreEqual(t.Kg * TrunkRules.G * S.muPacked, r.PullN, 1f, "flat pull on packed snow");
            Assert.AreEqual(TrunkState.Pulled, r.State);
            Assert.Greater(went, 2.5f, "it came along");
            Assert.AreEqual(r.PullN / (TrunkRules.G * S.loadShare), r.LoadKg, 1e-3f, "the load is the pull / (g x share)");
        }

        [Test]
        public void UpIsHarderThanAcrossWhichIsHarderThanDown()
        {
            var g = Plane(10f, 0f, 0.3f); var s = S;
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
            var g = Plane(15f, 0.3f, 0f); var t = Lying(g, Vector2.zero, Vector2.right, 7f, 0.2f); // about 440 kg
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
            var t = Lying(g, new Vector2(-1.2f, 0f), Vector2.left, 5f, 0.16f, true); // head at x -1.2, the tail uphill at x 3.8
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
            Drag(g, ref t, new Vector2(0.3f, 1f), 1f, 6f, out _);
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
    }
}
