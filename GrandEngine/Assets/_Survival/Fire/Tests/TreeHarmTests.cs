using GE.Survival.Fire;
using NUnit.Framework;

namespace GE.Survival.Fire.Tests
{
    // TREE-HARM: the same number of strokes and blows as today's counts, tree by tree
    public class TreeHarmTests
    {
        static readonly float[] Harms = { 30f, 1f, 7f, 33.3f, 500f };
        static int OldStrokes(int need) { int n = 0, swings = 0; while (true) { n++; swings++; if (swings >= need) return n; } } // WoodAxe.Hit of today
        static int NewStrokes(int need) { int n = 0; float gone = 0f; while (true) { n++; gone = TreeHarm.Stroke(gone, need); if (TreeHarm.Down(gone)) return n; Assert.Less(n, 5000); } }
        static int NewBlows(int blows) { int n = 0; float gone = 0f; while (true) { n++; gone = TreeHarm.Blow(gone, blows); if (TreeHarm.Down(gone)) return n; Assert.Less(n, 5000); } }
        [TearDown] public void Back() { TreeHarm.S.strokeHarm = 30f; }

        [Test] public void EveryThicknessFrom5To80CmTakesTodaysStrokes()
        {
            var S = new WoodCutSettings(); int most = 0;
            foreach (float harm in Harms)
            {
                TreeHarm.S.strokeHarm = harm;
                for (int mm = 50; mm <= 800; mm++) { int need = WoodCut.FellSwings(S, mm * 0.1f * 0.01f); most = System.Math.Max(most, need); Assert.AreEqual(OldStrokes(need), NewStrokes(need), $"{mm} mm, a stroke takes {harm}"); }
            }
            Assert.AreEqual(96, most, "80 cm is the longest count");
        }
        [Test] public void ThePagesOwnStrokesAndHealth()
        {
            var S = new WoodCutSettings(); int N(float cm) => WoodCut.FellSwings(S, cm * 0.01f);
            Assert.AreEqual(new[] { 4, 6, 9, 12, 24 }, new[] { N(17f), N(20f), N(24f), N(28f), N(40f) }); Assert.AreEqual(180f, TreeHarm.Health(N(20f))); Assert.AreEqual(720f, TreeHarm.Health(N(40f)));
        }
        [Test] public void TheCountToGoIsRightAfterEveryStroke()
        {
            for (int need = 1; need <= 200; need++) { float gone = 0f; for (int k = 0; k < need; k++) { Assert.AreEqual(need - k, TreeHarm.StrokesLeft(gone, need), $"{k} of {need}"); Assert.IsFalse(TreeHarm.Down(gone)); gone = TreeHarm.Stroke(gone, need); } Assert.AreEqual(0, TreeHarm.StrokesLeft(gone, need)); Assert.AreEqual(0f, TreeHarm.Left(gone, need)); }
        }
        [Test] public void FistsTakeTodaysBlows()
        {
            for (int b = 1; b <= 500; b++) Assert.AreEqual(b, NewBlows(b));
            for (int mm = 50; mm <= 160; mm++) for (float swing = 0.8f; swing < 3f; swing += 0.05f) { int need = WoodCut.FellSwings(new WoodCutSettings(), mm * 0.001f); int blows = TreeHarm.FistBlows(need, 3f, swing, 1.6f); Assert.AreEqual(blows, NewBlows(blows)); }
        }
        [Test] public void AxeAndFistsAddUpOnOneTree()
        {
            const int need = 4, blows = 12; float gone = 0f; for (int k = 0; k < 6; k++) gone = TreeHarm.Blow(gone, blows); Assert.AreEqual(2, TreeHarm.StrokesLeft(gone, need), "half punched through: half the strokes");
            float a = TreeHarm.Stroke(TreeHarm.Blow(0f, blows), need), b = TreeHarm.Blow(TreeHarm.Stroke(0f, need), blows); Assert.AreEqual(a, b, 1e-6f, "in any order, by any hand");
        }
        [Test] public void AHalfCutTreeStaysHalfCutWhateverIsTuned()
        {
            float gone = 0f; for (int k = 0; k < 6; k++) gone = TreeHarm.Stroke(gone, 12); TreeHarm.S.strokeHarm = 55f; Assert.AreEqual(6, TreeHarm.StrokesLeft(gone, 12)); Assert.AreEqual(12, TreeHarm.StrokesLeft(gone, 24));
        }
        [Test] public void NoHarmChangesNothingAndHarmNeverHeals()
        {
            Assert.AreEqual(0.25f, TreeHarm.Take(0.25f, 0f, 6)); Assert.AreEqual(0.25f, TreeHarm.Take(0.25f, -50f, 6)); Assert.AreEqual(1f, TreeHarm.Take(0.9f, 1e6f, 6)); Assert.AreEqual(6, TreeHarm.StrokesLeft(TreeHarm.Take(0f, 1.5f, 6), 6), "a small hit alone does not save him a stroke");
        }
        [Test] public void AStumpTakesHalfTheStrokesAndTheShovelItsOwnCount()
        {
            var got = new[] { 4, 6, 9, 12, 24 }; for (int k = 0; k < 5; k++) got[k] = TreeHarm.StumpStrokes(got[k]); Assert.AreEqual(new[] { 2, 3, 5, 6, 12 }, got); Assert.AreEqual(1, TreeHarm.StumpStrokes(1));
            float g = 0f; int n = 0; while (!TreeHarm.Down(g)) { g = TreeHarm.Dig(g); n++; } Assert.AreEqual(8, n); Assert.AreEqual(4.71f, TreeHarm.StumpKg(new WoodCutSettings(), 20f), 0.01f);
        }
        [Test] public void TheStateWordsComeInOrder()
        {
            string Run(int need) { var s = ""; float g = 0f; for (int k = 0; k <= need; k++) { s += (int)TreeHarm.State(g, need); g = TreeHarm.Stroke(g, need); } return s; }
            Assert.AreEqual("01234", Run(4)); Assert.AreEqual("0112234", Run(6)); Assert.AreEqual("0111112222334", Run(12)); Assert.AreEqual("04", Run(1)); Assert.AreEqual(TreeState.Cut, TreeHarm.State(TreeHarm.Take(0f, 1.5f, 6), 6));
        }
    }
}
