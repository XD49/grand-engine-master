using System.Collections.Generic;
using GE.Survival.Core;

namespace GE.Survival.Items
{
    public struct Drop { public string Item; public int Count; }

    /// <summary>LOOT-1: what a source (a kind of machine, a kind of box, later a body) leaves, from Tables/drop_lists.csv and drops.csv.
    /// Nothing here knows a source or an item by name. The same seed gives the same things (a box); a kill rolls freely.</summary>
    public static class DropTable
    {
        public static List<Drop> Roll(string source, System.Random rng, List<Drop> into = null) => Roll(TableReader.Get("drop_lists"), TableReader.Get("drops"), source, rng, into);

        public static List<Drop> Roll(Table lists, Table drops, string source, System.Random rng, List<Drop> into = null)
        {
            into = into ?? new List<Drop>();
            foreach (var l in lists.Rows)
            {
                if (l.Text("source") != source) continue;
                // three draws a list, whatever comes of them: a changed chance does not shift what the later lists give for a seed
                double chance = rng.NextDouble(), pick = rng.NextDouble(), many = rng.NextDouble();
                if (chance >= l.Number("chance")) continue;
                float all = 0f; foreach (var d in drops.Rows) if (d.Text("list") == l.Id) all += d.Number("weight");
                TableRow won = null; double at = pick * all;
                foreach (var d in drops.Rows)
                {
                    if (d.Text("list") != l.Id || d.Number("weight") <= 0f) continue;
                    won = d; at -= d.Number("weight"); if (at < 0.0) break;
                }
                if (won == null) continue;
                int lo = won.Whole("least"), hi = System.Math.Max(lo, won.Whole("most"));
                into.Add(new Drop { Item = won.Text("item"), Count = lo + System.Math.Min(hi - lo, (int)(many * (hi - lo + 1))) });
            }
            return into;
        }
    }
}
