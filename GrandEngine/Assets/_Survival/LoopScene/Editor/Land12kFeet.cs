using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // FAR-LAND-1: -l12kFeet: the feet of the trees against the ground that is DRAWN there, on rings round where he wakes. A tree out there comes into sight at
    // about 140 m, still outside the near ground, so what it stands on is the far land. Drawn = the higher of the game's far land and the Watcher's coarse sheet.
    // Nothing is forced or changed; it only reads the meshes
    public static partial class Land12kStart
    {
        static readonly bool feet = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kFeet") >= 0;
        sealed class Sheet
        {
            readonly Vector3[] v; readonly int[] ix; readonly Vector3 o; readonly Dictionary<Vector2Int, List<int>> at = new Dictionary<Vector2Int, List<int>>(); const float Cell = 64f;
            public Sheet(MeshFilter f)
            {
                v = f.sharedMesh.vertices; ix = f.sharedMesh.triangles; o = f.transform.position;
                for (int i = 0; i < ix.Length; i += 3)
                {
                    Vector3 a = v[ix[i]], b = v[ix[i + 1]], c = v[ix[i + 2]];
                    int x0 = Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x) / Cell), x1 = Mathf.FloorToInt(Mathf.Max(a.x, b.x, c.x) / Cell), z0 = Mathf.FloorToInt(Mathf.Min(a.z, b.z, c.z) / Cell), z1 = Mathf.FloorToInt(Mathf.Max(a.z, b.z, c.z) / Cell);
                    for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) { var k = new Vector2Int(x, z); if (!at.TryGetValue(k, out var l)) at[k] = l = new List<int>(); l.Add(i); }
                }
            }
            public float Y(float px, float pz) // the highest of its faces over the point; -infinity where it has none
            {
                px -= o.x; pz -= o.z; float best = float.NegativeInfinity; if (!at.TryGetValue(new Vector2Int(Mathf.FloorToInt(px / Cell), Mathf.FloorToInt(pz / Cell)), out var l)) return best;
                foreach (int i in l)
                {
                    Vector3 a = v[ix[i]], b = v[ix[i + 1]], c = v[ix[i + 2]]; float d = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z); if (Mathf.Abs(d) < 1e-4f) continue;
                    float s = ((b.z - c.z) * (px - c.x) + (c.x - b.x) * (pz - c.z)) / d, t = ((c.z - a.z) * (px - c.x) + (a.x - c.x) * (pz - c.z)) / d, u = 1f - s - t;
                    if (s >= -1e-4f && t >= -1e-4f && u >= -1e-4f) best = Mathf.Max(best, s * a.y + t * b.y + u * c.y + o.y);
                }
                return best;
            }
        }
        static void FeetStep(TerrainOne t)
        {
            var far = t.Far.GetComponentsInChildren<MeshFilter>(true).Where(m => m.sharedMesh).ToArray(); ulong h = 1469598103934665603UL; int n = 0;
            foreach (var m in far) foreach (var q in m.sharedMesh.vertices) { n++; unchecked { foreach (float x in new[] { q.x, q.y, q.z }) h = (h ^ (uint)System.BitConverter.SingleToInt32Bits(x)) * 1099511628211UL; } }
            var b = new Bounds(far[0].sharedMesh.bounds.center, Vector3.zero); foreach (var m in far) b.Encapsulate(m.sharedMesh.bounds);
            Say($"  FAR LAND: {far.Length} tiles, {n} points, hash {h:X16}, from {b.min.x:0}, {b.min.z:0} to {b.max.x:0}, {b.max.z:0}; made in {t.Far.BuildMs:0} ms");
            var f = t.Gen.Valley.Forest; var w = Wake(t); var own = far.Select(m => new Sheet(m)).ToArray();
            var cw = Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(m => m.name.StartsWith("CW far land")); var sheet = cw && cw.sharedMesh ? new Sheet(cw) : null; Say($"  the Watcher's sheet: {(sheet != null ? cw.sharedMesh.triangles.Length / 3 + " faces" : "NOT THERE YET")}");
            if (sheet != null) { ulong hs = 1469598103934665603UL; var m = cw.sharedMesh; unchecked { foreach (var q in m.vertices) foreach (float x in new[] { q.x, q.y, q.z }) hs = (hs ^ (uint)System.BitConverter.SingleToInt32Bits(x)) * 1099511628211UL; foreach (int i in m.triangles) hs = (hs ^ (uint)i) * 1099511628211UL; } Say($"  SHEET: {m.vertexCount} points, {m.triangles.Length / 3} faces, hash {hs:X16}; the far land's middle {t.Far.Middle}"); }
            if (f == null) return;
            // twice: all that is drawn, then the game's own far land alone (what is left when the Watcher's sheet keeps out of it)
            foreach (bool alone in new[] { false, true }) foreach (float r in new[] { 200f, 400f, 800f })
            {
                var gap = new List<float>(); int close = 0, none = 0, bySheet = 0, air = 0, sunk = 0, half = 0; var near = new List<ForestTree>();
                for (int k = 0; k < 120; k++)
                {
                    float a = k * Mathf.PI / 60f; var c = w + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r; near.Clear(); f.Near(c.x, c.y, 8f, near); near.RemoveAll(q => q.Kind == ForestTreeKind.Fallen); if (near.Count == 0) continue;
                    var tr = near.OrderBy(q => (q.Pos - c).sqrMagnitude).First(); float x = tr.Pos.x, z = tr.Pos.y, land = t.Gen.Height(x, z), foot = t.ForestView.GroundY(x, z), end = foot - DeadForestView.RootM(foot, land, tr.ButtCm * 0.005f * SizeLook.Wood) - DeadForestView.FarRootM;
                    { var ch = t.Chunks; float cs = ch.CellsPerChunk * ch.Data.Cell; if (ch.Drawn(Mathf.FloorToInt((x - ch.Data.Origin.x) / cs), Mathf.FloorToInt((z - ch.Data.Origin.y) / cs))) { close++; continue; } } // the near ground itself is drawn there: the tree stands on it
                    float y1 = float.NegativeInfinity; foreach (var s in own) y1 = Mathf.Max(y1, s.Y(x, z)); float y2 = sheet != null && !alone ? sheet.Y(x, z) : float.NegativeInfinity, y = Mathf.Max(y1, y2);
                    if (float.IsNegativeInfinity(y)) { none++; continue; } if (y2 > y1) bySheet++; float g = foot - y; gap.Add(g); if (y < end) air++; if (g < -0.5f) sunk++; if (Mathf.Abs(g) > 1.5f) half++;
                }
                int all = gap.Count + none; if (all == 0) { Say($"  FEET {r:0} m: no trees there"); continue; } gap.Sort(); float P(float q) => gap.Count == 0 ? float.NaN : gap[Mathf.Clamp(Mathf.RoundToInt(q * (gap.Count - 1)), 0, gap.Count - 1)];
                Say($"  FEET {(alone ? "ALONE " : "")}{r:0} m: {all} trees; foot over the drawn ground, m: middle {P(0.5f):0.00}, lowest {P(0f):0.00}, highest {P(1f):0.00} (1 in 10 under {P(0.1f):0.00}, 1 in 10 over {P(0.9f):0.00}); {100f * air / all:0} % end in the air, {100f * sunk / all:0} % sunk over 0.5 m, {100f * half / all:0} % more than 1.5 m off; the coarse sheet is on top at {100f * bySheet / all:0} %; no drawn ground at {none}; {close} more stand on the near ground");
            }
        }
    }
}
