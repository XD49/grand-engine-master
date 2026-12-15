using System;
using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Items
{
    // ITEMS-1 step 1: the item sheet v02 (first build, 16 Dec) as data. One row per thing. Every number here is a guess for the
    // director to tune (amounts are his balance call); nothing in code holds a count or a distance of its own.

    // the land fact a row is placed by (one per row; the sheet's "place rule")
    public enum Place
    {
        GravelBar,     // running water, the inside of a bend, on land minM..maxM from the water's edge
        WaterLine,     // running water, on the water line: signed distance to the edge within minM..maxM (minus = in the water)
        OutsideBend,   // running water, the outside of a bend, minM..maxM from the edge
        NearStill,     // on land within maxM of still water (pond, oxbow, lake)
        UnderTree,     // around a tree of the row's kind, minM..maxM from its trunk
        OnTree,        // on a tree of the row's kind (its boughs, its bark)
        TreeItself,    // the tree is the thing
        Exposed,       // where the wind keeps the snow thin: wind share >= minM and a small rise (a knoll) of at least maxM metres
        FarFromShelter,// open, cold: no tree, no spruce island, no valley side within minM; at least maxM from the spawn
        OpenFlat,      // flat open ground, no tree within minM
    }

    public enum TreeKind : byte { None = 0, LiveSpruce = 1, BurnedDead = 2, DeadSnag = 3 }
    public enum GreyShape : byte { Pebble, HalfSunkRock, LogPile, ReedTuft, TwigBundle, BoughSpray, Pole, BarkFlake, GrassTuft, Mound, Boulder }
    public enum Carry : byte { Kindling, Pack, Physical, Fixed } // step 4: kindling = one counted item; pack; stays a real object; never picked up

    [Serializable]
    public sealed class ItemRule
    {
        public string id = "thing";                 // stable key (ids of placed things hash it): never rename a shipped id
        public string thing = "Thing";
        public SubBiome[] subs = new SubBiome[0];   // where (empty = any)
        public Place place;
        [Tooltip("Place-specific metres (see Place)")] public float minM, maxM;
        [Tooltip("No placement on ground steeper than this, deg")] public float maxSlopeDeg = 30f;
        [Tooltip("Tries per hectare; a try lands only where the land fits, so this is the count per hectare of fitting land (bank strips are thin: their numbers are high)")] public float perHa;
        [Tooltip("Tree rows: things per fitting tree (fraction = a chance)")] public float perTree;
        public TreeKind tree;
        [Tooltip("A placed spot holds this many (min..max); members spread within patchR")] public Vector2Int patch = new Vector2Int(1, 1);
        public float patchR;
        [Tooltip("No two spots of this thing closer than this, m (0 = no check)")] public float spacingM;
        [Tooltip("Also keeps the table's beat spacing to every other beat thing")] public bool beat;
        public GreyShape shape; public Vector3 size = Vector3.one; [Range(0f, 1f)] public float grey = 0.4f;
        public Carry carry;
        [TextArea] public string seen = "", gives = "";
        public bool TreeRow => place == Place.UnderTree || place == Place.OnTree || place == Place.TreeItself;
        public bool InSub(SubBiome s) { if (subs == null || subs.Length == 0) return true; foreach (var b in subs) if (b == s) return true; return false; }
    }

    [CreateAssetMenu(menuName = "Survival/Item Table", fileName = "ItemTable")]
    public sealed class ItemTable : ScriptableObject
    {
        [Tooltip("The beat: spacing between beat things (lone boulder, dead machine). Lead 12-15: 25 m = 2/3 of the 38 m sight")] public float beatM = 25f;
        [Tooltip("Placement cell, m (ids are cell + thing + index, so changing this changes every id)")] public float cellM = 64f;
        public List<ItemRule> rows = new List<ItemRule>();

        public ItemRule Row(string id) { foreach (var r in rows) if (r.id == id) return r; return null; }
        public static ItemTable CreateDefault() { var t = CreateInstance<ItemTable>(); t.rows = Default(); return t; }

        static SubBiome[] S(params SubBiome[] s) => s;
        // the sheet, first build (v02, agreed 16 Dec)
        public static List<ItemRule> Default() => new List<ItemRule>
        {
            new ItemRule { id = "cobble", thing = "Cobble", subs = S(), /* the sheet says River bank; the code tags bank land Spruce/Burned: the water fact decides */ place = Place.GravelBar, minM = 0f, maxM = 3f, maxSlopeDeg = 15f,
                perHa = 150f, patch = new Vector2Int(3, 7), patchR = 1.5f, spacingM = 5f, shape = GreyShape.Pebble, size = new Vector3(0.12f, 0.08f, 0.1f), grey = 0.25f,
                carry = Carry.Pack, seen = "Bar is half bare; dark stones", gives = "Hammer stone" },
            new ItemRule { id = "edge_rock", thing = "Edge rock", subs = S(), place = Place.WaterLine, minM = -0.6f, maxM = 0.4f, maxSlopeDeg = 40f,
                perHa = 300f, spacingM = 10f, shape = GreyShape.HalfSunkRock, size = new Vector3(1.1f, 0.7f, 0.9f), grey = 0.2f,
                carry = Carry.Fixed, seen = "Dark ice ring around it", gives = "Strike with a cobble: flake = first blade" },
            new ItemRule { id = "log_jam", thing = "Log jam", subs = S(), place = Place.OutsideBend, minM = -1f, maxM = 2f, maxSlopeDeg = 40f,
                perHa = 60f, spacingM = 150f, shape = GreyShape.LogPile, size = new Vector3(6f, 1.4f, 3f), grey = 0.18f,
                carry = Carry.Physical, seen = "Big dark pile, seen from far", gives = "Wet trunks without an axe" },
            new ItemRule { id = "reeds", thing = "Reed heads", subs = S(SubBiome.Wet, SubBiome.River), place = Place.NearStill, minM = 0f, maxM = 15f, maxSlopeDeg = 6f,
                perHa = 6f, patch = new Vector2Int(5, 12), patchR = 3f, spacingM = 12f, shape = GreyShape.ReedTuft, size = new Vector3(0.3f, 1.1f, 0.3f), grey = 0.75f,
                carry = Carry.Kindling, seen = "Stand above the snow, pale yellow", gives = "Kindling; stems for bedding" },
            new ItemRule { id = "twigs", thing = "Dead twigs", subs = S(SubBiome.Spruce), place = Place.UnderTree, tree = TreeKind.LiveSpruce, minM = 0.4f, maxM = 2f,
                perTree = 2.5f, shape = GreyShape.TwigBundle, size = new Vector3(0.5f, 0.08f, 0.3f), grey = 0.3f,
                carry = Carry.Kindling, seen = "Lie on top of the snow", gives = "Kindling" },
            new ItemRule { id = "boughs", thing = "Spruce boughs", subs = S(SubBiome.Spruce), place = Place.OnTree, tree = TreeKind.LiveSpruce, minM = 0.5f, maxM = 1.2f,
                perTree = 1f, shape = GreyShape.BoughSpray, size = new Vector3(1.2f, 0.3f, 0.6f), grey = 0.35f,
                carry = Carry.Pack, seen = "Green on white", gives = "Bed, roof, wind wall" },
            new ItemRule { id = "dead_tree", thing = "Dead trees", subs = S(SubBiome.Burned), place = Place.TreeItself, tree = TreeKind.BurnedDead,
                perTree = 1f, shape = GreyShape.Pole, size = new Vector3(0.3f, 7f, 0.3f), grey = 0.1f,
                carry = Carry.Physical, seen = "Black poles, seen from far", gives = "Dry sticks, logs, trunks" },
            new ItemRule { id = "charred_bark", thing = "Charred bark", subs = S(SubBiome.Burned), place = Place.OnTree, tree = TreeKind.BurnedDead, minM = 0.15f, maxM = 0.2f,
                perTree = 0.6f, shape = GreyShape.BarkFlake, size = new Vector3(0.25f, 0.35f, 0.04f), grey = 0.08f,
                carry = Carry.Kindling, seen = "Black flakes on the trunk", gives = "Kindling" },
            new ItemRule { id = "grass", thing = "Grass tufts", subs = S(SubBiome.Open), place = Place.Exposed, minM = 1.2f, maxM = 0.05f, maxSlopeDeg = 20f,
                perHa = 10f, patch = new Vector2Int(3, 8), patchR = 2f, spacingM = 8f, shape = GreyShape.GrassTuft, size = new Vector3(0.25f, 0.3f, 0.25f), grey = 0.7f,
                carry = Carry.Kindling, seen = "Yellow tufts through the snow", gives = "Kindling" },
            new ItemRule { id = "machine", thing = "Dead machine", subs = S(SubBiome.Open), place = Place.FarFromShelter, minM = 30f, maxM = 60f, maxSlopeDeg = 8f,
                perHa = 0.15f, spacingM = 120f, beat = true, shape = GreyShape.Mound, size = new Vector3(3f, 1.2f, 2.2f), grey = 0.5f,
                carry = Carry.Fixed, seen = "A mound with one part sticking out", gives = "First metal" },
            new ItemRule { id = "boulder", thing = "Lone boulder", subs = S(SubBiome.Open), place = Place.OpenFlat, minM = 20f, maxSlopeDeg = 8f,
                perHa = 0.3f, spacingM = 50f, beat = true, shape = GreyShape.Boulder, size = new Vector3(2.4f, 2.2f, 2f), grey = 0.22f,
                carry = Carry.Fixed, seen = "Tall dark shape, drift behind it", gives = "Wind shelter for a camp; landmark" },
        };
    }
}
