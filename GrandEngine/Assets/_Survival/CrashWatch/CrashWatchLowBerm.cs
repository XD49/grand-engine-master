using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // LOW-BERM-1 (the director 12-30: the banks block the already small hull). With crash.low_berm on, every bank of snow and torn earth is lower, and none stands near a hull.
    // One rule for both wrecks: the height times crash.low_berm_share, and nothing of it within crash.low_berm_clear_m of a hull.
    // Today's wreck: Art's banks are bent, drawn and solid shape by the same sum. The rebuild: the ground's own berm (CrashBerm) gets the lower crest and stands that much further out: ahead of the hull, and to both sides of the track.
    public static class LowBerm
    {
        public static bool On; public static float Share = 0.5f, AheadShare = 0.15f, ClearM = 2.5f, EaseM = 2.5f, RockM = 10f;
        public static void ReadSheet() { Share = CrashWatchSheet.Early("crash.low_berm_share", Share); AheadShare = CrashWatchSheet.Early("crash.low_berm_ahead_share", AheadShare); ClearM = CrashWatchSheet.Early("crash.low_berm_clear_m", ClearM); EaseM = CrashWatchSheet.Early("crash.low_berm_ease_m", EaseM); RockM = CrashWatchSheet.Early("crash.low_berm_rock_m", RockM); }
        /// <summary>how far ahead of a hull its own bank's crest lies, m</summary>
        public static float AheadM => 1.5f + (On ? ClearM : 0f);
        /// <summary>how much further out from the track a side bank's crest lies, m</summary>
        public static float AsideM => On ? ClearM : 0f;
        public static float High(float m) => On ? m * Share : m;
        /// <summary>the crest of a bank ahead of a hull. Its row (2.0 m) is not what stands today: the hull's bed cuts it down to 0.37 to 0.70 m. Moved out of the bed it stands whole, so it has a share of its own.</summary>
        public static float HighAhead(float m) => On ? m * AheadShare : m;
        public static string Key => On ? $"/low berm {Share}/{AheadShare}/{ClearM}" : "";
    }
    public sealed partial class CrashWatchRig
    {
        readonly List<Vector2[]> lowHulls = new List<Vector2[]>(); public string LowBermNote { get; private set; } = "";
        /// <summary>the hulls' outlines from above, as they stand now: each hull's own skin</summary>
        void LowBermHulls(bool asked = false)
        {
            lowHulls.Clear(); if (!LowBerm.On && !asked || !crashRoot) return; LowBerm.ReadSheet();
            foreach (var mf in crashRoot.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.name != "HULL_Mid" && mf.name != "HULL_Nose" && mf.name != "HULL_Tail" || !mf.sharedMesh || !mf.sharedMesh.isReadable) continue;
                var p = new List<Vector2>(); foreach (var v in mf.sharedMesh.vertices) { var w = mf.transform.TransformPoint(v); p.Add(new Vector2(w.x, w.z)); } lowHulls.Add(Outline(p));
            }
            LowBermNote = $"banks at {LowBerm.Share:0.00} of their height, none within {LowBerm.ClearM:0.0} m of {lowHulls.Count} hulls, full again {LowBerm.EaseM:0.0} m further";
        }
        // the spread of lone boulders and edge rocks (Items) asks the ground only, never the wreck: with the high bank gone a boulder of 5 m stood against the wake hull (seed 1).
        // With crash.low_berm on, none whose middle lies within crash.low_berm_rock_m of a hull stands. Looked at only when a new cell of things has come up
        public int HullRocksOff { get; private set; } int hullRockCells = -1; Transform hullRockRoot; readonly List<GE.Survival.Items.ItemThing> hullRockList = new List<GE.Survival.Items.ItemThing>();
        void HullRocksTick()
        {
            if (!LowBerm.On || !CrashLaid || !crashRoot || Time.frameCount % 5 != 0) return; if (hullRockRoot != crashRoot) { hullRockRoot = crashRoot; hullRockCells = -1; LowBermHulls(); /* the rebuild's hulls, and a crash laid anew */ } if (!mazeItems) mazeItems = FindAnyObjectByType<GE.Survival.Items.ItemsRig>(); if (!mazeItems || mazeItems.CellsBuilt == hullRockCells) return; hullRockCells = mazeItems.CellsBuilt;
            mazeItems.GetComponentsInChildren(false, hullRockList);
            foreach (var t in hullRockList)
            {
                if (!t || !GE.Survival.Items.ItemShapes.IsRock(t.Id)) continue; var q = new Vector2(t.transform.position.x, t.transform.position.z); float d = 1e9f; foreach (var h in lowHulls) d = Mathf.Min(d, OutlineDist(h, q)); if (d > LowBerm.RockM) continue;
                foreach (var c in t.GetComponentsInChildren<Collider>(true)) { one.Snow.ExtraWalls.Remove(c); one.Snow.ExtraShare.Remove(c); }
                t.gameObject.SetActive(false); HullRocksOff++; Debug.Log($"CW low berm: a {t.Id} at ({q.x:0.0}, {q.y:0.0}) is taken out, {d:0.0} m from a hull (crash.low_berm_rock_m {LowBerm.RockM:0.#})");
            }
        }
        /// <summary>a bank's corner: its height over the ground as Art made it, and what is left of it here. Under the ground it stays as it is</summary>
        float LowBermUp(Vector3 w, float up)
        {
            if (lowHulls.Count == 0 || up <= -0.1f) return up; float d = 1e9f; var q = new Vector2(w.x, w.z); foreach (var h in lowHulls) d = Mathf.Min(d, OutlineDist(h, q));
            float k = Mathf.SmoothStep(0f, 1f, (d - LowBerm.ClearM) / Mathf.Max(0.1f, LowBerm.EaseM)); return Mathf.Lerp(-0.15f, up > 0f ? up * LowBerm.Share : up, k);
        }
        /// <summary>how far a place lies from the nearest hull's outline as seen from above, m (0 inside)</summary>
        public float HullDist(Vector3 w) { if (lowHulls.Count == 0) LowBermHulls(true); float d = 1e9f; foreach (var h in lowHulls) d = Mathf.Min(d, OutlineDist(h, new Vector2(w.x, w.z))); return d; }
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
