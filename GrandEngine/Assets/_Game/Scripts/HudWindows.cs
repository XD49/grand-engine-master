using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v6.4 windows, Factorio-style as a starting point:
    //   TAB  inventory (left) + crafting by category (right). Hover anything and press 1-0 to put it on the quickbar.
    //   T    tech tree: research is where credits go.
    //   click an assembler: its recipe book.
    //   F9   playtest note: screenshot + markup + type (MarkUp.cs).
    public partial class Hud
    {
        public static bool InvOpen, TechOpen, MarkOpen;
        public static Assembler Book;
        public static bool Typing => MarkOpen;
        public static bool WindowOpen => InvOpen || TechOpen || TreeOpen || MarkOpen || Book != null || Open != null;
        public static void OpenBook(Assembler a) { Book = a; Open = null; InvOpen = TechOpen = false; Telemetry.Log("window", "name", "recipe_book"); }

        int craftTab;
        int hoverK = -1, hoverNext = -1;
        string tip = "", tipNext = "";
        float openedAt;

        static readonly string[] TabNames = { "Parts", "Logistics", "Production", "Engine" };
        static readonly BKind[][] TabKinds =
        {
            new BKind[0],
            new[] { BKind.Belt, BKind.Inserter, BKind.Splitter, BKind.Chest, BKind.Wall, BKind.Turret },
            new[] { BKind.Drill, BKind.BigDrill, BKind.Assembler, BKind.Lab, BKind.Forge },
            new BKind[0], // Engine: the Rack and the Combo arm are out of M1 (spec 9F); the tab is hidden while it is empty
        };

        static readonly K[] Nums = { K.N1, K.N2, K.N3, K.N4, K.N5, K.N6, K.N7, K.N8, K.N9, K.N0 };

        void WindowsUpdate()
        {
            // recode sign-off: Craft.Tick and Tech.Tick moved into Sim.Step; the research banner is Sim.Researched (set in Hud)
            Telemetry.Tick();
            if (MarkOpen) return; // MarkUp owns the keys and mouse while the F9 note is open
            // F9: not while a text box has the keys (a panel's text field) or the F1 menu is up
            if (In.Down(K.Mark) && GUIUtility.keyboardControl == 0 && !TestMapsMenu.Open) { MarkUp.For(this).Begin(); return; }
            bool wasOpen = InvOpen || TechOpen;
            if (In.Down(K.Shop)) { InvOpen = !InvOpen; TechOpen = TreeOpen = false; Book = null; Open = null; }
            if (In.Down(K.Tech)) { TechOpen = !TechOpen; InvOpen = TreeOpen = false; Book = null; Open = null; }
            TreeKeys();
            if (In.Down(K.Esc)) { InvOpen = TechOpen = false; Book = null; Open = null; }
            if (Book != null && !Book.Alive) Book = null;
            if (Open != null && !Open.Alive) Open = null;
            bool isOpen = InvOpen || TechOpen;
            if (isOpen && !wasOpen) { openedAt = Time.realtimeSinceStartup; Telemetry.Log("window", "name", InvOpen ? "inventory" : "tech"); }
            if (!isOpen && wasOpen) Telemetry.Log("window_close", "seconds", Time.realtimeSinceStartup - openedAt);
            if (InvOpen && hoverK >= 0)
                for (int i = 0; i < 10; i++) if (In.Down(Nums[i])) Quick.Set(i, (BKind)hoverK);
        }

        // MarkUp: the note was saved
        // The sim's answer to this player's commands (rebuild co-op days +1/+2): research started or queued.
        void OnCmd(Cmd c, CmdResult r)
        {
            if (this == null || c.player != 0) return;
            // day 10: the engine tree, relics and the trash flash when their command applies
            if (c.kind == CmdKind.EngineNode && r.Ok) { Sfx.Research(); flash = "ENGINE: " + EngineTree.Nodes[c.a].name.ToUpper(); flashColor = new Color(1f, 0.7f, 0.35f); flashT = 2f; return; }
            if (c.kind == CmdKind.BuyRelic && r.Ok) { Sfx.Stage(); flash = "RELIC: " + EngineTree.Relics[c.a].name.ToUpper(); flashColor = new Color(1f, 0.85f, 0.4f); flashT = 2.4f; return; }
            if (c.kind == CmdKind.Trash && r.Ok) { flash = $"THREW AWAY {r.why} {Ore.Name((OreType)c.a).ToUpper()}"; flashColor = new Color(1f, 0.7f, 0.5f); flashT = 1.2f; return; }
            if (c.kind != CmdKind.Research || c.a < 0 || c.a >= Tech.Nodes.Length) return;
            var nd = Tech.Nodes[c.a];
            if (r.code == 1) { flash = "RESEARCHING: " + nd.name.ToUpper(); flashColor = new Color(0.5f, 1f, 0.6f); flashT = 2f; }
            else if (r.code == 2 && Tech.LabNeeded) { flash = "QUEUED: " + nd.name.ToUpper() + "   BUILD A LAB: research needs a powered Lab"; flashColor = new Color(1f, 0.6f, 0.35f); flashT = 2.5f; } // B1b
            else if (r.code == 2) { flash = "QUEUED: " + nd.name.ToUpper(); flashColor = new Color(0.6f, 0.8f, 1f); flashT = 1.5f; }
        }
        void OnDestroy() { Cmds.OnResult -= OnCmd; }

        public void Noted(string what) { flash = "NOTED: " + what; flashColor = new Color(0.6f, 0.9f, 1f); flashT = 1.5f; }

        // ---------- drawing ----------
        void Windows(float s, float W, float H)
        {
            tipNext = ""; hoverNext = -1;
            if (InvOpen) Inventory(s, W, H);
            if (TechOpen) TechTree(s, W, H);
            if (TreeOpen) TreeWindow(s, W, H);
            if (Building.Live(Book)) RecipeBook(Book, s, W, H);
            if (Open != null) BuildingWindow(s, W, H);
            if (tipNext.Length > 0)
            {
                var m = Event.current.mousePosition;
                var st = GS(small, wordWrap: true);
                float tw = 380 * s, th = st.CalcHeight(new GUIContent(tipNext), tw - 16 * s) + 14 * s;
                var r = new Rect(Mathf.Min(m.x + 18, W - tw - 4), Mathf.Min(m.y + 18, H - th - 4), tw, th);
                Fill(r, new Color(0.05f, 0.05f, 0.07f, 0.95f));
                GUI.Label(new Rect(r.x + 8 * s, r.y + 6 * s, tw - 16 * s, th), tipNext, st);
            }
            if (Event.current.type == EventType.Repaint) { hoverK = hoverNext; tip = tipNext; }
        }

        // left click 0, right click 1, else -1
        static int Clicked(Rect r)
        {
            var ev = Event.current;
            if (ev.type != EventType.MouseDown || !r.Contains(ev.mousePosition)) return -1;
            ev.Use();
            return ev.button == 1 || ev.shift ? 1 : 0;
        }

        public static Color KindColor(BKind k)
        {
            switch (k)
            {
                case BKind.Belt: return new Color(0.55f, 0.55f, 0.6f);
                case BKind.Splitter: return new Color(0.75f, 0.7f, 0.35f);
                case BKind.Smelter: return new Color(0.8f, 0.42f, 0.25f);
                case BKind.Forge: return new Color(0.65f, 0.35f, 0.9f);
                case BKind.Drill: return new Color(0.5f, 0.55f, 0.6f);
                case BKind.BigDrill: return new Color(0.4f, 0.45f, 0.65f);
                case BKind.Assembler: return new Color(0.35f, 0.55f, 0.75f);
                case BKind.Rack: return new Color(0.85f, 0.55f, 0.2f);
                case BKind.Arm: return new Color(0.35f, 0.85f, 0.45f);
                case BKind.Chest: return new Color(0.6f, 0.45f, 0.3f);
                case BKind.Lab: return new Color(0.45f, 0.75f, 1f);
                case BKind.Wall: return new Color(0.5f, 0.52f, 0.56f);
                case BKind.Turret: return new Color(0.75f, 0.3f, 0.25f);
                default: return new Color(0.95f, 0.8f, 0.25f);
            }
        }

        static string Abbrev(BKind k)
        {
            switch (k)
            {
                case BKind.Belt: return "BELT"; case BKind.Splitter: return "SPLIT"; case BKind.Smelter: return "SMELT"; case BKind.Forge: return "FORGE";
                case BKind.Drill: return "DRILL"; case BKind.BigDrill: return "BIG\nDRILL"; case BKind.Assembler: return "ASM"; case BKind.Rack: return "RACK";
                case BKind.Arm: return "ARM"; case BKind.Chest: return "CHEST"; case BKind.Lab: return "LAB"; case BKind.Wall: return "WALL"; case BKind.Turret: return "GUN"; default: return "INS";
            }
        }

        public static string KindDesc(BKind k)
        {
            switch (k)
            {
                case BKind.Belt: return "Moves ore. Drag to lay a line; draw across a belt to make a crossing. Belts only feed belts: an inserter puts items into machines and the engine.";
                case BKind.Splitter: return "Splits a belt in two. Click it to filter one ore type.";
                case BKind.Smelter: return "Ore in, bar out. Bars are worth 3x their ore.";
                case BKind.Forge: return "Charge forge: 1 lens + 2 cut aurite make one charge. Slow.";
                case BKind.Drill: return "Goes on a small vein. Mines into its own buffer (holds 6): take it by hand or put an inserter on it. Sometimes finds a charge.";
                case BKind.BigDrill: return "Goes on a big vein. 3x a drill.";
                case BKind.Assembler: return "Makes parts from 3-4 inputs. Click it for the recipe book.";
                case BKind.Rack: return "Stoking rack by the engine: what an inserter puts on it becomes cards in your hand during a burn.";
                case BKind.Arm: return "Combo arm against the engine: catches a combo from its belt; Q fires it in a burn.";
                case BKind.Lab: return $"Lab: holds plugs and cams ({Lab.PerKind} of each). Research needs a lab: each unit eats its keys here as it starts, and every lab runs its own units. Inserters feed it, and pass keys lab to lab.";
                case BKind.Wall: return "Wall: slows raiders; they will break through. Go where they break in.";
                case BKind.Turret: return "Gun turret (2x2): shoots raiders in range. Place it in the heat; hold E to load clips (10 clips, 100 rounds).";
                case BKind.Chest: return "Chest: holds 400 items. Hold E to put in everything you carry; click an item on its panel to take it. Inserters put into it and take out of it.";
                default: return "Inserter: moves one item from the belt behind it into what is in front (engine, smelter, assembler, forge, rack). Belts can't do that on their own.";
            }
        }

        // HUD v1 slot plate: steel_lo 90%, 2 px steel_hi border at 40%; selected = 3 px brass; empty stock = the icon at 40%
        // Spec 9F (locked ui-hotbar-icons-m1): a building slot with an icon is A, flat steel: no kind colour, the 64 px icon at 44 px
        // in the 68 px slot; ran out = icon at 35% and the "0" in steel_hi (icon set v1, section 2). Count in Barlow Condensed Bold.
        void Slot(Rect r, Color c, string label, string count, bool dim, bool sel = false, Texture icon = null)
        {
            float s = Screen.height / 1080f;
            Fill(r, A(CSteelLo, 0.9f));
            Border(r, 2 * s, A(CSteelHi, 0.4f));
            var inner = new Rect(r.x + 6 * s, r.y + 6 * s, r.width - 12 * s, r.height - 12 * s);
            if (icon)
            {
                float isz = r.width * 44f / 68f;
                var oc = GUI.color; GUI.color = new Color(oc.r, oc.g, oc.b, oc.a * (dim ? 0.35f : 1f));
                GUI.DrawTexture(new Rect(r.center.x - isz / 2, r.center.y - isz / 2, isz, isz), icon, ScaleMode.ScaleToFit, true);
                GUI.color = oc;
            }
            else Fill(inner, A(c * 0.8f, dim ? 0.4f : 0.9f));
            if (sel) Border(r, 3 * s, CBrass);
            var ls = GS(small, alignment: TextAnchor.MiddleCenter, fontStyle: FontStyle.Bold, fontSize: Mathf.RoundToInt(14 * s), wordWrap: false);
            ls.normal.textColor = dim ? new Color(0.6f, 0.6f, 0.6f) : Color.white;
            if (!icon) GUI.Label(new Rect(inner.x, inner.y + 2, inner.width, inner.height * 0.62f), label, ls);
            if (count.Length > 0)
            {
                var cs = GS(ls, alignment: TextAnchor.LowerRight, fontSize: Mathf.RoundToInt(18 * s)); cs.normal.textColor = icon && dim ? CSteelHi : CBone;
                if (icon && UiFonts.Bold) { cs.font = UiFonts.Bold; cs.fontStyle = FontStyle.Normal; cs.fontSize = Mathf.RoundToInt(20 * s); }
                Shadowed(new Rect(inner.x, inner.y, inner.width - 1, inner.height + 2 * s), count, cs);
            }
        }

        // Spec 9F hotbar icons (Resources/UI/Hotbar, from tools/ui-mockups/export/hotbar-m1-64px); null = no icon for that kind (Rack, Arm)
        static readonly Texture2D[] icons = new Texture2D[GameState.Kinds];
        static readonly bool[] iconTried = new bool[GameState.Kinds];
        static Texture2D Icon(BKind k)
        {
            int i = (int)k;
            if (!iconTried[i]) { iconTried[i] = true; icons[i] = Resources.Load<Texture2D>($"UI/Hotbar/ICON_hotbar_{k}_v01"); if (!icons[i] && Quick.InM1(k)) LayoutModels.Placeholder($"hotbar icon ICON_hotbar_{k}_v01 (kind colour + name)"); }
            return icons[i];
        }

        void Hover(Rect r, string text, int kind = -1)
        {
            if (!r.Contains(Event.current.mousePosition)) return;
            tipNext = text; if (kind >= 0) hoverNext = kind;
            Fill(new Rect(r.x, r.y, r.width, 2), Color.white);
        }

        void Inventory(float s, float W, float H)
        {
            float slot = 62 * s, gap = 4 * s;
            float pw = 10 * (slot + gap) + 24 * s, ph = 470 * s;
            var left = Panel(new Rect(W / 2 - pw - 8 * s, H / 2 - ph / 2 - 60 * s, pw, ph));
            var right = Panel(new Rect(W / 2 + 8 * s, left.y, pw * 0.8f, ph));
            Fill(left, new Color(0.08f, 0.08f, 0.1f, 0.8f)); Fill(right, new Color(0.08f, 0.08f, 0.1f, 0.8f));

            // ---- inventory
            var en0 = Engineer.I;
            GUI.Label(new Rect(left.x + 12 * s, left.y + 8 * s, pw, 30 * s), $"INVENTORY      {en0?.carry.Count ?? 0} carried      embers {GameState.Embers}", mid);
            float x0 = left.x + 12 * s, y0 = left.y + 46 * s;
            int n = 0;
            System.Func<Rect> next = () => { var r = new Rect(x0 + (n % 10) * (slot + gap), y0 + (n / 10) * (slot + gap), slot, slot); n++; return r; };
            for (int i = 0; i < GameState.Kinds; i++)
            {
                if (GameState.Stock[i] <= 0 || !Quick.InM1((BKind)i)) continue;
                var k = (BKind)i; var r = next();
                Slot(r, KindColor(k), Abbrev(k), GameState.Stock[i].ToString(), false, false, Icon(k));
                Hover(r, $"{GameState.BNames[i].Replace(" x2", "")}  x{GameState.Stock[i]}\n{KindDesc(k)}\n\nClick: pick it to build.   Press 1-0: put it on the quickbar (now {Quick.KeyFor(k)}).", i);
                if (Clicked(r) == 0) { var b = Builder.I; b.sel = k; b.on = true; InvOpen = false; }
            }
            if (GameState.Catalysts > 0)
            {
                var r = next();
                Slot(r, new Color(0.8f, 0.35f, 1f), "CHRG", GameState.Catalysts.ToString(), false);
                Hover(r, $"Charge x{GameState.Catalysts}: a rare find (hand mining, drills, the charge forge).\nPress C at the engine before you ignite to socket one (up to {Tech.SocketCap}).\nEach socketed charge: more pay (+0.5x for the first, a bit less for each more), the red zone widens {Tune.ChargeRedWiden * 2:0} heat, the limit is harder to guess, more Ember shards, a bigger blast. A burn uses them up.");
            }
            var en = Engineer.I;
            if (en)
                foreach (var t in Ore.All)
                {
                    int c = 0; foreach (var o in en.carry) if (o == t) c++;
                    if (c == 0) continue;
                    var r = next();
                    Slot(r, Ore.Color(t), Short(t), c.ToString(), false);
                    var mk = Craft.ForItem(t);
                    Hover(r, $"{Ore.Name(t)} x{c} (carried). Fuel value {Ore.Value(t)} each.\n" + (mk != null ? $"Made from: {Craft.Ingredients(mk, false)} ({mk.time:0.#}s by hand)\n" : "Mined from a vein.\n") + $"Used in: {Craft.UsedIn(t)}\n\nRight-click: throw away 10.");
                    if (Clicked(r) == 1) Cmds.Send(new Cmd { kind = CmdKind.Trash, a = (int)t, b = 10 }); // day 10: a command; the flash comes with the result
                }
            while (n < 40) { var r = next(); Fill(r, new Color(0.14f, 0.14f, 0.16f, 0.9f)); }
            GUI.Label(new Rect(x0, left.yMax - 64 * s, pw - 24 * s, 56 * s), "Hover an item + 1-0: put it on the quickbar.  Right-click: throw away.\nTAB close   T tech tree   ESC close all", small);

            // ---- crafting
            float rx = right.x + 12 * s, ry = right.y + 8 * s, rw = right.width - 24 * s;
            GUI.Label(new Rect(rx, ry, rw, 30 * s), "CRAFTING", mid); ry += 38 * s;
            int nt = TabKinds[3].Length > 0 ? 4 : 3; if (craftTab >= nt) craftTab = 0; // the Engine tab hides while it is empty (9F)
            float tw = rw / nt;
            for (int i = 0; i < nt; i++)
            {
                var r = new Rect(rx + i * tw, ry, tw - 4 * s, 34 * s);
                Fill(r, i == craftTab ? new Color(1f, 0.6f, 0.2f, 0.55f) : new Color(0.2f, 0.2f, 0.23f, 0.9f));
                GUI.Label(r, TabNames[i], GS(center, fontStyle: FontStyle.Bold));
                if (Clicked(r) >= 0) craftTab = i;
            }
            ry += 44 * s;
            var recs = new List<Craft.Recipe>();
            if (craftTab == 0) recs.AddRange(Craft.Parts); else foreach (var k in TabKinds[craftTab]) recs.Add(Craft.For(k));
            for (int i = 0; i < recs.Count; i++)
            {
                var rc = recs[i];
                var r = new Rect(rx + (i % 5) * (slot + gap), ry + (i / 5) * (slot + 28 * s), slot, slot);
                bool on = rc.On; int steps = on ? Craft.Steps(rc) : 0; bool can = steps > 0;
                Slot(r, rc.building ? KindColor(rc.kind) : Ore.Color(rc.item), on ? (rc.building ? Abbrev(rc.kind) : Short(rc.item)) : "?", "", !can, false, on && rc.building ? Icon(rc.kind) : null);
                var cs = GS(small, alignment: TextAnchor.UpperCenter, fontSize: Mathf.RoundToInt(14 * s));
                cs.normal.textColor = can ? new Color(0.6f, 1f, 0.6f) : new Color(0.6f, 0.6f, 0.6f);
                GUI.Label(new Rect(r.x - 6 * s, r.yMax + 1, r.width + 12 * s, 22 * s), !on ? "locked" : steps == 1 ? "ready" : steps > 1 ? $"{steps} steps" : "need", cs);
                string nm = rc.name.Replace(" x2", "");
                string desc = rc.building ? KindDesc(rc.kind) + $"\nYou have {GameState.Stock[(int)rc.kind]}." : $"Fuel value {Ore.Value(rc.item)}. Used in: {Craft.UsedIn(rc.item)}";
                Hover(r, on
                    ? $"{rc.name}   {rc.time:0.#}s by hand\nNeeds: {Craft.Ingredients(rc, true)}   (you carry the number in brackets)" + (steps > 1 ? $"\nMissing parts are crafted first ({steps} steps in all)." : "") + $"\n{desc}\n\nClick: craft 1.   Right-click / shift-click: craft 5." + (rc.building ? $"\nPress 1-0: quickbar (now {Quick.KeyFor(rc.kind)})." : "")
                    : rc.building ? $"{nm}: {Tech.LockedText(rc.kind).Replace("Locked: ", "locked.\n")}" : $"{nm}: locked.\nResearch \"{rc.lockedBy}\" in the tech tree (T).", rc.building ? (int)rc.kind : -1);
                int click = Clicked(r);
                if (click >= 0 && on) Cmds.CraftAdd(rc, click == 1 ? 5 : 1); // day 10: a command
            }
            GUI.Label(new Rect(rx, right.yMax - 92 * s, rw, 86 * s), "Click to craft from what you carry; missing gears and bars are made for you. Crude belts, inserters, drills and chests take raw ore.\nThe engine smelts bars much faster. Locked: tech tree (T).", small);
        }

        // HUD v1: bottom right, right edge at 1896, bottom at 1072, up to 4 icons of 44 px, only while crafting
        void CraftQueue(float s, float W, float H)
        {
            if (Craft.Queue.Count == 0 || EngineCore.I.Running || Fight.On) return;
            float slot = 44 * s, gap = 6 * s; int n = Mathf.Min(4, Craft.Queue.Count);
            float pw = n * slot + (n - 1) * gap + 16 * s, ph = slot + 34 * s;
            var p = Plate(new Rect(W - 24 * s - pw, H - 8 * s - ph, pw, ph));
            GUI.Label(new Rect(p.x + 8 * s, p.y + 2 * s, pw, 22 * s), Craft.Queue.Count > 4 ? $"CRAFTING  +{Craft.Queue.Count - 4}" : "CRAFTING", Txt(13, CSteelHi));
            for (int i = 0; i < n; i++)
            {
                var q = Craft.Queue[i].r; bool inner = Craft.Queue[i].inner;
                var r = new Rect(p.x + 8 * s + i * (slot + gap), p.y + 26 * s, slot, slot);
                Slot(r, q.building ? KindColor(q.kind) : Ore.Color(q.item), q.building ? Abbrev(q.kind) : Short(q.item), q.amount > 1 ? q.amount.ToString() : "", false);
                if (i == 0) Fill(new Rect(r.x, r.yMax - 4 * s, r.width * Craft.Progress, 4 * s), CBrass);
                Hover(r, $"{q.name}" + (inner ? " (for the next step)" : "") + ": click to cancel this chain (you get the parts back)");
                if (Clicked(r) >= 0) { Cmds.Send(new Cmd { kind = CmdKind.CraftCancel, a = i }); break; }
            }
        }

        // HUD v1: ten 68 px slots, 8 px gaps, on the bottom edge (slot tops at H - 76 s), no panel; each slot is its own plate
        // brief 7 GC: the slot keys and small counts as ready strings (were a new string each, every frame)
        static readonly string[] KeyDigits = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
        static readonly string[] nums = new string[1000];
        static string Num(int n) => n >= 0 && n < nums.Length ? nums[n] ??= n.ToString() : n.ToString();
        void Quickbar(float s, float W, float H)
        {
            float slot = 68 * s, gap = 8 * s, bw = 10 * slot + 9 * gap;
            float drop = (1f - hotbarK) * 76 * s; // slides down and fades into fight / burn
            float x0 = W / 2 - bw / 2, top = H - 76 * s + drop;
            var b = Builder.I;
            var oc = GUI.color; GUI.color = new Color(1, 1, 1, hotbarK);
            var nl = Txt(13, CSteelHi, false, TextAnchor.UpperLeft); if (UiFonts.SemiBold) { nl.font = UiFonts.SemiBold; nl.fontSize = Mathf.RoundToInt(15 * s); } // key number
            for (int i = 0; i < 10; i++)
            {
                int ki = Quick.Slot[i]; if (ki >= 0 && !Quick.InM1((BKind)ki)) ki = -1; // 9F: a saved Rack / Arm slot shows empty
                bool selK = ki >= 0 && b.on && (int)b.sel == ki;
                var r = new Rect(x0 + i * (slot + gap), top - (selK ? 6 * s : 0), slot, slot);
                if (hotbarK > 0.9f) uiRects.Add(r);
                var keyR = new Rect(r.x + 5 * s, r.y + 2 * s, 30 * s, 18 * s);
                bool on = ki >= 0 && (Tech.Unlocked[ki] || GameState.Stock[ki] > 0);
                if (ki < 0 || !on && Tutorial.Active) { Fill(r, A(CHaze, 0.8f)); GUI.Label(keyR, KeyDigits[i], nl); continue; } // tutorial: unlocked items only
                var k = (BKind)ki;
                float glow = Time.time - Tutorial.Glow[ki];
                if (glow < Knobs.Get("unlock_glow_s", 2f)) Fill(new Rect(r.x - 4 * s, r.y - 4 * s, r.width + 8 * s, r.height + 8 * s), A(CHeat, 0.9f * (1f - glow / Knobs.Get("unlock_glow_s", 2f)) * (0.6f + 0.4f * Mathf.Sin(Time.time * 12f))));
                if (!on) Fill(r, A(CHaze, 0.8f));
                else Slot(r, KindColor(k), Abbrev(k), Num(GameState.Stock[ki]), GameState.Stock[ki] == 0, selK, Icon(k));
                GUI.Label(keyR, KeyDigits[i], nl);
                if (r.Contains(Event.current.mousePosition)) // brief 7 GC: the tip text is built only under the mouse (Hover ignores it elsewhere)
                    Hover(r, on ? $"{GameState.BNames[ki].Replace(" x2", "")}: {GameState.Stock[ki]} in stock" + (GameState.Stock[ki] == 0 ? "  (craft more: TAB)" : "") + "\nRight-click clears the slot."
                                : Tech.LockedText(k), ki);
                int c = Clicked(r);
                if (c == 0 && on) { b.sel = k; b.on = true; }
                else if (c == 1) Quick.Slot[i] = -1;
            }
            GUI.color = oc;
            // the item name for 1.5 s after a pick, then a 0.3 s fade (970-992)
            float age = Time.unscaledTime - pickT;
            if (pickKind >= 0 && age < 1.8f)
            {
                float a = Mathf.Clamp01((1.8f - age) / 0.3f) * hotbarK;
                Shadowed(new Rect(0, 970 * s + drop, W, 22 * s), GameState.BNames[pickKind].Replace(" x2", ""), Txt(18, A(CBone, a), true, TextAnchor.MiddleCenter));
            }
            // the help line moved to the Esc / help page (HUD v1)
        }

        // v7.4.1: short part names so a node's cost fits
        static string ShortCost(string c) => c.Replace("copper bar", "Cu bar").Replace("iron bar", "Fe bar").Replace("cut aurite", "Au cut");

        void TechTree(float s, float W, float H)
        {
            float nw = 230 * s, nh = 80 * s, cx = 262 * s, cy = 98 * s;
            float pw = 6 * cx + 30 * s, ph = 6 * cy + 110 * s;
            var p = Panel(new Rect(W / 2 - pw / 2, H / 2 - ph / 2 - 40 * s, pw, ph));
            Fill(p, new Color(0.05f, 0.06f, 0.09f, 0.85f));
            GUI.Label(new Rect(p.x + 16 * s, p.y + 10 * s, pw, 32 * s), $"TECH TREE      paid from labs, then what you carry      speed x{Tech.Speed:0.0}      embers {GameState.Embers}      researched {Tech.Done.Count}/{Tech.Nodes.Length}" + (Tech.Active != null ? $"      now: {Tech.Active.name} {Tech.ActiveProgress * 100:0}%" : ""), mid);
            float ox = p.x + 18 * s, oy = p.y + 58 * s;
            System.Func<Tech.Node, Rect> R = nd => new Rect(ox + nd.col * cx, oy + nd.row * cy, nw, nh);
            // links first
            foreach (var nd in Tech.Nodes)
                foreach (var rq in nd.req)
                {
                    var a = R(Tech.Find(rq)); var bR = R(nd);
                    var lc = Tech.Done.Contains(rq) ? new Color(0.45f, 0.9f, 0.5f, 0.8f) : new Color(0.4f, 0.4f, 0.45f, 0.8f);
                    float mx = a.xMax + (bR.x - a.xMax) * 0.5f, ay = a.center.y, by = bR.center.y;
                    Fill(new Rect(a.xMax, ay - 1.5f * s, mx - a.xMax, 3 * s), lc);
                    Fill(new Rect(mx - 1.5f * s, Mathf.Min(ay, by) - 1.5f * s, 3 * s, Mathf.Abs(by - ay) + 3 * s), lc);
                    Fill(new Rect(mx, by - 1.5f * s, bR.x - mx, 3 * s), lc);
                }
            foreach (var nd in Tech.Nodes)
            {
                var r = R(nd);
                bool done = Tech.Done.Contains(nd.id), active = Tech.Active == nd, avail = Tech.Available(nd), afford = Tech.Affordable(nd), queued = Tech.Queued(nd), canQ = Tech.Queueable(nd);
                int qi = Tech.Queue.IndexOf(nd);
                var bg = done ? new Color(0.15f, 0.45f, 0.2f, 0.95f) : avail ? (afford ? new Color(0.55f, 0.32f, 0.08f, 0.95f) : new Color(0.3f, 0.2f, 0.1f, 0.95f)) : new Color(0.15f, 0.15f, 0.17f, 0.95f);
                Fill(r, active ? new Color(0.12f, 0.3f, 0.45f, 0.95f) : queued ? new Color(0.2f, 0.25f, 0.4f, 0.95f) : bg);
                if (queued) { var qs = GS(small, fontStyle: FontStyle.Bold, alignment: TextAnchor.UpperRight); qs.normal.textColor = new Color(0.6f, 0.8f, 1f); GUI.Label(new Rect(r.x, r.y + 6 * s, r.width - 8 * s, 24 * s), $"#{qi + 1}", qs); }
                if (active) Fill(new Rect(r.x, r.yMax - 6 * s, r.width * Tech.ActiveProgress, 6 * s), new Color(0.4f, 0.8f, 1f));
                if (avail && afford && Tech.Active == null) { float k = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4f); Fill(new Rect(r.x, r.y, r.width, 3 * s), new Color(1f, 0.7f, 0.3f, k)); }
                var ts = GS(small, fontStyle: FontStyle.Bold, wordWrap: false);
                ts.normal.textColor = avail || done || queued ? Color.white : new Color(0.55f, 0.55f, 0.58f);
                GUI.Label(new Rect(r.x + 8 * s, r.y + 6 * s, r.width - 12 * s, 24 * s), nd.name, ts);
                var cs = GS(small, wordWrap: true, fontSize: Mathf.RoundToInt(small.fontSize * 0.88f));
                cs.normal.textColor = done ? new Color(0.6f, 1f, 0.6f) : afford ? new Color(1f, 0.85f, 0.4f) : new Color(0.65f, 0.6f, 0.55f);
                GUI.Label(new Rect(r.x + 8 * s, r.y + 30 * s, r.width - 12 * s, 46 * s), done ? "researched" : active ? $"researching {Tech.ActiveProgress * 100:0}%" : ShortCost(Tech.CostText(nd, false)) + $"  {Tech.ResearchTime(nd):0}s", cs);
                string need = ""; foreach (var rq in nd.req) if (!Tech.Done.Contains(rq)) need += (need.Length > 0 ? ", " : "") + Tech.Find(rq).name;
                string tail = queued ? $"\nQueued #{qi + 1}: it starts when its parents are done. Click to take it out of the queue."
                    : canQ ? (Tech.LabNeeded ? "\nBuild a Lab: research needs a powered Lab now. Click to queue it." : Tech.Active == null && avail && afford ? "\nClick to start." : "\nClick to queue it.") : "";
                Hover(r, nd.name + "\n" + nd.desc + "\n\n" + (done ? "Researched." : active ? $"Researching: {Tech.ActiveProgress * 100:0}%, about {Tech.ActiveLeft:0}s left with the labs working now." : (need.Length > 0 ? "Needs: " + need + "\n" : "") + $"Costs {Tech.CostText(nd, true)}: {Tech.Units(nd)} units of {Tech.UnitTime(nd):0}s in a lab.\nFeed plugs (and cams) into labs; each lab runs its own units.") + tail);
                if (Clicked(r) >= 0 && (queued || canQ))
                {
                    if (!Cmds.IsPending(CmdKind.Research)) Cmds.Send(new Cmd { kind = CmdKind.Research, a = Cmds.NodeIndex(nd) }); // the flash comes back in OnCmd
                }
            }
            GUI.Label(new Rect(p.x + 16 * s, p.yMax - 36 * s, pw, 26 * s), (Tech.LabNeeded ? "BUILD A LAB: research needs a powered Lab.  " : "") + (Tech.Queue.Count > 0 ? $"Queue: {Tech.Queue.Count} waiting (next: {Tech.Waiting.name}).  " : "") + "Click nodes to start or queue them (chains are fine); click a queued node to remove it.  Embers come from shipping out of the red.   T / ESC close", small);
        }

        void RecipeBook(Assembler a, float s, float W, float H)
        {
            float pw = 840 * s, ph = 120 * s + Assembler.Recipes.Length * 96 * s;
            var p = Panel(new Rect(W / 2 - pw / 2, H / 2 - ph / 2 - 60 * s, pw, ph));
            Fill(p, new Color(0.05f, 0.07f, 0.1f, 0.88f));
            GUI.Label(new Rect(p.x + 16 * s, p.y + 10 * s, pw, 32 * s), "ASSEMBLER: RECIPE BOOK", mid);
            GUI.Label(new Rect(p.x + 16 * s, p.y + 42 * s, pw - 32 * s, 26 * s), "Ingredients enter from the back and sides; the part leaves from the front.", small);
            float y = p.y + 76 * s;
            for (int i = 0; i < Assembler.Recipes.Length; i++)
            {
                var rc = Assembler.Recipes[i];
                bool on = Tech.RecipeOn[i], sel = a.recipe == i;
                var r = new Rect(p.x + 16 * s, y, pw - 32 * s, 86 * s);
                Fill(r, sel ? new Color(0.55f, 0.32f, 0.08f, 0.9f) : on ? new Color(0.16f, 0.18f, 0.22f, 0.95f) : new Color(0.12f, 0.12f, 0.13f, 0.95f));
                Slot(new Rect(r.x + 8 * s, r.y + 8 * s, 70 * s, 70 * s), Ore.Color(rc.outT), on ? rc.name.ToUpper() : "?", "", !on);
                var ts = GS(mid); ts.normal.textColor = on ? Color.white : new Color(0.55f, 0.55f, 0.58f);
                GUI.Label(new Rect(r.x + 92 * s, r.y + 6 * s, 400 * s, 30 * s), $"{rc.name}   value {Ore.Value(rc.outT)}   {rc.time:0}s   ({60f / rc.time:0.#}/min)", ts);
                // ingredient tags
                float ix = r.x + 92 * s;
                var listed = new System.Collections.Generic.List<OreType>();
                foreach (var t in rc.ins)
                {
                    if (listed.Contains(t)) continue; listed.Add(t);
                    int c = 0; foreach (var u in rc.ins) if (u == t) c++;
                    var tag = new Rect(ix, r.y + 44 * s, 150 * s, 32 * s);
                    Fill(tag, Ore.Color(t) * 0.6f + new Color(0, 0, 0, 0.4f));
                    GUI.Label(tag, $" {c} x {Ore.Name(t)}", GS(small, fontStyle: FontStyle.Bold, alignment: TextAnchor.MiddleLeft, wordWrap: false));
                    ix += 158 * s;
                }
                if (!on) GUI.Label(new Rect(ix + 6 * s, r.y + 46 * s, 260 * s, 30 * s), $"Research \"{(i == 1 ? "Electronics" : i == 2 ? "Optics" : "Automation")}\" (T)", small);
                if (Clicked(r) >= 0 && on) Cmds.Send(new Cmd { kind = CmdKind.SetRecipe, id = a.id, a = i });
                y += 96 * s;
            }
            GUI.Label(new Rect(p.x + 16 * s, p.yMax - 34 * s, pw, 26 * s), "Click a recipe to set it (what it held comes back to you).   ESC close", small);
            if (Event.current.type == EventType.MouseDown && !p.Contains(Event.current.mousePosition)) { Book = null; Event.current.Use(); }
        }
    }
}
