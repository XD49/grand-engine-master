using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Engine layout test bed (step 2b, reports/engine-brief/Systems - Engine layout options.md).
    // Every option is a setting so the director picks by playing:
    //   engine_scale 1.5   the engine footprint (R = 15 x scale, 47 x 47 tiles at 1.5); 1 = the relic as it was
    //   mouth_layout 1-3   M1 centre bay / M2 spread / M3 corners in, centre out (rows in Resources/Data/mouths.csv); 0 = whole sides
    //   ore_layout 1-3     O1 close / O2 a bit further / O3 one starter close, the rest far; 0 = today's map
    // F11 cycles the ore layout (a fresh world). The mouths are ON HOLD (Lead, board round 8): mouth_layout 0 until Systems'
    // revision; the port code stays data-driven (mouths.csv rows: count, offset, role per layout). The ring knobs (ore_ring0_min_m ...) are
    // filled by the preset; a row in knobs.csv overrides that one value.
    public static class Layout
    {
        public static int MouthOverride = -1, OreOverride = -1; // set by the keys; survive the knob reload of a new world
        public static float Scale => Mathf.Max(1f, Knobs.Get("engine_scale", 1.5f));
        public static int Mouths => MouthOverride >= 0 ? MouthOverride : Mathf.Clamp(Knobs.GetI("mouth_layout", 0), 0, 3);
        public static int OreSet => OreOverride >= 0 ? OreOverride : Mathf.Clamp(Knobs.GetI("ore_layout", 2), 0, 3);
        public static bool MouthsOn => Mouths > 0;
        public static bool OreOn => OreSet > 0;
        public static bool Outline => Scale > 1.01f;
        public static string Name => (MouthsOn ? "M" + Mouths : "whole sides") + " + " + (OreOn ? "O" + OreSet : "today's veins") + $"  (engine x{Scale:0.0#})";

        // ---------------- mouths ----------------
        public enum Role { Fuel, Ore, Any, Out }
        public struct Mouth { public int offset; public Role role; public bool open; }
        static List<Mouth> mouths; static int mouthsFor = -1;
        public static List<Mouth> List
        {
            get
            {
                if (mouths != null && mouthsFor == Mouths) return mouths;
                mouths = new List<Mouth>(); mouthsFor = Mouths;
                var ta = Resources.Load<TextAsset>("Data/mouths");
                if (ta == null) return mouths;
                var rows = Pacing.Csv(ta.text);
                for (int i = 1; i < rows.Count; i++)
                {
                    var r = rows[i];
                    if (r.Length < 3 || r[0].Trim() != "M" + Mouths || !int.TryParse(r[1].Trim(), out int off)) continue;
                    var role = r[2].Trim() == "fuel" ? Role.Fuel : r[2].Trim() == "ore" ? Role.Ore : r[2].Trim() == "out" ? Role.Out : Role.Any;
                    bool open = r.Length < 4 || r[3].Trim() == "" || r[3].Trim() == "0"; // upgrades that open mouths come later
                    mouths.Add(new Mouth { offset = off, role = role, open = open });
                }
                return mouths;
            }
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
        public static bool InputAt(Vector2Int from, OreType t) => !MouthsOn || MouthAt(from, out var m) && m.role != Role.Out && Takes(m.role, t);
        public static bool OutputAt(Vector2Int from) => !MouthsOn || MouthAt(from, out var m) && m.role == Role.Out;
        // Hand feeding and collecting: you stand at a mouth of an open side.
        public static bool NearMouth(Vector3 p, float reach, bool input)
        {
            for (int s = 0; s < 4; s++)
            {
                if (!EngineCore.SideOpen(s)) continue;
                foreach (var m in List)
                {
                    if (!m.open || (input ? m.role == Role.Out : m.role != Role.Out)) continue;
                    var w = Grid.ToWorld(TileOf(s, m.offset)); w.y = p.y;
                    if ((w - p).sqrMagnitude <= reach * reach) return true;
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
            new float[] { 30, 32, 40, 48, 60, 72, 10, 15, 40, 128, 36, 30 } };
        static readonly string[] PresetKeys = { "ore_ring0_min_m", "ore_ring0_max_m", "ore_ring1_min_m", "ore_ring1_max_m", "ore_ring2_min_m", "ore_ring2_max_m", "ore_starter_pair_m", "ore_sealed_min_m", "ore_sealed_max_m", "map_half_m", "field_base_m", "start_belts" };
        public static float P(string key)
        {
            int i = System.Array.IndexOf(PresetKeys, key);
            float def = i < 0 ? 0f : Presets[Mathf.Clamp(OreSet, 1, 3) - 1][i];
            return Knobs.Get(key, def);
        }
        public static float MapHalf => OreOn ? P("map_half_m") : 60f;
        public static float FieldBase => OreOn ? Mathf.Max(8f, P("field_base_m") - EngineCore.Half) : Power.BaseReachOld; // field_base_m is from the engine centre; the field counts from the edge

        // Veins: distances are from the engine edge, on the side that opens first (south); sealed sides get rich ones.
        public static void PlaceVeins(Transform parent, System.Action<int, int, int, OreType, float, Transform, int> placeAt)
        {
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
            if (k.f11Key.wasPressedThisFrame) { OreOverride = (OreSet + 1) % 4; Restart(); }
        }
        static void Restart()
        {
            Telemetry.Log("layout_switch", "mouths", Mouths, "ore", OreSet);
            Shift.Restart();
        }
    }

    // The 1.5x engine as a flat stepped pyramid: grey boxes, the footprint in whole tiles, the edge on the last tile.
    // Mouths are slots in the bottom step with a pad on their edge tile (lit while you hold a belt or an inserter).
    public class LayoutMarks : MonoBehaviour
    {
        readonly List<Renderer> pads = new List<Renderer>();
        readonly List<Color> baseCol = new List<Color>();
        int shownSides = -1;

        public static void Build(EngineCore e, Transform root)
        {
            int R = EngineCore.R; float W = 2 * R + 1;
            var grey = new[] { new Color(0.42f, 0.42f, 0.44f), new Color(0.47f, 0.47f, 0.49f), new Color(0.52f, 0.52f, 0.54f), new Color(0.57f, 0.57f, 0.59f) };
            int steps = 4; float stepH = 2.2f;
            for (int i = 0; i < steps; i++)
            {
                float w = W - i * 2f * Mathf.Round(R * 0.22f);
                Prim.Box("Step" + i, root, new Vector3(w, stepH, w), new Vector3(0, i * stepH, 0), grey[i], false);
            }
            var col = root.gameObject.AddComponent<BoxCollider>();
            col.size = new Vector3(W, 3f, W); col.center = new Vector3(0, 1.5f, 0);
            var marks = root.gameObject.AddComponent<LayoutMarks>();
            if (Layout.MouthsOn) marks.MakePads(root);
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

        float born;
        void Start() { born = Time.time; }
        // the test bed's tag: which layout this world is, and the keys (bright for a few seconds after a switch)
        void OnGUI()
        {
            bool fresh = Time.time - born < 6f;
            var st = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(Screen.height / (fresh ? 40f : 70f)) };
            st.normal.textColor = fresh ? new Color(1f, 0.85f, 0.4f) : new Color(1f, 1f, 1f, 0.45f);
            GUI.Label(new Rect(12, Screen.height * 0.5f, Screen.width * 0.6f, 60), "Layout test: " + Layout.Name + "   (F11 ore)", st);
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
