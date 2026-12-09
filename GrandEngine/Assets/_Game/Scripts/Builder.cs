using UnityEngine;

namespace GrandEngine
{
    // Factorio-style building. B toggles build mode; 1-7 picks belt / splitter / smelter / forge / drill / big drill / assembler.
    // R rotates (the cursor in build mode, the building under the mouse otherwise).
    // Left-drag lays belts (they turn to follow the drag); right-click picks a building up, with any ore in it.
    // Outside build mode, left-click a splitter to set its filter.
    // Rebuild co-op days +1/+2: the Builder only checks (ghost colour, deny sound) and sends commands (Cmds); the sim places,
    // removes and turns buildings at the start of its next step. Check is static so the sim re-checks every command.
    public class Builder : MonoBehaviour
    {
        public static Builder I;
        // PF-3: what the mouse points at in the build view (set every frame; null in third person): the building as seen (not the
        // Engine) and whether it is out of reach; the ore tile under the mouse (none under a building) and whether it is out of reach
        public static Building HoverB; public static bool HoverFar;
        public static Vector2Int? MouseOre; public static bool MouseOreFar;
        // PF-3 review: nothing aimed at or carried on the cursor survives a new game, a test, or going down
        public static void ClearAim() { HoverB = null; HoverFar = false; MouseOre = null; MouseOreFar = false; Engineer.CrossGround = null; Hud.CursorK = -1; }
        public bool on;
        // PLAY-2 item 2: a field burner / mast (a pocket item) in hand or on the pack's cursor, placed like a building (SetDown)
        public OreType? Pocket { get; private set; }
        public bool InHandB => on || Pocket.HasValue;
        public BKind sel = BKind.Belt;
        public int dir;
        public string Status = "";
        Transform ghost, arrow, box, outPlate;
        Material okMat, badMat, coldMat;
        Vector2Int? last;
        Vector2Int? lastBelt;  // the tile of the belt this drag last sent a place for
        int lastBeltDir;
        bool lastOld; // PF-6 review: lastBelt was already there (turned, not laid): its corner turn is a plain Rotate
        static void Send(CmdKind k, Vector2Int t, int dir = 0, int id = 0, BKind bk = default, int b = 0) =>
            Cmds.Send(new Cmd { kind = k, tile = t, dir = dir, id = id, bkind = bk, b = b });

        public static Builder Make()
        {
            var b = new GameObject("Builder").AddComponent<Builder>();
            I = b;
            b.okMat = Prim.Emissive(new Color(0.2f, 0.6f, 0.3f));
            b.okMat.SetColor("_EmissionColor", new Color(0.3f, 1f, 0.45f) * 0.8f);
            b.badMat = Prim.Emissive(new Color(0.6f, 0.2f, 0.2f));
            b.badMat.SetColor("_EmissionColor", new Color(1f, 0.25f, 0.2f) * 0.8f);
            b.coldMat = Prim.Emissive(new Color(0.61f, 0.78f, 0.94f)); // cold blue #9CC8F0: a cold refusal reads "cold", not "danger"
            b.coldMat.SetColor("_EmissionColor", new Color(0.61f, 0.78f, 0.94f) * 0.6f);
            RefusedAt = -9f; FirstColdHint = false;
            Cmds.OnResult += b.OnCmd;
            b.ghost = new GameObject("Ghost").transform;
            b.box = Prim.Box("GhostBox", b.ghost, new Vector3(0.95f, 0.3f, 0.95f), Vector3.zero, Color.white, false).transform;
            b.arrow = Prim.Box("GhostArrow", b.ghost, new Vector3(0.25f, 0.35f, 0.25f), new Vector3(0, 0, 0.4f), Color.white, false).transform;
            b.outPlate = Prim.Box("GhostOut", b.ghost, new Vector3(0.45f, 0.05f, 0.45f), new Vector3(-0.25f, 0f, 0.75f), Color.white, false).transform; // PF-3: a drill's out tile
            b.ghost.gameObject.SetActive(false);
            return b;
        }

        static readonly K[] Hot = { K.N1, K.N2, K.N3, K.N4, K.N5, K.N6, K.N7, K.N8, K.N9, K.N0 };
        // Belt drag: the line locks to the row (or column) it starts on; it only turns when the mouse
        // moves 2+ tiles off that line, so a fast sloppy drag never spills onto the next row.
        Vector2Int anchor;
        int dragLaid, dragStock, dragBudget = int.MaxValue; // R7: tiles sent this drag, belts in stock at its start, tiles it can pay for
        int axis = -1; // -1 not decided, 0 along x, 1 along y

        // PF-3: buildings whose facing matters (they move or put things out one way); the ghost shows their arrow
        public static bool HasFacing(BKind k) => k == BKind.Belt || k == BKind.Splitter || k == BKind.Underground || k == BKind.Forge // PF-6 item 2: smelter and Fitter have no out mouth
            || k == BKind.Drill || k == BKind.BigDrill || k == BKind.Inserter || k == BKind.Arm || k == BKind.BurnerArm || k == BKind.LongArm;
        public static int SizeOf(BKind k) => k == BKind.BigDrill || k == BKind.Assembler || k == BKind.Lab ? 3 : k == BKind.Drill || k == BKind.Turret || k == BKind.Smelter ? 2 : 1; // PF-6 item 3: Fitter, Lab, heat drill 3 x 3 // C1-5: the heat drill is 2 x 2 like the burner drill; PF-4 item 13: + stone smelter, Fitter, Lab

        int pressFrame; // PF-6 item 7: the frame right mouse last went down
        void Update()
        {
            if (In.RightDown) pressFrame = Time.frameCount;
            var eng = Engineer.I;
            Ruin.Hover = null;
            previewOn = false; // C1-4: set again below while a Shaft's ghost shows
            CursorKind = null; // PF-5: set again in CursorTick
            Pocket = null; // PLAY-2: set again below (or in CursorTick)
            // C4 P2: a row-1 slot holding an item (ore, a part, clips, the gun) puts it in hand in any view
            if (!Hud.WindowOpen && !(In.ShiftHeld && !IsoCamera.Third) && !Hud.Typing)
                for (int i = 0; i < Hot.Length; i++) if (In.Down(Hot[i]) && Quick.Ok(Quick.Slot[i]) && !Item.IsBuilding(Quick.Slot[i])) Quick.Hold(Quick.Slot[i]);
            // PF-2: Q puts what is in hand away (bare hands), both views; not while Q is the engine's gas or the gun's strike call
            HoverB = null; MouseOre = null; // PF-3: set again below in the build view
            var en0 = EngineCore.I;
            bool qIsGas = en0 && en0.Running && (!EngineCore.Continuous || Engineer.Seated);
            if (In.Down(K.Gas) && !Fight.On && !qIsGas && !Hud.WindowOpen && !Hud.Typing && (on || Quick.HeldItem != Item.None))
            { on = false; Quick.HeldItem = Item.None; Quick.Held2 = -1; Quick.HeldN = 0; Telemetry.Log("hold", "item", "none"); }
            bool third = IsoCamera.Third;
            // PF-3 item 9: one scheme for both views. The gun out (or the relic / rev view, seated) = no building in hand
            if (third && (Fight.On || !Engineer.FreeLook)) { on = false; ghost.gameObject.SetActive(false); ShowSlots(null); return; }
            if ((Shift.I && Shift.I.Modal) || Hud.Typing) { ghost.gameObject.SetActive(false); return; }
            if (Hud.InvOpen && Hud.CursorK >= 0) { CursorTick(eng, third); return; } // PF-5 item 1: the pack's cursor item owns the mouse
            // v6.4: 1-0 follow the quickbar (set it from the inventory, TAB); PF-3 item 9: in both views
            // C4 P1: Shift + 1-0 pick from row 2 (iso only)
            if (!Hud.WindowOpen)
            {
                bool row2 = In.ShiftHeld && !third;
                for (int i = 0; i < Hot.Length; i++)
                {
                    if (!In.Down(Hot[i])) continue;
                    if (row2) { if (Quick.Pick2(i)) { sel = (BKind)Quick.Row2[i]; on = true; Quick.Held2 = i; } }
                    else if (Quick.Ok(Quick.Slot[i]) && Item.IsBuilding(Quick.Slot[i])) { sel = (BKind)Quick.Slot[i]; on = true; Quick.Held2 = -1; }
                }
            }

            SetDown.Slot(eng); // PLAY-2 item 2: a carried burner / mast gets a build-bar slot
            Pocket = !on ? SetDown.Of(Quick.HeldItem) : null;
            if (Pocket.HasValue) { var keep = sel; sel = SetDown.KindOf(Pocket.Value); on = true; try { Rest(eng, third); } finally { sel = keep; on = false; } return; }
            Rest(eng, third);
        }

        void Rest(Engineer eng, bool third)
        {
            if (third) { ThirdPerson(eng); return; }
            bool overUi = Hud.OverUI(In.Mouse);
            bool hasGround = In.MouseGround(out var mp);
            var tile = Grid.ToTile(mp);
            // PF-3: the building under the mouse is the whole building as seen (Pick), not only its base tiles
            var hover = hasGround && !overUi ? Pick.UnderMouse(out _, out _) : null;
            var me = eng != null ? eng.transform.position : Vector3.zero;
            bool hoverFar = hover != null && !Tune.InReach(me, hover);
            HoverB = hover is EngineDock ? null : hover; HoverFar = hoverFar;
            // PF-3: the ore tile under the mouse (no building on it) for right-mouse mining, same reach as third person
            if (hasGround && !overUi && hover == null && Grid.At(tile) == null && OrePatches.HasOre(tile)) { MouseOre = tile; MouseOreFar = !HandMine.InReach(me, tile); }

            if (!on)
            {
                Status = (HoverB != null && hoverFar) || (MouseOre.HasValue && MouseOreFar) ? Tune.TooFar : ""; // PF-3: out of reach says so
                ghost.gameObject.SetActive(false);
                ShowSlots(null);
                var ruin = hasGround && hover == null && !overUi ? Ruin.At(tile) : null;
                Ruin.Hover = ruin;
                if (ruin != null && eng != null && !eng.Dead)
                {
                    if (In.LeftDown) Rebuild(ruin);
                    else if (In.RightDown) Send(CmdKind.ClearRuin, tile);
                }
                if (hover != null && !overUi)
                {
                    var at = hover.origin; // PF-3: the building as seen, whichever of its tiles
                    bool far = hoverFar && !(hover is EngineDock); // the Engine keeps its own reach rules
                    if (far) { if (In.LeftDown || In.Down(K.Rotate) || In.RightDown) Refuse(Tune.TooFar); }
                    else
                    {
                        if (In.LeftDown) { if (hover is Splitter) Send(CmdKind.Click, at, id: hover.id); else if (Hud.Openable(hover)) Hud.OpenWindow(hover); } // C4 P3: held ore + click = the tray insert
                        if (In.Down(K.Rotate)) Send(CmdKind.Rotate, at, -1); // PF-3: R turns it in place (the sim keeps its contents)
                        if (In.RightHeld) HoldRemove(at);
                    }
                }
                return;
            }
            if (In.Down(K.Rotate)) dir = (dir + 1) % 4;
            ShowSlots(sel == BKind.Rack ? sel : (BKind?)null);
            if (!hasGround || overUi || eng == null || eng.Dead) { ghost.gameObject.SetActive(false); return; }

            if (In.RightHeld && !overUi) { GhostAt(mp, tile, eng); if (hover != null && !hoverFar) HoldRemove(hover.origin); last = null; return; } // PF-2 review; PF-3: the building as seen (no building: the Engineer mines the ore under the mouse)
            PlaceTick(mp, tile, eng, hover != null && !hoverFar ? hover : null);
        }

        // PF-3 item 9: third person holds a building too (hotbar 1-0): its ghost sits where the crosshair meets the ground, within reach
        // (red and "Too far" past it); left mouse places, R turns the ghost; right mouse stays the Engineer's (mine, pick up)
        void ThirdPerson(Engineer eng)
        {
            if (!on) { ghost.gameObject.SetActive(false); ShowSlots(null); Status = ""; return; }
            if (In.Down(K.Rotate)) dir = (dir + 1) % 4;
            ShowSlots(null);
            var g = Engineer.CrossGround;
            if (Hud.WindowOpen || !g.HasValue || eng == null || eng.Dead) { ghost.gameObject.SetActive(false); last = null; return; }
            if (In.RightHeld) { GhostAt(g.Value, Grid.ToTile(g.Value), eng); last = null; return; }
            PlaceTick(g.Value, Grid.ToTile(g.Value), eng, eng.AimB);
        }

        // PF-5 item 1: a building on the pack's cursor, over the world: its placing ghost at the mouse point, in both views (while the
        // pack is open the mouse is a cursor in third person too, so the ghost follows the mouse ray, not the crosshair), within
        // reach_m. Left click places one (belts drag a line) and it stays on the cursor while stock lasts (Hud); R turns it. Over the
        // pack, the hotbar or any other HUD panel there is no ghost (the icon). Anything else on the cursor: no ghost, a click does
        // nothing. The building in hand (sel, on) is not touched: the cursor's kind stands in for sel only inside this call.
        public BKind? CursorKind { get; private set; }
        // what is in hand to place this frame: the pack's cursor building, else the held building
        public BKind? Held => CursorKind ?? (on ? sel : (BKind?)null);
        // PF-5 item 2: where the ghost stands and what it is (the heat view draws a Tap's or Shaft's cover there)
        public bool GhostShown => ghost != null && ghost.gameObject.activeSelf;
        public BKind GhostKind { get; private set; }
        public Vector2Int GhostOrigin { get; private set; }
        void CursorTick(Engineer eng, bool third)
        {
            CursorKind = null; ShowSlots(null);
            int id = Hud.CursorK;
            bool overWorld = Hud.CursorOverWorld && !Hud.OverUI(In.Mouse);
            var pk = SetDown.Of(id); // PLAY-2 item 2
            if ((!Item.IsBuilding(id) && !pk.HasValue) || !overWorld || eng == null || eng.Dead || !In.MouseGround(out var mp)) { ghost.gameObject.SetActive(false); last = null; lastBelt = null; Status = ""; return; }
            var keep = sel; sel = pk.HasValue ? SetDown.KindOf(pk.Value) : (BKind)id; CursorKind = sel; Pocket = pk;
            try
            {
                if (In.Down(K.Rotate)) dir = (dir + 1) % 4;
                PlaceTick(mp, Grid.ToTile(mp), eng, null);
            }
            finally { sel = keep; }
        }

        // the ghost of the held building at a ground point (a 2x2 turret / burner drill centres on it); returns its origin and why not
        Vector2Int GhostAt(Vector3 mp, Vector2Int tile, Engineer eng) => GhostAt(mp, tile, eng, out _);
        Vector2Int GhostAt(Vector3 mp, Vector2Int tile, Engineer eng, out string why)
        {
            var origin = SizeOf(sel) == 2 ? Grid.ToTile(mp - new Vector3(0.5f, 0, 0.5f)) : SizeOf(sel) == 3 ? tile - Vector2Int.one : tile; // PF-4 item 13: every 2 x 2 centres on the point; PF-6: a 3 x 3 on its middle tile
            why = Pocket.HasValue ? SetDown.Check(Pocket.Value, origin, eng.transform.position, eng) : Check(sel, origin, null, eng.transform.position, dir, lastBelt);
            Status = why ?? "";
            ShowGhost(origin, why == null, IsCold(why));
            previewOn = sel == BKind.Shaft; previewAt = origin;
            return origin;
        }

        // left mouse with a building in hand, both views: place (belts drag a line); a click on a building in reach where the
        // ghost does not fit opens it (v7.2)
        void PlaceTick(Vector3 mp, Vector2Int tile, Engineer eng, Building near)
        {
            var origin = GhostAt(mp, tile, eng, out var why);
            if (In.LeftDown && last == null && near != null && why != null && !Turns(origin) && Hud.Openable(near)) { Hud.OpenWindow(near); return; } // a ghost that fits is placed first

            if (In.LeftHeld)
            {
                if (sel == BKind.Belt) { DragBelt(tile, eng.transform.position); if (Ring1Belt.On) Status = Ring1Belt.PriceLine(dragLaid, dragStock, eng, 0); } // R7: the running price
                else if (In.LeftDown || (!Pocket.HasValue && last.HasValue && last.Value != origin && why == null)) { TryPlace(origin, eng.transform.position); last = origin; } // PF-6 item 6: drag (or walk) keeps placing on each next free spot
            }
            else { last = null; lastBelt = null; }
        }

        // the belt line drag (both views); public for the PF-6 review test. A line run over old belts ends as the same line a drag
        // on free ground gives: an old belt on the line is turned to it and counts as the last belt (its corner turns too).
        public void DragBelt(Vector2Int tile, Vector3 from)
        {
            if (last == null) { dragLaid = 0; dragStock = GameState.Stock[(int)BKind.Belt]; dragBudget = Ring1Belt.Tiles(Engineer.I, 0); TryPlace(tile, from); last = tile; anchor = tile; axis = -1; }
            else
            {
                var d0 = tile - anchor;
                if (axis < 0 && (Mathf.Abs(d0.x) >= 1 || Mathf.Abs(d0.y) >= 1)) axis = Mathf.Abs(d0.x) >= Mathf.Abs(d0.y) ? 0 : 1;
                if (axis >= 0)
                {
                    int perp = axis == 0 ? tile.y - last.Value.y : tile.x - last.Value.x;
                    if (Mathf.Abs(perp) >= 2) { axis = 1 - axis; anchor = last.Value; } // a deliberate turn
                    var target = axis == 0 ? new Vector2Int(tile.x, last.Value.y) : new Vector2Int(last.Value.x, tile.y);
                    // walk from the last tile to the target along the locked axis, turning the previous belt
                    int guard = 0;
                    while (last.Value != target && guard++ < 40)
                    {
                        var d = target - last.Value;
                        var step = axis == 0 ? new Vector2Int((int)Mathf.Sign(d.x), 0) : new Vector2Int(0, (int)Mathf.Sign(d.y));
                        int nd = System.Array.IndexOf(Grid.Dirs, step);
                        if (lastBelt == last.Value && nd == (lastBeltDir + 2) % 4) break; // never fold back over the line
                        // PF-3 review: the next tile out of reach stops the drag here (no turned belt, no gap); walk closer and it goes on
                        if (!Tune.InReach(from, last.Value + step, Vector2Int.one)) { Status = Tune.TooFar; break; }
                        dir = nd;
                        if (lastBelt == last.Value) { lastBeltDir = nd; Send(CmdKind.Rotate, last.Value, nd, b: lastOld ? 0 : 1); } // turns it only if it was laid (PF-6 review: or an old belt the line ran over)
                        last = last.Value + step;
                        TryPlace(last.Value, from);
                    }
                }
            }
        }

        // The sim's answer to this player's commands (a refused rebuild says why).
        void OnCmd(Cmd c, CmdResult r)
        {
            if (this == null) return;
            if (r.Ok)
            {
                if (c.kind == CmdKind.Place || c.kind == CmdKind.SetDown) Sfx.Place();
                if (c.kind == CmdKind.SetDown && c.player == 0 && Quick.HeldItem == Item.Of((OreType)c.a) && Engineer.I && Engineer.I.CountOf((OreType)c.a) <= 0) Quick.HeldItem = Item.None; // PLAY-2: the last one is down
                return;
            } // recode part 2: the sim no longer plays the place sound; every player hears it here
            if (c.player != 0) return;
            if (c.kind == CmdKind.Rebuild) EngineCore.I?.Flash?.Invoke(r.why, new Color(0.7f, 0.7f, 0.7f));
            if (c.kind == CmdKind.Place || c.kind == CmdKind.SetDown) Refuse(r.why); // M1 v2 C1-1: a refusal the sim makes later (the world changed since the click) is loud too, with its line
        }
        void OnDestroy() { Cmds.OnResult -= OnCmd; }

        // ---- M1 v2 C1-4: the Tap places (grey plates on the Engine's first side, lit while a Tap is held) and a held Ground
        // Shaft's 5 x 5 area and its links (to Shafts and Taps within reach, and to the Engine's ring when it sits in it) ----
        bool previewOn; Vector2Int previewAt;
        readonly System.Collections.Generic.List<(Vector2Int t, GameObject g)> tapMarks = new System.Collections.Generic.List<(Vector2Int, GameObject)>();
        readonly System.Collections.Generic.List<Transform> links = new System.Collections.Generic.List<Transform>();
        Material markMat, markLit, linkMat; int marksR = -1;
        void LateUpdate()
        {
            bool heat = Heat.On;
            if (markMat == null)
            {
                markMat = Prim.Emissive(new Color(0.35f, 0.33f, 0.3f)); markMat.SetColor("_EmissionColor", new Color(0.2f, 0.18f, 0.15f));
                markLit = Prim.Emissive(new Color(0.9f, 0.55f, 0.2f)); markLit.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.2f) * 0.8f);
                linkMat = Prim.Emissive(new Color(1f, 0.6f, 0.25f)); linkMat.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.25f) * 0.9f);
            }
            if (marksR != EngineCore.R) // the Engine's size is set when the world is built
            {
                foreach (var (_, g) in tapMarks) if (g) Destroy(g);
                tapMarks.Clear(); marksR = EngineCore.R;
                foreach (var t in Heat.TapPlaces()) tapMarks.Add((t, Prim.Box("TapPlace", null, new Vector3(0.9f, 0.05f, 0.9f), Grid.ToWorld(t) + Vector3.up * 0.025f, Color.white, false)));
            }
            bool holdTap = Held == BKind.Tap && !IsoCamera.Third;
            foreach (var (t, g) in tapMarks)
            {
                bool show = heat && Grid.At(t) == null;
                if (g.activeSelf != show) g.SetActive(show);
                if (show) { var r = g.GetComponent<Renderer>(); var m = holdTap ? markLit : markMat; if (r.sharedMaterial != m) r.sharedMaterial = m; }
            }
            // PF-5 item 2: the Shaft ghost's area is drawn by the heat view (warm or cold, HeatView.Ghost); its links stay here, both views
            bool pv = heat && previewOn && GhostShown;
            int n = 0;
            if (pv)
            {
                int k = Mathf.CeilToInt(Heat.LinkM);
                var from = Grid.ToWorld(previewAt) + Vector3.up * 0.6f;
                for (int x = -k; x <= k && n < 24; x++)
                    for (int y = -k; y <= k && n < 24; y++)
                    {
                        var o = Grid.At(previewAt + new Vector2Int(x, y));
                        if (!(o is GroundShaft || o is Tap) || o.origin != previewAt + new Vector2Int(x, y) || o.wrecked) continue;
                        if (new Vector2(x, y).sqrMagnitude > Heat.LinkM * Heat.LinkM + 1e-3f) continue;
                        Link(n++, from, Grid.ToWorld(o.origin) + Vector3.up * 0.6f);
                    }
                if (Heat.InRing(previewAt) && n < 24) // a link to the Engine's body: the nearest point of its face
                {
                    float h = EngineCore.Half; var p = Grid.ToWorld(previewAt);
                    Link(n++, from, new Vector3(Mathf.Clamp(p.x, -h, h), 0.6f, Mathf.Clamp(p.z, -h, h)));
                }
            }
            for (int i = n; i < links.Count; i++) if (links[i].gameObject.activeSelf) links[i].gameObject.SetActive(false);
        }
        void Link(int i, Vector3 a, Vector3 b)
        {
            while (links.Count <= i) { var g = Prim.Box("ShaftLink", null, Vector3.one, Vector3.zero, Color.white, false); g.GetComponent<Renderer>().sharedMaterial = linkMat; links.Add(g.transform); }
            var t = links[i]; if (!t.gameObject.activeSelf) t.gameObject.SetActive(true);
            var d = b - a; float len = d.magnitude;
            t.position = (a + b) * 0.5f; t.rotation = len > 1e-3f ? Quaternion.LookRotation(d) : Quaternion.identity; t.localScale = new Vector3(0.08f, 0.08f, len);
        }

        // Radial heat (Locked: the build area is the heat area): every building needs heat to be placed, except a wall on the Gasket
        // footing or port sill (so sealing is never gated). A drill is judged at its vein's centre, the rest at the origin tile.
        // ui-too-cold (UI Designer 05e2185, GM words): what to do, picked by the first fire
        public const string ColdFirstSays = "Too cold. Light the engine first", ColdHereSays = "Too cold here. Build in the heat";
        public static string ColdSays => (EngineCore.I && EngineCore.I.EverLit) || Ring1.Plain ? ColdHereSays : ColdFirstSays; // BASE-0: no engine to light
        public static bool IsCold(string why) => why == ColdFirstSays || why == ColdHereSays;
        public static float RefusedAt = -9f;  // a refused click (the HUD nudges its label)
        public static string RefusedWhy = "";
        // M1 v2 (PC1 shot: a refused click showed no line 1 s later): a refusal is its own message with its own clock. The HUD shows
        // RefusalLine at the cursor in the build view (over the hover status), or centre screen when no cursor label is drawn, for
        // build_refused_show_s (at least 2 s). OnRefused fires with the line (tests, telemetry).
        public static int RefusedN;
        public static event System.Action<string> OnRefused;
        public static float RefusedShowS => Mathf.Max(2f, Knobs.Get("build_refused_show_s", 2.5f));
        public static void Refuse(string why)
        {
            float now = Time.unscaledTime;
            if (now - RefusedAt <= 0.2f && RefusedAt <= now) return; // one per click, not per belt tile dragged
            RefusedAt = now; RefusedWhy = why ?? ""; RefusedN++;
            if (Application.isPlaying) Sfx.BuildError();
            OnRefused?.Invoke(RefusalLine(now));
        }
        public static string RefusalLine(float now) => now - RefusedAt >= 0f && now - RefusedAt < RefusedShowS ? (RefusedWhy != "" ? RefusedWhy : ColdSays) : null;
        public static bool FirstColdHint;     // the "light the engine" prompt was shown this world (once)
        // notCross: the tile of the belt just laid in this drag (it must not turn into a crossing under the cursor)
        public const string StandingHere = "You are standing here";
        public static string Check(BKind k, Vector2Int origin, Deposit dep, Vector3 from, int dir, Vector2Int? notCross)
        {
            if (k == BKind.Belt && Ring1Belt.On) { if (!Ring1Belt.CanLay(Engineer.I, 0)) return Ring1Belt.NoPay(Engineer.I, 0); } // R7: no belt in stock = pay ore per tile
            else if (GameState.Stock[(int)k] + Inv1.OnSledge(k, from) <= 0) return Tech.Unlocked[(int)k] ? $"No {GameState.BNames[(int)k].Replace(" x2", "")} left: craft more (TAB)" : Tech.LockedText(k);
            int sz = SizeOf(k);
            if (!Tune.InReach(from, origin, k == BKind.Splitter ? new Vector2Int(2, 1) : new Vector2Int(sz, sz))) return Tune.TooFar; // PF-3: the one reach
            if (!ColdRule.On) // PLAY3-3: under ring1_place_cold anything goes down anywhere (machines run only in heat)
            {
                if (BuildCircle.Why(k, origin, sz, notCross ?? Cmds.LastBeltTile(0)) is string outside) return outside; // R13: only inside a build circle (a belt may go on from its end)
                if (FieldRule.Why(k, origin, sz) is string home) return home; // PLAY-2 item 3: in a mast's circle only drills and belts
            }
            {
                float mh = Layout.MapHalf - SizeOf(k);
                if (Mathf.Abs(origin.x) > mh || Mathf.Abs(origin.y) > mh) return "Past the edge of the ground";
                if (Start1.BunkCovers(origin, sz)) return "Tile is taken"; // SET-1: the bunk lies there
                if (k != BKind.Belt && Engineer.I && !Engineer.I.Dead) // PF-7 item 2: not on the Engineer's own tile (belts may run under him, as in Factorio)
                {
                    var me = Grid.ToTile(Engineer.I.transform.position) - origin;
                    if (k == BKind.Splitter ? me == Vector2Int.zero || me == Grid.Dirs[(dir + 1) % 4] : me.x >= 0 && me.y >= 0 && me.x < sz && me.y < sz) return StandingHere;
                }
                if (k == BKind.Drill || k == BKind.BigDrill) // M1 v2 C1-2: the burner drill, 2 x 2, at least one ore tile under it; any other building may stand on ore
                {
                    for (int x = 0; x < sz; x++) for (int y = 0; y < sz; y++) if (!Grid.Free(origin + new Vector2Int(x, y))) return "Tile is taken"; // PF-6: the heat drill is 3 x 3
                    return BurnerDrill.OreUnder(origin, SizeOf(k)) ? null : "Drills go on ore: no ore under it";
                }
            }
            if (k == BKind.Turret) // turret placing: all 2x2 tiles free, in a build zone and in the heat
            {
                if (!ColdRule.On && Turret1.PlaceWhy(origin) is string turHome) return turHome; // TUR-1: home build circle only (ring1_turret_on)
                for (int x = 0; x < Turret.Size; x++)
                    for (int y = 0; y < Turret.Size; y++)
                    {
                        var t = origin + new Vector2Int(x, y);
                        if (!Grid.Free(t)) return "The turret needs 2x2 free tiles";
                    }
                return null;
            }
            if (sz >= 2) // PF-4 item 13: the stone smelter needs all four tiles free; PF-6: the Fitter and Lab all nine
            {
                for (int x = 0; x < sz; x++) for (int y = 0; y < sz; y++) if (!Grid.Free(origin + new Vector2Int(x, y))) return "Tile is taken";
                return null;
            }
            if (k == BKind.Tap) return !Heat.IsTapPlace(origin) ? Heat.OffPlace : Grid.Free(origin) ? null : "Tile is taken"; // C1-4: only on a Tap place
            if (k == BKind.Splitter) // PF-4 item 11: onto belts of its own facing (it replaces them), else 2 free tiles as before
                return !Splitter.TileOk(origin, dir) ? "Tile is taken" : !Splitter.TileOk(origin + Grid.Dirs[(dir + 1) % 4], dir) ? "Splitter needs 2 free tiles" : null;
            if (!Grid.Free(origin)) return "Tile is taken";
            if (k == BKind.Rack && !Zone.NearEngine(origin)) return "Racks go next to the engine (within 2 tiles)";
            return null;
        }

        // Raid addendum B: rebuild a ruin (the sim checks stock and place, see Cmds.Rebuild; a refusal flashes in OnCmd).
        public void Rebuild(Ruin r) { if (r != null) Send(CmdKind.Rebuild, r.origin); }

        // A local check first, for the deny sound on a cold tile (once per click, not per belt tile dragged); then the sim decides.
        void TryPlace(Vector2Int t, Vector3 from)
        {
            if (Pocket.HasValue) // PLAY-2 item 2: a field burner / mast from the pockets
            {
                var pw = SetDown.Check(Pocket.Value, t, from, Engineer.I);
                if (pw != null) { if (In.LeftDown) Refuse(pw); return; }
                Cmds.Send(new Cmd { kind = CmdKind.SetDown, tile = t, a = (int)Pocket.Value });
                return;
            }
            var dep = Grid.DepositAt(t);
            bool drill = sel == BKind.Drill || sel == BKind.BigDrill;
            var origin = drill && dep ? dep.origin : t;
            // PF-6 item 8: onto one of the same kind with another facing: it turns (a belt keeps its items)
            if (sel == BKind.Belt && Grid.At(origin) is BeltTile ob && !ob.wrecked && ob.origin == origin) // PF-6 review: an old belt joins the dragged line
            {
                if (ob.dir != dir) Send(CmdKind.Rotate, origin, dir);
                lastBelt = origin; lastBeltDir = dir; lastOld = true; return;
            }
            if (Turns(origin)) { Send(CmdKind.Rotate, origin, dir); lastBelt = null; return; }
            var why = Check(sel, origin, dep, from, dir, lastBelt);
            if (why != null)
            {
                if (In.LeftDown) Refuse(why); // M1 v2 C1-1: every refused click is loud, with its one line
                return;
            }
            if (sel == BKind.Belt && Ring1Belt.On && dragLaid >= dragBudget) { Refuse(Ring1Belt.NoPay(Engineer.I, 0)); return; } // R7: a tile you cannot pay for is not laid
            Send(CmdKind.Place, t, dir, bk: sel);
            if (sel == BKind.Belt) dragLaid++;
            if (sel == BKind.Belt) { lastBelt = origin; lastBeltDir = dir; lastOld = false; } else lastBelt = null;
        }

        bool Turns(Vector2Int origin) { var ex = Grid.At(origin); return ex != null && !ex.wrecked && ex.kind == sel && ex.origin == origin && HasFacing(sel) && ex.CanRotate && ex.dir != dir; }

        // Where the combo arm / stoking rack may go: free tiles around the engine glow while one is selected.
        readonly System.Collections.Generic.List<(Vector2Int t, GameObject g)> slots = new System.Collections.Generic.List<(Vector2Int, GameObject)>();
        void ShowSlots(BKind? k)
        {
            if (slots.Count == 0 && k != null)
            {
                var m = Prim.Emissive(new Color(0.2f, 0.6f, 0.3f));
                m.SetColor("_EmissionColor", new Color(0.3f, 1f, 0.45f) * 0.6f);
                for (int x = -EngineCore.R - 2; x <= EngineCore.R + 2; x++)
                    for (int y = -EngineCore.R - 2; y <= EngineCore.R + 2; y++)
                    {
                        var t = new Vector2Int(x, y);
                        if (!Zone.NearEngine(t)) continue;
                        var g = Prim.Box("Slot", null, new Vector3(0.7f, 0.04f, 0.7f), Grid.ToWorld(t) + Vector3.up * 0.03f, Color.white, false);
                        g.GetComponent<Renderer>().sharedMaterial = m;
                        slots.Add((t, g));
                    }
            }
            foreach (var (t, g) in slots)
                g.SetActive(k != null && Grid.Free(t) && (k == BKind.Rack || Zone.ArmSlot(t)));
        }

        // Pick a building back up (the sim does it, see Cmds.Remove). Held right-click sends one per tile, not one per frame.
        void Remove(Vector2Int t) { if (Grid.At(t) != null && !Cmds.IsPending(CmdKind.Remove, t)) Send(CmdKind.Remove, t); }

        // PF-2: right mouse held on a building picks it up after remove_hold_s, with a bar on the prompt band (both views;
        // third person calls this from Engineer with the building under the crosshair). Moving to another building restarts it.
        Vector2Int remAt; float remT; int remFrame = -9;
        public static string RemoveName;
        public static float RemoveProg => I && I.remFrame >= Time.frameCount - 1 ? (I.remNeed <= 0f ? 1f : Mathf.Clamp01(I.remT / I.remNeed)) : 0f;
        static float RemoveHold => Mathf.Max(0.01f, Knobs.Get("remove_hold_s", 0.3f));
        // PF-6 item 7: while right mouse stays down, the first belt goes after pickup_belt_s (0.1) and every next belt at once; any
        // other building: the first after remove_hold_s (0.3), the next ones after remove_next_s (0.15)
        int remStreak; int remPress = -9;
        public static float HoldFor(BKind k, int streak) => k == BKind.Belt ? (streak > 0 ? 0f : Knobs.Get("pickup_belt_s", 0.1f))
            : streak > 0 ? Mathf.Max(0.01f, Knobs.Get("remove_next_s", 0.15f)) : RemoveHold;
        float remNeed = 0.3f;
        public void HoldRemove(Vector2Int t)
        {
            if (remPress != pressFrame) { remPress = pressFrame; remStreak = 0; } // a new press starts a new streak
            var b = Grid.At(t);
            if (b == null || b is EngineDock) { remFrame = -9; return; }
            if (remFrame < Time.frameCount - 1 || b.origin != remAt) { remAt = b.origin; remT = 0f; }
            remFrame = Time.frameCount; remT += Time.deltaTime;
            remNeed = HoldFor(b.kind, remStreak);
            RemoveName = GameState.BNames[(int)b.kind].Replace(" x2", "").ToLower();
            if (remT >= remNeed) { if (!Cmds.IsPending(CmdKind.Remove, t)) { Remove(t); remStreak++; } remT = 0f; }
        }

        void ShowGhost(Vector2Int origin, bool ok, bool cold = false)
        {
            ghost.gameObject.SetActive(true);
            GhostKind = sel; GhostOrigin = origin;
            int size = SizeOf(sel);
            var off = new Vector3((size - 1) * 0.5f, 0.02f, (size - 1) * 0.5f);
            var scale = new Vector3(size, 1, size);
            if (sel == BKind.Splitter)
            {
                var r = Grid.Dirs[(dir + 1) % 4];
                off = new Vector3(r.x, 0, r.y) * 0.5f + Vector3.up * 0.02f;
                scale = new Vector3(2, 1, 1);
            }
            ghost.position = Grid.ToWorld(origin) + off;
            ghost.rotation = Grid.Rot(dir);
            ghost.localScale = scale;
            // PF-3: every building with a facing shows its arrow; a 2 x 2's arrow and a plate sit on its out tile (front-left). PF-4: any 2 x 2
            bool drill = SizeOf(sel) >= 2 && HasFacing(sel); int dsz = SizeOf(sel);
            arrow.gameObject.SetActive(HasFacing(sel));
            arrow.localPosition = drill ? new Vector3(dsz == 3 ? 0f : -0.25f, 0.175f, dsz == 3 ? 0.4f : 0.55f) : new Vector3(0f, 0.175f, 0.4f); // Prim.Box lifts by half its height
            arrow.localScale = drill ? new Vector3(0.125f, 0.35f, 0.2f * 2f / dsz) : new Vector3(0.25f, 0.35f, 0.25f);
            outPlate.gameObject.SetActive(drill);
            foreach (var rnd in ghost.GetComponentsInChildren<Renderer>()) rnd.sharedMaterial = ok ? okMat : cold ? coldMat : badMat;
        }
    }
}
