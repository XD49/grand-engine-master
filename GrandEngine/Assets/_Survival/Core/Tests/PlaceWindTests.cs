using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // WIND BY PLACE: the calm is the place's own, asked at any place in the same frame; the switch off is the one wind, to the digit
    public sealed class PlaceWindTests
    {
        static readonly Vector3 In = new Vector3(100f, 5f, 0f), Out = new Vector3(700f, 5f, 0f);
        CalmPlace c;
        [SetUp] public void Up() { c = new CalmPlace { Id = "start", FullM = 400f, EdgeM = 200f, NightMs = 2f }; PlaceWind.Add(c); PlaceWind.On = true; }
        [TearDown] public void Down() { PlaceWind.On = false; PlaceWind.Remove(c); PlaceWind.Remove(PlaceWind.Of("start")); PlaceWind.Night(0f, 0f); }

        [Test] public void OffIsTheOneWind() { PlaceWind.Night(1f, 6f); PlaceWind.On = false; foreach (float w in new[] { 0f, 0.37f, 6f, 15.123f }) Assert.AreEqual(w, PlaceWind.At(In, w)); }
        [Test] public void TwoPlacesInOneFrame() { PlaceWind.Night(1f, 6f); Assert.AreEqual(2f, PlaceWind.At(In, 6f), 1e-4f); Assert.AreEqual(6f, PlaceWind.At(Out, 6f)); }
        // the night scene's own climb from the dusk wind: in the place it must be the same climb to the place's own strength, not a cap
        [Test] public void TheClimbIsTheSameLength()
        {
            for (int s = 0; s <= 32; s++) { float k = s / 32f, world = Mathf.Lerp(0.5f, 6f, k); PlaceWind.Night(k, 6f); Assert.AreEqual(Mathf.Lerp(0.5f, 2f, k), PlaceWind.At(In, world), 1e-4f, $"{s} s in"); }
        }
        [Test] public void GustsStay() { PlaceWind.Night(1f, 6f); Assert.AreEqual(3.5f, PlaceWind.At(In, 7.5f), 1e-4f); }
        [Test] public void DayIsUntouched() { PlaceWind.Night(0f, 6f); Assert.AreEqual(1.3f, PlaceWind.At(In, 1.3f)); }
        [Test] public void TheEdge()
        {
            PlaceWind.Night(1f, 6f); Assert.AreEqual(2f, PlaceWind.At(new Vector3(400f, 0f, 0f), 6f), 1e-4f); Assert.AreEqual(4f, PlaceWind.At(new Vector3(0f, 0f, 500f), 6f), 1e-3f); Assert.AreEqual(6f, PlaceWind.At(new Vector3(600f, 0f, 0f), 6f), 1e-4f);
            Assert.AreEqual(2f, PlaceWind.At(new Vector3(0f, 900f, 0f), 6f), 1e-4f, "the height does not count");
        }
        [Test] public void NeverOverTheWorlds() { PlaceWind.Night(1f, 1f); Assert.AreEqual(1f, PlaceWind.At(In, 1f), 1e-4f); }
        // asked ahead by day: the night to come at two places, the same answer however often, and nothing of it in the wind now
        [Test] public void AskedAheadAtAPlace()
        {
            PlaceWind.Night(0f, 6f); for (int i = 0; i < 100; i++) { Assert.AreEqual(2f, PlaceWind.At(In, 6f, 1f, 6f), 1e-4f); Assert.AreEqual(6f, PlaceWind.At(Out, 6f, 1f, 6f)); }
            Assert.AreEqual(1.3f, PlaceWind.At(In, 1.3f));
        }
        [Test] public void OneRecordForEachId() { PlaceWind.Add(new CalmPlace { Id = "start", NightMs = 3f }); PlaceWind.Night(1f, 6f); Assert.AreEqual(1, PlaceWind.All.Count); Assert.AreEqual(3f, PlaceWind.At(In, 6f), 1e-4f); }
    }
}
