using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    // CHARCOAL-1: the rule alone, no scene
    public class CharcoalRuleTests
    {
        readonly CharcoalSettings set = new CharcoalSettings();
        WoodFire w;
        CharcoalRule rule;
        List<WoodPiece> lumps;

        void Fresh()
        {
            w = new WoodFire(new WoodFireSettings());
            rule = new CharcoalRule(set);
            lumps = new List<WoodPiece>();
        }

        WoodPiece Log(float x, SegState s)
        {
            var p = w.Make("log", 0.1f, new Vector3(x, 0f, 0f), new Vector3(x, 0f, 0.45f));
            w.Pieces.Add(p);
            State(p, s);
            return p;
        }

        static void State(WoodPiece p, SegState s)
        {
            for (int i = 0; i < p.S.Length; i++)
            {
                p.S[i].S = s;
                p.S[i].Charred = true;
            }
        }

        int Look(float now) => rule.Look(w, now, null, (at, dir, kg) => lumps.Add(CharcoalRule.Lump(w, set, at, dir, kg)));

        [Test]
        public void ADeadFiresCharredWoodTurnsToAQuarterOfItsWeight()
        {
            Fresh();
            var a = Log(0f, SegState.Ember);
            var b = Log(0.3f, SegState.Cold);
            float kg = a.Kg + b.Kg;
            Assert.AreEqual(0, Look(0f), "it glows");
            State(a, SegState.Cold);
            Assert.AreEqual(0, Look(59f), "not yet a minute");
            int n = Look(60f);
            Assert.AreEqual(n, lumps.Count);
            Assert.AreEqual(0, w.Pieces.Count, "the logs are gone");
            float coal = 0f;
            foreach (var p in lumps) coal += p.Kg;
            Assert.AreEqual(kg * 0.25f, coal, CharcoalRule.LumpKg(set) * 0.5f + 1e-4f, "to the nearest whole lump");
        }

        [Test]
        public void AFireThatBurntEverythingLeavesNone()
        {
            Fresh();
            var a = Log(0f, SegState.Ember);
            Look(0f);
            for (int i = 0; i < a.S.Length; i++)
            {
                a.S[i].S = SegState.Ash;
                a.S[i].Kg = 0f;
            }
            Assert.AreEqual(0, Look(100f));
        }

        [Test]
        public void CharredWoodCarriedAwayStaysWood()
        {
            Fresh();
            var a = Log(0f, SegState.Ember);
            Look(0f);
            State(a, SegState.Cold);
            a.Held = true;
            Look(10f);
            a.Held = false;
            Assert.AreEqual(0, Look(20f));
            Assert.AreEqual(0, Look(500f));
            Assert.AreEqual(1, w.Pieces.Count);
        }

        [Test]
        public void AGlowNearbyStartsTheWaitAgain()
        {
            Fresh();
            var a = Log(0f, SegState.Ember);
            Look(0f);
            State(a, SegState.Cold);
            var b = Log(1f, SegState.Ember);
            Look(50f);
            State(b, SegState.Cold);
            Assert.AreEqual(0, Look(100f));
            Assert.Greater(Look(111f), 0);
        }

        [Test]
        public void ALoneSticksEndIsTooLittle()
        {
            Fresh();
            var p = w.Make("stick", 0.1f, Vector3.zero, Vector3.forward * 0.7f);
            w.Pieces.Add(p);
            State(p, SegState.Ember);
            Look(0f);
            State(p, SegState.Cold);
            Assert.AreEqual(0, Look(100f));
            Assert.AreEqual(1, w.Pieces.Count, "it stays the charred stick it is");
        }

        [Test]
        public void TheFreshPartOfAPieceStays()
        {
            Fresh();
            var p = w.Make("trunk", 0.1f, Vector3.zero, Vector3.forward * 2.5f);
            w.Pieces.Add(p);
            p.S[0].S = SegState.Ember;
            p.S[0].Charred = true;
            Look(0f);
            p.S[0].S = SegState.Cold;
            float fresh = p.Kg - p.S[0].Kg;
            Assert.Greater(Look(60f), 0);
            Assert.AreEqual(1, w.Pieces.Count);
            Assert.AreEqual(fresh, p.Kg, 1e-4f);
        }

        [Test]
        public void AMatchDoesNotLightALumpAndALumpIsNeverTurnedAgain()
        {
            Fresh();
            var p = CharcoalRule.Lump(w, set, Vector3.zero, Vector3.forward, CharcoalRule.LumpKg(set));
            w.Pieces.Add(p);
            Assert.AreEqual(WoodFire.LightResult.TooThick, w.Light(p, p.Mid, true));
            rule.Dead(p, 0f);
            Assert.AreEqual(0, Look(1000f));
        }

        // the Lead 30 Dec: about twice a log's power a kilo, and it burns longer than a log
        [Test]
        public void ItGivesTwiceALogsPowerAKiloAndBurnsLonger()
        {
            Fresh();
            FuelHeat.Of = kind => kind == CharcoalRule.Kind ? set.heatX : 1f;
            FuelHeat.Thick = kind => kind == CharcoalRule.Kind ? set.burnCm / set.lumpCm : 1f;
            try
            {
                var log = Log(0f, SegState.Burning);
                var lump = CharcoalRule.Lump(w, set, new Vector3(50f, 0f, 0f), Vector3.forward, CharcoalRule.LumpKg(set));
                w.Pieces.Add(lump);
                State(lump, SegState.Burning);
                float cm = lump.Cm;
                float kg = lump.Kg;
                w.Step(0.01f, Vector2.up, 0f);
                float times = Kw(lump) / kg / (Kw(log) / log.Kg);
                Debug.Log($"charcoal against a log: {times:0.00} times the power a kilo, {w.LifeS(lump.FireCm) / w.LifeS(log.FireCm):0.00} times the life");
                Assert.AreEqual(2f, times, 0.2f);
                Assert.Greater(w.LifeS(lump.FireCm), w.LifeS(log.FireCm));
                Assert.AreEqual(set.lumpCm, cm, "its size is its own");
            }
            finally
            {
                FuelHeat.Of = null;
                FuelHeat.Thick = null;
            }
        }
        static float Kw(WoodPiece p)
        {
            float kw = 0f;
            foreach (var g in p.S) kw += g.Kw;
            return kw;
        }

        // the lumps lit on five sticks and on two logs: with the thickness the fire counts now, and with the old one
        [Test]
        public void LumpsStillCatchAndBurnAway() => OnSticks(set.burnCm);
        [Test]
        public void SoDoLumpsAsThickAsTheyAre() => OnSticks(set.lumpCm);

        void OnSticks(float burnCm)
        {
            Fresh();
            FuelHeat.Of = kind => kind == CharcoalRule.Kind ? set.heatX : 1f;
            FuelHeat.Thick = kind => kind == CharcoalRule.Kind ? burnCm / set.lumpCm : 1f;
            try
            {
                for (int k = 0; k < 6; k++)
                {
                    var dir = new Vector3(Mathf.Sin(k * 2.4f), 0f, Mathf.Cos(k * 2.4f));
                    var p = CharcoalRule.Lump(w, set, new Vector3(0f, 0.06f, 0.2f) + dir * 0.1f, dir, CharcoalRule.LumpKg(set));
                    w.Pieces.Add(p);
                    lumps.Add(p);
                }
                Sticks(5);
                float caught = -1f;
                float most = 0f;
                float t = 0f;
                for (int k = 0; k < 100000; k++)
                {
                    w.Step(0.1f, Vector2.up, 0f);
                    t += 0.1f;
                    if (caught < 0f && lumps.Exists(p => p.AnyHot)) caught = t;
                    float kw = 0f;
                    foreach (var p in lumps) kw += Kw(p);
                    most = Mathf.Max(most, kw);
                    if (!w.Pieces.Exists(p => p.AnyHot)) break;
                }
                float left = 0f;
                foreach (var p in lumps) left += p.Kg;
                Debug.Log($"six lumps on five sticks, counted {burnCm} cm thick: the first catches after {caught:0} s, at most {most:0.0} kW, out after {t:0} s, {left:0.00} of {6f * CharcoalRule.LumpKg(set):0.00} kg left");
                Assert.Greater(caught, 0f);
                Assert.Less(left, 0.6f * CharcoalRule.LumpKg(set));
            }
            finally
            {
                FuelHeat.Of = null;
                FuelHeat.Thick = null;
            }
        }

        // the fire's own rule from the match to the lumps: a log with two sticks goes out early and leaves most of the log charred
        [Test]
        public void ARealFireGoesOutAndItsLumpsBurnInTheNextOne()
        {
            Fresh();
            w.Pieces.Add(w.Make("log", 0.1f, new Vector3(0f, 0.05f, 0f), new Vector3(0f, 0.05f, 0.45f)));
            Sticks(2);
            float t = Burn();
            float kg = 0f;
            foreach (var p in w.Pieces) kg += p.Kg;
            Assert.Greater(kg, 0.5f, "charred wood is left");
            Assert.Greater(Look(t + 60f), 0);
            Assert.AreEqual(0, w.Pieces.Count);
            w.Pieces.AddRange(lumps);
            Sticks(5);
            Burn();
            float left = 0f;
            foreach (var p in w.Pieces) if (p.Kind == CharcoalRule.Kind) left += p.Kg;
            Assert.Less(left, 0.1f * lumps.Count * CharcoalRule.LumpKg(set), "the lumps burnt");
        }

        void Sticks(int n)
        {
            for (int i = 0; i < n; i++)
            {
                var d = new Vector3(Mathf.Cos(i * 0.7f), 0f, Mathf.Sin(i * 0.7f)) * 0.35f;
                var c = new Vector3(0f, 0.12f + 0.02f * i, 0.2f);
                var p = w.Make("stick", 0.1f, c - d, c + d);
                w.Pieces.Add(p);
                w.Light(p, p.Mid, false);
            }
        }

        // until nothing glows; the rule looks on every two seconds, as in the game
        float Burn()
        {
            float t = 0f;
            for (int k = 0; k < 100000; k++)
            {
                w.Step(0.1f, Vector2.up, 0f);
                t += 0.1f;
                if (k % 20 == 0) Look(t);
                if (!w.Pieces.Exists(p => p.AnyHot)) break;
            }
            return t;
        }
    }
}
