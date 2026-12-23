using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // WORLD-CW-11 (Lead grant 12-22): a piece marked Alone (the crash's wreck wood) is carried one at a time, in empty arms; every
    // other wood costs what it did, so a normal armful of kindling and sticks is unchanged
    public class ArmfulAloneTests
    {
        static WoodPiece Wreck(WoodFire w, bool alone) { var p = w.MakeOf("branch", 1.8f, 1.1f, 0.1f, Vector3.zero, Vector3.forward * 1.1f); p.Alone = alone; return p; }
        // the arms' own rule (WoodFireHold.ArmOk / ArmFits), on a list of what the arms hold
        static bool Adds(ArmfulSettings a, System.Collections.Generic.List<WoodPiece> hands, WoodPiece p)
        {
            if (hands.Count > 0 && a.CostOf(hands[0]) <= 0) return false; // the hands hold a piece that is carried alone
            if (hands.Count > 0 && a.CostOf(p) <= 0) return false;         // this piece is carried alone: empty arms only
            int load = 0; foreach (var h in hands) load += a.CostOf(h);
            return hands.Count == 0 || load + a.CostOf(p) <= a.budget;
        }

        [Test]
        public void WreckWoodInEmptyArmsIsOnePiece()
        {
            var a = ScriptableObject.CreateInstance<ArmfulSettings>(); var w = new WoodFire(null);
            var first = Wreck(w, true); var second = Wreck(w, true);
            Assert.That(a.CostOf(first), Is.EqualTo(0), "a wreck piece is not an armful piece");
            Assert.That(ArmfulSettings.KgOf(first), Is.LessThan(a.pieceMaxKg), "it is light: the flag, not its weight, keeps it alone");
            var hands = new System.Collections.Generic.List<WoodPiece>();
            Assert.That(Adds(a, hands, first), Is.True, "empty arms take one"); hands.Add(first);
            Assert.That(Adds(a, hands, second), Is.False, "a second wreck piece does not go on top");
            Assert.That(Adds(a, hands, w.Make("stick", 0.1f, Vector3.zero, Vector3.forward * 0.7f)), Is.False, "nor does a stick: the hands hold a piece carried alone");
            Assert.That(a.CostOf(Wreck(w, false)), Is.EqualTo(a.pieceCost), "the same wood without the flag is an armful piece as before (five to the arms)");
        }

        [Test]
        public void ANormalArmfulOfKindlingAndSticksIsUnchanged()
        {
            var a = ScriptableObject.CreateInstance<ArmfulSettings>(); var w = new WoodFire(null);
            WoodPiece Twig() => w.Make("twig", 0.1f, Vector3.zero, Vector3.forward * 0.5f); WoodPiece Stick() => w.Make("stick", 0.1f, Vector3.zero, Vector3.forward * 0.7f);
            Assert.That(a.CostOf(Twig()), Is.EqualTo(1)); Assert.That(a.CostOf(Stick()), Is.EqualTo(3));
            Assert.That(a.CostOf(w.Make("branch", 0.1f, Vector3.zero, Vector3.forward)), Is.EqualTo(6), "a branch");
            Assert.That(a.CostOf(w.Make("trunk", 0.1f, Vector3.zero, Vector3.forward * 2.5f)), Is.EqualTo(0), "a trunk is dragged, as before");
            Assert.That(a.budget, Is.EqualTo(30));
            var hands = new System.Collections.Generic.List<WoodPiece>(); int sticks = 0, twigs = 0;
            for (int i = 0; i < 20; i++) { var p = Stick(); if (!Adds(a, hands, p)) break; hands.Add(p); sticks++; }
            Assert.That(sticks, Is.EqualTo(10), "ten sticks fill the arms");
            hands.Clear(); for (int i = 0; i < 6; i++) hands.Add(Stick());
            for (int i = 0; i < 40; i++) { var p = Twig(); if (!Adds(a, hands, p)) break; hands.Add(p); twigs++; }
            Assert.That(twigs, Is.EqualTo(12), "six sticks and twelve twigs: the same 30 points");
        }
    }
}
