using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 job C1-4, heat as an amount (locked: the Engine gives motion, not heat). Plain data, the sim's.
    //   The Engine's body warms a small free ring: heat_ring_heat (30) for users within heat_ring_m (12) of the body.
    //   Taps bolted on the Engine's first side turn motion and coal into heat (up to heat_tap_heat, 90, each).
    //   Ground Shafts carry heat across the ground like power poles: each warms a heat_shaft_area (5 x 5) square and links to other
    //   Shafts and to Taps within heat_shaft_link_m (7.5) tiles. Makers and users joined that way form a network.
    //   Each step, per network: made = what its makers can give, asked = what its awake users need (heat_need_<kind>),
    //   share = min(1, made / asked). Every user on it runs at that share; nothing switches off. A user with a need and no
    //   network does not run (the "no heat" mark).
    // Networks are rebuilt only when a Shaft, a Tap or the ring changes, and only the networks touched. The step costs by networks
    // and awake users (each awake user adds its need as it ticks), never by Shafts, and makes no garbage.
    // heat_amount_on 0, or the old Engine loop on (engine_smelter_on 1), runs the old warm-ring rules in Power.At.
    public static class Heat
    {
        public static int OnForTest = -1; // tests: 1 = on, 0 = off, -1 = the knob
        static readonly KnobF kOn = new KnobF("heat_amount_on", 1);
        public static bool On => OnForTest >= 0 ? OnForTest == 1 : kOn.I == 1 && !EngineCore.SmelterOn;

        static readonly KnobF kRingHeat = new KnobF("heat_ring_heat", 30), kRingM = new KnobF("heat_ring_m", 12),
            kTapHeat = new KnobF("heat_tap_heat", 90), kArea = new KnobF("heat_shaft_area", 5), kLink = new KnobF("heat_shaft_link_m", 7.5f);
        public static float RingHeat => kRingHeat.V;
        public static float RingM => kRingM.V;
        public static float TapHeat => kTapHeat.V;
        public static int AreaHalf => Mathf.Max(0, (kArea.I - 1) / 2);
        public static float LinkM => kLink.V;

        // ---- needs, by building (knob heat_need_<kind>) ----
        static readonly KnobF nDrill = new KnobF("heat_need_drill", 9), nBigDrill = new KnobF("heat_need_big_drill", 9), nFitter = new KnobF("heat_need_fitter", 7.5f),
            nLab = new KnobF("heat_need_lab", 6), nArm = new KnobF("heat_need_arm", 1.3f), nBurnerDrill = new KnobF("heat_need_burner_drill", 0),
            nSmelter = new KnobF("heat_need_smelter", 0), nBelt = new KnobF("heat_need_belt", 0), nChest = new KnobF("heat_need_chest", 0),
            nForge = new KnobF("heat_need_forge", 0), nTurret = new KnobF("heat_need_turret", 0), nBurnerArm = new KnobF("heat_need_burner_arm", 0);
        public static float NeedOf(Building b)
        {
            switch (b)
            {
                case null: return 0f;
                case Tap _: case GroundShaft _: case EngineDock _: return 0f;
                case BurnerArm _: return nBurnerArm.V; // before Inserter: it is one
                case BurnerDrill _: return nBurnerDrill.V;
                case Inserter _: return nArm.V;
                case Lab _: return nLab.V;
                case Assembler _: return nFitter.V; // the Fitter (C1-5 builds it on this kind)
                case Smelter _: return nSmelter.V;
                case Chest _: return nChest.V;
                case Turret _: return nTurret.V;
                case Forge _: return nForge.V;
                case BeltTile _: case Splitter _: return nBelt.V;
            }
            if (b.kind == BKind.Drill) return nDrill.V; // the heat-fed drill (C1-5)
            if (b.kind == BKind.BigDrill) return nBigDrill.V;
            return 0f;
        }

        // ---- networks ----
        public sealed class Net
        {
            public bool ring;                                   // the Engine's free ring is one of its makers
            public readonly List<Building> nodes = new List<Building>();   // Shafts and Taps
            public readonly List<Tap> taps = new List<Tap>();
            public readonly List<Building> users = new List<Building>();
            public float made, asked, share;
            internal float askAcc; internal bool dead;
            public int Id;
        }
        static readonly List<Net> nets = new List<Net>();
        public static IReadOnlyList<Net> Nets => nets;
        static Net ringNet;
        public static Net RingNet { get { if (ringNet == null) { ringNet = new Net { ring = true, Id = ++netIds }; nets.Add(ringNet); } return ringNet; } }
        static int netIds;
        public static int Rebuilds, FullRebuilds, NodesFlooded; // proof counters (tests, the stress map)

        static readonly List<Building> added = new List<Building>();      // new nodes, not yet in a network
        static readonly List<Net> dirty = new List<Net>();                // networks to dissolve and flood again
        static readonly List<Building> pending = new List<Building>();    // users to (re)place
        static bool full = true; static int kv = -1;

        public static bool IsNode(Building b) => b is Tap || b is GroundShaft;

        public static void Reset()
        {
            nets.Clear(); ringNet = null; added.Clear(); dirty.Clear(); pending.Clear(); full = true; kv = -1;
        }

        // Grid.Register / Unregister / Wreck / Repair call these
        public static void Added(Building b)
        {
            if (IsNode(b)) added.Add(b);
            else if (NeedOf(b) > 0f) pending.Add(b);
        }
        public static void Removed(Building b)
        {
            if (IsNode(b)) { if (b.heatNet != null) Dirty(b.heatNet); else added.Remove(b); b.heatNet = null; return; }
            Unplace(b);
            pending.Remove(b);
        }
        // a node wrecked or mended: its network floods again (a wrecked Shaft links nothing, a wrecked Tap gives nothing)
        public static void Changed(Building b) { if (IsNode(b)) { if (b.heatNet != null) Dirty(b.heatNet); else if (!added.Contains(b)) added.Add(b); } }
        static void Dirty(Net n) { if (!dirty.Contains(n)) dirty.Add(n); }

        static void Unplace(Building u)
        {
            var n = u.heatNet; if (n == null) return;
            int i = u.heatSlot;
            if (i >= 0 && i < n.users.Count && n.users[i] == u)
            {
                var last = n.users[n.users.Count - 1]; n.users[i] = last; last.heatSlot = i; n.users.RemoveAt(n.users.Count - 1);
            }
            u.heatNet = null; u.heatSlot = -1;
        }
        static void Place(Building u, Net n)
        {
            u.heatNeed = NeedOf(u);
            if (n == null || u.heatNeed <= 0f) { u.heatNet = null; u.heatSlot = -1; return; }
            u.heatNet = n; u.heatSlot = n.users.Count; n.users.Add(u);
            if (n.share > 0f) u.Wake();
        }

        // ---- geometry ----
        // the Engine's body is the square |x|, |z| <= EngineCore.Half; the ring reaches RingM past it (straight-line distance)
        public static float BodyDist(Vector2Int min, Vector2Int max)
        {
            float h = EngineCore.Half;
            float gx = Mathf.Max(0f, Mathf.Max(min.x - 0.5f - h, -h - (max.x + 0.5f)));
            float gz = Mathf.Max(0f, Mathf.Max(min.y - 0.5f - h, -h - (max.y + 0.5f)));
            return Mathf.Sqrt(gx * gx + gz * gz);
        }
        static void Bounds(Building b, out Vector2Int min, out Vector2Int max)
        {
            if (b.foot != null && b.foot.Length > 0)
            {
                min = max = b.foot[0];
                foreach (var f in b.foot) { min = Vector2Int.Min(min, f); max = Vector2Int.Max(max, f); }
                return;
            }
            min = b.origin; max = b.origin + b.size - Vector2Int.one;
        }
        public static bool InRing(Building b) { Bounds(b, out var a, out var c); return RingHeat > 0f && BodyDist(a, c) <= RingM; }
        public static bool InRing(Vector2Int t) => RingHeat > 0f && BodyDist(t, t) <= RingM;
        static bool Linked(Vector2Int a, Vector2Int b) => (a - b).sqrMagnitude <= LinkM * LinkM + 1e-3f;
        static bool LiveNode(Building b) => IsNode(b) && !b.wrecked && b.Alive;

        // the network a user at this footprint joins: the ring first, else the first Shaft whose area its body touches
        static Net NetFor(Building u)
        {
            Bounds(u, out var a, out var c);
            if (RingHeat > 0f && BodyDist(a, c) <= RingM) return RingNet;
            int r = AreaHalf;
            for (int x = a.x - r; x <= c.x + r; x++)
                for (int y = a.y - r; y <= c.y + r; y++)
                    if (Grid.At(new Vector2Int(x, y)) is GroundShaft s && !s.wrecked && s.heatNet != null) return s.heatNet;
            return null;
        }

        // ---- rebuild: only what changed ----
        static readonly List<Building> flood = new List<Building>();
        static readonly List<Building> replace = new List<Building>();
        static readonly Queue<Building> q = new Queue<Building>();
        public static void Ensure()
        {
            if (kv != Knobs.Version) { kv = Knobs.Version; full = true; } // a ring, link or need knob may have moved
            if (full) { Full(); return; }
            if (added.Count == 0 && dirty.Count == 0 && pending.Count == 0) return; // nothing changed: no cost
            Rebuilds++;
            flood.Clear(); replace.Clear();
            int link = Mathf.CeilToInt(LinkM), r = AreaHalf;
            // a new node joins (and may merge) the networks round it: those flood again too
            foreach (var b in added)
            {
                if (!b.Alive) continue;
                for (int x = -link; x <= link; x++)
                    for (int y = -link; y <= link; y++)
                    {
                        var o = Grid.At(b.origin + new Vector2Int(x, y));
                        if (o != null && o != b && LiveNode(o) && o.heatNet != null && Linked(o.origin, b.origin)) Dirty(o.heatNet);
                    }
                if (InRing(b)) Dirty(RingNet);
                flood.Add(b);
                // the users its area now reaches
                for (int x = -r; x <= r; x++)
                    for (int y = -r; y <= r; y++) { var u = Grid.At(b.origin + new Vector2Int(x, y)); if (u != null && !IsNode(u) && u.heatNet == null) replace.Add(u); }
            }
            added.Clear();
            foreach (var n in dirty)
            {
                foreach (var b in n.nodes) { b.heatNet = null; flood.Add(b); }
                foreach (var u in n.users) { u.heatNet = null; u.heatSlot = -1; replace.Add(u); }
                n.nodes.Clear(); n.taps.Clear(); n.users.Clear();
                if (n != ringNet) { n.dead = true; nets.Remove(n); }
            }
            dirty.Clear();
            foreach (var b in flood) if (b.heatNet == null && LiveNode(b)) Flood(b);
            foreach (var u in pending) if (u.Alive) replace.Add(u);
            pending.Clear();
            foreach (var u in replace) if (u.Alive && u.heatNet == null) Place(u, NetFor(u));
        }

        static void Full()
        {
            full = false; FullRebuilds++;
            foreach (var n in nets) { n.dead = true; n.nodes.Clear(); n.taps.Clear(); n.users.Clear(); }
            nets.Clear(); ringNet = null; added.Clear(); dirty.Clear(); pending.Clear();
            _ = RingNet;
            var all = Grid.all;
            for (int i = 0; i < all.Count; i++) { var b = all[i]; b.heatNet = null; b.heatSlot = -1; }
            for (int i = 0; i < all.Count; i++) { var b = all[i]; if (LiveNode(b) && b.heatNet == null) Flood(b); }
            for (int i = 0; i < all.Count; i++) { var b = all[i]; if (!IsNode(b) && NeedOf(b) > 0f) Place(b, NetFor(b)); }
        }

        // one connected set of nodes; it is the ring's network when any of them sits in the ring
        static void Flood(Building start)
        {
            int link = Mathf.CeilToInt(LinkM);
            var n = new Net { Id = ++netIds };
            bool ring = false;
            q.Clear(); q.Enqueue(start); start.heatNet = n;
            var got = new List<Building>(); // rebuilds only (never per step)
            while (q.Count > 0)
            {
                var b = q.Dequeue(); got.Add(b); NodesFlooded++;
                if (InRing(b)) ring = true;
                for (int x = -link; x <= link; x++)
                    for (int y = -link; y <= link; y++)
                    {
                        var o = Grid.At(b.origin + new Vector2Int(x, y));
                        if (o == null || o == b || !LiveNode(o) || o.heatNet == n || !Linked(o.origin, b.origin)) continue;
                        // a Tap links only through a Shaft (two Taps side by side on the Engine are joined by the ring, not each other)
                        if (o is Tap && b is Tap) continue;
                        if (o.heatNet != null && o.heatNet != n) { if (o.heatNet == ringNet) ring = true; continue; }
                        o.heatNet = n; q.Enqueue(o);
                    }
            }
            var into = ring ? RingNet : n;
            if (!ring) nets.Add(n);
            foreach (var b in got) { b.heatNet = into; into.nodes.Add(b); if (b is Tap t) into.taps.Add(t); }
        }

        // ---- the step ----
        // Sim.TickBuildings (heat on): the networks first, from what their users asked last step; then each awake user asks again.
        public static void Step(float dt)
        {
            Ensure();
            float ringHeat = RingHeat, tapHeat = TapHeat;
            for (int i = 0; i < nets.Count; i++)
            {
                var n = nets[i];
                n.asked = n.askAcc; n.askAcc = 0f;
                float made = n.ring ? ringHeat : 0f; int giving = 0;
                for (int k = 0; k < n.taps.Count; k++) if (n.taps[k].CanGive) { made += tapHeat; giving++; }
                n.made = made;
                float was = n.share;
                n.share = n.asked > 0f ? Mathf.Min(1f, made / n.asked) : made > 0f ? 1f : 0f;
                // the Taps give what the ring does not: shared evenly, coal burnt in step with it
                float rest = Mathf.Max(0f, Mathf.Min(made, n.asked) - (n.ring ? ringHeat : 0f));
                float each = giving > 0 ? rest / giving : 0f;
                for (int k = 0; k < n.taps.Count; k++) { var t = n.taps[k]; t.Give(t.CanGive ? each : 0f, dt); }
                if (was <= 0f && n.share > 0f) for (int k = 0; k < n.users.Count; k++) n.users[k].Wake(); // heat back: the users run again
            }
        }
        // an awake user ticks: it asks for its need this step
        public static void Ask(Building b) { var n = b.heatNet; if (n != null) n.askAcc += b.heatNeed; }

        // Power.At with heat on: what share this building runs at
        public static float At(Building b)
        {
            if (b.heatNet != null) return b.heatNet.share;
            return b.heatNeed > 0f || NeedOf(b) > 0f ? 0f : 1f;
        }
        public static bool NoHeat(Building b) => On && b.heatNet == null && NeedOf(b) > 0f;
        // the network a Shaft, Tap or user is on (null = none)
        public static Net NetOf(Building b) { Ensure(); return b?.heatNet; }

        // ---- the Tap places: marked sites on the Engine's open side (data: Resources/Data/tap_places.csv, side,offset) ----
        static List<(int side, int offset)> places;
        public static IReadOnlyList<(int side, int offset)> PlaceData
        {
            get
            {
                if (places != null) return places;
                places = new List<(int, int)>();
                var ta = Resources.Load<TextAsset>("Data/tap_places");
                if (ta != null)
                    foreach (var line in ta.text.Split('\n'))
                    {
                        var c = line.Trim().Split(',');
                        if (c.Length < 2 || !int.TryParse(c[0], out var s) || !int.TryParse(c[1], out var o)) continue;
                        places.Add((s & 3, o));
                    }
                if (places.Count == 0) Debug.LogError("Heat: Resources/Data/tap_places.csv is missing or empty: no Tap places");
                return places;
            }
        }
        // a place's tile: one tile out of the face, offset along it (the face runs left to right as you look at the Engine)
        public static Vector2Int PlaceTile(int side, int offset)
        {
            var d = Grid.Dirs[side & 3]; var along = new Vector2Int(-d.y, d.x);
            return d * (EngineCore.R + 1) + along * offset;
        }
        // locked: only the Engine's first side (the side open at the start) carries Tap places now
        public static bool SideLocked(int side) => side != 2;
        public static bool IsTapPlace(Vector2Int t)
        {
            foreach (var (s, o) in PlaceData) if (!SideLocked(s) && PlaceTile(s, o) == t) return true;
            return false;
        }
        public static IEnumerable<Vector2Int> TapPlaces() { foreach (var (s, o) in PlaceData) if (!SideLocked(s)) yield return PlaceTile(s, o); }
        public const string OffPlace = "A Tap goes on a Tap place: the marked sites on the Engine's first side";
    }
}
