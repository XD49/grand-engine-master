using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Items
{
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
                perBankM = 0.06f, note = "perBankM: a guess (Lead 12-15: bank things per metre of bank)", patch = new Vector2Int(3, 7), patchR = 1.5f, spacingM = 5f, shape = GreyShape.Pebble, size = new Vector3(0.18f, 0.11f, 0.15f), grey = 0.62f, /* Lead 12-17: read on the dark gravel from ~4 m (was 0.12 x 0.08 x 0.1, grey 0.25) */
                footShare12k = 0.10f, gap12kM = 8f, footSlope12kDeg = 30f, breakPerHa12k = 40f, break12kDeg = 28f, group12k = new Vector2Int(1, 2), member12kR = 1.2f, bank12kR = 3.5f, /* FOREST-ROCKS-1: the 12 km land's rocks by cause (director 12-30) */
                carry = Carry.Pack, seen = "Bar is half bare; dark stones", gives = "Hammer stone" },
            new ItemRule { id = "edge_rock", thing = "Edge rock", subs = S(), place = Place.WaterLine, minM = -0.6f, maxM = 0.4f, maxSlopeDeg = 40f,
                perBankM = 0.05f, note = "perBankM: a guess (Lead 12-15: bank things per metre of bank)", spacingM = 10f, shape = GreyShape.HalfSunkRock, size = new Vector3(1.1f, 0.7f, 0.9f), grey = 0.2f,
                carry = Carry.Fixed, seen = "Dark ice ring around it", gives = "Strike with a cobble: flake = first blade" },
            new ItemRule { id = "log_jam", thing = "Log jam", subs = S(), place = Place.OutsideBend, minM = -1f, maxM = 2f, maxSlopeDeg = 40f,
                perBankM = 0.02f, note = "perBankM: a guess (Lead 12-15: bank things per metre of bank)", spacingM = 150f, shape = GreyShape.LogPile, size = new Vector3(6f, 1.4f, 3f), grey = 0.18f,
                carry = Carry.Physical, seen = "Big dark pile, seen from far", gives = "Wet trunks without an axe" },
            new ItemRule { id = "reeds", thing = "Reed heads", subs = S(SubBiome.Wet, SubBiome.River), place = Place.NearStill, minM = 0f, maxM = 15f, maxSlopeDeg = 6f, wetIsEnough = true,
                note = "Lead 12-15: Wet ground counts by itself; River ground needs still water 0-15 m (the call names the nearest water only)", perHa = 6f, patch = new Vector2Int(5, 12), patchR = 3f, spacingM = 12f, shape = GreyShape.ReedTuft, size = new Vector3(0.3f, 1.1f, 0.3f), grey = 0.75f,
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
            new ItemRule { id = "grass", thing = "Grass tufts", subs = S(SubBiome.Open), place = Place.Exposed, minM = 0f, maxM = 0f, maxSlopeDeg = 20f,
                note = "Lead 12-15: knoll >= 0 m (any rise; STAND-IN for thin snow); no wind test (wind >= 1.2 passed all Open ground)", perHa = 10f, patch = new Vector2Int(3, 8), patchR = 2f, spacingM = 8f, shape = GreyShape.GrassTuft, size = new Vector3(0.25f, 0.3f, 0.25f), grey = 0.7f,
                carry = Carry.Kindling, seen = "Yellow tufts through the snow", gives = "Kindling" },
            new ItemRule { id = "machine", thing = "Dead machine", subs = S(SubBiome.Open), place = Place.FarFromShelter, minM = 15f, maxM = 60f, maxSlopeDeg = 8f,
                perHa = 0.6f, note = "LEAD PLACEHOLDER 12-15: at least 1 in each 1 km square round the spawn on all five maps (was ring 30 m, 0.15/ha)", spacingM = 120f, beat = true, shape = GreyShape.Mound, size = new Vector3(3f, 1.2f, 2.2f), grey = 0.5f,
                carry = Carry.Fixed, seen = "A mound with one part sticking out", gives = "First metal" },
            new ItemRule { id = "boulder", thing = "Lone boulder", subs = S(SubBiome.Open, SubBiome.Burned), place = Place.OpenFlat, minM = 15f, maxSlopeDeg = 8f,
                perHa = 1f, note = "LEAD PLACEHOLDER 12-15: at least 3 in each 1 km square round the spawn on all five maps (was Open only, 20 m from trees, 0.3/ha)", spacingM = 50f, beat = true, shape = GreyShape.Boulder, size = new Vector3(2.4f, 2.2f, 2f), grey = 0.22f,
                carry = Carry.Fixed, seen = "Tall dark shape, drift behind it", gives = "Wind shelter for a camp; landmark" },
        };
    }
}
