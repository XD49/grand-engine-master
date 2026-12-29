using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Items.Tests
{
    // LOOT-1 step 2: the drop table as shipped gives what home ordered on 29 Dec, and an item moves by a row alone
    public sealed class DropTableTests
    {
        static Table Load(string name) => TableReader.Load(TableReader.Spec(name), Path.Combine(Application.streamingAssetsPath, "Tables", name + ".csv"), null);
        static Table Text(string name, string csv) { var t = TableReader.Parse(TableReader.Spec(name), csv, name + ".csv"); Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults)); return t; }
        const int Kills = 200000;
        // kills that left the item, and how many of it in all
        static Dictionary<string, (int Kills, int Things)> Many(Table lists, Table drops, string source)
        {
            var rng = new System.Random(5); var n = new Dictionary<string, (int, int)>(); var got = new List<Drop>();
            for (int i = 0; i < Kills; i++) { got.Clear(); foreach (var d in DropTable.Roll(lists, drops, source, rng, got)) { n.TryGetValue(d.Item, out var a); n[d.Item] = (a.Item1 + 1, a.Item2 + d.Count); } }
            return n;
        }

        [Test]
        public void EveryRowNamesAListAndAThingThatAreThere()
        {
            var lists = Load("drop_lists"); var drops = Load("drops"); var things = Load("things"); var items = Resources.Load<ItemTable>("ItemTable");
            Assert.AreEqual(0, lists.Faults.Count + drops.Faults.Count, string.Join(" | ", lists.Faults.Concat(drops.Faults)));
            foreach (var d in drops.Rows)
            {
                Assert.IsTrue(lists.Has(d.Text("list")), $"{d.Id}: list {d.Text("list")}"); Assert.IsTrue(things.Has(d.Text("item")), $"{d.Id}: thing {d.Text("item")}");
                Assert.IsNotNull(items.Row(d.Text("item")), $"{d.Id}: a shape on the ground"); Assert.LessOrEqual(d.Whole("least"), d.Whole("most"), d.Id);
                Assert.AreNotEqual("metal", d.Text("item"), "machines drop no metal"); // home 12-29
            }
            foreach (var l in lists.Rows) Assert.IsTrue(drops.Rows.Any(d => d.Text("list") == l.Id && d.Number("weight") > 0f), $"{l.Id} has something in it");
        }

        [Test]
        public void ASmallMachineLeavesWhatHomeOrdered()
        {
            var n = Many(Load("drop_lists"), Load("drops"), "small_machine"); float Share(params string[] ids) => ids.Sum(x => n[x].Kills) / (float)Kills;
            Assert.AreEqual(1f / 5f, Share("wire", "moving_part"), 0.005f, "common parts: 1 kill in 5");
            Assert.AreEqual(1f / 15f, Share("power_cell"), 0.003f, "a power cell: 1 in 15");
            Assert.AreEqual(1f / 20f, Share("chip", "lens"), 0.003f, "a chip or a lens: 1 in 20 together");
            Assert.Greater((n["wire"].Things + n["moving_part"].Things) / (float)(n["wire"].Kills + n["moving_part"].Kills), 1.5f, "more than one in a common drop");
            Assert.AreEqual(5, n.Count, "nothing else");
        }

        [Test]
        public void TheChargerAlwaysLeavesOneChipOrLens()
        {
            var lists = Load("drop_lists"); var drops = Load("drops"); var rng = new System.Random(9); int chips = 0;
            for (int i = 0; i < 2000; i++) { var g = DropTable.Roll(lists, drops, "charger", rng); Assert.AreEqual(1, g.Count); Assert.AreEqual(1, g[0].Count); Assert.That(g[0].Item, Is.EqualTo("chip").Or.EqualTo("lens")); if (g[0].Item == "chip") chips++; }
            Assert.That(chips, Is.InRange(850, 1150), "both come");
        }

        [Test]
        public void ASeedGivesTheSameThingsAndAnUnknownSourceNothing()
        {
            var lists = Load("drop_lists"); var drops = Load("drops");
            string Run(int seed) { var r = new System.Random(seed); return string.Join(";", Enumerable.Range(0, 200).SelectMany(_ => DropTable.Roll(lists, drops, "small_machine", r)).Select(d => $"{d.Item}{d.Count}")); }
            Assert.AreEqual(Run(3), Run(3)); Assert.AreNotEqual(Run(3), Run(4)); Assert.AreEqual(0, DropTable.Roll(lists, drops, "nobody", new System.Random(1)).Count);
        }

        [Test]
        public void AnItemMovesToAnotherListByItsRowAlone()
        {
            string lists = "id,source,chance\na,s,1\nb,s,0\n"; string drops = "id,list,item,weight,least,most\nx,a,wire,1,3,3\ny,{0},lens,1,1,1\n";
            var off = Many(Text("drop_lists", lists), Text("drops", drops.Replace("{0}", "b")), "s"); Assert.IsFalse(off.ContainsKey("lens")); Assert.AreEqual(3 * Kills, off["wire"].Things);
            var on = Many(Text("drop_lists", lists), Text("drops", drops.Replace("{0}", "a")), "s"); Assert.AreEqual(0.5f, on["lens"].Kills / (float)Kills, 0.01f);
        }
    }
}
