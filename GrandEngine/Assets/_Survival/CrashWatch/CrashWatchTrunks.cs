using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // TRUNKS-BLOCK-1 (crash.trunks_block, OFF; the Lead 1 January). With crash.real_logs on, a trunk of the wreck is a still shape far from him and a real log near him. The machines' rules saw only the
    // still shape: where the map was read while the trunk was a real log, a machine walked through a log he sees. On: every trunk of the wreck he has not touched is closed ground on the map, a wall to a
    // machine's body and in the way of a bite, by ONE rule: the line and thickness of its still shape, whichever of the two it is now. So the change between the two changes nothing for them. Once he has
    // cut or moved it (CrashLogs says it is his) its old cells are read again, only those. His own wood does not stop them, as before. Without crash.real_logs no trunk ever changes: nothing here runs.
    public sealed partial class CrashWatchPatrol
    {
        public static bool TrunksBlock;
        sealed class Trunk { public CrashLogs.Log L; public Collider C; public Vector3 P, Q; public float R; public Bounds Box; public bool His; } // P, Q: the middles of the capsule's two round ends
        readonly List<Trunk> trunks = new List<Trunk>(); readonly HashSet<Collider> trunkCols = new HashSet<Collider>(); CrashLogs trunksOf; int trunksSeen;
        /// <summary>gates: the wreck's trunks under the one rule; those without a still shape, left to the old way; how often one became his and its cells were read again, and ms of the last time</summary>
        public int TrunksRuled => trunks.Count; public int TrunksPlain { get; private set; } public int TrunkReads { get; private set; } public double TrunkReadMs { get; private set; }

        /// <summary>The wreck's trunks as they are now. True if there are any under the rule</summary>
        bool TrunksNow()
        {
            var logs = TrunksBlock && r ? r.LogsNow : null; if (!logs) { if (trunksOf || trunks.Count > 0) { trunks.Clear(); trunkCols.Clear(); trunksOf = null; trunksSeen = 0; TrunksPlain = 0; } return false; }
            if (logs == trunksOf && logs.Logs.Count == trunksSeen) return trunks.Count > 0;
            var his = new HashSet<Vector3>(); foreach (var t in trunks) if (t.His) his.Add(t.L.A); // what the map was read with: the tick below reads again where that is no longer so
            trunks.Clear(); trunkCols.Clear(); trunksOf = logs; trunksSeen = logs.Logs.Count; TrunksPlain = 0; var caps = r.CrashRoot.GetComponentsInChildren<CapsuleCollider>(true);
            foreach (var l in logs.Logs)
            {
                CapsuleCollider c = null; foreach (var q in caps) if (!trunkCols.Contains(q) && (q.transform.position - l.A).sqrMagnitude < 1e-6f) { c = q; break; } if (!c) { TrunksPlain++; continue; }
                var up = c.transform.up; var mid = c.transform.TransformPoint(c.center); float half = Mathf.Max(0f, c.height * 0.5f - c.radius); var t = new Trunk { L = l, C = c, P = mid - up * half, Q = mid + up * half, R = c.radius, His = his.Contains(l.A) };
                t.Box = new Bounds(t.P, Vector3.zero); t.Box.Encapsulate(t.Q); t.Box.Expand(2f * t.R); trunks.Add(t); trunkCols.Add(c);
            }
            Debug.Log($"CW trunks: {trunks.Count} trunks of the wreck are closed ground to the machines until he cuts or moves them{(TrunksPlain > 0 ? $"; {TrunksPlain} have no still shape and stay as before" : "")}"); return trunks.Count > 0;
        }
        bool IsTrunk(Collider c) => trunks.Count > 0 && trunkCols.Contains(c);

        /// <summary>each frame: one that became his, or is the wreck's again after a load, has the cells round it read again</summary>
        void TrunksTick()
        {
            if (!TrunksNow() || !Swarm) return;
            foreach (var t in trunks)
            {
                if (t.His == t.L.His) continue; t.His = t.L.His; var w = System.Diagnostics.Stopwatch.StartNew(); Physics.SyncTransforms(); float m = Swarm.settings.flowCellM * 0.5f + BodyRoundM + 0.05f;
                Swarm.ReadGround(new Vector2(t.Box.min.x - m, t.Box.min.z - m), new Vector2(t.Box.max.x + m, t.Box.max.z + m), out int opened, out int shut); TrunkReads++; TrunkReadMs = w.Elapsed.TotalMilliseconds;
                Debug.Log($"CW trunks: a '{t.L.Name}' at ({t.L.A.x:0.0}, {t.L.A.z:0.0}) is {(t.His ? "his now" : "the wreck's again")}: {opened} cells opened, {shut} closed, {TrunkReadMs:0.0} ms");
            }
        }

        /// <summary>does an untouched trunk reach nearer than round to the line a b (a machine's body, or the way of a bite)</summary>
        bool TrunkNear(Vector3 a, Vector3 b, float round)
        {
            foreach (var t in trunks)
            {
                if (t.L.His) continue; float w = round + 0.01f; if (Mathf.Max(a.x, b.x) + w < t.Box.min.x || Mathf.Min(a.x, b.x) - w > t.Box.max.x || Mathf.Max(a.z, b.z) + w < t.Box.min.z || Mathf.Min(a.z, b.z) - w > t.Box.max.z) continue;
                if (LinesApart(a, b, t.P, t.Q) < round + t.R) return true;
            }
            return false;
        }
        /// <summary>does an untouched trunk reach into this upright box</summary>
        bool TrunkInBox(Vector3 mid, Vector3 half)
        {
            foreach (var t in trunks)
            {
                if (t.L.His || Mathf.Abs(mid.x - t.Box.center.x) > half.x + t.Box.extents.x || Mathf.Abs(mid.z - t.Box.center.z) > half.z + t.Box.extents.z || Mathf.Abs(mid.y - t.Box.center.y) > half.y + t.Box.extents.y) continue;
                float Out(float k) { var d = Vector3.Lerp(t.P, t.Q, k) - mid; d = new Vector3(Mathf.Max(0f, Mathf.Abs(d.x) - half.x), Mathf.Max(0f, Mathf.Abs(d.y) - half.y), Mathf.Max(0f, Mathf.Abs(d.z) - half.z)); return d.sqrMagnitude; }
                float lo = 0f, hi = 1f; for (int i = 0; i < 24; i++) { float k0 = lo + (hi - lo) / 3f, k1 = hi - (hi - lo) / 3f; if (Out(k0) <= Out(k1)) hi = k1; else lo = k0; } // how far a point of the line is from the box has one lowest stretch
                if (Out((lo + hi) * 0.5f) < t.R * t.R) return true;
            }
            return false;
        }
        /// <summary>how near two lines with ends come to each other</summary>
        public static float LinesApart(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2)
        {
            Vector3 d1 = q1 - p1, d2 = q2 - p2, s0 = p1 - p2; float a = d1.sqrMagnitude, e = d2.sqrMagnitude, f = Vector3.Dot(d2, s0), s, t;
            if (a < 1e-9f && e < 1e-9f) return s0.magnitude;
            if (a < 1e-9f) { s = 0f; t = Mathf.Clamp01(f / e); }
            else
            {
                float c = Vector3.Dot(d1, s0);
                if (e < 1e-9f) { t = 0f; s = Mathf.Clamp01(-c / a); }
                else
                {
                    float b = Vector3.Dot(d1, d2), n = a * e - b * b; s = n > 1e-9f ? Mathf.Clamp01((b * f - c * e) / n) : 0f; t = (b * s + f) / e;
                    if (t < 0f) { t = 0f; s = Mathf.Clamp01(-c / a); } else if (t > 1f) { t = 1f; s = Mathf.Clamp01((b - c) / a); }
                }
            }
            return (p1 + d1 * s - p2 - d2 * t).magnitude;
        }
    }
}
