using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 lean windows build sheet v01 (UI, accepted by the Lead 12-06). Sheet pixels are at 2048x960, scaled by the screen height
    // (k = H / 960), x anchored to the nearest edge. View only: every action is the same command the old window sent.
    // Textures: Resources/UI/Windows (flat placeholders from ArtSource/UI/Windows; flat fills when missing).
    public partial class Hud
    {
        static readonly Color CWinBody = Hex(0x121418, 225f / 255f), CTabOn = Hex(0xC47828);
        static bool winTried;
        static Texture2D tWinPanel, tWinSlot, tWinBar, tIcoIntegrity, tIcoBar, tIcoClip, tLampDark;
        static GUIStyle winPanelStyle, winBarStyle, winSlotStyle;
        static void WinTex()
        {
            if (winTried) return; winTried = true;
            Texture2D L(string n) => Resources.Load<Texture2D>("UI/Windows/" + n);
            tWinPanel = L("win_panel_9slice_b4"); tWinSlot = L("win_slot_64"); tWinBar = L("win_bar_9slice_b6");
            tIcoIntegrity = L("win_icon_integrity_64"); tIcoBar = L("win_icon_bar_64"); tIcoClip = L("win_icon_clip_64");
            tLampDark = L("hud_lamp_dark_64");
            LeanTex();
        }
        // a window body (9-slice, border 4)
        Rect WinBody(Rect r)
        {
            WinTex(); uiRects.Add(r);
            if (!tWinPanel) Fill(r, CWinBody);
            else
            {
                if (winPanelStyle == null) { winPanelStyle = new GUIStyle(); winPanelStyle.normal.background = tWinPanel; winPanelStyle.border = new RectOffset(4, 4, 4, 4); }
                if (Event.current.type == EventType.Repaint) winPanelStyle.Draw(r, false, false, false, false);
            }
            return r;
        }
        // a fill bar (9-slice, border 6): the track dark, the fill tinted
        static void WinBar(Rect r, float f, Color c)
        {
            Fill(r, A(CSteelLo, 0.9f));
            var fr = new Rect(r.x, r.y, r.width * Mathf.Clamp01(f), r.height);
            if (fr.width < 1f) return;
            if (!tWinBar) { Fill(fr, c); return; }
            if (winBarStyle == null) { winBarStyle = new GUIStyle(); winBarStyle.normal.background = tWinBar; winBarStyle.border = new RectOffset(6, 6, 6, 6); }
            if (Event.current.type != EventType.Repaint) return;
            var old = GUI.color; GUI.color = c; winBarStyle.Draw(fr, false, false, false, false); GUI.color = old;
        }
        // a tile frame (win_slot_64); dim = a "need" tile
        static void WinSlot(Rect r, bool dim, Color? edge = null)
        {
            if (tWinSlot) Tex(r, tWinSlot, dim ? new Color(1f, 1f, 1f, 0.45f) : Color.white);
            else { Fill(r, A(CHaze, dim ? 0.5f : 0.9f)); Border(r, 1f, A(CSteelHi, 0.5f)); }
            if (edge.HasValue) Border(r, 2f * Screen.height / 960f, edge.Value);
        }
        static Texture2D OreIcon(OreType t) => t == OreType.Coal ? tCoal : tOre;
        // the count in a tile's bottom-right corner
        void TileCount(Rect r, string n, float k, Color c)
        {
            if (string.IsNullOrEmpty(n)) return;
            Shadowed(new Rect(r.x, r.yMax - 18f * k, r.width - 3f * k, 18f * k), n, T9(14, c, true, TextAnchor.LowerRight));
        }
        // a square close button with an X drawn in code (no glyph): returns true when clicked
        bool CloseX(Rect r, float k)
        {
            Fill(r, A(CHaze, 0.95f)); Border(r, 1f * k, A(CSteelHi, 0.6f));
            var m = GUI.matrix; var c = r.center;
            GUIUtility.RotateAroundPivot(45f, c);
            Fill(new Rect(c.x - 7f * k, c.y - 1f * k, 14f * k, 2f * k), CBone); Fill(new Rect(c.x - 1f * k, c.y - 7f * k, 2f * k, 14f * k), CBone);
            GUI.matrix = m;
            return Clicked(r) >= 0;
        }

        // ---- A. the engine window (E at the Engine): 1404,298-2026,716, right edge
        float limitHeldT; int limitHeldDir;
        void EngineWindowLean(EngineCore e, Building dock, Engineer en, float W, float H)
        {
            WinTex();
            float k = H / 960f;
            float X(float sx) => W - (2048f - sx) * k; // right-anchored sheet x
            var p = WinBody(new Rect(X(1404f), 298f * k, 622f * k, 418f * k));
            bool reach = InReachOf(dock);
            GUI.Label(new Rect(X(1422f), 302f * k, 400f * k, 30f * k), "THE GRAND ENGINE", T9(18, CBone, true, TextAnchor.MiddleLeft));
            if (CloseX(new Rect(X(1990f), 306f * k, 24f * k, 22f * k), k)) { Open = null; return; }
            float ix = X(1430f), bx = X(1458f), vx = X(1800f), ic = 22f * k;
            // 1 fuel: coal in the chamber / capacity
            float y = 392f * k;
            Tex(new Rect(ix - ic / 2, y - ic / 2, ic, ic), tCoal, Color.white);
            WinBar(new Rect(bx, y - 7f * k, 330f * k, 14f * k), e.Count / (float)Mathf.Max(1, GameState.Capacity), CAccent);
            GUI.Label(new Rect(vx, y - 14f * k, 120f * k, 28f * k), $"{e.Count}/{GameState.Capacity}", T9(20, CBone, true, TextAnchor.MiddleLeft));
            // 2 trays: Fe / Cu / Au tiles (click = take back, right-click = 10) + the hopper count
            y = 446f * k;
            Tex(new Rect(ix - ic / 2, y - ic / 2, ic, ic), tOre, Color.white);
            for (int i = 1; i < TrayKinds.Length; i++)
            {
                var t = TrayKinds[i]; int c = e.ForgeInOf(t);
                var r = new Rect(bx + (i - 1) * 55f * k, 422f * k, 48f * k, 48f * k);
                WinSlot(r, c == 0, c > 0 ? A(Ore.Color(t), 0.9f) : (Color?)null);
                Fill(new Rect(r.x + 10f * k, r.y + 10f * k, r.width - 20f * k, r.height - 24f * k), A(Ore.Color(t), c > 0 ? 1f : 0.35f));
                TileCount(r, c.ToString(), k, CBone);
                Hover(r, $"{Ore.Name(t)} {c}");
                int cl = Clicked(r);
                if (cl < 0 || c == 0) continue;
                if (!reach) { Say("Too far: walk closer"); continue; }
                Cmds.TakeBack(e.id, t, cl == 0 ? c : Mathf.Min(10, c));
            }
            GUI.Label(new Rect(vx, y - 14f * k, 120f * k, 28f * k), $"{e.ForgeIn}/{GameState.Hopper}", T9(20, CBone, true, TextAnchor.MiddleLeft));
            // 3 integrity: bone, red under 25 %
            y = 500f * k;
            float integ = GameState.Integrity, cap = Mathf.Max(1f, EngineTree.IntegrityCap);
            bool danger = integ < 25f;
            Tex(new Rect(ix - ic / 2, y - ic / 2, ic, ic), tIcoIntegrity, danger ? CRingBonus : CCellFull);
            WinBar(new Rect(bx, y - 7f * k, 330f * k, 14f * k), integ / cap, danger ? CRingBonus : CCellFull);
            GUI.Label(new Rect(vx, y - 14f * k, 120f * k, 28f * k), $"{integ:0}%", T9(20, danger ? CRingBonus : CBone, true, TextAnchor.MiddleLeft));
            // 4 the shelf: bars waiting (click takes them when the engine is not running)
            y = 548f * k;
            var shelf = new Rect(ix - ic / 2, y - 18f * k, 120f * k, 36f * k);
            Tex(new Rect(ix - ic / 2, y - ic / 2, ic, ic), tIcoBar, Color.white);
            GUI.Label(new Rect(bx, y - 18f * k, 100f * k, 36f * k), $"{e.output.Count}", T9(30, CBone, true, TextAnchor.MiddleLeft));
            if (shelf.Contains(Event.current.mousePosition)) Hover(shelf, e.Running ? $"Bars {e.output.Count}" : $"Bars {e.output.Count}   Click: take them");
            if (Clicked(shelf) >= 0 && e.output.Count > 0 && !e.Running)
            {
                if (!reach) Say("Too far: walk closer");
                else
                {
                    var kinds = new List<OreType>(); foreach (var t in e.Dock.Bars) if (!kinds.Contains(t)) kinds.Add(t);
                    foreach (var t in kinds) { int n = 0; foreach (var o in e.Dock.Bars) if (o == t) n++; Cmds.TakeOut(e.id, t, n, Via.Window); }
                }
            }
            Fill(new Rect(X(1424f), 580f * k, 582f * k, 1f * k), A(CSteelHi, 0.3f));
            // carry tiles: only the coal and ore you hold; click loads the stack (no-tray-filter)
            var stacks = Pack.Stacks(); int shown = 0;
            for (int n = 0; n < stacks.Count && shown < 6; n++)
            {
                int id = stacks[n].id;
                if (!Engineer.TrayItem(id)) continue;
                var t = Item.OreOf(id); int cnt = stacks[n].n;
                var r = new Rect(X(1430f) + shown * 61f * k, 596f * k, 52f * k, 52f * k); shown++;
                bool fits = Cmds.PutFits(dock, t);
                WinSlot(r, !fits);
                Tex(new Rect(r.x + 10f * k, r.y + 8f * k, 30f * k, 30f * k), OreIcon(t), t == OreType.Coal ? Color.white : Ore.Color(t));
                TileCount(r, Num(cnt), k, CBone);
                if (!r.Contains(Event.current.mousePosition)) continue;
                Hover(r, $"{Item.Name(id)} {cnt}");
                int cl = Clicked(r);
                if (cl < 0 || !fits) continue;
                if (!reach) { Say("Too far: walk closer"); continue; }
                Cmds.Put(dock.id, t, cl == 0 ? cnt : (cnt + 1) / 2, Via.Window);
            }
            for (; shown < 6; shown++) WinSlot(new Rect(X(1430f) + shown * 61f * k, 596f * k, 52f * k, 52f * k), true);
            // quiet: the inserter coal limit, - / + (hold to repeat)
            y = 680f * k;
            int lim = e.CoalLimit < 0 ? GameState.Capacity : Mathf.Min(e.CoalLimit, GameState.Capacity);
            Tex(new Rect(X(1760f) - 9f * k, y - 9f * k, 18f * k, 18f * k), tCoal, A(Color.white, 0.8f));
            GUI.Label(new Rect(X(1774f), y - 12f * k, 40f * k, 24f * k), $"{lim}", T9(18, A(CBone, 0.85f), true, TextAnchor.MiddleLeft));
            for (int i = 0; i < 2; i++)
            {
                var r = new Rect(X(i == 0 ? 1826f : 1862f), y - 11f * k, 26f * k, 22f * k);
                Fill(r, A(CHaze, 0.95f)); Border(r, 1f * k, A(CSteelHi, 0.6f));
                Fill(new Rect(r.center.x - 5f * k, r.center.y - 1f * k, 10f * k, 2f * k), CBone);
                if (i == 1) Fill(new Rect(r.center.x - 1f * k, r.center.y - 5f * k, 2f * k, 10f * k), CBone);
                int dir = i == 0 ? -1 : 1;
                if (GUI.RepeatButton(r, GUIContent.none, GUIStyle.none))
                {
                    float now = Time.unscaledTime; bool step = false;
                    if (limitHeldDir != dir) { limitHeldDir = dir; limitHeldT = lastLimitStep = now; step = true; } // the press: one step
                    else if (now - limitHeldT > 0.35f && now - lastLimitStep > 0.08f) { lastLimitStep = now; step = true; } // held: repeat
                    int v = Mathf.Clamp(lim + dir, 0, GameState.Capacity);
                    if (step && v != lim) Cmds.SetLimit(e.id, v >= GameState.Capacity ? -1 : v); // engine_coal_limit is logged when it applies
                }
            }
            if (Event.current.type == EventType.MouseUp) limitHeldDir = 0;
            if (!reach) GUI.Label(new Rect(X(1430f), 680f * k - 12f * k, 300f * k, 24f * k), "Too far", T9(16, CStarveLow, true, TextAnchor.MiddleLeft));
        }
        float lastLimitStep;

        // ---- D. the going-dark lamp mark (Lead change 12-06): ONLY while dark, a grey lamp bottom-left (330-382 x, 868-930 y);
        // lit = nothing on screen
        void LampMark(float W, float H)
        {
            var en = Engineer.I;
            if (!en || !(Players.IsDark(en.id) || HudShot.On && HudShot.Dark) || RevScreen.On) return; // + HUD shots
            WinTex();
            float k = H / 960f;
            var r = new Rect(334f * k, H - (960f - 868f) * k, 52f * k, 62f * k);
            Panel9(r, tPanel, ref panelStyle, CPanel, Color.white);
            var ir = new Rect(r.x + 4f * k, r.y + 7f * k, 44f * k, 48f * k);
            if (tLampDark) Tex(ir, tLampDark, Color.white);
            else { Border(new Rect(ir.x + 10f * k, ir.y + 8f * k, ir.width - 20f * k, ir.height - 14f * k), 2f * k, CStepFuture); }
        }
    }
}
