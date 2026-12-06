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
        public static float MapHalf => Knobs.Get("ground_half_m", 150f); // M1 v2 C1-2: 300 x 300 m
        public static float FieldBase => OreOn ? Mathf.Max(8f, P("field_base_m") - EngineCore.Half) : Power.BaseReachOld; // field_base_m is from the engine centre; the field counts from the edge

        // DEL-1: the old single ore spots (veins, Three Rings, scatter, frozen slots) are gone; OrePatches places the ore.
        // patch_look (ld-buildline section 3): 0 = the square vein bases, 1 = one ragged blob of ore-stained ground per patch
        // (flush; the veins' ore bits sit on it, loose stones in the spill), 2 = cluster (not built yet: draws as 0).
        // Look only: the veins are still the same 2x2 / 3x3 drill squares.
        public static bool PatchBlob => OreOn && OreSet == 4 && Knobs.GetI("patch_look", 1) == 1;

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
