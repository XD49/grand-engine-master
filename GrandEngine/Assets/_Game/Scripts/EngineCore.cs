using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    public enum EngineState { Idle, Burning, Spooling, Report }

    // The Grand Engine relic. Typed intakes on each side; ignite; SPACE engages a ramp that can't be paused;
    // ship or meltdown. The ceiling is hidden: only light, sound and shake tell you, and they are honest.
    // Catalysts in the sockets raise the payout and the blast. They are used up by the burn.
    public class EngineCore : Building
    {
        public static EngineCore I;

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
        public float BlastRadius => (Tune.BlastBase + Tune.BlastPerCatalyst * Sockets) * Omens.BlastMult;
        // v6.6: tells follow the true limit: 0.75 at the edge of the red, 1.0 at the limit. Honest, never faked.
        public float Tell => Running && InRed ? 0.75f + 0.25f * Closeness : 0.75f * Heat / Mathf.Max(1f, RedStart);
        public float StepPop { get; private set; }
        public bool CanPush => State == EngineState.Burning && Count >= PushCostNow;
        public int PushCostNow => Tune.PushCost(Pushes);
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
        public float GraceNow => Tune.RedGrace + Tune.GracePerTolerance * GameState.Tolerance;
        public float LimitSdNow => Tune.LimitSd + Tune.ChargeLimitSd * Sockets;
        public int EmbersIfShipped => Mathf.RoundToInt(redEmbers * (1f + Tune.EmberPerCharge * Sockets));
        // v6.6 gear shift
        public bool Revving { get; private set; }
        public float Rev { get; private set; }
        public float WinCenter { get; private set; } = 0.76f;
        public float WinHalf => Tune.WinHalf * (1f - Tune.WinShrink * Depth);
        public float WinLo => WinCenter - WinHalf;
        public float WinHi => WinCenter + WinHalf;
        public readonly List<int> shifts = new List<int>(); // 0 short, 1 clean, 2 perfect, 3 over-rev
        public int LastShift { get; private set; } = -1;
        public float ShiftPop { get; private set; }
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
        EngineFire fire;
        [System.NonSerialized] public RunReport Last;
        public System.Action<string, Color> Flash;
        public System.Action<long> OnShip;

        float ceiling, spoolFrom, spoolTo, spoolT;
        RunReport report;
        Material coreMat;
        Light coreLight;
        Transform core;
        readonly List<Renderer> socketVis = new List<Renderer>();
        BlastRing ring;
        public const float Half = 3.5f;

        // v7 forge: raw ore that goes into a burn comes out as bars when you ship, x the multiplier (x0.5 base: at x1 it matches the hand).
        public const float ForgeYield = 0.5f;
        public readonly List<OreType> output = new List<OreType>();
        readonly int[] forgeIn = new int[3];
        readonly float[] forgeFrac = new float[3];
        public int ForgeIn { get { return forgeIn[0] + forgeIn[1] + forgeIn[2]; } }
        public int ForgePreview { get { int n = 0; for (int f = 0; f < 3; f++) n += Mathf.FloorToInt(forgeIn[f] * Multiplier * ForgeYield + forgeFrac[f]); return n; } }
        readonly Renderer[] rims = new Renderer[4];
        int shownSides = -1;
        // v7 sides: they open one per engine stage (S first, then N, E, W). An open side takes ore in and gives bars out.
        static readonly int[] OpenOrder = { 2, 0, 1, 3 };
        public static int SidesOpen => Mathf.Clamp((Shift.I ? Shift.I.index : 0) + 1, 1, 4);
        public static bool SideOpen(int side) { for (int i = 0; i < SidesOpen; i++) if (OpenOrder[i] == side) return true; return false; }
        public static int OpensAtStage(int side) => System.Array.IndexOf(OpenOrder, side) + 1;
        public bool OutputOpen(Vector2Int from) => SideOpen(SideOf(from));

        public static EngineCore Make()
        {
            var root = new GameObject("GrandEngine");
            var e = root.AddComponent<EngineCore>();
            I = e;
            e.kind = BKind.Belt; // not buildable; never wrecked
            e.origin = new Vector2Int(-3, -3);
            e.size = new Vector2Int(7, 7);
            var steel = new Color(0.36f, 0.38f, 0.42f);
            Prim.Box("Plinth", root.transform, new Vector3(7f, 1f, 7f), Vector3.zero, new Color(0.26f, 0.27f, 0.3f));
            for (int i = 0; i < 4; i++)
            {
                var c = new Vector3(i < 2 ? -2.6f : 2.6f, 1f, i % 2 == 0 ? -2.6f : 2.6f);
                Prim.Box("Pillar", root.transform, new Vector3(1.1f, 6.5f, 1.1f), c, steel);
            }
            Prim.Box("Crown", root.transform, new Vector3(6.6f, 0.6f, 6.6f), new Vector3(0, 7.4f, 0), steel);
            var coreGo = Prim.Box("Core", root.transform, new Vector3(3.2f, 5.6f, 3.2f), new Vector3(0, 1.2f, 0), new Color(0.2f, 0.12f, 0.08f));
            e.core = coreGo.transform;
            e.coreMat = Prim.Emissive(new Color(0.25f, 0.13f, 0.08f));
            coreGo.GetComponent<Renderer>().sharedMaterial = e.coreMat;
            // Typed intake rims: N iron, E copper, S aurite, W processed
            for (int i = 0; i < 4; i++)
            {
                var d = Grid.Dirs[i];
                var dir = new Vector3(d.x, 0, d.y);
                var rim = Prim.Box("Intake_" + SideName(i), root.transform, new Vector3(6.6f, 0.35f, 0.5f), dir * 3.2f + Vector3.up * 1f, SideColor(i));
                rim.transform.localRotation = Quaternion.LookRotation(dir);
                e.rims[i] = rim.GetComponent<Renderer>();
            }
            // Six catalyst sockets on the crown
            for (int i = 0; i < Tune.Sockets; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad;
                var s = Prim.Shape(PrimitiveType.Sphere, "Socket", root.transform, Vector3.one * 0.55f, new Vector3(Mathf.Cos(a) * 2.2f, 8.1f, Mathf.Sin(a) * 2.2f), new Color(0.15f, 0.12f, 0.18f));
                e.socketVis.Add(s.GetComponent<Renderer>());
            }
            var lg = new GameObject("CoreLight");
            lg.transform.SetParent(root.transform, false);
            lg.transform.localPosition = new Vector3(0, 4f, 0);
            e.coreLight = lg.AddComponent<Light>();
            e.coreLight.type = LightType.Point;
            e.coreLight.range = 22f;
            e.coreLight.intensity = 0f;
            root.AddComponent<EngineHum>().engine = e;
            e.fire = EngineFire.Make(root.transform);
            e.Combos.OnCombo = (d, m, bonus, disc) => { e.fire.Burst(8 + 4 * e.Combos.Tier, e.Combos.Tier >= 3 ? new Color(0.4f, 0.7f, 1f) : new Color(1f, 0.7f, 0.2f)); IsoCamera.Kick(0.06f + 0.03f * e.Combos.Tier); e.report?.Note(e.Heat); };
            e.Combos.OnBreak = () => e.fire.Smoke();
            e.Combos.Gentle = (h, a) => e.GentleAdd(h, a, Tune.RedComboStep);
            e.Combos.BonusMult = () => e.InRed ? Tune.RedPay : 1f;
            e.ring = BlastRing.Make();
            Grid.Register(e);
            Grid.all.Remove(e); // the engine runs its own Update
            return e;
        }

        public static string SideName(int side) => SideOpen(side) ? "open" : $"stage {OpensAtStage(side)}";
        public static Color SideColor(int side) => SideOpen(side) ? new Color(1f, 0.6f, 0.2f) : new Color(0.2f, 0.2f, 0.22f);

        static int SideOf(Vector2Int from)
        {
            if (from.y > 3) return 0;
            if (from.x > 3) return 1;
            if (from.y < -3) return 2;
            return 3;
        }

        public static bool SideAccepts(int side, OreType t) => SideOpen(side);

        public Vector3 Centre3 => Vector3.zero;

        public bool InReach(Vector3 p) => Mathf.Abs(p.x) < Half + 1.6f && Mathf.Abs(p.z) < Half + 1.6f;

        bool Room => State != EngineState.Report && Count < GameState.Capacity;

        // Belts: typed by side; a full engine (or a wrong ore) just halts the line.
        // Hand-fed items never block the belts: belts fill up to capacity counting only what is not hand-fed.
        int handItems;
        public bool BeltRoom => State != EngineState.Report && Count - handItems < GameState.Capacity;
        public override bool CanTake(OreType t, Vector2Int from) => BeltRoom && SideAccepts(SideOf(from), t);
        public override void Take(OreType t, Vector2Int from) => Add(t, false);
        public void AddFuel(OreType t) => Add(t, false); // combo arm pass-through

        // Hand feeding: the engineer is the sorter, any ore at any side.
        // During a burn your hand always has room (belts stop at capacity; overstuffing just runs hotter).
        public bool HandFeed(OreType t) { if (!Room && !Running) return false; if (State == EngineState.Report) return false; Add(t, true); return true; }

        // Q: the combo arm drops its loaded combo into the line, all at once, when you choose.
        public bool FireArm(List<OreType> items)
        {
            if (!Running || items == null || items.Count == 0) return false;
            Telemetry.Log("arm_fire", "mix", Mix(items), "heat", Heat, "in_red", InRed);
            float fuel = Fuel, heat = Heat;
            foreach (var t in items)
            {
                contents.Add(t); fuel += Ore.Value(t); seen |= 1 << (int)t; GameState.Delivered(Ore.Value(t));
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

        void Add(OreType t, bool hand)
        {
            if (Running) { if (hand) handFed++; else beltItems++; }
            contents.Add(t);
            Fuel += Ore.Value(t);
            mendIn += Ore.Mend(t);
            if ((int)t < 3) forgeIn[(int)t]++;
            seen |= 1 << (int)t;
            GameState.Delivered(Ore.Value(t));
            if (Running && hand)
            {
                handItems++;
                Telemetry.Log("feed", "item", t.ToString(), "heat", Heat, "in_red", InRed, "fuel", Fuel, "count", Count);
                if (InRed) Fuel += Ore.Value(t) * (Tune.RedPay - 1f);
                float fuel = Fuel, heat = Heat + GentleAdd(Heat, Combo.HandHeat, Tune.RedFeedStep);
                Combos.Feed(t, true, ref fuel, ref heat);
                Fuel = fuel; Heat = heat;
                report?.Note(Heat); CheckMelt();
            }
        }

        public bool CanSocket => State == EngineState.Idle && Sockets < Tech.SocketCap;
        public void InsertCatalyst() { if (!CanSocket) return; Sockets++; RefreshSockets(); IsoCamera.Kick(0.15f); }
        public bool TakeCatalyst() { if (State != EngineState.Idle || Sockets == 0) return false; Sockets--; RefreshSockets(); return true; }

        void RefreshSockets()
        {
            for (int i = 0; i < socketVis.Count; i++)
                socketVis[i].sharedMaterial = Prim.Mat(i < Sockets ? new Color(0.8f, 0.35f, 1f) : new Color(0.15f, 0.12f, 0.18f));
        }

        public bool CanIgnite => State == EngineState.Idle && Count > 0;

        public void Ignite()
        {
            if (!CanIgnite) return;
            ceiling = RedStart; // only drawn in the black box (where the red begins)
            grace = RedStart + GraceNow;
            limit = Mathf.Min(RedEnd, grace + Mathf.Abs(Prim.Gaussian(0f, LimitSdNow)));
            redEmbers = 0; redWarned = false; mendIn = 0;
            Pushes = 0; Steps = 0; shifts.Clear(); Revving = false; Rev = 0; LastShift = -1; RollWindow();
            VentsLeft = Tune.VentsPerRun;
            report = new RunReport { ceiling = ceiling, grace = grace, limit = limit, startHeat = Heat, catalysts = Sockets };
            report.Note(Heat);
            Combos.ResetBurn();
            State = EngineState.Burning;
            IsoCamera.Kick(0.4f);
            burnStart = Time.time; beltItems = 0; handFed = 0;
            Telemetry.Log("ignite", "count", Count, "fuel", Fuel, "mix", Mix(contents), "charges", Sockets, "grace", grace, "limit", limit, "red_start", RedStart, "red_end", RedEnd, "capacity", GameState.Capacity, "embers", GameState.Embers);
        }

        // v6.6 gear shift: hold SPACE to rev, release inside the window to shift.
        public void BeginRev()
        {
            if (State != EngineState.Burning || Revving) return;
            int cost = PushCostNow;
            if (Count < cost) { Flash?.Invoke($"NEED {cost} FUEL TO PUSH", new Color(1f, 0.6f, 0.3f)); return; }
            Revving = true; Rev = 0;
        }

        public void ReleaseRev()
        {
            if (!Revving) return;
            Revving = false;
            if (State != EngineState.Burning) return;
            int r = Rev >= 1f || Rev > WinHi ? 3 : Rev < WinLo ? 0 : Mathf.Abs(Rev - WinCenter) <= WinHalf / 3f ? 2 : 1;
            Telemetry.Log("shift", "result", Tune.ShiftName[r], "rev", Rev, "win_lo", WinLo, "win_hi", WinHi, "heat", Heat, "in_red", InRed);
            Push(r);
        }

        // Kept for scripts/tests: an instant clean shift.
        public void Push() => Push(1);

        public void Push(int result)
        {
            if (State != EngineState.Burning) return;
            int cost = PushCostNow;
            if (Count < cost) { Flash?.Invoke($"NEED {cost} FUEL TO PUSH", new Color(1f, 0.6f, 0.3f)); return; }
            for (int i = 0; i < cost; i++) contents.RemoveAt(0); // burned: its value stays in the pay
            float g = Mathf.Pow(Tune.IncGrowth, Pushes) * Omens.RampMult, f = Tune.ShiftHeat[result];
            pendingShift = result;
            spoolFrom = Heat;
            spoolTo = Heat + GentleAdd(Heat, Random.Range(Tune.IncLo * g, Tune.IncHi * g) * f, Random.Range(Tune.RedPushLo, Tune.RedPushHi) * f);
            spoolT = 0;
            State = EngineState.Spooling;
            IsoCamera.Kick(0.2f);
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

        public void Ship() => Ship(false);

        // flameOut: the chamber ran dry mid-burn. It ships at the current multiplier, but never as a redline.
        void Ship(bool flameOut)
        {
            if (State != EngineState.Burning) return;
            float odds = NextMeltOdds();
            bool redline = !flameOut && Pushes > 0 && odds >= Tune.RedlineOdds;
            report.endOdds = odds;
            long p = Mathf.RoundToInt(Projected * (redline ? Tune.RedlineMult : 1f));
            int embers = flameOut ? 0 : EmbersIfShipped;
            if (embers > 0) { GameState.Embers += embers; EmberBurst(embers); }
            report.embers = embers;
            // v7: no money. The forge pays in bars, the power surges, the stage moves on.
            int forged = 0;
            for (int f = 0; f < 3; f++)
            {
                float y = forgeIn[f] * Multiplier * ForgeYield + forgeFrac[f];
                int n = Mathf.FloorToInt(y); forgeFrac[f] = y - n; forged += n;
                for (int k = 0; k < n; k++) output.Add((OreType)(f + 3));
            }
            report.forged = forged;
            Power.OnShip(Multiplier);
            float mended = Mathf.Min(mendIn, Tune.IntegrityMax - GameState.Integrity);
            GameState.Integrity += mended; report.mended = mended;
            GameState.Runs++;
            if (redline) GameState.Redlines++;
            report.Finish(false, redline, Fuel, FillBonus, Variety, Multiplier, CatalystMult, 1f, p, 0, 0);
            OnShip?.Invoke(p);
            Telemetry.Log(flameOut ? "flameout" : "ship", "payout", p, "redline", redline, "fuel", Fuel, "variety", Variety, "mult", Multiplier, "charges", Sockets, "pushes", report.steps.Count, "seconds", Time.time - burnStart,
                "combos", Combos.Landed, "combo_bonus", Combos.BonusTotal, "belt_items", beltItems, "hand_items", handFed, "closeness", odds, "limit", limit, "shifts", ShiftLog(), "mended", mended, "integrity", GameState.Integrity, "embers", embers, "embers_total", GameState.Embers, "heat", Heat, "forged", forged, "output_waiting", output.Count);
            EndRun();
            Flash?.Invoke((redline ? "REDLINE" : flameOut ? "FLAMED OUT" : "SHIPPED") + (forged > 0 ? $"   FORGED {forged} BARS" : "") + $"   power x{Multiplier:0.##}" + (embers > 0 ? $"   +{embers} EMBER" : ""), redline ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.55f, 0.2f));
            var pod = Prim.Shape(PrimitiveType.Cube, "CargoPod", null, new Vector3(1f, 1.5f, 1f), Vector3.up * 8f, new Color(0.91f, 0.87f, 0.78f));
            pod.AddComponent<Rise>();
        }

        void CheckMelt()
        {
            if (!Running || Heat < limit) return;
            Revving = false;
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
            Telemetry.Log("meltdown", "salvage", salvage, "repair", repair, "fuel", Fuel, "mult", Multiplier, "charges", report.catalysts, "pushes", report.steps.Count, "seconds", Time.time - burnStart, "wrecked", wrecked, "blast", radius, "limit", limit, "grace", grace, "shifts", ShiftLog(), "crack", crack, "integrity", GameState.Integrity, "heat", Heat);
            EndRun();
            Flash?.Invoke($"MELTDOWN   the engine cracks -{crack:0}%   BLACKOUT", new Color(1f, 0.3f, 0.2f));
            if (GameState.Integrity <= 0) Shift.I?.EngineDark();
        }

        // Ember shards fly out of the crown when you ship from the red.
        void EmberBurst(int n)
        {
            for (int i = 0; i < Mathf.Min(n, 24); i++)
            {
                var g = Prim.Shape(PrimitiveType.Sphere, "Ember", null, Vector3.one * 0.35f, Vector3.up * 8f, new Color(1f, 0.45f, 0.1f), true);
                var m = Prim.Emissive(new Color(1f, 0.45f, 0.1f)); m.SetColor("_EmissionColor", new Color(1f, 0.5f, 0.15f) * 3f);
                g.GetComponent<Renderer>().sharedMaterial = m;
                g.layer = Layers.Debris;
                var rb = g.AddComponent<Rigidbody>();
                rb.linearVelocity = Random.insideUnitSphere * 7f + Vector3.up * 10f;
                Object.Destroy(g, 4f);
            }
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
            Pushes = 0; Steps = 0; Revving = false; Rev = 0; mendIn = 0;
            Heat = Tune.HeatIdle;
            Sockets = 0; // catalysts are used up by the burn
            RefreshSockets();
            State = EngineState.Report;
            reportT = 0;
        }

        float reportT;
        public float ReportAge => reportT;
        public void CloseReport() { if (State == EngineState.Report) State = EngineState.Idle; }

        void Update()
        {
            float dt = Time.deltaTime;
            StepPop = Mathf.MoveTowards(StepPop, 0, dt * 2.5f);
            ShiftPop = Mathf.MoveTowards(ShiftPop, 0, dt * 1.2f);
            GameState.BestPerMinute = Mathf.Max(GameState.BestPerMinute, GameState.ValuePerMinute);
            if (Running)
            {
                // Rule 1: the burn eats fuel
                eatT += dt;
                if (eatT >= Tune.BurnEat) { eatT = 0; if (contents.Count > 0) contents.RemoveAt(0); }
                handItems = Mathf.Min(handItems, contents.Count);
                if (InRed && !redWarned) { redWarned = true; Flash?.Invoke("IN THE RED: PAYS DOUBLE. HOW FAR WILL IT GO?", new Color(1f, 0.35f, 0.25f)); Telemetry.Log("enter_red", "heat", Heat, "pushes", Pushes, "seconds", Time.time - burnStart); }
                if (Revving && State == EngineState.Burning)
                {
                    Rev += dt / Tune.RevTime * (0.55f + 0.9f * Rev);
                    if (Rev >= 1f) { Rev = 1f; ReleaseRev(); }
                }
                if (State == EngineState.Burning && contents.Count == 0) { Ship(true); return; }
            }
            if (State == EngineState.Spooling)
            {
                spoolT += dt / Tune.SpoolTime;
                Heat = Mathf.Lerp(spoolFrom, spoolTo, Mathf.SmoothStep(0, 1, spoolT));
                report.Note(Heat);
                CheckMelt();
                if (!Running) return;
                if (spoolT >= 1f)
                {
                    Heat = spoolTo;
                    Pushes++;
                    int sr = pendingShift; bool red = spoolFrom >= RedStart;
                    float step = Tune.ShiftStep[sr] * (red ? 2f : 1f);
                    Steps += step;
                    if (red && (sr == 1 || sr == 2)) redEmbers += Tune.EmberPerRedShift + (sr == 2 ? Tune.EmberPerPerfect : 0);
                    shifts.Add(sr); LastShift = sr; ShiftPop = 1f;
                    var sc = sr == 2 ? new Color(0.5f, 1f, 0.6f) : sr == 1 ? new Color(0.85f, 0.95f, 1f) : sr == 0 ? new Color(0.8f, 0.8f, 0.8f) : new Color(1f, 0.3f, 0.2f);
                    Flash?.Invoke(Tune.ShiftName[sr] + (red ? "  RED x2 STEP" : "") + $"   x{1f + Tune.PushStep * Steps:0.##}", sc);
                    RollWindow();
                    State = EngineState.Burning;
                    StepPop = 1f;
                    IsoCamera.Kick(0.12f + 0.04f * Pushes);
                    report.steps.Add(Heat);
                    Telemetry.Log("push", "pushes", Pushes, "from", spoolFrom, "heat", Heat, "in_red", spoolFrom >= RedStart, "result", Tune.ShiftName[pendingShift], "mult", Multiplier, "projected", Projected, "count", Count);
                }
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

            if (SidesOpen != shownSides) { shownSides = SidesOpen; for (int i = 0; i < 4; i++) if (rims[i]) rims[i].sharedMaterial = Prim.Mat(SideColor(i)); }
            fire.SetTier(Running ? Combos.Tier : 0);
            ring.Show(Sockets > 0 && State != EngineState.Report, BlastRadius, Running);

            // Tells: light, glow and shake follow the same honest ratio.
            float r = Mathf.Clamp(Tell, 0f, 1.2f);
            float flicker = Running ? 1f + 0.08f * r * Mathf.Sin(Time.time * (6f + 30f * r)) : 1f;
            var hot = r < 0.6f
                ? Color.Lerp(new Color(0.7f, 0.1f, 0.02f), new Color(1f, 0.38f, 0.06f), r / 0.6f)
                : Color.Lerp(new Color(1f, 0.38f, 0.06f), new Color(1f, 0.9f, 0.7f), Mathf.Pow((r - 0.6f) / 0.45f, 1.5f));
            float glow = (Running ? 0.25f + 3.2f * Mathf.Pow(r, 3f) : 0.04f + 0.8f * Mathf.Pow(r, 2f)) * flicker * (1f + 0.15f * GameState.Tolerance);
            coreMat.SetColor("_EmissionColor", hot * glow);
            coreLight.intensity = (Running ? 1.5f + 25f * Mathf.Pow(r, 3f) : 0.3f) * flicker;
            coreLight.color = hot;
            if (Running) IsoCamera.Rumble(Mathf.Pow(Mathf.Max(0, r - 0.45f), 2f) * 1.1f);
            core.localScale = new Vector3(3.2f, 5.6f, 3.2f) * (1f + (Running ? 0.03f * r * Mathf.Sin(Time.time * (10f + 40f * r)) : 0f) + 0.04f * StepPop);
        }
    }

    // The meltdown blast: wrecks what's inside the ring, kills the engineer if inside, big ones crater the land.
    public static class Blast
    {
        public static int Detonate(float radius)
        {
            int n = 0;
            foreach (var b in Grid.all.ToArray())
            {
                if (b is EngineCore || b.wrecked) continue;
                var c = b.Centre; c.y = 0;
                if (c.magnitude - 0.5f < radius) { b.Wreck(); n++; }
            }
            var eng = Engineer.I;
            if (eng && radius > Tune.BlastBase + 0.1f)
            {
                var p = eng.transform.position; p.y = 0;
                if (p.magnitude < radius) eng.Die();
            }
            if (radius >= Tune.CraterRadius)
            {
                // The crater can blast open a new rich vein at its rim
                float a = Random.Range(0, Mathf.PI * 2);
                var o = new Vector2Int(Mathf.RoundToInt(Mathf.Cos(a) * (radius + 3)), Mathf.RoundToInt(Mathf.Sin(a) * (radius + 3)));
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
            BlastFlash.Make(radius);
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
            float len = 2 * Mathf.PI * radius / N;
            for (int i = 0; i < N; i++)
            {
                float a = (i + 0.5f) / N * Mathf.PI * 2;
                segs[i].localPosition = new Vector3(Mathf.Cos(a) * radius, 0.03f, Mathf.Sin(a) * radius);
                segs[i].localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0);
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
        public int forged;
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
