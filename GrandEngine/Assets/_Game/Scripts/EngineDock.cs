using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild day 9: the engine dock. The engine stays a MonoBehaviour (rev game, camera, sound), but the bars it has made and that wait
    // on the shelf (or the old trays) are sim data here, with the engine's stable id. Everything that takes bars (inserters, the hand,
    // the HUD, raiders, the Gym bench) goes through these methods, never by editing a list, so later a client's command can do the same.
    // Only the engine's smelting adds bars (Add). Views (BarDrop's pile, the HUD counts) read Bars / Zones() / Version.
    public sealed class EngineDock : IReadOnlyList<OreType>
    {
        readonly EngineCore e;
        readonly List<OreType> bars = new List<OreType>();
        public EngineDock(EngineCore engine) { e = engine; }

        // the dock's id is its engine's building id: Grid.Get(dock.Id) is the engine, and a command names the dock by it
        public int Id => e != null ? e.id : 0;
        public int Count => bars.Count;
        public OreType this[int i] => bars[i];
        public IReadOnlyList<OreType> Bars => bars;
        public bool Contains(OreType t) => bars.Contains(t);
        public int CountOf(OreType t) { int n = 0; foreach (var b in bars) if (b == t) n++; return n; }
        public List<OreType>.Enumerator GetEnumerator() => bars.GetEnumerator();
        IEnumerator<OreType> IEnumerable<OreType>.GetEnumerator() => bars.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => bars.GetEnumerator();
        // goes up on every change, so a view can skip work when nothing moved
        public int Version { get; private set; }

        void Changed() => Version++;

        // the engine only: a bar is made
        internal void Add(OreType t) { bars.Add(t); Changed(); }

        // P2 bar shelf: the zone each waiting bar lies in (0 iron, 1 any, 2 copper), filled in order. Without the shelf_sort upgrade every
        // bar lands in "any" and spills outward (to the emptier end zone) when it is full; with it the gutter drops iron and copper bars
        // in their own zones (anything else in "any"), and a full zone spills to "any", then the other end. shelf_zone_cap bars per zone.
        public int[] Zones()
        {
            var z = new int[bars.Count]; var n = new int[3];
            int cap = Mathf.Max(1, Knobs.GetI("shelf_zone_cap", 14));
            bool sort = Layout.Upgrades.Contains("shelf_sort");
            for (int i = 0; i < bars.Count; i++)
            {
                var t = bars[i];
                int k = sort ? (t == OreType.IronBar ? 0 : t == OreType.CopperBar ? 2 : 1) : 1;
                if (n[k] >= cap)
                {
                    int a = k == 1 ? (n[0] <= n[2] ? 0 : 2) : 1, b = k == 1 ? 2 - a : 2 - k;
                    k = n[a] < cap ? a : n[b] < cap ? b : (n[0] <= n[1] && n[0] <= n[2] ? 0 : n[1] <= n[2] ? 1 : 2);
                }
                n[k]++; z[i] = k;
            }
            return z;
        }
        public int CountIn(int zone) { int c = 0; foreach (var k in Zones()) if (k == zone) c++; return c; }

        // can a building on tile `from` (an inserter beside the engine) take bars here: the side is open and it faces an output spot
        public bool OpenTo(Vector2Int from) => e != null && e.OutputOpen(from);

        // an inserter on `from`: the first bar it may take (only from the shelf zone it faces, with the P2 shelf) that `ok` accepts
        public bool PickFor(Vector2Int from, System.Func<OreType, bool> ok, out OreType t)
        {
            t = default;
            if (bars.Count == 0 || !OpenTo(from)) return false;
            int zone = -1; var zs = Layout.TraysOn && Layout.ShelfPick(from, out zone) && zone >= 0 ? Zones() : null;
            for (int i = 0; i < bars.Count; i++)
                if ((zs == null || zs[i] == zone) && (ok == null || ok(bars[i]))) { t = TakeAt(i); return true; }
            return false;
        }

        // the hand at the shelf: the newest bar in `zone` (zone < 0: the first bar)
        public bool TakeFromZone(int zone, out OreType t)
        {
            t = default;
            if (bars.Count == 0) return false;
            int i = 0;
            if (zone >= 0) { i = System.Array.LastIndexOf(Zones(), zone); if (i < 0) i = 0; }
            t = TakeAt(i); return true;
        }

        // up to `max` bars of one type, newest first (the HUD's take button)
        public int TakeAll(OreType t, int max, List<OreType> into)
        {
            int n = 0;
            for (int k = bars.Count - 1; k >= 0 && n < max; k--) if (bars[k] == t) { into?.Add(t); bars.RemoveAt(k); n++; }
            if (n > 0) Changed();
            return n;
        }

        // raiders: the newest bar
        public bool TakeLast(out OreType t)
        {
            t = default;
            if (bars.Count == 0) return false;
            t = TakeAt(bars.Count - 1); return true;
        }

        public OreType TakeAt(int i) { var t = bars[i]; bars.RemoveAt(i); Changed(); return t; }
        public void Clear() { if (bars.Count == 0) return; bars.Clear(); Changed(); }

        // Old list-style call, kept only so Gleaner.cs (Coder 2's file) compiles until it uses TakeLast. Don't use it in new code.
        [System.Obsolete("use TakeAt / TakeLast")] public void RemoveAt(int i) => TakeAt(i);
    }
}
