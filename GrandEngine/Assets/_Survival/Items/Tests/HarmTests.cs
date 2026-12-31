using System;
using System.IO;
using GE.Survival.Core;
using NUnit.Framework;

namespace GE.Survival.Items.Tests
{
    // HARM-1 (home 30 Dec): damage = the hit x the target material's share for its kind (switch harm.materials). The proof that today's
    // hits are the same to the bit, off and on: every hit the game deals today (pistol 10, rifle 10, eye x2, the burst's cut, the launcher
    // blast 30 and its widening, the shell 10 and its pierce loss, the axe 30 with no kind) on the machines' and the charger's metal.
    public class HarmTests
    {
        [TearDown] public void Off() { Harm.On = false; }

        static readonly float[] Hits = Make();
        static float[] Make()
        {
            var l = new System.Collections.Generic.List<float> { 10f, 20f, 30f, 10f * 0.7f, 10f * 0.7f * 0.7f, 30f * 1.35f, 10f * 0.6f, 45f, 0.001f, 1e-7f, 5000f };
            var r = new Random(3); for (int i = 0; i < 2000; i++) l.Add((float)(r.NextDouble() * 200.0));
            return l.ToArray();
        }
        static int Bits(float f) => BitConverter.SingleToInt32Bits(f);

        [Test]
        public void EveryMaterialRowTakesTheWholeBulletAndBlastToday()
        {
            var t = TableReader.Load(TableReader.Spec("materials"), Path.Combine(TableReader.Dir, "materials.csv"), null);
            foreach (var id in new[] { "wood", "rock", "ore", "metal", "plank", "plate", "charcoal" })
            {
                Assert.AreEqual(1f, t[id].Number("bullet"), id + " bullet");
                Assert.AreEqual(1f, t[id].Number("blast"), id + " blast");
            }
        }

        [Test]
        public void OffEveryHitIsAsItCame()
        {
            Harm.On = false;
            foreach (var d in Hits) foreach (var k in new[] { Harm.Bullet, Harm.Blast, null })
                Assert.AreEqual(Bits(d), Bits(Harm.Take(d, "metal", k)));
        }

        [Test]
        public void OnWithTodaysSharesEveryHitIsTheSameToTheBit()
        {
            Harm.On = true;
            foreach (var d in Hits)
            {
                Assert.AreEqual(Bits(d), Bits(Harm.Take(d, "metal", Harm.Bullet)), "bullet " + d);
                Assert.AreEqual(Bits(d), Bits(Harm.Take(d, "metal", Harm.Blast)), "blast " + d);
                Assert.AreEqual(Bits(d), Bits(Harm.Take(d, "wood", Harm.Bullet)), "on wood " + d);
            }
        }

        [Test]
        public void AHitWithNoKindTakesShareOneEvenWhenTheColumnsMove()
        {
            Harm.On = true; // the axe today: the old call, no kind
            foreach (var d in Hits) Assert.AreEqual(Bits(d), Bits(Harm.Take(d, "metal", null)));
            Assert.AreEqual(1f, Harm.Share("metal", null));
            Assert.AreEqual(1f, Harm.Share(null, Harm.Bullet), "a target without a material: the whole hit");
        }

        // HARM-2: the axe cuts, the swarm crushes walls (its smash, the cascade, the gnawing); every share 1, so the same to the bit, off and on
        sealed class Wall : IMaterial { public string Material => "plank"; }
        [Test]
        public void CutAndCrushAreOneForEveryMaterialAndChangeNoHit()
        {
            var t = TableReader.Load(TableReader.Spec("materials"), Path.Combine(TableReader.Dir, "materials.csv"), null);
            foreach (var id in new[] { "wood", "rock", "ore", "metal", "plank", "plate", "charcoal" })
            {
                Assert.AreEqual(1f, t[id].Number("cut"), id + " cut");
                Assert.AreEqual(1f, t[id].Number("crush"), id + " crush");
            }
            var wall = new Wall();
            foreach (var on in new[] { false, true })
            {
                Harm.On = on;
                foreach (var d in Hits)
                {
                    Assert.AreEqual(Bits(d), Bits(Harm.Take(d, "metal", Harm.Cut)), $"the axe on metal {d} ({on})");
                    Assert.AreEqual(Bits(d), Bits(Harm.Take(d, wall, Harm.Crush)), $"a crush on a plank wall {d} ({on})");
                    Assert.AreEqual(Bits(d), Bits(Harm.Take(d, (object)null, Harm.Crush)), $"a crush on a cell that names no material {d} ({on})");
                }
                Assert.AreEqual(Bits(1e6f), Bits(Harm.Take(1e6f, wall, Harm.Crush)), "a smash and a cascade stay a sure break");
            }
        }
    }
}
