using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-05 push 2 (one page v03 §6): who the raid's hunters go for. Swarf: the nearest heat within swarf_seek_m (a lit Master or a
    // running machine), else the Engine face. Kindler: the warmest body within kindler_seek_m (lit Master > Siphon lantern > dark Master
    // within hide_lose_m), else a running machine; a Master dark + still hide_still_s beyond hide_lose_m loses it, it searches hunter_search_s.
    public class HeatSeekTests
    {
        static readonly MethodInfo Seek = typeof(Raider).GetMethod("KindlerSeek", BindingFlags.NonPublic | BindingFlags.Instance);
        GameObject enGo;

        [SetUp] public void Up() { FreshStatics.Begin(); Raider.All.Clear(); Gleaner.All.Clear(); DarkRead.Reset(); HeatSeek.TestSet(); }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            if (enGo) Object.DestroyImmediate(enGo); Engineer.I = null;
            Raider.All.Clear(); Gleaner.All.Clear(); DarkRead.Reset(); HeatSeek.Refresh(); FreshStatics.End();
        }

        [Test]
        public void Swarf_NearestHeat_MachineOrMaster_ElseTheEngineFace()
        {
            Assert.AreEqual(20f, Knobs.Get("swarf_seek_m", -1f));
            var home = Vector3.zero; var p = new Vector3(0f, 0f, 30f);
            // the Master lit and nearest within 20: the old chase
            HeatSeek.TestSet(new Vector3(0f, 0f, 45f));
            Assert.IsFalse(Swarm.SeekHeat(p, 10f, 20f, true, home, out _), "a lit Master 10 m off is the nearest heat");
            // a running machine nearer than the Master
            HeatSeek.TestSet(new Vector3(0f, 0f, 35f));
            Assert.IsTrue(Swarm.SeekHeat(p, 15f, 20f, true, home, out var at)); Assert.AreEqual(35f, at.z, 1e-3f, "the machine 5 m off");
            // the Master far (or dark): the machine within 20
            Assert.IsTrue(Swarm.SeekHeat(p, 60f, 20f, true, home, out at)); Assert.AreEqual(35f, at.z, 1e-3f);
            Assert.IsTrue(Swarm.SeekHeat(p, 10f, 20f, false, home, out at)); Assert.AreEqual(35f, at.z, 1e-3f, "a dark Master is no heat");
            // nothing warm in reach: the Engine face
            HeatSeek.TestSet(new Vector3(0f, 0f, 80f));
            Assert.IsTrue(Swarm.SeekHeat(p, 60f, 20f, true, home, out at));
            Assert.AreEqual(EngineCore.Half + 1.5f, at.z, 1e-3f, "flows to the Engine face on its side"); Assert.AreEqual(0f, at.x, 1e-3f);
        }

        Engineer Master(Vector3 at)
        {
            enGo = new GameObject("test engineer"); var en = enGo.AddComponent<Engineer>(); Engineer.I = en;
            en.transform.position = at; return en;
        }
        static bool Step(Raider k, Engineer en, float dt) { float pd = Vector3.Distance(Flat(k.pos), Flat(en.transform.position)); return (bool)Seek.Invoke(k, new object[] { en, pd, dt }); }
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        [Test]
        public void Kindler_LitMaster_Hunted_DarkAndStill_Lost_Searches_ThenTheLantern()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var en = Master(new Vector3(0f, 0f, 20f));
            var k = Gleaner.Make(new Vector3(0f, 0f, 40f), 0, false, false, true).r;
            var s = Gleaner.Make(new Vector3(30f, 0f, 40f), 0, false, false, false).r; s.raider = true; // a Siphon's lantern
            Assert.IsFalse(Step(k, en, 0.1f), "a lit Master 20 m off: hunted (the old code runs)");
            Assert.IsTrue(k.tracking); Assert.AreEqual(0, k.seek);
            // dark, slipping away 30 m to the side: it still has you, but its last sight of you stays where you went dark
            DarkRead.IsDark = _ => true; DarkRead.StillFor = _ => 1f; en.transform.position = new Vector3(30f, 0f, 20f);
            Assert.IsFalse(Step(k, en, 0.1f), "dark and moving: it keeps you"); Assert.IsTrue(k.tracking);
            // dark and still 3 s, 20 m off: lost
            DarkRead.StillFor = _ => 3f;
            Assert.IsTrue(Step(k, en, 0.1f), "dark + still beyond 8 m: lost");
            Assert.IsFalse(k.tracking); Assert.Greater(k.searchT, 9f, "searches the last spot");
            Assert.AreEqual(0f, k.lastSeen.x, 1e-3f, "the last spot it saw you lit"); Assert.AreEqual(20f, k.lastSeen.z, 1e-3f);
            for (int i = 0; i < 101; i++) Step(k, en, 0.1f);
            Assert.LessOrEqual(k.searchT, 0f, "the search ends after hunter_search_s");
            Assert.IsFalse(k.tracking, "the search did not find you 30 m off");
            Step(k, en, 0.1f);
            Assert.AreEqual(1, k.seek, "the next warm target: the Siphon's lantern");
            // a dark Master within 8 m is found again
            k.pos = new Vector3(30f, 0f, 26f);
            Assert.IsFalse(Step(k, en, 0.1f), "within hide_lose_m it always has you"); Assert.IsTrue(k.tracking);
        }

        [Test]
        public void Kindler_NoBody_GoesForTheRunningMachine()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var en = Master(new Vector3(0f, 0f, -60f)); // lit, but 100 m off
            var k = Gleaner.Make(new Vector3(0f, 0f, 40f), 0, false, false, true).r;
            HeatSeek.TestSet(new Vector3(10f, 0f, 40f));
            Assert.IsTrue(Step(k, en, 0.1f)); Assert.AreEqual(2, k.seek, "no body within 40 m: the running machine");
            Assert.IsFalse(k.tracking);
        }
    }
}
