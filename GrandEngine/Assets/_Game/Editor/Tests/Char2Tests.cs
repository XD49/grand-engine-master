using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // CHAR-2: the ring 1 player wears the masked Master body (knob master_body_on, default 1; 0 = the yellow capsule).
    public class Char2Tests
    {
        Engineer en;
        [SetUp] public void Up() { FreshStatics.Begin(); Players.Reset(); Knobs.Reload(); }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Players.Reset(); Knobs.Reload(); FreshStatics.End();
        }

        [Test]
        public void Char2_TheKitLoadsAtRuntime_AndTheKnobDefaultsOn()
        {
            var kit = MasterKitLink.Load();
            Assert.NotNull(kit, "Resources/Master/MasterKitLink"); Assert.NotNull(kit.model); Assert.NotNull(kit.chop); Assert.NotNull(kit.fall);
            Assert.IsTrue(Ring1Master.Wanted, "master_body_on defaults to 1");
        }

        [Test]
        public void Char2_TheBodyReplacesTheCapsule_AndFallsOnADown()
        {
            en = Engineer.Make(Vector3.zero);
            var m = Ring1Master.Attach(en, en.transform.Find("Body"));
            Assert.NotNull(m); Assert.NotNull(m.Body);
            foreach (var r in en.transform.Find("Body").GetComponentsInChildren<Renderer>(true)) Assert.IsFalse(r.enabled, r.name + " still drawn");
            Assert.IsTrue(m.Body.Model.GetComponentInChildren<SkinnedMeshRenderer>().enabled);
            m.Body.Fall(); Assert.IsTrue(m.Body.Dead);
            m.Body.Revive(); Assert.IsFalse(m.Body.Dead);
        }
    }
}
