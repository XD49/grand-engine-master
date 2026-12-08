using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job C1-5b: rhythm hand mining on the ore patches. A fresh tap of E within mine_sweet_s of the pick being ready rolls
    // twin (2 ore) or surge (mine_surge_n); an early tap is off-beat (ready slips, the next strike can't roll); hand_mine_rhythm 0
    // = plain strikes. HandMine.Roll is forced so the rolls are certain.
    public class RhythmMineTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        Engineer en;
        Vector2Int t = new Vector2Int(5, -70);

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Cmds.Reset(); Players.Reset();
            var p = new OrePatch(OreType.Iron, t.x, t.y, 1, 1, 300); p.amt[0] = 300; OrePatches.All.Add(p);
            var g = new GameObject("test engineer"); objs.Add(g);
            en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = Grid.ToWorld(t);
            Players.Get(0).mineCredit = 1f; Players.Get(0).mineAt = Sim.Time; // ready now
        }
        [TearDown] public void Down()
        {
            HandMine.Roll = () => Random.value; HandMine.StruckClear(); Knobs.Reload();
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; en = null;
            Grid.Clear(); Cmds.Reset(); Players.Reset();
            FreshStatics.End();
        }
        CmdResult Tap() => Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1, b = 1 });
        static void Steps(float s) { bool was = Sim.RunsProgress; Sim.RunsProgress = false; try { int n = Mathf.CeilToInt(s / Sim.Dt); for (int i = 0; i < n; i++) Sim.Step(); } finally { Sim.RunsProgress = was; } }

        [Test]
        public void TapInTime_RollsATwin_AndThePatchLosesBoth()
        {
            Knobs.Set("hand_mine_rhythm", 1f);
            HandMine.Roll = () => Knobs.Get("mine_surge_odds", 0.0333f) + 0.01f; // past surge, inside twin
            string seen = null; HandMine.Struck += (pl, kind, n, tile) => seen = kind;
            var r = Tap();
            Assert.IsTrue(r.Ok, r.why);
            Assert.AreEqual(2, r.n, "a twin");
            Assert.AreEqual(2, en.CountOf(OreType.Iron));
            Assert.AreEqual(298, OrePatches.Amount(t), "the patch loses what was taken");
            Assert.AreEqual("twin", seen, "the view hears the strike");
        }

        [Test]
        public void TapInTime_CanSurge()
        {
            Knobs.Set("hand_mine_rhythm", 1f);
            HandMine.Roll = () => 0f;
            var r = Tap();
            Assert.IsTrue(r.Ok, r.why);
            int n = Knobs.GetI("mine_surge_n", 5);
            Assert.AreEqual(n, en.CountOf(OreType.Iron));
            Assert.AreEqual(300 - n, OrePatches.Amount(t));
        }

        [Test]
        public void EarlyTap_IsOffBeat_AndTheNextStrikeCantRoll_LateTapIsPlain()
        {
            Knobs.Set("hand_mine_rhythm", 1f);
            HandMine.Roll = () => 0f; // would surge if allowed
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 }).Ok, "a held strike: plain");
            Assert.AreEqual(1, en.CountOf(OreType.Iron), "holding never rolls");
            float ready = HandMine.ReadyAt(0);
            var r = Tap();
            Assert.IsFalse(r.Ok); Assert.AreEqual("off beat", r.why);
            Assert.Greater(HandMine.ReadyAt(0), ready + 0.1f, "ready slips mine_offbeat_s");
            Steps(HandMine.ReadyAt(0) - Sim.Time);
            Assert.IsTrue(Tap().Ok);
            Assert.AreEqual(2, en.CountOf(OreType.Iron), "the strike after an off-beat can't roll");
            Steps(HandMine.ReadyAt(0) - Sim.Time + Knobs.Get("mine_sweet_s", 0.25f) + 0.2f);
            Assert.IsTrue(Tap().Ok);
            Assert.AreEqual(3, en.CountOf(OreType.Iron), "a late tap is plain");
        }

        [Test]
        public void KnobOff_GivesPlainMining()
        {
            Knobs.Set("hand_mine_rhythm", 0f);
            HandMine.Roll = () => 0f;
            var r = Tap();
            Assert.IsTrue(r.Ok, r.why);
            Assert.AreEqual(1, en.CountOf(OreType.Iron), "plain: one ore");
            Assert.AreEqual(299, OrePatches.Amount(t));
            r = Tap();
            Assert.IsFalse(r.Ok); Assert.AreEqual("too soon", r.why, "no off-beat when the knob is off");
        }
    }
}
