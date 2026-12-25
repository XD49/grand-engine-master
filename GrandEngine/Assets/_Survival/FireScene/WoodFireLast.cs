using System;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.UI;

namespace GE.Survival.FireScene
{
    // FIRE-STATUS-1 (director 12-24): when he stands close to a fire and looks at it, the fire says "Lasts the night" or
    // "Will not last the night". No key: feeding stays by hand. The count (Systems, SYS-COAL-2 section 5): does the fuel that burns
    // now, or that will catch, reach the next dawn with the wind that gets in now. It burns a copy of the wood at the fire down by
    // the fire's own rule (WoodFire.Step), spread over frames. It counts again when fuel goes on or off, when the wind at the fire
    // changes (a wall closed, a gap opened), and every recountS while he looks.
    // Not counted: falling snow and snow melt, wood that rolls as the pile burns down, the wind rising in the night.
    [Serializable]
    public sealed class FireLastSettings
    {
        [Tooltip("Off: no words on the fire")] public bool on = true;
        [Tooltip("He is close: within this of the fire's middle, m")] public float lookM = 4.5f;
        [Tooltip("He looks at it: the crosshair within this of its nearest hot wood, deg")] public float lookDeg = 12f;
        [Tooltip("Once he looks at it, it stays looked at until the crosshair is this much further off, deg (at the edge the words must not blink)")] public float lookHoldDeg = 3f;
        [Tooltip("Without a flame and under this much heat, kW, it is embers: words of their own")] public float fireKw = 0.5f;
        [Tooltip("In the count the fire is out when no wood has flamed for this long, game s (a flame that comes back sooner counts on)")] public float flameGoneS = 20f;
        [Tooltip("Against flicker (Systems, SYS-COAL-2 5a): 'will not last' turns to 'lasts' only when the flame reaches this far past dawn, game s; it turns back as soon as the flame falls short of dawn")] public float yesPastS = 15f;
        [Tooltip("While he looks it counts again at least this often, s")] public float recountS = 1f;
        [Tooltip("A count is spread over frames: at most this many ms of a frame")] public float countMs = 3f;
        [Tooltip("The fire nearest him is counted before he looks, from this much further out than lookM, m (0 = only when he looks). A big fire takes about a second to count")] public float earlyM = 6f;
        [Tooltip("While he is near and does not look, its answer is made anew when it is older than this, s")] public float earlyAgainS = 5f;
        [Tooltip("The count's own step, game s (the fire itself steps 0.1; bigger = a quicker, rougher count)")] public float countStepS = 1f;
        [Tooltip("On: the fire is out when the last flame is gone (Systems, SYS-COAL-2 5a). Off: when its heat falls under outKw (the glow counts)")] public bool byFlame = true;
        [Tooltip("Heat under this is no fire, kW (the count by heat)")] public float outKw = 0.5f;
        [Tooltip("The open wind is the mean of this long, s (so a gust does not flip the words)")] public float windMeanS = 60f;
        [Tooltip("It counts again when the wind at the fire moved this much, m/s")] public float windStepMs = 0.25f;
        [Tooltip("Dawn is this many game seconds before the clock's own day start (0 = the day start)")] public float dawnEarlyS = 0f;
        [Tooltip("No flame at the start of the count (embers, or more heat than that): wood laid on has this long to flame, game s (a stick on 0.1 kW took 30)")] public float emberWaitS = 90f;
        public string yes = "Lasts the night", no = "Will not last the night";
        [Tooltip("Stand-in words (Lead 12-26; the wording is the director's): embers alone; embers with wood on them that will flame by the count")] public string embers = "Embers. Will not last.", catching = "Catching.";
    }

    public sealed partial class WoodFireRig
    {
        public FireLastSettings Last = new FireLastSettings();
        // the one input for a later forecast: tonight's wind in the open, m/s. Null = the wind now (its mean)
        [NonSerialized] public Func<float> TonightWindMs;
        public string LastWords { get; private set; } = "";      // what the fire says now ("" = nothing shown)
        public bool LastYes { get; private set; }
        public float LastLeftS { get; private set; }            // the count: the fire's heat holds this long, game s
        public float LastToDawnS { get; private set; }          // the next dawn is this far, game s
        public float LastWindAtFire { get; private set; }       // the wind the count took at the fire, m/s
        public int LastCounts { get; private set; }             // times counted (the gates)
        public WoodGroup LastFire { get; private set; }         // the fire he looks at
        public string LastWhy { get; private set; } = "";       // what made it count again

        Text lastText; float lastCountAt = -1e9f, lastWindSum, lastWindSampleAt = -1e9f, lastSigKg, lastSigWind; int lastSigN; Vector3 lastSigAt;
        readonly Queue<float> lastWind = new Queue<float>();

        // the open wind's mean over the last windMeanS (one sample a second)
        public float LastOpenWindMs
        {
            get { float now = WindMs; return lastWind.Count > 0 ? lastWindSum / lastWind.Count : now; }
        }
        void LastWindSample()
        {
            if (Time.time - lastWindSampleAt < 1f) return; lastWindSampleAt = Time.time;
            float w = WindMs; lastWind.Enqueue(w); lastWindSum += w;
            int keep = Mathf.Max(1, Mathf.RoundToInt(Last.windMeanS));
            while (lastWind.Count > keep) lastWindSum -= lastWind.Dequeue();
        }
        // the gates: forget the wind's past (after the weather was set by hand)
        public void LastWindReset() { lastWind.Clear(); lastWindSum = 0f; lastWindSampleAt = -1e9f; lastCountAt = -1e9f; }

        public float LastShelterAt(Vector3 at) => W != null && W.Snow != null ? Mathf.Clamp01(W.Snow.ShelterAt(new Vector2(at.x, at.z))) : 0f;
        // the wind that reaches this fire: the open wind (tonight's, or the mean of now) after the fire's shelter, as the wood feels it
        public float LastWindAt(WoodGroup g) => Mathf.Max(0f, TonightWindMs != null ? TonightWindMs() : LastOpenWindMs) * (g != null ? 1f - LastShelterAt(g.At) : 1f);
        // game seconds to the next dawn (by day: the rest of the day and the night)
        public float LastDawnInS()
        {
            var c = one ? one.Clock : null; if (c == null) return 0f;
            float cyc = DayClock.CycleS(c.S); return Mathf.Max(0f, Mathf.Repeat(cyc - Last.dawnEarlyS - c.T, cyc));
        }

        // The count: a copy of the wood at the fire, burnt down by the fire's own rule (WoodFire.Step, the same 0.1 s steps) with the
        // wind given (each piece behind its own shelter, as it lies now), until its heat falls under outKw or the horizon is reached. Cold wood at the fire is in the copy: it catches or
        // not by the same rule. The copy has no snow and its wood does not move.
        public sealed class LastSim
        {
            public WoodFire F; public WoodGroup G; public Vector3 At; public Vector2 WindToward; public float R, Wind, StepWind, Horizon, T, Now, FlameS, HeatS, StepS, GoneS; public bool Done, Embers; public float Kw0; public int Burning0; public string Why; public int Steps, Frames; public double Ms;
        }
        // FIRE-WORDS-1 (12-26): the count had every piece in the wind at the fire's middle; behind a gap in a wall some pieces can lie in the lee.
        // Not the cause of the short count (helped in one gate run of two). The copy's snow: the shelter where each piece lies, no snow
        sealed class LastLee : IWoodSnow
        {
            readonly IWoodSnow of; readonly Dictionary<(int, int), float> had = new Dictionary<(int, int), float>(); public LastLee(IWoodSnow of) { this.of = of; }
            public float SurfaceAt(Vector2 xz) => -1e6f; public float Melt(Vector2 xz, float radius, float metres) => 0f;
            public float ShelterAt(Vector2 xz) { var k = (Mathf.FloorToInt(xz.x * 4f), Mathf.FloorToInt(xz.y * 4f)); if (!had.TryGetValue(k, out float v)) had[k] = v = of.ShelterAt(xz); return v; }
        }
        // As logs burn they grow thinner and the pile sinks together, which keeps them in each other's heat; the copy's wood lay still. The pile's
        // pieces are laid at their first places drawn toward the foot of the fire by how thin the wood has grown (mean radius left / first radius):
        // down, and (inward 1) toward the middle too
        public sealed class LastSettle
        {
            readonly List<(WoodPiece p, Vector3 a, Vector3 b)> was = new List<(WoodPiece, Vector3, Vector3)>(); readonly Vector3 foot; readonly float r0; public float Down = 1f, Inward = 0f;
            public LastSettle(WoodFire f, Vector3 at) { float y = float.MaxValue; foreach (var p in f.Pieces) { was.Add((p, p.A, p.B)); y = Mathf.Min(y, Mathf.Min(p.A.y, p.B.y) - p.R); } foot = new Vector3(at.x, y, at.z); r0 = Thin(); }
            float Thin() { float s = 0f, w = 0f; foreach (var (p, _, _) in was) for (int i = 0; i < p.S.Length; i++) { float kg = p.S[i].Kg0; s += kg * (p.S[i].S == SegState.Ash ? 0f : WoodFire.SegR(p, i) / p.R); w += kg; } return w > 0f ? s / w : 1f; }
            public void Lay()
            {
                float t = r0 > 0f ? Mathf.Clamp01(Thin() / r0) : 1f, dn = Mathf.Lerp(1f, t, Down), inn = Mathf.Lerp(1f, t, Inward);
                foreach (var (p, a, b) in was) { var m = (a + b) * 0.5f - foot; var move = new Vector3(m.x * (inn - 1f), m.y * (dn - 1f), m.z * (inn - 1f)); p.A = a + move; p.B = b + move; }
            }
        }
        public LastSim LastStart(WoodGroup g, float windAtFire, float horizon, string why = "asked")
        {
            var sim = new LastSim { G = g, Wind = windAtFire, Horizon = horizon, Why = why, WindToward = WindToward, Done = true, StepS = Mathf.Max(StepS, Last.countStepS), Embers = LastEmbers(g, Last) }; sim.GoneS = g != null && g.Burning == 0 ? Mathf.Max(Last.emberWaitS, Last.flameGoneS) : Last.flameGoneS;
            if (g == null || W == null) return sim; sim.Kw0 = g.Kw; sim.Burning0 = g.Burning;
            sim.At = g.At; sim.R = g.Radius + 1.5f; sim.F = new WoodFire(W.Set) { HeldNeverCatch = W.HeldNeverCatch }; float r2 = sim.R * sim.R;
            foreach (var p in W.Pieces)
            {
                if (p.Held || p.Carried) continue; bool near = false;
                foreach (var sg in p.S) if ((sg.At - g.At).sqrMagnitude <= r2) { near = true; break; }
                if (near) sim.F.Pieces.Add(new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Fixed = p.Fixed, Alone = p.Alone });
            }
            if (sim.F.Pieces.Count == 0) return sim;
            float lee = LastShelterAt(g.At); sim.StepWind = windAtFire; if (W.Snow != null && lee < 0.95f) { sim.StepWind = windAtFire / (1f - lee); sim.F.Snow = new LastLee(W.Snow); } // the open wind that gives this much at the fire
            sim.F.Step(1e-4f, sim.WindToward, sim.StepWind); sim.Done = false; // the first step only finds the copy's fires
            return sim;
        }
        static bool LastFlame(WoodFire f) { foreach (var p in f.Pieces) if (p.AnyBurning) return true; return false; }
        static float LastSimKw(LastSim sim) { float kw = 0f; foreach (var gr in sim.F.Groups) if (!gr.Held && (gr.At - sim.At).magnitude <= sim.R + gr.Radius) kw += gr.Kw; return kw; }
        // moves the count on for at most this many ms of this frame; true when it is done (sim.T = how long the heat holds, game s)
        public bool LastRun(LastSim sim, float budgetMs)
        {
            if (sim.Done) return true; sim.Frames++; long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); double per = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            while (true)
            {
                for (int k = 0; k < 4; k++) sim.F.Step(sim.StepS, sim.WindToward, sim.StepWind);
                sim.Now += 4f * sim.StepS; sim.Steps += 4;
                if (LastFlame(sim.F)) sim.FlameS = sim.Now; if (LastSimKw(sim) >= Last.outKw) sim.HeatS = sim.Now; // the last flame seen, the last heat worth the name
                sim.T = Last.byFlame ? sim.FlameS : sim.HeatS;
                double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * per;
                if (sim.Now - sim.T >= (sim.FlameS > 0f ? Last.flameGoneS : sim.GoneS) || sim.Now >= sim.Horizon + Last.yesPastS) { sim.Done = true; sim.Ms += ms; return true; }
                if (ms >= budgetMs) { sim.Ms += ms; return false; }
            }
        }
        // the whole count at once (the gates; a hitch)
        public float LastFor(WoodGroup g, float windAtFire, float horizon) => LastWhole(g, windAtFire, horizon).T;
        public LastSim LastWhole(WoodGroup g, float windAtFire, float horizon, float stepS = 0f) { var sim = LastStart(g, windAtFire, horizon); if (stepS > 0f) sim.StepS = stepS; LastRun(sim, float.MaxValue); return sim; }

        // FIRE-WORDS-1 (Lead 12-26): no flame and little heat: embers. They say so, and wood laid on them that will flame says "Catching."
        public static bool LastEmbers(WoodGroup g, FireLastSettings set) => g != null && g.Burning == 0 && g.Kw < set.fireKw;
        public static string LastWordsOf(LastSim sim, bool yes, FireLastSettings set) => sim.Embers ? (sim.FlameS > 0f ? set.catching : set.embers) : yes ? set.yes : set.no;
        string lastSaid = ""; bool lastEmbers;                  // the last count's words, and whether it counted embers
        // what each fire said last (Lead 12-26): he looks away and back, or walks up to it again: its last words stand until the new count is done
        public sealed class LastMemory
        {
            public struct Answer { public Vector3 At; public string Said; public bool Yes, Embers; public float Kw; public int Burning; public float Made; }
            readonly List<Answer> all = new List<Answer>(); public const int Most = 16; public const float SameM = 1f;
            public int Count => all.Count;
            // Lead 12-26: wrong words are worse than a short silence. Kept only while what is cheaply seen has not changed: not out, its flame
            // not gone (or back on embers), its power not down by more than a third since the words were made
            public static bool Stands(Answer a, float kw, int burning) => kw > 0f && (burning > 0) == (a.Burning > 0) && kw >= a.Kw * (1f - DropShare); public const float DropShare = 1f / 3f;
            public void Clear() => all.Clear();
            public void Keep(Answer a) { all.RemoveAll(x => (x.At - a.At).sqrMagnitude <= SameM * SameM); if (all.Count >= Most) all.RemoveAt(0); all.Add(a); }
            public bool Find(Vector3 at, out Answer a) { int k = -1; float best = SameM * SameM; for (int i = 0; i < all.Count; i++) { float d = (all[i].At - at).sqrMagnitude; if (d <= best) { best = d; k = i; } } a = k >= 0 ? all[k] : default; return k >= 0; }
        }
        readonly LastMemory lastMemory = new LastMemory(); WoodFire lastMemoryOf; float lastGapFrom = -1f;
        public float LastGapS { get; private set; } public float LastGapMaxS { get; private set; } public int LastGaps { get; private set; } public int LastDropped { get; private set; } // he looks at a fire and it says nothing: how long, real s; the longest; times; old words dropped because the fire had changed
        public void LastGapReset() { LastGapS = LastGapMaxS = 0f; LastGaps = 0; }
        public void LastForget() { lastMemory.Clear(); LastFire = null; earlySim = null; } // the gates: as if he had never looked at a fire
        LastSim lastSim; bool lastHas, lastDirty; string lastDirtyWhy;
        public float LastSimMs { get; private set; } public int LastSimFrames { get; private set; } public int LastSimSteps { get; private set; } // the last count's cost
        public bool LastBusy => lastSim != null;                // a count is under way (spread over frames)
        void LastTake(LastSim sim)
        {
            bool was = LastYes, had = lastHas;
            LastLeftS = sim.T; LastToDawnS = sim.Horizon; LastWindAtFire = sim.Wind; LastYes = sim.T >= sim.Horizon + (had && was ? 0f : Last.yesPastS); LastCounts++; LastSimMs = (float)sim.Ms; LastSimFrames = sim.Frames; LastSimSteps = sim.Steps; LastWhy = sim.Why; lastCountAt = Time.time; lastHas = true; lastEmbers = sim.Embers; lastSaid = LastWordsOf(sim, LastYes, Last); lastMemory.Keep(new LastMemory.Answer { At = sim.At, Said = lastSaid, Yes = LastYes, Embers = lastEmbers, Kw = sim.Kw0, Burning = sim.Burning0, Made = Time.time });
            if (had && was != LastYes) Debug.Log($"WOODFIRE last: now '{(LastYes ? Last.yes : Last.no)}' ({sim.Why}): holds {LastLeftS / 60f:0.0} min, dawn in {LastToDawnS / 60f:0.0} min, wind at the fire {LastWindAtFire:0.0} m/s");
        }
        // counts now, at once, for this fire and sets the words (the gates)
        public bool LastCount(WoodGroup g, string why = "asked")
        {
            var sim = LastStart(g, LastWindAt(g), LastDawnInS(), why); LastRun(sim, float.MaxValue); lastSim = null; LastSig(g); LastTake(sim);
            return LastYes;
        }
        void LastSig(WoodGroup g) { lastSigKg = g.WoodKg; lastSigN = g.Pieces; lastSigAt = g.At; lastSigWind = LastWindAt(g); }

        // the fire he stands close to and looks at (null: none)
        public WoodGroup LastLookedAt()
        {
            var v = one && one.Valley != null ? one.Valley : null; if (v == null || !v.Camera || !v.Player) return null;
            return LastPick(W.Groups, Last, v.Camera.transform.position, v.Camera.transform.forward, v.Player.transform.position, LastFire != null, lastSigAt);
        }
        // the fire nearest the crosshair, measured to its hot wood (Lead 12-26; before: to a point 15 cm over the fire's middle, which a man
        // looking straight at the glowing end of a low fire could miss by 13 deg). looking / was: he looks at one now, and where it lay
        public static WoodGroup LastPick(List<WoodGroup> groups, FireLastSettings set, Vector3 eye, Vector3 fwd, Vector3 feet, bool looking, Vector3 was)
        {
            WoodGroup best = null; float bestA = float.MaxValue;
            foreach (var g in groups)
            {
                if (g.Held || g.Kw <= 0f) continue;
                var flat = g.At - feet; flat.y = 0f; if (flat.magnitude > set.lookM + g.Radius) continue;
                float a = LastLookOff(g, eye, fwd), wide = set.lookDeg + (looking && (g.At - was).sqrMagnitude <= 1f ? set.lookHoldDeg : 0f);
                if (a <= wide && a < bestA) { bestA = a; best = g; }
            }
            return best;
        }
        // how far off the crosshair is from the nearest hot wood of this fire, deg
        public static float LastLookOff(WoodGroup g, Vector3 eye, Vector3 fwd)
        {
            float best = 180f;
            foreach (var c in g.Caps) for (int k = 0; k <= 4; k++) { var to = Vector3.Lerp(c.a, c.b, k * 0.25f) - eye; if (to.sqrMagnitude > 0.0025f) best = Mathf.Min(best, Vector3.Angle(fwd, to)); }
            return best;
        }

        // he is near a fire and looks elsewhere: its answer is made ready, so it does not stand silent when he looks (Lead 12-26: under half a second)
        LastSim earlySim; public int LastEarly { get; private set; }
        // what it costs a frame (the gate): the most, the sum, frames with a count under way, and the most in a frame that only looked for the nearest
        public float LastEarlyMaxMs { get; private set; } public float LastEarlySumMs { get; private set; } public int LastEarlyBusy { get; private set; } public float LastEarlyIdleMaxMs { get; private set; }
        public void LastEarlyReset() { LastEarlyMaxMs = LastEarlySumMs = LastEarlyIdleMaxMs = 0f; LastEarlyBusy = 0; }
        void LastEarlyTick()
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); int done = LastEarly; bool busy = earlySim != null; LastEarlyDo(); busy |= earlySim != null || LastEarly != done;
            float ms = (float)((System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
            LastEarlyMaxMs = Mathf.Max(LastEarlyMaxMs, ms); LastEarlySumMs += ms; if (busy) LastEarlyBusy++; else LastEarlyIdleMaxMs = Mathf.Max(LastEarlyIdleMaxMs, ms);
        }
        void LastEarlyDo()
        {
            WoodGroup g = null; float best = float.MaxValue; var v = one.Valley; if (Last.earlyM <= 0f || v == null || !v.Player) { earlySim = null; return; }
            foreach (var q in W.Groups) { if (q.Held || q.Kw <= 0f) continue; var d = q.At - v.Player.transform.position; d.y = 0f; float m = d.magnitude - q.Radius; if (m <= Last.lookM + Last.earlyM && m < best) { best = m; g = q; } }
            if (g == null) { earlySim = null; return; }
            if (earlySim != null && (earlySim.At - g.At).sqrMagnitude > 1f) earlySim = null;
            if (earlySim == null) { if (lastMemory.Find(g.At, out var a) && LastMemory.Stands(a, g.Kw, g.Burning) && Time.time - a.Made < Last.earlyAgainS) return; earlySim = LastStart(g, LastWindAt(g), LastDawnInS(), "he is near it"); return; } // the copy is made in a frame of its own
            if (!LastRun(earlySim, Last.countMs)) return;
            bool yes = earlySim.T >= earlySim.Horizon + Last.yesPastS; LastEarly++;
            lastMemory.Keep(new LastMemory.Answer { At = earlySim.At, Said = LastWordsOf(earlySim, yes, Last), Yes = yes, Embers = earlySim.Embers, Kw = earlySim.Kw0, Burning = earlySim.Burning0, Made = Time.time }); earlySim = null;
        }

        void LastTick()
        {
            if (W == null || one == null || one.Clock == null) return;
            LastWindSample(); if (lastMemoryOf != W) { lastMemoryOf = W; lastMemory.Clear(); earlySim = null; }
            var g = Last.on && GE.Survival.Core.OldHud.Tests ? LastLookedAt() : null; // Lead 12-25: the fire's words only behind F12 until FIRE-STATUS-1 passes the Checker
            if (g == null) { LastFire = null; LastWords = ""; lastSim = null; lastHas = false; lastDirty = false; lastGapFrom = -1f; if (lastText) lastText.text = ""; if (Last.on && GE.Survival.Core.OldHud.Tests) LastEarlyTick(); else earlySim = null; return; }
            string why = null;
            if (g != LastFire && (LastFire == null || (g.At - lastSigAt).sqrMagnitude > 1f)) {
                why = "he looks at it"; lastSim = null; lastDirty = false; lastHas = lastMemory.Find(g.At, out var was); if (lastHas && !LastMemory.Stands(was, g.Kw, g.Burning)) { lastHas = false; LastDropped++; }
                if (lastHas) { lastSaid = was.Said; LastYes = was.Yes; lastEmbers = was.Embers; }
            }
            else if (lastHas && LastEmbers(g, Last) != lastEmbers && lastSim == null) why = lastEmbers ? "the embers caught" : "down to embers";
            else if (g.Pieces != lastSigN || g.WoodKg > lastSigKg + 0.05f) why = "fuel was put on or taken off";
            else if (Mathf.Abs(LastWindAt(g) - lastSigWind) >= Last.windStepMs) why = "the wind at the fire changed";
            else if (lastSim == null && Time.time - lastCountAt >= Last.recountS) why = "time";
            LastFire = g;
            // a count under way is finished first (its answer shows), then the next one starts: nothing that changed is lost
            if (why != null && lastSim != null) { if (why != "time") { lastDirty = true; lastDirtyWhy = why; LastSig(g); } why = null; }
            if (why == null && lastSim == null && lastDirty) why = lastDirtyWhy;
            if (why == "he looks at it" && earlySim != null && (earlySim.At - g.At).sqrMagnitude <= 1f) { lastSim = earlySim; LastSig(g); why = null; } // the count begun before he looked goes on
            earlySim = null;
            if (why != null) { lastSim = LastStart(g, LastWindAt(g), LastDawnInS(), why); LastSig(g); lastDirty = false; }
            if (lastSim != null && LastRun(lastSim, Last.countMs)) { LastTake(lastSim); lastSim = null; }
            LastWords = lastHas ? lastSaid : ""; // the words stay as they were until the new count is done
            if (LastWords == "") { if (lastGapFrom < 0f) lastGapFrom = Time.unscaledTime; }
            else if (lastGapFrom >= 0f) { LastGapS = Time.unscaledTime - lastGapFrom; LastGapMaxS = Mathf.Max(LastGapMaxS, LastGapS); LastGaps++; lastGapFrom = -1f; }
            if (!lastText && aimText)
            {
                lastText = Label(aimText.transform.parent, aimText.font, 18, TextAnchor.UpperCenter, new Vector2(0.5f, 0.5f), new Vector2(0f, -48f), new Vector2(600f, 30f));
                lastText.name = "fire lasts the night (FIRE-STATUS-1)";
            }
            if (lastText) lastText.text = LastWords;
        }
    }
}
