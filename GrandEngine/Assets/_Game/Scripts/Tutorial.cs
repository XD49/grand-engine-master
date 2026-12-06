using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The tutorial (LOCKED sys-tutorial: 15 lessons with the objective line). Build order: reports/Systems - Tutorial build order (for the Coder).md.
    //   F1 tutorial_on      0 = today's game exactly (the bot turns it off at its start: Tutorial.Off).
    //   F2 objective line   steps from Resources/Data/tutorial.csv (step, text, counter, goal, also); one opens when the one before is done.
    //   F3 hints            Resources/Data/hints.csv (id, trigger, text, skip_if): each shows once, one at a time, hint_show_s.
    //   F4 research by doing  six counters unlock: ship -> hand mining, mine 20 -> drill, carry 30 -> belt, belt 20 -> inserter,
    //                       combo -> research desk (lab), kill 10 -> wall.
    //   F5 the quickbar shows unlocked items only, with an unlock_glow_s glow when one appears.
    //   F6 the rigged start: a spilled pile of start_coal_pile coal + start_ore_pile iron at the engine; everything else locked but the hand.
    // Counters come from Telemetry.Log (Tutorial.Tele) plus a few direct calls (Ev) where the game logs nothing.
    public static partial class Tutorial
    {
        public static bool Active;                  // this world runs the tutorial
        public static bool CanMine => !Active || mineOk;
        static bool mineOk;
        public static readonly float[] Glow = new float[GameState.Kinds]; // Time.time of the unlock, for the quickbar glow
        static readonly Dictionary<string, int> count = new Dictionary<string, int>();
        public static int N(string k) => count.TryGetValue(k, out var v) ? v : 0;
        // c4-d3 review item 5: hand_in counts each hand-fed item once. A take-back owes one only if a hand-counted item of that ore
        // is in the engine, so taking back belt-fed ore and hand-feeding it counts (the old rule used the engine's credit debt and
        // a hand-feed step could look stuck). Host side, reset in Begin.
        static readonly int[] handBank = new int[Ore.All.Length], handOwed = new int[Ore.All.Length];
        public static bool HandIn(OreType t) // true = counted as a hand_in
        {
            int i = (int)t;
            if (handOwed[i] > 0) { handOwed[i]--; handBank[i]++; return false; }
            handBank[i]++; Ev("hand_in", t.ToString()); return true;
        }
        public static void ResetHand() { System.Array.Clear(handBank, 0, handBank.Length); System.Array.Clear(handOwed, 0, handOwed.Length); }
        public static void TookBack(OreType t)
        {
            int i = (int)t;
            if (handBank[i] > 0) { handBank[i]--; handOwed[i]++; }
        }

        public class Step { public int id; public string tag, text, counter, also; public int goal; } // tag = the csv id ("6b"); id = its number (6b -> 6, so step rules for 6 hold in 6b)
        static List<Step> steps;
        public static int Cur;                      // index into steps; == steps.Count when the line is done
        static int baseN, baseAlso;
        public static bool LineDone => steps == null || Cur >= steps.Count;
        // the line is on its load / ignite steps (2-3): it already tells the player to light the engine
        public static bool OnIgniteStep => Active && !LineDone && (steps[Cur].id == 2 || steps[Cur].id == 3);
        public static string Line;                  // the objective line now ("" = none)

        // the raid part (steps 13-15): shown over the line, driven by the fight
        static bool raidShown, raidLive, raidDone, lostBuilding, rebuildOpen;

        // hints
        public class HintRow { public string id, trigger, text, skip; }
        static Dictionary<string, HintRow> hints;
        static readonly HashSet<string> shown = new HashSet<string>();
        static readonly Queue<HintRow> queue = new Queue<HintRow>();
        public static string HintNow = ""; static float hintLeft;

        public static Spill Pile; static float lastPickup;
        // LD Playtest A yard check v01: off the bar shelf's apron (step 5 sends the player there); was (2.5, face - 2.5) = (2.5, -26)
        public static Vector3 PilePos => new Vector3(7f, 0, -EngineCore.Half - 3.5f); // (7, -27) at today's engine

        static float Kn(string k, float d) => Knobs.Get(k, d);
        static int KnI(string k, int d) => Knobs.GetI(k, d);

        // ---------------- start / stop ----------------
        public static void Begin(Transform world)
        {
            count.Clear(); shown.Clear(); queue.Clear(); HintNow = ""; hintLeft = 0; ColdReset(); // + the COLD steps (TutorialCold)
            ResetHand();
            for (int i = 0; i < Glow.Length; i++) Glow[i] = -99f;
            Cur = 0; baseN = baseAlso = 0; raidShown = raidLive = raidDone = lostBuilding = rebuildOpen = false;
            Active = KnI("tutorial_on", 1) == 1;
            Load();
            if (!Active) { Line = ""; return; }
            mineOk = false;
            // everything locked but the hand (the chest stays as today until Systems says otherwise)
            foreach (var k in new[] { BKind.Belt, BKind.Inserter, BKind.Drill, BKind.Wall, BKind.Lab }) Tech.Unlocked[(int)k] = false;
            GameState.Stock[(int)BKind.Belt] = 0; // the starting belts come with the belt unlock
            var pile = new List<OreType>();
            for (int i = 0; i < KnI("start_coal_pile", 12); i++) pile.Add(OreType.Coal);
            for (int i = 0; i < KnI("start_ore_pile", 6); i++) pile.Add(OreType.Iron);
            Pile = Spill.MakeMixed(PilePos, pile);
            lastPickup = Time.time;
            new GameObject("Tutorial").AddComponent<TutorialHud>().transform.SetParent(world, false);
            Open();
            Telemetry.Log("tutorial_start", "steps", steps.Count);
        }

        // The bot and the old start: today's game (today's unlocks, no pile, no line, no hints).
        public static void Off()
        {
            if (!Active) return;
            Active = false; Line = ""; HintNow = ""; HintId = ""; queue.Clear(); mineOk = true;
            foreach (var k in new[] { BKind.Belt, BKind.Inserter, BKind.Drill, BKind.Wall, BKind.Lab }) Tech.Unlocked[(int)k] = true; // phase 2: the lab is open from the start
            if (Layout.OreOn && GameState.Stock[(int)BKind.Belt] == 0) GameState.Stock[(int)BKind.Belt] += Mathf.RoundToInt(Layout.P("start_belts"));
            if (Pile) Object.Destroy(Pile.gameObject);
            Pile = null;
        }

        // M1-11 (Lead call 12-06): step 1's goal is the pile ("pile" in tutorial.csv), so moving the pile knobs can't dead-end it
        public static int PileSize => Mathf.Max(1, KnI("start_coal_pile", 12) + KnI("start_ore_pile", 6));
        public static List<Step> Steps { get { if (steps == null) Load(); return steps; } } // for the tests
        static void Load()
        {
            steps = new List<Step>();
            var ta = Resources.Load<TextAsset>("Data/tutorial");
            if (ta != null)
            {
                var rows = Pacing.Csv(ta.text);
                for (int i = 1; i < rows.Count; i++)
                {
                    var r = rows[i]; if (r.Length < 4 || !int.TryParse(r[0].Trim().TrimEnd('a', 'b', 'c', 'd'), out int id)) continue; // audit A7: "6b" goes after 6
                    int goal; if (r[3].Trim() == "pile") goal = PileSize; else int.TryParse(r[3].Trim(), out goal);
                    steps.Add(new Step { id = id, tag = r[0].Trim(), text = r[1].Trim(), counter = r[2].Trim(), goal = Mathf.Max(1, goal), also = r.Length > 4 ? r[4].Trim() : "" });
                }
            }
            hints = new Dictionary<string, HintRow>();
            var th = Resources.Load<TextAsset>("Data/hints");
            if (th != null)
            {
                var rows = Pacing.Csv(th.text);
                for (int i = 1; i < rows.Count; i++)
                {
                    var r = rows[i]; if (r.Length < 3) continue;
                    hints[r[0].Trim()] = new HintRow { id = r[0].Trim(), trigger = r[1].Trim(), text = r[2].Trim(), skip = r.Length > 3 ? r[3].Trim() : "" };
                }
            }
        }

        // ---------------- counters ----------------
        // From Telemetry.Log: the event name, plus "name:arg" for the first kind/result/item field.
        public static void Tele(string ev, object[] kv)
        {
            if (!Active) return;
            if (ev.StartsWith("tut") || ev.StartsWith("hint")) return; // tutorial_* and tut_cold_* // our own lines: counting them recursed forever (Check -> Log -> Tele -> Check)
            string arg = null;
            if (kv != null && kv.Length > 1 && kv[0] is string k0 && (k0 == "kind" || k0 == "result" || k0 == "item")) arg = kv[1]?.ToString();
            if ((ev == "ship" || ev == "flameout") && kv != null)
                for (int i = 0; i + 1 < kv.Length; i += 2)
                    if ((kv[i] as string) == "ores" && kv[i + 1] is int o) Ship(o);
            if (ev == "hunter_pounce" && kv != null && kv.Length > 1 && kv[1] is bool hit && hit) Ev("pounce_hit");
            Ev(ev, arg);
        }

        public static void Ev(string ev, string arg = null)
        {
            if (!Active) return;
            Bump(ev); if (arg != null) Bump(ev + ":" + arg);
            if (ev == "pickup") lastPickup = Time.time;
            OnEvent(ev, arg);
            Check();
        }
        static void Bump(string k) => count[k] = N(k) + 1;

        // A ship counts as a combo when its burn held combo_min_types kinds of raw ore (coal not counted; 2 = e.g. iron + copper).
        static int shipsNoCombo;
        static void Ship(int kinds)
        {
            if (kinds >= KnI("combo_min_types", 2)) { Bump("combo"); shipsNoCombo = 0; }
            else shipsNoCombo++;
        }

        // ---------------- the steps ----------------
        static int Progress(Step s) => s.counter == "" ? 0 : N(s.counter) - baseN;
        // audit A2: the engine was ever lit (a crank start logs jump_start, never ignite)
        static bool WasLit => N("ignite") + N("jump_start") > 0 || EngineCore.I && EngineCore.I.EverLit;
        public static int StepId => LineDone ? -1 : steps[Cur].id; // for the tests
        public static string StepTag => LineDone ? "" : steps[Cur].tag;
        // for the tests: the line from step 1 with no world (no pile, no unlock changes)
        public static void LineForTest(bool on)
        {
            count.Clear(); shown.Clear(); queue.Clear(); HintNow = ""; HintId = ""; hintLeft = 0f; ColdReset(); ResetHand();
            raidShown = raidLive = raidDone = lostBuilding = rebuildOpen = false;
            Active = on; mineOk = false; if (!on) { Line = ""; return; }
            Load(); Cur = 0; baseN = baseAlso = 0; Text();
        }
        static void Open()
        {
            if (LineDone) { Line = ""; return; }
            var s = steps[Cur];
            baseN = s.counter == "" ? 0 : N(s.counter);
            baseAlso = s.also == "" ? 0 : N(s.also);
            // step 1 counts the pickups from the very start
            if (Cur == 0) baseN = 0;
            Telemetry.Log("tutorial_step", "step", s.id, "tag", s.tag);
            Text();
        }
        static void Text()
        {
            if (LineDone) { Line = ""; return; }
            var s = steps[Cur];
            string text = s.text; int bar = text.IndexOf('|'); // "mouths text|Z2 trays text"
            if (bar >= 0) text = Layout.TraysOn ? text.Substring(bar + 1) : text.Substring(0, bar);
            Line = text.Replace("{n}", Mathf.Min(s.goal, Progress(s)).ToString()).Replace("{goal}", s.goal.ToString());
        }
        static bool checking;
        static void Check()
        {
            if (checking) return; // re-entry guard: Check logs, and logging feeds Ev
            checking = true;
            try { CheckNow(); } finally { checking = false; }
        }
        static void CheckNow()
        {
            Unlocks();
            int guard = 0;
            while (!LineDone && guard++ < 20)
            {
                var s = steps[Cur];
                bool done = Progress(s) >= s.goal || s.also != "" && N(s.also) > baseAlso;
                if ((s.counter == "ignite" || s.also == "ignite") && WasLit) done = true; // audit A2: lit before its step opened (step 1) -> the ignite steps pass
                if (!done) break;
                Telemetry.Log("tutorial_done", "step", s.id, "tag", s.tag);
                // finished by its "also" event (step 2 by an ignite): if the next step counts that same event, it counts this one too
                string carried = Progress(s) < s.goal && s.also != "" ? s.also : null; int alsoSince = carried != null ? N(carried) - baseAlso : 0;
                Cur++; Open();
                if (carried != null && !LineDone && steps[Cur].counter == carried) { baseN -= alsoSince; Text(); }
            }
            Text();
        }

        // ---------------- research by doing ----------------
        static void Unlocks()
        {
            // the first burn opens hand mining, whether it shipped or flamed out (playtest 2026-12-02: a flame-out never counted,
            // so "Mine coal" opened with mining still locked). A step that asks for mining always opens it too.
            bool mineStep = !LineDone && steps[Cur].counter.StartsWith("mined");
            if (!mineOk && (N("ship") + N("flameout") + N("smelt_cold") >= KnI("unlock_ship_n", 1) || mineStep)) // audit A5: a stall (smelt_cold) opens it too { mineOk = true; Telemetry.Log("tutorial_unlock", "what", "hand mining"); }
            Give(BKind.Drill, N("mined") >= KnI("unlock_mine_n", 20));
            Give(BKind.Belt, N("hand_in") >= KnI("unlock_carry_n", 30));
            Give(BKind.Inserter, N("place:Belt") >= KnI("unlock_belt_n", 20));
            Give(BKind.Lab, N("combo") >= KnI("unlock_combo_n", 1));
            Give(BKind.Wall, N("gleaner_kill") >= KnI("unlock_kill_n", 10));
        }
        // B1: how the tutorial unlocks a building, with the count so far (null = the tutorial doesn't give it, or it's open).
        // Same counters and knobs as Unlocks() above.
        public static string HowToUnlock(BKind k)
        {
            if (!Active || Tech.Unlocked[(int)k]) return null;
            switch (k)
            {
                case BKind.Drill: { int g = KnI("unlock_mine_n", 20); return mineOk ? $"mine {g} ore by hand ({Mathf.Min(N("mined"), g)}/{g})" : $"ship your first burn, then mine {g} ore by hand"; }
                case BKind.Belt: { int g = KnI("unlock_carry_n", 30); return $"hand {g} ore in to the engine ({Mathf.Min(N("hand_in"), g)}/{g})"; }
                case BKind.Inserter: { int g = KnI("unlock_belt_n", 20); return $"place {g} belts ({Mathf.Min(N("place:Belt"), g)}/{g})"; }
                case BKind.Lab: return "feed two kinds of ore to the engine together";
                case BKind.Wall: { int g = KnI("unlock_kill_n", 10); return $"kill {g} raiders ({Mathf.Min(N("gleaner_kill"), g)}/{g})"; }
            }
            return null;
        }

        static void Give(BKind k, bool now)
        {
            if (!now || Tech.Unlocked[(int)k]) return;
            Tech.Unlocked[(int)k] = true; Glow[(int)k] = Time.time;
            if (k == BKind.Belt) GameState.Stock[(int)BKind.Belt] += KnI("start_belts", Layout.OreOn ? Mathf.RoundToInt(Layout.P("start_belts")) : 24);
            Unlocked++;
            Telemetry.Log("tutorial_unlock", "what", k.ToString());
        }

        // ---------------- hints ----------------
        public static void Hint(string id)
        {
            if (!Active || shown.Contains(id) || hints == null || !hints.TryGetValue(id, out var h)) return;
            shown.Add(id);
            if (Skip(h.skip)) { Telemetry.Log("hint_skipped", "id", id); return; }
            if (h.text == "") { Telemetry.Log("hint", "id", id); return; } // a no-text hint (a glint): the code shows it
            queue.Enqueue(h);
        }
        public static bool Shown(string id) => shown.Contains(id);
        // skip_if forms: "" never; "step>N" (the line is past step N); "unlocked:Kind"; "count:event>=N"
        static bool Skip(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            if (s.StartsWith("step>") && int.TryParse(s.Substring(5), out int n)) return LineDone || steps[Cur].id > n;
            if (s.StartsWith("unlocked:") && System.Enum.TryParse<BKind>(s.Substring(9), out var k)) return Tech.Unlocked[(int)k];
            if (s.StartsWith("count:"))
            {
                var p = s.Substring(6).Split(new[] { ">=" }, System.StringSplitOptions.None);
                if (p.Length == 2 && int.TryParse(p[1], out int m)) return N(p[0]) >= m;
            }
            return false;
        }

        static void OnEvent(string ev, string arg)
        {
            int step = LineDone ? 99 : steps[Cur].id;
            if (ev == "shift" && arg == "SHORT SHIFT" && step == 4 && N("shift:SHORT SHIFT") >= 2) Hint("band");
            ColdEvent(ev); // the COLD steps C1-C4 (TutorialCold). The old "half speed" cold hint is retired (Systems COLD step v01)
            if (ev == "pounce_hit") Hint("dash");
            if (ev == "mine_strike" && arg == "offbeat" && step == 6 && N("mine_strike:offbeat") >= 3) Hint("twin");
            if (ev == "meltdown") Hint("meltdown");
            if (ev == "wave_breach_tile") Hint("wall");
            if (ev == "building_destroyed" && arg == "Wall") Hint("wall");
            if (ev == "charge_found") Hint("sockets");
            if (ev == "raid") { raidLive = true; }
            if (ev == "building_destroyed" && raidLive) lostBuilding = true;
            if (ev == "raid_end")
            {
                raidLive = false;
                if (raidShown && !raidDone) { raidDone = true; rebuildOpen = lostBuilding && Ruin.All.Count > 0; }
            }
            if (ev == "rebuild") rebuildOpen = rebuildOpen && Ruin.All.Count > 0;
        }

        // ---------------- every sim step (Sim.Step) ----------------
        // recode part 2: what moves the line and unlocks buildings runs here, host-side, not in TutorialHud.Update
        public static void SimTick()
        {
            if (!Active || LineDone) return;
            var e = EngineCore.I;
            // step 2: loaded enough to ignite, with ore in it
            if (steps[Cur].id == 2 && e != null && e.Count >= KnI("ignite_min_load", 8) && (KnI("ignite_needs_ore", 1) == 0 || e.ForgeIn > 0)) Ev("fill");
        }
        public static int Unlocked; // how many buildings the tutorial gave; TutorialHud plays the klink when it grows

        // ---------------- every frame (TutorialHud.Update) ----------------
        static float slow, noFire, coalOnly; static int sidesSeen = -1;
        public static void Tick(float dt)
        {
            if (!Active) return;
            var e = EngineCore.I; var en = Engineer.I;
            int step = LineDone ? 99 : steps[Cur].id;
            // hint: coal only in the engine
            if (step == 2 && e != null && e.Count >= 3 && e.ForgeIn == 0) { coalOnly += dt; if (coalOnly > 4f) Hint("add_ore"); } else coalOnly = 0;
            // step 13: the line shows when the first raider group reaches a drill
            if (!raidShown && raidLive && (slow -= dt) <= 0f)
            {
                slow = 0.4f;
                foreach (var g in Gleaner.All)
                {
                    if (!g || !g.raider || g.hunter) continue;
                    foreach (var b in Grid.all) if (b is Drill d && (Views.PosOf(d) - g.transform.position).sqrMagnitude < 36f) { raidShown = true; Telemetry.Log("tutorial_step", "step", 13); break; }
                    if (raidShown) break;
                }
            }
            // hint: 5 s of no fire while they steal
            if (raidShown && raidLive && Fight.On)
            {
                var m = UnityEngine.InputSystem.Mouse.current;
                if (m != null && m.leftButton.isPressed) noFire = 0f; else { noFire += dt; if (noFire > 5f) Hint("shoot"); }
            }
            // Part 2: a new side opens; the first Knocker seen
            if (sidesSeen < 0) sidesSeen = Fight.OpenCount;
            if (Fight.OpenCount > sidesSeen) { sidesSeen = Fight.OpenCount; Hint("new_side"); }
            if (en != null && !Shown("knocker"))
                foreach (var g in Gleaner.All) if (g && g.brute && (g.transform.position - en.transform.position).sqrMagnitude < 900f) { Hint("knocker"); break; }
            // hints on screen: one at a time
            ColdTick(dt);
            HintClock(dt); // TutorialCold: one at a time; the pill hints wait for titles and raiders and hold until done
            // the pile glints when nobody has touched it for 20 s
            if (step == 1 && Pile && Time.time - lastPickup > 20f) Hint("pile");
            Text();
        }
        public static bool PileGlint => Active && Pile && Shown("pile") && !LineDone && steps[Cur].id == 1;

        // What the objective line shows now: the raid lines (13, 15) sit over the tutorial line.
        public static string Shown13 => raidShown && raidLive ? "They're taking your ore. Stop them." : rebuildOpen ? "Rebuild from the outline" : "";
    }

    public class TutorialHud : MonoBehaviour
    {
        Light glint;
        int heard = -1;
        void Update()
        {
            Tutorial.Tick(Time.deltaTime);
            if (heard < 0 || Tutorial.Unlocked < heard) heard = Tutorial.Unlocked;
            if (Tutorial.Unlocked > heard) { heard = Tutorial.Unlocked; Sfx.Klink(1.4f, false); } // the unlock sound (view side)
            if (Tutorial.PileGlint)
            {
                if (!glint) { glint = new GameObject("PileGlint").AddComponent<Light>(); glint.type = LightType.Point; glint.color = new Color(1f, 0.85f, 0.5f); glint.range = 5f; }
                glint.transform.position = Tutorial.Pile.transform.position + Vector3.up * 1.2f;
                glint.intensity = 6f * (0.5f + 0.5f * Mathf.Sin(Time.time * 6f));
            }
            else if (glint) Destroy(glint.gameObject);
        }
        void OnDestroy() { if (glint) Destroy(glint.gameObject); }

        // HUD v1: the objective line and the hint are drawn by Hud (top left); this old draw is off
        void OnGUI()
        {
            if (!Tutorial.Active || Hud.V1) return;
            float s = Screen.height / 1080f;
            string raid = Tutorial.Shown13;
            string line = raid != "" ? raid : Tutorial.Line;
            if (!string.IsNullOrEmpty(line))
            {
                var st = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24 * s), fontStyle = FontStyle.Bold, wordWrap = true };
                st.normal.textColor = new Color(1f, 0.86f, 0.5f);
                float w = 560 * s, h = st.CalcHeight(new GUIContent(line), w - 24 * s) + 12 * s; // grows to fit: the step text never clips
                var r = new Rect(12 * s, 266 * s, w, h);
                GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(new Rect(r.x + 12 * s, r.y + 6 * s, r.width - 24 * s, r.height - 12 * s), line, st);
            }
            if (!string.IsNullOrEmpty(Tutorial.HintNow))
            {
                var st = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(26 * s), alignment = TextAnchor.MiddleCenter, wordWrap = true };
                st.normal.textColor = Color.white;
                var r = new Rect(Screen.width * 0.5f - 360 * s, Screen.height * 0.24f, 720 * s, 56 * s);
                GUI.color = new Color(0f, 0f, 0f, 0.65f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                GUI.Label(r, Tutorial.HintNow, st);
            }
        }
    }
}
