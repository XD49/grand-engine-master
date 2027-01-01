using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // ENEMY-GROUND-1 contract 1: the ONE answer to "is this spot closed to a machine, and how slow is it there". Every kind of machine
    // asks the same call and says what it is in data (GroundFeet); nothing here knows a kind by name. The land is read only through the
    // land's own calls (GroundData, his mover's rules), never its size or a fixed place, so a bigger land needs no change here.
    // A scene does not answer for the machines any more: it only hands over its solids (SwarmSolids.Hand).

    /// <summary>What a kind of machine is to the ground: numbers only. Share 1 = as the player, 0 = none.</summary>
    public struct GroundFeet
    {
        public float SnowShare, SlopeShare;
        /// <summary>open water deeper than this (m) is closed; 0 = water never closes</summary>
        public float WaterCloseM;
        /// <summary>how hard it packs the snow it walks on: the share of the loose snow one pass presses down (his own pass: his pack rule); 0 = leaves the snow as it is</summary>
        public float PackShare;
        /// <summary>it presses in steps this long (m): the ground is redrawn once a step, not every frame. Keep it under half the body's length, then the step is under the body; 0 = every frame</summary>
        public float PackEveryM;
        /// <summary>his SLOPE-50 stretch counts for it too</summary>
        public bool Stretch;
        /// <summary>used only where there is no mover to read the rules from: the uphill slowing per metre up a metre</summary>
        public float PlainClimbSlow;
    }

    /// <summary>where a machine's pressing stands: the ground it covered and has not pressed yet (one for each machine that packs)</summary>
    public struct PackTrail { public Vector3 From, Last; public bool On; }

    public sealed class SwarmGround
    {
        public IGroundHost Host; MoveBody mover; Walker moverOf;
        public SwarmGround() { } public SwarmGround(IGroundHost host) { Host = host; }
        /// <summary>the player's mover (his rules and his packed snow are read from it, never changed)</summary>
        public MoveBody Mover { get { var pl = Host != null ? Host.Player : null; if (pl && (!mover || moverOf != pl)) { moverOf = pl; mover = pl.GetComponent<MoveBody>(); } return mover; } }
        public bool HasRules { get { var mb = Mover; return mb && mb.Settings && mb.Spec != null; } }

        /// <summary>true = no way through: off the land, inside a solid a scene handed over, inside what the older hook closes, or in too deep water</summary>
        public bool Closed(float x, float z, in GroundFeet f, System.Func<float, float, bool> blocked = null)
        {
            var g = Host.Ground; if (!g.Contains(x, z)) return true;
            if (blocked != null && blocked(x, z)) return true;
            if (SwarmSolids.Count > 0 && SwarmSolids.At(x, z, g)) return true;
            return WaterCloses(x, z, f);
        }
        /// <summary>the water part of Closed, alone: for a kind that meets walls and rocks its own way (the charger breaks them) but is stopped by deep water like the rest</summary>
        public bool WaterCloses(float x, float z, in GroundFeet f) => f.WaterCloseM > 0f && Host.Ground.WaterDepth(x, z) > f.WaterCloseM;
        /// <summary>a machine that packs went from a to b this frame: pressed once PackEveryM is behind it. Returns the points pressed</summary>
        public int Tread(ref PackTrail t, Vector3 a, Vector3 b, float halfWideM, in GroundFeet f, int who)
        {
            DiscMs = 0f; if (f.PackShare <= 0f) { t.On = false; return 0; }
            if (!t.On || Far(t.Last, a) > 0.5f) { t.From = a; t.On = true; } // it was put somewhere else: a new trail
            t.Last = b; if (Far(t.From, b) < f.PackEveryM) return 0; int k = Press(t.From, b, halfWideM, f, who); t.From = b; return k;
        }
        /// <summary>it stands: what is left of the trail is pressed</summary>
        public int TreadEnd(ref PackTrail t, float halfWideM, in GroundFeet f, int who) { DiscMs = 0f; if (!t.On) return 0; t.On = false; return Press(t.From, t.Last, halfWideM, f, who); }
        static float Far(Vector3 a, Vector3 b) => new Vector2(b.x - a.x, b.z - a.z).magnitude;
        public float DiscMs { get; private set; } // read-out (gates): the drawn part of the last press, ms
        readonly PackRules press = new PackRules();
        /// <summary>it went from a to b: the snow under it is pressed, in the one snow layer, by his own pack rule and drawn by his own prints, only as hard as its kind packs. who = its own number (one pass each). Returns the points pressed</summary>
        public int Press(Vector3 a, Vector3 b, float halfWideM, in GroundFeet f, int who)
        {
            var mb = Mover; if (f.PackShare <= 0f || !mb || mb.Pack == null || !mb.Settings) return 0; press.passShare = f.PackShare; press.density = mb.Settings.pack.density; press.passGap = mb.Settings.pack.passGap;
            DiscMs = 0f; float now = mb.Clock != null ? mb.Clock() : Time.time; int n = Mathf.Max(1, Mathf.CeilToInt(new Vector2(b.x - a.x, b.z - a.z).magnitude / 0.4f)), hit = 0, since = 0;
            float len = new Vector2(b.x - a.x, b.z - a.z).magnitude; int discs = Mathf.Max(1, Mathf.CeilToInt(len / (0.75f * halfWideM))), done = 0; // the drawn discs overlap more loosely than the points (each costs about 1 ms): three quarters of the half width apart, the edge waves by a few cm
            for (int i = 1; i <= n; i++)
            {
                var p = Vector3.Lerp(a, b, i / (float)n); int k = mb.Pack.Pass(press, who, p.x, p.z, halfWideM, now); hit += k; since += k;
                if (since > 0 && i * discs >= (done + 1) * n && mb.Prints && mb.Prints.Data != null) { since = 0; done = i * discs / n; long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); mb.Prints.PressDisc(p.x, p.z, halfWideM, Host.Ground.SurfaceHeight(p.x, p.z) - LooseDepth(p.x, p.z)); DiscMs += (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency; }
            }
            return hit;
        }
        public float LooseDepth(float x, float z) { var mb = Mover; return mb && mb.Pack != null ? mb.Pack.LooseDepth(x, z) : Host.Ground.LooseDepth(x, z); }
        /// <summary>his own snow rule at a spot, 0.1..1, before any share</summary>
        public float SnowRule(float x, float z) => SnowRuleAt(LooseDepth(x, z));
        public float SnowRuleAt(float depth)
        {
            var mb = Mover; if (mb && mb.Settings && mb.Spec != null) return Mathf.Clamp(MoveRules.Ground(mb.Settings.ground, mb.Spec, depth, GroundKind.FrozenSoil).Speed, 0.1f, 1f);
            var ws = Host != null && Host.Player ? Host.Player.Settings : null; return ws != null ? Mathf.Clamp(Walker.SnowSlow(depth, ws.kneeDepth, ws.waistDepth, ws.deepSnowFactor), 0.1f, 1f) : 1f;
        }
        /// <summary>the part of its speed the snow leaves it at a spot</summary>
        public float Snow(float x, float z, in GroundFeet f) => Mathf.Lerp(1f, SnowRule(x, z), Mathf.Clamp01(f.SnowShare));
        /// <summary>the part of its speed a rise (m up over run m) leaves it; never under 0.25 (a machine is never refused where its own map lets it go)</summary>
        public float Uphill(float rise, float run, in GroundFeet f)
        {
            var mb = Mover; if (!mb || !mb.Settings || mb.Spec == null) return Mathf.Clamp(1f - f.PlainClimbSlow * rise / run, 0.4f, 1f);
            float deg = Mathf.Atan2(rise, run) * Mathf.Rad2Deg; if (f.Stretch) deg /= Mathf.Max(0.1f, mb.Stretch);
            MoveRules.Slope(mb.Settings.slope, mb.Spec, deg, out float sp, out _, out bool refused, out _);
            if (refused) sp = Mathf.Min(0.25f, mb.Settings.slope.scrambleSpeed);
            return Mathf.Lerp(1f, Mathf.Clamp(sp, 0.25f, 1f), Mathf.Clamp01(f.SlopeShare));
        }
        /// <summary>the whole question for one step: the part of its speed left at a spot, heading along (dx, dz) (a unit way), looking run m ahead for the rise</summary>
        public float Speed(float x, float z, float dx, float dz, float run, in GroundFeet f)
        {
            float k = f.SnowShare > 0f ? Snow(x, z, f) : 1f;
            if (f.SlopeShare > 0f) { float rise = Host.Ground.SurfaceHeight(x + dx * run, z + dz * run) - Host.Ground.SurfaceHeight(x, z); if (rise > 0f) k *= Uphill(rise, run, f); }
            return k;
        }
    }

    /// <summary>How a handed-over solid closes a spot (data, so a scene picks the rule that fits what it hands over).</summary>
    public struct SolidRule
    {
        /// <summary>true: closed where its top stands more than OverM over the ground (rocks: they reach under the ground). false: closed where it stands in the body band (walls, wrecks, banks)</summary>
        public bool ByTop;
        public float OverM, ReachM, BandMidM, BandHalfM;
        /// <summary>a wall, a wreck's steel, a bank: anything in the band 0.35 to 0.95 m over the ground, a body's half width round the spot</summary>
        public static SolidRule Body => new SolidRule { ReachM = 0.45f, BandMidM = 0.65f, BandHalfM = 0.3f };
        /// <summary>a rock: its top more than 0.5 m over the ground, at the spot or half a body to a side</summary>
        public static SolidRule Rock => new SolidRule { ByTop = true, OverM = 0.5f, ReachM = 0.45f };
    }

    // The solids the scenes hand over: every kind of machine reads the same list. Nothing handed over = nothing closed here (as before).
    public static class SwarmSolids
    {
        sealed class Set { public Object Owner; public string Name; public Transform Root; public Collider[] Cols; public SolidRule Rule; public System.Func<Collider, bool> Skip; public Bounds Box; public bool Cell; }
        static readonly List<Set> sets = new List<Set>(); static readonly Collider[] hits = new Collider[64];
        public static int Count => sets.Count;
        /// <summary>goes up at every change; a machine map reads its ground again when it does</summary>
        public static int Version { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { sets.Clear(); Version = 0; changes.Clear(); }
        // MAP-READ-1: where each change was, so that a map being read asks only those cells again
        const int Remembered = 256; static readonly Queue<Bounds> changes = new Queue<Bounds>();
        static void Change(Bounds b) { Version++; changes.Enqueue(b); if (changes.Count > Remembered) changes.Dequeue(); }
        /// <summary>the boxes of every change after this version; false: too many since then to remember</summary>
        public static bool ChangedSince(int version, List<Bounds> into)
        {
            into.Clear(); int n = Version - version; if (n < 0 || n > changes.Count) return false; int skip = changes.Count - n; foreach (var b in changes) if (skip-- <= 0) into.Add(b); return true;
        }

        /// <summary>every solid under root (or only cols, if given). skip = one of them that is open to machines. The same owner and name hands over anew.</summary>
        public static void Hand(Object owner, string name, Transform root, Collider[] cols, SolidRule rule, System.Func<Collider, bool> skip = null)
        {
            Drop(owner, name); if (cols == null) cols = root ? root.GetComponentsInChildren<Collider>(true) : new Collider[0];
            Physics.SyncTransforms(); bool any = false; var b = new Bounds();
            foreach (var c in cols) { if (!c || c.isTrigger || !c.enabled || !c.gameObject.activeInHierarchy) continue; if (!any) { b = c.bounds; any = true; } else b.Encapsulate(c.bounds); }
            if (!any) return; b.Expand(2f * rule.ReachM + 0.1f);
            sets.Add(new Set { Owner = owner, Name = name, Root = root, Cols = cols, Rule = rule, Skip = skip, Box = b }); Change(b);
        }
        /// <summary>one closed square of ground (a place kept free, such as a bench spot)</summary>
        public static void HandCell(Object owner, string name, Vector3 at, float halfM)
        {
            Drop(owner, name); sets.Add(new Set { Owner = owner, Name = name, Cell = true, Box = new Bounds(at, new Vector3(halfM * 2f, 0f, halfM * 2f)) }); Change(sets[sets.Count - 1].Box);
        }
        public static void Drop(Object owner, string name = null)
        {
            for (int i = sets.Count - 1; i >= 0; i--) if (sets[i].Owner == owner && (name == null || sets[i].Name == name)) { var b = sets[i].Box; sets.RemoveAt(i); Change(b); }
        }
        /// <summary>is this spot inside a handed-over solid (the land's height is asked of the land)</summary>
        public static bool At(float x, float z, IGroundQuery land)
        {
            float ground = land.SurfaceHeight(x, z);
            foreach (var s in sets)
            {
                if (!s.Owner) continue; var b = s.Box; if (x < b.min.x || x > b.max.x || z < b.min.z || z > b.max.z) continue;
                if (s.Cell) return true;
                if (s.Rule.ByTop) { float r = s.Rule.ReachM; if (Top(s, x, z, land) || Top(s, x + r, z, land) || Top(s, x - r, z, land) || Top(s, x, z + r, land) || Top(s, x, z - r, land)) return true; continue; }
                int n = Physics.OverlapBoxNonAlloc(new Vector3(x, ground + s.Rule.BandMidM, z), new Vector3(s.Rule.ReachM, s.Rule.BandHalfM, s.Rule.ReachM), hits, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++) { var c = hits[i]; if (c && Mine(s, c) && (s.Skip == null || !s.Skip(c))) return true; }
            }
            return false;
        }
        static bool Mine(Set s, Collider c) => s.Root ? c.transform.IsChildOf(s.Root) : System.Array.IndexOf(s.Cols, c) >= 0;
        static bool Top(Set s, float x, float z, IGroundQuery land)
        {
            foreach (var c in s.Cols)
            {
                if (!c) continue; var b = c.bounds; if (x < b.min.x || x > b.max.x || z < b.min.z || z > b.max.z) continue; if (s.Skip != null && s.Skip(c)) continue;
                if (c.Raycast(new Ray(new Vector3(x, b.max.y + 1f, z), Vector3.down), out var h, b.size.y + 2f) && h.point.y > land.SurfaceHeight(x, z) + s.Rule.OverM) return true;
            }
            return false;
        }
    }
}
