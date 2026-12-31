using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.CrashWatch;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Place.EditorTools
{
    // FOREST-SIGHT-1 (patrol.forest_sight) in a real start: both sight rules of the crash patrol, in the forest and outside it, with the switch off and on in one run.
    //   What is asked is written out here by hand from the rule as it stood before the switch; only the two numbers differ. Needs land.biomes_by_land,1. -executeMethod GE.Survival.Place.EditorTools.PatrolSightCheck.RunAndQuit -pbOut <file> [-pbSeed n]
    // Forced by the check: he is carried, the clock is set, the patrol's own tick is held, one machine's place, front and lamp are written, and a fire is put on the patrol's list of burning fires.
    public static class PatrolSightCheck
    {
        static string file; static int bad, lastF, seedWas; static double t0; static readonly Stack<IEnumerator> run = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>();
        static TerrainOne T; static OneRig O; static ColdBody cold;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("PSC " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static void Heard(string m, string st, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errors.Add(m); }
        public static void RunAndQuit()
        {
            file = Path.GetFullPath(Arg("-pbOut")); File.Delete(file); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-pbSeed"), out int sd) ? sd : 1; land.shape.valley.land12k = land.shape.valley.deadForest = true;
            Say($"=== seed {land.seed} ==="); Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; run.Push(All()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = land.shape.valley.deadForest = false; SleeperStart.Set(false);
            Check(errors.Count == 0, $"no error in the log ({errors.Count})"); for (int k = 0; k < errors.Count && k < 8; k++) Say("  " + errors[k]); Say(bad == 0 ? "PASS" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Check(false, "timeout"); Done(); return; } if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount;
            if (cold) { cold.Health = 100f; }
            try { if (run.Count == 0) { Done(); return; } var e = run.Peek(); if (!e.MoveNext()) run.Pop(); else if (e.Current is IEnumerator inner) run.Push(inner); } catch (System.Exception x) { Check(false, "exception " + x); Done(); }
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static Vector3 Me => T.Player.transform.position;
        static IEnumerator GoTo(Vector2 to, float stopM)
        {
            while (true)
            {
                var d = to - new Vector2(Me.x, Me.z); if (d.magnitude <= stopM) break; var p = new Vector2(Me.x, Me.z) + d.normalized * Mathf.Min(30f * Mathf.Min(Time.deltaTime, 0.05f), d.magnitude - stopM + 0.01f);
                T.Player.Teleport(new Vector3(p.x, T.Ground.SurfaceHeight(p.x, p.y) + 0.05f, p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); yield return null;
            }
            yield return Frames(60);
        }
        const BindingFlags All_ = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        static CrashWatchPatrol P; static X Get<X>(object o, string n) => (X)o.GetType().GetField(n, All_).GetValue(o); static object Call(string n, params object[] a) => typeof(CrashWatchPatrol).GetMethod(n, All_).Invoke(P, a);
        static bool Line(Vector3 p, Vector3 me) => (bool)Call("LineClear", p + Vector3.up * 0.6f, me + Vector3.up * 1.1f);
        static int asked, wrong; static string firstWrong;
        static void Same(bool a, bool want, string s) { asked++; if (a != want && wrong++ == 0) firstWrong = s + $": sees {a}, by hand {want}"; }
        // both rules at the place he stands: day 0, night 1, fog by day 2
        static void Rules(bool forest, bool on, int light)
        {
            CrashWatchPatrol.ForestSight = on; bool dark = light > 0; float day = forest && on ? 20f : 35f, night = forest && on ? 10f : 18f; asked = wrong = 0; firstWrong = ""; var me = Me; var S = CrashWatchRig.I.S; string where = $"{(forest ? "in the forest" : "outside")}, {(light == 0 ? "day" : light == 1 ? "night" : "fog by day")}, the switch {(on ? "on" : "off")}";
            var burning = Get<List<Vector3>>(P, "burning"); var burnT = typeof(CrashWatchPatrol).GetField("burnT", All_); var yaw = Get<float[]>(P.Swarm, "yaw"); var beam = Get<float[]>(P, "beamYaw"); var was = P.Swarm.Pos[0]; float yaw0 = yaw[0], beam0 = beam[0];
            float Own(bool fire) { burnT.SetValue(P, Time.time); burning.Clear(); if (fire) burning.Add(me + Vector3.right * 2f); return P.OwnSightM(me); }
            float plain = Own(false), byFire = Own(true); burning.Clear(); Check(P.OwnDark == dark && plain == (dark ? night : day) && byFire == plain + 10f, $"{where}: the old rule sees {plain:0} m, {byFire:0} m by a fire"); Check(P.BeamM == night, $"  the lamp reaches {P.BeamM:0} m");
            var far = new float[6]; int clear = 0;
            for (int a = 0; a < 24; a++) for (float d = 1f; d <= 47f; d += 1f)
            {
                var dir = Quaternion.Euler(0f, a * 15f, 0f) * Vector3.forward; var p = me + dir * (d - 0.02f); if (!T.Ground.Contains(p.x, p.z)) continue; p.y = T.Ground.SurfaceHeight(p.x, p.z); P.Swarm.Pos[0] = p; float dd = d - 0.02f, back = a * 15f + 180f; bool line = Line(p, me); if (line) clear++;
                for (int front = 0; front < 2; front++)
                {
                    yaw[0] = back + (front == 0 ? 0f : 90f);
                    foreach (bool cone in new[] { true, false }) foreach (bool fire in new[] { false, true }) { float m = Own(fire); bool see = (bool)Call("OwnSees", 0, me, m, cone), hand = dd <= (dark ? night : day) + (fire ? 10f : 0f) && (!cone || front == 0) && line; Same(see, hand, $"old rule, {d} m, cone {cone}, fire {fire}, front {front}"); if (see && !fire) far[cone ? 0 : 1] = Mathf.Max(far[cone ? 0 : 1], d); }
                    for (int lamp = 0; lamp < 2; lamp++) foreach (float litM in new[] { 0f, 30f }) foreach (bool att in new[] { false, true })
                    {
                        beam[0] = back + (lamp == 0 ? 0f : 90f); bool lit = litM > 0f; var args = new object[] { 0, me, dark, lit, litM, att, false }; bool see = (bool)Call("SeesNow", args), hand = dd < 1.2f || att ? dd <= (dark && !lit ? night * 1.5f : Mathf.Max(day, litM)) : dark && dd <= night && lamp == 0 || (lit || !dark) && dd <= (dark ? litM : day) && front == 0;
                        Same(see, hand && line, $"new rule, {d} m, lamp {lamp}, front {front}, lit {litM}, attacks {att}"); if (see && front == 0 && (att || !dark || lit || lamp == 0)) { int f = att ? (lit ? 5 : 3) : lit ? 4 : 2; far[f] = Mathf.Max(far[f], d); }
                    }
                }
            }
            P.Swarm.Pos[0] = was; yaw[0] = yaw0; beam[0] = beam0; burnT.SetValue(P, -99f); Check(wrong == 0 && clear > 100, $"  {asked} questions to both rules, {wrong} not as by hand ({clear} of the places have a clear line) {firstWrong}");
            Say($"  farthest seen: old rule {far[0]:0} m, attacking {far[1]:0}; new rule {far[2]:0} m, attacking {far[3]:0}, lit by a fire or his own light {far[4]:0}, lit and attacking {far[5]:0}");
        }
        static IEnumerator All()
        {
            var black = typeof(CrashWatchRig).Assembly.GetType("GE.Survival.CrashWatch.CrashWatchRestart").GetProperty("BlackUp", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic); bool on0 = CrashWatchPatrol.ForestSight;
            while (!T || !T.Ready || (bool)black.GetValue(null) || !CrashWatchPatrol.I || !CrashWatchRig.I || !CrashWatchRig.I.HullNightLaid) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); yield return null; }
            P = CrashWatchPatrol.I; O = Object.FindAnyObjectByType<OneRig>(); cold = Object.FindAnyObjectByType<ColdBody>(); foreach (var f in Object.FindObjectsByType<FallHurt>(FindObjectsSortMode.None)) Object.DestroyImmediate(f); yield return Frames(120);
            Say($"the switch in the file is {(on0 ? "on" : "off")}; crash.patrol_search is {(CrashWatchPatrol.SearchOn ? "on" : "off")}; rows {CrashWatchRig.I.S.sightDayM}, {CrashWatchRig.I.S.sightNightM}, in the forest {CrashWatchRig.I.S.sightForestDayM}, {CrashWatchRig.I.S.sightForestNightM}"); CrashWatchPatrol.ProbeHold = true; if (!P.Swarm) P.SpawnPatrol(1, 0); yield return Frames(5); if (P.Swarm) P.Swarm.Clear(); Check(P.Swarm, "the patrol's swarm is made");
            var start = new Vector2(Me.x, Me.z); Check(T.Gen.InForest(start.x, start.y), "he starts in the forest");
            // the edge: the nearest places outside, by distance, with 30 m of open land round the first one used
            var edge = new List<Vector2>(); float near = -1f; for (float m = 10f; m < 3000f && edge.Count == 0; m += 10f) for (int a = 0; a < 72; a++) { var q = start + new Vector2(Mathf.Sin(a * 5f * Mathf.Deg2Rad), Mathf.Cos(a * 5f * Mathf.Deg2Rad)) * m; if (T.Gen.InForest(q.x, q.y)) continue; if (near < 0f) near = m; bool open = true; for (int b = 0; b < 8; b++) { var e = q + new Vector2(Mathf.Sin(b * 0.785f), Mathf.Cos(b * 0.785f)) * 30f; if (T.Gen.InForest(e.x, e.y)) open = false; } if (open) { edge.Add(q); break; } }
            Say($"  the nearest place outside the forest is {near:0} m off; the nearest with 30 m of open land round it: {(edge.Count > 0 ? $"{(edge[0] - start).magnitude:0} m, at {edge[0].x:0}, {edge[0].y:0}" : "none within 3 km")}; the swarm's map is {P.Swarm.settings.windowM:0} m wide round ({P.Swarm.Site.x:0}, {P.Swarm.Site.z:0})");
            Vector3 stand = default; int best = -1; for (int a = 0; a < 16; a++) { var q = start + new Vector2(Mathf.Sin(a * 0.3927f), Mathf.Cos(a * 0.3927f)) * 90f; if (!T.Gen.InForest(q.x, q.y) || !T.Ground.Contains(q.x, q.y)) continue; var at = new Vector3(q.x, T.Ground.SurfaceHeight(q.x, q.y), q.y); int n = 0; for (int b = 0; b < 24; b++) for (float d = 5f; d <= 45f; d += 10f) { var p = at + Quaternion.Euler(0f, b * 15f, 0f) * Vector3.forward * d; if (!T.Ground.Contains(p.x, p.z)) continue; p.y = T.Ground.SurfaceHeight(p.x, p.z); if (Line(p, at)) n++; } if (n > best) { best = n; stand = at; } }
            float fogShare = CrashWatchRig.I.S.sightFogShare; var clock = O.DaySettings.clock;
            for (int place = 0; place < 2; place++)
            {
                if (place == 1 && edge.Count == 0) { Check(false, "no place outside the forest"); break; } yield return GoTo(place == 0 ? new Vector2(stand.x, stand.z) : edge[0], 0.5f); yield return Frames(120); bool forest = T.Gen.InForest(Me.x, Me.z); Check(forest == (place == 0), $"he stands {(forest ? "in the forest" : "outside")} at {Me.x:0}, {Me.z:0}, {new Vector2(Me.x - start.x, Me.z - start.y).magnitude:0} m from where he woke");
                for (int light = 0; light < 3; light++) { O.Clock.Set(CrashWatchRig.HourToT(clock, light == 1 ? 21f : 13f)); CrashWatchRig.I.S.sightFogShare = light == 2 ? -1f : 2f; yield return Frames(3); Rules(forest, false, light); Rules(forest, true, light); }
                CrashWatchRig.I.S.sightFogShare = fogShare;
            }
            CrashWatchPatrol.ForestSight = on0; CrashWatchPatrol.ProbeHold = false;
        }
    }
}
