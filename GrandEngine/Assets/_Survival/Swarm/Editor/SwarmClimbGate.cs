using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SWARM-CLIMB-1 step 1, the swarm playground's four buildings, no window:
    //   -batchmode -nographics -executeMethod GE.Survival.Swarm.EditorTools.SwarmClimbGate.Go [-climbRed]
    // -climbRed: the switch stays off; the checks must fail.
    public static class SwarmClimbGate
    {
        static bool red; static int fails; static double t0; static readonly List<string> lines = new List<string>(); static readonly Stack<IEnumerator> job = new Stack<IEnumerator>();
        static SwarmRig rig; static SwarmLife life; static SwarmClimbYard yard; static int seen = -1, exc; static string exc1 = "";
        static void Say(string s) { lines.Add(s); Debug.Log("SWARMCLIMB " + s); } static void Check(bool ok, string s) { if (!ok) fails++; Say($"{(ok ? "ok    " : "FAILED")} {s}"); }
        public static void Go()
        {
            red = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-climbRed") >= 0; SwarmTools.Make(); EditorSceneManager.OpenScene(SwarmTools.ScenePath); t0 = EditorApplication.timeSinceStartup; fails = exc = 0; lines.Clear(); job.Clear(); job.Push(Run());
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Exception && exc++ == 0) exc1 = m + " " + s; };
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Check(false, "in time"); End(); return; } if (!EditorApplication.isPlaying || Time.frameCount == seen) return; seen = Time.frameCount; Time.captureFramerate = 30;
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; cb.Health = 100f; }
            try { var j = job.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator i) job.Push(i); } else { job.Pop(); if (job.Count == 0) End(); } } catch (System.Exception e) { Check(false, "EXCEPTION " + e); End(); }
        }
        static void End()
        {
            EditorApplication.update -= Step; Check(exc == 0, $"no exception while it played: {exc} {exc1}"); Say($"RESULT SWARM-CLIMB-1 step 1{(red ? " (RED RUN: the switch stays off)" : "")}: {(fails == 0 ? "PASSED" : fails + " FAILED")}");
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/swarm-climb-1")); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, red ? "gate_red.txt" : "gate.txt"), lines); Time.captureFramerate = 0; EditorApplication.Exit(fails == 0 ? 0 : 1);
        }
        static IEnumerator Frames(int n) { while (n-- > 0) yield return null; }
        static IEnumerator Known() { yield return Frames(5); int n = 0; while (rig.settings.climbHigh && !rig.FacesKnown && n++ < 600) yield return null; yield return Frames(90); }

        sealed class Seen { public int Send, Climbers, Up, Over, InByWall, MaxUp, Gnaws, Bad, Stuck; public float UpS, UpM, LongS, HighY; public int Falls, Held, NoFeet, OneFoot, FarBody; public int Broken; public string First = ""; public List<int> Out = new List<int>(); }
        // he stands in building i; the seed; so many machines come from 24 m south; what they do for so many seconds
        static IEnumerator Try(int i, int n, float secs, Seen r, float hp = 30f, Vector3? him = null)
        {
            rig.Clear(); foreach (var p in yard.Pieces[i]) { p.Mend(); p.hp = hp; } yard.StandIn(i); foreach (var p in yard.Pieces[i]) p.hp = hp; if (him.HasValue) rig.Host.Player.Place(him.Value, 0f); yield return Known();
            Random.InitState(100 + i); int u0 = rig.HighClimbs, o0 = rig.HighOver, f0 = rig.HighFalls, g0 = life.Gnaws; r.Send = yard.Send(n); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Climber(k)) r.Climbers++;
            var up = new float[SwarmRig.Max]; var wasUp = new bool[SwarmRig.Max]; var In = new HashSet<int>(); var m = yard.Middle(i); float half = yard.HalfM(i) - 1f, top = SwarmClimbYard.TopM(i);
            for (float t = 0f; t < secs; t += Time.deltaTime)
            {
                int now = 0; for (int k = 0; k < rig.Count; k++)
                {
                    if (!rig.IsAlive(k)) continue; var p = rig.Pos[k]; var d = p - m;
                    if (rig.OnWall(k)) { now++; wasUp[k] = true; up[k] += Time.deltaTime; r.LongS = Mathf.Max(r.LongS, up[k]); r.HighY = Mathf.Max(r.HighY, d.y); if (rig.Holds(k) && d.y > 0.5f) { r.Held++; int on = 0; for (int l = 0; l < 4; l++) if (Touch(rig.DrawnFoot(k, l), 0.2f)) on++; if (on == 0) r.NoFeet++; else if (on == 1) r.OneFoot++; bool rolls = rig.EdgeRoll(k) > 0.05f && rig.EdgeRoll(k) < 0.95f; if (!Touch(rig.DrawnMid(k), rolls ? 0.65f : 0.9f)) r.FarBody++; } if (r.First == "") r.First = $"first on a wall after {t:0.0} s"; } else { up[k] = 0f; if (wasUp[k] && Mathf.Abs(d.x) < half && Mathf.Abs(d.z) < half && d.y < 1f) In.Add(k); }
                    float gy = rig.Host.Ground.SurfaceHeight(p.x, p.z); if (p.y < gy - 0.3f || (!rig.OnWall(k) && p.y > gy + 1.6f)) r.Bad++;
                }
                r.MaxUp = Mathf.Max(r.MaxUp, now); yield return null;
            }
            for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Climber(k) && !In.Contains(k)) { r.Out.Add(k); if (i < 2 && !him.HasValue) Say($"note     climber {k} is not in: {(rig.Pos[k] - m):0.0} from the middle, role {life.RoleOf(k)}, {rig.ClimbNote(k)}"); }
            r.Up = rig.HighClimbs - u0; r.Over = rig.HighOver - o0; r.Falls = rig.HighFalls - f0; { var m0 = yard.Middle(i); foreach (var w in rig.FallWhy) Say($"note     let go (building middle {m0:0.00}): {w}"); rig.FallWhy.Clear(); } r.Gnaws = life.Gnaws - g0; r.InByWall = In.Count; r.UpS = rig.LastUpS; r.UpM = rig.LastUpM; foreach (var p in yard.Pieces[i]) if (p.Down) r.Broken++;
        }
        static string Tell(Seen r) => $"{r.Send} sent, {r.Climbers} of them climbers; went up {r.Up} times, over {r.Over}, {r.InByWall} machines got in over the wall; most on the wall at once {r.MaxUp}, highest {r.HighY:0.0} m; gnawed {r.Gnaws} frames, {r.Broken} pieces broken; {r.First}; longest on a wall {r.LongS:0.0} s; body-frames under the ground or in the air {r.Bad}";

        // is anything solid this near? (the wall, its top, the roof; not the land)
        static readonly Collider[] near = new Collider[32]; static bool Touch(Vector3 p, float m) { int n = Physics.OverlapSphereNonAlloc(p, m, near, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (SwarmFace.Solid(near[i])) return true; return false; }
        static string Feet(Seen r) => $"Went up {r.Up} times, over {r.Over}, fell {r.Falls}; {r.Held} body-frames on the wall more than 0.5 m up: {r.NoFeet} with no foot on it, {r.OneFoot} with one, {r.FarBody} with the body's middle too far from it (more than 0.65 m in the roll over an edge, 0.9 m else: walking on a roof it is 0.8 m up)";
        static bool Holds(Seen r) => r.Held > 0 && r.Falls == 0 && r.Over == r.Up && r.NoFeet == 0 && r.OneFoot == 0 && r.FarBody == 0;
        static IEnumerator Run()
        {
            while (!rig) { rig = Object.FindAnyObjectByType<SwarmRig>(); yield return null; } while (rig.Host == null || !rig.Host.Ready || !rig.Host.Player) yield return null; yield return Frames(120);
            life = rig.GetComponent<SwarmLife>(); yard = rig.GetComponent<SwarmClimbYard>(); var S = rig.settings;
            Check(yard && !yard.Built && !S.climbHigh, "the switch starts OFF and the playground has none of the test buildings yet");
            S.climbHigh = !red; yard.Build(); yield return Known(); Say($"sides asked {rig.SidesAsked}, open now {rig.SidesOpen}, shut now {rig.SidesShut}, roof cells {rig.RoofCells}");

            // who climbs
            rig.Clear(); float share = S.climbShare; int[] at = new int[3]; bool[] a = new bool[200], b = new bool[200]; rig.Frozen = true; for (int k = 0; k < 200; k++) rig.Spawn(new Vector3(-50f + k % 20, 0f, 10f + k / 20), 0f);
            for (int k = 0; k < 200; k++) { S.climbShare = 0.5f; a[k] = rig.Climber(k); if (a[k]) at[0]++; S.climbShare = 0.7f; b[k] = rig.Climber(k); if (b[k]) at[1]++; if (a[k] && !b[k]) at[2]++; } S.climbShare = share; rig.Clear(); rig.Frozen = false;
            Check(at[0] >= 80 && at[0] <= 120 && at[1] > at[0] && at[2] == 0, $"200 machines: {at[0]} climb at share 0.5, {at[1]} at 0.7; {at[2]} climbers turned into gnawers when the share went up");

            foreach (int i in new[] { 0, 1 })
            {
                var r = new Seen(); yield return Try(i, 12, 40f, r, 100000f); float h = SwarmClimbYard.TopM(i);
                Check(r.Climbers > 0 && r.InByWall == r.Climbers && r.Gnaws > 0 && r.Bad == 0 && r.LongS < 25f, $"{SwarmClimbYard.Names[i]} (walls that do not break here, 40 s): all climbers get in to him, the others gnaw. {Tell(r)}");
                Check(r.Up > 0 && Mathf.Abs(r.UpM - h) < 0.4f && Mathf.Abs(r.UpS - r.UpM / S.climbSpeedMs) < 0.3f, $"{SwarmClimbYard.Names[i]}: the last climb went up {r.UpM:0.00} m in {r.UpS:0.00} s; the wall is {h:0.0} m, the row says {S.climbSpeedMs:0.0} m/s");
                Check(Holds(r), $"{SwarmClimbYard.Names[i]}: up, over the edge and down, two feet or more are always on it. {Feet(r)}");
            }
            { var r = new Seen(); yield return Try(2, 12, 30f, r, 100000f); Check(!red && r.Climbers > 0 && r.Up == 0 && r.Gnaws > 0 && r.Bad == 0, $"the 3 m wall with a lip: none climbs, all gnaw. {Tell(r)}"); }
            { S.climbLipM = 1.2f; var r = new Seen(); yield return Try(2, 12, 30f, r, 100000f); Check(!red && r.Up > 0 && r.Falls == 0, $"the same wall when only a lip of 1.2 m counts (it is {SwarmClimbYard.LipOutM:0.0} m): {Tell(r)}"); S.climbLipM = 0.5f; }
            { var r = new Seen(); yield return Try(3, 12, 30f, r, 100000f); Check(!red && r.Climbers > 0 && r.Up == 0 && r.Gnaws > 0 && r.Bad == 0, $"the hut, he stands inside, its walls whole: none goes onto the roof, they gnaw. {Tell(r)}"); }
            { var r = new Seen(); var m = yard.Middle(3); S.climbSpeedMs = 8f; S.climbDownMs = 8f; yield return Try(3, 12, 25f, r, 100000f, m + new Vector3(0f, 0.1f, 6f)); S.climbSpeedMs = 1f; S.climbDownMs = 2f; Check(r.Up > 0 && r.Over > 0 && r.HighY > 2.9f && r.HighY < 3.5f && r.Bad == 0, $"FORCED (climb 8 m/s, so that over is shorter than round): the hut between them and him: they cross its roof. {Tell(r)}"); Check(Holds(r), $"FORCED: on the hut's walls, edges and roof, two feet or more are always on it. {Feet(r)}"); }
            { var r = new Seen(); yield return Try(0, 12, 60f, r); Check(r.Up > 0 && r.Broken > 0 && r.Bad == 0, $"the 3 m wall as he will meet it (pieces break): half over, half through. {Tell(r)}"); }
            {   // a wall broken under them; the switch turned off while they are up
                S.climbSpeedMs = 0.4f; yield return Drop("the wall breaks under them", () => { foreach (var p in yard.Pieces[0]) p.Damage(1e9f); }, false); yield return Drop("the switch is turned off", () => S.climbHigh = false, false); S.climbHigh = !red; yield return Drop("killed on the wall: the shells lie on the ground", () => { for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.OnWall(k)) rig.Kill(k); }, true); S.climbSpeedMs = 1f;
            }
            {   // 84 machines: the swarm's own time
                for (int pass = 0; pass < 2; pass++) { S.climbHigh = pass == 1 && !red; rig.Clear(); yard.StandIn(1); foreach (var p in yard.Pieces[1]) p.hp = 1e5f; yield return Known(); Random.InitState(7); yard.Send(84); var ms = new List<float>(); int most = 0; for (int f = 0; f < 900; f++) { yield return null; if (f > 60) ms.Add(rig.UpdateMs); rig.ClimbCount(out _, out _, out int u); most = Mathf.Max(most, u); } ms.Sort(); float sum = 0f; foreach (var v in ms) sum += v; Say($"note   84 machines at the 6 m wall, {(S.climbHigh ? "on" : "off")}: the swarm's own time {sum / ms.Count:0.00} ms a frame, 95 of 100 under {ms[(int)(ms.Count * 0.95f)]:0.00}, worst {ms[ms.Count - 1]:0.00}; most on the wall at once {most} (other programs ran on this PC)"); }
                rig.Clear();
            }
        }
        static IEnumerator Drop(string what, System.Action act, bool dead)
        {
            rig.Clear(); yard.StandIn(0); foreach (var p in yard.Pieces[0]) p.hp = 1e5f; yield return Known(); Random.InitState(5); yard.Send(12); int up = 0; float t = 0f; var high = new List<int>();
            while (t < 25f && up < 2) { t += Time.deltaTime; rig.ClimbCount(out _, out _, out up); yield return null; } yield return Frames(45); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.OnWall(k) && rig.Pos[k].y > rig.Host.Ground.SurfaceHeight(rig.Pos[k].x, rig.Pos[k].z) + 0.5f) high.Add(k);
            act(); yield return Frames(75); int left = 0; if (dead) { var cp = (Vector3[])typeof(SwarmRig).GetField("cPos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(rig); int cn = (int)typeof(SwarmRig).GetField("corpseN", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(rig); for (int c = 0; c < cn; c++) if (cp[c].y > rig.Host.Ground.SurfaceHeight(cp[c].x, cp[c].z) + 0.3f) left++; }
            else foreach (int k in high) if (rig.IsAlive(k) && rig.Pos[k].y > rig.Host.Ground.SurfaceHeight(rig.Pos[k].x, rig.Pos[k].z) + 0.3f) left++;
            Check(high.Count > 0 && left == 0, $"{what}: {high.Count} were up, {left} still hang in the air 2.5 s later"); if (!red) rig.settings.climbHigh = true; yard.Mend();
        }
    }
}
