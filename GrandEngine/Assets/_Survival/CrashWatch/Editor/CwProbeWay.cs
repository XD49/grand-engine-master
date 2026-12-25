using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1: what stands between his hull place and the wood pile (the night of 12-25: the bot found no way and stuck 3.2 m short). -cw33 -cwSeed N.
    // Measured only, by the rig's own standing rule (a solid snow bank is ground, the steel floor is floor): the straight line every 0.25 m, the reach of the free ground about his
    // place by the rig's own way rule (0.25 m cells, a step of at most 0.3 m, a body 0.3 m wide), and two stills.
    public static partial class CwProbe
    {
        static bool Cw33 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw33") >= 0;
        static IEnumerator Run33()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { Say("the crash world did not come up"); Done(2); yield break; }
            { float t = Time.time; while (r.S.hullNight && !r.HullNightLaid && Time.time - t < 20f) yield return null; }
            { float t = Time.time; while (Time.time - t < 4f) yield return null; }
            Vector3 a = r.HullBodyAt, b = r.PileAt, f = r.HullFireAt; pre = $"way_seed{seed}_"; var root = r.CrashRoot;
            Say($"=== ONE-WORLD-1 his way from the hull place to the wood pile, seed {T.Seed} ===");
            Say($"  his place ({a.x:0.0}, {a.y:0.0}, {a.z:0.0}) in {r.HullPart}; the fire ({f.x:0.0}, {f.y:0.0}, {f.z:0.0}); the pile ({b.x:0.0}, {b.y:0.0}, {b.z:0.0}); straight {Flat(b - a).magnitude:0.0} m; the wake spot is {Flat(a - r.SpawnAt).magnitude:0.0} m from his place");
            string What(Vector3 p, float head, out bool blocked)
            {
                float bare = T.Gen.Height(p.x, p.z), y = r.StandY(p.x, p.z); blocked = !r.StandFree(p.x, y, p.z, head, out var c);
                return (y > bare + 0.05f ? $"he stands {y - bare:0.00} m over the bare ground (a bank or the steel floor); " : "") + (blocked ? $"IN HIS WAY: {c.name} ({c.GetType().Name}, under {(c.transform.parent ? c.transform.parent.name : "-")}; its top {c.bounds.max.y - y:0.00} m and its foot {c.bounds.min.y - y:0.00} m from his feet)" : "free");
            }
            float len = Flat(b - a).magnitude; string lastW = ""; float from = 0f; int blockedN = 0, steps = 0;
            for (float m = 0f; m <= len + 0.01f; m += 0.25f)
            {
                var p = Vector3.Lerp(a, b, m / len); string w = What(p, 1.8f, out bool bl); steps++; if (bl) blockedN++;
                float bare = T.Gen.Height(p.x, p.z), snow = r.GroundY(p.x, p.z);
                if (w != lastW) { if (lastW != "") Say($"    {from:0.00} to {m:0.00} m: {lastW}"); lastW = w; from = m; }
                if (Mathf.Abs(m - Mathf.Round(m)) < 0.01f) Say($"    at {m:0} m: bare ground {bare:0.00}, snow top {snow:0.00} ({snow - bare:0.00} m of snow)");
            }
            Say($"    {from:0.00} to {len:0.00} m: {lastW}");
            Say($"  the straight line: {blockedN} of {steps} points are taken by a part of the wreck for a standing body");
            // the free ground about his place, by the way rule's own test
            const float cell = 0.25f; int n = 96; float x0 = (a.x + b.x) * 0.5f - n * cell * 0.5f, z0 = (a.z + b.z) * 0.5f - n * cell * 0.5f; var free = new bool[n * n]; var hy = new float[n * n];
            for (int j = 0; j < n; j++) { for (int i = 0; i < n; i++) { float x = x0 + i * cell, z = z0 + j * cell; hy[j * n + i] = r.StandY(x, z); What(new Vector3(x, 0f, z), 1.8f, out bool bl); free[j * n + i] = !bl; } if (j % 8 == 0) yield return null; }
            int Cell(Vector3 p) { int best = -1; float bd = 0.75f * 0.75f; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { if (!free[j * n + i]) continue; float dx = x0 + i * cell - p.x, dz = z0 + j * cell - p.z, d = dx * dx + dz * dz; if (d < bd) { bd = d; best = j * n + i; } } return best; }
            int ca = Cell(a), cb2 = Cell(b);
            Say($"  a free cell within 0.75 m of his place: {(ca >= 0 ? "yes" : "NONE")}; of the pile: {(cb2 >= 0 ? "yes" : "NONE")}");
            if (ca >= 0)
            {
                foreach (float stepMax in new[] { 0.3f, 0.6f, 99f })
                {
                    var seen = new bool[n * n]; var q = new Queue<int>(); seen[ca] = true; q.Enqueue(ca); int reach = 0; float nearPile = 99f; bool edge = false;
                    while (q.Count > 0)
                    {
                        int k = q.Dequeue(); reach++; int ki = k % n, kj = k / n; if (ki == 0 || kj == 0 || ki == n - 1 || kj == n - 1) edge = true;
                        nearPile = Mathf.Min(nearPile, new Vector2(x0 + ki * cell - b.x, z0 + kj * cell - b.z).magnitude);
                        for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                        {
                            if (di == 0 && dj == 0) continue; int ni = ki + di, nj = kj + dj; if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue; int m2 = nj * n + ni;
                            if (seen[m2] || !free[m2] || Mathf.Abs(hy[m2] - hy[k]) > stepMax) continue; if (di != 0 && dj != 0 && (!free[kj * n + ni] || !free[nj * n + ki])) continue;
                            seen[m2] = true; q.Enqueue(m2);
                        }
                    }
                    Say($"  from his place, a step of at most {(stepMax > 9f ? "any height" : stepMax.ToString("0.0") + " m")} between 0.25 m cells: {reach} free cells reached ({reach * cell * cell:0.0} m2), the nearest to the pile {nearPile:0.00} m, the open ground beyond the 24 m square {(edge ? "REACHED" : "not reached: he is shut in")}");
                }
            }
            CrashWatchRig.ProbeClearAir = true; var mid = (a + b) * 0.5f;
            Shot("above", mid + Vector3.up * 16f + Vector3.forward * 0.5f, mid, $"from above: his hull place, the fire and the wood pile ({Flat(b - a).magnitude:0.0} m apart)"); yield return null; yield return null;
            var side = Vector3.Cross(Vector3.up, (b - a).normalized);
            Shot("from_the_pile", b + (b - a).normalized * 4f + side * 2f + Vector3.up * 1.8f, a + Vector3.up * 0.8f, "from beyond the wood pile, looking at his place in the hull"); yield return null; yield return null;
            Shot("from_his_place", a + Vector3.up * 1.6f, b + Vector3.up * 0.3f, "from his place at eye height, looking at the wood pile"); yield return null; yield return null;
            Say($"RESULT cw33 seed {T.Seed}: measured"); Done(0);
        }
    }
}
