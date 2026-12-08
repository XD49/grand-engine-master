using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R14: relight and repair by a held E, the bunk's warm spot, health creep, the old belt recipe hidden.
    public class Ring1HoldTests
    {
        const float Dt = 0.1f;
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down
        Engineer en; System.Collections.Generic.List<Heat.Point> points;

        [SetUp] public void Up()
        {
            points = new System.Collections.Generic.List<Heat.Point>(Heat.Points);
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Knobs.Set("ring1_build_circle", 0); // R13 has its own tests; these test far from the base
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); Ruin.ClearAll();
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // ruins and explosions Destroy in edit mode
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            foreach (var r in Object.FindObjectsByType<Ruin>()) Object.DestroyImmediate(r.gameObject);
            Ruin.All.Clear(); Grid.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset();
            Ring1.OnForTest = -1; FreshStatics.End(); Heat.Points.Clear(); Heat.Points.AddRange(points);
        }
        Engineer Player(Vector3 at) { en = Engineer.Make(at); Engineer.I = en; return en; }
        static Vector3 W(Vector2Int t, float dx = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, 0f);
        static void Send(Cmd c) { Cmds.Send(c); Cmds.ApplyAll(); }

        [Test]
        public void R14_BurntOutStove_StaysOutOnNewCoal_HeldERelights_OnItsCoalElseOneFromTheSack()
        {
            Player(W(T, 1.5f));
            var b = FieldBurner.Make(T); b.Take(OreType.Coal, T); b.Wake(); b.Tick(0.1f);
            Assert.IsTrue(b.Lit, "a new burner lights on its first coal");
            b.burnLeft = 0.05f; b.Tick(0.1f);
            Assert.IsFalse(b.Lit); Assert.IsTrue(b.burntOut, "it ran dry: burnt out");
            Assert.AreSame(b, Ring1Hold.Unlit(en.transform.position), "the held E's target");
            Assert.IsFalse(Ring1Hold.HasCoal(b, en)); StringAssert.Contains("needs coal", Ring1Hold.Hint(en, b, null));
            Send(new Cmd { kind = CmdKind.Relight, id = b.id }); Assert.IsFalse(b.Lit, "no coal anywhere: no relight");

            en.Add(OreType.Coal); en.Add(OreType.Coal);
            StringAssert.Contains("Hold E", Ring1Hold.Hint(en, b, null));
            Send(new Cmd { kind = CmdKind.Relight, id = b.id });
            Assert.IsTrue(b.Lit, "lit on a coal from the sack"); Assert.AreEqual(1, en.CountOf(OreType.Coal), "one coal taken");
            Assert.IsNull(Ring1Hold.Unlit(en.transform.position), "lit: nothing to relight");
            Assert.AreEqual(2f, Ring1Hold.RelightS, 1e-4f, "ring1_relight_s");

            b.burnLeft = 0.05f; b.Tick(0.1f); b.Take(OreType.Coal, T); b.Tick(1f);
            Assert.IsFalse(b.Lit, "out again; the coal by hand or belt waits");
            Send(new Cmd { kind = CmdKind.Relight, id = b.id });
            Assert.IsTrue(b.Lit, "relit on its own coal"); Assert.AreEqual(0, b.Coal); Assert.AreEqual(1, en.CountOf(OreType.Coal), "the sack untouched");
        }

        [Test]
        public void R14_Ruin_HeldERepairs_ForScrap_StovesComeBackColdAndEmpty_ClearingGivesScrap()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            Player(W(T, 1.2f)); Knobs.Set("ring1_repair_share", 0); Knobs.Set("ring1_repair_home_scrap", 2); // the R14 flat cost (HARD-1 has its own tests; PLAY-0b: the home has its own)
            var c = Chest.Make(T); Ruin.Break(c);
            Assert.IsNull(Grid.At(T), "the chest died"); var r = Ruin.At(T); Assert.IsNotNull(r, "a ruin stays");
            Assert.AreSame(r, Ring1Hold.NearRuin(en.transform.position), "the held E's target");
            int stock = GameState.Stock[(int)BKind.Chest];
            Send(new Cmd { kind = CmdKind.Rebuild, tile = T, b = 1 });
            Assert.IsNull(Grid.At(T), "no scrap: no repair");
            for (int i = 0; i < 3; i++) en.Add(OreType.Scrap);
            StringAssert.Contains("Hold E: repair the chest (2 scrap", Ring1Hold.Hint(en, null, r));
            Send(new Cmd { kind = CmdKind.Rebuild, tile = T, b = 1 });
            Assert.IsTrue(Grid.At(T) is Chest, "repaired by hand"); Assert.IsNull(Ruin.At(T), "the ruin is gone");
            Assert.AreEqual(1, en.CountOf(OreType.Scrap), "2 scrap paid"); Assert.AreEqual(stock, GameState.Stock[(int)BKind.Chest], "no building item spent");

            var h = HomeHeat.Make(T + new Vector2Int(3, 0)); Assert.IsTrue(h.Lit);
            Ruin.Break(h); Assert.IsNull(HomeHeat.I, "the home heat source died");
            var hr = Ruin.At(T + new Vector2Int(3, 0)); Assert.AreEqual(HomeHeat.PointNameC, hr.stove, "the ruin knows it was a stove");
            en.Add(OreType.Scrap); en.Add(OreType.Scrap);
            Send(new Cmd { kind = CmdKind.Rebuild, tile = hr.origin, b = 1 });
            Assert.IsNotNull(HomeHeat.I, "repaired as a home heat source, not a plain chest");
            Assert.IsFalse(HomeHeat.I.Lit, "it comes back cold"); Assert.AreEqual(0, HomeHeat.I.Coal, "and empty (no free coal)");
            Assert.IsTrue(HomeHeat.I.burntOut, "feed it, then hold E to relight it");

            var w = Chest.Make(T + new Vector2Int(0, 4)); Ruin.Break(w); int scrap = en.CountOf(OreType.Scrap);
            Send(new Cmd { kind = CmdKind.ClearRuin, tile = T + new Vector2Int(0, 4) });
            Assert.IsNull(Ruin.At(T + new Vector2Int(0, 4))); Assert.AreEqual(scrap + 1, en.CountOf(OreType.Scrap), "clearing a wreck gives ring1_ruin_scrap");
        }

        [Test]
        public void R14_BunkWarmSpot_NeedsNoFuel_HealthCreepsOnlyWhileWarmthIsFull()
        {
            Ring1.SetHeat(); Heat.Points.RemoveAll(p => p.name == HomeHeat.PointNameC); // the home heat is dead
            Stove.SyncHeat(HomeHeat.PointNameC); Stove.SyncHeat(FieldBurner.PointNameC);
            Assert.IsTrue(Heat.WarmAt(Ring1.BunkPos), "the bunk stays warm with every stove out");
            Assert.IsNull(Grid.At(Grid.ToTile(Ring1.BunkPos)), "no building there: nothing to break or fuel");
            Assert.AreEqual(Knobs.Get("ring1_bunk_warm_m", 2.5f), Heat.Points.Find(p => p.name == "bunk").r, 1e-4f, "its radius is the knob");

            Knobs.Set("ring1_heal_bunk_only", 0); Knobs.Set("ring1_bunk_cold", 0); // the R14 rule (HARD-1 has its own tests)
            Player(Ring1.BunkPos); var ps = Players.Get(0); ps.hp = 50f;
            for (int i = 0; i < 100; i++) Players.Tick(Dt);
            Assert.AreEqual(50f + 10f * Ring1Hold.Creep, ps.hp, 0.5f, "full warmth at the bunk: health creeps at ring1_hp_creep_hps");

            var open = Ring1.HomeHeatPos + new Vector3(0f, 0f, -40f); Assert.IsFalse(Heat.WarmAt(open));
            var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false; en.transform.position = open;
            float hp = ps.hp; for (int i = 0; i < 100; i++) Players.Tick(Dt);
            Assert.AreEqual(hp, ps.hp, 0.01f, "in the open the meter drains: no creep");
        }

        [Test]
        public void R14_OldBeltRecipe_HiddenUnderRing1()
        {
            var belt = System.Array.Find(Craft.Builds, r => r.id == "belt"); Assert.IsNotNull(belt, "recipes.csv row 'belt'");
            Ring1Make.Held.Add(OreType.IronBar); Ring1Make.Held.Add(OreType.Gear);
            Assert.IsFalse(Ring1Make.Shows(belt), "ring 1: belts are paid in ore per tile, the bar + gear recipe is hidden");
            Ring1.OnForTest = 0; Assert.IsTrue(Ring1Make.Shows(belt), "off ring 1 it is back");
        }
    }
}
