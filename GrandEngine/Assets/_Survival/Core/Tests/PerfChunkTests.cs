using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // PERF-1 (c, d): the chunk rebuild reuses one set of arrays and draws exactly what the plain ChunkArrays gives; the collider
    // is baked only when its own shape changed, at once near a body, else after a short wait, and always by a full Flush.
    public class PerfChunkTests
    {
        static GroundData Hills(int nx, int nz)
        {
            var g = new GroundData(Vector2.zero, nx, nz, 0.5f);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
                g.SetGenerated(i, j, Mathf.Sin(i * 0.3f) * Mathf.Cos(j * 0.2f), i < nx / 2 ? 0.3f : 0.01f, (i + j) % 7 == 0 ? GroundKind.Rock : GroundKind.FrozenSoil);
            return g;
        }
        static GroundChunks Make(GroundData g, List<GameObject> made, bool firm)
        {
            var go = new GameObject("chunks"); made.Add(go); var ch = go.AddComponent<GroundChunks>();
            ch.SetCollideOnFirm(firm, false);
            ch.Build(g, 5f, new LookSettings(), new Material(Shader.Find("Hidden/InternalErrorShader")));
            return ch;
        }
        static GroundData Flat(int n)
        {
            var g = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) g.SetGenerated(i, j, 0f, 0.2f, GroundKind.FrozenSoil);
            return g;
        }
        // dig (or raise) a 3 x 3 patch around (i, j), so the ray at its centre meets a flat bottom
        static void Dig(GroundData g, int i, int j, float d) { for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) g.ChangeGround(i + a, j + b, d); }
        static Mesh DrawnMesh(GroundChunks ch, int n) => ch.transform.GetChild(n).GetComponent<MeshFilter>().sharedMesh;
        static MeshCollider Col(GroundChunks ch, int n) => ch.transform.GetChild(n).GetComponentInChildren<MeshCollider>();
        // where the collider of chunk n meets a ray straight down at point (i, j)
        static float HitY(GroundChunks ch, GroundData g, int n, int i, int j)
        {
            var p = g.PointAt(i, j); var ok = Col(ch, n).Raycast(new Ray(new Vector3(p.x + 0.01f, 100f, p.z + 0.01f), Vector3.down), out var hit, 500f);
            Assert.IsTrue(ok, "the collider is there"); return hit.point.y;
        }
        static void Clean(List<GameObject> made) { foreach (var go in made) Object.DestroyImmediate(go); }

        // chunks of two sizes (the grid's last row and column are short): the reused arrays leave nothing behind
        [Test]
        public void ReusedArraysDrawTheSameAsFreshOnes()
        {
            var made = new List<GameObject>();
            try
            {
                var g = Hills(27, 23); var ch = Make(g, made, false); var look = new LookSettings();
                ch.RedrawEps = 0f; g.MarkSnowChanged(0, 0, g.Nx - 1, g.Nz - 1); ch.Flush(); // every chunk rebuilt from the one buffer
                for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++)
                {
                    int n = cz * ch.ChunksX + cx; var m = DrawnMesh(ch, n);
                    var a = GroundChunks.ChunkArrays(g, look, cx * ch.CellsPerChunk, cz * ch.CellsPerChunk, ch.CellsPerChunk);
                    CollectionAssert.AreEqual(a.Vertices, m.vertices, "vertices " + n);
                    CollectionAssert.AreEqual(a.Normals, m.normals, "normals " + n);
                    CollectionAssert.AreEqual(a.Cover, m.uv, "cover " + n);
                    CollectionAssert.AreEqual(a.Triangles, m.triangles, "triangles " + n);
                    var c = m.colors; for (int k = 0; k < c.Length; k++) Assert.AreEqual(a.Colors[k], c[k], "colour " + n + "/" + k);
                }
            }
            finally { Clean(made); }
        }

        // the drift moves loose snow only: with the firm collider, its redraws bake nothing
        [Test]
        public void LooseSnowRedrawsDoNotBakeTheFirmCollider()
        {
            var made = new List<GameObject>();
            try
            {
                var g = Hills(41, 41); var ch = Make(g, made, true); int b0 = ch.Bakes;
                for (int k = 0; k < 5; k++) { g.LooseLayer[g.Index(25, 25)] += 0.05f; g.MarkSnowChanged(24, 24, 26, 26); ch.Tick(); }
                Assert.Greater(ch.Rebuilds, 0, "the drawn mesh was rebuilt");
                Assert.AreEqual(b0, ch.Bakes, "no collider baked");
                Assert.Greater(ch.BakesSkipped, 0);
            }
            finally { Clean(made); }
        }

        // a firm change far from every body waits; a body coming near bakes it that frame; the timer bakes it after the wait
        [Test]
        public void AFarFirmChangeWaitsUntilABodyComesOrTheTimer()
        {
            var made = new List<GameObject>();
            try
            {
                var g = Flat(81); var ch = Make(g, made, true); ch.ColliderDelayS = 1e6f; ch.ColliderNearM = 3f;
                ch.Focus = new Vector3(2f, 0f, 2f);                                     // the body, far in the first chunk
                int i = 73, j = 73, n = (j / ch.CellsPerChunk) * ch.ChunksX + i / ch.CellsPerChunk;
                float was = HitY(ch, g, n, i, j);
                Dig(g, i, j, -1f); ch.Tick();                                   // dug, 1 m down
                Assert.AreEqual(1, ch.StaleColliders, "far away: waits");
                Assert.AreEqual(was, HitY(ch, g, n, i, j), 1e-4f, "the old collider still stands");
                ch.Focus = g.PointAt(i, j) + new Vector3(4f, 0f, 0f); ch.Tick();          // a body walks up
                Assert.AreEqual(0, ch.StaleColliders, "near a body: baked at once");
                Assert.AreEqual(g.FirmAt(i, j), HitY(ch, g, n, i, j), 1e-3f, "the collider is the dug ground");
                ch.Focus = new Vector3(2f, 0f, 2f); ch.ColliderDelayS = 0f;
                Dig(g, i, j, 0.5f); ch.Tick(); ch.Tick();                       // the timer, with no body near
                Assert.AreEqual(0, ch.StaleColliders, "the timer baked it");
                Assert.AreEqual(g.FirmAt(i, j), HitY(ch, g, n, i, j), 1e-3f);
                ch.ColliderDelayS = 1e6f; Dig(g, i, j, 0.5f); ch.Tick(); Assert.AreEqual(1, ch.StaleColliders);
                ch.Flush(); Assert.AreEqual(0, ch.StaleColliders, "a full Flush bakes all");
                Assert.AreEqual(g.FirmAt(i, j), HitY(ch, g, n, i, j), 1e-3f);
            }
            finally { Clean(made); }
        }

        // a player's edit (FlushTracked) bakes at once even far from the Focus; the drawn-mesh collider follows the drawn mesh
        [Test]
        public void AStrikeBakesAtOnceAndTheDrawnColliderFollowsTheMesh()
        {
            var made = new List<GameObject>();
            try
            {
                var g = Flat(81); var ch = Make(g, made, false); ch.ColliderDelayS = 1e6f; ch.Focus = new Vector3(2f, 0f, 2f);
                int i = 73, j = 73, n = (j / ch.CellsPerChunk) * ch.ChunksX + i / ch.CellsPerChunk;
                ch.BeginTrack(); Dig(g, i, j, -1f); ch.FlushTracked();
                Assert.AreEqual(0, ch.StaleColliders);
                Assert.AreEqual(g.SurfaceAt(i, j), HitY(ch, g, n, i, j), 1e-3f, "baked with the strike");
                for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) g.AddSnow(i + a, j + b, 0.4f); ch.Tick(); Assert.AreEqual(1, ch.StaleColliders, "drawn-mesh collider: a far snow change waits");
                ch.Flush(); Assert.AreEqual(g.SurfaceAt(i, j), HitY(ch, g, n, i, j), 1e-3f);
            }
            finally { Clean(made); }
        }

        // PERF-1 (f): in a linear fog (5..15 m here), a 1 cm drift change 35 m off is not redrawn, the same change near is; when
        // the body walks up to the far one, the sweep finds it lagging its now sharper threshold and redraws it exactly
        [Test]
        public void FarChunksInTheFogRedrawCoarserAndSharpenWhenNear()
        {
            var made = new List<GameObject>();
            bool fog = RenderSettings.fog; var mode = RenderSettings.fogMode; float f0 = RenderSettings.fogStartDistance, f1 = RenderSettings.fogEndDistance;
            try
            {
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 5f; RenderSettings.fogEndDistance = 15f;
                var g = Flat(81); var ch = Make(g, made, true); ch.MaxRebuildsPerFrame = 0; ch.Focus = new Vector3(2f, 0f, 2f);
                int cpc = ch.CellsPerChunk, far = 7 * ch.ChunksX + 7;
                Assert.AreEqual(ch.RedrawFarEps, ch.RedrawEpsAt(7, 7), 1e-6f, "far beyond the fog: the coarse threshold");
                Assert.AreEqual(ch.RedrawEps, ch.RedrawEpsAt(0, 0), 1e-6f, "under the body: the fine one");
                System.Action<int, int> drift = (ci, cj) => { for (int j = cj - 1; j <= cj + 1; j++) for (int i = ci - 1; i <= ci + 1; i++) g.AddSnowQuiet(i, j, 0.01f); g.MarkSnowChanged(ci - 1, cj - 1, ci + 1, cj + 1); };
                int r0 = ch.Rebuilds; drift(75, 75); ch.Tick();
                Assert.AreEqual(r0, ch.Rebuilds, "1 cm 35 m off in the fog: not redrawn");
                drift(6, 6); ch.Tick();
                Assert.Greater(ch.Rebuilds, r0, "1 cm beside the body: redrawn");
                int r1 = ch.Rebuilds; ch.Focus = g.PointAt(75, 75);
                for (int k = 0; k < ch.ChunksX * ch.ChunksZ; k++) ch.Tick();   // one whole sweep
                Assert.Greater(ch.Rebuilds, r1, "walked up to it: the sweep redrew it");
                int w = Mathf.Min(7 * cpc + cpc, g.Nx - 1) - 7 * cpc + 1, li = 75 - 7 * cpc;
                Assert.AreEqual(g.SurfaceAt(75, 75), DrawnMesh(ch, far).vertices[li * w + li].y, 1e-5f, "drawn exactly as the snow is");
            }
            finally { RenderSettings.fog = fog; RenderSettings.fogMode = mode; RenderSettings.fogStartDistance = f0; RenderSettings.fogEndDistance = f1; Clean(made); }
        }
    }
}
