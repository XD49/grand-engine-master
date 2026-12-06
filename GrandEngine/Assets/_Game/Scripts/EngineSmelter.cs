using UnityEngine;

namespace GrandEngine
{
    public enum SmeltStage { Off, Base, Bonus, Cold }

    // The real continuous smelter (Systems - Continuous smelter spec v02 LOCKED, rev 3; Lead 2026-12-05).
    // Once lit the engine stays on (Burning) and smelts one ore at a time from the trays at the STAGE's %:
    //   BASE 60% for 300 s -> COLD (smelting stops, fuel and ore kept; the hand crank relights it into BASE).
    //   Rev = charge a HOT LOAD (heat above idle; each shift a fixed step + 1 coal; it leaks back to idle, 60 s half-life).
    //   Ship (hold F) = release it: a BONUS stage at the ladder % for its timer, then BASE again. A ship replaces a running bonus
    //   only if its timer is longer (a shorter one is refused and the heat stays).
    //   A melt before the ship: the load is lost, the engine cracks (hidden as today), 45 s with no revs; the stage runs on.
    // 100% = smelt_ore_s per ore per slot (the stage's optimum). Bars per ore 1 (smelt_bars_per_ore, the director's open pick).
    // smelt_on 0 = the old burn/ship/queue engine (kept for now behind the knob).
    public partial class EngineCore
    {
        public static bool Continuous => Knobs.GetI("smelt_on", 1) == 1;
        static float SK(string k, float d) => Knobs.Get(k, d);
        // Systems M1 v02 section 5 (the COLD timer): Kindlers clinging to a player now. The fight sets it (Coder 2, M1-08 cling);
        // while any cling holds, the timer drains x cling_cold_mult (it drinks the Engine's heat through you).
        public static int Clings;
        // going dark (M1 one page v03 section 6): x dark_cold_mult while any player is dark; it stacks with a cling.
        // M1 one page v04: the whole multiplier is capped at cold_mult_cap (x6)
        public static float ColdDrain => Mathf.Min(SK("cold_mult_cap", 6f), (Clings > 0 ? SK("cling_cold_mult", 4f) : 1f) * (Players.AnyDark ? SK("dark_cold_mult", 1.5f) : 1f));

        public SmeltStage Stage { get; private set; } = SmeltStage.Off;
        public float StagePct { get; private set; }      // 0..1 the smelt rate now (of 100% = the optimum)
        public float StageLeft { get; private set; }     // seconds left in the bonus / base stage
        public float StageLen { get; private set; }
        public float MeltCool { get; private set; }      // seconds of no revs left after a melt
        public bool RevBlocked => Continuous && (MeltCool > 0f || Stage == SmeltStage.Cold || !Running);
        public string SmeltPause { get; private set; } = "";
        public int SmeltShips, SmeltMelts, SmeltCoal, SmeltBars;
        float oreT, coalCredit, barFrac;

        public static float SmeltIdle => HeatBase;                       // 30
        public float ChargeK => Mathf.Clamp01((Heat - SmeltIdle) / Mathf.Max(1f, RedStart - SmeltIdle)); // k = (H - 30) / 50
        public static int Slots => Mathf.Clamp(Mathf.Max(Knobs.GetI("smelt_slots", 1), GameState.SmeltSlots), 1, 4); // phase 2: Slot 2-4 research
        public static float OreSeconds => Mathf.Max(0.1f, SK("smelt_ore_s", 4f));
        public static float BaseFrac => SK("smelt_base_frac", 0.6f);
        // ---- rev 4: the stress meter + the wall (spec section 4). No dice: a full meter (100) melts it. Never shown as a number:
        // EngineStress 0..1 drives the tells (Tell, the lever pulse; Sound + Art add theirs).
        public float Stress { get; private set; }
        public float EngineStress => Mathf.Clamp01(Stress / 100f);
        public System.Action<EngineCore, float> StressAdded; // a shift that cost stress: the view's hit, sized by the stress it added
        public static float WallH => SK("smelt_wall_h", 100f);
        readonly System.Collections.Generic.List<int> stressPath = new System.Collections.Generic.List<int>();
        // bars a minute at a given %: 60 / ore_s x pct x slots x bars per ore (research speed-ups multiply)
        public static float BarsPerMinAt(float pct) => 60f / OreSeconds * pct * Slots * SmeltSpeedMult * BarsPerOre;
        public static float BarsPerOre => Mathf.Max(0f, SK("smelt_bars_per_ore", 1f));
        public static float SmeltSpeedMult => GameState.SmeltSpeed * EngineTree.SmeltMult;
        public float BarsPerMinNow => Running && SmeltPause == "" ? BarsPerMinAt(StagePct) : 0f;

        // ---- the ship ladder (spec section 2): the % a ship at heat h starts, and its timer. 0 = a cold ship (no bonus).
        public float LadderPct(float h)
        {
            float k = Mathf.Clamp01((h - SmeltIdle) / Mathf.Max(1f, RedStart - SmeltIdle));
            if (k < SK("smelt_min_load", 0.4f)) return 0f;
            float safe = SK("smelt_pct_safe", 0.75f), red = SK("smelt_pct_red", 0.8f), max = SK("smelt_pct_max", 1f);
            if (h < RedStart) return safe;
            // rev 5 (LOCKED): straight lines 80 / 85 / 91 / 100 at H 80 / 90 / 95 / the wall
            float p90 = SK("smelt_pct_h90", 0.85f), p95 = SK("smelt_pct_h95", 0.91f), top = SK("smelt_pct_wall", 1f);
            float p = h < 90f ? Mathf.Lerp(red, p90, (h - RedStart) / Mathf.Max(0.01f, 90f - RedStart))
                    : h < 95f ? Mathf.Lerp(p90, p95, (h - 90f) / 5f)
                    : Mathf.Lerp(p95, top, (h - 95f) / Mathf.Max(0.01f, WallH - 95f));
            return Mathf.Floor(Mathf.Min(p, max) * 100f + 1e-3f) / 100f; // a whole number on the gauge (91, 92, 93...)
        }
        public float LadderTimer(float h)
        {
            float k = Mathf.Clamp01((h - SmeltIdle) / Mathf.Max(1f, RedStart - SmeltIdle));
            float s = SK("smelt_bonus_s", 150f) * GameState.LongBurn; // phase 2: Long burn I-III x1.25 / x1.5 / x2
            if (k < SK("smelt_min_load", 0.4f)) return 0f;
            if (h < RedStart) return s * k;
            // rev 5: back-loaded like the speed: x(1 + slope x (pct - pct_red)), x1 at red entry, x2 at the wall;
            // past the wall each landed shift (under smelt_timer_cap_h) adds smelt_wall_timer_add x the base timer (time only)
            float mult = 1f + SK("smelt_timer_slope", 5f) * Mathf.Max(0f, LadderPct(Mathf.Min(h, WallH)) - SK("smelt_pct_red", 0.8f));
            if (h > WallH) mult += SK("smelt_wall_timer_add", 0.2f) * wallTimerShifts;
            return s * mult;
        }
        int wallShifts, wallTimerShifts; // shifts landed from past the wall this charge (stress count; the ones that paid time)
        public int WallShifts => wallShifts;
        public string LastMeltCause { get; private set; } = "";
        // the heat a shift adds (section 3): fixed steps, smaller in the red (no random push)
        public float SmeltStep(int grade, float from)
        {
            if (from >= RedStart) return grade == 0 ? SK("smelt_red_step_short", 1f) : grade == 1 ? SK("smelt_red_step_clean", 3f) : grade == 2 ? SK("smelt_red_step_perfect", 5f) : SK("smelt_red_step_over", 2f);
            // rev 5: a miss never climbs faster than perfect; below the red it loses a little heat
            return grade == 1 ? SK("smelt_step_clean", 10f) : grade == 2 ? SK("smelt_step_perfect", 15f) : SK("smelt_step_miss", -5f);
        }
        // the stress a shift of this grade adds from heat h (section 4); engine tolerance cuts it 15% a level
        public float StressFor(int grade, float h)
        {
            bool miss = grade == 0 || grade == 3, perfect = grade == 2;
            float s;
            if (h < RedStart) s = miss ? SK("smelt_stress_miss_yellow", 10f) : 0f;
            else if (h <= WallH)
            {
                float d = Mathf.Clamp01((h - RedStart) / Mathf.Max(0.01f, WallH - RedStart));
                s = perfect ? 0f
                  : miss ? Mathf.Lerp(SK("smelt_stress_miss_lo", 25f), SK("smelt_stress_miss_hi", 100f), d)
                  : Mathf.Lerp(SK("smelt_stress_clean_lo", 6f), SK("smelt_stress_clean_hi", 18f), d);
            }
            else
            {
                // rev 5.1 (LOCKED): by shift count past the wall: 1st +15, 2nd +20, 3rd +25, 4th and later +30 (perfect or clean);
                // a miss past the wall melts (100). The count resets once the heat is back at the wall or under.
                int i = Mathf.Min(wallShifts, 3) + 1;
                s = miss ? SK("smelt_wall_stress_miss", 100f) : SK("smelt_wall_stress_" + i, 10f + 5f * i);
            }
            return s * Mathf.Pow(Mathf.Max(0.01f, SK("smelt_stress_tolerance_mult", 0.85f)), GameState.Tolerance);
        }
        // a landed shift: its stress; a full meter melts it
        void ShiftStress(int grade, float from)
        {
            float add = StressFor(grade, from);
            bool past = from > WallH;
            if (past) { wallShifts++; if (from < SK("smelt_timer_cap_h", 120f)) wallTimerShifts++; }
            Stress = Mathf.Min(100f, Stress + add);
            stressPath.Add(Mathf.RoundToInt(Stress));
            Telemetry.Log("smelt_shift", "grade", Tune.ShiftName[grade], "heat", from, "stress_added", add, "stress", Stress, "past_wall", past, "timer_mult", LadderTimer(Heat) / Mathf.Max(1f, SK("smelt_bonus_s", 150f)));
            if (add > 0f) StressAdded?.Invoke(this, add);
            if (Stress >= 100f - 1e-3f) ContinuousMelt("stress");
            else if (Heat >= SK("smelt_hard_melt_h", 125f)) ContinuousMelt("hard_h"); // rev 5: the hard melt, whatever the stress
        }
        public float ShipPctNow => LadderPct(Heat);       // the gauge: the % this ship would get (the bet in plain view)
        public float ShipTimerNow => LadderTimer(Heat);
        public static string Clock(float s) { s = Mathf.Max(0f, s); return $"{Mathf.FloorToInt(s / 60f)}:{Mathf.FloorToInt(s % 60f):00}"; }
        public string StageLine => Stage == SmeltStage.Bonus ? $"BONUS {Mathf.RoundToInt(StagePct * 100)}% {Clock(StageLeft)}"
            : Stage == SmeltStage.Base ? $"BASE {Mathf.RoundToInt(StagePct * 100)}% {Clock(StageLeft)}"
            : Stage == SmeltStage.Cold || NeedsCrank ? (ZeroNeed > 0 ? $"FROZEN: load {ZeroNeed} more coal" : "COLD: crank it") : ""; // audit A4

        void StageGo(SmeltStage s, float pct, float secs)
        {
            Stage = s; StagePct = pct; StageLeft = StageLen = secs;
            Telemetry.Log("smelt_stage", "stage", s.ToString(), "pct", pct, "seconds", secs);
        }

        // lighting (hold F the first time, the crank after a cold): BASE at idle heat
        void ContinuousLit()
        {
            Heat = SmeltIdle; MeltCool = 0f; SmeltPause = "";
            StageGo(SmeltStage.Base, BaseFrac, SK("smelt_base_s", 300f));
        }

        // ---- the ship: release the hot load into a bonus stage
        void ContinuousShip()
        {
            int m0 = SmeltMelts;
            if (spooling) SettleSpool();
            if (SmeltMelts != m0 || State != EngineState.Burning) return; // the shift it was on melted it: nothing to ship
            float h = Heat, pct = LadderPct(h), secs = LadderTimer(h);
            if (pct <= 0f) { Flash?.Invoke("NO HOT LOAD   rev it (Q + E) past half charge, then hold F to ship", new Color(1f, 0.7f, 0.35f)); Telemetry.Log("smelt_ship_refused", "why", "cold", "heat", h); return; }
            if (Stage == SmeltStage.Bonus && secs <= StageLeft)
            {
                Flash?.Invoke($"THE RUNNING BONUS IS LONGER ({Clock(StageLeft)})   rev deeper to beat it: the heat stays", new Color(1f, 0.7f, 0.35f));
                Telemetry.Log("smelt_ship_refused", "why", "shorter", "heat", h, "timer", secs, "left", StageLeft); return;
            }
            queuedShift = -1;
            int oreKinds = (forgeIn[0] > 0 ? 1 : 0) + (forgeIn[1] > 0 ? 1 : 0) + (forgeIn[2] > 0 ? 1 : 0);
            StageGo(SmeltStage.Bonus, pct, secs);
            SmeltShips++; GameState.Runs++;
            float mended = Mathf.Min(mendIn, EngineTree.IntegrityCap - GameState.Integrity); GameState.Integrity += mended; mendIn = 0f;
            float mult = 1f + pct; // the factory lift and the drill surges read the real ship
            Power.OnShip(mult);
            Surges.OnShip(mult, 0);
            StrikeCall.OnShip(Steps, 0, 1f);
            Telemetry.Log("ship", "heat", h, "pct", pct, "timer", secs, "ores", oreKinds, "pushes", Pushes, "shifts", ShiftLog(), "stress", Stress, "mended", mended, "integrity", GameState.Integrity, "mult", mult);
            Heat = SmeltIdle; Pushes = 0; Steps = 0; shifts.Clear(); wallShifts = wallTimerShifts = 0; // the stress carries across ships (it bleeds out of the red)
            Flash?.Invoke($"SHIPPED   BONUS {Mathf.RoundToInt(pct * 100)}% for {Clock(secs)}   then base {Mathf.RoundToInt(BaseFrac * 100)}%", new Color(1f, 0.55f, 0.2f));
            Shipped?.Invoke(this, 0, false);
            LeverShipped?.Invoke(this); // the camera glides out to the beam, and you step out
        }

        // ---- a melt before the ship: the load is lost, the engine cracks, 45 s of no revs; the stage carries on
        void ContinuousMelt(string cause)
        {
            SmeltMelts++; GameState.Meltdowns++; LastMeltCause = cause;
            float lost = Heat;
            Power.OnMeltdown();
            int wrecked = Blast.Detonate(BlastRadius);
            float crack = Tune.CrackBase + Tune.CrackPerCharge * Sockets + Tune.CrackPerPush * Pushes;
            GameState.Integrity = Mathf.Max(0, GameState.Integrity - crack);
            Heat = SmeltIdle; spooling = false; queuedShift = -1; Pushes = 0; Steps = 0; shifts.Clear();
            MeltCool = SK("smelt_melt_cool_s", 45f);
            Telemetry.Log("smelt_melt", "cause", cause, "stress_path", string.Join(" ", stressPath), "heat", lost);
            Stress = 0f; stressPath.Clear(); wallShifts = wallTimerShifts = 0; // the engine vented
            Telemetry.Log("meltdown", "heat", lost, "crack", crack, "wrecked", wrecked, "integrity", GameState.Integrity, "stage", Stage.ToString());
            Flash?.Invoke($"MELTDOWN   the hot load is lost   the engine cracks -{crack:0}%   no revs for {MeltCool:0}s", new Color(1f, 0.3f, 0.2f));
            if (GameState.Integrity <= 0) { Shift.I?.EngineDark(); GoCold("THE ENGINE GOES DARK   crank it at the lever to relight it"); }
        }

        // bot test (bot_cold_at_min): put the fire out now, as the COLD timer would; dry = the chamber's coal is taken out too
        public void TestGoCold(bool dry) { if (!Continuous || !Running) return; GoCold("TEST: COLD"); if (dry) contents.Clear(); }
        void GoCold(string why)
        {
            Heat = 0f; spooling = false; queuedShift = -1; Pushes = 0; Steps = 0; shifts.Clear(); MeltCool = 0f; Stress = 0f; stressPath.Clear(); wallShifts = wallTimerShifts = 0;
            State = EngineState.Idle; Stage = SmeltStage.Cold; StagePct = 0f; StageLeft = 0f;
            H = 0f; hAfter = false; wasCold = true; // our own flash says it (HeatTick's would say "ignite")
            Crank.Reset();
            Telemetry.Log("smelt_cold", "integrity", GameState.Integrity);
            Flash?.Invoke(why, new Color(0.6f, 0.75f, 0.95f));
            Stalled?.Invoke(this);
        }

        // ---- every sim step while lit
        void ContinuousTick(float dt)
        {
            if (MeltCool > 0f) MeltCool = Mathf.Max(0f, MeltCool - dt);
            if (Heat <= WallH && !spooling) wallShifts = wallTimerShifts = 0; // rev 5.1: back at the wall or under, the count starts again
            // the stress bleeds off only out of the red (section 4), and carries across ships
            if (Stress > 0f && Heat < RedStart) { Stress = Mathf.Max(0f, Stress - SK("smelt_stress_bleed_min", 20f) * dt / 60f); if (Stress <= 0f) stressPath.Clear(); }
            // Noise per minute: the heat while charged (x1.5 in the red); the floor is the Director's; shifts and bars add theirs
            float k = ChargeK;
            if (k > 0f) Noise(SK("smelt_noise_heat", 8f) * k * (InRed ? 1.5f : 1f) * dt / 60f);
            // the stage clock runs whatever happens (empty trays, no coal, a raid); Systems M1 v02 section 5: x4 under a Kindler cling
            StageLeft -= dt * ColdDrain;
            if (StageLeft <= 0f)
            {
                if (Stage == SmeltStage.Bonus) { StageGo(SmeltStage.Base, BaseFrac, SK("smelt_base_s", 300f)); Flash?.Invoke($"BONUS SPENT   base {Mathf.RoundToInt(BaseFrac * 100)}% for {Clock(StageLeft)}: ship again to keep it up", new Color(1f, 0.7f, 0.35f)); }
                else { GoCold("ENGINE STALLED"); return; } // lean HUD 4a: two words (the spin bar and "F Crank" say the rest)
            }
            // unshipped heat leaks back to idle (the load fades if you wait)
            if (!spooling && Heat > SmeltIdle) Heat = SmeltIdle + (Heat - SmeltIdle) * Mathf.Pow(0.5f, dt / Mathf.Max(1f, SK("smelt_heat_half_s", 60f)));
            else if (!spooling && Heat < SmeltIdle) Heat = Mathf.MoveTowards(Heat, SmeltIdle, 3f * dt);
            // smelt: one ore at a time per slot, the most-held ore first
            int oi = -1; for (int f = 0; f < 3; f++) if (forgeIn[f] > 0 && (oi < 0 || forgeIn[f] > forgeIn[oi])) oi = f;
            float per = 1f / Mathf.Max(1f, SK("smelt_ore_per_coal", 8f));
            string why = oi < 0 ? "NOTHING TO SMELT   feed ore into the trays" : coalCredit < per - 1e-4f && contents.Count == 0 ? "NO COAL   smelting paused" : "";
            SetPause(why);
            if (why != "") return;
            oreT += dt * StagePct * Slots * SmeltSpeedMult;
            while (oreT >= OreSeconds && oi >= 0)
            {
                if (coalCredit < per - 1e-4f) { if (contents.Count == 0) { SetPause("NO COAL   smelting paused"); oreT = 0f; return; } contents.RemoveAt(0); coalCredit += 1f; SmeltCoal++; }
                oreT -= OreSeconds;
                coalCredit -= per;
                forgeIn[oi]--;
                float y = BarsPerOre + barFrac; int n = Mathf.FloorToInt(y); barFrac = y - n;
                for (int b = 0; b < n; b++) EmitBar((OreType)(oi + 3));
                SmeltBars += n;
                Noise(SK("smelt_noise_bar", 0.15f) * n);
                Director.Haul += n / Mathf.Max(0.1f, SK("smelt_haul_div", 3f));
                if (forgeIn[oi] <= 0) { oi = -1; for (int f = 0; f < 3; f++) if (forgeIn[f] > 0 && (oi < 0 || forgeIn[f] > forgeIn[oi])) oi = f; }
            }
        }

        void SetPause(string why)
        {
            if (why == SmeltPause) return;
            SmeltPause = why;
            if (why != "") Telemetry.Log("smelt_pause", "why", why, "heat", Heat, "stage", Stage.ToString());
        }

        static void Noise(float n)
        {
            if (n <= 0f || Director.M == Director.Mood.Relax) return;
            Fight.Attention = Mathf.Min(100f, Fight.Attention + n);
        }

        void EmitBar(OreType bar)
        {
            Dock.Add(bar);
            GameState.BarsMade++;
            int fi = (int)bar - 3, before = GameState.MilestoneLevel(fi);
            GameState.Smelted[fi]++;
            long sc = GameState.BarScore(bar);
            Shift.I?.Shipped(sc);
            OnBar?.Invoke(sc);
            BarMade?.Invoke(bar);
            EngineTree.AddXp(1);
            int after = GameState.MilestoneLevel(fi);
            if (after > before) { Telemetry.Log("milestone", "bar", bar.ToString(), "smelted", GameState.Smelted[fi], "mult", GameState.BarMult(fi)); OnMilestone?.Invoke(bar, GameState.BarMult(fi)); }
        }

        // ---- A2: the hand crank (Systems - Jump start section 3b; the Lab's crank, geared down for the God Engine)
        // Offered when the engine is cold after a lit spell (and at integrity 0, dark). Each F tap at the lever adds spin; spin bleeds
        // off; one chuff per shaft turn (720 deg); at a chuff with spin >= the catch speed it catches (odds) or sputters.
        // warm ring v01: coal still needed in the chamber before a crank from zero (0 = enough, or not at zero)
        public int ZeroNeed => Power.Frozen ? Mathf.Max(0, Knobs.GetI("ignite_min_load", 8) - Count) : 0;
        public bool NeedsCrank => Continuous && State == EngineState.Idle && EverLit && (Stage == SmeltStage.Cold || GameState.Integrity <= 0);
        public readonly JumpCrank Crank = new JumpCrank();
        bool ringTold; // audit B20
        public System.Action<EngineCore, bool> Chuffed; // the view: a chuff (true = it caught)
        public System.Action<EngineCore, int> CrankTapped; // the view: one pull (0 plain, 1 on the beat, 2 late: a slip)

        // Cmds.Crank: one tap from a player at the lever
        public bool CrankTap()
        {
            if (!NeedsCrank) return false;
            if (ZeroNeed > 0) return false; // warm ring v01: from zero the crank needs ignite_min_load coal in the chamber
            int kind = Crank.Tap(Sim.Time);
            CrankTapped?.Invoke(this, kind);
            return true;
        }

        void CrankTick(float dt)
        {
            if (!NeedsCrank) { if (Crank.Spin > 0f) Crank.Reset(); return; }
            if (Power.Frozen && Crank.Taps > 0 && Crank.Spin <= 0f) Crank.Reset(); // from zero a stall in the rhythm restarts it
            int chuff = Crank.Step(dt, Sim.Time);
            if (chuff == 0) return;
            // warm ring v01: from zero it can't catch before jump_zero_min_s of cranking (15-20 s), nor with too little coal in
            if (chuff == 2 && Power.Frozen && (ZeroNeed > 0 || Sim.Time - Crank.Started < Knobs.Get("jump_zero_min_s", 15f))) chuff = 3;
            Chuffed?.Invoke(this, chuff == 2);
            if (chuff == 3) Flash?.Invoke("SPUTTER   keep cranking", new Color(1f, 0.7f, 0.35f));
            if (chuff != 2) return;
            // it caught
            if (GameState.Integrity <= 0) GameState.Integrity = Knobs.Get("jump_integrity", 10f);
            Telemetry.Log("jump_start", "taps", Crank.Taps, "seconds", Sim.Time - Crank.Started, "in_time", Crank.InTime, "sputters", Crank.Sputters, "integrity", GameState.Integrity, "from_zero", Power.Frozen ? 1 : 0);
            Crank.Reset();
            State = EngineState.Burning; EverLit = true; BurnNo++;
            report = new RunReport { startHeat = SmeltIdle };
            Pushes = 0; Steps = 0; shifts.Clear(); LastShift = -1; spooling = false; queuedShift = -1;
            burnStart = Sim.Time;
            ContinuousLit();
            Flash?.Invoke(ringTold ? "IT CAUGHT   the engine runs: base smelting" : "IT CAUGHT   SHIP TO WARM THE RING", new Color(0.5f, 1f, 0.6f)); ringTold = true; // audit B20: the ring waits for a ship (once)
            Ignited?.Invoke(this);
        }
    }

    // The crank's spin (plain data, the host's). Knobs: jump_crank_push/bleed/catch/window_s/timing_mult/catch_odds/rpm.
    public class JumpCrank
    {
        public float Spin, Angle, Started, LastChuff = -9f;
        public int Taps, InTime, Sputters;
        static float K(string k, float d) => Knobs.Get(k, d);
        public void Reset() { Spin = 0f; Angle = 0f; Taps = InTime = Sputters = 0; LastChuff = -9f; }
        // 0 = a plain pull, 1 = in time (on the beat), 2 = late: just past the window after a chuff (the slip sound)
        public int Tap(float now)
        {
            if (Taps == 0) Started = now;
            float win = K("jump_crank_window_s", 0.16f), since = now - LastChuff;
            bool inTime = Spin > 0.05f && since < win;
            Spin = Mathf.Min(1.2f, Spin + K("jump_crank_push", 0.05f) * (inTime ? K("jump_crank_timing_mult", 1.7f) : 1f) * (1f - 0.4f * Spin));
            Taps++; if (inTime) InTime++;
            return inTime ? 1 : Spin > 0.05f && since < 2f * win ? 2 : 0;
        }
        // 0 = nothing, 1 = a chuff too slow to catch, 2 = it caught, 3 = fast enough but it sputtered
        public int Step(float dt, float now)
        {
            if (Spin <= 0f) return 0;
            Spin = Mathf.Max(0f, Spin - dt * K("jump_crank_bleed", 0.04f) * (1f + 2f * Spin));
            float d = Spin * K("jump_crank_rpm", 120f) / 60f * 360f * dt;
            Angle += d;
            if (Angle < 720f) return 0;
            Angle -= 720f; LastChuff = now;
            if (Spin < K("jump_crank_catch", 0.6f)) return 1;
            if (Random.value < K("jump_crank_catch_odds", 0.65f)) return 2;
            Sputters++;
            return 3;
        }
    }
}
