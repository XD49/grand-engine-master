using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.Terrain
{
    // BIOME-1: a STAND-IN surface on the open water (the pond, the oxbows, the beaver pond): one flat sheet per body at its level,
    // and a strip along the river at its falling level (the ground hides it on the banks). Frozen-over water has none (the ice and its
    // snow are the ground).
    // a marked flat blue-grey so it reads as "water goes here, look not done". No collider: you wade to the bed under it.
    public static class WaterSurfaces
    {
        public static readonly Color StandIn = new Color(0.28f, 0.42f, 0.52f);
        // SHORE-2 (director's junction sketch 12-16): the river's surface follows its water (WaterLevel over the ground, step 1 m along
        // every wet line) instead of a strip per line at the line's level: the strips ended square where lines meet (straight edges,
        // dry wedges) and drew neither the rapids' sheet nor the narrowing. RiverStrip = the old strip (comparisons).
        public static bool RiverStrip = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-shoreBefore") >= 0;
        public static int LastRiverSmallPools { get; private set; }
        public static int LastRiverShoreSlivers { get; private set; } public static float LastRiverShoreSliverDeep { get; private set; }
        public static int LastRiverHoles { get; private set; } public static int LastRiverFloating { get; private set; }
        public static int LastRiverCells { get; private set; } public static float LastRiverMs { get; private set; }

        // LAND-KEEP-1: the sheets of the start before this one, on new objects with a new material
        public static int Put(List<(string name, Mesh mesh)> kept, Transform parent)
        {
            var mat = Look();
            foreach (var (name, mesh) in kept)
            {
                var go = new GameObject(name); go.transform.SetParent(parent, false); go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
            }
            return kept.Count;
        }
        public static List<(string name, Mesh mesh)> Sheets(Transform parent)
        {
            var l = new List<(string name, Mesh mesh)>();
            foreach (Transform c in parent) if (c.name == "Water (stand-in)" || c.name == "River (stand-in)") l.Add((c.name, c.GetComponent<MeshFilter>().sharedMesh));
            return l;
        }
        static Material Look()
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor", StandIn); mat.SetFloat("_Smoothness", 0.85f); mat.SetFloat("_Metallic", 0f); mat.SetFloat("_Cull", 0f); // both faces: the river strip's winding follows its line
            return mat;
        }

        // LAND-12K-1 cut 1: a sheet's numbers, made on any thread; only the mesh and its object need the main thread
        sealed class Sheet { public List<Vector3> V; public List<int> T; }

        // every sheet, made before this returns (the gates, a remade land, the editor)
        public static int Build(ValleyMap v, Transform parent, float step = 1f)
        {
            var mat = Look(); int made = 0;
            for (int k = 0; k < v.WaterBodies; k++) if (Hang(Still(v, k, step), "Water (stand-in)", "Water stand-in", parent, mat)) made++;
            if (v.RiverPoints > 1 && !RiverStrip) { if (Hang(River(v, step), "River (stand-in)", "River stand-in", parent, mat)) made++; }
            else if (v.RiverPoints > 1) { Strip(v, parent, mat); made++; }
            return made;
        }

        // the same sheets on other threads while the main one goes on with the start: the river by itself, the still waters by distance, the nearest first
        public static WaterLater Later(ValleyMap v, Vector2 near, float step = 1f)
        {
            int nb = v.WaterBodies; var w = new WaterLater { Valley = v, bodies = new Task<object>[nb], order = new int[nb] }; var far = new float[nb];
            for (int k = 0; k < nb; k++) { var b = v.WaterBox(k); w.order[k] = k; far[k] = (new Vector2(Mathf.Clamp(near.x, b.xMin, b.xMax), Mathf.Clamp(near.y, b.yMin, b.yMax)) - near).sqrMagnitude; }
            System.Array.Sort(far, w.order);
            if (v.RiverPoints > 1 && !RiverStrip) w.river = Task.Factory.StartNew<object>(() => River(v, step), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            var done = new TaskCompletionSource<object>[nb]; for (int k = 0; k < nb; k++) { done[k] = new TaskCompletionSource<object>(); w.bodies[k] = done[k].Task; }
            var order = w.order;
            Task.Factory.StartNew(() => { foreach (int k in order) try { done[k].SetResult(Still(v, k, step)); } catch (System.Exception e) { done[k].SetException(e); } }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            return w;
        }

        // the sheets still on their way
        public sealed class WaterLater
        {
            internal ValleyMap Valley; internal Task<object>[] bodies; internal Task<object> river; internal int[] order; Material mat; readonly Dictionary<int, GameObject> hung = new Dictionary<int, GameObject>(); readonly HashSet<int> seen = new HashSet<int>();
            public int Made { get; private set; }
            public bool Done => seen.Count == bodies.Length + 1;
            /// <summary>Hang the sheets that are ready, nearest first; at most `most` of them. True once all hang</summary>
            public bool Put(Transform parent, int most, bool wait = false)
            {
                if (!mat) mat = Look();
                for (int q = -1; q < order.Length && most > 0; q++)
                {
                    int k = q < 0 ? bodies.Length : order[q]; if (seen.Contains(k)) continue; var job = q < 0 ? river : bodies[k];
                    if (job == null) { if (Valley.RiverPoints > 1) { hung[k] = Strip(Valley, parent, mat); Made++; } seen.Add(k); continue; }
                    if (!wait && !job.IsCompleted) continue;
                    seen.Add(k); most--; Sheet s;
                    try { s = (Sheet)job.GetAwaiter().GetResult(); } catch (System.Exception e) { Debug.LogError($"WATER sheet {k} failed on its thread: {e}"); continue; }
                    var go = Hang(s, q < 0 ? "River (stand-in)" : "Water (stand-in)", q < 0 ? "River stand-in" : "Water stand-in", parent, mat); if (go) { hung[k] = go; Made++; }
                }
                return Done;
            }
            /// <summary>The hung sheets in Build's own order (the still waters, then the river)</summary>
            public List<(string name, Mesh mesh)> Sheets()
            {
                var l = new List<(string name, Mesh mesh)>(); for (int k = 0; k <= bodies.Length; k++) if (hung.TryGetValue(k, out var g) && g) l.Add((g.name, g.GetComponent<MeshFilter>().sharedMesh)); return l;
            }
        }

        static GameObject Hang(Sheet s, string name, string meshName, Transform parent, Material mat)
        {
            if (s == null || s.T.Count == 0) return null;
            var mesh = new Mesh { name = meshName, indexFormat = s.V.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(s.V); mesh.SetTriangles(s.T, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            var go = new GameObject(name); go.transform.SetParent(parent, false); go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        static Sheet Still(ValleyMap v, int k, float step)
        {
            // ICE-WET-1: a frozen body keeps its sheet just under the ice (its open mouths show water)
            var box = v.WaterBox(k); float own = v.WaterLevelOf(k), level = own - (v.WaterIceOf(k) ? 0.04f : 0f);
            int nx = Mathf.CeilToInt(box.width / step) + 1, nz = Mathf.CeilToInt(box.height / step) + 1;
            var wet = new bool[nx * nz];
            Parallel.For(0, nz, j =>
            {
                for (int i = 0; i < nx; i++)
                {
                    float x = box.x + i * step, z = box.y + j * step;
                    // only its open water (a mouth, a lead): the frozen part is drawn by the ground (ice, its snow)
                    wet[j * nx + i] = Mathf.Abs(v.WaterLevel(x, z, out float iceM, out _) - own) < 0.01f && iceM < GE.Survival.Core.GroundData.MinWalkIce;
                }
            });
            var vs = new List<Vector3>(); var tris = new List<int>(); var map = new int[nx * nz];
            for (int n = 0; n < map.Length; n++) map[n] = -1;
            int V(int i, int j)
            {
                int n = j * nx + i; if (map[n] >= 0) return map[n];
                map[n] = vs.Count; vs.Add(new Vector3(box.x + i * step, level + 0.02f, box.y + j * step)); return map[n];
            }
            for (int j = 0; j < nz - 1; j++) for (int i = 0; i < nx - 1; i++)
            {
                // a quad when any corner is wet (the sheet reaches a little past the shore; the bank hides its edge)
                if (!wet[j * nx + i] && !wet[j * nx + i + 1] && !wet[(j + 1) * nx + i] && !wet[(j + 1) * nx + i + 1]) continue;
                int a = V(i, j), b = V(i + 1, j), c = V(i, j + 1), d = V(i + 1, j + 1);
                tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
            }
            return new Sheet { V = vs, T = tris };
        }

        static GameObject Strip(ValleyMap v, Transform parent, Material mat)
        {
            var vs = new List<Vector3>(); var tris = new List<int>();
            for (int k = 0; k < v.RiverPoints; k++)
            {
                var p = v.RiverWorld(k); var d = v.RiverWorld(Mathf.Min(k + 1, v.RiverPoints - 1)) - v.RiverWorld(Mathf.Max(k - 1, 0));
                var side = new Vector2(-d.y, d.x).normalized * v.RiverHalfWidthAt(k); float y = v.RiverLevelAt(k) + (v.RiverFrozen ? -0.04f : 0.02f);
                vs.Add(new Vector3(p.x - side.x, y, p.y - side.y)); vs.Add(new Vector3(p.x + side.x, y, p.y + side.y));
                if (k > 0 && !v.RiverBreak(k - 1) && v.RiverWetAt(k - 1) && v.RiverWetAt(k)) { int a = 2 * k - 2; tris.Add(a); tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 2); tris.Add(a + 1); tris.Add(a + 3); }
            }
            return Hang(new Sheet { V = vs, T = tris }, "River (stand-in)", "River stand-in", parent, mat);
        }

        static Sheet River(ValleyMap v, float step)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            // the nodes within each wet point's reach (+3 m: the sheet reaches a little past the shore, the bank hides its edge)
            var set = new HashSet<long>();
            long Key(int i, int j) => ((long)i << 32) | (uint)j;
            for (int k = 0; k < v.RiverPoints; k++)
            {
                if (!v.RiverWetAt(k)) continue;
                var p = v.RiverWorld(k); float r = v.RiverWetReachAt(k) + 5f; int ri = Mathf.CeilToInt(r / step);
                int ci = Mathf.RoundToInt(p.x / step), cj = Mathf.RoundToInt(p.y / step);
                for (int dj = -ri; dj <= ri; dj++) for (int di = -ri; di <= ri; di++)
                    if ((di * di + dj * dj) * step * step <= r * r) set.Add(Key(ci + di, cj + dj));
            }
            var keys = new long[set.Count]; set.CopyTo(keys);
            var lvl = new float[keys.Length]; var wet = new bool[keys.Length]; var gnd = new float[keys.Length]; var openW = new bool[keys.Length];
            // a lake's or a pond's own water is drawn by its sheet above (the same level: the two would fight)
            int nb = v.WaterBodies; var bBox = new Rect[nb]; var bLvl = new float[nb]; for (int k = 0; k < nb; k++) { bBox[k] = v.WaterBox(k); bLvl[k] = v.WaterLevelOf(k); }
            Parallel.For(0, keys.Length, n =>
            {
                float x = (int)(keys[n] >> 32) * step, z = (int)(uint)(keys[n] & 0xffffffffL) * step;
                float l = v.WaterLevel(x, z, out float iceM, out _);
                gnd[n] = v.Height(x, z); wet[n] = l != GroundData.NoWater && l > gnd[n] + 0.005f;
                if (wet[n]) for (int k = 0; k < nb; k++) if (bBox[k].Contains(new Vector2(x, z)) && Mathf.Abs(l - bLvl[k]) < 0.01f) { wet[n] = false; break; }
                lvl[n] = l + (iceM > 0f ? -0.04f : 0.02f); openW[n] = wet[n] && iceM < GroundData.MinWalkIce;
            });
            var at = new Dictionary<long, int>(keys.Length); for (int n = 0; n < keys.Length; n++) at[keys[n]] = n;
            // past the shore the sheet runs on and dives under the bank: a dry node next to water takes its wet neighbours' level,
            // the ring past it DiveM lower (the drawn ground then cuts the sheet along the bank's own smooth line; a sheet ending at its
            // 1 m quads showed their steps wherever the drawn ground lay under the exact one)
            const float DiveM = 0.6f;
            var y = new float[keys.Length]; var ring = new byte[keys.Length];
            for (int n = 0; n < keys.Length; n++) y[n] = wet[n] ? lvl[n] : float.NaN;
            for (int pass = 1; pass <= 2; pass++)
            {
                var ny = (float[])y.Clone();
                for (int n = 0; n < keys.Length; n++)
                {
                    if (!float.IsNaN(y[n])) continue;
                    int i = (int)(keys[n] >> 32), j = (int)(uint)(keys[n] & 0xffffffffL); float s = 0f; int c = 0;
                    for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (at.TryGetValue(Key(i + di, j + dj), out int q) && !float.IsNaN(y[q]) && ring[q] == pass - 1) { s += y[q]; c++; }
                    // never over its own dry ground (a neighbour's higher level, up a slope or by tapered water, left the edge floating)
                    if (c > 0) { ny[n] = Mathf.Min(s / c - (pass == 2 ? DiveM : 0f), gnd[n] - (pass == 2 ? DiveM : 0.05f)); ring[n] = (byte)pass; }
                }
                y = ny;
            }
            var vs = new List<Vector3>(); var tris = new List<int>(); var vi = new int[keys.Length]; for (int n = 0; n < vi.Length; n++) vi[n] = -1;
            int V(int n) { if (vi[n] < 0) { vi[n] = vs.Count; int i = (int)(keys[n] >> 32), j = (int)(uint)(keys[n] & 0xffffffffL); vs.Add(new Vector3(i * step, y[n], j * step)); } return vi[n]; }
            int cells = 0;
            for (int n = 0; n < keys.Length; n++)
            {
                int i = (int)(keys[n] >> 32), j = (int)(uint)(keys[n] & 0xffffffffL);
                if (!at.TryGetValue(Key(i + 1, j), out int b) || !at.TryGetValue(Key(i, j + 1), out int c) || !at.TryGetValue(Key(i + 1, j + 1), out int d)) continue;
                if (ring[n] == 2 && ring[b] == 2 && ring[c] == 2 && ring[d] == 2) continue;
                if (float.IsNaN(y[n]) || float.IsNaN(y[b]) || float.IsNaN(y[c]) || float.IsNaN(y[d])) continue;
                int va = V(n), vb = V(b), vc = V(c), vd = V(d); cells++;
                tris.Add(va); tris.Add(vc); tris.Add(vb); tris.Add(vb); tris.Add(vc); tris.Add(vd);
            }
            LastRiverCells = cells; LastRiverMs = (float)sw.Elapsed.TotalMilliseconds;
            // the gate's checks: a wet node with no drawn cell round it (a hole: a gap between the sheet and the bank), and a sheet
            // vertex past the shore standing over its dry ground (a floating edge)
            int holes = 0, floating = 0; float worstFloat = 0f;
            for (int n = 0; n < keys.Length; n++)
            {
                if (vi[n] < 0) { if (wet[n]) { holes++; if (holes <= 3) Debug.Log($"WATER hole at ({(int)(keys[n] >> 32) * step:0},{(int)(uint)(keys[n] & 0xffffffffL) * step:0}): level {lvl[n]:0.00} ground {gnd[n]:0.00}"); } continue; }
                if (wet[n]) continue;
                float over = y[n] - gnd[n];
                if (over > 0.05f) { floating++; worstFloat = Mathf.Max(worstFloat, over); }
            }
            LastRiverHoles = holes; LastRiverFloating = floating;
            // SHORE-3b gate: open pools under 4 m across with ice beside them (the patch's box under 4 m both ways: a pool you fall into whole;
            // a narrow creek's open reach is under 4 m wide but runs on)
            int small = 0, shore = 0; float shoreDeep = 0f; var seen = new bool[keys.Length]; var stack = new Stack<int>();
            for (int n0 = 0; n0 < keys.Length; n0++)
            {
                if (!openW[n0] || seen[n0]) continue;
                int cnt = 0, i0 = int.MaxValue, i1 = int.MinValue, j0 = int.MaxValue, j1 = int.MinValue; bool iceBy = false, dryBy = false; float deep = 0f; seen[n0] = true; stack.Push(n0);
                while (stack.Count > 0)
                {
                    int n = stack.Pop(); cnt++; int i = (int)(keys[n] >> 32), j = (int)(uint)(keys[n] & 0xffffffffL);
                    deep = Mathf.Max(deep, lvl[n] - gnd[n]); i0 = Mathf.Min(i0, i); i1 = Mathf.Max(i1, i); j0 = Mathf.Min(j0, j); j1 = Mathf.Max(j1, j);
                    for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                    {
                        if (di == 0 && dj == 0 || !at.TryGetValue(Key(i + di, j + dj), out int q)) continue;
                        if (openW[q]) { if (!seen[q]) { seen[q] = true; stack.Push(q); } } else if (wet[q]) iceBy = true; else dryBy = true;
                    }
                }
                if (!iceBy || (i1 - i0 + 1) * step >= 4f || (j1 - j0 + 1) * step >= 4f) continue;
                if (dryBy) { shore++; shoreDeep = Mathf.Max(shoreDeep, deep); continue; }
                { small++; if (small <= 3) Debug.Log($"WATER small open pool in the ice at ({i0 * step:0},{j0 * step:0}): {cnt} nodes, {(i1 - i0 + 1) * step:0} x {(j1 - j0 + 1) * step:0} m"); }
            }
            LastRiverSmallPools = small; LastRiverShoreSlivers = shore; LastRiverShoreSliverDeep = shoreDeep;
            Debug.Log($"WATER river surface from the field: {keys.Length} nodes sampled, {cells} cells drawn, {LastRiverMs:0} ms; open pools in the ice under 4 m {LastRiverSmallPools} (8-way, ice all round; slivers under 4 m where a seam meets the bank {LastRiverShoreSlivers}, deepest {LastRiverShoreSliverDeep:0.00} m); wet nodes not drawn {holes}; edge vertices over dry ground by 5 cm+ {floating} (worst {worstFloat:0.00} m)");
            return new Sheet { V = vs, T = tris };
        }
    }
}
