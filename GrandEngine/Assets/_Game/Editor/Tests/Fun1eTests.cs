using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // FUN-1e: the gun hits the raider as big as it looks (a model-sized box, not the 1.1 m collider); the strike tell flares the
    // eye and plays a short rising whine.
    public class Fun1eTests
    {
        static readonly Vector3 At = new Vector3(40f, 0f, 40f);
        Engineer en;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll();
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        }
        [TearDown] public void Down()
        {
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Ruin.ClearAll();
            Ring1.OnForTest = -1; FreshStatics.End();
        }
        Raider One() { var r = Ring1Enemy.Spawn(1, At)[0]; r.view.transform.SetPositionAndRotation(At, Quaternion.identity); return r; }

        [Test]
        public void GunBox_HitsBetweenTheLegs_AtPointBlank()
        {
            var r = One();
            var from = At + new Vector3(0.8f, 1f, -3f); // 0.8 m off the middle: outside the old 1.1 m collider, on the 2.1 m legs
            Assert.AreSame(r.view, Ring1Enemy.RayHit(from, Vector3.forward, 60f, out float d), "the raider as wide as its legs");
            Assert.AreEqual(1.95f, d, 0.01f, "entered at its front face (3 m - 2.1/2)");
            Knobs.Set("ring1_enemy_hit_box", 0);
            Assert.IsNull(Ring1Enemy.RayHit(from, Vector3.forward, 60f, out _), "knob 0: the collider only");
        }

        [Test]
        public void GunBox_MissesBesideBehindAndPastAWall()
        {
            One();
            Assert.IsNull(Ring1Enemy.RayHit(At + new Vector3(1.3f, 1f, -3f), Vector3.forward, 60f, out _), "beside the legs");
            Assert.IsNull(Ring1Enemy.RayHit(At + new Vector3(0f, 2f, -3f), Vector3.forward, 60f, out _), "over its back");
            Assert.IsNull(Ring1Enemy.RayHit(At + new Vector3(0f, 1f, -3f), Vector3.back, 60f, out _), "aimed away");
            Assert.IsNull(Ring1Enemy.RayHit(At + new Vector3(0f, 1f, -3f), Vector3.forward, 1.5f, out _), "something nearer stopped the round");
        }

        [Test]
        public void Tell_FlaresTheEye_AndPutsItBack()
        {
            var r = One(); var head = FindHead(r.view); Assume.That(head, Is.Not.Null, "the spiked model has a Head with an Eye slot");
            r.view.SetTell(true);
            StringAssert.Contains("(tell)", EyeName(head), "the eye slot glows hot");
            var fl = head.transform.Find("Eye flare"); Assert.IsTrue(fl && fl.gameObject.activeSelf, "the glowing ball is out");
            Assert.IsNull(fl.GetComponent<Collider>(), "and it never stops a round");
            r.view.SetTell(false);
            StringAssert.DoesNotContain("(tell)", EyeName(head), "back to the plain eye");
            Assert.IsFalse(fl.gameObject.activeSelf, "the ball is gone");
        }

        [Test]
        public void TellSound_IsAShortRisingWhine_BehindItsKnob()
        {
            Feel.FeelSound.Build(); var c = Feel.FeelSound.Tell; Assert.IsTrue(c, "made in code"); // Build: another test may have destroyed the clips
            Assert.AreEqual(0.3f, c.length, 0.01f);
            var d = new float[c.samples]; c.GetData(d, 0); int n = d.Length / 3;
            Assert.Greater(Crossings(d, 2 * n, 3 * n), Crossings(d, 0, n) * 1.5f, "it climbs");
            var near = Camera.main ? Camera.main.transform.position + Camera.main.transform.forward * 3f : At; // within hearing of the listener
            int p = Feel.FeelSound.Played; Ring1Enemy.TellSoundAt(near); Assert.AreEqual(p + 1, Feel.FeelSound.Played, "plays");
            Knobs.Set("feel_tell_on", 0); Ring1Enemy.TellSoundAt(near); Assert.AreEqual(p + 1, Feel.FeelSound.Played, "feel_tell_on 0: quiet");
        }

        static MeshRenderer FindHead(Gleaner g) { foreach (var rr in g.GetComponentsInChildren<MeshRenderer>(true)) foreach (var m in rr.sharedMaterials) if (m && m.name.IndexOf("eye", System.StringComparison.OrdinalIgnoreCase) >= 0) return rr; return null; }
        static string EyeName(MeshRenderer h) { foreach (var m in h.sharedMaterials) if (m && m.name.IndexOf("eye", System.StringComparison.OrdinalIgnoreCase) >= 0) return m.name; return ""; }
        static int Crossings(float[] d, int a, int b) { int k = 0; for (int i = a + 1; i < b; i++) if ((d[i - 1] < 0f) != (d[i] < 0f)) k++; return k; }
    }
}
