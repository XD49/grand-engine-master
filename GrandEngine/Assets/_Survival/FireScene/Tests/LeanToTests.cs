using GE.Survival.FireScene.Build;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // LEAN-TO 1: the lean-to as data (the Lead's counts 12-13), the order rule, what fits, the collapse rule
    public class LeanToTests
    {
        static LeanTo Flat() => new LeanTo(Vector3.zero, 0f, (x, z) => 0f);
        static Slot S(LeanTo lt, SlotRole r, int n) { foreach (var s in lt.Slots) if (s.Role == r && n-- == 0) return s; return null; }
        static void FillAll(LeanTo lt, SlotRole r) { int id = 100; foreach (var s in lt.Slots) if (s.Role == r) s.Piece = id++; }

        [Test]
        public void HasTheLeadsCounts()
        {
            var lt = Flat();
            Assert.AreEqual(2, lt.Count(SlotRole.Post)); Assert.AreEqual(1, lt.Count(SlotRole.Ridge));
            Assert.AreEqual(6, lt.Count(SlotRole.Pole)); Assert.AreEqual(12, lt.Count(SlotRole.Cover));
            foreach (var s in lt.Slots) Assert.AreEqual(s.LenM, Vector3.Distance(s.A, s.B), 1e-4f, s.Role.ToString());
        }

        [Test]
        public void PolesLeanFromTheRidgeToTheGroundBehind()
        {
            var lt = Flat(); var ridge = S(lt, SlotRole.Ridge, 0);
            foreach (var s in lt.Slots)
            {
                if (s.Role != SlotRole.Pole) continue;
                Assert.AreEqual(0f, s.A.y, 1e-4f); Assert.Greater(s.A.z, 1.1f); Assert.Less(s.A.z, 1.6f);
                Assert.Less(s.B.z, 0f, "it sticks out past the ridge in front");
                float atRidge = Mathf.Lerp(s.A.y, s.B.y, Mathf.InverseLerp(s.A.z, s.B.z, 0f));
                Assert.AreEqual(ridge.A.y + LeanTo.RidgeR + LeanTo.PoleR, atRidge, 0.01f, "it rests on the ridge");
            }
        }

        [Test]
        public void OrderPostsRidgePolesCover()
        {
            var lt = Flat();
            Assert.IsTrue(lt.Allowed(S(lt, SlotRole.Post, 0))); Assert.IsFalse(lt.Allowed(S(lt, SlotRole.Ridge, 0)));
            FillAll(lt, SlotRole.Post); Assert.IsTrue(lt.Allowed(S(lt, SlotRole.Ridge, 0))); Assert.IsFalse(lt.Allowed(S(lt, SlotRole.Pole, 0)));
            FillAll(lt, SlotRole.Ridge); Assert.IsTrue(lt.Allowed(S(lt, SlotRole.Pole, 0))); Assert.IsFalse(lt.Allowed(S(lt, SlotRole.Cover, 0)));
            S(lt, SlotRole.Pole, 0).Piece = 1; S(lt, SlotRole.Pole, 1).Piece = 2; Assert.IsFalse(lt.Allowed(S(lt, SlotRole.Cover, 0)));
            S(lt, SlotRole.Pole, 2).Piece = 3; Assert.IsTrue(lt.Allowed(S(lt, SlotRole.Cover, 0)), "the cover from 3 poles");
            Assert.IsFalse(lt.WallOn); S(lt, SlotRole.Pole, 3).Piece = 4; Assert.IsTrue(lt.WallOn, "the wall from 4 poles");
        }

        [Test]
        public void FitsLongEnoughAndThickEnough()
        {
            var lt = Flat(); var post = S(lt, SlotRole.Post, 0);
            Assert.AreEqual(LeanTo.Why.Fits, lt.Check(post, new HeldWood { LenM = 1.4f, Cm = 8f }));
            Assert.AreEqual(LeanTo.Why.Fits, lt.Check(post, new HeldWood { LenM = 2.5f, Cm = 20f }), "longer and thicker fits (trimmed)");
            Assert.AreEqual(LeanTo.Why.TooShort, lt.Check(post, new HeldWood { LenM = 1.3f, Cm = 9f }));
            Assert.AreEqual(LeanTo.Why.TooThin, lt.Check(post, new HeldWood { LenM = 1.6f, Cm = 5f }));
            Assert.AreEqual(LeanTo.Why.Hot, lt.Check(post, new HeldWood { LenM = 1.6f, Cm = 9f, Hot = true }));
            Assert.AreEqual(LeanTo.Why.NotYet, lt.Check(S(lt, SlotRole.Ridge, 0), new HeldWood { LenM = 3f, Cm = 9f }));
            post.Piece = 7; Assert.AreEqual(LeanTo.Why.Full, lt.Check(post, new HeldWood { LenM = 1.6f, Cm = 9f }));
        }

        [Test]
        public void ALostPostBringsDownEverythingAbove()
        {
            var lt = Flat(); FillAll(lt, SlotRole.Post); FillAll(lt, SlotRole.Ridge); FillAll(lt, SlotRole.Pole); FillAll(lt, SlotRole.Cover);
            Assert.AreEqual(0, lt.Unsupported().Count);
            S(lt, SlotRole.Pole, 0).Piece = -1; S(lt, SlotRole.Pole, 1).Piece = -1; S(lt, SlotRole.Pole, 2).Piece = -1;
            Assert.AreEqual(0, lt.Unsupported().Count, "three poles still hold the cover");
            S(lt, SlotRole.Pole, 3).Piece = -1;
            Assert.AreEqual(12, lt.Unsupported().Count, "under 3 poles the cover comes down");
            FillAll(lt, SlotRole.Pole); S(lt, SlotRole.Post, 1).Piece = -1;
            Assert.AreEqual(1 + 6 + 12, lt.Unsupported().Count, "a post out: the ridge, the poles and the cover");
        }

        [Test]
        public void SnowFillsBottomUpSpillsSidewaysAndMelts()
        {
            var lt = Flat(); FillAll(lt, SlotRole.Post); FillAll(lt, SlotRole.Ridge); FillAll(lt, SlotRole.Pole);
            Assert.AreEqual(0f, lt.PanelBlock(2, 0), "no cross pieces: nothing holds snow, nothing blocks");
            Assert.AreEqual(0.05f, lt.AddSnow(2, 0.05f), 1e-6f, "no cross pieces: the load falls through");
            FillAll(lt, SlotRole.Cover);
            Assert.AreEqual(LeanTo.LatticeShare, lt.PanelBlock(2, 0), 1e-6f, "bare lattice blocks a little");
            float cap = lt.PanelCapM3;
            Assert.AreEqual(0f, lt.AddSnow(2, cap * 0.5f), 1e-6f);
            Assert.AreEqual(0.5f, lt.SnowFill[2], 1e-4f, "the bottom panel first"); Assert.AreEqual(0f, lt.SnowFill[LeanTo.SnowCols + 2]);
            lt.AddSnow(2, cap * 1.5f);
            Assert.AreEqual(1f, lt.SnowFill[2], 1e-4f); Assert.AreEqual(1f, lt.SnowFill[LeanTo.SnowCols + 2], 1e-4f, "then the top one");
            lt.AddSnow(2, cap);
            Assert.AreEqual(0.5f, lt.SnowFill[1], 1e-4f, "full: it spills to both sides"); Assert.AreEqual(0.5f, lt.SnowFill[3], 1e-4f);
            Assert.AreEqual(LeanTo.LatticeShare + (1f - LeanTo.LatticeShare) * (LeanTo.OwnShare + (1f - LeanTo.OwnShare) * lt.SnowShare), lt.PanelBlock(2, 0), 1e-5f, "a full panel in a part-filled wall: the wind goes round it");
            Assert.Less(lt.PanelBlock(0, 0), lt.PanelBlock(2, 0), "an empty panel beside it lets more through");
            float left = lt.AddSnow(0, cap * 20f);
            Assert.AreEqual(1f, lt.SnowShare, 1e-4f); Assert.Greater(left, 0f, "the frame full: the rest slides off");
            Assert.AreEqual(1f, lt.PanelBlock(2, 0), 1e-5f, "the whole wall full: it blocks all of it");
            Assert.AreEqual(0f, lt.Melt(2, 0, LeanTo.MeltFromC, 60f), "at the threshold nothing melts");
            Assert.Greater(lt.Melt(2, 0, LeanTo.MeltFromC + 30f, 60f), 0f, "hotter melts"); Assert.Less(lt.SnowFill[2], 1f);
            Assert.AreEqual(lt.ColFill(4) * LeanTo.SnowRows * cap, lt.DropColumn(4), 1e-5f); Assert.AreEqual(0f, lt.ColFill(4));
        }
    }
}
