using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // CORPSE-COUNT-1, addition (Lead 12-27): bodies stay till the night hauler takes them, so with their colliders OFF each must still be seen and be looted alone.
    // The pick: the body whose own box the view line meets first, else the nearest one in reach, out of a plain list (as the world's lying things are found). No collider.
    public static partial class CorpseCount
    {
        static Dead PickBody(Kind k, Vector3 eye, Vector3 dir, float reach)
        {
            Dead best = null; float bt = float.MaxValue; Dead near = null; float bn = reach * reach; var half = k.Body * 0.5f;
            foreach (var d in all)
            {
                float q = (d.At - eye).sqrMagnitude; if (q > (reach + 2f) * (reach + 2f)) continue; if (q < bn) { bn = q; near = d; }
                var inv = Quaternion.Inverse(d.M[0].rotation); if (new Bounds(Vector3.zero, half * 2f).IntersectRay(new Ray(inv * (eye - d.At), inv * dir), out float t) && t >= 0f && t <= reach && t < bt) { bt = t; best = d; }
            }
            return best ?? near;
        }
        // a body taken out of the drawn lists: only its own 32 m square is written again
        static void TakeOut(Kind k, Dead gone, bool list = true)
        {
            var key = new Vector2Int(Mathf.FloorToInt(gone.At.x / 32f), Mathf.FloorToInt(gone.At.z / 32f)); if (list) all.Remove(gone); var c = cells[key]; foreach (var l in c.m) l.Clear();
            foreach (var d in all) if (Mathf.FloorToInt(d.At.x / 32f) == key.x && Mathf.FloorToInt(d.At.z / 32f) == key.y) for (int i = 0; i < d.M.Length; i++) c.m[Kindof(i)].Add(d.M[i]);
        }
        static IEnumerator Loot(Kind k)
        {
            Physics.simulationMode = SimulationMode.Script; Clear(); Drop(k, 1600, true, 1600); Physics.SyncTransforms(); Settle(750); Freeze(k); Strip(); foreach (var d in all) d.Col.enabled = false; Instanced(k, false); Physics.SyncTransforms(); yield return null;
            // how many lie on another body: a frozen heap does not fall when the one under them is taken
            float Low(Dead d) { float y = float.MaxValue; for (int i = 0; i < 8; i++) y = Mathf.Min(y, d.M[0].MultiplyPoint3x4(Vector3.Scale(k.Body * 0.5f, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))).y); return y - ground; }
            int high = all.Count(d => Low(d) > 0.3f); Say($"LOOT {k.Name}: {high} of {all.Count} heaped bodies lie more than 0.3 m clear of the ground, on others (they would hang in the air if the ones under them were taken from a frozen heap)");
            var heap = all.Take(k.PileN).ToList(); var mid = Vector3.zero; foreach (var d in heap) mid += d.At / heap.Count; mid.y = ground; var stand = mid + Vector3.left * 2.5f; var eye = stand + Vector3.up * 1.6f;
            cam.transform.position = mid + new Vector3(-7f, 5f, -3f); cam.transform.LookAt(mid + Vector3.up * 0.8f); Shot($"loot_{k.Name}_before"); yield return null;
            int aimed = 0, taken = 0, wrong = 0; float pickMs = 0f, outMs = 0f, outWorst = 0f; int hits = Physics.OverlapSphere(mid + Vector3.up, 3f).Count(c => c.name.StartsWith("dead"));
            foreach (var want in heap.OrderByDescending(d => d.At.y).ToList())
            {   // he walks round (nothing stops him) and looks at the one he wants, from the top of the heap down
                bool got = false; for (int a = 0; a < 12 && !got; a++)
                {
                    var from = want.At + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 1.8f; from.y = ground + 1.6f; var w = Stopwatch.StartNew(); var p = PickBody(k, from, (want.At - from).normalized, 3f); pickMs = Mathf.Max(pickMs, (float)w.Elapsed.TotalMilliseconds); got = p == want; if (!got && a == 11) wrong++;
                }
                if (!got) continue; aimed++; var s = Stopwatch.StartNew(); TakeOut(k, want); float ms = (float)s.Elapsed.TotalMilliseconds; outMs += ms; outWorst = Mathf.Max(outWorst, ms); taken++; if (taken == heap.Count / 2) { yield return null; Shot($"loot_{k.Name}_half"); yield return null; } // a new frame: what was drawn for the picture before is still queued in its own
            }
            Say($"LOOT {k.Name}, colliders off ({hits} colliders of the dead found in the heap), batched, 1600 lying: {taken} of {heap.Count} bodies of one heap picked and taken one by one, {wrong} could not be aimed at; the pick at most {pickMs:0.000} ms, taking one out of the drawing {outMs / Mathf.Max(1, taken):0.000} ms (worst {outWorst:0.000}); {all.Count} still lie, {cells.Values.Sum(c => c.m[0].Count)} are drawn");
        }
    }
}
