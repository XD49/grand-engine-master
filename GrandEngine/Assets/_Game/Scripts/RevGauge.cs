using UnityEngine;

namespace GrandEngine
{
    // Director 2026-12-02 (locked): rev goes on a big Lab-style tachometer drawn as HUD near the player, because in the
    // F camera's REV view the lever box dial (which stays HEAT) can't be seen. A copy of the Mechanic Lab's gauge
    // (studio.html drawSound "tachometer" + drawLights / lightsState), with the Lab's dark-theme colours and proportions:
    //   track 270 deg (canvas angle 0.75 pi .. 2.25 pi), --sunk, 12 wide; red 0.95..1 (--bad, 50%); the green window
    //   centre +- half (--ok, 55%, 12 wide) and the perfect core (--ok, 16 wide); rpm numbers x100 at R-22;
    //   needle = rev x, redrawn every frame, no smoothing (--accent, 4 wide, to R-6); the gear number under it;
    //   10 shift lights below (green x6, yellow, then blue in the window, white/blue blink on perfect, all red over).
    // Shows while the engine burns (and so on the Rev Bench), not in Fight mode. Replaces HudBurn's small rev bar.
    public class RevGauge : MonoBehaviour
    {
        public static bool Shown;
        static Material mat;
        Vector2 anchor; bool placed;

        // the Lab's dark theme
        static readonly Color Panel = Hex(0x1c2026), Sunk = Hex(0x252a31), Line = Hex(0x343a43), Fg = Hex(0xe6e8eb), Muted = Hex(0x9aa3ae);
        static readonly Color Ok = Hex(0x6cc08e), Bad = Hex(0xef7c6f), Accent = Hex(0xf08a3e);
        static readonly Color LedG = Hex(0x3fb96b), LedY = Hex(0xe8b923), LedB = Hex(0x3f8cff), LedW = Color.white, LedR = Hex(0xe5483b);
        static Color Hex(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f);

        static EnginePreset preset;
        static EnginePreset P => preset ??= EnginePreset.I6().Scaled(DraftOne.Size, DraftOne.Fast);

        // A1: after a run (or a stall) the gauge stays up while the engineer is at the engine and the heat is still falling
        // 12-06 UI bug fix: at the lever (smelter: seated), or after a run near the engine; not while lit and walking about
        public static bool ShowFor(EngineCore e) => e != null && (e.AtLever || !e.Running && AfterRun(e)) && !Fight.On && !TestMapsMenu.Open;
        static bool AfterRun(EngineCore e) => e.EverLit && e.H > 0f && Engineer.I != null && e.InReach(Engineer.I.transform.position);
        static float A(float x) => Mathf.PI * (0.75f + 1.5f * Mathf.Clamp(x, EngineCore.MinRev, 1.08f)); // Lab: A(x), canvas angle (y down); A1: below the idle mark down to 0 rpm

        void OnGUI()
        {
            var e = EngineCore.I;
            Shown = ShowFor(e) && !RevScreen.On; // the revving screen's own REV gauge replaces the tachometer in the REV view
            if (!Shown) { placed = false; return; }
            float R = Mathf.Round(Screen.height * 0.115f), k = R / 120f; // the Lab: R = 0.4 x 300 = 120
            float bw = R * 2.7f, bh = R * 2.4f + 40f * k;
            // near the player: beside them, towards the middle of the screen (in the REV view they stand at the right edge)
            Vector2 want = new Vector2(Screen.width * 0.5f, Screen.height * 0.6f);
            var cam = Camera.main; var en = Engineer.I;
            if (cam && en)
            {
                var sp = cam.WorldToScreenPoint(en.transform.position + Vector3.up * 1.2f);
                if (sp.z > 0f)
                {
                    float px = sp.x, py = Screen.height - sp.y, side = px > Screen.width * 0.5f ? -1f : 1f;
                    want = new Vector2(px + side * (bw * 0.5f + R * 0.45f), py);
                }
            }
            want.x = Mathf.Clamp(want.x, bw * 0.5f + 12f, Screen.width - bw * 0.5f - 12f);
            want.y = Mathf.Clamp(want.y, bh * 0.5f + 230f * Mathf.Max(1f, Screen.height / 1080f), Screen.height - bh * 0.5f - 90f * k);
            anchor = placed ? Vector2.Lerp(anchor, want, 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime)) : want; // only the box glides; the needle never does
            placed = true;
            var box = new Rect(Mathf.Round(anchor.x - bw * 0.5f), Mathf.Round(anchor.y - bh * 0.5f), bw, bh);
            float cx = box.center.x, cy = box.y + R * 1.22f;

            float h = e.WinHalf, c = e.WinCenter, x = e.GaugeRev, pf = EngineTree.PerfectFrac;
            if (Event.current.type == EventType.Repaint)
            {
                if (!Begin()) return;
                RoundRect(box, 10f * k, Panel); // opaque like the Lab's canvas
                Arc(cx, cy, R, 12f * k, A(EngineCore.MinRev), A(1f), Sunk);
                Arc(cx, cy, R, 12f * k, A(0.95f), A(1f), new Color(Bad.r, Bad.g, Bad.b, 0.5f));
                Arc(cx, cy, R, 12f * k, A(c - h), A(c + h), new Color(Ok.r, Ok.g, Ok.b, 0.55f));
                Arc(cx, cy, R, 16f * k, A(c - h * pf), A(c + h * pf), Ok);
                float an = A(x);
                Seg(cx, cy, cx + Mathf.Cos(an) * (R - 6f * k), cy + Mathf.Sin(an) * (R - 6f * k), 4f * k, Accent);
                Disc(cx, cy, 5f * k, Accent);
                // the shift lights (Lab .lights: 10 x 22 px, gap 7)
                int n; char m; Lights(x, c, h, pf, out n, out m);
                bool blink = Mathf.FloorToInt(Time.time * 14f) % 2 == 0;
                float d = 22f * k, gap = 7f * k, lx = cx - (10 * d + 9 * gap) / 2f + d / 2f, ly = box.yMax - 20f * k - d / 2f;
                for (int i = 0; i < 10; i++)
                {
                    Color col; bool lit = true;
                    if (m == 'r') col = LedR; else if (m == 'b') col = LedB; else if (m == 'w') col = blink ? LedW : LedB;
                    else if (i < n) col = i < 6 ? LedG : LedY; else { col = Sunk; lit = false; }
                    float ox = lx + i * (d + gap);
                    if (lit) Disc(ox, ly, d * 0.5f + 5f * k, new Color(col.r, col.g, col.b, 0.3f)); // the CSS glow
                    Disc(ox, ly, d * 0.5f, lit ? col : Line);
                    if (!lit) Disc(ox, ly, d * 0.5f - 1f, col);
                }
                GL.PopMatrix();
            }
            // numbers: rpm x100 inside the ring (Lab: U = 100 for this engine), the gear under the needle
            var num = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(9, Mathf.RoundToInt(11f * k)), alignment = TextAnchor.MiddleCenter };
            num.normal.textColor = Muted;
            float U = P.red >= 2000f ? 1000f : P.red >= 200f ? 100f : 10f;
            for (int i = 0; i <= Mathf.FloorToInt(P.red / U); i++)
            {
                float xv = (i * U - P.idle) / (P.red - P.idle); if (xv < EngineCore.MinRev - 0.02f) continue;
                float an = A(xv), tx = cx + Mathf.Cos(an) * (R - 22f * k), ty = cy + Mathf.Sin(an) * (R - 22f * k);
                GUI.Label(new Rect(tx - 15f * k, ty - 9f * k, 30f * k, 18f * k), i.ToString(), num);
            }
            var gear = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(30f * k), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            gear.normal.textColor = Fg;
            int g = e.Gear;
            GUI.Label(new Rect(cx - 40f * k, cy + R * 0.55f - 20f * k, 80f * k, 40f * k), g.ToString(), gear);
            var sub = new GUIStyle(num) { fontSize = Mathf.Max(9, Mathf.RoundToInt(12f * k)) };
            GUI.Label(new Rect(cx - 80f * k, cy + R * 0.55f + 10f * k, 160f * k, 18f * k), "x" + U + " rpm · gear", sub);
        }

        // Lab lightsState: n lit (0..10) climbing to the window, or a mode: r over, b in the window, w perfect
        public static void Lights(float x, float c, float h, float pf, out int n, out char m)
        {
            n = 0; m = ' ';
            if (x >= c + h) { n = 10; m = 'r'; return; }
            if (x >= c - h) { n = 10; m = Mathf.Abs(x - c) <= h * pf ? 'w' : 'b'; return; }
            n = Mathf.Clamp(Mathf.FloorToInt((x - (c - h - 0.3f)) / 0.3f * 10f), 0, 10);
        }

        // ---- GL drawing in GUI pixel space (y down)
        static bool Begin()
        {
            if (!mat)
            {
                var sh = Shader.Find("Hidden/Internal-Colored"); if (!sh) return false;
                mat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
                mat.SetInt("_ZWrite", 0);
                mat.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
            }
            mat.SetPass(0);
            GL.PushMatrix();
            GL.LoadPixelMatrix(0f, Screen.width, Screen.height, 0f); // top = 0: the same y-down space as GUI and the Lab's canvas
            return true;
        }

        static void Arc(float cx, float cy, float r, float w, float a0, float a1, Color col)
        {
            if (a1 <= a0) return;
            int segs = Mathf.Max(2, Mathf.CeilToInt((a1 - a0) / (Mathf.PI * 2f) * 96f));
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

        static void Seg(float x0, float y0, float x1, float y1, float w, Color col)
        {
            var d = new Vector2(x1 - x0, y1 - y0).normalized; var nrm = new Vector2(-d.y, d.x) * (w * 0.5f);
            GL.Begin(GL.QUADS); GL.Color(col);
            GL.Vertex3(x0 + nrm.x, y0 + nrm.y, 0); GL.Vertex3(x1 + nrm.x, y1 + nrm.y, 0);
            GL.Vertex3(x1 - nrm.x, y1 - nrm.y, 0); GL.Vertex3(x0 - nrm.x, y0 - nrm.y, 0);
            GL.End();
        }

        static void Disc(float cx, float cy, float r, Color col)
        {
            GL.Begin(GL.TRIANGLES); GL.Color(col);
            const int n = 28;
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
            Q(b.x + rad, b.y, b.xMax - rad, b.yMax); Q(b.x, b.y + rad, b.x + rad, b.yMax - rad); Q(b.xMax - rad, b.y + rad, b.xMax, b.yMax - rad);
            GL.End();
            Disc(b.x + rad, b.y + rad, rad, col); Disc(b.xMax - rad, b.y + rad, rad, col); Disc(b.x + rad, b.yMax - rad, rad, col); Disc(b.xMax - rad, b.yMax - rad, rad, col);
        }
        static void Q(float x0, float y0, float x1, float y1) { GL.Vertex3(x0, y0, 0); GL.Vertex3(x1, y0, 0); GL.Vertex3(x1, y1, 0); GL.Vertex3(x0, y1, 0); }
    }
}
