using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild step 1, day 2: views. A view draws one building from its sim data at frame rate and never writes to it; the sim
    // never touches a view. Views are found by the building's sim id. A building or view gone or missing changes nothing in the sim.
    // Today a view is a component on the building's own GameObject (Building is still a MonoBehaviour until every kind is split);
    // when the Building base becomes plain data (day 10-11) each view gets a GameObject of its own and nothing else here changes.
    public abstract class View : MonoBehaviour
    {
        public Building b;
        public int Id => b != null ? b.id : 0;
        protected abstract void Build();          // make the meshes once
        protected abstract void Draw(float dt);   // follow the sim data, every frame
        public void Init(Building of) { b = of; Build(); Views.Add(this); }
        void LateUpdate() { if (b != null) Draw(Time.deltaTime); }
        void OnDestroy() => Views.Remove(this);

        // Remake a row of small item cubes only when the data changed (the sim bumps a version on every change).
        protected static void Remake(List<GameObject> vis, Transform parent, IList<OreType> show, System.Func<int, Vector3> at, float size, string name)
        {
            foreach (var g in vis) if (g) Destroy(g);
            vis.Clear();
            for (int i = 0; i < show.Count; i++) vis.Add(Prim.Shape(PrimitiveType.Cube, name, parent, Vector3.one * size, at(i), Ore.Color(show[i])));
        }
    }

    public static class Views
    {
        static readonly Dictionary<int, View> byId = new Dictionary<int, View>();
        public static int Count => byId.Count;
        // a view destroyed without OnDestroy (edit mode) is dropped here too
        public static View Get(int id) { if (id == 0 || !byId.TryGetValue(id, out var v)) return null; if (v) return v; byId.Remove(id); return null; }
        public static T Spawn<T>(Building b) where T : View { var v = b.gameObject.AddComponent<T>(); v.Init(b); return v; }
        internal static void Add(View v) { if (v.Id != 0) byId[v.Id] = v; }
        internal static void Remove(View v) { if (v.Id != 0 && byId.TryGetValue(v.Id, out var x) && x == v) byId.Remove(v.Id); }
        public static void Clear() => byId.Clear();
    }

    // ---------- day 2 views ----------

    public class ChestView : View
    {
        readonly List<GameObject> vis = new List<GameObject>();
        readonly List<OreType> kinds = new List<OreType>();
        int seen = -1;
        Chest C => (Chest)b;
        protected override void Build()
        {
            Prim.Box("Box", transform, new Vector3(0.86f, 0.6f, 0.86f), new Vector3(0, 0.3f, 0), new Color(0.45f, 0.32f, 0.2f));
            Prim.Box("Band", transform, new Vector3(0.9f, 0.08f, 0.9f), new Vector3(0, 0.45f, 0), new Color(0.35f, 0.36f, 0.4f), false);
        }
        // the top shows up to 4 of the kinds inside
        protected override void Draw(float dt)
        {
            if (seen == C.Version) return;
            seen = C.Version;
            kinds.Clear();
            foreach (var x in C.items) if (!kinds.Contains(x)) { kinds.Add(x); if (kinds.Count == 4) break; }
            Remake(vis, transform, kinds, i => new Vector3(-0.2f + (i % 2) * 0.4f, 0.62f, i < 2 ? 0.2f : -0.2f), 0.2f, "ChestItem");
        }
    }

    public class RackView : View
    {
        readonly List<GameObject> vis = new List<GameObject>();
        int seen = -1;
        Rack R => (Rack)b;
        protected override void Build()
        {
            Prim.Box("Shelf", transform, new Vector3(0.94f, 0.35f, 0.94f), new Vector3(0, 0.05f, 0), new Color(0.42f, 0.3f, 0.2f));
            Prim.Box("Lip", transform, new Vector3(0.94f, 0.12f, 0.08f), new Vector3(0, 0.28f, 0.44f), new Color(0.91f, 0.54f, 0.11f), false);
            Prim.Box("Lip", transform, new Vector3(0.94f, 0.12f, 0.08f), new Vector3(0, 0.28f, -0.44f), new Color(0.91f, 0.54f, 0.11f), false);
        }
        protected override void Draw(float dt)
        {
            if (seen == R.Version) return;
            seen = R.Version;
            Remake(vis, transform, R.items, i => new Vector3(-0.3f + (i % 4) * 0.2f, 0.33f, i < 4 ? 0.15f : -0.15f), 0.18f, "RackItem");
        }
    }

    public class InserterView : View
    {
        Transform boom;
        GameObject handVis, filterTag;
        OreType? shown;
        int seenFilter = -1;
        Inserter I => (Inserter)b;
        protected override void Build()
        {
            Prim.Box("Base", transform, new Vector3(0.6f, 0.2f, 0.6f), Vector3.zero, new Color(0.3f, 0.3f, 0.33f));
            boom = new GameObject("Boom").transform;
            boom.SetParent(transform, false);
            boom.localPosition = new Vector3(0, 0.3f, 0);
            boom.localRotation = Quaternion.Euler(0, 180, 0);
            Prim.Box("Arm", boom, new Vector3(0.12f, 0.12f, 0.7f), new Vector3(0, 0, 0.3f), new Color(0.95f, 0.8f, 0.2f), false);
        }
        protected override void Draw(float dt)
        {
            var ins = I;
            // the boom swings back to pick up, forward to drop (at frame rate, so it is smooth whatever the sim rate)
            var want = ins.Hand == null ? Quaternion.Euler(0, 180, 0) : Quaternion.identity;
            if (!ins.wrecked) boom.localRotation = Quaternion.Slerp(boom.localRotation, want, 1f - Mathf.Exp(-10f * dt));
            if (shown != ins.Hand)
            {
                shown = ins.Hand;
                if (handVis) Destroy(handVis);
                if (shown != null)
                {
                    handVis = Prim.Shape(PrimitiveType.Cube, "Item", boom, Vector3.one * 0.25f, new Vector3(0, 0.12f, 0.6f), Ore.Color(shown.Value));
                }
            }
            if (seenFilter != ins.FilterVersion)
            {
                seenFilter = ins.FilterVersion;
                if (filterTag) Destroy(filterTag);
                for (int i = 0; i < ins.Filter.Length; i++) if (ins.Filter[i]) { filterTag = Prim.Box("FilterTag", transform, new Vector3(0.36f, 0.1f, 0.36f), new Vector3(0, 0.25f, 0), Ore.Color((OreType)i), false); break; }
            }
        }
    }
}
