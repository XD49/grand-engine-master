using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Terrain;
using GE.Survival.WatchGaze;
using UnityEngine;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Swarm.Hide.PoorSightRows))]

namespace GE.Survival.Swarm.Hide
{
    // WATCH-HIDE (the director 24 Dec): a storm or trees round him hide him from the Watcher: it sees him only "poorly" there, so it cannot
    // lock on and wanted falls. The rule fills the gaze's own hook (GazeRig.Poorly) from outside; how fast wanted falls is the gaze's (fallPoor).
    // Fog alone never hides him (the director 25 Dec): fog is not read here. Its own assembly, because WatchGaze stands on Swarm and not the
    // other way round. Behind watch.poor_sight, OFF: nothing is made and the hook stays empty, as before.
    public sealed class PoorSightSettings
    {
        public float stormMs = 10f;   // a blizzard hides him only from this much wind of its own on, m/s: an ordinary night is a blizzard by name with 6 (stand-in)
        public float treesM = 6f;     // trees standing within this of him, m (stand-in)
        public int treesN = 3;        // this many of them hide him (stand-in)
        public float treeMinM = 1.5f; // a lower one is a stump and hides nobody, m: the dead forest's stumps are the axe's trees too (stand-in)
    }

    static class PoorSightRows
    {
        static void Rows()
        {
            Where<PoorSightSettings>(() => new[] { PoorSight.S });
            H<PoorSightSettings>("watch.hide_storm_wind_ms", s => s.stormMs, (s, v) => s.stormMs = v);
            H<PoorSightSettings>("watch.hide_trees_m", s => s.treesM, (s, v) => s.treesM = v);
            H<PoorSightSettings>("watch.hide_trees_n", s => s.treesN, (s, v) => s.treesN = R(v));
            H<PoorSightSettings>("watch.hide_tree_min_m", s => s.treeMinM, (s, v) => s.treeMinM = v);
            SwStatic("watch.poor_sight", () => PoorSight.On, v => PoorSight.On = v);
        }
    }

    public sealed class PoorSight : MonoBehaviour
    {
        public static readonly PoorSightSettings S = new PoorSightSettings();
        public static bool On;
        public static PoorSight I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => I = null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install() { if (On) Make(); }
        public static void Make() { if (I) return; var go = new GameObject("Hidden by a blizzard or trees (WATCH-HIDE)"); DontDestroyOnLoad(go); I = go.AddComponent<PoorSight>(); }

        GazeRig filled; OneRig one; NightScene night; WoodAxe axe; TerrainTrees land; float nextT = -1f; bool poor;
        public string Why { get; private set; } = "";

        void Update()
        {
            var g = GazeRig.I; if (!g || g == filled) return; filled = g;
            var before = g.Poorly; if (before != null) Debug.Log("WATCH-HIDE: something else already answers GazeRig.Poorly: he is seen poorly if either says so");
            g.Poorly = p => (before != null && before(p)) || (this && Hidden(p)); Debug.Log("WATCH-HIDE: the switch is ON");
        }
        // asked every frame, looked at four times a second
        bool Hidden(Vector3 feet)
        {
            if (!On) return false; if (Time.time < nextT && nextT - Time.time <= 0.25f) return poor;
            nextT = Time.time + 0.25f; bool was = poor; poor = Look(feet); if (was != poor) Debug.Log($"WATCH-HIDE {(poor ? "hidden: " + Why : "in plain sight")}"); return poor;
        }
        public bool Look(Vector3 feet)
        {
            if (Storm()) { Why = $"a storm, its own wind {StormWindMs():0.0} m/s"; return true; }
            int n = S.treesN > 0 ? TreesRound(feet, S.treesM) : 0; if (S.treesN > 0 && n >= S.treesN) { Why = $"{n} trees within {S.treesM:0.#} m"; return true; }
            Why = ""; return false;
        }
        // the weather's kind, as the cold and the day's look ask it. Not the snow that falls: an area may set that itself (WeatherState.FallSet),
        // and the crash world has it at 0 in a blizzard too
        public bool Storm() => Blizzard() && StormWindMs() >= S.stormMs;
        // the storm's own wind, not the wind at him: the starting zone calms the night's wind (6 to 2 m/s), and he must be hidden there too.
        // The night's is the world's night wind, as it rises (BlizzardShare); any other blizzard brings its wind in the weather itself
        public float StormWindMs()
        {
            if (!one) one = FindAnyObjectByType<OneRig>(); if (!night) night = FindAnyObjectByType<NightScene>(); if (!one || !one.Snow || one.Snow.Weather == null) return 0f;
            float world = CrashWatchRig.ZoneWindOn ? CrashWatchRig.WindOutMs : night && night.Settings ? night.Settings.nightWindMs : 0f;
            return Mathf.Max(one.Snow.Weather.WindMs, LookTest.BlizzardShare * world);
        }
        public bool Blizzard() { if (!one) one = FindAnyObjectByType<OneRig>(); return one && one.Snow && one.Snow.Weather != null && one.Snow.Weather.Kind == GE.Survival.Snow.WeatherKind.Blizzard; }
        // the trees that STAND there now: the axe's (a felled one leaves its list) and the land's as drawn (one that became the axe's is hidden).
        // Not the land's own call (TerrainTrees.StandingNear): that one is the seed's, and still counts a tree he has felled
        public int TreesRound(Vector3 p, float m)
        {
            int n = 0; float m2 = m * m; if (!axe) axe = FindAnyObjectByType<WoodAxe>(); if (!land) land = FindAnyObjectByType<TerrainTrees>();
            bool In(Vector3 q) { float x = q.x - p.x, z = q.z - p.z; return x * x + z * z <= m2; }
            if (axe) foreach (var t in axe.Trees) if (t.Go && !t.Falling && t.H >= S.treeMinM && In(t.At)) n++;
            if (land) foreach (Transform cell in land.transform) foreach (Transform t in cell) if (t.gameObject.activeSelf && In(t.position)) n++;
            return n;
        }
        void OnDestroy() { if (I == this) I = null; }
    }
}
