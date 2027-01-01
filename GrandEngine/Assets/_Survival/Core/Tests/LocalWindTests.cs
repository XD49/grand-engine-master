using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    public sealed class LocalWindTests
    {
        [Test] public void OneRecordForEachId()
        {
            var a = new LocalWind { Id = "t/1" }; var b = new LocalWind { Id = "t/1" }; var c = new LocalWind { Id = "t/2" }; int n = LocalWinds.All.Count;
            try { LocalWinds.Add(a); LocalWinds.Add(a); LocalWinds.Add(b); LocalWinds.Add(c); Assert.AreEqual(n + 2, LocalWinds.All.Count); Assert.AreSame(b, LocalWinds.Of("t/1")); }
            finally { LocalWinds.Remove(a); LocalWinds.Remove(b); LocalWinds.Remove(c); }
            Assert.AreEqual(n, LocalWinds.All.Count); Assert.IsNull(LocalWinds.Of("t/1"));
        }
        [Test] public void BlowsOutwardStrongestAtItsRing()
        {
            var w = new LocalWind { At = new Vector3(10f, 50f, 20f), RadiusM = 6f, Ms = 16f };
            Assert.AreEqual(16f, w.Over(new Vector3(16f, 0f, 20f)).x, 0.01f); Assert.AreEqual(-16f, w.Over(new Vector3(10f, 0f, 14f)).y, 0.01f);
            Assert.Less(w.Over(new Vector3(20f, 0f, 20f)).magnitude, 16f); Assert.AreEqual(0f, w.Over(new Vector3(28f, 0f, 20f)).magnitude, 1e-4f); Assert.AreEqual(0f, w.Over(w.At).magnitude, 1e-4f);
        }
        [Test] public void TheSourceSaysItsOwnHeights()
        {
            var w = new LocalWind { RadiusM = 6f }; Assert.AreEqual(1f, w.Low); w.HeightM = 12f; Assert.AreEqual(0.5f, w.Low, 1e-4f); w.HeightM = 18f; Assert.AreEqual(0f, w.Low, 1e-4f);
            w.FullWallM = 22f; w.LowWallM = 45f; w.HeightM = 21f; Assert.AreEqual(1f, w.Low); w.HeightM = 33.5f; Assert.AreEqual(0.5f, w.Low, 1e-4f); w.HeightM = 60f; Assert.AreEqual(0f, w.Low);
        }
    }
}
