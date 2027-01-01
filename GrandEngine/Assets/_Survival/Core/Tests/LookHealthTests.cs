using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // TREE-HARM: when the look-at's health bar shows, and of what
    public class LookHealthTests
    {
        readonly object tree = new object(), stump = new object();
        static int frame = 100;
        [SetUp] public void Before() { LookHealth.On = true; frame += 10; }
        [TearDown] public void After() => LookHealth.On = false;

        [Test] public void AHarmedThingShowsWhatIsLeft() { LookHealth.Say(tree, Vector3.up, 0.75f, 2f, frame); Assert.IsTrue(LookHealth.Now(frame, out var w, out var at, out float left)); Assert.AreSame(tree, w); Assert.AreEqual(Vector3.up, at); Assert.AreEqual(0.75f, left); }
        [Test] public void AWholeThingAndAFelledOneHaveNone() { LookHealth.Say(tree, default, 1f, 2f, frame); Assert.IsFalse(LookHealth.Now(frame, out _, out _, out _)); LookHealth.Say(tree, default, 0f, 2f, ++frame); Assert.IsFalse(LookHealth.Now(frame, out _, out _, out _)); LookHealth.Say(tree, default, float.NaN, 2f, ++frame); Assert.IsFalse(LookHealth.Now(frame, out _, out _, out _)); }
        [Test] public void ItIsGoneTheFrameHeLooksAway() { LookHealth.Say(tree, default, 0.5f, 2f, frame); Assert.IsFalse(LookHealth.Now(frame + 1, out _, out _, out _)); }
        [Test] public void OfTwoTheNearerInAnyOrder()
        {
            LookHealth.Say(tree, default, 0.5f, 2f, frame); LookHealth.Say(stump, default, 0.3f, 1f, frame); LookHealth.Now(frame, out var a, out _, out _); Assert.AreSame(stump, a);
            frame++; LookHealth.Say(stump, default, 0.3f, 1f, frame); LookHealth.Say(tree, default, 0.5f, 2f, frame); LookHealth.Now(frame, out var b, out _, out _); Assert.AreSame(stump, b);
        }
        [Test] public void AWholeThingInFrontHidesTheBarBehindIt() { LookHealth.Say(tree, default, 0.5f, 2f, frame); LookHealth.Say(stump, default, 1f, 1f, frame); Assert.IsFalse(LookHealth.Now(frame, out _, out _, out _)); }
        [Test] public void OffNothingIsKept() { LookHealth.On = false; LookHealth.Say(tree, default, 0.5f, 2f, frame); LookHealth.On = true; Assert.IsFalse(LookHealth.Now(frame, out _, out _, out _)); }
    }
}
