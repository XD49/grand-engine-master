using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Shepherd;
using GE.Survival.Swarm;
using GE.Survival.Swarm.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Rollers.EditorTools
{
    // ROLLER-1 step 1, in the swarm's playground (batch, no picture needed):
    //   -executeMethod GE.Survival.Rollers.EditorTools.RollerGate.RunAndQuit -rgOut <file>
    // OFF is the small machine; ON: the leap hits, misses, is rolled through and is stopped by steel; the wood by time with 1, 2, 3; the shots; a throw; round a long wall; the cost with 4, 12, 40.
    // The night visit of four and a whole raid are played in the crash world by the cw probe (-cw34, -cw29) with roller.on in the switch file.
    public static class RollerGate
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static readonly List<string> lines = new List<string>(); static int fails, excs; static double t0; static bool on;
        static void Say(string s) { lines.Add(s); Debug.Log("ROLLERGATE " + s); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "ok    " : "FAILED ") + s); }
        public static void RunAndQuit()
        {
            SwarmTools.Make(); EditorSceneManager.OpenScene(SwarmTools.ScenePath); on = true; fails = excs = 0; lines.Clear(); jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            Application.logMessageReceived += (m, st, ty) => { if (ty == LogType.Exception && excs++ == 0) Say("first exception: " + m + " " + Array.Find((st ?? "").Split('\n'), l => l.Contains("GE.Survival"))); };
            EditorApplication.update += Tick; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Tick()
        {
            if (!on) return; if (EditorApplication.timeSinceStartup - t0 > 1500) { Check(false, "ended inside 25 minutes"); Done(); return; } if (!EditorApplication.isPlaying || jobs.Count == 0) return; if (body) body.Warmth = 100f;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else { jobs.Pop(); if (jobs.Count == 0) Done(); } } catch (Exception e) { Say("EXCEPTION " + e); fails++; Done(); }
        }
        static void Done()
        {
            on = false; EditorApplication.update -= Tick; Check(excs == 0, $"no exception while it played ({excs})"); Say($"RESULT: {(fails == 0 ? "PASSED" : fails + " FAILED")}"); var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-rgOut"); if (i >= 0) File.WriteAllLines(a[i + 1], lines); EditorApplication.Exit(fails == 0 ? 0 : 1);
        }

        static SwarmRig rig; static SwarmLife life; static ColdBody body; static RollerBridge B; static ShepherdNumbers N => ShepherdNumbers.Now; static Walker Him => rig.Host.Player;
        static Vector3 On(Vector3 p) { p.y = rig.Host.Ground.SurfaceHeight(p.x, p.z); return p; }
        static float Dist(Vector3 a, Vector3 b) { a.y = b.y = 0f; return (a - b).magnitude; }
        static IEnumerator Secs(float s) { float u = Time.time + s; while (Time.time < u) yield return null; }
        static readonly List<GameObject> made = new List<GameObject>();
        static IEnumerator Fresh(Vector3 him) { rig.Clear(); foreach (var g in made) if (g) UnityEngine.Object.Destroy(g); made.Clear(); BreakCells.Changed(); life.Lost = false; body.Health = 100f; Him.Place(On(him) + Vector3.up * 0.05f, 0f); yield return Secs(0.7f); body.Health = 100f; }
        static GameObject Block(Vector3 at, Vector3 size, float hp) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.transform.position = On(at) + Vector3.up * size.y * 0.5f; g.transform.localScale = size; if (hp > 0f) { g.SetActive(false); g.AddComponent<SwarmWallCell>().hp = hp; g.SetActive(true); } made.Add(g); return g; }
        static RollerAct Act(int k) { foreach (var r in B.Rollers) if (Dist(r.At, rig.Pos[k]) < 0.02f) return B.Moves.ActOf(r.Id); return RollerAct.Rolls; }
        static string Where(int k, float t)
        {
            var at = rig.Pos[k]; Roller r = null; foreach (var q in B.Rollers) if (Dist(q.At, at) < 0.02f) r = q; if (r == null) return $"     {Time.time - t:0.0} s: no roller stands at the list's place {at}"; var him = Him.transform.position; var way = Level(him - at).normalized; bool shut = ((IRollerWorld)B.Feel).Ahead(at, way, Mathf.Max(0.1f, Dist(him, at) - 0.3f), 0.6f, out var b);
            string what = ""; foreach (var h in Physics.SphereCastAll(at + Vector3.up * 0.9f, 0.25f, way, Dist(him, at), ~0, QueryTriggerInteraction.Ignore)) what += $" {h.collider.name}@{h.distance:0.0}";
            return $"     {Time.time - t:0.0} s: {Dist(him, at):0.00} m from him, {at.y - him.y:0.00} up, {rig.Doing[k]}, hunts {life.HuntOf(k)}, prey {r.Prey}, {B.Moves.ActOf(r.Id)}, goal {Dist(r.Goal, him):0.00} m from him, {r.Goal.y - at.y:0.00} up; shut {shut}{(shut ? " by " + b.Kind + " at " + Dist(b.At, at).ToString("0.0") : "")}; on the line:{what}";
        }
        static Vector3 Level(Vector3 a) { a.y = 0f; return a; }
        static int Raider(Vector3 at) { rig.RaidSpawn = true; int k = rig.Spawn(On(at), 180f); rig.RaidSpawn = false; return k; }

        // level open ground: nothing solid within 14 m, no more than 1.2 m up or down
        static bool Flat(Vector3 c)
        {
            for (int i = 0; i < 16; i++) { var d = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward; for (float m = 2f; m <= 14f; m += 2f) if (Mathf.Abs(On(c + d * m).y - On(c).y) > 1.2f) return false; }
            foreach (var h in Physics.OverlapSphere(On(c), 14f, ~0, QueryTriggerInteraction.Ignore)) if (!(h is MeshCollider mc && !mc.convex) && !(h is TerrainCollider) && !h.transform.IsChildOf(Him.transform) && h.name != "body keep-out" && !h.attachedRigidbody) return false; return true;
        }

        static IEnumerator Run()
        {
            while ((rig = UnityEngine.Object.FindAnyObjectByType<SwarmRig>()) == null || rig.Host == null || !rig.Host.Ready || !rig.Host.Player || (body = UnityEngine.Object.FindAnyObjectByType<ColdBody>()) == null) yield return null; yield return Secs(4f); life = rig.GetComponent<SwarmLife>();
            foreach (var s in UnityEngine.Object.FindObjectsByType<SwarmSleeper>(FindObjectsSortMode.None)) s.enabled = false; foreach (var w in UnityEngine.Object.FindObjectsByType<SwarmWallCell>(FindObjectsSortMode.None)) w.gameObject.SetActive(false); rig.Clear();
            var c = rig.Host.StartPoint; bool got = false; for (int ring = 0; ring < 14 && !got; ring++) for (int i = 0; i < 12 && !got; i++) { var p = rig.Host.StartPoint + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * ring * 6f; if (rig.Host.Ground.Contains(p.x, p.z) && rig.InWindowPub(p) && Flat(p)) { c = p; got = true; } }
            Check(got, $"a level open place was found at {c.x:0},{c.z:0}"); rig.SetSite(c); yield return Secs(2f);

            Check(!SwarmRig.RollerOn && rig.Mover == null && !rig.GetComponent<RollerBridge>(), "OFF: nothing of the roller is made"); yield return Fresh(c); int k = rig.Spawn(On(c + Vector3.forward * 6f), 180f); yield return Secs(6f); Check(rig.IsAlive(k) && life.Bites > 0 && rig.Hp[k] == rig.settings.hp, $"OFF: a small machine comes and bites as before ({life.Bites} bites)");

            SwarmRig.RollerOn = true; yield return Fresh(c); yield return null; B = rig.GetComponent<RollerBridge>(); Check(B && rig.Mover != null, "ON: the rollers joined the swarm"); if (!B) yield break;
            // 1. he stands still: the first leap costs him roller.bite
            k = rig.Spawn(On(c + Vector3.forward * 9f), 180f); float t = Time.time, wind = -1f, tell = 0f; var trail = new List<string>(); while (Time.time - t < 20f && B.Hits == 0) { if (wind < 0f && Act(k) == RollerAct.WindsUp) wind = Time.time; if (Time.time > tell) { tell = Time.time + 1f; trail.Add(Where(k, t)); } yield return null; } if (B.Hits == 0) foreach (var s in trail) Say(s);
            Check(B.Hits == 1 && Mathf.Abs(100f - body.Health - N.rollerBite) < 0.5f, $"1: it leapt at him after {Time.time - t:0.0} s and cost him {100f - body.Health:0.0} (the row says {N.rollerBite:0})"); Check(wind > 0f && Time.time - wind >= N.rollerWindupS - 0.05f, $"1: warned {Time.time - wind:0.00} s before it hit");
            // 2. a step aside in its wind-up saves him
            yield return Fresh(c); k = rig.Spawn(On(c + Vector3.forward * 9f), 180f); int h0 = B.Hits, l0 = B.Leaps; t = Time.time; while (Time.time - t < 20f && Act(k) != RollerAct.Leaps) yield return null; Him.Place(On(c + Vector3.right * 2.5f) + Vector3.up * 0.05f, 0f); yield return Secs(1f);
            Check(B.Leaps == l0 + 1 && B.Hits == h0 && body.Health > 99f, $"2: he stepped aside as it leapt: {B.Hits - h0} hits, health {body.Health:0}");
            // 3. his roll's safe window (dodge: 0.2 s): pressed as it takes off it is over before the roller arrives; pressed as it arrives the leap goes through him
            foreach (bool inTime in new[] { false, true })
            {
                yield return Fresh(c); yield return Secs(1f); k = rig.Spawn(On(c + Vector3.forward * 9f), 180f); h0 = B.Hits; int d0 = B.Dodged; float pressed = -1f, off = 0f; t = Time.time;
                while (Time.time - t < 20f && B.Hits == h0 && B.Dodged == d0) { if (pressed < 0f && Act(k) == RollerAct.Leaps && (!inTime || Dist(rig.Pos[k], Him.transform.position) < N.rollerBiteM + 1f)) { pressed = Time.time; off = Dist(rig.Pos[k], Him.transform.position); Dodge.Rolled(0, Time.time - Dodge.Numbers.Now.safeFromS); } yield return null; }
                float met = Time.time - pressed; Check(pressed > 0f && (inTime ? B.Dodged == d0 + 1 && B.Hits == h0 && body.Health > 99f : B.Hits == h0 + 1 && B.Dodged == d0), $"3: FORCED: safe from when it was {off:0.0} m off, {(inTime ? "in time: saved" : "too early: hit")}; they met {met:0.00} s later: dodged {B.Dodged - d0}, hits {B.Hits - h0}, health {body.Health:0}");
            }
            // 4. steel between them, thin, too long to go round in time
            yield return Fresh(c); Block(c + Vector3.forward * 0.55f, new Vector3(26f, 3f, 0.08f), 0f); Physics.SyncTransforms(); k = rig.Spawn(On(c + Vector3.forward * 5f), 180f); h0 = B.Hits; float side = 1f; t = Time.time; while (Time.time - t < 5f) { side = Mathf.Min(side, rig.Pos[k].z - c.z); yield return null; }
            Check(B.Hits == h0 && body.Health > 99f && side > 0.5f, $"4: behind 8 cm of steel for 5 s: {B.Hits - h0} hits, {B.Walled} stopped; it came no nearer than {side:0.0} m and never through");
            // 5. the shots, by its drawn parts
            yield return Fresh(c); life.Lost = true; int whole = 0; Action<int, Vector3, int> count = (a, b, i) => whole++; RollerBridge.CoreWhole += count; var kind = EnemyKind.From(TableReader.Get("enemies"), TableReader.Get("enemy_parts"), "roller");
            foreach (bool core in new[] { false, true })
            {
                k = rig.Spawn(On(c + Vector3.forward * 6f), 180f); yield return Secs(0.3f); int shots = 0, kills = rig.Kills, w0 = whole; while (rig.IsAlive(k) && shots < 40) { RollerPart part = null; foreach (var p in rig.GetComponentsInChildren<RollerPart>()) if (p.Core == core) part = p; if (!part) break; part.Hit(14f, part.transform.position, core); shots++; yield return null; }
                int want = Mathf.CeilToInt((core && kind.CoreShare > 0f ? kind.Health * kind.CoreShare : core ? kind.Health * 0.5f : kind.Health) / 14f); Check(shots == want && rig.Kills == kills + 1 && whole - w0 == (core ? 0 : 1), $"5: {(core ? "core" : "body")}: dead after {shots} rounds of 14 (the table says {want}); the place for the fragment was called {whole - w0} times"); yield return Secs(0.3f); Check(rig.GetComponentsInChildren<RollerPart>().Length == 0, "5: no body of it is left standing");
            }
            RollerBridge.CoreWhole -= count;
            // 6. a raid's rollers eat the wall with nobody in sight: one piece of 60
            foreach (int many in new[] { 1, 2, 3 })
            {
                yield return Fresh(c + Vector3.right * 12f); life.Lost = true; rig.SetSite(c); var piece = Block(c, new Vector3(1f, 2.4f, 0.3f), 60f).GetComponent<SwarmWallCell>(); Physics.SyncTransforms(); BreakCells.Changed(); yield return Secs(0.5f); for (int i = 0; i < many; i++) Raider(c + new Vector3((i - 1) * 1.5f, 0f, 5f));
                float first = -1f; t = Time.time; while (Time.time - t < 45f && !piece.Down) { if (first < 0f && piece.hp < 60f) first = Time.time; yield return null; } float took = Time.time - first, least = 60f / (N.rollerGnawS * Mathf.Min(many, N.rollerGnawMost));
                Check(piece.Down && took > least - 0.3f && took < least + (many == 1 ? 1f : 4f), $"6: {many} at one piece of 60: eaten in {took:0.0} s (the rows give {least:0.0}), the first bite {first - t:0.0} s after they came"); if (!piece.Down) foreach (var r in B.Rollers) Say($"     one stands at {r.At.x - c.x:0.0},{r.At.z - c.z:0.0} from the piece, goal {r.Goal.x - c.x:0.0},{r.Goal.z - c.z:0.0}, {B.Moves.ActOf(r.Id)}");
            }
            // 7. round a long wall it cannot roll over, to him
            yield return Fresh(c - Vector3.forward * 4f); for (int i = -5; i <= 5; i++) Block(c + Vector3.right * i, new Vector3(1f, 2.4f, 0.3f), 1e6f); Physics.SyncTransforms(); BreakCells.Changed(); yield return Secs(1f); k = rig.Spawn(On(c + Vector3.forward * 5f), 180f); h0 = B.Hits; t = Time.time; float far = 0f; while (Time.time - t < 60f && B.Hits == h0) { life.Call(rig.Pos[k], 1f); far = Mathf.Max(far, Mathf.Abs(rig.Pos[k].x - c.x)); body.Health = 100f; yield return null; }
            Check(B.Hits > h0 && far > 5f, $"7: round 11 m of wall it hit him after {Time.time - t:0} s, {far:0.0} m out to the side; it ended at {rig.Pos[k].x - c.x:0.0},{rig.Pos[k].z - c.z:0.0} from the wall's middle");
            // 8. a throw
            yield return Fresh(c + Vector3.right * 12f); life.Lost = true; k = rig.Spawn(On(c), 180f); yield return Secs(0.3f); var p0 = rig.Pos[k]; rig.Throw(k, Vector3.forward, 4f, 1f); yield return Secs(0.9f); Check(Dist(p0, rig.Pos[k]) > 2f && rig.IsAlive(k), $"8: thrown 4 m, it lies {Dist(p0, rig.Pos[k]):0.0} m off");
            // 9. what they cost (this PC)
            foreach (int many in new[] { 4, 12, 40 })
            {
                yield return Fresh(c); for (int i = 0; i < many; i++) rig.Spawn(On(c + Quaternion.Euler(0f, i * 360f / many, 0f) * Vector3.forward * (9f + i % 4)), 0f); float sum = 0f, most = 0f; int fr = 0; yield return Secs(0.5f); t = Time.time; while (Time.time - t < 6f) { body.Health = 100f; sum += B.StepMs; most = Mathf.Max(most, B.StepMs); fr++; yield return null; }
                bool bad = false; for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i) && (float.IsNaN(rig.Pos[i].x) || rig.Pos[i].y < On(rig.Pos[i]).y - 0.5f)) bad = true; Check(rig.Alive == many && !bad, $"9: {many} rollers at him: {sum / Mathf.Max(1, fr):0.00} ms a frame, {most:0.00} at most; all alive and on the ground");
            }
        }
    }
}
