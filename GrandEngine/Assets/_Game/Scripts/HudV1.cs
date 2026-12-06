using UnityEngine;

namespace GrandEngine
{
    // HUD v1 (ui-hud-v1 = A, four corners; UI Designer build spec 2026-12-02). Values are 1080p pixels times s.
    // Corners: objective (top left), engine gauge + trays plate (top right), carry/power (bottom left), craft queue (bottom right).
    // Bottom centre: the prompt band (918-958) and the hotbar on the bottom edge (slot tops at H - 76 s). F12 = the debug block.
    public partial class Hud
    {
        // Style Guide palette
        static readonly Color CBrass = Hex(0xD8A24A), CBone = Hex(0xE6DDC8), CHaze = Hex(0x3A3F46), CSteelLo = Hex(0x4C4F57),
            CSteelHi = Hex(0x8E9199), CHeat = Hex(0xFFD98A), CCold = Hex(0x9CC8F0), CDanger = Hex(0xE8553C), CEmber = Hex(0xFF7A26),
            CTopBlue = Hex(0x6FA8DC), CDebug = Hex(0x9FE8A0);
        // lean HUD ring (UI spec 12-06; CAccent #F2B226 lives in HudWindows): normal yellow, bonus red, cold ice blue with a white frost rim; starving low amber
        static readonly Color CRingText = Hex(0xF0C878), CRingBonus = Hex(0xDC3C2D), CRingIce = Hex(0x78B4EB),
            CRingFrost = Hex(0xF0F6FF), CStarveLow = Hex(0xF29A26);
        // 0 normal (lit), 1 bonus phase (red first), 2 cold (ice), 3 frozen (the warm ring at zero, or integrity 0: the same dark path).
        // Priority bonus > frozen > cold > normal (Lean HUD build sheet v01).
        public static int RingState(EngineCore e)
        {
            if (HudShot.On && HudShot.Ring >= 0) return HudShot.Ring; // HUD shots: the forced ring
            if (e == null) return 2;
            if (e.Running && EngineCore.Continuous && e.Stage == SmeltStage.Bonus) return 1;
            if (Power.Frozen || (Power.Dark && e.EverLit)) return 3;
            if (!e.Running && (!e.EverLit || e.Cold || e.NeedsCrank || e.ColdIn <= 0f || e.ColdIn >= 999f)) return 2;
            return 0;
        }
        // the hot time on the ring (-1 = no clock, show "LIT") and the arc fraction (-1 = none)
        public static void RingTime(EngineCore e, out float left, out float arc)
        {
            left = -1f; arc = -1f;
            if (e.Running && EngineCore.Continuous) { left = e.StageLeft; arc = e.StageLen > 0f ? Mathf.Clamp01(e.StageLeft / e.StageLen) : 1f; }
            else if (e.Running) arc = 1f;
            else { left = e.ColdIn; arc = Mathf.Clamp01(e.ColdIn / Mathf.Max(1f, EngineCore.OnTime)); }
        }
        // the starving icon: 0 none, 1 low (amber), 2 out (red); coal = the fuel (else the ore)
        public static int Starving(EngineCore e, out bool coal)
        {
            coal = true;
            if (HudShot.On && HudShot.Starve >= 0) { coal = HudShot.StarveCoal; return HudShot.Starve; } // HUD shots
            if (e == null || !e.Running) return 0;
            if (e.Count == 0) return 2;
            bool ore = GameState.Hopper > 0;
            if (ore && e.ForgeIn == 0) { coal = false; return 2; }
            if (e.StarveIn < Knobs.Get("hud_coal_low_s", 30f)) return 1;
            if (ore && e.ForgeIn < GameState.Hopper * Knobs.Get("hud_ore_low", 0.25f)) { coal = false; return 1; }
            return 0;
        }
        static Color Hex(int h, float a = 1f) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f, a);
        static Color A(Color c, float a) { c.a = a; return c; }

        public static readonly bool V1 = true;
        public static bool DebugOn; // (not "Debug": that would hide UnityEngine.Debug in the Hud partials) F12: the old numbers (integrity, field, value, milestones, floor, Noise, XP)
        float pickT = -9f; int pickKind = -1; // the hotbar item name, 1.5 s after a pick
        float statusT; string statusText = ""; float coldPromptT;
        public const string ColdPrompt = "Load the trays, then light the engine at the lever";
        float hotbarK = 1f; // the hotbar slides down and fades in fight and burn
        // 12-06 UI bug fix: hidden in a fight or at the lever, not just because the smelter is lit
        public static bool HotbarHidden => (EngineCore.I && EngineCore.I.AtLever) || Fight.On;
        string oneHint = ""; float oneHintT;
        static bool warnedSeal; bool wasFight;
        static Texture2D starTex;
        static Font mono; static Font Mono => mono ? mono : (mono = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New" }, 14));

        void V1Update(float dt)
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && BuildStamp.Dev && kb.f12Key.wasPressedThisFrame) DebugOn = !DebugOn; // Build A: -dev only
            var b = Builder.I;
            if (b && b.on) Quick.HeldItem = Item.None; // C4 P2: one thing in hand (a building, or an item)
            int inHand = Quick.InHand;
            if (inHand != pickKind) { pickKind = inHand; pickT = Time.unscaledTime; }
            Quick.TickHeld();
            if (b && b.Status != "") { statusT = 1.5f; statusText = b.Status; } else statusT -= dt;
            if (b && Time.unscaledTime - Builder.RefusedAt < dt + 0.01f) { statusT = 1.5f; statusText = Builder.ColdSays; } // a refused click restarts the 1.5 s
            // ui-too-cold: the first cold refusal before the first fire puts the two steps in the prompt band for 4 s, once a world
            coldPromptT -= dt;
            if (b && b.on && !Builder.FirstColdHint && b.Status == Builder.ColdFirstSays && !Tutorial.OnIgniteStep)
            { Builder.FirstColdHint = true; coldPromptT = 4f; Telemetry.Log("hint", "id", "too_cold_first"); }
            if (EngineCore.I && EngineCore.I.EverLit) coldPromptT = 0f;
            var e = EngineCore.I;
            hotbarK = Mathf.MoveTowards(hotbarK, HotbarHidden ? 0f : 1f, dt / (e.AtLever ? 0.35f : 0.25f));
            oneHintT -= dt;
            var en0 = Engineer.I;
            // HUD shots check #1, Lead call: the key row once, 8 s, at the start of a new world (no save yet: each world is new); never in a raid.
            // The pause screen keeps the full key list.
            if (!keysShown && en0) { keysShown = true; oneHint = KeyRow; oneHintT = 8f; }
            if ((Fight.On || HudShot.On) && oneHint == KeyRow) oneHintT = 0f; // + not in the HUD shots
            wasFight = Fight.On;
            var en = Engineer.I;
            if (!warnedSeal && en && en.Hint.StartsWith("Hold E: Pry open")) { warnedSeal = true; ShowHint("If you go down while the seal is open, it fails."); }
            AltUpdate(dt);
            TutLinesUpdate(dt); // tutorial lines: a COLD step title takes the flash slot first
            FrozenFlashUpdate(); // lean HUD: "ENGINE FROZEN" once when the freeze starts
            if (en) CarryUpdate(en, Power.Blackout > 0, dt);
            // the old "half speed" cold hint is retired (Systems COLD step v01): the ice ring and the frost edge show the cost
        }

        // L4 hint under the objective: 1.5 s + 0.3 s per word, at least 3 s
        public static float HintTime(string t) => string.IsNullOrEmpty(t) ? 0f : Mathf.Max(3f, 1.5f + 0.3f * t.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length);
        void ShowHint(string t) { oneHint = t; oneHintT = HintTime(t); }
        const string KeyRow = "WASD move   SHIFT run   LEFT fire   RIGHT aim   H holster   B build view"; bool keysShown;

        // a plate: haze 88%, 2 px steel_hi border at 33%
        Rect Plate(Rect r, float a = 1f)
        {
            uiRects.Add(r);
            Fill(r, A(CHaze, 0.88f * a));
            Border(r, 2f * Screen.height / 1080f, A(CSteelHi, 0.33f * a));
            return r;
        }
        static void Border(Rect r, float t, Color c)
        {
            Fill(new Rect(r.x, r.y, r.width, t), c); Fill(new Rect(r.x, r.yMax - t, r.width, t), c);
            Fill(new Rect(r.x, r.y + t, t, r.height - 2 * t), c); Fill(new Rect(r.xMax - t, r.y + t, t, r.height - 2 * t), c);
        }
        // Brief 7 GC: a GUIStyle copy cost ~10 allocations, and the HUD made dozens a frame. GS hands out pooled copies instead:
        // each call in one OnGUI event gets its own style (the pool restarts at the top of OnGUI), set from `from` on the only
        // fields the HUD ever changes (font, size, style, alignment, wrap, clipping, text colour), so it reads as new GUIStyle(from).
        static readonly System.Collections.Generic.List<GUIStyle> stylePool = new System.Collections.Generic.List<GUIStyle>();
        static int styleNext;
        static void StylesRestart() => styleNext = 0;
        static GUIStyle GS(GUIStyle from, int? fontSize = null, FontStyle? fontStyle = null, TextAnchor? alignment = null, bool? wordWrap = null,
            TextClipping? clipping = null, Font font = null)
        {
            GUIStyle st;
            if (styleNext < stylePool.Count) st = stylePool[styleNext]; else { st = new GUIStyle(GUI.skin.label); stylePool.Add(st); }
            styleNext++;
            st.font = font != null ? font : from.font;
            st.fontSize = fontSize ?? from.fontSize;
            st.fontStyle = fontStyle ?? from.fontStyle;
            st.alignment = alignment ?? from.alignment;
            st.wordWrap = wordWrap ?? from.wordWrap;
            st.clipping = clipping ?? from.clipping;
            st.normal.textColor = from.normal.textColor;
            return st;
        }
        GUIStyle Txt(float px, Color c, bool bold = false, TextAnchor al = TextAnchor.MiddleLeft)
        {
            var st = GS(GUI.skin.label, fontSize: Mathf.RoundToInt(px * Screen.height / 1080f), fontStyle: bold ? FontStyle.Bold : FontStyle.Normal, alignment: al, wordWrap: false, clipping: TextClipping.Overflow);
            st.normal.textColor = c;
            return st;
        }

        // text over the world: a 2 px dark shadow first so bone reads on bright ground
        static void Shadowed(Rect r, string t, GUIStyle st)
        {
            var c = st.normal.textColor; float s = Screen.height / 1080f;
            st.normal.textColor = new Color(0, 0, 0, 0.7f * c.a);
            GUI.Label(new Rect(r.x + 2 * s, r.y + 2 * s, r.width, r.height), t, st);
            st.normal.textColor = c;
            GUI.Label(r, t, st);
        }

        // ---- 1: the objective line, research and the hint (top left)
        void Objective(float s, float W)
        {
            if (EngineCore.I.AtLever) { BurnHint(s); return; } // the burn instrument owns the top centre: only the hint shows (12-06: only at the lever)
            var sh = Shift.I;
            string line, barNum = null; float bar = -1f; bool breach = Fight.Breaching;
            if (breach)
            {
                string side = Fight.SideName(Fight.BreachSide);
                if (Fight.BreachT < 0) { line = $"Get to the {side} seal"; bar = -Fight.BreachT / Fight.BreachWarn; }
                else { line = $"Hold the {side} seal"; bar = Fight.BreachFill; }
            }
            else if (Power.Dark) line = "The engine is dark: crank it at the lever to relight it"; // audit B5: the crank catch mends it // Locked coder-integrity-0: one line
            else if (TutorialObjective() is string tl) line = tl; // audit B1: after the last step the Stage line comes back
            else if (sh) { line = $"Stage {sh.index + 2}"; bar = Mathf.Clamp01(sh.Progress); barNum = $"{sh.quota:N0}"; } // lean HUD 12-06: "Stage 2" + bar + "2,000"
            else line = "";
            string cold = ColdObjective(out float coldA, out bool coldTick); if (breach || Power.Dark) cold = null; // tutorial lines: a COLD step replaces Stage + bar
            if (cold != null) { line = cold; bar = -1f; barNum = null; }
            if (Fight.On && !breach && cold == null) line = ""; // lean HUD: a raid hides the objective (the key hint still shows); a COLD step waited its 10 s
            float a = RingState(EngineCore.I) == 3 || WindowOpen ? 150f / 255f : 1f; // frozen, or behind an open window: the objective goes quiet
            float x = 40 * s, y = 36 * s;
            if (cold != null)
            {
                // tutorial lines sheet: tick 20,40-24,62; the line 26 px bold #ECECEC at x 36, centre y 51; no bar, no number
                float k = s * 1080f / 960f, cy = 51f * k, ca = a * coldA;
                var st = T9(26, Hex(0xECECEC, ca), true, TextAnchor.MiddleLeft);
                float tw = st.CalcSize(new GUIContent(cold)).x;
                Fill(new Rect(20f * k, 40f * k, 4f * k, 22f * k), A(coldTick ? Color.Lerp(CAccent, Color.white, 0.5f) : CAccent, ca));
                Shadowed(new Rect(36f * k, cy - 16f * k, tw + 4f * k, 32f * k), cold, st);
                y = 72f * k;
            }
            else if (barNum != null && line != "" && !breach)
            {
                // Lean HUD build sheet v01 (px at 960 high): tick 20,40 4x22; "Stage N" 26 px bold at x 36, centre y 51;
                // the bar 160x8 at the text end + 16; the stage goal 24 px after it
                float k = s * 1080f / 960f, cy = 51f * k;
                var st = T9(26, A(CBone, a), true, TextAnchor.MiddleLeft);
                float tw = st.CalcSize(new GUIContent(line)).x;
                Fill(new Rect(20f * k, 40f * k, 4f * k, 22f * k), A(CAccent, a));
                Shadowed(new Rect(36f * k, cy - 16f * k, tw + 4f * k, 32f * k), line, st);
                var tr = new Rect(36f * k + tw + 16f * k, cy - 4f * k, 160f * k, 8f * k);
                Fill(tr, A(CSteelLo, a)); Fill(new Rect(tr.x, tr.y, tr.width * Mathf.Clamp01(bar), tr.height), A(CAccent, a));
                Shadowed(new Rect(tr.xMax + 12f * k, cy - 15f * k, 160f * k, 30f * k), barNum, T9(24, A(CBone, a), true, TextAnchor.MiddleLeft));
                y = 72f * k;
            }
            else if (!string.IsNullOrEmpty(line))
            {
                var st = Txt(30, A(CBone, a), true); st.wordWrap = true; st.clipping = TextClipping.Clip;
                float h = st.CalcHeight(new GUIContent(line), 760 * s);
                Fill(new Rect(x - 18 * s, y + 8 * s, 6 * s, 20 * s), A(CAccent, a)); // the accent tick (#F2B226)
                Shadowed(new Rect(x, y, 760 * s, h), line, st);
                y += Mathf.Max(36 * s, h);
                if (bar >= 0f)
                {
                    var tr = new Rect(x, y + 2 * s, 300 * s, 10 * s);
                    Fill(tr, CSteelLo); Fill(new Rect(tr.x, tr.y, tr.width * Mathf.Clamp01(bar), tr.height), A(CAccent, a));
                    if (barNum != null) Shadowed(new Rect(tr.xMax + 12 * s, tr.y - 8 * s, 120 * s, 26 * s), barNum, Txt(20, A(CBone, a), true));
                    y += 16 * s;
                }
            }
            y = Mathf.Max(y, 82 * s);
            if (Tech.Active != null)
            {
                float rx = 70 * s;
                var st = Txt(18, A(CBone, a));
                string nm = $"Researching {Tech.Active.name}";
                float tw = st.CalcSize(new GUIContent(nm)).x;
                Shadowed(new Rect(rx, y, tw, 24 * s), nm, st);
                var br = new Rect(rx + tw + 12 * s, y + 8 * s, 120 * s, 8 * s);
                Fill(br, CSteelLo); Fill(new Rect(br.x, br.y, br.width * Tech.ActiveProgress, br.height), CTopBlue);
                Shadowed(new Rect(br.xMax + 10 * s, y, 80 * s, 24 * s), $"{Tech.ActiveProgress * 100:0}%", st);
                y += 30 * s;
            }
            y = Mathf.Max(y, 112 * s);
            string th = Tutorial.IsPill(Tutorial.HintId) ? "" : Tutorial.HintNow; // the pill hints draw bottom centre (HudTutLines)
            string hint = WindowOpen ? "" : !string.IsNullOrEmpty(th) ? th : oneHintT > 0 ? oneHint : ""; // lean windows: the hint hides behind a window
            if (hint != "")
            {
                var st = Txt(18, A(CBone, 0.9f * Mathf.Clamp01(!string.IsNullOrEmpty(th) ? 1f : oneHintT / 0.3f))); st.wordWrap = true; st.clipping = TextClipping.Clip;
                float h = Mathf.Min(st.CalcHeight(new GUIContent(hint), 640 * s), 50 * s);
                Shadowed(new Rect(70 * s, y, 640 * s, h), hint, st);
                y += h + 6 * s;
            }
            debugY = Mathf.Max(150 * s, y + 8 * s);
        }
        float debugY;
        // audit B1: the tutorial's objective line, or null when it has nothing to say (then the Stage line shows)
        public static string TutorialObjective()
        {
            if (!Tutorial.Active) return null;
            string r = Tutorial.Shown13;
            if (!string.IsNullOrEmpty(r)) return r;
            return string.IsNullOrEmpty(Tutorial.Line) ? null : Tutorial.Line;
        }

        void BurnHint(float s)
        {
            // audit B2: at the lever the tutorial line and its hint still show, top left (the burn instrument owns the top centre).
            // In the REV view the pill is hidden, so its hint shows here too.
            string line = TutorialObjective() ?? "";
            string th = Tutorial.IsPill(Tutorial.HintId) && !RevScreen.On ? "" : Tutorial.HintNow;
            bool tut = !string.IsNullOrEmpty(th);
            string hint = tut ? th : oneHintT > 0 ? oneHint : "";
            float y = 36 * s;
            if (line != "")
            {
                var ls = Txt(22, A(CBone, 0.95f), true); ls.wordWrap = true; ls.clipping = TextClipping.Clip;
                float h = Mathf.Min(ls.CalcHeight(new GUIContent(line), 520 * s), 60 * s);
                Shadowed(new Rect(40 * s, y, 520 * s, h), line, ls);
                y += h + 4 * s;
            }
            if (hint == "") return;
            var st = Txt(18, A(CBone, 0.9f * (tut ? 1f : Mathf.Clamp01(oneHintT / 0.3f)))); st.wordWrap = true; st.clipping = TextClipping.Clip;
            Shadowed(new Rect(40 * s, y, 460 * s, 60 * s), hint, st);
        }

        // ---- 2: the engine gauge (time until cold, Noise ring) and 3: the trays plate (top right)
        void EngineCorner(EngineCore e, float s, float W)
        {
            LeanRing(e, W, Screen.height); // Lean HUD build sheet v01 (HudLean): the ring, the Noise dots, the starving badge
            FreezeSteps(e, W, Screen.height);

            // the trays plate: fuel, ore, bars, stage goal. In fight mode the rows fold into the gauge.
            if (Fight.On || traysK < 0.5f) return; // lean HUD: the trays plate only while Alt is held
            var sh = Shift.I;
            var pr = Plate(new Rect(W - 580 * s, 38 * s, 338 * s, 4 * 30 * s + 16 * s));
            float y = pr.y + 8 * s;
            Row(pr, ref y, "FUEL", e.Fill, $"{e.Count}/{GameState.Capacity}", e.Fill < 0.25f ? CCold : CBrass, CBone, s);
            float of = GameState.Hopper > 0 ? e.ForgeIn / (float)GameState.Hopper : 0f;
            Row(pr, ref y, "ORE", of, $"{e.ForgeIn}/{GameState.Hopper}", CBrass, CBone, s);
            Row(pr, ref y, "BARS", Mathf.Clamp01(e.output.Count / (3f * Mathf.Max(1, Knobs.GetI("shelf_zone_cap", 14)))), $"{e.output.Count}", CBrass, CBone, s); // plan 5: the shelf never fills, the count keeps going
            if (sh)
            {
                if (sh.shipped < shownShipped || sh.index != shownStage) { shownShipped = sh.shipped; shownStage = sh.index; }
                shownShipped = Mathf.MoveTowards(shownShipped, sh.shipped, Mathf.Max(20f, (sh.shipped - shownShipped) * 4f) * Time.unscaledDeltaTime);
                Row(pr, ref y, $"STAGE {sh.index + 2}", sh.quota <= 0 ? 1 : shownShipped / sh.quota, $"{shownShipped:N0}", sh.Progress >= 1 ? CHeat : CBrass, CBone, s);
                DrawFloats(new Vector2(pr.x - 60 * s, y - 20 * s), s);
            }
        }
        void Row(Rect pr, ref float y, string name, float f, string val, Color barC, Color valC, float s)
        {
            GUI.Label(new Rect(pr.x + 12 * s, y, 80 * s, 26 * s), name, Txt(18, CBone));
            var br = new Rect(pr.x + 96 * s, y + 7 * s, 150 * s, 12 * s);
            Fill(br, CSteelLo); Fill(new Rect(br.x, br.y, br.width * Mathf.Clamp01(f), br.height), barC);
            GUI.Label(new Rect(br.xMax + 8 * s, y, pr.xMax - br.xMax - 16 * s, 26 * s), val, Txt(20, valC, true, TextAnchor.MiddleRight));
            y += 30 * s;
        }

        // ---- 5: carry + power (bottom left)
        void CarryPlate(Engineer en, float s, float W, float H)
        {
            if (Fight.On || EngineCore.I.AtLever || en.hp < Fight.DiverHp || en.Dead) return; // the health plate takes the corner
            bool pw = Power.Blackout > 0; // lean HUD: POWER x0.5 cut (the COLD ring says it; a once-hint the first time)
            float k = carryK; if (k <= 0.01f) return; // ui-carry-autohide A: shows only when it matters (CarryUpdate)
            float bottom = W / 2 - 376 * s < 340 * s ? 990 * s : H - 8 * s; // 5:4: lift above the slot row
            float h = pw ? 96 * s : 52 * s;
            var r = Plate(new Rect(24 * s, bottom - h, 300 * s, h), k);
            float y = r.y + 6 * s;
            int n = en.carry.Count, cap = Knobs.GetI("carry_cap", 0);
            bool full = cap > 0 && n >= cap, near = cap > 0 && n >= cap * Knobs.Get("carry_near_cap", 0.8f);
            GUI.Label(new Rect(r.x + 12 * s, y, 120 * s, 40 * s), "CARRY", Txt(15, A(CSteelHi, k)));
            bool changed = Time.unscaledTime - carryChangeT < Knobs.Get("carry_show_s", 3f) && carryDelta != 0;
            float valR = r.width - 112 * s - (changed ? 56 * s : 0f);
            GUI.Label(new Rect(r.x + 100 * s, y, valR, 40 * s), full ? "FULL" : $"{n}", Txt(22, A(full ? CHeat : near ? CBrass : CBone, k), true, TextAnchor.MiddleRight));
            if (changed) GUI.Label(new Rect(r.x + 100 * s + valR + 8 * s, y, 48 * s, 40 * s), carryDelta > 0 ? $"+{carryDelta}" : $"\u2212{-carryDelta}", Txt(18, A(CHeat, k), true));
            if (!pw) return;
            y += 44 * s;
            bool bo = Power.Blackout > 0;
            GUI.Label(new Rect(r.x + 12 * s, y, 120 * s, 22 * s), bo ? "BLACKOUT" : "POWER", Txt(15, A(bo ? CDanger : CSteelHi, k)));
            GUI.Label(new Rect(r.x + 100 * s, y, r.width - 112 * s, 22 * s), bo ? $"{Power.Blackout:0}s" : $"x{Power.Level:0.##}", Txt(22, A(bo ? CDanger : CBone, k), true, TextAnchor.MiddleRight));
            var br = new Rect(r.x + 12 * s, y + 28 * s, r.width - 24 * s, 8 * s);
            Fill(br, A(CSteelLo, k)); Fill(new Rect(br.x, br.y, br.width * Mathf.Clamp01(bo ? 0f : Power.Level), br.height), A(bo || Power.Level < 0.5f ? CDanger : CBrass, k));
        }

        // ---- 4: the prompt band (918-958): one message, the first word a key cap when it is a key
        void PromptBand(string text, float progress, Color progC, float s, float W)
        {
            if (string.IsNullOrEmpty(text)) return;
            string cap = null, body = text;
            int colon = text.IndexOf(':');
            if (colon > 0 && colon <= 7)
            {
                string k = text.Substring(0, colon);
                string key = k.StartsWith("Hold ") ? k.Substring(5) : k;
                if (key.Length <= 5 && key.ToUpper() == key) { cap = k; body = text.Substring(colon + 1).TrimStart(); if (body.Length > 0) body = char.ToUpper(body[0]) + body.Substring(1); }
            }
            LeanTex();
            float k9 = s * 1080f / 960f; // (k is the key text above)
            var st = T9(28, CBone, true, TextAnchor.MiddleLeft);
            var cs = T9(20, CHaze, true, TextAnchor.MiddleCenter);
            float capW = cap != null ? Mathf.Max(44f * k9, cs.CalcSize(new GUIContent(cap)).x + 16f * k9) : 0f, gap = cap != null ? 12f * k9 : 0f, pad = 12f * k9;
            float maxW = Mathf.Min(900 * s, W - 2 * 340 * s);
            float bw = Mathf.Min(st.CalcSize(new GUIContent(body)).x, maxW - capW - gap);
            float total = capW + gap + bw;
            float up = IsoCamera.Third ? 0f : 76 * s; // C4 P1: in iso the hotbar has two rows, the band sits over them
            float py = 812f * k9 - up, ph = 48f * k9;
            var pr = new Rect(W / 2 - total / 2 - pad, py, total + 2 * pad, ph);
            uiRects.Add(pr);
            Panel9(pr, tPanel, ref panelStyle, CPanel, Color.white);
            float x = pr.x + pad;
            if (cap != null)
            {
                var kr = new Rect(x, py + (ph - 36f * k9) / 2f, capW, 36f * k9);
                Panel9(kr, tKeycap, ref keycapStyle, A(CBone, 0.92f), Color.white);
                GUI.Label(kr, cap, cs);
                x += capW + gap;
            }
            st.clipping = TextClipping.Clip;
            Shadowed(new Rect(x, py, bw, ph), body, st);
            if (progress > 0f) Fill(new Rect(x, py + ph - 6f * k9, bw * Mathf.Clamp01(progress), 3f * k9), progC);
        }

        // the build label at the cursor: "8 belts   R rotate", or the error in danger red for 1.5 s.
        // ui-too-cold: the two cold lines are cold blue with a 2 px cold edge and a frost icon, and nudge +-4 px over 0.15 s on a refused click
        void BuildLabel(Builder b, float s)
        {
            var m = Event.current.mousePosition;
            if (In.FakeMouseWorld.HasValue) { var fm = In.Mouse; m = new Vector2(fm.x, Screen.height - fm.y); } // the bot's / a test's mouse
            bool err = statusT > 0f && statusText != "";
            bool cold = err && Builder.IsCold(statusText);
            string nm = GameState.BNames[(int)b.sel].Replace(" x2", "").ToLower();
            string t = err ? statusText : $"{GameState.Stock[(int)b.sel]} {nm}   R rotate";
            var st = Txt(18, cold ? CCold : err ? CDanger : CBone, true);
            var sz = st.CalcSize(new GUIContent(t));
            var icon = cold ? StateIcons.Tex(3) : null; float iw = icon ? 16 * s + 6 * s : 0f;
            float nudge = 0f, since = Time.unscaledTime - Builder.RefusedAt;
            if (cold && since < 0.15f) nudge = Mathf.Sin(since / 0.15f * Mathf.PI * 3f) * 4f * s; // three quick swings, back to rest
            var r = new Rect(m.x + 20 * s + nudge, m.y + 14 * s, sz.x + 12 * s + iw, 26 * s);
            Fill(r, A(CHaze, 0.8f));
            if (cold) Fill(new Rect(r.x, r.y, 2 * s, r.height), CCold);
            if (icon) { GUI.color = CCold; GUI.DrawTexture(new Rect(r.x + 6 * s, r.y + 5 * s, 16 * s, 16 * s), icon); GUI.color = Color.white; }
            GUI.Label(new Rect(r.x + 6 * s + iw, r.y, sz.x, r.height), t, st);
        }

        // the F12 block: mono green on black 66%, under the objective
        void DebugBlock(EngineCore e, Engineer en, Shift sh, float s, float W)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"stage {sh.index + 1}   integrity {GameState.Integrity:0}/{EngineTree.IntegrityCap:0}   layout {Layout.Name}");
            sb.AppendLine($"power x{Power.Level:0.##}  field {Power.Radius:0}m{EngineWord()}   embers {GameState.Embers}   charges {GameState.Catalysts}");
            sb.AppendLine($"factory {GameState.ValuePerMinute:N0}/min (best {GameState.BestPerMinute:N0})   yield x{GameState.ForgeYield:0.0#}   variety x{e.Variety:0.0}");
            if (e.Sockets > 0) sb.AppendLine($"sockets {e.Sockets}/{Tech.SocketCap} x{e.CatalystMult:0.00}  blast {e.BlastRadius:0} m");
            sb.AppendLine(MilestoneText());
            sb.AppendLine(QueueText(e).Replace("\n", "   "));
            sb.AppendLine($"noise {Fight.Attention:0}   sides open {Fight.OpenCount}/4   pry bars {Fight.Charges}" + (Fight.Breaching ? $"   breach wave {Mathf.Max(1, Fight.BreachWave)}/3, {Gleaner.CountBreach()} left" : ""));
            if (Tune.Combos) sb.AppendLine(ArmStatus());
            var st = GS(GUI.skin.label, font: Mono, fontSize: Mathf.RoundToInt(14 * s), wordWrap: false);
            st.normal.textColor = CDebug;
            string txt = sb.ToString().TrimEnd();
            var sz = st.CalcSize(new GUIContent(txt));
            var r = new Rect(24 * s, debugY, Mathf.Max(430 * s, sz.x + 20 * s), sz.y + 12 * s);
            Fill(r, new Color(0, 0, 0, 0.66f));
            GUI.Label(new Rect(r.x + 10 * s, r.y + 6 * s, sz.x, sz.y), txt, st);
            float y = r.yMax + 6 * s;
            XpStrip(r.x, y, 430 * s, s);
            FloorStrip(r.x, y + 40 * s, 430 * s, s);
            FightStrip(r.x, y + 76 * s, 430 * s, s);
        }

        // ---- chained shifts (UI Designer, the no-pause lock): every per-shift piece ends within 0.45 s; the newest shift wins
        int seenShifts; float gradeAt = -9f, rollAt = -9f, rollFrom = 1f, ringAt = -9f, brokenAt = -9f, lastMult = 1f;
        int grade = -1, dotN; readonly int[] dotG = new int[4];
        static readonly int[] FireOrder = { 0, 2, 3, 1 }; // shift k lights cylinder 1, 3, 4, 2
        static readonly System.Collections.Generic.HashSet<string> hintsShown = new System.Collections.Generic.HashSet<string>();
        void OnceHint(string id, string t) { if (hintsShown.Add(id)) ShowHint(t); }
        void ShiftFxUpdate(EngineCore e)
        {
            if (!e.Running || e.shifts.Count < seenShifts) { seenShifts = e.shifts.Count; dotN = 0; lastMult = rollFrom = e.Multiplier; return; }
            if (e.shifts.Count == seenShifts) { if (Time.unscaledTime - rollAt > 0.25f) lastMult = e.Multiplier; return; }
            seenShifts = e.shifts.Count;
            grade = e.LastShift; gradeAt = Time.unscaledTime;
            rollFrom = lastMult; rollAt = Time.unscaledTime; lastMult = e.Multiplier;
            if (grade == 2) ringAt = Time.unscaledTime;
            if (grade == 0 || grade == 3) dotN = 0; // a miss breaks the rhythm: the row empties
            else { if (dotN >= 4) dotN = 0; dotG[FireOrder[dotN]] = grade; dotN++; }
        }
        static Color GradeColor(int g) => g == 2 ? CBrass : g == 1 ? CBone : CSteelHi;
        void FiringRow(Rect r, float s)
        {
            float d = 18 * s, gap = (r.width - 4 * d) / 3f;
            var lab = Txt(11, A(CSteelHi, 0.8f), false, TextAnchor.UpperCenter);
            for (int c = 0; c < 4; c++)
            {
                var p = new Rect(r.x + c * (d + gap), r.y, d, d);
                bool lit = false; for (int k = 0; k < dotN; k++) if (FireOrder[k] == c) lit = true;
                GUI.color = A(CSteelLo, 1f); GUI.DrawTexture(p, roundTex);
                if (lit) { GUI.color = GradeColor(dotG[c]); GUI.DrawTexture(new Rect(p.x + 2 * s, p.y + 2 * s, d - 4 * s, d - 4 * s), roundTex); }
                GUI.color = Color.white;
                GUI.Label(new Rect(p.x - 4 * s, p.yMax, d + 8 * s, 12 * s), (c + 1).ToString(), lab);
            }
        }
        void GradeTag(Rect r, EngineCore e, float s)
        {
            float t = Time.unscaledTime - gradeAt;
            string word; Color c; float a;
            if (t < 0.45f && grade >= 0)
            {
                word = grade == 0 ? "SHORT" : grade == 1 ? "CLEAN" : grade == 2 ? "PERFECT" : "OVER-REV";
                c = GradeColor(grade);
                a = t < 0.06f ? t / 0.06f : t < 0.31f ? 1f : 1f - (t - 0.31f) / 0.14f;
            }
            else if (Time.unscaledTime - brokenAt < 0.6f && brokenAt > gradeAt) { word = "RHYTHM BROKEN"; c = CSteelHi; a = 1f - Mathf.Clamp01((Time.unscaledTime - brokenAt - 0.45f) / 0.15f); }
            else if (Time.unscaledTime - brokenAt < 0.45f + 0.6f && brokenAt <= gradeAt && brokenAt > 0 && t >= 0.45f && t < 1.05f) { word = "RHYTHM BROKEN"; c = CSteelHi; a = 1f - Mathf.Clamp01((t - 0.9f) / 0.15f); }
            else if (e.shifts.Count == 0 && !RevGauge.Shown) { word = "Hold Q, press E in the green"; /* one shift hint only: with the rev gauge up, HudBurn's SHIFT line is it */ c = A(CSteelHi, 0.9f); a = 1f; GUI.Label(r, word, Txt(18, c)); return; }
            else return;
            Shadowed(r, word, Txt(38, A(c, Mathf.Clamp01(a)), true));
        }

        // a spiked 4-point star (Art fix 2): the astroid |x|^0.5 + |y|^0.5 < 1
        static void Star(Vector2 p, float size, Color c)
        {
            if (!starTex) starTex = MakeTex(64, 64, (x, y) =>
            {
                float u = Mathf.Abs(x - 31.5f) / 32f, v = Mathf.Abs(y - 31.5f) / 32f;
                float d = Mathf.Sqrt(u) + Mathf.Sqrt(v);
                return new Color(1, 1, 1, Mathf.Clamp01((1f - d) * 14f));
            });
            GUI.color = c; GUI.DrawTexture(new Rect(p.x - size / 2, p.y - size / 2, size, size), starTex); GUI.color = Color.white;
        }
        static void Rounded(Rect r, Color c)
        {
            // short rounded bar: a fill with round caps
            float h = r.height;
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x, r.y, h, h), roundTex); GUI.DrawTexture(new Rect(r.xMax - h, r.y, h, h), roundTex);
            GUI.color = Color.white;
            Fill(new Rect(r.x + h / 2, r.y, r.width - h, h), c);
        }
    }
}
