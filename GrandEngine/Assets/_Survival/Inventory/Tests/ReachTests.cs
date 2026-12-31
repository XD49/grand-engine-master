using System.Collections.Generic;
using GE.Survival.Inventory.Make;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Inventory.Tests
{
    // PACK-WINDOW-1 step 2: the one reach question, paying at the start, giving back on cancel, the queue that waits out of reach.
    public sealed class ReachTests
    {
        sealed class World : IWorldNear
        {
            public readonly List<StationAt> stations = new List<StationAt>();
            public readonly List<(string id, object p, Vector3 at)> lying = new List<(string, object, Vector3)>();
            public readonly List<(string id, object t)> feet = new List<(string, object)>();
            public IEnumerable<StationAt> Stations() => stations;
            public IEnumerable<object> LyingNear(string id, Vector3 at, float r) { foreach (var l in lying) if (l.id == id && (l.at - at).magnitude <= r) yield return l.p; }
            public object TakeLying(object piece) { int i = lying.FindIndex(l => l.p == piece); if (i < 0) return null; lying.RemoveAt(i); return piece; }
            public void DropAtFeet(string id, object thing) => feet.Add((id, thing));
        }

        static MakeBook Book()
        {
            var b = new MakeBook();
            b.Stations.Add(new Station { Id = "hand", Always = true }); b.Stations.Add(new Station { Id = "bench", ReachM = 5f, NearM = 5f });
            b.Tabs.Add(new Tab { Id = "tools" });
            var axe = new Recipe { Id = "axe", Gives = "axe", GivesN = 1, Station = "hand", Tab = "tools", MakeSWindow = 3f }; axe.Parts.Add(new Part { Id = "stick", N = 1 }); axe.Parts.Add(new Part { Id = "cobble", N = 1 }); b.Recipes.Add(axe);
            var cl = new Recipe { Id = "clothes", Gives = "clothes", GivesN = 1, Station = "bench", Tab = "tools", MakeSWindow = 3f }; cl.Parts.Add(new Part { Id = "scrap", N = 3 }); cl.Parts.Add(new Part { Id = "metal", N = 2 }); b.Recipes.Add(cl);
            var st = new Recipe { Id = "stickmaker", Gives = "stick", GivesN = 1, Station = "hand", Tab = "tools" }; st.Parts.Add(new Part { Id = "twig", N = 2 }); b.Recipes.Add(st);
            return b;
        }
        static Inventory Inv(int pack = 30) => new Inventory(10, pack) { StackOf = _ => 10 };
        static readonly Vector3 Bench = new Vector3(10, 0, 0);

        [Test] public void HandIsAlwaysInReachTheBenchOnlyWithinItsReachFromHim()
        {
            var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench });
            Assert.That(Reach.Ask(Book(), Inv(), w, Vector3.zero).StationNear("hand"), Is.True);
            Assert.That(Reach.Ask(Book(), Inv(), w, Vector3.zero).StationNear("bench"), Is.False, "10 m away");
            Assert.That(Reach.Ask(Book(), Inv(), w, new Vector3(6, 0, 0)).StationNear("bench"), Is.True, "4 m away");
        }

        [Test] public void LyingPiecesCountRoundTheStationNotRoundHimAndOnlyWhileTheStationIsInReach()
        {
            var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench });
            w.lying.Add(("metal", new object(), Bench + new Vector3(4, 0, 0))); // 4 m past the bench: 8 m from him at 6
            w.lying.Add(("metal", new object(), new Vector3(1, 0, 0)));         // by him, far from the bench
            var near = Reach.Ask(Book(), Inv(), w, new Vector3(6, 0, 0)); Assert.That(near.Have("metal"), Is.EqualTo(1));
            var far = Reach.Ask(Book(), Inv(), w, Vector3.zero); Assert.That(far.Have("metal"), Is.EqualTo(0), "bench out of reach: its pieces do not count");
        }

        [Test] public void APieceNearTwoBenchesCountsOnce()
        {
            var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench }); w.stations.Add(new StationAt { Id = "bench", At = Bench + new Vector3(2, 0, 0) });
            w.lying.Add(("metal", new object(), Bench + new Vector3(1, 0, 0)));
            Assert.That(Reach.Ask(Book(), Inv(), w, Bench).Have("metal"), Is.EqualTo(1));
        }

        [Test] public void TheListTheNumbersAndTheQueueAskTheSameAnswer()
        {
            var b = Book(); var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench }); var inv = Inv();
            for (int i = 0; i < 3; i++) inv.Add("scrap", i); w.lying.Add(("metal", "m1", Bench)); w.lying.Add(("metal", "m2", Bench));
            var r = Reach.Ask(b, inv, w, Bench); var cl = b.RecipeOf("clothes");
            Assert.That(r.State(cl), Is.EqualTo(Reach.Can.Yes)); Assert.That(r.Needs(cl), Is.EqualTo(new List<(string, int, int)> { ("scrap", 3, 3), ("metal", 2, 2) }));
            var q = new MakeQueue(); Assert.That(q.Start(r, cl, true), Is.Not.Null, "the queue takes what the list called lit");
            Assert.That(Reach.Ask(b, inv, w, Vector3.zero).State(cl), Is.EqualTo(Reach.Can.NoStation));
            Assert.That(Reach.Ask(b, inv, w, Bench).State(cl), Is.EqualTo(Reach.Can.Short), "paid: short now");
        }

        [Test] public void PaysAtTheStartLyingFirstThenThePack()
        {
            var b = Book(); var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench }); var inv = Inv();
            for (int i = 0; i < 3; i++) inv.Add("scrap", i); inv.Add("metal", "pm"); w.lying.Add(("metal", "lm", Bench));
            var p = Reach.Ask(b, inv, w, Bench).Pay(b.RecipeOf("clothes"));
            Assert.That(p.Things.Count, Is.EqualTo(5)); Assert.That(inv.Total, Is.EqualTo(0)); Assert.That(w.lying, Is.Empty);
        }

        [Test] public void NothingIsTakenWhenItCannotBeMade()
        {
            var b = Book(); var inv = Inv(); inv.Add("stick", "s"); var w = new World();
            Assert.That(Reach.Ask(b, inv, w, Vector3.zero).Pay(b.RecipeOf("axe")), Is.Null); Assert.That(inv.Total, Is.EqualTo(1));
        }

        [Test] public void CancelGivesAllBackAndAFullPackDropsTheRestAtHisFeet()
        {
            var b = Book(); var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench }); var inv = Inv(0);
            inv.StackOf = id => 3; for (int i = 0; i < 3; i++) inv.Add("scrap", "s" + i); inv.Add("metal", "pm"); w.lying.Add(("metal", "lm", Bench));
            var q = new MakeQueue(); var r = Reach.Ask(b, inv, w, Bench); var j = q.Start(r, b.RecipeOf("clothes"), true);
            for (int i = 0; i < 10; i++) inv.Add("other" + i, "o" + i); // all 10 places fill while it is made
            Assert.That(inv.RoomFor("scrap"), Is.EqualTo(-1));
            Assert.That(q.Cancel(j, inv, w), Is.True);
            var all = new HashSet<object>(); foreach (var s in inv.Slots) foreach (var t in s.Things) all.Add(t); foreach (var f in w.feet) all.Add(f.t);
            foreach (var t in new object[] { "s0", "s1", "s2", "pm", "lm" }) Assert.That(all.Contains(t), $"{t} is back");
            Assert.That(w.feet.Count, Is.EqualTo(5), "no room: at his feet"); Assert.That(inv.Total, Is.EqualTo(10));
            Assert.That(j.Paid.GiveBack(inv, w), Is.EqualTo(0), "a second give-back gives nothing: nothing doubles");
        }

        [Test] public void TheQueueWaitsOutOfReachAndGoesOnWhenHeIsBack()
        {
            var b = Book(); var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench }); var inv = Inv();
            for (int i = 0; i < 3; i++) inv.Add("scrap", i); inv.Add("metal", 1); inv.Add("metal", 2);
            var q = new MakeQueue(); var done = new List<string>(); q.Done = j => done.Add(j.Recipe.Id);
            q.Start(Reach.Ask(b, inv, w, Bench), b.RecipeOf("clothes"), true);
            q.Tick(Reach.Ask(b, inv, w, Bench), 2f); Assert.That(done, Is.Empty);
            q.Tick(Reach.Ask(b, inv, w, Vector3.zero), 5f); Assert.That(q.Waiting, Is.True); Assert.That(done, Is.Empty); Assert.That(q.Jobs[0].Left, Is.EqualTo(1f).Within(1e-4));
            q.Tick(Reach.Ask(b, inv, w, Bench), 1.5f); Assert.That(done, Is.EqualTo(new[] { "clothes" })); Assert.That(q.Jobs, Is.Empty);
        }

        [Test] public void TodaysInstantMakeEndsAtOnce()
        {
            var b = Book(); var inv = Inv(); inv.Add("stick", 1); inv.Add("cobble", 2); var w = new World();
            var q = new MakeQueue(); var done = 0; q.Done = _ => done++;
            q.Start(Reach.Ask(b, inv, w, Vector3.zero), b.RecipeOf("axe"), false); Assert.That(done, Is.EqualTo(1));
        }

        [Test] public void AMissingPartThatCanBeMadeByHandIsNamed()
        {
            var b = Book(); var inv = Inv(); inv.Add("cobble", 1); inv.Add("twig", 1); inv.Add("twig", 2);
            var r = Reach.Ask(b, inv, new World(), Vector3.zero);
            Assert.That(r.State(b.RecipeOf("axe")), Is.EqualTo(Reach.Can.Short)); Assert.That(r.SubPart(b.RecipeOf("axe")).Id, Is.EqualTo("stickmaker"));
        }
        // REACH-BOX-1: a dummy box (home's real one is Loop/StorageBox): its place, its list, and the reach it answers within from the bench
        sealed class Box : GE.Survival.Core.BenchMakes.IStore
        {
            public Vector3 At; public float ReachM = 4f; public readonly Dictionary<string, int> Holds = new Dictionary<string, int>();
            bool InReach(Vector3 bench) => (bench - At).magnitude <= ReachM;
            public int Count(string id, Vector3 bench) => InReach(bench) && Holds.TryGetValue(id, out int n) ? n : 0;
            public bool TakeOne(string id, Vector3 bench) { if (Count(id, bench) <= 0) return false; Holds[id]--; return true; }
        }
        static Box BoxBy(Vector3 at, string id, int n) { var b = new Box { At = at }; b.Holds[id] = n; GE.Survival.Core.BenchMakes.Stores.Add(b); return b; }

        [Test] public void ABoxByTheBenchCountsOnlyWhileTheBenchIsInReach()
        {
            GE.Survival.Core.BenchMakes.Stores.Clear();
            try
            {
                var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench }); BoxBy(Bench + new Vector3(2, 0, 0), "metal", 3);
                BoxBy(Bench + new Vector3(30, 0, 0), "metal", 5); // far from the bench: never counts
                Assert.That(Reach.Ask(Book(), Inv(), w, Bench).Have("metal"), Is.EqualTo(3));
                Assert.That(Reach.Ask(Book(), Inv(), w, Vector3.zero).Have("metal"), Is.EqualTo(0), "the bench out of his reach: its box does not count");
                Assert.That(Reach.Ask(Book(), Inv(), new World(), Bench).Have("metal"), Is.EqualTo(0), "no bench: no box counts");
                w.stations.Add(new StationAt { Id = "bench", At = Bench + new Vector3(1, 0, 0) });
                Assert.That(Reach.Ask(Book(), Inv(), w, Bench).Have("metal"), Is.EqualTo(3), "two benches: the box counts once");
            }
            finally { GE.Survival.Core.BenchMakes.Stores.Clear(); }
        }

        [Test] public void PaysByTheBenchFirstThenTheBoxThenThePackAndACancelPutsTheBoxsPiecesInThePack()
        {
            GE.Survival.Core.BenchMakes.Stores.Clear();
            try
            {
                var b = Book(); var w = new World(); w.stations.Add(new StationAt { Id = "bench", At = Bench }); var inv = Inv();
                for (int i = 0; i < 3; i++) inv.Add("scrap", i); inv.Add("metal", "pm"); w.lying.Add(("metal", "lm", Bench));
                var box = BoxBy(Bench + new Vector3(1, 0, 0), "metal", 1);
                var r = Reach.Ask(b, inv, w, Bench); Assert.That(r.Have("metal"), Is.EqualTo(3), "one lying, one boxed, one carried");
                var p = r.Pay(b.RecipeOf("clothes")); Assert.That(p, Is.Not.Null);
                Assert.That(w.lying, Is.Empty, "the lying one first"); Assert.That(box.Holds["metal"], Is.EqualTo(0), "then the box");
                Assert.That(inv.CountOf("metal"), Is.EqualTo(1), "the pack's last: still carried");
                Assert.That(p.GiveBack(inv, w), Is.EqualTo(0)); Assert.That(inv.CountOf("metal"), Is.EqualTo(3), "all back in the pack, nothing lost");
                Assert.That(box.Holds["metal"], Is.EqualTo(0), "nothing doubles into the box");
            }
            finally { GE.Survival.Core.BenchMakes.Stores.Clear(); }
        }
    }
}
