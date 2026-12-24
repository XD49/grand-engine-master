using System.Linq;
using System.Collections;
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
    // OFFICE-SNOW-RELOAD-1 step 1 (Lead 12-26), print only: at each fixed point the grid point's five values (packedGen = BasePackedAt,
    // snowGen = BaseSnowAt, PressedAt, loose, packed) and the generator's crust share; at the start, +5 s, just before its page leaves
    // (PageExported) and right after it comes back (PageImported: the seed's FillPage, then the stored page on top; FillPage alone sets
    // snowGen and packedGen, ImportPage only loose and packed, so the two base values printed then are FillPage's). SNOWX: the point
    // (1.5, -135.7) and 4 more 1 m apart towards the crash, the same values, and the SLOW shares while he is within 2 m of one.
    public static partial class CwProbe
    {
        static bool SnowTrace30 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSnowTrace") >= 0;
        static readonly int[] snowCrumbs30 = { 9, 15, 21, 43 };
        const float SnowR30 = 250f, SnowStep30 = 3f;
        static GroundData sd30; static Vector3 sOrg30; static float sT0 = -1f, sNext30, sRockNext30, sOutLog30, sShiftAt30 = -1f;
        static float[] sLoose0, sGround0, sLoose5, sGround5; static int sN30; static bool s5Done30; static int sShifts30;
        static readonly Vector3[] sX30 = new Vector3[5]; static float sXLog30 = -9f;
        static float sOddLog30 = -9f; static Vector3 sOddLast30; static string sStillDir30;
        static string sRocks30 = ""; static readonly Dictionary<int, Vector3> sPts30 = new Dictionary<int, Vector3>();

        static void SnowBegin30(Vector3 crash)
        {
            if (!SnowTrace30) return;
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; sd30 = mb ? mb.Data : null;
            if (sd30 == null) { Say("  SNOWTRACE: no ground data on the body; no trace"); return; }
            sOrg30 = crash; sN30 = Mathf.CeilToInt(2f * SnowR30 / SnowStep30) + 1; sPts30.Clear(); s5Done30 = false; sShifts30 = 0; sShiftAt30 = -1f; sRocks30 = "";
            SnowTake30(out sLoose0, out sGround0); sT0 = Time.time; sNext30 = sT0 + 10f; sRockNext30 = sT0 + 60f; sOutLog30 = -9f;
            sd30.Shifted -= SnowShifted30; sd30.Shifted += SnowShifted30;
            sd30.PageExported -= SnowPageOut30; sd30.PageExported += SnowPageOut30; sd30.PageImported -= SnowPageIn30; sd30.PageImported += SnowPageIn30;
            { var x0 = new Vector3(1.5f, 0f, -135.7f); var d = Flat(sOrg30 - x0); d = d.sqrMagnitude > 0.01f ? d.normalized : Vector3.forward; for (int n = 0; n < sX30.Length; n++) sX30[n] = x0 + d * n; }
            var tg = Object.FindAnyObjectByType<GE.Survival.Terrain.TerrainOne>(); var gen = tg ? tg.Gen : null;
            Say($"  SNOWGEN: the generator's born snow {(gen != null ? gen.BornSnowM : -1f):0.000} m, crust {(gen != null ? gen.BornPackedM : -1f):0.000} m, crust share {(gen != null ? gen.PackedShare : -1f):0.000}; the window {(tg && tg.Window != null ? "streams" : "does not stream")}");
            SnowXs30("start"); SnowBare30("start");
            sStillDir30 = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../../office-runs/snowreload1/stills")); System.IO.Directory.CreateDirectory(sStillDir30);
            EditorApplication.update -= SnowTick30; EditorApplication.update += SnowTick30;
            Say($"  SNOWTRACE on: map {sN30}x{sN30} points every {SnowStep30:0} m within {SnowR30:0} m of the crash; the window {sd30.SizeX:0} x {sd30.SizeZ:0} m at ({sd30.Origin.x:0}, {sd30.Origin.y:0}), cell {sd30.Cell:0.00} m");
            Say($"  SNOWMAP start: {SnowStats30(sLoose0, sGround0, null, null)}");
            SnowRocks30("start", true);
        }
        static void SnowEnd30() { EditorApplication.update -= SnowTick30; if (sd30 != null) { sd30.Shifted -= SnowShifted30; sd30.PageExported -= SnowPageOut30; sd30.PageImported -= SnowPageIn30; } sT0 = -1f; }
        // the five values of the grid point nearest (x, z), and the generator's crust for that much born snow
        static string SnowFive30(Vector3 p)
        {
            if (sd30 == null || !sd30.Contains(p.x, p.z)) return "outside the window";
            sd30.Nearest(p.x, p.z, out int i, out int j);
            return $"packedGen {sd30.BasePackedAt(i, j):0.000}, snowGen {sd30.BaseSnowAt(i, j):0.000}, pressed {sd30.PressedAt(i, j):0.000}, loose {sd30.LooseAt(i, j):0.000}, packed {sd30.PackedAt(i, j):0.000}";
        }
        static bool InPage30(Vector3 p, GroundData.Page pg, int i0, int j0)
        {
            if (!sd30.Contains(p.x, p.z)) return false; sd30.Nearest(p.x, p.z, out int i, out int j);
            return i >= i0 && j >= j0 && i < i0 + pg.W && j < j0 + pg.H;
        }
        static void SnowPageOut30(GroundData.Page pg, int i0, int j0) => SnowPageSay30(pg, i0, j0, sd30.SaveExport ? "read for a save" : "just before its page leaves", true);
        static void SnowPageIn30(GroundData.Page pg, int i0, int j0) => SnowPageSay30(pg, i0, j0, "right after its page came back (FillPage, then ImportPage)", false);
        static void SnowPageSay30(GroundData.Page pg, int i0, int j0, string when, bool outgoing)
        {
            if (sT0 < 0f || sd30 == null) return;
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null;
            foreach (var kv in sPts30) if (InPage30(kv.Value, pg, i0, j0)) Say($"  SNOWPAGE {Time.time - sT0:0.0} s crumb {kv.Key}, {when} (page changed {pg.Changed}, snow stored {pg.Loose != null}): {SnowFive30(kv.Value)}{(outgoing || !mb ? "" : $"; THE FEET READ {mb.LooseUnder(kv.Value.x, kv.Value.z):0.00}")}");
            for (int n = 0; n < sX30.Length; n++) if (InPage30(sX30[n], pg, i0, j0)) Say($"  SNOWPAGE {Time.time - sT0:0.0} s SNOWX {n}, {when} (page changed {pg.Changed}, snow stored {pg.Loose != null}): {SnowFive30(sX30[n])}");
        }
        static void SnowXs30(string when)
        {
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null;
            for (int n = 0; n < sX30.Length; n++) { var p = sX30[n]; Say($"  SNOWX {when} point {n} ({p.x:0.0}, {p.z:0.0}), {Flat(p - sOrg30).magnitude:0.0} m from the crash: {SnowFive30(p)}{(mb && sd30.Contains(p.x, p.z) ? $"; THE FEET READ {mb.LooseUnder(p.x, p.z):0.00}; ground {sd30.GroundHeight(p.x, p.z):0.00}" : "")}"); }
        }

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
            if (!s5Done30 && t - sT0 >= 5f) { s5Done30 = true; SnowTake30(out sLoose5, out sGround5); Say($"  SNOWMAP +5 s: {SnowStats30(sLoose5, sGround5, sLoose0, sGround0)}"); SnowRocks30("+5 s", false); SnowXs30("+5 s"); SnowBare30("+5 s"); foreach (var c in sPts30.Keys) Say($"  SNOWPT +5 s crumb {c}: {SnowPt30(c)}"); }
            if (t - sXLog30 >= 1f && T && T.Player) { var pp = T.Player.transform.position; for (int n = 0; n < sX30.Length; n++) if (Flat(pp - sX30[n]).magnitude < 2f) { sXLog30 = t; Say($"  SNOWX {t - sT0:0} s he is {Flat(pp - sX30[n]).magnitude:0.0} m from point {n} ({phase30}): {SnowShares30()}"); break; } }
            for (int n = 0; n < snowCrumbs30.Length; n++) { int c = snowCrumbs30[n]; if (!sPts30.ContainsKey(c) && crumbs30.Count > c) { sPts30[c] = crumbs30[c]; Say($"  SNOWPT crumb {c} laid at {Flat(crumbs30[c] - sOrg30).magnitude:0} m from the crash ({t - sT0:0} s): {SnowPt30(c)}"); } }
            if (sShiftAt30 > 0f && t >= sShiftAt30) { sShiftAt30 = -1f; SnowBare30($"1 s after window move {sShifts30}"); if (phase30 == "the walk to the sleeper" || phase30 == "the walk home with the core") SnowStill30($"move{sShifts30}"); SnowCompare30($"1 s after window move {sShifts30}"); SnowPath30($"1 s after window move {sShifts30}"); SnowRocks30($"after window move {sShifts30}", false); foreach (var c in sPts30.Keys) Say($"  SNOWPT 1 s after window move {sShifts30} crumb {c}: {SnowPt30(c)}"); SnowXs30($"1 s after window move {sShifts30}"); }
            if (t >= sNext30) { sNext30 = t + 10f; SnowCompare30("every 10 s"); SnowPath30("every 10 s"); foreach (var c in sPts30.Keys) { Say($"  SNOWPT {t - sT0:0} s crumb {c}: {SnowPt30(c)}"); Say($"  TRAIL {t - sT0:0} s crumb {c}: {SnowTrail30(sPts30[c])}"); } }
            if (t >= sRockNext30) { sRockNext30 = t + 60f; SnowRocks30($"{t - sT0:0} s", false); }
            if (phase30 == "the walk to the sleeper" && T && T.Player && t - sOddLog30 >= 0.5f) { float dc = Flat(T.Player.transform.position - sOrg30).magnitude; if (dc >= 285f && dc <= 312f) { sOddLog30 = t; Say($"  ODD {t - sT0:0.0} s: {SnowOdd30()}"); } }
            if (phase30 == "the walk to the sleeper" && t - sOutLog30 >= 1f) { sOutLog30 = t; Say($"  SLOWOUT {t - sT0:0} s, crumb {crumbs30.Count - 1}, {Flat(T.Player.transform.position - sOrg30).magnitude:0} m from the crash: {SnowShares30()}"); }
        }

        // OFFICE-SNOW-RELOAD-1 (Lead): the stretch 285 to 312 m out, every 0.5 s: where he is, how far he got, grounded or sliding, what he touches
        static string SnowOdd30()
        {
            var pl = T.Player; var me = pl.transform.position; var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null;
            float moved = Flat(me - sOddLast30).magnitude; sOddLast30 = me; var v = pl.FlatVelocity;
            var on = Physics.OverlapCapsule(me + Vector3.up * 0.35f, me + Vector3.up * 1.6f, 0.75f, ~0, QueryTriggerInteraction.Ignore).Where(c => !c.transform.IsChildOf(pl.transform)).Select(c => $"{(c.transform.parent ? c.transform.parent.name : "")}/{c.name}").Distinct().Take(5);
            return $"at ({me.x:0.00}, {me.y:0.00}, {me.z:0.00}), {Flat(me - sOrg30).magnitude:0.0} m from the crash, moved {moved:0.00} m since the last line; grounded {pl.Grounded}, sliding {(mb ? mb.Sliding : false)}, fall {(mb ? mb.FallDeg : -1f):0} deg, slope {(mb ? mb.SlopeDeg : -1f):0} deg; speed {pl.Speed:0.00}, flat velocity ({v.x:0.00}, {v.z:0.00}); keys W {GE.Survival.Loop.EditorTools.GateInput.Down(UnityEngine.InputSystem.Key.W)} Shift {GE.Survival.Loop.EditorTools.GateInput.Down(UnityEngine.InputSystem.Key.LeftShift)}; hands {(mb ? mb.Hands : false)}, scramble {(mb ? mb.Scramble : false)}, refused {(mb ? mb.Refused : false)}; loose {(mb ? mb.Loose : -1f):0.00}, packed {(mb ? mb.Packed : -1f):0.00}; touching [{string.Join(" | ", on)}]; {SnowHold30(pl, me)}";
        }
        // OFFICE-SNOW-RELOAD-1 (Lead, the hill): who holds his walk (the walker's speed shares, each by its owner and field), the
        // climb and act states, his stamina cap, the ground kind under him and anything solid but the ground within 2 m
        static string SnowHold30(Walker pl, Vector3 me)
        {
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            var dict = typeof(Walker).GetField("speedShares", bf)?.GetValue(pl) as System.Collections.IDictionary;
            var comps = pl.GetComponentsInChildren<MonoBehaviour>(true).Concat(Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Where(c => c && (c.GetType().Name.StartsWith("MixClimber") || c.GetType().Name == "ColdBody"))).Distinct().ToList();
            var held = new List<string>();
            if (dict != null) foreach (System.Collections.DictionaryEntry e in dict)
            {
                string who = e.Key is Object uo && uo ? uo.GetType().Name : null;
                if (who == null) foreach (var c in comps) { foreach (var f in c.GetType().GetFields(bf)) if (f.FieldType == typeof(object) && ReferenceEquals(f.GetValue(c), e.Key)) { who = c.GetType().Name + "." + f.Name; break; } if (who != null) break; }
                held.Add($"{who ?? e.Key.GetType().Name} {(float)e.Value:0.00}");
            }
            string st = "";
            foreach (var c in comps)
            {
                var t = c.GetType(); string n = t.Name;
                if (n == "MixBody") { object cn = t.GetProperty("ClimbNow")?.GetValue(c); st += $"; climbing {t.GetProperty("Climbing")?.GetValue(c)}, exiting {t.GetProperty("ClimbExiting")?.GetValue(c)}, climb {(cn == null ? "none" : (cn.GetType().GetField("name")?.GetValue(cn) ?? cn.ToString()))}, climb time {t.GetProperty("ClimbTime")?.GetValue(c):0.0}"; }
                else if (n == "MoveAct") st += $"; act {t.GetProperty("Now")?.GetValue(c)}";
                else if (n == "MixClimberWorld") { var ll = t.GetProperty("LastLedge")?.GetValue(c); st += $"; hands cap {t.GetProperty("HandsCap")?.GetValue(c)}, last ledge {(ll == null ? "none" : ll.ToString())}"; }
            }
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null;
            string kind = "?"; if (sd30 != null && sd30.Contains(me.x, me.z)) { sd30.Nearest(me.x, me.z, out int i, out int j); kind = sd30.KindAt(i, j).ToString(); }
            var near = Physics.OverlapSphere(me + Vector3.up * 0.9f, 2f, ~0, QueryTriggerInteraction.Ignore).Where(c => !c.transform.IsChildOf(pl.transform) && !c.name.Contains("ground") && !c.name.Contains("keep-out")).Select(c => $"{(c.transform.parent ? c.transform.parent.name : "")}/{c.name} {Vector3.Distance(c.ClosestPoint(me + Vector3.up * 0.9f), me + Vector3.up * 0.9f):0.0} m").Distinct().Take(6);
            // Checker: the free climber (FreeClimber.OnWall), Mix.Climbing, Held, and what Walker.Speed is made of (the controller's velocity vs his walk)
            var fc = Object.FindAnyObjectByType<GE.Survival.AnimMix.FreeClimber>();
            object fv = typeof(Walker).GetField("flatVel", bf)?.GetValue(pl), vyv = typeof(Walker).GetField("vy", bf)?.GetValue(pl);
            var cc = pl.GetComponent<CharacterController>();
            st += $"; free climber {(fc ? (fc.OnWall ? "ON the wall (" + fc.Now + ": " + fc.Note + ")" : "off") + $", attaches {fc.Attaches}, face {fc.FaceDeg:0} deg" : "none")}; {SnowLive30()}; Held {pl.Held}; rules {(pl.Rules == null ? "none" : pl.Rules.GetType().Name)}; controller velocity {(cc ? cc.velocity.ToString("0.00") : "-")}; walk flatVel {fv}; vy {vyv:0.00}";
            return $"HELD BY [{string.Join(", ", held)}] (the walk's share {pl.HeldSpeedShare:0.00}){st}; stamina {(mb ? mb.Stamina : -1f):0}/{(mb ? mb.Top : -1f):0}; ground kind {kind}; solid within 2 m but the ground [{string.Join(" | ", near)}]";
        }
        // OFFICE-SNOW-RELOAD-1 (Lead): dry land (no water, not rock) with no born snow in the whole window, and the nearest such point to him
        static void SnowBare30(string when)
        {
            if (sd30 == null) return; int n = 0, dry = 0; float best = float.MaxValue; Vector3 bp = default; var me = T && T.Player ? T.Player.transform.position : sOrg30;
            for (int j = 0; j < sd30.Nz; j++) for (int i = 0; i < sd30.Nx; i++)
            {
                if (sd30.HasWater(i, j) || sd30.KindAt(i, j) == GroundKind.Rock) continue; dry++;
                if (sd30.BaseSnowAt(i, j) > 0.001f) continue; n++;
                var p = new Vector3(sd30.Origin.x + i * sd30.Cell, 0f, sd30.Origin.y + j * sd30.Cell); float d = Flat(p - me).magnitude; if (d < best) { best = d; bp = p; }
            }
            string near = n > 0 ? $"; the nearest {best:0} m from him at ({bp.x:0}, {bp.z:0}), {Flat(bp - sOrg30).magnitude:0} m from the crash, bearing off his view {(T && T.Camera ? Mathf.DeltaAngle(T.Camera.Yaw, Mathf.Atan2(bp.x - me.x, bp.z - me.z) * Mathf.Rad2Deg) : 0f):0} deg" : "";
            Say($"  BARE {when}: {n} of {dry} dry land points (no water, not rock) in the window have no born snow{near}");
        }
        // OFFICE-SNOW-RELOAD-1 (Lead): one still pair by a pond at the start, no walking first. -cwPond pick: the run without the fix finds
        // the largest patch of dry land with no born snow away from any water's edge and with a pond near it, and writes the camera to
        // stills/pond_spot.txt; -cwPond use: the run with the fix reads that file. A test camera of its own renders to a texture (no HUD).
        // Lead: is the camera bob (WalkPlayCam) live here, and the old body (BodyRig)? Each by its enabled state, with the bob's size
        static float SnowLooseAt30(Vector3 p) { if (sd30 == null || !sd30.Contains(p.x, p.z)) return -1f; sd30.Nearest(p.x, p.z, out int i, out int j); return sd30.LooseAt(i, j); }
        static string SnowLive30()
        {
            // by type name: the probe's assembly does not reference the WalkPlay or Anim assemblies
            var all = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var cams = all.Where(x => x && x.GetType().Name == "WalkPlayCam").ToList(); var bodies = all.Where(x => x && x.GetType().Name == "BodyRig").ToList();
            System.Func<object, string, float> fl = (o, n) => { if (o == null) return -1f; var f = o.GetType().GetField(n); return f != null ? System.Convert.ToSingle(f.GetValue(o)) : -1f; };
            string c = cams.Count == 0 ? "camera bob: none in the scene" : "camera bob: " + string.Join(", ", cams.Select(x => { var feel = x.GetType().GetField("Feel")?.GetValue(x); return $"{(x.isActiveAndEnabled ? "LIVE" : "off")} (bob {fl(feel, "bobCm"):0.0} cm, sway {fl(feel, "swayCm"):0.0} cm)"; }));
            string b = bodies.Count == 0 ? "BodyRig: none in the scene" : "BodyRig: " + string.Join(", ", bodies.Select(x => $"{(x.isActiveAndEnabled ? "LIVE" : "off")} on {x.gameObject.name}"));
            return c + "; " + b;
        }
        static IEnumerator SnowPond30()
        {
            var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-cwPond"); string mode = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : "pick";
            yield return Seconds(8f); var d = sd30; if (d == null) { Say("  POND: no ground data"); yield break; }
            string spotF = System.IO.Path.Combine(sStillDir30, "pond_spot.txt"); Vector3 cp, look; float fov = 55f; Vector3 patch, pond;
            const float B = 3f; int bn = Mathf.CeilToInt(2f * 220f / B); var bare = new int[bn, bn]; var wet = new bool[bn, bn]; var wetN = new int[bn, bn];
            System.Func<float, float, (int, int)> bin = (x, z) => (Mathf.FloorToInt((x - sOrg30.x + 220f) / B), Mathf.FloorToInt((z - sOrg30.z + 220f) / B));
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++)
            {
                float x = d.Origin.x + i * d.Cell, z = d.Origin.y + j * d.Cell; var (bx, bz) = bin(x, z); if (bx < 0 || bz < 0 || bx >= bn || bz >= bn) continue;
                if (d.HasWater(i, j)) { wet[bx, bz] = true; wetN[bx, bz]++; continue; }
                if (d.KindAt(i, j) != GroundKind.Rock && d.BaseSnowAt(i, j) <= 0.001f) bare[bx, bz]++;
            }
            if (mode == "pick")
            {
                int best = -1; int bbx = 0, bbz = 0; var me0 = T && T.Player ? T.Player.transform.position : sOrg30;
                for (int bz = 15; bz < bn - 15; bz++) for (int bx = 15; bx < bn - 15; bx++)
                {
                    { var bc = new Vector3(sOrg30.x + bx * B - 220f, 0f, sOrg30.z + bz * B - 220f); if (Flat(bc - me0).magnitude > 95f) continue; } // the ground is drawn from the data only within TerrainSettings.drawRadius (128 m) of him
                    int sc = 0, pw = 0;
                    for (int v = -5; v <= 5; v++) for (int u = -5; u <= 5; u++) { if (u * u + v * v > 25) continue; int x = bx + u, z = bz + v; bool edge = false; for (int b = -1; b <= 1 && !edge; b++) for (int a2 = -1; a2 <= 1; a2++) if (wet[x + a2, z + b]) { edge = true; break; } if (!edge) sc += bare[x, z]; }
                    for (int v = -15; v <= 15; v++) for (int u = -15; u <= 15; u++) pw += wetN[bx + u, bz + v];
                    if (pw >= 150 && sc > best) { best = sc; bbx = bx; bbz = bz; }
                }
                if (best <= 0) { Say("  POND: no bare patch with a pond near it within 95 m of him"); yield break; }
                patch = new Vector3(sOrg30.x + bbx * B - 220f + B / 2, 0f, sOrg30.z + bbz * B - 220f + B / 2);
                Vector3 ws = Vector3.zero; int wn = 0; for (int v = -15; v <= 15; v++) for (int u = -15; u <= 15; u++) { int c = wetN[bbx + u, bbz + v]; if (c > 0) { ws += new Vector3(sOrg30.x + (bbx + u) * B - 220f, 0f, sOrg30.z + (bbz + v) * B - 220f) * c; wn += c; } }
                pond = ws / Mathf.Max(1, wn);
                var dir = Flat(patch - pond); dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector3.forward;
                cp = patch + dir * 12f; if (Flat(cp - me0).magnitude > 110f) cp = patch - dir * 2f; float gy = Mathf.Max(d.GroundHeight(cp.x, cp.z), d.GroundHeight(patch.x, patch.z)); cp.y = gy + 9f;
                look = Vector3.Lerp(patch, pond, 0.35f); look.y = d.GroundHeight(look.x, look.z);
                patch.y = d.GroundHeight(patch.x, patch.z); pond.y = d.GroundHeight(pond.x, pond.z);
                System.IO.File.WriteAllText(spotF, string.Join(" ", new[] { cp.x, cp.y, cp.z, look.x, look.y, look.z, patch.x, patch.y, patch.z, pond.x, pond.y, pond.z }.Select(f => f.ToString("R", System.Globalization.CultureInfo.InvariantCulture))));
                Say($"  POND pick: patch at ({patch.x:0}, {patch.z:0}) with {best} points of dry land with no born snow within 15 m (away from the water's edge), the pond's middle at ({pond.x:0}, {pond.z:0}); {Flat(patch - sOrg30).magnitude:0} m from the crash");
            }
            else
            {
                if (!System.IO.File.Exists(spotF)) { Say("  POND: no pond_spot.txt (run -cwPond pick first)"); yield break; }
                var v = System.IO.File.ReadAllText(spotF).Split(' ').Select(t => float.Parse(t, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                cp = new Vector3(v[0], v[1], v[2]); look = new Vector3(v[3], v[4], v[5]); patch = new Vector3(v[6], v[7], v[8]); pond = new Vector3(v[9], v[10], v[11]);
                if (mode == "place")
                {
                    // Lead: he is PLACED, with the game's own teleport (Walker.Teleport), 35 m from the patch on the camera's side, and waits until the ground settles
                    var dir = Flat(patch - pond); dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector3.forward; var at = patch + dir * 35f;
                    int sh0 = sShifts30; float yawP = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
                    if (d.Contains(at.x, at.z)) at.y = d.GroundHeight(at.x, at.z) + 0.6f; else at.y = cp.y;
                    T.Player.Teleport(at, yawP); Say($"  POND place: he is placed by Walker.Teleport at ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}), {Flat(at - patch).magnitude:0} m from the patch");
                    float tw = Time.time, lastSh = Time.time; int shSeen = sShifts30;
                    while (Time.time - tw < 60f) { if (sShifts30 != shSeen) { shSeen = sShifts30; lastSh = Time.time; } if (Time.time - tw >= 12f && Time.time - lastSh >= 8f) break; yield return null; }
                    var me = T.Player.transform.position; d = sd30;
                    float sg = 0f; int sn = 0, sb = 0; for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) { var pp = d.PointAt(i, j); if (Flat(pp - patch).magnitude > 15f || d.HasWater(i, j) || d.KindAt(i, j) == GroundKind.Rock) continue; sn++; sg += d.BaseSnowAt(i, j); if (d.BaseSnowAt(i, j) <= 0.001f) sb++; }
                    Say($"  POND placed and settled after {Time.time - tw:0.0} s: the ground window moved {sShifts30 - sh0} times; he stands at ({me.x:0.0}, {me.z:0.0}), {Flat(me - patch).magnitude:0} m from the patch (drawn within 128 m: {(Flat(me - patch).magnitude < 128f ? "yes" : "NO")}); the patch (15 m): {sn} dry points, {sb} with no born snow, born snow mean {(sn > 0 ? sg / sn : 0f):0.000} m, loose at its middle {SnowLooseAt30(patch):0.000} m; {SnowLive30()}");
                }
            }
            var go = new GameObject("pond test camera"); var cam = go.AddComponent<Camera>(); var mc = Camera.main; if (mc) cam.CopyFrom(mc);
            cam.transform.position = cp; cam.transform.rotation = Quaternion.LookRotation(look - cp); cam.fieldOfView = fov; cam.nearClipPlane = 0.1f; cam.farClipPlane = 2000f;
            yield return null; yield return null;
            int inView = 0, inViewBare = 0, patchN = 0; float patchSnow = 0f;
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++)
            {
                if (d.HasWater(i, j) || d.KindAt(i, j) == GroundKind.Rock) continue; var p = d.PointAt(i, j);
                var vp = cam.WorldToViewportPoint(p); if (T && T.Player && Flat(p - T.Player.transform.position).magnitude > 128f) continue; if (vp.z <= 0f || vp.z > 150f || vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f) continue;
                inView++; if (d.BaseSnowAt(i, j) <= 0.001f) inViewBare++;
                if (Flat(p - patch).magnitude <= 15f) { patchN++; patchSnow += d.BaseSnowAt(i, j); }
            }
            var rt = new RenderTexture(1920, 1080, 24); cam.targetTexture = rt; cam.Render(); var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); tex.Apply(); RenderTexture.active = prev; cam.targetTexture = null;
            string f = System.IO.Path.Combine(sStillDir30, $"pond_{System.Environment.GetEnvironmentVariable("CW_STILLTAG") ?? "run"}.png"); System.IO.File.WriteAllBytes(f, tex.EncodeToPNG());
            Object.DestroyImmediate(tex); rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(go);
            Say($"  POND still {System.IO.Path.GetFileName(f)} ({mode}): he stands at ({(T && T.Player ? T.Player.transform.position.x : 0f):0}, {(T && T.Player ? T.Player.transform.position.z : 0f):0}); camera at ({cp.x:0.0}, {cp.y:0.0}, {cp.z:0.0}) looking at ({look.x:0.0}, {look.y:0.0}, {look.z:0.0}), field of view {fov:0} deg, 1920x1080, no HUD; clock {O.Clock.Face}; dry land points in view (drawn: within 128 m of him; not checked for hiding) {inView}, with no born snow {inViewBare}; the patch (15 m): {patchN} dry points, born snow mean {(patchN > 0 ? patchSnow / patchN : 0f):0.000} m");
        }
        static void SnowStill30(string name)
        {
            string f = System.IO.Path.Combine(sStillDir30, $"{System.Environment.GetEnvironmentVariable("CW_STILLTAG") ?? "run"}_{name}.png");
            ScreenCapture.CaptureScreenshot(f); var me = T.Player.transform.position; Say($"  STILL {name}: {System.IO.Path.GetFileName(f)}, he is at ({me.x:0}, {me.z:0}), {Flat(me - sOrg30).magnitude:0} m from the crash");
        }
        // OFFICE-SNOW-RELOAD-1 (Checker point 1): the trail read at the sole prints themselves (the soles press on the 0.1 m fine grid,
        // not the body's middle): within 1.2 m of the crumb, the deepest print A, a second print B 0.35 to 1.2 m from A, and the point
        // halfway between them; what the fine prints say and what the feet read at each
        static string SnowTrail30(Vector3 c)
        {
            var mb = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Body : null; var sp = mb ? mb.Prints : null;
            if (!sp || sp.Data == null || !sd30.Contains(c.x, c.z)) return "outside the window or no prints";
            float f = sp.Fine; var o = sp.Data.Origin; int ci = Mathf.RoundToInt((c.x - o.x) / f), cj = Mathf.RoundToInt((c.z - o.y) / f), r = Mathf.CeilToInt(1.2f / f);
            var cells = new List<(Vector3 p, float d)>();
            for (int dj = -r; dj <= r; dj++) for (int di = -r; di <= r; di++)
            {
                if (di * di + dj * dj > r * r) continue; float d = sp.PressAt(ci + di, cj + dj); if (d > 0.01f) cells.Add((new Vector3(o.x + (ci + di) * f, 0f, o.y + (cj + dj) * f), d));
            }
            string at(Vector3 p) => $"print {sp.PressDepth(p.x, p.z):0.000}, the feet read {mb.LooseUnder(p.x, p.z):0.00}";
            if (cells.Count == 0) return $"no sole print within 1.2 m (fine cells deeper than 0.01 m: 0); at the crumb: {at(c)}";
            var a = cells.OrderByDescending(x => x.d).First(); var bs = cells.Where(x => Flat(x.p - a.p).magnitude >= 0.35f).OrderByDescending(x => x.d).ToList();
            string s = $"{cells.Count} fine cells pressed within 1.2 m; print A ({a.p.x:0.0}, {a.p.z:0.0}) {at(a.p)}";
            if (bs.Count > 0) { var b = bs[0]; var m = (a.p + b.p) * 0.5f; s += $"; print B {Flat(b.p - a.p).magnitude:0.00} m from A, {at(b.p)}; halfway between, {at(m)}"; } else s += "; no second print 0.35 m or more from A";
            return s + $"; at the crumb (the body's middle) {at(c)}";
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
            return $"loose {sd30.LooseDepth(p.x, p.z):0.00} m, packed {sd30.PackedDepth(p.x, p.z):0.00}, total {sd30.SnowDepth(p.x, p.z):0.00}, the pack reads loose {(mb && mb.Pack != null ? mb.Pack.LooseDepth(p.x, p.z) : -1f):0.00}; THE FEET READ {(mb ? mb.LooseUnder(p.x, p.z) : -1f):0.00}{SnowPointLP30(mb, p)} [{SnowFive30(p)}] (fine print pressed {(mb && mb.Prints ? mb.Prints.PressDepth(p.x, p.z) : -1f):0.000} m: {(mb && mb.Prints && mb.Prints.PressDepth(p.x, p.z) > 0.01f ? "trodden" : "NOT trodden")}); ground {sd30.GroundHeight(p.x, p.z):0.00}; the map's nearest point (within {SnowStep30 * 0.71f:0.0} m) had loose {at0} at the start, {at5} at +5 s";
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
