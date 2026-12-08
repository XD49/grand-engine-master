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
    // Networks change only when a Shaft or Tap does, and only round it: a node joining links and merges; a node leaving floods
    // its kept links only when it may have cut its network (C1-4 review). The step costs by networks and awake users (each awake
    // user adds its need as it ticks), never by Shafts, and makes no garbage; networks are pooled.
    // heat_amount_on 0: every building runs at full (DEL-1: the old warm-ring rules in Power.At are gone).
    public static class Heat
    {
        public static int OnForTest = -1; // tests: 1 = on, 0 = off, -1 = the knob
        static readonly KnobF kOn = new KnobF("heat_amount_on", 1);
        public static bool On => OnForTest >= 0 ? OnForTest == 1 : kOn.I == 1;

        static readonly KnobF kRingHeat = new KnobF("heat_ring_heat", 30), kRingM = new KnobF("heat_ring_m", 12),
            kTapHeat = new KnobF("heat_tap_heat", 90), kArea = new KnobF("heat_shaft_area", 5), kLink = new KnobF("heat_shaft_link_m", 7.5f);
        public static float RingHeat => Ring1.Plain ? 0f : kRingHeat.V; // BASE-0: no engine, so no free heat ring round where it stood (shafts, the heat layer, build links)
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
                case BurnerDrill bd: return bd.HeatFed ? nBigDrill.V : nBurnerDrill.V; // C1-5: the heat drill is a heat-fed BurnerDrill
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
            internal float askAcc; internal bool dead, recount;
            public int Id;
        }
        static readonly List<Net> nets = new List<Net>();
        public static IReadOnlyList<Net> Nets => nets;
        static readonly Stack<Net> pool = new Stack<Net>(); // C1-4 review: networks are reused, a rebuild makes no garbage
        static Net ringNet;
        public static Net RingNet { get { if (ringNet == null) { ringNet = NewNet(); ringNet.ring = true; } return ringNet; } }
        static int netIds;
        public static int Rebuilds, FullRebuilds, NodesFlooded; // proof counters (tests, the stress map)
        public static int Version; // PF-4 item 14: moves when a node joins or leaves, a network's heat starts or stops, or all is rebuilt (the heat view redraws on it)

        static bool full = true; static int kv = -1;
        static int askNo;   // the step number users ask under (Ask stamps it; a rebuilt network counts its ask from it)
        static int stamp;   // flood marks

        public static bool IsNode(Building b) => b is Tap || b is GroundShaft;

        public static void Reset()
        {
            foreach (var n in nets) Clean(n);
            nets.Clear(); ringNet = null; full = true; kv = -1; Version++;
        }

        static Net NewNet()
        {
            var n = pool.Count > 0 ? pool.Pop() : new Net();
            n.ring = false; n.dead = false; n.recount = true; n.made = n.asked = n.share = n.askAcc = 0f; n.Id = ++netIds;
            nets.Add(n);
            return n;
        }
        static void Clean(Net n) { n.nodes.Clear(); n.taps.Clear(); n.users.Clear(); n.dead = true; }
        static void Kill(Net n)
        {
            if (n == ringNet) return;
            Clean(n); nets.Remove(n); pool.Push(n);
        }

        // Grid.Register / Unregister / Wreck / Repair call these. The networks change at once, and only round the building:
        // a node joins (and merges) the networks it links to; a node leaving floods only when it may have cut its network in two.
        // With heat off nothing is kept: the next switch on rebuilds all (a knob flip does too).
        public static void Added(Building b)
        {
            if (IsNode(b)) Version++;
            if (!On || full) { full = true; return; }
            if (IsNode(b)) Join(b);
            else if (NeedOf(b) > 0f) Place(b, NetFor(b));
        }
        public static void Removed(Building b)
        {
            if (IsNode(b)) Version++;
            if (!On || full) { full = true; return; }
            if (IsNode(b)) Leave(b);
            else Unplace(b);
        }
        // a node wrecked or mended: a wrecked Shaft links nothing, a wrecked Tap gives nothing
        public static void Changed(Building b)
        {
            if (!IsNode(b)) return;
            Version++;
            if (!On || full) { full = true; return; }
            if (b.wrecked) Leave(b); else Join(b);
        }

        static void Unplace(Building u)
        {
            var n = u.heatNet; if (n == null) return;
            int i = u.heatSlot;
            if (i >= 0 && i < n.users.Count && n.users[i] == u)
            {
                var last = n.users[n.users.Count - 1]; n.users[i] = last; last.heatSlot = i; n.users.RemoveAt(n.users.Count - 1);
            }
            n.recount = true;
            u.heatNet = null; u.heatSlot = -1;
        }
        static void Place(Building u, Net n)
        {
            u.heatNeed = NeedOf(u);
            if (n == null || u.heatNeed <= 0f) { u.heatNet = null; u.heatSlot = -1; return; }
            u.heatNet = n; u.heatSlot = n.users.Count; n.users.Add(u); n.recount = true;
            if (n.share > 0f) u.Wake();
        }
        static void AddNode(Building b, Net n)
        {
            b.heatNet = n; b.heatSlot = n.nodes.Count; n.nodes.Add(b);
            if (b is Tap t) n.taps.Add(t);
        }
        static void RemoveNode(Building b)
        {
            var n = b.heatNet; if (n == null) return;
            int i = b.heatSlot;
            if (i >= 0 && i < n.nodes.Count && n.nodes[i] == b)
            {
                var last = n.nodes[n.nodes.Count - 1]; n.nodes[i] = last; last.heatSlot = i; n.nodes.RemoveAt(n.nodes.Count - 1);
            }
            if (b is Tap t) n.taps.Remove(t);
            b.heatNet = null; b.heatSlot = -1;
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

        // ---- Ring 1 R1: point heat sources in this same field (the home heat source, the bunk's warm spot; R5's field burner) ----
        // pos, warm radius r, heat number (sheet section 7: what draws visits; 0 = warm but calls nothing). Ring1.SetHeat fills it
        // when a world is built. WarmAt is the one question the player's warmth (R2) and the visits (R6) ask.
        public struct Point { public Vector3 pos; public float r, heat; public string name; }
        public static readonly List<Point> Points = new List<Point>();
        public static bool WarmAt(Vector3 w)
        {
            for (int i = 0; i < Points.Count; i++) { var d = Points[i].pos - w; d.y = 0f; if (Points[i].r > 0f && d.sqrMagnitude <= Points[i].r * Points[i].r) return true; }
            return !Ring1.On && InRing(Grid.ToTile(w)); // R6b (Lead): in ring 1 only the heat points warm; the old tile ring does not
        }
        // HARD-1: is any point covering w giving off heat (heat > 0)? The bunk's spot covers but gives none (build rule 1: ask what
        // the field gives off here, never what the source is)
        public static bool HotAt(Vector3 w)
        {
            for (int i = 0; i < Points.Count; i++) { var d = Points[i].pos - w; d.y = 0f; if (Points[i].r > 0f && Points[i].heat > 0f && d.sqrMagnitude <= Points[i].r * Points[i].r) return true; }
            return !Ring1.On && InRing(Grid.ToTile(w));
        }
        static bool Linked(Vector2Int a, Vector2Int b) => (a - b).sqrMagnitude <= LinkM * LinkM + 1e-3f;
        static bool LiveNode(Building b) => IsNode(b) && !b.wrecked && b.Alive;
        // PF-5 item 2: would a Tap or Shaft placed at this tile have heat now? Read only (the ghost asks). As Join would put it: in the
        // ring = the ring's network (it makes RingHeat); else the networks of the live nodes in link reach (not Tap to Tap), merged:
        // heat if any of them makes heat now. A fresh Tap gives nothing itself until it has coal.
        public static bool WouldHeat(BKind k, Vector2Int at)
        {
            if (!On || (k != BKind.Tap && k != BKind.Shaft)) return false;
            Ensure();
            if (InRing(at)) return true;
            int link = Mathf.CeilToInt(LinkM);
            for (int x = -link; x <= link; x++)
                for (int y = -link; y <= link; y++)
                {
                    var t = at + new Vector2Int(x, y);
                    var o = Grid.At(t);
                    if (o == null || o.origin != t || !LiveNode(o) || (k == BKind.Tap && o is Tap) || !Linked(at, t)) continue;
                    if (o.heatNet != null && o.heatNet.made > 0f) return true;
                }
            return false;
        }
        // two live nodes in reach link, except two Taps (side by side on the Engine they are joined by the ring, not each other)
        static bool Links(Building a, Building b) => a != b && LiveNode(b) && !(a is Tap && b is Tap) && Linked(a.origin, b.origin);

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

        // a node's links: the live nodes in reach (both = also add itself to theirs: a node joining a built graph)
        static void FindLinks(Building b, bool both)
        {
            if (b.heatLinks == null) b.heatLinks = new List<Building>(8); else b.heatLinks.Clear();
            int link = Mathf.CeilToInt(LinkM);
            for (int x = -link; x <= link; x++)
                for (int y = -link; y <= link; y++)
                {
                    var o = Grid.At(b.origin + new Vector2Int(x, y));
                    if (o == null || !Links(b, o) || o.origin != b.origin + new Vector2Int(x, y)) continue;
                    b.heatLinks.Add(o);
                    if (both) { if (o.heatLinks == null) o.heatLinks = new List<Building>(8); o.heatLinks.Add(b); }
                }
        }
        static void DropLinks(Building b)
        {
            if (b.heatLinks == null) return;
            foreach (var o in b.heatLinks) o.heatLinks?.Remove(b);
            b.heatLinks.Clear();
        }

        // ---- changes, local ----
        static readonly List<Building> scratch = new List<Building>(), scratchU = new List<Building>(), seeds = new List<Building>();
        static readonly List<Net> scratchN = new List<Net>();
        static readonly Queue<Building> q = new Queue<Building>();

        // a live node joins: it links to the nodes in reach and merges their networks (into the ring's, else the biggest)
        static void Join(Building b)
        {
            if (b.heatNet != null || !LiveNode(b)) return;
            Rebuilds++;
            FindLinks(b, true);
            b.heatRing = InRing(b);
            Net into = b.heatRing ? RingNet : null;
            scratchN.Clear();
            foreach (var o in b.heatLinks)
            {
                var m = o.heatNet; if (m == null || scratchN.Contains(m)) continue;
                scratchN.Add(m);
                if (into == null || (into != ringNet && (m == ringNet || m.nodes.Count > into.nodes.Count))) into = m;
            }
            if (into == null) into = NewNet();
            foreach (var m in scratchN) if (m != into) Merge(m, into);
            AddNode(b, into); into.recount = true; NodesFlooded++;
            // the users its area now reaches
            if (b is GroundShaft)
            {
                int r = AreaHalf;
                for (int x = -r; x <= r; x++)
                    for (int y = -r; y <= r; y++)
                    {
                        var u = Grid.At(b.origin + new Vector2Int(x, y));
                        if (u != null && !IsNode(u) && u.heatNet == null && u.Alive && NeedOf(u) > 0f) Place(u, NetFor(u));
                    }
            }
        }
        static void Merge(Net from, Net into)
        {
            bool wake = from.share <= 0f && into.share > 0f;
            foreach (var b in from.nodes) AddNode(b, into);
            foreach (var u in from.users) { u.heatNet = into; u.heatSlot = into.users.Count; into.users.Add(u); if (wake) u.Wake(); }
            into.askAcc += from.askAcc; into.recount |= from.recount;
            from.nodes.Clear(); from.taps.Clear(); from.users.Clear();
            Kill(from);
        }

        // a node leaves (removed or wrecked). Its network floods again only if it may be cut: the node had two or more links
        // (or its network is the ring's), and a flood from one of its links does not reach the others (or the ring). The flood
        // walks the kept links (no grid lookups) and stops as soon as every link is reached.
        static void Leave(Building b)
        {
            var n = b.heatNet;
            seeds.Clear(); if (b.heatLinks != null) seeds.AddRange(b.heatLinks);
            DropLinks(b);
            if (n == null) return;
            Rebuilds++;
            RemoveNode(b);
            n.recount = true;
            if (!n.ring && n.nodes.Count == 0)
            {
                scratchU.Clear(); scratchU.AddRange(n.users); Kill(n);
                foreach (var u in scratchU) { u.heatNet = null; u.heatSlot = -1; if (u.Alive) Place(u, NetFor(u)); }
                return;
            }
            bool whole = n.ring ? ReachedFromRing(n) : seeds.Count <= 1 || ReachedFrom(seeds[0]);
            if (whole)
            {
                // still one network: only the users in its area may have lost their cover
                if (b is GroundShaft) ReplaceUsersNear(b.origin, n);
                return;
            }
            // cut: the nodes no longer joined (to the ring, or to each other) flood into networks of their own
            if (n.ring)
            {
                scratch.Clear(); scratch.AddRange(n.nodes);
                foreach (var o in scratch) if (o.heatMark != stamp) RemoveNode(o);
                foreach (var o in scratch) if (o.heatNet == null) FloodNew(o);
                scratchU.Clear(); scratchU.AddRange(n.users);
                foreach (var u in scratchU) { Unplace(u); if (u.Alive) Place(u, NetFor(u)); }
            }
            else
            {
                scratch.Clear(); scratch.AddRange(n.nodes);
                scratchU.Clear(); scratchU.AddRange(n.users);
                float was = n.share;
                foreach (var o in scratch) { o.heatNet = null; o.heatSlot = -1; }
                Kill(n);
                foreach (var o in scratch) if (o.heatNet == null) FloodNew(o, was);
                foreach (var u in scratchU) { u.heatNet = null; u.heatSlot = -1; if (u.Alive) Place(u, NetFor(u)); }
            }
        }
        static void ReplaceUsersNear(Vector2Int at, Net n)
        {
            int r = AreaHalf;
            for (int x = -r; x <= r; x++)
                for (int y = -r; y <= r; y++)
                {
                    var u = Grid.At(at + new Vector2Int(x, y));
                    if (u == null || IsNode(u) || u.heatNet != n || scratchU.Contains(u)) continue;
                    scratchU.Add(u);
                }
            foreach (var u in scratchU) { Unplace(u); Place(u, NetFor(u)); }
            scratchU.Clear();
        }
        // a flood from one node over the kept links; true when every seed is reached (it stops then)
        static bool ReachedFrom(Building start)
        {
            stamp++; int left = seeds.Count, seen = 1; // start is seeds[0]
            q.Clear(); q.Enqueue(start); start.heatMark = stamp;
            while (q.Count > 0)
            {
                var b = q.Dequeue(); NodesFlooded++;
                foreach (var o in b.heatLinks)
                {
                    if (o.heatMark == stamp) continue;
                    o.heatMark = stamp; q.Enqueue(o);
                    if (seeds.Contains(o) && ++seen >= left) { q.Clear(); return true; }
                }
            }
            return seen >= left;
        }
        // the ring's network: a flood from every node in the ring must reach every seed (it runs to the end when one is cut,
        // so the marks then say which nodes are still joined)
        static bool ReachedFromRing(Net n)
        {
            stamp++; q.Clear();
            foreach (var o in n.nodes) if (o.heatRing) { o.heatMark = stamp; q.Enqueue(o); }
            int left = 0; foreach (var s in seeds) if (s.heatNet == n && s.heatMark != stamp) left++;
            if (left == 0) return true;
            int seen = 0;
            while (q.Count > 0)
            {
                var b = q.Dequeue(); NodesFlooded++;
                foreach (var o in b.heatLinks)
                {
                    if (o.heatMark == stamp) continue;
                    o.heatMark = stamp; q.Enqueue(o);
                    if (seeds.Contains(o)) seen++;
                }
            }
            return seen >= left;
        }
        // one connected set of nodes not yet in a network; it is the ring's network when any of them sits in the ring
        static readonly List<Building> got = new List<Building>();
        static void FloodNew(Building start, float share = 0f)
        {
            got.Clear(); q.Clear(); q.Enqueue(start); stamp++; start.heatMark = stamp;
            bool ring = false;
            while (q.Count > 0)
            {
                var b = q.Dequeue(); got.Add(b); NodesFlooded++;
                if (b.heatRing) ring = true;
                foreach (var o in b.heatLinks)
                {
                    if (o.heatMark == stamp || o.heatNet != null) { if (o.heatNet == ringNet && ringNet != null) ring = true; continue; }
                    o.heatMark = stamp; q.Enqueue(o);
                }
            }
            var into = ring ? RingNet : NewNet();
            if (!ring) into.share = share; // a cut piece starts at the share it had: no step at full share before it counts its ask
            foreach (var b in got) AddNode(b, into);
            into.recount = true;
        }

        // ---- the knobs that shape the networks: only these force a full rebuild (C1-4 review: not every slider move) ----
        static readonly float[] sig = new float[18], sigNew = new float[18];
        static bool KnobsMoved()
        {
            sigNew[0] = RingHeat; sigNew[1] = RingM; sigNew[2] = LinkM; sigNew[3] = AreaHalf; sigNew[4] = EngineCore.Half;
            sigNew[5] = nDrill.V; sigNew[6] = nBigDrill.V; sigNew[7] = nFitter.V; sigNew[8] = nLab.V; sigNew[9] = nArm.V; sigNew[10] = nBurnerDrill.V;
            sigNew[11] = nSmelter.V; sigNew[12] = nBelt.V; sigNew[13] = nChest.V; sigNew[14] = nForge.V; sigNew[15] = nTurret.V; sigNew[16] = nBurnerArm.V;
            sigNew[17] = kOn.V;
            bool moved = false;
            for (int i = 0; i < sig.Length; i++) if (sig[i] != sigNew[i]) { moved = true; sig[i] = sigNew[i]; }
            return moved;
        }

        public static void Ensure()
        {
            if (kv != Knobs.Version) { kv = Knobs.Version; if (KnobsMoved()) full = true; }
            if (full) Full();
        }

        static void Full()
        {
            full = false; FullRebuilds++; Version++;
            KnobsMoved();
            foreach (var n in nets) { Clean(n); if (n != ringNet) pool.Push(n); }
            nets.Clear(); ringNet = null;
            _ = RingNet;
            var all = Grid.all;
            for (int i = 0; i < all.Count; i++) { var b = all[i]; b.heatNet = null; b.heatSlot = -1; b.heatLinks?.Clear(); }
            for (int i = 0; i < all.Count; i++) { var b = all[i]; if (LiveNode(b)) { FindLinks(b, false); b.heatRing = InRing(b); } }
            for (int i = 0; i < all.Count; i++) { var b = all[i]; if (LiveNode(b) && b.heatNet == null) FloodNew(b); }
            for (int i = 0; i < all.Count; i++) { var b = all[i]; if (!IsNode(b) && NeedOf(b) > 0f) Place(b, NetFor(b)); }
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
                if (n.recount)
                {
                    // a network that changed counts its ask again from its users (those that asked since the last step)
                    float a = 0f; for (int k = 0; k < n.users.Count; k++) { var u = n.users[k]; if (u.heatAskAt == askNo) a += u.heatNeed; }
                    n.askAcc = a; n.recount = false;
                }
                n.asked = n.askAcc; n.askAcc = 0f;
                float made = n.ring ? ringHeat : 0f; int giving = 0;
                for (int k = 0; k < n.taps.Count; k++) if (n.taps[k].CanGive) { made += tapHeat; giving++; }
                if ((n.made > 0f) != (made > 0f)) Version++; // its heat started or stopped: the heat view redraws
                n.made = made;
                float was = n.share;
                n.share = n.asked > 0f ? Mathf.Min(1f, made / n.asked) : made > 0f ? 1f : 0f;
                // the Taps give what the ring does not: shared evenly, coal burnt in step with it
                float rest = Mathf.Max(0f, Mathf.Min(made, n.asked) - (n.ring ? ringHeat : 0f));
                float each = giving > 0 ? rest / giving : 0f;
                for (int k = 0; k < n.taps.Count; k++) { var t = n.taps[k]; t.Give(t.CanGive ? each : 0f, dt); }
                if (was <= 0f && n.share > 0f) for (int k = 0; k < n.users.Count; k++) n.users[k].Wake(); // heat back: the users run again
            }
            askNo++;
        }
        // an awake user ticks: it asks for its need this step
        public static void Ask(Building b) { b.heatAskAt = askNo; var n = b.heatNet; if (n != null) n.askAcc += b.heatNeed; }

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
        public static bool SideLocked(int side) => side != 2 || Ring1.Plain; // BASE-0: no engine, so no Tap places at all on a plain start
        public static bool IsTapPlace(Vector2Int t)
        {
            foreach (var (s, o) in PlaceData) if (!SideLocked(s) && PlaceTile(s, o) == t) return true;
            return false;
        }
        public static IEnumerable<Vector2Int> TapPlaces() { foreach (var (s, o) in PlaceData) if (!SideLocked(s)) yield return PlaceTile(s, o); }
        public const string OffPlace = "A Tap goes on a Tap place: the marked sites on the Engine's first side";
    }
}
