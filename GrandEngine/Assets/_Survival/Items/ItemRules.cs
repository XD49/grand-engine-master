using System;
using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Items
{
    // ITEMS-1 step 1: the item sheet v02 (first build, 16 Dec) as data (the table itself: ItemTable.cs). One row per thing. Every number here is a guess for the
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
        Exposed,       // where the wind keeps the snow thin: wind share >= minM (0 = no wind test) and a small rise (a knoll) of at least maxM metres
        FarFromShelter,// open, cold: no tree, no spruce island, no valley side within minM; at least maxM from the spawn
        OpenFlat,      // flat open ground, no tree within minM
    }

    public enum TreeKind : byte { None = 0, LiveSpruce = 1, BurnedDead = 2, DeadSnag = 3 }
    public enum GreyShape : byte { Pebble, HalfSunkRock, LogPile, ReedTuft, TwigBundle, BoughSpray, Pole, BarkFlake, GrassTuft, Mound, Boulder, Box }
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
        [Tooltip("Tries per hectare; a try lands only where the land fits, so this is the count per hectare of fitting land")] public float perHa;
        [Tooltip("Bank rows (Lead 12-15): tries per metre of river line, sampled along the line and set into the row's band from the water's edge (either bank). Used instead of perHa when > 0")] public float perBankM;
        [Tooltip("COBBLE-OPEN (director 12-17): also this many single pieces per hectare lying on open flat ground (no water within 4 m, no tree within openTreeM), besides the row's own place. 0 = none")] public float openPerHa;
        [Tooltip("FOREST-ROCKS-1 (director 12-30, \"i cant find any rocks\"): the open rule's pieces per hectare on the 12 km land (land12k on the net), in place of openPerHa; there a tree of the dead forest counts as a tree too. Today's land reads openPerHa only. 0 = none")] public float openPerHa12k;
        [Tooltip("FOREST-ROCKS-1 (director 12-30: \"rocks should be around and find easy as stick\", by cause, not an even scatter): on the 12 km land, the chance a dead-forest tree has a small group at its foot (fallen: at its roots). 0 = none")] public float footShare12k;
        [Tooltip("FOREST-ROCKS-1: on the 12 km land, tries per hectare that keep only at the foot of a steep break or rock face (flat enough here, steeper than break12kDeg within 3 m). 0 = none")] public float breakPerHa12k;
        [Tooltip("FOREST-ROCKS-1 (Lead 12-30, close the gaps): the land in squares this wide; a square whose dead trees hold no group by their own chance gives one to one of its trees, m. 0 = off")] public float gap12kM;
        [Tooltip("FOREST-ROCKS-1: a stone at a dead tree's foot lies on ground up to this steep (the roots hold it), deg")] public float footSlope12kDeg = 30f;
        [Tooltip("FOREST-ROCKS-1: a break is ground steeper than this, deg")] public float break12kDeg = 32f;
        [Tooltip("FOREST-ROCKS-1: pieces in one group by a cause (lowest, highest)")] public Vector2Int group12k = new Vector2Int(1, 3);
        [Tooltip("FOREST-ROCKS-1 (director 12-30, no heaps): a cause's group spreads within this, m (0.6 before)")] public float member12kR = 0.6f;
        [Tooltip("FOREST-ROCKS-1 (director 12-30, no heaps): on the 12 km land a patch (banks) spreads within this instead of patchR, m (0 = patchR, as before)")] public float bank12kR;
        [Tooltip("COBBLE-OPEN: open pieces keep this far from a tree, m")] public float openTreeM = 2f;
        [Tooltip("OPEN-SPEED: open pieces keep this far from each other and from the row's own spots, m (0 = the row's spacingM)")] public float openSpacingM;
        [Tooltip("Tree rows: things per fitting tree (fraction = a chance)")] public float perTree;
        public TreeKind tree;
        [Tooltip("A placed spot holds this many (min..max); members spread within patchR")] public Vector2Int patch = new Vector2Int(1, 1);
        public float patchR;
        [Tooltip("No two spots of this thing closer than this, m (0 = no check)")] public float spacingM;
        [Tooltip("Also keeps the table's beat spacing to every other beat thing")] public bool beat;
        public GreyShape shape; public Vector3 size = Vector3.one; [Range(0f, 1f)] public float grey = 0.4f;
        // ONE-WEIGHT-1 (home 12-29, switch haul.one_weight): on, the hand rock is drawn 14 x 9 x 12 cm (0.775 l, 2.0 kg of stone, which is
        // its pack weight by volume) in place of the asset's 28.8 x 17.6 x 24 cm (6.2 l, 16 kg of stone, 2 kg in the pack). Off: the asset's.
        // Every reader of a row's size reads Size. Set as Play starts, before the world is made.
        public static bool SmallCobble;
        public static readonly Vector3 SmallCobbleSize = new Vector3(0.14f, 0.09f, 0.12f);
        public Vector3 Size => SmallCobble && id == "cobble" ? SmallCobbleSize : size;
        [Tooltip("LOOT-1: a row of Tables/rarities.csv; the box is drawn in its colour (empty = the grey)")] public string rarity = "";
        public Carry carry;
        [TextArea] public string seen = "", gives = "";
        [Tooltip("Step 4: how many go into the pack (or the kindling count) per thing picked up. A PLACEHOLDER (amounts are the director's)")] public int count = 1;
        [Tooltip("NearStill rows (Lead 12-15): the Wet sub-biome counts as wet ground by itself (marsh, slow margins); other subs still need still water within the band")] public bool wetIsEnough;
        [Tooltip("Whose number this is (e.g. a Lead placeholder) and why")] public string note = "";
        public bool TreeRow => place == Place.UnderTree || place == Place.OnTree || place == Place.TreeItself;
        public bool BankRow => place == Place.GravelBar || place == Place.WaterLine || place == Place.OutsideBend;
        public bool InSub(SubBiome s) { if (subs == null || subs.Length == 0) return true; foreach (var b in subs) if (b == s) return true; return false; }
    }
}
