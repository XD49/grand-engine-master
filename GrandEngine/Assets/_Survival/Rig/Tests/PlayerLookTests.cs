using NUnit.Framework;
using UnityEngine;
using Slot = GE.Survival.Rig.BodyLookSet.Slot;
using Piece = GE.Survival.Rig.BodyLookSet.Piece;

namespace GE.Survival.Rig.Tests
{
    // SUIT-IN-1: the colours, whose they are, and which pieces are drawn
    public class PlayerLookTests
    {
        static readonly Vector3 Orange = new Vector3(0.86f, 0.30f, 0.05f), Slate = new Vector3(0.22f, 0.27f, 0.33f);

        [Test]
        public void HalfGreyTintLeavesThePaint()
        {
            for (int i = 0; i < 256; i++)
            {
                var c = TintRule.One(new Color32((byte)i, 90, 200, 7), 255, Vector3.one * 0.5f);
                Assert.AreEqual(i, c.r, 1); Assert.AreEqual(90, c.g, 1); Assert.AreEqual(200, c.b, 1); Assert.AreEqual(7, c.a);
            }
        }

        [Test]
        public void BlackMaskTakesNoTint()
        {
            var a = new Color32(31, 32, 33, 255);
            Assert.AreEqual(a, TintRule.One(a, 0, Orange));
        }

        [Test]
        public void TintIsCountedInLinearLight()
        {
            // 188 is 0.503 in linear light; x 0.25 x 2 = 0.2514, which is 137 again. Counted on the stored numbers it would be 94
            var c = TintRule.One(new Color32(188, 188, 188, 255), 255, Vector3.one * 0.25f);
            Assert.AreEqual(137, c.r, 1);
            // half a mask is half way in linear light: 0.503 x 0.75 = 0.377 = 165
            Assert.AreEqual(165, TintRule.One(new Color32(188, 188, 188, 255), 128, Vector3.one * 0.25f).r, 1);
            Assert.AreEqual(255, TintRule.One(new Color32(250, 250, 250, 255), 255, Vector3.one).r, "never over white");
        }

        [Test]
        public void TheHeadCoverFollowsTheSuitUntilChosen()
        {
            var s = new BodyLookSettings(); var l = new PlayerLook();
            Assert.AreEqual(s.Suit, l.CapNow(s));
            l.SuitTint = Slate; Assert.AreEqual(Slate, l.SuitNow(s)); Assert.AreEqual(Slate, l.CapNow(s));
            l.CapTint = Orange; Assert.AreEqual(Slate, l.SuitNow(s)); Assert.AreEqual(Orange, l.CapNow(s));
            l.SuitTint = null; l.CapTint = null; s.capR = s.capG = s.capB = 0.1f; Assert.AreEqual(Vector3.one * 0.1f, l.CapNow(s));
        }

        [Test]
        public void OnePlayersLookIsNotAnothers()
        {
            var a = Core.Players.PartsOf(901).Of<PlayerLook>(); var b = Core.Players.PartsOf(902).Of<PlayerLook>();
            int was = b.Version; a.SuitTint = Slate; a.Head = "";
            Assert.IsNull(b.SuitTint); Assert.AreEqual(PlayerLook.Knit, b.Head); Assert.AreEqual(was, b.Version);
            Assert.AreSame(a, Core.Players.PartsOf(901).Of<PlayerLook>());
            a.SuitTint = null; a.Head = PlayerLook.Knit;
        }

        [Test]
        public void EveryChangeIsSeen()
        {
            var l = new PlayerLook(); int v = l.Version;
            l.Head = ""; l.Eyes = null; l.SuitTint = Slate; l.CapTint = Slate;
            Assert.AreEqual(v + 4, l.Version); Assert.AreEqual("", l.Eyes);
        }

        static string Drawn(PlayerLook l)
        {
            var set = ScriptableObject.CreateInstance<BodyLookSet>();
            set.pieces = new[] { new Piece { id = "suit", slot = Slot.Always }, new Piece { id = "bare", slot = Slot.BareHead }, new Piece { id = PlayerLook.Knit, slot = Slot.Head }, new Piece { id = "other", slot = Slot.Head }, new Piece { id = PlayerLook.Band, slot = Slot.Eyes } };
            string s = ""; foreach (var p in set.pieces) if (set.Shown(p, l)) s += p.id + " ";
            Object.DestroyImmediate(set); return s.Trim();
        }

        [Test]
        public void ACoveredHeadHidesTheBareOne()
        {
            Assert.AreEqual($"suit {PlayerLook.Knit} {PlayerLook.Band}", Drawn(new PlayerLook()));
            Assert.AreEqual($"suit other {PlayerLook.Band}", Drawn(new PlayerLook { Head = "other" }));
            Assert.AreEqual($"suit {PlayerLook.Knit}", Drawn(new PlayerLook { Eyes = "" }));
        }

        static string HandsAndFeet(PlayerLook l)
        {
            var set = ScriptableObject.CreateInstance<BodyLookSet>();
            set.pieces = new[] { new Piece { id = "bare hands", slot = Slot.BareHands }, new Piece { id = "gloves", slot = Slot.Hands }, new Piece { id = "mitts", slot = Slot.Hands }, new Piece { id = "bare feet", slot = Slot.BareFeet }, new Piece { id = "boots", slot = Slot.Feet } };
            string s = ""; foreach (var p in set.pieces) if (set.Shown(p, l)) s += p.id + ","; Object.DestroyImmediate(set); return s;
        }

        [Test]
        public void HeStartsBareHandedAndBarefootAndAWornPieceHidesTheBarePart()
        {
            var l = new PlayerLook(); Assert.AreEqual("bare hands,bare feet,", HandsAndFeet(l));
            l.Hands = "gloves"; Assert.AreEqual("gloves,bare feet,", HandsAndFeet(l)); l.Hands = "mitts"; l.Feet = "boots"; Assert.AreEqual("mitts,boots,", HandsAndFeet(l));
            l.Hands = "gloves"; l.Feet = "gloves"; Assert.AreEqual("gloves,bare feet,", HandsAndFeet(l), "a glove is no boot"); l.Hands = "not made yet"; l.Feet = null; Assert.AreEqual("bare hands,bare feet,", HandsAndFeet(l));
            int v = l.Version; l.Hands = "not made yet"; l.Feet = ""; Assert.AreEqual(v, l.Version, "the same again is no change");
        }

        [Test]
        public void ABareHeadHasNoGogglesAndAnUnknownIdNeverLeavesAHole()
        {
            Assert.AreEqual("suit bare", Drawn(new PlayerLook { Head = "" }));
            Assert.AreEqual("suit bare", Drawn(new PlayerLook { Head = "HEAD.NOT.MADE_YET" }));
        }

        [Test] public void The_lamps_light_starts_at_its_lens_in_his_own_axes()
        {
            var own = Quaternion.Euler(0f, 90f, 0f); var (at, turn) = LampSeat.Place(own, Vector3.one * 2f, new Vector3(0f, 0.18f, 0.15f), new Vector3(0f, -0.1f, 1f));
            Assert.Less((at - new Vector3(0.3f, 0.36f, 0f)).magnitude, 1e-5f); // his ahead is the bone's +x here; two bone units to a metre
            var front = Quaternion.Inverse(own) * (turn * Vector3.forward); Assert.Less(front.y, -0.09f); Assert.Greater(front.y, -0.11f); Assert.Greater(front.z, 0.98f); // it points a little down
        }

        [Test] public void The_head_light_shows_only_while_he_wears_it_and_the_same_again_is_no_change()
        {
            var set = ScriptableObject.CreateInstance<BodyLookSet>(); var p = new BodyLookSet.Piece { id = PlayerLook.HeadLight, slot = BodyLookSet.Slot.Lamp }; set.pieces = new[] { p }; var l = new PlayerLook();
            Assert.IsFalse(set.Shown(p, l)); l.Lamp = PlayerLook.HeadLight; Assert.IsTrue(set.Shown(p, l)); l.Head = l.Eyes = ""; Assert.IsTrue(set.Shown(p, l));
            int v = l.Version; l.Lamp = PlayerLook.HeadLight; Assert.AreEqual(v, l.Version); l.Lamp = null; Assert.IsFalse(set.Shown(p, l)); Object.DestroyImmediate(set);
        }
    }
}
