using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // GATHER-1 (Lead/director 12-09): pick-ups round the base, wood, the tinned ration, the campfire; plus Coder 3's sleep line.
    public class GatherTests
    {
        Engineer en;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Campfire.Reset(); Heat.Points.Clear();
            Knobs.Set("ring1_gather_on", 1); Knobs.Set("ring1_campfire_on", 1);
            Gather.Seed(12345); Gather.RationLeft = 0f;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            Grid.Clear(); FieldBurner.Reset(); Campfire.Reset(); Heat.Points.Clear(); Gather.Spots.Clear(); Gather.RationLeft = 0f;
            Knobs.Reload(); Craft.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset();
            Ring1.OnForTest = -1; FreshStatics.End();
        }
        void StandAt(Vector3 p) { if (!en) { en = Engineer.Make(p); Engineer.I = en; } en.transform.position = p; }
        int SpotOf(Gather.Kind k) { for (int i = 0; i < Gather.Spots.Count; i++) if (Gather.Spots[i].kind == k && !Gather.Spots[i].Taken) return i; return -1; }

        [Test]
        public void Off_IsToday()
        {
            Knobs.Set("ring1_gather_on", 0); Knobs.Set("ring1_campfire_on", 0);
            Gather.Reset();
            Assert.AreEqual(0, Gather.Spots.Count, "nothing lies round the base");
            Assert.AreEqual(-1, Gather.Near(Ring1.Base));
            Craft.Reload();
            var pick = Craft.ForItem(OreType.Pick);
            Assert.AreEqual(0, System.Array.IndexOf(pick.ins, OreType.Wood) >= 0 ? 1 : 0, "the pick has no wood");
            var bench = System.Array.Find(Craft.Parts, r => r.id == "bench_r1");
            if (bench != null) Assert.IsFalse(System.Array.IndexOf(bench.ins, OreType.Wood) >= 0, "the bench has no wood");
            Assert.IsFalse(Ring1Make.Shows(Craft.ForItem(OreType.Campfire)), "no campfire recipe");
            Assert.AreEqual(1f, Gather.DrainK);
        }

        [Test]
        public void Scatter_Seeded_InTheRing_OutsideTheWarm()
        {
            int crates = 0, snags = 0, scrap = 0, coal = 0;
            foreach (var s in Gather.Spots)
            {
                var v = s.pos - Ring1.Base; v.y = 0f;
                Assert.GreaterOrEqual(v.magnitude, 15f - 1e-3f); Assert.LessOrEqual(v.magnitude, 60f + 1e-3f);
                if (s.kind == Gather.Kind.Crate) { crates++; Assert.That(s.left.Count, Is.InRange(2, 5)); }
                if (s.kind == Gather.Kind.Snag) { snags++; Assert.AreEqual(2, s.left.Count); }
                if (s.kind == Gather.Kind.Scrap) scrap++;
                if (s.kind == Gather.Kind.Coal) coal++;
            }
            Assert.AreEqual(14, scrap); Assert.AreEqual(10, coal); Assert.AreEqual(12, snags); Assert.That(crates, Is.InRange(6, 8));
            var first = Gather.Spots[0].pos; Gather.Seed(12345);
            Assert.AreEqual(first, Gather.Spots[0].pos, "the same seed, the same scatter (the save keeps only what is left)");
            Heat.Points.Add(new Heat.Point { pos = Ring1.Base, r = 40f, heat = 5f, name = "test" });
            Gather.Seed(777);
            int inWarm = 0; foreach (var s in Gather.Spots) if (Heat.WarmAt(s.pos)) inWarm++;
            Assert.Less(inWarm, Gather.Spots.Count / 4, "spots move out of a warm circle (12 tries each)");
        }

        [Test]
        public void HoldE_TakesIt_NoRespawn_SnagGivesWood()
        {
            int i = SpotOf(Gather.Kind.Scrap); StandAt(Gather.Spots[i].pos + new Vector3(1f, 0f, 0f));
            Assert.AreEqual(i, Gather.Near(en.transform.position));
            int had = en.CountOf(OreType.Scrap);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = i }).Ok);
            Assert.AreEqual(had + 1, en.CountOf(OreType.Scrap));
            Assert.IsTrue(Gather.Spots[i].Taken); Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = i }).Ok, "no respawn");
            int s = SpotOf(Gather.Kind.Snag); StandAt(Gather.Spots[s].pos);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = s }).Ok);
            Assert.AreEqual(2, en.CountOf(OreType.Wood), "a snag gives 2 wood");
            Assert.AreEqual(3f, Gather.HoldS(Gather.Kind.Snag)); Assert.AreEqual(0.6f, Gather.HoldS(Gather.Kind.Scrap), 1e-4f); Assert.AreEqual(2f, Gather.HoldS(Gather.Kind.Crate));
            int c = SpotOf(Gather.Kind.Coal); StandAt(Gather.Spots[c].pos + new Vector3(10f, 0f, 0f));
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = c }).Ok, "too far");
            var d = Ring1Save.Capture();
            Assert.AreEqual(Gather.Spots.Count, d.gatherN.Count); Assert.AreEqual(0, d.gatherN[i], "the save keeps it taken");
        }

        [Test]
        public void Ration_AtALitFire_HalvesTheDrain_For180s()
        {
            StandAt(Ring1.Base + new Vector3(30f, 0f, 30f)); en.Add(OreType.Ration);
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Eat }).Ok, "no fire, no meal");
            var fire = Campfire.Make(Grid.ToTile(en.transform.position) + new Vector2Int(1, 0));
            fire.Take(OreType.Wood, fire.origin); fire.Tick(0f);
            Assert.IsTrue(fire.Lit);
            Assert.IsTrue(Gather.CanEat(en));
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Eat }).Ok);
            Assert.AreEqual(0, en.CountOf(OreType.Ration)); Assert.AreEqual(180f, Gather.RationLeft, 1e-3f); Assert.AreEqual(0.5f, Gather.DrainK, 1e-4f);
            var p = Players.Get(0); Gather.Tick(p, 181f);
            Assert.AreEqual(1f, Gather.DrainK, "it wears off");
        }

        [Test]
        public void Campfire_WoodOnly_90sAWood_OutLeavesAsh_NewWoodRelights()
        {
            var f = Campfire.Make(Grid.ToTile(Ring1.Base) + new Vector2Int(20, 20));
            Assert.IsFalse(f.CanTake(OreType.Coal, f.origin), "wood only"); Assert.IsTrue(f.CanTake(OreType.Wood, f.origin));
            Assert.AreEqual(4, f.Limit);
            f.Take(OreType.Wood, f.origin); f.Tick(0f);
            Assert.IsTrue(f.Lit); Assert.AreEqual(90f, f.burnLeft, 1e-3f);
            var hp = Heat.Points.Find(h => h.name == Campfire.PointNameC); Assert.AreEqual(4f, hp.r, 1e-3f, "a 4 m warm circle");
            f.Tick(91f);
            Assert.IsFalse(f.Lit); Assert.IsFalse(f.burntOut, "out, but no hold-E relight");
            Assert.IsFalse(Heat.Points.Exists(h => h.name == Campfire.PointNameC), "no heat when out");
            f.Take(OreType.Wood, f.origin); f.Tick(0f);
            Assert.IsTrue(f.Lit, "new wood lights it again");
            Assert.IsFalse(Campfire.Fires.Count == 0);
            Assert.IsTrue(SetDown.IsPocketBuilding(OreType.Campfire)); Assert.AreEqual(BKind.Chest, SetDown.KindOf(OreType.Campfire));
            Assert.IsTrue(Ring1Make.Shows(Craft.ForItem(OreType.Campfire)) || !Ring1Make.Held.Contains(OreType.Wood), "the campfire row is there under the knob");
            var r = Craft.ForItem(OreType.Campfire); Assert.IsNotNull(r); Assert.AreEqual(3, r.ins.Length);
        }

        [Test]
        public void CoalStove_TakesWood_At40Percent()
        {
            var b = FieldBurner.Make(Grid.ToTile(Ring1.Base) + new Vector2Int(-20, 20));
            Assert.IsTrue(b.CanTake(OreType.Wood, b.origin));
            b.Take(OreType.Wood, b.origin); b.Tick(0f);
            Assert.AreEqual(FieldBurner.BurnS * 0.4f, b.burnLeft, 1e-3f);
            Knobs.Set("ring1_gather_on", 0);
            Assert.IsFalse(b.CanTake(OreType.Wood, b.origin), "off: coal only, as today");
        }

        [Test]
        public void PickNeedsWood_WhenGathering()
        {
            Craft.Reload();
            var pick = Craft.ForItem(OreType.Pick);
            int w = 0, s = 0; foreach (var t in pick.ins) { if (t == OreType.Wood) w++; if (t == OreType.Scrap) s++; }
            Assert.AreEqual(2, w); Assert.AreEqual(3, s);
        }

        [Test]
        public void SleepLine_SaysWhyYouWoke()
        {
            Assert.AreEqual("Dawn. The world is kept.", SleepFade.LineFor(WeatherSleep.Woke.Dawn));
            Assert.AreEqual("Something woke you. The world is kept.", SleepFade.LineFor(WeatherSleep.Woke.Raid));
            Assert.AreEqual("Something woke you. The world is kept.", SleepFade.LineFor(WeatherSleep.Woke.Warning));
            Assert.AreEqual("The fire is out. The world is kept.", SleepFade.LineFor(WeatherSleep.Woke.FireOut));
            Assert.AreEqual(SleepFade.Line, SleepFade.LineFor(WeatherSleep.Woke.None));
        }
    }
}
