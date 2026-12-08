using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // RAID-3: the ring 1 enemy wears the four-legged raider body (Coder 2's Raider4Body), behind ring1_enemy_raider4.
    public class Raid3Tests
    {
        Engineer en;
        static readonly Vector2Int T = new Vector2Int(60, -120);

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Knobs.Reload();
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear();
            Knobs.Reload(); FreshStatics.End();
        }
        static Vector3 W(Vector2Int t, float dx, float dz = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, dz);
        static void Run(float secs, float dt = 0.05f) { for (float t = 0f; t < secs - 1e-4f; t += dt) { Raider.StepAll(dt); Cmds.ApplyAll(); Players.Tick(dt); } }

        [Test]
        public void Raid3_TheKnobPicksTheBody()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Assert.AreEqual(1, Knobs.GetI("ring1_enemy_raider4", 0), "the raider by default");
            var r = Ring1Enemy.Spawn(1, W(T, 0f))[0];
            Assert.IsNotNull(r.view, "a view"); Assert.IsNotNull(r.view.r4, "wearing the raider body");
            Knobs.Set("ring1_enemy_raider4", 0f);
            var g = Ring1Enemy.Spawn(1, W(T, 20f))[0];
            Assert.IsNull(g.view.r4, "0: the grey box");
        }

        // the hit waits for the spike tip (OnStabHit), lands at once when it comes, never later than ring1_enemy_stab_wait_s
        [Test]
        public void Raid3_TheHitLandsWithTheSpikeTip_OrAtTheWaitCap()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            en = Engineer.Make(W(T, 0f, 1.2f)); Engineer.I = en;
            Chest.Make(T + new Vector2Int(0, -30)); // a site to raid
            var r = Ring1Enemy.Spawn(1, W(T, 0f))[0];
            float wind = Knobs.Get("ring1_enemy_windup_s", 0.3f), wait = Knobs.Get("ring1_enemy_stab_wait_s", 0.4f), hp = en.hp;

            // no tip: nothing at the windup's end, the hit at the cap
            Run(0.05f); Run(wind + 0.1f);
            Assert.AreEqual(hp, en.hp, 0.01f, "no hit at the windup's end: it waits for the tip");
            Run(wait);
            Assert.Less(en.hp, hp - 0.01f, "no tip came: the hit lands at the cap (a missing view never drops a hit)");

            // with the tip: the hit lands on the step the tip lands
            hp = en.hp; Players.Get(en.id).hurtT = 99f;
            for (int i = 0; i < 200 && hp - en.hp < 0.01f; i++)
            {
                Run(0.05f);
                if (!r.tipHit && WindingDone(r)) { r.tipHit = true; Run(0.05f); Assert.Less(en.hp, hp - 0.01f, "the tip landed: the hit at once"); break; }
            }
            Assert.Less(en.hp, hp - 0.01f, "the second strike landed");
        }
        static bool WindingDone(Raider r) => (float)typeof(Raider).GetField("windT", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(r) <= 0f
            && (bool)typeof(Raider).GetField("winding", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(r);
    }
}
