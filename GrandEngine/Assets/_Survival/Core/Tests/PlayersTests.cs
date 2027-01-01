using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GE.Survival.Core.Tests
{
    // CO-OP-BASE-1, step 1: the list of players with more than one in it. The game has one; these hold for the day it has two.
    public class PlayersTests
    {
        sealed class Mark { public int N = -9; }

        readonly List<GameObject> made = new List<GameObject>();
        int meWas;

        static MethodInfo ResetMethod => typeof(Players).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic);
        static void Clear() => ResetMethod.Invoke(null, null);

        Walker Body(Vector3 at)
        {
            var go = new GameObject("test player");
            go.transform.position = at;
            go.AddComponent<CharacterController>();
            made.Add(go);
            return go.AddComponent<Walker>();
        }

        [SetUp]
        public void Before()
        {
            meWas = SaveParts.Me;
            SaveParts.Me = 0;
            Clear();
        }

        [TearDown]
        public void After()
        {
            foreach (var go in made)
                if (go)
                    Object.DestroyImmediate(go);
            made.Clear();
            Clear();
            SaveParts.Me = meWas;
        }

        [Test]
        public void Nobody_stands_and_his_parts_are_there()
        {
            Assert.IsTrue(Players.Local == null);
            Assert.AreEqual(0, Players.All.Count);
            Assert.AreEqual(-9, Players.Mine.Of<Mark>().N);
            CollectionAssert.AreEqual(new[] { 0 }, Players.Ids);
        }

        [Test]
        public void Two_players_are_found_by_number_and_kept_in_order()
        {
            var second = Players.Add(1, Body(Vector3.right * 10f), null);
            var first = Players.Add(0, Body(Vector3.zero), new PlayerView());
            CollectionAssert.AreEqual(new[] { first, second }, Players.All);
            Assert.AreSame(first, Players.Local);
            Assert.AreSame(second, Players.ById(1));
            Assert.IsTrue(Players.ById(2) == null);
            Assert.IsTrue(first.IsLocal && !second.IsLocal && second.View == null);
        }

        [Test]
        public void Parts_are_kept_apart_and_outlive_the_body()
        {
            Players.Mine.Of<Mark>().N = 5;
            var body = Body(Vector3.zero);
            var p = Players.Add(0, body, new PlayerView());
            Assert.AreEqual(5, p.Parts.Of<Mark>().N);
            Assert.AreEqual(-9, Players.PartsOf(1).Of<Mark>().N);
            Object.DestroyImmediate(body.gameObject);
            Assert.IsTrue(Players.Local == null);
            Assert.AreEqual(5, Players.Mine.Of<Mark>().N);
            CollectionAssert.AreEqual(new[] { 0, 1 }, Players.Ids);
        }

        [Test]
        public void A_given_component_is_null_once_destroyed()
        {
            Assert.IsNull(Players.Mine.Get<Walker>());
            var body = Body(Vector3.zero);
            Players.Mine.Give(body);
            Assert.AreSame(body, Players.Mine.Get<Walker>());
            Object.DestroyImmediate(body.gameObject);
            Assert.IsNull(Players.Mine.Get<Walker>());
        }

        [Test]
        public void Nearest_and_near()
        {
            var a = Players.Add(0, Body(Vector3.zero), new PlayerView());
            var b = Players.Add(1, Body(Vector3.right * 10f), null);
            Assert.AreSame(a, Players.Nearest(Vector3.right * 4f));
            Assert.AreSame(b, Players.Nearest(Vector3.right * 6f));
            Assert.AreSame(a, Players.Nearest(Vector3.right * 5f));
            Assert.AreSame(b, Players.Nearest(Vector3.zero, p => p.Id == 1));
            Assert.IsTrue(Players.Nearest(Vector3.zero, p => false) == null);
            var into = new List<PlayerHandle> { null };
            Players.Near(Vector3.zero, 9.9f, into);
            CollectionAssert.AreEqual(new[] { a }, into);
            Players.Near(Vector3.zero, 10f, into);
            CollectionAssert.AreEqual(new[] { a, b }, into);
        }

        [Test]
        public void A_second_body_under_one_number_is_an_error_and_takes_the_place()
        {
            Players.Add(0, Body(Vector3.zero), new PlayerView());
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("^Players: number 0 has a body already"));
            var later = Players.Add(0, Body(Vector3.right), new PlayerView());
            CollectionAssert.AreEqual(new[] { later }, Players.All);
        }

        [Test]
        public void Aim_of_another_PCs_player_is_the_one_sent()
        {
            var p = Players.Add(1, Body(Vector3.zero), null);
            p.AimSent = new Ray(Vector3.up, Vector3.right);
            Assert.AreEqual(Vector3.up, p.Aim.origin);
            Assert.AreEqual(Vector3.right, p.Aim.direction);
        }

        [Test]
        public void The_maker_zero_stays_the_worlds() => Assert.AreEqual(1, Players.MakerOf(0));

        [Test]
        public void The_reset_clears_all_and_carries_the_start_up_mark()
        {
            Players.Add(0, Body(Vector3.zero), new PlayerView());
            Players.Mine.Of<Mark>().N = 5;
            Players.PartsOf(3);
            Clear();
            Assert.AreEqual(0, Players.All.Count);
            Assert.AreEqual(-9, Players.Mine.Of<Mark>().N);
            CollectionAssert.AreEqual(new[] { 0 }, Players.Ids);
            var mark = ResetMethod.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>();
            Assert.AreEqual(RuntimeInitializeLoadType.SubsystemRegistration, mark.loadType);
        }
    }
}
