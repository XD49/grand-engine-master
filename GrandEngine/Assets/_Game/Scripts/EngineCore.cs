using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    public enum EngineState { Idle, Burning, Spooling, Report }

    // The Grand Engine relic. Typed intakes on each side; ignite; SPACE engages a ramp that can't be paused;
    // ship or meltdown. The ceiling is hidden: only light, sound and shake tell you, and they are honest.
    // Catalysts in the sockets raise the payout and the blast. They are used up by the burn.
    public class EngineCore : MonoBehaviour
    {
        public static EngineCore I;
        // Plain-data base: the engine's grid slot is its dock's (EngineDock is the Building); these read it, so callers don't change
        public int id => Dock.id;
        public BKind kind => Dock.kind;
        public Vector2Int origin => Dock.origin;
        public Vector2Int size => Dock.size;
        public int dir => Dock.dir;
        public bool wrecked => Dock.wrecked;
        public Vector3 Centre => Dock.Centre;
        public IEnumerable<Vector2Int> Tiles() => Dock.Tiles();

        public EngineState State { get; private set; } = EngineState.Idle;
        public readonly List<OreType> contents = new List<OreType>();
        public float Fuel { get; private set; }
        public float Heat { get; private set; } = Tune.HeatIdle;
        public int Pushes { get; private set; }
        public int VentsLeft { get; private set; }
        public int Sockets { get; private set; }
        public int Count => contents.Count;
        public float Fill => Count / (float)GameState.Capacity;
        public float FillBonus => 1f; // v5: replaced by rule 1 (the burn eats fuel)
        public int Distinct { get { int m = seen; foreach (var t in contents) m |= 1 << (int)t; int n = 0; while (m != 0) { n += m & 1; m >>= 1; } return n; } }
        public float Variety => 1f + Tune.VarietyPerType * Mathf.Max(0, Distinct - 1);
        public float Steps { get; private set; }
        public float Multiplier => 1f + Tune.PushStep * Steps;
        public float CatalystMult => Tune.ChargeMult(Sockets);
        public float Projected => Fuel * FillBonus * Variety * Multiplier * CatalystMult * Omens.PayMult;
        public bool Running => State == EngineState.Burning || State == EngineState.Spooling;
        public float BlastRadius => (Tune.BlastBase + Tune.BlastPerCatalyst * Sockets) * Omens.BlastMult * EngineTree.BlastMult;
        // v6.6: tells follow the true limit: 0.75 at the edge of the red, 1.0 at the limit. Honest, never faked.
        public float Tell => Running && InRed ? 0.75f + 0.25f * Closeness : 0.75f * Heat / Mathf.Max(1f, RedStart);
        public float StepPop => View != null ? View.StepPop : 0f; // +3: a view pop (EngineView)
        public bool CanPush => State == EngineState.Burning && Count >= PushCostNow;
        public int PushCostNow => Continuous ? Knobs.GetI("smelt_rev_coal", 1) : Tune.PushCost(Pushes); // throwaway test: a rev costs a flat coal
        // Honest gauge: the hidden ceiling always sits inside the red band, and every step inside the red is small.
        // v6.4: every socketed charge widens the red band (and the ceiling hides anywhere inside it)
        public float RedHalfNow => Tune.RedHalf + Tune.ChargeRedWiden * Sockets;
        public float RedStart => GameState.CeilingMean - RedHalfNow;
        public float RedEnd => GameState.CeilingMean + RedHalfNow;
        public bool InRed => Heat >= RedStart;
        // v6.6: no fuse. Inside the red sits a hidden safe margin, then the real limit a random way further on.
        float limit, grace, mendIn; int redEmbers; bool redWarned;
        public float Limit => limit;
        public float Closeness => Mathf.Clamp01((Heat - RedStart) / Mathf.Max(1f, limit - RedStart));
        public float Depth => Mathf.Clamp01((Heat - RedStart) / Mathf.Max(1f, RedEnd - RedStart));
        public float GraceNow => Tune.RedGrace + Tune.GracePerTolerance * GameState.Tolerance + EngineTree.GraceBonus;
        public float LimitSdNow => Tune.LimitSd + Tune.ChargeLimitSd * Sockets;
        public int EmbersIfShipped => Mathf.RoundToInt(redEmbers * (1f + Tune.EmberPerCharge * Sockets));
        // v6.6 gear shift
        // +3 (engine split): the rev game runs locally in EngineView (frame rate); these read it
        public EngineView View;
        public bool Revving => View != null && View.Revving;
        public float Rev => View != null ? View.Rev : 0f;
        public float WinCenter { get; private set; } = 0.76f;
        public float WinHalf => Tune.WinHalf * (1f - Tune.WinShrink * Depth);
        public float WinLo => WinCenter - WinHalf;
        public float WinHi => WinCenter + WinHalf;
        public readonly List<int> shifts = new List<int>(); // 0 short, 1 clean, 2 perfect, 3 over-rev
        public int LastShift { get; private set; } = -1;
        public float ShiftPop => View != null ? View.ShiftPop : 0f;
        int pendingShift;
        void RollWindow() => WinCenter = Random.Range(Tune.WinCenterLo, Tune.WinCenterHi);
        public float GentleAdd(float from, float add, float redCap)
        {
            float below = Mathf.Max(0, RedStart - from);
            if (add <= below) return add;
            return below + Mathf.Min(add - below, redCap);
        }
        public float StarveIn => Count * Tune.BurnEat - eatT; // seconds until the chamber runs dry, with no more feed
        int seen; float eatT;

        public readonly ComboLine Combos = new ComboLine();
        public EngineFire fire => View != null ? View.fire : null;
        // +3: what the sim tells the local view (sound, shake, fire, the beam). The sim never touches the view itself.
        public System.Action<EngineCore> Ignited, RunEnded;
        public System.Action<EngineCore, int> ShiftLanded;          // the spool landed: the grade
        public System.Action<EngineCore, int, bool> Shipped;        // embers, flame-out
        public System.Action<OreType> BarMade;
        [System.NonSerialized] public RunReport Last;
        public System.Action<string, Color> Flash;
        public System.Action<long> OnShip;

        float ceiling, spoolFrom, spoolTo, spoolT;
        // Director lock "A: no pause after a shift": the heat eases up over the spool in the background while the state stays
        // Burning, so the gas works again at once. A shift released mid-spool settles the old spool first, then starts its own.
        bool spooling; public bool Spooling => spooling;
        // the gear the revs are in now: a shift counts from its release (mid-spool, and a release queued behind a spool)
        public int Gear => Mathf.Min(Pushes + (spooling ? 1 : 0) + (queuedShift >= 0 ? 1 : 0) + 1, DraftOne.Gears);
        // Systems: a release during the spool can't shift yet; it is graded at the release and lands at the spool end (-1 = none)
        int queuedShift = -1; public bool ShiftQueued => queuedShift >= 0;
        RunReport report;
        // v7.1: the Grand Engine is huge: 31 x 31 tiles (-15..15). One side faces your whole factory.
        public static int R = 15; // layout test bed: 15 x engine_scale (23 at 1.5), set when the world is built
        public static float Half => R + 0.5f;

        // v7 forge: raw ore that goes into a burn comes out as bars when you ship, x the multiplier (x0.5 base: at x1 it matches the hand).
        public static float ForgeYield => GameState.ForgeYield;
        // day 9: the bars waiting on the shelf are the sim's engine dock (EngineDock.cs); `output` is its old name, kept so callers compile
        EngineDock dock;
        public EngineDock Dock => dock ??= new EngineDock(this);
        public EngineDock output => Dock;
        readonly int[] forgeIn = new int[3];
        readonly float[] forgeFrac = new float[3];
        public int ForgeIn { get { return forgeIn[0] + forgeIn[1] + forgeIn[2]; } }
        public int ForgeInOf(OreType t) => Ore.Raw(t) && (int)t < 3 ? forgeIn[(int)t] : 0; // the bot: this ore already in the hopper
        public int ForgePreview { get { int n = 0; for (int f = 0; f < 3; f++) n += Mathf.FloorToInt(forgeIn[f] * YieldNow + forgeFrac[f]); return n; } }
        public int ForgeValue { get { int v = 0; for (int f = 0; f < 3; f++) v += Mathf.FloorToInt(forgeIn[f] * YieldNow + forgeFrac[f]) * (int)GameState.BarScore((OreType)(f + 3)); return v; } }

        // v7.3 fire: perfect shifts in a row this burn. A clean shift holds it, a short or over-rev breaks it.
        public int PerfectStreak { get; private set; }
        public int BestPerfect { get; private set; }
        public int FireTier => Tune.Combos ? Combos.Tier : EngineTree.WhiteHeat && PerfectStreak >= Tune.FireAt[4] ? 4 : PerfectStreak >= Tune.FireAt[3] ? 3 : PerfectStreak >= Tune.FireAt[2] ? 2 : PerfectStreak >= Tune.FireAt[1] ? 1 : 0;
        public float FireYieldNow => Tune.FireYield[FireTier];
        public float FireSpeedNow => Tune.FireSpeed[FireTier];

        // v7.3 smelting queue: a shipped burn becomes a batch; bars come out one by one. Ignite again while it runs
        // (or, heat carry-over step 2, while the heat H is still above heat_base + hot_margin) and the engine stays hot:
        // each chained batch +HotStep bars.
        public class Batch { public readonly List<OreType> bars = new List<OreType>(); public int made; public float t, speed; public int fire, hot; public float Left => (bars.Count - made) * Tune.BarTime / speed - t / speed; }
        public readonly List<Batch> queue = new List<Batch>();
        public int HotLevel { get; private set; }
        public static float HotMargin => Knobs.Get("hot_margin", 10f);
        bool HotHeat => EverLit && !Running && H > HeatBase + HotMargin; // heat carry-over step 2: "keep it hot" = ignite while H is above this
        public bool Warm => queue.Count == 0 && HotHeat;
        // v8.1 first loop: once lit, an engine left idle goes cold and the machines in its field run at ColdPower (A1: half speed).
        // It never breaks: ignite it again.
        // Heat carry-over A1 step 1 (director 2026-12-03; reports/Systems - Heat carry-over Coder list.md): one heat value H.
        // While a burn runs H is the rev heat. The ship no longer drops it: H eases to heat_base (half-life heat_half_life_s),
        // holds, then cooling starts cool_start_s after the ship and H falls to 0 over cool_fade_s. H = 0 is Cold (this replaces
        // the 40 s ColdAfter timer). A raid pauses the cooling clock. heat_time_scale stretches every time; heat_min_on_min is a
        // floor on the whole on-time. A meltdown or integrity 0 sets H to 0.
        // Step 2: the factory lift follows H (LiftFrac; replaces Power's 40 s Surge). Step 3: a re-ignite starts its rev at the
        // carried heat (StartHeat). Step 4: each ship banks stage luck (Shift.AddLuck).
        public static float ColdPower => Knobs.Get("cold_power", 0.5f);
        public bool EverLit { get; private set; }
        public float H { get; private set; }
        float hShip, hT, hCoolT; bool hAfter, wasCold; // after a ship: heat at the ship, seconds since, the cooling clock (paused in raids)
        public static float HeatBase => Knobs.Get("heat_base", 30f);
        public static float HeatScale => Mathf.Clamp(Knobs.Get("heat_time_scale", 1f), 0.5f, 2f);
        public static float HalfLife => Mathf.Max(0.1f, Knobs.Get("heat_half_life_s", 15f) * HeatScale);
        public static float CoolFade => Mathf.Max(1f, Knobs.Get("cool_fade_s", 20f) * HeatScale);
        public static float CoolStart => Mathf.Max(Knobs.Get("cool_start_s", 190f) * HeatScale, Knobs.Get("heat_min_on_min", 2f) * 60f - CoolFade);
        public static float OnTime => CoolStart + CoolFade; // a ship to cold, with no raid
        // H at t seconds after a ship that left hShip, with the cooling clock at coolT (= t when no raid paused it)
        public static float HeatAt(float hShip, float t, float coolT)
        {
            float b = HeatBase, h = b + (hShip - b) * Mathf.Pow(0.5f, t / HalfLife);
            return Mathf.Max(0f, h * Mathf.Clamp01(1f - (coolT - CoolStart) / CoolFade));
        }
        public bool Cold => EverLit && !Running && H <= 0f;
        public float ColdIn => Running || !hAfter ? 999f : Mathf.Max(0f, OnTime - hCoolT); // seconds until cold (999 when running or already out)
        public float HeatShip => hShip;
        public float SinceShip => hAfter ? hT : -1f;
        public float CoolClock => hAfter ? hCoolT : -1f;
        public void HeatOut() { H = 0f; hAfter = false; wasCold = true; } // meltdown / integrity 0: out at once (they have their own flash)
        void HeatTick(float dt)
        {
            if (Running) { H = Heat; hAfter = false; wasCold = false; Power.Lift = 0f; return; }
            if (hAfter)
            {
                hT += dt;
                if (!(Knobs.GetI("cool_pause_in_raid", 1) != 0 && Fight.RaidLive)) hCoolT += dt;
                H = HeatAt(hShip, hT, hCoolT);
                if (H <= 0f) { H = 0f; hAfter = false; }
            }
            Power.Lift = LiftFrac; // step 2: the factory lift follows H
            bool cold = Cold;
            if (cold && !wasCold) { Flash?.Invoke("THE ENGINE WENT COLD   machines at half speed: ignite it to wake the factory", new Color(0.6f, 0.75f, 0.95f)); Telemetry.Log("engine_cold", "since_ship", hT); }
            wasCold = cold;
        }
        // seconds left to ignite and keep it hot: until H falls to heat_base + hot_margin (H(t) = base + (Hs - base) x 0.5^(t / half-life))
        public float CoolIn => !HotHeat || !hAfter ? 0f : Mathf.Max(0f, HalfLife * Mathf.Log((hShip - HeatBase) / HotMargin, 2f) - hT);
        // step 2: how much of the ship's lift is left, 1 at the ship -> 0 at base (and below); the factory runs at lerp(1, gear mult, this)
        public float LiftFrac => Running || !hAfter || hShip <= HeatBase + 0.01f ? 0f : Mathf.Clamp01((H - HeatBase) / (hShip - HeatBase));
        // step 3: the heat a new rev starts at: base + carry_frac x (H - base), never above RedStart - carry_red_margin; a cold engine starts at idle
        public float StartHeat => H <= 0f || !EverLit ? Tune.HeatIdle : Mathf.Max(Tune.HeatIdle, Mathf.Min(HeatBase + Knobs.Get("carry_frac", 0.6f) * (H - HeatBase), RedStart - Knobs.Get("carry_red_margin", 8f)));
        // Playtest 3 item 2 (director 2026-12-03): a running engine idles at idle_rpm on the rev gauge (base heat), up to idle_rpm_hot
        // at the red start; below base it slows with the heat. HeatRev is that rpm as the needle's x (gauge rpm = P.idle + x (P.red - P.idle)).
        // idle_rpm 0 = off (the old needle: CatchRev at the catch, falling to 0 off the gas).
        public static float IdleRpm => Knobs.Get("idle_rpm", 750f);
        public static float HotRpm => Knobs.Get("idle_rpm_hot", 1400f);
        public static float GaugeRpm(float x) { var p = RevPreset; return p.idle + x * (p.red - p.idle); }
        public static float RevAt(float rpm) { var p = RevPreset; return Mathf.Clamp01((rpm - p.idle) / (p.red - p.idle)); }
        public float HeatRpm(float h)
        {
            float b = HeatBase;
            if (h <= b) return IdleRpm * Mathf.Clamp01(h / Mathf.Max(1f, b));
            return Mathf.Lerp(IdleRpm, Mathf.Max(IdleRpm, HotRpm), Mathf.Clamp01((h - b) / Mathf.Max(1f, RedStart - b)));
        }
        public float HeatRev(float h) => RevAt(HeatRpm(h));
        // true from the catch until the first Q of the burn: the needle sits at the heat's idle (never 0) and Q takes it from there
        public bool QueueFull => queue.Count >= GameState.QueueCap + EngineTree.QueueBonus;
        public bool Smelting => queue.Count > 0;
        public float QueueLeft { get { float s = 0; foreach (var b in queue) s += b.Left; return s; } }
        bool Chained => queue.Count > 0 || HotHeat;
        public int HotNext => Chained ? Mathf.Min(Tune.HotMax, HotLevel + 1) : 0;
        public float HotMult(int lvl) => 1f + EngineTree.HotStep * lvl;
        public float YieldNow => Multiplier * ForgeYield * FireYieldNow * HotMult(HotNext);
        public float SpeedNow => (1f + Tune.MultSpeed * (Multiplier - 1f)) * FireSpeedNow * GameState.SmeltSpeed * EngineTree.SmeltMult;
        public System.Action<long> OnBar;
        public System.Action<OreType, int> OnMilestone;

        // ===== THROWAWAY TEST (lab/smelter-continuous, Sat 5 Dec): the engine smelts like a Factorio furnace =====
        // v2: matches Systems' spec draft v01 section 10 (smelt_* knobs). smelt_on 1: once lit the engine stays on (Burning) and
        // smelts one ore at a time from the trays. Heat t = (H - idle) / (red - idle): speed 0.5 -> 2.0 (2.5 in the red),
        // bars per ore 1 -> 1.5 (1.75), fuel per bar 1 -> 2 (2.5). A shift adds a fixed heat step per grade; heat above idle
        // fades with a half-life. Nothing to smelt / output full / no coal: it pauses, holds its heat (pilot), then cools to 0
        // and stops (F relights). Noise per minute (raids) comes from heat, shifts and bars, not ships. No ship, no report.
        public static bool Continuous => Knobs.GetI("smelt_on", 0) == 1;
        static float SK(string k, float d) => Knobs.Get(k, d);
        float smeltT, coalDebt, toastT, smeltFrac, pauseT; int toastBars, toastOre; string smeltPause = "";
        public string SmeltPause => smeltPause;
        public float SmeltProgress => smeltT / Mathf.Max(0.1f, SK("smelt_bar_s", 3.2f));
        public static float SmeltIdle => SK("smelt_heat_idle", 30f);
        public static float SmeltRed => SK("smelt_heat_red", 80f);
        public bool SmeltInRed => Heat >= SmeltRed;
        public float HeatFrac => Mathf.Clamp01((Heat - SmeltIdle) / Mathf.Max(1f, SmeltRed - SmeltIdle));
        // v3 (director, Sat 5 Dec): REV = CHARGE, SHIP = RELEASE. The smelter always runs at the base speed (smelt_speed_idle);
        // revving no longer changes it live. The heat above idle is the HOT LOAD (stored energy). A ship (hold F) moves it down
        // into the smelter: a boost window k (0..1 = the charge, red = the red speeds) that fades to 0 over smelt_boost_s.
        // A meltdown before the ship loses the charge; base smelting carries on. You can charge again at once.
        float boostK, boostT; bool boostRed;
        static float BoostS => Mathf.Max(1f, SK("smelt_boost_s", 150f));
        public float BoostNow => boostK > 0f ? boostK * Mathf.Clamp01(1f - boostT / BoostS) : 0f;
        public float BoostLeft => boostK > 0f ? Mathf.Max(0f, BoostS - boostT) : 0f;
        public bool BoostRed => boostRed && BoostNow > 0f;
        static float SpeedAt(float k, bool red) => Mathf.Lerp(SK("smelt_speed_idle", 0.5f), red ? SK("smelt_speed_red", 2.5f) : SK("smelt_speed_hot", 2f), k);
        static float YieldAt(float k, bool red) => Mathf.Lerp(1f, red ? SK("smelt_yield_red", 1.75f) : SK("smelt_yield_hot", 1.5f), k);
        static float FuelAt(float k, bool red) => Mathf.Lerp(1f, red ? SK("smelt_fuel_red", 2.5f) : SK("smelt_fuel_hot", 2f), k);
        public float SmeltSpeedNow => SpeedAt(BoostNow, BoostRed) * GameState.SmeltSpeed * EngineTree.SmeltMult;
        public float SmeltYieldNow => YieldAt(BoostNow, BoostRed);
        public float SmeltFuelNow => FuelAt(BoostNow, BoostRed);
        // the bars a boost window from charge k0 is worth over base smelting (if the trays keep up)
        static int LoadBars(float k0, bool red)
        {
            if (k0 <= 0.005f) return 0;
            const int N = 30; float sum = 0f, barS = Mathf.Max(0.1f, SK("smelt_bar_s", 3.2f));
            for (int i = 0; i < N; i++) { float k = k0 * (1f - (i + 0.5f) / N); sum += SpeedAt(k, red) * YieldAt(k, red) - SpeedAt(0f, red); }
            return Mathf.RoundToInt(sum * BoostS / N / barS * GameState.SmeltSpeed * EngineTree.SmeltMult);
        }
        public float ChargeNow => SmeltInRed ? 1f : HeatFrac;
        public int HotLoad => LoadBars(ChargeNow, SmeltInRed);
        public int BoostBarsLeft => LoadBars(BoostNow, BoostRed);
        public int SmeltShips, SmeltMelts;
        void ContinuousShip()
        {
            int m0 = SmeltMelts;
            if (spooling) SettleSpool();
            if (SmeltMelts != m0 || State != EngineState.Burning) return; // the shift it was on melted it: nothing to ship
            float k = ChargeNow; bool red = SmeltInRed; int bars = HotLoad;
            if (k <= 0.01f) { Flash?.Invoke("NO HOT LOAD   rev it (Q + E) to charge, then hold F to ship", new Color(1f, 0.7f, 0.35f)); return; }
            float now = BoostNow;
            boostRed = red || (boostRed && now > 0f); boostK = Mathf.Min(1f, now + k); boostT = 0f;
            Heat = SmeltIdle; queuedShift = -1; Pushes = 0; SmeltShips++;
            Flash?.Invoke($"SHIPPED   HOT LOAD {bars} INTO THE SMELTER   speed x{SmeltSpeedNow:0.00}  bars x{SmeltYieldNow:0.00}  fading over {BoostS / 60f:0.#} min", new Color(1f, 0.55f, 0.2f));
            Telemetry.Log("smelt_ship", "charge", k, "red", red, "hot_load", bars, "boost", boostK);
        }
        void ContinuousMelt()
        {
            int lost = HotLoad; SmeltMelts++;
            Power.OnMeltdown(); GameState.Meltdowns++;
            int wrecked = Blast.Detonate(BlastRadius);
            float crack = Tune.CrackBase;
            GameState.Integrity = Mathf.Max(0, GameState.Integrity - crack);
            Heat = SmeltIdle; spooling = false; queuedShift = -1; Pushes = 0;
            grace = RedStart + GraceNow; limit = Mathf.Min(RedEnd, grace + Mathf.Abs(Prim.Gaussian(0f, LimitSdNow))); // a new hidden limit for the next charge
            Telemetry.Log("smelt_melt", "lost", lost, "crack", crack, "wrecked", wrecked, "integrity", GameState.Integrity);
            Flash?.Invoke($"MELTDOWN   the HOT LOAD ({lost} bars) is lost   -{crack:0}%   the smelter carries on", new Color(1f, 0.3f, 0.2f));
            if (GameState.Integrity <= 0) Shift.I?.EngineDark();
        }
        public int BarsPerMinNow => Mathf.RoundToInt(60f / Mathf.Max(0.1f, SK("smelt_bar_s", 3.2f)) * SmeltSpeedNow * SmeltYieldNow * Mathf.Max(1, Knobs.GetI("smelt_slots", 1)));
        public static float SmeltStep(int grade) => grade == 0 ? SK("smelt_step_short", 4f) : grade == 1 ? SK("smelt_step_clean", 10f) : grade == 2 ? SK("smelt_step_perfect", 15f) : SK("smelt_step_over", 22f);
        void SmeltPauseSet(string why)
        {
            if (why == smeltPause) return;
            smeltPause = why;
            if (why != "") { Flash?.Invoke(why, new Color(1f, 0.6f, 0.3f)); Telemetry.Log("smelt_pause", "why", why, "heat", Heat); }
        }
        static void Noise(float n)
        {
            if (n <= 0f || Director.M == Director.Mood.Relax) return;
            Fight.Attention = Mathf.Min(100f, Fight.Attention + n);
        }
        public static void SmeltShiftNoise() { if (Continuous) Noise(SK("smelt_noise_shift", 1f)); }
        void ContinuousTick(float dt)
        {
            // Noise per minute: a floor + the heat (x1.5 in the red); shifts and bars add theirs where they happen
            Noise((SK("smelt_noise_floor", 2f) + SK("smelt_noise_heat", 8f) * HeatFrac * (SmeltInRed ? 1.5f : 1f)) * dt / 60f);
            if (boostK > 0f) { boostT += dt; if (boostT >= BoostS) { boostK = 0f; boostRed = false; Flash?.Invoke("THE BOOST IS SPENT   back to base smelting", new Color(1f, 0.7f, 0.35f)); } }
            toastT += dt;
            if (toastT >= SK("smelt_toast_s", 60f))
            {
                if (toastBars > 0) Flash?.Invoke($"SMELTED {toastBars} BARS   ({toastOre} ore)   speed x{SmeltSpeedNow:0.0}   bars x{SmeltYieldNow:0.00}", new Color(1f, 0.7f, 0.35f));
                Telemetry.Log("smelt_minute", "bars", toastBars, "ore", toastOre, "heat", Heat, "speed", SmeltSpeedNow, "yield", SmeltYieldNow, "noise", Fight.Attention);
                Power.OnShip(1f + HeatFrac); Surges.OnShip(1f + HeatFrac, 0); // not in the spec: power and drill surges still read ships
                GameState.Runs++;
                toastT = 0f; toastBars = toastOre = 0;
            }
            int oi = -1; for (int f = 0; f < 3; f++) if (forgeIn[f] > 0 && (oi < 0 || forgeIn[f] > forgeIn[oi])) oi = f;
            string why = oi < 0 ? "NOTHING TO SMELT   feed ore into the trays"
                : Knobs.GetI("smelt_out_full", 1) == 1 && Dock.Count >= Knobs.GetI("smelt_out_cap", 60) ? "OUTPUT FULL   smelting paused (fuel kept): take the bars"
                : contents.Count == 0 && coalDebt <= 0f ? "NO COAL   smelting paused" : "";
            if (why != "")
            {
                SmeltPauseSet(why);
                pauseT += dt;
                float pilot = SK("smelt_pilot_s", 120f), cool = Mathf.Max(1f, SK("smelt_cool_s", 60f));
                if (pauseT > pilot && !spooling) Heat = Mathf.MoveTowards(Heat, 0f, SmeltIdle / cool * dt * Mathf.Max(1f, Heat / SmeltIdle));
                if (Heat <= 0.01f) // cold: the engine stops; F relights it when there's coal and ore
                {
                    Heat = 0f; State = EngineState.Idle; spooling = false; queuedShift = -1; pauseT = 0f;
                    Flash?.Invoke("THE ENGINE WENT OUT   load it and press F to relight", new Color(0.6f, 0.75f, 0.95f)); Telemetry.Log("smelt_out");
                }
                return;
            }
            SmeltPauseSet(""); pauseT = 0f;
            // heat above idle fades with a half-life (the hot spell); below idle it warms back up to idle while it smelts
            if (!spooling) { if (Heat > SmeltIdle) Heat = SmeltIdle + (Heat - SmeltIdle) * Mathf.Pow(0.5f, dt / Mathf.Max(1f, SK("smelt_heat_half_s", 60f))); else Heat = Mathf.MoveTowards(Heat, SmeltIdle, 3f * dt); }
            float barS = Mathf.Max(0.1f, SK("smelt_bar_s", 3.2f));
            smeltT += dt * SmeltSpeedNow;
            if (smeltT < barS) return;
            smeltT -= barS;
            forgeIn[oi]--; toastOre++;
            coalDebt -= SmeltFuelNow / Mathf.Max(0.1f, SK("smelt_bars_per_coal", 8f));
            while (coalDebt < 0f && contents.Count > 0) { contents.RemoveAt(0); coalDebt += 1f; SmeltCoal++; }
            float y = SmeltYieldNow + smeltFrac; int n = Mathf.FloorToInt(y); smeltFrac = y - n; // the bonus meter: shown, not rolled
            for (int k = 0; k < n; k++) EmitBar((OreType)(oi + 3));
            toastBars += n;
            Noise(SK("smelt_noise_bar", 0.15f) * n);
            Director.Haul += n / Mathf.Max(0.1f, SK("smelt_haul_div", 3f));
        }
        public int SmeltCoal; // coal burned by smelting (the test's coal-per-100-bars number)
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
        // ===== end throwaway test =====

        void ProcessQueue(float dt)
        {
            if (queue.Count == 0)
            {
                if (HotLevel > 0 && !Running && !HotHeat) // step 2: the heat fell below heat_base + hot_margin before a new ignite
                {
                    Flash?.Invoke("THE ENGINE COOLED   hot bonus back to 0", new Color(0.6f, 0.7f, 0.8f)); Telemetry.Log("engine_cooled", "hot", HotLevel, "h", H);
                    HotLevel = 0;
                }
                return;
            }
            var b = queue[0];
            b.t += dt * b.speed;
            while (b.t >= Tune.BarTime && b.made < b.bars.Count)
            {
                b.t -= Tune.BarTime;
                var bar = b.bars[b.made++];
                Dock.Add(bar);
                GameState.BarsMade++;
                int fi = (int)bar - 3, before = GameState.MilestoneLevel(fi);
                GameState.Smelted[fi]++;
                long sc = GameState.BarScore(bar);
                Shift.I?.Shipped(sc); // recode sign-off: the quota counts in the sim (the HUD used to wire this up)
                OnBar?.Invoke(sc);
                BarMade?.Invoke(bar); // +3: the fountain, the drop or the throw, and the clink are the view's
                EngineTree.AddXp(1);
                int after = GameState.MilestoneLevel(fi);
                if (after > before) { Telemetry.Log("milestone", "bar", bar.ToString(), "smelted", GameState.Smelted[fi], "mult", GameState.BarMult(fi)); OnMilestone?.Invoke(bar, GameState.BarMult(fi)); }
            }
            if (b.made >= b.bars.Count)
            {
                queue.RemoveAt(0);
                Telemetry.Log("batch_done", "bars", b.bars.Count, "queue", queue.Count, "hot", b.hot, "fire", b.fire);
                if (queue.Count == 0 && !Running) Flash?.Invoke(Warm ? $"BATCH DONE   ignite within {CoolIn:0}s to keep the engine hot" : "BATCH DONE", new Color(1f, 0.7f, 0.35f));
            }
        }
        // v7 sides: they open one per engine stage (S first, then N, E, W). An open side takes ore in and gives bars out.
        static readonly int[] OpenOrder = { 2, 0, 1, 3 };
        public static int SidesOpen => Fight.OpenCount; // v8 slice 2: the south side is open; the others open by breach raids
        public static bool SideOpen(int side) => Fight.Open[side];
        public static int OpensAtStage(int side) => System.Array.IndexOf(OpenOrder, side) + 1;
        public bool OutputOpen(Vector2Int from) => SideOpen(SideOf(from)) && Layout.OutputAt(from);

        public static EngineCore Make()
        {
            var root = new GameObject("GrandEngine");
            var e = root.AddComponent<EngineCore>();
            e.View = root.AddComponent<EngineView>(); // +3: the look and the local rev game (Init after the id, in Finish)
            I = e;
            e.Dock.kind = BKind.Belt; // not buildable; never wrecked
            e.Dock.origin = new Vector2Int(-R, -R);
            e.Dock.size = new Vector2Int(2 * R + 1, 2 * R + 1);
            if (Layout.Outline) { MakeOutline(e, root); return Finish(e, root); }
            if (RelicOn && MakeRelic(e, root)) return Finish(e, root);
            var steel = new Color(0.36f, 0.38f, 0.42f);
            float W = 2 * R + 1, P = R - 1.6f;
            Prim.Box("Plinth", root.transform, new Vector3(W, 1.6f, W), Vector3.zero, new Color(0.26f, 0.27f, 0.3f));
            for (int i = 0; i < 4; i++)
            {
                var c = new Vector3(i < 2 ? -P : P, 1f, i % 2 == 0 ? -P : P);
                Prim.Box("Pillar", root.transform, new Vector3(3.2f, 15f, 3.2f), c + Vector3.up * 7.5f, steel);
            }
            Prim.Box("Crown", root.transform, new Vector3(W - 0.6f, 1.4f, W - 0.6f), new Vector3(0, 16.2f, 0), steel);
            var coreGo = Prim.Box("Core", root.transform, CoreSize, new Vector3(0, 7.2f, 0), new Color(0.2f, 0.12f, 0.08f));
            e.View.core = coreGo.transform;
            e.View.coreMat = Prim.Emissive(new Color(0.25f, 0.13f, 0.08f));
            coreGo.GetComponent<Renderer>().sharedMaterial = e.View.coreMat;
            // Intake rims (orange = open) and a glowing furnace mouth on every face, so the tells show from any side
            for (int i = 0; i < 4; i++)
            {
                var d = Grid.Dirs[i];
                var dir = new Vector3(d.x, 0, d.y);
                var rim = Prim.Box("Intake_" + i, root.transform, new Vector3(W - 1f, 0.5f, 0.8f), dir * (Half - 0.3f) + Vector3.up * 1.05f, SideColor(i));
                rim.transform.localRotation = Quaternion.LookRotation(dir);
                e.View.rims[i] = rim.GetComponent<Renderer>();
                var mouth = Prim.Box("Mouth_" + i, root.transform, new Vector3(16f, 6f, 0.3f), dir * (Half - 0.6f) + Vector3.up * 5f, Color.black);
                mouth.transform.localRotation = Quaternion.LookRotation(dir);
                mouth.GetComponent<Renderer>().sharedMaterial = e.View.coreMat;
                Prim.Box("Wall_" + i, root.transform, new Vector3(W - 6f, 14f, 0.6f), dir * (Half - 1.4f) + Vector3.up * 8f, new Color(0.3f, 0.31f, 0.35f)).transform.localRotation = Quaternion.LookRotation(dir);
            }
            // Six catalyst sockets on the crown, at the south edge where you can see them
            for (int i = 0; i < Tune.Sockets; i++)
            {
                var s = Prim.Shape(PrimitiveType.Sphere, "Socket", root.transform, Vector3.one * 1.4f, new Vector3(-6.25f + i * 2.5f, 17.4f, -R + 2f), new Color(0.15f, 0.12f, 0.18f));
                e.View.socketVis.Add(s.GetComponent<Renderer>());
            }
            var lg = new GameObject("CoreLight");
            lg.transform.SetParent(root.transform, false);
            lg.transform.localPosition = new Vector3(0, 7f, -Half - 3f);
            e.View.coreLight = lg.AddComponent<Light>();
            e.View.coreLight.type = LightType.Point;
            e.View.coreLight.range = 40f;
            e.View.coreLight.intensity = 0f;
            e.View.fireAt = new Vector3(0, 9.6f, -R + 4f);
            return Finish(e, root);
        }

        // The relic in place of the graybox block (reports/Plan - relic swap-in.md). The rules and the
        // 31 x 31 footprint stay as they were; the old block's tells move to the beam pit and the side edges.
        public static bool RelicOn = true;
        public RelicSide[] Relic => View != null ? View.Relic : null;
        static bool MakeRelic(EngineCore e, GameObject root)
        {
            e.View.Relic = RelicBuild.Make(root.transform, true);
            if (e.View.Relic == null) return false;
            float W = 2 * R + 1;
            // one invisible block keeps walkers and raiders off the platform, like the old plinth
            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(W, 3f, W); col.center = new Vector3(0f, 1.5f, 0f);
            // side open/closed: a thin strip along each edge in front of the pipe mouths
            for (int i = 0; i < 4; i++)
            {
                var d = Grid.Dirs[i];
                var dir = new Vector3(d.x, 0, d.y);
                var rim = Prim.Box("Intake_" + i, root.transform, new Vector3(W - 1f, 0.05f, 0.3f), dir * (Half - 0.22f), SideColor(i), false);
                rim.transform.localRotation = Quaternion.LookRotation(dir);
                e.View.rims[i] = rim.GetComponent<Renderer>();
            }
            // heat glow: the floor of the beam pit between the four flywheels
            e.View.coreSize = new Vector3(5.6f, 0.03f, 5.6f);
            var pit = Prim.Shape(PrimitiveType.Cylinder, "Core", root.transform, e.View.coreSize, new Vector3(0f, 0.04f, 0f), Color.black);
            e.View.core = pit.transform;
            e.View.coreMat = Prim.Emissive(new Color(0.25f, 0.13f, 0.08f));
            pit.GetComponent<Renderer>().sharedMaterial = e.View.coreMat;
            // catalyst sockets: a ring round the pit
            for (int i = 0; i < Tune.Sockets; i++)
            {
                float a = (i + 0.5f) / Tune.Sockets * Mathf.PI * 2f;
                var s = Prim.Shape(PrimitiveType.Sphere, "Socket", root.transform, Vector3.one * 0.6f, new Vector3(Mathf.Sin(a) * 2.2f, 0.35f, Mathf.Cos(a) * 2.2f), new Color(0.15f, 0.12f, 0.18f));
                e.View.socketVis.Add(s.GetComponent<Renderer>());
            }
            var lg = new GameObject("CoreLight");
            lg.transform.SetParent(root.transform, false);
            lg.transform.localPosition = new Vector3(0f, 4f, 0f);
            e.View.coreLight = lg.AddComponent<Light>();
            e.View.coreLight.type = LightType.Point;
            e.View.coreLight.range = 30f;
            e.View.coreLight.intensity = 0f;
            e.View.fireAt = new Vector3(0f, 1.5f, 0f);
            return true;
        }

        // Layout test bed: the 1.5x engine as a flat stepped pyramid outline (grey boxes) with its mouths.
        static void MakeOutline(EngineCore e, GameObject root)
        {
            LayoutMarks.Build(e, root.transform);
            var m = root.GetComponent<LayoutMarks>().model;
            if (m && BindOutline(e, root, m)) return;
            float W = 2 * R + 1;
            for (int i = 0; i < 4; i++)
            {
                var d = Grid.Dirs[i];
                var dir = new Vector3(d.x, 0, d.y);
                var rim = Prim.Box("Intake_" + i, root.transform, new Vector3(W - 1f, 0.05f, 0.3f), dir * (Half + 0.05f), SideColor(i), false);
                rim.transform.localRotation = Quaternion.LookRotation(dir);
                e.View.rims[i] = rim.GetComponent<Renderer>();
            }
            e.View.coreSize = new Vector3(5.6f, 0.03f, 5.6f);
            var pit = Prim.Shape(PrimitiveType.Cylinder, "Core", root.transform, e.View.coreSize, new Vector3(0f, 8.85f, 0f), Color.black);
            e.View.core = pit.transform;
            e.View.coreMat = Prim.Emissive(new Color(0.25f, 0.13f, 0.08f));
            pit.GetComponent<Renderer>().sharedMaterial = e.View.coreMat;
            for (int i = 0; i < Tune.Sockets; i++)
            {
                float a = (i + 0.5f) / Tune.Sockets * Mathf.PI * 2f;
                var s = Prim.Shape(PrimitiveType.Sphere, "Socket", root.transform, Vector3.one * 0.6f, new Vector3(Mathf.Sin(a) * 3.4f, 9.1f, Mathf.Cos(a) * 3.4f), new Color(0.15f, 0.12f, 0.18f));
                e.View.socketVis.Add(s.GetComponent<Renderer>());
            }
            var lg = new GameObject("CoreLight");
            lg.transform.SetParent(root.transform, false);
            lg.transform.localPosition = new Vector3(0f, 12f, 0f);
            e.View.coreLight = lg.AddComponent<Light>();
            e.View.coreLight.type = LightType.Point;
            e.View.coreLight.range = 40f;
            e.View.coreLight.intensity = 0f;
            e.View.fireAt = new Vector3(0f, 10f, 0f);
        }

        // rule 17: Art's outline carries the tells (Intake_0..3 rims, Core, Socket_0..5, CoreLight, FireAt); the code drives them
        static bool BindOutline(EngineCore e, GameObject root, GameObject m)
        {
            var core = LayoutModels.Find(m, "Core");
            if (!core || !core.GetComponent<Renderer>()) return false;
            for (int i = 0; i < 4; i++)
            {
                var t = LayoutModels.Find(m, "Intake_" + i);
                var r = t ? t.GetComponent<Renderer>() : null;
                if (!r) return false;
                r.sharedMaterial = Prim.Mat(SideColor(i));
                e.View.rims[i] = r;
            }
            e.View.core = core; e.View.coreSize = core.localScale;
            e.View.coreMat = Prim.Emissive(new Color(0.25f, 0.13f, 0.08f));
            core.GetComponent<Renderer>().sharedMaterial = e.View.coreMat;
            for (int i = 0; i < Tune.Sockets; i++)
            {
                var t = LayoutModels.Find(m, "Socket_" + i);
                if (t && t.GetComponent<Renderer>()) e.View.socketVis.Add(t.GetComponent<Renderer>());
            }
            var lt = LayoutModels.Find(m, "CoreLight");
            var lg = lt ? lt.gameObject : new GameObject("CoreLight");
            if (!lt) { lg.transform.SetParent(root.transform, false); lg.transform.localPosition = new Vector3(0f, 12f, 0f); }
            e.View.coreLight = lg.AddComponent<Light>();
            e.View.coreLight.type = LightType.Point; e.View.coreLight.range = 40f; e.View.coreLight.intensity = 0f;
            var fa = LayoutModels.Find(m, "FireAt");
            e.View.fireAt = fa ? root.transform.InverseTransformPoint(fa.position) : new Vector3(0f, 10f, 0f);
            return true;
        }

        static EngineCore Finish(EngineCore e, GameObject root)
        {
            if (DraftOne.On) root.AddComponent<EngineVoice>().engine = e; // Engine Draft 1 voice
            else root.AddComponent<EngineHum>().engine = e;
            e.View.fire = EngineFire.Make(root.transform);
            e.View.fire.transform.localPosition = e.View.fireAt;
            e.Combos.OnCombo = (d, m, bonus, disc) => { e.fire.Burst(8 + 4 * e.Combos.Tier, e.Combos.Tier >= 3 ? new Color(0.4f, 0.7f, 1f) : new Color(1f, 0.7f, 0.2f)); IsoCamera.Kick(0.06f + 0.03f * e.Combos.Tier); e.report?.Note(e.Heat); };
            e.Combos.OnBreak = () => e.fire.Smoke();
            e.Combos.Gentle = (h, a) => e.GentleAdd(h, a, Tune.RedComboStep);
            e.Combos.BonusMult = () => e.InRed ? Tune.RedPay : 1f;
            e.View.ring = BlastRing.Make();
            Grid.Register(e.Dock);
            Layout.ClaimTrays(e.Dock); // A trays: the pit tiles out of the face are the engine's
            Grid.all.Remove(e.Dock); // the engine is not a grid tick: Sim.Step ticks it first (SimTick)
            e.View.Init(e.Dock);
            return e;
        }

        public static string SideName(int side) => SideOpen(side) ? "open" : "closed";
        public static Color SideColor(int side) => SideOpen(side) ? new Color(1f, 0.6f, 0.2f) : new Color(0.2f, 0.2f, 0.22f);

        internal static readonly Vector3 CoreSize = new Vector3(14f, 12f, 14f);

        static int SideOf(Vector2Int from)
        {
            if (from.y > R) return 0;
            if (from.x > R) return 1;
            if (from.y < -R) return 2;
            return 3;
        }

        // v7.1: an open side takes coal (fuel, up to the chamber capacity), raw ore (no limit: it all smelts) and parts (they mend).
        // Bars have nothing to do in the engine.
        public static bool Feedable(OreType t) => t == OreType.Coal || Ore.Raw(t) || Ore.Part(t);
        public static bool SideAccepts(int side, OreType t) => SideOpen(side) && Feedable(t);

        public Vector3 Centre3 => Vector3.zero;

        public bool InReach(Vector3 p) => Layout.MouthsOn ? Layout.NearAnyMouth(p) : Mathf.Abs(p.x) < Half + 1.6f && Mathf.Abs(p.z) < Half + 1.6f;

        bool Room => State != EngineState.Report && Count < GameState.Capacity;

        // Belts: typed by side; a full engine (or a wrong ore) just halts the line.
        // Hand-fed items never block the belts: belts fill up to capacity counting only what is not hand-fed.
        int handItems;
        public bool BeltRoom => State != EngineState.Report && Count - handItems < GameState.Capacity;
        // v7.2: the hopper holds a set amount of ore. Plan 5 (director 2026-12-02): the bar shelf never fills, so bars never block smelting.
        public bool HopperFull => ForgeIn >= GameState.Hopper;
        public int[] ShelfZones() => Dock.Zones(); // day 9: the zones live in the dock
        public int ShelfCount(int zone) => Dock.CountIn(zone);
        public bool OreRoom => !HopperFull;
        // Engine window settings for inserters: a coal limit (-1 = fill the chamber) and per-ore intake toggles.
        public int CoalLimit = -1;
        public readonly bool[] OreOff = new bool[3];
        public void ResetSettings() { CoalLimit = -1; for (int i = 0; i < 3; i++) OreOff[i] = false; }
        public bool CanTake(OreType t, Vector2Int from)
        {
            if (State == EngineState.Report || !SideAccepts(SideOf(from), t) || !Layout.InputAt(from, t)) return false;
            if (t == OreType.Coal) return BeltRoom && (CoalLimit < 0 || Count - handItems < CoalLimit);
            if (Ore.Raw(t)) return OreRoom && !OreOff[(int)t];
            return true;
        }
        public bool HandAccepts(OreType t)
        {
            if (State == EngineState.Report || !Feedable(t)) return false;
            if (Layout.MouthsOn && Engineer.I && !Layout.HandFeedOk(Engineer.I.transform.position, t)) return false; // E: hand feed at the mouths
            if (t == OreType.Coal) return Room || Running;
            if (Ore.Raw(t)) return OreRoom;
            return true;
        }
        public void Take(OreType t, Vector2Int from) { Add(t, false); HopperDrop.In(t, Grid.ToWorld(from)); if (Tutorial.Active) Tutorial.Ev(Grid.At(from) is Inserter ? "ins_in" : "belt_in", t.ToString()); }
        public void AddFuel(OreType t) => Add(t, false); // combo arm pass-through

        // Hand feeding: the engineer is the sorter, any ore at any side.
        // During a burn your hand always has room (belts stop at capacity; overstuffing just runs hotter).
        public bool HandFeed(OreType t)
        {
            if (!HandAccepts(t)) return false;
            Add(t, true); if (Engineer.I) HopperDrop.In(t, Engineer.I.transform.position); return true;
        }

        // Q: the combo arm drops its loaded combo into the line, all at once, when you choose.
        public bool FireArm(List<OreType> items)
        {
            if (!Running || items == null || items.Count == 0) return false;
            Telemetry.Log("arm_fire", "mix", Mix(items), "heat", Heat, "in_red", InRed);
            float fuel = Fuel, heat = Heat;
            foreach (var t in items)
            {
                Store(t); fuel += Ore.Value(t); seen |= 1 << (int)t; GameState.Delivered(Ore.Value(t));
                heat += GentleAdd(heat, Combo.HandHeat, Tune.RedFeedStep);
                Combos.line.Add(t);
            }
            // only the arm's three count: what you had in the line before is pushed aside (no streak break)
            while (Combos.line.Count > 3) Combos.line.RemoveAt(0);
            Combos.Check(ref fuel, ref heat);
            Fuel = fuel; Heat = heat;
            report?.Note(Heat);
            CheckMelt();
            return true;
        }

        // Belt fuel (hand = false) keeps the burn alive with no heat and never touches the combo line.
        float burnStart; int beltItems, handFed;
        static string Mix(List<OreType> l)
        {
            var c = new int[Ore.All.Length]; foreach (var t in l) c[(int)t]++;
            var s = new System.Text.StringBuilder();
            for (int i = 0; i < c.Length; i++) if (c[i] > 0) s.Append((OreType)i).Append('=').Append(c[i]).Append(' ');
            return s.ToString().Trim();
        }

        // v7.1: coal goes in the chamber (the burn eats it), raw ore goes on the smelt pile, parts mend the engine.
        void Store(OreType t)
        {
            if (t == OreType.Coal) contents.Add(t);
            else if (Ore.Raw(t)) forgeIn[(int)t]++;
            mendIn += Ore.Mend(t);
        }

        void Add(OreType t, bool hand)
        {
            if (Running) { if (hand) handFed++; else beltItems++; }
            Store(t);
            Fuel += Ore.Value(t);
            seen |= 1 << (int)t;
            GameState.Delivered(Ore.Value(t));
            if (Running && hand && t == OreType.Coal) handItems++;
            if (Running && hand && t != OreType.Coal)
            {
                Telemetry.Log("feed", "item", t.ToString(), "heat", Heat, "in_red", InRed, "fuel", Fuel, "count", Count);
                if (InRed) Fuel += Ore.Value(t) * (Tune.RedPay - 1f);
                float fuel = Fuel, heat = Heat + GentleAdd(Heat, Combo.HandHeat, Tune.RedFeedStep);
                Combos.Feed(t, true, ref fuel, ref heat);
                Fuel = fuel; Heat = heat;
                report?.Note(Heat); CheckMelt();
            }
        }

        public bool CanSocket => State == EngineState.Idle && Sockets < Tech.SocketCap;
        public void InsertCatalyst() { if (!CanSocket) return; Sockets++; } // +3: the view lights the socket and kicks
        public bool TakeCatalyst() { if (State != EngineState.Idle || Sockets == 0) return false; Sockets--; return true; }

        public bool CanIgnite => State == EngineState.Idle && Count > 0 && !QueueFull && LoadNeed == "";
        // why F can't light it now ("" = it can): said on the F press, so a blocked ignite is never silent (playtest bug 6)
        public string IgniteBlock => State != EngineState.Idle ? "" : Count == 0 ? "NO FUEL IN THE CHAMBER"
            : QueueFull ? $"SMELTING QUEUE FULL: WAIT {queue[0].Left:0}s"
            : LoadNeed != "" ? LoadNeed.Trim().ToUpper() : "";
        // first-10 trial, tier 0 only: a load of ignite_min_load (coal + ore) that holds ore. "" = fine, else the hint tail.
        public string LoadNeed
        {
            get
            {
                if (!Pacing.Tier0) return "";
                int need = Knobs.GetI("ignite_min_load", 8) - (Count + ForgeIn);
                if (need > 0) return $"   load {need} more to ignite";
                if (Knobs.GetI("ignite_needs_ore", 1) != 0 && ForgeIn == 0) return "   add ore to ignite";
                return "";
            }
        }
        public int BurnNo; // burns lit this world (1 = the first)
        // first-10 trial: burn 1 can't flame out before first_burn_floor_s, burn 2 before second_burn_floor_s
        float BurnFloor => BurnNo == 1 ? Knobs.Get("first_burn_floor_s", 60f) : BurnNo == 2 ? Knobs.Get("second_burn_floor_s", 40f) : 0f;

        public void Ignite()
        {
            if (!CanIgnite) return;
            float start = StartHeat; // step 3: the rev starts at the carried heat
            Telemetry.Log("ignite_heat", "start", start, "h", H, "since_ship", SinceShip, "red_start", RedStart);
            Heat = start;
            EverLit = true; BurnNo++;
            ceiling = RedStart; // only drawn in the black box (where the red begins)
            grace = RedStart + GraceNow;
            limit = Mathf.Min(RedEnd, grace + Mathf.Abs(Prim.Gaussian(0f, LimitSdNow)));
            redEmbers = 0; redWarned = false; // mendIn is NOT cleared here: parts loaded before the ignite mend on the ship (integrity-0 mend path); EndRun clears it
            Pushes = 0; Steps = 0; shifts.Clear(); LastShift = -1; // +3: the needle is the view's (OnIgnited) RollWindow(); spooling = false; queuedShift = -1;
            PerfectStreak = 0; BestPerfect = 0;
            VentsLeft = Tune.VentsPerRun;
            report = new RunReport { ceiling = ceiling, grace = grace, limit = limit, startHeat = Heat, catalysts = Sockets };
            report.Note(Heat);
            Combos.ResetBurn();
            State = EngineState.Burning;
            EngineTree.BurnStarted();
            burnStart = Sim.Time; beltItems = 0; handFed = 0;
            Telemetry.Log("ignite", "count", Count, "fuel", Fuel, "mix", Mix(contents), "charges", Sockets, "grace", grace, "limit", limit, "red_start", RedStart, "red_end", RedEnd, "capacity", GameState.Capacity, "embers", GameState.Embers);
            Ignited?.Invoke(this);
        }

        // +3 (engine split): the rev game (gas, needle, the release and its grade) runs locally in EngineView at frame rate. Its result
        // reaches the sim as one Shift command (Cmds.Shift), checked and applied here (ApplyShift). These forward to the view.
        public const float CatchRev = 0.18f; // lab catchEngine: x = 0.18, thr = 0.6
        public void BeginRev() => View?.BeginRev(false);
        public void BeginRev(bool quiet) => View?.BeginRev(quiet);
        public void ReleaseRev() => View?.ReleaseRev();
        public void CancelRev() => View?.CancelRev();
        public float Throttle => View != null ? View.Throttle : 0f;
        public bool IdleHold => View != null && View.IdleHold;
        public static System.Action<EngineCore> RevStarted;
        public static System.Action<EngineCore, int, float> RevGraded; // engine, grade (0 short 1 good 2 perfect 3 over), rev at the release
        static EnginePreset revPreset;
        internal static EnginePreset RevPreset => revPreset ??= EnginePreset.I6().Scaled(DraftOne.Size, DraftOne.Fast);

        // the sim side of a release (Cmds.Shift): r = the grade. Mid-spool it can't shift yet: it lands at the spool end.
        public bool ApplyShift(int r)
        {
            if (State != EngineState.Burning || r < 0 || r > 3) return false;
            if (spooling) { queuedShift = r; Telemetry.Log("shift_held", "result", Tune.ShiftName[r], "spool_t", spoolT); return true; }
            Push(r);
            return true;
        }

        // Kept for scripts/tests: an instant clean shift.
        public void Push() => Push(1);

        public void Push(int result)
        {
            if (State != EngineState.Burning) return;
            int cost = PushCostNow;
            if (Count < cost) { Flash?.Invoke($"NEED {cost} FUEL TO PUSH", new Color(1f, 0.6f, 0.3f)); return; }
            if (spooling) { queuedShift = -1; SettleSpool(); if (State != EngineState.Burning) return; } // scripts only: the last shift's spool lands first (its grade, its step)
            for (int i = 0; i < cost; i++) contents.RemoveAt(0); // burned: its value stays in the pay
            float g = (Continuous ? 1f : Mathf.Pow(Tune.IncGrowth, Pushes)) * Omens.RampMult, f = Tune.ShiftHeat[result];
            pendingShift = result;
            spoolFrom = Heat;
            spoolTo = Continuous ? Heat + SmeltStep(result) : Heat + GentleAdd(Heat, Random.Range(Tune.IncLo * g, Tune.IncHi * g) * f, Random.Range(Tune.RedPushLo, Tune.RedPushHi) * f);
            if (Continuous) SmeltShiftNoise(); // throwaway test: a shift is noise
            spoolT = 0;
            spooling = true;
            RollWindow(); // the next rev's window is set now, so it can't move under a rev that starts mid-spool
            // UI rule 9: no kick at the start of every shift; the result's own kick comes at the spool end
        }

        public void Vent()
        {
            if (!Running || VentsLeft <= 0) return;
            VentsLeft--;
            int remove = Mathf.RoundToInt(Count * Tune.VentFuelCut);
            for (int i = 0; i < remove && contents.Count > 0; i++) contents.RemoveAt(contents.Count - 1);
            Fuel *= 1f - Tune.VentFuelCut;
            Heat = Mathf.Max(Tune.HeatIdle, Heat - Tune.VentHeat);
            report.vents++;
            Telemetry.Log("vent", "heat", Heat, "left", VentsLeft);
            report.Note(Heat);
            Flash?.Invoke("VENT", new Color(0.25f, 0.82f, 0.85f));
        }

        // v6.6: how close to the hidden limit you are (shown only in the black box afterwards).
        public float NextMeltOdds() => Closeness;

        // The lever pull completing (Engineer F hold, bot): ships, then tells the F camera to glide to B2.
        public static System.Action<EngineCore> LeverShipped;
        public void Ship()
        {
            if (Continuous && State == EngineState.Burning) { ContinuousShip(); return; } // throwaway test v3: the ship releases the hot load
            bool was = State == EngineState.Burning;
            Ship(false);
            if (was && State == EngineState.Report) LeverShipped?.Invoke(this);
        }

        public float BeamIn => View != null ? View.BeamIn : -1f; // +3: the beam is the view's

        // flameOut: the chamber ran dry mid-burn. It ships at the current multiplier, but never as a redline.
        void Ship(bool flameOut)
        {
            if (State != EngineState.Burning) return;
            queuedShift = -1; // a held release is dropped: the ship ends the burn
            if (spooling) { SettleSpool(); if (State != EngineState.Burning) return; } // a ship mid-spool counts the shift first
            int oreKinds = (forgeIn[0] > 0 ? 1 : 0) + (forgeIn[1] > 0 ? 1 : 0) + (forgeIn[2] > 0 ? 1 : 0);
            float odds = NextMeltOdds();
            bool redline = !flameOut && Pushes > 0 && odds >= Tune.RedlineOdds;
            report.endOdds = odds;
            long p = Mathf.RoundToInt(Projected * (redline ? Tune.RedlineMult : 1f));
            int embers = flameOut ? 0 : EmbersIfShipped;
            if (embers > 0) GameState.Embers += embers;
            report.embers = embers;
            // v7: no money. The forge pays in bars, the power surges, the stage moves on.
            // v7.3: the ore becomes a batch in the smelting queue; bars come out over time.
            int forged = 0, hotNext = HotNext, tier = FireTier;
            float yMult = Multiplier * ForgeYield * FireYieldNow * HotMult(hotNext);
            var batch = new Batch { speed = SpeedNow, fire = tier, hot = hotNext };
            for (int f = 0; f < 3; f++)
            {
                float y = forgeIn[f] * yMult + forgeFrac[f];
                int n = Mathf.FloorToInt(y); forgeFrac[f] = y - n; forged += n;
                for (int k = 0; k < n; k++) batch.bars.Add((OreType)(f + 3));
            }
            int bv = 0; foreach (var bb in batch.bars) bv += (int)GameState.BarScore(bb);
            if (forged > 0) { HotLevel = hotNext; queue.Add(batch); Telemetry.Log("batch_add", "bars", forged, "value", bv, "speed", batch.speed, "fire", tier, "hot", hotNext, "queue", queue.Count, "seconds", batch.Left); }
            report.forged = forged; report.fireTier = tier; report.bestPerfect = BestPerfect; report.hot = forged > 0 ? hotNext : 0; report.batchValue = bv; report.batchSecs = forged > 0 ? batch.Left : 0; report.oreIn = ForgeIn;
            Power.OnShip(Multiplier);
            Surges.OnShip(Multiplier, tier); // v8: a good ship makes the ground resonate
            Fight.OnShip(Steps, tier, flameOut ? 0 : forged); // Build A: Noise, Haul and the stroke charge come from ships
            float mended = Mathf.Min(mendIn, EngineTree.IntegrityCap - GameState.Integrity);
            GameState.Integrity += mended; report.mended = mended;
            GameState.Runs++;
            if (redline) GameState.Redlines++;
            report.Finish(false, redline, Fuel, FillBonus, Variety, Multiplier, CatalystMult, 1f, p, 0, 0);
            OnShip?.Invoke(p);
            Telemetry.Log(flameOut ? "flameout" : "ship", "payout", p, "redline", redline, "fuel", Fuel, "variety", Variety, "mult", Multiplier, "charges", Sockets, "pushes", report.steps.Count, "seconds", Sim.Time - burnStart, "ores", oreKinds,
                "combos", Combos.Landed, "combo_bonus", Combos.BonusTotal, "belt_items", beltItems, "hand_items", handFed, "closeness", odds, "limit", limit, "shifts", ShiftLog(), "mended", mended, "integrity", GameState.Integrity, "embers", embers, "embers_total", GameState.Embers, "heat", Heat, "forged", forged, "output_waiting", output.Count, "fire", tier, "best_perfect", BestPerfect, "hot", HotLevel, "queue", queue.Count);
            hShip = H = Heat; hT = hCoolT = 0f; hAfter = true; // heat carry-over: the ship keeps the heat (EndRun resets the rev heat)
            Shift.I?.AddLuck(hShip); // step 4: banked stage luck
            EndRun();
            Flash?.Invoke((redline ? "REDLINE" : flameOut ? "FLAMED OUT" : "SHIPPED") + (forged > 0 ? $"   {forged} BARS QUEUED" + (tier > 0 ? "   " + ComboLine.TierName(tier) : "") + (HotLevel > 0 ? $"   HOT x{HotMult(HotLevel):0.00}" : "") : "   no ore: nothing to smelt") + $"   power x{Last.mult:0.##}" + (embers > 0 ? $"   +{embers} EMBER" : ""), redline ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.55f, 0.2f));
            Shipped?.Invoke(this, embers, flameOut); // the view: sound, the beam after its delay, embers
        }

        void CheckMelt()
        {
            if (!Running || Heat < limit) return;
            if (Continuous) { ContinuousMelt(); return; } // throwaway test v3: the charge is lost, the smelter carries on
            long salvage = Mathf.RoundToInt(Fuel * Tune.SalvageShare);
            long repair = Mathf.RoundToInt(Fuel * Tune.RepairShare);
            Power.OnMeltdown();
            GameState.Runs++;
            GameState.Meltdowns++;
            float radius = BlastRadius;
            int wrecked = Blast.Detonate(radius);
            report.Finish(true, false, Fuel, FillBonus, Variety, Multiplier, CatalystMult, 1f, salvage, repair, wrecked);
            report.blast = radius;
            float crack = Tune.CrackBase + Tune.CrackPerCharge * Sockets + Tune.CrackPerPush * Pushes;
            GameState.Integrity = Mathf.Max(0, GameState.Integrity - crack); report.crack = crack;
            Telemetry.Log("meltdown", "salvage", salvage, "repair", repair, "fuel", Fuel, "mult", Multiplier, "charges", report.catalysts, "pushes", report.steps.Count, "seconds", Sim.Time - burnStart, "wrecked", wrecked, "blast", radius, "limit", limit, "grace", grace, "shifts", ShiftLog(), "crack", crack, "integrity", GameState.Integrity, "heat", Heat);
            EndRun();
            HeatOut(); // heat carry-over: a meltdown puts the engine out
            Flash?.Invoke($"MELTDOWN   the engine cracks -{crack:0}%   BLACKOUT", new Color(1f, 0.3f, 0.2f));
            if (GameState.Integrity <= 0) Shift.I?.EngineDark();
        }

        string ShiftLog() { var sb = new System.Text.StringBuilder(); foreach (var x in shifts) sb.Append("SCPO"[x]); return sb.ToString(); }

        void EndRun()
        {
            if (report != null) report.shifts.AddRange(shifts);
            if (report != null) { report.combos = Combos.Landed; report.bestStreak = Combos.BestStreak; report.comboBonus = Combos.BonusTotal; }
            Combos.ResetBurn();
            Last = report;
            report = null;
            contents.Clear();
            Fuel = 0;
            seen = 0; eatT = 0; handItems = 0;
            forgeIn[0] = forgeIn[1] = forgeIn[2] = 0;
            Pushes = 0; Steps = 0; mendIn = 0; spooling = false; queuedShift = -1;
            Heat = Tune.HeatIdle;
            Sockets = 0; // catalysts are used up by the burn
            State = EngineState.Report;
            reportT = 0;
            RunEnded?.Invoke(this);
        }

        float reportT;
        public float ReportAge => reportT;
        public void CloseReport() { if (State == EngineState.Report) State = EngineState.Idle; }

        // +3 (engine split): the sim half of the old Update, on the fixed step (Sim.Step ticks it before the buildings).
        // The rev game, the tells and the beam are EngineView's (frame rate).
        public void SimTick(float dt)
        {
            ProcessQueue(dt);
            HeatTick(dt);
            GameState.BestPerMinute = Mathf.Max(GameState.BestPerMinute, GameState.ValuePerMinute);
            if (Continuous && Running)
            {
                ContinuousTick(dt);
                if (spooling && State == EngineState.Burning)
                {
                    spoolT += dt / Tune.SpoolTime;
                    Heat = Mathf.Lerp(spoolFrom, spoolTo, Mathf.SmoothStep(0, 1, spoolT));
                    report.Note(Heat);
                    CheckMelt();
                    if (!Running) { spooling = false; return; }
                    if (spoolT >= 1f) SettleSpool();
                }
                return;
            }
            if (Running)
            {
                // Rule 1: the burn eats fuel
                eatT += dt;
                if (eatT >= Tune.BurnEat) { eatT = 0; if (contents.Count > (Sim.Time - burnStart < BurnFloor ? 1 : 0)) contents.RemoveAt(0); } // the floor keeps the last item until it passes
                handItems = Mathf.Min(handItems, contents.Count);
                if (InRed && !redWarned) { redWarned = true; Flash?.Invoke("IN THE RED: PAYS DOUBLE. HOW FAR WILL IT GO?", new Color(1f, 0.35f, 0.25f)); Telemetry.Log("enter_red", "heat", Heat, "pushes", Pushes, "seconds", Sim.Time - burnStart); }
                if (State == EngineState.Burning && contents.Count == 0) { Ship(true); return; }
            }
            if (spooling && State == EngineState.Burning)
            {
                spoolT += dt / Tune.SpoolTime;
                Heat = Mathf.Lerp(spoolFrom, spoolTo, Mathf.SmoothStep(0, 1, spoolT));
                report.Note(Heat);
                CheckMelt();
                if (!Running) { spooling = false; return; }
                if (spoolT >= 1f) SettleSpool();
            }
            else if (State == EngineState.Idle)
            {
                Heat = Mathf.MoveTowards(Heat, Tune.HeatIdle, 0.5f * dt);
            }
            else if (State == EngineState.Report)
            {
                reportT += dt;
                if (reportT > 12f) CloseReport();
            }
        }

        // the spool lands: the heat reaches its target and the shift's grade and step count
        void SettleSpool()
        {
            if (!spooling) return;
            spooling = false;
            {
                {
                    Heat = spoolTo;
                    Pushes++;
                    int sr = pendingShift; bool red = spoolFrom >= RedStart;
                    float step = Tune.ShiftStep[sr] * (red ? 2f : 1f);
                    Steps += step;
                    if (red && (sr == 1 || sr == 2)) redEmbers += Tune.EmberPerRedShift + (sr == 2 ? Tune.EmberPerPerfect + EngineTree.PerfectEmberBonus : 0);
                    shifts.Add(sr); LastShift = sr;
                    if (sr == 2) { PerfectStreak++; BestPerfect = Mathf.Max(BestPerfect, PerfectStreak); }
                    else if (sr == 0 && PerfectStreak > 0 && EngineTree.Forgive()) Flash?.Invoke("SECOND WIND   the streak holds", new Color(0.6f, 0.9f, 1f));
                    else if (sr != 1) PerfectStreak = 0;
                    // UI chained shifts: no flash per shift (the HUD's grade tag says it, 0.45 s, newest wins)
                    // v7.4.1: each result feels different (sound, shake, fire). Chained shifts (UI rule 9): perfect 0.08, clean 0,
                    // good shifts capped at 0.15 a second; a MISS (short or over-rev) stays big, outside the cap.
                    ShiftLanded?.Invoke(this, sr); // +3: the view's sound, shake and fire
                    report.steps.Add(Heat);
                    Telemetry.Log("push", "pushes", Pushes, "from", spoolFrom, "heat", Heat, "in_red", spoolFrom >= RedStart, "result", Tune.ShiftName[pendingShift], "mult", Multiplier, "projected", Projected, "count", Count);
                }
            }
            if (queuedShift >= 0 && State == EngineState.Burning) { int q = queuedShift; queuedShift = -1; Push(q); } // the held release lands now
        }

    }

    // The meltdown blast: wrecks what's inside the ring, kills the engineer if inside, big ones crater the land.
    public static class Blast
    {
        // v7.1: distance from the engine's outer wall (it is a 31-tile square now)
        public static float EdgeDist(Vector3 p) => Mathf.Max(0f, Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z)) - EngineCore.Half);
        public static int Detonate(float radius)
        {
            Sfx.Boom();
            int n = 0;
            foreach (var b in Grid.all.ToArray())
            {
                if (b is EngineDock || b.wrecked) continue;
                if (EdgeDist(b.Centre) - 0.5f < radius) { b.Wreck(); n++; }
            }
            var eng = Engineer.I;
            if (eng && radius > Tune.BlastBase + 0.1f)
            {
                if (EdgeDist(eng.transform.position) < radius) eng.Die();
            }
            if (radius >= Tune.CraterRadius)
            {
                // The crater can blast open a new rich vein at its rim
                float a = Random.Range(0, Mathf.PI * 2);
                var o = new Vector2Int(Mathf.RoundToInt(Mathf.Cos(a) * (radius + 3 + EngineCore.Half)), Mathf.RoundToInt(Mathf.Sin(a) * (radius + 3 + EngineCore.Half)));
                bool free = true;
                for (int x = -1; x < 4; x++) for (int y = -1; y < 4; y++) if (!Grid.Free(o + new Vector2Int(x, y))) free = false;
                if (free) Deposit.Make(o, 3, (OreType)Random.Range(0, 3), 1.6f, null);
            }
            IsoCamera.Kick(1.2f + radius * 0.06f);
            for (int i = 0; i < 10 + (int)(radius * 2); i++)
            {
                var slag = Prim.Shape(PrimitiveType.Cube, "Slag", null, Vector3.one * Random.Range(0.3f, 0.6f), Vector3.up * 5f, new Color(0.15f, 0.13f, 0.12f), true);
                slag.layer = Layers.Debris;
                var rb = slag.AddComponent<Rigidbody>();
                rb.linearVelocity = Random.insideUnitSphere * (6f + radius * 0.6f) + Vector3.up * 8f;
                Object.Destroy(slag, 6f);
            }
            BlastFlash.Make(radius + EngineCore.Half);
            return n;
        }
    }

    // Ground ring showing what's at stake while catalysts are socketed.
    public class BlastRing : MonoBehaviour
    {
        readonly List<Transform> segs = new List<Transform>();
        Material mat;
        const int N = 64;

        public static BlastRing Make()
        {
            var r = new GameObject("BlastRing").AddComponent<BlastRing>();
            r.mat = Prim.Emissive(new Color(0.4f, 0.1f, 0.5f));
            for (int i = 0; i < N; i++)
            {
                var s = Prim.Shape(PrimitiveType.Cube, "Seg", r.transform, Vector3.one, Vector3.zero, Color.white);
                s.GetComponent<Renderer>().sharedMaterial = r.mat;
                r.segs.Add(s.transform);
            }
            r.gameObject.SetActive(false);
            return r;
        }

        public void Show(bool on, float radius, bool hot)
        {
            if (gameObject.activeSelf != on) gameObject.SetActive(on);
            if (!on) return;
            float h = radius + EngineCore.Half, len = 8f * h / N;
            for (int i = 0; i < N; i++)
            {
                int side = i * 4 / N; float u = ((i % (N / 4)) + 0.5f) / (N / 4) * 2f - 1f;
                var d = Grid.Dirs[side]; var across = new Vector3(-d.y, 0, d.x);
                segs[i].localPosition = new Vector3(d.x, 0, d.y) * h + across * (u * h) + Vector3.up * 0.03f;
                segs[i].localRotation = Quaternion.LookRotation(across);
                segs[i].localScale = new Vector3(0.12f, 0.04f, len * 0.7f);
            }
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * (hot ? 8f : 3f));
            mat.SetColor("_EmissionColor", new Color(0.75f, 0.3f, 1f) * (hot ? 1.5f + pulse * 2f : 0.6f + pulse * 0.6f));
        }
    }

    public class BlastFlash : MonoBehaviour
    {
        Light l; float t;
        public static void Make(float radius)
        {
            var go = new GameObject("BlastFlash");
            go.transform.position = Vector3.up * 6f;
            var f = go.AddComponent<BlastFlash>();
            f.l = go.AddComponent<Light>();
            f.l.type = LightType.Point;
            f.l.range = radius * 3f + 10f;
            f.l.color = new Color(1f, 0.7f, 0.4f);
            f.l.intensity = 80f;
        }
        void Update() { t += Time.deltaTime; l.intensity = 80f * Mathf.Exp(-t * 3f); if (t > 2f) Destroy(gameObject); }
    }

    public class Rise : MonoBehaviour
    {
        float v = 2f;
        void Update() { v += 30f * Time.deltaTime; transform.position += Vector3.up * v * Time.deltaTime; transform.Rotate(0, 200 * Time.deltaTime, 0); if (transform.position.y > 80) Destroy(gameObject); }
    }

    // The black-box replay: what really happened, shown after the run.
    public class RunReport
    {
        public float ceiling, startHeat, endOdds, fuel, fillBonus, variety, mult, catMult, streakMult, blast;
        public readonly List<float> heatTrace = new List<float>();
        public readonly List<float> steps = new List<float>();
        public bool melted, redline;
        public int vents, catalysts, wrecked, combos, bestStreak, embers;
        public float grace, limit, crack, mended;
        public readonly List<int> shifts = new List<int>();
        public int forged, fireTier, bestPerfect, hot, batchValue, oreIn; public float batchSecs;
        public float comboBonus;
        public long payout, repair;

        public void Note(float h) { if (heatTrace.Count < 400) heatTrace.Add(h); }

        public void Finish(bool melt, bool red, float fuel, float fill, float variety, float mult, float catMult, float streak, long pay, long rep, int wrecked)
        {
            melted = melt; redline = red; this.fuel = fuel; fillBonus = fill; this.variety = variety; this.mult = mult; this.catMult = catMult;
            streakMult = streak; payout = pay; repair = rep; this.wrecked = wrecked;
        }
    }
}
