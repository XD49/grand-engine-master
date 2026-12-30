using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    public class BuildExtrasTests
    {
        // stands in for a bench: refuses past 5 m, else stands
        sealed class Bench : IBuildExtraAt
        {
            public readonly List<Vector3> Stand = new List<Vector3>();
            public string Id => "test_bench";
            public string Name => "TEST BENCH";
            public string Cost => "nothing";
            public Vector3 Size => new Vector3(1.6f, 0.9f, 0.7f);
            public bool Ok(out string why) => throw new InvalidOperationException("an At piece is asked by OkAt");
            public void Set(out string why) => throw new InvalidOperationException("an At piece is set by SetAt");
            public bool Back(out string why) => throw new InvalidOperationException("an At piece is taken by BackAt");
            public bool OkAt(Vector3 foot, float yaw, out string why)
            {
                why = foot.x > 5f ? "too far" : "";
                return why == "";
            }
            public void SetAt(Vector3 foot, float yaw, out string why)
            {
                if (OkAt(foot, yaw, out why)) Stand.Add(foot);
            }
            public bool BackAt(Collider aimed, out string why)
            {
                why = "";
                return false;
            }
        }

        readonly List<string> heard = new List<string>();
        readonly Bench bench = new Bench();

        void OnPlaced(string id, Vector3 at, float yaw) => heard.Add($"placed {id} {at.x:0} {yaw:0}");
        void OnGone(string id, Vector3 at) => heard.Add($"gone {id} {at.x:0}");

        [SetUp]
        public void Listen()
        {
            heard.Clear();
            bench.Stand.Clear();
            BuildExtras.Placed += OnPlaced;
            BuildExtras.Gone += OnGone;
            BuildExtras.All.Add(bench);
        }

        [TearDown]
        public void Leave()
        {
            BuildExtras.Placed -= OnPlaced;
            BuildExtras.Gone -= OnGone;
            BuildExtras.All.Remove(bench);
        }

        // what the builder does with the left mouse
        static bool Left(IBuildExtra e, Vector3 foot, float yaw)
        {
            string why;
            if (e is IBuildExtraAt at) at.SetAt(foot, yaw, out why);
            else e.Set(out why);
            if (!string.IsNullOrEmpty(why)) return false;
            BuildExtras.SayPlaced(e.Id, foot, yaw);
            return true;
        }

        [Test]
        public void ASetThatWorkedIsHeardWithItsIdPlaceAndTurn()
        {
            Assert.IsTrue(Left(bench, new Vector3(3f, 0f, 0f), 90f));
            Assert.AreEqual(1, bench.Stand.Count);
            CollectionAssert.AreEqual(new[] { "placed test_bench 3 90" }, heard);
        }

        [Test]
        public void ARefusedSetIsNotHeard()
        {
            Assert.IsFalse(Left(bench, new Vector3(9f, 0f, 0f), 0f));
            Assert.AreEqual(0, bench.Stand.Count);
            Assert.AreEqual(0, heard.Count);
        }

        [Test]
        public void GoneIsHeard()
        {
            BuildExtras.SayGone(bench.Id, new Vector3(3f, 0f, 0f));
            CollectionAssert.AreEqual(new[] { "gone test_bench 3" }, heard);
        }

        [Test]
        public void SayingItWithNobodyListeningIsFine()
        {
            BuildExtras.Placed -= OnPlaced;
            BuildExtras.Gone -= OnGone;
            Assert.DoesNotThrow(() => BuildExtras.SayPlaced("test_bench", Vector3.zero, 0f));
            Assert.DoesNotThrow(() => BuildExtras.SayGone("test_bench", Vector3.zero));
            Assert.AreEqual(0, heard.Count);
        }
    }
}
