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
        GUIStyle big, mid, small, box;

        void Start()
        {
            EngineCore.I.Flash = (s, c) => { flash = s; flashColor = c; flashT = 2.6f; };
        }

        void Update()
        {
            var e = EngineCore.I;
            if (In.Down(K.Ignite) && e.CanIgnite && Engineer.I && e.InReach(Engineer.I.transform.position)) e.Ignite();
            if (In.Down(K.Overdrive)) e.Overdrive();
            if (In.Down(K.Ship)) e.Ship();
            if (In.Down(K.Vent)) e.Vent();
            if (In.Down(K.Confirm)) e.CloseReport();
            if (In.Down(K.Shop) && !e.Running) shop = !shop;
            if (e.Running) shop = false;
            if (shop)
            {
                if (In.Down(K.N1)) GameState.Buy(Upg.Capacity);
                if (In.Down(K.N2)) GameState.Buy(Upg.Carry);
                if (In.Down(K.N3)) GameState.Buy(Upg.Pick);
                if (In.Down(K.N4)) GameState.Buy(Upg.Tolerance);
                if (In.Down(K.N5)) GameState.Buy(Upg.Drill);
                if (In.Down(K.N6)) GameState.Buy(Upg.Belt);
            }
            flashT -= Time.deltaTime;
        }

        void Styles()
        {
            if (big != null) return;
            float s = Screen.height / 1080f;
            big = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(44 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            mid = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24 * s), fontStyle = FontStyle.Bold };
            small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(18 * s), wordWrap = true };
            box = new GUIStyle(GUI.skin.box);
        }

        void OnGUI()
        {
            Styles();
            var e = EngineCore.I;
            var en = Engineer.I;
            float s = Screen.height / 1080f;
            float W = Screen.width, H = Screen.height;

            // Top left: wallet and stack
            GUI.Label(new Rect(20 * s, 16 * s, 600 * s, 40 * s), $"Credits  {GameState.Credits:N0}", mid);
            GUI.Label(new Rect(20 * s, 50 * s, 600 * s, 30 * s), $"Carrying {en.carry.Count}/{GameState.Carry}" + (GameState.DrillKits > 0 ? $"    Drill kits {GameState.DrillKits}" : "") + (GameState.BeltKits > 0 ? $"    Belt kits {GameState.BeltKits}" : ""), small);
            float mins = (Time.time - GameState.SessionStart) / 60f;
            GUI.Label(new Rect(20 * s, 76 * s, 700 * s, 30 * s), $"Runs {GameState.Runs}   Meltdowns {GameState.Meltdowns}   Redlines {GameState.Redlines}   {mins:0.0} min", small);

            // Top right: engine fill (capacity is visible; heat is not)
            float bw = 360 * s, bx = W - bw - 24 * s;
            GUI.Label(new Rect(bx, 16 * s, bw, 30 * s), $"Grand Engine   {e.Count}/{GameState.Capacity} ore   fuel {e.Fuel:0}", small);
            Bar(new Rect(bx, 44 * s, bw, 16 * s), e.Fill, e.Fill >= 1f ? new Color(1f, 0.35f, 0.2f) : new Color(0.25f, 0.8f, 0.85f));
            GUI.Label(new Rect(bx, 62 * s, bw, 30 * s), $"Fill bonus x{e.FillBonus:0.00}", small);
            if (e.Running)
            {
                GUI.Label(new Rect(bx, 92 * s, bw, 40 * s), $"Overdrive x{e.Multiplier:0}   pays {e.Projected:N0}", mid);
                GUI.Label(new Rect(bx, 126 * s, bw, 30 * s), $"Vents left {e.VentsLeft}", small);
            }

            // Bottom: context hint and controls
            string ctrl = e.Running
                ? "SPACE overdrive (x2)    R ship    V vent (-40% fuel, cools)    keep feeding with E"
                : "WASD walk    E hand work    F ignite (at engine)    TAB shop    Z/X turn camera";
            if (en.MineProgress > 0) Bar(new Rect(W / 2 - 100 * s, H - 120 * s, 200 * s, 10 * s), en.MineProgress, new Color(1f, 0.6f, 0.2f));
            GUI.Label(new Rect(0, H - 100 * s, W, 34 * s), en.Hint, new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter });
            GUI.Label(new Rect(0, H - 60 * s, W, 30 * s), ctrl, new GUIStyle(small) { alignment = TextAnchor.MiddleCenter });

            if (flashT > 0)
            {
                var c = flashColor; c.a = Mathf.Clamp01(flashT);
                var st = new GUIStyle(big); st.normal.textColor = c;
                GUI.Label(new Rect(0, H * 0.18f, W, 70 * s), flash, st);
            }

            if (e.State == EngineState.Report && e.Last != null) BlackBox(e.Last, s, W, H);
            if (shop) Shop(s, W, H);
        }

        void BlackBox(RunReport r, float s, float W, float H)
        {
            var rect = new Rect(W / 2 - 330 * s, H / 2 - 210 * s, 660 * s, 400 * s);
            GUI.Box(rect, "");
            GUI.Box(rect, "");
            float x = rect.x + 20 * s, y = rect.y + 14 * s;
            GUI.Label(new Rect(x, y, 620 * s, 34 * s), r.melted ? "BLACK BOX  -  MELTDOWN" : r.redline ? "BLACK BOX  -  REDLINE SHIP" : "BLACK BOX  -  SHIPPED", mid);
            y += 40 * s;
            // Heat trace with the real ceiling
            var g = new Rect(x, y, 620 * s, 150 * s);
            Fill(g, new Color(0, 0, 0, 0.5f));
            float max = Mathf.Max(r.ceiling * 1.15f, 1f);
            Fill(new Rect(g.x, g.y + g.height * (1 - r.ceiling / max), g.width, 2 * s), new Color(1f, 0.3f, 0.2f));
            int n = r.heatTrace.Count;
            for (int i = 0; i < n; i++)
            {
                float h = Mathf.Min(r.heatTrace[i], max);
                float bw = g.width / Mathf.Max(n, 1);
                Fill(new Rect(g.x + i * bw, g.y + g.height * (1 - h / max), Mathf.Max(bw - 1, 1), g.height * h / max), Color.Lerp(new Color(1f, 0.5f, 0.1f), Color.white, h / r.ceiling * 0.6f));
            }
            GUI.Label(new Rect(g.x + 6 * s, g.y + g.height * (1 - r.ceiling / max) - 22 * s, 300 * s, 22 * s), $"ceiling this run {r.ceiling:0}", small);
            y += 160 * s;
            string pushes = "";
            foreach (var p in r.pushes) pushes += $"{p.before:0}->{p.after:0}  ";
            GUI.Label(new Rect(x, y, 620 * s, 26 * s), $"Pushes {r.pushes.Count}: {pushes}", small); y += 26 * s;
            if (r.melted)
                GUI.Label(new Rect(x, y, 620 * s, 50 * s), $"Multipliers lost. Salvage at base value {r.payout}, repair -{r.repair}. Net {r.payout - r.repair}.", small);
            else
                GUI.Label(new Rect(x, y, 620 * s, 50 * s), $"Fuel {r.fuel:0} x fill {r.fillBonus:0.00} x overdrive {Mathf.Pow(2, r.finalPushes):0}" + (r.redline ? " x Redline 1.3" : "") + $" = {r.payout:N0}.   Next push would have melted: {r.endOdds * 100:0}%", small);
            y += 50 * s;
            GUI.Label(new Rect(x, y, 620 * s, 26 * s), $"Spills {r.spills}   Vents {r.vents}", small);
            GUI.Label(new Rect(x, rect.yMax - 34 * s, 620 * s, 26 * s), "ENTER to continue", small);
        }

        void Shop(float s, float W, float H)
        {
            var rect = new Rect(W / 2 - 300 * s, H / 2 - 200 * s, 600 * s, 380 * s);
            GUI.Box(rect, ""); GUI.Box(rect, "");
            float x = rect.x + 20 * s, y = rect.y + 14 * s;
            GUI.Label(new Rect(x, y, 560 * s, 34 * s), $"WORKSHOP   credits {GameState.Credits:N0}", mid); y += 46 * s;
            for (int i = 0; i < 6; i++)
            {
                var u = (Upg)i;
                long c = GameState.Cost(u);
                string price = c < 0 ? (u == Upg.Belt ? "needs a drill first" : "maxed") : $"{c:N0}";
                bool can = c >= 0 && GameState.Credits >= c;
                GUI.enabled = can;
                if (GUI.Button(new Rect(x, y, 560 * s, 40 * s), $"{i + 1}.  {GameState.Names[i]}   (lv {GameState.Level[i]})   {price}")) GameState.Buy(u);
                GUI.enabled = true;
                y += 46 * s;
            }
            GUI.Label(new Rect(x, rect.yMax - 34 * s, 560 * s, 26 * s), "Number keys or click to buy.  TAB to close.  Kits are placed with B at a deposit.", small);
        }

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
