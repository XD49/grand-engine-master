using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // SNOW-1 + the ring 1 dusk: falling snow on a knob, the dusk sky is the fog colour in ring 1 only, one knob lifts it.
    public class Snow1Tests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Knobs.Reload(); }
        [TearDown] public void Down() { foreach (var m in Object.FindObjectsByType<Ring1Mood>(FindObjectsSortMode.None)) Object.DestroyImmediate(m.gameObject); Ring1.OnForTest = -1; Knobs.Reload(); FreshStatics.End(); }

        [Test]
        public void Snow1_DuskIsTheFog_InRing1Only_AndTheLiftKnobRaisesIt()
        {
            Ring1.OnForTest = 1;
            Assert.IsTrue(Ring1Mood.Dusk); Assert.IsTrue(Ring1Mood.SnowOn);
            var c = IsoCamera.FogColor; Assert.AreEqual(0.16f, c.r, 1e-3f); Assert.AreEqual(0.19f, c.g, 1e-3f); Assert.AreEqual(0.24f, c.b, 1e-3f);
            Knobs.Set("ring1_dusk_lift", 1f); Assert.AreEqual(0.22f, IsoCamera.FogColor.r, 1e-3f);
            Knobs.Set("ring1_mood_dusk", 0f); Assert.Greater(IsoCamera.FogColor.r, 0.5f, "the old white day");
            Knobs.Set("ring1_mood_dusk", 1f); Ring1.OnForTest = 0; Assert.IsFalse(Ring1Mood.Dusk);
        }

        [Test]
        public void Snow1_TheMoodMakesSnowAndASkirtRoundTheGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.localScale = new Vector3(30f, 1f, 30f);
            try
            {
                var m = Ring1Mood.Make(null, ground.GetComponent<Renderer>());
                Assert.NotNull(m.GetComponentInChildren<ParticleSystem>());
                var skirt = m.transform.Find("GroundSkirt"); Assert.NotNull(skirt);
                Assert.Greater(skirt.GetComponent<MeshRenderer>().bounds.extents.x, 500f);
            }
            finally { Object.DestroyImmediate(ground); }
        }
    }
}
