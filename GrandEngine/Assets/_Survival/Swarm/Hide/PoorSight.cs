using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Terrain;
using GE.Survival.WatchGaze;
using UnityEngine;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Swarm.Hide.PoorSightRows))]

namespace GE.Survival.Swarm.Hide
{
    // WATCH-HIDE (the director 24 Dec): a blizzard or trees round him hide him from the Watcher: it sees him only "poorly" there, so it cannot
    // lock on and wanted falls. The rule fills the gaze's own hook (GazeRig.Poorly) from outside; how fast wanted falls is the gaze's (fallPoor).
    // Fog alone never hides him (the director 25 Dec): fog is not read here. Its own assembly, because WatchGaze stands on Swarm and not the
    // other way round. Behind watch.poor_sight, OFF: nothing is made and the hook stays empty, as before.
    public sealed class PoorSightSettings
    {
        public float treesM = 6f;     // trees standing within this of him, m (stand-in)
        public int treesN = 3;        // this many of them hide him (stand-in)
        public float snowCmH = 4f;    // snow falling at least this hard hides him, cm an hour: a blizzard is 8, a snowfall 3 (stand-in)
    }

    static class PoorSightRows
    {
        static void Rows()
        {
            Where<PoorSightSettings>(() => new[] { PoorSight.S });
            H<PoorSightSettings>("watch.hide_trees_m", s => s.treesM, (s, v) => s.treesM = v);
            H<PoorSightSettings>("watch.hide_trees_n", s => s.treesN, (s, v) => s.treesN = R(v));
            H<PoorSightSettings>("watch.hide_snow_cm_h", s => s.snowCmH, (s, v) => s.snowCmH = v);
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

        GazeRig filled; OneRig one; WoodAxe axe; TerrainTrees land; float nextT = -1f; bool poor;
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
            float cmH = SnowCmH(); if (S.snowCmH > 0f && cmH >= S.snowCmH) { Why = $"snow falls at {cmH:0.0} cm an hour"; return true; }
            int n = S.treesN > 0 ? TreesRound(feet, S.treesM) : 0; if (S.treesN > 0 && n >= S.treesN) { Why = $"{n} trees within {S.treesM:0.#} m"; return true; }
            Why = ""; return false;
        }
        public float SnowCmH() { if (!one) one = FindAnyObjectByType<OneRig>(); return one && one.Snow && one.Snow.Weather != null ? one.Snow.Weather.FallCmPerHour : 0f; }
        // the trees that STAND there now: the axe's (a felled one leaves its list) and the land's as drawn (one that became the axe's is hidden).
        // Not the land's own call (TerrainTrees.StandingNear): that one is the seed's, and still counts a tree he has felled
        public int TreesRound(Vector3 p, float m)
        {
            int n = 0; float m2 = m * m; if (!axe) axe = FindAnyObjectByType<WoodAxe>(); if (!land) land = FindAnyObjectByType<TerrainTrees>();
            bool In(Vector3 q) { float x = q.x - p.x, z = q.z - p.z; return x * x + z * z <= m2; }
            if (axe) foreach (var t in axe.Trees) if (t.Go && !t.Falling && In(t.At)) n++;
            if (land) foreach (Transform cell in land.transform) foreach (Transform t in cell) if (t.gameObject.activeSelf && In(t.position)) n++;
            return n;
        }
        void OnDestroy() { if (I == this) I = null; }
    }
}
