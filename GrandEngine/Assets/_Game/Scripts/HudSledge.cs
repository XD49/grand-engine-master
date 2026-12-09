using UnityEngine;

namespace GrandEngine
{
    // SLED-1 (SledWin.cs has the rule): the sledge window (sack + sledge side by side) and the sledge panel under an open
    // container window. IMGUI like the building windows. Lean HUD (ring1_hud_lean 1): tiles with icon + count, no sentences.
    public partial class Hud
    {
        public static Sledge.Sled SledOpen; // the sledge window on its own (E or a click on the sledge)
        static int sledFrame = -1;
        public static void OpenSled(Sledge.Sled s)
        {
            if (s == null) return;
            SledOpen = s; Open = null; InvOpen = TechOpen = false; Book = null; sledFrame = Time.frameCount;
            Telemetry.Log("window", "name", "sledge");
        }
        // the sledge panel that opens with a container window (null: none)
        public static Sledge.Sled SledPanel => SledWin.On && Open != null && Splits(Open) && Building.Live(Open) ? SledWin.For(Engineer.I) : null;

        // every frame (Hud.Update): the sledge window closes when you walk off or the sledge is gone
        public static void SledRules()
        {
            if (SledOpen == null) return;
            if (!SledWin.On || !SledWin.InReach(SledOpen, Engineer.I)) SledOpen = null;
        }

        static float PanelW(float s) => 476 * s;

        // the window on its own: your sack on the left, the sledge on the right
        void SledWindow(float s, float W, float H)
        {
            var sl = SledOpen; var en = Engineer.I;
            if (sl == null || !en) { SledOpen = null; return; }
            float lw = PanelW(s), pw = lw * 2f, ph = 470 * s;
            var all = Panel(new Rect(W / 2 - pw / 2, H / 2 - ph / 2 - 40 * s, pw, ph));
            Fill(all, new Color(0.06f, 0.07f, 0.09f, 0.9f));
            SackToSled(sl, s, new Rect(all.x, all.y, lw, ph));
            Fill(new Rect(all.x + lw - 1 * s, all.y + 10 * s, 2 * s, ph - 20 * s), new Color(1f, 1f, 1f, 0.08f));
            var r = new Rect(all.x + lw, all.y, lw, ph);
            if (GUI.Button(new Rect(r.xMax - 44 * s, r.y + 8 * s, 32 * s, 30 * s), "X")) { SledOpen = null; return; }
            SledSide(sl, null, s, r);
        }

        // under a container window: the sledge panel (third panel)
        void SledBelow(Rect above, float s)
        {
            var sl = SledPanel; if (sl == null) return;
            float ph = 150 * s;
            var r = Panel(new Rect(above.x, above.yMax + 8 * s, above.width, ph));
            Fill(r, new Color(0.06f, 0.07f, 0.09f, 0.9f));
            SledSide(sl, Open, s, r);
        }

        // the sack side of the sledge window: click / Shift + click = that stack onto the sledge, right-click half, Ctrl + click all
        void SackToSled(Sledge.Sled sl, float s, Rect a)
        {
            var stacks = Pack.Stacks();
            GUI.Label(new Rect(a.x + 14 * s, a.y + 8 * s, a.width, 30 * s), HudLean.On ? $"{(Inv1.On ? Pack.SlotStacks : stacks.Count)} / {Pack.SlotsMax}" : $"{(Inv1.On ? "YOUR SACK" : "YOUR PACK")}  {(Inv1.On ? Pack.SlotStacks : stacks.Count)} / {Pack.SlotsMax}", mid);
            float slot = 40 * s, gap = 4 * s, x0 = a.x + 14 * s, y0 = a.y + 50 * s;
            var ev = Event.current;
            int shown = Mathf.Max(Pack.SlotsMax, Mathf.Min(stacks.Count, Pack.SlotsMax + 10));
            for (int n = 0; n < shown; n++)
            {
                var r = new Rect(x0 + (n % 10) * (slot + gap), y0 + (n / 10) * (slot + gap), slot, slot);
                if (n >= stacks.Count) { Fill(r, new Color(0.14f, 0.14f, 0.16f, 0.9f)); continue; }
                var st = stacks[n]; int id = st.id;
                bool movable = Item.IsOre(id) && !Ore.IsBuild(Item.OreOf(id)); // what is in the carry (home stock and worn things stay)
                bool fits = movable && Sledge.HasRoom(sl, Item.OreOf(id));
                Slot(r, Item.ColorOf(id), ItemLabel(id), Num(st.n), !fits, false, Item.IsBuilding(id) ? Icon((BKind)id) : null);
                if (!r.Contains(ev.mousePosition)) continue;
                Hover(r, HudLean.On ? $"{Item.Name(id)} x{st.n}" : movable ? $"{Item.Name(id)} x{st.n}\nClick / Shift + click: onto the sledge   Right-click: half   Ctrl + click: all {Item.Count(id)}" : $"{Item.Name(id)}: stays with you");
                if (ev.type != EventType.MouseDown) continue;
                ev.Use();
                if (!movable) continue;
                if (!fits) { Say("Sledge full"); continue; }
                int m = ev.control ? Item.Count(id) : ev.button == 1 ? (st.n + 1) / 2 : st.n;
                Cmds.SledMove(SledWin.Dest.FromSack, sl, 0, Item.OreOf(id), m);
            }
            if (!HudLean.On) GUI.Label(new Rect(x0, a.yMax - 54 * s, a.width - 28 * s, 48 * s), "Click / Shift + click: the stack onto the sledge\nCtrl + click: all of that kind", small);
        }

        // the sledge's slots. Click / Shift + click: that stack to the other side (the open building, else the sack);
        // right-click: half; Ctrl + click: every one of that kind
        void SledSide(Sledge.Sled sl, Building b, float s, Rect a)
        {
            var stacks = SledWin.Stacks(sl);
            string head = HudLean.On ? SledWin.CountText(sl) : $"SLEDGE  {SledWin.CountText(sl)}" + (sl.hookedBy >= 0 ? "   (hooked)" : "");
            GUI.Label(new Rect(a.x + 14 * s, a.y + 8 * s, a.width - 60 * s, 30 * s), head, mid);
            float slot = 40 * s, gap = 4 * s, x0 = a.x + 14 * s, y0 = a.y + 50 * s;
            int per = Mathf.Max(1, Mathf.FloorToInt((a.width - 28 * s + gap) / (slot + gap)));
            var ev = Event.current;
            int used = 0; // tiles drawn so far; a big machine (INV-1) takes inv1_sledge_big tiles
            int max = SledWin.SlotsMax;
            int bigW = Inv1.On ? Inv1.SledgeBig : 1;
            for (int n = 0; n < stacks.Count; n++)
            {
                var st = stacks[n]; int id = Inv1.IdOf(st.t);
                bool big = SledWin.SledgeOnly(st.t);
                int wide = big ? Mathf.Min(bigW, per) : 1;
                if (used % per + wide > per) used += per - used % per; // a big machine's tile does not break across rows
                var r = new Rect(x0 + (used % per) * (slot + gap), y0 + (used / per) * (slot + gap), slot * wide + gap * (wide - 1), slot);
                used += big ? bigW : 1;
                bool toB = b != null && Cmds.PutFits(b, st.t);
                bool dim = big ? b == null || !toB : b != null && !toB; // greyed: it cannot go to the other side from here
                if (big) Fill(r, new Color(0.2f, 0.2f, 0.22f, 0.9f)); // the machine's room on the sledge; its icon sits on the left square
                Slot(new Rect(r.x, r.y, slot, slot), Item.ColorOf(id), ItemLabel(id), Num(st.n), dim, false, Item.IsBuilding(id) ? Icon((BKind)id) : null);
                if (big) Border(r, 2 * s, new Color(1f, 1f, 1f, 0.25f));
                if (!r.Contains(ev.mousePosition)) continue;
                string where = b != null ? KindName(b).ToLower() : "sack";
                Hover(r, HudLean.On ? $"{Item.Name(id)} x{st.n}" : big ? $"{Item.Name(id)}: rides the sledge (place it from here)" : $"{Item.Name(id)} x{st.n}\nClick / Shift + click: to the {where}   Right-click: half   Ctrl + click: all {SledWin.Count(sl, st.t)}");
                if (ev.type != EventType.MouseDown) continue;
                ev.Use();
                int m = ev.control ? SledWin.Count(sl, st.t) : ev.button == 1 ? (st.n + 1) / 2 : st.n;
                if (b != null)
                {
                    if (!toB) { Say($"The {where} doesn't take it"); continue; }
                    if (!InReachOf(b)) { Say("Too far: walk closer"); continue; }
                    Cmds.SledMove(SledWin.Dest.ToBuilding, sl, b.id, st.t, m);
                }
                else if (big) Say("It rides the sledge");
                else Cmds.SledMove(SledWin.Dest.ToSack, sl, 0, st.t, m);
            }
            for (int n = used; n < max; n++) Fill(new Rect(x0 + (n % per) * (slot + gap), y0 + (n / per) * (slot + gap), slot, slot), new Color(0.14f, 0.14f, 0.16f, 0.9f));
            if (!HudLean.On) GUI.Label(new Rect(x0, a.yMax - 30 * s, a.width - 28 * s, 24 * s), b != null ? "Click / Shift: to the building   Ctrl: all of a kind" : "Click / Shift: into your sack   Ctrl: all of a kind", small);
        }

        // a building slot under SLED-1: Shift + left click = that stack, Ctrl + left click = every one of that kind, onto the
        // sledge when its panel is open, else into the sack. True = the click was used here.
        bool SledMod(Rect r, Building b, OreType t, int n, int zone)
        {
            var ev = Event.current;
            if (!SledWin.On || ev.type != EventType.MouseDown || ev.button != 0 || !(ev.shift || ev.control) || !r.Contains(ev.mousePosition)) return false;
            ev.Use();
            if (!InReachOf(b)) { Say("Too far: walk closer"); return true; }
            int m = ev.control ? 9999 : Mathf.Max(1, Mathf.Min(n, SledWin.StackOf(t)));
            var sl = SledPanel;
            if (sl != null) Cmds.SledMove(SledWin.Dest.FromBuilding, sl, b.id, t, m, zone);
            else Cmds.TakeOut(b.id, t, m, Via.Window, zone);
            return true;
        }
    }
}
