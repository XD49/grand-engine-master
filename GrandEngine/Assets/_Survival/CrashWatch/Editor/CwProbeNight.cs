using System.Collections;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 item 2 (Lead 12-25): the real first night as a bot gate, start to end. -cw34 -cwSeed N
    //   The sleeper world's own start (the start line's switches, nothing else), the clock left at the crash's own 20:00.
    //   He walks from where he wakes to his place in the hull on his own feet (W, Left Shift, the view turned to the way),
    //   then lives the night of WORLD-CW-12 "worked": he goes for a piece of the pile whenever the fire is low, on his own feet,
    //   sets it down by the game's own set-down. The patrol, the Watcher's light and gaze, the sleepers are all live.
    //   FORCED, and said in the facts: the probe shoots the patrol for him inside 10 m (the fight itself is cw19 / cw30's).
    //   Red if: he does not reach his place by himself, he is dead before the morning, or the probe had to put him anywhere.
    public static partial class CwProbe
    {
        static bool Cw34 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw34") >= 0;
        static int pile34 = -1; // JOINT-17: the pieces in the real pile at the start (crash.pile_pieces); 0 in his set (PLAY-FIX-6 removed the pile)
        static bool walk34Ok; static int walkHangs34; static int walkStuck34, locks34, founds34, lost34; static string gaze34Log = ""; static GazeRig gaze34; static float start34Hour = -1f; static string start34Face = "";
        static IEnumerator Walk34(CrashWatchRig r, Vector3 goal, float yawAtEnd)
        {
            walk34Ok = false; walkStuck34 = 0; walkHangs34 = 0; bool wall34 = false; locks34 = founds34 = lost34 = 0; gaze34Log = "";
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig) && Time.time - t < 60f) yield return null; }
            { float t = Time.time; gaze34 = GazeRig.I; while ((gaze34 == null || !gaze34.Ready) && Time.time - t < 60f) { gaze34 = GazeRig.I; yield return null; } }
            var pl = O.Valley.Player.transform; var cb = Object.FindAnyObjectByType<ColdBody>(); var pat = CrashWatchPatrol.I;
            start34Hour = O.Clock.HourNow; start34Face = O.Clock.Face;
            if (gaze34 != null)
            {
                gaze34.OnFound += at => { founds34++; if (gaze34Log.Length < 500) gaze34Log += $" found {O.Clock.Face};"; };
                gaze34.OnLocked += () => { locks34++; if (gaze34Log.Length < 500) gaze34Log += $" LOCKED {O.Clock.Face};"; };
                gaze34.OnLostHim += () => { lost34++; if (gaze34Log.Length < 500) gaze34Log += $" lost {O.Clock.Face};"; };
            }
            Say($"=== ONE-WORLD-1 the first night as a gate (cw34), seed {T.Seed}: the sleeper world's own start, the clock as the crash sets it ===");
            Say($"  he wakes at {start34Face}, {Flat(pl.position - r.SpawnAt).magnitude:0.0} m from the wake spot; warmth {cb.Warmth:0}, health {cb.Health:0}; the one player (new body) {(WorldPlayer.I && WorldPlayer.I.Rig ? "is up" : "is NOT up")}; the Watcher's gaze {(gaze34 != null && gaze34.Ready ? "is up" : "is NOT up")}; the patrol part {(pat ? "is there" : "is NOT there")}, the rifle {(pat && pat.Armed ? "in his hands" : "not handed to him")}");
            Say("  FORCED for this gate: the probe shoots the patrol for him inside 10 m (he does not aim or fire by himself here; the fight by real keys is the walk gate's and cw19's)");
            yield return Seconds(2f);
            CrashWatchRig.WayIgnoresWorld = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw34old") >= 0; bool old34 = CrashWatchRig.WayIgnoresWorld; Say($"  the old test's boulder maze: {r.MazeRemoved} boulders taken out of the crash world{(CrashWatchRig.ProbeKeepMaze ? " (FORCED -cwMaze: left standing for this run)" : "")}"); var from = pl.position; var way = r.WayOnFoot(from, goal); CrashWatchRig.WayIgnoresWorld = false; float len = 0f; if (way != null) for (int i = 1; i < way.Count; i++) len += Flat(way[i] - way[i - 1]).magnitude;
            Say(way != null ? $"  the way on foot from where he wakes to his place in the hull: {len:0.0} m (straight {Flat(goal - from).magnitude:0.0} m)" : $"  !! NO way on foot from where he wakes to his place in the hull by the way rule (straight {Flat(goal - from).magnitude:0.0} m): he walks the straight line");
            Say(old34 ? "  FORCED for this run (-cw34old): the OLD route rule, the wreck's own colliders alone, to repeat the creep" : "  the route rule goes round the world's fixed things"); Rocks34(r, from, way);
            In5.Begin(); int k = 0, stuck = 0; float t0 = Time.time, progT = Time.time, sideUntil = -1f, walked = 0f; Vector3 progAt = from, last = from; float w0 = cb.Warmth;
            while (Time.time - t0 < 90f)
            {
                var me = pl.position; walked += Flat(me - last).magnitude; last = me; float dg = Flat(goal - me).magnitude; if (dg < 0.35f) { walk34Ok = true; break; }
                if (cb.Dying) break;
                var aim = goal; if (way != null) { while (k < way.Count && Flat(way[k] - me).magnitude < 0.4f) k++; if (k < way.Count && dg > 1.3f) aim = way[k]; }
                var dd = Flat(aim - me); if (T.Camera && dd.magnitude > 0.05f) { T.Camera.Yaw = Mathf.Atan2(dd.x, dd.z) * Mathf.Rad2Deg; T.Camera.Pitch = 12f; }
                In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, dg > 1.5f); In5.Hold(Key.D, Time.time < sideUntil);
                { var fr34 = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Free : null; if (fr34 && fr34.OnWall) wall34 = true; } if (Time.time - progT > 2.5f) { if (Flat(me - progAt).magnitude < 0.3f) { stuck++; walkStuck34++; if (wall34) walkHangs34++; sideUntil = Time.time + 0.9f; if (way != null && k < way.Count - 1) k++; Say($"  {O.Clock.Face}  he is STUCK on the way to the hull at ({me.x:0.0}, {me.z:0.0}), {dg:0.0} m to go; {Why34(pl, aim)}"); } progT = Time.time; progAt = me; wall34 = false; }
                In5.Tick(); yield return null;
            }
            In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.Hold(Key.D, false); In5.Tick(); yield return null; In5.End();
            float took = Time.time - t0, off = Flat(goal - pl.position).magnitude;
            if (walk34Ok) { if (T.Camera) T.Camera.Yaw = yawAtEnd; Say($"  {O.Clock.Face}  he is at his place in the hull: {walked:0.0} m on his own feet in {took:0} s, stuck {stuck} times; warmth {w0:0} -> {cb.Warmth:0}"); }
            else { Say($"  !! {O.Clock.Face}  he did NOT reach his place in the hull by himself ({off:0.0} m off after {took:0} s, stuck {stuck} times{(cb.Dying ? ", he died on the way" : "")}). FORCED: the probe puts him there so the night is still measured; the gate is red"); O.Move.Place(goal, yawAtEnd); }
            yield return Seconds(1.5f);
        }
        // what holds him: the body's own snow and slope reading, his breath, and what stands in front of his chest and knees
        // his own body only (the Checker, 12-25: the player and the world's items share one root, so "not under his root" hid the rocks)
        static bool Mine34(Collider c, Transform pl) => c is CharacterController || c.name == "body keep-out" || c.transform.IsChildOf(pl) || c.GetComponentInParent<CharacterController>();
        // every fixed thing of the world near the wake spot, with its place and size, and how near the way passes it
        static void Rocks34(CrashWatchRig r, Vector3 from, System.Collections.Generic.List<Vector3> way)
        {
            var seen = new System.Collections.Generic.HashSet<Transform>(); int n = 0;
            foreach (var c in Physics.OverlapSphere(from, 60f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (c is CharacterController || c.name.StartsWith("Chunk") || c.GetComponentInParent<GE.Survival.Core.GroundChunks>() || r.CrashRoot && c.transform.IsChildOf(r.CrashRoot)) continue;
                var rb = c.attachedRigidbody; if (rb && !rb.isKinematic && rb.mass < 200f) continue; if (c.name == "body keep-out" || c.GetComponentInParent<CharacterController>()) continue;
                if (!seen.Add(c.transform)) continue; var b = c.bounds; float near = float.MaxValue; int at = -1;
                if (way != null) for (int i = 0; i < way.Count; i++) { float d = Flat(b.ClosestPoint(new Vector3(way[i].x, b.center.y, way[i].z)) - way[i]).magnitude; if (d < near) { near = d; at = i; } }
                if (way != null && near > 3f) continue; n++;
                Say($"    a fixed thing '{c.name}'{(rb ? $" ({rb.mass:0} kg)" : "")}: middle ({b.center.x:0.0}, {b.center.z:0.0}), {b.size.x:0.0} x {b.size.z:0.0} m wide, top {b.max.y - r.GroundY(b.center.x, b.center.z):0.0} m over the ground, {Flat(b.center - from).magnitude:0.0} m from where he wakes{(way != null ? $"; the way passes {near:0.00} m from its box, at way point {at} ({way[at].x:0.0}, {way[at].z:0.0})" : "")}");
            }
            Say($"    {n} fixed things of the world within 3 m of the way (within 60 m of where he wakes)");
        }
        static string Why34(Transform pl, Vector3 aim)
        {
            var mb = pl.GetComponentInParent<GE.Survival.Move.MoveBody>(); if (!mb) mb = Object.FindAnyObjectByType<GE.Survival.Move.MoveBody>();
            var me = pl.position; var dir = Flat(aim - me); float far = dir.magnitude; dir = far > 0.01f ? dir / far : pl.forward;
            string hit = "";
            foreach (float h in new[] { 0.3f, 0.9f, 1.5f })
                hit += Physics.SphereCast(me + Vector3.up * h - dir * 0.3f, 0.15f, dir, out var rh, 1.5f, ~0, QueryTriggerInteraction.Ignore) && !Mine34(rh.collider, pl)
                    ? $" [{h:0.0} m up: '{rh.collider.name}' under '{(rh.collider.transform.parent ? rh.collider.transform.parent.name : "-")}' at {rh.distance - 0.3f:0.00} m]" : $" [{h:0.0} m up: nothing]";
            // the ground just ahead of his feet, along the way and along where the camera looks: what he would have to step on
            foreach (var (nm, d) in new[] { ("to the way point", dir), ("where the camera looks", T.Camera ? Quaternion.Euler(0f, T.Camera.Yaw, 0f) * Vector3.forward : dir) })
            {
                hit += $" | ground {nm}:";
                foreach (float a in new[] { 0.2f, 0.4f, 0.6f, 0.9f })
                    hit += Physics.Raycast(me + d * a + Vector3.up * 2.2f, Vector3.down, out var gh, 4f, ~0, QueryTriggerInteraction.Ignore) ? $" {a:0.0} m: {gh.point.y - me.y:+0.00;-0.00} '{gh.collider.name}' {Vector3.Angle(gh.normal, Vector3.up):0} deg" : $" {a:0.0} m: no ground";
                hit += Physics.SphereCast(me + Vector3.up * 0.12f - d * 0.2f, 0.06f, d, out var lo, 1.2f, ~0, QueryTriggerInteraction.Ignore) && lo.collider.name != "body keep-out" && !Mine34(lo.collider, pl) ? $"; at the ankle '{lo.collider.name}' at {lo.distance - 0.2f:0.00} m, face {Vector3.Angle(lo.normal, Vector3.up):0} deg" : "; at the ankle nothing";
            }
            string st = "";
            var rig = WorldPlayer.I ? WorldPlayer.I.Rig : null;
            if (rig != null)
            {
                var wk = rig.Player; var kb = Keyboard.current; var near = Physics.OverlapSphere(me + Vector3.up * 0.9f, 0.7f, ~0, QueryTriggerInteraction.Ignore); string ov = "";
                foreach (var c in near) if (!Mine34(c, pl) && ov.Length < 160) ov += $" '{c.name}'";
                st = $"; body: speed {(wk ? wk.Speed : -1f):0.00} m/s, speed factor {(wk ? wk.SpeedFactor : -1f):0.00}, grounded {(wk && wk.Grounded)}, put somewhere {(wk ? wk.Teleports : -1)} times, keys read {(rig.Input && rig.Input.enabled)}, W down {(kb != null && kb.wKey.isPressed)}, rifle out {WorldPlayer.I.RifleOut}, aiming {(rig.AimWhen != null && rig.AimWhen())}"
                   + (mb ? $", refused {mb.Refused}, scramble {mb.Scramble}, hands {mb.Hands}, sliding {mb.Sliding}, sprinting {mb.Sprinting}" : "")
                   + $"; climb: free '{(rig.Free ? rig.Free.Now.ToString() : "-")}' note '{(rig.Free ? rig.Free.Note : "")}', steps in the chain {(rig.Climber ? rig.Climber.Chain.Count : -1)} last '{(rig.Climber && rig.Climber.Chain.Count > 0 ? rig.Climber.Chain[rig.Climber.Chain.Count - 1] : "")}', exit note '{(rig.Climber ? rig.Climber.ExitNote : "")}', moved off {(rig.Climber ? rig.Climber.MovedOff : -1)}; touching:{(ov.Length > 0 ? ov : " nothing")}";
            }
            return mb ? $"the next way point {far:0.0} m off, {aim.y - me.y:+0.0;-0.0} m up; loose snow {mb.Loose:0.00} m, packed {mb.Packed:0.00}, sunk {mb.Sunk:0.00}, slope {mb.SlopeDeg:0} deg, speed share {mb.SpeedShare:0.00}, stamina {mb.Stamina:0}{(mb.Exhausted ? " EXHAUSTED" : "")}; in his way:{hit}{st}" : $"no MoveBody found; in his way:{hit}{st}";
        }
        static string Gaze34() => gaze34 == null ? "" : $" | the Watcher: {gaze34.State}{(gaze34.Found ? ", he is FOUND" : "")}, locked {locks34} times so far";
        // the verdict; returns the exit code
        static int End34(string deadAt, int helped, int moved, int fed, int missed, float minW, float minHealth, int stuck, int exceptions0)
        {
            int fails = 0; void Ck(bool ok, string what) { if (!ok) fails++; Say($"  {(ok ? "ok  " : "FAIL")} {what}"); }
            var pat = CrashWatchPatrol.I;
            Say($"  the Watcher over the night: found him {founds34} times, locked {locks34} times, lost him {lost34} times{(gaze34Log.Length > 0 ? ":" + gaze34Log : "")}");
            Say($"  the patrol over the night: {(pat ? pat.Spawned : 0)} came; the probe shot {guardKills} for him (FORCED)");
            Ck(start34Hour >= 19.9f && start34Hour < 20.6f, $"1: the world starts at the crash's own hour, 20:00 (he woke at {start34Face})");
            Ck(walk34Ok, "2: he reaches his place in the hull from where he wakes, on his own feet");
            Ck(deadAt == null, $"3: he is alive in the morning (dead at {deadAt ?? "never"}; lowest warmth {minW:0}, lowest health {minHealth:0})");
            Ck(helped == 0 && moved == 0, $"4: the probe never had to put him at his place (helped {helped}, put back {moved})");
            // JOINT-17 (the Lead 1 Jan): his set lays no pile (crash.pile_pieces 0), so there is nothing to feed from; with a pile the claim is as before. Line 3 (alive in the morning) stays the claim either way
            if (pile34 == 0) Ck(missed == 0, $"5: his set lays no pile (crash.pile_pieces 0, none at the start): nothing to feed from, not asked ({fed} pieces, {missed} missed)");
            else Ck(fed > 0 && missed == 0, $"5: he fed the fire from the pile by himself ({fed} pieces, {missed} missed)");
            { float hm = O.Clock.HourNow; Ck(hm >= 6.5f && hm < 12f, $"6: the night ran to the morning (the clock reads {O.Clock.Face} at the end; a night cut short by the run's time limit is red)"); }
            Ck(walkStuck34 == 0, $"7: he never sticks on the first walk into the hull (stuck {walkStuck34} times; the Lead, 12-27: this hid behind a PASS)");
            Say($"  not a check, for the reader: stuck on the trips {stuck} times");
            Say($"RESULT cw34 seed {T.Seed}: {(fails == 0 ? "PASS" : fails + " FAILED")}");
            return fails == 0 ? 0 : 1;
        }
    }
}
