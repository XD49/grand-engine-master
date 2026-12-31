using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Inventory.Make
{
    // PACK-WINDOW-1 step 2: the ONE question "what stations and materials are in reach", asked by the recipe list, by the have / need
    // numbers and by the queue, so they can never disagree.
    //   a station is in reach when HE is within its reach_m (HAND: always);
    //   a material counts when it is in the pack, or lies within near_m of a station in reach (today's craft.near_bench_m meaning:
    //   measured from the station, not from him). A lying piece near two stations counts once.
    // Paying is at the START of a make (today every maker pays at the click and is instant: that click is the start): lying pieces first,
    // then the pack, as CraftSlice.Spend does today. Cancel gives back every thing paid: into the pack, and what does not fit is dropped at
    // his feet. Nothing is lost and nothing doubles. The world is behind IWorldNear (the game gives a small reader; the tests a fake).
    // REACH-BOX-1: what lies in a storage box within the bench's reach counts too (home's Core.BenchMakes.Stores: the box says what it holds
    // and gives one up). Asked at the first bench in reach only, so a box near two benches counts once. Taking order, home's: what lies by
    // the bench, then a box, then the pack. A thing taken from a box and given back on cancel goes into the pack (or at his feet).
    public struct StationAt { public string Id; public Vector3 At; }

    public interface IWorldNear
    {
        /// <summary>The stations standing in the world (HAND is not one: it is always there)</summary>
        IEnumerable<StationAt> Stations();
        /// <summary>The pieces of a kind lying within r of a point, each as itself (the same object every time it is asked)</summary>
        IEnumerable<object> LyingNear(string id, Vector3 at, float r);
        /// <summary>A lying piece taken up (paid): the thing as the pack would carry it (a cancel puts that back). Null: it is gone already</summary>
        object TakeLying(object piece);
        /// <summary>A thing laid at his feet (a give-back that found no room in the pack)</summary>
        void DropAtFeet(string id, object thing);
    }

    public sealed class Reach
    {
        public readonly List<StationAt> Stations = new List<StationAt>();
        readonly HashSet<string> near = new HashSet<string>();
        readonly MakeBook book; readonly Inventory inv; readonly IWorldNear world;
        readonly Dictionary<string, List<object>> lying = new Dictionary<string, List<object>>();

        Reach(MakeBook b, Inventory i, IWorldNear w) { book = b; inv = i; world = w; }

        /// <summary>What is in reach of him now: ask once a frame (or on a change) and give the same answer to the list, the numbers and the queue</summary>
        public static Reach Ask(MakeBook book, Inventory inv, IWorldNear world, Vector3 me)
        {
            var r = new Reach(book, inv, world);
            foreach (var s in book.Stations) if (s.Always) r.near.Add(s.Id);
            if (world != null) foreach (var at in world.Stations())
            {
                var s = book.StationOf(at.Id); if (s == null) continue;
                if ((at.At - me).sqrMagnitude <= s.ReachM * s.ReachM) { r.near.Add(s.Id); r.Stations.Add(at); }
            }
            return r;
        }

        /// <summary>The id a row's part has in the pack, where the game's own id differs (set by the game's side; today: powder_tin is "powder tin" in the pack)</summary>
        public static System.Func<string, string> InPack = id => id;
        /// <summary>The price that holds now (set by the game's side: the no-coat price while no coat is worn, today's rule); default Parts</summary>
        public static System.Func<Recipe, List<Part>> PartsOf = k => k.Parts;

        public bool StationNear(string id) => near.Contains(id);

        /// <summary>The pieces of a kind lying near the stations in reach, each once</summary>
        public IReadOnlyList<object> Lying(string id)
        {
            if (lying.TryGetValue(id, out var l)) return l;
            l = new List<object>(); var seen = new HashSet<object>();
            if (world != null) foreach (var at in Stations)
            {
                var s = book.StationOf(at.Id); if (s == null || s.NearM <= 0f) continue;
                foreach (var p in world.LyingNear(id, at.At, s.NearM)) if (p != null && seen.Add(p)) l.Add(p);
            }
            lying[id] = l; return l;
        }

        /// <summary>The station whose reach a storage box answers to (home's BenchMakes asks from the bench)</summary>
        public const string BoxStation = "bench";
        readonly Dictionary<string, int> boxed = new Dictionary<string, int>();
        bool BoxBench(out Vector3 at) { foreach (var s in Stations) if (s.Id == BoxStation) { at = s.At; return true; } at = default; return false; }
        /// <summary>What the storage boxes within the bench's reach hold of a kind (no bench in reach, or no box: 0)</summary>
        public int Boxed(string id)
        {
            if (boxed.TryGetValue(id, out int n)) return n;
            n = BoxBench(out var at) ? GE.Survival.Core.BenchMakes.InStores(InPack(id), at) : 0; boxed[id] = n; return n;
        }

        public int Have(string id) => (inv != null ? inv.CountOf(InPack(id)) : 0) + Lying(id).Count + Boxed(id);

        public enum Can { Yes, Short, NoStation }
        /// <summary>The tile's state: lit (Yes), dim (Short of material), dashed (NoStation: its station is not in reach)</summary>
        public Can State(Recipe k)
        {
            if (!StationNear(k.Station)) return Can.NoStation;
            foreach (var p in PartsOf(k)) if (Have(p.Id) < p.N) return Can.Short;
            return Can.Yes;
        }
        /// <summary>The parts with have / need, in the row's order</summary>
        public List<(string id, int have, int need)> Needs(Recipe k) { var l = new List<(string, int, int)>(); foreach (var p in PartsOf(k)) l.Add((p.Id, Have(p.Id), p.N)); return l; }
        /// <summary>A missing part that a recipe can make by itself right now (the "make this first" line); null: none</summary>
        public Recipe SubPart(Recipe k)
        {
            foreach (var p in PartsOf(k)) if (Have(p.Id) < p.N) foreach (var r in book.Recipes) if (r.Gives == p.Id && r != k && State(r) == Can.Yes) return r;
            return null;
        }

        /// <summary>Pay a recipe at its start: lying pieces first, then the pack. Null when it cannot be made now (nothing is taken then)</summary>
        public Paid Pay(Recipe k)
        {
            if (State(k) != Can.Yes) return null;
            var paid = new Paid(k);
            foreach (var p in PartsOf(k))
            {
                int left = p.N;
                foreach (var piece in new List<object>(Lying(p.Id))) { if (left <= 0) break; var carried = world.TakeLying(piece); if (carried != null) { paid.Things.Add((InPack(p.Id), carried)); left--; } lying[p.Id].Remove(piece); }
                if (left > 0 && Boxed(p.Id) > 0 && BoxBench(out var bench)) // then a storage box: the pack carries a loose piece as its id
                    while (left > 0 && GE.Survival.Core.BenchMakes.TakeFromStore(InPack(p.Id), bench)) { paid.Things.Add((InPack(p.Id), InPack(p.Id))); left--; boxed[p.Id] = Mathf.Max(0, boxed[p.Id] - 1); }
                for (; left > 0; left--)
                {
                    int at = -1; for (int i = inv.Size - 1; i >= 0; i--) if (inv.Slots[i].Id == InPack(p.Id) && inv.Slots[i].Count > 0) { at = i; break; } // the pack's last place first: the bar keeps its tools
                    var t = at >= 0 ? inv.TakeFrom(at) : null;
                    if (at < 0) { paid.GiveBack(inv, world); return null; } // something vanished between the ask and the pay: all back, nothing made
                    paid.Things.Add((InPack(p.Id), t));
                }
            }
            return paid;
        }
    }

    /// <summary>What one make took, kept until it ends (then it is spent) or is cancelled (then all of it goes back)</summary>
    public sealed class Paid
    {
        public readonly Recipe Recipe; public readonly List<(string id, object thing)> Things = new List<(string, object)>();
        public Paid(Recipe k) { Recipe = k; }
        public bool Back { get; private set; }
        /// <summary>Everything back: into the pack, the rest at his feet. Once only</summary>
        public int GiveBack(Inventory inv, IWorldNear world)
        {
            if (Back) return 0; Back = true; int dropped = 0;
            foreach (var (id, t) in Things) if (inv == null || inv.Add(id, t) < 0) { world?.DropAtFeet(id, t); dropped++; }
            Things.Clear(); return dropped;
        }
    }

    // the MAKING queue: one make at a time, in order. It runs only while the station of the make in front is in reach, and waits (keeps its
    // time) when he walks away. Cancel gives the paid things back. Done hands the make to whoever gives the thing (the game's maker).
    public sealed class MakeQueue
    {
        public sealed class Job { public Paid Paid; public float Left, Total; public Recipe Recipe => Paid.Recipe; }
        public readonly List<Job> Jobs = new List<Job>();
        public bool Waiting { get; private set; }
        public System.Action<Job> Done;

        public Job Start(Reach reach, Recipe k, bool window)
        {
            var p = reach.Pay(k); if (p == null) return null;
            var j = new Job { Paid = p, Total = k.Seconds(window), Left = k.Seconds(window) }; Jobs.Add(j);
            if (j.Left <= 0f && Jobs.Count == 1) Tick(reach, 0f);
            return j;
        }
        public void Tick(Reach reach, float dt)
        {
            while (Jobs.Count > 0)
            {
                var j = Jobs[0];
                Waiting = !reach.StationNear(j.Recipe.Station); if (Waiting) return;
                j.Left -= dt; dt = 0f; if (j.Left > 0f) return;
                Jobs.RemoveAt(0); Done?.Invoke(j);
            }
            Waiting = false;
        }
        public bool Cancel(Job j, Inventory inv, IWorldNear world) { if (!Jobs.Remove(j)) return false; j.Paid.GiveBack(inv, world); return true; }
        public void CancelAll(Inventory inv, IWorldNear world) { foreach (var j in Jobs.ToArray()) Cancel(j, inv, world); }
    }
}
