using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GE.Survival.Core.Tests
{
    // TABLE-READER-1: the reader refuses a bad file whole, names file, line and column, and keeps the last good copy.
    public class TableReaderTests
    {
        static TableSpec Spec() => new TableSpec("t").Text("name", maxLen: 40).Number("kg", 0f, 500f).Whole("stack", 1, 999).List("tags", maxItems: 3, mayBeEmpty: true);
        const string Head = "id,name,kg,stack,tags\n";
        static Table P(string text) => TableReader.Parse(Spec(), text, "t.csv");
        static string Fault(Table t) { Assert.That(t.Refused, Is.True, "refused"); Assert.That(t.Rows, Is.Empty, "a refused file gives no rows"); return t.Faults[0]; }

        [Test]
        public void AGoodFileReads()
        {
            var t = P(Head + "cobble,Cobble,2,50,stone;tool\nflake,Flake,0.1,30,\n");
            Assert.That(t.Refused, Is.False, string.Join("; ", t.Faults)); Assert.That(t.Rows.Count, Is.EqualTo(2));
            Assert.That(t["cobble"].Number("kg"), Is.EqualTo(2f)); Assert.That(t["cobble"].Whole("stack"), Is.EqualTo(50));
            Assert.That(t["cobble"].List("tags"), Is.EqualTo(new[] { "stone", "tool" })); Assert.That(t["flake"].List("tags"), Is.Empty);
        }
        [Test] public void ABadNumber() => Assert.That(Fault(P(Head + "a,A,two,5,\n")), Does.Contain("t.csv").And.Contain("line 2 (id a), column kg").And.Contain("not a number"));
        [Test] public void OverALimit() => Assert.That(Fault(P(Head + "a,A,2,1000,\n")), Does.Contain("line 2 (id a), column stack").And.Contain("outside 1 to 999"));
        [Test] public void ADoubledId() => Assert.That(Fault(P(Head + "a,A,2,5,\nb,B,2,5,\na,C,1,1,\n")), Does.Contain("line 4 (id a), column id").And.Contain("also on line 2"));
        [Test] public void AMissingColumn() => Assert.That(Fault(P("id,name,kg,tags\na,A,2,\n")), Does.Contain("line 1, column stack: missing"));
        [Test] public void AnUnknownColumn() => Assert.That(Fault(P("id,name,kg,stack,tags,colour\na,A,2,5,,red\n")), Does.Contain("line 1, column colour").And.Contain("no such column"));
        [Test] public void AnEmptyFile() { Assert.That(Fault(P("")), Does.Contain("empty")); Assert.That(Fault(P("\r\n  \r\n")), Does.Contain("empty")); }
        [Test]
        public void ABomAndWindowsLineEnds()
        {
            var t = P("\uFEFF" + Head.Replace("\n", "\r\n") + "a,A,2,5,x\r\n"); Assert.That(t.Refused, Is.False, string.Join("; ", t.Faults)); Assert.That(t["a"].Text("name"), Is.EqualTo("A"));
        }
        [Test]
        public void ACommaInsideQuotedText()
        {
            var t = P(Head + "a,\"Stick, spruce\",0.4,20,wood\nb,\"He said \"\"hi\"\"\",1,1,\n"); Assert.That(t.Refused, Is.False, string.Join("; ", t.Faults));
            Assert.That(t["a"].Text("name"), Is.EqualTo("Stick, spruce")); Assert.That(t["b"].Text("name"), Is.EqualTo("He said \"hi\""));
            Assert.That(Fault(P(Head + "a,Stick, spruce,0.4,20,wood\n")), Does.Contain("6 cells, the table has 5 columns"));
        }
        [Test]
        public void ACommaDecimalWindowsRegion()
        {
            var was = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
                var t = P(Head + "a,A,2.5,5,\n"); Assert.That(t.Refused, Is.False, string.Join("; ", t.Faults)); Assert.That(t["a"].Number("kg"), Is.EqualTo(2.5f), "a point is a point in any region");
                Assert.That(Fault(P(Head + "a,A,\"2,5\",5,\n")), Does.Contain("column kg").And.Contain("use a point: 2.5"));
            }
            finally { Thread.CurrentThread.CurrentCulture = was; }
        }
        [Test] public void AWholeNumberWithDecimals() => Assert.That(Fault(P(Head + "a,A,2,5.5,\n")), Does.Contain("column stack").And.Contain("not a whole number"));
        [Test] public void AListTooLong() => Assert.That(Fault(P(Head + "a,A,2,5,w;x;y;z\n")), Does.Contain("column tags").And.Contain("4 items, at most 3"));
        [Test] public void ABadIdAndATextTooLong() { Assert.That(Fault(P(Head + "Big Rock,A,2,5,\n")), Does.Contain("column id")); Assert.That(Fault(P(Head + $"a,{new string('x', 41)},2,5,\n")), Does.Contain("41 letters, at most 40")); }
        [Test] public void OneBadRowRefusesTheWholeFile() { var t = P(Head + "a,A,2,5,\nb,B,-1,5,\nc,C,2,5,\n"); Fault(t); Assert.That(t.Faults.Count, Is.EqualTo(1)); }

        // pairs: a recipe's parts, id:amount split by ; (the ids are not checked against another table)
        static Table PP(string cell) => TableReader.Parse(new TableSpec("r").Pairs("parts", 1f, 99f, maxItems: 3), "id,parts\nr1," + cell + "\n", "r.csv");
        [Test]
        public void PairsRead()
        {
            var t = PP("stick:4;cloth:1"); Assert.That(t.Refused, Is.False, string.Join("; ", t.Faults));
            var p = t["r1"].Pairs("parts"); Assert.That(p.Count, Is.EqualTo(2)); Assert.That(p[0].Key, Is.EqualTo("stick")); Assert.That(p[0].Value, Is.EqualTo(4f)); Assert.That(p[1].Key, Is.EqualTo("cloth"));
            Assert.That(PP(" stick : 4 ; cloth:1 ").Refused, Is.False, "spaces are fine"); Assert.That(PP("").Refused, Is.False, "may be empty");
        }
        [Test] public void PairsADoubledId() => Assert.That(Fault(PP("stick:4;stick:1")), Does.Contain("line 2 (id r1), column parts").And.Contain("stick is named twice"));
        [Test] public void PairsAMissingAmount() { Assert.That(Fault(PP("stick:4;cloth")), Does.Contain("cloth has no amount")); Assert.That(Fault(PP("stick:")), Does.Contain("stick has no amount")); }
        [Test] public void PairsAnAmountOverItsLimit() { Assert.That(Fault(PP("stick:100")), Does.Contain("stick: 100 is outside 1 to 99")); Assert.That(Fault(PP("stick:0")), Does.Contain("outside 1 to 99")); }
        [Test] public void PairsBadAmountsAndIds() { Assert.That(Fault(PP("stick:2.5")), Does.Contain("not a whole number")); Assert.That(Fault(PP("stick:four")), Does.Contain("not a number")); Assert.That(Fault(PP("Big Stick:1")), Does.Contain("not an id")); Assert.That(Fault(PP("a:1;b:1;c:1;d:1")), Does.Contain("4 pairs, at most 3")); }

        [Test]
        public void TheLastGoodCopyIsKeptAfterABadEdit()
        {
            string dir = Path.Combine(Path.GetTempPath(), "ge-table-test-" + System.Guid.NewGuid().ToString("N")), file = Path.Combine(dir, "t.csv"), keep = Path.Combine(dir, "last", "t_last_good.csv");
            Directory.CreateDirectory(dir);
            try
            {
                File.WriteAllText(file, Head + "a,A,2,5,\nb,B,3,6,\n");
                var t1 = TableReader.Load(Spec(), file, keep); Assert.That(t1.Refused, Is.False); Assert.That(File.Exists(keep), "a clean load keeps a copy");
                File.WriteAllText(file, Head + "a,A,2,5,\nb,B,3,6,\nc,C,oops,1,\n");
                LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("t.csv refused: line 4 \\(id c\\), column kg"));
                var t2 = TableReader.Load(Spec(), file, keep);
                Assert.That(t2.Refused, Is.True); Assert.That(t2.LastGood, Is.True, "the last good copy is in use"); Assert.That(t2.Rows.Count, Is.EqualTo(2)); Assert.That(t2["b"].Number("kg"), Is.EqualTo(3f));
                Assert.That(File.ReadAllText(keep), Does.Not.Contain("oops"), "a refused file is never kept");
                File.Delete(keep); LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("t.csv refused"));
                var t3 = TableReader.Load(Spec(), file, keep); Assert.That(t3.Rows, Is.Empty, "no good copy yet: an empty table"); Assert.That(t3.LastGood, Is.False);
            }
            finally { Directory.Delete(dir, true); }
        }

        // REWORK-1 (the materials principle 12-29): an empty Optional cell is NOT SET, never 0 (a 0 harm share = cannot be harmed)
        [Test]
        public void AnEmptyOptionalCellIsNotSetNeverZero()
        {
            var spec = new TableSpec("m").Optional("bullet", 0f, 10f).Optional("parts", 0f, 99f, whole: true).Number("density", 0f, 30000f);
            var t = TableReader.Parse(spec, "id,bullet,parts,density\nwood,,,500\nrock,0,3,2600\n", "m.csv");
            Assert.That(t.Refused, Is.False, string.Join("; ", t.Faults));
            Assert.That(t["wood"].Has("bullet"), Is.False); Assert.That(t["wood"].Has("parts"), Is.False); Assert.That(t["wood"].Has("density"), Is.True);
            Assert.Throws<KeyNotFoundException>(() => t["wood"].Number("bullet"), "reading a cell that is not set refuses, it does not give 0");
            Assert.That(t["rock"].Has("bullet"), Is.True); Assert.That(t["rock"].Number("bullet"), Is.EqualTo(0f), "a written 0 is a 0");
            Assert.That(t["rock"].Whole("parts"), Is.EqualTo(3));
            var bad = TableReader.Parse(spec, "id,bullet,parts,density\nx,11,,1\ny,1,2.5,1\n", "m.csv");
            Assert.That(bad.Refused, Is.True, "a set Optional cell is still checked (limits, whole)"); Assert.That(bad.Faults.Count, Is.EqualTo(2));
        }

        [Test]
        public void TheExampleTableInTheGameFits()
        {
            var t = TableReader.Parse(TableReader.Spec("example"), File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Tables", "example.csv")), "example.csv");
            Assert.That(t.Refused, Is.False, string.Join("; ", t.Faults)); Assert.That(t.Rows.Count, Is.EqualTo(3)); Assert.That(t["test_twig"].Text("name"), Is.EqualTo("Twig, test"));
            Assert.That(t["test_bundle"].Pairs("parts")[0].Key, Is.EqualTo("test_twig")); Assert.That(t["test_bundle"].Pairs("parts")[0].Value, Is.EqualTo(4f));
        }
    }
}
