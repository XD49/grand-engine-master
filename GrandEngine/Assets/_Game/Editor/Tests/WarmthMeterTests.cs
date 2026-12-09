using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R2: the warmth meter (90 s out, warnings, refill near any heat, empty = health drains, down = wake at the
    // bunk with the sack left where you fell; heater II = 150 s).
    public class WarmthMeterTests
    {
        Engineer en; int clips, downs; System.Collections.Generic.List<Heat.Point> points;
        const float Dt = 0.1f;

        [SetUp] public void Up()
        {
            points = new System.Collections.Generic.List<Heat.Point>(Heat.Points);
            FreshStatics.Begin(); Ring1.OnForTest = 1; Players.Reset(); Cmds.Reset(); Sack.Reset(); Ring1.SetHeat();
            clips = Fight.Clips; downs = Fight.Downs; Fight.Clips = 0;
        }
        [TearDown] public void Down()
        {
            Knobs.Reload(); // HARD-1 knobs set by a test
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; WarmthMeter.Warned = null;
            Fight.Clips = clips; Fight.Downs = downs;
            Players.Reset(); Cmds.Reset(); Sack.Reset(); FreshStatics.End(); Heat.Points.Clear(); Heat.Points.AddRange(points);
        }
        Engineer Player(Vector3 at) { en = Engineer.Make(at); return en; }
        static Vector3 Open => Ring1.HomeHeatPos + new Vector3(0f, 0f, -40f); // well outside the home heat
        static void Run(float secs) { for (int i = 0, n = Mathf.RoundToInt(secs / Dt); i < n; i++) Players.Tick(Dt); }

        [Test]
        public void R2_NinetySecondsOut_WarnsAt30And10_EmptyKillsIn20_WakeAtTheBunk_SackLeftBehind()
        {
            Assert.IsFalse(Heat.WarmAt(Open), "the test spot is in the open");
            Knobs.Set("ring1_bunk_cold", 0); Knobs.Set("ring1_death_drop_pockets", 0); // the R2 rules (HARD-1 has its own tests)
            Knobs.Set("ring1_warm_drain_k", 1); // TUNE-1 ships 1.5 (Tune1Tests); this pins the R2 mechanism at one second a second
            Player(Open); var p = Players.Get(0);
            for (int i = 0; i < 6; i++) en.Add(OreType.Iron);
            var warns = new System.Collections.Generic.List<int>(); WarmthMeter.Warned = (id, s) => warns.Add(s);

            Run(59f); Assert.AreEqual(90f - 59f, p.warm, 0.3f, "one second a second in the open");
            Assert.IsEmpty(warns);
            Run(2f); CollectionAssert.AreEqual(new[] { 30 }, warns, "first warning at 30 s left");
            Run(20f); CollectionAssert.AreEqual(new[] { 30, 10 }, warns, "second at 10 s");
            Assert.AreEqual(Fight.DiverHp, p.hp, 0.01f, "health holds while the meter has warmth");

            Run(9.5f); Assert.AreEqual(0f, p.warm, 1e-3f, "empty after 90 s");
            Run(10f); Assert.AreEqual(Fight.DiverHp * 0.5f, p.hp, 3f, "health drains: half gone after 10 s");
            Assert.IsFalse(p.Dead);
            Run(11f); Assert.IsTrue(p.Dead, "dead about 20 s after the meter ran out");
            Assert.AreEqual(1, Sack.Drops.Count, "the sack is left where you fell");
            Assert.AreEqual(6, Sack.Drops[0].ore.Count); Assert.AreEqual(0, Sack.Count(en));
            Assert.AreEqual(Open.x, Sack.Drops[0].pos.x, 0.01f); Assert.AreEqual(Open.z, Sack.Drops[0].pos.z, 0.01f);
            Assert.AreEqual(Ring1.WakePos, Engineer.WakePos, "you wake beside the bunk");

            Run(WarmthMeter.WakeS + 0.2f);
            Assert.IsFalse(p.Dead); Assert.AreEqual(1, p.life, "awake again");
            Assert.AreEqual(Ring1.WakePos.x, en.transform.position.x, 0.01f, "the sim puts you beside the bunk"); Assert.AreEqual(Ring1.WakePos.z, en.transform.position.z, 0.01f);
            Sack.Step(); Assert.AreEqual(1, Sack.Drops.Count, "the sack still lies where you fell");
            Players.Tick(Dt); Assert.AreEqual(90f, p.warm, 0.2f, "with a full meter");
        }

        [Test]
        public void R2_AnyHeatInTheSharedFieldRefillsIn10s_HeaterII_Is150()
        {
            Knobs.Set("ring1_warm_drain_k", 1); Knobs.Set("ring1_warm_heater_s", 150); // TUNE-1 ships 1.5 and 135 (Tune1Tests); this pins the R2 mechanism
            Player(Open); var p = Players.Get(0);
            Run(90f); Assert.AreEqual(0f, p.warm, 1e-3f);
            // a heat point that is not the home or the bunk (build rule 1: the meter never asks what the source is)
            Heat.Points.Add(new Heat.Point { pos = Open, r = 3f, heat = 10f, name = "anything" });
            Run(5f); Assert.AreEqual(45f, p.warm, 0.5f, "half full after 5 s near heat");
            Run(5.2f); Assert.AreEqual(90f, p.warm, 0.01f, "full in 10 s");

            en.Add(OreType.HeaterII);
            Assert.AreEqual(150f, WarmthMeter.Max(0), "heater II carried: 150 s");
            Run(10.2f); Assert.AreEqual(150f, p.warm, 0.01f, "it fills to the bigger meter");
            Heat.Points.RemoveAt(Heat.Points.Count - 1);
            Run(100f); Assert.AreEqual(50f, p.warm, 0.5f, "and lasts 150 s in the open");
            Assert.AreEqual(Fight.DiverHp, p.hp, 0.01f);

            Ring1.OnForTest = 0;
            float w = p.warm; Run(5f); Assert.AreEqual(w, p.warm, "ring1_on 0: no meter");
        }
    }
}
