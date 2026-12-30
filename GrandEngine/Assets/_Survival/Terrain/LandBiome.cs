using UnityEngine;

namespace GE.Survival.Terrain
{
    // BOX-LOOT-1: "which biome is this place", one call for every rule that asks (the word is the id of the rows in the tables). On this land it is the valley's sub-biome.
    // Pure and safe on any thread once the land is made. "" = off the land
    public static class LandBiome
    {
        public static string At(ValleyMap v, float x, float z)
        {
            var t = v.Tiers; if (t != null) { int k = t.Tier(x, z); return t.Summit(x, z) ? "summit" : k == 0 ? "" : v.Forest != null && v.Forest.Share(x, z) > 0.5f ? "dead_tree_forest" : "tier_" + k; } // the 12 km land: the forest, else the tier
            var b = Box(v); return x < b.xMin || z < b.yMin || x >= b.xMax || z >= b.yMax ? "" : v.Sub(x, z).ToString().ToLowerInvariant();
        }
        /// <summary>The land's square, world metres</summary>
        public static Rect Box(ValleyMap v) { var n = v.Net; return n != null ? v.Tiers != null ? new Rect(-n.StartX - n.Pad * n.Cell, -n.StartZ - n.Pad * n.Cell, n.N * n.Cell, n.N * n.Cell) : new Rect(-v.SpawnM.x, -v.SpawnM.y, n.N * n.Cell, n.N * n.Cell) : new Rect(-512f, -512f, 1024f, 1024f); }
        /// <summary>Can he get there on foot or with bare hands? True where the land does not know</summary>
        public static bool Reached(ValleyMap v, float x, float z) => v.Tiers == null || v.Tiers.Way(x, z) != 0;
    }
}
