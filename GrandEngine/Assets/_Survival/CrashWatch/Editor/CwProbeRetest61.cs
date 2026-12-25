using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw61 : OFFICE-RETEST-4, an office test, not a gate (the Lead, 12-26), on survival/sleeper-1 @ 55bfdd8e6. Bugs only.
    // Scripted input events through the input system (GateInput), NOT a hand play. The director's start line (SleeperStart's switches).
    // CW61_MODE: "none" = no input; "wmouse" = W held and the mouse moved from the probe's first step in Play.
    // CW61_FULL=1: after the first start, the rifle and its beam from the wake spot (warmth and health HELD, FORCED), the trunk and Q (seed 1, HELD),
    // then the hold is let go: a death, its restart, Alt+R, and one more Play in the same editor.
    // The pictures of the window come from outside Unity (office-runs/grab61.ps1); this file only writes the arm and stop files for it.
    public static partial class CwProbe
    {
        static bool Cw61 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw61") >= 0;
        static readonly string grab61 = "D:/Game Dev/Grand Engine Master/office-runs/grab61/";
        static string mode61 => System.Environment.GetEnvironmentVariable("CW61_MODE") ?? "none";
        static bool full61 => System.Environment.GetEnvironmentVariable("CW61_FULL") == "1";
        static string tag61 => System.Environment.GetEnvironmentVariable("CW61_TAG") ?? $"s{seed}";
        static bool hold61, replay61; static int play61 = 1;
        static void Hold61()
        {
            if (!hold61 || !EditorApplication.isPlaying) return;
            var cb = cb30 ? cb30 : Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
        }
        static void Grab61(string what) { try { Directory.CreateDirectory(grab61); File.WriteAllText(grab61 + $"{tag61}_{what}", $"{System.DateTime.Now:HH:mm:ss.fff}"); } catch { } }
        static string Pos61() { var p = T && T.Player ? T.Player.transform.position : Vector3.zero; return T && T.Player ? $"({p.x:0.00}, {p.z:0.00})" : "(no body yet)"; }

        // the first start of a Play: every frame from the probe's first step until 3 s after the black lifts
        static IEnumerator First61(string tag, bool input)
        {
            var rows = new System.Text.StringBuilder(); rows.AppendLine("frame,real_s,wall_ms,first_start_black,first_held_s,body,x,z,w_held,screen");
            float t0 = Time.realtimeSinceStartup; int f0 = Time.frameCount; long w0 = System.DateTimeOffset.Now.ToUnixTimeMilliseconds();
            Say($"  1 {tag}: the probe's first step in Play: frame {f0}, wall {w0}, the black object up {GameObject.Find("CrashWatch first start") != null}, his body {Pos61()}; input: {(input ? "W held and the mouse moved from this frame" : "none")}; window {Screen.width}x{Screen.height}");
            if (input) { GateInput.Begin(); GateInput.Hold(Key.W, true); }
            Vector3? atFirst = T && T.Player ? T.Player.transform.position : (Vector3?)null; Vector3? firstSeen = null; float liftT = -1f; Vector3 atLift = Vector3.zero; Vector3? at1 = null; float moveInBlack = 0f; Vector3? lastInBlack = null;
            while (Time.realtimeSinceStartup - t0 < 110f)
            {
                if (input) GateInput.MoveDelta(new Vector2(3f, 0f));
                bool black = GameObject.Find("CrashWatch first start") != null; bool body = T && T.Player; var p = body ? T.Player.transform.position : Vector3.zero;
                if (body && firstSeen == null) firstSeen = p;
                if (body && liftT < 0f) { if (lastInBlack != null) moveInBlack += Flat(p - lastInBlack.Value).magnitude; lastInBlack = p; }
                rows.AppendLine($"{Time.frameCount},{Time.realtimeSinceStartup - t0:0.000},{System.DateTimeOffset.Now.ToUnixTimeMilliseconds()},{black},{CrashWatchRestart.FirstHeldS:0.00},{body},{p.x:0.00},{p.z:0.00},{GateInput.Down(Key.W)},{Screen.width}x{Screen.height}");
                if (liftT < 0f && CrashWatchRestart.FirstHeldS >= 0f) { liftT = Time.realtimeSinceStartup; atLift = p; }
                if (liftT > 0f && at1 == null && Time.realtimeSinceStartup - liftT >= 1f) at1 = p;
                if (liftT > 0f && Time.realtimeSinceStartup - liftT >= 3f) break;
                yield return null;
            }
            if (input) { GateInput.Hold(Key.W, false); }
            Grab61("first.stop");
            Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + $"frames_{tag}.csv", rows.ToString());
            if (liftT < 0f) Say($"  1 {tag}: the black did NOT lift in 110 s");
            else
            {
                Say($"  1 {tag}: the black lifted {liftT - t0:0.00} real s after the probe's first step (the game: held {CrashWatchRestart.FirstHeldS:0.00} s, ready {CrashWatchRestart.FirstHeldOk}); frames in all {Time.frameCount - f0}");
                Say($"  1 {tag}: his place: at the probe's first step {(atFirst != null ? $"({atFirst.Value.x:0.00}, {atFirst.Value.z:0.00})" : "no body yet")}, first seen {(firstSeen != null ? $"({firstSeen.Value.x:0.00}, {firstSeen.Value.z:0.00})" : "never")}, at the lift ({atLift.x:0.00}, {atLift.z:0.00}), 1 s after {(at1 != null ? $"({at1.Value.x:0.00}, {at1.Value.z:0.00})" : "?")}; moved while black {moveInBlack:0.00} m");
            }
            foreach (var l in CrashWatchRestart.Lifts) Say($"  1 {tag}: the game's lift fact: {l.Text}");
        }

        static IEnumerator Run61()
        {
            string baseDir = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-4/seed{seed}/{tag61}/")); dir55 = baseDir; Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0; notDone55.Clear(); fails22 = 0; stuck30 = 0; walked30 = 0f;
            Application.logMessageReceived -= Log61; Application.logMessageReceived += Log61;
            EditorApplication.update -= Hold61; EditorApplication.update += Hold61; hold61 = false;
            Say($"=== OFFICE-RETEST-4 seed {seed}, {tag61}, game 55bfdd8e6: scripted input events, NOT a hand play; the director's start line; input {mode61}{(full61 ? "; then the full part" : "")} ===");
            yield return First61("first_start", mode61 == "wmouse");
            if (!full61) { Say($"RESULT cw61 seed {seed} {tag61}: first start done"); Done(0); yield break; }

            yield return Settle55(120f); yield return Up6();
            { float t = Time.time; while ((CrashWatchPatrol.I == null || (!CrashWatchPatrol.I.RifleLies && !CrashWatchPatrol.I.HasRifle)) && Time.time - t < 30f) yield return null; }
            var r = CrashWatchRig.I; var pl = T.Player.transform; var cam = T.Camera; var pat = CrashWatchPatrol.I; GateInput.Begin(); yield return GateInput.Click(); yield return Seconds(0.3f);
            Say($"  start: hour switch {CrashWatchRig.DayStartHour}, rifle forced in hand {CrashWatchPatrol.ProbeRifleInHand}; {State55()}; {Pos61()}, {Flat(pl.position - r.SpawnAt).magnitude:0.0} m from the wake spot");

            // ===== 4. THE RIFLE from the wake spot: turn to it, then toward it with a still about every 3 m (warmth and health HELD) =====
            hold61 = true; Say("  FORCED from here to the death part: his warmth and health held at 100 every frame (nothing else)");
            if (pat && pat.RifleLies)
            {
                var ra = pat.RifleAt; var look = ra + Vector3.up * 0.5f; float tSince = CrashWatchRestart.FirstHeldS >= 0f ? Time.realtimeSinceStartup : 0f;
                yield return GateInput.LookAt(cam, look, 1.0f, 200); yield return Seconds(0.4f);
                var c = cam.Cam; var fwd = c.transform.forward; float off = Vector3.Angle(fwd, look - c.transform.position);
                Say($"  4: from the wake spot {Pos61()}, {Flat(ra - pl.position).magnitude:0.0} m from the rifle at ({ra.x:0.0}, {ra.z:0.0}): the view is {off:0.0} deg off the rifle; {Name61(c)}; the game's beam line: '{lastBeam61}'; the mended beam line: {Beam59()}");
                yield return Snap55("rifle_from_wake", $"4: from the wake spot, turned to the rifle ({Flat(ra - pl.position).magnitude:0.0} m, view {off:0.0} deg off it); window {Screen.width}x{Screen.height}");
                var way = r.WayOnFoot(pl.position, ra); if (way == null || way.Count < 2) way = new List<Vector3> { pl.position, ra };
                var marks = new List<Vector3>(); float acc = 0f, next = 3f; for (int k = 1; k < way.Count; k++) { float d = Flat(way[k] - way[k - 1]).magnitude; while (acc + d >= next) { marks.Add(Vector3.Lerp(way[k - 1], way[k], (next - acc) / Mathf.Max(0.01f, d))); next += 3f; } acc += d; }
                Say($"  4: the way to the rifle: {acc:0.0} m, a still every 3 m ({marks.Count} places)");
                foreach (var m in marks)
                {
                    if (Flat(m - ra).magnitude < 1.5f) break;
                    yield return GoF55(m, 0.6f, 30f); Release55(); yield return Seconds(0.3f); yield return GateInput.LookAt(cam, look, 1.0f, 200); yield return Seconds(0.3f);
                    float dist = Flat(ra - pl.position).magnitude;
                    Say($"  4: {dist:0.0} m from the rifle: {Name61(cam.Cam)}; the mended beam line: {Beam59()}");
                    yield return Snap55($"rifle_{dist:00.0}m", $"4: {dist:0.0} m from the rifle, looking at it; window {Screen.width}x{Screen.height}; {Name61(cam.Cam)}");
                }
            }
            else Say($"  4: the rifle does not lie: has it {(pat ? pat.HasRifle : false)}");

            // ===== 5. the trunk and Q, seed 1 (HELD); a stick in his hands on every seed =====
            if (seed == 1) yield return Trunk61();
            yield return Stick61();

            // ===== 2. a death: the hold let go, he walks away from the fires and stands =====
            hold61 = false; Say($"  the hold is let go from here: {State55()}");
            var away = r.SpawnAt + (r.SpawnAt - r.HullFireAt).normalized * 40f; yield return GoF55(away, 2f, 60f); Release55();
            int deaths0 = cb30 ? cb30.Deaths : 0; float tw = Time.time; bool armed = false;
            while (!Dead30 && Time.time - tw < 900f) { if (!armed && cb30 && (cb30.Health < 30f || cb30.Warmth <= 0.1f && cb30.Health < 60f)) { armed = true; Grab61("death.arm"); Say($"  2: the outside pictures armed: {State55()}"); } yield return null; }
            if (!Dead30) { notDone55.Add("2: he did not die in 15 min"); }
            else
            {
                if (!armed) Grab61("death.arm");
                Say($"  2: he died: '{CrashWatchDeath.Line}'; {State55()}");
                int n0 = CrashWatchRestart.Count; float tD = Time.realtimeSinceStartup;
                while (CrashWatchRestart.Count == n0 && Time.realtimeSinceStartup - tD < 120f) yield return null;
                while (CrashWatchRestart.Busy && Time.realtimeSinceStartup - tD < 150f) yield return null;
                Say($"  2: the restart after the death: took {CrashWatchRestart.LastTookS:0.0} s to load, the black held {CrashWatchRestart.LastHeldS:0.0} s more (ready {CrashWatchRestart.LastHeldOk}); {Time.realtimeSinceStartup - tD:0.0} real s from the death");
                yield return Seconds(4f);
            }
            // ===== 2. Alt+R, alive =====
            yield return Settle55(60f); pl = T.Player.transform; cam = T.Camera; GateInput.Begin(); yield return Seconds(2f);
            { Grab61("altr.arm"); yield return Seconds(1.0f); int n1 = CrashWatchRestart.Count; float tA = Time.realtimeSinceStartup;
              GateInput.Hold(Key.LeftAlt, true); yield return null; yield return GateInput.Tap(Key.R); GateInput.Hold(Key.LeftAlt, false);
              while (CrashWatchRestart.Count == n1 && Time.realtimeSinceStartup - tA < 60f) yield return null;
              while (CrashWatchRestart.Busy && Time.realtimeSinceStartup - tA < 90f) yield return null;
              Say($"  2: Alt+R: {(CrashWatchRestart.Count > n1 ? "a restart" : "NO restart")}; took {CrashWatchRestart.LastTookS:0.0} s to load, the black held {CrashWatchRestart.LastHeldS:0.0} s more (ready {CrashWatchRestart.LastHeldOk}); why '{CrashWatchRestart.LastWhy}'"); yield return Seconds(4f); }

            // ===== 1. one more Play in the same editor (no domain reload in this project: the statics live on; NewPlay sets firstDone back) =====
            Release55(); GateInput.End(); Say($"  1: Play is stopped and started again in the same editor by the menu 'GE/CrashWatch/Play the Watcher walk (this Play only)' (Enter Play Mode options: no domain reload)");
            replay61 = true; play61 = 2; EditorApplication.isPlaying = false;
            while (replay61 || !EditorApplication.isPlaying) yield return null;   // runs out the old Play's frames; Step puts Play on again (Replay61)
            yield return First61("second_play", false);
            foreach (var n in notDone55.Distinct()) Say($"  NOT DONE: {n}");
            Say($"RESULT cw61 seed {seed} {tag61}: done; {shots55} stills; {notDone55.Distinct().Count()} parts not done");
            Done(0);
        }
        // called by Step: when Play went off for the second Play, put it on again
        static bool Replay61()
        {
            if (!replay61 || EditorApplication.isPlaying) return false;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return true;
            replay61 = false; Grab61("second.arm"); EditorApplication.ExecuteMenuItem("GE/CrashWatch/Play the Watcher walk (this Play only)"); return true;   // the director's own way into Play (it sets PlayOn)
        }

        static string lastBeam61 = "";
        static void Log61(string m, string st, LogType t) { if (m.StartsWith("CWPROBE")) return; if (m.Contains("beam") && m.Contains("seen")) lastBeam61 = m.Length > 240 ? m.Substring(0, 240) : m; }
        // where the rifle's name and beam are on the screen, from the camera (a reading; the stills are the proof)
        static string Name61(Camera c)
        {
            if (!c) return "no camera";
            string One(string n)
            {
                var g = GameObject.Find(n); if (!g) return $"'{n}' NOT FOUND";
                var rd = g.GetComponent<Renderer>(); var b = rd ? rd.bounds : new Bounds(g.transform.position, Vector3.zero);
                var a = c.WorldToScreenPoint(b.min); var z = c.WorldToScreenPoint(b.max); var ctr = c.WorldToScreenPoint(b.center);
                bool inView = ctr.z > 0 && ctr.x >= 0 && ctr.x <= c.pixelWidth && ctr.y >= 0 && ctr.y <= c.pixelHeight;
                return $"'{n}' {(g.activeInHierarchy && (!rd || rd.enabled) ? "shown" : "NOT shown")}, {(inView ? "its middle in view" : "its middle NOT in view")}, about {Mathf.Abs(z.x - a.x):0} x {Mathf.Abs(z.y - a.y):0} px on a {c.pixelWidth}x{c.pixelHeight} view";
            }
            var tm = GameObject.Find("drop name (stand-in)"); var txt = tm ? tm.GetComponent<TextMesh>() : null;
            return $"{One("drop name (stand-in)")} (text '{(txt ? txt.text : "?")}'); {One("drop beam (stand-in)")}";
        }

        // 5: the axe, the nearest tree, the trunk by its end; F and Q (seed 1; warmth and health held)
        static IEnumerator Trunk61()
        {
            var r = CrashWatchRig.I; var pl = T.Player.transform; var cam = T.Camera; var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); var W0 = W;
            if (!r.AxeTaken)
            {
                yield return Way55(r.AxeAt, 1.0f, 120f);
                for (int k = 0; k < 3 && !r.AxeTaken; k++) { yield return GoF55(r.AxeAt + Quaternion.Euler(0f, k * 120f, 0f) * Vector3.forward, 0.4f, 20f); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return GateInput.Tap(Key.F); yield return Seconds(0.5f); }
            }
            int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
            if (axeSlot < 0) { notDone55.Add("5: the axe not on his bar: the trunk not tried"); yield break; }
            var cands = AllTrees56(out _).Where(t => t.Go && !t.Falling && AxeOf56(t) != null).OrderBy(t => (t.Name ?? "").Contains("dead") ? 1 : 0).ThenBy(t => Flat(t.At - pl.position).magnitude).Take(3).ToList();
            if (cands.Count == 0) { notDone55.Add("5: no standing tree in an axe list"); yield break; }
            WoodAxe.Standing tree = null; WoodAxe axe = null; var before = new HashSet<WoodPiece>(W0.W.Pieces);
            foreach (var cand in cands)
            {
                tree = cand; axe = AxeOf56(tree); Say($"  5: the tree: ({tree.At.x:0.0}, {tree.At.z:0.0}), {Flat(tree.At - pl.position).magnitude:0} m, '{tree.Name}'");
                yield return Way55(tree.At + Flat(pl.position - tree.At).normalized * 1.5f, 1.0f, 240f);
                foreach (float h in new[] { 0.5f, 0.9f, 0.3f })
                {
                    if (!axe.Trees.Contains(tree) || tree.Falling) break;
                    yield return GoF55(tree.At, 1.1f, 30f); Say($"  5: he stands {Flat(tree.At - pl.position).magnitude:0.00} m from the tree (the axe reaches 1.5 m, WoodAxe treeReach)");
                    if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                    var notch = tree.At + Vector3.up * h; yield return GateInput.LookAt(cam, notch, 1.2f, 200);
                    { var c = cam.Cam; var ray = new Ray(c.transform.position, c.transform.forward); Say($"  5: aiming at {h:0.0} m up the trunk: the ray from his view hits {(Physics.Raycast(ray, out var hit, 4f, ~0, QueryTriggerInteraction.Ignore) ? $"'{hit.collider.name}' at {hit.distance:0.00} m" : "nothing within 4 m")}"); }
                    GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                    while (axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 60f) { Aim30(cam, notch, 1.5f); if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; yield return null; }
                    GateInput.Mouse(false); yield return Seconds(0.3f);
                    Say($"  5: {axe.SwingsFell - swHere} swings counted at {h:0.0} m; felled {!axe.Trees.Contains(tree)}; the line '{W0.LastSay}'");
                }
                if (!axe.Trees.Contains(tree) || tree.Falling) break;
            }
            { float t = Time.time; while (tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.8f);
            var log = W0.W.Pieces.Where(p => !before.Contains(p) && p.Kind == "log").OrderByDescending(p => p.Len).FirstOrDefault();
            Say($"  5: felled {!axe.Trees.Contains(tree)}; the trunk {(log != null ? $"'{log.Name}' {log.Len:0.0} m" : "NONE")}");
            if (log == null) { notDone55.Add("5: no trunk"); yield break; }
            if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
            yield return TakeEnd58(log, pl, cam, inv);
            Say($"  5: the trunk taken by its end: dragged {(W0.Dragged != null ? W0.Dragged.Name : "none")}; the line '{W0.LastSay}'");
            yield return Snap55("trunk_taken", $"5: the trunk taken: '{W0.LastSay}'");
            if (W0.Dragged == null) yield break;
            yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
            Say($"  5: F with the trunk: dragged {(W0.Dragged != null ? W0.Dragged.Name : "none")}; the line '{W0.LastSay}'; the inventory's line '{(inv ? inv.LastSay : "")}'");
            yield return Snap55("trunk_after_F", $"5: after F with the trunk: dragged {(W0.Dragged != null ? W0.Dragged.Name : "none")}");
            yield return GateInput.Tap(Key.Q); yield return Seconds(0.6f);
            Say($"  5: Q with the trunk: dragged {(W0.Dragged != null ? W0.Dragged.Name : "none")}; the line '{W0.LastSay}'");
            yield return Snap55("trunk_after_Q", $"5: after Q: dragged {(W0.Dragged != null ? W0.Dragged.Name : "none")}");
            // a light piece in his hands (a branch or the lightest piece near): F to take it, then what the lines say
            var light = W0.W.Pieces.Where(p => p != log && p.Kind != "round" && Flat(p.Mid - pl.position).magnitude < 12f).OrderBy(p => p.Kg).FirstOrDefault();
            if (light == null) { notDone55.Add("5: no light piece near the felled tree"); yield break; }
            Say($"  5: the light piece: '{light.Name}', kind {light.Kind}, {light.Kg:0.0} kg, {light.Len:0.0} m, {Flat(light.Mid - pl.position).magnitude:0.0} m away");
            yield return GoF55(light.Mid, 0.9f, 20f); Release55(); yield return GateInput.LookAt(cam, light.Mid, 1.5f, 200);
            yield return GateInput.Tap(Key.F); yield return Seconds(0.8f);
            Say($"  5: F at the light piece: in his hands {(W0.Hands.Count > 0 ? string.Join(", ", W0.Hands.Select(h => h.Name)) : "nothing")}; dragged {(W0.Dragged != null ? W0.Dragged.Name : "none")}; the line '{W0.LastSay}'");
            yield return Snap55("light_in_hands", $"5: a light piece in his hands: '{W0.LastSay}'");
            yield return Seconds(2.5f);
            Say($"  5: 2.5 s later, the line on screen now '{W0.SayNow}'");
            yield return Snap55("light_in_hands_later", $"5: 2.5 s later: '{W0.SayNow}'");
            yield return GateInput.Tap(Key.Q); yield return Seconds(0.6f);
            Say($"  5: Q with the light piece: in his hands {(W0.Hands.Count > 0 ? string.Join(", ", W0.Hands.Select(h => h.Name)) : "nothing")}; the line '{W0.LastSay}'");
        }
        // 5: a stick from the bar in his hands: what the lines say
        static IEnumerator Stick61()
        {
            var inv = Object.FindAnyObjectByType<LoopInventory>(); var W0 = W; if (!inv || inv.Inv == null) yield break;
            int slot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) { var id = inv.Inv.Slots[i].Id ?? ""; if (id.Contains("stick") || id.Contains("log") || id.Contains("kindling")) { slot = i; break; } }
            if (slot < 0) { Say($"  5: no stick, log or kindling on his bar: [{string.Join(", ", Enumerable.Range(0, inv.Inv.BarSlots).Select(i => inv.Inv.Slots[i].Id))}]"); yield break; }
            yield return GateInput.Tap(GateInput.Digit(slot)); yield return Seconds(0.8f);
            Say($"  5: bar place {slot + 1} ('{inv.Inv.Slots[slot].Id}') pressed: the line '{W0.LastSay}'; in his hands now {(W0.Hands.Count > 0 ? string.Join(", ", W0.Hands.Select(h => h.Name)) : "nothing")}");
            yield return Snap55("stick_in_hand", $"5: '{inv.Inv.Slots[slot].Id}' from the bar: '{W0.LastSay}'");
            yield return GateInput.Tap(GateInput.Digit(slot)); yield return Seconds(0.4f);
        }
    }
    // the frame rate of any Play while CW61_FPS is set: frames per real second, from outside the gate (the gate is not changed)
    [InitializeOnLoad]
    static class Fps61
    {
        static float t0 = -1f; static int n; static string file;
        static Fps61()
        {
            if (System.Environment.GetEnvironmentVariable("CW61_FPS") != "1") return;
            file = $"D:/Game Dev/Grand Engine Master/office-runs/aside/fps61_{System.Environment.GetEnvironmentVariable("CW61_TAG") ?? "run"}.txt";
            Application.onBeforeRender -= Count; Application.onBeforeRender += Count;
        }
        static void Count()
        {
            if (!EditorApplication.isPlaying) return; float t = Time.realtimeSinceStartup;
            if (t0 < 0f) { t0 = t; n = 0; return; }
            n++; if (t - t0 >= 1f) { try { File.AppendAllText(file, $"{System.DateTime.Now:HH:mm:ss},{n / (t - t0):0.0}\n"); } catch { } t0 = t; n = 0; }
        }
    }
}
