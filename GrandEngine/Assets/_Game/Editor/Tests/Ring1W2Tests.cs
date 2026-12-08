using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, W2: the Lead's calls on the W1 awkward list and the review fixes F1, F3-F7.
    public class Ring1W2Tests
    {
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down
        Engineer en; Hopper keep;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1; Craft.Reload();
            Knobs.Set("ring1_build_circle", 0);
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Ruin.ClearAll(); keep = Hopper.I;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // ruins Destroy in edit mode
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Hopper.I = keep;
            foreach (var r in Object.FindObjectsByType<Ruin>()) Object.DestroyImmediate(r.gameObject);
            Ruin.All.Clear(); Grid.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset();
            Ring1.OnForTest = -1; FreshStatics.End(); Craft.Reload(); Hud.ClearMakeCache();
        }
        Engineer Me(Vector3 at) { en = Engineer.Make(at); Engineer.I = en; return en; }
        static Vector3 W(Vector2Int t, float dx = 0f, float dz = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, dz);

        // Lead call 3: the hopper takes ore only; coal stays in the sack (W1 item 3: 10 coal "vanished" into the hopper)
        [Test]
        public void W2_TheHopper_TakesOre_CoalStaysInTheSack()
        {
            var h = Hopper.Make(T, 1);
            Me(h.Centre + new Vector3(0.5f, 0f, 0f));
            for (int i = 0; i < 3; i++) en.Add(OreType.Iron);
            for (int i = 0; i < 4; i++) en.Add(OreType.Coal);
            Hopper.StepSack(en, Knobs.Get("ring1_hopper_empty_s", 1f) + 0.1f);
            Assert.AreEqual(3, h.items.Count, "the ore went in");
            Assert.AreEqual(0, en.CountOf(OreType.Iron));
            Assert.AreEqual(4, en.CountOf(OreType.Coal), "the coal stays in the sack");
            Assert.IsFalse(h.CanTake(OreType.Coal, T + Vector2Int.right), "a belt cannot feed it coal either");
            var load = new List<OreType> { OreType.Coal, OreType.Iron };
            Assert.AreEqual(1, h.Pour(load)); CollectionAssert.AreEqual(new[] { OreType.Coal }, load, "a tipped load keeps its coal");
        }

        // the sledge fills with what the hopper takes, so no coal rides along and sticks on it
        [Test]
        public void W2_TheSledge_FillsWithOreOnly()
        {
            Me(W(T));
            var s = new Sledge.Sled { pos = W(T, 1f) }; Sledge.All.Add(s);
            en.Add(OreType.Iron); en.Add(OreType.Coal); en.Add(OreType.Iron);
            Sledge.Step(en, 20f);
            Assert.AreEqual(2, s.load.Count, "both ore");
            Assert.AreEqual(1, en.CountOf(OreType.Coal), "the coal stays in the sack");
        }

        // Lead call 1: no visit before play minute 12; later visits on the usual clock
        [Test]
        public void W2_NoVisitBeforeMinute12_ThenTheUsualClock()
        {
            Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Heat.Points.Clear(); Ring1Visits.Reset();
            int came = 0; Ring1Visits.Came = _ => came++;
            try
            {
                Heat.Points.Add(new Heat.Point { pos = W(T), r = 10f, heat = 10f, name = "home" }); // the home alone: 360 s interval
                float first = Knobs.Get("ring1_first_visit_min_s", 720f), iv = Ring1Visits.IntervalS(10f);
                Assert.AreEqual(720f, first); Assert.Less(iv, first, "without the gate the first visit would come at minute 6");
                for (int i = 0; i < 719; i++) Ring1Visits.Tick(1f);
                Assert.AreEqual(0, came, "nothing before minute 12");
                Ring1Visits.Tick(1f); Ring1Visits.Tick(1f);
                Assert.AreEqual(1, came, "the first visit at minute 12");
                for (int i = 0; i < (int)iv - 3; i++) Ring1Visits.Tick(1f);
                Assert.AreEqual(1, came);
                Ring1Visits.Tick(1f); Ring1Visits.Tick(1f); Ring1Visits.Tick(1f);
                Assert.AreEqual(2, came, "the next one an interval later, as before");
            }
            finally
            {
                Ring1Visits.Came = null;
                foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
                Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Heat.Points.Clear(); Ring1Visits.Reset();
            }
        }

        // Lead call 4: in a row of ruins the one you face wins
        [Test]
        public void W2_HoldE_PicksTheRuinYouFace()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            var a = FieldBurner.Make(T); var b = FieldBurner.Make(T + new Vector2Int(4, 0));
            Ruin.Break(a); Ruin.Break(b);
            var mid = (W(T) + W(T + new Vector2Int(4, 0))) * 0.5f; // both in reach, equally near
            Assert.AreEqual(T + new Vector2Int(4, 0), Ring1Hold.NearRuin(mid, Vector3.right).origin, "facing +x: the +x ruin");
            Assert.AreEqual(T, Ring1Hold.NearRuin(mid, Vector3.left).origin, "facing -x: the -x ruin");
            Assert.AreEqual(T, Ring1Hold.NearRuin(W(T, -0.3f), Vector3.right).origin, "the other is out of reach: the near one, whatever you face");
        }

        // F1: Remove on the hopper or the home heat is refused in ring 1; a burner comes back as a burner (not a Chest in stock)
        [Test]
        public void W2_F1_RemoveOnTheBaseFixtures_IsRefused_ABurnerComesBackAsABurner()
        {
            var h = Hopper.Make(T, 1); var home = HomeHeat.Make(T + new Vector2Int(0, 3)); var burner = FieldBurner.Make(T + new Vector2Int(3, 0));
            int chests = GameState.Stock[(int)BKind.Chest];
            Me(h.Centre + new Vector3(0.6f, 0f, 0f));
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Remove, tile = T }).Ok, "the hopper stays");
            Assert.AreSame(h, Grid.At(T)); Assert.AreSame(h, Hopper.I);
            en.transform.position = home.Centre + new Vector3(0.6f, 0f, 0f);
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Remove, tile = home.origin }).Ok, "the home heat stays");
            Assert.AreSame(home, Grid.At(home.origin));
            en.transform.position = burner.Centre + new Vector3(0.6f, 0f, 0f);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Remove, tile = burner.origin }).Ok, "a burner can be picked up");
            Assert.AreEqual(1, en.CountOf(OreType.FieldBurner), "as a field burner");
            Assert.AreEqual(chests, GameState.Stock[(int)BKind.Chest], "no Chest in the stock");
        }

        // F3: no FIELD tab with ring1_on 0
        [Test]
        public void W2_F3_TheFieldTab_OnlyInRing1()
        {
            Hud.ClearMakeCache(); Assert.IsTrue(Hud.InMakeList(OreType.Sledge), "ring 1: the FIELD tab");
            Ring1.OnForTest = 0; Craft.Reload(); Hud.ClearMakeCache();
            Assert.IsFalse(Hud.InMakeList(OreType.Sledge), "ring 1 off: no FIELD tab");
            Assert.IsFalse(Hud.InMakeList(OreType.FieldBurner));
        }

        // F4: a fall unhooks the sledge; it stays where it was (it does not jump to the bunk on the wake)
        [Test]
        public void W2_F4_AFallUnhooksTheSledge_ItStaysPut()
        {
            Me(W(T)); en.Add(OreType.Sledge);
            var s = Sledge.Press(en); Assert.IsNotNull(s); var at = s.pos;
            Players.Hurt(en.id, 9999f);
            Assert.IsTrue(Players.Get(en.id).Dead, "down");
            Assert.IsNull(Sledge.HookedTo(en.id), "unhooked by the fall");
            Assert.AreEqual(at, s.pos, "where it was");
        }

        // F5: the ring 1 smelter is paid in scrap and iron ore (ring 1 has no stone); the plain row stays without ring 1
        [Test]
        public void W2_F5_TheRing1Smelter_NeedsNoStone()
        {
            var r = Craft.For(BKind.Smelter);
            CollectionAssert.DoesNotContain(r.ins, OreType.Stone, "ring 1 has no stone");
            int scrap = 0, ore = 0; foreach (var t in r.ins) { if (t == OreType.Scrap) scrap++; if (t == OreType.Iron) ore++; }
            Assert.AreEqual(6, scrap); Assert.AreEqual(10, ore);
            Assert.LessOrEqual(ore, Sack.Cap, "fits one sack");
            Ring1.OnForTest = 0;
            CollectionAssert.Contains(Craft.For(BKind.Smelter).ins, OreType.Stone, "without ring 1: the stone furnace as before");
        }

        // F6: you wake beside the bunk, not inside its box, and still in its warm spot
        [Test]
        public void W2_F6_WakeBesideTheBunk()
        {
            float dx = Mathf.Abs(Ring1.WakePos.x - Ring1.BunkPos.x);
            Assert.Greater(dx, 0.5f + 0.4f, "outside the 1 m wide bunk box with room for the body");
            Assert.Less(Vector3.Distance(Ring1.WakePos, Ring1.BunkPos), Ring1.BunkWarmM, "inside its warm spot");
            Assert.AreEqual(Ring1.WakePos, Engineer.WakePos);
        }

        // F7: the sim checks reach on relight and repair (a command from across the map did it before)
        [Test]
        public void W2_F7_RelightAndRepair_NeedReach()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            var s = FieldBurner.Make(T); s.items.Clear(); s.burnLeft = 0f; s.burntOut = true;
            Me(W(T, 12f)); en.Add(OreType.Coal); for (int i = 0; i < 4; i++) en.Add(OreType.Scrap);
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Relight, id = s.id }).Ok, "too far to relight");
            Assert.AreEqual(1, en.CountOf(OreType.Coal), "no coal spent");
            en.transform.position = s.Centre + new Vector3(0.8f, 0f, 0f);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Relight, id = s.id }).Ok, "in reach: lit");

            var h = Hopper.Make(T + new Vector2Int(0, 6), 1); Ruin.Break(h);
            en.transform.position = W(h.origin, 12f);
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Rebuild, tile = h.origin, b = 1 }).Ok, "too far to repair");
            Assert.AreEqual(4, en.CountOf(OreType.Scrap), "no scrap spent");
            en.transform.position = W(h.origin, 1.2f);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Rebuild, tile = h.origin, b = 1 }).Ok, "in reach: repaired");
        }
    }
}
