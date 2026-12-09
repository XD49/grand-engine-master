using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using GrandEngine.Raider4Bench;

namespace GrandEngine.Tests
{
    // RAID-FIX-1 (director 12-09): raiders spread out instead of coming in lines and overlapping; the attack's leg flips are gone.
    public class RaidFix1Tests
    {
        static readonly Vector2Int T = new Vector2Int(60, -120);
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1; Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Knobs.Reload(); Raider4Pieces.Clear(); }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (Engineer.I) Object.DestroyImmediate(Engineer.I.gameObject); Engineer.I = null;
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Raider4Pieces.Clear();
            Knobs.Reload(); FreshStatics.End();
        }
        static void Run(float secs, float dt = 0.05f) { for (float t = 0f; t < secs - 1e-4f; t += dt) { Raider.StepAll(dt); Cmds.ApplyAll(); Players.Tick(dt); } }
        static float FlatD(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
        static float MinGap(List<Raider> rs) { float m = 999f; for (int i = 0; i < rs.Count; i++) for (int j = i + 1; j < rs.Count; j++) m = Mathf.Min(m, FlatD(rs[i].pos, rs[j].pos)); return m; }

        // a raid of n, side by side 4 m apart (as Ring1Visits sends them), 40 m out from one chest; returns each raider's bearing round
        // the chest (deg) when it first came within 7 m, and the least gap between any two raiders over the run
        static (List<float> bearings, float minGap, List<Raider> rs) Raid(int n)
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var ch = Chest.Make(T); var c = ch.Centre;
            var dir = new Vector3(0.3f, 0f, 1f).normalized;
            var rs = Ring1Enemy.Spawn(n, c + dir * 40f, 4f, Vector3.Cross(Vector3.up, dir));
            var bear = new float[n]; for (int i = 0; i < n; i++) bear[i] = float.NaN;
            float gap = 999f;
            for (int s = 0; s < 400; s++)
            {
                Run(0.05f);
                if (s > 40) gap = Mathf.Min(gap, MinGap(rs)); // after the first two seconds (they set off side by side)
                for (int i = 0; i < n; i++) if (float.IsNaN(bear[i]) && FlatD(rs[i].pos, c) < 7f) { var b = rs[i].pos - c; bear[i] = Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg; }
            }
            var l = new List<float>(); foreach (var b in bear) if (!float.IsNaN(b)) l.Add(b);
            return (l, gap, rs);
        }
        static float Spread(List<float> b) { float lo = 999f, hi = -999f; float m = b[0]; foreach (var x in b) { float d = Mathf.DeltaAngle(m, x); lo = Mathf.Min(lo, d); hi = Mathf.Max(hi, d); } return hi - lo; }

        [Test]
        public void Spacing_On_FourRaidersFanOut_AndKeepABodyWidthApart()
        {
            Assert.AreEqual(1, Knobs.GetI("ring1_enemy_spacing", 0), "default ON");
            var (b, gap, _) = Raid(4);
            Assert.AreEqual(4, b.Count, "all four reached the chest");
            Assert.Greater(Spread(b), 50f, "they come in on their own bearings round the target (fan)");
            Assert.Greater(gap, Knobs.Get("ring1_enemy_sep_m", 2.4f) * 0.75f, "never on top of each other: about a body width apart");
        }

        [Test]
        public void Spacing_Off_IsTheOldBehaviour()
        {
            Knobs.Set("ring1_enemy_spacing", 0f);
            var (b, gap, rs) = Raid(4);
            Assert.AreEqual(4, b.Count);
            Assert.Less(Spread(b), 35f, "the old way: all in from the same side");
            Assert.Less(gap, 2f, "the old 1.2 m push lets bodies overlap");
            foreach (var r in rs) Assert.AreEqual(Vector3.zero, r.FanDir, "no fan");
        }

        [Test]
        public void Separation_TwoOnOneSpot_PushApartToSepM()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Chest.Make(T + new Vector2Int(0, 30));
            var rs = Ring1Enemy.Spawn(2, Grid.ToWorld(T));
            rs[1].pos = rs[1].prevPos = rs[0].pos + new Vector3(0.1f, 0f, 0f); rs[1].r1Hold = 0f;
            Run(0.5f);
            Assert.GreaterOrEqual(FlatD(rs[0].pos, rs[1].pos), Knobs.Get("ring1_enemy_sep_m", 2.4f) * 0.9f, "a body width apart");
        }

        [Test]
        public void Fan_FourOnOneTarget_GetFourBearings_InOrderOfTheirSide()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var ch = Chest.Make(T); var c = ch.Centre; var dir = Vector3.forward;
            var rs = Ring1Enemy.Spawn(4, c + dir * 40f, 4f, Vector3.right);
            foreach (var r in rs) r.r1Hold = 0f;
            Run(0.6f);
            var ang = new List<float>(); foreach (var r in rs) { Assert.Greater(r.FanDir.sqrMagnitude, 0.5f, "each has a bearing"); ang.Add(Mathf.Atan2(r.FanDir.x, r.FanDir.z) * Mathf.Rad2Deg); }
            ang.Sort();
            float fan = Knobs.Get("ring1_enemy_fan_deg", 28f);
            for (int i = 1; i < 4; i++) Assert.AreEqual(fan, Mathf.DeltaAngle(ang[i - 1], ang[i]), 3f, "fan_deg apart");
        }

        [Test]
        public void Stagger_RaidSetsOffApart_KnobOffAllAtOnce()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var rs = Ring1Enemy.Spawn(4, Grid.ToWorld(T), 4f, Vector3.right);
            Assert.AreEqual(0f, rs[0].r1Hold);
            for (int i = 1; i < 4; i++) Assert.Greater(rs[i].r1Hold, rs[i - 1].r1Hold, "later ones wait longer");
            Knobs.Set("ring1_enemy_spacing", 0f);
            foreach (var r in Ring1Enemy.Spawn(3, Grid.ToWorld(T) + Vector3.forward * 20f)) Assert.AreEqual(0f, r.r1Hold);
        }

        // the attack frame by frame (the real brain + view + rig, a 20 Hz sim under a 60 fps view): no leg part turns more than the cap
        // in a frame, the body stays upright; Raider4 needs the cap almost never (it is a guard, not the fix)
        [TestCase(0, false)] [TestCase(1, false)] [TestCase(2, false)] [TestCase(3, false)]
        [TestCase(0, true)] [TestCase(1, true)] [TestCase(2, true)] [TestCase(3, true)]
        public void Attack_NoLegFlips_BodyUpright(int mode, bool r5)
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var w = RaidFix1Probe.Run(mode, r5, $"test_{mode}_{(r5 ? 5 : 4)}");
            Assert.Greater(w.upMin, 0.9f, "the body never tips over");
            Assert.LessOrEqual(w.jump, Knobs.Get("raider4_leg_max_dps", 1800f) / 60f + 0.5f, "no leg part whips round in one frame");
            if (!r5) Assert.LessOrEqual(w.capped, 20, "Raider4: the turn cap is a guard, the legs are smooth without it");
        }

        [Test]
        public void OldRigKnobs_StillGiveTheOldFlips() // proves the probe sees the bug the fix removed
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var k in new[] { "raider4_vel_rate", "raider4_stab_settle_rate", "raider4_ik_pole", "raider4_stab_follow", "raider4_leg_max_dps", "ring1_enemy_face_dps", "ring1_enemy_reach_hyst_m", "ring1_enemy_rig_real_speed" }) Knobs.Set(k, 0f);
            var w = RaidFix1Probe.Run(2, false, "test_old");
            Assert.Greater(w.jump, 60f, "the old rig flips a leg on the walk-by");
        }
    
        // director 12-09 "they gang me, all my base wiped out": one raider takes ring1_enemy_wreck_time_k (2.5) times longer to wreck a building
        float WreckSecs(float k)
        {
            Down(); Up(); UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; Knobs.Set("ring1_enemy_wreck_time_k", k);
            var ch = Chest.Make(T); var r = Ring1Enemy.Spawn(1, ch.Centre + Vector3.forward * 1.2f)[0];
            for (float t = 0f; t < 120f; t += 0.05f) { Raider.StepAll(0.05f); Cmds.ApplyAll(); Players.Tick(0.05f); if (!ch.Alive || ch.wrecked) return t; }
            return 999f;
        }
        [Test] public void WreckTime_RaidersTake2_5xLongerOnBuildings_KnobOneIsOld()
        {
            float old = WreckSecs(1f), now = WreckSecs(2.5f);
            Debug.Log($"RAIDFIX1 wreck: one raider on a chest {old:F1} s (k 1) -> {now:F1} s (k 2.5)");
            Assert.Less(old, 120f, "the old raider wrecks the chest"); Assert.Less(now, 120f, "the new one still wrecks it");
            Assert.That(now / old, Is.InRange(2.2f, 2.8f), "about 2.5x longer");
        }
        class Dummy : IFighter { public float got; public Side Side => Side.Ours; public Vector3 At => Vector3.zero; public bool Down => false; public bool Mobile => true; public void TakeHit(float d, Vector3 dir, IFighter by) => got += d; }
        [Test] public void WreckTime_HitsOnThePlayerUnchanged()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; Knobs.Set("ring1_enemy_wreck_time_k", 2.5f);
            var r = Ring1Enemy.Spawn(1, Vector3.zero)[0]; var p = new Dummy();
            Sides.Hit(p, 25f, Vector3.forward, r);
            Assert.AreEqual(25f, p.got, 1e-4f, "a fighter (the player) takes the full hit");
        }
}
}
