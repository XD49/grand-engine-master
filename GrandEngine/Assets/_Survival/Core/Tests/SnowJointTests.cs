using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // SNOW-SQUARE: a trodden patch and a hole that melts wider in it, half a millimetre to 4 mm at a time as a fire does: the fine snow's pieces and the ground must meet at every step
    public class SnowJointTests
    {
        static SnowJoints.Apart Melted(bool old, bool drawnEach, out int redraws)
        {
            GroundChunks.OldSquare = old; var a = new GameObject("chunks"); var b = new GameObject("prints");
            try
            {
                var d = new GroundData(Vector2.zero, 81, 81, 0.5f); for (int j = 0; j < 81; j++) for (int i = 0; i < 81; i++) d.SetGenerated(i, j, Mathf.PerlinNoise(i * 0.13f, j * 0.11f), 0.4f + 0.2f * Mathf.PerlinNoise(j * 0.2f, i * 0.17f), GroundKind.FrozenSoil);
                var ch = a.AddComponent<GroundChunks>(); ch.Build(d, 5f, new LookSettings(), new Material(Shader.Find("Hidden/InternalErrorShader"))); ch.Focus = new Vector3(20f, 0f, 20f); ch.Flush();
                var pr = b.AddComponent<SnowPrints>(); pr.Bind(d, ch, new LookSettings(), null); pr.Focus = ch.Focus;
                for (int k = 0; k < 14; k++) { float an = k * 0.6f; var p = new Vector3(20f + 2.2f * Mathf.Cos(an), 0f, 20f + 2.2f * Mathf.Sin(an)); pr.PressSole(p, new Vector3(-Mathf.Sin(an), 0f, Mathf.Cos(an)), 0.16f, 0.07f, d.FirmHeight(p.x, p.z)); }
                pr.PressSole(new Vector3(20f, 0f, 20f), Vector3.forward, 0.16f, 0.07f, d.FirmHeight(20f, 20f)); ch.Flush(); pr.Flush(); Assert.Greater(pr.Tiles, 3);
                var most = new SnowJoints.Apart(); int was = pr.Rebuilds + ch.Rebuilds; var rnd = new System.Random(4);
                for (int s = 0; s < 400; s++)
                {
                    float r = 0.6f + s * 0.006f, m = 0.0005f + 0.0035f * (float)rnd.NextDouble(); int i0 = 81, j0 = 81, i1 = -1, j1 = -1;
                    for (int j = 0; j < 81; j++) for (int i = 0; i < 81; i++) { float x = i * 0.5f - 20f, z = j * 0.5f - 20f, q = Mathf.Sqrt(x * x + z * z); if (q > r) continue; float t = m * Mathf.Clamp01((r - q) / 0.3f); if (t <= 0f || d.SnowAt(i, j) <= 0f) continue; d.AddSnowQuiet(i, j, -Mathf.Min(t, d.SnowAt(i, j))); i0 = Mathf.Min(i0, i); j0 = Mathf.Min(j0, j); i1 = Mathf.Max(i1, i); j1 = Mathf.Max(j1, j); }
                    if (i1 >= 0) d.MarkSnowChanged(i0, j0, i1, j1); ch.Flush(); if (drawnEach) pr.FlushBudget(); else pr.Flush();
                    if (s % 8 == 0 || s > 390) { var g = SnowJoints.Measure(pr, ch, new Vector3(20f, 0f, 20f), 6f); if (g.Fine > most.Fine) most.Fine = g.Fine; if (g.Ground > most.Ground) most.Ground = g.Ground; most.FineN = Mathf.Max(most.FineN, g.FineN); most.GroundN = Mathf.Max(most.GroundN, g.GroundN); }
                }
                redraws = pr.Rebuilds + ch.Rebuilds - was; return most;
            }
            finally { GroundChunks.OldSquare = false; Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
        }
        [Test] public void TheSnowsPiecesMeetWhileAHoleMeltsWider([Values(true, false)] bool drawnEach)
        {
            var was = Melted(true, drawnEach, out int n0); var now = Melted(false, drawnEach, out int n1); Debug.Log($"SNOW-SQUARE joints: before {was}, {n0} redraws; now {now}, {n1} redraws");
            Assert.Greater(now.FineN, 50); Assert.Greater(now.GroundN, 20); Assert.Greater(Mathf.Max(was.Fine, was.Ground), 0.001f, "the old way shows the fault, so the check can see it");
            Assert.Less(now.Fine, 1e-4f, "fine to fine"); Assert.Less(now.Ground, 1e-4f, "fine to ground");
        }
        [Test] public void OnlyThePointsUnderTheFineSnowThrowNoShadow()
        {
            var a = new GameObject("chunks"); var b = new GameObject("prints");
            try
            {
                var d = new GroundData(Vector2.zero, 41, 41, 0.5f); for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) d.SetGenerated(i, j, 0f, 0.4f, GroundKind.FrozenSoil);
                var ch = a.AddComponent<GroundChunks>(); ch.Build(d, 5f, new LookSettings(), new Material(Shader.Find("Hidden/InternalErrorShader"))); var pr = b.AddComponent<SnowPrints>(); pr.Bind(d, ch, new LookSettings(), null); pr.PressSole(new Vector3(10.2f, 0f, 10.2f), Vector3.forward, 0.16f, 0.07f, 0f); ch.Flush(); pr.Flush(); int flagged = 0, n = ch.CellsPerChunk;
                for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++) { var u = ch.ChunkFilter(cx, cz).sharedMesh.uv2; int w = Mathf.Min(cx * n + n, 40) - cx * n + 1; for (int k = 0; k < u.Length; k++) { bool h = pr.IsHidden(cx * n + k % w, cz * n + k / w); if (h) flagged++; Assert.AreEqual(h ? 1f : 0f, u[k].y); } }
                Assert.Greater(flagged, 0);
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
        }
    }
}
