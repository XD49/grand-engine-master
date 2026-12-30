using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // S0-MOVE-3: the fine snow layer (trench walls), the bearing curve (sledge vs wheels), packed paths in the world's save.
    public class MoveMove3Tests
    {
        static MoveSettings S() => ScriptableObject.CreateInstance<MoveSettings>();
        static GroundData Flat(float snow, int n = 21)
        {
            var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, snow, GroundKind.FrozenSoil);
            return d;
        }

        [Test] public void ATrackPressedIntoTheFineLayerHasWalls()
        {
            var d = Flat(0.6f); var go = new GameObject("prints");
            try
            {
                var pr = go.AddComponent<SnowPrints>(); pr.Bind(d, null, null, null, 5, 1.5f);
                Assert.AreEqual(0.6f, pr.TopHeight(5f, 5f), 1e-4f, "nothing pressed: the top is the surface");
                int n = pr.PressDisc(5f, 5f, 0.44f, 0f);
                Assert.Greater(n, 50); Assert.Greater(pr.HiddenPoints, 0);
                Assert.AreEqual(0f, pr.TopHeight(5f, 5f), 1e-3f, "the floor is where the body stood");
                // SNOW-SMOTHER (director 12-13): the edge is a soft rim, not a knife wall: 0.16 m out it is on its way up, past the rim band the untouched top
                float rim = pr.TopHeight(5.6f, 5f); Assert.That(rim, Is.InRange(0.02f, 0.55f), "0.16 m outside the track: on the rim's slope (no wall)");
                Assert.AreEqual(0.6f, pr.TopHeight(6.3f, 5f), 1e-3f, "past the rim (0.75 m band for a 0.6 m cut): the untouched top");
                Assert.AreEqual(0f, pr.PressDepth(5.6f, 5f), 1e-4f, "the rim alone is drawn, not trail");
                pr.RimSlope = 0f; pr.PressDisc(8f, 5f, 0.44f, 0f); Assert.AreEqual(0.6f, pr.TopHeight(8.6f, 5f), 1e-3f, "RimSlope 0: the old wall"); pr.RimSlope = 1.2f;
                pr.Flush(); Assert.Greater(pr.Tiles, 0);
                // packing in the ground grid lowers the coarse surface; the fine layer keeps the untouched top beside the track
                d.Nearest(5f, 5f, out int i, out int j); var e = d.EditAt(i, j); e.Packed = 0.1f; e.Snow = -0.15f; d.SetEdit(i, j, e);
                Assert.AreEqual(0.6f, pr.UntouchedTop(5f, 5f), 1e-3f);
                // a sole is a box, not a disc
                int f = pr.PressBox(new Vector3(7f, 0f, 7f), Vector3.forward, 0.14f, 0.05f, 0.45f);
                Assert.That(f, Is.InRange(3, 12));
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test] public void TheBearingCurveFloatsTheSledgeAndBogsTheBox()
        {
            var s = S();
            Assert.AreEqual(1f, MoveRules.SinkShare(s.bearing, s.player), "walkers sink to the firm snow as before");
            Assert.AreEqual(1f, MoveRules.SinkShare(s.bearing, s.tallWalker));
            Assert.That(MoveRules.KPa(s.sledge), Is.InRange(0.6f, 0.9f));
            Assert.That(MoveRules.SinkShare(s.bearing, s.sledge), Is.LessThan(0.1f));
            Assert.That(MoveRules.KPa(s.box), Is.GreaterThan(15f));
            Assert.AreEqual(1f, MoveRules.SinkShare(s.bearing, s.box), 1e-4f, "small wheels go through");
            Assert.That(MoveRules.SinkShare(s.bearing, 4f), Is.InRange(0.25f, 0.6f), "snowshoes, about 4 kPa, sink part way");
            Assert.AreEqual(1f, MoveRules.SinkShare(s.bearing, 20f), 1e-4f, "boots go through");
            // the sledge in the deep patch: what it pushes through is a skin, so it keeps most of its speed; the box does not
            float patch = MoveCourse.PatchDepth;
            var sl = MoveRules.Ground(s.ground, s.sledge, patch * MoveRules.SinkShare(s.bearing, s.sledge), GroundKind.FrozenSoil);
            var bx = MoveRules.Ground(s.ground, s.box, patch, GroundKind.FrozenSoil);
            TestContext.WriteLine($"sledge {MoveRules.KPa(s.sledge):0.00} kPa sinks {patch * MoveRules.SinkShare(s.bearing, s.sledge) * 100f:0} cm, speed x{sl.Speed:0.00}; box {MoveRules.KPa(s.box):0} kPa speed x{bx.Speed:0.00}");
            Assert.Greater(sl.Speed, 0.6f); Assert.Less(bx.Speed, 0.3f);
        }

        [Test] public void APackedPathInTheWorldIsSavedAndStaysFast()
        {
            var ws = AssetDatabase.LoadAssetAtPath<WorldSettings>("Assets/_Survival/Settings/WorldSettings.asset");
            Assert.IsNotNull(ws, "Survival_World settings");
            var g = ws.generation; var gen = new WorldGen(g.seed, g, ws.shape, ws.snow, ws.things, ws.lake);
            var s = S(); var start = new Vector3(gen.Start.x, 0f, gen.Start.y);
            GameObject a = null, b = null;
            try
            {
                a = new GameObject("world A"); var st = a.AddComponent<WorldStreamer>(); st.Init(gen, ws); st.LoadNow(start, 40f);
                // the deepest loose snow near the start, and a 10 m path across it
                Vector3 best = start; float deepest = -1f;
                for (float z = -25f; z <= 25f; z += 1f) for (float x = -25f; x <= 25f; x += 1f)
                {
                    float l = st.LooseDepth(start.x + x, start.z + z); if (l > deepest) { deepest = l; best = new Vector3(start.x + x, 0f, start.z + z); }
                }
                Assume.That(deepest, Is.GreaterThan(0.15f), "no loose snow near the start to pack");
                var path = Enumerable.Range(0, 41).Select(k => best + new Vector3(-5f + k * 0.25f, 0f, 0f)).ToArray();
                float Loose(IFirmGround q) => path.Average(p => q.LooseDepth(p.x, p.z));
                float Speed(IFirmGround q) => s.player.walkSpeed * MoveRules.Ground(s.ground, s.player, Loose(q), GroundKind.FrozenSoil).Speed;
                float before = Loose(st), vBefore = Speed(st);
                var pack = new MovePack(st);
                for (int pass = 0; pass < 3; pass++) foreach (var p in path) pack.Pass(s.pack, 0, p.x, p.z, s.player.radius * s.player.trackShare, pass * 10f);
                float after = Loose(st), vAfter = Speed(st);
                var data = st.Capture(best, 0f);
                Assert.That(data.Edits.Count(e => e.Value.Packed > 0f), Is.GreaterThan(20), "the packed points are in the save");
                var bytes = WorldSave.ToBytes(data);
                Object.DestroyImmediate(a); a = null;

                b = new GameObject("world B"); var st2 = b.AddComponent<WorldStreamer>(); st2.Init(gen, ws);
                st2.Restore(WorldSave.FromBytes(bytes)); st2.LoadNow(best, 40f);
                float reloaded = Loose(st2), vReloaded = Speed(st2);
                TestContext.WriteLine($"path at {best:0}: loose {before * 100f:0} cm -> {after * 100f:0} cm after 3 passes -> {reloaded * 100f:0} cm after save+reload ({bytes.Length} bytes); walk {vBefore:0.00} -> {vAfter:0.00} -> {vReloaded:0.00} m/s");
                Assert.Less(after, before * 0.5f);
                Assert.AreEqual(after, reloaded, 1e-4f, "the path is the same after the reload");
                Assert.AreEqual(vAfter, vReloaded, 1e-4f); Assert.Greater(vReloaded, vBefore);
                Assert.Greater(st2.FirmHeight(best.x, best.z), st2.GroundHeight(best.x, best.z), "packed snow is firm support");
            }
            finally { if (a) Object.DestroyImmediate(a); if (b) Object.DestroyImmediate(b); }
        }
    }
}
