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
        // 0 normal (lit), 1 bonus phase (red first), 2 cold (ice). Priority bonus > cold > normal.
        public static int RingState(EngineCore e)
        {
            if (e == null) return 2;
            if (e.Running && EngineCore.Continuous && e.Stage == SmeltStage.Bonus) return 1;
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
        public const string ColdPrompt = "Load the trays, then light the engine at the Pulpit";
        float hotbarK = 1f; // the hotbar slides down and fades in fight and burn
        // 12-06 UI bug fix: hidden in a fight or at the lever, not just because the smelter is lit
        public static bool HotbarHidden => (EngineCore.I && EngineCore.I.AtLever) || Fight.On;
        string oneHint = ""; float oneHintT;
        static bool warnedSeal; static int fightsSeen; bool wasFight;
        static Texture2D starTex;
        static Font mono; static Font Mono => mono ? mono : (mono = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New" }, 14));

        void V1Update(float dt)
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f12Key.wasPressedThisFrame) DebugOn = !DebugOn;
            var b = Builder.I;
            if (b && b.on) Quick.HeldItem = Item.None; // C4 P2: one thing in hand (a building, or an item)
            int inHand = Quick.InHand;
            if (inHand != pickKind) { pickKind = inHand; pickT = Time.unscaledTime; }
            Quick.TickHeld();
            if (b && b.Status != "") { statusT = 1.5f; statusText = b.Status; } else statusT -= dt;
            var refused = Builder.RefusalLine(Time.unscaledTime); // M1 v2: a refusal holds the line for build_refused_show_s, over the hover status
            if (b && refused != null) { statusT = Mathf.Max(statusT, dt + 0.01f); statusText = refused; }
            // ui-too-cold: the first cold refusal before the first fire puts the two steps in the prompt band for 4 s, once a world
            coldPromptT -= dt;
            if (b && b.on && !Builder.FirstColdHint && b.Status == Builder.ColdFirstSays && !Tutorial.OnIgniteStep)
            { Builder.FirstColdHint = true; coldPromptT = 4f; Telemetry.Log("hint", "id", "too_cold_first"); }
            if (EngineCore.I && EngineCore.I.EverLit) coldPromptT = 0f;
            var e = EngineCore.I;
            hotbarK = Mathf.MoveTowards(hotbarK, HotbarHidden ? 0f : 1f, dt / (e.AtLever ? 0.35f : 0.25f));
            oneHintT -= dt;
            if (Fight.On && !wasFight) { if (fightsSeen++ < 2) ShowHint("WASD move   SHIFT run   LEFT fire   RIGHT aim   H holster   B build view"); }
            wasFight = Fight.On;
            var en = Engineer.I;
            if (!warnedSeal && en && en.Hint.StartsWith("Hold E: Pry open")) { warnedSeal = true; ShowHint("If you go down while the seal is open, it fails."); }
            AltUpdate(dt);
            if (en) CarryUpdate(en, Power.Blackout > 0, dt);
            if (e && e.EverLit && Power.Level < 1f) OnceHint("power_half", "Machines run at half speed while the engine is cold");
        }

        // L4 hint under the objective: 1.5 s + 0.3 s per word, at least 3 s
        public static float HintTime(string t) => string.IsNullOrEmpty(t) ? 0f : Mathf.Max(3f, 1.5f + 0.3f * t.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length);
        void ShowHint(string t) { oneHint = t; oneHintT = HintTime(t); }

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
            else if (Power.Dark) line = "The engine is dark: hand-feed it parts, then ship to mend it"; // Locked coder-integrity-0: one line
            else if (Tutorial.Active) { string r = Tutorial.Shown13; line = r != "" ? r : Tutorial.Line; }
            else if (sh && EngineCore.SmelterOn) { line = $"Stage {sh.index + 2}"; bar = Mathf.Clamp01(sh.Progress); barNum = $"{sh.quota:N0}"; } // lean HUD 12-06: "Stage 2" + bar + "2,000"
            else line = "";
            float a = Fight.On && !breach ? 0.55f : 1f;
            float x = 40 * s, y = 36 * s;
            if (!string.IsNullOrEmpty(line))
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
            string hint = !string.IsNullOrEmpty(Tutorial.HintNow) ? Tutorial.HintNow : oneHintT > 0 ? oneHint : "";
            if (hint != "")
            {
                var st = Txt(18, A(CBone, 0.9f * Mathf.Clamp01(Tutorial.HintNow != "" ? 1f : oneHintT / 0.3f))); st.wordWrap = true; st.clipping = TextClipping.Clip;
                float h = Mathf.Min(st.CalcHeight(new GUIContent(hint), 640 * s), 50 * s);
                Shadowed(new Rect(70 * s, y, 640 * s, h), hint, st);
                y += h + 6 * s;
            }
            debugY = Mathf.Max(150 * s, y + 8 * s);
        }
        float debugY;
        void BurnHint(float s)
        {
            string hint = oneHintT > 0 ? oneHint : "";
            if (hint == "") return;
            var st = Txt(18, A(CBone, 0.9f * Mathf.Clamp01(oneHintT / 0.3f))); st.wordWrap = true; st.clipping = TextClipping.Clip;
            Shadowed(new Rect(40 * s, 36 * s, 460 * s, 60 * s), hint, st);
        }

        // ---- 2: the engine gauge (time until cold, Noise ring) and 3: the trays plate (top right)
        void EngineCorner(EngineCore e, float s, float W)
        {
            EnsureTex(-1f); // shared textures only; the dial belongs to BurnUI
            if (!EngineCore.SmelterOn) return; // M1 v2: no Engine loop at engine_smelter_on 0, so no COLD ring and no trays plate
            float R = (Fight.On ? 60 : 90) * s; var c = new Vector2(W - 42 * s - R, 26 * s + R); // lean HUD: a small ring in a fight
            uiRects.Add(new Rect(c.x - R, c.y - R, 2 * R, 2 * R));
            // the Noise ring: 24 dashes, lit as Noise climbs; glows at full
            float noise = Mathf.Clamp01(Fight.Attention / 100f);
            int lit = Mathf.RoundToInt(noise * 24);
            for (int i = 0; i < 24; i++)
            {
                float ang = (i / 24f) * Mathf.PI * 2f - Mathf.PI * 0.5f;
                var p = c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (R + 6 * s);
                var col = i < lit ? (noise >= 1f ? A(CDanger, 0.7f + 0.3f * Mathf.Sin(Time.unscaledTime * 8f)) : A(CBrass, 0.9f)) : A(CSteelHi, 0.25f);
                float d = 5 * s;
                GUI.color = col; GUI.DrawTexture(new Rect(p.x - d / 2, p.y - d / 2, d, d), roundTex); GUI.color = Color.white;
            }
            // lean HUD (approved 12-06): one word when cold, the hot time + an arc when lit. Colour: bonus red > cold ice > normal yellow
            int ring = RingState(e);
            Color arcC = ring == 1 ? CRingBonus : CAccent, txtC = ring == 1 ? CRingBonus : ring == 2 ? CRingIce : CRingText;
            GUI.color = ring == 2 ? A(CRingFrost, 0.9f) : A(CSteelHi, 0.5f); GUI.DrawTexture(new Rect(c.x - R, c.y - R, 2 * R, 2 * R), roundTex);
            GUI.color = A(CHaze, 0.9f); GUI.DrawTexture(new Rect(c.x - R + 2 * s, c.y - R + 2 * s, 2 * R - 4 * s, 2 * R - 4 * s), roundTex); GUI.color = Color.white;
            string big = "COLD"; float arc = ring == 2 ? 1f : -1f;
            if (ring != 2) { RingTime(e, out float left, out arc); big = left >= 0f ? EngineCore.Clock(left) : "LIT"; }
            if (arc >= 0f)
            {
                const int N = 60; float ar = R - 10 * s, d = 4 * s;
                for (int i = 0; i < N; i++)
                {
                    float ang = (i / (float)N) * Mathf.PI * 2f - Mathf.PI * 0.5f;
                    var p = c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * ar;
                    GUI.color = ring == 2 ? A(CRingIce, 0.7f) : i < Mathf.RoundToInt(arc * N) ? arcC : A(CSteelLo, 0.7f);
                    GUI.DrawTexture(new Rect(p.x - d / 2, p.y - d / 2, d, d), roundTex);
                }
                GUI.color = Color.white;
            }
            float k = R / (90 * s);
            GUI.Label(new Rect(c.x - R, c.y - 24 * s * k, 2 * R, 46 * s * k), big, Txt(40 * k, txtC, true, TextAnchor.MiddleCenter));
            int starve = Starving(e, out bool coal); // one icon, no words: low = amber, out = red; both pulse
            if (starve > 0)
            {
                float pulse = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * (starve == 2 ? 6f : 3.5f)));
                var ic = new Rect(c.x - 14 * s * k, c.y + R * 0.38f, 28 * s * k, 28 * s * k);
                var tx = StateIcons.Tex(coal ? 3 : 4); // NoFuel / NoInput
                GUI.color = A(starve == 2 ? CRingBonus : CStarveLow, pulse);
                if (tx) GUI.DrawTexture(ic, tx, ScaleMode.ScaleToFit, true); else GUI.DrawTexture(ic, roundTex);
                GUI.color = Color.white;
            }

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
                Row(pr, ref y, $"STAGE {sh.index + 1}", sh.quota <= 0 ? 1 : shownShipped / sh.quota, $"{shownShipped:N0}", sh.Progress >= 1 ? CHeat : CBrass, CBone, s);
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
            var st = Txt(26, CBone, true);
            var cs = Txt(20, CHaze, true, TextAnchor.MiddleCenter);
            float capW = cap != null ? cs.CalcSize(new GUIContent(cap)).x + 20 * s : 0f;
            float maxW = Mathf.Min(900 * s, W - 2 * 340 * s);
            float bw = Mathf.Min(st.CalcSize(new GUIContent(body)).x, maxW - capW - (cap != null ? 12 * s : 0));
            float total = capW + (cap != null ? 12 * s : 0) + bw;
            float up = IsoCamera.Third ? 0f : 76 * s; // C4 P1: in iso the hotbar has two rows, the band sits over them
            float x = W / 2 - total / 2, y = 918 * s - up;
            if (cap != null)
            {
                var kr = new Rect(x, y + 6 * s, capW, 28 * s);
                Fill(kr, A(CBone, 0.92f)); Border(kr, 2 * s, A(CSteelHi, 0.6f));
                GUI.Label(kr, cap, cs);
                x += capW + 12 * s;
            }
            // a soft shadow behind the words so they read on bright ground
            st.clipping = TextClipping.Clip;
            Shadowed(new Rect(x, y, bw, 40 * s), body, st);
            if (progress > 0f) Fill(new Rect(x, 956 * s - up, bw * Mathf.Clamp01(progress), 3 * s), progC);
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
            if (err && since < 0.15f) nudge = Mathf.Sin(since / 0.15f * Mathf.PI * 3f) * 4f * s; // three quick swings, back to rest
            var r = new Rect(m.x + 20 * s + nudge, m.y + 14 * s, sz.x + 12 * s + iw, 26 * s);
            Fill(r, A(CHaze, 0.8f));
            if (cold) Fill(new Rect(r.x, r.y, 2 * s, r.height), CCold);
            if (icon) { GUI.color = CCold; GUI.DrawTexture(new Rect(r.x + 6 * s, r.y + 5 * s, 16 * s, 16 * s), icon); GUI.color = Color.white; }
            GUI.Label(new Rect(r.x + 6 * s + iw, r.y, sz.x, r.height), t, st);
        }

        // M1 v2: a refusal when no cursor label is drawn (a window open, not holding a building, third person) shows centre screen
        void RefusalCentre(float s, float W, float H)
        {
            var t = Builder.RefusalLine(Time.unscaledTime);
            if (t == null) return;
            bool cold = Builder.IsCold(t);
            var st = Txt(20, cold ? CCold : CDanger, true); st.alignment = TextAnchor.MiddleCenter;
            var sz = st.CalcSize(new GUIContent(t));
            var r = new Rect((W - sz.x) / 2f - 10 * s, H * 0.62f, sz.x + 20 * s, 32 * s);
            Fill(r, A(CHaze, 0.8f));
            GUI.Label(r, t, st);
        }

        // M1 v2 C1-2: while building, the ore tile under the cursor shows its kind and amount (under the build label when one shows)
        void OreLabel(bool under, float s)
        {
            if (!In.MouseGround(out var mp) || Hud.OverUI(In.Mouse)) return;
            var tile = Grid.ToTile(mp); var p = OrePatches.At(tile, out int i);
            if (p == null) return;
            var m = Event.current.mousePosition;
            if (In.FakeMouseWorld.HasValue) { var fm = In.Mouse; m = new Vector2(fm.x, Screen.height - fm.y); }
            string t = $"{Ore.Name(p.type)} {p.amt[i]}";
            var st = Txt(16, CBone, true); var sz = st.CalcSize(new GUIContent(t));
            var r = new Rect(m.x + 20 * s, m.y + (under ? 44 : 14) * s, sz.x + 12 * s, 24 * s);
            Fill(r, A(CHaze, 0.8f)); Fill(new Rect(r.x, r.y, 2 * s, r.height), Ore.Color(p.type));
            GUI.Label(new Rect(r.x + 6 * s, r.y, sz.x, r.height), t, st);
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
            else if (e.shifts.Count == 0 && !RevGauge.Shown) { word = "Hold Q to rev, press E in the window"; /* one shift hint only: with the rev gauge up, HudBurn's SHIFT line is it */ c = A(CSteelHi, 0.9f); a = 1f; GUI.Label(r, word, Txt(18, c)); return; }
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
