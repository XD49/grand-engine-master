using System.Collections.Generic;
using GE.Survival.Core;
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
            var d = DeadForestView.Tip(t) - t.Pos; var way = new Vector3(d.x, 0f, d.y).normalized; var mid = new Vector3(t.Pos.x, 0f, t.Pos.y) + way * (0.5f * t.HeightM); var p = Ask(WoodAsk.Lay("trunk", t.ButtCm, t.HeightM, mid, way, false)); if (p != null) lying[t.Cell] = new Lying { P = p, A = p.A, Kg = p.Kg, T = Time.time };
        }
        void LiftFar(Vector3 p, DeadForestView view)
        {
            gone.Clear(); foreach (var kv in lying)
            {
                var l = kv.Value; if (Time.time - l.T < 6f) { l.A = l.P.A; l.Kg = l.P.Kg; } // it settles first
                bool there = fire.W.Pieces.Contains(l.P); if (!there || l.P.Held || l.P.AnyHot || l.P.Kg < l.Kg - 0.05f || (l.P.A - l.A).sqrMagnitude > 0.25f || axe.Progress.ContainsKey(l.P.Id)) { felled.Add(kv.Key); gone.Add(kv.Key); continue; }
                if ((new Vector2(l.P.Mid.x - p.x, l.P.Mid.z - p.z)).sqrMagnitude > dropM * dropM) { Ask(WoodAsk.Take(l.P)); view.Hide(kv.Key, false); gone.Add(kv.Key); }
            }
            foreach (var c in gone) lying.Remove(c);
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Hook() { DeadForest.Made -= Make; DeadForest.Made += Make; }
        static void Make() { if (!I && Application.isPlaying) I = new GameObject("Dead forest wood").AddComponent<ForestWood>(); }

        /// <summary>What this frame's planting and lifting took, ms (the gates read it)</summary>
        public float WorkMs { get; private set; }
        // JOINT-16 (the Lead 1 Jan): the trees he felled are WORLD state in the save (Core/SaveParts.cs, switch save.carried; off: not one
        // byte, a load as today). Block "felled": the felled cells. A load puts them back before the forest plants again (after a new
        // land's or a restart's clearing, in the next Work), so a cut tree never stands up inside his block or wall. A save without the
        // block leaves the forest as it stands. The cells are the forest's own lasting ids: one list for the world, whoever felled them.
        HashSet<Vector2Int> loadedFelled;
        void Awake()
        {
            SaveParts.Add(SaveParts.World, "felled", w => { w.Write(1); w.Write(felled.Count); foreach (var c in felled) { w.Write(c.x); w.Write(c.y); } }, r =>
            {
                int version = r.ReadInt32(); if (version != 1) throw new System.IO.InvalidDataException($"the felled trees' block is version {version}, this build reads 1");
                int n = r.ReadInt32(); var s = new HashSet<Vector2Int>(); for (int i = 0; i < n; i++) s.Add(new Vector2Int(r.ReadInt32(), r.ReadInt32())); loadedFelled = s; next = 0f;
            });
        }
        // the save's felled cells become the forest's: a tree felled since the save stands again, a tree felled in it is taken away
        void PutFelled(DeadForestView view)
        {
            var s = loadedFelled; loadedFelled = null;
            foreach (var c in felled) if (!s.Contains(c)) view.Hide(c, false);
            felled.Clear();
            foreach (var c in s) { if (real.TryGetValue(c, out var st)) { axe.Trees.Remove(st); if (st.Go) Destroy(st.Go.gameObject); real.Remove(c); } felled.Add(c); view.Hide(c, true); }
        }
        // TREE-HARM (tree.harm, OFF: no block, nothing kept): how much of each harmed tree is gone, by its cell, beside the felled ones. The world's: whoever struck it
        TreeBook harm = new TreeBook(), loadedHarm; bool harmHung; public TreeBook Harm => harm;
        void HangHarm()
        {
            harmHung = true; SaveParts.Add(SaveParts.World, TreeBook.Key, w => { NoteHarm(); harm.Write(w); }, r => { loadedHarm = TreeBook.Read(r); next = 0f; });
        }
        // tree.stump: the stumps his felled trees left, by the tree's cell. They stand as real things out to stumpM (they are few), and come back with him
        readonly Dictionary<Vector2Int, WoodAxe.Standing> stumps = new Dictionary<Vector2Int, WoodAxe.Standing>(); public int StumpsNear => stumps.Count; const float stumpM = 100f;
        public WoodAxe.Standing StumpAt(Vector2Int cell) => stumps.TryGetValue(cell, out var s) ? s : null;
        void DropStumps() { foreach (var s in stumps.Values) { if (axe) axe.Trees.Remove(s); if (s.Go) Destroy(s.Go.gameObject); } stumps.Clear(); }
        void NoteStumps() { foreach (var kv in stumps) harm.HarmStump(kv.Key, kv.Value.Go ? kv.Value.Gone : 1f); }
        void WorkStumps(DeadForestView view, Vector3 p)
        {
            NoteStumps(); gone.Clear();
            foreach (var kv in stumps) { var s = kv.Value; if (!s.Go) gone.Add(kv.Key); else if ((new Vector2(s.At.x - p.x, s.At.z - p.z)).sqrMagnitude > (stumpM + 15f) * (stumpM + 15f) && axe.Trees[0] != s) { axe.Trees.Remove(s); Destroy(s.Go.gameObject); gone.Add(kv.Key); } }
            foreach (var c in gone) stumps.Remove(c); gone.Clear();
            foreach (var kv in harm.AllStumps)
            {
                if (kv.Value.Out || stumps.ContainsKey(kv.Key)) continue; float x = (kv.Key.x + 0.5f) * DeadForest.CellM - p.x, z = (kv.Key.y + 0.5f) * DeadForest.CellM - p.z; if (x * x + z * z > stumpM * stumpM) continue;
                if (!view.Forest.TreeInCell(kv.Key, out var t) || !T.Ground.Contains(t.Pos.x, t.Pos.y)) continue;
                var s = axe.PlantStump(new Vector3(t.Pos.x, view.GroundY(t.Pos.x, t.Pos.y) - 0.05f, t.Pos.y), t.ButtCm, WoodCut.FellSwings(axe.Cut, t.ButtCm * 0.01f), false); s.Kept = true; axe.Put(s, kv.Value.Gone); Dress(view, s, t); stumps[kv.Key] = s;
            }
        }
        void Dress(DeadForestView view, WoodAxe.Standing s, ForestTree t) { if (!s.Go.Find("root")) view.Root(s.Go, s.At, t.ButtCm); foreach (var r in s.Go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = view.Bark; view.Tone(s.Go, t); }
        void NoteHarm() { NoteStumps(); foreach (var kv in real) if (kv.Value.Go && !kv.Value.Falling) harm.Set(kv.Key, kv.Value.Gone); }
        void PutHarm() { DropStumps(); harm = loadedHarm; loadedHarm = null; foreach (var kv in real) if (!kv.Value.Falling) axe.Put(kv.Value, harm.Gone(kv.Key)); }
        void Update() { long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Work(); WorkMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency; }
        void Work()
        {
            if (TreeHarm.On && !harmHung) HangHarm();
            if (Time.time < next) return; next = Time.time + 0.1f;
            if (!T) T = FindAnyObjectByType<TerrainOne>(); if (!axe) axe = FindAnyObjectByType<WoodAxe>(); var view = DeadForestView.I;
            if (!T || !T.Ready || !axe || !view || view.Forest == null) return;
            // a new land or a restart: the axe has made its stand anew, so nothing planted here is left
            if (gen != T.Gen || build != axe.Builds) { DropStumps(); harm.Clear(); }
            if (gen != T.Gen || build != axe.Builds) { foreach (var c in real.Keys) view.Hide(c, false); foreach (var c in felled) view.Hide(c, false); foreach (var kv in burnt) { view.Hide(kv.Key, false); if (kv.Value) Destroy(kv.Value.gameObject); } foreach (var c in lying.Keys) view.Hide(c, false); lying.Clear(); real.Clear(); felled.Clear(); burnt.Clear(); gen = T.Gen; build = axe.Builds; }
            if (loadedFelled != null && TreeHarm.On && loadedHarm == null) loadedHarm = new TreeBook(); // a save with no harm in it: every tree whole, no stump
            if (loadedFelled != null) PutFelled(view); // JOINT-16: a load's felled trees
            if (loadedHarm != null) PutHarm(); else if (TreeHarm.On) NoteHarm();
            if (!one) one = FindAnyObjectByType<GE.Survival.One.OneRig>(); if (one && one.Snow && one.Snow != told) { told = one.Snow; told.StandShelter = q => { var f = view ? view.Forest : null; return f != null ? f.K.FullShelter * f.Alive(q.x, q.z) : 0f; }; }
            if (!fire) fire = FindAnyObjectByType<WoodFireRig>(); if (!fire || fire.W == null) return;
            var p = T.Player.transform.position; litter ??= new ForestLitter(Ask); litter.Work(fire, T, view, p, felled); LiftFar(p, view); gone.Clear();
            foreach (var kv in real)
            {
                var s = kv.Value; if (s.Falling && s.Go) { var rt = s.Go.Find("root"); if (rt) rt.gameObject.SetActive(false); } // what is under the snow stays there: it does not swing up with the falling trunk
                if (TreeHarm.On && (!s.Go || !axe.Trees.Contains(s))) { harm.Fell(kv.Key, s.Left != null); if (s.Left != null && s.Left.Go && view.Forest.TreeInCell(kv.Key, out var was)) { stumps[kv.Key] = s.Left; Dress(view, s.Left, was); } }
                if (!s.Go || !axe.Trees.Contains(s)) { felled.Add(kv.Key); gone.Add(kv.Key); continue; }
                if (s.Falling || s.Swings > 0 || (new Vector2(s.At.x - p.x, s.At.z - p.z)).sqrMagnitude < dropM * dropM || axe.Trees[0] == s) continue; // the first tree of the list marks the stand for others
                axe.Trees.Remove(s); Destroy(s.Go.gameObject); view.Hide(kv.Key, false); gone.Add(kv.Key);
            }
            foreach (var c in gone) real.Remove(c); gone.Clear(); if (TreeHarm.On && TreeHarm.StumpOn) WorkStumps(view, p);
            foreach (var kv in burnt) if (!kv.Value || (new Vector2(kv.Value.position.x - p.x, kv.Value.position.z - p.z)).sqrMagnitude > dropM * dropM) { if (kv.Value) Destroy(kv.Value.gameObject); view.Hide(kv.Key, false); gone.Add(kv.Key); }
            foreach (var c in gone) burnt.Remove(c);
            near.Clear(); view.Near(p.x, p.z, realM, near); int made = 0; var g = T.Ground;
            foreach (var t in near)
            {
                if (made >= plantsAFrame) break; if (real.ContainsKey(t.Cell) || burnt.ContainsKey(t.Cell) || felled.Contains(t.Cell) || lying.ContainsKey(t.Cell) || !g.Contains(t.Pos.x, t.Pos.y)) continue;
                if (t.Kind == ForestTreeKind.Fallen) { var tip = DeadForestView.Tip(t); if (!g.Contains(tip.x, tip.y)) continue; LayNear(t); view.Hide(t.Cell, true); made++; continue; }
                var at = new Vector3(t.Pos.x, view.GroundY(t.Pos.x, t.Pos.y) - 0.05f, t.Pos.y); var s = axe.PlantAt(at, t.ButtCm, t.TopCm, t.HeightM, t.Burnt ? "charred snag" : t.Kind == ForestTreeKind.Stump ? "dead stump" : "dead tree");
                view.Root(s.Go, at, t.ButtCm); view.Stubs(s.Go, t); s.Go.rotation = DeadForestView.Lean(t); foreach (var r in s.Go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = t.Burnt ? view.Charred : view.Bark; if (!t.Burnt) view.Tone(s.Go, t);
                if (t.Burnt) { axe.Trees.Remove(s); burnt[t.Cell] = s.Go; s.Go = null; } else real[t.Cell] = s; view.Hide(t.Cell, true); made++;
                if (TreeHarm.On && !t.Burnt) { s.Kept = true; if (TreeHarm.StumpOn && t.Kind == ForestTreeKind.Stump) WoodAxe.MakeStump(s, WoodCut.FellSwings(axe.Cut, t.ButtCm * 0.01f)); }
                if (TreeHarm.On && !t.Burnt && harm.Gone(t.Cell) > 0f) axe.Put(s, harm.Gone(t.Cell));
            }
        }
        /// <summary>The gates: the lower rim points of the trunks standing here as the axe's own and as burnt bodies, in the world</summary>
        public void Ends(List<Vector3> into) { void One(Transform g) { if (!g) return; var r = g.Find("root"); if (!r) { into.Add(g.position + Vector3.up * 99f); return; } var v = r.GetComponent<MeshFilter>().sharedMesh.vertices; for (int i = 0; i < DeadForestView.RootLow; i += 2) into.Add(r.TransformPoint(v[i])); } foreach (var s in real.Values) if (!s.Falling) One(s.Go); foreach (var b in burnt.Values) One(b); }
        void OnDestroy() { if (I == this && harmHung) SaveParts.Remove(TreeBook.Key); if (I == this) SaveParts.Remove("felled"); litter?.Drop(); if (told) told.StandShelter = null; if (I == this) I = null; }
    }
}
