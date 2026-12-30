using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // BENCH-WIDE-1 (the laptop's find, 30 Dec: seed 19 has no bench place, seed 2's bench stands half in the snow bank at the hull wall). The old search tries 120 spots 2 to 4 m from his place, gives up if
    // none fits, and reads the height at the spot's middle only. With the switch crash.bench_wide on, the old search still goes first and its place stays if it is level; else this one looks on every half
    // metre he can WALK to, out to crash.bench_wide_m and then crash.bench_far_m, a wall between or not, for a level place with room for the whole bench and for him in front. None is level: the most level one
    public sealed partial class CrashWatchRig
    {
        public static bool BenchWideOn;
        const float BenchHalfL = CraftSlice.BenchLongM * 0.5f, BenchHalfD = CraftSlice.BenchDeepM * 0.5f;
        float FootY(float x, float z) => Mathf.Max(StandY(x, z), G(x, z)); // the floor he stands on: the solid floor or the fine ground, the higher (as the bench's own height)

        /// <summary>How uneven the floor is under a bench here: highest less lowest of nine points (corners, sides, middle), m</summary>
        public float BenchUneven(Vector3 at, Vector3 face)
        {
            var f = Flat(face).normalized; if (f.sqrMagnitude < 0.5f) f = Vector3.forward; var s = new Vector3(f.z, 0f, -f.x); float lo = float.MaxValue, hi = float.MinValue;
            for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { var p = at + s * (a * BenchHalfL) + f * (b * BenchHalfD); if (!T.Ground.Contains(p.x, p.z)) return 99f; float y = FootY(p.x, p.z); lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); }
            return hi - lo;
        }
        // room for the whole bench: no part of the wreck and none of the world's own fixed things in its box (the lowest 20 cm are the floor's, judged above)
        bool BenchRoom(Vector3 at, Vector3 face)
        {
            var f = Flat(face).normalized; var s = new Vector3(f.z, 0f, -f.x); const float lift = 0.2f; float h = (CraftSlice.BenchTopM + 0.2f - lift) * 0.5f;
            foreach (var c in Physics.OverlapBox(at + Vector3.up * (lift + h), new Vector3(BenchHalfL, h, BenchHalfD), Quaternion.LookRotation(f), ~0, QueryTriggerInteraction.Ignore)) if (c && crashRoot && c.transform.IsChildOf(crashRoot) && !Fill(c)) return false;
            for (int a = -1; a <= 1; a++) { var p = at + s * (a * BenchHalfL * 0.6f); if (WorldThing(p.x, at.y, p.z, CraftSlice.BenchTopM)) return false; }
            return true;
        }

        // near, wayD: the old search's own two rules (clear of the fires, the pile and the axe; clear of his way out)
        bool WideBench(Vector3 body, System.Func<Vector3, bool> near, System.Func<Vector3, float> wayD, out Vector3 at, out Vector3 face, out bool roofed, out float uneven, out string note)
        {
            at = body; face = Vector3.forward; roofed = false; uneven = 99f; var sw = System.Diagnostics.Stopwatch.StartNew(); const float cell = 0.25f;
            float nearM = Mathf.Max(2f, S.benchWideM), farM = Mathf.Max(nearM, S.benchFarM), pad = farM + 2f; int n = Mathf.CeilToInt(2f * pad / cell) + 1; float x0 = body.x - pad, z0 = body.z - pad;
            // where he can walk to from his place, by his real body and his real step (WayOnFoot's own rule), in one flood; a cell is read only when the flood comes to it
            var state = new byte[n * n]; var hy = new float[n * n]; // 0 not read, 1 free, 2 closed, 3 reached
            void Read(int i, int j) { int k = j * n + i; if (state[k] != 0) return; float x = x0 + i * cell, z = z0 + j * cell; if (!T.Ground.Contains(x, z)) { state[k] = 2; return; } float y = StandY(x, z); hy[k] = y; state[k] = (byte)(BodyFree(x, y, z, 1.8f, BodyR, out _) && !WorldThing(x, y, z, 1.8f) ? 1 : 2); }
            int c0 = Mathf.RoundToInt(pad / cell), start = -1; float sd = 0.75f * 0.75f;
            for (int j = c0 - 3; j <= c0 + 3; j++) for (int i = c0 - 3; i <= c0 + 3; i++) { Read(i, j); int k = j * n + i; float dx = x0 + i * cell - body.x, dz = z0 + j * cell - body.z, d = dx * dx + dz * dz; if (state[k] == 1 && Mathf.Abs(hy[k] - body.y) < 0.5f && d <= sd) { sd = d; start = k; } }
            int reached = 0;
            if (start >= 0)
            {
                var q = new Queue<int>(); state[start] = 3; q.Enqueue(start);
                while (q.Count > 0)
                {
                    int k = q.Dequeue(), ki = k % n, kj = k / n; reached++;
                    for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                    {
                        if (di == 0 && dj == 0) continue; int ni = ki + di, nj = kj + dj; if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue; int m = nj * n + ni; Read(ni, nj);
                        if (state[m] != 1 || Mathf.Abs(hy[m] - hy[k]) > BodyStep) continue; if (di != 0 && dj != 0) { Read(ni, kj); Read(ki, nj); if ((state[kj * n + ni] & 1) == 0 || (state[nj * n + ki] & 1) == 0) continue; }
                        state[m] = 3; q.Enqueue(m);
                    }
                }
            }
            bool Reached(Vector3 p) { int i = Mathf.RoundToInt((p.x - x0) / cell), j = Mathf.RoundToInt((p.z - z0) / cell); return i >= 0 && j >= 0 && i < n && j < n && state[j * n + i] == 3; }
            var spots = new List<(float d, int i, int j)>();
            for (int j = 0; j < n; j += 2) for (int i = 0; i < n; i += 2) { if (state[j * n + i] != 3) continue; float d = new Vector2(x0 + i * cell - body.x, z0 + j * cell - body.z).magnitude; if (d >= 2f && d <= farM) spots.Add((d, i, j)); }
            spots.Sort((a, b) => a.d != b.d ? a.d.CompareTo(b.d) : a.j != b.j ? a.j.CompareTo(b.j) : a.i.CompareTo(b.i));
            int looked = 0, thing = 0, way = 0, room = 0, steep = 0; bool level = false, spare = false; float limit = Mathf.Max(0.02f, S.benchLevelM);
            foreach (var (d, i, j) in spots)
            {
                if (level && (roofed || d > nearM)) break; // near his place a roof is worth a longer look; past that the first level place is it
                var p = new Vector3(x0 + i * cell, hy[j * n + i], z0 + j * cell); looked++;
                if (near(p) || T.Gen.Info(p.x, p.z, 6f).WaterDist < 2f) { thing++; continue; }
                if (wayD(p) < 1.2f) { way++; continue; }
                bool sky = OpenSky(p.x, p.z); if (level && sky) continue; // only a roof would better the one found
                p.y = FootY(p.x, p.z); var to = Flat(body - p).normalized; bool any = false; float least = 99f;
                for (int k = 0; k < 8; k++)
                {   // it faces him if it can, else the way that has room for him in front
                    var f = Quaternion.Euler(0f, (k + 1) / 2 * (k % 2 == 0 ? -45f : 45f), 0f) * to; var front = p + f * 0.9f; if (!Reached(front) || Mathf.Abs(FootY(front.x, front.z) - p.y) > 0.25f || !BenchRoom(p, f)) continue;
                    any = true; float u = BenchUneven(p, f); least = Mathf.Min(least, u);
                    if (u <= limit) { at = p; face = f; roofed = !sky; uneven = u; level = true; break; }
                    if (!level && u < uneven) { at = p; face = f; roofed = !sky; uneven = u; spare = true; }
                }
                if (!any) room++; else if (least > limit) steep++;
            }
            note = $"BENCH-WIDE: {(level ? "a level place" : spare ? "NO LEVEL PLACE, the most level one" : "NO PLACE")} ({looked} of {spots.Count} places he can walk to within {farM:0} m looked at, {reached} squares walked{(start < 0 ? ", HIS OWN PLACE IS NOT FREE" : "")}; refused: by a fire, the pile, the axe or water {thing}, on his way out {way}, no room {room}, over {limit * 100f:0} cm uneven {steep}); {sw.Elapsed.TotalMilliseconds:0} ms";
            return level || spare;
        }
    }
}
