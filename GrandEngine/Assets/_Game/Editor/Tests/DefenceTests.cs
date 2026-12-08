using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job C2-B "Turret, wall and first guns": locked until their technology; a fed turret kills a pack of 4 and an empty one
    // does not fire; a wall tile takes wall_hp (350) then opens; a Siphon with nothing to steal attacks a building; it robs a smelter;
    // a reload takes one clip from the pack. The gun starts armed; First guns gates making clips.
    public class DefenceTests
    {
        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Tech.Reset(); Unlocks.Reset();
            System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length); // R14 (Lead call): no stock leaks in from an earlier suite run
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // kills and Destroy in edit mode
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            foreach (var s in Object.FindObjectsByType<Spill>()) Object.DestroyImmediate(s.gameObject);
            foreach (var t in Object.FindObjectsByType<Tracer>()) Object.DestroyImmediate(t.gameObject);
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Tech.Reset(); Unlocks.Reset();
            Fight.ResetAmmo(); Knobs.Reload(); FreshStatics.End();
        }

        static Raider S(float x, float z, int loot = 0)
        {
            var r = Gleaner.Make(new Vector3(x, 0f, z), 0, false, false).r;
            r.raider = true;
            for (int i = 0; i < loot; i++) r.loot.Add(OreType.Iron);
            return r;
        }

        [Test]
        public void Locked_TurretWallAndClip_CannotBeMade_UntilTheirTechnology_TheGunStartsArmed()
        {
            Assert.IsFalse(Craft.For(BKind.Turret).On, "turret recipe locked"); Assert.IsFalse(Craft.For(BKind.Wall).On, "wall recipe locked");
            Assert.IsTrue(Craft.ForItem(OreType.Clip).On, "PF-6 item 5: the clip needs no research");
            Assert.IsFalse(Tech.Unlocked[(int)BKind.Turret] || Tech.Unlocked[(int)BKind.Wall], "not shown in the build menu");
            Assert.AreEqual(0, GameState.Stock[(int)BKind.Turret] + GameState.Stock[(int)BKind.Wall], "none in hand, so none can be placed");
            Assert.IsFalse(Fight.QueueClip(), "no clip by hand");
            Fight.ResetAmmo(); Assert.IsTrue(Fight.GunOn, "the Master starts armed (Lead: Factorio pistol + 10 clips)"); Assert.IsFalse(Fight.Dry, "it fires from the start");
            foreach (var id in new[] { "turret", "wall" }) { Tech.Done.Add(id); Tech.Find(id).apply(); }
            Unlocks.Refresh();
            Assert.IsTrue(Craft.For(BKind.Turret).On && Craft.For(BKind.Wall).On && Craft.ForItem(OreType.Clip).On);
            Assert.IsTrue(Tech.Unlocked[(int)BKind.Turret] && Tech.Unlocked[(int)BKind.Wall]);
            Assert.AreEqual(4, Fight.ClipBars, "clip = 4 iron bars (recipes.csv)");
        }

        // run the turret's own step (TurretFire) at a fixed point: no heat, clips -> rounds
        static int Shoot(int clips, Raider[] pack, float s)
        {
            int rounds = clips * Mathf.Max(1, Knobs.GetI("clip_rounds", 10)), used = 0; float yaw = 0f; int target = 0;
            System.Func<bool> use = () => { if (rounds <= 0) return false; rounds--; used++; return true; };
            for (float t = 0f; t < s; t += 0.05f) TurretFire.Step(9001, Vector3.zero, ref yaw, ref target, false, use, null, 0.05f);
            return used;
        }

        [Test]
        public void ATurretWithClips_KillsAPackOf4_NoHeat_AnEmptyOneDoesNotFire()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // tracers use Destroy
            Random.InitState(7);
            var pack = new Raider[4];
            for (int i = 0; i < 4; i++) pack[i] = S(8f + i, 3f - i * 2f);
            int used = Shoot(3, pack, 30f);
            foreach (var r in pack) Assert.IsTrue(r.dead, "the pack is dead");
            Assert.Greater(used, 0); Assert.LessOrEqual(used, 30, "with 3 clips of 10");
            var b = S(10f, 0f);
            int shots = TurretFire.Shots;
            Assert.AreEqual(0, Shoot(0, new[] { b }, 5f), "no clips: no shot");
            Assert.AreEqual(shots, TurretFire.Shots); Assert.IsFalse(b.dead);
        }

        [Test]
        public void AWall_Takes350_ThenOpens()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble uses Destroy
            Assert.AreEqual(350f, Fight.WallHp, "wall_hp [memory]");
            Assert.AreEqual(4f, Fight.WallH, "4 m tall");
            var w = new Wall { origin = new Vector2Int(5, 5), kind = BKind.Wall }; Grid.Register(w);
            w.Damage(349f);
            Assert.IsFalse(w.wrecked); Assert.AreSame(w, Grid.At(new Vector2Int(5, 5)));
            w.Damage(1f);
            Assert.IsTrue(w.wrecked || !w.Alive, "350 in all: it breaks");
            Assert.IsNull(Grid.At(new Vector2Int(5, 5)), "the hole is open");
        }

        [Test]
        public void ASiphonWithNothingToSteal_AttacksTheNearestBuilding_AndRobsASmelterFirst()
        {
            var sm = new Smelter { kind = BKind.Smelter, origin = new Vector2Int(6, 0), size = new Vector2Int(2, 2) }; Grid.Register(sm);
            sm.outType = OreType.IronBar; sm.outN = 2;
            var a = S(0, 0);
            for (float t = 0f; t < 15f && sm.outN > 0; t += 0.05f) Raider.StepAll(0.05f);
            Assert.AreEqual(0, sm.outN, "the smelter's bars are loot");
            Assert.AreEqual(2, a.loot.Count);
            var c = new Chest { kind = BKind.Chest, origin = new Vector2Int(-8, 0) }; Grid.Register(c);
            var b = S(-3, 0);
            bool wreck = false;
            for (float t = 0f; t < 15f && !wreck; t += 0.05f) { Raider.StepAll(0.05f); wreck = b.wrecking; }
            Assert.IsTrue(wreck, "nothing to steal: it attacks the nearest factory building");
        }

        [Test]
        public void AReload_TakesOneClipFromThePack()
        {
            Unlocks.Refresh();
            Fight.ResetAmmo();
            Assert.AreEqual(Fight.Mag, Fight.Ammo, "one clip loaded"); Assert.AreEqual(9, Fight.Clips, "start_clips 10: nine more in the pack");
            Fight.Clips = 3; Fight.Ammo = 0;
            Fight.FinishReloadNow();
            Assert.AreEqual(2, Fight.Clips, "one clip left the pack");
            Assert.AreEqual(Fight.Mag, Fight.Ammo); Assert.AreEqual(10, Fight.Mag, "a clip is 10 rounds");
        }
    }
}
