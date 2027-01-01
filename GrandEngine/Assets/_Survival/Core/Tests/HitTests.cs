using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // ITEM-BASE-1: a hit that names the player reaches every target, also one that never heard of players
    public class HitTests
    {
        class Old : IHit
        {
            public float Took;
            public bool Weak;
            public void Hit(float dmg, Vector3 point, bool weakPoint)
            {
                Took += dmg;
                Weak = weakPoint;
            }
        }

        sealed class Asks : Old, IHit
        {
            public string Kind;
            public int By = -1;
            public ulong With;
            public bool OwnSums => true;
            void IHit.Hit(float dmg, Vector3 point, bool weakPoint, string kind, int player, ulong weapon)
            {
                Kind = kind;
                By = player;
                With = weapon;
                Hit(dmg, point, weakPoint);
            }
        }

        [Test]
        public void ATargetThatDoesNotAskTakesTheHitAsBefore()
        {
            var t = new Old();
            ((IHit)t).Hit(3f, Vector3.zero, true, "bullet", 1, 7);
            Assert.AreEqual(3f, t.Took);
            Assert.IsTrue(t.Weak);
            Assert.IsFalse(((IHit)t).OwnSums, "the gun doubles for it, as today");
        }

        [Test]
        public void ATargetThatAsksHearsWhoAndWithWhat()
        {
            var t = new Asks();
            ((IHit)t).Hit(3f, Vector3.zero, false, "cut", 1, 7);
            Assert.AreEqual((3f, "cut", 1, 7ul), (t.Took, t.Kind, t.By, t.With));
            Assert.IsTrue(((IHit)t).OwnSums);
        }
    }
}
