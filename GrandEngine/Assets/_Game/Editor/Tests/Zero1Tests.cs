using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // ZERO-1 (Coder 3, director 12-10): ring1_fire_only = the stripped build: the fire, the weather, sticks; no making, ore, raids, pistol or build view
    public class Zero1Tests
    {
        [SetUp] public void Up() { Knobs.Reload(); Ring1.OnForTest = 1; Start1.OnForTest = -1; }
        [TearDown] public void Down() { Knobs.Reload(); Ring1.OnForTest = -1; Start1.OnForTest = -1; Start1.Reset(); Weather.Reset(); IsoCamera.SetMode(ViewMode.Third); }

        [Test] public void ShipsOff_AndTheOneLineImpliesTheSet()
        {
            Assert.IsFalse(Ring1FireOnly.On, "ships 0");
            Assert.IsFalse(Campfire.Shrinks);
            Knobs.Set(Knobs.FireOnlyKey, 1f);
            Assert.IsTrue(Ring1FireOnly.On);
            foreach (var (k, v) in Knobs.FireOnlySet) Assert.AreEqual(v, Knobs.Get(k, -9f), k);
            Assert.AreEqual(Knobs.Get("ring1_zero_drain_k", 0f), Knobs.Get("ring1_warm_drain_k", 0f), "trip length: the zero drain takes the place");
            Assert.AreEqual(Knobs.Get("ring1_zero_night_cold", 0f), Knobs.Get("ring1_wx_night_cold", 0f));
            Assert.IsTrue(Campfire.Shrinks); Assert.IsTrue(Ring1FarShapes.On);
        }

        [Test] public void NothingIsMade_NoRaids_NoBuildView()
        {
            Knobs.Set(Knobs.FireOnlyKey, 1f); Start1.Reset();
            foreach (var r in Craft.Parts) Assert.IsFalse(Ring1Make.Shows(r), r.id);
            Assert.IsTrue(Start1.RaidsHeld, "raids held for good");
            Assert.AreEqual(0, Ring1Enemy.Spawn(3, Vector3.zero).Count);
            Assert.AreEqual(0, OrePatches.Generate(1).Count);
            foreach (var r in Craft.Builds) Assert.IsFalse(Ring1Make.Shows(r), r.id);
            IsoCamera.SetMode(ViewMode.Build);
            Assert.AreNotEqual(ViewMode.Build, IsoCamera.Mode);
        }

        [Test] public void TheFireShowsItsTime()
        {
            Knobs.Set("ring1_fire_shrink", 1f);
            float min = Knobs.Get("ring1_fire_shrink_min", 0.35f);
            Assert.AreEqual(1f, Campfire.ShowK(1f), 1e-4f);
            Assert.AreEqual(min, Campfire.ShowK(0f), 1e-4f);
            float half = Campfire.ShowK(0.5f), q = Campfire.ShowK(0.1f);
            Assert.Greater(half, q); Assert.Greater(1f, half); Assert.Greater(q, min);
            Knobs.Set("ring1_fire_shrink", 0f);
            Assert.AreEqual(1f, Campfire.ShowK(0.1f), "off = as before");
        }
    }
}
