using UnityEngine;

namespace GrandEngine
{
    // v7.5-night: G opens the engine tree. Tab 0: this run's tree (engine points). Tab 1: relics (cores, kept between runs).
    public partial class Hud
    {
        public static bool TreeOpen;
        int treeTab;

        void TreeKeys()
        {
            if (In.Down(K.Tree)) ToggleTree();
            if (In.Down(K.Esc)) TreeOpen = false;
        }

        public static void ToggleTree()
        {
            TreeOpen = !TreeOpen; InvOpen = TechOpen = false; Book = null; Open = null;
            if (TreeOpen) Telemetry.Log("window", "name", "engine_tree");
        }

        void OnEngineLevel(int lvl)
        {
            pop = $"ENGINE LEVEL {lvl}"; popSub = "+1 engine point: press G to spend it"; popColor = new Color(1f, 0.6f, 0.25f); popT = 2.4f;
            Sfx.Milestone(); IsoCamera.Kick(0.3f);
            var e = EngineCore.I; if (e) e.fire.Burst(14, new Color(1f, 0.6f, 0.2f));
        }

        // a thin strip under the engine panel: level, XP bar, points
        void XpStrip(float x, float y, float w, float s)
        {
            var r = Panel(new Rect(x, y, w, 34 * s));
            float k = EngineTree.XpNeed <= 0 ? 0 : EngineTree.Xp / (float)EngineTree.XpNeed;
            Bar(new Rect(r.x + 8 * s, r.yMax - 9 * s, r.width - 16 * s, 5 * s), k, new Color(1f, 0.6f, 0.25f));
            int pts = EngineTree.Points;
            var st = new GUIStyle(small) { fontStyle = pts > 0 ? FontStyle.Bold : FontStyle.Normal, wordWrap = false, clipping = TextClipping.Overflow };
            if (pts > 0) st.normal.textColor = Color.Lerp(new Color(1f, 0.75f, 0.35f), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f));
            GUI.Label(new Rect(r.x + 10 * s, r.y + 2 * s, r.width - 20 * s, 20 * s), $"Engine lv {EngineTree.Level}  XP {EngineTree.Xp}/{EngineTree.XpNeed}" + (pts > 0 ? $"   {pts} pt{(pts > 1 ? "s" : "")} to spend: G" : "   G: engine tree"), st);
            if (Clicked(r) == 0) ToggleTree();
        }

        void TreeWindow(float s, float W, float H)
        {
            float nw = 300 * s, nh = 86 * s, cx = 330 * s, cy = 104 * s;
            float pw = 3 * cx + 30 * s, ph = 4 * cy + 150 * s;
            var p = Panel(new Rect(W / 2 - pw / 2, H / 2 - ph / 2 - 30 * s, pw, ph));
            Fill(p, new Color(0.07f, 0.05f, 0.04f, 0.88f));
            // tabs
            string[] tabs = { "RUN TREE", $"RELICS ({EngineTree.Cores} cores)" };
            for (int i = 0; i < 2; i++)
            {
                var tr = new Rect(p.x + 16 * s + i * 250 * s, p.y + 10 * s, 240 * s, 34 * s);
                Fill(tr, treeTab == i ? new Color(0.55f, 0.32f, 0.08f, 0.95f) : new Color(0.2f, 0.15f, 0.1f, 0.95f));
                GUI.Label(tr, tabs[i], new GUIStyle(center) { fontStyle = FontStyle.Bold });
                if (Clicked(tr) == 0) treeTab = i;
            }
            var hs = new GUIStyle(small) { alignment = TextAnchor.MiddleRight };
            GUI.Label(new Rect(p.x, p.y + 10 * s, p.width - 20 * s, 34 * s), treeTab == 0
                ? $"Engine level {EngineTree.Level}   points {EngineTree.Points}   (this run only)"
                : $"This run will leave {EngineTree.CoresThisRun} cores when it ends", hs);
            float ox = p.x + 18 * s, oy = p.y + 92 * s;
            if (treeTab == 0)
            {
                for (int c = 0; c < 3; c++) GUI.Label(new Rect(ox + c * cx, p.y + 56 * s, nw, 28 * s), EngineTree.Branches[c], new GUIStyle(small) { fontStyle = FontStyle.Bold });
                foreach (var nd in EngineTree.Nodes)
                {
                    var r = new Rect(ox + nd.col * cx, oy + nd.row * cy, nw, nh);
                    if (nd.req != null) Fill(new Rect(r.center.x - 1.5f * s, r.y - (cy - nh), 3 * s, cy - nh), EngineTree.Has(nd.req) ? new Color(0.45f, 0.9f, 0.5f, 0.8f) : new Color(0.4f, 0.4f, 0.45f, 0.8f));
                    bool has = EngineTree.Has(nd.id), can = EngineTree.CanTake(nd), locked = EngineTree.Locked(nd);
                    Fill(r, has ? new Color(0.15f, 0.45f, 0.2f, 0.95f) : can ? new Color(0.55f, 0.32f, 0.08f, 0.95f) : new Color(0.15f, 0.15f, 0.17f, 0.95f));
                    if (can) { float k = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4f); Fill(new Rect(r.x, r.y, r.width, 3 * s), new Color(1f, 0.7f, 0.3f, k)); }
                    var ts = new GUIStyle(small) { fontStyle = FontStyle.Bold }; ts.normal.textColor = has || can ? Color.white : new Color(0.6f, 0.6f, 0.62f);
                    GUI.Label(new Rect(r.x + 8 * s, r.y + 5 * s, r.width - 12 * s, 24 * s), nd.name + (has ? "   (taken)" : locked ? "   (needs a relic)" : ""), ts);
                    var ds = new GUIStyle(small) { wordWrap = true, fontSize = Mathf.RoundToInt(small.fontSize * 0.88f) }; ds.normal.textColor = new Color(0.85f, 0.8f, 0.72f);
                    GUI.Label(new Rect(r.x + 8 * s, r.y + 30 * s, r.width - 12 * s, 54 * s), nd.desc, ds);
                    if (Clicked(r) == 0 && EngineTree.Take(nd)) { Sfx.Research(); flash = "ENGINE: " + nd.name.ToUpper(); flashColor = new Color(1f, 0.7f, 0.35f); flashT = 2f; }
                }
                GUI.Label(new Rect(ox, p.yMax - 42 * s, pw - 36 * s, 30 * s), "Every smelted bar gives the engine XP. Each level gives 1 point. Click a lit node to take it. The tree resets when the run ends.", small);
            }
            else
            {
                for (int i = 0; i < EngineTree.Relics.Length; i++)
                {
                    var rl = EngineTree.Relics[i];
                    var r = new Rect(ox + (i % 2) * (pw / 2 - 10 * s), oy + (i / 2) * cy, pw / 2 - 30 * s, nh);
                    bool has = EngineTree.HasRelic(rl.id), can = !has && EngineTree.Cores >= rl.cost;
                    Fill(r, has ? new Color(0.15f, 0.45f, 0.2f, 0.95f) : can ? new Color(0.55f, 0.32f, 0.08f, 0.95f) : new Color(0.15f, 0.15f, 0.17f, 0.95f));
                    var ts = new GUIStyle(small) { fontStyle = FontStyle.Bold };
                    GUI.Label(new Rect(r.x + 8 * s, r.y + 5 * s, r.width - 12 * s, 24 * s), rl.name + (has ? "   (kept)" : $"   {rl.cost} cores"), ts);
                    GUI.Label(new Rect(r.x + 8 * s, r.y + 32 * s, r.width - 12 * s, 50 * s), rl.desc, new GUIStyle(small) { wordWrap = true });
                    if (Clicked(r) == 0 && EngineTree.BuyRelic(rl)) { Sfx.Stage(); flash = "RELIC: " + rl.name.ToUpper(); flashColor = new Color(1f, 0.85f, 0.4f); flashT = 2.4f; }
                }
                GUI.Label(new Rect(ox, p.yMax - 64 * s, pw - 36 * s, 54 * s), "When a run ends (the engine goes dark, or you wake it again), it leaves cores: half the engine level it reached. Cores and relics are kept between runs.", new GUIStyle(small) { wordWrap = true });
            }
        }
    }
}
