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
        public static bool WindowOpen => InvOpen || TechOpen || TreeOpen || MarkOpen || Book != null || Open != null || PauseScreen.On; // audit A6: paused counts as a window (the camera frees the cursor)
        public static void OpenBook(Assembler a) { Book = a; Open = null; InvOpen = TechOpen = false; Telemetry.Log("window", "name", "recipe_book"); }

        static int craftTab; // C4 P1: the last-used MAKE tab is remembered
        internal static void ShotTab(int i) { craftTab = i; } // HUD shots
        internal void ShotFlash(string t, Color c, float left) { flash = t; flashColor = c; flashT = left; } // HUD shots
        static bool onlyCan; float makeScroll; // "Only what I can make [C]", the grid's scroll in lines
        int hoverK = -1, hoverNext = -1;
        string tip = "", tipNext = "";
        float openedAt;

        // C4 P1 MAKE v04 (spec 9): big tabs, a packed grid, each subgroup on a new line. A tile is a building, a part, or -1 = a clip.
        static readonly string[] TabNames = { "LOGISTICS", "PRODUCTION", "PARTS", "FIGHT" };
        struct MakeTile { public Craft.Recipe r; public bool clip; }
        static List<List<MakeTile>>[] makeGroups;
        static List<List<MakeTile>>[] MakeGroups()
        {
            if (makeGroups != null) return makeGroups;
            MakeTile Bk(BKind k) => new MakeTile { r = Craft.For(k) };
            MakeTile Pt(OreType t) => new MakeTile { r = Craft.ForItem(t) };
            List<MakeTile> G(params MakeTile[] t) => new List<MakeTile>(t);
            makeGroups = new[]
            {
                new List<List<MakeTile>> { G(Bk(BKind.Chest)), G(Bk(BKind.Belt), Bk(BKind.Splitter)), G(Bk(BKind.Inserter)) },
                new List<List<MakeTile>> { G(Bk(BKind.Drill), Bk(BKind.BigDrill)), G(Bk(BKind.Forge)), G(Bk(BKind.Assembler)), G(Bk(BKind.Lab)) },
                new List<List<MakeTile>> { G(Pt(OreType.IronBar), Pt(OreType.CopperBar), Pt(OreType.AuriteCut)), G(Pt(OreType.Gear), Pt(OreType.Circuit), Pt(OreType.Lens)), G(Pt(OreType.Plug), Pt(OreType.Cam)) },
                new List<List<MakeTile>> { G(Bk(BKind.Turret), new MakeTile { clip = true }), G(Bk(BKind.Wall)) }, // clip: 1 iron bar (Fight.QueueClip, the J key)
            };
            return makeGroups;
        }
        // how many items you can make now from what you carry (crafts x amount), cached 0.25 s (the planner is not free)
        static readonly Dictionary<Craft.Recipe, int> canCache = new Dictionary<Craft.Recipe, int>();
        static float canAt = -1f;
        static int CanMakeNow(MakeTile t)
        {
            var en = Engineer.I; if (!en) return 0;
            if (t.clip) return Fight.ClipBars > 0 ? (HudShot.On && HudShot.Bars >= 0 ? HudShot.Bars : en.CountOf(OreType.IronBar)) / Fight.ClipBars : 99; // + HUD shots
            if (Time.unscaledTime - canAt > 0.25f) { canCache.Clear(); canAt = Time.unscaledTime; }
            if (!canCache.TryGetValue(t.r, out int n)) canCache[t.r] = n = Craft.CountCanMake(t.r, 99) * t.r.amount;
            return n;
        }

        static readonly K[] Nums = { K.N1, K.N2, K.N3, K.N4, K.N5, K.N6, K.N7, K.N8, K.N9, K.N0 };

        void WindowsUpdate()
        {
            // recode sign-off: Craft.Tick and Tech.Tick moved into Sim.Step; the research banner is Sim.Researched (set in Hud)
            Telemetry.Tick();
            if (said != null) { flash = said.ToUpper(); flashColor = new Color(1f, 0.7f, 0.5f); flashT = 1.4f; said = null; }
            if (MarkOpen) return; // MarkUp owns the keys and mouse while the F9 note is open
            // F9: not while a text box has the keys (a panel's text field) or the F1 menu is up
            if (In.Down(K.Mark) && GUIUtility.keyboardControl == 0 && !TestMapsMenu.Open) { MarkUp.For(this).Begin(); return; }
            bool wasOpen = InvOpen || TechOpen, anyWin = WindowOpen;
            if (In.Down(K.Shop)) { InvOpen = !InvOpen; TechOpen = TreeOpen = false; Book = null; Open = null; }
            if (In.Down(K.Tech)) { TechOpen = !TechOpen; InvOpen = TreeOpen = false; Book = null; Open = null; }
            TreeKeys();
            if (In.Down(K.Esc))
            {
                bool hand = !anyWin && !Engineer.Seated && (Builder.I && Builder.I.on || Quick.HeldItem >= 0 && !HotbarHidden); // audit C3: a hidden hand is not emptied unseen
                if (hand) { if (Builder.I) Builder.I.on = false; Quick.Held2 = -1; Quick.HeldItem = Item.None; Quick.HeldN = 0; } // C4 P1: Esc empties the hand
                InvOpen = TechOpen = false; Book = null; Open = null;
                if (anyWin || hand) In.UseEsc(); // audit C4: one Esc = one thing
            }
            if (Book != null && !Book.Alive) Book = null;
            if (Open != null && !Open.Alive) Open = null;
            bool isOpen = InvOpen || TechOpen;
            if (isOpen && !wasOpen) { openedAt = Time.realtimeSinceStartup; Telemetry.Log("window", "name", InvOpen ? "inventory" : "tech"); }
            if (!isOpen && wasOpen) Telemetry.Log("window_close", "seconds", Time.realtimeSinceStartup - openedAt);
            if (InvOpen && In.Down(K.Catalyst)) onlyCan = !onlyCan; // C4 P1: "Only what I can make [C]"
            if (InvOpen && hoverK >= 0)
                for (int i = 0; i < 10; i++) if (In.Down(Nums[i])) Quick.Set(i, hoverK); // hoverK is an item id (C4 P2)
        }

        // MarkUp: the note was saved
        // The sim's answer to this player's commands (rebuild co-op days +1/+2): research started or queued.
        void OnCmd(Cmd c, CmdResult r)
        {
            if (this == null || c.player != 0) return;
            if (c.kind == CmdKind.Put && Quick.TrayPutSent && (Via)c.dir == Via.Hand) // C4 P3b: all in = the pick is used; part = the rest stays picked; none = kept
            { Quick.TrayPutSent = false; if (r.Ok) Quick.HeldN = r.n >= c.b ? 0 : Quick.HeldN > 0 ? Mathf.Max(1, Quick.HeldN - r.n) : 0; }
            // day 10: the engine tree, relics and the trash flash when their command applies
            if (c.kind == CmdKind.EngineNode && r.Ok) { Sfx.Research(); flash = "ENGINE: " + EngineTree.Nodes[c.a].name.ToUpper(); flashColor = new Color(1f, 0.7f, 0.35f); flashT = 2f; return; }
            if (c.kind == CmdKind.BuyRelic && r.Ok) { Sfx.Stage(); flash = "RELIC: " + EngineTree.Relics[c.a].name.ToUpper(); flashColor = new Color(1f, 0.85f, 0.4f); flashT = 2.4f; return; }
            if (!r.Ok && (c.kind == CmdKind.Put && (c.b > 1 || (Via)c.dir == Via.Window) || c.kind == CmdKind.Take && (Via)c.dir == Via.Window)) { flash = r.why.ToUpper(); flashColor = new Color(1f, 0.7f, 0.5f); flashT = 1.4f; return; } // C4 P3
            if (c.kind == CmdKind.Trash && r.Ok) { flash = $"THREW AWAY {r.why} {Ore.Name((OreType)c.a).ToUpper()}"; flashColor = new Color(1f, 0.7f, 0.5f); flashT = 1.2f; return; }
            if (c.kind != CmdKind.Research || c.a < 0 || c.a >= Tech.Nodes.Length) return;
            var nd = Tech.Nodes[c.a];
            if (r.code == 1 && Tech.LabNeeded) { flash = "RESEARCHING: " + nd.name.ToUpper() + "   BUILD A LAB: research needs a powered Lab"; flashColor = new Color(1f, 0.6f, 0.35f); flashT = 2.5f; } // audit B8
            else if (r.code == 1) { flash = "RESEARCHING: " + nd.name.ToUpper(); flashColor = new Color(0.5f, 1f, 0.6f); flashT = 2f; }
            else if (r.code == 2 && Tech.LabNeeded) { flash = "QUEUED: " + nd.name.ToUpper() + "   BUILD A LAB: research needs a powered Lab"; flashColor = new Color(1f, 0.6f, 0.35f); flashT = 2.5f; } // B1b
            else if (r.code == 2) { flash = "QUEUED: " + nd.name.ToUpper(); flashColor = new Color(0.6f, 0.8f, 1f); flashT = 1.5f; }
        }
        void OnDestroy() { Cmds.OnResult -= OnCmd; }

        // C4 P3: a short refusal line from anywhere (a tray click with nothing to put, a window slot out of reach)
        static string said;
        public static void Say(string what) => said = what;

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
            DragUpdate(Screen.height / 1080f);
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

        // C4 P2 pack helpers
        static string ItemLabel(int id) => Item.IsBuilding(id) ? Abbrev((BKind)id) : Item.IsOre(id) ? Short(Item.OreOf(id)) : id == Item.Clip ? "CLIP" : id == Item.Charge ? "CHRG" : id == Item.Gun ? "GUN" : "?";
        string PackTip(int id)
        {
            int c = Item.Count(id);
            if (Item.IsBuilding(id)) { var k = (BKind)id; return $"{Item.Name(id)}  x{c}\n{KindDesc(k)}\n\nClick: pick it to build.   Drag onto the hotbar or press 1-0: a shortcut (now {Quick.KeyFor(k)})." + (IsoCamera.Third ? "" : "\nDrag it onto row 2: a Shift + 1-0 shortcut."); }
            if (Item.IsOre(id))
            {
                var t = Item.OreOf(id); var mk = Craft.ForItem(t);
                return $"{Ore.Name(t)} x{c} (carried). Fuel value {Ore.Value(t)} each.\n" + (mk != null ? $"Made from: {Craft.Ingredients(mk, false)} ({mk.time:0.#}s by hand)\n" : "Mined from a vein.\n") + $"Used in: {Craft.UsedIn(t)}\n\nDrag onto the hotbar: a shortcut.   Right-click: throw away 10.";
            }
            if (id == Item.Charge) return $"Charge x{c}: a rare find (hand mining, drills, the charge forge).\nPress C at the engine before you ignite to socket one (up to {Tech.SocketCap}).\nEach socketed charge: more pay (+0.5x for the first, a bit less for each more), the red zone widens {Tune.ChargeRedWiden * 2:0} heat, the limit is harder to guess, more Ember shards, a bigger blast. A burn uses them up.";
            if (id == Item.Clip) return $"Clips x{c} (10 rounds each). Make them in MAKE > FIGHT (1 iron bar).\n\nDrag onto the hotbar: a shortcut.";
            return $"{Item.Name(id)} x{c}\n\nDrag onto the hotbar: a shortcut.";
        }

        // M1 lean windows build sheet v01, B: TAB = pack (404,218-1018,638) + craft (1030,218-1520,638), centred; px at 960 high.
        // Cut: "0 carried", the footers, "search (later)"; "Only what I can make [C]" is a toggle icon (the C key stays).
        void Inventory(float s, float W, float H)
        {
            WinTex();
            float k = H / 960f, cx = W / 2f;
            var left = WinBody(new Rect(cx - 620f * k, 218f * k, 614f * k, 420f * k));
            var right = WinBody(new Rect(cx + 6f * k, 218f * k, 490f * k, 420f * k));

            // ---- the pack: one 10 x 4 grid of stacks; past 40 the extra stacks show red under it (the cap is knob pack_cap)
            var stacks = Pack.Stacks();
            GUI.Label(new Rect(left.x + 14f * k, left.y + 6f * k, 300f * k, 24f * k), "INVENTORY", T9(15, CBone, true, TextAnchor.MiddleLeft));
            if (GameState.Embers > 0) GUI.Label(new Rect(left.xMax - 160f * k, left.y + 6f * k, 146f * k, 24f * k), $"embers {GameState.Embers}", T9(14, CEmber, true, TextAnchor.MiddleRight));
            float slot = 57f * k, gap = 2f * k, x0 = left.x + 12f * k, y0 = left.y + 34f * k;
            var evp = Event.current;
            int shown = Mathf.Max(Pack.SlotsMax, Mathf.Min(stacks.Count, Pack.SlotsMax + 10));
            for (int n = 0; n < shown; n++)
            {
                var r = new Rect(x0 + (n % 10) * (slot + gap), y0 + (n / 10) * (slot + gap), slot, slot);
                if (n >= stacks.Count) { WinSlot(r, true); continue; }
                var st = stacks[n]; int id = st.id;
                Slot(r, Item.ColorOf(id), ItemLabel(id), Num(st.n), false, false, Item.IsBuilding(id) ? Icon((BKind)id) : null);
                if (n >= Pack.SlotsMax) Border(r, 2 * s, CDanger);
                if (!r.Contains(evp.mousePosition)) continue;
                Hover(r, PackTip(id) + (n >= Pack.SlotsMax ? "\nOver the 40 slots." : ""), id);
                if (evp.type != EventType.MouseDown) continue;
                if (evp.button == 0 && !evp.shift) { dragK = id; dragN = st.n; dragFrom2 = -1; dragAt = evp.mousePosition; dragMoved = false; Dragging = true; evp.Use(); } // press = drag; let go without moving = click (take the stack)
                else if (evp.button == 1 && evp.control) { if (Item.IsOre(id)) Cmds.Send(new Cmd { kind = CmdKind.Trash, a = (int)Item.OreOf(id), b = 10 }); evp.Use(); } // day 10: a command; the flash comes with the result
                else if (evp.button == 1) { if (!Item.IsBuilding(id)) Quick.Hold(id, (st.n + 1) / 2); evp.Use(); } // C4 P3: half the stack in hand
                else if (evp.button == 0 && evp.shift) { ShiftIntoTray(id); evp.Use(); }
            }
            if (stacks.Count > Pack.SlotsMax + 10) GUI.Label(new Rect(x0, y0 + 5 * (slot + gap), 300f * k, 20f * k), $"+{stacks.Count - Pack.SlotsMax - 10} more", T9(13, CSteelHi, false, TextAnchor.MiddleLeft));

            // ---- craft: the title, the C toggle icon, 4 tabs at y 258-286 (active #C47828, bone text), tiles of 54 px
            float rx = right.x + 12f * k, rw = right.width - 24f * k;
            GUI.Label(new Rect(rx + 2f * k, right.y + 6f * k, 200f * k, 24f * k), "CRAFT", T9(15, CBone, true, TextAnchor.MiddleLeft));
            var tog = new Rect(right.xMax - 34f * k, right.y + 8f * k, 20f * k, 20f * k); // "only what I can make" (C)
            Border(tog, 2f * k, onlyCan ? CAccent : A(CSteelHi, 0.7f)); if (onlyCan) Fill(new Rect(tog.x + 5f * k, tog.y + 5f * k, 10f * k, 10f * k), CAccent);
            if (tog.Contains(evp.mousePosition)) Hover(tog, "Only what I can make (C)");
            if (Clicked(tog) >= 0) onlyCan = !onlyCan;
            var groups = MakeGroups(); int nt = groups.Length; craftTab = Mathf.Clamp(craftTab, 0, nt - 1);
            float tw = rw / nt, ry = 258f * k;
            for (int i = 0; i < nt; i++)
            {
                var r = new Rect(rx + i * tw, ry, tw - 3f * k, 28f * k);
                Fill(r, i == craftTab ? CTabOn : A(CHaze, 0.95f));
                GUI.Label(r, TabNames[i].Substring(0, 1) + TabNames[i].Substring(1).ToLower(), T9(13, i == craftTab ? CBone : CSteelHi, true, TextAnchor.MiddleCenter));
                if (Clicked(r) >= 0 && craftTab != i) { craftTab = i; makeScroll = 0; }
            }
            ry = 296f * k;
            // lay out the tiles: each subgroup on a new line, wrapping at 8
            float ts = 54f * k, tg = 4f * k; int lines = 0, col = 0, per = Mathf.Max(1, Mathf.FloorToInt((rw + tg) / (ts + tg)));
            var cells = new List<(MakeTile t, int line, int col)>();
            foreach (var grp in groups[craftTab])
            {
                col = 0; bool any = false;
                foreach (var t in grp)
                {
                    bool locked = !t.clip && !t.r.On;
                    if (onlyCan && (locked || CanMakeNow(t) <= 0)) continue;
                    if (col == per) { col = 0; lines++; }
                    cells.Add((t, lines, col++)); any = true;
                }
                if (any) lines++;
            }
            int Show = Mathf.Max(1, Mathf.FloorToInt((right.yMax - ry - 8f * k) / (ts + tg)));
            var grid = new Rect(rx, ry, rw, Show * (ts + tg));
            if (Event.current.type == EventType.ScrollWheel && grid.Contains(Event.current.mousePosition)) { makeScroll += Mathf.Sign(Event.current.delta.y); Event.current.Use(); }
            makeScroll = Mathf.Clamp(makeScroll, 0, Mathf.Max(0, lines - Show));
            int sc = Mathf.RoundToInt(makeScroll);
            if (lines > Show) // the thin bar on the right
            {
                var bar = new Rect(right.xMax - 7f * k, grid.y, 3f * k, grid.height);
                Fill(bar, A(CSteelHi, 0.2f));
                Fill(new Rect(bar.x, bar.y + bar.height * sc / lines, bar.width, bar.height * Show / lines), A(CSteelHi, 0.8f));
            }
            foreach (var c in cells)
            {
                if (c.line < sc || c.line >= sc + Show) continue;
                var r = new Rect(rx + c.col * (ts + tg), ry + (c.line - sc) * (ts + tg), ts, ts);
                MakeTileDraw(c.t, r, s);
            }
        }

        // a tile: "need" = dim, locked = a dark tile with a padlock; the Clip tile is lit when you hold a bar, its count = clips you can make
        void MakeTileDraw(MakeTile t, Rect r, float s)
        {
            float k = Screen.height / 960f;
            bool on = t.clip || t.r.On; int n = on ? CanMakeNow(t) : 0;
            if (!on)
            {
                Fill(r, A(Hex(0x0C0D10), 0.95f)); Border(r, 1f * k, A(CSteelHi, 0.25f));
                var c = r.center; // the padlock, drawn in code
                Fill(new Rect(c.x - 8f * k, c.y - 2f * k, 16f * k, 12f * k), A(CSteelHi, 0.7f));
                Border(new Rect(c.x - 5f * k, c.y - 10f * k, 10f * k, 10f * k), 2f * k, A(CSteelHi, 0.7f));
            }
            else if (t.clip)
            {
                WinSlot(r, n <= 0, n > 0 ? CAccent : (Color?)null);
                Tex(new Rect(r.x + 9f * k, r.y + 6f * k, r.width - 18f * k, r.height - 18f * k), tIcoClip, n > 0 ? Color.white : A(Color.white, 0.4f));
                TileCount(r, Num(Mathf.Min(n, 999)), k, n > 0 ? CBone : CSteelHi);
            }
            else
            {
                Texture icon = t.r.building ? Icon(t.r.kind) : null;
                string label = t.r.building ? Abbrev(t.r.kind) : Short(t.r.item);
                Color col = t.r.building ? KindColor(t.r.kind) : Ore.Color(t.r.item);
                Slot(r, col, label, Num(Mathf.Min(n, 999)), n <= 0, false, icon);
            }
            if (!r.Contains(Event.current.mousePosition)) return;
            string nm = t.clip ? "Clip" : t.r.name.Replace(" x2", "");
            var en = Engineer.I;
            if (!on)
                Hover(r, t.r.building ? $"{nm}: {Tech.LockedText(t.r.kind).Replace("Locked: ", "locked.\n")}" : $"{nm}: locked.\nResearch \"{t.r.lockedBy}\" (T).", t.r.building ? (int)t.r.kind : -1);
            else if (t.clip)
                Hover(r, $"bar {Fight.ClipBars} \u2192 {Knobs.GetI("clip_rounds", 10)}"); // lean sheet: "bar 1 -> 10" (1 iron bar makes a clip of 10 rounds)
            else
            {
                string makes = t.r.building ? $"{t.r.amount} {nm.ToLower()} (you have {GameState.Stock[(int)t.r.kind]})" : $"{t.r.amount} {nm.ToLower()} (you carry {(en ? en.CountOf(t.r.item) : 0)})";
                Hover(r, $"{nm}   {t.r.time:0.#}s\nNEEDS  {Craft.Ingredients(t.r, true)}\nMAKES  {makes}", t.r.building ? (int)t.r.kind : -1);
            }
            int click = Clicked(r);
            if (click >= 0 && on) MakeClick(t, click);
        }

        static void MakeClick(MakeTile t, int click)
        {
            int times = click == 1 ? 5 : 1;
            if (t.clip) { Cmds.Send(new Cmd { kind = CmdKind.CraftClip, b = times }); return; } // Lead review fix 3: a command, not a direct call
            Cmds.CraftAdd(t.r, times); // day 10: a command
        }

        static void DashedBox(Rect r, float t, Color c)
        {
            float d = 6 * t * 1.5f;
            for (float x = r.x; x < r.xMax; x += 2 * d) { Fill(new Rect(x, r.y, Mathf.Min(d, r.xMax - x), t), c); Fill(new Rect(x, r.yMax - t, Mathf.Min(d, r.xMax - x), t), c); }
            for (float y = r.y; y < r.yMax; y += 2 * d) { Fill(new Rect(r.x, y, t, Mathf.Min(d, r.yMax - y)), c); Fill(new Rect(r.xMax - t, y, t, Mathf.Min(d, r.yMax - y)), c); }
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
        // C4 P1 (spec 10 v05): in iso the bar has two rows. Row 1 moves up (top at 928); row 2 sits on a D1 plate 8 px from the bottom,
        // player-filled (drag from TAB, drag out to clear), Shift + 1-0. Third person: row 1 alone on the bottom edge, as before.
        readonly Rect[] row2R = new Rect[10], row1R = new Rect[10];
        bool row2Shown, row1Shown;
        int dragK = -1, dragFrom2 = -1, dragN; Vector2 dragAt; bool dragMoved;

        // C4 P3: Shift + click in the TAB pack puts every one of that kind into the engine's trays, if you stand at them
        static void ShiftIntoTray(int id)
        {
            var en = Engineer.I; var e = EngineCore.I;
            if (!Engineer.TrayItem(id)) { Say("Only coal and ore go into the trays"); return; }
            if (!en || !e || !e.InReach(en.transform.position)) { Say("Walk to the engine's trays first (or tap E there)"); return; }
            Cmds.Put(e.id, Item.OreOf(id), Item.Count(id), Via.Window);
        }
        public static bool Dragging;

        void Quickbar(float s, float W, float H)
        {
            float slot = 68 * s, gap = 8 * s, bw = 10 * slot + 9 * gap;
            float drop = (1f - hotbarK) * 76 * s; // slides down and fades into fight / burn
            bool iso = !IsoCamera.Third;
            float x0 = W / 2 - bw / 2, top = (iso ? 928 * s : H - 76 * s) + drop;
            var b = Builder.I;
            if (Quick.Held2 >= 0 && (!b.on || Quick.Row2[Quick.Held2] != (int)b.sel)) Quick.Held2 = -1;
            var oc = GUI.color; GUI.color = new Color(1, 1, 1, hotbarK);
            var nl = Txt(13, CSteelHi, false, TextAnchor.UpperLeft); if (UiFonts.SemiBold) { nl.font = UiFonts.SemiBold; nl.fontSize = Mathf.RoundToInt(15 * s); } // key number
            for (int i = 0; i < 10; i++)
            {
                int ki = Quick.Slot[i]; if (!Quick.Ok(ki)) ki = -1; // 9F: a saved Rack / Arm slot shows empty
                bool bld = Item.IsBuilding(ki); // C4 P2: a slot holds any item id; a building is picked to build, anything else is held
                bool selK = ki >= 0 && (bld ? b.on && (int)b.sel == ki && Quick.Held2 < 0 : Quick.HeldItem == ki); // row 1's highlight is off while a row-2 item is held
                var r = new Rect(x0 + i * (slot + gap), top - (selK ? 6 * s : 0), slot, slot);
                row1R[i] = new Rect(r.x, top, slot, slot);
                if (hotbarK > 0.9f) uiRects.Add(r);
                var keyR = new Rect(r.x + 5 * s, r.y + 2 * s, 30 * s, 18 * s);
                bool on = ki >= 0 && (!bld || Tech.Unlocked[ki] || GameState.Stock[ki] > 0);
                if (ki < 0 || !on && Tutorial.Active) { Fill(r, A(CHaze, 0.8f)); GUI.Label(keyR, KeyDigits[i], nl); continue; } // tutorial: unlocked items only
                if (bld)
                {
                    float glow = Time.time - Tutorial.Glow[ki];
                    if (glow < Knobs.Get("unlock_glow_s", 2f)) Fill(new Rect(r.x - 4 * s, r.y - 4 * s, r.width + 8 * s, r.height + 8 * s), A(CHeat, 0.9f * (1f - glow / Knobs.Get("unlock_glow_s", 2f)) * (0.6f + 0.4f * Mathf.Sin(Time.time * 12f))));
                }
                int cnt = Item.Count(ki);
                if (!on) Fill(r, A(CHaze, 0.8f));
                else Slot(r, Item.ColorOf(ki), ItemLabel(ki), Num(cnt), cnt == 0, selK, bld ? Icon((BKind)ki) : null);
                GUI.Label(keyR, KeyDigits[i], nl);
                if (r.Contains(Event.current.mousePosition)) // brief 7 GC: the tip text is built only under the mouse (Hover ignores it elsewhere)
                    Hover(r, on ? $"{Item.Name(ki)}: {cnt} " + (bld ? "in stock" + (cnt == 0 ? "  (craft more: TAB)" : "") : "in the pack") + "\nRight-click clears the slot."
                                : Tech.LockedText((BKind)ki), ki);
                int c = Clicked(r);
                if (c == 0 && on) { if (bld) { b.sel = (BKind)ki; b.on = true; Quick.Held2 = -1; } else Quick.Hold(ki); }
                else if (c == 1) Quick.Slot[i] = -1;
            }
            row1Shown = hotbarK > 0.01f;
            row2Shown = iso && hotbarK > 0.01f;
            if (row2Shown) Row2(s, W, H, x0, slot, gap, bw, drop, nl);
            GUI.color = oc;
            HeldLine(b, s, W, H, iso, drop);
            // the help line moved to the Esc / help page (HUD v1)
        }

        void Row2(float s, float W, float H, float x0, float slot, float gap, float bw, float drop, GUIStyle nl)
        {
            var b = Builder.I;
            float top = H - 76 * s + drop;
            var plate = new Rect(x0 - 8 * s, top - 6 * s, bw + 16 * s, slot + 12 * s);
            Fill(plate, A(CHaze, 0.55f)); Border(plate, 1 * s, A(CSteelHi, 0.3f)); // D1 plate
            if (hotbarK > 0.9f) uiRects.Add(plate);
            var ls = Txt(13, CSteelHi, false, TextAnchor.MiddleRight); if (UiFonts.SemiBold) { ls.font = UiFonts.SemiBold; ls.fontSize = Mathf.RoundToInt(15 * s); }
            Shadowed(new Rect(plate.x - 220 * s, plate.y, 210 * s, plate.height), "ROW 2 \u00b7 Shift + 1-0", ls);
            var ev = Event.current;
            for (int i = 0; i < 10; i++)
            {
                int ki = Quick.Row2[i]; if (ki >= 0 && !Quick.InM1((BKind)ki)) ki = -1;
                bool held = ki >= 0 && Quick.Held2 == i && b.on;
                var r = new Rect(x0 + i * (slot + gap), top - (held ? 6 * s : 0), slot, slot);
                row2R[i] = new Rect(x0 + i * (slot + gap), top, slot, slot);
                var keyR = new Rect(r.x + 5 * s, r.y + 2 * s, 30 * s, 18 * s);
                bool smelt = ki == (int)BKind.Smelter;
                bool on = ki >= 0 && (smelt || Tech.Unlocked[ki] || GameState.Stock[ki] > 0); // the smelter shows dimmed with its 0 (no hand recipe in P1)
                if (ki < 0 || !on && Tutorial.Active) { Fill(r, A(CHaze, 0.8f)); GUI.Label(keyR, KeyDigits[i], nl); continue; }
                var k = (BKind)ki;
                if (!on) Fill(r, A(CHaze, 0.8f));
                else Slot(r, KindColor(k), Abbrev(k), Num(GameState.Stock[ki]), GameState.Stock[ki] == 0, held, Icon(k));
                GUI.Label(keyR, KeyDigits[i], nl);
                if (r.Contains(ev.mousePosition))
                    Hover(r, on ? $"{GameState.BNames[ki].Replace(" x2", "")}: {GameState.Stock[ki]} in stock" + (smelt && GameState.Stock[ki] == 0 ? "  (not made by hand)" : GameState.Stock[ki] == 0 ? "  (craft more: TAB)" : "") + "\nShift + " + KeyDigits[i] + " or click: in hand.   Drag it off the row or right-click: clear."
                                : Tech.LockedText(k), ki);
                if (ev.type == EventType.MouseDown && r.Contains(ev.mousePosition))
                {
                    if (ev.button == 1) { Quick.Clear2(i); ev.Use(); }
                    else if (ev.button == 0) { dragK = ki; dragFrom2 = i; dragAt = ev.mousePosition; dragMoved = false; Dragging = true; ev.Use(); }
                }
            }
        }

        // C4 P1/P2 drag: an item from the TAB pack onto row 1 (any item) or row 2 (iso, buildings only) makes a shortcut there; the stack
        // stays in the pack. A row-2 item dragged off the row clears it. A press without a move is a click: a building in the pack =
        // pick it to build (closes TAB), row 2 = put it in hand.
        void DragUpdate(float s)
        {
            if (dragK < 0) { Dragging = false; return; }
            var ev = Event.current;
            if (ev.type == EventType.MouseDrag && (ev.mousePosition - dragAt).sqrMagnitude > 36f) dragMoved = true;
            if (dragMoved && ev.type == EventType.Repaint)
            {
                float sz = 52 * s; var ic = Item.IsBuilding(dragK) ? Icon((BKind)dragK) : null; var g = new Rect(ev.mousePosition.x - sz / 2, ev.mousePosition.y - sz / 2, sz, sz);
                var oc = GUI.color; GUI.color = new Color(1, 1, 1, 0.75f);
                if (ic) GUI.DrawTexture(g, ic, ScaleMode.ScaleToFit, true); else Fill(g, Item.ColorOf(dragK));
                GUI.color = oc;
            }
            if (ev.rawType != EventType.MouseUp) return;
            int id = dragK, from2 = dragFrom2; bool bld = Item.IsBuilding(id);
            dragK = -1; dragFrom2 = -1; Dragging = false;
            var b = Builder.I;
            if (!dragMoved)
            {
                if (from2 >= 0) { if (Quick.Pick2(from2) && b) { b.sel = (BKind)id; b.on = true; Quick.Held2 = from2; } }
                else if (bld && b) { b.sel = (BKind)id; b.on = true; Quick.Held2 = -1; InvOpen = false; }
                else if (!bld) Quick.Hold(id, dragN); // C4 P3: take the stack (into your hand; it stays in the pack until you use it)
                return;
            }
            int to2 = -1, to1 = -1;
            if (row2Shown && bld) for (int i = 0; i < 10; i++) if (row2R[i].Contains(ev.mousePosition)) to2 = i;
            if (row1Shown && from2 < 0) for (int i = 0; i < 10; i++) if (row1R[i].Contains(ev.mousePosition)) to1 = i;
            if (to2 >= 0) { if (to2 != from2) Quick.Set2(to2, (BKind)id); }
            else if (to1 >= 0) Quick.Set(to1, id);
            else if (from2 >= 0) Quick.Clear2(from2);
        }

        // C4 P1 held-item line (spec 10 v05): the name in accent, then key caps with verbs. 3 s after a switch, always in the first
        // 15 min of play, and while Alt is held. Iso: y 886 (over row 1); third person: y 970.
        static readonly Color CAccent = new Color(0xF2 / 255f, 0xB2 / 255f, 0x26 / 255f);
        static readonly string[] NoCaps = new string[0];
        void HeldLine(Builder b, float s, float W, float H, bool iso, float drop)
        {
            if (pickKind < 0) return;
            float age = Time.unscaledTime - pickT, keep = Knobs.Get("held_line_s", 3f);
            bool always = Sim.Time < Knobs.Get("held_line_always_min", 15f) * 60f || altK > 0.5f;
            float a = always ? 1f : Mathf.Clamp01((keep - age) / 0.3f);
            a *= hotbarK; if (a <= 0.01f) return;
            var nameSt = Txt(18, A(CAccent, a), true, TextAnchor.MiddleLeft);
            var capSt = Txt(13, A(CBone, a), true, TextAnchor.MiddleCenter);
            var verbSt = Txt(15, A(CBone, 0.85f * a), false, TextAnchor.MiddleLeft);
            string nm = Item.Name(pickKind);
            var caps = Item.VerbsFor(pickKind) ?? NoCaps; // C4 P2: an item without verbs yet (ore into a tray is D3) shows its name and count
            if (!Item.IsBuilding(pickKind)) nm += Quick.HeldN > 0 && pickKind == Quick.HeldItem ? $"  {Mathf.Min(Quick.HeldN, Item.Count(pickKind))} of {Item.Count(pickKind)}" : "  x" + Item.Count(pickKind); // C4 P3
            float h = 24 * s, pad = 6 * s;
            float wName = nameSt.CalcSize(new GUIContent(nm)).x, w = wName + 18 * s;
            for (int i = 0; i < caps.Length; i += 2)
                w += capSt.CalcSize(new GUIContent(caps[i])).x + 2 * pad + 6 * s + verbSt.CalcSize(new GUIContent(caps[i + 1])).x + 16 * s;
            float y = (iso ? 886 * s : 970 * s) + drop, x = W / 2 - w / 2;
            Fill(new Rect(x - 10 * s, y - 3 * s, w + 20 * s, h + 6 * s), A(CHaze, 0.6f * a));
            Shadowed(new Rect(x, y, wName + 4, h), nm, nameSt); x += wName + 18 * s;
            for (int i = 0; i < caps.Length; i += 2)
            {
                float cw = capSt.CalcSize(new GUIContent(caps[i])).x + 2 * pad;
                var cr = new Rect(x, y + 1 * s, cw, h - 2 * s);
                Fill(cr, A(CSteelLo, 0.9f * a)); Border(cr, 1 * s, A(CSteelHi, 0.7f * a));
                GUI.Label(cr, caps[i], capSt); x += cw + 6 * s;
                float vw = verbSt.CalcSize(new GUIContent(caps[i + 1])).x;
                GUI.Label(new Rect(x, y, vw + 4, h), caps[i + 1], verbSt); x += vw + 16 * s;
            }
        }

        // v7.4.1: short part names so a node's cost fits
        static string ShortCost(string c) => c.Replace("copper bar", "Cu bar").Replace("iron bar", "Fe bar").Replace("cut aurite", "Au cut");

        // M1 lean windows build sheet v01, C: research (T), 300,128-1750,760 centred; nodes 198x56 every 233 x 87, the name at 18 px,
        // the cost as icons + numbers (plug / cam / ember); done = a bone tick, researching = an amber bar along the bottom,
        // queued = its number, locked = dark. "done / total" + X top right; BUILD A LAB bottom left only while no lab is powered.
        void TechTree(float s, float W, float H)
        {
            WinTex();
            float k = H / 960f;
            var p = WinBody(new Rect(W / 2f - 724f * k, 128f * k, 1450f * k, 632f * k));
            GUI.Label(new Rect(p.x + 14f * k, p.y + 6f * k, 300f * k, 26f * k), "TECH TREE", T9(16, CBone, true, TextAnchor.MiddleLeft));
            if (CloseX(new Rect(p.xMax - 34f * k, p.y + 8f * k, 22f * k, 20f * k), k)) { TechOpen = false; return; }
            GUI.Label(new Rect(p.xMax - 140f * k, p.y + 6f * k, 100f * k, 26f * k), $"{Tech.Done.Count}/{Tech.Nodes.Length}", T9(14, CBone, true, TextAnchor.MiddleRight));
            float nw = 198f * k, nh = 56f * k, cxs = 233f * k, cys = 87f * k;
            float ox = p.x + 28f * k, oy = p.y + 60f * k;
            System.Func<Tech.Node, Rect> R = nd => new Rect(ox + nd.col * cxs, oy + nd.row * cys, nw, nh);
            foreach (var nd in Tech.Nodes) // links first
                foreach (var rq in nd.req)
                {
                    var a = R(Tech.Find(rq)); var bR = R(nd);
                    var lc = Tech.Done.Contains(rq) ? A(CBone, 0.6f) : A(CSteelHi, 0.35f);
                    float mx = a.xMax + (bR.x - a.xMax) * 0.5f, ay = a.center.y, by = bR.center.y;
                    Fill(new Rect(a.xMax, ay - 1f * k, mx - a.xMax, 2f * k), lc);
                    Fill(new Rect(mx - 1f * k, Mathf.Min(ay, by) - 1f * k, 2f * k, Mathf.Abs(by - ay) + 2f * k), lc);
                    Fill(new Rect(mx, by - 1f * k, bR.x - mx, 2f * k), lc);
                }
            foreach (var nd in Tech.Nodes)
            {
                var r = R(nd);
                bool done = Tech.Done.Contains(nd.id), active = Tech.Active == nd, avail = Tech.Available(nd), queued = Tech.Queued(nd), canQ = Tech.Queueable(nd);
                int qi = Tech.Queue.IndexOf(nd);
                Fill(r, done ? A(Hex(0x2A2C32), 0.95f) : avail || active || queued ? A(Hex(0x8A4E1A), 0.95f) : A(Hex(0x1A1C21), 0.95f));
                if (active) Fill(new Rect(r.x, r.yMax - 5f * k, r.width * Tech.ActiveProgress, 5f * k), CAccent);
                if (queued) GUI.Label(new Rect(r.x, r.y + 3f * k, r.width - 6f * k, 18f * k), $"{qi + 1}", T9(13, CBone, true, TextAnchor.UpperRight));
                if (done) TickMark(new Vector2(r.xMax - 14f * k, r.y + 20f * k), k * 0.8f);
                var nc = avail || done || queued || active ? CBone : A(CSteelHi, 0.7f);
                GUI.Label(new Rect(r.x + 8f * k, r.y + 4f * k, r.width - 30f * k, 22f * k), nd.name, T9(18 * 0.75f, nc, true, TextAnchor.MiddleLeft));
                // the cost: plug / cam / ember, icons drawn in code + numbers
                float cx = r.x + 8f * k, cy = r.y + 36f * k;
                foreach (var t in Lab.Packs)
                {
                    int n = Tech.KeyCount(nd, t); if (n == 0) continue;
                    if (t == OreType.Plug) Fill(new Rect(cx, cy - 5f * k, 9f * k, 10f * k), A(Ore.Color(t), 0.95f));
                    else Tex(new Rect(cx, cy - 5f * k, 10f * k, 10f * k), null, A(Ore.Color(t), 0.95f));
                    var lab = $"{n}"; var ls = T9(12, nc, true, TextAnchor.MiddleLeft);
                    GUI.Label(new Rect(cx + 12f * k, cy - 9f * k, 40f * k, 18f * k), lab, ls);
                    cx += 16f * k + ls.CalcSize(new GUIContent(lab)).x;
                }
                int em = Tech.EmberCost(nd);
                if (em > 0)
                {
                    var m = GUI.matrix; var ep = new Vector2(cx + 5f * k, cy);
                    GUIUtility.RotateAroundPivot(45f, ep); Fill(new Rect(ep.x - 4f * k, ep.y - 4f * k, 8f * k, 8f * k), CEmber); GUI.matrix = m;
                    GUI.Label(new Rect(cx + 12f * k, cy - 9f * k, 40f * k, 18f * k), $"{em}", T9(12, nc, true, TextAnchor.MiddleLeft));
                }
                string need = ""; foreach (var rq in nd.req) if (!Tech.Done.Contains(rq)) need += (need.Length > 0 ? ", " : "") + Tech.Find(rq).name;
                Hover(r, $"{nd.name}   {Tech.ResearchTime(nd):0}s\n{nd.desc}" + (need.Length > 0 ? $"\nNeeds {need}" : ""));
                if (Clicked(r) >= 0 && (queued || canQ))
                {
                    if (!Cmds.IsPending(CmdKind.Research)) Cmds.Send(new Cmd { kind = CmdKind.Research, a = Cmds.NodeIndex(nd) }); // the flash comes back in OnCmd
                }
            }
            if (HudShot.On && HudShot.LabNeeded >= 0 ? HudShot.LabNeeded == 1 : Tech.LabNeeded) // (+ HUD shots) amber, with the lab icon, only while no lab is powered
            {
                var br = new Rect(p.x + 14f * k, p.yMax - 34f * k, 120f * k, 22f * k);
                Border(br, 1f * k, CAccent);
                var li = Icon(BKind.Lab); if (li) Tex(new Rect(br.x + 4f * k, br.y + 3f * k, 16f * k, 16f * k), (Texture2D)li, CAccent);
                GUI.Label(new Rect(br.x + 24f * k, br.y, br.width - 26f * k, br.height), "BUILD A LAB", T9(13, CAccent, true, TextAnchor.MiddleLeft));
            }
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
