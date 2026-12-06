using UnityEngine;

namespace GrandEngine
{
    // Lean HUD build sheet v01 (UI, M1-10; accepted by the Lead 12-06). Sheet pixels are at 2048x960 and scale by the screen
    // height (k = H / 960); x is anchored to the nearest edge. View only: it reads EngineCore / Power / Fight, never the sim.
    // Textures: Resources/UI/HUD (flat placeholders from ArtSource/UI/HUD; Art may swap them at the same size). Everything
    // still draws (flat fills) if a texture is missing.
    public partial class Hud
    {
        static readonly Color CTrackNormal = Hex(0x3C3428), CTrackBonus = Hex(0x3C1E1C), CTrackCold = Hex(0x243242),
            CStepFuture = Hex(0x6E747E), CCellFull = Hex(0xECE4CE), CCellEmpty = Hex(0x46484E), CPanel = Hex(0x22252C, 215f / 255f);

        static bool leanTried;
        static Texture2D tPlate, tFrostRim, tFrozen, tCoal, tOre, tCrank, tShip, tBadge, tPanel, tKeycap, tCell, tVignette;
        static GUIStyle panelStyle, keycapStyle;
        static void LeanTex()
        {
            if (leanTried) return; leanTried = true;
            Texture2D L(string n) => Resources.Load<Texture2D>("UI/HUD/" + n);
            tPlate = L("hud_ring_plate_192"); tFrostRim = L("hud_ring_frost_rim_192"); tFrozen = L("hud_ring_frozen_192");
            tCoal = L("hud_icon_coal_64"); tOre = L("hud_icon_ore_64"); tCrank = L("hud_icon_crank_64"); tShip = L("hud_icon_ship_64");
            tBadge = L("hud_alert_badge_64"); tPanel = L("hud_panel_9slice_b10"); tKeycap = L("hud_keycap_9slice_b10");
            tCell = L("hud_cell_16x32"); tVignette = L("hud_frost_vignette_512x256");
            if (!tPlate) LayoutModels.Placeholder("lean HUD textures Resources/UI/HUD (flat fills instead)");
        }
        // a 9-slice (border 10 px) dark panel; flat #22252C at 215 without the texture
        static void Panel9(Rect r, Texture2D tex, ref GUIStyle st, Color fallback, Color tint)
        {
            if (!tex) { Fill(r, fallback); return; }
            if (st == null) { st = new GUIStyle(); st.normal.background = tex; st.border = new RectOffset(10, 10, 10, 10); }
            if (Event.current.type != EventType.Repaint) return;
            var old = GUI.color; GUI.color = tint; st.Draw(r, false, false, false, false); GUI.color = old;
        }
        // HUD list #5/#7: the 64 px icons carry wide margins (coal art is 24 of 64 px), so drawn at 36 px they read half size.
        // IconArt draws the canvas big enough that the art itself spans px (art extents from the PNGs' alpha bounds, 12-06).
        static float ArtFrac(Texture2D t)
        {
            if (!t) return 1f;
            switch (t.name)
            {
                case "hud_icon_coal_64": return 24f / 64f;
                case "hud_icon_ore_64": return 25f / 64f;
                case "hud_icon_crank_64": return 45f / 64f;
                case "hud_icon_ship_64": return 37f / 64f;
                case "win_icon_integrity_64": return 23f / 64f;
                case "win_icon_bar_64": return 27f / 64f;
                case "win_icon_clip_64": return 37f / 64f;
                default: return 1f;
            }
        }
        static void IconArt(Vector2 c, float px, Texture2D t, Color tint) { float s = px / ArtFrac(t); Tex(new Rect(c.x - s / 2, c.y - s / 2, s, s), t, tint); }
        static void Tex(Rect r, Texture2D t, Color c)
        {
            var old = GUI.color; GUI.color = c;
            GUI.DrawTexture(r, t ? t : roundTex ? roundTex : Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
            GUI.color = old;
        }
        // sheet text: px at 960 high (Txt works at 1080)
        GUIStyle T9(float px, Color c, bool bold = true, TextAnchor al = TextAnchor.MiddleCenter) => Txt(px * 1080f / 960f, c, bold, al);

        // ---- ring numbers: the time and the arc refresh at 4 Hz; the cold arc every frame
        float ringNextT; float ringLeft = -1f, ringArc = -1f;
        float coldR0 = -1f; // the warm ring's radius when the cold started ("R before cold")
        static float HalfR => EngineCore.Half;
        // the cold arc = warm area left: (R now - face) / (R before cold - face), so it reaches 0 at the full freeze
        float ColdArc()
        {
            if (HudShot.On && HudShot.ColdArc >= 0f) return HudShot.ColdArc; // HUD shots
            if (!Power.RingOn) return 1f; // never lit: a full ice arc
            float r = Power.WarmR;
            if (coldR0 < 0f || r > coldR0) coldR0 = r;
            float span = coldR0 - HalfR;
            return span <= 0.01f ? 0f : Mathf.Clamp01((r - HalfR) / span);
        }

        // ---- the engine ring (top right): normal / bonus / cold / frozen, the Noise dots, the starving badge
        void LeanRing(EngineCore e, float W, float H)
        {
            LeanTex(); EnsureTex(-1f);
            float k = H / 960f;
            bool mini = Fight.On; // a raid: the small ring
            float sc = (mini ? 48f : 76f) / 76f, R = 76f * sc * k; // sc: the small ring scales everything inside it
            var c = mini ? new Vector2(W - (2048f - 1966f) * k, 76f * k) : new Vector2(W - (2048f - 1930f) * k, 102f * k);
            var box = new Rect(c.x - 96f * sc * k, c.y - 96f * sc * k, 192f * sc * k, 192f * sc * k);
            uiRects.Add(box);
            int ring = RingState(e);
            if (ring != 2) coldR0 = -1f;
            // the plate (disc + unlit Noise dots) or the frozen face
            if (ring == 3) Tex(box, tFrozen ? tFrozen : null, tFrozen ? Color.white : Hex(0xCEDEEE));
            else if (tPlate) Tex(box, tPlate, Color.white);
            else { Tex(new Rect(c.x - R, c.y - R, 2 * R, 2 * R), null, CPanel); }
            // Noise: 24 dots at r 85, 4 px, lit as Noise climbs (brass; pulsing danger at full)
            float noise = Mathf.Clamp01(Fight.Attention / 100f);
            int lit = Mathf.RoundToInt(noise * 24);
            for (int i = 0; i < 24; i++)
            {
                if (i >= lit && tPlate) continue; // the plate has the unlit dots
                float ang = (i / 24f) * Mathf.PI * 2f - Mathf.PI * 0.5f;
                var p = c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 85f * sc * k;
                var col = i < lit ? (noise >= 1f ? A(CDanger, 0.7f + 0.3f * Mathf.Sin(Time.unscaledTime * 8f)) : A(CBrass, 0.95f)) : A(CSteelHi, 0.35f);
                float d = 4f * sc * k * (i < lit ? 1.25f : 1f);
                Tex(new Rect(p.x - d / 2, p.y - d / 2, d, d), null, col);
            }
            if (ring == 3) { Starve(e, c, R, k, sc); return; } // frozen: no number, no arc (the freeze steps say the rest)
            if (ring == 2 && tFrostRim) Tex(box, tFrostRim, Color.white);
            // the numbers at 4 Hz
            if (Time.unscaledTime >= ringNextT || ring == 2)
            {
                ringNextT = Time.unscaledTime + 0.25f;
                if (ring == 2) { ringLeft = -1f; ringArc = ColdArc(); }
                else RingTime(e, out ringLeft, out ringArc);
            }
            Color track = ring == 1 ? CTrackBonus : ring == 2 ? CTrackCold : CTrackNormal;
            Color arcC = ring == 1 ? CRingBonus : ring == 2 ? CRingIce : CAccent;
            // the arc: 6 px at r 69, clockwise from the top
            const int N = 120; float ar = 69f * sc * k, d6 = 6f * sc * k;
            int on = ringArc < 0f ? 0 : Mathf.RoundToInt(Mathf.Clamp01(ringArc) * N);
            for (int i = 0; i < N; i++)
            {
                float ang = (i / (float)N) * Mathf.PI * 2f - Mathf.PI * 0.5f;
                var p = c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * ar;
                Tex(new Rect(p.x - d6 / 2, p.y - d6 / 2, d6, d6), null, i < on ? arcC : track);
            }
            string big = ring == 2 ? "COLD" : ringLeft >= 0f ? EngineCore.Clock(ringLeft) : "LIT";
            Color txtC = ring == 1 ? CRingBonus : ring == 2 ? CRingIce : CRingText;
            float px = (ring == 2 ? 32f : 40f) * sc;
            GUI.Label(new Rect(c.x - R, c.y - 30f * sc * k, 2 * R, 60f * sc * k), big, T9(px, txtC));
            Starve(e, c, R, k, sc);
        }
        // the starving badge at (cx - 0.78 r, cy + 0.78 r): R 20, rings R 22-36 pulsing out every 1.2 s; low amber, out red
        void Starve(EngineCore e, Vector2 c, float R, float k, float sc)
        {
            int starve = Starving(e, out bool coal);
            if (starve == 0) return;
            var col = starve == 2 ? CRingBonus : CStarveLow;
            var p = new Vector2(c.x - 0.78f * R, c.y + 0.78f * R);
            float ph = (Time.unscaledTime % 1.2f) / 1.2f;
            for (int i = 0; i < 2; i++)
            {
                float f = (ph + i * 0.5f) % 1f, rr = Mathf.Lerp(22f, 36f, f) * sc * k;
                Ring(p, rr, 2f * sc * k, A(col, 0.9f * (1f - f)));
            }
            float br = 20f * sc * k;
            Tex(new Rect(p.x - br, p.y - br, 2 * br, 2 * br), tBadge, tBadge ? col : A(CHaze, 0.95f));
            if (!tBadge) Ring(p, br, 2.5f * sc * k, col);
            float ir = 13f * sc * k;
            Tex(new Rect(p.x - ir, p.y - ir, 2 * ir, 2 * ir), coal ? tCoal : tOre, Color.white);
        }
        // a thin circle of dots
        static void Ring(Vector2 c, float r, float w, Color col)
        {
            int n = Mathf.Clamp(Mathf.RoundToInt(r * 6.3f / Mathf.Max(1f, w * 0.7f)), 12, 160);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n;
                Tex(new Rect(c.x + Mathf.Cos(a) * r - w / 2, c.y + Mathf.Sin(a) * r - w / 2, w, w), null, col);
            }
        }

        // ---- full freeze: 3 steps under the ring (1760,198 - 2036,276): coal in the chamber /8, crank, ship.
        // The current step has an ice outline, a done step a white tick, a future step is grey.
        public static int FreezeStep(EngineCore e)
        {
            if (e == null) return 0;
            if (e.ZeroNeed > 0) return 0;          // coal in the chamber (8 needed)
            if (!e.Running) return 1;              // crank it (jump start)
            return 2;                              // ship (the ring waits for a ship)
        }
        static readonly Color CPipFull = new Color(0xF0 / 255f, 0xF6 / 255f, 1f);
        void FreezeSteps(EngineCore e, float W, float H)
        {
            if (!(Power.Frozen || HudShot.On && HudShot.Frozen) || Fight.On) return; // + HUD shots
            LeanTex();
            float k = H / 960f;
            var r = new Rect(W - (2048f - 1760f) * k, 198f * k, 276f * k, 78f * k);
            uiRects.Add(r);
            Panel9(r, tPanel, ref panelStyle, CPanel, Color.white);
            int cur = HudShot.On && HudShot.FreezeStep >= 0 ? HudShot.FreezeStep : FreezeStep(e), need = Knobs.GetI("ignite_min_load", 8);
            int have = Mathf.Min(HudShot.On && HudShot.Coal >= 0 ? HudShot.Coal : e.Count, need);
            float cw = r.width / 3f;
            Texture2D[] icons = { tCoal, tCrank, tShip };
            for (int i = 0; i < 3; i++)
            {
                var cell = new Rect(r.x + i * cw + 4f * k, r.y + 4f * k, cw - 8f * k, r.height - 8f * k);
                bool done = i < cur, now = i == cur;
                if (now) Border(cell, 2f * k, CRingIce);
                var tint = done || now ? Color.white : CStepFuture;
                var ic = i == 0 ? new Vector2(cell.center.x, cell.y + 26f * k) : cell.center; // HUD list #5: the sheet's cell sizes
                if (i == 0) Ring(ic, 22f * k, 1.5f * k, tint);
                if (icons[i]) IconArt(ic, (i == 0 ? 30f : 44f) * k, icons[i], tint);
                else GUI.Label(new Rect(ic.x - 18f * k, ic.y - 18f * k, 36f * k, 36f * k), i == 0 ? "C" : i == 1 ? "F" : "S", T9(24, tint));
                if (i == 0) // 8 pips: the coal in the chamber
                {
                    float pd = 6f * k, pg = 3f * k, x0 = cell.center.x - (need * pd + (need - 1) * pg) / 2f;
                    for (int j = 0; j < need; j++)
                        Fill(new Rect(x0 + j * (pd + pg), cell.yMax - 14f * k, pd, pd), j < have ? CPipFull : CStepFuture); // UI sheet: filled #F0F6FF, empty #6E747E
                }
                if (done) TickMark(new Vector2(cell.xMax - 14f * k, cell.y + 18f * k), k);
            }
        }

        // a white tick: an L of two bars turned 45 degrees (no font glyph needed)
        static void TickMark(Vector2 p, float k)
        {
            var m = GUI.matrix;
            GUIUtility.RotateAroundPivot(45f, p);
            Fill(new Rect(p.x - 1.5f * k, p.y - 13f * k, 3f * k, 14.5f * k), Color.white);
            Fill(new Rect(p.x - 7f * k, p.y - 1.5f * k, 7f * k, 3f * k), Color.white);
            GUI.matrix = m;
        }

        // ---- frozen: frost on the screen edges (the vignette stretched to the screen, ~60 %); never the centre
        void EdgeFrost(float W, float H)
        {
            if (RingState(EngineCore.I) != 3 || RevScreen.On) return;
            LeanTex();
            float a = Knobs.Get("hud_frost_a", 0.6f);
            if (tVignette) { Tex(new Rect(0, 0, W, H), tVignette, new Color(1f, 1f, 1f, a)); return; }
            float e = 60f * H / 960f; var c = new Color(0.94f, 0.96f, 1f, a * 0.5f);
            Fill(new Rect(0, 0, W, e), c); Fill(new Rect(0, H - e, W, e), c); Fill(new Rect(0, e, e, H - 2 * e), c); Fill(new Rect(W - e, e, e, H - 2 * e), c);
        }

        // ---- the two-word flash (ENGINE STALLED / ENGINE FROZEN): 52 px bold at (1024,282), 3 px drop shadow, 2.5 s + 0.3 s fade
        public const string FlashFrozen = "ENGINE FROZEN", FlashStalled = "ENGINE STALLED", FlashCold = "ENGINE COLD";
        static bool IsLeanFlash(string t) => t == FlashFrozen || t == FlashStalled || t == FlashCold || IsStepTitle(t); // + the COLD step titles (HudTutLines)
        const float LeanFlashS = 2.8f;
        void LeanFlash(string t, Color col, float left, float W, float H)
        {
            bool title = IsStepTitle(t); // tutorial lines sheet: 48 px, 0.2 s in, 0.4 s out
            float k = H / 960f, a = title ? Mathf.Min(Mathf.Clamp01((TitleS - left) / TitleIn), Mathf.Clamp01(left / TitleOut)) : Mathf.Clamp01(left / 0.3f);
            var st = T9(title ? 48 : 52, new Color(0, 0, 0, 0.7f * a));
            var r = new Rect(0, 282f * k - 40f * k, W, 80f * k);
            GUI.Label(new Rect(r.x + 3f * k, r.y + 3f * k, r.width, r.height), t, st);
            st.normal.textColor = A(col, a);
            GUI.Label(r, t, st);
        }
        // the frozen flash shows once each time the freeze starts (integrity 0 takes the same dark path: Lead call)
        bool wasFrozenHud;
        void FrozenFlashUpdate()
        {
            bool z = RingState(EngineCore.I) == 3 && EngineCore.I && EngineCore.I.EverLit;
            if (z && !wasFrozenHud && !TitleUp && !Tutorial.OwnsFlash(FlashFrozen)) { flash = FlashFrozen; flashColor = CRingFrost; flashT = LeanFlashS; }
            wasFrozenHud = z;
        }
    }
}
