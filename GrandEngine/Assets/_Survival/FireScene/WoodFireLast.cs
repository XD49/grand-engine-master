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
    // The snow that falls now is counted (Lead 12-26: left out, small fires in snowfall were counted up to 60% too long), under a roof none.
    // The wind and snow still to come this night are counted where the scene knows them (ITonightWeather, Lead 12-26). Not counted: snow melt, wood that rolls as the pile burns down.
    // The night's weather, asked ahead (Lead 12-26): the open wind, m/s, and the falling snow, cm/h, this many seconds from now. Read only.
    // One question, any source: today NightScene's fixed rule; a scene on WeatherSim can answer it with a second sim of the same seed run ahead.
    // False = not known ahead (weather set by hand): the count then takes the weather of now.
    public interface ITonightWeather { bool Ahead(float inS, out float windMs, out float fallCmH); }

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
        [Tooltip("A count is spread over frames: this many ms of a frame; the last step can run a little over, 0.11 ms at most in the five gate runs of 12-26, and a frame must stay under 2.5")] public float countMs = 2.2f;
        [Tooltip("Off (Lead 12-26): only wood that is already hot counts, so 'lasts' waits until a new log has caught; a promise that fails can kill him, a late one cannot. On: a cold log counts as if it will catch, by the fire's own rule")] public bool coldCounts = false;
        [Tooltip("This share of the count is believed. The logs roll as they burn, so a count can come out a little long, and too long kills him (Lead 12-26: never over 10%). A STAND-IN, fitted to five burns: a sixth can break it")] public float sureShare = 0.92f;
        [Tooltip("While sticks still burn at two logs or more, the logs may yet part as the sticks under them go: 'lasts' then also needs a second count with the wood this much further apart, m (0 = off); when only that one falls short the fire says it cannot be judged yet. A STAND-IN, the Lead's pick 12-26 and 12-27, the director's to judge")] public float apartM = 0.30f;
        [Tooltip("Wood thinner than this is a stick, from this up a log (the fire's own kinds), cm")] public float logCm = 5f;
        [Tooltip("The fire nearest him is counted before he looks, from this much further out than lookM, m (0 = only when he looks). A big fire takes about a second to count")] public float earlyM = 6f;
        [Tooltip("While he is near and does not look, its answer is made anew when it is older than this, s")] public float earlyAgainS = 5f;
        [Tooltip("FIRE-WORDS-HOLD-1 (fire.words_hold on): a held answer falls at once when the fire burns this share below the count's own curve; this share above it, it is counted again (the words stay meanwhile)")] public float holdKwShare = 0.25f;
        [Tooltip("FIRE-WORDS-HOLD-1: with nothing changed, a held answer is counted again this often anyway, s (against drift)")] public float holdAgainS = 120f;
        [Tooltip("FIRE-WORDS-HOLD-1: the clock may stray this far from the time that passed before it counts as set (a sleep, a set clock, a load), s")] public float holdClockS = 30f;
        [Tooltip("FIRE-WORDS-COARSE-1 (fire.words_coarse on): the count steps coarseStepS from this far into it, game s")] public float coarseAfterS = 600f;
        [Tooltip("FIRE-WORDS-COARSE-1: the coarse step, game s; the count's own step again in the last coarseNearS before the horizon, under coarseKwShare of its top kW, without a flame, and coarseEventS after a piece catches or burns through, or the wind steps (the wind is looked at ahead)")] public float coarseStepS = 3f;
        [Tooltip("FIRE-WORDS-COARSE-1: the count's own step this long before the horizon, game s")] public float coarseNearS = 600f;
        [Tooltip("FIRE-WORDS-COARSE-1: the count's own step under this share of the highest kW the count has seen")] public float coarseKwShare = 0.25f;
        [Tooltip("FIRE-WORDS-COARSE-1: the count's own step this long after an event it sees, game s")] public float coarseEventS = 60f;
        [Tooltip("The count's own step, game s (the fire itself steps 0.1; bigger = a quicker, rougher count)")] public float countStepS = 1f;
        [Tooltip("On: the fire is out when the last flame is gone (Systems, SYS-COAL-2 5a). Off: when its heat falls under outKw (the glow counts)")] public bool byFlame = true;
        [Tooltip("Heat under this is no fire, kW (the count by heat)")] public float outKw = 0.5f;
        [Tooltip("The open wind is the mean of this long, s (so a gust does not flip the words)")] public float windMeanS = 60f;
        [Tooltip("It counts again when the wind at the fire moved this much, m/s")] public float windStepMs = 0.25f;
        [Tooltip("Dawn is this many game seconds before the clock's own day start (0 = the day start)")] public float dawnEarlyS = 0f;
        [Tooltip("No flame at the start of the count (embers, or more heat than that): wood laid on has this long to flame, game s (a stick on 0.1 kW took 30)")] public float emberWaitS = 90f;
        public string yes = "Lasts the night", no = "Will not last the night";
        [Tooltip("Stand-in words (Lead 12-26; the wording is the director's): embers alone; embers with wood on them that will flame by the count")] public string embers = "Embers. Will not last.", catching = "Catching.";
        [Tooltip("STAND-IN words (Lead 12-27; the wording is the UI's and the director's): sticks still burn under the logs, and it is not known yet whether the fire will last")] public string unsure = "Still catching. Too soon to tell.";
    }

    public sealed partial class WoodFireRig
    {
        public FireLastSettings Last = new FireLastSettings();
        // the one input for a later forecast: tonight's wind in the open, m/s. Null = the wind now (its mean)
        [NonSerialized] public Func<float> TonightWindMs;
        [NonSerialized] public Func<float> TonightFallCmH;      // and tonight's falling snow, cm/h. Null = the snow that falls now
        [NonSerialized] public ITonightWeather Tonight;          // the night's weather ahead; the two above, when set, win over it
        public string LastWords { get; private set; } = "";      // what the fire says now ("" = nothing shown)
        public enum LastState { No, Yes, Unsure }                // Unsure: the plain count says yes, the one with the wood apart does not (Lead 12-27)
        public LastState LastSays { get; private set; } public bool LastYes => LastSays == LastState.Yes;
        public float LastLeftS { get; private set; }            // the count: the fire's heat holds this long, game s
        public float LastToDawnS { get; private set; }          // the next dawn is this far, game s
        public float LastWindAtFire { get; private set; }       // the wind the count took at the fire, m/s
        public int LastCounts { get; private set; }             // times counted (the gates)
        public WoodGroup LastFire { get; private set; }         // the fire he looks at
        public string LastWhy { get; private set; } = "";       // what made it count again
        public string LastPendingWhy => lastSim != null ? "started: " + lastSim.Why : lastDirty ? "queued: " + lastDirtyWhy : ""; // the gates (Lead 1 Jan): the count under way, or the one waiting for it; reads only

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

        // WIND-1 (home 12-29): the count's shelter takes the cobble ring by the home wind's way (unset: the live one, as before)
        public float LastShelterAt(Vector3 at) => W != null && W.Snow != null ? Mathf.Clamp01(W.Snow is GridWoodSnow gs ? gs.ShelterAt(new Vector2(at.x, at.z), true) : W.Snow.ShelterAt(new Vector2(at.x, at.z))) : 0f;
        // the wind that reaches this fire: the open wind (tonight's, or the mean of now) after the fire's shelter, as the wood feels it
        // WIND-1 (home 12-29): with a home wind set, the open wind is the home wind at the fire, so a short turn or lull does not flip the words
        public float LastWindAt(WoodGroup g) => Mathf.Max(0f, TonightWindMs != null ? TonightWindMs() : FireWind.HomeSource != null && g != null ? FireWind.At(g.At, true).ms : LastOpenWindMs) * (g != null ? 1f - LastShelterAt(g.At) : 1f);
        // game seconds to the next dawn (by day: the rest of the day and the night)
        public float LastDawnInS()
        {
            var c = one ? one.Clock : null; if (c == null) return 0f;
            float cyc = DayClock.CycleS(c.S); return Mathf.Max(0f, Mathf.Repeat(cyc - Last.dawnEarlyS - c.T, cyc));
        }

        // The count: a copy of the wood at the fire, burnt down by the fire's own rule (WoodFire.Step, the same 0.1 s steps) with the
        // wind given, until its heat falls under outKw or the horizon is reached. Cold wood at the fire is in the copy: it catches or
        // not by the same rule. The snow that falls now lands on the copy, not under a roof; the snow it lies in stays as it is; its wood does not move.
        public sealed class LastSim
        {
            public bool Coarse; public float FineTill, KwNow, KwTop, WindWas; public int BurnN = -1; public bool FlameNow = true; // FIRE-WORDS-COARSE-1 (fire.words_coarse on)
            public HashSet<int> Ids; public List<float> Curve; // FIRE-WORDS-HOLD-1 (fire.words_hold on): the wood in the copy, and its kW at each whole minute of the count
            public ITonightWeather Sky; public float Open, FallMul, MadeAt; // Sky: the weather ahead, asked at each step; null = the wind and snow it began with
            public WoodFire F; public HashSet<int> Others; public float Fall; public WoodGroup G; public Vector3 At; public Vector2 WindToward; public float R, Wind, StepWind, Horizon, T, Now, FlameS, HeatS, StepS, GoneS; public bool Done, Embers; public float Kw0; public int Burning0; public string Why; public int Steps, Frames; public double Ms, StepMaxMs; public int StepMaxAt, Collected; public float Sure = 1f; public float SureT => T * Sure; public bool Loose, WideDue; public LastSim Wide; // Loose: sticks burn at two logs or more; Wide: the second count, with the wood further apart
        }
        public LastSim LastStart(WoodGroup g, float windAtFire, float horizon, string why = "asked", bool ahead = false)
        {
            var sim = new LastSim { G = g, Wind = windAtFire, Horizon = horizon, Why = why, WindToward = FireWind.HomeSource != null && g != null ? FireWind.At(g.At, true).toward : WindToward, Done = true, StepS = Mathf.Max(StepS, Last.countStepS), Embers = LastEmbers(g, Last), Coarse = FireWordsCoarseOn }; sim.GoneS = g != null && g.Burning == 0 ? Mathf.Max(Last.emberWaitS, Last.flameGoneS) : Last.flameGoneS;
            sim.Sure = Mathf.Clamp(Last.sureShare, 0.5f, 1f); if (g == null || W == null) return sim; sim.Kw0 = g.Kw; sim.Burning0 = g.Burning;
            sim.At = g.At; sim.R = g.Radius + 1.5f; sim.F = new WoodFire(W.Set) { HeldNeverCatch = W.HeldNeverCatch }; sim.F.Roofs.AddRange(W.Roofs); sim.F.Overhead = W.Overhead; sim.F.OverheadStored = W.OverheadStored; // ROOF-1: the same answer the fire itself gets
            sim.Fall = Mathf.Max(0f, TonightFallCmH != null ? TonightFallCmH() : FallCmH) * (W.Snow != null ? W.Set.burnSpeed : 1f); // the fire's own rule: with a snow ground, landing snow counts on the burn clock; the copy has no snow ground, so it is put on here
            sim.Open = 1f - LastShelterAt(g.At); sim.FallMul = W.Snow != null ? W.Set.burnSpeed : 1f; sim.MadeAt = Time.time; if (ahead) sim.Sky = Tonight; // ahead: the game's own counts; a caller that gives its own wind keeps it
            float r2 = sim.R * sim.R; if (FireWordsHoldOn) sim.Ids = new HashSet<int>();
            foreach (var p in W.Pieces)
            {
                if (p.Held || p.Carried || (!Last.coldCounts && !sim.Embers && !p.AnyHot)) continue; bool near = false;
                foreach (var sg in p.S) if ((sg.At - g.At).sqrMagnitude <= r2) { near = true; break; }
                if (near) sim.Ids?.Add(p.Id);
                if (near) sim.F.Pieces.Add(new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Fixed = p.Fixed, Alone = p.Alone });
                if (near && !LastOfFire(p, g)) (sim.Others ??= new HashSet<int>()).Add(p.Id);
            }
            if (sim.F.Pieces.Count == 0) return sim;
            int logs = 0; bool thin = false; foreach (var p in sim.F.Pieces) if (!p.Fixed && (sim.Others == null || !sim.Others.Contains(p.Id))) { if (p.Cm >= Last.logCm) logs++; else if (p.AnyBurning) thin = true; }
            sim.Loose = logs > 1 && thin;
            sim.StepWind = windAtFire; // the same wind for every piece: each behind its own shelter made the count up to 16% too long (12-26), and it may not be over 10%
            sim.F.Step(1e-4f, sim.WindToward, sim.StepWind, sim.Fall); sim.Done = false; // the first step only finds the copy's fires
            if (sim.Ids != null) sim.Curve = new List<float> { LastSimKw(sim) };
            return sim;
        }
        // the last flame of the fire he looks at: a neighbour fire near enough to be in the copy (its heat counts) says nothing for this one (Lead 12-26)
        static bool LastFlame(LastSim sim) { foreach (var p in sim.F.Pieces) if (p.AnyBurning && (sim.Others == null || !sim.Others.Contains(p.Id))) return true; return false; }
        // false: it gives off heat, and none of that heat is this fire's (the fire's own list of its hot parts); or it is cold and lies nearer to another fire's hot parts (the Checker 12-26)
        bool LastOfFire(WoodPiece p, WoodGroup g)
        {
            if (g.Caps.Count == 0) return true; bool hot = false;
            foreach (var s in p.S)
            {
                if (s.Kw <= 0f || s.S == SegState.Ash) continue; hot = true;
                foreach (var c in g.Caps) { var ab = c.b - c.a; float k = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(s.At - c.a, ab) / ab.sqrMagnitude) : 0f; if ((c.a + ab * k - s.At).sqrMagnitude <= 0.0025f) return true; } // 5 cm: the wood may have settled since the fire's last step
            }
            if (hot) return false;
            float mine = LastGap(p, g); foreach (var q in W.Groups) if (q != g && !q.Held && q.Kw > 0f && LastGap(p, q) < mine) return false; return true;
        }
        static float LastGap(WoodPiece p, WoodGroup g)
        {
            float best = float.MaxValue; foreach (var s in p.S) foreach (var c in g.Caps) { var ab = c.b - c.a; float k = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(s.At - c.a, ab) / ab.sqrMagnitude) : 0f; best = Mathf.Min(best, (c.a + ab * k - s.At).sqrMagnitude); } return best;
        }
        // the wind and the snow of the moment the count has come to
        void LastSky(LastSim sim)
        {
            if (sim.Sky == null || !sim.Sky.Ahead(Mathf.Max(0f, sim.MadeAt + sim.Now - Time.time), out float wind, out float fall)) return;
            if (TonightWindMs == null) sim.StepWind = Mathf.Max(0f, wind) * sim.Open; if (TonightFallCmH == null) sim.Fall = Mathf.Max(0f, fall) * sim.FallMul;
        }
        static float LastSimKw(LastSim sim) { float kw = 0f; foreach (var gr in sim.F.Groups) if (!gr.Held && (gr.At - sim.At).magnitude <= sim.R + gr.Radius) kw += gr.Kw; return kw; }
        // moves the count on for at most this many ms of this frame; true when it is done (sim.T = how long the heat holds, game s)
        public bool LastRun(LastSim sim, float budgetMs)
        {
            if (sim.Done) return true; sim.Frames++; long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); double per = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            int gc0 = System.GC.CollectionCount(0); double was = 0.0;
            while (true)
            {
                LastSky(sim); float dt = sim.Coarse ? LastCoarseStep(sim) : sim.StepS; sim.F.Step(dt, sim.WindToward, sim.StepWind, sim.Fall); sim.Now += dt; sim.Steps++;
                bool flame = LastFlame(sim); if (flame) sim.FlameS = sim.Now; float kwNow = LastSimKw(sim); if (sim.Coarse) LastCoarseSaw(sim, flame, kwNow); if (kwNow >= Last.outKw) sim.HeatS = sim.Now; // the last flame seen, the last heat worth the name
                if (sim.Curve != null) while (sim.Curve.Count * 60f <= sim.Now) sim.Curve.Add(kwNow);
                sim.T = Last.byFlame ? sim.FlameS : sim.HeatS;
                double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * per;
                if (sim.Now - sim.T >= (sim.FlameS > 0f ? Last.flameGoneS : sim.GoneS) || sim.Now * sim.Sure >= sim.Horizon + Last.yesPastS) { sim.Done = true; sim.Ms += ms; sim.Collected += System.GC.CollectionCount(0) - gc0; return true; }
                double one1 = ms - was; was = ms; if (one1 > sim.StepMaxMs) { sim.StepMaxMs = one1; sim.StepMaxAt = sim.Steps; }
                if (ms + one1 > budgetMs) { sim.Ms += ms; sim.Collected += System.GC.CollectionCount(0) - gc0; return false; } // stops before the step that would go over
            }
        }
        // FIRE-WORDS-COARSE-1 (the Lead 1 Jan, fire.words_coarse): far from anything that decides, the count steps coarseStepS; it never steps past a whole minute (the kW curve is read there)
        float LastCoarseStep(LastSim sim)
        {
            float c = Mathf.Max(sim.StepS, Last.coarseStepS), toMin = Mathf.Ceil((sim.Now + 1e-3f) / 60f) * 60f - sim.Now;
            if (sim.Now < Last.coarseAfterS || sim.Now < sim.FineTill || !sim.FlameNow || sim.KwNow < sim.KwTop * Last.coarseKwShare) return sim.StepS;
            if ((sim.Now + c) * sim.Sure >= sim.Horizon - Last.coarseNearS) return sim.StepS; // the last minutes before the horizon decide the words
            if (sim.Sky != null && TonightWindMs == null && sim.Sky.Ahead(Mathf.Max(0f, sim.MadeAt + sim.Now + c - Time.time), out float wind, out _) && Mathf.Abs(Mathf.Max(0f, wind) * sim.Open - sim.StepWind) >= Last.windStepMs) return sim.StepS; // the wind steps inside it
            return toMin >= sim.StepS ? Mathf.Min(c, toMin) : sim.StepS;
        }
        void LastCoarseSaw(LastSim sim, bool flame, float kw)
        {
            int n = 0; foreach (var p in sim.F.Pieces) if (p.AnyBurning && (sim.Others == null || !sim.Others.Contains(p.Id))) n++;
            bool ev = (sim.BurnN >= 0 && n != sim.BurnN) || (sim.Steps > 1 && Mathf.Abs(sim.StepWind - sim.WindWas) >= Last.windStepMs) || flame != sim.FlameNow;
            if (ev) sim.FineTill = sim.Now + Last.coarseEventS; sim.BurnN = n; sim.WindWas = sim.StepWind; sim.FlameNow = flame; sim.KwNow = kw; sim.KwTop = Mathf.Max(sim.KwTop, kw);
        }
        // the gates: a whole count with its kW at each whole minute, fine or coarse
        public LastSim LastWholeCurve(WoodGroup g, float windAtFire, float horizon, bool coarse) { var sim = LastStart(g, windAtFire, horizon); sim.Coarse = coarse; if (sim.F != null) sim.Curve = new List<float> { LastSimKw(sim) }; while (!LastDone(sim, float.MaxValue)) { } return sim; }
        // GUARD (Lead 12-26): the fire's own wood set further from its middle, half the gap each
        public static void LastSpread(LastSim sim, float gapM)
        {
            if (sim.F == null) return;
            foreach (var p in sim.F.Pieces)
            {
                if (p.Fixed || (sim.Others != null && sim.Others.Contains(p.Id))) continue; var d = p.Mid - sim.At; d.y = 0f;
                if (d.magnitude < 0.01f) { d = Vector3.Cross(Vector3.up, p.B - p.A); d.y = 0f; } var m = d.normalized * (gapM * 0.5f); p.A += m; p.B += m; p.Layout();
            }
        }
        // the count and, when it says 'lasts' while sticks burn at two logs or more, the second one with the wood apart. Each copy is made in a frame of its own; the words that stand, stand until both are done
        public bool LastDone(LastSim sim, float budgetMs)
        {
            if (!sim.WideDue) { if (!LastRun(sim, budgetMs)) return false; if (!sim.Loose || Last.apartM <= 0f || sim.SureT < sim.Horizon) return true; sim.WideDue = true; return false; }
            if (sim.Wide == null)
            {
                WoodGroup g = null; float best = 1f; foreach (var q in W.Groups) { float d = (q.At - sim.At).sqrMagnitude; if (!q.Held && d < best) { best = d; g = q; } } // the fire's groups are made anew as it burns; none left: the second count is empty and falls short
                sim.Wide = LastStart(g, sim.Wind, sim.Horizon, sim.Why, sim.Sky != null); sim.Wide.StepS = sim.StepS; sim.Wide.Coarse = sim.Coarse; LastSpread(sim.Wide, Last.apartM); LastWides++; return false;
            }
            if (!LastRun(sim.Wide, budgetMs)) return false;
            sim.Ms += sim.Wide.Ms; sim.Frames += sim.Wide.Frames; sim.Steps += sim.Wide.Steps; if (sim.Wide.StepMaxMs > sim.StepMaxMs) { sim.StepMaxMs = sim.Wide.StepMaxMs; sim.StepMaxAt = sim.Wide.StepMaxAt; } return true;
        }
        public int LastWides { get; private set; }              // second counts made (the gates)
        // does the count reach this far past dawn, and the second one too where it was asked
        public static bool LastReaches(LastSim sim, float pastS) => sim.SureT >= sim.Horizon + pastS && (sim.Wide == null || sim.Wide.SureT >= sim.Wide.Horizon + pastS);
        // the three states. A yes needs both counts; when only the wood set apart falls short it is not a no: it cannot be judged yet, until no stick burns there. What it said last holds down to dawn itself; a new yes, also out of 'unsure', needs the whole margin
        public static LastState LastJudge(LastSim sim, LastState was, float pastS)
        {
            if (LastReaches(sim, was == LastState.Yes ? 0f : pastS)) return LastState.Yes;
            return sim.Wide != null && sim.SureT >= sim.Horizon + (was == LastState.No ? pastS : 0f) ? LastState.Unsure : LastState.No;
        }
        // both counts at once
        public LastSim LastAll(WoodGroup g, float windAtFire, float horizon, string why = "asked", bool ahead = false) { var sim = LastStart(g, windAtFire, horizon, why, ahead); while (!LastDone(sim, float.MaxValue)) { } return sim; }
        // the whole count at once (the gates; a hitch), the plain one
        public float LastFor(WoodGroup g, float windAtFire, float horizon) => LastWhole(g, windAtFire, horizon).T;
        public LastSim LastWhole(WoodGroup g, float windAtFire, float horizon, float stepS = 0f) { var sim = LastStart(g, windAtFire, horizon); if (stepS > 0f) sim.StepS = stepS; LastRun(sim, float.MaxValue); return sim; }

        // FIRE-WORDS-1 (Lead 12-26): no flame and little heat: embers. They say so, and wood laid on them that will flame says "Catching."
        public static bool LastEmbers(WoodGroup g, FireLastSettings set) => g != null && g.Burning == 0 && g.Kw < set.fireKw;
        public static string LastWordsOf(LastSim sim, LastState says, FireLastSettings set) => sim.Embers ? (sim.FlameS > 0f ? set.catching : set.embers) : says == LastState.Yes ? set.yes : says == LastState.Unsure ? set.unsure : set.no;
        string lastSaid = ""; bool lastEmbers;                  // the last count's words, and whether it counted embers
        // what each fire said last (Lead 12-26): he looks away and back, or walks up to it again: its last words stand until the new count is done
        public sealed class LastMemory
        {
            public struct Answer { public Vector3 At; public string Said; public LastState Says; public bool Embers; public float Kw; public int Burning; public float Made;
                public HashSet<int> Ids; public float[] Curve; public float Wind, Dawn, From, R; } // FIRE-WORDS-HOLD-1: the wood counted, its kW each minute, the wind, dawn and start of the count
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
        // FIRE-WORDS-HOLD-1 (the Lead 1 Jan; fire.words_hold, off = as before): a change drops the count under way (Q2), a finished count holds until something real changes (Q1)
        public static bool FireWordsCoarseOn; // FIRE-WORDS-COARSE-1, off: the count steps as before
        public static bool FireWordsHoldOn; int lastDrops; public int LastDrops { get; private set; }
        public int LastTickFrame { get; private set; } public int LastFallFrame { get; private set; } public float LastTakenMadeAt { get; private set; } HashSet<int> lastTakenIds; public bool LastTakenHolds(int id) => lastTakenIds != null && lastTakenIds.Contains(id); // FIRE-WORDS-HOLD-1 checks (the Lead 1 Jan): read only
        public int LastHeldFalls { get; private set; } public int LastHeldSafety { get; private set; } float earlyLookAt; // a held "lasts" that fell; safety recounts begun
        LastMemory.Answer LastHeldOf(LastSim sim, LastMemory.Answer a) { if (sim.Ids == null) return a; a.Ids = sim.Ids; a.Curve = sim.Curve?.ToArray(); a.Wind = sim.Wind; a.Dawn = sim.Horizon; a.From = sim.MadeAt; a.R = sim.R; return a; }
        LastMemory.Answer LastSnap(LastSim sim) => new LastMemory.Answer { At = sim.At, Says = lastHas ? LastSays : LastState.No, Embers = lastHas && lastEmbers, Burning = sim.Burning0, Made = Time.time, Ids = sim.Ids, Wind = sim.Wind, Dawn = sim.Horizon, From = sim.MadeAt, R = sim.R }; // the count under way: what changed since it began
        float LastLiveKw(Vector3 at, float r) { float kw = 0f; foreach (var gr in W.Groups) if (!gr.Held && (gr.At - at).magnitude <= r + gr.Radius) kw += gr.Kw; return kw; } // the live fire, measured as the count measures its copy
        // null: the finished count still holds. Else why it is counted again; falls: a "lasts" that may not stand one frame longer (Lead 1 Jan: never a false promise).
        // As time passes the hold left and the time to dawn go down together, so a count stays right while the fire burns as counted: that is what is watched
        string LastHeld(LastMemory.Answer a, WoodGroup g, out bool falls)
        {
            falls = false; if (a.Ids == null || W == null || g == null) return "no held count";
            bool promise = a.Says != LastState.No && !a.Embers; float e = Time.time - a.From, dawn = LastDawnInS();
            if (Mathf.Abs(dawn - (a.Dawn - e)) > Last.holdClockS) { falls = promise && dawn > a.Dawn - e; return "the clock was set"; } // a sleep, a set clock, a load; dawn further than counted: the promise falls
            if ((g.Burning > 0) != (a.Burning > 0)) { falls = promise && g.Burning == 0; return g.Burning == 0 ? "down to embers" : "the embers caught"; }
            float wind = LastWindAt(g); if (Mathf.Abs(wind - a.Wind) >= Last.windStepMs) { falls = promise && wind > a.Wind; return "the wind at the fire changed"; } // more wind can only shorten it (the walls too)
            float r2 = a.R * a.R;
            foreach (var p in W.Pieces) // only wood he lays on or takes off is a change; wood that burns away as counted is not (its id stays, or the piece is gone)
            {
                bool near = false; foreach (var sg in p.S) if ((sg.At - a.At).sqrMagnitude <= r2) { near = true; break; }
                if (a.Ids.Contains(p.Id)) { if (p.Held || p.Carried || !near) { falls = promise; return "fuel was put on or taken off"; } }
                else if (near && !p.Held && !p.Carried && (Last.coldCounts || a.Embers || p.AnyHot)) return "fuel was put on or taken off";
            }
            if (a.Curve != null)
            {
                int k = Mathf.FloorToInt(e / 60f);
                if (k + 1 >= a.Curve.Length) { falls = promise; return "past its count"; }
                float c = Mathf.Lerp(a.Curve[k], a.Curve[k + 1], e / 60f - k), kw = LastLiveKw(a.At, a.R);
                if (c >= Last.outKw && kw < c * (1f - Last.holdKwShare)) { falls = promise; return "it burns below its count"; }
                if (c >= Last.outKw && kw > c * (1f + Last.holdKwShare)) return "it burns above its count";
            }
            if (Time.time - a.Made >= Last.holdAgainS) return "safety: nothing changed, counted again";
            return null;
        }
        void LastTake(LastSim sim)
        {
            lastDrops = 0; var was = LastSays; bool had = lastHas; string saidWas = lastSaid;
            LastLeftS = sim.SureT; LastToDawnS = sim.Horizon; LastWindAtFire = sim.Wind; LastSays = LastJudge(sim, had ? was : LastState.No, Last.yesPastS); LastCounts++; LastSimMs = (float)sim.Ms; LastSimFrames = sim.Frames; LastSimSteps = sim.Steps; LastWhy = sim.Why; LastTakenMadeAt = sim.MadeAt; lastTakenIds = sim.Ids; lastCountAt = Time.time; lastHas = true; lastEmbers = sim.Embers; lastSaid = LastWordsOf(sim, LastSays, Last); lastMemory.Keep(LastHeldOf(sim, new LastMemory.Answer { At = sim.At, Said = lastSaid, Says = LastSays, Embers = lastEmbers, Kw = sim.Kw0, Burning = sim.Burning0, Made = Time.time }));
            if (had && was != LastSays) Debug.Log($"WOODFIRE last: now '{lastSaid}', before '{saidWas}' ({sim.Why}): holds {LastLeftS / 60f:0.0} min, dawn in {LastToDawnS / 60f:0.0} min, wind at the fire {LastWindAtFire:0.0} m/s");
        }
        // counts now, at once, for this fire and sets the words (the gates)
        public bool LastCount(WoodGroup g, string why = "asked")
        {
            var sim = LastAll(g, LastWindAt(g), LastDawnInS(), why, true); lastSim = null; LastSig(g); LastTake(sim);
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
        public float LastEarlyMaxMs { get; private set; } public float LastEarlySumMs { get; private set; } public int LastEarlyBusy { get; private set; } public float LastEarlyIdleMaxMs { get; private set; } public float LastEarlyMakeMaxMs { get; private set; } public float LastEarlyStepMaxMs { get; private set; } public string LastEarlyStepWhy { get; private set; } = ""; // Make: the frame that makes the copy
        public void LastEarlyReset() { LastEarlyMaxMs = LastEarlySumMs = LastEarlyIdleMaxMs = LastEarlyMakeMaxMs = LastEarlyStepMaxMs = 0f; LastEarlyStepWhy = ""; LastEarlyBusy = 0; }
        void LastEarlyTick()
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); int done = LastEarly; bool busy = earlySim != null, had = busy; LastEarlyDo(); busy |= earlySim != null || LastEarly != done;
            float ms = (float)((System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
            LastEarlyMaxMs = Mathf.Max(LastEarlyMaxMs, ms); LastEarlySumMs += ms; if (!had && earlySim != null) LastEarlyMakeMaxMs = Mathf.Max(LastEarlyMakeMaxMs, ms); if (busy) LastEarlyBusy++; else LastEarlyIdleMaxMs = Mathf.Max(LastEarlyIdleMaxMs, ms);
        }
        void LastEarlyDo()
        {
            WoodGroup g = null; float best = float.MaxValue; var v = one.Valley; if (Last.earlyM <= 0f || v == null || !v.Player) { earlySim = null; return; }
            bool look = true; if (FireWordsHoldOn) { if (Time.unscaledTime >= earlyLookAt) earlyLookAt = Time.unscaledTime + 0.25f; else if (earlySim == null) return; else { look = false; g = earlySim.G; } } // FIRE-WORDS-HOLD-1: the search itself four times a second
            if (look) foreach (var q in W.Groups) { if (q.Held || q.Kw <= 0f) continue; var d = q.At - v.Player.transform.position; d.y = 0f; float m = d.magnitude - q.Radius; if (m <= Last.lookM + Last.earlyM && m < best && !(FireWordsHoldOn && lastMemory.Find(q.At, out var qa) && LastHeld(qa, q, out _) == null)) { best = m; g = q; } } // held: a fire whose answer stands is skipped
            if (g == null) { earlySim = null; return; }
            if (earlySim != null && (earlySim.At - g.At).sqrMagnitude > 1f) earlySim = null;
            if (earlySim == null) { if (!FireWordsHoldOn && lastMemory.Find(g.At, out var a) && LastMemory.Stands(a, g.Kw, g.Burning) && Time.time - a.Made < Last.earlyAgainS) return; earlySim = LastStart(g, LastWindAt(g), LastDawnInS(), "he is near it", true); return; } // the copy is made in a frame of its own
            bool ended = LastDone(earlySim, Last.countMs); if (earlySim.StepMaxMs > LastEarlyStepMaxMs) { LastEarlyStepMaxMs = (float)earlySim.StepMaxMs; LastEarlyStepWhy = $"step {earlySim.StepMaxAt} of its count, {earlySim.F.Pieces.Count} pieces, memory collected {earlySim.Collected} times"; }
            if (!ended) return;
            var says = LastJudge(earlySim, LastState.No, Last.yesPastS); LastEarly++;
            lastMemory.Keep(LastHeldOf(earlySim, new LastMemory.Answer { At = earlySim.At, Said = LastWordsOf(earlySim, says, Last), Says = says, Embers = earlySim.Embers, Kw = earlySim.Kw0, Burning = earlySim.Burning0, Made = Time.time })); earlySim = null;
        }

        void LastTick()
        {
            if (W == null || one == null || one.Clock == null) return;
            LastTickFrame = Time.frameCount; // read only (the checks: a read counts after a tick)
            LastWindSample(); if (lastMemoryOf != W) { lastMemoryOf = W; lastMemory.Clear(); earlySim = null; }
            // FIRE-WORDS-SHOW-1 (Lead 12-29): fire.words alone decides, no F12 any more
            var g = Last.on && FireWordsOn ? LastLookedAt() : null;
            if (g == null) { LastFire = null; LastWords = ""; lastSim = null; lastHas = false; lastDirty = false; lastGapFrom = -1f; if (lastText) lastText.text = ""; if (Last.on && FireWordsOn) LastEarlyTick(); else earlySim = null; return; }
            string why = null;
            if (g != LastFire && (LastFire == null || (g.At - lastSigAt).sqrMagnitude > 1f)) {
                why = "he looks at it"; lastSim = null; lastDirty = false; lastHas = lastMemory.Find(g.At, out var was); if (lastHas && !FireWordsHoldOn && !LastMemory.Stands(was, g.Kw, g.Burning)) { lastHas = false; LastDropped++; }
                if (lastHas) { lastSaid = was.Said; LastSays = was.Says; lastEmbers = was.Embers; }
                if (lastHas && FireWordsHoldOn) { var held = LastHeld(was, g, out bool falls); if (falls) { lastHas = false; LastHeldFalls++; LastFallFrame = Time.frameCount; } if (held == null) why = null; } // FIRE-WORDS-HOLD-1: a count that holds is not made again
            }
            else if (lastHas && LastEmbers(g, Last) != lastEmbers && lastSim == null) why = lastEmbers ? "the embers caught" : "down to embers";
            else if (FireWordsHoldOn) { var hs = lastSim != null ? LastSnap(lastSim) : lastMemory.Find(g.At, out var hm) ? hm : default; why = LastHeld(hs, g, out bool falls); if (falls && lastHas) { lastHas = false; LastHeldFalls++; LastFallFrame = Time.frameCount; } } // FIRE-WORDS-HOLD-1: instead of the 1 s "time" and the piece count
            else if (g.Pieces != lastSigN || g.WoodKg > lastSigKg + 0.05f) why = "fuel was put on or taken off";
            else if (Mathf.Abs(LastWindAt(g) - lastSigWind) >= Last.windStepMs) why = "the wind at the fire changed";
            else if (lastSim == null && Time.time - lastCountAt >= Last.recountS) why = "time";
            LastFire = g;
            // a count under way is finished first (its answer shows), then the next one starts: nothing that changed is lost
            if (why != null && lastSim != null && FireWordsHoldOn && why != "time" && lastDrops < 2) { lastSim = null; lastDrops++; LastDrops++; } // FIRE-WORDS-HOLD-1 (Q2): a real change drops the count under way; after two drops in a row it is let finish
            if (why != null && lastSim != null) { if (why != "time") { lastDirty = true; lastDirtyWhy = why; LastSig(g); } why = null; }
            if (why == null && lastSim == null && lastDirty) why = lastDirtyWhy;
            if (why == "he looks at it" && earlySim != null && (earlySim.At - g.At).sqrMagnitude <= 1f) { lastSim = earlySim; LastSig(g); why = null; } // the count begun before he looked goes on
            earlySim = null;
            if (why != null) { if (FireWordsHoldOn && why.StartsWith("safety")) LastHeldSafety++; lastSim = LastStart(g, LastWindAt(g), LastDawnInS(), why, true); LastSig(g); lastDirty = false; }
            if (lastSim != null && LastDone(lastSim, Last.countMs)) { LastTake(lastSim); lastSim = null; }
            LastWords = lastHas ? lastSaid : ""; // the words stay as they were until the new count is done
            if (LastWords == "") { if (lastGapFrom < 0f) lastGapFrom = Time.unscaledTime; }
            else if (lastGapFrom >= 0f) { LastGapS = Time.unscaledTime - lastGapFrom; LastGapMaxS = Mathf.Max(LastGapMaxS, LastGapS); LastGaps++; lastGapFrom = -1f; }
            if (!lastText && aimText)
            {
                lastText = Label(aimText.transform.parent, aimText.font, 18, TextAnchor.UpperCenter, new Vector2(0.5f, 0.5f), new Vector2(0f, -48f), new Vector2(600f, 30f));
                lastText.name = "fire lasts the night (FIRE-STATUS-1)";
            }
            // the one HUD writes the words on its own plate: this bare line is for a scene without it
            if (lastText) lastText.text = GE.Survival.Core.OldHud.Off ? "" : LastWords;
        }
    }
}
