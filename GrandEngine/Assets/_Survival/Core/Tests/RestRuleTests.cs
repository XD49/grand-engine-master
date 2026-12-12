using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // FIRE2-REST: the shared support rule on its own (no physics): what wakes a frozen piece, what lifts it, what it leaves alone
    public sealed class RestRuleTests
    {
        sealed class Fake : IRestPiece
        {
            public string Kind { get; set; } = "log";
            public Vector3 A { get; set; }
            public Vector3 B { get; set; }
            public float RadiusM { get; set; } = 0.05f;
            public bool Frozen { get; set; } = true;
            public bool Held { get; set; }
            public Vector3 Pos => (A + B) * 0.5f;
            public int Settles;
            public void Settle() { Settles++; Frozen = false; }
            public void Lift(float dy) { A += Vector3.up * dy; B += Vector3.up * dy; }
            public float GapBelow(float max) => 0f;
        }
        float floorY;
        RestRule<Fake> Rule(List<Fake> l) => new RestRule<Fake>(l, (x, z) => floorY);
        static Fake Lying(float y) => new Fake { A = new Vector3(-0.5f, y + 0.05f, 0f), B = new Vector3(0.5f, y + 0.05f, 0f) };

        [Test]
        public void GroundDugAwayWakesIt()
        {
            floorY = 0f; var p = Lying(0f); var l = new List<Fake> { p }; var r = Rule(l);
            r.Step(); floorY = -0.1f; r.MarkBox(-1f, -1f, 1f, 1f); r.Step();
            Assert.AreEqual(1, p.Settles); Assert.AreEqual(1, r.Woken);
        }
        [Test]
        public void BenchGroundRisenIntoItWakesIt()
        {
            floorY = 0f; var p = Lying(0f); var l = new List<Fake> { p }; var r = Rule(l);
            r.Step(); floorY = 0.08f; r.MarkBox(-1f, -1f, 1f, 1f); r.Step();
            Assert.AreEqual(1, p.Settles); Assert.AreEqual(0.05f, p.A.y, 1e-5f, "not moved by the rule");
        }
        [Test]
        public void Fire2SnowBuildingUpBuriesIt()
        {
            floorY = 0f; var p = Lying(0f); var l = new List<Fake> { p }; var r = Rule(l); r.Bury = true;
            r.Step(); floorY = 0.15f; r.MarkBox(-1f, -1f, 1f, 1f); r.Step();
            Assert.AreEqual(0, p.Settles); Assert.AreEqual(0.05f, p.A.y, 1e-5f);
        }
        [Test]
        public void Fire2BuriedPieceStaysTillDugFreeThenDrops()
        {
            floorY = 0f; var p = Lying(0f); var l = new List<Fake> { p }; var r = Rule(l); r.Bury = true;
            r.Step(); floorY = 0.15f; r.MarkBox(-1f, -1f, 1f, 1f); r.Step();
            floorY = 0.03f; r.MarkBox(-1f, -1f, 1f, 1f); r.Step();
            Assert.AreEqual(0, p.Settles, "still under the snow: held");
            floorY = -0.1f; r.MarkBox(-1f, -1f, 1f, 1f); r.Step();
            Assert.AreEqual(1, p.Settles, "dug free and the snow under it gone: drops");
        }
        [Test]
        public void SmallChangeOrOutsideTheBoxLeavesItFrozen()
        {
            floorY = 0f; var p = Lying(0f); var l = new List<Fake> { p }; var r = Rule(l);
            r.Step(); floorY = -0.01f; r.MarkBox(-1f, -1f, 1f, 1f); r.Step();
            floorY = -0.5f; r.MarkBox(5f, 5f, 6f, 6f); r.Step();
            Assert.AreEqual(0, p.Settles);
        }
        [Test]
        public void AWokenPieceWakesWhatRestsOnItOnceItMoves()
        {
            floorY = 0f; var low = Lying(0f); var top = new Fake { A = new Vector3(0f, 0.15f, -0.5f), B = new Vector3(0f, 0.15f, 0.5f) };
            var l = new List<Fake> { low, top }; var r = Rule(l);
            r.Step(); r.Wake(low, "test"); r.Step(); Assert.AreEqual(0, top.Settles, "not before it has moved");
            low.A += Vector3.down * 0.02f; low.B += Vector3.down * 0.02f; r.Step();
            Assert.AreEqual(1, top.Settles);
        }
        [Test]
        public void HeldPiecesAreLeftAlone()
        {
            floorY = 0f; var p = Lying(0f); p.Held = true; var l = new List<Fake> { p }; var r = Rule(l);
            r.Step(); floorY = -0.2f; r.MarkBox(-1f, -1f, 1f, 1f); r.Step();
            Assert.AreEqual(0, p.Settles); Assert.AreEqual(0, r.Records);
        }
    }
}
