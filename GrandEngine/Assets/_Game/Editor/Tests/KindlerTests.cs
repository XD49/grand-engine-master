using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-08 (lead-enemy-attacks-v01): the Kindler clings, the COLD timer drains x4 while any Kindler clings (EngineCore.Clings),
    // and a hit or the wrench shakes it off. Edit mode has no Engineer, so the leap onto the Master and the roll are checked in Play
    // (reports/Coder 2 - M1-08 Kindler v01.md); here the cling state is set directly.
    public class KindlerTests
    {
        static readonly FieldInfo HState = typeof(Raider).GetField("hState", BindingFlags.NonPublic | BindingFlags.Instance);

        [SetUp] public void Up() { FreshStatics.Begin(); Raider.All.Clear(); Gleaner.All.Clear(); EngineCore.Clings = 0; }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            Raider.All.Clear(); Gleaner.All.Clear(); EngineCore.Clings = 0; FreshStatics.End();
        }

        static Raider Kindler(Vector3 at) => Gleaner.Make(at, 0, false, false, true).r;

        [Test]
        public void Kindler_IsThreeMetresLong_WithFinsAtOnePointFive()
        {
            var g = Gleaner.Make(new Vector3(40f, 0f, 40f), 0, false, false, true);
            Assert.AreEqual("Kindler", g.name);
            var col = g.GetComponent<BoxCollider>();
            Assert.AreEqual(3f, col.size.z, 1e-3f, "3 m nose to tail");
            var b = new Bounds(g.transform.position, Vector3.zero);
            foreach (var r in g.GetComponentsInChildren<Renderer>()) if (r.name == "FinPlate") b.Encapsulate(r.bounds);
            Assert.AreEqual(1.5f, b.max.y, 0.08f, "fin tops at 1.5 m");
        }

        [Test]
        public void Clings_CountsKindlersOnTheEngine_AndAHitShakesItOff()
        {
            var r = Kindler(new Vector3(40f, 0f, 40f));
            HState.SetValue(r, 6); // clinging to the Engine
            Assert.IsTrue(r.Clinging && r.OnEngine);
            Raider.StepAll(0.05f);
            Assert.AreEqual(1, EngineCore.Clings, "the COLD timer drains x cling_cold_mult while it clings");
            Assert.Greater(EngineCore.ColdDrain, 1f);

            r.Hit(0.1f, Vector3.forward);
            Assert.IsFalse(r.Clinging, "a hit knocks it off");
            Assert.IsTrue(r.Stuck, "it lands stunned: the moment to shoot it");
            Raider.StepAll(0.05f);
            Assert.AreEqual(0, EngineCore.Clings);
            Assert.AreEqual(1f, EngineCore.ColdDrain);
        }

        [Test]
        public void TheWrench_ShakesItOff_InsteadOfShovingIt()
        {
            var r = Kindler(new Vector3(40f, 0f, 40f));
            HState.SetValue(r, 6);
            r.Shove(Vector3.right * 1.5f, 0f);
            Assert.IsFalse(r.Clinging); Assert.IsTrue(r.Stuck);
        }

        [Test]
        public void AClingingKindlerDies_TheCountClears()
        {
            var r = Kindler(new Vector3(40f, 0f, 40f));
            HState.SetValue(r, 6);
            Raider.StepAll(0.05f);
            Assert.AreEqual(1, EngineCore.Clings);
            Object.DestroyImmediate(r.view.gameObject); Raider.All.Remove(r); Gleaner.All.Clear(); // the last raider gone: the next step has none left
            Raider.StepAll(0.05f);
            Assert.AreEqual(0, EngineCore.Clings, "no stale x4 after the raid");
        }

        [Test]
        public void TheCrouchWarning_IsTheLocksPointSixSeconds()
        {
            Assert.AreEqual(0.6f, Knobs.Get("fight_kindler_crouch_s", -1f), 1e-4f);
            Assert.AreEqual(1, Knobs.GetI("fight_kindler_cling", -1));
            Assert.AreEqual(1, Knobs.GetI("fight_siphon_thief", -1), "a Siphon never hunts the Master");
        }
    }
}
