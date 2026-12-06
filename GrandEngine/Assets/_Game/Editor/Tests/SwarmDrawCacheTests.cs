using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // PC1 QA 12-06: a second Play session in the same editor threw MissingReferenceException in Swarm.Draw every frame:
    // the static Materials from the first session were destroyed but the cache still held them. Now a destroyed one is remade.
    public class SwarmDrawCacheTests
    {
        [TearDown] public void Down() => Swarm.ResetDrawCache();

        [Test]
        public void ADestroyedBodyMaterial_IsMadeAgain_AndTheResetHookClearsTheCache()
        {
            var first = Swarm.Body;
            Assert.IsTrue(first, "made on first use");
            Object.DestroyImmediate(first); // what leaving Play did to it
            var again = Swarm.Body;
            Assert.IsTrue(again, "a destroyed material is made again, not drawn with");
            Assert.AreNotSame(first, again);
            Swarm.ResetDrawCache();
            Assert.AreNotSame(again, Swarm.Body, "the Play-start hook starts a fresh cache");
        }
    }
}
