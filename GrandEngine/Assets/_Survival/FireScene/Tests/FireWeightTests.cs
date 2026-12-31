using GE.Survival.Core;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-WEIGHT-1 (the director 30 Dec: "Fire uses the drawn weight"): with haul.one_weight on the fire counts each wood piece as thick as it
    // is drawn, so its wood is the drawn weight, and the pack reads that same number. Off: the fire as before, to the bit.
    public class FireWeightTests
    {
        float woodWas; bool oneWas, fatWas; System.Func<WoodPiece, float> radiusWas;
        [SetUp] public void Keep() { woodWas = SizeLook.Wood; oneWas = ArmfulSettings.OneWeight; fatWas = WoodFire.FatSticksOn; radiusWas = WoodFireRig.RadiusHook; }
        [TearDown] public void Back() { SizeLook.Wood = woodWas; ArmfulSettings.OneWeight = oneWas; WoodFire.FatSticksOn = fatWas; WoodFireRig.RadiusHook = radiusWas; }

        static float Kg(WoodPiece p) { float k = 0f; foreach (var s in p.S) k += s.Kg; return k; }
        static WoodFire Fire(out WoodPiece stick, out WoodPiece log, out WoodPiece rock)
        {
            var f = new WoodFire(new WoodFireSettings());
            stick = f.Make("stick", 0.1f, Vector3.zero, Vector3.right * 0.7f); log = f.Make("log", 0.1f, Vector3.forward, Vector3.forward + Vector3.right * 0.45f);
            rock = f.MakeOf("rock", 10f, 0.1f, 0f, Vector3.back, Vector3.back + Vector3.right * 0.1f);
            f.Pieces.Add(stick); f.Pieces.Add(log); f.Pieces.Add(rock); return f;
        }

        [Test]
        public void OffTheFireCountsEveryPieceAsBefore()
        {
            ArmfulSettings.OneWeight = false; SizeLook.Wood = 2f; WoodFireRig.RadiusHook = p => p.Kind == "stick" ? 1.6f : 1f;
            var f = Fire(out var stick, out var log, out _); float s0 = Kg(stick), l0 = Kg(log);
            foreach (var k in WoodFire.Kinds) Assert.AreEqual(WoodFire.FireK(k.kind), WoodFire.FireKOf(new WoodPiece { Kind = k.kind, Cm = k.cm }), k.kind);
            f.Step(0.1f, Vector2.right, 2f);
            Assert.AreEqual(s0, Kg(stick), 0f, "a cold stick keeps its wood with the switch off");
            Assert.AreEqual(l0, Kg(log), 0f, "a cold log keeps its wood with the switch off");
            Assert.AreEqual(stick.Cm, stick.FireCm, 0f);
        }

        [Test]
        public void OnTheFireWoodIsTheDrawnWeightAndThePackReadsIt()
        {
            SizeLook.Wood = 2f; WoodFireRig.RadiusHook = p => p.Kind == "stick" ? 1.6f : 1f;
            ArmfulSettings.OneWeight = false;
            var f = Fire(out var stick, out var log, out var rock); float s0 = Kg(stick), l0 = Kg(log), r0 = Kg(rock), drawnStick = ArmfulSettings.DrawnKg(stick); // the drawn weight the pack read before the fire held it
            ArmfulSettings.OneWeight = true;
            f.Step(0.1f, Vector2.right, 2f);
            Assert.AreEqual(s0 * 3.2f * 3.2f, Kg(stick), s0 * 1e-4f, "the stick holds its drawn wood (x2 x1.6, squared)");
            Assert.AreEqual(l0 * 4f, Kg(log), l0 * 1e-4f, "the log holds its drawn wood (x2, squared)");
            Assert.AreEqual(r0, Kg(rock), 0f, "a stone is drawn as the fire counts it and stays");
            Assert.AreEqual(3.2f * stick.Cm, stick.FireCm, 1e-4f, "the fire counts the stick as thick as it is drawn");
            Assert.AreEqual(Kg(stick) + stick.S[0].Water * stick.S.Length, ArmfulSettings.KgOf(stick), 1e-6f, "one weight: the pack reads the fire's own wood");
            Assert.AreEqual(s0 + stick.S[0].Water / (3.2f * 3.2f) * stick.S.Length, ArmfulSettings.FireKg(stick), s0 * 1e-4f, "the one-hand check keeps the old count (OneWeightTests)");
            Assert.AreEqual(drawnStick, ArmfulSettings.KgOf(stick), drawnStick * 1e-4f, "the weight the pack had before is the weight the fire holds now");
            Assert.AreEqual(1f, ArmfulSettings.DrawnK("stick", stick), 1e-6f);
            ArmfulSettings.OneWeight = false;
            f.Step(0.1f, Vector2.right, 2f);
            Assert.AreEqual(s0, Kg(stick), s0 * 1e-5f, "switched off again, a cold stick takes back its old wood");
        }

        // a piece made with the switch on (cut by the axe, broken in the hand, picked up before any fire step) holds its drawn wood at once
        [Test]
        public void OnAPieceIsMadeWithItsDrawnWood()
        {
            SizeLook.Wood = 2f; WoodFireRig.RadiusHook = p => p.Kind == "stick" ? 1.6f : 1f;
            ArmfulSettings.OneWeight = false; var f = new WoodFire(new WoodFireSettings());
            float thin = Kg(f.Make("stick", 0.1f, Vector3.zero, Vector3.right * 0.7f)), thinRock = Kg(f.MakeOf("rock", 10f, 0.1f, 0f, Vector3.back, Vector3.back + Vector3.right * 0.1f));
            ArmfulSettings.OneWeight = true;
            var stick = f.Make("stick", 0.1f, Vector3.zero, Vector3.right * 0.7f); f.Pieces.Add(stick);
            Assert.AreEqual(thin * 3.2f * 3.2f, Kg(stick), thin * 1e-4f, "made on: the drawn wood, before any fire step");
            Assert.AreEqual(thinRock, Kg(f.MakeOf("rock", 10f, 0.1f, 0f, Vector3.back, Vector3.back + Vector3.right * 0.1f)), 0f, "a stone as before");
            float kg = Kg(stick); f.Step(0.1f, Vector2.right, 2f);
            Assert.AreEqual(kg, Kg(stick), 0f, "the first fire step finds nothing to change");
        }

        [Test]
        public void WoodThatBurnsKeepsWhatItHasWhenTheSwitchMoves()
        {
            SizeLook.Wood = 2f; WoodFireRig.RadiusHook = null; ArmfulSettings.OneWeight = false;
            var f = Fire(out var stick, out _, out _);
            for (int i = 0; i < stick.S.Length; i++) { var g = stick.S[i]; g.S = SegState.Burning; g.Heat = 1f; g.Charred = true; stick.S[i] = g; }
            float kg0 = 0f; foreach (var s in stick.S) kg0 += s.Kg0;
            ArmfulSettings.OneWeight = true; f.Step(0.1f, Vector2.right, 2f);
            float kg1 = 0f; foreach (var s in stick.S) kg1 += s.Kg0;
            Assert.AreEqual(kg0, kg1, 0f, "a burning stick is not given new wood");
        }
    }
}
