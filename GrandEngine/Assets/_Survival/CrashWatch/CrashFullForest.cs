using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.CrashWatch.CrashFullForestSheetRows))]

namespace GE.Survival.CrashWatch
{
    // FULL-FOREST-1 (Lead 1 Jan, from the director's 28 Dec: the wreck crashes INTO the dead tree forest). With the new start (land.start_low) the whole crash search is made asking for full forest where he wakes and where
    // the nose lies; no such place, and it is made again with the next limit, then the last. With land.start_low off nothing here runs: the search and its one limit are as they were.
    public static class CrashFullForest
    {
        public sealed class Numbers { public float First = 0.99f, Next = 0.8f, Last = 0.5f; }
        public static readonly Numbers N = new Numbers();
        /// <summary>For counts only: the search with the one limit set by hand, the rule left out</summary>
        public static bool LeftOut;
        static bool inside;
        public static bool Asked => LandGeo.On && LandGeo.StartLow && !LeftOut;
        // the land is cut before the rig loads the sheet, so the rows are asked for early, like the crash's other land numbers
        static void Read() { N.First = CrashWatchSheet.Early("crash.forest_share_first", N.First); N.Next = CrashWatchSheet.Early("crash.forest_share_next", N.Next); N.Last = CrashWatchSheet.Early("crash.forest_share_last", N.Last); }
        // kept land is only taken again when this is the same
        static readonly System.Func<string> key = () => { if (!Asked) return ""; Read(); return $"full forest {N.First}/{N.Next}/{N.Last}"; };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Hook() { inside = false; LandStamps.Keys.Remove(key); LandStamps.Keys.Add(key); }

        /// <summary>The crash by the rule; null = not asked for, search as before. Called first by CrashLayout.Make, which it calls once for each limit</summary>
        public static CrashLayout Make(TerrainGen g, Vector3 site, float windToward, float searchM)
        {
            if (inside || !Asked || !CrashLayout.ByShare(g)) return null;
            Read(); float was = CrashLayout.ForestShareLeast; CrashLayout l = null; var tried = new List<float>(); inside = true;
            try
            {
                foreach (float limit in new[] { N.First, N.Next, N.Last })
                {
                    if (tried.Contains(limit)) continue; tried.Add(limit); CrashLayout.ForestShareLeast = limit; l = CrashLayout.Make(g, site, windToward, searchM);
                    if (!l.Ok) continue; string s = $"FULL FOREST: placed with a forest share of at least {limit:0.##}{(tried.Count > 1 ? $", no place with {string.Join(" nor ", tried.GetRange(0, tried.Count - 1))}" : "")}"; l.Notes.Add(s); Debug.Log($"CW crash: seed {g.Seed} {s}"); return l;
                }
                return l;
            }
            finally { CrashLayout.ForestShareLeast = was; inside = false; }
        }
    }

    // its three rows of numbers.csv
    static class CrashFullForestSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<CrashFullForest.Numbers>(() => new[] { CrashFullForest.N });
            SheetRows.H<CrashFullForest.Numbers>("crash.forest_share_first", n => n.First, (n, v) => n.First = v);
            SheetRows.H<CrashFullForest.Numbers>("crash.forest_share_next", n => n.Next, (n, v) => n.Next = v);
            SheetRows.H<CrashFullForest.Numbers>("crash.forest_share_last", n => n.Last, (n, v) => n.Last = v);
        }
    }
}
