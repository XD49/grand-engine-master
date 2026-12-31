using System.Collections.Generic;
using GE.Survival.Inventory.Make;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Inventory.Tests
{
    // PACK-WINDOW-1 step 5: the MAKE side, with the live rows and the mouse. Tabs and tiles come from the rows; a tile is lit, dim or dashed
    // by the one reach question; a click pays and queues; cancel gives everything back; the queue waits out of the station's reach.
    public sealed class OneWindowMakeTests
    {
        const float BarTop = 953f;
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
        sealed class Rig
        {
            public Inventory V; public OneWindowView W; public GameObject Go; public World Wo = new World(); public Vector3 Me; public MakeBook B = MakeBookTests.Book();
            public readonly List<string> Said = new List<string>(); public readonly List<string> Made = new List<string>();
            public Rig()
            {
                V = new Inventory(10, 30) { StackOf = _ => 10 };
                Go = new GameObject("one window make test", typeof(RectTransform)); W = Go.AddComponent<OneWindowView>();
                W.ScreenPx = () => new Vector2(1920f, 1080f);
                W.BeginWith(V, null, (RectTransform)Go.transform, BarTop, B);
                W.World = Wo; W.ReachNow = () => Reach.Ask(B, V, Wo, Me); W.Refused += Said.Add; W.Queue.Done = j => Made.Add(j.Recipe.Id);
                W.Show(true);
            }
            public Reach R => Reach.Ask(B, V, Wo, Me);
            public void Put(string id, int n) { for (int i = 0; i < n; i++) V.Add(id, id + "#" + i); }
            void ClickAt(Rect r) => W.Tick(new OneWindowView.Pointer { At = new Vector2(r.center.x, 1080f - r.center.y), LeftDown = true });
            void PointAt(Rect r) => W.Tick(new OneWindowView.Pointer { At = new Vector2(r.center.x, 1080f - r.center.y) });
            public void Tab(string recipe) => ClickAt(W.TabRect(W.TabOf(recipe)));
            public void Tile(string recipe) { Tab(recipe); ClickAt(W.TileRect(W.TileOf(recipe))); }
            public void Point(string recipe) { Tab(recipe); PointAt(W.TileRect(W.TileOf(recipe))); }
            public void Cancel(int row) => ClickAt(W.CancelRectOnScreen(row));
            public void Tick(float s) => W.Queue.Tick(R, s);
        }
        static void Gone(Rig r) => Object.DestroyImmediate(r.Go);
        static readonly Vector3 BenchAt = new Vector3(20f, 0f, 0f);

        [Test] public void TheTabsAndTilesComeFromTheRowsAndNoBuildTab()
        {
            var r = new Rig(); try
            {
                Assert.That(r.W.TabOf("axe"), Is.EqualTo(0), "TOOLS first, by its order");
                r.Tab("clothes"); CollectionAssert.Contains(r.W.InTab().ConvertAll(k => k.Id), "clothes"); Assert.That(r.W.InTab().TrueForAll(k => k.Tab == "clothes"), "the tab holds only its own rows (WINDOW-ROWS-1: the snowshoes and the heater are clothes too)");
                r.Tab("axe"); CollectionAssert.DoesNotContain(r.W.InTab().ConvertAll(k => k.Id), "hammer", "the hammer's row is not shown");
                for (int i = 0; i < r.B.Tabs.Count; i++) Assert.That(r.B.Tabs[i].Id, Is.Not.EqualTo("build"));
            } finally { Gone(r); }
        }

        [Test] public void ATileIsLitDimOrDashedByTheOneReachQuestion()
        {
            var r = new Rig(); try
            {
                var axe = r.B.RecipeOf("axe"); var clothes = r.B.RecipeOf("clothes");
                Assert.That(r.W.StateOf(r.R, axe), Is.EqualTo(Reach.Can.Short), "no stick, no cobble: dim");
                r.Put("stick", 1); r.Put("cobble", 1);
                Assert.That(r.W.StateOf(r.R, axe), Is.EqualTo(Reach.Can.Yes), "lit");
                Assert.That(r.W.StateOf(r.R, clothes), Is.EqualTo(Reach.Can.NoStation), "no bench: dashed, needs station");
                r.Wo.stations.Add(new StationAt { Id = "bench", At = BenchAt }); r.Me = BenchAt + Vector3.right;
                Assert.That(r.W.StateOf(r.R, clothes), Is.EqualTo(Reach.Can.Short), "at the bench, short of cloth: dim");
                r.W.HeldBack = k => k.Id == "axe" ? "worn already" : "";
                Assert.That(r.W.StateOf(r.R, axe), Is.EqualTo(Reach.Can.Short), "held back by the game: dim");
            } finally { Gone(r); }
        }

        [Test] public void PointingShowsHaveAndNeedWithTheMissingPartInRed()
        {
            var r = new Rig(); try
            {
                r.Wo.stations.Add(new StationAt { Id = "bench", At = BenchAt }); r.Me = BenchAt;
                r.Put("scrap", 1); r.Wo.lying.Add(("scrap", "lying scrap", BenchAt + Vector3.forward)); r.Put("metal", 2);
                r.Point("clothes");
                r.W.Draw();
                string t = r.W.PartsWritten;
                StringAssert.Contains("2 / 3", t, "one in the pack and one lying by the bench");
                StringAssert.Contains("<color=", t, "the missing cloth stands out"); StringAssert.Contains("2 / 2", t);
            } finally { Gone(r); }
        }

        [Test] public void AClickPaysAndQueuesCancelGivesAllBackAndNothingIsLostOrDoubled()
        {
            var r = new Rig(); try
            {
                r.Put("stick", 1); r.Put("cobble", 1);
                r.Tile("axe");
                Assert.That(r.W.Queue.Jobs.Count, Is.EqualTo(1)); Assert.That(r.V.CountOf("stick") + r.V.CountOf("cobble"), Is.EqualTo(0), "paid at the start");
                r.Tick(1f); Assert.That(r.Made, Is.Empty);
                r.Cancel(0);
                Assert.That(r.W.Queue.Jobs, Is.Empty); Assert.That(r.V.CountOf("stick"), Is.EqualTo(1)); Assert.That(r.V.CountOf("cobble"), Is.EqualTo(1), "cancel in the middle: all back");
                r.Tile("axe"); r.Tick(r.B.RecipeOf("axe").MakeSWindow + 0.1f);
                Assert.That(r.Made, Is.EqualTo(new[] { "axe" })); Assert.That(r.V.CountOf("stick"), Is.EqualTo(0));
                r.Tile("axe"); Assert.That(r.Said, Is.Not.Empty, "nothing left: a no, said"); Assert.That(r.W.Queue.Jobs, Is.Empty);
            } finally { Gone(r); }
        }

        [Test] public void TheQueueWaitsOutOfTheBenchesReachAndGoesOnWhenHeIsBack()
        {
            var r = new Rig(); try
            {
                r.Wo.stations.Add(new StationAt { Id = "bench", At = BenchAt }); r.Me = BenchAt;
                r.Put("scrap", 3); r.Put("metal", 2);
                r.Tile("clothes"); Assert.That(r.W.Queue.Jobs.Count, Is.EqualTo(1));
                r.Tick(1f); float left = r.W.Queue.Jobs[0].Left;
                r.Me = BenchAt + new Vector3(30f, 0f, 0f); r.Tick(5f);
                Assert.That(r.W.Queue.Waiting, Is.True); Assert.That(r.W.Queue.Jobs[0].Left, Is.EqualTo(left), "out of reach: it waits, keeping its time");
                r.W.Draw(); StringAssert.Contains("waiting", r.W.QueueWritten);
                r.Me = BenchAt; r.Tick(5f);
                Assert.That(r.Made, Is.EqualTo(new[] { "clothes" }));
            } finally { Gone(r); }
        }
    }
}
