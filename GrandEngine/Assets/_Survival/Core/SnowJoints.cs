using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // SNOW-SQUARE (checks): how far the drawn snow's pieces stand apart along the edges they share, as they are drawn at this moment
    public static class SnowJoints
    {
        public struct Apart { public float Fine, Ground; public int FineN, GroundN; public Vector3 FineAt, GroundAt; public override string ToString() => $"fine to fine {Fine * 1000f:0.00} mm of {FineN} shared points, fine to ground {Ground * 1000f:0.00} mm of {GroundN}"; }
        // a sheet (PrintSheets) is left out: it is a copy of still pieces, and a piece drawn again leaves its old points in it, undrawn, until the sheet is made again
        /// <summary>every fine piece within r of at: its points against the same points of its neighbours, and those on the edge of the trodden part against the ground's own mesh</summary>
        public static Apart Measure(SnowPrints pr, GroundChunks ch, Vector3 at, float r)
        {
            var o = new Apart(); var d = pr.Data; var seen = new Dictionary<Vector2Int, (float y, MeshFilter of)>(); var ground = new Dictionary<int, (Vector3[] v, int w, int i0, int j0)>(); float f = d.Cell / pr.Div;
            foreach (var mf in pr.GetComponentsInChildren<MeshFilter>())
            {
                if (!mf.name.StartsWith("Snow prints ") || mf.name.StartsWith("Snow prints sheet") || !mf.sharedMesh || mf.sharedMesh.vertexCount == 0) continue; var b = mf.sharedMesh.bounds.center + mf.transform.position; if ((new Vector2(b.x, b.z) - new Vector2(at.x, at.z)).magnitude > r + 4f) continue;
                var mine = new Dictionary<Vector2Int, float>(); foreach (var q in mf.sharedMesh.vertices) { var w = q + mf.transform.position; if ((new Vector2(w.x, w.z) - new Vector2(at.x, at.z)).magnitude <= r) mine[new Vector2Int(Mathf.RoundToInt((w.x - d.Origin.x) / f), Mathf.RoundToInt((w.z - d.Origin.y) / f))] = w.y; }
                foreach (var kv in mine)
                {
                    var here = new Vector3(d.Origin.x + kv.Key.x * f, kv.Value, d.Origin.y + kv.Key.y * f);
                    if (seen.TryGetValue(kv.Key, out var s)) { o.FineN++; float g = Mathf.Abs(s.y - kv.Value); if (g > o.Fine) { o.Fine = g; o.FineAt = here; } } else seen[kv.Key] = (kv.Value, mf);
                    if (kv.Key.x % pr.Div != 0 || kv.Key.y % pr.Div != 0) continue; int i = kv.Key.x / pr.Div, j = kv.Key.y / pr.Div; if (pr.IsHidden(i, j)) continue;
                    int cx = Mathf.Min(i / ch.CellsPerChunk, ch.ChunksX - 1), cz = Mathf.Min(j / ch.CellsPerChunk, ch.ChunksZ - 1), n = cz * ch.ChunksX + cx;
                    if (!ground.TryGetValue(n, out var c)) { var cf = ch.ChunkFilter(cx, cz); c = cf && cf.sharedMesh ? (cf.sharedMesh.vertices, Mathf.Min(cx * ch.CellsPerChunk + ch.CellsPerChunk, d.Nx - 1) - cx * ch.CellsPerChunk + 1, cx * ch.CellsPerChunk, cz * ch.CellsPerChunk) : (null, 0, 0, 0); ground[n] = c; }
                    if (c.v == null) continue; o.GroundN++; float gg = Mathf.Abs(c.v[(j - c.j0) * c.w + i - c.i0].y - kv.Value); if (gg > o.Ground) { o.Ground = gg; o.GroundAt = here; }
                }
            }
            return o;
        }
    }
}
