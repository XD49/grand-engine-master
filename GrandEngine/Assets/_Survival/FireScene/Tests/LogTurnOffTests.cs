using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // TRUNK-MERGE-1: the switch fire.log_turn OFF (the default) lays a log's body as before LOG-SIDE-1: along its axis turned from straight up,
    // whatever side the log kept. It can fail: GE_LOG_TURN_RED=1 runs it with the switch ON, and then the body lies on its kept side (red).
    public class LogTurnOffTests
    {
        Scene scene; WoodFire w; WoodBodies bodies; bool was;
        [SetUp]
        public void Make()
        {
            was = WoodBodies.LogTurnOn; WoodBodies.LogTurnOn = System.Environment.GetEnvironmentVariable("GE_LOG_TURN_RED") == "1";
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => 0f, () => null);
        }
        [TearDown]
        public void Drop() { WoodBodies.LogTurnOn = was; WoodBodies.SceneMaker = null; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); }

        [Test]
        public void OffABodyMadeNewLiesAsBefore()
        {
            float worst = 0f;
            foreach (float yaw in new[] { 0f, 37f, 90f, 211f })
                foreach (float side in new[] { -1f, 17f, 133f })
                {
                    var dir = (Quaternion.Euler(0f, yaw, 0f) * Vector3.forward + Vector3.up * 0.1f).normalized; var at = new Vector3(yaw * 0.05f, 0.1f, 0f);
                    var p = w.MakeOf(WoodFire.KindOf(20f), 20f, 1f, 0.1f, at - dir * 0.5f, at + dir * 0.5f); w.Pieces.Add(p); bodies.Sync(); bodies.Put(p, true);
                    bodies.Drop(p); p.Side = side; bodies.Sync(); // the body made anew (a load, a page that comes back)
                    var b = bodies.Of(p); var before = Quaternion.FromToRotation(Vector3.up, p.B - p.A); worst = Mathf.Max(worst, Quaternion.Angle(b.Rb.rotation, before));
                    bodies.Drop(p); w.Pieces.Remove(p); bodies.Sync();
                }
            Debug.Log($"LOG TURN OFF: switch {(WoodBodies.LogTurnOn ? "ON" : "OFF")}, the furthest a body made anew lay from the old pose: {worst:0.0000} deg");
            Assert.That(worst, Is.LessThan(0.01f), "with fire.log_turn off a body made anew lies as before LOG-SIDE-1");
        }
    }
}
