using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using GE.Survival.WatchGaze;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Swarm.Hide.EditorTools
{
    // WATCH-HIDE gate, batch: add -hideGate -watchGaze to the quiet start (see EnemyGroundGate for the line). In the crash world: with the switch
    // off the gaze's hook is empty; on, a blizzard and three standing trees hide him, two trees, a felled one, snowfall and thick fog do not; and
    // how long he stays wanted. -hideForest (with home's -cwForest, which puts the dead tree forest on): the same in that forest's own trees. -hideRed: the switch is never turned on, so every "hides him" check must go red.
    [InitializeOnLoad]
    public static class PoorSightGate
    {
        static bool Arg(string a) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), a) >= 0;
        static readonly bool on = Arg("-hideGate"), red = Arg("-hideRed"), forest = Arg("-hideForest"); static readonly List<string> lines = new List<string>(); static int fails;
        static PoorSightGate() { if (on) EditorApplication.update += Step; }
        static void Say(string s) { lines.Add(s); Debug.Log("WATCHHIDE " + s); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "ok     " : "FAILED ") + s); }
        static int frame = -1;
        static void Step()
        {
            if (!EditorApplication.isPlaying || Time.frameCount == frame) return; frame = Time.frameCount;
            try { if (stack.Count == 0) stack.Push(Run()); while (stack.Count > 0) { var top = stack.Peek(); if (!top.MoveNext()) { stack.Pop(); continue; } if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return; } End(fails == 0 ? 0 : 1); } catch (System.Exception e) { Say("EXCEPTION " + e); End(3); }
        }
        static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        static void End(int code)
        {
            Say($"RESULT WATCH-HIDE {(forest ? "forest " : "")}gate{(red ? " (RED RUN)" : "")}: {(code == 0 ? "PASSED" : code == 1 ? $"{fails} FAILED" : "EXCEPTION")}"); EditorApplication.update -= Step;
            try { var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/watch-hide")); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, (forest ? "forest" : "gate") + (red ? "_red.txt" : ".txt")), lines); } catch { }
            EditorApplication.Exit(code);
        }
        static ColdBody body; static OneRig one; static GazeRig g; static WoodAxe axe; static TerrainTrees land; static Transform him;
        static void Keep() { if (body) { body.Warmth = 100f; body.Health = 100f; } }
        static IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) { Keep(); yield return null; } }
        static bool Poor() => g.Poorly != null && g.Poorly(him.position);

        static IEnumerator Run()
        {
            Say($"=== WATCH-HIDE gate, batch {Application.isBatchMode}"); float up = Time.realtimeSinceStartup;
            while (!(g = GazeRig.I) || !g.Ready || !(one = Object.FindAnyObjectByType<OneRig>()) || one.Snow == null || one.Snow.Weather == null || !(axe = Object.FindAnyObjectByType<WoodAxe>()) || axe.Trees.Count == 0 || !(land = Object.FindAnyObjectByType<TerrainTrees>()))
            { if (Time.realtimeSinceStartup - up > 900f) { Check(false, "the crash world and its gaze came up (waited 900 s)"); yield break; } yield return null; }
            body = Object.FindAnyObjectByType<ColdBody>(); him = one.Valley.Player.transform; yield return Wait(5f);
            var S = g.S; Say($"the gaze's own numbers: found gives {S.wantedFound:0} wanted; seen poorly it falls {S.fallPoor:0.0} a second = {S.wantedFound / S.fallPoor:0} s; not seen {S.fallNot:0.0} a second = {S.wantedFound / S.fallNot:0} s (the director: about 60 s in trees or a blizzard, 30 s behind hard cover)");
            Check(!PoorSight.On && !PoorSight.I && g.Poorly == null, "OFF = today: nothing is made and the gaze's hook is empty");

            if (forest) { yield return Forest(); yield break; }
            // where trees stand close together in the world as it is
            var at = new List<Vector3>(); foreach (var t in axe.Trees) if (t.Go && !t.Falling) at.Add(t.At); int axes = at.Count; foreach (Transform c in land.transform) foreach (Transform t in c) if (t.gameObject.activeSelf) at.Add(t.position);
            int thick = 0, best = 0; float near = 1e9f; var p0 = him.position; foreach (var a in at) { int n = 0; foreach (var b in at) if (Flat(a - b).magnitude <= PoorSight.S.treesM) n++; best = Mathf.Max(best, n); if (n >= PoorSight.S.treesN) { thick++; near = Mathf.Min(near, Flat(a - p0).magnitude); } }
            Say($"the world as it is: {at.Count} trees stand ({axes} the axe can fell, {at.Count - axes} of the land's); {thick} of them have {PoorSight.S.treesN} or more within {PoorSight.S.treesM:0} m, itself counted (the most is {best}){(thick > 0 ? $"; the nearest is {near:0} m from him" : "")}");

            float three = 1e9f; foreach (var a in at) { var ds = new List<float>(); foreach (var b in at) ds.Add(Flat(a - b).magnitude); ds.Sort(); if (ds.Count > 2) three = Mathf.Min(three, ds[2]); }
            Say($"read-out: the closest three trees anywhere here stand within {three:0.0} m of one of them");

            // an open place: no tree near, the eye sees his head and his hips
            var gr = one.Valley.Ground; Vector3 open = p0; bool got = false;
            for (int r = 2; r < 30 && !got; r++) for (int a = 0; a < 12 && !got; a++)
            {
                var q = p0 + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * r * 10f; if (!gr.Contains(q.x, q.z) || GE.Survival.CrashWatch.CrashWatchRig.I && GE.Survival.CrashWatch.CrashWatchRig.I.ZoneDist(q) <= GE.Survival.CrashWatch.CrashWatchRig.I.S.noTreeM + 8f) continue; /* the crash clears every tree near it */ q.y = gr.SurfaceHeight(q.x, q.z);
                if (Physics.CheckCapsule(q + Vector3.up * 0.6f, q + Vector3.up * 1.6f, 0.4f, ~0, QueryTriggerInteraction.Ignore) || !g.SightFree(q)) continue; bool clear = true; foreach (var t in at) if (Flat(t - q).magnitude < 15f) clear = false; if (clear) { open = q; got = true; }
            }
            Check(got, "an open place in the eye's sight, no tree within 15 m"); if (!got) yield break;
            one.Move.Place(open, 0f); yield return Wait(1f); Say($"FORCED: he is put there, {Flat(open - p0).magnitude:0} m from where he woke; kept warm and whole by code");
            if (!red) { PoorSight.On = true; PoorSight.Make(); } yield return Wait(0.6f);
            Check(red || g.Poorly != null, "ON: the gaze's hook is filled");

            // the weather
            float Cm() => one.Snow.Weather.FallCmPerHour; var ws = one.Snow.Settings.weather; var night = Object.FindAnyObjectByType<NightScene>(); var ns = night.Settings; var was = (ns.mild.kind, ns.duskKind, ns.nightKind);
            // the evening and the night write their own weather over a set one: while the gate sets it, theirs is the same one. A blizzard is left alone by them only when none of theirs is that kind: then it blows with its own wind
            void Sky(WeatherKind k) { ns.mild.kind = ns.duskKind = ns.nightKind = k == WeatherKind.Blizzard ? WeatherKind.Calm : k; one.Snow.SetWeatherNow(k); }
            string Air() => $"{one.Clock.Face}, phase {night.Phase}, weather {one.Snow.Weather.Kind}, wind at him {one.Snow.Weather.WindMs:0.0} m/s, the storm's own {(PoorSight.I ? PoorSight.I.StormWindMs() : -1f):0.0}";
            Check(!Poor(), $"in the open, the weather as it is ({one.Snow.Weather.Kind}, {Cm():0.0} cm an hour): in plain sight");
            var fog0 = ws.calm.fog; ws.calm.fog = ws.blizzard.fog; Sky(WeatherKind.Calm); yield return Wait(1f); Check(!Poor(), $"FORCED: fog as thick as a blizzard's (full at {one.Snow.Weather.Fog.y:0} m), {Cm():0.0} cm an hour: fog alone does not hide him"); ws.calm.fog = fog0;
            Sky(WeatherKind.Snowfall); yield return Wait(1f); Check(!Poor(), $"FORCED: a snowfall ({Cm():0.0} cm an hour): in plain sight");
            Sky(WeatherKind.Blizzard); yield return Wait(1f); Check(Poor(), $"FORCED: a storm by day hides him ({Air()})");
            yield return Hunt("in the storm by day", false); Sky(WeatherKind.Calm); yield return Wait(1f); Check(!Poor(), $"a calm day: in plain sight ({Air()})");

            // trees: beside him, not between him and the eye
            var side = Vector3.Cross(Vector3.up, Flat(g.Host.Eye - him.position).normalized); var made = new List<WoodAxe.Standing>();
            WoodAxe.Standing Plant(Vector3 off) { var q = him.position + off; q.y = gr.SurfaceHeight(q.x, q.z) - 0.05f; var t = axe.PlantAt(q, 28f, 10f, 7f, "gate tree"); made.Add(t); return t; }
            Plant(side * 4f); Plant(side * -4f); yield return Wait(0.6f); Check(!Poor(), "FORCED: two trees planted 4 m beside him: in plain sight");
            var third = Plant(Vector3.Cross(side, Vector3.up) * 4f); if (Vector3.Dot(Flat(third.At - him.position), Flat(g.Host.Eye - him.position)) > 0f) { axe.Trees.Remove(third); Object.Destroy(third.Go.gameObject); made.Remove(third); third = Plant(Vector3.Cross(Vector3.up, side) * 4f); }
            made.Remove(third); axe.Trees.Remove(third); Object.Destroy(third.Go.gameObject); for (int i = -1; i <= 1; i++) { var q = him.position + Quaternion.Euler(0f, i * 40f, 0f) * side * 2.5f; q.y = gr.SurfaceHeight(q.x, q.z) - 0.05f; made.Add(axe.PlantAt(q, 22f, 20f, 0.6f, "gate stump")); }
            yield return Wait(0.6f); Check(!Poor(), "FORCED: two trees and three stumps 0.6 m high: a stump hides nobody"); foreach (var t in made.GetRange(2, 3)) { axe.Trees.Remove(t); Object.Destroy(t.Go.gameObject); } made.RemoveRange(2, 3);
            third = Plant(third.At - him.position); yield return Wait(0.6f); int stand = made.FindAll(t => axe.Trees.Contains(t)).Count; Check(stand == 3, $"the {stand} planted trees stand"); Check(Poor(), "a third tree hides him"); yield return Hunt("among three trees", false);
            third.Falling = true; third.FallT = 0f; third.FallDir = side; float w = Time.time; while (axe.Trees.Contains(third) && Time.time - w < 20f) { Keep(); yield return null; } yield return Wait(0.6f);
            Check(!axe.Trees.Contains(third) && !Poor(), "one of the three felled: in plain sight again");
            Transform lone = null; foreach (Transform c in land.transform) foreach (Transform t in c) if (t.gameObject.activeSelf) lone = t; if (lone && PoorSight.I) Check(PoorSight.I.TreesRound(lone.position, 1f) == 1, "a tree of the land's, not the axe's, is counted once");
            foreach (var t in made) { axe.Trees.Remove(t); if (t.Go) Object.Destroy(t.Go.gameObject); } yield return Wait(0.6f);
            // the night, its weather let go again. An ordinary one is a blizzard by name; a stormy one has a stronger wind in the world, which the starting zone calms
            (ns.mild.kind, ns.duskKind, ns.nightKind) = was; float calm0 = ns.duskCalmMin; ns.duskCalmMin = 0f; one.Snow.SetWeatherNow(was.Item1); var c0 = one.DaySettings.clock; float T0 = one.Clock.T;
            void Midnight() => one.Clock.Set(DayClock.DayS(c0) + DayClock.NightS(c0) * 0.3f);
            Midnight(); yield return Wait(45f); Check(night.Phase == "night" && !Poor(), $"FORCED clock: an ordinary night does not hide him ({Air()})"); yield return Hunt("on an ordinary night, the switch on", true);
            float lim = PoorSight.S.stormMs; PoorSight.S.stormMs = 0f; yield return Wait(0.6f); Check(Poor(), "the same night with watch.hide_storm_wind_ms at 0: hidden, so the wind is what decides"); PoorSight.S.stormMs = lim;
            GE.Survival.CrashWatch.CrashWatchRig.ProbeZoneWindOff = true; yield return Wait(0.5f); float world0 = ns.nightWindMs; ns.nightWindMs = 12f; GE.Survival.CrashWatch.CrashWatchRig.ProbeZoneWindOff = false; Midnight(); yield return Wait(3f);
            Check(night.Phase == "night" && Poor() && one.Snow.Weather.WindMs < lim, $"FORCED: the world's night wind at 12 m/s: hidden, though the zone keeps it calm round him ({Air()})"); yield return Hunt("on a stormy night in the starting zone", false); Say("after it: " + Air());
            GE.Survival.CrashWatch.CrashWatchRig.ProbeZoneWindOff = true; yield return Wait(0.5f); ns.nightWindMs = world0; GE.Survival.CrashWatch.CrashWatchRig.ProbeZoneWindOff = false;
            ns.duskCalmMin = calm0; one.Clock.Set(T0); Sky(WeatherKind.Calm); yield return Wait(1f);
            PoorSight.On = false; yield return Hunt("in the open, switched off", true);
        }
        // home's dead tree forest (LAND-12K-1): its trees near him are made the axe's own, so he is put among them and they are given time to stand
        static IEnumerator Forest()
        {
            var ps = PoorSight.S; int Trees(float low) { int n = 0; float m2 = ps.treesM * ps.treesM; foreach (var t in axe.Trees) if (t.Go && !t.Falling && t.H >= low && Flat(t.At - him.position).sqrMagnitude <= m2) n++; return n; }
            if (!red) { PoorSight.On = true; PoorSight.Make(); } var p0 = him.position; var gr = one.Valley.Ground; yield return Wait(4f);
            Say($"where he wakes, on the burnt ground: {Trees(0f)} trees within {ps.treesM:0} m of the axe's own"); Check(!Poor(), "where he wakes the burnt trees do not hide him");
            var counts = new List<int>(); int stumps = 0, bare = 0, hid = 0; Vector3 best = p0; bool got = false;
            for (int r = 0; r < 4; r++) for (int a = 0; a < 8; a++)
            {
                var q = p0 + Quaternion.Euler(0f, a * 45f + r * 20f, 0f) * Vector3.forward * (130f + r * 35f); if (!gr.Contains(q.x, q.z)) continue; q.y = gr.SurfaceHeight(q.x, q.z);
                one.Move.Place(q, 0f); yield return Wait(5f); int all = Trees(0f), tall = Trees(ps.treeMinM); if (all == 0) { bare++; continue; }
                counts.Add(tall); if (all >= ps.treesN && tall < ps.treesN) stumps++; bool poor = Poor(); if (poor) hid++; if (!red && poor != (tall >= ps.treesN)) Check(false, $"at {Flat(him.position - p0).magnitude:0} m: {tall} trees that stand, hidden {poor}");
                if (!got && tall >= ps.treesN && g.SightFree(him.position)) { got = true; best = him.position; }
            }
            counts.Sort(); Check(counts.Count >= 5, $"the forest stands: trees round {counts.Count} places of {counts.Count + bare} he was put at"); if (counts.Count == 0) yield break;
            Say($"trees within {ps.treesM:0} m: {counts[0]} at the least, {counts[counts.Count / 2]} in the middle, {counts[counts.Count - 1]} at the most; at {stumps} places only the stumps would have made {ps.treesN}"); Check(hid > 0, $"he is hidden at {hid} of the {counts.Count} places with trees");
            Check(got, "a place among the trees that the eye's line reaches"); if (!got) yield break;
            one.Move.Place(best, 0f); yield return Wait(5f); int here = Trees(ps.treeMinM); Check(Poor(), $"FORCED: put there, {Flat(best - p0).magnitude:0} m from where he woke, {here} trees round him: hidden");
            yield return Hunt("in the dead forest", false);
            if (!red) { PoorSight.On = false; yield return Hunt("the same place, switched off", true); PoorSight.On = true; }
            int left = 0; foreach (var t in new List<WoodAxe.Standing>(axe.Trees)) if (t.Go && !t.Falling && t.H >= ps.treeMinM && Flat(t.At - him.position).magnitude <= ps.treesM + 1f && ++left > ps.treesN - 1) { t.Falling = true; t.FallT = 0f; t.FallDir = Flat(t.At - him.position).normalized; }
            yield return Wait(12f); Check(Trees(ps.treeMinM) < ps.treesN && !Poor(), $"all but {Trees(ps.treeMinM)} felled: in plain sight, and the forest does not put them back"); PoorSight.On = false;
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        // the gaze is called to him; how long until he is free (open: it must lock and hold him)
        static IEnumerator Hunt(string where, bool open)
        {
            g.LetGo(); float t = Time.time; while (g.State != GazeState.Wandering && Time.time - t < 60f) { Keep(); yield return null; }
            int locks = g.Locks; bool took = g.Call(him.position); t = Time.time; while (!g.Found && Time.time - t < 90f) { Keep(); yield return null; } if (!g.Found) { Check(false, $"{where}: the gaze found him (call taken {took}, state {g.State})"); yield break; }
            t = Time.time; float poorS = 0f, wellS = 0f, notS = 0f, most = 0f; while (g.Found && Time.time - t < (open ? 15f : 130f)) { float dt = Time.deltaTime; if (g.Sees == GazeSees.Poorly) poorS += dt; else if (g.Sees == GazeSees.Well) wellS += dt; else notS += dt; most = Mathf.Max(most, g.Wanted); Keep(); yield return null; }
            float s = Time.time - t; string how = $"seen well {wellS:0} s, poorly {poorS:0} s, not at all {notS:0} s; wanted {most:0} at most; {g.Locks - locks} locks";
            if (open) Check(g.Found && g.Locks > locks && g.Wanted >= g.S.wantedFound, $"{where}: it locks on him and he stays wanted ({how})");
            else { Check(!g.Found && g.Locks == locks && s >= g.S.wantedFound / g.S.fallNot - 1f && s <= g.S.wantedFound / g.S.fallPoor + 2f, $"{where}: it never locks and he is free after {s:0} s ({how})"); }
            g.LetGo(); yield return Wait(0.5f);
        }
    }
}
