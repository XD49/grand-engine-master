using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Fire
{
    // FIRE-WOOD-1 (director 12-12: "fire lives on the wood itself, not in a fire place"). Every piece is a row of segments, each with
    // wood left, water, heat (0 cold .. 1 ignition) and a state. A burning segment gives off heat; heat passes to segments near it
    // (touching most, falling off with distance, more upward and downwind); a segment whose heat reaches 1 burns. A "fire" is only
    // burning segments close together (Groups). Burn-down runs on real time x burnSpeed; catching (the heat rising to 1) runs on
    // real time and takes no wood: a piece lands dark, heats, then burns.
    public enum SegState : byte { Cold = 0, Burning = 1, Ember = 2, Ash = 3 }

    public struct WoodSeg
    {
        public Vector3 At;           // the segment's middle, world
        public float Kg, Kg0, Water; // wood left, wood at the start, water (kg)
        public float Heat;           // 0 cold .. 1 ignition (Burning keeps 1)
        public float Kw;             // what it gives off now (real kW)
        public float Q;              // the heat reaching it from the others (kW)
        public float QOther;         // of that, from other pieces (a piece alone does not keep its own flame going)
        public float DryKgS;         // water leaving now (kg/s): steam
        public SegState S;
        public bool Charred;
        public float Wet => Kg > 1e-6f ? Water / Kg : 0f;
    }

    public sealed class WoodPiece
    {
        public string Kind; public float Cm, Len; public Vector3 A, B; public WoodSeg[] S; public bool Held; public int Id;
        public float R => Cm / 200f;
        public float Kg { get { float k = 0f; foreach (var s in S) k += s.Kg; return k; } }
        public bool AnyBurning { get { foreach (var s in S) if (s.S == SegState.Burning) return true; return false; } }
        public bool AnyHot { get { foreach (var s in S) if (s.S == SegState.Burning || s.S == SegState.Ember) return true; return false; } }
        public bool AllAsh { get { foreach (var s in S) if (s.S != SegState.Ash) return false; return true; } }
        public float Wet { get { float w = 0f, k = 0f; foreach (var s in S) { w += s.Water; k += s.Kg; } return k > 0f ? w / k : 0f; } }
        public Vector3 Mid => (A + B) * 0.5f;
        // lays the segments along A..B (call after moving the piece)
        public void Layout() { int n = S.Length; for (int i = 0; i < n; i++) S[i].At = Vector3.Lerp(A, B, (i + 0.5f) / n); }
    }

    [Serializable]
    public sealed class WoodFireSettings
    {
        [Tooltip("Burn-down speed against real life (x3: a split log lasts about 15 real min, a stick about a minute)")] public float burnSpeed = 3f;
        [Tooltip("Real-life seconds a 1 cm piece burns away in, s (a twig about 2 min)")] public float lifeS = 120f;
        [Tooltip("Thicker burns longer: life x cm^this (a 9 cm log: about 67 real-life min)")] public float lifePow = 1.6f;
        [Tooltip("Heat given off as flame per kg burned, kJ (of wood's 15 MJ; the rest leaves in the smoke): a campfire 8-20 kW")] public float kjPerKg = 5000f;
        [Tooltip("The flame goes out at this share of the wood left; the rest glows as embers")] [Range(0f, 0.5f)] public float emberShare = 0.15f;
        [Tooltip("Embers burn away in this share of the piece's flaming life")] public float emberLifeShare = 0.3f;
        [Tooltip("Share of a burning segment's output its flame puts into wood it touches")] public float contactShare = 2f;
        [Tooltip("The flame's touch falls off past this gap between the surfaces, m (half at this gap)")] public float flameM = 0.04f;
        [Tooltip("Share of the output given off as radiant heat (reaches wood farther off, 1/d^2 on its side area)")] public float radShare = 0.6f;
        [Tooltip("Flames rise: above a burning segment the flame reaches this many times farther")] public float upReach = 3f;
        [Tooltip("The most heat a piece can take in from flames on it, kW (a big fire heats a log no faster than its own flame can)")] public float takeMaxKw = 2.5f;
        [Tooltip("No heat passes past this gap, m")] public float reachM = 2f;
        [Tooltip("Share of its own output that keeps a burning segment's flame going")] public float selfShare = 0.2f;
        [Tooltip("Downwind it gets up to this much more, upwind this much less (full at 8 m/s)")] public float windPush = 0.8f;
        [Tooltip("Heat to bring 1 cm of thickness to ignition, kJ (thicker is slower to catch)")] public float catchKjPerCm = 2.25f;
        [Tooltip("Past this thickness, catching gets no slower, cm")] public float catchCapCm = 20f;
        [Tooltip("A cold 1 cm segment loses heat at this x its heat, kW (x cm^0.6) (wood beside a campfire stays under 1: it dries, never catches)")] public float coolKw = 0.12f;
        [Tooltip("The wind cools wood: x (1 + this x m/s)")] public float windCool = 0.05f;
        [Tooltip("A burning segment needs this x cm^keepPow of heat (its own + the others') to keep its flame, kW")] public float keepKw = 0.04f;
        [Tooltip("Thicker needs more to keep burning (a log alone goes out, three logs keep each other going)")] public float keepPow = 1.5f;
        [Tooltip("Heat to drive off 1 kg of water, kJ")] public float dryKjPerKg = 2600f;
        [Tooltip("Wet wood is slower to catch: heat needed x (1 + this x water/wood)")] public float wetSlow = 4f;
        [Tooltip("Above this water/wood it cannot burn")] public float smotherWet = 0.7f;
        [Tooltip("A match lights wood up to this thick, cm")] public float tinderCm = 1.5f;
        [Tooltip("Burning segments closer than this are one fire, m")] public float groupM = 0.5f;
        [Tooltip("Felt warmth: degrees per kW at 1 m")] public float feltCPerKw = 2.75f;
    }

    public sealed class WoodGroup
    {
        public Vector3 At; public float Kw, Radius, FlameM, EmberKw, DryKgS, WaterKg, WoodKg; public int Segs, Burning, Pieces; internal int LastPiece;
        internal void Reset() { At = default; Kw = Radius = FlameM = EmberKw = DryKgS = WaterKg = WoodKg = 0f; Segs = Burning = Pieces = 0; LastPiece = -1; }
    }

    public sealed class WoodFire
    {
        public readonly WoodFireSettings Set;
        public readonly List<WoodPiece> Pieces = new List<WoodPiece>();
        public readonly List<WoodGroup> Groups = new List<WoodGroup>();
        public double StepMs { get; private set; }
        int nextId;
        public WoodFire(WoodFireSettings s) { Set = s ?? new WoodFireSettings(); }

        // the kinds (cm thick, m long) at 500 kg/m3 dry wood; water as water/wood
        public static readonly (string kind, float cm, float len)[] Kinds = { ("twig", 1f, 0.5f), ("stick", 2f, 0.7f), ("branch", 4f, 1f), ("log", 9f, 0.6f), ("round", 25f, 0.4f) };
        public WoodPiece Make(string kind, float wet, Vector3 a, Vector3 b)
        {
            float cm = 2f, len = Vector3.Distance(a, b); foreach (var k in Kinds) if (k.kind == kind) cm = k.cm;
            return MakeOf(kind, cm, len, wet, a, b);
        }
        public WoodPiece MakeOf(string kind, float cm, float len, float wet, Vector3 a, Vector3 b)
        {
            float r = cm / 200f, kg = Mathf.PI * r * r * len * 500f; int n = Mathf.Max(1, Mathf.CeilToInt(len / 0.35f - 0.01f));
            var p = new WoodPiece { Kind = kind, Cm = cm, Len = len, A = a, B = b, S = new WoodSeg[n], Id = ++nextId };
            for (int i = 0; i < n; i++) p.S[i] = new WoodSeg { Kg = kg / n, Kg0 = kg / n, Water = kg / n * wet };
            p.Layout(); return p;
        }
        public static string KindOf(float cm) { string best = "twig"; foreach (var k in Kinds) if (cm >= k.cm * 0.8f) best = k.kind; return best; }

        // real-life seconds the piece burns away in (from full)
        public float LifeS(float cm) => Set.lifeS * Mathf.Pow(Mathf.Max(0.2f, cm), Set.lifePow);
        float CatchCap(float cm, float wet) => Set.catchKjPerCm * Mathf.Min(cm, Set.catchCapCm) * (1f + Set.wetSlow * Mathf.Max(0f, wet));
        public float KeepNeed(float cm) => Set.keepKw * Mathf.Pow(Mathf.Min(cm, Set.catchCapCm), Set.keepPow);

        // a match (or a flame) on this piece: its segment nearest the point lights if it is thin enough and dry
        public enum LightResult { Lit, TooThick, TooWet, Nothing }
        public LightResult Light(WoodPiece p, Vector3 near, bool match)
        {
            if (p == null) return LightResult.Nothing;
            if (match && p.Cm > Set.tinderCm) return LightResult.TooThick;
            int bi = 0; float bd = 1e9f; for (int i = 0; i < p.S.Length; i++) { float d = (p.S[i].At - near).sqrMagnitude; if (p.S[i].S != SegState.Ash && d < bd) { bd = d; bi = i; } }
            var s = p.S[bi]; if (s.Wet >= Set.smotherWet * 0.5f) return LightResult.TooWet;
            s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[bi] = s; return LightResult.Lit;
        }

        readonly List<(WoodPiece p, int i)> live = new List<(WoodPiece, int)>();
        // dt in real seconds; wind toward (xz, unit) and m/s
        public void Step(float dt, Vector2 windToward, float windMs)
        {
            if (dt <= 0f) return; var sw = System.Diagnostics.Stopwatch.StartNew();
            var s = Set; float windF = Mathf.Clamp01(windMs / 8f), coolW = s.coolKw * (1f + s.windCool * windMs);
            // 1: what each gives off (the segments are laid from the piece's ends every step: whatever moves a piece only sets A and B)
            live.Clear();
            foreach (var p in Pieces)
            {
                p.Layout();
                float life = LifeS(p.Cm), emberLife = Mathf.Max(1f, life * s.emberLifeShare);
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i]; g.Q = 0f; g.QOther = 0f; g.DryKgS = 0f;
                    if (g.S == SegState.Burning) g.Kw = s.kjPerKg * 2f * Mathf.Sqrt(g.Kg0 * g.Kg) / life;
                    else if (g.S == SegState.Ember) g.Kw = s.kjPerKg * g.Kg / emberLife * Mathf.Clamp01(g.Heat);
                    else g.Kw = 0f;
                    p.S[i] = g; if (g.Kw > 0f) live.Add((p, i));
                }
            }
            // 2: the heat reaching each (only from what gives off; held pieces neither give to nor take from the pile)
            if (live.Count > 0)
                foreach (var p in Pieces)
                {
                    for (int i = 0; i < p.S.Length; i++)
                    {
                        var g = p.S[i]; if (g.S == SegState.Ash) continue; float q = 0f, qo = 0f;
                        foreach (var (lp, li) in live)
                        {
                            if (lp == p && li == i) continue; if (lp.Held != p.Held) continue;
                            var src = lp.S[li]; if ((g.At - src.At).sqrMagnitude > (s.reachM + 1f) * (s.reachM + 1f)) continue;
                            SegEnds(lp, li, out var a0, out var a1); SegEnds(p, i, out var b0, out var b1); Closest(a0, a1, b0, b1, out var ca, out var cb);
                            var d3 = cb - ca; float dist = d3.magnitude, gap = Mathf.Max(0f, dist - p.R - lp.R);
                            if (gap > s.reachM) continue;
                            float up = dist > 1e-4f ? Mathf.Clamp01(d3.y / dist) : 0f, reach = s.flameM * (1f + s.upReach * up);
                            float wind = 1f; if (windF > 0f && dist > 1e-3f) { var h = new Vector2(d3.x, d3.z); float hm = h.magnitude; if (hm > 1e-3f) wind = Mathf.Max(0.2f, 1f + s.windPush * windF * Vector2.Dot(h / hm, windToward)); }
                            float touch = s.contactShare / (1f + (gap / reach) * (gap / reach));
                            float side = p.Cm / 100f * p.Len / p.S.Length, d = Mathf.Max(0.1f, dist), rad = s.radShare * side / (4f * Mathf.PI * d * d);
                            float add = src.Kw * (touch + rad) * wind; q += add; if (lp != p) qo += add;
                        }
                        g.Q = s.takeMaxKw * Tanh(q / s.takeMaxKw); g.QOther = s.takeMaxKw * Tanh(qo / s.takeMaxKw); p.S[i] = g;
                    }
                }
            // 3: each segment moves on
            foreach (var p in Pieces)
            {
                float life = LifeS(p.Cm), emberLife = Mathf.Max(1f, life * s.emberLifeShare), need = KeepNeed(p.Cm);
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i]; if (g.S == SegState.Ash) continue;
                    float wet = g.Wet, self = s.selfShare * g.Kw, cap = CatchCap(p.Cm, wet), cool = coolW * Mathf.Pow(Mathf.Min(p.Cm, s.catchCapCm), 0.6f);
                    // heat dries the wood first
                    if (g.Water > 0f && g.Q > 0f) { float dk = Mathf.Min(g.Water, g.Q * dt / s.dryKjPerKg); g.Water -= dk; g.DryKgS = dk / dt; }
                    switch (g.S)
                    {
                        case SegState.Cold:
                            g.Heat = Mathf.Max(0f, g.Heat + (g.Q - cool * g.Heat) * dt / cap);
                            if (g.Heat >= 1f && g.Wet < s.smotherWet) { g.S = SegState.Burning; g.Heat = 1f; g.Charred = true; }
                            break;
                        case SegState.Burning:
                            g.Heat = 1f;
                            { float c = 2f * Mathf.Sqrt(g.Kg0) / life, was = g.Kg; g.Kg = Mathf.Max(0f, g.Kg - c * Mathf.Sqrt(g.Kg) * dt * s.burnSpeed); if (was > 0f) { float lost = g.Water * (1f - g.Kg / was); g.Water -= lost; g.DryKgS += lost / dt; } } // the water leaves with the wood
                            if (g.Kg <= s.emberShare * g.Kg0 || g.QOther + self < need || g.Wet >= s.smotherWet) g.S = SegState.Ember;
                            break;
                        case SegState.Ember:
                            g.Heat = Mathf.Max(0f, g.Heat + (g.Q + self - cool * g.Heat) * dt / cap);
                            g.Kg = Mathf.Max(0f, g.Kg - g.Kg / emberLife * dt * s.burnSpeed);
                            if (g.Kg <= 0.02f * g.Kg0) { g.S = SegState.Ash; g.Kg = 0f; g.Kw = 0f; }
                            else if (g.Heat < 0.3f) g.S = SegState.Cold; // out: charred wood, it can catch again
                            else if (g.Kg > s.emberShare * g.Kg0 && g.QOther + self >= need * 1.2f && g.Wet < s.smotherWet) g.S = SegState.Burning;
                            break;
                    }
                    p.S[i] = g;
                }
            }
            for (int k = Pieces.Count - 1; k >= 0; k--) if (Pieces[k].AllAsh && !Pieces[k].Held) Pieces.RemoveAt(k);
            MakeGroups();
            StepMs = sw.Elapsed.TotalMilliseconds;
        }

        static float Tanh(float x) { float e = Mathf.Exp(-2f * Mathf.Abs(x)); return Mathf.Sign(x) * (1f - e) / (1f + e); }
        public static void SegEnds(WoodPiece p, int i, out Vector3 a, out Vector3 b) { int n = p.S.Length; a = Vector3.Lerp(p.A, p.B, (float)i / n); b = Vector3.Lerp(p.A, p.B, (float)(i + 1) / n); }
        // the closest points of two line pieces p1..q1 and p2..q2
        public static void Closest(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2, out Vector3 c1, out Vector3 c2)
        {
            Vector3 d1 = q1 - p1, d2 = q2 - p2, r = p1 - p2; float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r), sN, tN;
            if (a < 1e-9f && e < 1e-9f) { c1 = p1; c2 = p2; return; }
            if (a < 1e-9f) { sN = 0f; tN = Mathf.Clamp01(f / e); }
            else
            {
                float c = Vector3.Dot(d1, r);
                if (e < 1e-9f) { tN = 0f; sN = Mathf.Clamp01(-c / a); }
                else
                {
                    float b = Vector3.Dot(d1, d2), den = a * e - b * b;
                    sN = den > 1e-9f ? Mathf.Clamp01((b * f - c * e) / den) : 0f; tN = (b * sN + f) / e;
                    if (tN < 0f) { tN = 0f; sN = Mathf.Clamp01(-c / a); } else if (tN > 1f) { tN = 1f; sN = Mathf.Clamp01((b - c) / a); }
                }
            }
            c1 = p1 + d1 * sN; c2 = p2 + d2 * tN;
        }

        // the fires: segments giving off heat, linked when closer than groupM (gap between surfaces)
        readonly Dictionary<int, WoodGroup> byRoot = new Dictionary<int, WoodGroup>(); readonly List<WoodGroup> pool = new List<WoodGroup>();
        readonly List<int> parent = new List<int>(); readonly List<(WoodPiece p, int i)> hot = new List<(WoodPiece, int)>();
        int Find(int a) { while (parent[a] != a) { parent[a] = parent[parent[a]]; a = parent[a]; } return a; }
        void MakeGroups()
        {
            Groups.Clear(); hot.Clear(); parent.Clear();
            foreach (var p in Pieces) { if (p.Held) continue; for (int i = 0; i < p.S.Length; i++) if (p.S[i].Kw > 0f && p.S[i].S != SegState.Ash) { hot.Add((p, i)); parent.Add(parent.Count); } }
            for (int a = 0; a < hot.Count; a++)
                for (int b = a + 1; b < hot.Count; b++)
                {
                    if (hot[a].p == hot[b].p) { parent[Find(a)] = Find(b); continue; }
                    float gap = Vector3.Distance(hot[a].p.S[hot[a].i].At, hot[b].p.S[hot[b].i].At) - hot[a].p.R - hot[b].p.R;
                    if (gap < Set.groupM) parent[Find(a)] = Find(b);
                }
            byRoot.Clear(); int used = 0;
            for (int a = 0; a < hot.Count; a++)
            {
                int r = Find(a); if (!byRoot.TryGetValue(r, out var g)) { if (used == pool.Count) pool.Add(new WoodGroup()); g = pool[used++]; g.Reset(); byRoot[r] = g; Groups.Add(g); }
                var s = hot[a].p.S[hot[a].i]; g.Kw += s.Kw; g.At += s.At * s.Kw; g.Segs++; if (s.S == SegState.Burning) g.Burning++; else g.EmberKw += s.Kw;
                if (g.LastPiece != hot[a].p.Id) { g.Pieces++; g.LastPiece = hot[a].p.Id; } // a piece's segments are listed together
            }
            foreach (var g in Groups) g.At /= Mathf.Max(1e-6f, g.Kw);
            for (int a = 0; a < hot.Count; a++) { var g = byRoot[Find(a)]; var s = hot[a].p.S[hot[a].i]; var d = s.At - g.At; g.Radius = Mathf.Max(g.Radius, new Vector2(d.x, d.z).magnitude + hot[a].p.R); }
            // wood and water near each fire (for the view: steam, how much is in it)
            foreach (var g in Groups)
            {
                foreach (var p in Pieces) { if (p.Held) continue; foreach (var s in p.S) { var d = s.At - g.At; if (new Vector2(d.x, d.z).magnitude > g.Radius + 0.2f) continue; g.WoodKg += s.Kg; g.WaterKg += s.Water; g.DryKgS += s.DryKgS; } }
                float flamingKw = g.Kw - g.EmberKw, D = Mathf.Max(0.2f, g.Radius * 2f);
                g.FlameM = flamingKw > 0f ? Mathf.Max(0.1f, 0.235f * Mathf.Pow(flamingKw, 0.4f) - 1.02f * D * 0.5f) : 0f; // Heskestad, the bed half open
            }
        }

        // felt warmth at a point, degrees (falls off as 1/d^2 past 1 m)
        public float FeltC(Vector3 at)
        {
            float h = 0f; foreach (var g in Groups) { float d = Mathf.Max(0.5f, Vector3.Distance(at, g.At + Vector3.up * 0.3f) - g.Radius); h += Set.feltCPerKw * g.Kw / (d * d); }
            return h;
        }
        public WoodGroup GroupNear(Vector3 at, float within)
        {
            WoodGroup best = null; float bd = within; foreach (var g in Groups) { var d = g.At - at; float dd = new Vector2(d.x, d.z).magnitude - g.Radius; if (dd < bd) { bd = dd; best = g; } }
            return best;
        }
    }
}
