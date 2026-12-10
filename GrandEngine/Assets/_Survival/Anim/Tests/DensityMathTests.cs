using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Anim.Tests
{
    public class DensityMathTests
    {
        [Test]
        public void Pow2Near_PicksTheNearestPowerOfTwo()
        {
            Assert.AreEqual(1024, DensityMath.Pow2Near(790));
            Assert.AreEqual(1024, DensityMath.Pow2Near(1049));
            Assert.AreEqual(2048, DensityMath.Pow2Near(2485));
            Assert.AreEqual(256, DensityMath.Pow2Near(221));
            Assert.AreEqual(32, DensityMath.Pow2Near(5));
        }

        [Test]
        public void Choose_NeverUpscales_SaysWhatIsShort()
        {
            // a 512 bench at 161 px/m wants 512*330/161 = 1049 -> 1024, the source has 512
            var p = DensityMath.Choose(512, 161f, 330f, true, 512);
            Assert.AreEqual(1024, p.Want); Assert.AreEqual(512, p.Have); Assert.IsTrue(p.Short);
            // a 256 campfire at 407 px/m wants 208 -> 256: no shortfall
            p = DensityMath.Choose(256, 407f, 330f, true, 512);
            Assert.AreEqual(256, p.Want); Assert.AreEqual(256, p.Have); Assert.IsFalse(p.Short);
            // ladder mode asks for 512; a 128 pick only has 128
            p = DensityMath.Choose(128, 159f, 330f, false, 512);
            Assert.AreEqual(512, p.Want); Assert.AreEqual(128, p.Have); Assert.IsTrue(p.Short);
        }

        [Test]
        public void PxPerMetre_UnitQuadFullUv_IsTheTextureSize()
        {
            var v = new[] { new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector3(1, 1, 0), new Vector3(0, 1, 0) };
            var uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
            var tri = new[] { 0, 1, 2, 0, 2, 3 };
            float px = DensityMath.PxPerMetre(v, uv, tri, Matrix4x4.identity, 256, 256, out float area, out _, out _);
            Assert.AreEqual(256f, px, 0.5f); Assert.AreEqual(1f, area, 1e-4f);
            // the same quad scaled to 2 m: half the density
            px = DensityMath.PxPerMetre(v, uv, tri, Matrix4x4.Scale(Vector3.one * 2f), 256, 256, out area, out _, out _);
            Assert.AreEqual(128f, px, 0.5f); Assert.AreEqual(4f, area, 1e-3f);
            Assert.AreEqual(64f, DensityMath.At(128f, 256, 128), 1e-4f);
        }
    }
}
