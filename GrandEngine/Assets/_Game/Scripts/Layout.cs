using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Engine layout test bed (step 2b, reports/engine-brief/Systems - Engine layout options.md).
    // Every option is a setting so the director picks by playing:
    //   engine_scale 1.5   the engine footprint (R = 15 x scale, 47 x 47 tiles at 1.5); 1 = the relic as it was
    //   mouth_layout 1-3   M1 centre bay / M2 spread / M3 corners in, centre out (rows in Resources/Data/mouths.csv); 0 = whole sides
    //   ore_layout 1-4     O1 close / O2 a bit further / O3 one starter close, the rest far; 4 = L2 Three Rings (LOCKED
    //                      ld-map-rings, reports/Level Designer - Ore rings and map size.md); 0 = today's map
    // F11 cycles the ore layout (a fresh world). The mouths are ON HOLD (Lead, board round 8): mouth_layout 0 until Systems'
    // revision; the port code stays data-driven (mouths.csv rows: count, offset, role per layout). The ring knobs (ore_ring0_min_m ...) are
    // filled by the preset; a row in knobs.csv overrides that one value.
    public static class Layout
    {
        public static int MouthOverride = -1, OreOverride = -1, TrayOverride = -1; // set by the keys; survive the knob reload of a new world
        // Z2 twin basins (Locked sys-engine-trays-sym, Systems' build sheet in reports/engine-brief/Systems - Engine trays.md).
        // tray_layout 2 = Z2 (rows in Resources/Data/trays.csv), 0 = off (mouth_layout / whole sides). F10 toggles it (a fresh world).
        public static int TrayLayout => TrayOverride >= 0 ? TrayOverride : (Knobs.GetI("tray_layout", 2) == 2 ? 2 : 0);
        public static bool TraysOn => TrayLayout == 2;
        public static float Scale => Mathf.Max(1f, Knobs.Get("engine_scale", 1.5f));
        public static int Mouths => MouthOverride >= 0 ? MouthOverride : Mathf.Clamp(Knobs.GetI("mouth_layout", 0), 0, 3);
        public static int OreSet => OreOverride >= 0 ? OreOverride : Mathf.Clamp(Knobs.GetI("ore_layout", 4), 0, 4);
        public static bool MouthsOn => Mouths > 0 || TraysOn;
        public static bool OreOn => OreSet > 0;
        public static bool Outline => Scale > 1.01f;
        public static string Name => (TraysOn ? "Z2 trays" : MouthsOn ? "M" + Mouths : "whole sides") + " + " + (OreSet == 4 ? "L2 Three Rings" : OreOn ? "O" + OreSet : "today's veins") + $"  (engine x{Scale:0.0#})";

        // ---------------- mouths ----------------
        public enum Role { Fuel, Ore, Any, Out }
        public struct Mouth { public int offset; public Role role; public string opens, tray; public bool open => string.IsNullOrEmpty(opens) || Upgrades.Contains(opens); }
        // a tray as drawn (Z2): id, role (split/out), first offset along the face, width along, depth out, the upgrade that opens it
        public struct Tray { public string id, role, opens, sort; public int offset, width, depth; public bool open => string.IsNullOrEmpty(opens) || Upgrades.Contains(opens); }
        public static readonly List<Tray> Trays = new List<Tray>();
        // upgrades that open trays (side_out). Cleared with each new world; tray_side_out 1 opens side_out from the start (a test switch)
        public static readonly HashSet<string> Upgrades = new HashSet<string>();
        public static void Upgrade(string id) { if (Upgrades.Add(id)) Telemetry.Log("tray_upgrade", "id", id); }
        public static void BeginWorld() { Upgrades.Clear(); if (Knobs.GetI("tray_side_out", 0) == 1) Upgrades.Add("side_out"); if (Knobs.GetI("shelf_sort", 0) == 1) Upgrades.Add("shelf_sort"); }
        static List<Mouth> mouths; static int mouthsFor = -1;
        public static List<Mouth> List
        {
            get
            {
                int key = TraysOn ? 100 : Mouths;
                if (mouths != null && mouthsFor == key) return mouths;
                mouths = new List<Mouth>(); mouthsFor = key; Trays.Clear();
                if (TraysOn) { LoadTrays(); return mouths; }
                var ta = Resources.Load<TextAsset>("Data/mouths");
                if (ta == null) return mouths;
                var rows = Pacing.Csv(ta.text);
                for (int i = 1; i < rows.Count; i++)
                {
                    var r = rows[i];
                    if (r.Length < 3 || r[0].Trim() != "M" + Mouths || !int.TryParse(r[1].Trim(), out int off)) continue;
                    var role = r[2].Trim() == "fuel" ? Role.Fuel : r[2].Trim() == "ore" ? Role.Ore : r[2].Trim() == "out" ? Role.Out : Role.Any;
                    string opens = r.Length < 4 || r[3].Trim() == "0" ? "" : r[3].Trim();
                    mouths.Add(new Mouth { offset = off, role = role, opens = opens });
                }
                return mouths;
            }
        }

        // Z2: each tray becomes one mouth per tile along the face, so belts, inserters, hand feeding and the bot work as with mouths.
        // split: the column nearer the face centre is fuel, the other is ore, and the ring tile just past the outer column feeds ore
        // too (the basin's outer side). out: every column is an output tile. Per-half caps are not separate: the halves share the
        // engine's chamber (12 coal = 2 x split_fuel_cap 6) and hopper (24 = 2 x split_ore_cap 12).
        static void LoadTrays()
        {
            var ta = Resources.Load<TextAsset>("Data/trays");
            if (ta == null) return;
            var rows = Pacing.Csv(ta.text);
            for (int i = 1; i < rows.Count; i++)
            {
                var r = rows[i];
                if (r.Length < 7 || r[0].Trim() != "Z2" || !int.TryParse(r[3].Trim(), out int off)) continue;
                int.TryParse(r[4].Trim(), out int w); int.TryParse(r[5].Trim(), out int dp);
                string role = r[2].Trim(), opens = r[6].Trim() == "0" ? "" : r[6].Trim();
                Trays.Add(new Tray { id = r[1].Trim(), role = role, offset = off, width = Mathf.Max(1, w), depth = Mathf.Max(1, dp), opens = opens, sort = r.Length > 7 ? r[7].Trim() : "" });
                int inner = Mathf.Abs(off) < Mathf.Abs(off + w - 1) ? off : off + w - 1, outer = inner == off ? off + w - 1 : off;
                for (int c = off; c < off + w; c++)
                    mouths.Add(new Mouth { offset = c, role = role == "out" ? Role.Out : role == "split" ? (SplitFuel(c, off, w) ? Role.Fuel : Role.Ore) : role == "fuel" ? Role.Fuel : role == "ore" ? Role.Ore : Role.Any, opens = opens, tray = r[1].Trim() });
                if (role == "split" && w <= 2) mouths.Add(new Mouth { offset = outer + (outer < 0 ? -1 : 1), role = Role.Ore, opens = opens, tray = r[1].Trim() }); // the old 2-wide basin's ring tile
            }
        }

        // A split tray: the half nearer the face centre is fuel, the outer half ore (trays v04: fuel +-11..12, ore +-13..14).
        public static bool SplitFuel(int c, int off, int w)
        {
            int k = Mathf.Abs(off) < Mathf.Abs(off + w - 1) ? c - off : off + w - 1 - c; // 0 = the column nearest the centre
            return k < (w + 1) / 2;
        }

        // Z2 A trays (trays v04, Locked sys-engine-trays-sym): each split tray is a sunk pit OUT of the face, rows 0..depth-1.
        // Its tiles belong to the engine in the grid, so nothing can be built there, and a belt or inserter pointing into one feeds it.
        public static bool TrayTile(Vector2Int t, out Role role)
        {
            role = Role.Any;
            if (!TraysOn) return false;
            var l = List;
            for (int s = 0; s < 4; s++)
            {
                var d = Grid.Dirs[s]; int row = t.x * d.x + t.y * d.y - T;
                if (row < 0) continue;
                int off = OffsetOf(t, s);
                foreach (var tr in Trays)
                {
                    if (tr.role != "split" || !tr.open || row >= tr.depth || off < tr.offset || off >= tr.offset + tr.width) continue;
                    foreach (var m in l) if (m.tray == tr.id && m.offset == off) { role = m.role; return true; }
                }
            }
            return false;
        }
        public static int SplitDepth { get { var l = List; int dp = 0; foreach (var tr in Trays) if (tr.role == "split") dp = Mathf.Max(dp, tr.depth); return dp; } }
        // The engine owns the tray tiles (all four sides; closed sides refuse items in EngineCore.SideAccepts).
        public static void ClaimTrays(Building e)
        {
            if (!TraysOn) return;
            var l = List;
            for (int s = 0; s < 4; s++)
                foreach (var tr in Trays)
                {
                    if ((tr.role != "split" && tr.role != "out") || !tr.open) continue; // P2: the bar shelf (out) sits out of the face too
                    for (int c = tr.offset; c < tr.offset + tr.width; c++)
                        for (int r = 0; r < tr.depth; r++)
                        {
                            var t = TileOf(s, c) + Grid.Dirs[s] * r;
                            if (Grid.Free(t)) Grid.map[t] = e;
                        }
                }
        }
        // P2 bar shelf (Locked sys-p2-shelf): one out tray x -4..+4, rows 0-1, out of the face. Zones by column: iron (offset < -h),
        // any (-h..+h), copper (> +h), h = shelf_any_half 1. zone -1 = an unzoned out tray (every bar).
        public static bool ShelfTile(Vector2Int t, out int zone)
        {
            zone = -1;
            if (!TraysOn) return false;
            var l = List;
            for (int s = 0; s < 4; s++)
            {
                var d = Grid.Dirs[s]; int row = t.x * d.x + t.y * d.y - T;
                if (row < 0) continue;
                int off = OffsetOf(t, s);
                foreach (var tr in Trays)
                {
                    if (tr.role != "out" || !tr.open || row >= tr.depth || off < tr.offset || off >= tr.offset + tr.width) continue;
                    int h = Knobs.GetI("shelf_any_half", 1);
                    zone = tr.sort == "zoned" ? (off < -h ? 0 : off > h ? 2 : 1) : -1;
                    return true;
                }
            }
            return false;
        }
        // Plan 5 (director 2026-12-02): hold E at the shelf (front or sides, within shelf_hand_reach_m of a shelf tile, not at the mouth).
        // zone = the zone of the nearest shelf tile that has bars (want(zone) says so); -1 = an unzoned shelf. False: no shelf in reach.
        public static bool NearShelf(Vector3 p, System.Func<int, bool> want, out int zone)
        {
            zone = -1;
            if (!TraysOn || !HasShelf) return false;
            float reach = Knobs.Get("shelf_hand_reach_m", 1.6f), best = reach * reach; bool hit = false;
            var c = Grid.ToTile(p); int R = Mathf.CeilToInt(reach) + 1;
            for (int dx = -R; dx <= R; dx++)
                for (int dy = -R; dy <= R; dy++)
                {
                    var t = new Vector2Int(c.x + dx, c.y + dy);
                    var w = Grid.ToWorld(t); w.y = p.y;
                    float d = (w - p).sqrMagnitude;
                    if (d > best || !ShelfTile(t, out int z) || (want != null && !want(z))) continue;
                    best = d; zone = z; hit = true;
                }
            return hit;
        }
        public static bool HasShelf { get { var l = List; foreach (var tr in Trays) if (tr.role == "out") return true; return false; } }
        // An inserter picks from the shelf tile behind it (it faces away from the shelf). Null building (a test): any shelf tile next to it.
        public static bool ShelfPick(Vector2Int from, out int zone)
        {
            zone = -1;
            var b = Grid.At(from);
            if (b != null && !(b is EngineDock)) return ShelfTile(b.origin - Grid.Dirs[b.dir], out zone);
            for (int i = 0; i < 4; i++) if (ShelfTile(from + Grid.Dirs[i], out zone)) return true;
            return false;
        }
        // P2 deck D-in (Locked sys-p2-stairs-in): the Pulpit deck x +-deck_half_m 2, o -2.0..0 (pulpit_o -1.0), top pulpit_h 3.9; the lever
        // spot (lever_spot_x, lever_spot_o, top) with reach lever_use_r 1.5 is the only place F ignites (ignite_on_deck 1). Knobs until
        // the LD re-places the box and lever; lever_spot_model 1 reads the LD's Lever_pivot instead. South frame: o = -z - Half.
        public static Vector3 FaceToWorld(int s, float x, float y, float o) => LayoutModels.FaceRot(s) * new Vector3(x, y, -(EngineCore.Half + o));
        // Brief 7 GC: worked out once a frame in Play mode (EngineKeys asks every frame), and the pivot found once per model
        // (Find walks every child into a new array: about 4.7 KB a call). Same answer as before; a knob change shows next frame.
        static int leverFrame = -1; static Vector3 leverAt; static GameObject leverSrc; static Transform leverPivot;
        public static Vector3 LeverSouth
        {
            get
            {
                bool play = Application.isPlaying;
                if (play && leverFrame == Time.frameCount) return leverAt;
                var at = new Vector3(Knobs.Get("lever_spot_x", 0f), Knobs.Get("pulpit_h", 3.9f), -(EngineCore.Half + Knobs.Get("lever_spot_o", -0.75f)));
                if (Knobs.GetI("lever_spot_model", 0) == 1)
                {
                    var src = LayoutModels.Source(LayoutModels.Trays);
                    if (!ReferenceEquals(src, leverSrc)) { leverSrc = src; leverPivot = src ? LayoutModels.Find(src, "Lever_pivot") : null; }
                    if (src && leverPivot) at = leverPivot.position;
                }
                if (play) { leverFrame = Time.frameCount; leverAt = at; }
                return at;
            }
        }
        public static bool IgniteOnDeck => TraysOn && Knobs.GetI("ignite_on_deck", 1) == 1;
        // On the deck of an open side, within the lever reach (height: feet above the deck top minus a step).
        public static bool AtLever(Vector3 p)
        {
            var ls = LeverSouth; float r = Knobs.Get("lever_use_r", 1.5f);
            for (int s = 0; s < 4; s++)
            {
                var w = LayoutModels.FaceRot(s) * ls;
                if (p.y < w.y - 0.5f) continue;
                var d = p - w; d.y = 0;
                if (d.sqrMagnitude <= r * r) return true;
            }
            return false;
        }
        // On a flight or the deck (Systems: the camera bias band o -1.55..+0.45 along +-2..8.5): the face's outward direction.
        public static bool OnStairs(Vector3 p, out Vector3 outward)
        {
            outward = Vector3.zero;
            if (!TraysOn) return false;
            for (int s = 0; s < 4; s++)
            {
                var q = Quaternion.Inverse(LayoutModels.FaceRot(s)); var l = q * p; // to the south frame
                float o = -l.z - EngineCore.Half, a = Mathf.Abs(l.x);
                if (o < Knobs.Get("stair_cam_o_min", -2.0f) || o > Knobs.Get("stair_cam_o_max", 0.45f) || a > 8.5f || p.y < 0.3f) continue;
                outward = LayoutModels.FaceRot(s) * Vector3.back;
                return true;
            }
            return false;
        }
        public static string ZoneName(int z) => z == 0 ? "iron" : z == 2 ? "copper" : "any";
        // Which tray tile does the belt / inserter on `from` point into? (null building: any tray tile next to it, e.g. a test)
        static bool TrayFed(Vector2Int from, out Role role)
        {
            role = Role.Any;
            var b = Grid.At(from);
            if (b != null && !(b is EngineDock)) return TrayTile(b.Front, out role);
            for (int i = 0; i < 4; i++) if (TrayTile(from + Grid.Dirs[i], out role)) return true;
            return false;
        }
        // Z2 build rules near each face: the stair feet keep a no-build apron (stair_apron 2 along x 3 out), and the centre bay
        // (centre_bay_half 5 either side, centre_bay_depth 4 out) takes only low parts: belts, inserters, splitters, walls.
        public static string ZoneSays(BKind k, Vector2Int t)
        {
            if (!TraysOn || !EngineCore.SmelterOn) return null; // M1 v2 C1-1: the Engine-face zones go with the loop (the body itself stays taken in the Grid)
            for (int s = 0; s < 4; s++)
            {
                var d = Grid.Dirs[s]; int row = t.x * d.x + t.y * d.y - T, a = Mathf.Abs(OffsetOf(t, s));
                if (row < 0) continue;
                int af = Knobs.GetI("stair_apron_from", 8); // P2: tile +-8, rows 0-4 (the walk-in lane to the foot landing); column 9 stays buildable
                if (Knobs.GetI("stair_count", 2) >= 2 && row < Knobs.GetI("stair_apron_out", 3) && a >= af && a < af + Knobs.GetI("stair_apron_along", 3)) return "Keep the stair foot clear";
                if (Knobs.GetI("centre_bay_low", 1) == 1 && row < Knobs.GetI("centre_bay_depth", 5) && a <= Knobs.GetI("centre_bay_half", 6)
                    && k != BKind.Belt && k != BKind.Underground && k != BKind.Inserter && k != BKind.Splitter && k != BKind.Wall && k != BKind.Chest) return "Only low parts around the bar shelf: belts, inserters, splitters, chests, walls"; // C1-3: underground belts too
            }
            return null;
        }

        public static int T => EngineCore.R + 1; // the edge ring: the tiles just outside the engine
        // Offset along a side from its centre, negative to the left as you face the engine.
        public static int OffsetOf(Vector2Int tile, int side)
        {
            var f = -Grid.Dirs[side]; var left = new Vector2Int(-f.y, f.x);
            return -(tile.x * left.x + tile.y * left.y);
        }
        public static Vector2Int TileOf(int side, int offset)
        {
            var f = -Grid.Dirs[side]; var left = new Vector2Int(-f.y, f.x);
            return Grid.Dirs[side] * T - left * offset;
        }
        // The side whose edge ring this tile is on (-1 for corners and tiles off the ring).
        public static int EdgeSide(Vector2Int t)
        {
            if (Mathf.Max(Mathf.Abs(t.x), Mathf.Abs(t.y)) != T || Mathf.Abs(t.x) == Mathf.Abs(t.y)) return -1;
            return t.y == T ? 0 : t.x == T ? 1 : t.y == -T ? 2 : 3;
        }
        public static bool MouthAt(Vector2Int tile, out Mouth m)
        {
            m = default;
            int side = EdgeSide(tile); if (side < 0) return false;
            int off = OffsetOf(tile, side);
            foreach (var x in List) if (x.offset == off && x.open) { m = x; return true; }
            return false;
        }
        public static bool Takes(Role r, OreType t) => r == Role.Fuel ? t == OreType.Coal || Ore.Part(t) : r == Role.Ore ? Ore.Raw(t) || Ore.Part(t) : r == Role.Any && EngineCore.Feedable(t);
        // Can an item come in from this tile (a belt end or an inserter on the mouth)?
        public static bool InputAt(Vector2Int from, OreType t)
        {
            if (!MouthsOn) return true;
            if (TraysOn) return TrayFed(from, out var r) && Takes(r, t); // A trays: the tile pointed into must be a tray tile of the right kind
            return MouthAt(from, out var m) && m.role != Role.Out && Takes(m.role, t);
        }
        public static bool OutputAt(Vector2Int from) => !MouthsOn || (TraysOn && HasShelf ? ShelfPick(from, out _) : MouthAt(from, out var m) && m.role == Role.Out);
        // Hand feeding and collecting: you stand at a mouth of an open side.
        public static bool NearMouth(Vector3 p, float reach, bool input)
        {
            for (int s = 0; s < 4; s++)
            {
                if (!EngineCore.SideOpen(s)) continue;
                foreach (var m in List)
                {
                    if (!m.open || (input ? m.role == Role.Out : m.role != Role.Out)) continue;
                    int rows = 1; if (m.role == Role.Out) foreach (var tr in Trays) if (tr.id == m.tray && tr.role == "out") rows = tr.depth; // P2: any shelf row
                    for (int r = 0; r < rows; r++)
                    {
                        var w = Grid.ToWorld(TileOf(s, m.offset) + Grid.Dirs[s] * r); w.y = p.y;
                        if ((w - p).sqrMagnitude <= reach * reach) return true;
                    }
                }
            }
            return false;
        }
        public static bool HandFeedOk(Vector3 p, OreType t)
        {
            for (int s = 0; s < 4; s++)
            {
                if (!EngineCore.SideOpen(s)) continue;
                foreach (var m in List)
                {
                    if (!m.open || m.role == Role.Out || !Takes(m.role, t)) continue;
                    var w = Grid.ToWorld(TileOf(s, m.offset)); w.y = p.y;
                    if ((w - p).sqrMagnitude <= HandReach * HandReach) return true;
                }
            }
            return false;
        }
        public static bool NearAnyMouth(Vector3 p) => NearMouth(p, HandReach, true) || NearMouth(p, HandReach, false);
        public static float HandReach => Knobs.Get("mouth_hand_reach_m", 3f);

        // ---------------- ore presets ----------------
        //                       r0min r0max r1min r1max r2min r2max pair sealMin sealMax  map  field belts
        static readonly float[][] Presets = {
            new float[] { 8, 14, 20, 26, 30, 38, -1, 6, 20, 80, 40, 20 },
            new float[] { 14, 20, 30, 38, 45, 55, -1, 10, 30, 112, 46, 30 },
            new float[] { 30, 32, 40, 48, 60, 72, 10, 15, 40, 128, 36, 30 },
            new float[] { 14.5f, 16.5f, 32, 38, 56, 66, -1, 16, 30, 120, 46, 24 } }; // reading 1 (ld-gasket-far): ring 2 56-66 outside the row-73 wall, map 240 // L2: distances from the fixed 1.5x square (ring_ref_half_m); ring 0 14.5-16.5 and ring 1 from 32 keep ore_gasket_clear_m 5 from the Gasket (ld-buildline A)
        static readonly string[] PresetKeys = { "ore_ring0_min_m", "ore_ring0_max_m", "ore_ring1_min_m", "ore_ring1_max_m", "ore_ring2_min_m", "ore_ring2_max_m", "ore_starter_pair_m", "ore_sealed_min_m", "ore_sealed_max_m", "map_half_m", "field_base_m", "start_belts" };
        public static float P(string key)
        {
            int i = System.Array.IndexOf(PresetKeys, key);
            float def = i < 0 ? 0f : Presets[Mathf.Clamp(OreSet, 1, 4) - 1][i];
            return Knobs.Get(key, def);
        }
        public static float MapHalf => OrePatches.On ? Knobs.Get("ground_half_m", 150f) : OreOn ? P("map_half_m") : 60f; // M1 v2 C1-2: 300 x 300 m
        public static float FieldBase => OreOn ? Mathf.Max(8f, P("field_base_m") - EngineCore.Half) : Power.BaseReachOld; // field_base_m is from the engine centre; the field counts from the edge

        // Veins: distances are from the engine edge, on the side that opens first (south); sealed sides get rich ones.
        public static void PlaceVeins(Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt)
        {
            if (OreSet == 4) { PlaceRings(parent, placeAt); return; }
            int edge = -EngineCore.R - 1; // the south edge ring (z)
            float lat = EngineCore.Half + 4f;
            float pair = P("ore_starter_pair_m");
            var r0 = new List<OreType> { OreType.Coal, OreType.Iron, OreType.Iron, OreType.Copper, OreType.Copper, OreType.Coal, OreType.Aurite, OreType.Iron };
            int start = 0;
            if (pair > 0f) // O3: one coal and one iron pair close, the rest of ring 0 further out
            {
                placeAt(-4 + Random.Range(-1, 2), edge - Mathf.RoundToInt(pair) - 1, 2, OreType.Coal, 0.6f, parent, 0);
                placeAt(3 + Random.Range(-1, 2), edge - Mathf.RoundToInt(pair) - 1, 2, OreType.Iron, 0.6f, parent, 0);
                start = 2;
            }
            Row(r0, start, P("ore_ring0_min_m"), P("ore_ring0_max_m"), 2, lat, edge, parent, placeAt, 0, () => 0.6f);
            Row(new List<OreType> { OreType.Iron, OreType.Copper, OreType.Coal, OreType.Aurite }, 0, P("ore_ring1_min_m"), P("ore_ring1_max_m"), 3, lat, edge, parent, placeAt, 1, () => Random.Range(0.9f, 1.3f));
            Row(new List<OreType> { OreType.Iron, OreType.Copper, OreType.Coal, OreType.Aurite }, 0, P("ore_ring2_min_m"), P("ore_ring2_max_m"), 3, lat, edge, parent, placeAt, 2, () => Random.Range(1.3f, 1.7f));
            // the sealed sides' rich veins, the reward for a breach raid
            int[] closed = { 0, 1, 3 };
            OreType[][] sideOre = { new[] { OreType.Iron, OreType.Coal, OreType.Copper, OreType.Iron }, new[] { OreType.Copper, OreType.Coal, OreType.Aurite, OreType.Copper }, new[] { OreType.Iron, OreType.Copper, OreType.Coal, OreType.Aurite } };
            float smin = P("ore_sealed_min_m"), smax = P("ore_sealed_max_m");
            for (int c = 0; c < 3; c++)
            {
                var d = Grid.Dirs[closed[c]]; var ac = new Vector2Int(-d.y, d.x);
                for (int k = 0; k < 4; k++)
                {
                    int o = Mathf.RoundToInt(Mathf.Lerp(smin, smax, k / 3f));
                    int a = Mathf.RoundToInt(Mathf.Lerp(-lat * 0.6f, lat * 0.6f, (k * 3 % 4) / 3f)) + Random.Range(-2, 3);
                    var t = d * (EngineCore.R + 1 + o) + ac * a;
                    if (Blocked(t, k == 3 ? 3 : 2)) t += ac * 4;
                    placeAt(t.x, t.y, k == 3 ? 3 : 2, sideOre[c][k], k == 3 ? 1.1f : 0.6f, parent, 1);
                }
            }
        }

        static void Row(List<OreType> types, int from, float dmin, float dmax, int size, float lat, int edge, Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt, int ring, System.Func<float> rate)
        {
            int n = types.Count - from;
            for (int i = 0; i < n; i++)
            {
                int x = Mathf.RoundToInt(-lat + (i + 0.5f) * 2f * lat / n) + Random.Range(-2, 3);
                int z = edge - Mathf.RoundToInt(Random.Range(dmin, dmax)) - size + 1;
                for (int tries = 0; tries < 6 && Blocked(new Vector2Int(x, z), size); tries++) x += 3;
                placeAt(x, z, size, types[from + i], rate(), parent, ring);
            }
        }

        // ---------------- L2 Three Rings (LOCKED ld-map-rings) ----------------
        // Rings count from a FIXED square (ring_ref_half_m 23.5, the 1.5x edge), so the ore stays put when the engine is 2x.
        // Nothing closer than reserve_m to that square. South first: ring 0 fans ore_ring0_spread_deg round south, ring 1
        // ore_ring1_spread_deg, ring 2 goes all round; 2 sealed pockets on each closed side. A patch is a cluster of one ore along
        // one belt lane, lying across the line to the engine. Shapes: 1 pair (2 of 2x2, 5x2), 2 line (3 of 3x3, 11x3),
        // 3 block (4 of 3x3, 7x7), 4 L (3 of 3x3, 7x7). patch_gap_rN is the least edge-to-edge gap to any other patch.
        public static float RefHalf => Knobs.Get("ring_ref_half_m", 23.5f);
        public static float Reserve => Knobs.Get("reserve_m", 14.5f);
        public static readonly List<RectInt> Patches = new List<RectInt>(); // footprints placed this world (tiles), for the gap rule and tests

        static readonly Vector2Int[][] ShapeVeins = {
            new[] { new Vector2Int(0, 0), new Vector2Int(3, 0) },
            new[] { new Vector2Int(0, 0), new Vector2Int(4, 0), new Vector2Int(8, 0) },
            new[] { new Vector2Int(0, 0), new Vector2Int(4, 0), new Vector2Int(0, 4), new Vector2Int(4, 4) },
            new[] { new Vector2Int(0, 0), new Vector2Int(4, 0), new Vector2Int(0, 4) } };
        static readonly int[] ShapeSize = { 2, 3, 3, 3 };
        static readonly Vector2Int[] ShapeFoot = { new Vector2Int(5, 2), new Vector2Int(11, 3), new Vector2Int(7, 7), new Vector2Int(7, 7) };

        // Distance (m) from a tile rect to the reference square: 0 if it touches it.
        public static float RefDist(RectInt r)
        {
            float h = RefHalf;
            float ax = r.xMin - 0.5f <= 0f && r.xMax - 0.5f >= 0f ? 0f : Mathf.Min(Mathf.Abs(r.xMin - 0.5f), Mathf.Abs(r.xMax - 0.5f));
            float az = r.yMin - 0.5f <= 0f && r.yMax - 0.5f >= 0f ? 0f : Mathf.Min(Mathf.Abs(r.yMin - 0.5f), Mathf.Abs(r.yMax - 0.5f));
            return new Vector2(Mathf.Max(ax - h, 0f), Mathf.Max(az - h, 0f)).magnitude;
        }
        // Edge-to-edge gap (m) between two tile rects.
        public static float Gap(RectInt a, RectInt b)
        {
            float dx = Mathf.Max(0, Mathf.Max(a.xMin - b.xMax, b.xMin - a.xMax));
            float dz = Mathf.Max(0, Mathf.Max(a.yMin - b.yMax, b.yMin - a.yMax));
            return new Vector2(dx, dz).magnitude;
        }
        // The point on a bearing (deg, 0 = south, +90 = east) at a given distance from the reference square.
        static Vector2 OnBearing(float deg, float d)
        {
            var dir = new Vector2(Mathf.Sin(deg * Mathf.Deg2Rad), -Mathf.Cos(deg * Mathf.Deg2Rad));
            float lo = 0f, hi = 400f, h = RefHalf;
            for (int i = 0; i < 40; i++)
            {
                float m = (lo + hi) * 0.5f; var q = dir * m;
                float sd = new Vector2(Mathf.Max(Mathf.Abs(q.x) - h, 0f), Mathf.Max(Mathf.Abs(q.y) - h, 0f)).magnitude;
                if (sd < d) lo = m; else hi = m;
            }
            return dir * lo;
        }
        static RectInt Foot(int shape, Vector2 centre, bool alongX)
        {
            var f = ShapeFoot[shape]; if (!alongX) f = new Vector2Int(f.y, f.x);
            return new RectInt(Mathf.RoundToInt(centre.x - (f.x - 1) * 0.5f), Mathf.RoundToInt(centre.y - (f.y - 1) * 0.5f), f.x, f.y);
        }
        static void Lay(RectInt foot, int shape, bool alongX, bool flipX, bool flipZ, OreType t, float rate, int ring, Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt)
        {
            int sz = ShapeSize[shape];
            foreach (var v0 in ShapeVeins[shape])
            {
                var v = alongX ? v0 : new Vector2Int(v0.y, v0.x);
                int x = flipX ? foot.width - sz - v.x : v.x, z = flipZ ? foot.height - sz - v.y : v.y;
                placeAt(foot.xMin + x, foot.yMin + z, sz, t, rate, parent, ring);
            }
            Patches.Add(foot);
        }
        // Place one patch on a bearing: try many bearings/distances inside the band, keep the one with the widest gap.
        static void PlaceOne(float deg, float jitter, float dmin, float dmax, int shape, float gap, OreType t, float rate, int ring, float maxAbsX, Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt)
        {
            float mh = MapHalf - 6f, best = -1f; RectInt bestFoot = default; bool bestAlong = true;
            dmin = Mathf.Max(dmin, Reserve);
            for (int tries = 0; tries < 60; tries++)
            {
                float a = deg + (tries == 0 ? 0f : Random.Range(-jitter, jitter));
                float d = Random.Range(dmin, Mathf.Max(dmin, dmax));
                var dir = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), -Mathf.Cos(a * Mathf.Deg2Rad));
                bool alongX = Mathf.Abs(dir.y) >= Mathf.Abs(dir.x); // lie across the line to the engine
                var f = ShapeFoot[shape]; float depth = alongX ? f.y : f.x;
                var foot = Foot(shape, OnBearing(a, d) + dir * (depth * 0.5f), alongX);
                for (int k = 0; k < 12 && RefDist(foot) < dmin; k++) { foot.x += Mathf.RoundToInt(Mathf.Sign(dir.x) * (Mathf.Abs(dir.x) > 0.3f ? 1 : 0)); foot.y += Mathf.RoundToInt(Mathf.Sign(dir.y) * (Mathf.Abs(dir.y) > 0.3f ? 1 : 0)); }
                if (RefDist(foot) < Reserve || foot.xMin < -mh || foot.xMax > mh || foot.yMin < -mh || foot.yMax > mh) continue;
                if (maxAbsX > 0f && (foot.xMin < -maxAbsX || foot.xMax > maxAbsX)) continue;
                if (Gasket.TooClose(foot)) continue; // no patch (grown by patch_pad_m) within ore_gasket_clear_m of the Gasket
                if (ring == 0 && Power.Shape == 2) // radial heat: all of ring 0 warm at stage 0 (farthest corner within heat_base_m - 1)
                {
                    float far = 0f, lim = Knobs.Get("heat_base_m", 50f) - 1f;
                    foreach (var cx in new[] { foot.xMin - 0.5f, foot.xMax - 0.5f }) foreach (var cz in new[] { foot.yMin - 0.5f, foot.yMax - 0.5f }) far = Mathf.Max(far, new Vector2(cx, cz).magnitude);
                    if (far > lim) continue;
                }
                float g = 999f; foreach (var o in Patches) g = Mathf.Min(g, Gap(foot, o));
                if (g > best) { best = g; bestFoot = foot; bestAlong = alongX; }
                if (g >= gap) break;
            }
            if (best < 0f) { Debug.LogWarning($"L2: no room for a ring {ring} patch at {deg:0} deg"); return; }
            Lay(bestFoot, shape, bestAlong, Random.value < 0.5f, Random.value < 0.5f, t, rate, ring, parent, placeAt);
        }
        // patch_look (ld-buildline section 3): 0 = the square vein bases, 1 = one ragged blob of ore-stained ground per patch
        // (flush; the veins' ore bits sit on it, loose stones in the spill), 2 = cluster (not built yet: draws as 0).
        // Look only: the veins are still the same 2x2 / 3x3 drill squares.
        public static bool PatchBlob => OreOn && OreSet == 4 && Knobs.GetI("patch_look", 1) == 1;
        public static void MakePatchLooks(Transform parent)
        {
            if (!PatchBlob) return;
            float pad = Knobs.Get("patch_pad_m", 1f), noise = Knobs.Get("patch_noise", 0.15f); int scatter = Knobs.GetI("patch_scatter_n", 4);
            var used = new HashSet<Deposit>();
            foreach (var foot in Patches)
            {
                if (OrePatchModel(foot, parent, used)) continue; // ring-0 starter pairs: Art's v08 model (frozen ones show its Frost)
                float x0 = 1e9f, x1 = -1e9f, z0 = 1e9f, z1 = -1e9f; Deposit first = null;
                foreach (var d in Deposit.All)
                {
                    if (used.Contains(d)) continue;
                    var c = d.origin;
                    if (c.x < foot.xMin - 3 || c.x > foot.xMax + 2 || c.y < foot.yMin - 3 || c.y > foot.yMax + 2) continue;
                    used.Add(d); if (!first) first = d;
                    x0 = Mathf.Min(x0, c.x - 0.5f); x1 = Mathf.Max(x1, c.x + d.size - 0.5f); z0 = Mathf.Min(z0, c.y - 0.5f); z1 = Mathf.Max(z1, c.y + d.size - 0.5f);
                }
                if (!first) continue;
                if (Scatter && Knobs.GetI("ore_blob_per_vein", 1) == 1)
                {   // scattered clusters: a blob under each vein (they merge where veins sit close), in its own ore's stain
                    foreach (var d in Deposit.All)
                    {
                        var c = d.origin;
                        if (c.x < foot.xMin - 3 || c.x > foot.xMax + 2 || c.y < foot.yMin - 3 || c.y > foot.yMax + 2) continue;
                        Blob(parent, c.x - 0.5f + d.size * 0.5f, c.y - 0.5f + d.size * 0.5f, d.size * 0.5f, d.size * 0.5f, d.type, pad, noise, Mathf.Max(1, scatter / 2));
                    }
                    continue;
                }
                Blob(parent, (x0 + x1) * 0.5f, (z0 + z1) * 0.5f, (x1 - x0) * 0.5f, (z1 - z0) * 0.5f, first.type, pad, noise, scatter);
            }
        }
        static void Blob(Transform parent, float cx, float cz, float hx, float hz, OreType type, float pad, float noise, int scatter)
        {
            {
                float p1 = Random.Range(0f, 6.28f), p2 = Random.Range(0f, 6.28f), p3 = Random.Range(0f, 6.28f);
                float Ell(float a, float b, float t) => a * b / Mathf.Sqrt(Mathf.Pow(b * Mathf.Cos(t), 2) + Mathf.Pow(a * Mathf.Sin(t), 2));
                float Box(float t) => Mathf.Min(hx / Mathf.Max(1e-4f, Mathf.Abs(Mathf.Cos(t))), hz / Mathf.Max(1e-4f, Mathf.Abs(Mathf.Sin(t))));
                float R(float t)
                {
                    float r = Ell(1.12f * hx, 1.25f * hz, t) * (1f + noise * (0.5f * Mathf.Sin(2 * t + p1) + 0.3f * Mathf.Sin(3 * t + p2) + 0.2f * Mathf.Sin(5 * t + p3))) + 0.35f * pad;
                    return Mathf.Max(Box(t) + 0.25f, Mathf.Min(r, Ell(hx + pad, hz + pad, t))); // never cuts into a vein, at most the pad of spill
                }
                const int N = 28;
                var v = new Vector3[N + 1]; var tri = new int[N * 3];
                v[0] = new Vector3(cx, 0.03f, cz);
                for (int i = 0; i < N; i++) { float t = i * Mathf.PI * 2f / N, r = R(t); v[i + 1] = new Vector3(cx + Mathf.Cos(t) * r, 0.03f, cz + Mathf.Sin(t) * r); }
                for (int i = 0; i < N; i++) { tri[i * 3] = 0; tri[i * 3 + 1] = (i + 1) % N + 1; tri[i * 3 + 2] = i + 1; } // clockwise from above = facing up
                var mesh = new Mesh { vertices = v, triangles = tri }; mesh.RecalculateNormals(); mesh.RecalculateBounds();
                var go = new GameObject("PatchBlob_" + type); go.transform.SetParent(parent, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = Prim.Mat(Color.Lerp(new Color(0.17f, 0.15f, 0.13f), Ore.Color(type), 0.22f), 0.15f);
                for (int k = 0; k < scatter; k++)
                {
                    float t = Random.Range(0f, Mathf.PI * 2f), r = Random.Range(Box(t) + 0.3f, Mathf.Max(Box(t) + 0.35f, R(t))), s = Random.Range(0.3f, 0.6f);
                    var st = Prim.Box("Stone", go.transform, new Vector3(s, s * 0.6f, s * 0.8f), new Vector3(cx + Mathf.Cos(t) * r, 0f, cz + Mathf.Sin(t) * r), new Color(0.33f, 0.31f, 0.29f), false);
                    st.transform.localRotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
                }
            }
        }
        // A 5 x 2 (or 2 x 5) ring-0 pair of one ore type gets Art's PH_OrePatch model instead of the code blob; its Frost node
        // replaces the deposits' Crust/Ice boxes and hides on thaw. False (code blob) when it isn't such a pair or the file is missing.
        static bool OrePatchModel(RectInt foot, Transform parent, HashSet<Deposit> used)
        {
            bool alongZ = foot.height > foot.width;
            if ((alongZ ? foot.height : foot.width) != 5 || (alongZ ? foot.width : foot.height) != 2) return false;
            var mine = new List<Deposit>();
            foreach (var d in Deposit.All)
                if (!used.Contains(d) && d.ring == 0 && d.size == 2 && foot.Contains(d.origin) && foot.Contains(d.origin + Vector2Int.one)) mine.Add(d);
            if (mine.Count != 2 || mine[0].type != mine[1].type || mine[0].type == OreType.Aurite) return false;
            var at = new Vector3((foot.xMin + foot.xMax - 1) * 0.5f, 0f, (foot.yMin + foot.yMax - 1) * 0.5f);
            var go = LayoutModels.PlaceOrePatch(mine[0].type, at, alongZ, parent);
            if (!go) return false;
            var frost = LayoutModels.Find(go, "Frost");
            foreach (var d in mine) { used.Add(d); if (frost) d.UseModelFrost(frost.gameObject); }
            if (frost && mine[0].frozenFace < 0) frost.gameObject.SetActive(false);
            return true;
        }
        static void PlaceRings(Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt)
        {
            Patches.Clear();
            // ring 0: fixed list, 2 iron + 1 coal + 1 copper, coal in the middle; inside the start power field
            var r0 = new[] { OreType.Iron, OreType.Coal, OreType.Iron, OreType.Copper };
            var r1 = new[] { OreType.Iron, OreType.Copper, OreType.Coal, OreType.Iron, OreType.Aurite, OreType.Copper };
            var r2 = new[] { OreType.Iron, OreType.Copper, OreType.Coal, OreType.Aurite };
            int stone0 = EngineCore.SmelterOn ? 0 : Knobs.GetI("ore_ring0_stone_n", 1); // M1 v2 C1-1: stone near the start (patches come in C1-2)
            if (stone0 > 0) { r0 = new[] { OreType.Iron, OreType.Coal, OreType.Stone, OreType.Iron, OreType.Copper }; r1 = new[] { OreType.Iron, OreType.Copper, OreType.Coal, OreType.Iron, OreType.Stone, OreType.Copper }; }
            int n0 = Knobs.GetI("ore_ring0_n", 4) + stone0, n1 = Knobs.GetI("ore_ring1_n", 6), n2 = Knobs.GetI("ore_ring2_n", 8);
            float s0 = Knobs.Get("ore_ring0_spread_deg", 60f), s1 = Knobs.Get("ore_ring1_spread_deg", 160f);
            int sh0 = Mathf.Clamp(Knobs.GetI("patch_shape_r0", 1), 1, 4) - 1, sh1 = Mathf.Clamp(Knobs.GetI("patch_shape_r1", 2), 1, 4) - 1, sh2 = Mathf.Clamp(Knobs.GetI("patch_shape_r2", 3), 1, 4) - 1;
            float g0 = Knobs.Get("patch_gap_r0", 8f), g1 = Knobs.Get("patch_gap_r1", 10f), g2 = Knobs.Get("patch_gap_r2", 12f);
            float field = Power.HalfWidth; // ring 0 stays powered from minute one
            var ring0 = new List<Deposit>();
            System.Action<int, int, int, OreType, float, Transform, int> rec = (x, z, sz, t, rate, par, ring) => { int c = Deposit.All.Count; placeAt(x, z, sz, t, rate, par, ring); if (Deposit.All.Count > c) ring0.Add(Deposit.All[Deposit.All.Count - 1]); };
            int pat0 = Patches.Count;
            // ore_scatter 1 (director, playtest 2026-12-02: "always pairs side by side"): the same veins per ring (count, ore mix
            // and vein size as the fixed shapes below), cut into random clusters on their own seeded RNG. 0 = the fixed shapes.
            var rng = Scatter ? OreRng() : null;
            if (Scatter) ScatterRing(rng, 0, Pool(r0, n0, sh0), ShapeSize[sh0], -s0 / 2f, s0 / 2f, P("ore_ring0_min_m"), P("ore_ring0_max_m"), 0.6f, 0.6f, field, parent, rec);
            else for (int i = 0; i < n0; i++)
                PlaceOne(n0 == 1 ? 0f : -s0 / 2f + s0 * i / (n0 - 1), s0 / Mathf.Max(1, n0) * 0.3f, P("ore_ring0_min_m"), P("ore_ring0_max_m"), sh0, g0, r0[i % r0.Length], 0.6f, 0, field, parent, rec);
            if (Knobs.GetI("frozen_slots", 1) == 1) FrozenSlots(ring0, pat0, parent, placeAt);
            if (Scatter) ScatterRing(rng, 1, Pool(r1, n1, sh1), ShapeSize[sh1], -s1 / 2f, s1 / 2f, P("ore_ring1_min_m"), P("ore_ring1_max_m"), 0.9f, 1.3f, 0f, parent, placeAt);
            else for (int i = 0; i < n1; i++)
                PlaceOne(n1 == 1 ? 0f : -s1 / 2f + s1 * i / (n1 - 1), s1 / Mathf.Max(1, n1) * 0.3f, P("ore_ring1_min_m"), P("ore_ring1_max_m"), sh1, g1, r1[i % r1.Length], Random.Range(0.9f, 1.3f), 1, 0f, parent, placeAt);
            if (Scatter) ScatterRing(rng, 2, Pool(r2, n2, sh2), ShapeSize[sh2], -180f, 180f, P("ore_ring2_min_m"), P("ore_ring2_max_m"), 1.3f, 1.7f, 0f, parent, placeAt);
            else for (int i = 0; i < n2; i++)
                PlaceOne((i + 0.5f) * 360f / Mathf.Max(1, n2), 360f / Mathf.Max(1, n2) * 0.3f, P("ore_ring2_min_m"), P("ore_ring2_max_m"), sh2, g2, r2[i % r2.Length], Random.Range(1.3f, 1.7f), 2, 0f, parent, placeAt);
            // sealed pockets: rich L-shaped patches on each closed side (N, E, W), the reward when that side wakes
            int per = Knobs.GetI("sealed_pockets_per_side", 0);
            float[] sideDeg = { 180f, 90f, -90f };
            OreType[][] sideOre = { new[] { OreType.Iron, OreType.Coal }, new[] { OreType.Copper, OreType.Aurite }, new[] { OreType.Iron, OreType.Copper } };
            for (int c = 0; c < 3; c++)
                for (int k = 0; k < per; k++)
                {
                    float off = per == 1 ? 0f : Mathf.Lerp(-22f, 22f, k / (float)(per - 1));
                    PlaceOne(sideDeg[c] + off, 8f, P("ore_sealed_min_m"), P("ore_sealed_max_m"), 3, g1, sideOre[c][k % 2], 1.1f, 1, 0f, parent, placeAt);
                }
        }

        // ---------------- ore scatter (ore_scatter 1) ----------------
        public static bool Scatter => Knobs.GetI("ore_scatter", 1) == 1;
        // ore_seed > 0 replays one ore map; 0 = from world_seed (or a fresh one when world_seed is 0, logged as ore_seed to replay it)
        static System.Random OreRng()
        {
            int s = Knobs.GetI("ore_seed", 0);
            if (s == 0) { int w = Knobs.GetI("world_seed", 0); s = w != 0 ? w * 7919 + 17 : 1 + (System.Environment.TickCount & 0x3fffffff); }
            Telemetry.Log("ore_seed", "seed", s);
            return new System.Random(s);
        }
        static float RF(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);
        // the veins the fixed shapes would have laid: n patches x the shape's veins, types in list order
        static List<OreType> Pool(OreType[] types, int n, int shape)
        {
            var pool = new List<OreType>();
            for (int i = 0; i < n; i++) for (int v = 0; v < ShapeVeins[shape].Length; v++) pool.Add(types[i % types.Length]);
            return pool;
        }
        static RectInt VeinRect(Vector2Int o, int size) => new RectInt(o.x, o.y, size, size);
        // a vein spot is fine for this ring: off the reference square, inside the map, inside the field (ring 0), clear of the
        // Gasket, and (ring 0, radial heat) warm at stage 0
        static bool VeinOk(RectInt r, int ring, float dmin, float maxAbsX)
        {
            float mh = MapHalf - 6f;
            if (RefDist(r) < Mathf.Max(dmin, Reserve) || r.xMin < -mh || r.xMax > mh || r.yMin < -mh || r.yMax > mh) return false;
            if (maxAbsX > 0f && (r.xMin < -maxAbsX || r.xMax > maxAbsX)) return false;
            if (Gasket.TooClose(r)) return false;
            if (ring == 0 && Power.Shape == 2)
            {
                float far = 0f, lim = Knobs.Get("heat_base_m", 50f) - 1f;
                foreach (var cx in new[] { r.xMin - 0.5f, r.xMax - 0.5f }) foreach (var cz in new[] { r.yMin - 0.5f, r.yMax - 0.5f }) far = Mathf.Max(far, new Vector2(cx, cz).magnitude);
                if (far > lim) return false;
            }
            return true;
        }
        static void ScatterRing(System.Random rng, int ring, List<OreType> pool, int size, float degLo, float degHi, float dmin, float dmax, float rateLo, float rateHi, float maxAbsX, Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt)
        {
            string R = "_r" + ring;
            int cmin = Mathf.Max(1, Knobs.GetI("ore_cluster_min" + R, 1)), cmax = Mathf.Max(cmin, Knobs.GetI("ore_cluster_max" + R, ring == 0 ? 3 : 4));
            float mix = Knobs.Get("ore_mix_edge_odds", 0.3f);
            int want = pool.Count, laid = 0, clusters = 0;
            // ring 0 opens with a coal cluster, then an iron one: the early-access guarantee, placed before the rest takes the room
            var first = ring == 0 ? new List<OreType> { OreType.Coal, OreType.Iron } : new List<OreType>();
            // a lone vein that found no room in the band tries once more a little further out (ring 0 stays in its band: the heat)
            bool Single(OreType t)
            {
                var one = new List<OreType> { t };
                if (ScatterCluster(rng, ring, one, size, degLo, degHi, dmin, dmax, RF(rng, rateLo, rateHi), maxAbsX, parent, placeAt) > 0) return true;
                return ring > 0 && ScatterCluster(rng, ring, one, size, degLo, degHi, dmin, dmax + 3f * size, RF(rng, rateLo, rateHi), maxAbsX, parent, placeAt) > 0;
            }
            for (int guard = 0; pool.Count > 0 && guard < 400; guard++)
            {
                OreType main;
                bool guaranteed = first.Count > 0;
                if (guaranteed) { main = pool.Contains(first[0]) ? first[0] : pool[rng.Next(pool.Count)]; first.RemoveAt(0); }
                else main = pool[rng.Next(pool.Count)];
                int k = rng.Next(cmin, cmax + 1), have = 0; foreach (var t in pool) if (t == main) have++;
                var types = new List<OreType>();
                for (int i = 0; i < Mathf.Min(k, have); i++) types.Add(main);
                // mixed edge: the cluster's last (outermost) vein is another ore from the pool, so the totals per ore stay the same
                if (!guaranteed && types.Count >= 2 && rng.NextDouble() < mix)
                {
                    var others = pool.FindAll(t => t != main);
                    if (others.Count > 0) types[types.Count - 1] = others[rng.Next(others.Count)];
                }
                foreach (var t in types) pool.Remove(t);
                // M1-11 (Lead call 12-06): the guaranteed starter coal sits in front of a south tray, so one drill joins the Engine
                // with the starting belts (start_belts) on every seed. Only this cluster is steered; if no spot fits, it goes down as before.
                System.Func<List<Vector2Int>, bool> fair = null;
                if (guaranteed && ring == 0 && main == OreType.Coal && TraysOn)
                {
                    var trays = SouthTrayTiles(); int belts = Mathf.RoundToInt(P("start_belts"));
                    if (trays.Count > 0) fair = vs => StarterRun(vs, size, trays) <= belts;
                }
                float rate = RF(rng, rateLo, rateHi);
                int got = ScatterCluster(rng, ring, types, size, degLo, degHi, dmin, dmax, rate, maxAbsX, parent, placeAt, fair);
                if (got == 0 && fair != null) { Debug.LogWarning("ore scatter: no fair spot for the starter coal; placed it anywhere in ring 0"); got = ScatterCluster(rng, ring, types, size, degLo, degHi, dmin, dmax, rate, maxAbsX, parent, placeAt); }
                if (got == 0 && types.Count > 1) // no room for the whole cluster: the veins go down as singles
                {
                    foreach (var t in types) if (Single(t)) { laid++; clusters++; }
                }
                else if (got == 0 && Single(types[0])) { laid++; clusters++; }
                else if (got > 0) { laid += got; clusters++; }
            }
            Telemetry.Log("ore_scatter", "ring", ring, "veins", laid, "of", want, "clusters", clusters);
            if (laid < want) Debug.LogWarning($"ore scatter: ring {ring} laid {laid} of {want} veins (no room)");
        }
        // One cluster: a blob (each vein beside a random earlier one) or a strand (each vein past the last, the heading bending by
        // ore_strand_bend_deg). Spacing = the vein + 1 tile + 0..ore_vein_gap_max, at any angle. Tries many spots, keeps the widest gap.
        static int ScatterCluster(System.Random rng, int ring, List<OreType> types, int size, float degLo, float degHi, float dmin, float dmax, float rate, float maxAbsX, Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt, System.Func<List<Vector2Int>, bool> accept = null)
        {
            float want = Knobs.Get("ore_cluster_gap_r" + ring, 5f + ring), strandOdds = Knobs.Get("ore_strand_odds", 0.45f), bend = Knobs.Get("ore_strand_bend_deg", 35f) * Mathf.Deg2Rad;
            int gmax = Mathf.Max(0, Knobs.GetI("ore_vein_gap_max", 2));
            List<Vector2Int> best = null; RectInt bestFoot = default; float bestGap = -1f;
            for (int tries = 0; tries < 90; tries++)
            {
                float a = RF(rng, degLo, degHi), d = RF(rng, Mathf.Max(dmin, Reserve), Mathf.Max(dmin, dmax));
                var dir = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), -Mathf.Cos(a * Mathf.Deg2Rad));
                var c = OnBearing(a, d) + dir * (size * 0.5f + 0.5f);
                var veins = new List<Vector2Int> { new Vector2Int(Mathf.RoundToInt(c.x - (size - 1) * 0.5f), Mathf.RoundToInt(c.y - (size - 1) * 0.5f)) };
                bool strand = rng.NextDouble() < strandOdds; float th = RF(rng, 0f, Mathf.PI * 2f);
                bool ok = true;
                for (int j = 1; j < types.Count && ok; j++)
                {
                    ok = false;
                    for (int t2 = 0; t2 < 16 && !ok; t2++)
                    {
                        Vector2Int from; float h;
                        if (strand) { from = veins[veins.Count - 1]; h = th + RF(rng, -bend, bend); }
                        else { from = veins[rng.Next(veins.Count)]; h = RF(rng, 0f, Mathf.PI * 2f); }
                        float step = size + 1 + rng.Next(0, gmax + 1);
                        // keep the 1-tile clear ring PlaceAt needs: stretch the step so the squares sit apart at any angle
                        float cs = Mathf.Max(Mathf.Abs(Mathf.Cos(h)), Mathf.Abs(Mathf.Sin(h)));
                        var o = from + new Vector2Int(Mathf.RoundToInt(Mathf.Cos(h) * step / cs), Mathf.RoundToInt(Mathf.Sin(h) * step / cs));
                        bool clash = false;
                        foreach (var v in veins) if (Mathf.Abs(v.x - o.x) < size + 1 && Mathf.Abs(v.y - o.y) < size + 1) { clash = true; break; }
                        if (clash) continue;
                        veins.Add(o); if (strand) th = h; ok = true;
                    }
                }
                if (!ok) continue;
                bool fine = true; int x0 = int.MaxValue, z0 = int.MaxValue, x1 = int.MinValue, z1 = int.MinValue;
                foreach (var v in veins)
                {
                    if (!VeinOk(VeinRect(v, size), ring, dmin, maxAbsX)) { fine = false; break; }
                    x0 = Mathf.Min(x0, v.x); z0 = Mathf.Min(z0, v.y); x1 = Mathf.Max(x1, v.x + size); z1 = Mathf.Max(z1, v.y + size);
                }
                if (!fine) continue;
                if (accept != null && !accept(veins)) continue;
                var foot = new RectInt(x0, z0, x1 - x0, z1 - z0);
                float g = 999f; foreach (var o in Patches) g = Mathf.Min(g, Gap(foot, o));
                if (g < 2f) continue; // never touching another cluster
                if (g > bestGap) { bestGap = g; best = veins; bestFoot = foot; }
                if (g >= want) break;
            }
            if (best == null) return 0;
            int before = Deposit.All.Count;
            for (int i = 0; i < best.Count; i++) placeAt(best[i].x, best[i].y, size, types[i], rate, parent, ring);
            Patches.Add(bestFoot);
            return Deposit.All.Count - before;
        }

        // M1-11: the open south face's split-tray mouth tiles (a belt pointing into one feeds the Engine)
        public static List<Vector2Int> SouthTrayTiles()
        {
            var l = new List<Vector2Int>();
            for (int x = -T - 2; x <= T + 2; x++) for (int z = -T - SplitDepth; z <= -T; z++) { var t = new Vector2Int(x, z); if (TrayTile(t, out _)) l.Add(t); }
            return l;
        }
        // Belts for the shortest run from a drill on any of these veins (it drops out of any side) to a tray mouth, obstacles
        // ignored: the Manhattan gap from the vein square to the mouth tile, minus 1
        public static int StarterRun(List<Vector2Int> veins, int size, List<Vector2Int> trays)
        {
            int run = int.MaxValue;
            foreach (var v in veins) foreach (var t in trays)
            {
                int dx = Mathf.Max(0, Mathf.Max(v.x - t.x, t.x - (v.x + size - 1))), dz = Mathf.Max(0, Mathf.Max(v.y - t.y, t.y - (v.y + size - 1)));
                run = Mathf.Min(run, dx + dz - 1);
            }
            return run;
        }

        // R3 frozen ore (ld-court-r3): the same ring-0 slots turned 90/180/270 deg onto the E, N and W faces. Each is frozen
        // (can't be mined or drilled) until its face opens.
        static void FrozenSlots(List<Deposit> ring0, int pat0, Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt)
        {
            int pat1 = Patches.Count;
            for (int k = 1; k <= 3; k++)
            {
                foreach (var d in ring0)
                {
                    var o = d.origin; int n = d.size;
                    for (int r = 0; r < k; r++) o = new Vector2Int(-(o.y + n - 1), o.x); // turn the square 90 deg counter-clockwise
                    int c = Deposit.All.Count;
                    placeAt(o.x, o.y, n, d.type, d.rate, parent, 0);
                    if (Deposit.All.Count > c) { var nd = Deposit.All[Deposit.All.Count - 1]; int face = Fight.SideOfPos(nd.Centre); if (!Fight.Open[face]) nd.Freeze(face); }
                }
                for (int i = pat0; i < pat1; i++)
                {
                    var f = Patches[i];
                    for (int r = 0; r < k; r++) f = new RectInt(-(f.yMax - 1), f.xMin, f.height, f.width);
                    Patches.Add(f);
                }
            }
        }

        // No vein on a mouth's line out to vein_corridor_clear_m tiles (the belt corridors stay clear).
        static bool Blocked(Vector2Int o, int size)
        {
            if (!MouthsOn) return false;
            int clear = Knobs.GetI("vein_corridor_clear_m", 6);
            for (int s = 0; s < 4; s++)
                foreach (var m in List)
                {
                    var mt = TileOf(s, m.offset);
                    for (int k = 0; k <= clear; k++)
                    {
                        var c = mt + Grid.Dirs[s] * k;
                        if (c.x >= o.x - 1 && c.x <= o.x + size && c.y >= o.y - 1 && c.y <= o.y + size) return true;
                    }
                }
            return false;
        }

        // ---------------- the keys ----------------
        public static void Keys()
        {
            var k = UnityEngine.InputSystem.Keyboard.current; if (k == null) return;
            if (k.f11Key.wasPressedThisFrame) { OreOverride = (OreSet + 1) % 5; Restart(); }
            if (k.f10Key.wasPressedThisFrame) { TrayOverride = TraysOn ? 0 : 2; Restart(); } // Z2 trays on/off
        }
        static void Restart()
        {
            Telemetry.Log("layout_switch", "mouths", Mouths, "ore", OreSet, "trays", TrayLayout);
            Cmds.Restart(); // recode part 2: a host-only command
        }
    }

    // The 1.5x engine as a flat stepped pyramid: grey boxes, the footprint in whole tiles, the edge on the last tile.
    // Mouths are slots in the bottom step with a pad on their edge tile (lit while you hold a belt or an inserter).
    public class LayoutMarks : MonoBehaviour
    {
        readonly List<Renderer> pads = new List<Renderer>();
        public GameObject model; // Art's engine outline, when it loaded
        readonly List<Color> baseCol = new List<Color>();
        int shownSides = -1;

        public static void Build(EngineCore e, Transform root)
        {
            int R = EngineCore.R; float W = 2 * R + 1;
            var marks = root.gameObject.AddComponent<LayoutMarks>();
            // rule 17: the engine outline is Art's model (steps, recesses, arches, COL_Engine); the code steps are only a fallback
            marks.model = LayoutModels.Place(LayoutModels.Outline, root, Quaternion.identity);
            if (!marks.model)
            {
                var grey = new[] { new Color(0.42f, 0.42f, 0.44f), new Color(0.47f, 0.47f, 0.49f), new Color(0.52f, 0.52f, 0.54f), new Color(0.57f, 0.57f, 0.59f) };
                int steps = 4; float stepH = 2.2f;
                for (int i = 0; i < steps; i++)
                {
                    float w = W - i * 2f * Mathf.Round(R * 0.22f);
                    Prim.Box("Step" + i, root, new Vector3(w, stepH, w), new Vector3(0, i * stepH, 0), grey[i], false);
                }
                var col = root.gameObject.AddComponent<BoxCollider>();
                col.size = new Vector3(W, 3f, W); col.center = new Vector3(0, 1.5f, 0);
            }
            if (Layout.MouthsOn && !Layout.TraysOn) marks.MakePads(root);
            if (Layout.TraysOn)
            {
                // rule 17: the LD's trays module (basins, plates, stairs, Pulpit deck) turned onto each face; code boxes only as a fallback
                bool any = false;
                for (int s = 0; s < 4; s++) if (LayoutModels.Place(LayoutModels.Trays, root, LayoutModels.FaceRot(s), "NESW"[s].ToString(), Layers.Wall)) any = true;
                if (!any) { marks.MakePads(root); marks.MakeTrays(root); }
                else LeverStand.MakeAll(root); // Art's lever box on the LD's LeverBox_root, wired to the engine
            }
        }

        void MakePads(Transform root)
        {
            for (int s = 0; s < 4; s++)
            {
                var d = Grid.Dirs[s]; var dir = new Vector3(d.x, 0, d.y);
                foreach (var m in Layout.List)
                {
                    var c = m.role == Layout.Role.Out ? new Color(1f, 0.78f, 0.25f) : m.role == Layout.Role.Fuel ? new Color(0.12f, 0.12f, 0.13f) : m.role == Layout.Role.Ore ? new Color(0.75f, 0.4f, 0.2f) : new Color(0.55f, 0.35f, 0.75f);
                    if (!m.open) c = Color.Lerp(c, new Color(0.3f, 0.3f, 0.3f), 0.7f);
                    var w = Grid.ToWorld(Layout.TileOf(s, m.offset));
                    var pad = Prim.Box("MouthPad", root, new Vector3(0.9f, 0.05f, 0.9f), w, c, false);
                    pads.Add(pad.GetComponent<Renderer>()); baseCol.Add(c);
                    // the slot in the engine face
                    var slot = Prim.Box("MouthSlot", root, new Vector3(0.9f, 1.6f, 0.25f), w - dir * 0.45f, m.role == Layout.Role.Out ? new Color(1f, 0.6f, 0.15f) : new Color(0.08f, 0.07f, 0.07f), false);
                    if (m.role == Layout.Role.Out) slot.GetComponent<Renderer>().sharedMaterial = Prim.Emissive(new Color(1f, 0.55f, 0.15f));
                }
            }
        }

        // Z2 graybox: basins and plates set into the bottom step (top at 1 m, 0.4 m proud of the face), two stairs climbing inward
        // to the Pulpit (pulpit_h 3.9 m) and the stair-foot aprons on the ground. Visual only: the Pulpit / lever station is held.
        void MakeTrays(Transform root)
        {
            float pulpitH = Knobs.Get("pulpit_h", 3.9f);
            for (int s = 0; s < 4; s++)
            {
                var d = Grid.Dirs[s]; var dir = new Vector3(d.x, 0, d.y);
                Vector3 Size(float along, float h, float outw) => new Vector3(Mathf.Abs(dir.z) * along + Mathf.Abs(dir.x) * outw, h, Mathf.Abs(dir.x) * along + Mathf.Abs(dir.z) * outw);
                Vector3 At(float off) { int a = Mathf.FloorToInt(off); float f = off - a; var p = Vector3.Lerp(Grid.ToWorld(Layout.TileOf(s, a)), Grid.ToWorld(Layout.TileOf(s, a + 1)), f); p.y = 0; return p - dir * 0.5f; } // on the face line
                foreach (var t in Layout.Trays)
                {
                    float dim = t.open ? 1f : 0.35f;
                    if (t.role == "split")
                    {
                        for (int c = t.offset; c < t.offset + t.width; c++)
                        {
                            var col = Layout.SplitFuel(c, t.offset, t.width) ? new Color(0.1f, 0.1f, 0.11f) : new Color(0.62f, 0.33f, 0.18f);
                            Prim.Box("Basin_" + t.id, root, Size(0.95f, 0.12f, t.depth - 0.05f), At(c) + dir * (t.depth * 0.5f) - Vector3.up * 0.4f, col * dim, false);
                        }
                        Prim.Box("BasinRim_" + t.id, root, Size(t.width, 0.1f, 0.18f), At(t.offset + (t.width - 1) * 0.5f) + dir * t.depth + Vector3.up * 0.05f, new Color(0.72f, 0.58f, 0.3f), false);
                    }
                    else
                    {
                        // P2: the bar shelf out of the face, top 0.5
                        var plate = Prim.Box("Plate_" + t.id, root, Size(t.width - 0.05f, 0.5f, t.depth), At(t.offset + (t.width - 1) * 0.5f) + dir * (t.depth * 0.5f), new Color(0.78f, 0.62f, 0.28f) * dim, false);
                        if (t.open) plate.GetComponent<Renderer>().sharedMaterial = Prim.Emissive(new Color(0.55f, 0.4f, 0.15f));
                    }
                }
                if (Knobs.GetI("stair_count", 2) < 2) continue;
                for (int side = -1; side <= 1; side += 2)
                {
                    float so = Knobs.Get("stair_o", -0.95f);
                    for (int i = 0; i < 5; i++) // P2: 5 blocks from the foot (7.5) inward to the landing (2.75), in the face slot (o -1.55..-0.35)
                    {
                        float h = pulpitH * (i + 1) / 5f;
                        Prim.Box("Stair", root, Size(0.95f, h, 1.2f), At(side * (7.0f - i * 0.95f)) + dir * (0.5f + so), new Color(0.36f, 0.34f, 0.32f), false);
                    }
                    // the stair-foot no-build (tile +-8, rows 0-4)
                    Prim.Box("StairApron", root, Size(1f, 0.03f, 5f), At(side * 8f) + dir * 3f + Vector3.up * 0.02f, new Color(0.75f, 0.6f, 0.12f), false);
                }
                float po = Knobs.Get("pulpit_o", -1.0f);
                Prim.Box("Pulpit", root, Size(4f, 0.3f, 2f), At(0f) + dir * (0.5f + po) + Vector3.up * (pulpitH - 0.3f), new Color(0.45f, 0.42f, 0.38f), false);
                var ls = LayoutModels.FaceRot(s) * Layout.LeverSouth; // (fallback only: with the LD model, LeverStand puts Art's box on the deck)
                Prim.Box("PulpitLever", root, Size(0.15f, 1.1f, 0.15f), new Vector3(ls.x, pulpitH, ls.z), new Color(0.75f, 0.2f, 0.15f), false);
            }
        }

        float born;
        void Start() { born = Time.time; }
        // the test bed's tag: which layout this world is, and the keys (bright for a few seconds after a switch)
        void OnGUI()
        {
            if (!Hud.DebugOn) return; // HUD v1: the layout tag is in the F12 block
            bool fresh = Time.time - born < 6f;
            var st = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(Screen.height / (fresh ? 40f : 70f)) };
            st.normal.textColor = fresh ? new Color(1f, 0.85f, 0.4f) : new Color(1f, 1f, 1f, 0.45f);
            GUI.Label(new Rect(12, Screen.height * 0.5f, Screen.width * 0.6f, 60), "Layout test: " + Layout.Name + "   (F11 ore, F10 trays)", st);
        }

        void Update()
        {
            Layout.Keys();
            var b = Builder.I;
            bool hold = b && b.on && (b.sel == BKind.Belt || b.sel == BKind.Inserter);
            float pulse = hold ? 0.6f + 0.4f * Mathf.Sin(Time.time * 6f) : 0f;
            int i = 0;
            for (int s = 0; s < 4; s++)
                foreach (var m in Layout.List)
                {
                    if (i >= pads.Count) return;
                    var r = pads[i]; var c = baseCol[i]; i++;
                    if (!r) continue;
                    bool lit = hold && EngineCore.SideOpen(s) && m.open;
                    r.material.color = lit ? Color.Lerp(c, Color.white, pulse * 0.6f) : EngineCore.SideOpen(s) ? c : c * 0.35f;
                    r.transform.localScale = new Vector3(lit ? 1.1f : 0.9f, 0.05f, lit ? 1.1f : 0.9f);
                }
        }
    }
}
