using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The Gasket: the old knee-high forecourt footing round the court (Locked ld-buildline A + port B, Level Designer build sheet
    // "Phase 1 build line symmetric" section 4, Art v04 make_gasket_portb_s0.py). A square at gasket_half_m 48.5 from the centre,
    // 1 m thick, 0.6 m high. One intake port per face, -12..+12 (a flush sill you walk over), and a 6 m exhaust gap at each corner
    // (the pieces stop 3 m short of the corner). Two ruined piers flank each port with the stroke dots 1-3-4-2.
    // Build rules: the footing row takes only walls (at foundation_wall_cost_mult 0.5); the sill also takes belts and splitters.
    // A sealed face's port is shut (a rubble seal) until that face opens. L2 maps only (ore_layout 4); gasket_on 0 turns it off.
    // Grid: the footing is drawn on the tile row at 48 (47.5..48.5), so a wall sits on whole tiles; Art's line is 48..49.
    public static class Gasket
    {
        public static bool On => Layout.OreOn && Layout.OreSet == 4 && Knobs.GetI("gasket_on", 1) == 1;
        public static float Line => Knobs.Get("gasket_half_m", 48.5f);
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
            int kind = KindAt(t, out int face);
            if (kind == 0 || kind == 3) return null;
            if (kind == 2 && !EngineCore.SideOpen(face)) return "This port is sealed";
            if (k == BKind.Wall) return null;
            if (kind == 2 && (k == BKind.Belt || k == BKind.Splitter)) return null;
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
                    float c = side * (PortHalf + 0.8f), ph = 2.4f + (float)rng.NextDouble();
                    Prim.Box("PierPlinth", root, Sz(1.9f, 0.3f, 1.9f), o * r + a * c, broke, true);
                    Prim.Box("Pier", root, Sz(1.6f, ph, 1.6f), o * r + a * c, new Color(0.69f, 0.66f, 0.61f), true);
                    int[] stroke = { 1, 3, 4, 2 };
                    for (int j = 0; j < 4; j++)
                    {
                        float dz = 0.14f + 0.05f * (stroke[j] == 1 ? 1 : 0);
                        Prim.Box("StrokeDot" + stroke[j], root, Sz(0.06f, dz, dz), o * r + a * (c - side * 0.82f) + Vector3.up * (2.1f - j * 0.32f), new Color(0.78f, 0.62f, 0.28f), false);
                    }
                }
                // the seal: a rubble bank across a sealed port, gone when the face opens
                var seal = new GameObject("PortSeal_" + "NESW"[s]).transform; seal.SetParent(root, false);
                for (int i = -PortHalf; i <= PortHalf; i++)
                    Prim.Box("Rubble", seal, Sz(1f, 1.1f + (float)rng.NextDouble() * 0.7f, 1.4f), o * r + a * i, broke * 0.85f, true);
                seals[s] = seal.gameObject;
            }
            Tick();
        }

        public static void Tick()
        {
            if (!On || seals[0] == null) return;
            int open = 0; for (int s = 0; s < 4; s++) if (EngineCore.SideOpen(s)) open |= 1 << s;
            if (open == shownOpen) return;
            shownOpen = open;
            for (int s = 0; s < 4; s++) if (seals[s]) seals[s].SetActive((open & (1 << s)) == 0);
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
            return hi > Line - 0.5f - clear && lo < Line + 0.5f + clear;
        }
    }
}
