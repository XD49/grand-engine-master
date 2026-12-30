using System.Reflection;
using System.Runtime.Serialization;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // CHARCOAL-1: a fire he has left counts each kind's heat as the near fire does (FuelHeat.Of).
    // The rig is made without Unity: only its fire (W) is asked.
    public class AwayCharcoalTests
    {
        const float HeatX = 2.3f;
        const float ThickX = 2f;

        [TearDown]
        public void End()
        {
            FuelHeat.Of = null;
            FuelHeat.Thick = null;
        }

        static void CharcoalOn()
        {
            FuelHeat.Of = kind => kind == "charcoal" ? HeatX : 1f;
            FuelHeat.Thick = kind => kind == "charcoal" ? ThickX : 1f;
        }

        static WoodFire Fire()
        {
            var w = new WoodFire(new WoodFireSettings());
            // fire.wood_lasts_x of numbers.csv
            w.Set.fuelLastsMul = 3f;
            return w;
        }

        static void Light(WoodFire w, WoodPiece p, float kg)
        {
            for (int i = 0; i < p.S.Length; i++)
            {
                if (kg > 0f)
                {
                    p.S[i].Kg = kg / p.S.Length;
                    p.S[i].Kg0 = kg / p.S.Length;
                }
                p.S[i].S = SegState.Burning;
                p.S[i].Heat = 1f;
                p.S[i].Charred = true;
            }
            w.Pieces.Add(p);
        }

        static WoodFire Lumps(int n)
        {
            var w = Fire();
            for (int k = 0; k < n; k++)
            {
                var a = new Vector3(k % 4 * 0.09f, 0.03f, k / 4 * 0.23f);
                Light(w, w.MakeOf("charcoal", 6f, 0.2f, 0f, a, a + Vector3.forward * 0.2f), 0.1414f);
            }
            return w;
        }

        static WoodFire Wood()
        {
            var w = Fire();
            for (int k = 0; k < 3; k++)
            {
                var a = new Vector3(k * 0.14f, 0.05f, 0f);
                Light(w, w.Make("log", 0f, a, a + Vector3.forward * 0.45f), 0f);
            }
            for (int k = 0; k < 3; k++)
            {
                var a = new Vector3(k * 0.1f, 0.13f, 0f);
                Light(w, w.Make("stick", 0f, a, a + Vector3.forward * 0.45f), 0f);
            }
            return w;
        }

        static void Near(WoodFire w, float seconds)
        {
            int n = Mathf.RoundToInt(seconds / 0.1f);
            for (int k = 0; k < n; k++) w.Step(0.1f, Vector2.up, 0f);
        }

        static (float kg, float kw, int flames) Now(WoodFire w)
        {
            float kg = 0f;
            float kw = 0f;
            int flames = 0;
            foreach (var p in w.Pieces)
            {
                foreach (var g in p.S)
                {
                    if (g.S != SegState.Burning && g.S != SegState.Ember) continue;
                    kg += g.Kg;
                    kw += g.Kw;
                    if (g.S == SegState.Burning) flames++;
                }
            }
            return (kg, kw, flames);
        }

        // the page as it leaves the window at 100 s, through the save's own floats so nothing is shared with the live fire
        static (WoodFireRig rig, WoodFireRig.FrozenPage page) Leave(WoodFire w)
        {
            var f = new WoodFireRig.FrozenPage { FrozenAt = 100.0, ClockT = 300f };
            f.Pieces.AddRange(w.Pieces);
            var now = Now(w);
            f.Fires.Add(new WoodFireRig.FrozenFire { At = new Vector3(0.14f, 0.05f, 0.2f), Kw = now.kw, WoodKg = now.kg });
            var rig = (WoodFireRig)FormatterServices.GetUninitializedObject(typeof(WoodFireRig));
            typeof(WoodFireRig).GetProperty("W").SetValue(rig, w);
            return (rig, rig.Decode(WoodFireRig.Encode(f)));
        }

        static (float kg, float kw, int flames) Back((WoodFireRig rig, WoodFireRig.FrozenPage page) left, double awayS)
        {
            var m = typeof(WoodFireRig).GetMethod("CatchUp", BindingFlags.Instance | BindingFlags.NonPublic);
            m.Invoke(left.rig, new object[] { left.page, Vector3.zero, 100.0, 100.0 + awayS });
            var w = Fire();
            w.Pieces.AddRange(left.page.Pieces);
            return Now(w);
        }

        [Test]
        public void WoodLeftAndReturnedToIsAsBeforeToTheLastBit()
        {
            var w = Wood();
            Near(w, 300f);
            var a = Leave(w);
            double dies = a.page.DiesAt;
            var plain = Back(a, 900.0);
            CharcoalOn();
            var b = Leave(w);
            double dies2 = b.page.DiesAt;
            var with = Back(b, 900.0);
            Debug.Log($"wood away 900 s: {plain.kg:R} kg {plain.kw:R} kW {plain.flames} flames, dies at {dies:R}");
            Assert.That(plain.kg, Is.GreaterThan(0f), "it still burns when he is back");
            Assert.That(dies2, Is.EqualTo(dies), "its end");
            Assert.That(with.kg, Is.EqualTo(plain.kg), "its weight");
            Assert.That(with.kw, Is.EqualTo(plain.kw), "its heat");
            Assert.That(with.flames, Is.EqualTo(plain.flames), "its flames");
        }

        [Test]
        public void CharcoalLeftAndReturnedToMatchesOneHeStayedBeside()
        {
            CharcoalOn();
            foreach (float awayS in new[] { 10f, 600f, 1800f, 3000f })
            {
                var w = Lumps(15);
                Near(w, 300f);
                var at = Now(w);
                var left = Leave(w);
                double dies = left.page.DiesAt - 100.0;
                var away = Back(left, awayS);
                Near(w, awayS);
                var near = Now(w);
                Debug.Log($"charcoal {awayS:0} s: left at {at.kg:0.00} kg {at.kw:0.0} kW {at.flames} flames; beside {near.kg:0.000} kg {near.kw:0.00} kW {near.flames} flames; away {away.kg:0.000} kg {away.kw:0.00} kW {away.flames} flames; its end after {dies:0} s");
                // the away fire moves in 2 s steps and keeps the draught it was left with: near its end it drifts a little
                float share = awayS > 1800f ? 0.15f : 0.02f;
                Assert.That(away.kg, Is.EqualTo(near.kg).Within(share * near.kg), $"{awayS:0} s: its weight");
                Assert.That(away.kw, Is.EqualTo(near.kw).Within(share * near.kw), $"{awayS:0} s: its heat");
                Assert.That(away.flames, Is.EqualTo(near.flames), $"{awayS:0} s: its flames");
            }
        }
    }
}
