using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R4: the sledge (mechanics sheet section 5).
    public class SledgeTests
    {
        Engineer en;
        static readonly Vector2Int T = new Vector2Int(0, -90);

        [SetUp] public void Up() { Grid.Clear(); FreshStatics.Begin(); Ring1.OnForTest = 1; Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Hopper.I = null; }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Hopper.I = null;
            Grid.Clear(); Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); FreshStatics.End();
        }
        static void Steps(Engineer e, float secs, float dt = 0.1f) { int n = Mathf.RoundToInt(secs / dt); for (int i = 0; i < n; i++) Sledge.Step(e, dt); }

        [Test]
        public void R4_PlaceHookPullUnhook_HalfSpeedNoRunning_NoHeat()
        {
            en = Engineer.Make(new Vector3(0f, 0f, 40f)); Engineer.I = en;
            int heat = Heat.Points.Count;
            Assert.IsNull(Sledge.Press(en), "no sledge item, nothing near: nothing");
            en.Add(OreType.Sledge);
            var s = Sledge.Press(en);
            Assert.IsNotNull(s); Assert.AreEqual(0, en.CountOf(OreType.Sledge), "the item is set down");
            Assert.IsTrue(Sledge.Pulling(en.id)); Assert.AreEqual(0.5f, Sledge.SpeedMult, 1e-4f, "50% walk speed");
            Assert.AreEqual(heat, Heat.Points.Count, "it gives no heat");
            Assert.IsNull(Grid.At(Grid.ToTile(s.pos)), "it is not a building (visitors never see it)");

            en.transform.position += new Vector3(10f, 0f, 0f);
            Sledge.Step(en, 0.1f);
            var v = s.pos - en.transform.position; v.y = 0f;
            Assert.AreEqual(Sledge.TowM, v.magnitude, 0.01f, "it trails behind you");

            Assert.IsFalse(Sledge.HoldUnhook(en, true, 0.6f)); Assert.IsFalse(Sledge.HoldUnhook(en, false, 0.1f), "let go: starts again");
            Assert.IsFalse(Sledge.HoldUnhook(en, true, 0.6f), "0.6 s again: still on");
            Assert.IsTrue(Sledge.HoldUnhook(en, true, 0.5f), "1 s held: off");
            Assert.IsFalse(Sledge.Pulling(en.id));
            var at = s.pos; en.transform.position += new Vector3(10f, 0f, 0f); Sledge.Step(en, 0.1f);
            Assert.AreEqual(at, s.pos, "unhooked, it stays");

            en.transform.position = s.pos + Vector3.right; Assert.AreSame(s, Sledge.Press(en), "L next to it hooks it again");
            Ring1.OnForTest = 0; Assert.IsFalse(Sledge.Pulling(en.id), "ring1 off: nothing");
        }

        [Test]
        public void R4_TwoSecondsAnOreFromTheSack_Holds60_TipsThroughTheHopper()
        {
            en = Engineer.Make(new Vector3(0f, 0f, 40f)); Engineer.I = en;
            en.Add(OreType.Sledge); var s = Sledge.Press(en);
            Sledge.HoldUnhook(en, true, 1.1f);
            for (int i = 0; i < 10; i++) en.Add(OreType.Iron);
            en.Add(OreType.Scrap);
            Steps(en, 1.9f); Assert.AreEqual(0, s.load.Count, "not 2 s yet");
            Steps(en, 0.2f); Assert.AreEqual(1, s.load.Count, "one ore in 2 s");
            Steps(en, 30f); Assert.AreEqual(10, s.load.Count, "the whole sack, one by one");
            Assert.AreEqual(0, Sack.Count(en)); Assert.AreEqual(1, en.CountOf(OreType.Scrap), "pocket things stay with you");

            while (s.load.Count < Sledge.Cap - 1) s.load.Add(OreType.Iron);
            for (int i = 0; i < 5; i++) en.Add(OreType.Iron); // W2: ore (coal stays in the sack)
            Steps(en, 20f); Assert.AreEqual(Sledge.Cap, s.load.Count, "it holds 60"); Assert.AreEqual(4, Sack.Count(en), "the rest stays in the sack");

            // the hopper: the load goes in through Hopper.Pour after ring1_sledge_tip_s
            var h = Hopper.Make(T, 0);
            s.pos = h.Centre + new Vector3(2f, 0f, 0f);
            en.transform.position = h.Centre + new Vector3(30f, 0f, 0f); // far: no sack emptying, no filling
            Steps(en, 4.8f); Assert.AreEqual(0, h.items.Count, "not 5 s yet");
            Steps(en, 0.4f); Assert.AreEqual(Sledge.Cap, h.items.Count, "the whole load tipped"); Assert.AreEqual(0, s.load.Count);
        }
    }
}
