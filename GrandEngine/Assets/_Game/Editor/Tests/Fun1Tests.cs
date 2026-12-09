using GrandEngine.Feel;
using GrandEngine.Raider4Bench;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GrandEngine.Tests
{
    // FUN-1: the kill pay-off (pieces), the flinch and its cap, the far call, the kill scrap knob.
    public class Fun1Tests
    {
        Engineer en; GameObject go;
        static readonly Vector2Int T = new Vector2Int(60, -120);
        static GameObject Model => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Art/Raider4/Raider4_s0_v04_spike.fbx");
        static Vector3 W(Vector2Int t, float dx, float dz = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, dz);

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Knobs.Reload(); Raider4Pieces.Clear(); Sack.Reset(); FeelSound.Played = 0;
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject); if (go) Object.DestroyImmediate(go);
            Engineer.I = null; en = null; Raider4Pieces.Clear(); Sack.Reset();
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear();
            Knobs.Reload(); FreshStatics.End();
        }

        [Test]
        public void Break_AtMost10PhysicsPieces_PlatesRide_TheyLieThenSinkThenGo()
        {
            var rig = Raider4Rig.Make(Model, Vector3.zero);
            Assert.AreEqual(10, rig.Die(), "body, head, 8 leg parts: the plates and the lantern ride on their part");
            Assert.AreEqual(10, Raider4Pieces.Physics, "never more than about 12 bodies in the physics");
            var piece = GameObject.Find("Leg_FL_Lower"); Assert.IsNotNull(piece); Assert.IsNotNull(piece.transform.Find("Armor_FL_Lower"), "its plate goes with it");
            float life = Knobs.Get("ring1_enemy_break_life_s", 8f), sink = Knobs.Get("ring1_enemy_break_sink_s", 1.5f);
            Raider4Pieces.Tick(life - sink - 0.1f); Assert.AreEqual(10, Raider4Pieces.Count, "they lie on the snow"); Assert.AreEqual(0, Raider4Pieces.Physics, "at rest: no physics cost");
            float y0 = piece.transform.position.y;
            Raider4Pieces.Tick(0.2f); Raider4Pieces.Tick(0.5f);
            Assert.Less(piece.transform.position.y, y0 - 0.15f, "and going down into the snow");
            Raider4Pieces.Tick(sink); Assert.AreEqual(0, Raider4Pieces.Count, "then gone");
            Object.DestroyImmediate(rig.gameObject);

            var r3 = Raider4Rig.Make(Model, Vector3.zero); Assert.AreEqual(9, r3.Shed(0f), "all plates off in the fight");
            r3.Die(); Assert.AreEqual(19, Raider4Pieces.Count); Assert.AreEqual(12, Raider4Pieces.Physics, "plates + death: at most 12 tumble, the oldest rest");
            Raider4Pieces.Tick(Knobs.Get("ring1_enemy_break_rest_s", 2.5f) + 0.1f); Assert.AreEqual(0, Raider4Pieces.Physics, "landed: none left in the physics");
            Object.DestroyImmediate(r3.gameObject); Raider4Pieces.Clear();

            Knobs.Set("ring1_enemy_break_on", 0f);
            var r2 = Raider4Rig.Make(Model, Vector3.zero); Assert.AreEqual(20, r2.Die(), "break off: RAID-3 as it was, every part loose");
            Object.DestroyImmediate(r2.gameObject);
        }

        // a raider chasing a building 60 m off, straight ahead; shot every interval with a hit too small to kill. Returns metres run.
        static float Chase(float secs, float shotEvery, out int flinches)
        {
            Grid.Clear(); Raider.All.Clear();
            Chest.Make(T + new Vector2Int(0, 30));
            var r = Ring1Enemy.Spawn(1, W(T, 0f))[0]; r.rot = Quaternion.LookRotation(Vector3.forward);
            Vector3 at = r.pos; float next = 0f;
            for (float t = 0f; t < secs; t += 0.02f)
            {
                if (shotEvery > 0f && t >= next) { next += shotEvery; Sides.Hit(r, 0.0001f, Vector3.back, null); } // shot from in front, as when it charges you
                Raider.StepAll(0.02f);
            }
            flinches = r.Flinches; float d = (r.pos - at).magnitude;
            if (r.view) Object.DestroyImmediate(r.view.gameObject);
            return d;
        }

        [Test]
        public void Flinch_SustainedFire_SlowsAtMostTheCap_JerkKeepsItsRhythm()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("fight_hit_push_m", 0f); // the hit push is the game's own (measured apart below)
            float free = Chase(3f, 0f, out _);
            float shot = Chase(3f, 1f / Knobs.Get("fight_fire_rate", 10f), out int fl);
            float slow = 1f - shot / free;
            Debug.Log($"FUN-1 flinch: free {free:F2} m, under fire {shot:F2} m in 3 s, slow {slow:P1}, {fl} flinches");
            float cap = Ring1Enemy.FlinchCap;
            Assert.Greater(fl, 5, "it jerks on the old rhythm (every 0.48 s under fire)"); Assert.Greater(slow, cap * 0.4f, "and it shows"); Assert.LessOrEqual(slow, cap + 0.005f, "never more than the cap");
            float one = Chase(3f, 2.5f, out int fl1); Assert.AreEqual(2, fl1, "one hit, one flinch");
            Knobs.Set("ring1_enemy_flinch_on", 0f); float off = Chase(3f, 0.1f, out int fl0);
            Assert.AreEqual(0, fl0); Assert.AreEqual(free, off, 0.05f, "off: no slow");
            Knobs.Reload(); Knobs.Set("ring1_enemy_flinch_on", 0f); float push = Chase(3f, 0.1f, out _);
            Knobs.Set("ring1_enemy_flinch_on", 1f); float both = Chase(3f, 0.1f, out _);
            Debug.Log($"FUN-1 flinch with the game's hit push on: push only {1f - push / free:P1}, push + flinch {1f - both / free:P1}");
        }

        [Test]
        public void FarCall_PlaysAtTheCall_FromTheRaidSide_AndTheKnobSilencesIt()
        {
            go = new GameObject("feel test"); var f = go.AddComponent<Feel.Feel>();
            var site = new Ring1Visits.Site { at = Vector3.zero, dir = Vector3.right };
            int n = FeelSound.Played; f.OnCalled(site); Assert.AreEqual(n + 1, FeelSound.Played, "the far call at once");
            FeelSound.Build(); Assert.IsNotNull(FeelSound.FarCall); Assert.Greater(FeelSound.FarCall.length, 2f, "long and slow");
            Knobs.Set("feel_farcall_on", 0f); n = FeelSound.Played; f.OnCalled(site); Assert.AreEqual(n, FeelSound.Played, "feel_farcall_on 0: silent");
            for (float t = 0f; t < 10.1f; t += 0.05f) f.Step(0.05f); Assert.AreEqual(n + 1, FeelSound.Played, "the horn at 10 s is unchanged");
        }

        [Test]
        public void Kill_ABreakSound_AndScrapOnlyWhenTheKnobSaysSo()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            go = new GameObject("feel test"); var f = go.AddComponent<Feel.Feel>();
            Knobs.Set("ring1_enemy_plates", 0f); Knobs.Set("ring1_enemy_kill_scrap", 0f);
            var r = Ring1Enemy.Spawn(1, W(T, 0f))[0]; f.Step(0.05f);
            for (int i = 0; i < 5; i++) Sides.Hit(r, Fight.GunDamage, Vector3.forward, null);
            Assert.IsTrue(r.dead); f.Step(0.05f);
            Assert.AreEqual(1, f.Breaks, "a kill with break on: the pay-off"); Assert.AreEqual(0, Sack.Drops.Count, "kill scrap 0: nothing drops");
            Knobs.Set("ring1_enemy_kill_scrap", 2f);
            var r2 = Ring1Enemy.Spawn(1, W(T, 10f))[0];
            for (int i = 0; i < 5; i++) Sides.Hit(r2, Fight.GunDamage, Vector3.forward, null);
            Assert.AreEqual(1, Sack.Drops.Count); Assert.AreEqual(2, Sack.Drops[0].ore.Count); Assert.AreEqual(OreType.Scrap, Sack.Drops[0].ore[0]);
            en = Engineer.Make(Sack.Drops[0].pos); Engineer.I = en; int had = en.CountOf(OreType.Scrap);
            Sack.Step(); Assert.AreEqual(had + 2, en.CountOf(OreType.Scrap), "walk over it: picked up"); Assert.AreEqual(0, Sack.Drops.Count);
        }

        [Test]
        public void Raids_Grow_1_2_3_3_PlusTheHeatExtra_SpreadApart_AndTheKnobGivesTheOldCount()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("ring1_visit_grow_max", 3f); // the code still carries 3 (FUN-1c default is 2)
            var s = new Ring1Visits.Site { heat = 10f };
            var n = new int[5]; for (int k = 0; k < 5; k++) { s.came = k; n[k] = Ring1Visits.SizeAt(s); }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 3, 3 }, n, "home (heat 10): 1, 2, then 3");
            s.heat = 20f; s.came = 0; Assert.AreEqual(2, Ring1Visits.SizeAt(s), "heat still adds its extra"); s.came = 4; Assert.AreEqual(4, Ring1Visits.SizeAt(s));
            Knobs.Set("ring1_visit_grow", 0f); s.heat = 10f; s.came = 4; Assert.AreEqual(1, Ring1Visits.SizeAt(s), "grow 0: as before");
            var list = Ring1Enemy.Spawn(3, W(T, 0f), Knobs.Get("ring1_visit_spread_m", 4f));
            for (int i = 0; i < 3; i++) for (int j = i + 1; j < 3; j++) Assert.Greater((list[i].pos - list[j].pos).magnitude, 3f, "a few metres apart");
        }

        [Test]
        public void ARestingPiece_LiesOnTheSnow_NotAboveNotHalfUnder()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.transform.localScale = Vector3.one * 0.4f; g.transform.position = new Vector3(0f, 1.5f, 0f);
            var rb = g.AddComponent<Rigidbody>(); Raider4Pieces.Add(g, rb); Physics.SyncTransforms();
            Raider4Pieces.Tick(Knobs.Get("ring1_enemy_break_rest_s", 2.5f) + 0.1f);
            Assert.IsTrue(rb.isKinematic); Assert.AreEqual(-Knobs.Get("ring1_enemy_break_bed_m", 0.03f), g.GetComponent<Renderer>().bounds.min.y, 0.03f, "a piece rested mid-air is put on the snow");
            var h = GameObject.CreatePrimitive(PrimitiveType.Cube); h.transform.position = new Vector3(5f, 0.5f, 0f); // a building, 1 m tall
            var g2 = GameObject.CreatePrimitive(PrimitiveType.Cube); g2.transform.localScale = Vector3.one * 0.3f; g2.transform.position = new Vector3(5f, 1.2f, 0f);
            var rb2 = g2.AddComponent<Rigidbody>(); Raider4Pieces.Add(g2, rb2); Physics.SyncTransforms();
            Raider4Pieces.Tick(Knobs.Get("ring1_enemy_break_rest_s", 2.5f) + 0.1f); Assert.AreEqual(1, Raider4Pieces.TakenOff, "on a building: taken away");
            Raider4Pieces.Tick(0.5f); Assert.IsFalse(g2, "gone after it shrinks"); Assert.IsTrue(g, "the one on the snow stays");
            Object.DestroyImmediate(h);
        }

        // FUN-1c (Lead call): two raiders split their targets when another building is within reach; one building = they share it
        [TestCase(1, 2)]
        [TestCase(0, 2)]
        [TestCase(1, 1)]
        public void Split_TwoRaiders_PickTwoBuildings_ShareWhenThereIsOnlyOne(int split, int buildings)
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("ring1_enemy_split", split);
            var c = Grid.ToWorld(T);
            en = Engineer.Make(c + new Vector3(0f, 0f, 300f)); Engineer.I = en; // far away: only buildings count
            var a = Chest.Make(T + new Vector2Int(4, 0)); IFighter b = buildings > 1 ? Chest.Make(T + new Vector2Int(-8, 0)) : null;
            var rs = Ring1Enemy.Spawn(2, c + new Vector3(0f, 0f, -70f), 1f); // far out, as a raid starts: reach counts from the taken building
            for (int i = 0; i < 12; i++) { Raider.StepAll(0.05f); Cmds.ApplyAll(); }
            if (split == 1 && buildings > 1) { Assert.AreNotSame(rs[0].r1Foe, rs[1].r1Foe, "one each"); Assert.IsTrue(rs[0].r1Foe == (IFighter)a || rs[1].r1Foe == (IFighter)a); Assert.IsTrue(rs[0].r1Foe == b || rs[1].r1Foe == b); }
            else { Assert.AreSame(a, rs[0].r1Foe); Assert.AreSame(a, rs[1].r1Foe, split == 0 ? "split 0: both the nearest" : "only one building: they share it"); }
        }
    }
}
