using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // LOW-BERM-1 (the director 12-30: the banks block the already small hull). With crash.low_berm on, every bank of snow and torn earth is lower, and none stands near a hull.
    // One rule for both wrecks: the height times crash.low_berm_share, and nothing of it within crash.low_berm_clear_m of a hull.
    // Today's wreck: Art's banks are bent, drawn and solid shape by the same sum. The rebuild: the ground's own berm (CrashBerm) gets the lower crest and stands that much further ahead of the hull.
    public static class LowBerm
    {
        public static bool On; public static float Share = 0.5f, ClearM = 2.5f, EaseM = 2.5f;
        public static void ReadSheet() { Share = CrashWatchSheet.Early("crash.low_berm_share", Share); ClearM = CrashWatchSheet.Early("crash.low_berm_clear_m", ClearM); EaseM = CrashWatchSheet.Early("crash.low_berm_ease_m", EaseM); }
        /// <summary>how far ahead of a hull its own bank's crest lies, m</summary>
        public static float AheadM => 1.5f + (On ? ClearM : 0f);
        public static float High(float m) => On ? m * Share : m;
        public static string Key => On ? $"/low berm {Share}/{ClearM}" : "";
    }
    public sealed partial class CrashWatchRig
    {
        readonly List<Vector2[]> lowHulls = new List<Vector2[]>(); public string LowBermNote { get; private set; } = "";
        /// <summary>the hulls' outlines from above, as they stand now: each hull's own skin</summary>
        void LowBermHulls()
        {
            lowHulls.Clear(); if (!LowBerm.On || !crashRoot) return; LowBerm.ReadSheet();
            foreach (var mf in crashRoot.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.name != "HULL_Mid" && mf.name != "HULL_Nose" && mf.name != "HULL_Tail" || !mf.sharedMesh || !mf.sharedMesh.isReadable) continue;
                var p = new List<Vector2>(); foreach (var v in mf.sharedMesh.vertices) { var w = mf.transform.TransformPoint(v); p.Add(new Vector2(w.x, w.z)); } lowHulls.Add(Outline(p));
            }
            LowBermNote = $"banks at {LowBerm.Share:0.00} of their height, none within {LowBerm.ClearM:0.0} m of {lowHulls.Count} hulls, full again {LowBerm.EaseM:0.0} m further";
        }
        /// <summary>a bank's corner: its height over the ground as Art made it, and what is left of it here. Under the ground it stays as it is</summary>
        float LowBermUp(Vector3 w, float up)
        {
            if (lowHulls.Count == 0 || up <= -0.1f) return up; float d = 1e9f; var q = new Vector2(w.x, w.z); foreach (var h in lowHulls) d = Mathf.Min(d, OutlineDist(h, q));
            float k = Mathf.SmoothStep(0f, 1f, (d - LowBerm.ClearM) / Mathf.Max(0.1f, LowBerm.EaseM)); return Mathf.Lerp(-0.15f, up > 0f ? up * LowBerm.Share : up, k);
        }
        static float OutlineDist(Vector2[] h, Vector2 q)
        {
            bool inside = true; float d = 1e9f; for (int i = 0; i < h.Length; i++) { Vector2 a = h[i], b = h[(i + 1) % h.Length], e = b - a, r = q - a; if (e.x * r.y - e.y * r.x < 0f) inside = false; d = Mathf.Min(d, (r - e * Mathf.Clamp01(Vector2.Dot(r, e) / Mathf.Max(1e-6f, e.sqrMagnitude))).magnitude); }
            return inside ? 0f : d;
        }
        static Vector2[] Outline(List<Vector2> p) // the convex outline, turning left
        {
            p.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y)); var h = new List<Vector2>();
            for (int pass = 0; pass < 2; pass++) { int from = h.Count; for (int i = 0; i < p.Count; i++) { var q = p[pass == 0 ? i : p.Count - 1 - i]; while (h.Count >= from + 2) { Vector2 a = h[h.Count - 2], b = h[h.Count - 1]; if ((b.x - a.x) * (q.y - a.y) - (b.y - a.y) * (q.x - a.x) > 0f) break; h.RemoveAt(h.Count - 1); } h.Add(q); } h.RemoveAt(h.Count - 1); }
            return h.ToArray();
        }
    }
}
