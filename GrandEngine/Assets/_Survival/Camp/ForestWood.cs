using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    // LAND-12K-1 stage 3: the dead forest's trees are real wood. Within realM of the player each drawn tree is planted as the axe's own
    // tree (WoodAxe.PlantAt: its cutting, falling, wood and fire as they are) and the drawn copy goes; past dropM an untouched one goes
    // back to being drawn. A burnt one near him only gets its body: it is no axe tree, as the crash's own charred stand. A tree with a swing in it stays; a felled one never comes back. Only what stands where: no wood rule is changed.
    public sealed class ForestWood : MonoBehaviour
    {
        public static ForestWood I { get; private set; }
        public float realM = 18f, dropM = 26f; public int plantsAFrame = 3;
        GE.Survival.One.OneRig one; GE.Survival.Snow.SnowRig told; TerrainOne T; WoodAxe axe; TerrainGen gen; int build = -1; float next;
        readonly Dictionary<Vector2Int, WoodAxe.Standing> real = new Dictionary<Vector2Int, WoodAxe.Standing>(); readonly Dictionary<Vector2Int, Transform> burnt = new Dictionary<Vector2Int, Transform>(); readonly HashSet<Vector2Int> felled = new HashSet<Vector2Int>();
        readonly List<Vector2Int> gone = new List<Vector2Int>(); readonly List<ForestTree> near = new List<ForestTree>();
        public int Real => real.Count; public int BurntNear => burnt.Count; public int Felled => felled.Count; public IEnumerable<WoodAxe.Standing> Standing => real.Values;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Hook() { DeadForest.Made -= Make; DeadForest.Made += Make; }
        static void Make() { if (!I && Application.isPlaying) I = new GameObject("Dead forest wood").AddComponent<ForestWood>(); }

        /// <summary>What this frame's planting and lifting took, ms (the gates read it)</summary>
        public float WorkMs { get; private set; }
        void Update() { long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Work(); WorkMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency; }
        void Work()
        {
            if (Time.time < next) return; next = Time.time + 0.1f;
            if (!T) T = FindAnyObjectByType<TerrainOne>(); if (!axe) axe = FindAnyObjectByType<WoodAxe>(); var view = DeadForestView.I;
            if (!T || !T.Ready || !axe || !view || view.Forest == null) return;
            // a new land or a restart: the axe has made its stand anew, so nothing planted here is left
            if (gen != T.Gen || build != axe.Builds) { foreach (var c in real.Keys) view.Hide(c, false); foreach (var c in felled) view.Hide(c, false); foreach (var kv in burnt) { view.Hide(kv.Key, false); if (kv.Value) Destroy(kv.Value.gameObject); } real.Clear(); felled.Clear(); burnt.Clear(); gen = T.Gen; build = axe.Builds; }
            if (!one) one = FindAnyObjectByType<GE.Survival.One.OneRig>(); if (one && one.Snow && one.Snow != told) { told = one.Snow; told.StandShelter = q => { var f = view ? view.Forest : null; return f != null ? DeadForest.FullShelter * f.Alive(q.x, q.z) : 0f; }; }
            var p = T.Player.transform.position; gone.Clear();
            foreach (var kv in real)
            {
                var s = kv.Value; if (s.Falling && s.Go) { var rt = s.Go.Find("root"); if (rt) rt.gameObject.SetActive(false); } // what is under the snow stays there: it does not swing up with the falling trunk
                if (!s.Go || !axe.Trees.Contains(s)) { felled.Add(kv.Key); gone.Add(kv.Key); continue; }
                if (s.Falling || s.Swings > 0 || (new Vector2(s.At.x - p.x, s.At.z - p.z)).sqrMagnitude < dropM * dropM || axe.Trees[0] == s) continue; // the first tree of the list marks the stand for others
                axe.Trees.Remove(s); Destroy(s.Go.gameObject); view.Hide(kv.Key, false); gone.Add(kv.Key);
            }
            foreach (var c in gone) real.Remove(c); gone.Clear();
            foreach (var kv in burnt) if (!kv.Value || (new Vector2(kv.Value.position.x - p.x, kv.Value.position.z - p.z)).sqrMagnitude > dropM * dropM) { if (kv.Value) Destroy(kv.Value.gameObject); view.Hide(kv.Key, false); gone.Add(kv.Key); }
            foreach (var c in gone) burnt.Remove(c);
            near.Clear(); view.Near(p.x, p.z, realM, near); int made = 0; var g = T.Ground;
            foreach (var t in near)
            {
                if (made >= plantsAFrame) break; if (real.ContainsKey(t.Cell) || burnt.ContainsKey(t.Cell) || felled.Contains(t.Cell) || !g.Contains(t.Pos.x, t.Pos.y)) continue;
                var at = new Vector3(t.Pos.x, view.GroundY(t.Pos.x, t.Pos.y) - 0.05f, t.Pos.y); var s = axe.PlantAt(at, t.ButtCm, t.TopCm, t.HeightM, t.Burnt ? "charred snag" : t.Kind == ForestTreeKind.Stump ? "dead stump" : "dead tree");
                view.Root(s.Go, at, t.ButtCm); s.Go.rotation = DeadForestView.Lean(t); foreach (var r in s.Go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = t.Burnt ? view.Charred : view.Bark;
                if (t.Burnt) { axe.Trees.Remove(s); burnt[t.Cell] = s.Go; s.Go = null; } else real[t.Cell] = s; view.Hide(t.Cell, true); made++;
            }
        }
        /// <summary>The gates: the lower rim points of the trunks standing here as the axe's own and as burnt bodies, in the world</summary>
        public void Ends(List<Vector3> into) { void One(Transform g) { if (!g) return; var r = g.Find("root"); if (!r) { into.Add(g.position + Vector3.up * 99f); return; } var v = r.GetComponent<MeshFilter>().sharedMesh.vertices; for (int i = 0; i < v.Length; i += 2) into.Add(r.TransformPoint(v[i])); } foreach (var s in real.Values) if (!s.Falling) One(s.Go); foreach (var b in burnt.Values) One(b); }
        void OnDestroy() { if (told) told.StandShelter = null; if (I == this) I = null; }
    }
}
