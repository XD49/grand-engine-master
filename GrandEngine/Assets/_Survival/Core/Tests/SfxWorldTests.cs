using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // SND-PULSE-2: the world factor, the gun-and-machine factor and the low-pass of the one sound player. At their defaults every volume is as before.
    public class SfxWorldTests
    {
        static readonly string[] Ids = { "footstep_snow", "fire_small_loop", "wind_light_loop", "wood_crack", "cloth_pack_open", "death_cold", "rifle_shot_heavy", "bullet_snow", "swarm_legs_loop", "breaker_step", "machine_die", "core_pulse_knock", "bite" };
        static readonly float[] Vols = { 0f, 0.05f, 0.3f, 0.35f, 0.45f, 0.6f, 0.8f, 1f, 1.5f, 3f };
        [TearDown] public void Back() { Sfx.World = 1f; Sfx.Group = 1f; Sfx.LowHz = 0f; }

        [Test] public void DefaultsLeaveEveryVolumeAsBefore()
        {
            Assert.AreEqual(1f, Sfx.World); Assert.AreEqual(1f, Sfx.Group); Assert.AreEqual(0f, Sfx.LowHz); Assert.IsTrue(Sfx.WorldAsEver);
            foreach (var id in Ids) foreach (var v in Vols) Assert.AreEqual(Mathf.Clamp01(v * Sfx.Master), Sfx.Vol(id, v), $"{id} at {v}: exactly the old volume, vol * Master");
        }
        [Test] public void TheWorldGoesSilentAndTheGunAndMachinesKeepTheirOwnFactor()
        {
            Sfx.World = 0f; Sfx.Group = 0.25f; Assert.IsFalse(Sfx.WorldAsEver);
            Assert.AreEqual(0f, Sfx.Vol("footstep_snow", 0.35f)); Assert.AreEqual(0f, Sfx.Vol("wind_light_loop", 1f)); Assert.AreEqual(0f, Sfx.Vol("fire_big_loop", 0.6f));
            Assert.AreEqual(Mathf.Clamp01(1f * Sfx.Master * 0.25f), Sfx.Vol("rifle_shot_heavy", 1f), 1e-6f); Assert.AreEqual(Mathf.Clamp01(0.9f * Sfx.Master * 0.25f), Sfx.Vol("bite", 0.9f), 1e-6f);
            Assert.IsTrue(Sfx.InGroup("swarm_scrabble_wood")); Assert.IsTrue(Sfx.InGroup("breaker_hit")); Assert.IsTrue(Sfx.InGroup("machine_die")); Assert.IsTrue(Sfx.InGroup("reload_end"));
            Assert.IsFalse(Sfx.InGroup("footstep_snow")); Assert.IsFalse(Sfx.InGroup("ice_crack_big")); Assert.IsFalse(Sfx.InGroup("cold_breath")); Assert.IsFalse(Sfx.InGroup(null));
        }
        [Test] public void WorldBackIsTheDefaults()
        {
            Sfx.World = 0.2f; Sfx.Group = 0.25f; Sfx.LowHz = 350f; Sfx.WorldBack();
            Assert.IsTrue(Sfx.WorldAsEver); foreach (var id in Ids) Assert.AreEqual(Mathf.Clamp01(0.7f * Sfx.Master), Sfx.Vol(id, 0.7f));
        }
    }
}
