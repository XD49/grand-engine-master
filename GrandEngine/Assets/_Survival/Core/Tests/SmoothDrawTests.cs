using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // SMOOTH-1: drawing only. The snow cover rides in uv0 for the shader; the vertex colour is the bare ground; each quad splits on
    // the diagonal whose corners are closest in height; the heights are still the data's surface.
    public class SmoothDrawTests
    {
        static GroundData Flat(int n, float snow)
        {
            var g = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) g.SetGenerated(i, j, 0f, snow, GroundKind.FrozenSoil);
            return g;
        }

        [Test] public void CoverRidesInUvAndTheColourIsTheGround()
        {
            var look = new LookSettings(); var g = Flat(6, 0f);
            for (int j = 0; j < 6; j++) for (int i = 3; i < 6; i++) g.SetGenerated(i, j, 0f, 0.5f, GroundKind.FrozenSoil);
            var a = GroundChunks.ChunkArrays(g, look, 0, 0, 5);
            Assert.AreEqual(0f, a.Cover[0].x, 1e-5f, "bare: no cover"); Assert.GreaterOrEqual(a.Cover[0].y, 1f, "the shader cuts the edge");
            Assert.AreEqual(1f, a.Cover[4].x, 1e-5f, "deep snow: full cover");
            var soil = GroundChunks.ToLinear(look.frozenSoil);
            Assert.AreEqual(soil.r, a.Colors[4].r, 1e-4f, "under deep snow the vertex colour is still the ground: the shader lays the snow on");
            Assert.AreEqual(g.SurfaceAt(4, 0), a.Vertices[4].y, 1e-5f, "the heights are the data's surface");
            var whole = GroundChunks.ColourAt(g, look, 4, 0);
            Assert.AreEqual(look.snow.r, whole.r, 1e-4f, "ColourAt (SnowPrints) still gives the snow-covered colour");
        }

        // LEVEL-PACK: the top's packed share rides in uv0.y - 1 (packed with no loose on it = 1; loose over it hides it)
        [Test] public void PackedTopRidesInUvY()
        {
            var look = new LookSettings(); var g = Flat(4, 0.3f);
            g.SetGeneratedPacked(0, 0, 0.3f);                       // all of it packed: a levelled patch
            g.SetGeneratedPacked(1, 0, 0.1f);                       // 0.2 m loose over a crust: reads as loose snow
            var a = GroundChunks.ChunkArrays(g, look, 0, 0, 3);
            Assert.AreEqual(2f, a.Cover[0].y, 1e-4f, "packed on top");
            Assert.AreEqual(1f, a.Cover[1].y, 1e-4f, "loose over packed: loose");
            Assert.AreEqual(1f, a.Cover[2].y, 1e-4f, "no packed snow: loose");
        }

        [Test] public void QuadsSplitAlongADiagonalStep()
        {
            var g = Flat(3, 0f);
            for (int j = 0; j < 3; j++) for (int i = 0; i <= j; i++) g.SetGenerated(i, j, 1f, 0f, GroundKind.FrozenSoil); // a step edge along i == j
            var t = GroundChunks.Triangles(g, 0, 0, 3, 3);
            // quad (0,0): corners a=0, a+1=1, a+w=3, a+w+1=4; the step's top edge 0-4 is the shared edge of both triangles
            int[] q = { t[0], t[1], t[2], t[3], t[4], t[5] };
            Assert.Contains(0, q); int with0and4 = 0;
            for (int k = 0; k < 2; k++) { var tri = new[] { q[k * 3], q[k * 3 + 1], q[k * 3 + 2] }; if (System.Array.IndexOf(tri, 0) >= 0 && System.Array.IndexOf(tri, 4) >= 0) with0and4++; }
            Assert.AreEqual(2, with0and4, "both triangles share the diagonal of the step");
            var flat = GroundChunks.Triangles(Flat(3, 0f), 0, 0, 3, 3);
            CollectionAssert.AreEqual(new[] { 0, 3, 1, 1, 3, 4 }, new[] { flat[0], flat[1], flat[2], flat[3], flat[4], flat[5] }, "flat ground keeps the old split");
        }

        [Test] public void TrianglesFaceUp()
        {
            var g = Flat(4, 0f); g.SetGenerated(1, 1, 1f, 0f, GroundKind.FrozenSoil); g.SetGenerated(2, 2, 1f, 0f, GroundKind.FrozenSoil);
            var a = GroundChunks.ChunkArrays(g, new LookSettings(), 0, 0, 3);
            for (int k = 0; k < a.Triangles.Length; k += 3)
            {
                Vector3 p0 = a.Vertices[a.Triangles[k]], p1 = a.Vertices[a.Triangles[k + 1]], p2 = a.Vertices[a.Triangles[k + 2]];
                Assert.Greater(Vector3.Cross(p1 - p0, p2 - p0).y, 0f, "triangle " + k / 3 + " faces up (clockwise from above)");
            }
        }

        // SMOOTH-1 add-on: a strike rebuilds only the chunks its own edit marked; chunks the drift queued wait for their budget
        [Test] public void AStrikeRebuildsOnlyTheChunksItChanged()
        {
            var g = Flat(41, 0.3f); var go = new GameObject("chunks");
            try
            {
                var ch = go.AddComponent<GroundChunks>();
                ch.Build(g, 5f, new LookSettings(), new Material(Shader.Find("Hidden/InternalErrorShader"))); // 10 cells a chunk: 4 x 4
                Assert.AreEqual(16, ch.ChunksX * ch.ChunksZ);
                for (int q = 0; q < 6; q++) g.SetSnow(35, 2 + q * 6, 0.1f, 0f);    // the drift's queue, far from the strike
                int queued = ch.Waiting; Assert.Greater(queued, 0);
                int before = ch.Rebuilds;
                ch.BeginTrack(); g.SetSnow(5, 5, 0.05f, 0f); int built = ch.FlushTracked();
                Assert.AreEqual(1, built, "a cell inside one chunk rebuilds that chunk only");
                Assert.AreEqual(before + 1, ch.Rebuilds);
                Assert.AreEqual(queued, ch.Waiting, "the queued chunks are still waiting for the per-frame budget");
                ch.BeginTrack(); g.SetSnow(35, 2, 0.05f, 0f); Assert.AreEqual(1, ch.FlushTracked(), "a queued chunk the strike touches is rebuilt now");
                Assert.AreEqual(queued - 1, ch.Waiting);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
