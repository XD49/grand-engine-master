using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // ENV-ALL: every walker is fed the same world by WalkerEnv (no hand feeding, no exemption); two bodies at the same place read
    // the same wind, cold and hurt and get the same wind and load factors; a body behind a wall reads less wind.
    public class EnvAllTests
    {
        // a stand-in world: 15 m/s toward -z, sheltered behind a wall at z > 10; -20 C air; a fire at the origin hurts within 1 m
        sealed class TestWorld : IEnvSource
        {
            public int Reads;
            public void Read(Walker w, Vector3 feet, ref EnvReading e)
            {
                Reads++;
                float shelter = feet.z > 10f ? 0.8f : 0f, tall = w.Settings != null ? w.Settings.height / 1.8f : 1f;
                e.Fed = true; e.OpenWindMs = 15f * tall; e.Shelter = shelter; e.WindMs = e.OpenWindMs * (1f - shelter); e.Wind = new Vector2(0f, -e.WindMs);
                e.AirC = -20f; e.ChillC = e.WindMs * 0.8f; e.FeltC = e.AirC - e.ChillC;
            }
        }
        sealed class TestFire : IEnvSource
        {
            public void Read(Walker w, Vector3 feet, ref EnvReading e) { if (new Vector2(feet.x, feet.z).magnitude < 1f) e.HurtPerS += 5f; }
        }

        static Walker Body(string name, Vector3 at, float height = 1.8f)
        {
            var go = new GameObject(name); go.AddComponent<CharacterController>(); var w = go.AddComponent<Walker>();
            w.Settings = new WalkerSettings { height = height }; go.transform.position = at; return w;
        }

        [Test] public void EveryWalkerIsFedTheSameWorldAndSlowedByTheSameRule()
        {
            var world = new TestWorld(); var fire = new TestFire(); WalkerEnv.Add(world); WalkerEnv.Add(fire);
            var player = Body("player", new Vector3(0f, 0f, 0f)); var enemy = Body("enemy capsule", new Vector3(0.3f, 0f, 0f));
            var hidden = Body("behind the wall", new Vector3(0f, 0f, 12f));
            try
            {
                foreach (var w in new[] { player, enemy, hidden }) WalkerEnv.Feed(w);
                Assert.AreEqual(3, world.Reads, "every walker asked the world once");
                Assert.IsTrue(enemy.Env.Fed, "the non-player walker is fed too");
                Assert.AreEqual(player.Env.WindMs, enemy.Env.WindMs, 1e-5f); Assert.AreEqual(player.Env.FeltC, enemy.Env.FeltC, 1e-5f);
                Assert.AreEqual(player.Wind, enemy.Wind, "the wind MoveBody reads is set for both");
                Assert.AreEqual(5f, enemy.Env.HurtPerS, 1e-5f, "the fire hurts any body standing in it, by the fire's own rule");
                Assert.AreEqual(0f, hidden.Env.HurtPerS, 1e-5f);
                Assert.Less(hidden.Env.WindMs, player.Env.WindMs * 0.5f, "shelter counts at each body's own place");

                // the same wind and load factors: the rule reads only the body's wind, its way and its load
                var r = new WindLoadRules(); player.SetLoad(this, 20f); enemy.SetLoad(this, 20f);
                float pw = MoveRules.WindShare(r, MoveRules.Headwind(player.Wind, Vector3.forward)), ew = MoveRules.WindShare(r, MoveRules.Headwind(enemy.Wind, Vector3.forward));
                Assert.AreEqual(pw, ew, 1e-5f); Assert.Less(ew, 0.9f, "a 15 m/s headwind slows the enemy as much as the player");
                Assert.AreEqual(MoveRules.LoadShare(r, player.CarriedKg), MoveRules.LoadShare(r, enemy.CarriedKg), 1e-5f);
                Assert.Greater(MoveRules.WindShare(r, MoveRules.Headwind(hidden.Wind, Vector3.forward)), ew, "behind the wall it walks easier");
            }
            finally { WalkerEnv.Remove(world); WalkerEnv.Remove(fire); foreach (var w in new[] { player, enemy, hidden }) Object.DestroyImmediate(w.gameObject); }
        }

        [Test] public void DifferencesComeFromTheBodysOwnSettingsNotFromSkipping()
        {
            var world = new TestWorld(); WalkerEnv.Add(world);
            var man = Body("man", Vector3.zero); var dog = Body("short animal", new Vector3(1f, 0f, 0f), 0.9f);
            try
            {
                WalkerEnv.Feed(man); WalkerEnv.Feed(dog);
                Assert.IsTrue(dog.Env.Fed); Assert.Less(dog.Env.WindMs, man.Env.WindMs, "a short body stands lower in the wind: its own profile, the same rule");
            }
            finally { WalkerEnv.Remove(world); Object.DestroyImmediate(man.gameObject); Object.DestroyImmediate(dog.gameObject); }
        }

        [Test] public void WithNoWorldNothingIsOverwritten()
        {
            var w = Body("alone", Vector3.zero);
            try { w.Wind = new Vector2(3f, 0f); if (WalkerEnv.SourceCount == 0) { WalkerEnv.Feed(w); Assert.AreEqual(new Vector2(3f, 0f), w.Wind); Assert.IsFalse(w.Env.Fed); } }
            finally { Object.DestroyImmediate(w.gameObject); }
        }
    }
}
