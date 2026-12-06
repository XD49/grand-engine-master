using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v6.1 burn UI, modelled on the Design Studio combo toy: readouts with fire bands behind them,
    // a ladder, an honest heat dial (the ceiling is always inside the red), the fuel line, and the
    // carried stack fanned out as cards you click to feed.
    public partial class Hud
    {
        struct Fx { public Vector2 p, v; public float t, life, r; public int kind; } // kind 0 fire, 1 blue, 2 smoke
        readonly List<Fx> fx = new List<Fx>();
        float flameT, emberAcc;
        int prevStreak;
        Rect fireBase; // where the flames stand (set each frame by the panel)
        static Texture2D softTex, tongueTex, dialTex, roundTex;
        static float dialRatio = -1;

        static Texture2D MakeTex(int w, int h, System.Func<int, int, Color> f)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t.SetPixel(x, y, f(x, y));
            t.Apply();
            return t;
        }

        // redFrac < 0: only the shared soft/round/tongue textures (HudV1's engine corner). The dial is rebuilt only when the
        // ratio really changes; HudV1 used to pass 0.5 here, so the dial flipped between two ratios and was rebuilt pixel by
        // pixel (and leaked) on every GUI pass of a burn: the ignition 0.5 fps bug (playtest 2026-12-02).
        static void EnsureTex(float redFrac)
        {
            if (!softTex) softTex = MakeTex(64, 64, (x, y) => { float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) / 32f; float a = Mathf.Clamp01(1 - d); return new Color(1, 1, 1, a * a); });
            if (!roundTex) roundTex = MakeTex(64, 64, (x, y) => { float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)); return new Color(1, 1, 1, Mathf.Clamp01(31f - d)); });
            if (!tongueTex) tongueTex = MakeTex(32, 64, (x, y) =>
            {
                float v = y / 63f; // 0 bottom, 1 tip (IMGUI draws textures with y up)
                float half = 0.5f * (1f - Mathf.Pow(v, 1.6f)) * (0.75f + 0.25f * Mathf.Sin(v * 3.1f));
                float dx = Mathf.Abs(x / 31f - 0.5f);
                float a = Mathf.Clamp01((half - dx) * 12f) * (1f - v * 0.85f);
                return new Color(1, 1, 1, a);
            });
            if (redFrac >= 0f && (!dialTex || Mathf.Abs(dialRatio - redFrac) > 0.001f))
            {
                dialRatio = redFrac;
                if (dialTex) Object.Destroy(dialTex);
                dialTex = MakeTex(256, 136, (x, y) =>
                {
                    var c = new Vector2(127.5f, 8f);
                    var d = new Vector2(x, y) - c;
                    float r = d.magnitude;
                    if (d.y < -2f || r > 124f || r < 70f) return Color.clear;
                    float ang = Mathf.Atan2(Mathf.Max(d.y, 0), d.x) * Mathf.Rad2Deg; // 180 left .. 0 right
                    float f = 1f - ang / 180f;
                    Color col = f < redFrac * 0.55f ? new Color(0.35f, 0.75f, 0.35f) : f < redFrac ? new Color(1f, 0.78f, 0.25f) : new Color(0.9f, 0.25f, 0.22f);
                    float edge = Mathf.Clamp01(124f - r) * Mathf.Clamp01(r - 70f);
                    if (r > 118f) col = Color.Lerp(col, new Color(0.85f, 0.85f, 0.85f), 0.85f);
                    col.a = edge;
                    return col;
                });
            }
        }

        void BurnFxUpdate(float dt)
        {
            var e = EngineCore.I;
            int streak = e.Running ? (Tune.Combos ? e.Combos.Streak : e.PerfectStreak) : 0;
            if (prevStreak >= 2 && streak == 0) Spawn(new Vector2(fireBase.center.x, fireBase.y), 26, fireBase.width * 0.6f, 35f, 12f, 1.4f, 40f, 2);
            if (!Tune.Combos && e.Running && streak == 0 && prevStreak >= 2) { brokenAt = Time.unscaledTime; OnceHint("rhythm_broken", "A short shift or an over-rev breaks the rhythm. Clean shifts hold it."); }
            prevStreak = streak;
            int L = e.Running ? e.FireTier : 0;
            if (!Tune.Combos && L > prevFire && e.Running)
            {
                pop = ComboLine.TierName(L); popSub = ""; popColor = TierColor(L); popT = 1.0f; // chained shifts: an L0 word, 1.0 s
                OnceHint("tier" + L, $"{e.PerfectStreak} perfect in a row: +{(Tune.FireYield[L] - 1) * 100:0}% bars, {(Tune.FireSpeed[L] - 1) * 100:0}% faster smelting.");
                ComboBurst();
            }
            prevFire = L;
            ShiftFxUpdate(e);
            if (L > 0)
            {
                flameT += dt;
                emberAcc += new[] { 0f, 14f, 30f, 60f }[L] * dt;
                while (emberAcc >= 1f) { emberAcc -= 1f; Spawn(new Vector2(fireBase.center.x, fireBase.y - 8f), 1, fireBase.width * 0.95f, new[] { 0f, 80f, 120f, 170f }[L], 3.5f, 0.9f, 50f, L == 3 ? 1 : 0); }
            }
            for (int i = fx.Count - 1; i >= 0; i--)
            {
                var p = fx[i];
                p.t += dt;
                if (p.t >= p.life) { fx.RemoveAt(i); continue; }
                p.p += p.v * dt; p.v.x *= 0.97f;
                fx[i] = p;
            }
            if (fx.Count > 900) fx.RemoveRange(0, fx.Count - 900);
        }

        void Spawn(Vector2 at, int n, float spread, float up, float r, float life, float vx, int kind)
        {
            float s = Screen.height / 1080f;
            for (int i = 0; i < n; i++)
                fx.Add(new Fx
                {
                    p = at + new Vector2((Random.value - 0.5f) * spread, (Random.value - 0.5f) * 20f * s),
                    v = new Vector2((Random.value - 0.5f) * vx * s * 1.5f, -up * s * 1.5f * (0.6f + Random.value * 0.8f)),
                    life = life * (0.6f + Random.value * 0.8f), r = r * s * 1.5f * (0.6f + Random.value * 0.8f), kind = kind
                });
        }

        // v7.3: the smelting queue in one or two lines
        public static string QueueText(EngineCore e)
        {
            if (EngineCore.Continuous) return e.Running ? "Burning: the ore smelts into bars as it burns.\nAt the lever: hold Q, press E in the green, HOLD F to ship." : e.NeedsCrank ? "Cold: crank it at the lever (F)." : "Load coal and ore, then light it at the lever (F)."; // audit B14
            if (e.Smelting)
            {
                var b = e.queue[0];
                return $"Smelting {b.made}/{b.bars.Count} bars, {e.QueueLeft:0}s left   queue {e.queue.Count}/{GameState.QueueCap + EngineTree.QueueBonus}" + (e.HotLevel > 0 ? $"   HOT x{e.HotMult(e.HotLevel):0.00}" : "")
                    + (e.QueueFull ? "\nQueue full: wait for a batch, then ignite" : "\nIgnite again now: the next batch stays hot");
            }
            if (e.Running) return "Burning: shift in the window, HOLD F to ship.\nThe ore smelts into bars after you ship.";
            if (e.Warm) return $"Warm: ignite within {e.CoolIn:0}s to stay hot\n(next batch x{e.HotMult(e.HotNext):0.00} bars)";
            return "Cold. Load coal + ore, ignite and ship:\nthe ore smelts into bars over time.";
        }

        int prevFire;

        // v7.4 B/C helpers
        public static string BarName(OreType bar) => bar == OreType.IronBar ? "IRON BARS" : bar == OreType.CopperBar ? "COPPER BARS" : "AURITE";
        public static string MilestoneText()
        {
            var sb = new System.Text.StringBuilder("Milestones ");
            string[] n = { "Fe", "Cu", "Au" };
            for (int f = 0; f < 3; f++)
            {
                int nx = GameState.NextMilestone(f);
                sb.Append($"  {n[f]} x{GameState.BarMult(f)} " + (nx > 0 ? $"{GameState.Smelted[f]}/{nx}" : "max"));
            }
            return sb.ToString();
        }
        float shownShipped; int shownStage = -1;
        struct Floater { public string t; public float age, dx; }
        readonly System.Collections.Generic.List<Floater> floats = new System.Collections.Generic.List<Floater>();
        long floatSum;
        void AddFloat(long v)
        {
            // bars come fast: merge what lands within 0.3 s into one "+N"
            if (floats.Count > 0 && floats[floats.Count - 1].age < 0.3f) { var f = floats[floats.Count - 1]; floatSum += v; f.t = $"+{floatSum:N0}"; floats[floats.Count - 1] = f; return; }
            floatSum = v; floats.Add(new Floater { t = $"+{v:N0}", age = 0, dx = Random.Range(-14f, 14f) });
            if (floats.Count > 12) floats.RemoveAt(0);
        }
        void DrawFloats(Vector2 at, float s)
        {
            var st = GS(mid, alignment: TextAnchor.MiddleCenter, fontSize: Mathf.RoundToInt(22 * s));
            for (int i = floats.Count - 1; i >= 0; i--)
            {
                var f = floats[i];
                if (Event.current.type == EventType.Repaint) { f.age += Time.unscaledDeltaTime; floats[i] = f; }
                if (f.age > 1.2f) { floats.RemoveAt(i); continue; }
                float k = f.age / 1.2f;
                st.normal.textColor = new Color(1f, 0.85f, 0.35f, 1f - k * k);
                GUI.Label(new Rect(at.x - 60 * s + f.dx * s, at.y - 6 * s - k * 34 * s, 120 * s, 28 * s), f.t, st);
            }
        }
        void ComboBurst()
        {
            int L = EngineCore.I.FireTier;
            Spawn(new Vector2(fireBase.center.x, fireBase.y - 40f * Screen.height / 1080f), 18 + Mathf.Max(1, L) * 14, fireBase.width * 0.5f, 90f, 3f + L, 0.8f, 260f, L == 3 ? 1 : 0);
        }

        static void Tint(Rect r, Texture t, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, t); GUI.color = o; }

        void FlameBand(float x0, float x1, float baseY, float h, int layer, Color c)
        {
            if (h <= 0) return;
            int n = Mathf.Max(3, Mathf.RoundToInt((x1 - x0) / (22f * Screen.height / 1080f)));
            float sw = (x1 - x0) / n;
            for (int i = 0; i < n; i++)
            {
                float nz = 0.5f + 0.25f * Mathf.Sin(i * 1.7f + flameT * 7f + layer * 2.1f) + 0.25f * Mathf.Sin(i * 0.63f - flameT * 5.3f + layer);
                float ph = h * (0.35f + 0.65f * nz), lean = Mathf.Sin(flameT * 3f + i + layer) * sw * 0.25f;
                Tint(new Rect(x0 + i * sw - sw * 0.35f + lean, baseY - ph, sw * 1.7f, ph), tongueTex, c);
            }
        }

        static Color FireCol(int L, int layer)
        {
            if (L == 3) return layer == 0 ? new Color(0.16f, 0.43f, 0.9f, 0.9f) : layer == 1 ? new Color(0.27f, 0.67f, 1f, 0.95f) : new Color(0.78f, 0.94f, 1f, 1f);
            return layer == 0 ? new Color(0.78f, 0.16f, 0.04f, 0.9f) : layer == 1 ? new Color(0.96f, 0.43f, 0.08f, 0.95f) : new Color(1f, 0.86f, 0.35f, 1f);
        }

        void Box(Rect r, string label, string value, GUIStyle valStyle, Color valColor, string sub = null, Color? subColor = null)
        {
            var ls = GS(small, fontSize: Mathf.RoundToInt(small.fontSize * 0.8f), fontStyle: FontStyle.Bold);
            ls.normal.textColor = new Color(0.75f, 0.75f, 0.78f);
            GUI.Label(new Rect(r.x, r.y, r.width, r.height * 0.3f), label.ToUpper(), ls);
            var vs = GS(valStyle, alignment: TextAnchor.UpperLeft, wordWrap: false);
            vs.normal.textColor = valColor;
            // halo so numbers stay readable over the flames
            var halo = GS(vs); halo.normal.textColor = new Color(0.08f, 0.08f, 0.1f, 0.85f);
            var vr = new Rect(r.x, r.y + r.height * 0.28f, r.width, r.height * 0.55f);
            foreach (var o in new[] { new Vector2(-2, 0), new Vector2(2, 0), new Vector2(0, -2), new Vector2(0, 2) }) GUI.Label(new Rect(vr.x + o.x, vr.y + o.y, vr.width, vr.height), value, halo);
            GUI.Label(vr, value, vs);
            if (sub != null)
            {
                var ss = GS(ls); ss.normal.textColor = subColor ?? ls.normal.textColor;
                Fill(new Rect(r.x - 2, r.yMax - r.height * 0.22f, r.width + 4, r.height * 0.25f), new Color(0.06f, 0.05f, 0.05f, 0.78f)); // v7.3: readable over the flames
                GUI.Label(new Rect(r.x, r.yMax - r.height * 0.22f, r.width, r.height * 0.25f), sub, ss);
            }
        }

        // smelter (spec v02 HUD): one line: "BONUS 94% 2:14" / "BASE 60% 3:40" / "COLD: crank it", the bars a minute, why it waits.
        // While charging (stepped in, heat over idle) a second line shows the % this ship would get: the bet in plain view.
        void SmeltLine(EngineCore e, float s, float W, float H)
        {
            var st = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(20 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            bool cold = e.NeedsCrank;
            string t = cold ? "COLD: crank it   tap F at the lever" + (e.Crank.Taps > 0 ? $"   ({e.Crank.Taps} taps)" : "")
                : e.StageLine + (e.SmeltPause != "" ? "   " + e.SmeltPause : $"   ~{e.BarsPerMinNow:0} bars/min   {e.ForgeIn} ore in the trays   coal {e.Count}");
            if (e.MeltCool > 0f) t += $"   NO REVS {e.MeltCool:0}s";
            st.normal.textColor = cold ? new Color(0.6f, 0.8f, 1f) : e.SmeltPause != "" ? new Color(1f, 0.6f, 0.3f) : e.Stage == SmeltStage.Bonus ? new Color(1f, 0.85f, 0.4f) : new Color(1f, 0.8f, 0.6f);
            var r = new Rect(W / 2f - 420 * s, H * 0.62f, 840 * s, 30 * s);
            Fill(r, new Color(0f, 0f, 0f, 0.55f));
            if (!cold && e.StageLen > 0f) Fill(new Rect(r.x, r.yMax - 4 * s, r.width * Mathf.Clamp01(e.StageLeft / e.StageLen), 4 * s), e.Stage == SmeltStage.Bonus ? new Color(1f, 0.75f, 0.2f, 0.9f) : new Color(0.8f, 0.5f, 0.3f, 0.9f));
            if (cold) Fill(new Rect(r.x, r.yMax - 4 * s, r.width * Mathf.Clamp01(e.Crank.Spin / Mathf.Max(0.05f, Knobs.Get("jump_crank_catch", 0.6f))), 4 * s), new Color(0.5f, 0.8f, 1f, 0.9f)); // the spin creeping to the catch mark (no odds)
            GUI.Label(r, t, st);
            if (!e.Running || !Engineer.Seated) return;
            float pct = e.ShipPctNow;
            var r2 = new Rect(r.x, r.yMax + 4 * s, r.width, 26 * s);
            Fill(r2, new Color(0f, 0f, 0f, 0.55f));
            string t2 = pct <= 0f ? "SHIP NOW: no bonus   rev past half charge (Q + E)" : $"SHIP NOW: BONUS {Mathf.RoundToInt(pct * 100)}% for {EngineCore.Clock(e.ShipTimerNow)}" + (e.Stage == SmeltStage.Bonus && e.ShipTimerNow <= e.StageLeft ? "   (shorter than the running bonus)" : "   hold F");
            st.fontSize = Mathf.RoundToInt(17 * s); st.normal.textColor = e.InRed ? new Color(1f, 0.4f, 0.3f) : new Color(1f, 0.8f, 0.45f);
            GUI.Label(r2, t2, st);
        }

        // lean HUD (4a stall / 4b crank): cold at the lever: an empty spin bar that fills toward the catch, 6 pips for taps in time
        // with the chuff; the prompt band says "F Crank". The tip about the chuff is a once-hint.
        void CrankBar(EngineCore e, Engineer en, float s, float W, float H)
        {
            bool shot = HudShot.On && HudShot.Crank; // HUD shots: the spin bar forced on
            if (chuffPill == 1 && Time.frameCount - chuffFrame > 2) chuffPill = 2; // the first crank ended: the hint is gone for good
            if (!en || Fight.On) return;
            if (!shot && (!EngineCore.Continuous || !e.NeedsCrank)) return;
            var p = en.transform.position;
            if (!shot && !(Layout.IgniteOnDeck ? Layout.AtLever(p) : e.InReach(p))) return;
            if (!shot && Power.Frozen && e.ZeroNeed > 0) return; // frozen: the spin bar waits for freeze step 2 (the coal is in)
            EnsureTex(-1f); LeanTex();
            // Lean HUD build sheet v01 (px at 960 high): panel 764,582-1284,644; bar 774-1274 x 14 at y 594; 6 pips of 14 px at y 620
            float k = H / 960f;
            var r = new Rect(W / 2f - 260f * k, 582f * k, 520f * k, 62f * k);
            uiRects.Add(r);
            Panel9(r, tPanel, ref panelStyle, CPanel, Color.white);
            var tr = new Rect(W / 2f - 250f * k, 594f * k, 500f * k, 14f * k);
            Fill(tr, CSteelLo);
            Fill(new Rect(tr.x, tr.y, tr.width * Mathf.Clamp01((shot ? HudShot.Spin : e.Crank.Spin) / Mathf.Max(0.05f, Knobs.Get("jump_crank_catch", 0.6f))), tr.height), CRingIce);
            int lit = Mathf.Min(6, shot ? HudShot.InTime : e.Crank.InTime); float d = 14f * k;
            for (int i = 0; i < 6; i++)
            {
                float cx = tr.x + tr.width * (i + 0.5f) / 6f;
                GUI.color = i < lit ? CAccent : A(CSteelHi, 0.35f);
                GUI.DrawTexture(new Rect(cx - d / 2f, 620f * k, d, d), roundTex);
            }
            GUI.color = Color.white;
            // HUD shots check #4, Lead call: "Tap with the chuff" is a once-only hint pill on the first crank of a world (max 8 s), gone when
            // that crank ends. It sits under the spin bar: the sheet's pill slot (y 752) is under the crank's key prompt band.
            if (!shot) { if (chuffPill == 0) { chuffPill = 1; chuffT0 = Time.unscaledTime; } chuffFrame = Time.frameCount; }
            if (shot || chuffPill == 1 && Time.unscaledTime - chuffT0 < 8f)
            {
                const string t = "Tap with the chuff for more spin";
                var pst = T9(24, CCellFull, false, TextAnchor.MiddleCenter);
                float tw = pst.CalcSize(new GUIContent(t)).x;
                var pr = new Rect(W / 2f - tw / 2f - 18f * k, 654f * k, tw + 36f * k, 40f * k);
                Fill(pr, CPanel); GUI.Label(pr, t, pst);
            }
        }
        static int chuffPill, chuffFrame; static float chuffT0; // 0 not yet, 1 showing (the first crank), 2 done for this session

        void BurnUI(EngineCore e, Engineer en, float s, float W, float H)
        {
            EnsureTex(e.RedStart / e.RedEnd);
            var cl = e.Combos;
            int L = e.FireTier;
            float pw = Mathf.Min(720 * s, W - 2 * 700 * s * 0.62f), px = W / 2 - pw / 2;
            pw = Mathf.Max(pw, 640 * s); px = W / 2 - pw / 2;
            var panel = Panel(new Rect(px, 12 * s, pw, (Tune.Combos ? 318 : 272) * s));
            if (L > 0) Fill(panel, L == 3 ? new Color(0.15f, 0.35f, 0.8f, 0.12f) : new Color(0.9f, 0.4f, 0.1f, 0.10f));
            // border glow when on fire
            if (L > 0) { var bc = L == 3 ? new Color(0.3f, 0.6f, 1f, 0.9f) : new Color(0.91f, 0.54f, 0.11f, 0.9f); Fill(new Rect(panel.x, panel.y, panel.width, 2 * s), bc); Fill(new Rect(panel.x, panel.yMax - 2 * s, panel.width, 2 * s), bc); Fill(new Rect(panel.x, panel.y, 2 * s, panel.height), bc); Fill(new Rect(panel.xMax - 2 * s, panel.y, 2 * s, panel.height), bc); }

            float x = panel.x + 14 * s, y = panel.y + 10 * s, w = panel.width - 28 * s;
            var readRect = new Rect(x, y, w, 78 * s);
            fireBase = new Rect(panel.x + 4 * s, readRect.yMax + 4 * s, panel.width - 8 * s, 1);

            // fire behind the readouts
            if (L > 0)
            {
                float gh = (40 + L * 45) * s;
                for (int i = 0; i < 8; i++) Fill(new Rect(panel.x, fireBase.y - gh * (i + 1) / 8f, panel.width, gh / 8f), L == 3 ? new Color(0.24f, 0.63f, 1f, (0.12f + L * 0.08f) * (1 - i / 8f)) : new Color(1f, 0.47f, 0.12f, (0.12f + L * 0.08f) * (1 - i / 8f)));
                float fh = new[] { 0f, 22f, 40f, 62f }[L] * s * 1.4f;
                for (int layer = 0; layer < 3; layer++) FlameBand(fireBase.x, fireBase.xMax, fireBase.y, fh * new[] { 1f, 0.72f, 0.45f }[layer], layer, FireCol(L, layer));
            }
            // particles (embers, sparks, smoke)
            foreach (var p in fx)
            {
                float k = p.t / p.life;
                Color c = p.kind == 2 ? new Color(0.55f, 0.55f, 0.55f, 0.45f * (1 - k * k))
                    : p.kind == 1 ? Color.Lerp(new Color(0.75f, 0.95f, 1f), new Color(0.2f, 0.45f, 1f), k)
                    : Color.Lerp(new Color(1f, 0.95f, 0.6f), new Color(0.95f, 0.25f, 0.05f), k);
                if (p.kind != 2) c.a = 0.95f * (1 - k * k);
                float rr = Mathf.Max(1, p.r * (p.kind == 2 ? 0.7f + k : 1 - k * 0.5f));
                Tint(new Rect(p.p.x - rr, p.p.y - rr, rr * 2, rr * 2), softTex, c);
            }

            // readouts
            float bw = w / 4f;
            // chained shifts: the ratio rolls up over 0.25 s and pops to 1.12x for 0.12 s (a new shift snaps and rolls again)
            float rollK = Mathf.Clamp01((Time.unscaledTime - rollAt) / 0.25f);
            float shownMult = Mathf.Lerp(rollFrom, e.Multiplier, rollK);
            float popK = Time.unscaledTime - rollAt < 0.12f ? 1.12f : 1f;
            var multStyle = GS(big, fontSize: Mathf.RoundToInt(46 * s * popK));
            Box(new Rect(x, y, bw - 8 * s, 78 * s), "Ratio", $"x{shownMult:0.##}", multStyle, Color.Lerp(new Color(0.94f, 0.48f, 0.23f), Color.white, 1f - rollK));
            var numStyle = GS(mid, fontSize: Mathf.RoundToInt(30 * s));
            Box(new Rect(x + bw, y, bw - 8 * s, 78 * s), "Forges if shipped now", $"{e.ForgePreview} bars", numStyle, Color.white, Tune.Combos ? $"from {e.ForgeIn} ore   stage +{e.Projected:N0}" : $"{e.ForgeIn} ore  +{e.ForgeValue:N0} score");
            var stStyle = GS(numStyle);
            if (L >= 2) stStyle.fontSize = Mathf.RoundToInt(stStyle.fontSize * (1f + 0.06f * Mathf.Abs(Mathf.Sin(Time.time * 26f))));
            if (Tune.Combos) Box(new Rect(x + bw * 2, y, bw - 8 * s, 78 * s), "Fire streak", cl.Streak > 1 ? $"{cl.Streak} (+{(cl.Streak - 1) * 10}%)" : $"{cl.Streak}", stStyle, TierColor(L), ComboLine.TierName(L), TierColor(L));
            else
            {
                int nextAt = L < (EngineTree.WhiteHeat ? 4 : 3) ? Tune.FireAt[L + 1] : 0;
                Box(new Rect(x + bw * 2, y, bw - 8 * s, 78 * s), "Perfect streak", $"{e.PerfectStreak}", stStyle, L > 0 ? TierColor(L) : Color.white,
                    L > 0 ? ComboLine.TierName(L) + $" +{(Tune.FireYield[L] - 1) * 100:0}% bars" : $"{nextAt} in a row: fire", L > 0 ? TierColor(L) : (Color?)null);
            }
            Box(new Rect(x + bw * 3, y, bw - 8 * s, 78 * s), "Coal left", $"{e.Count}", numStyle, Color.white, e.Count == 0 ? "empty: feed coal" : $"dry in {Mathf.Max(0, e.StarveIn):0}s");
            y += 84 * s;

            // chained shifts (Art fix 3): the firing-order row (1-3-4-2) and the grade tag in a fixed slot beside it
            FiringRow(new Rect(x, y - 2 * s, 150 * s, 26 * s), s);
            GradeTag(new Rect(x + 170 * s, y - 10 * s, w - 170 * s, 40 * s), e, s);
            y += 30 * s;

            // honest heat dial
            var dial = new Rect(x, y, 200 * s, 106 * s);
            GUI.DrawTexture(dial, dialTex);
            float ringA = 1f - (Time.unscaledTime - ringAt) / 0.3f; // a perfect: a gold ring outside the arc, 0.3 s
            if (ringA > 0f) Border(new Rect(dial.x - 6 * s, dial.y - 6 * s, dial.width + 12 * s, dial.height + 12 * s), 3 * s, A(CBrass, ringA));
            float hv = Mathf.Clamp01(e.Heat / e.RedEnd);
            var pivot = new Vector2(dial.center.x, dial.yMax - dial.height * 8f / 136f);
            var m0 = GUI.matrix;
            GUIUtility.RotateAroundPivot(-90f + 180f * hv, pivot);
            Fill(new Rect(pivot.x - 3 * s, pivot.y - 86 * s, 6 * s, 86 * s), new Color(0.12f, 0.12f, 0.13f));
            GUI.matrix = m0;
            Tint(new Rect(pivot.x - 11 * s, pivot.y - 11 * s, 22 * s, 22 * s), roundTex, new Color(0.12f, 0.12f, 0.13f));
            var hs = GS(small, alignment: TextAnchor.UpperCenter, fontStyle: FontStyle.Bold, wordWrap: false);
            hs.normal.textColor = e.InRed ? new Color(1f, 0.4f, 0.35f) : Color.white;
            hs.alignment = TextAnchor.UpperLeft;
            GUI.Label(new Rect(dial.x, dial.yMax + 2 * s, 420 * s, 22 * s), e.InRed ? "IN THE RED: pays x2. How far can it go?" : "HEAT: nothing melts below the red", hs);

            // right of the dial: fuel line, arm, controls
            float rx = dial.xMax + 18 * s, rw = panel.xMax - rx - 14 * s, ry = y;
            var lab = GS(small, fontSize: Mathf.RoundToInt(small.fontSize * 0.8f), fontStyle: FontStyle.Bold); lab.normal.textColor = new Color(0.75f, 0.75f, 0.78f);
            if (Tune.Combos)
            {
                GUI.Label(new Rect(rx, ry, rw, 20 * s), "FUEL LINE (since the last combo)", lab); ry += 20 * s;
                for (int i = 0; i < Combo.LineMax; i++)
                {
                    var c = new Rect(rx + i * 50 * s, ry, 44 * s, 44 * s);
                    Fill(c, new Color(1, 1, 1, 0.06f));
                    if (i < cl.line.Count) Gem(new Rect(c.x + 4 * s, c.y + 4 * s, 36 * s, 36 * s), cl.line[i], s);
                }
                var warn = GS(small); warn.normal.textColor = new Color(1f, 0.6f, 0.4f);
                GUI.Label(new Rect(rx + 4 * 50 * s + 6 * s, ry + 10 * s, rw - 206 * s, 30 * s), cl.line.Count >= Combo.LineMax ? "full: a miss breaks it" : "", warn);
                ry += 52 * s;
                var armSt = GS(small); armSt.normal.textColor = ComboArm.NextReady() != null ? new Color(0.6f, 1f, 0.7f) : new Color(0.75f, 0.75f, 0.78f);
                GUI.Label(new Rect(rx, ry, rw, 22 * s), ArmStatus(), armSt);
                ry += 24 * s;
            }
            else
            {
                GUI.Label(new Rect(rx, ry, rw, 20 * s), RevGauge.Shown ? "SHIFT: hold Q, press E when the needle is in the green" : "SHIFT: hold Q, press E in the orange (gold = perfect)", lab); ry += 26 * s;
            }
            // rev gauge: hold SPACE, let go inside the window (gold core = perfect). Only when the big RevGauge (the Lab's
            // tachometer, near the player) is not showing; it shows for every burn outside Fight mode.
            var gauge = new Rect(rx, ry, rw, 16 * s);
            if (!RevGauge.Shown) {
            Fill(gauge, new Color(1, 1, 1, 0.07f));
            Fill(new Rect(gauge.x + gauge.width * e.WinLo, gauge.y, gauge.width * (e.WinHi - e.WinLo), gauge.height), new Color(0.94f, 0.48f, 0.23f, 0.55f));
            float ph = e.WinHalf * EngineTree.PerfectFrac; // v7.5: the drawn perfect zone matches the real one (Wide throat makes it wider)
            Fill(new Rect(gauge.x + gauge.width * (e.WinCenter - ph), gauge.y, gauge.width * 2f * ph, gauge.height), new Color(1f, 0.85f, 0.3f, 0.85f));
            Fill(new Rect(gauge.x + gauge.width * 0.985f, gauge.y, gauge.width * 0.015f, gauge.height), new Color(1f, 0.25f, 0.2f, 0.9f));
            if (e.Revving || e.Rev > 0) Fill(new Rect(gauge.x + gauge.width * e.Rev - 2 * s, gauge.y - 3 * s, 4 * s, gauge.height + 6 * s), Color.white);
            }
            ry += 20 * s;
            GUI.Label(new Rect(rx, ry, rw, 22 * s), e.Spooling ? "shifting..." : EngineCore.Continuous ? $"Hold Q, press E in the green    HOLD F ship ({Mathf.RoundToInt(e.ShipPctNow * 100)}%)    F / Esc step out" : "HOLD Q rev, E shift    HOLD F ship    V vent", lab);
            if (en.ShipHold > 0) Bar(new Rect(rx, ry + 22 * s, rw, 8 * s), en.ShipHold, new Color(0.4f, 1f, 0.5f));

            // combo pop over the panel
            if (popT > 0)
            {
                float k = Mathf.Clamp01(popT / 0.4f), grow = 1f + 0.25f * Mathf.Clamp01((popT - 1.3f) / 0.3f);
                var c = popColor; c.a = k;
                var st = GS(big, fontSize: Mathf.RoundToInt(44 * s * grow)); st.normal.textColor = c;
                var halo = GS(st); halo.normal.textColor = new Color(0.05f, 0.05f, 0.07f, 0.8f * k);
                float py = panel.yMax + 14 * s + (1.6f - popT) * 14 * s;
                foreach (var o in new[] { new Vector2(-2, 0), new Vector2(2, 0), new Vector2(0, -2), new Vector2(0, 2) }) GUI.Label(new Rect(o.x, py + o.y, W, 60 * s), pop, halo);
                GUI.Label(new Rect(0, py, W, 60 * s), pop, st);
                var st2 = GS(mid, alignment: TextAnchor.MiddleCenter); st2.normal.textColor = new Color(1, 1, 1, k);
                GUI.Label(new Rect(0, py + 52 * s, W, 30 * s), popSub, st2);
            }

            if (Tune.Combos) Codex(cl, s, W);
            ArmPrompt(en, s, W, H);
        }

        void Gem(Rect r, OreType t, float s)
        {
            bool bar = Ore.Processed(t);
            if (bar) { Fill(new Rect(r.x, r.y + r.height * 0.22f, r.width, r.height * 0.56f), Ore.Color(t) * 0.7f); Fill(new Rect(r.x + 3 * s, r.y + r.height * 0.22f + 3 * s, r.width - 6 * s, r.height * 0.56f - 6 * s), Ore.Color(t)); }
            else { Tint(r, roundTex, Ore.Color(t) * 0.7f); Tint(new Rect(r.x + r.width * 0.12f, r.y + r.height * 0.12f, r.width * 0.76f, r.height * 0.76f), roundTex, Ore.Color(t)); }
            var ls = GS(center, fontStyle: FontStyle.Bold, fontSize: Mathf.RoundToInt(15 * s)); ls.normal.textColor = new Color(0, 0, 0, 0.8f);
            GUI.Label(r, Short(t), ls);
        }

        void Codex(ComboLine cl, float s, float W)
        {
            float cw = 430 * s;
            var cr = Panel(new Rect(W - cw - 12 * s, 260 * s, cw, (40 + 46 * Combo.Defs.Count) * s));
            GUI.Label(new Rect(cr.x + 10 * s, cr.y + 6 * s, cw, 26 * s), "COMBOS", mid);
            float cy = cr.y + 38 * s;
            var name = GS(small, fontStyle: FontStyle.Bold);
            var mul = GS(small, fontStyle: FontStyle.Bold, alignment: TextAnchor.UpperRight); mul.normal.textColor = new Color(0.94f, 0.48f, 0.23f);
            var pat = GS(small, fontSize: Mathf.RoundToInt(small.fontSize * 0.85f)); pat.normal.textColor = new Color(0.7f, 0.7f, 0.74f);
            foreach (var d in Combo.Defs)
            {
                var row = new Rect(cr.x + 8 * s, cy, cw - 16 * s, 42 * s);
                bool hot = cl.LastDef == d && popT > 0;
                Fill(row, hot ? new Color(0.94f, 0.48f, 0.23f, 0.35f) : new Color(1, 1, 1, 0.05f));
                GUI.Label(new Rect(row.x + 6 * s, row.y + 2 * s, row.width, 22 * s), d.known ? d.name : "???", name);
                GUI.Label(new Rect(row.x, row.y + 2 * s, row.width - 8 * s, 22 * s), d.known ? $"x{d.mult}" : "", mul);
                GUI.Label(new Rect(row.x + 6 * s, row.y + 21 * s, row.width, 22 * s), d.known ? d.pattern + (d.hits > 0 ? $"   ({d.hits} landed)" : "") : "land it to discover", pat);
                cy += 46 * s;
            }
        }

        // Plan 4 (director 2026-12-02): the burn-time card hand is gone. Only the parked combo arm's prompt is left (Tune.Combos).
        void ArmPrompt(Engineer en, float s, float W, float H)
        {
            if (!Tune.Combos || !EngineCore.I || !EngineCore.I.InReach(en.transform.position)) return;
            float baseY = H - 150 * s - 128 * s;
            bool can = true;
            var ready = ComboArm.NextReady();
            if (ready != null && can)
            {
                var q = GS(mid, alignment: TextAnchor.MiddleCenter, fontSize: Mathf.RoundToInt(28 * s * (1f + 0.08f * Mathf.Sin(Time.time * 9f))));
                q.normal.textColor = new Color(0.55f, 1f, 0.65f);
                GUI.Label(new Rect(0, baseY - 70 * s, W, 40 * s), $"[RIGHT-CLICK]  FIRE THE COMBO ARM: {ready.Loaded.name}", q);
            }
        }
    }
}
