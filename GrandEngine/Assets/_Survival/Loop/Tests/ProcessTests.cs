using System.IO;
using System.Linq;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    // JOB 3b: the processing sheet (Tables/processes.csv) and its rule; the numbers are read from the rows, never written here
    public class ProcessTests
    {
        static Table Load(string name) => TableReader.Parse(TableReader.Spec(name), File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Tables", name + ".csv")), name + ".csv");
        static readonly string[] Bulk = { "log", "plank", "rock", "ore", "metal", "plate", "glow_scrap" }; // HaulStock's bulk materials, by kg

        [Test]
        public void TheSheetLoadsAndEveryRowNamesWhatItTakesAndGives()
        {
            var t = Load("processes"); Assert.That(t.Faults, Is.Empty, string.Join("; ", t.Faults)); Assert.That(t.Refused, Is.False);
            var things = Load("things"); var rows = Process.From(t); Assert.That(rows.Count, Is.EqualTo(t.Rows.Count), "every row is used");
            foreach (var p in rows)
            {
                foreach (var id in new[] { p.In, p.Out })
                    Assert.That(p.ByKg ? Bulk.Contains(id) : things.Has(id), Is.True, $"{p.Id}: {id} is {(p.ByKg ? "a bulk material" : "a row of things.csv")}");
                if (p.Hold.Length > 0) Assert.That(things.Has(p.Hold), Is.True, $"{p.Id}: the hand holds {p.Hold}, a row of things.csv");
                Assert.That(p.OutAmount, Is.GreaterThan(0f), $"{p.Id}: something comes out");
            }
        }

        [Test]
        public void PlanksAreSawnAtTheSawingPlaceFromLogsByWeightAndPlateAtTheFireWithTheHammer()
        {
            var rows = Process.From(Load("processes"));
            var pl = Process.Of(rows, Process.SawingPlace, ""); Assert.That(pl, Is.Not.Null); Assert.That(pl.In, Is.EqualTo("log")); Assert.That(pl.Out, Is.EqualTo("plank")); Assert.That(pl.ByKg, Is.True);
            Assert.That(Process.Of(rows, Process.Fire, ""), Is.Null, "no process at a fire with an empty hand");
            Assert.That(Process.Of(rows, Process.Fire, "axe"), Is.Null, "nor with the axe");
            var pt = Process.Of(rows, Process.Fire, "hammer"); Assert.That(pt, Is.Not.Null); Assert.That(pt.In, Is.EqualTo("metal")); Assert.That(pt.Out, Is.EqualTo("plate")); Assert.That(pt.ByKg, Is.False);
            Assert.That(pl.OutFor(pl.InAmount * 1.5f), Is.EqualTo(pl.OutAmount * 1.5f).Within(1e-4f), "a log is sawn whole: the planks are its kg times out/in");
            Assert.That(pt.OutFor(99f), Is.EqualTo(pt.OutAmount), "by number: always out_amount");
            Assert.That(pl.Enough(pl.InAmount - 0.5f, out var why), Is.False); StringAssert.Contains("kg of log", why);
            Assert.That(pl.Enough(pl.InAmount, out why), Is.True); Assert.That(why, Is.Empty);
            Assert.That(pt.Enough(pt.InAmount - 1f, out why), Is.False); StringAssert.Contains("in the pack", why);
        }

        [Test]
        public void TheProcessesAreOffByDefault() => Assert.That(LoopProcesses.SwitchOn, Is.False, "make.processes is off: no process anywhere");
    }
}
