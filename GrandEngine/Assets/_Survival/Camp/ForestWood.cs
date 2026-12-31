using System.Collections.Generic;
using GE.Survival.Fire;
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

        // a fallen trunk near him is the game's own lying wood (the kind a felled stem is): the axe cuts it to lengths as any. Untouched and left behind it goes back to being drawn; touched, it is his and the forest has lost it
        sealed class Lying { public WoodPiece P; public Vector3 A; public float Kg, T; }
        readonly Dictionary<Vector2Int, Lying> lying = new Dictionary<Vector2Int, Lying>(); WoodFireRig fire, asksOf; WoodAsks asks; public int LyingNear => lying.Count;
        ForestLitter litter; public ForestLitter Litter => litter;
        WoodPiece Ask(in WoodAsk k) { if (asks == null || asksOf != fire) { var f = fire; asksOf = f; asks = new WoodAsks(() => f.W, f.PlaceAt, (p, settle) => f.Bodies?.Put(p, settle), f.PlacedAt, f.CaughtAfter); } return asks.Ask(k); }
        void LayNear(ForestTree t)
        {
            var d = DeadForestView.Tip(t) - t.Pos; var way = new Vector3(d.x, 0f, d.y).normalized; var mid = new Vector3(t.Pos.x, 0f, t.Pos.y) + way * (0.5f * t.HeightM); var p = Ask(WoodAsk.Lay("trunk", t.ButtCm, t.HeightM, mid, way, false)); if (p != null) { lying[t.Cell] = new Lying { P = p, A = p.A, Kg = p.Kg, T = Time.time }; if (store != null) KeptTrees.Fell(store, t.Cell, t.Pos, Now); } // tree.kept: while it lies here it is wood, and the save holds it as wood: the forest must not draw it too
        }
        void LiftFar(Vector3 p, DeadForestView view)
        {
            gone.Clear(); foreach (var kv in lying)
            {
                var l = kv.Value; if (Time.time - l.T < 6f) { l.A = l.P.A; l.Kg = l.P.Kg; } // it settles first
                bool there = fire.W.Pieces.Contains(l.P); if (!there || l.P.Held || l.P.AnyHot || l.P.Kg < l.Kg - 0.05f || (l.P.A - l.A).sqrMagnitude > 0.25f || axe.Progress.ContainsKey(l.P.Id)) { felled.Add(kv.Key); gone.Add(kv.Key); continue; }
                if ((new Vector2(l.P.Mid.x - p.x, l.P.Mid.z - p.z)).sqrMagnitude > dropM * dropM) { Ask(WoodAsk.Take(l.P)); view.Hide(kv.Key, false); if (store != null) KeptTrees.Forget(store, kv.Key); gone.Add(kv.Key); }
            }
            foreach (var c in gone) lying.Remove(c);
        }
        // ---- TREE-HARM-1 part 1 (tree.kept, off: store is null and nothing below runs): the felled and the notched trees in the world's kept store ----
        GE.Survival.Kept.KeptStore store; bool loaded, saidNoStore; GE.Survival.Core.GroundData savesOf; double Now => T && T.Ground != null ? T.Ground.PlayTime : 0.0;
        public int KeptBack { get; private set; } // the felled trees the last load gave back
        void Awake() { GE.Survival.Kept.KeptWorld.Loaded += OnLoaded; }
        void OnLoaded() => loaded = true; // the store's rows are another save's from here on: taken over at the next Work, when the ground is in too
        void OnSaving() { if (KeptTrees.On && store != null && !loaded && T && savesOf == T.Ground) Keep(); } // what happened since the last tenth of a second goes into this save
        void StoreNow()
        {
            store = KeptTrees.On ? GE.Survival.Kept.KeptWorld.For("seed " + T.Seed) : null;
            if (KeptTrees.On && store == null && !saidNoStore) { saidNoStore = true; Debug.LogWarning("TREE-HARM-1: tree.kept is on but kept.store is off: felled trees are NOT kept"); }
            if (store != null && savesOf != T.Ground) { if (savesOf != null) savesOf.Saving -= OnSaving; savesOf = T.Ground; if (savesOf != null) savesOf.Saving += OnSaving; }
        }
        void Keep()
        {
            foreach (var kv in real)
            {
                var s = kv.Value; var at = new Vector2(s.At.x, s.At.z);
                if (!s.Go || !axe.Trees.Contains(s)) { if (s.Falling) KeptTrees.Fell(store, kv.Key, at, Now); continue; } // taken away by a rule of the world, not felled: that rule does it again at every start
                if (s.Swings > 0) KeptTrees.Strokes(store, kv.Key, at, s.Swings, Mathf.Atan2(s.Face.x, s.Face.z) * Mathf.Rad2Deg, Now);
            }
        }
        // the rows are the truth now: what is felled in them is gone here, what is not stands again, and a planted tree has the strokes the save gives it
        void TakeOver(DeadForestView view)
        {
            loaded = false; foreach (var c in felled) view.Hide(c, false); felled.Clear(); foreach (var c in lying.Keys) view.Hide(c, false); lying.Clear(); // a load has taken all lying wood away and laid the save's own
            foreach (var kv in real) { axe.Trees.Remove(kv.Value); if (kv.Value.Go) Destroy(kv.Value.Go.gameObject); view.Hide(kv.Key, false); } real.Clear(); // planted again from the rows in the next tenths
            KeptTrees.Felled(store, DeadForest.CellM, felled); foreach (var c in felled) view.Hide(c, true); KeptBack = felled.Count;
        }
        void Notch(WoodAxe.Standing s, Vector2Int cell, Vector2 at)
        {
            int n = KeptTrees.StrokesIn(store, cell, at, out float deg); if (n <= 0) return;
            s.Swings = Mathf.Clamp(n, 0, Mathf.Max(0, s.Need - 1)); s.Face = Quaternion.Euler(0f, deg, 0f) * Vector3.forward; // saved in the middle of its fall: it stands, and one more stroke fells it
        }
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
            if (KeptTrees.On && view.Forest != T.Gen?.Valley?.Forest) return; // the drawn forest is still the old land's: what is hidden now it would forget
            StoreNow(); bool anew = gen != T.Gen || build != axe.Builds;
            // a new land or a restart: the axe has made its stand anew, so nothing planted here is left
            if (gen != T.Gen || build != axe.Builds) { foreach (var c in real.Keys) view.Hide(c, false); foreach (var c in felled) view.Hide(c, false); foreach (var kv in burnt) { view.Hide(kv.Key, false); if (kv.Value) Destroy(kv.Value.gameObject); } foreach (var c in lying.Keys) view.Hide(c, false); lying.Clear(); real.Clear(); felled.Clear(); burnt.Clear(); gen = T.Gen; build = axe.Builds; }
            if (store != null && anew && !loaded) KeptTrees.NewGame(store); if (store != null && loaded) TakeOver(view);
            if (!one) one = FindAnyObjectByType<GE.Survival.One.OneRig>(); if (one && one.Snow && one.Snow != told) { told = one.Snow; told.StandShelter = q => { var f = view ? view.Forest : null; return f != null ? f.K.FullShelter * f.Alive(q.x, q.z) : 0f; }; }
            if (!fire) fire = FindAnyObjectByType<WoodFireRig>(); if (!fire || fire.W == null) return;
            var p = T.Player.transform.position; litter ??= new ForestLitter(Ask); litter.Work(fire, T, view, p, felled); LiftFar(p, view); gone.Clear(); if (store != null) Keep();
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
                if (made >= plantsAFrame) break; if (real.ContainsKey(t.Cell) || burnt.ContainsKey(t.Cell) || felled.Contains(t.Cell) || lying.ContainsKey(t.Cell) || !g.Contains(t.Pos.x, t.Pos.y)) continue;
                if (t.Kind == ForestTreeKind.Fallen) { var tip = DeadForestView.Tip(t); if (!g.Contains(tip.x, tip.y)) continue; LayNear(t); view.Hide(t.Cell, true); made++; continue; }
                var at = new Vector3(t.Pos.x, view.GroundY(t.Pos.x, t.Pos.y) - 0.05f, t.Pos.y); var s = axe.PlantAt(at, t.ButtCm, t.TopCm, t.HeightM, t.Burnt ? "charred snag" : t.Kind == ForestTreeKind.Stump ? "dead stump" : "dead tree");
                view.Root(s.Go, at, t.ButtCm); view.Stubs(s.Go, t); s.Go.rotation = DeadForestView.Lean(t); foreach (var r in s.Go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = t.Burnt ? view.Charred : view.Bark; if (!t.Burnt) view.Tone(s.Go, t);
                if (t.Burnt) { axe.Trees.Remove(s); burnt[t.Cell] = s.Go; s.Go = null; } else { real[t.Cell] = s; if (store != null) Notch(s, t.Cell, t.Pos); } view.Hide(t.Cell, true); made++;
            }
        }
        /// <summary>The gates: the lower rim points of the trunks standing here as the axe's own and as burnt bodies, in the world</summary>
        public void Ends(List<Vector3> into) { void One(Transform g) { if (!g) return; var r = g.Find("root"); if (!r) { into.Add(g.position + Vector3.up * 99f); return; } var v = r.GetComponent<MeshFilter>().sharedMesh.vertices; for (int i = 0; i < DeadForestView.RootLow; i += 2) into.Add(r.TransformPoint(v[i])); } foreach (var s in real.Values) if (!s.Falling) One(s.Go); foreach (var b in burnt.Values) One(b); }
        void OnDestroy() { GE.Survival.Kept.KeptWorld.Loaded -= OnLoaded; if (savesOf != null) savesOf.Saving -= OnSaving; litter?.Drop(); if (told) told.StandShelter = null; if (I == this) I = null; }
    }
}
