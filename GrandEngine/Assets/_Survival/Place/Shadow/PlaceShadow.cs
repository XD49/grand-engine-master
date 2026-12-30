using System.Collections.Generic;
using System.Text;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using UnityEngine;

namespace GE.Survival.Place
{
    // PLACE-1 step 1: with place.shadow on, the table's rows are worked out in the crash world and written in the log beside today's sleepers. Nothing is placed and nothing of the game is changed.
    // With the switch off this object is never made.
    public sealed class PlaceShadow : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Hook() { PlaceSwitch.ShadowOn = Begin; if (PlaceSwitch.Shadow) Begin(); Places.OnAsk += PlaceStart.Begin; if (Places.Asked) PlaceStart.Begin(); }
        static PlaceShadow I; static void Begin() { Places.Ask(); if (I) return; /* the crash world's restart runs the start hooks again while this object lives on */ var go = new GameObject("PLACE-1 shadow"); DontDestroyOnLoad(go); I = go.AddComponent<PlaceShadow>(); }

        Transform doneFor;
        void Update()
        {
            if (!PlaceSwitch.Shadow) { Destroy(gameObject); return; }
            var r = CrashWatchRig.I; if (!r || !r.CrashRoot || doneFor == r.CrashRoot || !CrashWatchSleepers.Picked || r.S.watcherOn && !r.Built || !Places.Ready) return; // the rows ask what the Watcher sees, so its eye must stand
            doneFor = r.CrashRoot; Say(r);
        }
        public static PlaceWorld World(int seed, GE.Survival.Terrain.TerrainGen g, Vector3 crash, Vector3 eye)
        {
            var w = new PlaceWorld { Seed = seed, Land = g }; w.Points["first_crash"] = new Vector2(crash.x, crash.z); w.Eyes["watcher"] = (x, z) => CrashWatchRocks.LandSeen(g, eye, x, z); w.Grounds["forest"] = Forest(g) ?? ((x, z) => false); return w;
        }
        // TerrainGen.InForest(x, z) (FOREST-GEO-1), looked up by its name until that branch is in the trunk; then this becomes a plain call. Without it, or on a land with no forest, nothing is forest and a row that asks for it gets no place
        static readonly System.Reflection.MethodInfo inForest = typeof(GE.Survival.Terrain.TerrainGen).GetMethod("InForest", new[] { typeof(float), typeof(float) });
        public static System.Func<float, float, bool> Forest(GE.Survival.Terrain.TerrainGen g) => inForest == null ? null : (System.Func<float, float, bool>)System.Delegate.CreateDelegate(typeof(System.Func<float, float, bool>), g, inForest);
        static void Say(CrashWatchRig r)
        {
            var w = World(r.T.Seed, r.T.Gen, r.SpawnAt, r.EyeAt); var faults = new List<string>(); var sb = new StringBuilder(); string F(Vector2 p) => $" ({p.x - r.SpawnAt.x:0} east, {p.y - r.SpawnAt.z:0} north)";
            foreach (var rule in PlaceRule.All(TableReader.Get("places"), faults))
            {
                var sw = System.Diagnostics.Stopwatch.StartNew(); var p = w.Place(rule, out var why); double ms = sw.Elapsed.TotalMilliseconds; if (p == null) { faults.Add("PLACE-1 " + why); continue; }
                sb.Append($"PLACE-1 shadow seed {w.Seed} {rule.Id}: {p.At.Count} of {rule.Count} places in {ms:0} ms, wishes dropped: {(p.Dropped.Count == 0 ? "none" : string.Join(", ", p.Dropped))}{(p.KeyShort ? $"; KEY SHORT, {rule.Key} must exist" : "")}; from the crash:"); foreach (var q in p.At) sb.Append(F(q)); 
                var calls = Places.Of(rule.Id); bool same = calls.Count == p.At.Count; for (int i = 0; same && i < calls.Count; i++) same = calls[i].At == p.At[i]; var used = new List<int>(); foreach (var c in calls) used.Add(c.Id); // the two calls others build on
                sb.Append($"; Places.Of gives {(same ? "the same" : "NOT THE SAME")}, the next spare not within 100 m of the crash:{(Places.NextSpare(rule.Id, new Vector2(r.SpawnAt.x, r.SpawnAt.z), 100f, used, out var next) ? $" number {next.Id}{F(next.At)}" : " none")}\n");
            }
            sb.Append($"PLACE-1 shadow seed {w.Seed}: today's sleepers, unchanged:"); foreach (var s in CrashWatchSleepers.Spots) sb.Append(F(new Vector2(s.At.x, s.At.z)));
            Debug.Log(sb.ToString()); foreach (var f in faults) Debug.LogError(f);
        }
    }

    // Places' starter: made only when a system has asked (Places.Ask). Works the lists out once for each crash world
    public sealed class PlaceStart : MonoBehaviour
    {
        static PlaceStart I; internal static void Begin() { if (I) { I.doneFor = null; return; } var go = new GameObject("PLACE-1 places"); DontDestroyOnLoad(go); I = go.AddComponent<PlaceStart>(); }
        Transform doneFor;
        void Update()
        {
            var r = CrashWatchRig.I; if (!r || !r.CrashRoot) { if (Places.Ready) Places.Clear(); doneFor = null; return; }
            if (doneFor == r.CrashRoot) return; if (Places.Ready) Places.Clear(); if (!r.CrashLaid || r.S.watcherOn && !r.Built) return; doneFor = r.CrashRoot;
            var faults = new List<string>(); var sw = System.Diagnostics.Stopwatch.StartNew(); Places.Make(PlaceShadow.World(r.T.Seed, r.T.Gen, r.SpawnAt, r.EyeAt), TableReader.Get("places"), faults); Debug.Log($"PLACE-1 seed {r.T.Seed}: the places are worked out in {sw.Elapsed.TotalMilliseconds:0} ms"); foreach (var f in faults) Debug.LogError(f);
        }
    }
}
