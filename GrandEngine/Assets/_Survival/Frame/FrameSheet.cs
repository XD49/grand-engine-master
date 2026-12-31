using System;
using System.Collections.Generic;
using GE.Survival.Core;

[assembly: GE.Survival.Core.TablesFrom(typeof(GE.Survival.Frame.FrameSheet))]

namespace GE.Survival.Frame
{
    // BUILD-1: the two sheets of the build system (StreamingAssets/Tables), read by the table reader like every other table.
    //   pieces.csv       one row per piece he can place: its kind, material, health, cost, height in steps of 0.5 m, menu family, what it may stand on
    //                    kg: what it takes of `pay` by weight (0: paid by count, as every piece today). also_kg: more kinds by weight (metal:20), read by Loop/Grid/BuildPay.cs.
    //                    by_material: the words of this row's cost that mean the MATERIAL (anything of it pays, the smallest pieces first), not the one thing of that name.
    //                    wind_share: how much of the wind it stops (1: all, today's wall and stair).
    //                    Two tiers (director, 31 Dec): a stick piece and a plank piece are two rows with their own material, kg, health and wind_share; the count reads
    //                    the reach of a row's material from frame_reach.csv. No second code path.
    //   frame_reach.csv  one row per material: the numbers of the support count (FrameCount). No reach number is written in code.
    // Nothing reads them in the game yet: the switch grid.frame is off and GridBuild has not been touched (see FrameSheetRows).
    public static class FrameSheet
    {
        public const string Pieces = "pieces", Reach = "frame_reach";
        /// <summary>The kinds a piece row may name, and the words stands_on may use (ground and the kinds a piece may stand on)</summary>
        public static readonly string[] Kinds = { "column", "block", "wall", "door", "window", "stair", "beam", "floor", "brace", "camp" /* a piece of another file, set with the hammer (IBuildExtraAt): only its cost is read here */ };
        public static readonly string[] Under = { "ground", "block", "column", "beam", "wall", "fire" /* a camp thing that goes round a fire (the hearth): its owner's rule, the sheet only knows the word */ };
        public static readonly string[] Families = { "frame", "walls", "floors", "camp" };
        /// <summary>The look tier of a piece (BUILD-SYSTEM-1 7f): stick (sticks and logs: round wood, weak, lets wind through), plank (sawn: strong, wind-tight), or none (rock, and things drawn by their owner). Nothing reads it yet: the look is not built</summary>
        public static readonly string[] Tiers = { "stick", "plank", "none" };

        static void Tables()
        {
            TableReader.Define(new TableSpec(Pieces).Text("kind", maxLen: 12).Text("material", maxLen: 24).Whole("health", 1, 100000).Whole("cost", 1, 99).Text("pay", maxLen: 24).Number("kg", 0f, 500f)
                .Whole("steps", 0, 8).Number("wind_share", 0f, 1f).Text("family", maxLen: 12).List("stands_on", maxItems: 8, mayBeEmpty: false, maxLen: 12).Pairs("also_kg", 0.1f, 500f, maxItems: 4, mayBeEmpty: true, whole: false).List("by_material", maxItems: 5, mayBeEmpty: true, maxLen: 24).Text("tier", maxLen: 12).Text("source", maxLen: 300, mayBeEmpty: true));
            TableReader.Define(new TableSpec(Reach).Whole("reach_flat", 0, 4).Whole("reach_beam", 1, 40).Whole("stack_max", 1, 80).Whole("reach_wall", 0, 1)
                .Whole("braced_most", 1, 3).Whole("knee_line", 1, 4).Whole("both_ends", 0, 1).Whole("wall_cost_halves", 2, 8).Text("source", maxLen: 300, mayBeEmpty: true));
        }

        /// <summary>A material's numbers for the count, from its row of frame_reach.csv</summary>
        public static FrameNumbers Numbers(TableRow r) => new FrameNumbers
        {
            FlatSquares = r.Whole("reach_flat"), BeamM = r.Whole("reach_beam"), StackM = r.Whole("stack_max"), WallSquares = r.Whole("reach_wall"),
            BracedMost = r.Whole("braced_most"), KneeLine = r.Whole("knee_line"), BothEnds = r.Whole("both_ends"), WallCostHalves = r.Whole("wall_cost_halves"),
        };
        /// <summary>The numbers of a material as loaded this Play; null if the sheet has no row for it</summary>
        public static FrameNumbers Numbers(string material) { var r = TableReader.Get(Reach)[material]; return r == null ? null : Numbers(r); }

        /// <summary>How the count sees a piece kind. A rock block is a stack like a column. A stair is a cell that holds as a wall does and braces nothing
        /// (the page's script has no stair: this is BUILD-1's reading of "a stair is a wall piece", to be checked when the stair comes)</summary>
        public static bool CountsAs(string kind, out FrameKind k)
        {
            switch (kind)
            {
                case "column": case "block": k = FrameKind.Column; return true;
                case "wall": k = FrameKind.Wall; return true;
                case "door": case "stair": k = FrameKind.Door; return true;
                case "window": k = FrameKind.Window; return true;
                case "beam": k = FrameKind.Beam; return true;
                case "floor": k = FrameKind.Floor; return true;
                case "brace": k = FrameKind.Brace; return true;
            }
            k = FrameKind.Column; return false;
        }

        /// <summary>What the reader's limits cannot say about a pieces table: a kind, family or stands_on word that is not one of ours. Empty: the table is sound</summary>
        public static List<string> Faults(Table pieces)
        {
            var f = new List<string>();
            foreach (var r in pieces.Rows)
            {
                if (Array.IndexOf(Kinds, r.Text("kind")) < 0) f.Add($"pieces.csv {r.Id}: kind {r.Text("kind")} is none of {string.Join(" ", Kinds)}");
                if (Array.IndexOf(Families, r.Text("family")) < 0) f.Add($"pieces.csv {r.Id}: family {r.Text("family")} is none of {string.Join(" ", Families)}");
                if (Array.IndexOf(Tiers, r.Text("tier")) < 0) f.Add($"pieces.csv {r.Id}: tier {r.Text("tier")} is none of {string.Join(" ", Tiers)}");
                foreach (var u in r.List("stands_on")) if (Array.IndexOf(Under, u) < 0) f.Add($"pieces.csv {r.Id}: stands_on {u} is none of {string.Join(" ", Under)}");
                var mats = TableReader.Get("materials");
                foreach (var m in r.List("by_material"))
                {
                    bool inCost = m == r.Text("pay") && r.Number("kg") > 0f; foreach (var kv in r.Pairs("also_kg")) if (kv.Key == m) inCost = true;
                    if (!inCost) f.Add($"pieces.csv {r.Id}: by_material {m} is no word of this row's cost by weight (pay with kg, or also_kg)");
                    if (mats != null && !mats.Has(m)) f.Add($"pieces.csv {r.Id}: by_material {m} is no row of materials.csv");
                }
                bool lies = r.Text("kind") == "beam" || r.Text("kind") == "floor";
                if (lies != (r.Whole("steps") == 0)) f.Add($"pieces.csv {r.Id}: steps {r.Whole("steps")}: only a beam or a floor lies at a step line (0)");
            }
            return f;
        }
    }
}
