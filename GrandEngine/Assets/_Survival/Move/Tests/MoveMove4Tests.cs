using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // S0-MOVE-4: the footprint read (brushing a trail's wall costs only the share in it), packed snow stays white,
    // the fine layer hides whole ground cells under a press, and its flush keeps to a budget.
    public class MoveMove4Tests
    {
        static MoveSettings S() => ScriptableObject.CreateInstance<MoveSettings>();
        static GroundData Flat(float snow, int n = 41)
        {
            var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, snow, GroundKind.FrozenSoil);
            return d;
        }

        // a trail along z at x, walked once at 1 m/s: the ground grid packed and the fine layer pressed, as MoveBody does
        static void Trail(MoveSettings s, MovePack pack, SnowPrints pr, GroundData d, float x, float z0, float z1)
        {
            float r = s.player.radius * s.player.trackShare;
            for (float z = z0; z <= z1; z += 0.05f)
            {
                pack.Pass(s.pack, 0, x, z, r, z);
                pr.PressDisc(x, z, r, d.FirmHeight(x, z));
            }
        }

        [Test] public void BrushingATrailWallCostsOnlyTheShareInIt()
        {
            var s = S(); var d = Flat(0.45f); var go = new GameObject("move4");
            try
            {
                var pr = go.AddComponent<SnowPrints>(); pr.Bind(d, null, null, null, 5, (1f - s.pack.density) / s.pack.density);
                var pack = new MovePack(d);
                Trail(s, pack, pr, d, 10f, 3f, 17f);
                var b = go.AddComponent<MoveBody>(); b.Settings = s; b.Spec = s.player; b.Pack = pack; b.Prints = pr; b.Data = d;
                float track = s.player.radius * s.player.trackShare, hw = s.player.FootHalfWidth;
                float At(float off) => b.FootLoose(new Vector3(10f + off, 0f, 10f), Vector3.forward);
                float centre = At(0f), o10 = At(0.1f), o20 = At(0.2f), wall = At(track), off = At(track + hw + 0.06f), deep = At(3f);
                float old20 = pack.LooseDepth(10.2f, 10f);
                TestContext.WriteLine($"loose read: centre {centre * 100f:0.0} cm, 10 cm off {o10 * 100f:0.0}, 20 cm off {o20 * 100f:0.0}, on the wall {wall * 100f:0.0}, fully off {off * 100f:0.0}, deep {deep * 100f:0.0}; the old single point 20 cm off {old20 * 100f:0.0}");
                Assert.AreEqual(0.45f, deep, 0.005f, "away from the trail: the snow as it lies");
                Assert.Less(centre, 0.6f * deep, "the trail is packed");
                Assert.AreEqual(centre, o10, 0.01f, "10 cm off the centre the feet are still all on the trail");
                Assert.AreEqual(centre, o20, 0.01f, "20 cm off: still all on the trail (the trail is wider than the feet)");
                float share = (wall - centre) / (deep - centre);
                Assert.That(share, Is.InRange(0.3f, 0.7f), "half the footprint in the wall costs about half the deep snow");
                Assert.AreEqual(deep, off, 0.01f, "fully off the trail: all of it");
                Assert.Greater(old20, centre + 0.03f, "the S0-MOVE-3 read (one grid point) already charged deep snow 20 cm off");
                // proportional: the read never drops as the feet move further into the wall
                float prev = centre;
                for (float o = 0f; o <= track + hw + 0.1f; o += 0.02f) { float v = At(o); Assert.GreaterOrEqual(v, prev - 0.002f, $"at {o:0.00} m"); prev = v; }
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test] public void PackedSnowStaysWhite()
        {
            var look = new LookSettings(); var d = Flat(0.15f, 5);
            d.Nearest(1f, 1f, out int i, out int j);
            var e = d.EditAt(i, j); e.Snow = -0.09f; e.Packed = 0.05f; d.SetEdit(i, j, e); // a packed ankle path: 6 cm of snow left, 5 cm of it packed
            var c = GroundChunks.ColourAt(d, look, i, j);
            Assert.Less(Mathf.Abs(c.r - look.snow.r) + Mathf.Abs(c.g - look.snow.g) + Mathf.Abs(c.b - look.snow.b), 0.02f, $"packed path colour {c} against snow {look.snow}");
            var bare = Flat(0f, 5); var cb = GroundChunks.ColourAt(bare, look, 2, 2);
            Assert.AreEqual(look.frozenSoil.r, cb.r, 0.01f, "bare ground still shows its own colour");
        }

        [Test] public void APressHidesTheWholeGroundCellUnderIt()
        {
            var d = Flat(0.6f, 11); var go = new GameObject("prints");
            try
            {
                var pr = go.AddComponent<SnowPrints>(); pr.Bind(d, null, null, null, 5, 1.5f);
                pr.PressDisc(2.1f, 2.4f, 0.01f, 0f); // one fine point inside cell (4, 4)
                foreach (var (i, j) in new[] { (4, 4), (5, 4), (4, 5), (5, 5) }) Assert.IsTrue(pr.IsHidden(i, j), $"corner {i},{j}");
                pr.PressDisc(3.0f, 3.2f, 0.01f, 0f); // on the edge x = 3.0 between cells 5 and 6: both cells' corners
                foreach (var (i, j) in new[] { (5, 6), (6, 6), (7, 6), (5, 7), (6, 7), (7, 7) }) Assert.IsTrue(pr.IsHidden(i, j), $"edge corner {i},{j}");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test] public void TheFineFlushKeepsToItsBudget()
        {
            var d = Flat(0.6f, 41); var go = new GameObject("prints");
            try
            {
                var pr = go.AddComponent<SnowPrints>(); pr.Bind(d, null, null, null, 5, 1.5f);
                for (float x = 1f; x < 19f; x += 0.3f) pr.PressDisc(x, 10f, 0.44f, 0f);
                int waiting = pr.Waiting; Assert.Greater(waiting, 4);
                pr.BudgetMs = 0f; pr.Focus = new Vector3(18f, 0f, 10f); pr.NearAllM = 0f; // the budget alone (GAP-2's near ring has its own test below)
                pr.FlushBudget();
                Assert.AreEqual(waiting - 1, pr.Waiting, "an empty budget still builds one tile a frame");
                Assert.AreEqual(1, pr.Tiles);
                pr.BudgetMs = 1000f; pr.FlushBudget();
                Assert.AreEqual(0, pr.Waiting);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
