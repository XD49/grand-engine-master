using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // FIRE2-REST fixes (the Lead 12-12): a piece on the snow reads quiet and freezes in about a second (not at the 8 s cap);
    // the capsules' rounded ends stay inside the piece's length (no pushing apart in a crib or store, no rolling like a pill)
    public class WoodBodiesTests
    {
        Scene scene; WoodFire w; WoodBodies bodies;
        [SetUp]
        public void Make()
        {
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => 0f, () => null);
        }
        [TearDown]
        public void Drop()
        {
            WoodBodies.SceneMaker = null;
            if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
        }
        WoodPiece Lay(string kind, float y)
        {
            float len = 0f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var p = w.Make(kind, 0.1f, new Vector3(-len * 0.5f, y, 0f), new Vector3(len * 0.5f, y, 0f)); w.Pieces.Add(p); return p;
        }

        [Test]
        public void APieceOnTheSnowReadsQuietWithinASecond([Values("twig", "stick", "branch", "log", "round")] string kind)
        {
            var p = Lay(kind, 0.5f); bodies.Sync(); bodies.Put(p, true);
            float t = 0f, dt = 0.02f;
            while (t < 3f && bodies.Of(p).Awake) { bodies.Fixed(dt); t += dt; }
            Assert.That(bodies.Of(p).Awake, Is.False, $"{kind} still awake after 3 s");
            Assert.That(t, Is.LessThan(1.2f), $"{kind}: frozen after {t:0.00} s (quiet hold {WoodBodies.QuietHoldS} s, cap {WoodBodies.CreepS} s)");
            float r = WoodFireRig.VisR(p);
            Assert.That(Mathf.Min(p.A.y, p.B.y), Is.EqualTo(r).Within(0.02f), $"{kind} lies on the snow top");
        }

        [Test]
        public void CapsuleEndsStayInsideThePieceLength([Values("twig", "stick", "branch", "log", "round", "trunk")] string kind)
        {
            var p = Lay(kind, 0.5f); bodies.Sync(); var b = bodies.Of(p);
            float half = p.Len * 0.5f;
            for (int i = 0; i < b.Caps.Length; i++)
            {
                var c = b.Caps[i]; var t = c.transform; float lo = t.localPosition.y - t.localScale.y * 0.5f, hi = t.localPosition.y + t.localScale.y * 0.5f;
                Assert.That(lo, Is.GreaterThanOrEqualTo(-half - 0.001f), $"{kind} segment {i}: capsule pokes {(-half - lo) * 100f:0.0} cm past end A");
                Assert.That(hi, Is.LessThanOrEqualTo(half + 0.001f), $"{kind} segment {i}: capsule pokes {(hi - half) * 100f:0.0} cm past end B");
                Assert.That(t.localScale.x * 0.5f, Is.EqualTo(WoodFireRig.VisR(p, i)).Within(1e-5f), "the radius is the segment's");
            }
        }
    }
}
