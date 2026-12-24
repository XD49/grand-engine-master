using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Move;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // OFFICE-COREHOME-1, the snow trace (Lead 12-26): where does the deep loose snow on the way home come from? Print only, nothing changed.
    // -cwSnowTrace with -cw30 -cwHome:
    //  - SNOWMAP: a 3 m grid of loose snow and ground height within 250 m of the crash, taken at the start and 5 s later; every 10 s the
    //    whole map is compared with the start (how many points rose or fell by more than 0.1 m, the most, and where)
    //  - SNOWPT: fixed points on his way out (his crumbs 9, 15, 21 near the crash and 43 as a control), every 10 s once laid: loose,
    //    packed and total snow, the body's own loose reading, ground height, and the start and +5 s values from the map; "outside the window"
    //  - SNOWWIN: each time the ground window moves (GroundData.Shifted), and the map compared again 1 s after it
    //  - ROCKS: the rocks and their colliders within 250 m of the crash, at the start, +5 s, after each window move and every 60 s, when they change
    //  - SLOWOUT: on the walk out, once a second, the same shares as the SLOW lines of the walk home
    public static partial class CwProbe
    {
        static bool SnowTrace30 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSnowTrace") >= 0;
        static readonly int[] snowCrumbs30 = { 9, 15, 21, 43 };
        const float SnowR30 = 250f, SnowStep30 = 3f;
        static GroundData sd30; static Vector3 sOrg30; static float sT0 = -1f, sNext30, sRockNext30, sOutLog30, sShiftAt30 = -1f;
        static float[] sLoose0, sGround0, sLoose5, sGround5; static int sN30; static bool s5Done30; static int sShifts30;
        static string sRocks30 = ""; static readonly Dictionary<int, Vector3> sPts30 = new Dictionary<int, Vector3>();

        static void SnowBegin30(Vector3 crash)
        {
            if (!SnowTrace30) return;
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; sd30 = mb ? mb.Data : null;
            if (sd30 == null) { Say("  SNOWTRACE: no ground data on the body; no trace"); return; }
            sOrg30 = crash; sN30 = Mathf.CeilToInt(2f * SnowR30 / SnowStep30) + 1; sPts30.Clear(); s5Done30 = false; sShifts30 = 0; sShiftAt30 = -1f; sRocks30 = "";
            SnowTake30(out sLoose0, out sGround0); sT0 = Time.time; sNext30 = sT0 + 10f; sRockNext30 = sT0 + 60f; sOutLog30 = -9f;
            sd30.Shifted -= SnowShifted30; sd30.Shifted += SnowShifted30;
            EditorApplication.update -= SnowTick30; EditorApplication.update += SnowTick30;
            Say($"  SNOWTRACE on: map {sN30}x{sN30} points every {SnowStep30:0} m within {SnowR30:0} m of the crash; the window {sd30.SizeX:0} x {sd30.SizeZ:0} m at ({sd30.Origin.x:0}, {sd30.Origin.y:0}), cell {sd30.Cell:0.00} m");
            Say($"  SNOWMAP start: {SnowStats30(sLoose0, sGround0, null, null)}");
            SnowRocks30("start", true);
        }
        static void SnowEnd30() { EditorApplication.update -= SnowTick30; if (sd30 != null) sd30.Shifted -= SnowShifted30; sT0 = -1f; }

        static void SnowShifted30(int di, int dj)
        {
            sShifts30++; var p = T && T.Player ? T.Player.transform.position : Vector3.zero;
            Say($"  SNOWWIN {Time.time - sT0:0.0} s: the ground window moved {di}, {dj} points (move {sShifts30}); now at ({sd30.Origin.x:0}, {sd30.Origin.y:0}); he is {Flat(p - sOrg30).magnitude:0} m from the crash; phase: {phase30}; the crash is {(sd30.Contains(sOrg30.x, sOrg30.z) ? "inside" : "OUTSIDE")} the window");
            sShiftAt30 = Time.time + 1f;
        }

        static void SnowTick30()
        {
            if (sT0 < 0f || sd30 == null || !Application.isPlaying) return;
            float t = Time.time;
            if (!s5Done30 && t - sT0 >= 5f) { s5Done30 = true; SnowTake30(out sLoose5, out sGround5); Say($"  SNOWMAP +5 s: {SnowStats30(sLoose5, sGround5, sLoose0, sGround0)}"); SnowRocks30("+5 s", false); }
            for (int n = 0; n < snowCrumbs30.Length; n++) { int c = snowCrumbs30[n]; if (!sPts30.ContainsKey(c) && crumbs30.Count > c) { sPts30[c] = crumbs30[c]; Say($"  SNOWPT crumb {c} laid at {Flat(crumbs30[c] - sOrg30).magnitude:0} m from the crash ({t - sT0:0} s): {SnowPt30(c)}"); } }
            if (sShiftAt30 > 0f && t >= sShiftAt30) { sShiftAt30 = -1f; SnowCompare30($"1 s after window move {sShifts30}"); SnowPath30($"1 s after window move {sShifts30}"); SnowRocks30($"after window move {sShifts30}", false); }
            if (t >= sNext30) { sNext30 = t + 10f; SnowCompare30("every 10 s"); SnowPath30("every 10 s"); foreach (var c in sPts30.Keys) Say($"  SNOWPT {t - sT0:0} s crumb {c}: {SnowPt30(c)}"); }
            if (t >= sRockNext30) { sRockNext30 = t + 60f; SnowRocks30($"{t - sT0:0} s", false); }
            if (phase30 == "the walk to the sleeper" && t - sOutLog30 >= 1f) { sOutLog30 = t; Say($"  SLOWOUT {t - sT0:0} s, crumb {crumbs30.Count - 1}, {Flat(T.Player.transform.position - sOrg30).magnitude:0} m from the crash: {SnowShares30()}"); }
        }

        static void SnowTake30(out float[] loose, out float[] ground)
        {
            loose = new float[sN30 * sN30]; ground = new float[sN30 * sN30];
            for (int j = 0; j < sN30; j++) for (int i = 0; i < sN30; i++)
            {
                float x = sOrg30.x - SnowR30 + i * SnowStep30, z = sOrg30.z - SnowR30 + j * SnowStep30; int k = j * sN30 + i;
                if ((x - sOrg30.x) * (x - sOrg30.x) + (z - sOrg30.z) * (z - sOrg30.z) > SnowR30 * SnowR30 || !sd30.Contains(x, z)) { loose[k] = float.NaN; ground[k] = float.NaN; continue; }
                loose[k] = sd30.LooseDepth(x, z); ground[k] = sd30.GroundHeight(x, z);
            }
        }
        static string SnowStats30(float[] l, float[] g, float[] l0, float[] g0)
        {
            int n = 0, outN = 0, up = 0, down = 0, gMoved = 0, deep = 0; float sum = 0f, upMax = 0f, downMax = 0f, gMax = 0f; int upK = -1;
            for (int k = 0; k < l.Length; k++)
            {
                if (float.IsNaN(l[k])) { outN++; continue; }
                n++; sum += l[k]; if (l[k] >= 0.5f) deep++;
                if (l0 == null || float.IsNaN(l0[k])) continue;
                float d = l[k] - l0[k]; if (d > 0.1f) { up++; if (d > upMax) { upMax = d; upK = k; } } else if (d < -0.1f) { down++; downMax = Mathf.Min(downMax, d); }
                float dg = Mathf.Abs(g[k] - g0[k]); if (dg > 0.1f) { gMoved++; gMax = Mathf.Max(gMax, dg); }
            }
            string s = $"{n} points read ({outN} outside the circle or the window), loose mean {(n > 0 ? sum / n : 0f):0.00} m, {deep} at 0.5 m or more";
            if (l0 != null) s += $"; against the start: {up} rose > 0.1 m (most +{upMax:0.00}{(upK >= 0 ? " at " + SnowWhere30(upK) : "")}), {down} fell > 0.1 m (most {downMax:0.00}); ground height moved > 0.1 m at {gMoved} (most {gMax:0.00})";
            return s;
        }
        static string SnowWhere30(int k) { var p = new Vector3(sOrg30.x - SnowR30 + (k % sN30) * SnowStep30, 0f, sOrg30.z - SnowR30 + (k / sN30) * SnowStep30); var d = p - sOrg30; d.y = 0f; return $"{d.magnitude:0} m from the crash, {d.x:0} east {d.z:0} north"; }
        static void SnowCompare30(string when)
        {
            SnowTake30(out var l, out var g);
            Say($"  SNOWMAP {Time.time - sT0:0} s ({when}; he is {Flat(T.Player.transform.position - sOrg30).magnitude:0} m from the crash; window moves {sShifts30}): {SnowStats30(l, g, sLoose0, sGround0)}");
        }
        // his whole way out (every crumb): how many are inside the window, how many the fine prints still call trodden, and what the feet read there
        static void SnowPath30(string when)
        {
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; if (!mb || crumbs30.Count < 3) return;
            int inN = 0, trod = 0, deep = 0, packedN = 0; float feet = 0f, grid = 0f; int firstDeep = -1, lastDeep = -1;
            for (int c = 2; c < crumbs30.Count; c++)
            {
                var p = crumbs30[c]; if (!sd30.Contains(p.x, p.z)) continue; inN++;
                if (mb.Prints && mb.Prints.PressDepth(p.x, p.z) > 0.01f) trod++;
                if (sd30.PackedDepth(p.x, p.z) > 0.05f) packedN++;
                float fr = mb.LooseUnder(p.x, p.z); feet += fr; grid += sd30.LooseDepth(p.x, p.z);
                if (fr >= 0.45f) { deep++; if (firstDeep < 0) firstDeep = c; lastDeep = c; }
            }
            Say($"  SNOWPATH {Time.time - sT0:0} s ({when}; he is {Flat(T.Player.transform.position - sOrg30).magnitude:0} m from the crash; window moves {sShifts30}; print shifts taken {(mb.Prints ? mb.Prints.ShiftsTaken : -1)}): his way out has {crumbs30.Count - 2} crumbs, {inN} inside the window; fine prints trodden at {trod}; grid packed > 0.05 m at {packedN}; the feet would read loose {(inN > 0 ? feet / inN : 0f):0.00} m on average (the grid {(inN > 0 ? grid / inN : 0f):0.00}); {deep} crumbs read 0.45 m or more{(deep > 0 ? $" (crumbs {firstDeep} to {lastDeep})" : "")}");
        }
        static string SnowPt30(int c)
        {
            var p = sPts30[c]; if (!sd30.Contains(p.x, p.z)) return "outside the window";
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null;
            int i = Mathf.Clamp(Mathf.RoundToInt((p.x - sOrg30.x + SnowR30) / SnowStep30), 0, sN30 - 1), j = Mathf.Clamp(Mathf.RoundToInt((p.z - sOrg30.z + SnowR30) / SnowStep30), 0, sN30 - 1); int k = j * sN30 + i;
            string at0 = sLoose0 != null && !float.IsNaN(sLoose0[k]) ? $"{sLoose0[k]:0.00}" : "-", at5 = sLoose5 != null && !float.IsNaN(sLoose5[k]) ? $"{sLoose5[k]:0.00}" : "-";
            return $"loose {sd30.LooseDepth(p.x, p.z):0.00} m, packed {sd30.PackedDepth(p.x, p.z):0.00}, total {sd30.SnowDepth(p.x, p.z):0.00}, the pack reads loose {(mb && mb.Pack != null ? mb.Pack.LooseDepth(p.x, p.z) : -1f):0.00}; THE FEET READ {(mb ? mb.LooseUnder(p.x, p.z) : -1f):0.00}{SnowPointLP30(mb, p)} (fine print pressed {(mb && mb.Prints ? mb.Prints.PressDepth(p.x, p.z) : -1f):0.000} m: {(mb && mb.Prints && mb.Prints.PressDepth(p.x, p.z) > 0.01f ? "trodden" : "NOT trodden")}); ground {sd30.GroundHeight(p.x, p.z):0.00}; the map's nearest point (within {SnowStep30 * 0.71f:0.0} m) had loose {at0} at the start, {at5} at +5 s";
        }
        // the nearest point of the body's ground: its loose snow and the snow pressed by walking (what LooseUnder adds back where nothing is trodden)
        static string SnowPointLP30(MoveBody mb, Vector3 p)
        {
            if (!mb || mb.Pack == null || !mb.Pack.Ground.NearestPoint(p.x, p.z, out int i, out int j)) return "";
            var g = mb.Pack.Ground; return $" [its point: loose {g.PointLoose(i, j):0.000}, pressed by walking {g.PointPressed(i, j):0.000}]";
        }
        static string SnowShares30()
        {
            var mbS = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; var wk = T.Player; if (!mbS) return "no body";
            return $"speed {wk.Speed:0.00}; shares: snow {mbS.SnowShare:0.00} (loose {mbS.Loose:0.00} m, packed {mbS.Packed:0.00}, sunk {mbS.Sunk:0.00}), wind {mbS.WindShare:0.00}, load {mbS.LoadShare:0.00} ({wk.CarriedKg:0.0} kg), wade {mbS.WadeShare:0.00}, all {mbS.SpeedShare:0.00}; slope {mbS.SlopeDeg:0} deg; held (cold/health) {wk.HeldSpeedShare:0.00}; sprinting {mbS.Sprinting}, stamina {mbS.Stamina:0}/{mbS.Top:0}; warmth {cb30.Warmth:0}";
        }
        static void SnowRocks30(string when, bool always)
        {
            var seen = new SortedDictionary<string, int>();
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
            {
                if (!c || c is TerrainCollider || !c.enabled || !c.gameObject.activeInHierarchy) continue;
                string nm = c.transform.root.name + "/" + c.name; if (nm.IndexOf("rock", System.StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (Flat(c.bounds.center - sOrg30).magnitude > SnowR30) continue;
                string key = c.transform.root.name; seen[key] = seen.TryGetValue(key, out int v) ? v + 1 : 1;
            }
            var sb = new System.Text.StringBuilder(); int all = 0; foreach (var kv in seen) { sb.Append(kv.Key).Append(' ').Append(kv.Value).Append("; "); all += kv.Value; }
            string now = sb.ToString(); if (!always && now == sRocks30) return;
            Say($"  ROCKS {when}: {all} rock colliders within {SnowR30:0} m of the crash{(sRocks30.Length > 0 && now != sRocks30 ? " (CHANGED)" : "")}: {now}"); sRocks30 = now;
        }
    }
}
