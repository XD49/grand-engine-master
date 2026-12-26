using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE2-REST (the Lead 12-12), CRIB-1 (the Lead 12-26): a piece rising over 2 cm above the lowest it has been, classed. Looked at every physics step.
    //   TIP: a lever: the lower end rose under 1.5 cm AND under a quarter of the higher end's rise (or stayed, or went down), and it was not over 1 cm inside another piece as it rose. Real wood, passes.
    //   FALL: carried up by a pile that falls over: 1 s or less from the lowest to here, never faster than 0.5 m/s, and the rest of the pile
    //   fell enough meanwhile to pay for it (weight times height), and it was not inside another piece as it rose (over 1 cm: then it is being
    //   pushed out, whatever falls beside it, level or tilted). Passes.
    //   POP: any other rise: the whole piece lifted (pushed out of another piece, bounced). A pop over 3 cm is a FAIL.
    //   ANEW (the Lead 12-27): once a piece first sits over 1 cm inside another, its rise is counted from the height it had then, or from the lowest it
    //   has been since: a clean tip long before is not part of a push. One that began inside (risen under 1 mm by then) is counted from its lowest, as
    //   before. It starts over only when the piece lies at a new lowest: starting over at every touch would never count a slow push.
    //   Weak side: whatever the rise before was, it is cut. A piece that rose cleanly, sank in and was then pushed out by 3 cm or less passes; so does
    //   one single lift that begins outside and gets over 1 cm inside on its way, up to 3 cm before and 3 after (WoodRiseTests shows both).
    //   NAMED: a pop a person has judged by eye to be the pile settling (the Lead 12-26: seed 2 branch 22, seed 4 branch 30). Let off only for
    //   that piece in that pile, and only if at least NamedOthers other pieces moved further than it rose, in the same window. Not a rule for
    //   anything else: 'others move too' alone let off real push outs (25 of 72 by the rule before CRIB-1).
    // Counted on the wood that is left: a part that is ash has no body and is not drawn, so its end does not count, and a part turning to ash
    // moves nothing (heights here are the sum of the real moves of the parts still there).
    // The crib test goes by this. RiseWatch, the rule before it (no FALL, by the two ends whether ash or not), still serves Fire2RestGate.
    public sealed class WoodRise
    {
        public const float RiseM = 0.02f, PopFailM = 0.03f, LowEndM = 0.015f, LowEndShare = 0.25f, FallS = 1f, FallMs = 0.5f, FallInM = 0.01f, StepM = 0.001f;
        const int Back = 128;   // steps kept (2.5 s at 0.02 s: more than FallS)
        const int Far = 4096;   // steps the middles are kept (82 s): only to tell how far the others moved; the rule asks no further back than Back
        sealed class Track
        {
            public WoodPiece P; public Vector3 A, B; public float H, HA, HB, Kg;                 // heights moved since the start, weight left
            public float Low, LowA, LowB, LowT, Peak, Mark, MarkT, Fast, Paid, In, In0, InNow, Shed; public int LowN; public string InHow = "";
            public readonly float[] Hs = new float[Back], Ks = new float[Back]; public readonly Vector3[] Ms = new Vector3[Far]; public float DeepT = -1f, DeepUp, DeepH; // when, and how high it already was, as it first sat over FallInM inside another (only told)
        }
        readonly List<Track> all = new List<Track>(); readonly HashSet<WoodPiece> popped = new HashSet<WoodPiece>(), fell = new HashSet<WoodPiece>(), told = new HashSet<WoodPiece>(); public readonly List<string> Told = new List<string>();   // each pop at 3 cm, with how deep it sat as it rose
        int n; float last;
        public int Tips, Falls, Pops; public float TipMax, TipInMax, FallMax, PopMax; public string PopWho = "";
        public readonly List<string> PopEvents = new List<string>(), FallEvents = new List<string>();
        public System.Func<WoodPiece, string> Context;   // what a pop's line adds (a gate: the piece's last wakes)

        public System.Func<WoodPiece, bool> Named; public const int NamedOthers = 3; public float NamedMax; public readonly List<string> NamedEvents = new List<string>(); readonly HashSet<WoodPiece> named = new HashSet<WoodPiece>();   // a person judged this piece's rise in this pile
        public bool Anew = true;                         // off: every rise from the lowest the piece has been, as before 12-27 (told beside it)
        public readonly Dictionary<WoodPiece, float> HighOf = new Dictionary<WoodPiece, float>(), PopOf = new Dictionary<WoodPiece, float>();   // each piece's highest rise over its lowest, whatever its class, and the highest that was a pop, let off by name or not
        static void Most(Dictionary<WoodPiece, float> d, WoodPiece p, float v) { if (!d.TryGetValue(p, out float o) || v > o) d[p] = v; }
        public System.Func<WoodPiece, float> Inside;     // how deep a piece sits inside any other now, m (null: not looked at)

        public void Start(IEnumerable<WoodPiece> pieces, float t = 0f)
        {
            all.Clear(); popped.Clear(); fell.Clear(); n = 0; last = t;
            foreach (var p in pieces) { var k = new Track { P = p, A = p.A, B = p.B, Kg = Left(p, out _, out _), LowT = t, MarkT = t }; k.Ks[0] = k.Kg; k.Ms[0] = p.Mid; all.Add(k); }
        }
        // the weight that is not ash, and where along the piece it begins and ends (0 to 1)
        static float Left(WoodPiece p, out float from, out float to)
        {
            float kg = 0f; int a = -1, b = -1; for (int i = 0; i < p.S.Length; i++) if (p.S[i].S != SegState.Ash) { if (a < 0) a = i; b = i; kg += p.S[i].Kg; }
            from = a < 0 ? 0f : (float)a / p.S.Length; to = (b + 1f) / p.S.Length; return a < 0 ? 0f : kg;
        }
        // every physics step, t in seconds; left: is the piece still in the world
        public void Step(float t, System.Func<WoodPiece, bool> left)
        {
            n++; float dt = Mathf.Max(1e-4f, t - last); last = t;
            foreach (var k in all)
            {
                float was = k.H; k.Kg = 0f;
                if (left(k.P))
                {
                    k.Kg = Left(k.P, out float f0, out float f1);
                    if (k.Kg > 0f) { float a = Mathf.Lerp(k.P.A.y, k.P.B.y, f0) - Mathf.Lerp(k.A.y, k.B.y, f0), b = Mathf.Lerp(k.P.A.y, k.P.B.y, f1) - Mathf.Lerp(k.A.y, k.B.y, f1); k.HA += a; k.HB += b; k.H += (a + b) * 0.5f; }
                    k.A = k.P.A; k.B = k.P.B;
                }
                k.Hs[n % Back] = k.H; k.Ks[n % Back] = k.Kg; k.Ms[n % Far] = (k.A + k.B) * 0.5f; k.Fast = Mathf.Max(k.Fast, (k.H - was) / dt);
            }
            foreach (var k in all) if (k.Kg > 0f) Class(k, t);
        }
        void Class(Track k, float t)
        {
            if (k.H < k.Low) { k.Low = k.H; k.LowA = k.HA; k.LowB = k.HB; k.Peak = k.Mark = k.H; }
            // still lying at its lowest (within 1 mm): the rise has not begun
            if (k.H < k.Low + StepM && k.Peak < k.Low + StepM) { k.LowT = k.MarkT = t; k.LowN = n; k.Fast = 0f; k.Paid = 0f; k.In = 0f; k.In0 = -1f; k.Shed = 0f; k.InHow = ""; k.DeepT = -1f; k.DeepUp = 0f; return; }
            if (Inside != null) { float inWas = k.InNow; k.InNow = Inside(k.P); if (k.In0 < 0f) k.In0 = k.InNow; else k.Shed += Mathf.Max(0f, inWas - k.InNow); /* what a push out gives back: only told */ k.In = Mathf.Max(k.In, k.InNow); if (k.DeepT < 0f && k.In > FallInM)
                {
                    k.DeepT = t - k.LowT; k.DeepH = Mathf.Min(k.H, k.Hs[(n - 1) % Back]); if (k.DeepH < k.Low + StepM) k.DeepH = k.Low; k.DeepUp = k.DeepH - k.Low; if (Anew && k.DeepH > k.Low) k.Peak = k.Mark = k.DeepH;
                }
                else if (Anew && k.DeepT >= 0f && k.H < k.DeepH) { k.DeepH = Mathf.Max(k.H, k.Low); k.Peak = k.Mark = k.DeepH; }
                 if ((n - k.LowN < 16 || (n - k.LowN) % 5 == 1) && k.H > k.Low + StepM && k.InHow.Length < 900) k.InHow += $"{(t - k.LowT):0.00} s {k.H - k.Low:0.000}/{k.InNow:0.000}, "; }
            if (k.H <= k.Peak) return; k.Peak = k.H; float up = k.H - (Anew && k.DeepT >= 0f ? k.DeepH : k.Low); Most(HighOf, k.P, k.H - k.Low);
            if (k.H >= k.Mark + StepM) { k.Mark = k.H; k.MarkT = t; }
            if (up <= RiseM) return;
            float dA = k.HA - k.LowA, dB = k.HB - k.LowB, lo = Mathf.Min(dA, dB), hi = Mathf.Max(dA, dB);
            if (lo < LowEndM && lo < hi * LowEndShare && k.In <= FallInM) { Tips++; TipMax = Mathf.Max(TipMax, up); TipInMax = Mathf.Max(TipInMax, k.In); return; }
            string who = $"{k.P.Kind} {k.P.Id} at {t / 60f:0.0} min";
            float took = k.MarkT - k.LowT, cost = k.Kg * up; k.Paid = n - k.LowN < Back ? Fell(k) : 0f;
            string line = $"{who}: up {up:0.000} m in {took:0.00} s, ends {dA:+0.000;-0.000} / {dB:+0.000;-0.000} m, at most {k.Fast:0.00} m/s, the rest fell {(n - k.LowN < Back ? $"{k.Paid / Mathf.Max(1e-6f, cost):0.0} times what it took" : "not measured, its lowest is over 2.5 s back")}, at most {k.In:0.000} m inside another ({k.In0:0.000} as it began; {k.Shed:0.000} given back while it rose)";
            if (took <= FallS + 1e-3f && k.Fast <= FallMs && k.Paid >= cost && k.In <= FallInM) { Falls++; FallMax = Mathf.Max(FallMax, up); if (up > PopFailM && fell.Add(k.P)) FallEvents.Add(line); return; }
            Most(PopOf, k.P, up);
            if (up > PopFailM && Named != null && Named(k.P) && n - k.LowN < Back && Moved(k, k.H - k.Low, out string w0) >= NamedOthers) { NamedMax = Mathf.Max(NamedMax, up); if (named.Add(k.P)) NamedEvents.Add($"{line}; others that moved further than it rose: {w0}"); return; }
            Pops++; if (up > PopMax) { PopMax = up; PopWho = who; }
            if (up > PopFailM && told.Add(k.P)) Told.Add($"{line}; others that moved further than it rose: {(n - k.LowN < Far ? Others(k, k.H - k.Low) : "window too long")}; it was at its lowest {t - k.LowT:0.00} s ago; {(k.DeepT < 0f ? "never over 1 cm inside another" : $"first over 1 cm inside another {k.DeepT:0.00} s after its lowest, when it had already risen {k.DeepUp:0.000} m")}; {k.H - k.Low:0.000} m over its lowest in all; up / inside as it rose: {k.InHow}");
            if (popped.Add(k.P)) PopEvents.Add(line + (Context != null ? $" [last wakes: {Context(k.P)}]" : ""));
        }
        // weight times height the other pieces came down since this one was lowest (what burnt away meanwhile does not count as a fall)
        float Fell(Track k) { float s = 0f; int i = k.LowN % Back; foreach (var q in all) if (q != k) s += Mathf.Min(q.Ks[i], q.Kg) * (q.Hs[i] - q.H); return s; }

        // the other pieces whose middle moved further than this one rose since it was lowest; the five that moved most, with how far, and down
        int Moved(Track k, float up, out string who)
        {
            int i = k.LowN % Far, c = 0; var l = new List<(float d, string s)>(); foreach (var q in all) if (q != k && q.Kg > 0f) { var m = (q.A + q.B) * 0.5f - q.Ms[i]; if (m.magnitude > up) { c++; l.Add((m.magnitude, $"{q.P.Kind} {q.P.Id} {m.magnitude:0.000} m (height {m.y:+0.000;-0.000})")); } }
            l.Sort((x, y) => y.d.CompareTo(x.d)); who = $"{c}: " + string.Join(", ", l.GetRange(0, Mathf.Min(5, l.Count)).ConvertAll(x => x.s)); return c;
        }

        string Others(Track k, float up) { Moved(k, up, out string who); return who; }
        // only told: how high a piece is now over its lowest so far, its two ends the same way, and its lowest itself (over where it started)
        public bool Now(WoodPiece p, out float up, out float endA, out float endB, out float low)
        {
            foreach (var k in all) if (k.P == p) { up = k.H - k.Low; endA = k.HA - k.LowA; endB = k.HB - k.LowB; low = k.Low; return k.Kg > 0f; }
            up = endA = endB = low = 0f; return false;
        }
        public int Followed => all.Count;
        public bool Fail => PopMax > PopFailM;
        public string Line => $"rises over 2 cm: tips {Tips} (most {TipMax:0.000} m, at most {TipInMax:0.000} m inside another), carried up by a falling pile {Falls} (most {FallMax:0.000} m), pops {Pops} (most {PopMax:0.000} m {PopWho})" + (FallEvents.Count > 0 ? "; carried over 3 cm: " + string.Join("; ", FallEvents) : "") + (NamedEvents.Count > 0 ? "; NAMED, let off: " + string.Join("; ", NamedEvents) : "") + (PopEvents.Count > 0 ? "; popped: " + string.Join("; ", PopEvents) : "");
    }
}
