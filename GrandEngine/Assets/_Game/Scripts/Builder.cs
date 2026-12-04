using UnityEngine;

namespace GrandEngine
{
    // Factorio-style building. B toggles build mode; 1-7 picks belt / splitter / smelter / forge / drill / big drill / assembler.
    // R rotates (the cursor in build mode, the building under the mouse otherwise).
    // Left-drag lays belts (they turn to follow the drag); right-click picks a building up, with any ore in it.
    // Outside build mode, left-click a splitter to set its filter.
    // Rebuild co-op days +1/+2: the Builder only checks (ghost colour, deny sound) and sends commands (Cmds); the sim places,
    // removes and turns buildings at the start of its next step. Check and CanCross are static so the sim re-checks every command.
    public class Builder : MonoBehaviour
    {
        public static Builder I;
        public bool on;
        public BKind sel = BKind.Belt;
        public int dir;
        public string Status = "";
        Transform ghost, arrow, box;
        Material okMat, badMat, coldMat;
        Vector2Int? last;
        Vector2Int? lastBelt;  // the tile of the belt this drag last sent a place for
        int lastBeltDir;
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
            b.coldMat = HatchMat(); // UI spec 10A (Locked, director): past the frost line the ghost is dim steel grey with hatching, never red or cold blue
            RefusedAt = -9f; FirstColdHint = false;
            Cmds.OnResult += b.OnCmd;
            b.ghost = new GameObject("Ghost").transform;
            b.box = Prim.Box("GhostBox", b.ghost, new Vector3(0.95f, 0.3f, 0.95f), Vector3.zero, Color.white, false).transform;
            b.arrow = Prim.Box("GhostArrow", b.ghost, new Vector3(0.25f, 0.35f, 0.25f), new Vector3(0, 0, 0.4f), Color.white, false).transform;
            b.ghost.gameObject.SetActive(false);
            return b;
        }

        static readonly K[] Hot = { K.N1, K.N2, K.N3, K.N4, K.N5, K.N6, K.N7, K.N8, K.N9, K.N0 };
        // Belt drag: the line locks to the row (or column) it starts on; it only turns when the mouse
        // moves 2+ tiles off that line, so a fast sloppy drag never spills onto the next row.
        Vector2Int anchor;
        int axis = -1; // -1 not decided, 0 along x, 1 along y
        bool escWin; // a window or the tree was open last frame (Esc closes that first)

        static int SizeOf(BKind k) => k == BKind.Drill ? 2 : k == BKind.BigDrill ? 3 : 1;

        void Update()
        {
            var eng = Engineer.I;
            Ruin.Hover = null;
            bool blocked = (Shift.I && Shift.I.Modal) || Hud.Typing;
            // third person part 2: B is the view toggle now (IsoCamera.SetMode); 1-0 pick a building here
            // v6.4: 1-0 follow the quickbar (set it from the inventory, TAB)
            // home Q3 (2026-12-04): 1-0 in Third jump to Build with that ghost (SetMode first: it turns the ghost off)
            int hot = -1;
            if (!blocked && !Hud.WindowOpen && Engineer.I) for (int i = 0; i < Hot.Length; i++) if (In.Down(Hot[i]) && Quick.Slot[i] >= 0 && Quick.InM1((BKind)Quick.Slot[i])) hot = i;
            if (hot >= 0 && IsoCamera.Third) IsoCamera.SetMode(ViewMode.Build);
            if (IsoCamera.Third) { on = false; ghost.gameObject.SetActive(false); ShowSlots(null); escWin = false; return; } // v8: no building in Fight mode (third person part 1: building only in the Build view)
            if (blocked) { ghost.gameObject.SetActive(false); return; }
            if (hot >= 0) { sel = (BKind)Quick.Slot[hot]; on = true; }
            // home Q4: Esc clears the ghost and stays in Build (right-click is taken: it removes buildings). Esc first
            // closes an open window or the tree, so only when none was open last frame.
            if (on && In.Down(K.Esc) && !escWin && !Hud.WindowOpen) on = false;
            escWin = Hud.WindowOpen;

            bool overUi = Hud.OverUI(In.Mouse);
            bool hasGround = In.MouseGround(out var mp);
            var tile = Grid.ToTile(mp);
            var hover = hasGround ? Grid.At(tile) : null;

            if (!on)
            {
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
                    if (In.LeftDown) { if (hover is Splitter) Send(CmdKind.Click, tile, id: hover.id); else if (hover is Assembler) hover.Click(); else if (Hud.Openable(hover)) Hud.OpenWindow(hover); }
                    if (In.Down(K.Rotate)) Send(CmdKind.Rotate, tile, -1);
                    if (In.RightHeld) Remove(tile);
                }
                return;
            }
            if (In.Down(K.Rotate)) dir = (dir + 1) % 4;
            ShowSlots(sel == BKind.Arm || sel == BKind.Rack ? sel : (BKind?)null);
            if (!hasGround || overUi || eng == null || eng.Dead) { ghost.gameObject.SetActive(false); return; }

            // Drills snap onto a whole vein
            var dep = Grid.DepositAt(tile);
            bool drill = sel == BKind.Drill || sel == BKind.BigDrill;
            var origin = drill && dep ? dep.origin : tile;
            string why = Check(sel, origin, dep, eng.transform.position, dir, lastBelt);
            Status = why ?? "";
            ShowGhost(origin, why == null, IsCold(why));

            if (In.RightHeld) { Remove(tile); last = null; return; }
            // v7.2: clicking a chest, drill, inserter or the engine opens its window, even in build mode
            if (In.LeftDown && last == null && Hud.Openable(Grid.At(tile)) && !(drill && dep)) { Hud.OpenWindow(Grid.At(tile)); return; }

            if (In.LeftHeld)
            {
                if (sel == BKind.Belt)
                {
                    if (last == null) { TryPlace(tile, eng.transform.position); last = tile; anchor = tile; axis = -1; }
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
                                dir = nd;
                                if (lastBelt == last.Value) { lastBeltDir = nd; Send(CmdKind.Rotate, last.Value, nd, b: 1); } // turns it only if it was laid
                                last = last.Value + step;
                                TryPlace(last.Value, eng.transform.position);
                            }
                        }
                    }
                }
                else if (In.LeftDown) TryPlace(origin, eng.transform.position);
            }
            else { last = null; lastBelt = null; }
        }

        // The sim's answer to this player's commands (a refused rebuild says why).
        void OnCmd(Cmd c, CmdResult r)
        {
            if (this == null || r.Ok || c.player != 0) return;
            if (c.kind == CmdKind.Rebuild) EngineCore.I?.Flash?.Invoke(r.why, new Color(0.7f, 0.7f, 0.7f));
        }
        void OnDestroy() { Cmds.OnResult -= OnCmd; }

        // Radial heat (Locked: the build area is the heat area): every building needs heat to be placed, except a wall on the Gasket
        // footing or port sill (so sealing is never gated). A drill is judged at its vein's centre, the rest at the origin tile.
        // ui-too-cold (UI Designer 05e2185, GM words): what to do, picked by the first fire
        public const string ColdFirstSays = "Too cold. Light the engine first", ColdHereSays = "Too cold here. Build in the heat";
        public static string ColdSays => EngineCore.I && EngineCore.I.EverLit ? ColdHereSays : ColdFirstSays;
        public static bool IsCold(string why) => why == ColdFirstSays || why == ColdHereSays;
        public static float RefusedAt = -9f;  // a refused click on a cold tile (the HUD nudges its label)
        public static bool FirstColdHint;     // the "light the engine" prompt was shown this world (once)
        public static bool TooCold(BKind k, Vector2Int origin, Deposit dep)
        {
            if (Power.Shape != 2) return false;
            if (k == BKind.Wall && Gasket.KindAt(origin) != 0) return false;
            return !Power.Covers(dep != null ? dep.Centre : Grid.ToWorld(origin));
        }
        // notCross: the tile of the belt just laid in this drag (it must not turn into a crossing under the cursor)
        public static string Check(BKind k, Vector2Int origin, Deposit dep, Vector3 from, int dir, Vector2Int? notCross)
        {
            if (GameState.Stock[(int)k] <= 0) return Tech.Unlocked[(int)k] ? $"No {GameState.BNames[(int)k].Replace(" x10", "")} left: craft more (TAB)" : $"Locked: research \"{Tech.UnlockedBy(k)}\" (T)";
            var c = Grid.ToWorld(origin) - from; c.y = 0;
            if (c.magnitude > Tune.Reach) return "Too far: walk closer";
            if (k == BKind.Drill || k == BKind.BigDrill)
            {
                if (dep == null) return "Drills go on an ore vein";
                if (dep.drill != null) return "This vein already has a drill";
                if (dep.Frozen) return "Frozen: this face is still sealed";
                if (TooCold(k, origin, dep)) return ColdSays;
                if (k == BKind.Drill && dep.Big) return $"Big vein: needs the big drill ({Quick.KeyFor(BKind.BigDrill)})";
                if (k == BKind.BigDrill && !dep.Big) return $"Small vein: use the drill ({Quick.KeyFor(BKind.Drill)})";
                return null;
            }
            var zone = Layout.ZoneSays(k, origin) ?? Gasket.BuildSays(k, origin); if (zone != null) return zone; // Z2 aprons + low bay; the Gasket footing / sill
            if (TooCold(k, origin, null)) return ColdSays;
            if (k == BKind.Belt && CanCross(origin, dir, notCross)) return null;
            if (!Grid.Free(origin)) return "Tile is taken";
            if (k == BKind.Rack && !Zone.NearEngine(origin)) return "Racks go next to the engine (within 2 tiles)";
            if (k == BKind.Arm && !Zone.ArmSlot(origin)) return "The combo arm goes right against an engine side";
            if (k == BKind.Splitter && !Grid.Free(origin + Grid.Dirs[(dir + 1) % 4])) return "Splitter needs 2 free tiles";
            return null;
        }

        // Raid addendum B: rebuild a ruin (the sim checks stock and place, see Cmds.Rebuild; a refusal flashes in OnCmd).
        public void Rebuild(Ruin r) { if (r != null) Send(CmdKind.Rebuild, r.origin); }

        // A local check first, for the deny sound on a cold tile (once per click, not per belt tile dragged); then the sim decides.
        void TryPlace(Vector2Int t, Vector3 from)
        {
            var dep = Grid.DepositAt(t);
            bool drill = sel == BKind.Drill || sel == BKind.BigDrill;
            var origin = drill && dep ? dep.origin : t;
            var why = Check(sel, origin, dep, from, dir, lastBelt);
            if (why != null)
            {
                if (IsCold(why) && In.LeftDown && Time.unscaledTime - RefusedAt > 0.2f) { RefusedAt = Time.unscaledTime; Sfx.Deny(); }
                return;
            }
            Send(CmdKind.Place, t, dir, bk: sel);
            if (sel == BKind.Belt && !CanCross(origin, dir, lastBelt)) { lastBelt = origin; lastBeltDir = dir; } else lastBelt = null;
        }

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

        // A straight belt running across the drag direction can become a crossing (not the belt this drag just laid).
        public static bool CanCross(Vector2Int t, int dir, Vector2Int? notCross) =>
            Grid.At(t) is BeltTile b && !b.wrecked && b.dir % 2 != dir % 2 && b.CornerSide < 0 && b.origin != notCross;

        // Pick a building back up (the sim does it, see Cmds.Remove). Held right-click sends one per tile, not one per frame.
        void Remove(Vector2Int t) { if (Grid.At(t) != null && !Cmds.IsPending(CmdKind.Remove, t)) Send(CmdKind.Remove, t); }

        // steel_hi #8E9199 at ~33% alpha, 45 deg stripes 6 on / 8 off in steel_lo #4C4F57 (a 14 px repeat), unlit-looking (no emission).
        // The 4 px dashed outline is a screen-space line; the 3D ghost has none (listed in the HUD gap check).
        static Material HatchMat()
        {
            var tex = new Texture2D(14, 14, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point, name = "GhostHatch" };
            Color fill = new Color(0x8E / 255f, 0x91 / 255f, 0x99 / 255f, 0.33f), stripe = new Color(0x4C / 255f, 0x4F / 255f, 0x57 / 255f, 0.6f);
            for (int x = 0; x < 14; x++) for (int y = 0; y < 14; y++) tex.SetPixel(x, y, (x + y) % 14 < 6 ? stripe : fill);
            tex.Apply();
            var m = new Material(Prim.Lit) { color = Color.white, mainTexture = tex };
            m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", new Vector2(4f, 4f)); m.mainTextureScale = new Vector2(4f, 4f);
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetFloat("_ZWrite", 0f); m.SetFloat("_Smoothness", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetOverrideTag("RenderType", "Transparent"); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000;
            return m;
        }

        void ShowGhost(Vector2Int origin, bool ok, bool cold = false)
        {
            ghost.gameObject.SetActive(true);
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
            arrow.gameObject.SetActive(SizeOf(sel) == 1);
            foreach (var rnd in ghost.GetComponentsInChildren<Renderer>()) rnd.sharedMaterial = ok ? okMat : cold ? coldMat : badMat;
        }
    }
}
