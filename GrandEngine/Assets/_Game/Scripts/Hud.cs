using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Graybox HUD (IMGUI on purpose: throwaway until the fun gate passes).
    // Heat and the ceiling are never shown during a burn; only the black box shows them afterwards.
    public class Hud : MonoBehaviour
    {
        bool shop;
        string flash = "";
        Color flashColor;
        float flashT;
        string pop = "", popSub = ""; Color popColor; float popT;
        GUIStyle big, huge, mid, small, center;
        static readonly List<Rect> uiRects = new List<Rect>();

        // True when the mouse is over a HUD panel (so clicks don't build through it).
        public static bool OverUI(Vector2 mouse)
        {
            var p = new Vector2(mouse.x, Screen.height - mouse.y);
            foreach (var r in uiRects) if (r.Contains(p)) return true;
            return false;
        }

        void Start()
        {
            System.Action<string, Color> f = (s, c) => { flash = s; flashColor = c; flashT = 2.6f; };
            EngineCore.I.Flash = f;
            EngineCore.I.OnShip = p => Shift.I?.Shipped(p);
            if (Shift.I) Shift.I.Flash = f;
            var cl = EngineCore.I.Combos;
            var prevC = cl.OnCombo; var prevB = cl.OnBreak;
            cl.OnCombo = (d, m, bonus, disc) =>
            {
                prevC?.Invoke(d, m, bonus, disc);
                pop = (disc ? "DISCOVERED: " : "") + d.name.ToUpper() + $"  x{m:0.0#}";
                popSub = $"+{bonus:0} fuel    streak {cl.Streak}" + (cl.Tier > 0 ? "  " + ComboLine.TierName(cl.Tier) : "");
                popColor = TierColor(cl.Tier, disc);
                popT = 1.6f;
            };
            cl.OnBreak = () => { prevB?.Invoke(); pop = "STREAK BROKEN"; popSub = "the line overflowed"; popColor = new Color(0.65f, 0.65f, 0.68f); popT = 1.2f; };
        }

        void Update()
        {
            var e = EngineCore.I;
            if (In.Down(K.Confirm)) e.CloseReport();
            if (In.Down(K.Shop)) shop = !shop;
            flashT -= Time.unscaledDeltaTime;
            popT -= Time.unscaledDeltaTime;
        }

        void Styles()
        {
            if (big != null) return;
            float s = Screen.height / 1080f;
            huge = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(84 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            big = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(44 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            mid = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24 * s), fontStyle = FontStyle.Bold };
            small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(18 * s), wordWrap = true };
            center = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter };
            GUI.skin.button.fontSize = Mathf.RoundToInt(18 * s);
        }

        Rect Panel(Rect r) { uiRects.Add(r); Fill(r, new Color(0, 0, 0, 0.45f)); return r; }

        void OnGUI()
        {
            if (Event.current.type == EventType.Layout) uiRects.Clear();
            Styles();
            var e = EngineCore.I;
            var en = Engineer.I;
            var sh = Shift.I;
            var b = Builder.I;
            float s = Screen.height / 1080f;
            float W = Screen.width, H = Screen.height;

            // ---- Top left: shift, quota, omen, streak, wallet
            var tl = Panel(new Rect(12 * s, 12 * s, 430 * s, 232 * s));
            float x = tl.x + 12 * s, y = tl.y + 8 * s, w = tl.width - 24 * s;
            int secs = Mathf.CeilToInt(sh.timeLeft);
            GUI.Label(new Rect(x, y, w, 30 * s), $"SHIFT {sh.index + 1}     {secs / 60}:{secs % 60:00}" + (sh.timeLeft <= 0 && e.Running ? "  (finish the burn)" : ""), mid); y += 32 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), $"Engine hunger: ship {sh.quota:N0}   shipped {sh.shipped:N0}", small); y += 24 * s;
            Bar(new Rect(x, y, w, 12 * s), sh.Progress, sh.Progress >= 1 ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.6f, 0.2f)); y += 18 * s;
            GUI.Label(new Rect(x, y, w, 46 * s), $"Omen: {Omens.Name}. {Omens.Text}", small); y += 46 * s;
            var cl0 = e.Combos;
            string armTxt = cl0.ArmReady ? $"Combo arm READY: {cl0.ArmCombo.name} (Q)" : $"Combo arm loading from belts {cl0.arm.Count}/3";
            GUI.Label(new Rect(x, y, w, 24 * s), armTxt, small); y += 24 * s;
            for (int i = 0; i < 3; i++) Fill(new Rect(x + i * 26 * s, y, 22 * s, 8 * s), i < cl0.arm.Count ? Ore.Color(cl0.arm[i]) : new Color(0, 0, 0, 0.5f));
            y += 12 * s;
            GUI.Label(new Rect(x, y, w, 30 * s), $"Credits {GameState.Credits:N0}    Catalysts {GameState.Catalysts}    Carry {en.carry.Count}/{GameState.Carry}", small);

            // ---- Top right: the engine
            float bw = 400 * s;
            var tr = Panel(new Rect(W - bw - 12 * s, 12 * s, bw, 236 * s));
            x = tr.x + 12 * s; y = tr.y + 8 * s; w = tr.width - 24 * s;
            GUI.Label(new Rect(x, y, w, 28 * s), $"ENGINE  {e.Count}/{GameState.Capacity}   fuel {e.Fuel:0}", mid); y += 30 * s;
            Bar(new Rect(x, y, w, 14 * s), e.Fill, e.Fill >= 1f ? new Color(1f, 0.35f, 0.2f) : new Color(0.25f, 0.8f, 0.85f)); y += 20 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), $"Factory {GameState.ValuePerMinute:N0} value/min (best {GameState.BestPerMinute:N0})    Variety x{e.Variety:0.0} ({e.Distinct} kinds)", small); y += 24 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), $"Catalysts {e.Sockets}/{Tune.Sockets}  x{e.CatalystMult:0.00}    Blast {e.BlastRadius:0} m", small); y += 26 * s;
            for (int i = 0; i < 4; i++)
            {
                string side = i == 0 ? "N" : i == 1 ? "E" : i == 2 ? "S" : "W";
                float cx = x + (i % 2) * (w / 2), cy = y + (i / 2) * 22 * s;
                Fill(new Rect(cx, cy + 4 * s, 12 * s, 12 * s), EngineCore.SideColor(i));
                GUI.Label(new Rect(cx + 16 * s, cy, w / 2 - 16 * s, 22 * s), $"{side} side: {EngineCore.SideName(i)}", small);
            }
            y += 46 * s;
            GUI.Label(new Rect(x, y, w, 50 * s), "Belts feed only their side's ore. Hand-feeding takes anything.", small);

            // ---- Centre: the multiplier during a burn
            if (e.Running)
            {
                float pop = 1f + 0.5f * e.StepPop;
                var st = new GUIStyle(huge) { fontSize = Mathf.RoundToInt(84 * s * pop) };
                st.normal.textColor = Color.Lerp(new Color(1f, 0.75f, 0.3f), Color.white, e.StepPop);
                string m = e.State == EngineState.Spooling ? "PUSHING..." : e.Pushes == 0 ? "BURNING  x1" : $"x{e.Multiplier:0.#}";
                GUI.Label(new Rect(0, 70 * s, W, 110 * s), m, st);
                GUI.Label(new Rect(0, 170 * s, W, 34 * s), $"pays {e.Projected:N0}    next push x{Tune.PushMult(e.Pushes + 1):0.#} costs {e.PushCostNow} fuel    chamber {e.Count}  (dry in {Mathf.Max(0, e.StarveIn):0}s)    vents {e.VentsLeft}", new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter });
                if (en.ShipHold > 0) Bar(new Rect(W / 2 - 120 * s, 210 * s, 240 * s, 12 * s), en.ShipHold, new Color(0.4f, 1f, 0.5f));
                BurnPanel(e, en, s, W, H);
            }

            // ---- Bottom: hotbar, hint, controls
            float hb = 7 * 140 * s;
            var bot = Panel(new Rect(W / 2 - hb / 2, H - 196 * s, hb, 64 * s));
            for (int i = 0; i < 7; i++)
            {
                var k = (BKind)i;
                var r = new Rect(bot.x + i * 140 * s + 4 * s, bot.y + 4 * s, 132 * s, 56 * s);
                if (b.on && b.sel == k) Fill(r, new Color(1f, 0.6f, 0.2f, 0.45f));
                string name = GameState.BNames[i].Replace(" x10", "");
                if (GUI.Button(r, $"{i + 1}  {name}\n{GameState.Stock[i]} in stock")) { b.sel = k; b.on = true; }
            }
            if (b.on) GUI.Label(new Rect(0, H - 226 * s, W, 28 * s), $"BUILD: {GameState.BNames[(int)b.sel].Replace(" x10", "")}  facing {"NESW"[b.dir]}   {b.Status}", new GUIStyle(center) { fontStyle = FontStyle.Bold });

            if (en.MineProgress > 0) Bar(new Rect(W / 2 - 100 * s, H - 124 * s, 200 * s, 10 * s), en.MineProgress, new Color(1f, 0.6f, 0.2f));
            GUI.Label(new Rect(0, H - 110 * s, W, 34 * s), en.Hint, new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter });
            if (!e.Running && en.ShipHold > 0) Bar(new Rect(W / 2 - 100 * s, H - 80 * s, 200 * s, 10 * s), en.ShipHold, new Color(1f, 0.55f, 0.15f));
            string ctrl = e.Running
                ? "At the engine: 1-6 feed one item in order (combos!)    Q fire combo arm    SPACE push    HOLD F ship    V vent    hand feeding and combos add heat; belt fuel adds none"
                : b.on ? "Left-drag lay / place    Right-click pick up    R rotate    1-7 pick    B exit build"
                : "WASD walk    E hand work    B build    TAB shop    HOLD F ignite at engine    C catalyst    Z/X camera    R rotate / right-click pick up under mouse";
            GUI.Label(new Rect(0, H - 70 * s, W, 30 * s), ctrl, center);

            // Hover info for splitters
            if (!b.on && In.MouseGround(out var mp) && Grid.At(Grid.ToTile(mp)) is Splitter so)
            {
                var m = Event.current.mousePosition;
                GUI.Label(new Rect(m.x + 16, m.y, 420 * s, 26 * s), $"Splitter: {so.FilterName}  (click to change)", mid);
            }
            else if (!b.on && In.MouseGround(out var mp2) && Grid.At(Grid.ToTile(mp2)) is Assembler asm)
            {
                var m = Event.current.mousePosition;
                GUI.Label(new Rect(m.x + 16, m.y, 900 * s, 26 * s), asm.Info, mid);
            }

            if (popT > 0)
            {
                float k = Mathf.Clamp01(popT / 0.4f), grow = 1f + 0.25f * Mathf.Clamp01((popT - 1.3f) / 0.3f);
                var c = popColor; c.a = k;
                var st = new GUIStyle(big) { fontSize = Mathf.RoundToInt(52 * s * grow) }; st.normal.textColor = c;
                GUI.Label(new Rect(0, H * 0.4f - (1.6f - popT) * 30 * s, W, 70 * s), pop, st);
                var st2 = new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter }; st2.normal.textColor = new Color(1, 1, 1, k);
                GUI.Label(new Rect(0, H * 0.4f + 60 * s - (1.6f - popT) * 30 * s, W, 34 * s), popSub, st2);
            }

            if (flashT > 0)
            {
                var c = flashColor; c.a = Mathf.Clamp01(flashT);
                var st = new GUIStyle(big); st.normal.textColor = c;
                GUI.Label(new Rect(0, H * 0.26f, W, 70 * s), flash, st);
            }

            if (e.State == EngineState.Report && e.Last != null) BlackBox(e.Last, s, W, H);
            if (shop && !sh.Modal) Shop(s, W, H);
            Modals(sh, s, W, H);
        }

        void Modals(Shift sh, float s, float W, float H)
        {
            if (sh.pendingOffer != null)
            {
                var r = Panel(new Rect(W / 2 - 300 * s, H / 2 - 120 * s, 600 * s, 220 * s));
                Fill(r, new Color(0.1f, 0.03f, 0.15f, 0.8f));
                GUI.Label(new Rect(r.x, r.y + 14 * s, r.width, 50 * s), "OMEN: " + sh.pendingOffer.name.ToUpper(), big);
                GUI.Label(new Rect(r.x + 20 * s, r.y + 74 * s, r.width - 40 * s, 50 * s), sh.pendingOffer.text, center);
                if (GUI.Button(new Rect(r.x + 40 * s, r.y + 140 * s, 240 * s, 50 * s), "Accept")) sh.AnswerOffer(true);
                if (GUI.Button(new Rect(r.xMax - 280 * s, r.y + 140 * s, 240 * s, 50 * s), "Refuse")) sh.AnswerOffer(false);
            }
            else if (sh.picks != null)
            {
                var r = Panel(new Rect(W / 2 - 420 * s, H / 2 - 140 * s, 840 * s, 260 * s));
                Fill(r, new Color(0.03f, 0.12f, 0.06f, 0.8f));
                GUI.Label(new Rect(r.x, r.y + 14 * s, r.width, 50 * s), $"THE ENGINE IS FED  -  SHIFT {sh.index + 1} DONE", big);
                GUI.Label(new Rect(r.x, r.y + 66 * s, r.width, 30 * s), $"Next hunger: {(long)(Tune.FirstQuota * Mathf.Pow(Tune.QuotaGrowth, sh.index + 1)):N0}. Pick a gift from the relic:", center);
                for (int i = 0; i < sh.picks.Count; i++)
                    if (GUI.Button(new Rect(r.x + 30 * s + i * 265 * s, r.y + 120 * s, 250 * s, 100 * s), sh.picks[i].name)) { sh.Pick(i); break; }
            }
            else if (sh.over)
            {
                var r = Panel(new Rect(W / 2 - 340 * s, H / 2 - 120 * s, 680 * s, 220 * s));
                Fill(r, new Color(0.15f, 0.03f, 0.02f, 0.85f));
                GUI.Label(new Rect(r.x, r.y + 14 * s, r.width, 50 * s), "THE ENGINE GOES DORMANT", big);
                GUI.Label(new Rect(r.x + 20 * s, r.y + 74 * s, r.width - 40 * s, 60 * s), $"Shift {sh.index + 1}: shipped {sh.shipped:N0} of {sh.quota:N0}.  Runs {GameState.Runs}, meltdowns {GameState.Meltdowns}, redlines {GameState.Redlines}.", center);
                if (GUI.Button(new Rect(r.x + r.width / 2 - 150 * s, r.y + 150 * s, 300 * s, 50 * s), "Wake it again (ENTER)")) Shift.Restart();
            }
        }

        void BlackBox(RunReport r, float s, float W, float H)
        {
            var rect = Panel(new Rect(W / 2 - 340 * s, H / 2 - 180 * s, 680 * s, 380 * s));
            Fill(rect, new Color(0, 0, 0, 0.5f));
            float x = rect.x + 20 * s, y = rect.y + 14 * s;
            GUI.Label(new Rect(x, y, 640 * s, 34 * s), r.melted ? "BLACK BOX  -  MELTDOWN" : r.redline ? "BLACK BOX  -  REDLINE SHIP" : "BLACK BOX  -  SHIPPED", mid);
            y += 40 * s;
            var g = new Rect(x, y, 640 * s, 150 * s);
            Fill(g, new Color(0, 0, 0, 0.5f));
            float max = Mathf.Max(r.ceiling * 1.15f, 1f);
            int n = r.heatTrace.Count;
            for (int i = 0; i < n; i++)
            {
                float h = Mathf.Min(r.heatTrace[i], max);
                float bwid = g.width / Mathf.Max(n, 1);
                Fill(new Rect(g.x + i * bwid, g.y + g.height * (1 - h / max), Mathf.Max(bwid - 1, 1), g.height * h / max), Color.Lerp(new Color(1f, 0.5f, 0.1f), Color.white, h / r.ceiling * 0.6f));
            }
            Fill(new Rect(g.x, g.y + g.height * (1 - r.ceiling / max), g.width, 2 * s), new Color(1f, 0.3f, 0.2f));
            GUI.Label(new Rect(g.x + 6 * s, g.y + g.height * (1 - r.ceiling / max) - 22 * s, 300 * s, 22 * s), $"ceiling this run {r.ceiling:0}", small);
            y += 160 * s;
            if (r.melted)
            {
                GUI.Label(new Rect(x, y, 640 * s, 50 * s), $"Multipliers lost. Salvage {r.payout}, repair -{r.repair}. Net {r.payout - r.repair}.  Streak broken.", small); y += 28 * s;
                GUI.Label(new Rect(x, y, 640 * s, 50 * s), r.catalysts > 0 ? $"{r.catalysts} catalyst(s) burned. Blast {r.blast:0} m wrecked {r.wrecked} building(s)." : $"Small blast ({r.blast:0} m), {r.wrecked} wrecked.", small);
            }
            else
            {
                GUI.Label(new Rect(x, y, 640 * s, 50 * s), $"Fuel {r.fuel:0} x variety {r.variety:0.0} x overdrive {r.mult:0.#} x catalysts {r.catMult:0.00}" + (r.redline ? " x REDLINE 1.3" : "") + $" = {r.payout:N0}", small); y += 50 * s;
                GUI.Label(new Rect(x, y - 24 * s, 640 * s, 26 * s), $"Combos {r.combos}, best fire streak {r.bestStreak}, combo bonus +{r.comboBonus:0} fuel (inside the fuel above)", small);
                GUI.Label(new Rect(x, y, 640 * s, 26 * s), $"Pushes {r.steps.Count}.   The next push would have melted: {r.endOdds * 100:0}%" + (r.redline ? "  (45%+ = Redline)" : ""), small);
            }
            GUI.Label(new Rect(x, rect.yMax - 34 * s, 640 * s, 26 * s), $"Vents {r.vents}.   ENTER to continue", small);
        }

        void Shop(float s, float W, float H)
        {
            var rect = Panel(new Rect(W / 2 - 320 * s, H / 2 - 300 * s, 640 * s, 580 * s));
            Fill(rect, new Color(0, 0, 0, 0.5f));
            float x = rect.x + 20 * s, y = rect.y + 14 * s, w = 600 * s;
            GUI.Label(new Rect(x, y, w, 34 * s), $"WORKSHOP   credits {GameState.Credits:N0}", mid); y += 42 * s;
            for (int i = 0; i < 7; i++)
            {
                var k = (BKind)i;
                long c = GameState.BuildCost(k);
                GUI.enabled = GameState.Credits >= c;
                if (GUI.Button(new Rect(x, y, w, 34 * s), $"{GameState.BNames[i]}   (have {GameState.Stock[i]})   {c:N0}")) GameState.BuyBuild(k);
                GUI.enabled = true;
                y += 38 * s;
            }
            GUI.enabled = GameState.Credits >= GameState.CatalystCost;
            if (GUI.Button(new Rect(x, y, w, 34 * s), $"Catalyst (one use: +{Tune.CatalystAdd}x pay, +{Tune.BlastPerCatalyst} m blast)   (have {GameState.Catalysts})   {GameState.CatalystCost}")) GameState.BuyCatalyst();
            GUI.enabled = true;
            y += 46 * s;
            for (int i = 0; i < 4; i++)
            {
                var u = (Upg)i;
                long c = GameState.UpgCost(u);
                GUI.enabled = c >= 0 && GameState.Credits >= c;
                if (GUI.Button(new Rect(x, y, w, 34 * s), $"{GameState.UpgNames[i]}   (lv {GameState.Level[i]})   {(c < 0 ? "maxed" : c.ToString("N0"))}")) GameState.BuyUpg(u);
                GUI.enabled = true;
                y += 38 * s;
            }
            GUI.Label(new Rect(x, rect.yMax - 34 * s, w, 26 * s), "Click to buy.  TAB to close.  Forges also make catalysts from processed ore.", small);
        }

        static Color TierColor(int t, bool disc = false)
        {
            if (disc) return new Color(0.6f, 1f, 0.7f);
            return t >= 3 ? new Color(0.45f, 0.75f, 1f) : t == 2 ? new Color(1f, 0.55f, 0.15f) : t == 1 ? new Color(1f, 0.72f, 0.3f) : new Color(1f, 0.9f, 0.6f);
        }

        // During a burn: live heat (no ceiling shown), the fire streak, the fuel line, the stack you can feed, the Codex.
        void BurnPanel(EngineCore e, Engineer en, float s, float W, float H)
        {
            var cl = e.Combos;
            float pw = 560 * s, px = W / 2 - pw / 2, py = 230 * s;
            var r = Panel(new Rect(px, py, pw, 150 * s));
            float x = r.x + 12 * s, y = r.y + 8 * s, w = r.width - 24 * s;
            // heat needle: the scale runs past the average ceiling, but the ceiling itself is never drawn
            float scale = GameState.CeilingMean * 1.35f, hv = Mathf.Clamp01(e.Heat / scale);
            GUI.Label(new Rect(x, y, 90 * s, 22 * s), "HEAT", small);
            var hb = new Rect(x + 70 * s, y + 5 * s, w - 150 * s, 14 * s);
            Fill(hb, new Color(0, 0, 0, 0.55f));
            Fill(new Rect(hb.x, hb.y, hb.width * hv, hb.height), Color.Lerp(new Color(1f, 0.6f, 0.15f), new Color(1f, 0.15f, 0.1f), hv));
            GUI.Label(new Rect(hb.xMax + 8 * s, y, 80 * s, 22 * s), $"{e.Heat:0}", small);
            y += 26 * s;
            int tier = cl.Tier;
            var st = new GUIStyle(mid); st.normal.textColor = TierColor(tier);
            if (tier >= 2) st.fontSize = Mathf.RoundToInt(st.fontSize * (1f + 0.05f * Mathf.Sin(Time.time * 30f)));
            GUI.Label(new Rect(x, y, w, 30 * s), cl.Streak > 0 ? $"FIRE STREAK {cl.Streak}   +{(cl.StreakBoost - 1f) * 100:0}%   {ComboLine.TierName(tier)}" : "FIRE STREAK 0   land combos in a row", st);
            y += 32 * s;
            GUI.Label(new Rect(x, y + 6 * s, 90 * s, 22 * s), "LINE", small);
            for (int i = 0; i < Combo.LineMax; i++)
            {
                var c = new Rect(x + 70 * s + i * 46 * s, y, 40 * s, 34 * s);
                Fill(c, new Color(0, 0, 0, 0.5f));
                if (i < cl.line.Count)
                {
                    var t = cl.line[i];
                    Fill(new Rect(c.x + 3 * s, c.y + 3 * s, c.width - 6 * s, c.height - 6 * s), Ore.Color(t));
                    var lab = new GUIStyle(center) { fontStyle = FontStyle.Bold }; lab.normal.textColor = Color.black;
                    GUI.Label(c, Short(t), lab);
                }
            }
            GUI.Label(new Rect(x + 70 * s + 4 * 46 * s + 8 * s, y + 6 * s, 240 * s, 22 * s), cl.line.Count >= Combo.LineMax ? "full: a miss breaks the streak" : "", small);
            y += 42 * s;
            if (en.FeedMode)
            {
                string hand = "";
                for (int i = 0; i < 6; i++) { int n = en.CountOf(Combo.Basic[i]); if (n > 0) hand += $"[{i + 1}] {Short(Combo.Basic[i])} x{n}   "; }
                GUI.Label(new Rect(x, y, w, 24 * s), hand == "" ? "Your stack is empty: go mine or empty a drill" : hand, small);
            }
            else GUI.Label(new Rect(x, y, w, 24 * s), "Stand at the engine to hand-feed (1-6)", small);

            float cw = 470 * s;
            var cr = Panel(new Rect(W - cw - 12 * s, 260 * s, cw, (36 + 24 * Combo.Defs.Count) * s));
            GUI.Label(new Rect(cr.x + 10 * s, cr.y + 4 * s, cw, 26 * s), "COMBO CODEX", mid);
            float cy = cr.y + 34 * s;
            foreach (var d in Combo.Defs)
            {
                bool hot = cl.LastDef == d && popT > 0;
                var ls = new GUIStyle(small); if (hot) ls.normal.textColor = new Color(1f, 0.75f, 0.3f);
                GUI.Label(new Rect(cr.x + 10 * s, cy, cw - 20 * s, 24 * s), d.known ? $"{d.name}  x{d.mult}   {d.pattern}" : "???   (land it to discover)", ls);
                cy += 24 * s;
            }
        }

        static string Short(OreType t) => t == OreType.Iron ? "Fe" : t == OreType.Copper ? "Cu" : t == OreType.Aurite ? "Au" : t == OreType.IronBar ? "Fe+" : t == OreType.CopperBar ? "Cu+" : t == OreType.AuriteCut ? "Au+" : t.ToString();

        static void Bar(Rect r, float v, Color c)
        {
            Fill(r, new Color(0, 0, 0, 0.55f));
            Fill(new Rect(r.x, r.y, r.width * Mathf.Clamp01(v), r.height), c);
        }

        static void Fill(Rect r, Color c)
        {
            var old = GUI.color; GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
