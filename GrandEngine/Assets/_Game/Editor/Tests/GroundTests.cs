using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // TERR-1 (Coder 3): one ground function; the flat game stays at 0 exactly
    public class GroundTests
    {
        static float Hill(float x, float z) => 0.5f * x + 2f; // a plain slope: 26.6 degrees, rising to +x
        [SetUp] public void Up() { Knobs.Reload(); Ground.Clear(); }
        [TearDown] public void Down() { Ground.Clear(); Knobs.Reload(); }

        [Test] public void Knob_ships_off() => Assert.AreEqual(0f, Knobs.Get("ring1_ground_on", 1f));
        [Test] public void Flat_game_is_zero_exactly()
        {
            Assert.IsFalse(Ground.On);
            Assert.AreEqual(0f, Ground.Y(12.3f, -45.6f)); Assert.AreEqual(Vector3.up, Ground.Normal(3f, 4f)); Assert.AreEqual(0f, Ground.SlopeDeg(3f, 4f));
            Assert.AreEqual(new Vector3(7f, 0f, -3f), Grid.ToWorld(new Vector2Int(7, -3)));
            var p = new Vector3(1f, 0.75f, 2f); Assert.AreEqual(p, Ground.Lift(p)); Assert.AreEqual(new Vector3(1f, 0.2f, 2f), Ground.Snap(p, 0.2f));
        }
        [Test] public void A_source_with_the_knob_off_is_still_flat()
        {
            Ground.Use(Hill); Knobs.Set("ring1_ground_on", 0f);
            Assert.IsFalse(Ground.On); Assert.AreEqual(0f, Ground.Y(10f, 0f));
            Assert.AreEqual(new Vector3(10f, 0f, 4f), Grid.ToWorld(new Vector2Int(10, 4)));
        }
        [Test] public void Knob_on_with_a_source_gives_the_hill()
        {
            Ground.Use(Hill); Knobs.Set("ring1_ground_on", 1f);
            Assert.IsTrue(Ground.On); Assert.AreEqual(7f, Ground.Y(10f, 0f), 1e-5f); Assert.AreEqual(7f, Ground.Y(new Vector3(10f, 99f, 0f)), 1e-5f);
            Assert.AreEqual(7f, Grid.ToWorld(new Vector2Int(10, 4)).y, 1e-5f);
            Assert.AreEqual(7.75f, Ground.Lift(new Vector3(10f, 0.75f, 0f)).y, 1e-5f); Assert.AreEqual(7.2f, Ground.Snap(new Vector3(10f, 50f, 0f), 0.2f).y, 1e-5f);
            var n = Ground.Normal(10f, 0f); Assert.Less(n.x, 0f, "the normal leans downhill"); Assert.AreEqual(0f, n.z, 1e-5f);
            Assert.AreEqual(26.565f, Ground.SlopeDeg(10f, 0f), 0.01f);
        }
        [Test] public void Knob_on_without_a_source_is_flat_and_clear_goes_back()
        {
            Knobs.Set("ring1_ground_on", 1f); Assert.IsFalse(Ground.On); Assert.AreEqual(0f, Ground.Y(10f, 0f));
            Ground.Use(Hill); Assert.AreEqual(7f, Ground.Y(10f, 0f), 1e-5f);
            Ground.Clear(); Assert.AreEqual(0f, Ground.Y(10f, 0f)); Assert.IsFalse(Ground.On);
        }
        [Test] public void Walk_speed_is_full_on_the_flat_game_and_the_source_s_on_hills()
        {
            Ground.Use(Hill); Knobs.Set("ring1_ground_on", 0f); Ground.SpeedSrc = (p, d) => 0.5f;
            Assert.AreEqual(1f, Ground.Speed(Vector3.zero, Vector3.forward), "knob off: full speed");
            Knobs.Set("ring1_ground_on", 1f); Assert.AreEqual(0.5f, Ground.Speed(Vector3.zero, Vector3.forward));
            Ground.Clear(); Assert.AreEqual(1f, Ground.Speed(Vector3.zero, Vector3.forward)); Assert.IsNull(Ground.SpeedSrc);
        }
        [Test] public void The_terrain_scene_is_there_and_a_raider_s_view_and_drops_stay_flat_with_the_knob_off()
        {
            Assert.IsTrue(System.IO.File.Exists("Assets/_Game/Scenes/Ring1_Terrain.unity"), "Scenes/Ring1_Terrain.unity");
            Ground.Use(Hill); Knobs.Set("ring1_ground_on", 0f);
            Assert.AreEqual(new Vector3(10f, 0.3f, 2f), Ground.Lift(new Vector3(10f, 0.3f, 2f)), "knob off: Lift changes nothing");
            Assert.AreEqual(new Vector3(10f, 0f, 2f), Ground.Snap(new Vector3(10f, 0f, 2f)), "knob off: Snap is height 0");
        }
        [Test] public void The_knob_is_read_again_when_knobs_change()
        {
            Ground.Use(Hill); Knobs.Set("ring1_ground_on", 1f); Assert.AreEqual(7f, Ground.Y(10f, 0f), 1e-5f);
            Knobs.Set("ring1_ground_on", 0f); Assert.AreEqual(0f, Ground.Y(10f, 0f));
        }
    }
}
