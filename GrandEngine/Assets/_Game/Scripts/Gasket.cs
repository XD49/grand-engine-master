using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The Gasket: the old knee-high forecourt footing round the court (Locked ld-buildline A + port B, Level Designer build sheet
    // "Phase 1 build line symmetric" section 4, Art v04 make_gasket_portb_s0.py). A square at gasket_half_m 49.5 (outer line) from the centre,
    // 1 m thick, 0.6 m high. One intake port per face, -12..+12 (a flush sill you walk over), and a 6 m exhaust gap at each corner
    // (the pieces stop 3 m short of the corner). Two ruined piers flank each port with the stroke dots 1-3-4-2.
    // Build rules: the footing row takes only walls (at foundation_wall_cost_mult 0.5); the sill also takes belts and splitters.
    // A sealed face's port is shut (a rubble seal) until that face opens. L2 maps only (ore_layout 4); gasket_on 0 turns it off.
    // Grid: the footing is drawn on the tile row at 49 (48.5..49.5, gasket_half_m 49.5), so a wall sits on whole tiles (Art v05, the 25 m port).
    public static class Gasket
    {
        public static bool On => Layout.OreOn && Layout.OreSet == 4 && Knobs.GetI("gasket_on", 1) == 1;
        public static float Line => Knobs.Get("gasket_half_m", 49.5f);
        public static int Row => Mathf.FloorToInt(Line); // the tile row the footing sits on (48)
        public static int PortHalf => Mathf.RoundToInt(Knobs.Get("gasket_port_half_m", 12f));
        public static float CornerGap => Knobs.Get("gasket_corner_m", 3f); // per face: the pieces stop this far short of the corner line
        public static float Height => Knobs.Get("gasket_h_m", 0.6f);
        public static float WallCost => Knobs.Get("foundation_wall_cost_mult", 0.5f);

        // 0 = not on the Gasket, 1 = a footing piece, 2 = the port sill, 3 = the corner gap. face = 0 N, 1 E, 2 S, 3 W.
        public static int KindAt(Vector2Int t, out int face)
        {
            face = -1;
            if (!On) return 0;
            int r = Row, ax = Mathf.Abs(t.x), az = Mathf.Abs(t.y);
            int a;
            if (az == r && ax <= r) { face = t.y > 0 ? 0 : 2; a = ax; }
            else if (ax == r && az <= r) { face = t.x > 0 ? 1 : 3; a = az; }
            else return 0;
            if (a <= PortHalf) return 2;
            if (a > Line - CornerGap) return 3;
            return 1;
        }
        public static int KindAt(Vector2Int t) => KindAt(t, out _);

        public static string BuildSays(BKind k, Vector2Int t)
        {
            if (!EngineCore.SmelterOn) return null; // M1 v2 C1-1: no footing or sill rules with the loop off
            int kind = KindAt(t, out int face);
            if (kind == 0 || kind == 3) return null;
            if (kind == 2 && !EngineCore.SideOpen(face)) return "This port is sealed";
            if (k == BKind.Wall) return null;
            if (kind == 2 && (k == BKind.Belt || k == BKind.Underground || k == BKind.Splitter)) return null; // C1-3: underground belts too
            return kind == 2 ? "Only belts and walls on the port sill" : "Only walls go on the old footing";
        }
        // walls on the footing or the sill cost foundation_wall_cost_mult: one wall item per 1/mult walls
        static float credit;
        public static bool WallIsFree(Vector2Int t)
        {
            if (KindAt(t) is int k && (k == 1 || k == 2))
            {
                credit += 1f - Mathf.Clamp01(WallCost);
                if (credit >= 1f) { credit -= 1f; return true; }
            }
            return false;
        }

        static readonly GameObject[] seals = new GameObject[4];
        static int shownOpen = -1;

        public static void Make(Transform parent)
        {
            credit = 0f; shownOpen = -1;
            for (int i = 0; i < 4; i++) seals[i] = null;
            if (!On) return;
            var root = new GameObject("Gasket").transform; root.SetParent(parent, false);
            var rng = new System.Random(7);
            // rule 17: Art's Gasket (walls, sills, piers, dots, fallen blocks, COL_* boxes). The rubble seals stay code until the
            // model has its Seal_<face> + COL_Seal parts; the code boxes below are only the fallback.
            var model = LayoutModels.Place(LayoutModels.Gasket, root, Quaternion.identity, null, Layers.Wall);
            if (model)
            {
                // Art v06: Face_<f> > Seal_<f> (SealRubble_<f> + COL_Seal_<f>), shown as a whole while that face is sealed
                bool all = true;
                for (int s = 0; s < 4; s++) { var t = LayoutModels.Find(model, "Seal_" + "NESW"[s]); seals[s] = t ? t.gameObject : null; if (!t) all = false; }
                if (!all) { LayoutModels.Placeholder("Gasket Seal_<face> (port rubble seals)"); foreach (var g in seals) if (g) g.SetActive(false); MakeSeals(root, rng); }
                Tick();
                return;
            }
            float r = Row, h = Height, end = Line - CornerGap;
            var stone = new Color(0.55f, 0.52f, 0.48f); var broke = new Color(0.47f, 0.44f, 0.41f); var sill = new Color(0.61f, 0.58f, 0.54f);
            for (int s = 0; s < 4; s++)
            {
                var d = Grid.Dirs[s]; var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x);
                Vector3 Sz(float along, float y, float thick) => new Vector3(Mathf.Abs(a.x) * along + Mathf.Abs(o.x) * thick, y, Mathf.Abs(a.z) * along + Mathf.Abs(o.z) * thick);
                // the pieces: 1 m blocks, mostly whole (flat beds a wall can sit on), some broken low, a few fallen out
                for (int side = -1; side <= 1; side += 2)
                    for (int i = PortHalf + 1; i <= Mathf.FloorToInt(end); i++)
                    {
                        double q = rng.NextDouble();
                        float bh = q < 0.1 ? 0.25f : q < 0.35 ? 0.45f : h;
                        var pos = o * r + a * (side * i);
                        Prim.Box("Footing", root, Sz(0.97f, bh, 1f), pos, q < 0.35 ? broke : stone, true);
                    }
                // the sill: flush worn tiles across the port
                for (int i = -PortHalf; i <= PortHalf; i++)
                    Prim.Box("Sill", root, Sz(0.97f, 0.06f, 0.96f), o * r + a * i, (i & 1) == 0 ? sill : sill * 0.9f, false);
                // the piers, just outside the port (+-12..13.6), with the stroke dots on the port face
                for (int side = -1; side <= 1; side += 2)
                {
                    float c = side * (PortHalf + 1.5f), ph = 2.4f + (float)rng.NextDouble(); // Art v05: piers centred 13.5 out
                    Prim.Box("PierPlinth", root, Sz(1.9f, 0.3f, 1.9f), o * r + a * c, broke, true);
                    Prim.Box("Pier", root, Sz(1.6f, ph, 1.6f), o * r + a * c, new Color(0.69f, 0.66f, 0.61f), true);
                    int[] stroke = { 1, 3, 4, 2 };
                    for (int j = 0; j < 4; j++)
                    {
                        float dz = 0.14f + 0.05f * (stroke[j] == 1 ? 1 : 0);
                        Prim.Box("StrokeDot" + stroke[j], root, Sz(0.06f, dz, dz), o * r + a * (c - side * 0.82f) + Vector3.up * (2.1f - j * 0.32f), new Color(0.78f, 0.62f, 0.28f), false);
                    }
                }
            }
            MakeSeals(root, rng);
            Tick();
        }

        // the seal: a rubble bank across a sealed port, gone when the face opens (PLACEHOLDER until Art's Seal parts)
        static void MakeSeals(Transform root, System.Random rng)
        {
            float r = Row; var broke = new Color(0.47f, 0.44f, 0.41f);
            for (int s = 0; s < 4; s++)
            {
                var d = Grid.Dirs[s]; var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x);
                Vector3 Sz(float along, float y, float thick) => new Vector3(Mathf.Abs(a.x) * along + Mathf.Abs(o.x) * thick, y, Mathf.Abs(a.z) * along + Mathf.Abs(o.z) * thick);
                var seal = new GameObject("PortSeal_" + "NESW"[s]).transform; seal.SetParent(root, false);
                for (int i = -PortHalf; i <= PortHalf; i++)
                    Prim.Box("Rubble", seal, Sz(1f, 1.1f + (float)rng.NextDouble() * 0.7f, 1.4f), o * r + a * i, broke * 0.85f, true);
                seals[s] = seal.gameObject;
            }
        }

        public static void Tick()
        {
            if (!On || seals[0] == null) return;
            int open = 0; for (int s = 0; s < 4; s++) if (EngineCore.SideOpen(s)) open |= 1 << s;
            if (open == shownOpen) return;
            shownOpen = open;
            for (int s = 0; s < 4; s++) if (seals[s]) seals[s].SetActive((open & (1 << s)) == 0);
        }

        // ---- R3 gap-seek: what raiders can't walk over, and where the gaps are
        // a barrier tile on the Gasket row: a footing piece, a sealed port, or anything solid built on the sill or a corner
        public static bool Barrier(Vector2Int t, out int face)
        {
            int k = KindAt(t, out face);
            if (k == 0) return false;
            if (k == 1) return true;
            if (k == 2 && !EngineCore.SideOpen(face)) return true;
            var b = Grid.At(t); return b != null && !b.wrecked && Gleaner.Solid(b);
        }
        static float M(int face, Vector3 v) => Vector3.Dot(v, Fight.Out(face));
        public static bool Crosses(int face, Vector3 p, Vector3 dest) => (M(face, p) > Row) != (M(face, dest) > Row);
        static Vector2Int RowTile(int face, int i) { var d = Grid.Dirs[face]; return d * Row + new Vector2Int(-d.y, d.x) * i; }
        // the nearest passable run on this face's row within maxDist (along the row) that has room under the cap
        public static bool FindGap(int face, Vector3 p, bool ignoreCap, float maxDist, out Vector3 a, out Vector3 b, out int key)
        {
            a = b = Vector3.zero; key = -1;
            int R = Row; float along = Vector3.Dot(p, Fight.Across(face)), best = maxDist; bool found = false;
            float per8 = Knobs.Get("gap_cap_per_8m", 6f);
            int s = int.MinValue;
            for (int i = -R; i <= R + 1; i++)
            {
                bool pass = i <= R && !Barrier(RowTile(face, i), out _);
                if (pass) { if (s == int.MinValue) s = i; continue; }
                if (s == int.MinValue) continue;
                int s0 = s, e = i - 1, len = e - s0 + 1, k = face * 1000 + s0 + 500; s = int.MinValue;
                if (s0 == -R || e == R) len *= 2; // a corner gap: this face's 3 m + the next face's 3 m
                int cap = Mathf.Max(1, Mathf.RoundToInt(per8 * len / 8f));
                if (!ignoreCap && Gleaner.GapLoad(k) >= cap) continue;
                float lo = s0 + 0.4f, hi = e - 0.4f; if (lo > hi) lo = hi = (s0 + e) * 0.5f;
                float t = Mathf.Clamp(along, lo, hi), dist = Mathf.Abs(t - along);
                if (dist > best) continue;
                best = dist; found = true; key = k;
                bool outside = M(face, p) > R;
                a = Fight.Out(face) * (R + (outside ? 1.6f : -1.6f)) + Fight.Across(face) * t;
                b = Fight.Out(face) * (R + (outside ? -1.6f : 1.6f)) + Fight.Across(face) * t;
            }
            return found;
        }
        public static Building NearestWallOnRow(int face, Vector3 p)
        {
            Building best = null; float bd = float.MaxValue, along = Vector3.Dot(p, Fight.Across(face));
            for (int i = -Row; i <= Row; i++)
            {
                var w = Grid.At(RowTile(face, i));
                if (!(w is Wall) || w.wrecked) continue;
                float d = Mathf.Abs(i - along); if (d < bd) { bd = d; best = w; }
            }
            return best;
        }
        // the point 1.6 m off the row in front of `at`, on p's side
        public static Vector3 Beside(int face, Vector3 at, Vector3 p) => Fight.Out(face) * (Row + (M(face, p) > Row ? 1.6f : -1.6f)) + Fight.Across(face) * Vector3.Dot(at, Fight.Across(face));

        // Bot test (R3 passes): wall the open faces' gaps. mode 1 = every sill and corner tile; 2 = the same but leave the port
        // open at -4..+3 (8 m). Returns the walls made.
        public static int TestWalls(int mode)
        {
            if (!On || mode <= 0) return 0;
            int n = 0;
            for (int s = 0; s < 4; s++)
            {
                if (!EngineCore.SideOpen(s)) continue;
                for (int i = -Row; i <= Row; i++)
                {
                    var t = RowTile(s, i); int k = KindAt(t);
                    if (k != 2 && k != 3) continue;
                    if (mode == 2 && k == 2 && i >= -4 && i <= 3) continue;
                    if (!Grid.Free(t)) continue;
                    Wall.Make(t); n++;
                }
            }
            return n;
        }

        // For the ore clearance rule: the square-distance range [mMin, mMax] of a tile rect grown by pad metres.
        public static void SquareRange(RectInt r, float pad, out float mMin, out float mMax)
        {
            float x0 = r.xMin - 0.5f - pad, x1 = r.xMax - 0.5f + pad, z0 = r.yMin - 0.5f - pad, z1 = r.yMax - 0.5f + pad;
            float NearAbs(float lo, float hi) => lo <= 0f && hi >= 0f ? 0f : Mathf.Min(Mathf.Abs(lo), Mathf.Abs(hi));
            mMin = Mathf.Max(NearAbs(x0, x1), NearAbs(z0, z1));
            mMax = Mathf.Max(Mathf.Max(Mathf.Abs(x0), Mathf.Abs(x1)), Mathf.Max(Mathf.Abs(z0), Mathf.Abs(z1)));
        }
        // true if a patch foot (grown by patch_pad_m) comes within ore_gasket_clear_m of the band [Line-0.5, Line+0.5]
        public static bool TooClose(RectInt foot)
        {
            float clear = Knobs.Get("ore_gasket_clear_m", 5f);
            if (clear <= 0f || !On) return false;
            SquareRange(foot, Knobs.Get("patch_pad_m", 1f), out float lo, out float hi);
            return hi > Row - 0.5f - clear && lo < Row + 0.5f + clear; // the band is the footing's tile row (48.5..49.5 on the 25 m port)
        }
    }
}
