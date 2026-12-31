using System.IO;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Frame.Tests
{
    // BUILD-1: the two sheets as they lie in the project read clean, name only words the build system knows, and give the count wood's numbers.
    public class FrameSheetTests
    {
        static Table Read(string name)
        {
            var spec = TableReader.Spec(name); Assert.That(spec, Is.Not.Null, name + " is defined");
            var t = TableReader.Load(spec, Path.Combine(Application.streamingAssetsPath, "Tables", name + ".csv"), null);
            Assert.That(t.Refused, Is.False, string.Join("; ", t.Faults)); return t;
        }

        [Test]
        public void ThePieceSheetIsSound()
        {
            var t = Read(FrameSheet.Pieces);
            Assert.That(FrameSheet.Faults(t), Is.Empty);
            foreach (var id in new[] { "wall", "floor", "stair", "column_2", "beam", "brace", "rock_block", "door", "window" }) Assert.That(t.Has(id), Is.True, id);
            Assert.That(t["wall"].Whole("health"), Is.EqualTo(60), "today's wall"); Assert.That(t["wall"].Whole("cost"), Is.EqualTo(3)); Assert.That(t["wall"].Text("pay"), Is.EqualTo("stick"));
            Assert.That(t["wall"].Whole("steps"), Is.EqualTo(2), "a wall is 1 m: two steps of 0.5 m"); Assert.That(t["half_wall"].Whole("steps"), Is.EqualTo(1));
            Assert.That(t["floor"].Whole("cost"), Is.EqualTo(2), "today's floor unit"); Assert.That(t["wall"].Number("wind_share"), Is.LessThan(1f), "a stick wall lets wind through (director, 31 Dec)"); Assert.That(t["plank_wall"].Number("wind_share"), Is.EqualTo(1f), "a plank wall is wind-tight"); Assert.That(t["plank_wall"].Whole("health"), Is.GreaterThan(t["wall"].Whole("health")), "stick is the weaker tier"); Assert.That(t["floor"].Number("wind_share"), Is.EqualTo(0f), "a floor shelters nothing today"); foreach (var r in t.Rows) if (r.Text("tier") == "stick") Assert.That(r.Number("kg"), Is.EqualTo(0f), r.Id + ": a stick piece is paid by count"); else if (r.Text("tier") == "plank") Assert.That(r.Number("kg"), Is.GreaterThan(0f), r.Id + ": a plank piece is paid by weight");
            foreach (var r in t.Rows) if (r.Text("kind") != "camp") Assert.That(FrameSheet.CountsAs(r.Text("kind"), out _), Is.True, r.Id + " has a place in the count"); // a camp thing (bench, box, hearth) is its owner's: only its cost is read
        }

        [Test]
        public void EveryMaterialIsOneOfTheGames()
        {
            var materials = Read("materials"); var pieces = Read(FrameSheet.Pieces); var reach = Read(FrameSheet.Reach);
            foreach (var r in pieces.Rows) Assert.That(materials.Has(r.Text("material")), Is.True, $"{r.Id}: material {r.Text("material")} is a row of materials.csv");
            foreach (var r in reach.Rows) Assert.That(materials.Has(r.Id), Is.True, $"frame_reach {r.Id} is a row of materials.csv");
            Assert.That(reach.Has("wood"), Is.True, "wood has its reach row");
        }

        [Test]
        public void WoodsNumbersAreTheDecidedOnes()
        {
            var n = FrameSheet.Numbers(Read(FrameSheet.Reach)["wood"]);
            Assert.That(n.FlatSquares, Is.EqualTo(1)); Assert.That(n.BeamM, Is.EqualTo(4)); Assert.That(n.StackM, Is.EqualTo(8)); Assert.That(n.WallSquares, Is.EqualTo(1));
            Assert.That(n.BracedMost, Is.EqualTo(3)); Assert.That(n.KneeLine, Is.EqualTo(2)); Assert.That(n.BothEnds, Is.EqualTo(1)); Assert.That(n.WallCostHalves, Is.EqualTo(3));
        }

        [Test]
        public void TheSwitchIsOffAndInTheList()
        {
            Assert.That(SheetRows.Switches, Has.Member("grid.frame"));
            Assert.That(FrameSwitch.On, Is.False, "grid.frame is off unless his file turns it on");
        }
    }
}
