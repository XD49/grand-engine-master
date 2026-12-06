using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The Push drill (Fight Gym only): Systems "Final push v02 (director's design)" §5, built so the director can feel the
    // final push before any real code. F6 in the Fight Gym. Nothing here runs in the live game.
    //   §1a the Turnover bar: 360 s at the needed rate; fills by output / needed, capped at 125%.
    //   §1b base output = the stand-in factory level (60 / 85 / 100%) x the four faces' shares; Siphons near the engine cut it 5% per 4.
    //   §1c the drill's own multiplier: x(1 + 0.1 x step), up to 8 steps. A landed shift climbs 1 step, 2 if it was revved in the red
    //       (Lead 12-06: the red buys the multiplier). A stall: x1.0, the bonus timer empties, one face is scarred -5% for the push.
    //       The engine's own Steps / payouts / hidden limit / restart are untouched (the drill only listens to its events).
    //   §1d the bonus timer: a landed shift fills it (50 / 45 / 38 s by push time); away from the lever it drains; at 0 the
    //       multiplier drops one step every 5 s.
    //   §2  the waves as a script of pen spawns around the engine (stand-ins: Swarf = swarm, Whistle = swarm master,
    //       Siphon = gleaner, Kindler = glowplug, Knocker = Knocker v2, Stoker = ranged, Old Knocker = v2 x2 hp, Ladle = v2 x4 hp).
    //   §4  a face falls at 3:00 (-25%); the "first Hand" stand-in cranks it back (60 s, then 50% -> 100% over 30 s). Manual switches too.
    // Every number is a fight_push_* knob.
    public static class PushMath
    {
        static float K(string k, float d) => Knobs.Get(k, d);
        public static float QuotaS => Mathf.Max(1f, K("fight_push_quota_s", 360f));
        public static float FillCap => K("fight_push_fill_cap", 1.25f);
        public static float StepSize => K("fight_push_step", 0.1f);
        public static int StepsMax => Mathf.Max(1, Knobs.GetI("fight_push_steps_max", 8));
        public static int RedSteps => Mathf.Max(1, Knobs.GetI("fight_push_red_steps", 2));
        public static float DropS => Mathf.Max(0.1f, K("fight_push_step_drop_s", 5f));
        public static float SiphonCut => K("fight_push_siphon_cut", 0.05f);
        public static int SiphonGroup => Mathf.Max(1, Knobs.GetI("fight_push_siphon_group", 4));
        public static float ScarCut => K("fight_push_stall_scar", 0.05f);

        public static float Mult(int steps) => 1f + StepSize * steps;
        // the bonus timer when full, by push time (§1d)
        public static float BonusFull(float t) => t < K("fight_push_bonus_t1_s", 120f) ? K("fight_push_bonus_a_s", 50f)
            : t < K("fight_push_bonus_t2_s", 240f) ? K("fight_push_bonus_b_s", 45f) : K("fight_push_bonus_c_s", 38f);
        // base output (share of the needed rate): factory level x the faces (each a quarter) x the Siphon cut
        public static float Base(float level, float[] faces, int siphons)
        {
            float f = 0f; foreach (var x in faces) f += Mathf.Clamp01(x) * 0.25f;
            return level * f * Mathf.Max(0f, 1f - SiphonCut * (siphons / SiphonGroup));
        }
        public static float Output(float baseOut, int steps, bool running) => baseOut * (running ? Mult(steps) : 1f);
        // the bar's fill per second (1 = full)
        public static float FillPerS(float output) => Mathf.Min(Mathf.Max(0f, output), FillCap) / QuotaS;
        public static int Rev(int steps, bool red) => Mathf.Min(StepsMax, steps + (red ? RedSteps : 1));
        // the timer drains off the lever; empty, the multiplier drops a step every DropS
        public static void Tick(ref float bonus, ref float dropT, ref int steps, float dt, bool atLever)
        {
            if (!atLever) bonus = Mathf.Max(0f, bonus - dt);
            if (bonus > 0f || steps <= 0) { dropT = 0f; return; }
            dropT += dt;
            while (dropT >= DropS && steps > 0) { dropT -= DropS; steps--; }
        }
    }

    public class PushDrill : MonoBehaviour
    {
        public static PushDrill I;
        public static bool PanelOpen;
        static float K(string k, float d) => Knobs.Get(k, d);

        // state
        public bool Running, Done;
        public float T, Bar, Bonus, DropT, Level = 0.85f, DoneAt;
        public int Steps, Stalls, MaxStepsHeld, OvertimeN, SiphonsOnFeed;
        public bool Waves = true;
        public readonly float[] Scar = { 1f, 1f, 1f, 1f };
        public readonly bool[] Down = new bool[4];
        readonly float[] crankT = { -1f, -1f, -1f, -1f };
        public float BaseNow, OutNow;
        int waveIx, melts0; float nextOvertime, allDownT, lastStallT = -99f; float swarfDrip; string lastWave = "", flash = ""; float flashT;
        readonly List<(Vector3 dir, int n)> swarfQ = new List<(Vector3, int)>();
        bool redAtRev; EngineCore sub;
        public static readonly string[] FaceNames = { "N", "E", "S", "W" };
        static readonly Vector3[] FaceDir = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };

        public static void Make(GameObject on) { I = on.AddComponent<PushDrill>(); PanelOpen = false; }
        void OnDestroy() { if (I == this) I = null; Unsub(); EngineCore.RevStarted -= OnRev; RestoreKnobs(); }
        // the drill lets coal alone light the Gym engine; the old value comes back on Stop / OnDestroy (the live game is never changed)
        float? oreKnob;
        void RestoreKnobs() { if (oreKnob.HasValue) { Knobs.Set("ignite_needs_ore", oreKnob.Value); oreKnob = null; } }
        void Awake() { EngineCore.RevStarted += OnRev; Level = K("fight_push_base", 0.85f); }

        void Sub()
        {
            var e = EngineCore.I; if (e == sub) return;
            Unsub(); sub = e; if (!e) return;
            e.ShiftLanded += OnShift; e.Stalled += OnStall;
        }
        void Unsub() { if (sub) { sub.ShiftLanded -= OnShift; sub.Stalled -= OnStall; } sub = null; }
        void OnRev(EngineCore e) => redAtRev = e && e.InRed;
        void OnShift(EngineCore e, int grade)
        {
            if (!Running || Done || grade < 1) return; // a SHORT shift doesn't climb
            int s0 = Steps; Steps = PushMath.Rev(Steps, redAtRev); // the heat when the rev started (the engine's own "red" test is the spool's start too)
            Bonus = PushMath.BonusFull(T); DropT = 0f; MaxStepsHeld = Mathf.Max(MaxStepsHeld, Steps);
            Telemetry.Log("push_drill_rev", "t", T, "grade", grade, "red", redAtRev, "steps", Steps, "from", s0, "bonus", Bonus);
        }
        void OnStall(EngineCore e)
        {
            if (!Running || Done || T - lastStallT < 2f) return; // a melt that also goes cold counts once
            lastStallT = T; Stalls++; Steps = 0; Bonus = 0f; DropT = 0f;
            int f = PickFace(); if (f >= 0) Scar[f] = Mathf.Max(0f, Scar[f] - PushMath.ScarCut);
            Flash($"STALL: x1.0, face {(f >= 0 ? FaceNames[f] : "-")} scarred -{PushMath.ScarCut * 100f:0}%");
            Telemetry.Log("push_drill_stall", "t", T, "face", f, "stalls", Stalls);
        }
        // the stand-in factory: coal in the chamber, topped up to the capacity (the drill's own bar is the push's output, not this)
        static void Feed()
        {
            var e = EngineCore.I; if (!e) return;
            while (e.contents.Count < GameState.Capacity) e.contents.Add(OreType.Coal);
        }
        int PickFace() { var ok = new List<int>(); for (int i = 0; i < 4; i++) if (!Down[i]) ok.Add(i); return ok.Count == 0 ? -1 : ok[Random.Range(0, ok.Count)]; }

        public void Begin(float level)
        {
            Level = level; Running = true; Done = false; T = 0f; Bar = 0f; Bonus = 0f; DropT = 0f; Steps = 0; Stalls = 0; MaxStepsHeld = 0; OvertimeN = 0;
            for (int i = 0; i < 4; i++) { Scar[i] = 1f; Down[i] = false; crankT[i] = -1f; }
            lastStallT = -99f; waveIx = 0; melts0 = GameState.Meltdowns; allDownT = 0f; nextOvertime = PushMath.QuotaS; swarfQ.Clear(); lastWave = ""; DoneAt = 0f;
            FightGym.ClearPen();
            ToLever();
            // the Gym has no factory: the drill keeps the chamber fed (in memory only; the Gym's build reloads the knobs)
            if (!oreKnob.HasValue) oreKnob = Knobs.Get("ignite_needs_ore", 1f); Knobs.Set("ignite_needs_ore", 0f); Feed();
            Flash($"PUSH DRILL: factory {level * 100f:0}%. F to light the engine, rev into the red, fill the bar.");
            Telemetry.Log("push_drill_start", "level", level, "waves", Waves);
        }
        public void Stop(string why)
        {
            if (!Running) return;
            Running = false; RestoreKnobs();
            Telemetry.Log("push_drill_end", "why", why, "t", T, "bar", Bar, "stalls", Stalls, "max_steps", MaxStepsHeld, "overtime", OvertimeN, "level", Level);
        }

        // the player onto the south lever deck, gun holstered, ready to rev (PC1 QA 12-06: on the floor with the gun out nobody revved).
        // The same spot as the Gym's Rev Bench start (GymScene): the lever spot, a step back.
        void ToLever()
        {
            var en = Engineer.I; if (!en) return;
            var to = Layout.LeverSouth + new Vector3(0f, 0.2f, -0.6f);
            var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false; en.transform.position = to; if (cc) cc.enabled = true;
            Fight.Holster(); Fight.Yaw = 0f; // facing the engine
        }
        public static bool AtLever()
        {
            var en = Engineer.I; if (!en) return false;
            var p = en.transform.position; float r = K("fight_push_lever_r_m", 6f);
            bool any = false;
            foreach (var l in LeverStand.All)
            {
                if (!l) continue; any = true;
                var o = l.transform.position - p; o.y = 0f; if (o.sqrMagnitude < r * r) return true;
            }
            return !any && Blast.EdgeDist(p) < r * 0.5f;
        }

        void Update()
        {
            Sub();
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && BuildStamp.Dev && kb.f6Key.wasPressedThisFrame && !TestMapsMenu.Open) PanelOpen = !PanelOpen;
            if (PanelOpen && !TestMapsMenu.Open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            if (flashT > 0f) flashT -= Time.deltaTime;
            if (!Running) return;
            float dt = Time.deltaTime; T += dt;
            Feed();
            // a smelter-mode melt is the stall (it fires no Stalled event): watch the meltdown count
            if (GameState.Meltdowns != melts0) { melts0 = GameState.Meltdowns; OnStall(EngineCore.I); }
            // faces: the Hand stand-in cranks a scripted fall back (60 s, then 50% -> 100% over 30 s)
            float crankS = K("fight_push_hand_crank_s", 60f), riseS = Mathf.Max(0.1f, K("fight_push_face_rise_s", 30f)), back = K("fight_push_face_back", 0.5f);
            var faces = new float[4];
            for (int i = 0; i < 4; i++)
            {
                float f = Down[i] ? 0f : 1f;
                if (crankT[i] >= 0f)
                {
                    crankT[i] += dt;
                    if (crankT[i] < crankS) f = 0f;
                    else { float u = (crankT[i] - crankS) / riseS; f = Mathf.Lerp(back, 1f, u); if (u >= 1f) { crankT[i] = -1f; Flash($"Face {FaceNames[i]} is back to full"); } }
                    if (crankT[i] >= crankS && crankT[i] - dt < crankS) { Down[i] = false; Flash($"The Hand cranked face {FaceNames[i]} back: {back * 100f:0}%, rising"); }
                }
                faces[i] = f * Scar[i];
            }
            SiphonsOnFeed = CountSiphonsOnFeed();
            BaseNow = PushMath.Base(Level, faces, SiphonsOnFeed);
            var e = EngineCore.I; bool eng = e && e.Running && !(EngineCore.Continuous && e.MeltCool > 0f); // after a melt: base rate only
            PushMath.Tick(ref Bonus, ref DropT, ref Steps, dt, AtLever());
            OutNow = PushMath.Output(BaseNow, Steps, eng);
            if (!Done)
            {
                Bar += PushMath.FillPerS(OutNow) * dt;
                if (Bar >= 1f) { Bar = 1f; Done = true; DoneAt = T; Flash($"THE BAR IS FULL at {Clock(T)}"); Stop("full"); return; }
                if (T >= K("fight_push_break_s", 720f)) { Flash("THE PUSH BROKE: the bar wasn't full by " + Clock(T)); Stop("broke_time"); return; }
                int downN = 0; for (int i = 0; i < 4; i++) if (faces[i] <= 0f) downN++;
                allDownT = downN == 4 ? allDownT + dt : 0f; // §3: all four faces down for 20 s breaks the push
                if (allDownT >= K("fight_push_break_down_s", 20f)) { Flash("THE PUSH BROKE: all four faces down"); Stop("broke_faces"); return; }
            }
            if (Waves) RunWaves();
            DripSwarf(dt);
        }

        // Siphons (plain gleaners) inside the feed ring around the engine
        static int CountSiphonsOnFeed()
        {
            float r = EngineCore.Half + K("fight_push_feed_m", 6f); int n = 0;
            foreach (var g in Gleaner.All)
            {
                if (!g || g.r == null || g.r.dead) continue; var rr = g.r;
                if (rr.brute || rr.hunter || rr.caller || rr.ranged) continue;
                var p = g.transform.position; if (Mathf.Abs(p.x) < r && Mathf.Abs(p.z) < r) n++;
            }
            return n;
        }

        // ---------------- the waves (§2), as pen spawns round the engine ----------------
        static float Wt(string k, float d) => K("fight_push_" + k, d);
        void RunWaves()
        {
            // the timed entries, in order
            while (true)
            {
                float at; System.Action act; string name;
                switch (waveIx)
                {
                    case 0: at = 0f; name = "1 heat spike"; act = () => { Swarf(0, Wt("w1_swarf", 60f) / 2f); Swarf(1, Wt("w1_swarf", 60f) / 2f); Pen("siphon", (int)Wt("w1_siphons", 8f), 3); }; break;
                    case 1: at = Wt("w2_s", 50f); name = "2 Whistles + Kindlers"; act = () => { Whistle(0); Whistle(1); Swarf(0, Wt("w2_swarf", 80f) / 2f - Brood()); Swarf(1, Wt("w2_swarf", 80f) / 2f - Brood()); Pen("glowplug", (int)Wt("w2_kindlers", 4f), 2); }; break;
                    case 2: at = Wt("w3_s", 100f); name = "3 Knockers + Stokers (W)"; act = () => { Pen("knocker2", (int)Wt("w3_knockers", 2f), 3); Pen("ranged", (int)Wt("w3_stokers", 2f), 3); }; break;
                    case 3: at = Wt("w4_s", 150f); name = "4 swarm, 3 Whistles, Siphons"; act = () => { Whistle(0); Whistle(1); Whistle(3); Swarf(0, Wt("w4_swarf", 120f) / 2f - 1.5f * Brood()); Swarf(1, Wt("w4_swarf", 120f) / 2f - 1.5f * Brood()); Pen("siphon", (int)Wt("w4_siphons", 12f), 3); }; break;
                    case 4: at = Wt("face_fall_s", 180f); name = "F2 a face falls"; act = () => { if (Wt("face_fall_on", 1f) > 0f) FallFace((int)Wt("face_fall_ix", 1f), true); }; break;
                    case 5: at = Wt("w5_s", 200f); name = "5 Old Knocker, Knockers, Stokers"; act = () => { Pen("old", 1, 3); Pen("knocker2", (int)Wt("w5_knockers", 2f), 0); Pen("ranged", (int)Wt("w5_stokers", 3f), 0); }; break;
                    case 6: at = Wt("w6_s", 250f); name = "6 Kindlers at the lever"; act = () => { AtPlayer("glowplug", (int)Wt("w6_kindlers", 6f), Wt("w6_kindler_m", 12f)); Swarf(0, Wt("w6_swarf", 150f) / 2f); Swarf(1, Wt("w6_swarf", 150f) / 2f); }; break;
                    case 7: at = Wt("w_ladle_s", 270f); name = "the Ladle (Titan stand-in)"; act = () => Pen("ladle", 1, 1); break;
                    case 8: at = Wt("w7_s", 300f); name = "7 everything"; act = () => Everything(1f); break;
                    default: at = float.MaxValue; name = ""; act = null; break;
                }
                if (act == null || T < at) break;
                waveIx++; lastWave = name; act(); Flash("WAVE " + name.ToUpperInvariant());
                Telemetry.Log("push_drill_wave", "wave", name, "t", T);
            }
            // overtime: wave 7 again every 40 s, +15% each time
            if (!Done && T >= nextOvertime && T >= PushMath.QuotaS)
            {
                OvertimeN++; nextOvertime = T + Wt("overtime_every_s", 40f);
                float k = Mathf.Pow(1f + Wt("overtime_grow", 0.15f), OvertimeN);
                lastWave = $"overtime {OvertimeN} (x{k:0.00})"; Everything(k); Flash("OVERTIME " + OvertimeN);
                Telemetry.Log("push_drill_wave", "wave", lastWave, "t", T);
            }
        }
        void Everything(float k)
        {
            Swarf(0, Wt("w7_swarf", 60f) * k / 2f); Swarf(1, Wt("w7_swarf", 60f) * k / 2f);
            for (int i = 0; i < Mathf.RoundToInt(Wt("w7_whistles", 4f) * k); i++) Whistle(i % 4 == 2 ? 3 : i % 4);
            Pen("old", Mathf.RoundToInt(Wt("w7_old", 2f) * k), 3); Pen("ranged", Mathf.RoundToInt(Wt("w7_stokers", 4f) * k), 0); Pen("glowplug", Mathf.RoundToInt(Wt("w7_kindlers", 4f) * k), 1);
        }
        static int Brood() => Knobs.GetI("fight_push_whistle_brood", 20);
        public static int Cap => Knobs.GetI("fight_push_swarf_cap", 60);
        void Swarf(int face, float n) { if (n >= 1f) swarfQ.Add((FaceDir[face], Mathf.RoundToInt(n))); }
        // loose Swarf wakes up to the cap; more wake as some die
        void DripSwarf(float dt)
        {
            swarfDrip -= dt; if (swarfDrip > 0f || swarfQ.Count == 0) return; swarfDrip = 0.5f;
            int room = Cap - Swarm.Count; if (room <= 0) return;
            var (dir, n) = swarfQ[0]; int take = Mathf.Min(n, Mathf.Min(room, 10));
            Swarm.SpawnArc(take, Vector3.zero, dir, EngineCore.Half + K("fight_push_spawn_m", 25f), 40f, false);
            if (n - take <= 0) swarfQ.RemoveAt(0); else swarfQ[0] = (dir, n - take);
        }
        void Whistle(int face)
        {
            var at = FaceDir[face] * (EngineCore.Half + K("fight_push_whistle_m", 8f));
            int brood = Mathf.Max(0, Mathf.Min(Brood(), Cap - Swarm.Count));
            var en = Engineer.I; SwarmMaster.Spawn(at, brood, en ? en.transform.position : Vector3.zero);
        }
        static void Pen(string kind, int n, int face)
        {
            float d = EngineCore.Half + K("fight_push_spawn_m", 25f);
            var f = FaceDir[face]; var side = Vector3.Cross(Vector3.up, f);
            for (int i = 0; i < n; i++) Spawn(kind, f * (d + Random.Range(-1.5f, 1.5f)) + side * (i - (n - 1) / 2f) * 1.8f);
        }
        static void AtPlayer(string kind, int n, float r)
        {
            var en = Engineer.I; var c = en ? en.transform.position : Vector3.zero; c.y = 0f;
            for (int i = 0; i < n; i++) { float a = (i / (float)Mathf.Max(1, n)) * Mathf.PI * 2f; Spawn(kind, c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r); }
        }
        public static Gleaner Spawn(string kind, Vector3 at)
        {
            bool v2 = kind == "knocker2" || kind == "old" || kind == "ladle";
            var g = Gleaner.Make(at, 2, v2, false, kind == "glowplug", kind == "caller", kind == "ranged");
            if (v2)
            {
                g.r.MakeV2();
                var en = Engineer.I; var to = (en ? en.transform.position : Vector3.zero) - at; to.y = 0f;
                if (to.sqrMagnitude > 0.01f) g.transform.rotation = g.r.rot = g.r.rootRot = g.r.prevRot = Quaternion.LookRotation(to);
                if (kind == "old") g.r.hp *= K("fight_push_old_hp_mult", 2f);
                if (kind == "ladle") { g.r.hp *= K("fight_push_ladle_hp_mult", 4f); g.transform.localScale *= K("fight_push_ladle_scale", 1.4f); }
            }
            return g;
        }
        // the mixed wave (Lead's brief): swarm, 2 Kindlers, 1 Knocker v2, 1 Whistle, all from the north
        public void MixedWave()
        {
            Swarf(0, K("fight_push_mixed_swarf", 40f)); Pen("glowplug", 2, 0); Pen("knocker2", 1, 0); Whistle(0);
            if (!Running) DripNow();
            Telemetry.Log("push_drill_wave", "wave", "mixed", "t", T);
        }
        void DripNow() { foreach (var (dir, n) in swarfQ) Swarm.SpawnArc(Mathf.Min(n, Mathf.Max(0, Cap - Swarm.Count)), Vector3.zero, dir, EngineCore.Half + K("fight_push_spawn_m", 25f), 40f, false); swarfQ.Clear(); }

        public void FallFace(int f, bool hand)
        {
            if (f < 0 || f > 3) return;
            Down[f] = true; crankT[f] = hand && K("fight_push_hand_on", 1f) > 0f ? 0f : -1f;
            Flash($"FACE {FaceNames[f]} FELL: -25% base" + (crankT[f] >= 0f ? ". The first Hand goes to crank it" : ""));
            Telemetry.Log("push_drill_face", "face", f, "down", true, "hand", crankT[f] >= 0f, "t", T);
        }
        public void ToggleFace(int f)
        {
            if (Down[f] || crankT[f] >= 0f) { Down[f] = false; crankT[f] = -1f; Telemetry.Log("push_drill_face", "face", f, "down", false, "t", T); }
            else FallFace(f, false);
        }

        void Flash(string s) { flash = s; flashT = 4f; }
        public static string Clock(float t) => $"{Mathf.FloorToInt(t / 60f)}:{Mathf.FloorToInt(t % 60f):00}";

        // ---------------- the HUD (stand-in: bars and text) ----------------
        void OnGUI()
        {
            float s = Mathf.Max(1f, Screen.height / 1080f);
            var lab = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(15 * s), alignment = TextAnchor.MiddleCenter };
            if (Running || Done)
            {
                float w = 620 * s, x = (Screen.width - w) / 2f, y = 60 * s;
                GUI.Box(new Rect(x - 8 * s, y - 6 * s, w + 16 * s, 150 * s), "");
                // the Turnover bar
                Fill(new Rect(x, y, w, 22 * s), Bar, new Color(0.95f, 0.7f, 0.25f));
                GUI.Label(new Rect(x, y, w, 22 * s), $"TURNOVER {Bar * 100f:0}%   {Clock(T)}" + (Done ? $"   FULL at {Clock(DoneAt)}" : T > PushMath.QuotaS ? $"   OVERTIME {OvertimeN}" : ""), lab);
                y += 28 * s;
                // the rate needle: output vs the needed rate (mark at 100%), scale 0-150%
                var nr = new Rect(x, y, w, 18 * s); GUI.Box(nr, "");
                float u = Mathf.Clamp01(OutNow / 1.5f), mark = 1f / 1.5f;
                Fill(new Rect(nr.x, nr.y, nr.width * u, nr.height), 1f, OutNow >= 1f ? new Color(0.3f, 0.85f, 0.35f) : new Color(1f, 0.65f, 0.15f));
                Fill(new Rect(nr.x + nr.width * mark - 1.5f * s, nr.y - 3 * s, 3 * s, nr.height + 6 * s), 1f, Color.white);
                GUI.Label(nr, $"rate {OutNow * 100f:0}%  (base {BaseNow * 100f:0}% x{PushMath.Mult(Steps):0.0} step {Steps}/{PushMath.StepsMax})", lab);
                y += 24 * s;
                // the bonus timer (stand-in for the ring round the lever icon)
                float full = PushMath.BonusFull(T);
                var bc = Bonus <= 0f ? new Color(0.6f, 0.2f, 0.2f) : Bonus < 10f ? new Color(1f, 0.35f, 0.25f) : new Color(0.35f, 0.75f, 1f);
                Fill(new Rect(x, y, w, 16 * s), Bonus / full, bc);
                bool at = AtLever();
                GUI.Label(new Rect(x, y, w, 16 * s), Bonus > 0f ? $"BONUS {Bonus:0} s" + (at ? "  (at the lever: held)" : "  draining") : Steps > 0 ? $"BONUS EMPTY: -1 step in {PushMath.DropS - DropT:0.0} s" : "BONUS EMPTY: rev a shift to fill it", lab);
                y += 22 * s;
                var faces = "";
                for (int i = 0; i < 4; i++) faces += FaceNames[i] + (Down[i] ? " DOWN" + (crankT[i] >= 0f ? $"(Hand {Mathf.Max(0f, K("fight_push_hand_crank_s", 60f) - crankT[i]):0}s)" : "") : crankT[i] >= 0f ? " rising" : "") + (Scar[i] < 1f ? $" scar{(1f - Scar[i]) * 100f:0}%" : "") + "   ";
                GUI.Label(new Rect(x, y, w, 20 * s), $"factory {Level * 100f:0}%   faces: {faces}  Siphons on the feed {SiphonsOnFeed}   stalls {Stalls}", new GUIStyle(lab) { fontSize = Mathf.RoundToInt(13 * s) });
                y += 20 * s;
                GUI.Label(new Rect(x, y, w, 20 * s), $"last wave: {lastWave}   Swarf {Swarm.Count} (+{QueueN()} waiting)   raiders {Gleaner.All.Count}   best step {MaxStepsHeld}", new GUIStyle(lab) { fontSize = Mathf.RoundToInt(13 * s) });
            }
            if (flashT > 0f)
                GUI.Label(new Rect(0, 215 * s, Screen.width, 30 * s), flash, new GUIStyle(lab) { fontSize = Mathf.RoundToInt(22 * s), fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.85f, 0.5f) } });
            if (!PanelOpen) { if (!Running) GUI.Label(new Rect(Screen.width - 330 * s, Screen.height - 176 * s, 320 * s, 22 * s), "F6 = Push drill", new GUIStyle(lab) { alignment = TextAnchor.MiddleLeft }); return; }
            Panel(s);
        }
        int QueueN() { int n = 0; foreach (var q in swarfQ) n += q.n; return n; }
        static void Fill(Rect r, float u, Color c)
        {
            var old = GUI.color; GUI.color = c; GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(u), r.height), Texture2D.whiteTexture); GUI.color = old;
        }
        void Panel(float s)
        {
            var btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(14 * s) };
            var head = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(16 * s), fontStyle = FontStyle.Bold };
            var small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(13 * s), wordWrap = true };
            var tog = new GUIStyle(GUI.skin.toggle) { fontSize = Mathf.RoundToInt(14 * s) };
            float w = 340 * s, x = Screen.width - w - 10 * s, y = 230 * s, bh = 28 * s;
            GUI.Box(new Rect(x, y, w, 330 * s), ""); GUI.Box(new Rect(x, y, w, 330 * s), "");
            x += 10 * s; w -= 20 * s; y += 6 * s;
            GUI.Label(new Rect(x, y, w, 22 * s), "Push drill   (F6 closes)", head); y += 26 * s;
            GUI.Label(new Rect(x, y, w, 36 * s), "Start at the S lever. Ignite, rev into the red, then go and fight. Factory level:", small); y += 38 * s;
            float bw = (w - 8 * s) / 3f, def = K("fight_push_base", 0.85f);
            foreach (var (lv, i) in new[] { (0.60f, 0), (0.85f, 1), (1.00f, 2) })
                if (GUI.Button(new Rect(x + i * (bw + 4 * s), y, bw, bh), (Mathf.Approximately(lv, def) ? "> " : "") + $"Start {lv * 100f:0}%", btn)) { Begin(lv); PanelOpen = false; }
            y += bh + 4 * s;
            if (GUI.Button(new Rect(x, y, w / 2f - 2 * s, bh), Running ? "Stop" : "(stopped)", btn)) { Stop("button"); FightGym.ClearPen(); swarfQ.Clear(); }
            Waves = GUI.Toggle(new Rect(x + w / 2f + 6 * s, y + 3 * s, w / 2f, 22 * s), Waves, " Waves (§2 script)", tog);
            y += bh + 6 * s;
            GUI.Label(new Rect(x, y, w, 20 * s), "Fallen face switch (-25% each):", small); y += 22 * s;
            float fw = (w - 12 * s) / 4f;
            for (int i = 0; i < 4; i++) if (GUI.Button(new Rect(x + i * (fw + 4 * s), y, fw, bh), FaceNames[i] + (Down[i] ? " DOWN" : " up"), btn)) ToggleFace(i);
            y += bh + 6 * s;
            if (GUI.Button(new Rect(x, y, w, bh), "Mixed wave: swarm, 2 Kindlers, Knocker v2, Whistle (N)", new GUIStyle(btn) { fontSize = Mathf.RoundToInt(12 * s) })) MixedWave();
            y += bh + 6 * s;
            GUI.Label(new Rect(x, y, w, 60 * s), Running ? $"step {Steps}  x{PushMath.Mult(Steps):0.0}   bonus {Bonus:0} s   at lever {AtLever()}\nengine {(EngineCore.I ? EngineCore.I.State.ToString() : "-")}  in red {(EngineCore.I && EngineCore.I.InRed)}" : Done ? $"Last push: FULL at {Clock(DoneAt)}, stalls {Stalls}, best step {MaxStepsHeld}, overtime {OvertimeN}" : "Not running.", small);
        }
    }
}
