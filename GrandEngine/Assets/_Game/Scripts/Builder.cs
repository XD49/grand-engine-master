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
            b.coldMat = Prim.Emissive(new Color(0.61f, 0.78f, 0.94f)); // cold blue #9CC8F0: a cold refusal reads "cold", not "danger"
            b.coldMat.SetColor("_EmissionColor", new Color(0.61f, 0.78f, 0.94f) * 0.6f);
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

        static int SizeOf(BKind k) => k == BKind.Drill || k == BKind.Turret ? 2 : k == BKind.BigDrill ? 3 : 1;

        void Update()
        {
            var eng = Engineer.I;
            Ruin.Hover = null;
            previewOn = false; // C1-4: set again below while a Shaft's ghost shows
            // C4 P2: a row-1 slot holding an item (ore, a part, clips, the gun) puts it in hand in any view
            if (!Hud.WindowOpen && !(In.ShiftHeld && !IsoCamera.Third) && !Hud.Typing)
                for (int i = 0; i < Hot.Length; i++) if (In.Down(Hot[i]) && Quick.Ok(Quick.Slot[i]) && !Item.IsBuilding(Quick.Slot[i])) Quick.Hold(Quick.Slot[i]);
            if (IsoCamera.Third) { on = false; ghost.gameObject.SetActive(false); ShowSlots(null); return; } // v8: no building in Fight mode (third person part 1: building only in the Build view)
            if ((Shift.I && Shift.I.Modal) || Hud.Typing) { ghost.gameObject.SetActive(false); return; }
            // third person part 2: B is the view toggle now (IsoCamera.SetMode); 1-0 pick a building here
            // v6.4: 1-0 follow the quickbar (set it from the inventory, TAB)
            // C4 P1: Shift + 1-0 pick from row 2 (iso only, and this is the iso view)
            if (!Hud.WindowOpen)
            {
                bool row2 = In.ShiftHeld;
                for (int i = 0; i < Hot.Length; i++)
                {
                    if (!In.Down(Hot[i])) continue;
                    if (row2) { if (Quick.Pick2(i)) { sel = (BKind)Quick.Row2[i]; on = true; Quick.Held2 = i; } }
                    else if (Quick.Ok(Quick.Slot[i]) && Item.IsBuilding(Quick.Slot[i])) { sel = (BKind)Quick.Slot[i]; on = true; Quick.Held2 = -1; }
                }
            }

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
                    if (In.LeftDown && !(hover is EngineDock && Engineer.TrayItem(Quick.HeldItem))) { if (hover is Splitter) Send(CmdKind.Click, tile, id: hover.id); else if (hover is Assembler) hover.Click(); else if (Hud.Openable(hover)) Hud.OpenWindow(hover); } // C4 P3: held ore + click = the tray insert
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
            var origin = drill && dep ? dep.origin : sel == BKind.Turret || drill && OrePatches.On ? Grid.ToTile(mp - new Vector3(0.5f, 0, 0.5f)) : tile; // a 2x2 turret / burner drill centres on the cursor
            string why = Check(sel, origin, dep, eng.transform.position, dir, lastBelt);
            Status = why ?? "";
            ShowGhost(origin, why == null, IsCold(why));
            previewOn = sel == BKind.Shaft; previewAt = origin;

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
            if (this == null) return;
            if (r.Ok) { if (c.kind == CmdKind.Place) Sfx.Place(); return; } // recode part 2: the sim no longer plays the place sound; every player hears it here
            if (c.player != 0) return;
            if (c.kind == CmdKind.Rebuild) EngineCore.I?.Flash?.Invoke(r.why, new Color(0.7f, 0.7f, 0.7f));
            if (c.kind == CmdKind.Place) Refuse(r.why); // M1 v2 C1-1: a refusal the sim makes later (the world changed since the click) is loud too, with its line
        }
        void OnDestroy() { Cmds.OnResult -= OnCmd; }

        // ---- M1 v2 C1-4: the Tap places (grey plates on the Engine's first side, lit while a Tap is held) and a held Ground
        // Shaft's 5 x 5 area and its links (to Shafts and Taps within reach, and to the Engine's ring when it sits in it) ----
        bool previewOn; Vector2Int previewAt;
        readonly System.Collections.Generic.List<(Vector2Int t, GameObject g)> tapMarks = new System.Collections.Generic.List<(Vector2Int, GameObject)>();
        GameObject area; readonly System.Collections.Generic.List<Transform> links = new System.Collections.Generic.List<Transform>();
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
            bool holdTap = on && sel == BKind.Tap && !IsoCamera.Third;
            foreach (var (t, g) in tapMarks)
            {
                bool show = heat && Grid.At(t) == null;
                if (g.activeSelf != show) g.SetActive(show);
                if (show) { var r = g.GetComponent<Renderer>(); var m = holdTap ? markLit : markMat; if (r.sharedMaterial != m) r.sharedMaterial = m; }
            }
            bool pv = heat && previewOn && on && !IsoCamera.Third;
            if (area == null) { area = Prim.Box("ShaftArea", null, Vector3.one, Vector3.zero, Color.white, false); area.GetComponent<Renderer>().sharedMaterial = linkMat; }
            if (area.activeSelf != pv) area.SetActive(pv);
            int n = 0;
            if (pv)
            {
                int a = Heat.AreaHalf * 2 + 1;
                area.transform.position = Grid.ToWorld(previewAt) + Vector3.up * 0.01f;
                area.transform.localScale = new Vector3(a, 0.02f, a);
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
        public static string ColdSays => EngineCore.I && EngineCore.I.EverLit ? ColdHereSays : ColdFirstSays;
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
        public static bool TooCold(BKind k, Vector2Int origin, Deposit dep)
        {
            if (Power.Shape != 2 || !EngineCore.SmelterOn) return false; // M1 v2 C1-1: the ring rule is off with the Engine loop
            if (k == BKind.Wall && Gasket.KindAt(origin) != 0) return false;
            return !Power.Covers(dep != null ? dep.Centre : Grid.ToWorld(origin));
        }
        // notCross: the tile of the belt just laid in this drag (it must not turn into a crossing under the cursor)
        public static string Check(BKind k, Vector2Int origin, Deposit dep, Vector3 from, int dir, Vector2Int? notCross)
        {
            if (GameState.Stock[(int)k] <= 0) return Tech.Unlocked[(int)k] ? $"No {GameState.BNames[(int)k].Replace(" x2", "")} left: craft more (TAB)" : Tech.LockedText(k);
            var c = Grid.ToWorld(origin) - from; c.y = 0;
            if (c.magnitude > Tune.Reach) return "Too far: walk closer";
            if (OrePatches.On)
            {
                float mh = Layout.MapHalf - SizeOf(k);
                if (Mathf.Abs(origin.x) > mh || Mathf.Abs(origin.y) > mh) return "Past the edge of the ground";
                if (k == BKind.BigDrill) return "No big drills on ore patches";
                if (k == BKind.Drill) // M1 v2 C1-2: the burner drill, 2 x 2, at least one ore tile under it; any other building may stand on ore
                {
                    for (int x = 0; x < 2; x++) for (int y = 0; y < 2; y++) if (!Grid.Free(origin + new Vector2Int(x, y))) return "Tile is taken";
                    return BurnerDrill.OreUnder(origin) ? null : "Drills go on ore: no ore under it";
                }
            }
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
            if (k == BKind.Turret) // turret placing: all 2x2 tiles free, in a build zone and in the heat
            {
                for (int x = 0; x < Turret.Size; x++)
                    for (int y = 0; y < Turret.Size; y++)
                    {
                        var t = origin + new Vector2Int(x, y);
                        var z = Layout.ZoneSays(k, t) ?? Gasket.BuildSays(k, t); if (z != null) return z;
                        if (TooCold(k, t, null)) return ColdSays;
                        if (!Grid.Free(t)) return "The turret needs 2x2 free tiles";
                    }
                return null;
            }
            if (k == BKind.Tap) return !Heat.IsTapPlace(origin) ? Heat.OffPlace : Grid.Free(origin) ? null : "Tile is taken"; // C1-4: only on a Tap place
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
                if (In.LeftDown) Refuse(why); // M1 v2 C1-1: every refused click is loud, with its one line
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
        // Lead call 12-07: no crossing while the patches are on (Factorio has none; the underground belt does that job). The
        // code stays until job DEL-1.
        public static bool CanCross(Vector2Int t, int dir, Vector2Int? notCross) =>
            !OrePatches.On && Grid.At(t) is BeltTile b && !(b is UndergroundBelt) && !b.wrecked && b.dir % 2 != dir % 2 && b.CornerSide < 0 && b.origin != notCross;

        // Pick a building back up (the sim does it, see Cmds.Remove). Held right-click sends one per tile, not one per frame.
        void Remove(Vector2Int t) { if (Grid.At(t) != null && !Cmds.IsPending(CmdKind.Remove, t)) Send(CmdKind.Remove, t); }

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
