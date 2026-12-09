using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // STORM-1: the storm clock, the warning, and what a storm does to warmth and fuel.
    public class Storm1Tests
    {
        Engineer en; System.Collections.Generic.List<Heat.Point> points;

        [SetUp] public void Up()
        {
            points = new System.Collections.Generic.List<Heat.Point>(Heat.Points);
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); Storm.Reset();
            Knobs.Set("ring1_storm_on", 1); // storms ship off (Lead call 30a63bbf); these tests are about a storm that is on
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            Grid.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Storm.Reset();
            Ring1.OnForTest = -1; FreshStatics.End(); Heat.Points.Clear(); Heat.Points.AddRange(points);
        }
        static void Run(float s, float dt = 0.5f) { for (float t = 0f; t < s - 1e-4f; t += dt) Storm.Tick(dt); }

        [Test]
        public void Storm1_Clock_WarnsThenBlows_ThenAGapOf12To20Min()
        {
            Knobs.Set("ring1_storm_first_s", 200); Knobs.Set("ring1_storm_len_min_s", 240); Knobs.Set("ring1_storm_len_max_s", 240);
            Run(100f); Assert.IsFalse(Storm.Warning); Assert.AreEqual(0f, Storm.Look, 1e-4f, "clear before the warning");
            Run(20f); Assert.IsTrue(Storm.Warning, "90 s before"); Assert.IsFalse(Storm.On);
            float l1 = Storm.Look; Run(40f); Assert.Greater(Storm.Look, l1, "the look grows through the warning");
            Assert.AreEqual(1f, Storm.ColdMult, 1e-4f, "the warning changes nothing but the look");
            Run(45f); Assert.IsTrue(Storm.On, "the storm"); Assert.AreEqual(1, Storm.Count); Assert.AreEqual(1f, Storm.Look, 1e-4f);
            Assert.AreEqual(2f, Storm.ColdMult, 1e-4f); Assert.AreEqual(1.5f, Storm.FuelMult, 1e-4f);
            Run(240f); Assert.IsFalse(Storm.On, "4 min later it is over");
            Assert.GreaterOrEqual(Storm.ToNext, 720f - 1f); Assert.LessOrEqual(Storm.ToNext, 1200f, "the next one 12 to 20 min off");
            Knobs.Set("ring1_storm_on", 0); Storm.Force(1f); Run(5f); Assert.IsFalse(Storm.On, "ring1_storm_on 0: never");
        }

        [Test]
        public void Storm1_WarmthDrainsTwiceAsFast_StovesBurnHalfAgainAsFast()
        {
            Knobs.Set("ring1_warm_drain_k", 1); // TUNE-1 ships 1.5 (Tune1Tests); this pins the storm's x2 on one a second
            en = Engineer.Make(Ring1.BunkPos + new Vector3(0f, 0f, 40f)); Engineer.I = en; var p = Players.Get(0);
            Players.Tick(0.1f); float w0 = p.warm;
            for (int i = 0; i < 100; i++) Players.Tick(0.1f);
            Assert.AreEqual(w0 - 10f, p.warm, 0.05f, "clear: 1 a second");
            Storm.Force(0f); Storm.Tick(0.01f); Assert.IsTrue(Storm.On);
            float w1 = p.warm; for (int i = 0; i < 100; i++) Players.Tick(0.1f);
            Assert.AreEqual(w1 - 20f, p.warm, 0.05f, "storm: 2 a second");

            var b = FieldBurner.Make(new Vector2Int(60, -120)); b.Take(OreType.Coal, b.origin); b.Wake(); b.Tick(0.1f);
            float left = b.burnLeft; b.Tick(10f);
            Assert.AreEqual(left - 15f, b.burnLeft, 0.05f, "storm: 10 s burns 15 s of coal");
        }
    }
}
