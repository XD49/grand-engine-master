using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SYS-WATCH-1: the machines that leave, on the siege field. WINDOWED:
    //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.LeaveGate -logFile <log>
    // The wait is cut from 90 s to 8 s here. Free: they go home and are taken away, never in his picture; he comes near: they turn on
    // him; a wall, a running clock, or not being the clock's own keeps one there.
    public static partial class SwarmGate
    {
        public static void LeaveGate()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunLeave()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static float FlatD(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
        static void PutHim(SwarmRig rig, Vector3 at, Vector3 lookAt)
        {
            var g = rig.Host.Ground; at.y = g.SurfaceHeight(at.x, at.z); var d = lookAt - at; float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            rig.Host.Player.Teleport(at, yaw); if (rig.Host.Camera) rig.Host.Camera.ResetView(yaw);
        }
        // a dry place in the land this far from a point, with no machine near
        static Vector3 PlaceFrom(SwarmRig rig, Vector3 from, float m, float freeM)
        {
            var g = rig.Host.Ground; Vector3 best = from; float bs = -1f;
            for (int a = 0; a < 72; a++)
            {
                var p = from + Quaternion.Euler(0f, a * 5f, 0f) * Vector3.forward * m; if (!g.Contains(p.x, p.z) || g.WaterDepth(p.x, p.z) > 0.01f) continue; float near = 999f;
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) near = Mathf.Min(near, FlatD(rig.Pos[k], p));
                foreach (var b in SwarmBreaker.All) near = Mathf.Min(near, FlatD(b.transform.position, p)); if (near > bs) { bs = near; best = p; }
            }
            if (bs < freeM) Log($"L: the freest place {m:0} m out has a machine at {bs:0} m"); return best;
        }
        static float WallNear(Vector3 p) { float d = 999f; foreach (var c in GE.Survival.Core.BreakCells.All) if (c != null && c.Blocking) d = Mathf.Min(d, FlatD(c.Bounds.ClosestPoint(p), p)); return d; }
        static int Leaving(SwarmRig rig) { int n = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Leaving[k]) n++; return n; }

        static IEnumerator RunLeave()
        {
            float t = Time.time; SwarmRig rig = null;
            while (Time.time - t < 60f) { rig = R; if (rig && rig.Host != null && rig.Host.Ready && rig.Host.Player && SwarmSleeper.All.Count >= 2 && Time.time - t > 4f) break; yield return null; }
            var A = Named("Sleeper A"); var B = Named("Sleeper B"); if (!rig || !A || !B) { Check(false, "L0: the siege scene did not come up"); yield break; }
            holdCold = true; holdHealth = true; var pl = rig.Host.Player; var rc = RaidClock.I; var lv = rig.GetComponent<SwarmLeave>(); if (!rc || !lv) { Check(false, "L0: no clock or no leaving"); yield break; }
            var S = rc.settings; Check(S.leaveAfterS == 90f, $"L0: they leave after {S.leaveAfterS:0} s by default, taken away {S.goneM:0} m from him out of his picture, or {S.farM:0} m in it");
            A.GateLit = B.GateLit = 0; S.leaveAfterS = 8f; S.speed = 4f; S.breakerWave = 2; float near = SwarmLife.I.settings.reachM; int walls = GE.Survival.Core.BreakCells.All.Count(c => c != null && c.Blocking);
            SwarmSleeper.WatcherRaid = true; yield return Frames(3);
            // the raid at B, three waves and a breaker; he stands well off and looks at them
            PutHim(rig, PlaceFrom(rig, B.transform.position, 75f, 0f), B.transform.position); yield return Seconds(1f);
            rc.Begin(B, pl.transform.position); t = Time.time; while (rc.Wave < 3 && Time.time - t < 60f) yield return null; yield return Seconds(4f);
            int left = Leaving(rig), had = rig.Alive, big = SwarmBreaker.All.Count; yield return Seconds(8f);
            Check(had == 10 && big == 1 && Leaving(rig) == 0 && left == 0, $"L1: while the clock runs nobody leaves: {had} machines and {big} breaker, {Leaving(rig)} leaving after 12 s");
            PutHim(rig, PlaceFrom(rig, B.transform.position, 80f, near + 10f), B.transform.position); yield return Seconds(1f);
            float wn = 999f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) wn = Mathf.Min(wn, WallNear(rig.Pos[k])); Log($"L2: walls standing {walls}, the nearest to a machine {wn:0} m");
            foreach (var c in Object.FindObjectsByType<SwarmWallCell>(FindObjectsSortMode.None)) if (FlatD(c.transform.position, B.transform.position) < 90f) c.Damage(1e6f); // L2 wants none near; L5 makes its own
            rc.End(); float free = Time.time; int kills0 = rig.Kills, gone0 = lv.Gone, inPic = 0, seenLeaving = 0, n0 = rig.Alive + SwarmBreaker.All.Count; float firstLeave = -1f, allLeave = -1f, worstClose = 999f; int goneWas = lv.Gone;
            var cam = Camera.main; var startD = new Dictionary<int, float>(); int closer = 0, judged = 0; bool measured = false, turned = false; string gones = "";
            while (Time.time - free < 150f && rig.Alive + SwarmBreaker.All.Count > 0)
            {
                yield return null; int L = Leaving(rig); if (L > 0 && firstLeave < 0f) { firstLeave = Time.time - free; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) startD[k] = FlatD(rig.Pos[k], rig.Born[k]); }
                if (allLeave < 0f && L == rig.Alive && L > 0) allLeave = Time.time - free;
                if (lv.Gone > goneWas)
                {
                    goneWas = lv.Gone; var p = lv.LastGone; float d = FlatD(p, pl.transform.position); worstClose = Mathf.Min(worstClose, d); var v = cam.WorldToViewportPoint(p + Vector3.up * 0.5f);
                    bool see = v.z > 0f && v.z < cam.farClipPlane + 1f /* past it nothing is drawn, the fog is whole */ && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f; if (see && d < S.farM) inPic++; gones += $" {Time.time - free:0}s/{d:0}m{(see ? "/seen" : "")}";
                }
                if (firstLeave > 0f && !measured && Time.time - free > firstLeave + 6f) { measured = true; foreach (var kv in startD) if (rig.IsAlive(kv.Key)) { judged++; if (kv.Value < 4f || FlatD(rig.Pos[kv.Key], rig.Born[kv.Key]) < kv.Value - 3f) closer++; } }
                if (measured && !turned && Time.time - free > 35f) { turned = true; seenLeaving = rig.Alive + SwarmBreaker.All.Count; var b = B.transform.position; PutHim(rig, pl.transform.position, pl.transform.position * 2f - b); } // he looks away
            }
            string Tell() { string o = ""; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) o += $" [m{k} {rig.Doing[k]} leaving {rig.Leaving[k]} {FlatD(rig.Pos[k], pl.transform.position):0} m from him, {FlatD(rig.Pos[k], rig.Born[k]):0} m from its birth, {FlatD(rig.Pos[k], B.transform.position):0} m from the sleeper, run {rig.HasRunTo[k]} to {FlatD(rig.RunTo[k], rig.Pos[k]):0} m]"; foreach (var b in SwarmBreaker.All) o += $" [breaker {b.Now} hunting {b.Hunting} clear {b.ClearOfWake} leaving {b.LeaveTo != null} {FlatD(b.transform.position, pl.transform.position):0} m from him, {FlatD(b.transform.position, b.Born):0} m from its birth, {FlatD(b.transform.position, B.transform.position):0} m from the sleeper]"; return o; }
            Log($"L2: left over:{Tell()}; turned back {lv.TurnedBack}; his picture reaches {cam.farClipPlane:0} m; he is {FlatD(pl.transform.position, B.transform.position):0} m from the sleeper"); yield return Seconds(3f); Log($"L2: 3 s on:{Tell()}");
            Check(firstLeave > 7f && firstLeave < 10f, $"L2: free, nothing within {near:0} m: the first goes after {firstLeave:0.0} s (8), all after {allLeave:0.0} s");
            Check(judged > 0 && judged - closer <= Mathf.Max(1, judged / 10) /* one may be going round a rock; the line below wants every one gone */, $"L2: six seconds on, {closer} of {judged} are nearer to where they came from");
            int withHim = 0, rest = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { if (FlatD(rig.Pos[k], pl.transform.position) <= near) withHim++; else rest++; } foreach (var b in SwarmBreaker.All) if (FlatD(b.transform.position, pl.transform.position) <= near) withHim++; else rest++; // met him on the way: the rule says they hunt him
            Check(rest == 0 && withHim <= lv.TurnedBack && lv.Gone - gone0 == n0 - withHim && rig.Kills == kills0, $"L2: {lv.Gone - gone0} of {n0} taken away in {Time.time - free:0} s, {withHim} met him on their way and hunt him (turned back {lv.TurnedBack}), {rest} left over; none as a kill ({rig.Kills - kills0}); left {rig.Alive} machines, {SwarmBreaker.All.Count} breakers; when he turned away {seenLeaving} were left");
            Check(inPic == 0 && worstClose >= S.goneM - 0.5f, $"L2: taken away in his picture: {inPic}; the nearest at {worstClose:0} m;{gones}");
            MendWalls(); ClearAll(rig); yield return Seconds(1f);

            // he comes near one that leaves: it turns on him; he goes: it leaves again
            var spot = PlaceFrom(rig, B.transform.position, 30f, 0f); PutHim(rig, PlaceFrom(rig, spot, 60f, 0f), spot); foreach (var c in Object.FindObjectsByType<SwarmWallCell>(FindObjectsSortMode.None)) c.Damage(1e6f); yield return Seconds(1f);
            int back0 = lv.TurnedBack; rig.RaidSpawn = true; int id = rig.Spawn(spot, 0f); rig.RaidSpawn = false; rig.SetSite(spot); rig.FollowPlayer = false; rig.Target = spot; t = Time.time; while (!rig.Leaving[id] && Time.time - t < 15f) yield return null; bool went = rig.Leaving[id]; float wentS = Time.time - t;
            PutHim(rig, rig.Pos[id] + Vector3.right * 14f, rig.Pos[id]); t = Time.time; while ((rig.Doing[id] != SwarmRig.Mode.Chase || rig.Leaving[id]) && Time.time - t < 3f) yield return null; bool chase = rig.Doing[id] == SwarmRig.Mode.Chase && !rig.Leaving[id]; float chaseS = Time.time - t; yield return Seconds(1f);
            PutHim(rig, PlaceFrom(rig, rig.Pos[id], 60f, 0f), rig.Pos[id]); t = Time.time; while (!rig.Leaving[id] && Time.time - t < 20f) yield return null; float againS = Time.time - t;
            Check(went && chase && lv.TurnedBack == back0 + 1 && againS > 7f && againS < 13f, $"L3: (went {went}, hunts {chase}, turned back {lv.TurnedBack - back0}) one leaves after {wentS:0.0} s; he steps to 14 m: it hunts him after {chaseS:0.0} s; he is gone again: it leaves after {againS:0.0} s");
            ClearAll(rig); yield return Frames(3);

            // not the clock's own: a patrol, a wave of the first raid
            rig.SpawnGroup(spot, Vector3.forward, 4, SwarmRig.Shape.Clump); yield return Seconds(14f);
            Check(rig.Alive == 4 && Leaving(rig) == 0, $"L4: machines the clock did not send: {rig.Alive} of 4 still there after 14 s, {Leaving(rig)} leaving"); ClearAll(rig);

            // a standing wall holds one; broken, it goes
            MendWalls(); yield return Seconds(1f); var wg = GameObject.CreatePrimitive(PrimitiveType.Cube); var wp = PlaceFrom(rig, B.transform.position, 35f, 0f); wp.y = rig.Host.Ground.SurfaceHeight(wp.x, wp.z) + 1f; wg.transform.position = wp; wg.transform.localScale = new Vector3(3f, 2.4f, 0.4f); Physics.SyncTransforms(); var cell = wg.AddComponent<SwarmWallCell>(); GE.Survival.Core.BreakCells.Changed(); yield return Frames(4);
            if (!cell) Check(false, "L5: no wall on the field");
            else
            {
                var w = cell.Bounds.center; var at = PlaceFrom(rig, w, 15f, 0f); at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z); PutHim(rig, PlaceFrom(rig, w, 70f, 0f), w); rig.SetSite(w); rig.FollowPlayer = false; rig.Target = at; yield return Seconds(1f);
                SwarmLife.I.settings.wallW = 0f; rig.RaidSpawn = true; rig.SpawnGroup(at, Vector3.forward, 3, SwarmRig.Shape.Clump); rig.RaidSpawn = false; yield return Seconds(14f); int held = 3 - Leaving(rig); float wd = WallNear(at);
                foreach (var c in Object.FindObjectsByType<SwarmWallCell>(FindObjectsSortMode.None)) c.Damage(1e6f); yield return Seconds(11f);
                Check(held == 3 && rig.Alive == 3 && Leaving(rig) == 3, $"L5: a wall standing {wd:0} m away holds {held} of 3 for 14 s; the walls down: {Leaving(rig)} leave within 11 s");
            }
            // called again: they stay; the switch off: they stay
            int l0 = Leaving(rig); rc.Begin(A, pl.transform.position); yield return Seconds(1f); int l1 = Leaving(rig); rc.End(); SwarmSleeper.WatcherRaid = false; yield return Seconds(12f); int l2 = Leaving(rig);
            Check(l0 == 3 && l1 == 0 && l2 == 0, $"L6: leaving {l0}; found again {l1}; the switch off for 12 s {l2}"); ClearAll(rig);

            // a clear day for the next two: the scene's look sets the camera back to the fog's end every frame, so it stands still here
            var looks = Object.FindObjectsByType<GE.Survival.Core.SurvivalLook>(FindObjectsSortMode.None).Where(l => l.enabled).ToArray(); foreach (var l in looks) l.enabled = false; float far0 = cam.farClipPlane; cam.farClipPlane = 500f; float min0 = GE.Survival.Core.ViewOptions.FarClipMinM; GE.Survival.Core.ViewOptions.FarClipMinM = 500f; // the weather's fog sets it too
            // a dry line through a place: him this far on one side, its home this far on the other
            bool Line(Vector3 at, float himM, float homeM, out Vector3 him, out Vector3 home)
            {
                var g = rig.Host.Ground; for (int a = 0; a < 72; a++) { var d = Quaternion.Euler(0f, a * 5f, 0f) * Vector3.forward; bool ok = true; for (float m = -homeM - 5f; m <= himM + 2f && ok; m += 2f) { var q = at + d * m; ok = g.Contains(q.x, q.z) && g.WaterDepth(q.x, q.z) <= 0.01f; } if (!ok) continue; him = at + d * himM; home = at - d * homeM; home.y = g.SurfaceHeight(home.x, home.z); return true; }
                him = home = at; return false;
            }
            IEnumerator OneLeaves(Vector3 at) { at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z); rig.RaidSpawn = true; id = rig.Spawn(at, 0f); rig.RaidSpawn = false; rig.SetSite(at); rig.FollowPlayer = false; rig.Target = at; t = Time.time; while (!rig.Leaving[id] && Time.time - t < 20f) { LookAtIt(); yield return null; } }
            void LookAtIt() { cam.farClipPlane = 500f; var d = rig.Pos[id] - pl.transform.position; if (rig.Host.Camera) rig.Host.Camera.ResetView(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); }
            // L8: on its way home he waits at the home, far from it: it walks up, meets him and hunts him
            SwarmSleeper.WatcherRaid = true; var mid = B.transform.position + Vector3.forward * 12f; PutHim(rig, PlaceFrom(rig, mid, 60f, 0f), mid); yield return OneLeaves(mid); bool left8 = rig.Leaving[id], line8 = Line(rig.Pos[id], 60f, 45f, out _, out var home8);
            rig.Born[id] = home8; PutHim(rig, home8, rig.Pos[id]); yield return null; float away8 = FlatD(rig.Pos[id], pl.transform.position); back0 = lv.TurnedBack; t = Time.time; bool met = false; while (Time.time - t < 60f && !met && rig.IsAlive(id)) { LookAtIt(); met = left8 && !rig.Leaving[id]; yield return null; }
            float metS = Time.time - t, metM = FlatD(rig.Pos[id], pl.transform.position); yield return Seconds(6f);
            Check(line8 && left8 && met && metS > 3f && away8 > near + 10f && rig.IsAlive(id) && !rig.Leaving[id] && lv.TurnedBack == back0 + 1, $"L8: on its way home, he waits there {away8:0} m off: it walks {metS:0} s, turns on him at {metM:0} m; 6 s on it is {FlatD(rig.Pos[id], pl.transform.position):0} m from him, {rig.Doing[id]}"); ClearAll(rig); yield return Frames(2);
            // L9: he looks at it all the way: it is there until farM
            PutHim(rig, PlaceFrom(rig, mid, 60f, 0f), mid); yield return OneLeaves(mid); bool line9 = Line(rig.Pos[id], 110f, 60f, out var him9, out var home9); rig.Born[id] = home9; PutHim(rig, him9, rig.Pos[id]);
            int gone9 = lv.Gone, unseen = 0; float from9 = FlatD(rig.Pos[id], him9), least = 999f; t = Time.time;
            while (Time.time - t < 90f && rig.IsAlive(id))
            {
                LookAtIt(); yield return null; least = Mathf.Min(least, cam.farClipPlane); if (!rig.IsAlive(id)) break;
                var v9 = cam.WorldToViewportPoint(rig.Pos[id] + Vector3.up * 0.5f); if (!(v9.z > 0f && v9.x > 0f && v9.x < 1f && v9.y > 0f && v9.y < 1f)) unseen++;
            }
            float last9 = FlatD(lv.LastGone, pl.transform.position); Check(line9 && lv.Gone == gone9 + 1 && last9 >= S.farM && last9 < S.farM + 2f, $"L9: he looks at it from {from9:0} m on, all the way (out of his picture {unseen} frames), the camera draws {least:0} m: taken away at {last9:0.0} m ({S.farM:0}) after {Time.time - t:0} s");
            GE.Survival.Core.ViewOptions.FarClipMinM = min0; cam.farClipPlane = far0; foreach (var l in looks) l.enabled = true; ClearAll(rig); SwarmSleeper.WatcherRaid = false; yield return Frames(2);

            // the raid round a place with no sleeper: free, they no longer know where he is
            SwarmSleeper.WatcherRaid = true; var place = pl.transform.position; rc.Begin(null, place); t = Time.time; while (rc.Wave < 1 && Time.time - t < 8f) yield return null; bool led = rig.FollowPlayer; rc.End(); yield return Frames(2); var last = rig.Target;
            PutHim(rig, PlaceFrom(rig, place, 50f, 0f), place); yield return Seconds(1f);
            Check(led && !rig.FollowPlayer && FlatD(rig.Target, last) < 0.1f && FlatD(rig.Target, pl.transform.position) > 30f, $"L7: no sleeper: led to him {led}; free, he moves 50 m: they still go for the old place, {FlatD(rig.Target, pl.transform.position):0} m from him");
            ClearAll(rig); SwarmSleeper.WatcherRaid = false; yield return Frames(2);
        }
    }
}
