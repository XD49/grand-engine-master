using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // SAVE-1: one save, written by sleeping at the bunk; loading puts the world back and you at the bunk.
    public class Save1Tests
    {
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down
        Engineer en; System.Collections.Generic.List<Heat.Point> points;

        [SetUp] public void Up()
        {
            points = new System.Collections.Generic.List<Heat.Point>(Heat.Points);
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Knobs.Set("ring1_build_circle", 0);
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Belts.Reset();
            Raider.All.Clear(); Raider.PackReset(); Sledge.All.Clear(); Ring1Visits.Sites.Clear();
            Ring1Save.PathForTest = System.IO.Path.Combine(Application.temporaryCachePath, "ring1_save_test.json");
            if (System.IO.File.Exists(Ring1Save.PathForTest)) System.IO.File.Delete(Ring1Save.PathForTest);
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // ruins and raiders Destroy in edit mode
        }
        [TearDown] public void Down()
        {
            if (System.IO.File.Exists(Ring1Save.PathForTest)) System.IO.File.Delete(Ring1Save.PathForTest);
            Ring1Save.PathForTest = null;
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            foreach (var r in Object.FindObjectsByType<Ruin>()) Object.DestroyImmediate(r.gameObject);
            Ruin.All.Clear(); Raider.All.Clear(); Raider.PackReset(); Grid.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset();
            Sledge.All.Clear(); Ring1Visits.Sites.Clear(); Belts.Reset();
            Ring1.OnForTest = -1; FreshStatics.End(); Heat.Points.Clear(); Heat.Points.AddRange(points);
        }
        static void Send(Cmd c) { Cmds.Send(c); Cmds.ApplyAll(); }
        static int OnBelts() { Belts.Ensure(); int n = 0; foreach (var l in Belts.Lines) n += l.Count; return n; }

        [Test]
        public void Save1_OtherVersion_NotLoaded_FileKept()
        {
            var d = new Ring1Save.Data { seed = 1234, version = Ring1Save.CurrentVersion + 1 };
            System.IO.File.WriteAllText(Ring1Save.PathForTest, JsonUtility.ToJson(d));
            int loads = Ring1Save.Loads;
            Assert.IsFalse(Ring1Save.SavedSeed(out _), "another version: no saved seed");
            Assert.IsFalse(Ring1Save.Load(), "another version: not loaded");
            Assert.AreEqual(loads, Ring1Save.Loads);
            Assert.IsTrue(System.IO.File.Exists(Ring1Save.PathForTest), "the file is kept");
            d.version = Ring1Save.CurrentVersion;
            System.IO.File.WriteAllText(Ring1Save.PathForTest, JsonUtility.ToJson(d));
            Assert.IsTrue(Ring1Save.SavedSeed(out var seed)); Assert.AreEqual(1234, seed);
        }

        [Test]
        public void Save1_RoundTrip_BuildingsBeltsRuinsSackSledgePocketsClock()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            en = Engineer.Make(Ring1.BunkPos + new Vector3(0f, 0f, 30f)); Engineer.I = en;
            var h = HomeHeat.Make(T); int coal = h.Coal; h.burnLeft = 33f;
            var c = Chest.Make(T + new Vector2Int(4, 0)); c.Take(OreType.IronBar, c.origin); c.Take(OreType.Scrap, c.origin);
            var b0 = BeltTile.Make(T + new Vector2Int(0, 4), 0); BeltTile.Make(T + new Vector2Int(0, 5), 0); BeltTile.Make(T + new Vector2Int(0, 6), 0);
            Belts.Ensure(); var back = b0.origin - Grid.Dirs[0];
            BeltTile.LaneIn = 0; b0.Take(OreType.Iron, back); BeltTile.LaneIn = 1; b0.Take(OreType.Coal, back); BeltTile.LaneIn = -1;
            Assert.AreEqual(2, OnBelts());
            var fb = FieldBurner.Make(T + new Vector2Int(8, 0)); Ruin.Break(fb);
            Sack.Drops.Add(new Sack.Dropped { pos = new Vector3(3f, 0f, 4f) }); Sack.Drops[0].ore.Add(OreType.Iron);
            var sl = new Sledge.Sled { pos = new Vector3(5f, 0f, 5f) }; sl.load.Add(OreType.Coal); Sledge.All.Add(sl);
            en.Add(OreType.Scrap); en.Add(OreType.Scrap);
            Ring1Visits.Sites.Add(new Ring1Visits.Site { at = new Vector3(1, 0, 2), heat = 7f, t = 40f, points = 3 }); Ring1Visits.PlayT = 500f;
            GameState.Stock[(int)BKind.Belt] = 9; Players.Get(0).hp = 61f;

            var json = JsonUtility.ToJson(Ring1Save.Capture());
            var d = JsonUtility.FromJson<Ring1Save.Data>(json);

            // the world moves on, then the save comes back
            Chest.Make(T + new Vector2Int(-4, 0)); en.DropAll(); GameState.Stock[(int)BKind.Belt] = 0; Sack.Reset(); Sledge.All.Clear();
            Ring1Visits.Sites.Clear(); Ring1Visits.PlayT = 0f; h.items.Clear();
            Assert.IsTrue(Ring1Save.Load(d));

            Assert.IsNull(Grid.At(T + new Vector2Int(-4, 0)), "what came after the save is gone");
            Assert.IsNotNull(HomeHeat.I); Assert.AreEqual(coal, HomeHeat.I.Coal, "the home fire's coal"); Assert.AreEqual(33f, HomeHeat.I.burnLeft, 1e-3f);
            var c2 = Grid.At(T + new Vector2Int(4, 0)) as Chest; Assert.IsNotNull(c2); Assert.AreEqual(2, c2.items.Count, "the chest's items");
            Assert.AreEqual(2, OnBelts(), "the belt items");
            var ru = Ruin.At(T + new Vector2Int(8, 0)); Assert.IsNotNull(ru, "the ruin"); Assert.AreEqual(FieldBurner.PointNameC, ru.stove);
            Assert.IsNull(Grid.At(T + new Vector2Int(8, 0)), "a ruin, not a burner");
            Assert.AreEqual(1, Sack.Drops.Count); Assert.AreEqual(1, Sledge.All.Count); Assert.AreEqual(OreType.Coal, Sledge.All[0].load[0]);
            Assert.AreEqual(2, en.CountOf(OreType.Scrap), "the pockets");
            Assert.AreEqual(1, Ring1Visits.Sites.Count); Assert.AreEqual(40f, Ring1Visits.Sites[0].t, 1e-3f, "the raid clock"); Assert.AreEqual(500f, Ring1Visits.PlayT, 1e-3f);
            Assert.AreEqual(9, GameState.Stock[(int)BKind.Belt]);
            Assert.AreEqual(61f, Players.Get(0).hp, 1e-3f);
            var at = en.transform.position - Engineer.WakePos; at.y = 0f; Assert.Less(at.magnitude, 0.01f, "you wake at the bunk");
        }

        [Test]
        public void Save1_SleepAtTheBunk_Saves_NotElsewhere_NotWithARaiderOut()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            en = Engineer.Make(Ring1.BunkPos + new Vector3(0f, 0f, 30f)); Engineer.I = en;
            Send(new Cmd { kind = CmdKind.Sleep }); Assert.IsFalse(Ring1Save.Exists, "away from the bunk: no sleep");
            var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false; en.transform.position = Ring1.BunkPos;
            var r = Ring1Enemy.Spawn(1, Ring1.BunkPos + new Vector3(0f, 0f, 60f))[0];
            Assert.IsFalse(Ring1Save.CanSleep); StringAssert.Contains("Not while", Ring1Save.Hint());
            Send(new Cmd { kind = CmdKind.Sleep }); Assert.IsFalse(Ring1Save.Exists, "a raider out there: no sleep");
            Raider.All.Clear();
            Send(new Cmd { kind = CmdKind.Sleep }); Assert.IsTrue(Ring1Save.Exists, "slept: the world is kept");
            Assert.IsTrue(Ring1Save.WillLoad, "a new game loads it");
            Knobs.Set("ring1_save_load", 0); Assert.IsFalse(Ring1Save.WillLoad, "ring1_save_load 0: start fresh");
        }
    }
}
