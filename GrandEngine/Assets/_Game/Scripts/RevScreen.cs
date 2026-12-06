using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The revving screen (UI build sheet v01, locked ui-rev-screen-v04 T1, director 2026-12-06). Only in the F camera's REV view
    // while the engine burns: the REV gauge in the bottom-right corner, the HEAT gauge in the bottom-left, the flame rim (X1) on
    // both rims, the shock ring (P1) on a perfect shift, one bottom band of three scopes (S1 wave + firing dots, S2 map radar,
    // S3 rev trace), and the bonus-phase red state. View only: it reads the sim and the F camera, it changes nothing.
    // All sizes are the sheet's, at the 2048 x 960 reference, scaled by the screen height (k). The band sits between the gauges,
    // so on a narrower screen than the reference its three scopes get narrower (their height stays).
    // Replaces on this view: HudBurn's BurnUI panel, Hud's SmeltLine and the RevGauge tachometer (see Hud.OnGUI / RevGauge).
    public class RevScreen : MonoBehaviour
    {
        public static bool On
        {
            get
            {
                var e = EngineCore.I;
                if (Knobs.GetI("rev_screen", 1) == 0 || e == null || !e.Running || Fight.On || TestMapsMenu.Open) return false;
                return (e.AtLever && IsoCamera.InRev) || Now - shipDoneAt < ShipFlashS; // Lead call 12-06: stays up 0.25 s after the ship so the completion flash plays in full
            }
        }
        const float ShipFlashS = 0.25f;

        // ---- the sheet's colours
        static Color Hex(int h, int a = 255) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f, a / 255f);
        static readonly Color Glow = Hex(0xB9DEFF), Glass = Hex(0x06090C, 245), Iron = Hex(0x404248), IronHi = Hex(0x787A80), IronLo = Hex(0x1E1F23),
            GlassEdge = Hex(0x0E1012), Hub = Hex(0x1E2126), HubLine = Hex(0x5A5E66), Needle = Hex(0xFFECC8), GearC = Hex(0xF2B226),
            Win = Hex(0x5AC86E), Amber = Hex(0xF2B226), Red = Hex(0xDC3C2D), Ring = Hex(0xDCF0FF), Flash = Hex(0xF0F8FF), GearFlash = Hex(0x1E3C6E),
            BonusTrack = Hex(0x3C1E1C), BonusFlame = Hex(0xFF4A1E),
            Trace = Hex(0xE6F4FF); // polish 12-06: the scope traces, brighter than Glow (the sheet's bluish white)
        static Color A(Color c, float a) { c.a = a; return c; }

        static Texture2D tBezel, tDivider, tRivet, tRevFace, tHeatFace, tGlowDot, tTongue;
        static bool loaded;
        static void Load()
        {
            if (loaded) return; loaded = true;
            Texture2D L(string n) => Resources.Load<Texture2D>("UI/RevScreen/" + n);
            tBezel = L("rs_bezel_9slice_b18"); tDivider = L("rs_divider_20x128"); tRivet = L("rs_rivet_16");
            tRevFace = L("rs_rev_face_512"); tHeatFace = L("rs_heat_face_256"); tGlowDot = L("rs_glow_dot_64"); tTongue = L("rs_flame_tongue_32x96");
        }

        // ---- live state (view side, unscaled time)
        const int WaveHz = 120, TraceHz = 30;
        const float WaveWin = 3f, TraceWin = 20f;
        readonly float[] wave = new float[Mathf.CeilToInt(WaveHz * WaveWin)];
        readonly float[] trace = new float[Mathf.CeilToInt(TraceHz * TraceWin)];
        int waveN, traceN; float waveAcc, traceAcc;
        struct Fire { public float t; public int cyl; }
        readonly List<Fire> fires = new List<Fire>();
        struct Mark { public float t; public bool good; }
        readonly List<Mark> marks = new List<Mark>();
        struct Blip { public Vector3 p, dir; }
        readonly List<Blip> blips = new List<Blip>();
        float blipT, lastTheta = float.NaN, shockAt = -9f, flameT;
        float shipPrev; static float shipDoneAt = -9f; // the ship hold (Lead call 12-06): its arc round the heat hub, and the flash when it completes
        int seenShifts = -1, fireK;
        readonly float[] tongueR = new float[40], heatTongueR = new float[22];
        static readonly int[] Order = { 1, 3, 4, 2 }; // firing order 1-3-4-2

        static float Now => Time.unscaledTime;
        // the rev as the dial's fraction (the face's 0..8 are steps of the sweep)
        // Lead call 12-06 (view only): the dial is scaled to the preset, so the red rpm sits at rev_dial_red_at of the sweep
        // (full scale = red rpm / 0.875 = red x 8/7). The face numerals 0-8 are plain steps of the sweep, not rpm/1000.
        static float Dial(float x) => Mathf.Clamp01(EngineCore.GaugeRpm(x) / Mathf.Max(1f, EngineCore.GaugeRpm(1f)) * Mathf.Clamp(Knobs.Get("rev_dial_red_at", 0.875f), 0.1f, 1f));

        void Update()
        {
            var e = EngineCore.I;
            bool on = On;
            float dt = Time.unscaledDeltaTime;
            // firings from the crank the section view shows (FCamCut's theta): one every 180 deg, cylinders 1-3-4-2
            float th = FCamCut.Theta;
            if (!float.IsNaN(lastTheta) && th > lastTheta)
            {
                int k0 = Mathf.FloorToInt(lastTheta / Mathf.PI), k1 = Mathf.FloorToInt(th / Mathf.PI);
                if (k1 - k0 > 8) k0 = k1 - 8;
                for (int k = k0 + 1; k <= k1; k++) { fires.Add(new Fire { t = Now - dt * (k1 - k) / Mathf.Max(1, k1 - k0), cyl = Order[fireK & 3] }); fireK++; }
            }
            lastTheta = th;
            while (fires.Count > 0 && Now - fires[0].t > WaveWin + 0.2f) fires.RemoveAt(0);
            // the ship hold: the Engineer's hold goes back to 0 when the ship fires (or on release; only a nearly full hold flashes)
            float hold = Engineer.I != null ? Engineer.I.ShipHold : 0f;
            if (hold <= 0f && shipPrev >= 0.9f && on) shipDoneAt = Now; // only a hold seen on this screen (an ignite hold in third person must not pop it up)
            shipPrev = hold;
            if (!on || e == null) { seenShifts = e != null ? e.shifts.Count : -1; return; }

            // S1: the wave sampled at 120 Hz
            float rev = Mathf.Clamp01(e.GaugeRev);
            waveAcc += dt;
            while (waveAcc >= 1f / WaveHz)
            {
                waveAcc -= 1f / WaveHz;
                float t = Now - waveAcc, v = 0f;
                for (int i = fires.Count - 1; i >= 0; i--)
                {
                    float tau = t - fires[i].t; if (tau < 0f) continue; if (tau > 0.08f) break;
                    v += Mathf.Exp(-tau / 0.025f) * Mathf.Cos(2f * Mathf.PI * tau / 0.035f);
                }
                v += 0.12f * rev * Mathf.Sin(2f * Mathf.PI * (10f + 40f * rev) * t);
                wave[waveN % wave.Length] = Mathf.Clamp(v, -1f, 1f); waveN++;
            }
            // S3: the rev trace at 30 Hz
            traceAcc += dt;
            while (traceAcc >= 1f / TraceHz) { traceAcc -= 1f / TraceHz; trace[traceN % trace.Length] = Dial(e.GaugeRev); traceN++; }
            // a shift: its mark (good = inside the window: clean or perfect), and P1 on a perfect
            if (seenShifts < 0) seenShifts = e.shifts.Count;
            if (e.shifts.Count != seenShifts)
            {
                if (e.shifts.Count > seenShifts)
                {
                    int g = e.LastShift;
                    marks.Add(new Mark { t = Now, good = g == 1 || g == 2 });
                    if (g == 2) shockAt = Now;
                }
                seenShifts = e.shifts.Count;
            }
            while (marks.Count > 0 && Now - marks[0].t > TraceWin) marks.RemoveAt(0);
            // S2: raid contacts at 4 Hz, one blip per 10 m cell
            if (Now >= blipT)
            {
                blipT = Now + 0.25f; blips.Clear();
                var cells = new Dictionary<Vector2Int, int>();
                foreach (var r in Raider.All)
                {
                    if (r == null || r.dead) continue;
                    var c = new Vector2Int(Mathf.FloorToInt(r.pos.x / 10f), Mathf.FloorToInt(r.pos.z / 10f));
                    var d = r.pos - r.prevPos; d.y = 0f;
                    if (cells.TryGetValue(c, out int bi)) { var b = blips[bi]; b.dir += d; blips[bi] = b; }
                    else { cells[c] = blips.Count; blips.Add(new Blip { p = r.pos, dir = d }); }
                }
            }
            // X1: the tongues re-roll at 12 Hz
            flameT -= dt;
            if (flameT <= 0f) { flameT = 1f / 12f; for (int i = 0; i < tongueR.Length; i++) tongueR[i] = Random.Range(0.5f, 1.5f); for (int i = 0; i < heatTongueR.Length; i++) heatTongueR[i] = Random.Range(0.5f, 1.5f); }
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !On) return;
            var e = EngineCore.I; Load();
            float W = Screen.width, H = Screen.height, k = H / 960f;
            bool bonus = EngineCore.Continuous && e.Stage == SmeltStage.Bonus;
            float rev = Mathf.Clamp01(e.GaugeRev), hv = Mathf.Clamp01(e.Heat / Mathf.Max(1f, e.RedEnd));
            Color flame = bonus ? BonusFlame : hv < 0.75f ? Color.Lerp(Hex(0xFFC828), Hex(0xFF6E28), hv / 0.75f) : Color.Lerp(Hex(0xFF6E28), Hex(0x78BEFF), (hv - 0.75f) / 0.25f);

            // ---- the flames go first, so the band sits above them (polish 12-06)
            var hc = new Vector2(0f, H);
            var rc = new Vector2(W, H);
            DrawTongues(hc, 250f * k, 272f, 358f, heatTongueR, (20f + 50f * rev) * k, flame);
            DrawTongues(rc, 470f * k, 182f, 268f, tongueR, (30f + 70f * rev) * k, flame);
            // ---- the band (between the two gauges); its right end clears the first shift light (R 496 + 15 at 185 deg = W - 509)
            float bx0 = 252f * k, bx1 = W - Knobs.Get("rev_band_right_px", 520f) * k, by0 = H - 138f * k;
            var outer = new Rect(bx0, by0, bx1 - bx0, H - by0);
            var glass = new Rect(outer.x + 10f * k, outer.y + 10f * k, outer.width - 20f * k, outer.height - 16f * k);
            float div = 22f * k, sw = (glass.width - 2f * div) / 3f;
            var s1 = new Rect(glass.x, glass.y, sw, glass.height);
            var s2 = new Rect(s1.xMax + div, glass.y, sw, glass.height);
            var s3 = new Rect(s2.xMax + div, glass.y, sw, glass.height);
            if (GLOn())
            {
                RoundRect(outer, 14f * k, Iron);
                GL.PopMatrix();
            }
            if (tBezel) Graphics.DrawTexture(outer, tBezel, 18, 18, 18, 18); // 9-slice, 18 px border
            if (GLOn())
            {
                Frame(outer, 2f * k, IronHi);
                RoundRect(glass, 8f * k, Glass);
                Frame(glass, 2f * k, GlassEdge);
                if (bonus) Q(outer.x, outer.y, outer.xMax, outer.y + 4f * k, Red);
                foreach (var s in new[] { s1, s2, s3 }) ScopeGrid(s, k);
                DrawWave(s1, k, bonus ? Red : Trace);
                DrawRadar(s2, k);
                DrawTrace(s3, k, e);
                GL.PopMatrix();
            }
            // posts and rivets
            for (int i = 0; i < 2; i++)
            {
                float x = (i == 0 ? s1.xMax : s2.xMax);
                var post = new Rect(x, outer.y + 8f * k, div, outer.height - 12f * k);
                if (tDivider) GUI.DrawTexture(post, tDivider, ScaleMode.StretchToFill); else Fill(post, Iron);
                Rivet(post.center.x, glass.y + 12f * k, k); Rivet(post.center.x, glass.yMax - 12f * k, k);
            }
            for (float x = glass.x + 23f * k; x < glass.xMax - 10f * k; x += 46f * k) Rivet(x, glass.y - 4f * k - 3f * k, k);
            foreach (var px in new[] { outer.x + 5f * k, outer.xMax - 5f * k }) { Rivet(px, glass.y + 30f * k, k); Rivet(px, glass.yMax - 20f * k, k); }

            // ---- HEAT gauge, bottom-left: centre (0, H), face R 250; the needle = heat, up (cold) to right (hot)
            if (tHeatFace) GUI.DrawTexture(new Rect(0f, H - 256f * k, 256f * k, 256f * k), tHeatFace);
            // ---- REV gauge, bottom-right: centre (W, H), face R 470; 0 left, full scale up
            if (tRevFace) GUI.DrawTexture(new Rect(W - 512f * k, H - 512f * k, 512f * k, 512f * k), tRevFace);
            if (GLOn())
            {
                if (!tHeatFace) Pie(hc, 250f * k, 1.5f * Mathf.PI, 2f * Mathf.PI, Hex(0x121418, 225));
                if (!tRevFace) Pie(rc, 470f * k, Mathf.PI, 1.5f * Mathf.PI, Hex(0x121418, 225));
                float c = e.WinCenter, h = e.WinHalf;
                Arc(rc.x, rc.y, 441f * k, 22f * k, DialAng(Dial(c - h)), DialAng(Dial(c + h)), Win);
                Arc(rc.x, rc.y, 441f * k, 22f * k, DialAng(Dial(1f)), DialAng(1f), Red); // the red zone: the preset's red rpm (rev_dial_red_at of the sweep) to full scale
                if (bonus)
                {
                    Arc(rc.x, rc.y, 478f * k, 10f * k, Mathf.PI, 1.5f * Mathf.PI, Red);
                    Arc(hc.x, hc.y, 258f * k, 8f * k, 1.5f * Mathf.PI, 2f * Mathf.PI, Red);
                }
                // the heat needle
                float ha = 1.5f * Mathf.PI + hv * 0.5f * Mathf.PI;
                Seg(hc.x, hc.y, hc.x + Mathf.Cos(ha) * 225f * k, hc.y + Mathf.Sin(ha) * 225f * k, 7f * k, Needle);
                Disc(hc.x, hc.y, 18f * k, Hub);
                // the ship hold (Lead call 12-06): a glow arc filling round the heat hub while the ship key is held, 0 -> full over
                // the hold time, gone on release, a short flash when it completes. No text. (The rev hub keeps the bonus timer.)
                float sr = Knobs.Get("rev_ship_arc_r", 60f) * k, sw2 = Knobs.Get("rev_ship_arc_w", 12f) * k, sh = Mathf.Clamp01(shipPrev);
                if (sh > 0f)
                {
                    Arc(hc.x, hc.y, sr, sw2, 1.5f * Mathf.PI, 2f * Mathf.PI, A(Glow, 0.18f));
                    Additive();
                    Arc(hc.x, hc.y, sr, sw2 * 2f, 1.5f * Mathf.PI, 1.5f * Mathf.PI + sh * 0.5f * Mathf.PI, A(Glow, 0.25f));
                    Blend();
                    Arc(hc.x, hc.y, sr, sw2, 1.5f * Mathf.PI, 1.5f * Mathf.PI + sh * 0.5f * Mathf.PI, Glow);
                }
                float sf = Now - shipDoneAt;
                if (sf < ShipFlashS)
                {
                    float al = 1f - sf / ShipFlashS;
                    Additive();
                    Arc(hc.x, hc.y, sr, sw2 * (1f + 2f * sf / ShipFlashS) * 2f, 1.5f * Mathf.PI, 2f * Mathf.PI, A(Glow, 0.5f * al));
                    Blend();
                    Arc(hc.x, hc.y, sr, sw2, 1.5f * Mathf.PI, 2f * Mathf.PI, A(Flash, al));
                }
                // the shift lights: 10 on R 496 (4 green, 3 amber, 3 red), lit up to the window, all lit in it, blink on perfect, red over
                RevGauge.Lights(e.GaugeRev, c, h, EngineTree.PerfectFrac, out int n, out char m);
                bool blink = Mathf.FloorToInt(Now * 14f) % 2 == 0;
                for (int i = 0; i < 10; i++)
                {
                    bool lit = m == 'r' || m == 'b' || (m == 'w' && blink) || i < n;
                    if (!lit) continue;
                    Color col = m == 'r' ? Red : i < 4 ? Win : i < 7 ? Amber : Red;
                    float a = (185f + i * (80f / 9f)) * Mathf.Deg2Rad, lx = rc.x + Mathf.Cos(a) * 496f * k, ly = rc.y + Mathf.Sin(a) * 496f * k;
                    Disc(lx, ly, 15f * k, A(col, 0.3f));
                    Disc(lx, ly, 9f * k, col);
                }
                // the rev needle (every frame, no smoothing)
                float ra = DialAng(Dial(e.GaugeRev));
                Seg(rc.x + Mathf.Cos(ra) * 110f * k, rc.y + Mathf.Sin(ra) * 110f * k, rc.x + Mathf.Cos(ra) * 445f * k, rc.y + Mathf.Sin(ra) * 445f * k, 8f * k, Needle);
                // the bonus timer round the hub, then the hub (flashes on P1)
                if (bonus)
                {
                    float left = e.StageLen > 0f ? Mathf.Clamp01(e.StageLeft / e.StageLen) : 0f;
                    Arc(rc.x, rc.y, 140f * k, 14f * k, Mathf.PI, 1.5f * Mathf.PI, BonusTrack);
                    Arc(rc.x, rc.y, 140f * k, 14f * k, Mathf.PI, Mathf.PI + left * 0.5f * Mathf.PI, Red);
                }
                float st = Now - shockAt;
                Disc(rc.x, rc.y, 122f * k, HubLine);
                Disc(rc.x, rc.y, 120f * k, st < 0.15f ? Flash : Hub);
                // P1: the shock ring, 0.4 s, R 260 -> 420, alpha 220 -> 0, eased out
                if (st < 0.4f)
                {
                    float u = st / 0.4f, ease = 1f - Mathf.Pow(1f - u, 3f), r = Mathf.Lerp(260f, 420f, ease) * k, al = (220f / 255f) * (1f - u);
                    Additive();
                    Arc(rc.x, rc.y, r, 24f * k, Mathf.PI, 1.5f * Mathf.PI, A(Ring, al * 0.35f));
                    Arc(rc.x, rc.y, r, 10f * k, Mathf.PI, 1.5f * Mathf.PI, A(Ring, al));
                }
                GL.PopMatrix();
            }
            // the gear digit (amber; dark blue on the P1 flash)
            var gs = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(88f * k), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            gs.normal.textColor = Now - shockAt < 0.15f ? GearFlash : GearC;
            GUI.Label(new Rect(W - 118f * k, H - 112f * k, 120f * k, 110f * k), e.Gear.ToString(), gs);
            // audit B2: one key line above the band (the burn panel's key line is hidden on this view)
            var ks = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(18f * k), alignment = TextAnchor.MiddleCenter };
            ks.normal.textColor = new Color(0.92f, 0.9f, 0.85f, 0.8f);
            GUI.Label(new Rect(bx0, by0 - 34f * k, bx1 - bx0, 28f * k), KeyLine, ks);
        }
        public const string KeyLine = "Hold Q, press E in the green     Hold F: ship     Esc: step out";

        static float DialAng(float f) => Mathf.PI + Mathf.Clamp01(f) * 0.5f * Mathf.PI; // y-down radians: pi = left (0), 1.5 pi = up (8k)

        void DrawTongues(Vector2 c, float R, float a0, float a1, float[] mult, float h, Color col)
        {
            if (!tTongue) return;
            var m0 = GUI.matrix; var gc = GUI.color;
            int n = mult.Length;
            for (int i = 0; i < n; i++)
            {
                float a = Mathf.Lerp(a0, a1, (i + 0.5f) / n), ar = a * Mathf.Deg2Rad, th = h * mult[i], tw = th * 0.28f;
                var p = new Vector2(c.x + Mathf.Cos(ar) * R, c.y + Mathf.Sin(ar) * R);
                GUI.matrix = m0; GUIUtility.RotateAroundPivot(a - 270f, p);
                GUI.color = A(col, 0.3f); GUI.DrawTexture(new Rect(p.x - tw, p.y - th * 1.15f, tw * 2f, th * 1.15f), tTongue); // the glow
                GUI.color = A(col, 200f / 255f); GUI.DrawTexture(new Rect(p.x - tw * 0.5f, p.y - th, tw, th), tTongue);
            }
            GUI.matrix = m0; GUI.color = gc;
        }

        // ---- scopes (GL, y down)
        static void ScopeGrid(Rect s, float k)
        {
            for (float x = s.x + 24f * k; x < s.xMax; x += 24f * k) Q(x, s.y, x + Mathf.Max(1f, k), s.yMax, A(Glow, 28f / 255f));
            for (float y = s.y + 12f * k; y < s.yMax; y += 12f * k) Q(s.x, y, s.xMax, y + Mathf.Max(1f, k), A(Glow, 22f / 255f));
        }
        static readonly List<Vector2> pts = new List<Vector2>();
        static void Poly(List<Vector2> p, float w, Color c)
        {
            float g = Mathf.Max(0f, Knobs.Get("rev_scope_glow", 1f)); // polish 12-06: halos 0.14 / 0.3 (were 0.08 / 0.16)
            Additive();
            for (int i = 1; i < p.Count; i++) Seg(p[i - 1].x, p[i - 1].y, p[i].x, p[i].y, w * 4.5f, A(c, 0.14f * g));
            for (int i = 1; i < p.Count; i++) Seg(p[i - 1].x, p[i - 1].y, p[i].x, p[i].y, w * 2.2f, A(c, 0.3f * g));
            Blend();
            for (int i = 1; i < p.Count; i++) Seg(p[i - 1].x, p[i - 1].y, p[i].x, p[i].y, w * 1.25f, c);
        }

        void DrawWave(Rect s, float k, Color col)
        {
            float dotsH = 22f * k, top = s.y + 4f * k, bot = s.yMax - dotsH, mid = (top + bot) * 0.5f, amp = 0.35f * s.height;
            amp = Mathf.Min(amp, (bot - top) * 0.5f);
            float nowX = s.xMax - 40f * k, span = nowX - s.x;
            Q(nowX, s.y, nowX + Mathf.Max(1f, k), s.yMax, A(col, 0.3f)); // the "now" line
            pts.Clear();
            int n = Mathf.Min(waveN, wave.Length);
            for (int i = 0; i < n; i++)
            {
                int idx = (waveN - n + i) % wave.Length;
                float age = (n - 1 - i) / (float)WaveHz;
                pts.Add(new Vector2(nowX - age / WaveWin * span, mid - wave[idx] * amp));
            }
            Poly(pts, 2f * k, col);
            // the firing dots: 1 lowest .. 4 highest, 4 px apart, in the bottom 22 px
            foreach (var f in fires)
            {
                float age = Now - f.t; if (age > WaveWin) continue;
                float x = nowX - age / WaveWin * span, y = s.yMax - 5f * k - (f.cyl - 1) * 4f * k;
                Disc(x, y, 3f * k, col);
            }
        }

        void DrawRadar(Rect s, float k)
        {
            float range = Mathf.Max(20f, Knobs.Get("rev_radar_range_m", 125f));
            // polish 12-06: x and y scale apart, so the ground fills the whole section (was a square in the middle)
            var c = s.center; float hx = s.width * 0.5f - 8f * k, hy = s.height * 0.5f - 6f * k;
            Vector2 P(float x, float z) => new Vector2(c.x + x / range * hx, c.y - z / range * hy);
            // the ground: a 22 x 22 wireframe (flat for now: no heightmap bump yet)
            var g = A(Glow, 80f / 255f);
            for (int i = 0; i <= 22; i++)
            {
                float u = -range + 2f * range * i / 22f;
                var a = P(u, -range); var b = P(u, range); Seg(a.x, a.y, b.x, b.y, Mathf.Max(1f, k), g);
                a = P(-range, u); b = P(range, u); Seg(a.x, a.y, b.x, b.y, Mathf.Max(1f, k), g);
            }
            // the sweep: once every 4 s, a 30-step fading tail
            float sa = Now / 4f * 2f * Mathf.PI;
            Additive();
            for (int i = 0; i < 30; i++)
            {
                float a = sa - i * 0.035f; var tip = P(Mathf.Cos(a) * range, Mathf.Sin(a) * range);
                Seg(c.x, c.y, tip.x, tip.y, 2f * k, A(Glow, (i == 0 ? 0.9f : 0.25f) * (1f - i / 30f)));
            }
            Blend();
            // the warm ring: dashed, at its real radius (the heat field's widest face)
            float R = 0f;
            if (Power.Shape == 2) { var fr = Power.FaceR; for (int i = 0; i < 4; i++) R = Mathf.Max(R, fr[i]); }
            else R = EngineCore.Half + Power.Radius;
            if (R > 0f)
                for (int i = 0; i < 48; i += 2)
                {
                    float a0 = i / 48f * 2f * Mathf.PI, a1 = (i + 1) / 48f * 2f * Mathf.PI;
                    var p0 = P(Mathf.Cos(a0) * R, Mathf.Sin(a0) * R); var p1 = P(Mathf.Cos(a1) * R, Mathf.Sin(a1) * R);
                    Seg(p0.x, p0.y, p1.x, p1.y, 2f * k, A(Glow, 220f / 255f));
                }
            // the Engine: a plus of four 6 px squares
            float e6 = 6f * k;
            foreach (var o in new[] { new Vector2(-e6, 0f), new Vector2(e6, 0f), new Vector2(0f, -e6), new Vector2(0f, e6) })
                Q(c.x + o.x - e6 * 0.5f, c.y + o.y - e6 * 0.5f, c.x + o.x + e6 * 0.5f, c.y + o.y + e6 * 0.5f, Glow);
            // raid packs: 6 px dots (pinned to the edge when out of range) with a 6-dash heading
            foreach (var b in blips)
            {
                var w = new Vector2(b.p.x, b.p.z); float d = w.magnitude;
                if (d > range * 0.97f) w *= range * 0.97f / d;
                var p = P(w.x, w.y);
                Disc(p.x, p.y, 3f * k, Glow);
                var dir = new Vector2(b.dir.x, b.dir.z);
                if (dir.sqrMagnitude > 1e-6f)
                {
                    dir.Normalize(); var sd = new Vector2(dir.x * hx, -dir.y * hy).normalized;
                    for (int j = 0; j < 6; j++)
                    {
                        float t0 = (5f + j * 6f) * k, t1 = t0 + 3f * k;
                        Seg(p.x + sd.x * t0, p.y + sd.y * t0, p.x + sd.x * t1, p.y + sd.y * t1, Mathf.Max(1f, k), A(Glow, 0.8f));
                    }
                }
            }
            // the raid side: a 16 px triangle at that side's edge, pointing in (north up)
            int side = Fight.RaidSide;
            if (side >= 0)
            {
                float t = 16f * k; var dr = new Vector2(Grid.Dirs[side].x, -Grid.Dirs[side].y);
                var tip = new Vector2(c.x + dr.x * (s.width * 0.5f - 4f * k - t), c.y + dr.y * (s.height * 0.5f - 4f * k - t));
                var bas = tip + dr * t; var nrm = new Vector2(-dr.y, dr.x) * (t * 0.5f);
                GL.Begin(GL.TRIANGLES); GL.Color(Glow);
                GL.Vertex3(tip.x, tip.y, 0); GL.Vertex3(bas.x + nrm.x, bas.y + nrm.y, 0); GL.Vertex3(bas.x - nrm.x, bas.y - nrm.y, 0);
                GL.End();
            }
        }

        void DrawTrace(Rect s, float k, EngineCore e)
        {
            float top = s.y + 8f * k, bot = s.yMax - 8f * k;
            float Y(float v) => Mathf.Lerp(bot, top, Mathf.Clamp01(v));
            // the green shift window: a faint lane at the current gear's window
            float c = e.WinCenter, h = e.WinHalf;
            Q(s.x, Y(Dial(c + h)), s.xMax, Y(Dial(c - h)), A(Glow, 40f / 255f));
            pts.Clear();
            int n = Mathf.Min(traceN, trace.Length);
            for (int i = 0; i < n; i++)
            {
                int idx = (traceN - n + i) % trace.Length;
                float age = (n - 1 - i) / (float)TraceHz;
                pts.Add(new Vector2(s.xMax - age / TraceWin * s.width, Y(trace[idx])));
            }
            Poly(pts, 2f * k, Trace);
            foreach (var m in marks)
            {
                float x = s.xMax - (Now - m.t) / TraceWin * s.width;
                if (m.good) { Q(x - 1.5f * k, s.y, x + 1.5f * k, s.yMax, Glow); Disc(x, s.y + 6f * k, 4.5f * k, Glow); }
                else Q(x - 0.5f * k, s.y, x + 0.5f * k, s.yMax, A(Glow, 70f / 255f));
            }
        }

        static void Rivet(float x, float y, float k)
        {
            float r = 3f * k;
            if (tRivet) { GUI.DrawTexture(new Rect(x - r, y - r, 2f * r, 2f * r), tRivet); return; }
            if (GLOn()) { Disc(x, y, r + k, IronLo); Disc(x, y, r, IronHi); GL.PopMatrix(); }
        }
        static void Fill(Rect r, Color c) { if (GLOn()) { Q(r.x, r.y, r.xMax, r.yMax, c); GL.PopMatrix(); } }

        // ---- GL in GUI pixel space (y down), the same way RevGauge draws
        static Material mat, add;
        static Material Make(UnityEngine.Rendering.BlendMode dst)
        {
            var sh = Shader.Find("Hidden/Internal-Colored"); if (!sh) return null;
            var m = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)dst);
            m.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
            m.SetInt("_ZWrite", 0);
            m.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
            return m;
        }
        static bool GLOn()
        {
            if (!mat) mat = Make(UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (!add) add = Make(UnityEngine.Rendering.BlendMode.One);
            if (!mat) return false;
            mat.SetPass(0);
            GL.PushMatrix();
            GL.LoadPixelMatrix(0f, Screen.width, Screen.height, 0f);
            return true;
        }
        static void Additive() { if (add) add.SetPass(0); }
        static void Blend() { if (mat) mat.SetPass(0); }

        static void Q(float x0, float y0, float x1, float y1, Color c)
        {
            GL.Begin(GL.QUADS); GL.Color(c);
            GL.Vertex3(x0, y0, 0); GL.Vertex3(x1, y0, 0); GL.Vertex3(x1, y1, 0); GL.Vertex3(x0, y1, 0);
            GL.End();
        }
        static void Frame(Rect r, float w, Color c) { Q(r.x, r.y, r.xMax, r.y + w, c); Q(r.x, r.yMax - w, r.xMax, r.yMax, c); Q(r.x, r.y, r.x + w, r.yMax, c); Q(r.xMax - w, r.y, r.xMax, r.yMax, c); }
        static void Seg(float x0, float y0, float x1, float y1, float w, Color col)
        {
            var d = new Vector2(x1 - x0, y1 - y0); if (d.sqrMagnitude < 1e-6f) return;
            d.Normalize(); var n = new Vector2(-d.y, d.x) * (w * 0.5f);
            GL.Begin(GL.QUADS); GL.Color(col);
            GL.Vertex3(x0 + n.x, y0 + n.y, 0); GL.Vertex3(x1 + n.x, y1 + n.y, 0);
            GL.Vertex3(x1 - n.x, y1 - n.y, 0); GL.Vertex3(x0 - n.x, y0 - n.y, 0);
            GL.End();
        }
        static void Arc(float cx, float cy, float r, float w, float a0, float a1, Color col)
        {
            if (a1 <= a0) return;
            int segs = Mathf.Max(2, Mathf.CeilToInt((a1 - a0) / (Mathf.PI * 2f) * 160f));
            float ri = r - w * 0.5f, ro = r + w * 0.5f;
            GL.Begin(GL.QUADS); GL.Color(col);
            for (int i = 0; i < segs; i++)
            {
                float t0 = Mathf.Lerp(a0, a1, i / (float)segs), t1 = Mathf.Lerp(a0, a1, (i + 1) / (float)segs);
                float c0 = Mathf.Cos(t0), s0 = Mathf.Sin(t0), c1 = Mathf.Cos(t1), s1 = Mathf.Sin(t1);
                GL.Vertex3(cx + c0 * ri, cy + s0 * ri, 0); GL.Vertex3(cx + c0 * ro, cy + s0 * ro, 0);
                GL.Vertex3(cx + c1 * ro, cy + s1 * ro, 0); GL.Vertex3(cx + c1 * ri, cy + s1 * ri, 0);
            }
            GL.End();
        }
        static void Pie(Vector2 c, float r, float a0, float a1, Color col) => Arc(c.x, c.y, r * 0.5f, r, a0, a1, col);
        static void Disc(float cx, float cy, float r, Color col)
        {
            GL.Begin(GL.TRIANGLES); GL.Color(col);
            const int n = 32;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * Mathf.PI * 2f / n, a1 = (i + 1) * Mathf.PI * 2f / n;
                GL.Vertex3(cx, cy, 0); GL.Vertex3(cx + Mathf.Cos(a0) * r, cy + Mathf.Sin(a0) * r, 0); GL.Vertex3(cx + Mathf.Cos(a1) * r, cy + Mathf.Sin(a1) * r, 0);
            }
            GL.End();
        }
        static void RoundRect(Rect b, float rad, Color col)
        {
            GL.Begin(GL.QUADS); GL.Color(col);
            GL.Vertex3(b.x + rad, b.y, 0); GL.Vertex3(b.xMax - rad, b.y, 0); GL.Vertex3(b.xMax - rad, b.yMax, 0); GL.Vertex3(b.x + rad, b.yMax, 0);
            GL.Vertex3(b.x, b.y + rad, 0); GL.Vertex3(b.x + rad, b.y + rad, 0); GL.Vertex3(b.x + rad, b.yMax - rad, 0); GL.Vertex3(b.x, b.yMax - rad, 0);
            GL.Vertex3(b.xMax - rad, b.y + rad, 0); GL.Vertex3(b.xMax, b.y + rad, 0); GL.Vertex3(b.xMax, b.yMax - rad, 0); GL.Vertex3(b.xMax - rad, b.yMax - rad, 0);
            GL.End();
            Disc(b.x + rad, b.y + rad, rad, col); Disc(b.xMax - rad, b.y + rad, rad, col); Disc(b.x + rad, b.yMax - rad, rad, col); Disc(b.xMax - rad, b.yMax - rad, rad, col);
        }
    }
}
