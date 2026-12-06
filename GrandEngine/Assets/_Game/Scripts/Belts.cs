using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild step 1, days 4-6: belt lines.
    // Belt tiles that feed straight on (or into a corner fed only from them) join into one BeltLine. A line keeps its items as a
    // gap list: item 0 is the furthest along, gap[0] is its distance to the line's end and gap[i] the distance to the item ahead.
    // A tick moves the line by changing gaps only, so a line behaves exactly like the old tile-by-tile belt but with no rounding
    // at tile edges and in any tick order. BeltTile stays as the per-tile handle (origin, dir, line, index).
    // Lines are rebuilt from the grid whenever a building is placed, removed, turned, wrecked or repaired (Belts.Dirty); items
    // keep their place on the ground across a rebuild, so joining and cutting lines moves nothing.
    public class BeltLine
    {
        public int id;
        public readonly List<BeltTile> tiles = new List<BeltTile>(); // from the head (back) to the end (front)
        // M1 v2 C1-3: HeadLists, so the leading item leaving the line is a head step, not a shift of every item behind it
        public readonly HeadList<OreType> t = new HeadList<OreType>(); // items, the furthest along first
        public readonly HeadList<float> gap = new HeadList<float>();   // gap[0]: to the line end; gap[i]: to item i-1
        public readonly HeadList<float> moved = new HeadList<float>(); // day 7: how far each item moved in the last tick (views draw between ticks)
        public float stalled;
        public bool asleep; // day 8: empty, or backed up for 2 s with nothing moving; any change to it or around its end wakes it
        public readonly List<Building> watchers = new List<Building>(); // everything beside its tiles (not its own tiles)
        public int Length => tiles.Count;
        public void Wake() => asleep = false;
        void Changed() { asleep = false; for (int i = 0; i < watchers.Count; i++) watchers[i].Wake(); }
        public BeltTile End => tiles[tiles.Count - 1];
        public int Count => t.Count;

        // where item i sits along the line (0 = the head tile's back edge, Length = the end)
        public float PosOf(int i) { float p = Length; for (int k = 0; k <= i; k++) p -= gap[k]; return p; }
        static int TileOf(float pos, int n) => Mathf.Clamp(Mathf.FloorToInt(pos), 0, n - 1);

        // items on tile `index`: line indices [from, to)
        public void Range(int index, out int from, out int to)
        {
            from = to = 0; float p = Length;
            for (int k = 0; k < t.Count; k++)
            {
                p -= gap[k];
                int ti = TileOf(p, Length);
                if (ti > index) { from = to = k + 1; continue; }
                if (ti < index) break;
                to = k + 1;
            }
            if (to < from) to = from;
        }

        public OreType RemoveAt(int i)
        {
            var o = t[i];
            if (i + 1 < t.Count) gap[i + 1] += gap[i];
            t.RemoveAt(i); gap.RemoveAt(i); moved.RemoveAt(i);
            Changed();
            return o;
        }

        // nothing within one gap of `at` (a line position)
        public bool RoomAt(float at)
        {
            float p = Length;
            for (int k = 0; k < t.Count; k++) { p -= gap[k]; if (Mathf.Abs(p - at) < BeltTile.Gap) return false; if (p < at - BeltTile.Gap) break; }
            return true;
        }

        // a new item enters at line position `at` (day 1 rule: it lands where it would be had it entered the moment the gap
        // opened, so a full belt's spacing is exactly Gap whatever the tick rate)
        public void Insert(OreType o, float at, float carry, float step)
        {
            float pos = at + Mathf.Min(carry, step), ahead = float.MaxValue, p = Length;
            int idx = -1;
            for (int k = 0; k < t.Count; k++) { p -= gap[k]; if (p >= at) { ahead = p; idx = k; } else break; }
            if (idx >= 0) pos = Mathf.Min(Mathf.Max(pos, at + Mathf.Clamp(ahead - at - BeltTile.Gap, 0f, step)), ahead - BeltTile.Gap);
            pos = Mathf.Max(pos, at);
            float g = (idx < 0 ? Length : ahead) - pos;
            int at2 = idx + 1;
            if (at2 < t.Count) gap[at2] -= g;
            t.Insert(at2, o); gap.Insert(at2, g); moved.Insert(at2, pos - at); // drawn sliding in from where it entered
            Changed();
        }

        // day 7: where item k (at line position p) is drawn `alpha` (0..1) of the way from the last tick to the next
        public float DrawPos(int k, float p, float alpha) => k < moved.Count ? p - moved[k] * (1f - alpha) : p;

        public void Tick(float dt)
        {
            if (dt > 0f) BeltTile.TickDt = dt;
            float step = BeltTile.Speed * dt, mPrev = step;
            bool blocked = false, any = false;
            for (int i = 0; i < t.Count; i++)
            {
                if (i == 0)
                {
                    if (gap[0] - step > 0f) { gap[0] -= step; mPrev = step; moved[0] = step; any |= step > 0f; continue; }
                    // reaches the end: hand it to whatever is in front, keeping the part of the step past the edge
                    float g0 = gap[0];
                    BeltTile.Carry = Mathf.Max(0f, step - g0);
                    var e = End;
                    bool pushed = Building.PushBeltFrom(t[0], e.origin, e.Front);
                    BeltTile.Carry = 0f;
                    if (pushed) { if (t.Count > 1) gap[1] += g0; t.RemoveAt(0); gap.RemoveAt(0); moved.RemoveAt(0); any = true; i--; continue; }
                    gap[0] = 0f; mPrev = g0; moved[0] = g0; blocked = true; any |= g0 > 0f;
                    continue;
                }
                // follow the item ahead, never closer than Gap, never backwards
                float m = Mathf.Min(step, Mathf.Max(0f, gap[i] + mPrev - BeltTile.Gap));
                gap[i] += mPrev - m;
                mPrev = m; moved[i] = m; any |= m > 0f;
            }
            stalled = blocked ? stalled + dt : 0f;
            if (blocked && !BeltTile.MachineWarned && stalled > 1.5f && End.FeedsMachine)
            {
                BeltTile.MachineWarned = true;
                EngineCore.I?.Flash?.Invoke("BELTS CAN'T FEED MACHINES: PUT AN INSERTER BETWEEN", new Color(1f, 0.75f, 0.3f));
                Telemetry.Log("hint_inserter");
            }
            if (any) for (int w = 0; w < watchers.Count; w++) watchers[w].Wake();
            // day 8: an empty line, or one backed up past the hint and the engineer's jam check, sleeps until something changes
            if (t.Count == 0 || (blocked && !any && stalled > 2f && !(Grid.At(End.Front) is ComboArm))) asleep = Building.SleepOn;
        }
    }

    // M1 v2 C1-3: a list that drops its first item by moving a head index (no shift), for the belt lines' items. Adds go at the
    // tail; when the tail meets the array's end it slides back to 0 if at most half is in use, else it doubles, so a steady flow
    // (one in at the tail, one out at the head each step) costs no copying per item and no memory once it has grown.
    public sealed class HeadList<T>
    {
        T[] a = new T[8]; int head, n;
        public int Count => n;
        public int Capacity => a.Length; // tests
        public T this[int i] { get => a[head + i]; set => a[head + i] = value; }
        public void Add(T x) { Room(); a[head + n] = x; n++; }
        public void Insert(int i, T x)
        {
            if (i == 0 && head > 0) { head--; a[head] = x; n++; return; }
            Room();
            System.Array.Copy(a, head + i, a, head + i + 1, n - i);
            a[head + i] = x; n++;
        }
        public void RemoveAt(int i)
        {
            if (i == 0) { head++; n--; if (n == 0) head = 0; return; }
            System.Array.Copy(a, head + i + 1, a, head + i, n - i - 1);
            n--;
        }
        public void Clear() { head = n = 0; }
        void Room()
        {
            if (head + n < a.Length) return;
            if (head > 0 && n <= a.Length / 2) { System.Array.Copy(a, head, a, 0, n); head = 0; return; }
            var b = new T[a.Length * 2]; System.Array.Copy(a, head, b, 0, n); a = b; head = 0;
        }
    }

    public static class Belts
    {
        public static readonly List<BeltLine> Lines = new List<BeltLine>();
        static bool dirty = true;
        static int nextId;
        public static int Rebuilds { get; private set; }
        public static void Dirty() => dirty = true;
        public static void Reset() { Lines.Clear(); dirty = true; nextId = 0; }
        public static void Ensure() { if (dirty) Rebuild(); }

        // n joins after a: a feeds n's back, or n is a corner fed only from a's side
        static bool Joins(BeltTile a, BeltTile n) =>
            n.origin - Grid.Dirs[n.dir] == a.origin || (n.curve > 0 && n.origin + Grid.Dirs[(n.dir + n.curve) % 4] == a.origin);

        static void Rebuild()
        {
            dirty = false; Rebuilds++;
            // 1. every item, by the tile it is on now
            var held = new Dictionary<BeltTile, List<(float at, OreType o, float mv)>>();
            foreach (var l in Lines)
            {
                float p = l.Length;
                for (int k = 0; k < l.t.Count; k++)
                {
                    p -= l.gap[k];
                    int ti = Mathf.Clamp(Mathf.FloorToInt(p), 0, l.Length - 1);
                    var tile = l.tiles[ti];
                    if (!held.TryGetValue(tile, out var list)) held[tile] = list = new List<(float at, OreType o, float mv)>();
                    list.Add((p - ti, l.t[k], k < l.moved.Count ? l.moved[k] : 0f));
                }
                foreach (var tile in l.tiles) if (Building.Live(tile)) tile.line = null;
            }
            Lines.Clear();

            // 2. the tiles, in Grid order (so the result never depends on hash order)
            var all = new List<BeltTile>();
            foreach (var b in Grid.all) if (b is BeltTile bt && !bt.wrecked) { all.Add(bt); bt.line = null; }
            foreach (var bt in all) bt.curve = bt.CornerSide;
            var next = new Dictionary<BeltTile, BeltTile>();
            var hasPrev = new HashSet<BeltTile>();
            foreach (var a in all)
                if (Grid.At(a.Front) is BeltTile n && n != a && !n.wrecked && Joins(a, n)) { next[a] = n; hasPrev.Add(n); }

            // 3. chains from every head, then whatever is left is a loop: start it anywhere
            void Chain(BeltTile head)
            {
                var l = new BeltLine { id = ++nextId };
                for (var c = head; c != null && c.line == null; c = next.TryGetValue(c, out var nx) ? nx : null) { c.line = l; c.index = l.tiles.Count; l.tiles.Add(c); }
                // items back on, furthest along first
                var items = new List<(float at, OreType o, float mv)>();
                foreach (var c in l.tiles) if (held.TryGetValue(c, out var hl)) foreach (var kv in hl) items.Add((c.index + Mathf.Clamp01(kv.at), kv.o, kv.mv));
                items.Sort((x, y) => y.at.CompareTo(x.at));
                float ahead = l.Length;
                foreach (var kv in items) { l.t.Add(kv.o); l.gap.Add(ahead - kv.at); l.moved.Add(Mathf.Min(kv.mv, kv.at)); ahead = kv.at; }
                Lines.Add(l);
            }
            foreach (var bt in all) if (!hasPrev.Contains(bt) && bt.line == null) Chain(bt);
            foreach (var bt in all) if (bt.line == null) Chain(bt);

            // 4. day 8: only a line's end tile ticks (it moves the line); the line wakes everything beside it when it changes
            foreach (var l in Lines)
            {
                foreach (var c in l.tiles)
                {
                    c.asleep = c != l.End;
                    for (int d = 0; d < 4; d++)
                    {
                        var n = Grid.At(c.origin + Grid.Dirs[d]);
                        if (n == null || (n is BeltTile nb && nb.line == l) || l.watchers.Contains(n)) continue;
                        l.watchers.Add(n);
                    }
                }
            }
        }
    }

    // Day 7: belt and crossing items, read from the lines every frame and drawn as one instanced draw per ore type (no GameObject per
    // item). Each item is drawn Sim.Alpha of the way through its last tick's move, so it glides at any frame rate and sim rate.
    public static class ItemDraw
    {
        const int Chunk = 1023;
        static Mesh mesh;
        // brief 7 speed: arrays by ore type (no dictionary lookups per item) and min/max corners in place of Bounds.Encapsulate
        static readonly int Types = System.Enum.GetValues(typeof(OreType)).Length;
        static readonly Material[] mats = new Material[Types];
        static readonly List<Matrix4x4>[] batch = NewBatch();
        static readonly Vector3[] lo = new Vector3[Types], hi = new Vector3[Types];
        static List<Matrix4x4>[] NewBatch() { var b = new List<Matrix4x4>[Types]; for (int i = 0; i < Types; i++) b[i] = new List<Matrix4x4>(); return b; }
        const float Size = 0.3f;
        public static int LastItems { get; private set; }
        public static int LastDraws { get; private set; }

        static Material MatFor(OreType t)
        {
            var m = mats[(int)t];
            if (m) return m;
            m = new Material(Prim.Lit) { color = Ore.Color(t), enableInstancing = true, name = "Item_" + t };
            m.SetFloat("_Smoothness", 0.3f);
            m.SetFloat("_Metallic", 0f);
            return mats[(int)t] = m;
        }

        static void Put(OreType t, Vector3 p)
        {
            int i = (int)t;
            var l = batch[i];
            if (l.Count == 0) { lo[i] = p; hi[i] = p; } else { lo[i] = Vector3.Min(lo[i], p); hi[i] = Vector3.Max(hi[i], p); }
            // = Matrix4x4.TRS(p, Quaternion.identity, Vector3.one * Size), built directly
            var m = new Matrix4x4();
            m.m00 = Size; m.m11 = Size; m.m22 = Size; m.m33 = 1f;
            m.m03 = p.x; m.m13 = p.y; m.m23 = p.z;
            l.Add(m);
        }

        // fills the per-ore lists (also used by the tests: no rendering)
        public static void Collect(float alpha)
        {
            for (int i = 0; i < Types; i++) batch[i].Clear();
            Belts.Ensure(); // lines are rebuilt here after any removal or wreck, so every tile in them is a live building
            foreach (var l in Belts.Lines)
            {
                float p = l.Length;
                for (int k = 0; k < l.t.Count; k++)
                {
                    p -= l.gap[k];
                    float d = Mathf.Max(0f, l.DrawPos(k, p, alpha));
                    int ti = Mathf.Clamp(Mathf.FloorToInt(d), 0, l.Length - 1);
                    var tile = l.tiles[ti];
                    if (tile != null) Put(l.t[k], tile.ItemPos(d - ti));
                }
            }
            var cs = Crossing.All; // brief 7: was a scan of the whole grid every frame
            for (int i = 0; i < cs.Count; i++)
            {
                var c = cs[i];
                if (!c.wrecked)
                    for (int j = 0; j < 2; j++) if (c.LaneItem(j, alpha, out var o, out var at)) Put(o, at);
            }
            int n = 0; for (int i = 0; i < Types; i++) n += batch[i].Count;
            LastItems = n;
        }

        public static int Count(OreType t) => batch[(int)t].Count;

        public static void DrawAll()
        {
            Collect(Mathf.Clamp01(Sim.Alpha));
            if (!mesh)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mesh = g.GetComponent<MeshFilter>().sharedMesh;
                Prim.Kill(g);
            }
            int draws = 0;
            for (int i = 0; i < Types; i++)
            {
                var l = batch[i];
                if (l.Count == 0) continue;
                var bb = new Bounds((lo[i] + hi[i]) * 0.5f, hi[i] - lo[i] + Vector3.one * (Size + 1f)); // as before: item boxes, grown by 1
                var rp = new RenderParams(MatFor((OreType)i))
                {
                    shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On,
                    receiveShadows = true,
                    worldBounds = bb,
                };
                for (int s = 0; s < l.Count; s += Chunk) { Graphics.RenderMeshInstanced(rp, mesh, 0, l, Mathf.Min(Chunk, l.Count - s), s); draws++; }
            }
            LastDraws = draws;
        }
    }

    // ---------- day 4-6 views ----------

    public class BeltView : View
    {
        Transform corner;
        int shown = -2;
        protected override void Build()
        {
            Prim.Box("Track", transform, new Vector3(0.92f, 0.12f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            var top = new Color(1f, 0.85f, 0.3f);
            var c1 = Prim.Box("Chev", transform, new Vector3(0.06f, 0.03f, 0.45f), new Vector3(-0.15f, 0.12f, 0.1f), top, false);
            c1.transform.localRotation = Quaternion.Euler(0, 45, 0);
            var c2 = Prim.Box("Chev", transform, new Vector3(0.06f, 0.03f, 0.45f), new Vector3(0.15f, 0.12f, 0.1f), top, false);
            c2.transform.localRotation = Quaternion.Euler(0, -45, 0);
            corner = Prim.Box("Corner", transform, new Vector3(0.5f, 0.13f, 0.4f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false).transform;
            corner.gameObject.SetActive(false);
        }
        protected override void Draw(float dt)
        {
            int cs = ((BeltTile)b).curve;
            if (cs == shown) return;
            shown = cs;
            corner.gameObject.SetActive(cs > 0);
            if (cs > 0) corner.localPosition = new Vector3(cs == 1 ? 0.3f : -0.3f, 0, 0);
        }
    }

    public class SplitterView : View
    {
        Renderer flag;
        int seen = -1;
        protected override void Build()
        {
            Prim.Box("Track", transform, new Vector3(1.9f, 0.12f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            Prim.Box("Body", transform, new Vector3(1.9f, 0.5f, 0.35f), Vector3.zero, new Color(0.45f, 0.4f, 0.3f));
            flag = Prim.Box("Filter", transform, new Vector3(0.36f, 0.2f, 0.36f), new Vector3(-0.5f, 0.5f, 0), Color.white, false).GetComponent<Renderer>();
        }
        protected override void Draw(float dt)
        {
            var s = (Splitter)b;
            if (s.FilterVersion == seen) return;
            seen = s.FilterVersion;
            flag.sharedMaterial = Prim.Mat(s.filter < 0 ? new Color(0.5f, 0.5f, 0.5f) : Ore.Color(Ore.All[s.filter]));
        }
    }

    public class CrossingView : View
    {
        protected override void Build()
        {
            Prim.Box("TrackNS", transform, new Vector3(0.6f, 0.1f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            Prim.Box("TrackEW", transform, new Vector3(1f, 0.16f, 0.6f), Vector3.zero, new Color(0.16f, 0.34f, 0.38f), false);
            Prim.Box("Hub", transform, new Vector3(0.3f, 0.2f, 0.3f), Vector3.zero, new Color(1f, 0.85f, 0.3f), false);
        }
        protected override void Draw(float dt) { } // the items are drawn by ItemDraw
    }

    public class ComboArmView : View
    {
        readonly List<GameObject> vis = new List<GameObject>();
        Material lamp;
        Transform swing;
        int seen = -1, seenKicks;
        float kick;
        ComboArm A => (ComboArm)b;
        protected override void Build()
        {
            Prim.Box("Base", transform, new Vector3(0.9f, 0.4f, 0.9f), Vector3.zero, new Color(0.3f, 0.32f, 0.36f));
            swing = new GameObject("Swing").transform;
            swing.SetParent(transform, false);
            swing.localPosition = new Vector3(0, 0.45f, 0);
            Prim.Box("Boom", swing, new Vector3(0.18f, 0.18f, 0.9f), new Vector3(0, 0.15f, 0.3f), new Color(0.91f, 0.54f, 0.11f), false);
            var l = Prim.Box("Lamp", transform, new Vector3(0.25f, 0.12f, 0.25f), new Vector3(0, 0.25f, -0.3f), Color.black, false);
            lamp = Prim.Emissive(new Color(0.1f, 0.1f, 0.1f));
            l.GetComponent<Renderer>().sharedMaterial = lamp;
            seenKicks = A.Kicks;
        }
        protected override void Draw(float dt)
        {
            var a = A;
            if (a.Version != seen)
            {
                seen = a.Version;
                Remake(vis, transform, a.held, i => new Vector3(-0.25f + i * 0.25f, 0.3f, -0.05f), 0.2f, "ArmItem");
            }
            if (a.Kicks != seenKicks) { seenKicks = a.Kicks; kick = 1f; } // an unload swings the boom
            kick = Mathf.MoveTowards(kick, 0, dt * 2f);
            swing.localRotation = Quaternion.Euler(-35f * kick, 0, 0);
            bool rdy = a.Ready;
            lamp.SetColor("_EmissionColor", rdy ? new Color(0.3f, 1f, 0.45f) * (1.5f + Mathf.Sin(Time.time * 8f)) : a.held.Count > 0 ? new Color(1f, 0.6f, 0.2f) * 0.8f : Color.black);
        }
    }
}
