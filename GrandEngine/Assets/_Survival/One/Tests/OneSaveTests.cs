using System.IO;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.One.Tests
{
    // S0-SNOW-MERGE: the debug save puts the grid's changes and the whole snow layer back exactly, and only onto the same valley
    public class OneSaveTests
    {
        static GroundData Valley(float bump)
        {
            var g = new GroundData(Vector2.zero, 30, 20, 0.5f);
            for (int j = 0; j < 20; j++) for (int i = 0; i < 30; i++) g.SetGenerated(i, j, Mathf.Sin(i * 0.3f) * bump, 0.4f, GroundKind.FrozenSoil);
            return g;
        }

        [Test]
        public void ASaveComesBackExactly()
        {
            var g = Valley(1f);
            g.ChangeGround(5, 5, -0.3f); g.ChangeIce(7, 3, 0.1f); g.AddSnow(10, 10, 0.25f); g.PackSnow(12, 4, 0.2f, 0.5f); g.SetSnow(2, 2, 0f, 0f);
            var r = new OneSave.Rest { Player = new Vector3(1f, 2f, 3f), Yaw = 45f, Weather = 2, WindDeg = 135f, TimeScale = 10f, FireLit = true, FirePos = new Vector3(4f, 0f, 6f), ClockT = 1234f, ClockPaused = true };
            var ms = new MemoryStream(); OneSave.Write(ms, g, r);
            var loose = (float[])g.LooseLayer.Clone(); var packed = (float[])g.PackedLayer.Clone(); float dug = g.GroundAt(5, 5), ice = g.IceAt(7, 3);
            g.ChangeGround(5, 5, 1f); g.AddSnow(3, 3, 1f); g.ChangeGround(20, 10, 0.5f);
            ms.Position = 0; var back = OneSave.Read(ms, g, out string why);
            Assert.IsNotNull(back, why);
            CollectionAssert.AreEqual(loose, g.LooseLayer); CollectionAssert.AreEqual(packed, g.PackedLayer);
            Assert.AreEqual(dug, g.GroundAt(5, 5), 1e-6f); Assert.AreEqual(ice, g.IceAt(7, 3), 1e-6f);
            Assert.AreEqual(g.BaseGroundAt(20, 10), g.GroundAt(20, 10), 1e-6f, "a change made after the save is gone");
            Assert.AreEqual(r.Player, back.Player); Assert.AreEqual(2, back.Weather); Assert.AreEqual(1234f, back.ClockT); Assert.IsTrue(back.ClockPaused && back.FireLit);
        }

        [Test]
        public void ASaveForAnotherValleyIsRefused()
        {
            var ms = new MemoryStream(); OneSave.Write(ms, Valley(1f), new OneSave.Rest());
            var other = Valley(2f); other.AddSnow(1, 1, 0.3f);
            ms.Position = 0; var back = OneSave.Read(ms, other, out string why);
            Assert.IsNull(back); StringAssert.Contains("another valley", why);
            Assert.AreEqual(0.7f, other.SnowAt(1, 1), 1e-5f, "a refused save changes nothing");
        }
    }
}
