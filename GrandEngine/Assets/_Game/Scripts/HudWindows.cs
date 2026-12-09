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
        public static bool WindowOpen => InvOpen || TechOpen || TreeOpen || MarkOpen || Book != null || Open != null || SledOpen != null; // SLED-1: + the sledge window
        public static void OpenBook(Assembler a) { Book = a; Open = null; InvOpen = TechOpen = false; bookFrame = Time.frameCount; Telemetry.Log("window", "name", "recipe_book"); }
        static int bookFrame = -1; // PF-4 item 2: the click that opened the book is not a click outside it

        static int craftTab; // C4 P1: the last-used MAKE tab is remembered
        static bool onlyCan; float makeScroll; // "Only what I can make [C]", the grid's scroll in lines
        int hoverK = -1, hoverNext = -1;
        string tip = "", tipNext = "";
        float openedAt;

        // C4 P1 MAKE v04 (spec 9): big tabs, a packed grid, each subgroup on a new line. A tile is a building, a part, or -1 = a clip.
        static readonly string[] TabNamesOld = { "LOGISTICS", "PRODUCTION", "PARTS", "FIGHT" }, TabNamesR1 = { "FIELD", "LOGISTICS", "PRODUCTION", "PARTS", "FIGHT" };
        static string[] TabNames => Ring1.On ? TabNamesR1 : TabNamesOld; // R12: the ring 1 tab comes first under ring 1
        static bool makeR1;
        struct MakeTile { public Craft.Recipe r; public bool clip; }
        static List<List<MakeTile>>[] makeGroups;
        static Craft.Recipe[] makeFrom; // PF-7 item 4: the recipe arrays the tiles were built from (Craft.Reload makes new ones)
        public static void ClearMakeCache() { makeGroups = null; canCache.Clear(); throughCache.Clear(); }
        static List<List<MakeTile>>[] MakeGroups()
        {
            if (makeGroups != null && makeFrom == Craft.Builds && makeR1 == Ring1.On) return makeGroups;
            makeFrom = Craft.Builds; makeR1 = Ring1.On; canCache.Clear(); throughCache.Clear();
            MakeTile Bk(BKind k) => new MakeTile { r = Craft.For(k) };
            MakeTile Pt(OreType t) => new MakeTile { r = Craft.ForItem(t) };
            List<MakeTile> G(params MakeTile[] t) => new List<MakeTile>(t);
            makeGroups = new[]
            {
                new List<List<MakeTile>> { G(Bk(BKind.Chest)), G(Bk(BKind.Belt), Bk(BKind.Splitter), Bk(BKind.Underground)), G(Bk(BKind.Inserter), Bk(BKind.BurnerArm), Bk(BKind.Arm), Bk(BKind.LongArm)), G(Bk(BKind.Tap), Bk(BKind.Shaft)) }, // C1-4: heat
                new List<List<MakeTile>> { G(Bk(BKind.Drill), Bk(BKind.BigDrill)), G(Bk(BKind.Smelter), Bk(BKind.Forge)), G(Bk(BKind.Assembler)), G(Bk(BKind.Lab)) },
                new List<List<MakeTile>> { G(Pt(OreType.IronBar), Pt(OreType.CopperBar), Pt(OreType.AuriteCut)), G(Pt(OreType.Gear), Pt(OreType.Circuit), Pt(OreType.Lens)), G(Pt(OreType.Plug), Pt(OreType.Cam)) },
                new List<List<MakeTile>> { G(Bk(BKind.Turret), new MakeTile { clip = true }), G(Bk(BKind.Wall)) }, // clip: 1 iron bar (Fight.QueueClip, the J key)
            };
            // R12: the ring 1 tab (tools, heater II, sledge, field burner, belt, drill): first under ring 1, last (and empty) without it
            var field = new List<List<MakeTile>> { G(Pt(OreType.Pick), Pt(OreType.Axe), Pt(OreType.Campfire), Pt(OreType.HomeStove), Pt(OreType.Bench), Pt(OreType.Bunk), Pt(OreType.HeaterII), Pt(OreType.HeaterIII)), G(Pt(OreType.Sledge), Pt(OreType.FieldBurner), Pt(OreType.FieldMast)), G(Bk(BKind.Belt), Bk(BKind.Drill)) };
            var all = new List<List<List<MakeTile>>>(makeGroups);
            if (Ring1.On) all.Insert(0, field); // W2 F3: no FIELD tab with ring1_on 0
            makeGroups = all.ToArray();
            return makeGroups;
        }
        // PF-1 blocker: the stone smelter (and the fast arm) had a recipe but no tile, so Tab never showed them. Tests check every
        // hand-craftable building has a tile here.
        // PF-4 item 1: a part recipe has its tile (the clip has its own tile, the J key's)
        public static bool InMakeList(OreType t)
        {
            if (t == OreType.Clip) foreach (var tab in MakeGroups()) foreach (var g in tab) foreach (var m in g) if (m.clip) return true;
            foreach (var tab in MakeGroups()) foreach (var g in tab) foreach (var m in g) if (!m.clip && m.r != null && !m.r.building && m.r.item == t) return true;
            return false;
        }
        public static bool InMakeList(BKind k)
        {
            foreach (var tab in MakeGroups()) foreach (var g in tab) foreach (var t in g) if (!t.clip && t.r != null && t.r.building && t.r.kind == k) return true;
            return false;
        }
        // how many items you can make now from what you carry (crafts x amount), cached 0.25 s (the planner is not free)
        static readonly Dictionary<Craft.Recipe, int> canCache = new Dictionary<Craft.Recipe, int>();
        static float canAt = -1f;
        static int CanMakeNow(MakeTile t)
        {
            var en = Engineer.I; if (!en) return 0;
            if (t.clip) return Fight.ClipBars > 0 ? en.CountOf(OreType.IronBar) / Fight.ClipBars : 99;
            if (Time.unscaledTime - canAt > 0.25f) { canCache.Clear(); throughCache.Clear(); canAt = Time.unscaledTime; }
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
            if (In.Down(K.Shop)) { InvOpen = !InvOpen; TechOpen = TreeOpen = false; Book = null; Open = null; SledOpen = null; }
            if (In.Down(K.Tech)) { TechOpen = !TechOpen; // PF-4 item 9: the screen opens from the start (read the whole tree); starting needs the first Lab
                InvOpen = TreeOpen = false; Book = null; Open = null; SledOpen = null; }
            TreeKeys();
            if (In.Down(K.Esc))
            {
                if (!anyWin && !Engineer.Seated && (Builder.I && Builder.I.on || Quick.HeldItem >= 0)) { if (Builder.I) Builder.I.on = false; Quick.Held2 = -1; Quick.HeldItem = Item.None; Quick.HeldN = 0; } // C4 P1: Esc empties the hand
                InvOpen = TechOpen = false; Book = null; Open = null; SledOpen = null;
            }
            if ((Open != null || Book != null || SledOpen != null) && In.Down(K.Interact) && !Typing && openFrame != Time.frameCount && bookFrame != Time.frameCount && sledFrame != Time.frameCount) { Open = null; Book = null; SledOpen = null; ClosedByE = Time.frameCount; } // PF-7 item 3: E toggles
            if (Book != null && !Book.Alive) Book = null;
            if (Open != null && !Open.Alive) Open = null;
            SledRules(); // SLED-1: walked off, or the sledge is gone
            CursorRules();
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
            // day 10: the engine tree, relics and the trash flash when their command applies
            if (c.kind == CmdKind.EngineNode && r.Ok) { Sfx.Research(); flash = "ENGINE: " + EngineTree.Nodes[c.a].name.ToUpper(); flashColor = new Color(1f, 0.7f, 0.35f); flashT = 2f; return; }
            if (c.kind == CmdKind.BuyRelic && r.Ok) { Sfx.Stage(); flash = "RELIC: " + EngineTree.Relics[c.a].name.ToUpper(); flashColor = new Color(1f, 0.85f, 0.4f); flashT = 2.4f; return; }
            if (!r.Ok && (c.kind == CmdKind.Put && (c.b > 1 || (Via)c.dir == Via.Window) || c.kind == CmdKind.Take && (Via)c.dir == Via.Window || c.kind == CmdKind.SledMove)) { flash = r.why.ToUpper(); flashColor = new Color(1f, 0.7f, 0.5f); flashT = 1.4f; return; } // C4 P3
            if (c.kind == CmdKind.Trash && r.Ok) { flash = $"THREW AWAY {r.why} {Ore.Name((OreType)c.a).ToUpper()}"; flashColor = new Color(1f, 0.7f, 0.5f); flashT = 1.2f; return; }
            if (c.kind != CmdKind.Research || c.a < 0 || c.a >= Tech.Nodes.Length) return;
            var nd = Tech.Nodes[c.a];
            if (r.code == 1) { flash = "RESEARCHING: " + nd.name.ToUpper(); flashColor = new Color(0.5f, 1f, 0.6f); flashT = 2f; }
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
            tipNext = ""; hoverNext = -1; leanTipName = null;
            // PF-5 item 1: right click with an item on the cursor puts it back, anywhere (before a pack slot can read the click)
            if (CursorK >= 0 && Event.current.type == EventType.MouseDown && Event.current.button == 1) { CursorK = -1; Event.current.Use(); Telemetry.Log("cursor", "back", "right"); }
            if (InvOpen) Inventory(s, W, H);
            if (TechOpen) TechTree(s, W, H);
            if (TreeOpen) TreeWindow(s, W, H);
            if (Building.Live(Book)) RecipeBook(Book, s, W, H);
            if (Open != null) BuildingWindow(s, W, H);
            if (SledOpen != null) SledWindow(s, W, H); // SLED-1
            RouteFlash(s, W, H); // SLED-2: where a made item went
            if (leanTipName != null) LeanTip(s, W, H); // UI-TRIM-1 item 13
            else if (tipNext.Length > 0)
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
            CursorUpdate(Screen.height / 1080f);
        }

        // the cursor item each frame (after the window keys)
        public static void CursorRules()
        {
            if (!InvOpen && CursorK >= 0) CursorToHand(); // PF-4 item 8: the pack closed (Tab, Esc) with an item on the cursor: it goes in your hand
            if (InvOpen && CursorK >= 0 && In.Down(K.Gas) && !Typing) { CursorK = -1; Telemetry.Log("cursor", "back", "q"); } // PF-5 item 1: Q puts it back
            if (CursorK >= 0 && Item.IsBuilding(CursorK) && GameState.Stock[CursorK] <= 0) CursorK = -1; // PF-5 item 1: it stays on the cursor while stock lasts
        }

        // PF-4 item 8: what was on the cursor when the pack closed goes in the hand, ready: a building as its placing ghost (both views)
        public static void CursorToHand()
        {
            int id = CursorK; CursorK = -1;
            if (id < 0 || !Quick.Ok(id)) return;
            if (Item.IsBuilding(id)) { var b = Builder.I; if (b) { Quick.HeldItem = Item.None; Quick.HeldN = 0; b.sel = (BKind)id; b.on = true; Quick.Held2 = -1; } }
            else if (Quick.HeldItem != id) Quick.Hold(id);
            Telemetry.Log("cursor", "hand", Item.Name(id));
        }

        // PF-3 item 9: the item on the cursor (see CursorK)
        // PF-5 item 1: the pack stays open while an item is on the cursor (only Tab or Esc close it). Over the pack or the hotbar
        // the item is an icon (a click drops it on that slot); over the world a building is its placing ghost (Builder.CursorTick,
        // both views), anything else stays an icon and a click does nothing. Right click or Q puts it back.
        public static bool CursorOverWorld; // set from the GUI mouse each frame (the Builder reads it)
        void CursorUpdate(float s)
        {
            if (CursorK >= 0 && !InvOpen) CursorK = -1;
            if (CursorK < 0) { CursorOverWorld = false; return; }
            var ev = Event.current; var m = ev.mousePosition;
            if (In.AnyFakeMouse) { var fm = In.Mouse; m = new Vector2(fm.x, Screen.height - fm.y); } // the bot's / the Play check's mouse
            bool inWin = invL.Contains(m) || invR.Contains(m);
            bool onBar = false; for (int i = 0; i < 10; i++) if ((row1Shown && row1R[i].Contains(m)) || (row2Shown && row2R[i].Contains(m))) onBar = true;
            if (ev.type == EventType.MouseMove || ev.type == EventType.Repaint || ev.type == EventType.MouseDrag) CursorOverWorld = !inWin && !onBar;
            if (ev.type == EventType.MouseDown && ev.button == 0 && inWin) { CursorK = -1; return; } // a click elsewhere in the window puts it back (a pack slot starts a new pick)
            if (ev.type != EventType.Repaint) return;
            if (Item.IsBuilding(CursorK) && CursorOverWorld) return; // the ghost shows it (Builder)
            float sz = 48 * s; var g = new Rect(m.x + 6 * s, m.y + 6 * s, sz, sz);
            var ic = Item.IsBuilding(CursorK) ? Icon((BKind)CursorK) : null;
            if (ic) GUI.DrawTexture(g, ic, ScaleMode.ScaleToFit, true); else Fill(g, Item.ColorOf(CursorK));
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
                case BKind.Underground: return new Color(0.5f, 0.45f, 0.35f);
                case BKind.Tap: return new Color(0.9f, 0.5f, 0.2f);
                case BKind.Shaft: return new Color(0.6f, 0.42f, 0.28f);
                case BKind.BurnerArm: return new Color(0.45f, 0.42f, 0.4f);
                case BKind.LongArm: return new Color(0.85f, 0.45f, 0.3f);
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
                case BKind.Belt: return "BELT"; case BKind.Splitter: return "SPLIT"; case BKind.Underground: return "UNDER"; case BKind.Smelter: return "SMELT"; case BKind.Forge: return "FORGE";
                case BKind.Drill: return "DRILL"; case BKind.BigDrill: return "BIG\nDRILL"; case BKind.Assembler: return "ASM"; case BKind.Rack: return "RACK";
                case BKind.Arm: return "F.ARM"; case BKind.Chest: return "CHEST"; case BKind.Lab: return "LAB"; case BKind.Wall: return "WALL"; case BKind.Turret: return "GUN"; case BKind.Tap: return "TAP"; case BKind.Shaft: return "SHAFT"; case BKind.BurnerArm: return "B.ARM"; case BKind.LongArm: return "L.ARM"; default: return "INS";
            }
        }

        public static string KindDesc(BKind k)
        {
            switch (k)
            {
                case BKind.Belt: return "Moves ore. Drag to lay a line; draw across a belt to make a crossing. Belts only feed belts: an inserter puts items into machines and the engine.";
                case BKind.Splitter: return "Splits a belt in two, each lane evenly. Click it to filter one ore type.";
                case BKind.Tap: return $"Tap: bolts on a Tap place on the Engine's first side. Turns the Engine's motion and coal into heat (up to {Heat.TapHeat:0}). Feed it coal by hand or with an arm. Ground Shafts carry its heat out.";
                case BKind.Shaft: return $"Ground Shaft: carries heat over the ground. Warms a {Heat.AreaHalf * 2 + 1} x {Heat.AreaHalf * 2 + 1} square and links to Shafts and Taps within {Heat.LinkM:0.#} tiles.";
                case BKind.BurnerArm: return BurnerArm.NeedsFuel ? "Burner arm: moves one item like an arm, burns coal instead of heat. Slower. Give it coal by hand; it also burns coal it carries." : "Burner arm: moves one item like an arm, with no heat. Slow: one item every 2 seconds.";
                case BKind.Underground: return $"Underground belt: place the entry, then the exit up to {UndergroundBelt.MaxGap} tiles further on, facing the same way. Both lanes pass under anything.";
                case BKind.Smelter: return "Stone smelter: coal in as fuel; iron ore, copper ore or stone in; bars or bricks out.";
                case BKind.Forge: return "Charge forge: 1 lens + 2 cut aurite make one charge. Slow.";
                case BKind.Drill: return "Burner drill, 2 x 2: place it over ore. Burns coal, mines the ore under it and puts it on the belt or into the building at its orange lip. Needs a stone smelter to build."; // M1 v2 C1-2
                case BKind.BigDrill: return "Goes on a big vein. 3x a drill.";
                case BKind.Assembler: return "Fitter, 3 x 3: makes any unlocked recipe (parts and buildings). Click it to pick the recipe and see its slots; arms feed it and take the product out. Needs heat.";
                case BKind.Rack: return "Stoking rack by the engine: what an inserter puts on it becomes cards in your hand during a burn.";
                case BKind.Arm: return "Fast arm: an arm almost three times as quick.";
                case BKind.LongArm: return "Long arm: an arm that reaches two tiles each way, over a belt or a gap. Same speed as the arm. Needs heat.";
                case BKind.Lab: return $"Lab: holds plugs and cams ({Lab.PerKind} of each). Research needs a lab: each unit eats its keys here as it starts, and every lab runs its own units. Inserters feed it, and pass keys lab to lab.";
                case BKind.Wall: return "Wall: slows raiders; they will break through. Go where they break in.";
                case BKind.Turret: return Turret1.On ? $"Gun turret (2x2): turns slowly and shoots raiders near it. Only in the warm; it freezes in the cold. Hold E to load clips ({Turret.RoundsMax / Mathf.Max(1, Turret.ClipRounds)} clips)." // TUR-1: ring 1 turret
                    : "Gun turret (2x2): shoots raiders in range. Place it in the heat; hold E to load clips (10 clips, 100 rounds).";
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
            if (Item.IsBuilding(id)) { var k = (BKind)id; return $"{Item.Name(id)}  x{c}\n{KindDesc(k)}\n\nClick: pick it up. Move it off the window to place it, or click a hotbar slot for a shortcut (now {Quick.KeyFor(k)})." + (IsoCamera.Third ? "" : "\nDrag it onto row 2: a Shift + 1-0 shortcut."); }
            if (Item.IsOre(id))
            {
                var t = Item.OreOf(id); var mk = Craft.ForItem(t);
                return $"{Ore.Name(t)} x{c} (carried). Fuel value {Ore.Value(t)} each.\n" + (mk != null ? $"Made from: {Craft.Ingredients(mk, false)} ({mk.time:0.#}s by hand)\n" : "Mined from a vein.\n") + $"Used in: {Craft.UsedIn(t)}\n\nDrag onto the hotbar: a shortcut.   Right-click: throw away 10.";
            }
            if (id == Item.Charge) return $"Charge x{c}: a rare find (hand mining, drills, the charge forge).\nPress C at the engine before you ignite to socket one (up to {Tech.SocketCap}).\nEach socketed charge: more pay (+0.5x for the first, a bit less for each more), the red zone widens {Tune.ChargeRedWiden * 2:0} heat, the limit is harder to guess, more Ember shards, a bigger blast. A burn uses them up.";
            if (id == Item.Clip) return $"Clips x{c} (10 rounds each). Make them in MAKE > FIGHT (1 iron bar).\n\nDrag onto the hotbar: a shortcut.";
            return $"{Item.Name(id)} x{c}\n\nDrag onto the hotbar: a shortcut.";
        }

        void Inventory(float s, float W, float H)
        {
            float slot = 62 * s, gap = 4 * s;
            float pw = 10 * (slot + gap) + 24 * s, ph = 500 * s;
            var left = Panel(new Rect(W / 2 - pw - 8 * s, H / 2 - ph / 2 - 60 * s, pw, ph));
            var right = Panel(new Rect(W / 2 + 8 * s, left.y, 10 * 56 * s - 6 * s + 24 * s, ph));
            Fill(left, new Color(0.08f, 0.08f, 0.1f, 0.8f)); Fill(right, new Color(0.08f, 0.08f, 0.1f, 0.8f));
            invL = left; invR = right;

            // ---- the pack (C4 P2, spec 2): one 10 x 4 grid of stacks; past 40 the extra stacks show red under it (the cap is knob pack_cap)
            var stacks = Pack.Stacks();
            if (HudLean.On) // UI-TRIM-1 item 15: a sack icon + "7 / 8"
            {
                HudLean.SackIcon(new Rect(left.x + 12 * s, left.y + 10 * s, 22 * s, 24 * s), CBone);
                GUI.Label(new Rect(left.x + 42 * s, left.y + 8 * s, pw, 30 * s), $"{(Inv1.On ? Pack.SlotStacks : stacks.Count)} / {Pack.SlotsMax}", mid);
            }
            else GUI.Label(new Rect(left.x + 12 * s, left.y + 8 * s, pw, 30 * s), $"{(Inv1.On ? "SACK" : "PACK")}  {(Inv1.On ? Pack.SlotStacks : stacks.Count)} / {Pack.SlotsMax} slots      embers {GameState.Embers}", mid);
            float x0 = left.x + 12 * s, y0 = left.y + 46 * s;
            var evp = Event.current;
            int shown = Mathf.Max(Pack.SlotsMax, Mathf.Min(stacks.Count, Pack.SlotsMax + 10));
            for (int n = 0; n < shown; n++)
            {
                var r = new Rect(x0 + (n % 10) * (slot + gap), y0 + (n / 10) * (slot + gap), slot, slot);
                if (n >= stacks.Count) { Fill(r, new Color(0.14f, 0.14f, 0.16f, 0.9f)); continue; }
                var st = stacks[n]; int id = st.id;
                Slot(r, Item.ColorOf(id), ItemLabel(id), Num(st.n), false, false, Item.IsBuilding(id) ? Icon((BKind)id) : null);
                if (n >= Pack.SlotsMax && (!Inv1.On || n < Pack.SlotStacks)) Border(r, 2 * s, CDanger); // INV-1: home stock and worn things are listed after the slots, never red
                if (!r.Contains(evp.mousePosition)) continue;
                Hover(r, PackTip(id) + (n >= Pack.SlotsMax ? "\nOver the 40 slots." : ""), id);
                if (evp.type != EventType.MouseDown) continue;
                if (evp.button == 0 && !evp.shift) { dragK = id; dragN = st.n; dragFrom2 = -1; dragAt = evp.mousePosition; dragMoved = false; Dragging = true; evp.Use(); } // press = drag; let go without moving = click (take the stack)
                else if (evp.button == 1 && evp.control) { if (Item.IsOre(id)) Cmds.Send(new Cmd { kind = CmdKind.Trash, a = (int)Item.OreOf(id), b = 10 }); evp.Use(); } // day 10: a command; the flash comes with the result
                else if (evp.button == 1) { if (!Item.IsBuilding(id)) Quick.Hold(id, (st.n + 1) / 2); evp.Use(); } // C4 P3: half the stack in hand
            }
            if (stacks.Count > Pack.SlotsMax + 10) GUI.Label(new Rect(x0, y0 + 5 * (slot + gap), pw, 24 * s), $"+{stacks.Count - Pack.SlotsMax - 10} more", small);
            if (!HudLean.On) GUI.Label(new Rect(x0, left.yMax - 84 * s, pw - 24 * s, 80 * s), "Click: pick it up, then click a hotbar slot   Right-click: half\nA building picked up: move it out to place (R rotate, Q or right-click: back)   Ctrl + right-click ore: throw away 10\nTAB close   T tech tree   ESC close all", small);

            // ---- MAKE (C4 P1, v04): big tabs, then a top bar, then a packed grid (10 tiles of 50 px, 6 lines, wheel scroll)
            float rx = right.x + 12 * s, ry = right.y + 10 * s, rw = right.width - 24 * s;
            var groups = MakeGroups(); int nt = groups.Length; craftTab = Mathf.Clamp(craftTab, 0, nt - 1);
            // UI-TRIM-1 item 16: only the tabs with at least one tile to show
            var tabs = new List<int>(); for (int i = 0; i < nt; i++) if (!HudLean.On || TabHas(groups[i])) tabs.Add(i);
            if (tabs.Count == 0) tabs.Add(craftTab); else if (!tabs.Contains(craftTab)) { craftTab = tabs[0]; makeScroll = 0; }
            float tw = rw / tabs.Count;
            for (int ti = 0; ti < tabs.Count; ti++)
            {
                int i = tabs[ti];
                var r = new Rect(rx + ti * tw, ry, tw - 4 * s, 40 * s);
                Fill(r, i == craftTab ? A(CBrass, 0.55f) : new Color(0.2f, 0.2f, 0.23f, 0.9f));
                if (i == craftTab) Fill(new Rect(r.x, r.yMax - 3 * s, r.width, 3 * s), CBrass);
                GUI.Label(r, TabNames[i], Txt(16, i == craftTab ? CBone : CSteelHi, true, TextAnchor.MiddleCenter));
                if (Clicked(r) >= 0 && craftTab != i) { craftTab = i; makeScroll = 0; }
            }
            ry += 48 * s;
            // top bar: room for a search box (later), and the C toggle
            var sr = new Rect(rx, ry, rw * 0.45f, 28 * s);
            if (!HudLean.On) { DashedBox(sr, 1 * s, A(CSteelHi, 0.5f)); GUI.Label(new Rect(sr.x + 8 * s, sr.y, sr.width, sr.height), "search (later)", Txt(14, A(CSteelHi, 0.6f))); } // UI-TRIM-1 item 15
            var tr = HudLean.On ? new Rect(rx, ry, rw * 0.55f - 10 * s, 28 * s) : new Rect(rx + rw * 0.45f + 10 * s, ry, rw * 0.55f - 10 * s, 28 * s);
            var box = new Rect(tr.x, tr.y + 6 * s, 16 * s, 16 * s);
            Border(box, 2 * s, CSteelHi); if (onlyCan) Fill(new Rect(box.x + 4 * s, box.y + 4 * s, 8 * s, 8 * s), CBrass);
            GUI.Label(new Rect(box.xMax + 8 * s, tr.y, tr.width, tr.height), "Only what I can make [C]", Txt(14, onlyCan ? CBone : CSteelHi));
            if (Clicked(tr) >= 0) onlyCan = !onlyCan;
            ry += 38 * s;
            // lay out the tiles: each subgroup on a new line, wrapping at 10
            float ts = 50 * s, tg = 6 * s; int lines = 0, col = 0;
            var cells = new List<(MakeTile t, int line, int col)>();
            foreach (var grp in groups[craftTab])
            {
                col = 0; bool any = false;
                foreach (var t in grp)
                {
                    bool locked = t.clip ? !Fight.ClipOpen : t.r == null || !t.r.On; // C1-5: locked recipes are not shown
                    if (locked || (onlyCan && CanMakeNow(t) <= 0)) continue;
                    if (col == 10) { col = 0; lines++; }
                    cells.Add((t, lines, col++)); any = true;
                }
                if (any) lines++;
            }
            const int Show = 6;
            var grid = new Rect(rx, ry, rw, Show * (ts + tg));
            if (Event.current.type == EventType.ScrollWheel && grid.Contains(Event.current.mousePosition)) { makeScroll += Mathf.Sign(Event.current.delta.y); Event.current.Use(); }
            makeScroll = Mathf.Clamp(makeScroll, 0, Mathf.Max(0, lines - Show));
            int sc = Mathf.RoundToInt(makeScroll);
            if (lines > Show) // the thin bar on the right
            {
                var bar = new Rect(right.xMax - 8 * s, grid.y, 3 * s, grid.height);
                Fill(bar, A(CSteelHi, 0.2f));
                Fill(new Rect(bar.x, bar.y + bar.height * sc / lines, bar.width, bar.height * Show / lines), A(CSteelHi, 0.8f));
            }
            if (cells.Count == 0) GUI.Label(new Rect(rx, ry, rw, 30 * s), onlyCan ? "Nothing you can make from what you carry." : "", Txt(14, CSteelHi));
            foreach (var c in cells)
            {
                if (c.line < sc || c.line >= sc + Show) continue;
                var r = new Rect(rx + c.col * (ts + tg), ry + (c.line - sc) * (ts + tg), ts, ts);
                MakeTileDraw(c.t, r, s);
            }
            if (!HudLean.On) GUI.Label(new Rect(rx, right.yMax - 52 * s, rw, 46 * s), "Click: make 1.   Shift-click: make 5.   Missing gears and bars are made for you.", small);
        }

        void MakeTileDraw(MakeTile t, Rect r, float s)
        {
            bool on = t.clip || t.r.On; int n = on ? CanMakeNow(t) : 0;
            Texture icon = on && !t.clip && t.r.building ? Icon(t.r.kind) : null;
            string label = !on ? "?" : t.clip ? "CLIP" : t.r.building ? Abbrev(t.r.kind) : Short(t.r.item);
            Color col = t.clip ? new Color(0.7f, 0.6f, 0.3f) : t.r.building ? KindColor(t.r.kind) : Ore.Color(t.r.item);
            if (HudLean.On) // UI-TRIM-1 items 13, 14: icon + count, no name, no need-line; a tile you cannot make at 40%
            {
                bool cant = !on || n <= 0; var gc = GUI.color;
                if (cant) { fillA = 0.4f; GUI.color = new Color(gc.r, gc.g, gc.b, gc.a * 0.4f); }
                Slot(r, col, "", on ? Num(Mathf.Min(n, 999)) : "", false, false, icon);
                if (on && n > 0 && !t.clip && Through(t.r)) Border(r, 2 * s, A(CBrass, 0.9f));
                fillA = 1f; GUI.color = gc;
                if (r.Contains(Event.current.mousePosition) && on) { Hover(r, "", t.r != null && t.r.building ? (int)t.r.kind : -1); LeanTipFor(t); }
                else if (r.Contains(Event.current.mousePosition)) Hover(r, $"{t.r.name.Replace(" x2", "")}: {Unlocks.Why(t.r.unlock).Replace("Locked: ", "locked." + "\n")}", t.r.building ? (int)t.r.kind : -1);
                int lc = Clicked(r);
                if (lc >= 0 && on) MakeClick(t, lc);
                return;
            }
            Slot(r, col, label, on ? Num(Mathf.Min(n, 999)) : "", !on || n <= 0, false, icon);
            if (on && n > 0 && !t.clip && Through(t.r)) Border(r, 2 * s, A(CBrass, 0.9f)); // PF-2: makes its missing parts on the way (a brass rim, not grey)
            if (on && n <= 0 && !t.clip) GUI.Label(new Rect(r.x + 2 * s, r.yMax - 14 * s, r.width - 4 * s, 13 * s), Inv1.BenchWhy(t.r, Engineer.I) ?? Needs(t.r), Txt(9, new Color(1f, 0.55f, 0.45f))); // PF-1: greyed, and what it needs
            else if (on && n <= 0 && t.clip) GUI.Label(new Rect(r.x + 2 * s, r.yMax - 14 * s, r.width - 4 * s, 13 * s), $"{Fight.ClipBars} iron bar", Txt(9, new Color(1f, 0.55f, 0.45f)));
            if (!r.Contains(Event.current.mousePosition)) return;
            string nm = t.clip ? "Clip (10 rounds)" : t.r.name.Replace(" x2", "");
            var en = Engineer.I;
            if (!on)
                Hover(r, $"{nm}: {Unlocks.Why(t.r.unlock).Replace("Locked: ", "locked." + "\n")}", t.r.building ? (int)t.r.kind : -1); // C1-5: the recipe row's unlock
            else if (t.clip)
                Hover(r, $"{nm}   quick, by hand\nNEEDS  {Fight.ClipBars} iron bar ({(en ? en.CountOf(OreType.IronBar) : 0)})\nMAKES  1 clip (you have {Fight.Clips})\nYou can make {n}.\n\nClick: make 1.   Shift-click: make 5.");
            else
            {
                string makes = t.r.building ? $"{t.r.amount} {nm.ToLower()} (you have {GameState.Stock[(int)t.r.kind]})" : $"{t.r.amount} {nm.ToLower()} (you carry {(en ? en.CountOf(t.r.item) : 0)})";
                string desc = t.r.building ? KindDesc(t.r.kind) : $"Used in: {Craft.UsedIn(t.r.item)}";
                Hover(r, $"{nm}   {t.r.time:0.#}s by hand\nNEEDS  {Craft.Ingredients(t.r, true)}   (what you have in brackets)\nMAKES  {makes}\nYou can make {n}." + (n <= 0 && Inv1.BenchWhy(t.r, en) is string pile ? $"  {pile}." : n <= 0 ? "  Not enough." : Through(t.r) ? "  Missing parts are made first." : "") + $"\n{desc}\n\nClick: make 1.   Shift-click: make 5." + (t.r.building ? $"\nPress 1-0: quickbar (now {Quick.KeyFor(t.r.kind)})." : ""), t.r.building ? (int)t.r.kind : -1);
            }
            int click = Clicked(r);
            if (click >= 0 && on) MakeClick(t, click);
        }

        // ---- UI-TRIM-1 items 13, 16: the lean MAKE tooltip (name, then each need as icon + have/need, red when short) and the tab test
        string leanTipName; readonly List<(Color c, Texture icon, int have, int need)> leanTipNeeds = new List<(Color, Texture, int, int)>();
        bool TabHas(List<List<MakeTile>> tab)
        {
            foreach (var g in tab) foreach (var t in g)
            {
                bool locked = t.clip ? !Fight.ClipOpen : t.r == null || !t.r.On;
                if (!locked && (!onlyCan || CanMakeNow(t) > 0)) return true;
            }
            return false;
        }
        void LeanTipFor(MakeTile t)
        {
            var en = Engineer.I; leanTipNeeds.Clear();
            if (t.clip)
            {
                leanTipName = "Clip";
                leanTipNeeds.Add((Ore.Color(OreType.IronBar), null, en ? en.CountOf(OreType.IronBar) : 0, Fight.ClipBars));
                return;
            }
            leanTipName = t.r.name.Replace(" x2", "");
            var seen = new List<OreType>();
            foreach (var o in t.r.ins)
            {
                if (seen.Contains(o)) continue; seen.Add(o);
                int need = 0; foreach (var u in t.r.ins) if (u == o) need++;
                leanTipNeeds.Add((Ore.Color(o), null, en ? en.CountOf(o) : 0, need));
            }
            var bins = t.r.Bins; var seenK = new List<BKind>();
            if (bins != null) foreach (var k in bins)
            {
                if (seenK.Contains(k)) continue; seenK.Add(k);
                int need = 0; foreach (var u in bins) if (u == k) need++;
                leanTipNeeds.Add((KindColor(k), Icon(k), GameState.Stock[(int)k], need));
            }
        }
        void LeanTip(float s, float W, float H)
        {
            var m = Event.current.mousePosition;
            var ns = Txt(18, CBone, true); var cs = Txt(17, CBone, true);
            float row = 26 * s, tw = Mathf.Max(170 * s, ns.CalcSize(new GUIContent(leanTipName)).x + 20 * s), th = row * (1 + leanTipNeeds.Count) + 12 * s;
            var r = new Rect(Mathf.Min(m.x + 18, W - tw - 4), Mathf.Min(m.y + 18, H - th - 4), tw, th);
            Fill(r, new Color(0.05f, 0.05f, 0.07f, 0.95f));
            GUI.Label(new Rect(r.x + 10 * s, r.y + 6 * s, tw, row), leanTipName, ns);
            float y = r.y + 6 * s + row;
            foreach (var nd in leanTipNeeds)
            {
                var ir = new Rect(r.x + 10 * s, y + 4 * s, 18 * s, 18 * s);
                if (nd.icon) GUI.DrawTexture(ir, nd.icon, ScaleMode.ScaleToFit, true); else Fill(ir, nd.c); // a colour square: ART PLACEHOLDER for the item icons
                cs.normal.textColor = nd.have < nd.need ? CDanger : CBone;
                GUI.Label(new Rect(ir.xMax + 10 * s, y, tw, row), $"{nd.have}/{nd.need}", cs);
                y += row;
            }
        }

        // PF-1: the short "needs" line on a greyed tile: "5 stone", "3 gear 3 iron bar"
        static string Needs(Craft.Recipe r) => Craft.Ingredients(r, false).Replace(" + ", " ").Replace("stone smelter", "smelter");
        // PF-2: true when one click would make missing parts first (cached with the counts)
        static readonly Dictionary<Craft.Recipe, bool> throughCache = new Dictionary<Craft.Recipe, bool>();
        static bool Through(Craft.Recipe r)
        {
            if (Time.unscaledTime - canAt > 0.25f) { canCache.Clear(); throughCache.Clear(); canAt = Time.unscaledTime; }
            if (!throughCache.TryGetValue(r, out bool b)) throughCache[r] = b = Craft.Steps(r) > 1;
            return b;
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
                Fill(new Rect(r.x, r.yMax - 4 * s, r.width, 4 * s), A(CSteelHi, 0.25f)); // PF-2: a bar per item (only the head fills)
                if (i == 0) Fill(new Rect(r.x, r.yMax - 4 * s, r.width * Craft.Progress, 4 * s), CBrass);
                Hover(r, $"{q.name}" + (inner ? " (for the next step)" : "") + ": right click to cancel this chain (you get the parts back)");
                if (Clicked(r) >= 0) { // PF-6 item 9: right click (or left) cancels it, parts back
                    Cmds.Send(new Cmd { kind = CmdKind.CraftCancel, a = i }); break; }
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

        public static bool Dragging;
        // PF-3 item 9 (Factorio's cursor): a clicked pack item rides on the cursor. Click a hotbar slot: the slot gets it. A click
        // anywhere else in the window puts it back. PF-5: a building over the world is its placing ghost, the window stays open.
        public static int CursorK = -1;
        Rect invL, invR;
        static bool DropOn(Rect r)
        {
            var ev = Event.current;
            if (CursorK >= 0 && In.FakeGuiClickFrame == Time.frameCount && ev.type == EventType.Repaint && In.AnyFakeMouse) // PF-5 Play check
            { var fm = In.Mouse; if (r.Contains(new Vector2(fm.x, Screen.height - fm.y))) { In.FakeGuiClickFrame = -1; return true; } }
            return DropOnReal(r);
        }
        static bool DropOnReal(Rect r) { var ev = Event.current; if (CursorK < 0 || ev.type != EventType.MouseDown || ev.button != 0 || !r.Contains(ev.mousePosition)) return false; ev.Use(); return true; }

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
                if (DropOn(row1R[i])) { Quick.Set(i, CursorK); CursorK = -1; continue; } // PF-3 item 9
                if (hotbarK > 0.9f) uiRects.Add(r);
                var keyR = new Rect(r.x + 5 * s, r.y + 2 * s, 30 * s, 18 * s);
                int sled = bld && ki >= 0 ? Inv1.OnSledgeNear((BKind)ki) : 0; // INV-1b: big machines on a sledge near you count
                bool on = ki >= 0 && (!bld || Tech.Unlocked[ki] || GameState.Stock[ki] + sled > 0);
                if (ki < 0 || !on) // C1-5: locked = empty; UI-TRIM-1 item 3: empty slots at half the opacity
                {
                    float ea = HudLean.On ? 0.5f : 1f; var gc = GUI.color; GUI.color = new Color(gc.r, gc.g, gc.b, gc.a * ea);
                    Fill(r, A(CHaze, 0.8f * ea)); GUI.Label(keyR, KeyDigits[i], nl); GUI.color = gc; continue;
                }
                int cnt = Item.Count(ki) + sled;
                if (!on) Fill(r, A(CHaze, 0.8f));
                else Slot(r, Item.ColorOf(ki), ItemLabel(ki), Num(cnt), cnt == 0, selK, bld ? Icon((BKind)ki) : null);
                GUI.Label(keyR, KeyDigits[i], nl);
                if (r.Contains(Event.current.mousePosition)) // brief 7 GC: the tip text is built only under the mouse (Hover ignores it elsewhere)
                    Hover(r, on ? $"{Item.Name(ki)}: {cnt} " + (bld ? "in stock" + (sled > 0 ? $" ({sled} on the sledge)" : "") + (cnt == 0 ? "  (craft more: TAB)" : "") : "in the pack") + "\nRight-click clears the slot."
                                : Tech.LockedText((BKind)ki), ki);
                int c = Clicked(r);
                if (c == 0 && on) { if (bld) { b.sel = (BKind)ki; b.on = true; Quick.Held2 = -1; } else Quick.Hold(ki); }
                else if (c == 1) Quick.Slot[i] = -1;
            }
            row1Shown = hotbarK > 0.01f;
            row2Shown = iso && hotbarK > 0.01f && (!HudLean.On || WindowOpen || Row2Adds()); // UI-TRIM-1 item 11: the keys work either way
            if (row2Shown) Row2(s, W, H, x0, slot, gap, bw, drop, nl);
            GUI.color = oc;
            HeldLine(b, s, W, H, iso, drop);
            // the help line moved to the Esc / help page (HUD v1)
        }

        // UI-TRIM-1 item 11: row 2 holds a building row 1 lacks
        static bool Row2Adds()
        {
            for (int i = 0; i < 10; i++)
            {
                int ki = Quick.Row2[i]; if (ki < 0 || !Quick.InM1((BKind)ki) || !(Tech.Unlocked[ki] || GameState.Stock[ki] > 0)) continue;
                bool inRow1 = false; for (int j = 0; j < 10; j++) if (Quick.Slot[j] == ki) inRow1 = true;
                if (!inRow1) return true;
            }
            return false;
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
                if (Item.IsBuilding(CursorK) && DropOn(row2R[i])) { Quick.Set2(i, (BKind)CursorK); CursorK = -1; continue; } // PF-3 item 9
                var keyR = new Rect(r.x + 5 * s, r.y + 2 * s, 30 * s, 18 * s);
                bool on = ki >= 0 && (Tech.Unlocked[ki] || GameState.Stock[ki] > 0);
                if (ki < 0 || !on) { Fill(r, A(CHaze, 0.8f)); GUI.Label(keyR, KeyDigits[i], nl); continue; } // C1-5: locked = empty
                var k = (BKind)ki;
                if (!on) Fill(r, A(CHaze, 0.8f));
                else Slot(r, KindColor(k), Abbrev(k), Num(GameState.Stock[ki]), GameState.Stock[ki] == 0, held, Icon(k));
                GUI.Label(keyR, KeyDigits[i], nl);
                if (r.Contains(ev.mousePosition))
                    Hover(r, on ? $"{GameState.BNames[ki].Replace(" x2", "")}: {GameState.Stock[ki]} in stock" + (GameState.Stock[ki] == 0 ? "  (craft more: TAB)" : "") + "\nShift + " + KeyDigits[i] + " or click: in hand.   Drag it off the row or right-click: clear."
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
                else if (bld) CursorK = id; // PF-3 item 9: on the cursor (a hotbar slot, or off the window = the ghost)
                else { Quick.Hold(id, dragN); CursorK = id; } // C4 P3: take the stack (into your hand; it stays in the pack until you use it); PF-3: and on the cursor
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
            bool always = !HudLean.On && (Sim.Time < Knobs.Get("held_line_always_min", 15f) * 60f || altK > 0.5f); // UI-TRIM-1 item 4: 3 s after a switch only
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
                GUI.Label(new Rect(r.x + 8 * s, r.y + 30 * s, r.width - 12 * s, 46 * s), done ? "researched" : active ? $"researching {Tech.ActiveProgress * 100:0}%" : Tech.Paused.ContainsKey(nd.id) ? $"paused {Tech.PausedProgress(nd) * 100:0}%" : ShortCost(Tech.CostText(nd, false)) + $"  {Tech.ResearchTime(nd):0}s", cs);
                string need = ""; foreach (var rq in nd.req) if (!Tech.Done.Contains(rq)) need += (need.Length > 0 ? ", " : "") + Tech.Find(rq).name;
                string tail = queued ? $"\nQueued #{qi + 1}: it starts when its parents are done. Click to take it out of the queue."
                    : canQ ? (Tech.NoLabYet ? "\n" + Tech.NoLabText + "." : Tech.LabNeeded ? "\nBuild a Lab: research needs a powered Lab now. Click to queue it." : Tech.Active == null && avail && afford ? "\nClick to start." : "\nClick to queue it.") : "";
                Hover(r, nd.name + "\n" + nd.desc + "\n\n" + (done ? "Researched." : active ? $"Researching: {Tech.ActiveProgress * 100:0}%, about {Tech.ActiveLeft:0}s left with the labs working now." : (need.Length > 0 ? "Needs: " + need + "\n" : "") + $"Costs {Tech.CostText(nd, true)}: {Tech.Units(nd)} units of {Tech.UnitTime(nd):0}s in a lab.\nFeed study packs into labs; each lab runs its own units." + (Tech.Paused.ContainsKey(nd.id) ? $"\nPaused at {Tech.PausedProgress(nd) * 100:0}%: its packs are kept." : "") + "") + tail);
                if (Clicked(r) >= 0 && (queued || canQ))
                {
                    if (Tech.NoLabYet) { Say(Tech.NoLabText); continue; } // PF-4 item 9
                    if (!Cmds.IsPending(CmdKind.Research)) Cmds.Send(new Cmd { kind = CmdKind.Research, a = Cmds.NodeIndex(nd) }); // the flash comes back in OnCmd
                }
            }
            GUI.Label(new Rect(p.x + 16 * s, p.yMax - 36 * s, pw, 26 * s), (Tech.NoLabYet ? Tech.NoLabText.ToUpper() + ".  " : Tech.LabNeeded ? "BUILD A LAB: research needs a powered Lab.  " : "") + (Tech.Queue.Count > 0 ? $"Queue: {Tech.Queue.Count} waiting (next: {Tech.Waiting.name}).  " : "") + "Click a research to start it; clicking another switches (nothing is lost).   T / ESC close", small);
        }

        void RecipeBook(Assembler a, float s, float W, float H)
        {
            var shown = new System.Collections.Generic.List<int>(); for (int i = 0; i < Assembler.Recipes.Length; i++) if (Assembler.On(i)) shown.Add(i); // C1-5: locked recipes are not shown
            float pw = 840 * s, ph = 120 * s + shown.Count * 96 * s;
            var p = Panel(new Rect(W / 2 - pw / 2, H / 2 - ph / 2 - 60 * s, pw, ph));
            Fill(p, new Color(0.05f, 0.07f, 0.1f, 0.88f));
            GUI.Label(new Rect(p.x + 16 * s, p.y + 10 * s, pw, 32 * s), "FITTER: RECIPE BOOK", mid);
            GUI.Label(new Rect(p.x + 16 * s, p.y + 42 * s, pw - 32 * s, 26 * s), "Ingredients enter from the back and sides; the part leaves from the front.", small);
            float y = p.y + 76 * s;
            foreach (int i in shown)
            {
                var rc = Assembler.Recipes[i];
                bool on = true, sel = a.recipe == i;
                var r = new Rect(p.x + 16 * s, y, pw - 32 * s, 86 * s);
                Fill(r, sel ? new Color(0.55f, 0.32f, 0.08f, 0.9f) : on ? new Color(0.16f, 0.18f, 0.22f, 0.95f) : new Color(0.12f, 0.12f, 0.13f, 0.95f));
                Slot(new Rect(r.x + 8 * s, r.y + 8 * s, 70 * s, 70 * s), Ore.Color(rc.outT), on ? rc.name.ToUpper() : "?", "", !on);
                var ts = GS(mid); ts.normal.textColor = on ? Color.white : new Color(0.55f, 0.55f, 0.58f);
                GUI.Label(new Rect(r.x + 92 * s, r.y + 6 * s, 400 * s, 30 * s), $"{rc.name}   makes {rc.amount}   {Assembler.TimeOf(rc):0.#}s   ({60f * rc.amount / Assembler.TimeOf(rc):0.#}/min)", ts);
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
                if (Clicked(r) >= 0 && on) Cmds.Send(new Cmd { kind = CmdKind.SetRecipe, id = a.id, a = i });
                y += 96 * s;
            }
            GUI.Label(new Rect(p.x + 16 * s, p.yMax - 34 * s, pw, 26 * s), "Click a recipe to set it (what it held comes back to you).   ESC close", small);
            if (Event.current.type == EventType.MouseDown && !p.Contains(Event.current.mousePosition) && Time.frameCount != bookFrame) { Book = null; Event.current.Use(); }
        }
    }
}
