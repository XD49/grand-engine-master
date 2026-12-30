using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Thaw
{
    /// <summary>One step of the ladder: a row of Tables/thaw_sites.csv</summary>
    public sealed class ThawKind
    {
        public string Id, Word, Model; public Vector3 Size; public float StallC, FullC, TopSpeed, Nights, Draws, BackDays, ApartM; public int Count;
        public static ThawKind Of(TableRow r) => new ThawKind { Id = r.Id, Word = r.Text("word"), Model = r.Text("model"), Size = new Vector3(r.Number("x_m"), r.Number("y_m"), r.Number("z_m")), StallC = r.Number("stall_c"), FullC = r.Number("full_c"), TopSpeed = r.Number("top_speed"), Nights = r.Number("nights"), Draws = r.Number("draws"), BackDays = r.Number("back_days"), ApartM = r.Number("apart_m"), Count = r.Whole("count") };
        public static List<ThawKind> All() { var l = new List<ThawKind>(); foreach (var r in TableReader.Get("thaw_sites").Rows) l.Add(Of(r)); return l; }
    }

    public static class ThawGifts
    {
        public static List<(string item, int n)> Roll(string site, System.Random rng)
        {
            var l = new List<(string, int)>(); foreach (var r in TableReader.Get("thaw_gifts").Rows)
            {
                if (r.Text("site") != site) continue; double u = rng.NextDouble(); int n = rng.Next(r.Whole("least"), Mathf.Max(r.Whole("least"), r.Whole("most")) + 1); if (u < r.Number("chance")) l.Add((r.Text("item"), n));
            }
            return l;
        }
    }

    public static class ThawRule
    {
        /// <summary>How fast it thaws at this warmth, 1 = as its nights say: none up to stall, then evenly up to the top speed at full</summary>
        public static float Speed(ThawKind k, float iceC) => k.TopSpeed * Mathf.Clamp01((iceC - k.StallC) / Mathf.Max(0.1f, k.FullC - k.StallC));
        /// <summary>The one thaw rule: the share thawed in a second at this warmth. No flame, no thaw; what is thawed stays thawed. (The sleeper keeps its own, SwarmSleeper.ThawRate, until the director's balance talk)</summary>
        public static float Rate(ThawKind k, float iceC, bool flame, float nightS) => !flame ? 0f : Speed(k, iceC) / Mathf.Max(1f, k.Nights * nightS);
    }

    /// <summary>Where sites lie. The office's placement (PLACE-1) answers this; SeededPlaces stands in until it does. The same seed gives the same places in the same order</summary>
    public interface IThawPlaces
    {
        /// <summary>The next spare place for this kind: at least the kind's apart_m from every used one and awayM from him. "from" is where the kind's list is read on from, and is moved past the place taken</summary>
        bool Next(ThawKind kind, ref int from, IReadOnlyList<Vector2> used, Vector2? him, float awayM, out Vector2 at);
    }

    /// <summary>The stand-in: places drawn from the seed in a ring round a middle; the first ones that pass the ground's test. Nothing by hand</summary>
    public sealed class SeededPlaces : IThawPlaces
    {
        readonly int seed; readonly Vector2 mid; readonly float loM, hiM; readonly Func<ThawKind, Vector2, bool> ground; public int Most = 6000;
        public SeededPlaces(int seed, Vector2 middle, float fromM, float toM, Func<ThawKind, Vector2, bool> groundTakes) { this.seed = seed; mid = middle; loM = fromM; hiM = toM; ground = groundTakes; }
        static uint H(int a, int b, int c) { unchecked { uint h = 2166136261u; h = (h ^ (uint)a) * 16777619u; h ^= h >> 15; h = (h ^ (uint)b) * 16777619u; h ^= h >> 15; h = (h ^ (uint)c) * 16777619u; h ^= h >> 13; h *= 2246822519u; return h ^ (h >> 16); } }
        internal static int Name(string s) { unchecked { int h = 17; foreach (char c in s) h = h * 31 + c; return h; } }
        public Vector2 Candidate(ThawKind k, int i)
        {
            int n = Name(k.Id); float a = H(seed ^ n, i, 1) / 4294967296f * Mathf.PI * 2f, u = H(seed ^ n, i, 2) / 4294967296f, m = Mathf.Sqrt(Mathf.Lerp(loM * loM, hiM * hiM, u));
            return mid + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * m;
        }
        public bool Next(ThawKind kind, ref int from, IReadOnlyList<Vector2> used, Vector2? him, float awayM, out Vector2 at)
        {
            for (int i = from; i < Most; i++)
            {
                var q = Candidate(kind, i); if (him.HasValue && (q - him.Value).magnitude < awayM) continue;
                bool near = false; for (int k = 0; k < used.Count && !near; k++) near = (q - used[k]).magnitude < kind.ApartM; if (near) continue;
                if (ground != null && !ground(kind, q)) continue; at = q; from = i + 1; return true;
            }
            at = default; return false;
        }
    }

    public sealed class ThawSite
    {
        public ThawKind Kind; public int N, Come; public Vector2 At; public float FaceDeg, Thaw; public bool Emptied; public double BackAtS;
        public bool Thawed => Thaw >= 1f;
        /// <summary>What it still holds; known from the seed when it thaws</summary>
        public List<(string word, int n)> Left = new List<(string, int)>();
        public float IceC, Rate; // read-outs: the warmth at the ice and the speed now
    }

    /// <summary>Every thaw site of a world, their state and their coming back. No scene in here: the host gives the warmth and the clock</summary>
    public sealed class ThawWorld
    {
        public readonly List<ThawSite> Sites = new List<ThawSite>(); public readonly List<string> Short = new List<string>();
        public double NowS { get; private set; } public int Seed { get; private set; } public int Returned { get; private set; }
        readonly IThawPlaces places; readonly Dictionary<string, int> next = new Dictionary<string, int>();
        public ThawWorld(int seed, IThawPlaces places) { Seed = seed; this.places = places; }

        List<Vector2> Used(ThawSite but = null) { var l = new List<Vector2>(); foreach (var s in Sites) if (s != but) l.Add(s.At); return l; }
        float Face(ThawSite s) => Mathf.Abs((Seed * 73 + SeededPlaces.Name(s.Kind.Id) * 7 + s.N * 131 + s.Come * 37) % 360);
        public void Make(IEnumerable<ThawKind> kinds)
        {
            foreach (var k in kinds)
            {
                int from = 0, made = 0;
                for (; made < k.Count; made++) { if (!places.Next(k, ref from, Used(), null, 0f, out var at)) break; var s = new ThawSite { Kind = k, N = made, At = at }; s.FaceDeg = Face(s); Sites.Add(s); }
                next[k.Id] = from; if (made < k.Count) Short.Add($"{k.Id}: {made} of {k.Count} placed");
            }
        }
        /// <summary>Warmth on the ice for dt seconds of the world's clock. True on the step it thaws through</summary>
        public bool Warm(ThawSite s, float iceC, bool flame, float dt, float nightS)
        {
            s.IceC = iceC; s.Rate = s.Thawed ? 0f : ThawRule.Rate(s.Kind, iceC, flame, nightS); if (s.Rate <= 0f || dt <= 0f) return false;
            s.Thaw = Mathf.Min(1f, s.Thaw + s.Rate * dt); if (!s.Thawed) return false;
            s.Left.Clear(); foreach (var d in ThawGifts.Roll(s.Kind.Id, new System.Random(unchecked(Seed * 9176 + SeededPlaces.Name(s.Kind.Id) + s.N * 7919 + s.Come * 104729)))) s.Left.Add(d);
            return true;
        }
        public void Empty(ThawSite s, float dayS) { if (s.Emptied) return; s.Emptied = true; s.BackAtS = NowS + s.Kind.BackDays * (double)dayS; }
        /// <summary>The clock moves on; an emptied site whose days are over lies at the next spare place, never while he is within awayM of the old one or the new one. Those that moved are added to "moved"</summary>
        public void Step(double dt, Vector2 him, float awayM, List<ThawSite> moved = null)
        {
            NowS += Math.Max(0.0, dt);
            foreach (var s in Sites)
            {
                if (!s.Emptied || NowS < s.BackAtS || (s.At - him).magnitude < awayM) continue;
                int from = next.TryGetValue(s.Kind.Id, out int f) ? f : 0; bool got = places.Next(s.Kind, ref from, Used(), him, awayM, out var at);
                if (!got && f > 0) { from = 0; got = places.Next(s.Kind, ref from, Used(), him, awayM, out at); } // the list is used up: from its start again, past the used places
                if (!got) { s.BackAtS = NowS + 60.0; continue; } // none free now: asked again a little later
                next[s.Kind.Id] = from; s.At = at; s.Come++; s.Thaw = 0f; s.Emptied = false; s.Left.Clear(); s.FaceDeg = Face(s); Returned++; moved?.Add(s);
            }
        }

        // ---- the state as text, one line a site: ready for the one save when it is there (nothing calls it in play yet) ----
        static string F(double v) => v.ToString("R", CultureInfo.InvariantCulture); static double D(string s) => double.Parse(s, CultureInfo.InvariantCulture);
        public string Save()
        {
            var b = new StringBuilder($"thaw1;{Seed};{F(NowS)}\n"); foreach (var kv in next) b.Append($"n;{kv.Key};{kv.Value}\n");
            foreach (var s in Sites) { b.Append($"s;{s.Kind.Id};{s.N};{s.Come};{F(s.At.x)};{F(s.At.y)};{F(s.Thaw)};{(s.Emptied ? 1 : 0)};{F(s.BackAtS)};"); for (int i = 0; i < s.Left.Count; i++) b.Append($"{(i > 0 ? "," : "")}{s.Left[i].word}:{s.Left[i].n}"); b.Append('\n'); }
            return b.ToString();
        }
        /// <summary>The saved places and states; a kind no longer in the table is left out. False = another world's text: nothing changed</summary>
        public bool Load(string text, IEnumerable<ThawKind> kinds)
        {
            var lines = (text ?? "").Split('\n'); var h = lines[0].Split(';'); if (h.Length < 3 || h[0] != "thaw1" || h[1] != Seed.ToString(CultureInfo.InvariantCulture)) return false;
            var by = new Dictionary<string, ThawKind>(); foreach (var k in kinds) by[k.Id] = k; Sites.Clear(); next.Clear(); NowS = D(h[2]);
            for (int i = 1; i < lines.Length; i++)
            {
                var p = lines[i].Split(';'); if (p[0] == "n") { next[p[1]] = int.Parse(p[2], CultureInfo.InvariantCulture); continue; }
                if (p[0] != "s" || !by.TryGetValue(p[1], out var k)) continue;
                var s = new ThawSite { Kind = k, N = int.Parse(p[2], CultureInfo.InvariantCulture), Come = int.Parse(p[3], CultureInfo.InvariantCulture), At = new Vector2((float)D(p[4]), (float)D(p[5])), Thaw = (float)D(p[6]), Emptied = p[7] == "1", BackAtS = D(p[8]) };
                if (p[9].Length > 0) foreach (var g in p[9].Split(',')) { int c = g.LastIndexOf(':'); s.Left.Add((g.Substring(0, c), int.Parse(g.Substring(c + 1), CultureInfo.InvariantCulture))); }
                s.FaceDeg = Face(s); Sites.Add(s);
            }
            return true;
        }
    }
}
