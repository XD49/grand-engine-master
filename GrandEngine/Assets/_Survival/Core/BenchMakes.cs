using System;
using System.Collections.Generic;

namespace GE.Survival.Core
{
    // FOREST-ITEMS (Coder 5): the bench's further recipes, as a list anyone can add to. A thing registers one row; the bench (CrashWatch.CraftSlice) shows it while Shown
    // says so, counts and takes its parts, and calls Made. Nothing here knows a thing by name. With the list empty the bench is as before.
    public static class BenchMakes
    {
        public struct Part { public string Id, Word; public int N; public Part(string id, string word, float n) { Id = id; Word = word; N = (int)Math.Round(n); } }
        public sealed class Row
        {
            public string Id = "", Name = "", Gives = "", Said = "";      // the thing's id; what the bench writes; what is said when it is made
            public Func<bool> Shown = () => false, Done = () => false;    // on the list now; he has it already (a thing he wears once)
            public Func<Part[]> Parts = () => Array.Empty<Part>();
            public Func<string> Blocked = () => "";                       // why it cannot be made now, in his words ("" = it can)
            public Action Made;
        }
        static readonly List<Row> all = new List<Row>();
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { all.Clear(); Stores.Clear(); } // no row of an earlier Play stays (Coder 4)
        // things that stand in the world and hold parts (the storage box): the bench counts and takes what they hold in its reach
        public interface IStore { int Count(string id, UnityEngine.Vector3 bench); bool TakeOne(string id, UnityEngine.Vector3 bench); }
        public static readonly List<IStore> Stores = new List<IStore>();
        public static int InStores(string id, UnityEngine.Vector3 bench) { int n = 0; foreach (var s in Stores) n += s.Count(id, bench); return n; }
        public static bool TakeFromStore(string id, UnityEngine.Vector3 bench) { foreach (var s in Stores) if (s.TakeOne(id, bench)) return true; return false; }
        /// <summary>One row a thing: a second one with the same id takes the first one's place</summary>
        public static void Add(Row r) { all.RemoveAll(x => x.Id == r.Id); all.Add(r); }
        public static void Shown(List<Row> into) { into.Clear(); foreach (var r in all) if (r.Shown()) into.Add(r); }
    }
}
