using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // PIT-DROP-1: a stem let go at the pit is laid level and wakes, then its end is lowered into the pit and it is frozen there
    // (WoodFireHold.DropEndInPit). The freeze wrote the awake body's old level pose back, so the stem hung level over the flames
    public class PitDropTests
    {
        Scene scene; WoodFire w; WoodBodies bodies;
        [SetUp]
        public void Make()
        {
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => 0f, () => null);
        }
        [TearDown]
        public void Drop() { WoodBodies.SceneMaker = null; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); }

        // laid level 0.6 m up, as PlaceAt leaves it (over a pit, resting on its rim)
        WoodPiece Level(bool wake)
        {
            var p = w.MakeOf("trunk", 11f, 4f, 0.12f, new Vector3(-2f, 0.6f, 0f), new Vector3(2f, 0.6f, 0f)); w.Pieces.Add(p); bodies.Sync();
            bodies.Put(p, wake); Assert.AreEqual(wake, bodies.Of(p).Awake, "awake after it was laid"); return p;
        }
        void LowerAndFreeze(WoodPiece p, bool endA)
        {
            if (endA) p.A.y = 0.06f; else p.B.y = 0.06f; p.Layout(); Vector3 a = p.A, b = p.B; bodies.Put(p, false);
            var body = bodies.Of(p);
            Debug.Log($"PITDROP: put at {a.y:0.000} / {b.y:0.000} m, lies at {p.A.y:0.000} / {p.B.y:0.000} m; frozen {body.Frozen}");
            Assert.AreEqual(0f, (p.A - a).magnitude, 0.001f, "end A stays where it was put"); Assert.AreEqual(0f, (p.B - b).magnitude, 0.001f, "end B stays where it was put");
            Assert.IsTrue(body.Frozen, "frozen where it was put");
            Assert.AreEqual(0f, (body.Rb.position - (a + b) * 0.5f).magnitude, 0.001f, "the body lies where the wood is drawn");
        }
        [Test] public void AnAwakeStemsLoweredEndStaysDown([Values(true, false)] bool endA) => LowerAndFreeze(Level(true), endA);
        [Test] public void ASleepingStemsLoweredEndStaysDown([Values(true, false)] bool endA) => LowerAndFreeze(Level(false), endA);
        [Test]
        public void AFallingStemIsFrozenWhereItIsPut()
        {
            var p = Level(true); for (int k = 0; k < 5; k++) bodies.Fixed(0.02f);
            Assert.Less(p.A.y, 0.6f, "it fell a little first"); p.A.y = p.B.y = 0.6f; LowerAndFreeze(p, true);
        }
    }
}
