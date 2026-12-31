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
        public string Id, Word, Model; public Vector3 Size; public float StallC, FullC, TopSpeed, Nights, Draws, BackDays;
        public static ThawKind Of(TableRow r) => new ThawKind { Id = r.Id, Word = r.Text("word"), Model = r.Text("model"), Size = new Vector3(r.Number("x_m"), r.Number("y_m"), r.Number("z_m")), StallC = r.Number("stall_c"), FullC = r.Number("full_c"), TopSpeed = r.Number("top_speed"), Nights = r.Number("nights"), Draws = r.Number("draws"), BackDays = r.Number("back_days") };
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

    /// <summary>Where sites lie and how many: the world's own places answer this (Place/Places, the rows of places.csv). The same seed gives the same places in the same order</summary>
    public interface IThawPlaces
    {
        /// <summary>How many of this kind the world is to have; 0 = none</summary>
        int Wanted(ThawKind kind);
        /// <summary>The next spare place for this kind: its row's spacing from every one of "same" (the kind's own that stand now), clear of "others" (all other sites), awayM from him. "from" is where the kind's list is read on from, and is moved past the place taken. False: none, "from" stays</summary>
        bool Next(ThawKind kind, ref int from, IReadOnlyList<Vector2> same, IReadOnlyList<Vector2> others, Vector2? him, float awayM, out Vector2 at);
    }

    public struct ThawSpot { public int Id; public Vector2 At; public float FaceDeg; }
    /// <summary>PLACE-4 (place.fill): the land itself holds the places, everywhere and without a count. The host asks PlaceLand's two calls; ThawWorld keeps only the sites near him and those he changed</summary>
    public interface IThawLand
    {
        /// <summary>What lies within m of him now, of this kind. False: that ground is not worked out yet, asked again later</summary>
        bool Near(ThawKind kind, Vector2 him, float m, List<ThawSpot> into);
        /// <summary>Where an emptied one comes back: 1 found, 0 not worked out yet, -1 none in the whole land</summary>
        int Spare(ThawKind kind, int emptied, Vector2 him, float awayM, out ThawSpot at);
        void Kept(ThawSite s); void Emptied(ThawSite s); void Settled(ThawSite was, ThawSpot at);
    }

    public sealed class ThawSite
    {
        public ThawKind Kind; public int N, Come; public Vector2 At; public float FaceDeg, Thaw; public bool Emptied; public double BackAtS;
        public bool Thawed => Thaw >= 1f;
        /// <summary>What it still holds; known from the seed when it thaws</summary>
        public List<(string word, int n)> Left = new List<(string, int)>();
        public double EmptyDueS; // when its days are over (BackAtS moves on while it waits for a place)
        public float IceC, Rate; // read-outs: the warmth at the ice and the speed now
        public string Back = ""; // read-out: which step brought it back: "far" (the row's whole spacing from its old place), "near" (clear of it only)
    }

    /// <summary>Every thaw site of a world, their state and their coming back. No scene in here: the host gives the warmth and the clock</summary>
    public sealed class ThawWorld
    {
        public readonly List<ThawSite> Sites = new List<ThawSite>(); public readonly List<string> Short = new List<string>();
        public double NowS { get; private set; } public int Seed { get; private set; } public int Returned { get; private set; }
        readonly IThawPlaces places; readonly Dictionary<string, int> next = new Dictionary<string, int>();
        public ThawWorld(int seed, IThawPlaces places) { Seed = seed; this.places = places; }

        // ---- by the land (place.fill): N is the place's own number ----
        readonly IThawLand land; readonly List<ThawKind> kinds; readonly List<ThawSpot> spots = new List<ThawSpot>();
        public ThawWorld(int seed, IThawLand land, IEnumerable<ThawKind> kinds) { Seed = seed; this.land = land; this.kinds = new List<ThawKind>(kinds); }
        static bool Touched(ThawSite s) => s.Thaw > 0f || s.Emptied;
        public ThawSite Of(ThawKind k, int id) { foreach (var s in Sites) if (s.Kind == k && s.N == id) return s; return null; }
        /// <summary>The sites round him: untouched ones come and go with him, changed ones stay</summary>
        public void Look(Vector2 him, float m)
        {
            Sites.RemoveAll(s => !Touched(s) && (s.At - him).magnitude > m + 20f);
            foreach (var k in kinds) { spots.Clear(); if (!land.Near(k, him, m, spots)) continue; foreach (var p in spots) if (Of(k, p.Id) == null) Sites.Add(new ThawSite { Kind = k, N = p.Id, At = p.At, FaceDeg = p.FaceDeg }); }
        }
        /// <summary>One he emptied of which only the land still knows: its days count from now</summary>
        public void Owed(ThawKind k, ThawSpot at, float dayS) { if (Of(k, at.Id) != null) return; double due = NowS + k.BackDays * (double)dayS; Sites.Add(new ThawSite { Kind = k, N = at.Id, At = at.At, FaceDeg = at.FaceDeg, Thaw = 1f, Emptied = true, BackAtS = due, EmptyDueS = due }); }
        void StepLand(Vector2 him, float awayM, List<ThawSite> moved)
        {
            for (int i = Sites.Count - 1; i >= 0; i--)
            {
                var s = Sites[i]; if (!s.Emptied || NowS < s.BackAtS || (s.At - him).magnitude < awayM) continue;
                int got = land.Spare(s.Kind, s.N, him, awayM, out var at); if (got == 0) continue; if (got < 0) { s.BackAtS = NowS + 60.0; continue; } // none in the whole land: it stays empty and asks again
                land.Settled(s, at); Sites.RemoveAt(i); Returned++; var n = Of(s.Kind, at.Id); if (n == null) Sites.Add(n = new ThawSite { Kind = s.Kind, N = at.Id, At = at.At, FaceDeg = at.FaceDeg }); moved?.Add(n);
            }
        }

        internal static int Name(string s) { unchecked { int h = 17; foreach (char c in s) h = h * 31 + c; return h; } }
        bool Next(ThawKind k, ref int from, Vector2? him, float awayM, out Vector2 at, ThawSite leaves = null) { List<Vector2> same = new List<Vector2>(), others = new List<Vector2>(); foreach (var s in Sites) (s.Kind == k && s != leaves ? same : others).Add(s.At); return places.Next(k, ref from, same, others, him, awayM, out at); }
        float Face(ThawSite s) => Mathf.Abs((Seed * 73 + Name(s.Kind.Id) * 7 + s.N * 131 + s.Come * 37) % 360);
        public void Make(IEnumerable<ThawKind> kinds)
        {
            foreach (var k in kinds)
            {
                int from = 0, made = 0, want = places.Wanted(k);
                for (; made < want; made++) { if (!Next(k, ref from, null, 0f, out var at)) break; var s = new ThawSite { Kind = k, N = made, At = at }; s.FaceDeg = Face(s); Sites.Add(s); }
                next[k.Id] = from; if (made < want) Short.Add($"{k.Id}: {made} of {want} placed");
            }
        }
        /// <summary>Warmth on the ice for dt seconds of the world's clock. True on the step it thaws through</summary>
        public bool Warm(ThawSite s, float iceC, bool flame, float dt, float nightS)
        {
            s.IceC = iceC; s.Rate = s.Thawed ? 0f : ThawRule.Rate(s.Kind, iceC, flame, nightS); if (s.Rate <= 0f || dt <= 0f) return false;
            if (land != null && s.Thaw <= 0f) { s.Come = Returned; land.Kept(s); } // the gifts of a place that is used a second time are others
            s.Thaw = Mathf.Min(1f, s.Thaw + s.Rate * dt); if (!s.Thawed) return false;
            s.Left.Clear(); foreach (var d in ThawGifts.Roll(s.Kind.Id, new System.Random(unchecked(Seed * 9176 + Name(s.Kind.Id) + s.N * 7919 + s.Come * 104729)))) s.Left.Add(d);
            return true;
        }
        public void Empty(ThawSite s, float dayS) { if (s.Emptied) return; s.Emptied = true; s.BackAtS = s.EmptyDueS = NowS + s.Kind.BackDays * (double)dayS; land?.Emptied(s); }
        /// <summary>The clock moves on; an emptied site whose days are over lies at the next spare place, never while he is within awayM of the old one or the new one. Those that moved are added to "moved"</summary>
        /// <remarks>THAW-BACK-1, one rule for every seed: a place the row's whole spacing from the old one; none: one clear of it like of another thing (a stand-in, Lead 31 Dec); none: it stays empty and asks again later. Never the old place (the director, 24 and 30 Dec)</remarks>
        public void Step(double dt, Vector2 him, float awayM, List<ThawSite> moved = null)
        {
            NowS += Math.Max(0.0, dt); if (land != null) { StepLand(him, awayM, moved); return; }
            foreach (var s in Sites)
            {
                if (!s.Emptied || NowS < s.BackAtS || (s.At - him).magnitude < awayM) continue;
                string how = "far"; int from = next.TryGetValue(s.Kind.Id, out int f) ? f : 0; bool got = Next(s.Kind, ref from, him, awayM, out var at);
                if (!got && f > 0) { from = 0; got = Next(s.Kind, ref from, him, awayM, out at); } // the list is used up: from its start again, past the used places
                if (!got) { how = "near"; from = 0; got = Next(s.Kind, ref from, him, awayM, out at, s); } // that one is only a thing to lie clear of, not one more of its kind
                if (!got) { s.BackAtS = NowS + 60.0; continue; } // none free now: asked again a little later
                next[s.Kind.Id] = from; s.At = at; s.Come++; s.Thaw = 0f; s.Emptied = false; s.Left.Clear(); s.FaceDeg = Face(s); s.Back = how; Returned++; moved?.Add(s);
            }
        }

        /// <summary>Emptied sites whose days are over and that still have no place: a world that runs dry shows here</summary>
        public int Waiting { get { int n = 0; foreach (var s in Sites) if (s.Emptied && NowS >= s.EmptyDueS) n++; return n; } }
        /// <summary>For the checks: is any other place free for this site now, by the first two steps?</summary>
        public bool OtherFree(ThawSite s, Vector2 him, float awayM) { int a = 0, b = 0; return Next(s.Kind, ref a, him, awayM, out _) || Next(s.Kind, ref b, him, awayM, out _, s); }

        // ---- the state as text, one line a site: ready for the one save when it is there (nothing calls it in play yet) ----
        static string F(double v) => v.ToString("R", CultureInfo.InvariantCulture); static double D(string s) => double.Parse(s, CultureInfo.InvariantCulture);
        public string Save()
        {
            var b = new StringBuilder($"thaw1;{Seed};{F(NowS)}{(land != null ? $";{Returned}" : "")}\n"); foreach (var kv in next) b.Append($"n;{kv.Key};{kv.Value}\n");
            foreach (var s in Sites) { if (land != null && !Touched(s)) continue; b.Append($"s;{s.Kind.Id};{s.N};{s.Come};{F(s.At.x)};{F(s.At.y)};{F(s.Thaw)};{(s.Emptied ? 1 : 0)};{F(s.BackAtS)};"); for (int i = 0; i < s.Left.Count; i++) b.Append($"{(i > 0 ? "," : "")}{s.Left[i].word}:{s.Left[i].n}"); if (land != null) b.Append($";{F(s.FaceDeg)}"); b.Append('\n'); }
            return b.ToString();
        }
        /// <summary>The saved places and states; a kind no longer in the table is left out. False = another world's text: nothing changed</summary>
        public bool Load(string text, IEnumerable<ThawKind> kinds)
        {
            var lines = (text ?? "").Split('\n'); var h = lines[0].Split(';'); if (h.Length < 3 || h[0] != "thaw1" || h[1] != Seed.ToString(CultureInfo.InvariantCulture)) return false;
            var by = new Dictionary<string, ThawKind>(); foreach (var k in kinds) by[k.Id] = k; Sites.Clear(); next.Clear(); NowS = D(h[2]); if (h.Length > 3) Returned = int.Parse(h[3], CultureInfo.InvariantCulture);
            for (int i = 1; i < lines.Length; i++)
            {
                var p = lines[i].Split(';'); if (p[0] == "n") { next[p[1]] = int.Parse(p[2], CultureInfo.InvariantCulture); continue; }
                if (p[0] != "s" || !by.TryGetValue(p[1], out var k)) continue;
                var s = new ThawSite { Kind = k, N = int.Parse(p[2], CultureInfo.InvariantCulture), Come = int.Parse(p[3], CultureInfo.InvariantCulture), At = new Vector2((float)D(p[4]), (float)D(p[5])), Thaw = (float)D(p[6]), Emptied = p[7] == "1", BackAtS = D(p[8]), EmptyDueS = D(p[8]) };
                if (p[9].Length > 0) foreach (var g in p[9].Split(',')) { int c = g.LastIndexOf(':'); s.Left.Add((g.Substring(0, c), int.Parse(g.Substring(c + 1), CultureInfo.InvariantCulture))); }
                s.FaceDeg = p.Length > 10 ? (float)D(p[10]) : Face(s); Sites.Add(s);
            }
            return true;
        }
    }
}
