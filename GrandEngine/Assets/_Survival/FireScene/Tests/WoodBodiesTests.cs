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
        Scene scene; WoodFire w; WoodBodies bodies; System.Func<float, float, float> ground = (x, z) => 0f;
        [SetUp]
        public void Make()
        {
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            ground = (x, z) => 0f; w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => ground(x, z), () => null);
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

        void Run(float s) { for (float t = 0f; t < s; t += 0.02f) bodies.Fixed(0.02f); }
        float Gap(WoodPiece p) => bodies.Of(p).GapBelow(1f);

        // the gate's own snow: a flat field 0.4 m deep on the game's grid (its cells), the floor = its surface
        GE.Survival.Snow.SnowField Field(float cell)
        {
            int n = Mathf.RoundToInt(6f / cell) + 1; var g = new GE.Survival.Core.GroundData(new Vector2(-3f, -3f), n, n, cell);
            for (int jj = 0; jj < n; jj++) for (int ii = 0; ii < n; ii++) g.SetGenerated(ii, jj, 0f, 0.4f, GE.Survival.Core.GroundKind.FrozenSoil);
            var f = new GE.Survival.Snow.SnowField(g, 2); ground = (x, z) => g.SurfaceHeight(x, z); return f;
        }
        string Why(WoodPiece p) => $"A {p.A} B {p.B}; snow top at A {ground(p.A.x, p.A.z):0.000} mid {ground(p.Mid.x, p.Mid.z):0.000} B {ground(p.B.x, p.B.z):0.000}; woken {bodies.Rest.Woken} ({bodies.Rest.LastWakeWhy}); frozen {bodies.Of(p).Frozen}";

        // PC1 run H dig FAIL (12-12): a branch on 0.4 m of the game's snow, the shovel's scoop (0.45 m, 0.7 share) three times under
        // its middle and once under each end (a hole only under the middle is narrower than the branch: it bridges it, rightly):
        // it drops and lies on what is left, not hung over the hole
        [Test]
        public void ABranchOverADugHoleDropsIntoIt([Values(0.25f, 0.5f)] float cell)
        {
            var f = Field(cell); float top = ground(0f, 0f);
            var p = w.Make("branch", 0.1f, new Vector3(-0.5f, top + 0.1f, 0f), new Vector3(0.5f, top + 0.1f, 0f)); w.Pieces.Add(p);
            bodies.Sync(); bodies.Put(p, true); Run(3f);
            Assert.That(bodies.Of(p).Frozen, Is.True, "settled on the snow"); float y0 = p.Mid.y;
            for (int k = 0; k < 3; k++) f.Scoop(0f, 0f, 0.45f, 0.7f);
            f.Scoop(-0.4f, 0f, 0.45f, 0.7f); f.Scoop(0.4f, 0f, 0.45f, 0.7f);
            bodies.Rest.MarkBox(-1f, -1f, 1f, 1f); Run(6f);
            string why = $"dropped {y0 - p.Mid.y:0.000} m, gap {Gap(p):0.000}; " + Why(p);
            TestContext.WriteLine(why);
            Assert.That(bodies.Of(p).Frozen, Is.True, "frozen again: " + why);
            Assert.That(y0 - p.Mid.y, Is.GreaterThan(0.02f), why);
            Assert.That(Gap(p), Is.LessThan(0.02f), why);
        }

        // LAG-MEND-A worst case 3: a stick long asleep whose support goes: dug from under it (told by the ground alone, no call from the
        // dig), and burned away under it. Asleep or not, it falls and lies on what is there
        [Test]
        public void ASleepingStickWhoseSupportGoesFalls([Values(false, true)] bool sleep, [Values(false, true)] bool burned)
        {
            var f = Field(0.25f); w.Set.coldWoodSleeps = sleep; bodies.Rest.Hook(f.Data); float top = ground(0f, 0f); WoodPiece under = null;
            if (burned) { under = w.Make("log", 0.1f, new Vector3(-0.225f, top + 0.06f, 0f), new Vector3(0.225f, top + 0.06f, 0f)); w.Pieces.Add(under); bodies.Sync(); bodies.Put(under, true); Run(2f); top += 0.11f; }
            var p = w.Make("branch", 0.1f, new Vector3(0f, top + 0.06f, -0.5f), new Vector3(0f, top + 0.06f, 0.5f)); w.Pieces.Add(p); bodies.Sync(); bodies.Put(p, true);
            void Live(float s) { int k = 0; for (float t = 0f; t < s; t += 0.02f) { if (k++ % 5 == 0) { bodies.Sync(); w.Step(0.1f, Vector2.right, 0f); bodies.AfterModelStep(); } bodies.Fixed(0.02f); } }
            Live(6f); Assert.That(bodies.Of(p).Frozen, Is.True, "settled"); Assert.That(p.Resting, Is.EqualTo(sleep), "asleep before its support goes"); float y0 = p.Mid.y;
            if (burned) { for (int i = 0; i < under.S.Length; i++) { var g = under.S[i]; g.S = SegState.Ash; g.Kg = 0f; under.S[i] = g; } }
            else { for (int k = 0; k < 3; k++) f.Scoop(0f, 0f, 0.45f, 0.7f); f.Scoop(0f, -0.4f, 0.45f, 0.7f); f.Scoop(0f, 0.4f, 0.45f, 0.7f); }
            float first = -1f; for (float t = 0f; t < 6f; t += 0.1f) { Live(0.1f); if (first < 0f && y0 - p.Mid.y > 0.005f) first = t + 0.1f; }
            string why = $"SLEEP SUPPORT {(burned ? "burned away" : "dug away")}, sleeping {(sleep ? "on" : "off")}: dropped {y0 - p.Mid.y:0.000} m, moving after {first:0.0} s, gap left {Gap(p):0.000} m, frozen {bodies.Of(p).Frozen}"; Debug.Log(why);
            Assert.That(y0 - p.Mid.y, Is.GreaterThan(0.02f), why); Assert.That(Gap(p), Is.LessThan(0.02f), why); Assert.That(bodies.Of(p).Frozen, Is.True, why);
        }

        // TRUNK-MERGE-1 (office, crib-1 with lag-mend-a): a crib of four logs at rest stays where it lies, asleep or not; one bottom log taken
        // from under it by a hand, the two logs on it fall onto what is left
        [Test]
        public void ACribAtRestStaysAndFallsWhenALogIsPulled([Values(false, true)] bool sleep)
        {
            var f = Field(0.25f); w.Set.coldWoodSleeps = sleep; bodies.Rest.Hook(f.Data); float top = ground(0f, 0f);
            WoodPiece Log(Vector3 a, Vector3 b) { var p = w.Make("log", 0.1f, a, b); w.Pieces.Add(p); bodies.Sync(); bodies.Put(p, true); return p; }
            var low0 = Log(new Vector3(-0.25f, top + 0.06f, -0.15f), new Vector3(0.25f, top + 0.06f, -0.15f));
            var low1 = Log(new Vector3(-0.25f, top + 0.06f, 0.15f), new Vector3(0.25f, top + 0.06f, 0.15f)); Run(2f);
            var up0 = Log(new Vector3(-0.15f, top + 0.18f, -0.25f), new Vector3(-0.15f, top + 0.18f, 0.25f));
            var up1 = Log(new Vector3(0.15f, top + 0.18f, -0.25f), new Vector3(0.15f, top + 0.18f, 0.25f));
            void Live(float s) { int k = 0; for (float t = 0f; t < s; t += 0.02f) { if (k++ % 5 == 0) { bodies.Sync(); w.Step(0.1f, Vector2.right, 0f); bodies.AfterModelStep(); } bodies.Fixed(0.02f); } }
            Live(6f); foreach (var p in new[] { low0, low1, up0, up1 }) { Assert.That(bodies.Of(p).Frozen, Is.True, "settled"); Assert.That(p.Resting, Is.EqualTo(sleep), "asleep at rest"); }
            float a0 = up0.Mid.y, a1 = up1.Mid.y; Live(4f); float stay = Mathf.Max(Mathf.Abs(up0.Mid.y - a0), Mathf.Abs(up1.Mid.y - a1));
            low1.Held = true; Live(0.1f); low1.A += new Vector3(0f, 0f, 2f); low1.B += new Vector3(0f, 0f, 2f); Live(4f);
            float d0 = a0 - up0.Mid.y, d1 = a1 - up1.Mid.y;
            string why = $"CRIB SLEEP sleeping {(sleep ? "on" : "off")}: at rest moved {stay:0.0000} m in 4 s; a bottom log taken: the logs on it dropped {d0:0.000} and {d1:0.000} m"; Debug.Log(why);
            Assert.That(stay, Is.LessThan(0.002f), why); Assert.That(d0, Is.GreaterThan(0.02f), why); Assert.That(d1, Is.GreaterThan(0.02f), why);
        }

        // PC1 run H packed FAIL (12-12): the gate's packed snow (a 0.15 m heap pressed by six prints 12 cm apart), a log put on it
        // along the prints' row: its underside on the top (never over 1 cm in it), gap under 2 cm
        [Test]
        public void ALogOnPressedSnowRestsOnIt([Values(0.25f, 0.5f)] float cell, [Values(0f, 0.06f)] float x0)
        {
            var f = Field(cell); f.Pile(0f, 0f, 0.6f, 0.15f); var tr = new GE.Survival.Snow.TrackSettings();
            for (int k = 0; k < 6; k++) f.Press(tr, (k - 2.5f) * 0.12f, 0f);
            float top = ground(x0, 0f);
            var p = w.Make("log", 0.1f, new Vector3(x0, top + 0.2f, -0.225f), new Vector3(x0, top + 0.2f, 0.225f)); w.Pieces.Add(p);
            bodies.Sync(); bodies.Put(p, true); Run(4f);
            float under = p.Mid.y - WoodFireRig.VisR(p) - ground(p.Mid.x, p.Mid.z);
            string why = $"underside {under:+0.000;-0.000} m, gap {Gap(p):0.000}; " + Why(p);
            TestContext.WriteLine(why);
            Assert.That(bodies.Of(p).Frozen, Is.True, why);
            Assert.That(under, Is.GreaterThan(-0.01f), why);
            Assert.That(Gap(p), Is.LessThan(0.02f), why);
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
