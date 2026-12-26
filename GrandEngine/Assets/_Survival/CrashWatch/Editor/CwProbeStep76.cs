using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GE.Survival.Loop;
using GE.Survival.FireScene;
using GE.Survival.Move;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // OFFICE-RETEST-5, step 1's first block (the Lead, 12-26). Office tests, not gates. Bugs only. Seconds are game seconds (Time.time).
    // CW63_MODE "axe":
    //   A  the axe from its bundle (placed beside it, FORCED; F takes it; its digit selects it)
    //   B  far wood under the crosshair, no machine in the arc: LMB held 1.5 s. Logged: the crosshair's ray (what, how far), the arc, Swings, Strikes, AxeTooFarHolds, Status, sounds
    //   C  a machine in the arc (placed 1.8 m from it, facing it, FORCED): LMB held 1.5 s, standing. The same log, and the machines' health, AxeMachineHits, Kills
    //   D  the same strike while diving: W held, Left Ctrl, then LMB 0.10 / 0.25 / 0.40 s after the dive state is seen
    // CW63_MODE "nohull": CrashWatchRig.ProbeNoHullSpot = true before Play (Coder 3's switch, by reflection: it is not in 3c907c0f7), false after.
    //   Does he wake, can he move and look, is the rifle in his hands, does anything of the hull night stay on (prompt, camera, sound).
    // Warmth and health held at 100 (FORCED) outside the first start. New sounds = AudioSources that start playing, read every frame.
    public static partial class CwProbe
    {
        static readonly List<string> heard76 = new List<string>(); static readonly HashSet<AudioSource> playing76 = new HashSet<AudioSource>(); static bool ear76;
        static void Ear76()
        {
            if (!EditorApplication.isPlaying || !ear76) return;
            foreach (var s in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            {
                if (!s) continue; bool on = s.isPlaying;
                if (on && playing76.Add(s)) heard76.Add($"{Time.time:0.000} '{(s.clip ? s.clip.name : "-")}' on '{s.gameObject.name}'{(s.loop ? " (loop)" : "")}");
                else if (!on) playing76.Remove(s);
            }
        }
        static readonly List<string> logs76 = new List<string>(); static bool keep76;
        static void Log76(string m, string st, LogType t) { if (keep76 && !m.StartsWith("CWPROBE")) logs76.Add($"{Time.time:0.000} [{t}] {(m.Length > 220 ? m.Substring(0, 220) : m)}"); }

        // the dig rig is in an assembly this editor folder does not reference: read it by reflection
        static object Dig76 => O ? O.GetType().GetProperty("Dig")?.GetValue(O) : null;
        static Vector3 Me76 => T && T.Player ? T.Player.transform.position : Vector3.zero;
        static object DigV76(string n) { var d = Dig76; if (d == null) return null; var t = d.GetType(); const BindingFlags B = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            var f = t.GetField(n, B); if (f != null) return f.GetValue(d); var pr = t.GetProperty(n, B); return pr != null ? pr.GetValue(d) : null; }
        static int DigI76(string n) => DigV76(n) is int i ? i : -1;
        static string Dig76s() { var p = CrashWatchPatrol.I; return Dig76 != null ? $"Swings {DigI76("Swings")}, Strikes {DigI76("Strikes")}, AxeTooFarHolds {DigI76("AxeTooFarHolds")}, Status '{DigV76("Status")}', AxeMachineHits {(p ? p.AxeMachineHits : -1)}, ExtraStrikes {LoopCraft.ExtraStrikes}" : "no dig rig"; }
        static string Swarm76() { var sw = CrashWatchPatrol.I ? CrashWatchPatrol.I.Swarm : null; if (!sw) return "no swarm"; float hp = 0f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) hp += sw.Hp[k]; return $"machines alive {sw.Alive}, their health summed {hp:0.0}, Kills {sw.Kills}, Flinches {sw.Flinches}"; }
        static string Act76() { var a = MoveAct.I; return a ? $"MoveAct {a.Now}, Busy {MoveAct.Busy}, Dives {a.Dives}" : "no MoveAct"; }
        static string Hands76() { var pt = CrashWatchPatrol.I; var inv = Object.FindAnyObjectByType<LoopInventory>(); int s = inv && inv.Inv != null ? inv.Inv.Selected : -1;
            string sel = inv && inv.Inv != null && s >= 0 && s < inv.Inv.Size ? inv.Inv.Slots[s].Id : "-";
            return pt ? $"the selected slot {s} '{sel}', HasRifle {pt.HasRifle}, RifleLies {pt.RifleLies}, gun on {(pt.Gun && pt.Gun.enabled)}, frame {(pt.Gun ? pt.Gun.FrameNow.ToString() : "-")}, rifle drawn {pt.BodyRifleDrawn()}" : "no patrol"; }
        static string Cross76()
        {
            var c = Camera.main; if (!c) return "no camera";
            var ray = c.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (!Physics.Raycast(ray, out var h, 60f, ~0, QueryTriggerInteraction.Ignore)) return "the crosshair's ray hits nothing within 60 m";
            var me = Me76; float flat = new Vector2(h.point.x - me.x, h.point.z - me.z).magnitude;
            var ax = Object.FindAnyObjectByType<WoodAxe>(); bool tree = ax && ax.Trees.Any(t => t.Go && h.transform == t.Go);
            return $"the crosshair's ray hits '{h.collider.name}' (on '{h.transform.name}'{(tree ? ", a standing tree" : "")}) {h.distance:0.00} m from the camera, {flat:0.00} m flat from him";
        }
        static string Arc76()
        {
            var pt = CrashWatchPatrol.I; var c = Camera.main; if (!pt || !pt.Gun || !c) return "the arc: -";
            var me = Me76; var f = Vector3.ProjectOnPlane(c.transform.forward, Vector3.up).normalized; var l = new List<string>();
            foreach (var d in pt.Gun.TargetsNear(me + Vector3.up * 0.8f, pt.Gun.axeReachM + 3f))
            { var to = d.Flat - new Vector3(me.x, 0f, me.z); float m = to.magnitude, a = Vector3.Angle(f, to); l.Add($"'{d.C.name}' {m:0.00} m, {a:0} deg off {(m <= pt.Gun.axeReachM && a <= pt.Gun.axeConeDeg * 0.5f ? "(IN the arc)" : "(outside)")}"); }
            return $"the arc (reach {pt.Gun.axeReachM} m, cone {pt.Gun.axeConeDeg} deg): {(l.Count == 0 ? "no machine within reach + 3 m" : string.Join("; ", l))}";
        }
        // a key down or up on the test's own keyboard (In64: shown read by the game in the mouse runs)
        static void K76(Key k, bool down) { if (down) In64.Down.Add(k); else In64.Down.Remove(k); }
        // the crosshair onto a point by mouse moves only: yaw by FollowCamera's own rule (Yaw += dx * sens); the elevation's sign learnt from its first move
        static string aimNote76 = "";
        static int ArcN76()
        {
            var pt = CrashWatchPatrol.I; var c = Camera.main; if (!pt || !pt.Gun || !c) return 0; var me = Me76; var f = Vector3.ProjectOnPlane(c.transform.forward, Vector3.up).normalized; int n = 0;
            foreach (var d in pt.Gun.TargetsNear(me + Vector3.up * 0.8f, pt.Gun.axeReachM + 1f)) { var to = d.Flat - new Vector3(me.x, 0f, me.z); if (to.magnitude <= pt.Gun.axeReachM && Vector3.Angle(f, to) <= pt.Gun.axeConeDeg * 0.5f) n++; }
            return n;
        }
        // the frame of the press (the Lead 12-26, case 2): what the crosshair's ray hits and how far, the machines' distance and angle, and the game's two rules
        static string pressNote76 = ""; static bool pressTree76, pressTooFar76; static float pressTreeFlat76 = -1f;
        static void Press76()
        {
            pressTree76 = false; pressTreeFlat76 = -1f; var c = Camera.main; var ax = Object.FindAnyObjectByType<WoodAxe>();
            if (c && Physics.Raycast(c.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out var h, 30f, ~0, QueryTriggerInteraction.Ignore) && ax)
                foreach (var t in ax.Trees) if (t != null && !t.Falling && t.Go && h.transform == t.Go) { pressTree76 = true; var me = Me76; pressTreeFlat76 = new Vector2(t.At.x - me.x, t.At.z - me.z).magnitude; }
            pressTooFar76 = ax && ax.WoodTooFar(); bool? other = (DigV76("AxeOtherTarget") as System.Func<bool>)?.Invoke();
            pressNote76 = $"{Cross76()}; {(pressTree76 ? $"a standing tree under the crosshair, its trunk {pressTreeFlat76:0.00} m flat" : "NO standing tree under the crosshair (within 30 m)")}; {Arc76()}; the game's WoodTooFar() {pressTooFar76}; the dig rig's AxeOtherTarget() {(other.HasValue ? other.Value.ToString() : "not set")}; {Hands76()}";
        }
        // the Lead 12-26: the camp fire burns him when a walk from the restart spot goes into it; every cw63 run logs each spell in a flame or on embers
        static bool burnWas76; static float burnT76, burnLost76;
        static void Burn76()
        {
            var cold = Object.FindAnyObjectByType<ColdBody>(); var nh = cold ? cold.GetComponent<NightHealth>() : null; if (!nh) { burnWas76 = false; return; }
            bool on = nh.InFire || nh.OnEmbers || nh.BurnPerS > 0f;
            if (on && !burnWas76) { burnT76 = Time.time; burnLost76 = 0f; Say($"  BURN: he stands in the fire from game {Time.time:0.000} at {Me76}: in a flame {nh.InFire}, on embers {nh.OnEmbers}, {nh.UnderKw:0.0} kW near the feet, burn {nh.BurnPerS:0.00}/s{(hold63 ? " (health held at 100: FORCED)" : "")}"); }
            if (on) burnLost76 += nh.BurnPerS * Time.deltaTime;
            if (!on && burnWas76) Say($"  BURN: out of the fire at game {Time.time:0.000} after {Time.time - burnT76:0.00} s, at {Me76}; the burn would take {burnLost76:0.0} health");
            burnWas76 = on;
        }
        static int arcAtPress76, tries76; static float firstSwing76 = -1f; static int maxArc76;
        public static bool only2_76, picked76, dive76;
        static IEnumerator Aim76(Vector3 at, bool yawOnly = false)
        {
            var fc = T ? T.Camera : null; aimNote76 = "no camera"; if (!fc) yield break; float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens); float k = 0f; float ey = 0f, ee = 0f;
            for (int i = 0; i < 300; i++)
            {
                var c = Camera.main; if (!c) yield break; var d = at - c.transform.position;
                ey = Mathf.DeltaAngle(Mathf.Atan2(c.transform.forward.x, c.transform.forward.z) * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
                float el = Mathf.Asin(Mathf.Clamp(c.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg; ee = Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg - el;
                if (Mathf.Abs(ey) < 0.3f && (yawOnly || Mathf.Abs(ee) < 0.5f)) break; if (yawOnly) k = 1f;
                float dy = 0f;
                if (k == 0f) dy = 2f / sens; // the probe move: learn which way the view tilts
                else dy = yawOnly ? 0f : Mathf.Clamp(ee * 0.6f, -5f, 5f) / k;
                In64.Delta = new Vector2(Mathf.Clamp(ey * 0.6f, -8f, 8f) / sens, dy);
                yield return null; In64.Delta = Vector2.zero; yield return null; yield return null;
                if (k == 0f) { var c2 = Camera.main; if (!c2) yield break; float el2 = Mathf.Asin(Mathf.Clamp(c2.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg; float per = (el2 - el) / dy; k = Mathf.Abs(per) > 1e-5f ? per : 0f; if (k == 0f) { aimNote76 = "the view's tilt did not move with the mouse"; break; } }
            }
            In64.Delta = Vector2.zero; aimNote76 = $"left off by {ey:0.0} deg across and {ee:0.0} deg up/down{(yawOnly ? " (across only: with the axe in hand the game holds the view's pitch at its PitchCap " + fc.PitchCap.ToString("0.0") + ", the pitch now " + fc.Pitch.ToString("0.0") + ")" : "")}";
        }
        static IEnumerator Place76(Vector3 at, float yaw, float settle = 1.5f)
        {
            var o = O; if (!o) yield break; float y = o.Valley.Ground.SurfaceHeight(at.x, at.z);
            o.Move.Place(new Vector3(at.x, y, at.z), yaw); o.Valley.Camera.ResetView(yaw); yield return Seconds(settle * 0.67f);
            o.Move.Place(new Vector3(at.x, y, at.z), yaw); yield return Seconds(settle * 0.33f);
        }
        static IEnumerator Swing76(string name, float diveAfter)
        {
            heard76.Clear(); logs76.Clear(); keep76 = true; ear76 = true;
            string before = $"{Dig76s()}; {Swarm76()}; {Act76()}";
            Say($"  {name}: BEFORE: {Cross76()}; {Arc76()}; {Hands76()}; {before}");
            bool dived = false; string atDive = "";
            if (diveAfter >= 0f)
            {
                dived = true; K76(Key.W, true); for (int i = 0; i < 3; i++) yield return null; K76(Key.LeftCtrl, true); float d0 = Time.time; for (int i = 0; i < 3; i++) yield return null; K76(Key.LeftCtrl, false);
                while (MoveAct.I && MoveAct.I.Now != MoveAct.Act.Dive && Time.time - d0 < 0.5f) yield return null;
                float seen = Time.time - d0; while (Time.time - d0 < seen + diveAfter) yield return null;
                atDive = $"W held, then Left Ctrl: the dive seen {(MoveAct.I && MoveAct.I.Now == MoveAct.Act.Dive || MoveAct.I && MoveAct.I.Now == MoveAct.Act.Prone ? "" : "NOT ")}going; {seen:0.000} s from Ctrl to the dive state; LMB pressed {Time.time - d0:0.000} s after Ctrl; {Act76()}; {Arc76()}";
            }
            arcAtPress76 = ArcN76(); Press76(); firstSwing76 = -1f; maxArc76 = arcAtPress76; float t0 = Time.time; In64.Buttons = 1;
            var rows = new List<string>(); int sw0 = DigI76("Swings"), st0 = DigI76("Strikes"), mh0 = CrashWatchPatrol.I ? CrashWatchPatrol.I.AxeMachineHits : 0;
            while (Time.time - t0 < 1.5f)
            {
                yield return null; maxArc76 = Mathf.Max(maxArc76, ArcN76());
                int sw = DigI76("Swings"), st = DigI76("Strikes"); var pt = CrashWatchPatrol.I; int mh = pt ? pt.AxeMachineHits : 0;
                if (sw != sw0 || st != st0 || mh != mh0)
                { if (sw != sw0 && firstSwing76 < 0f) firstSwing76 = Time.time - t0;
                  string at = sw != sw0 ? $"; IN THIS FRAME: {Cross76()}; {Arc76()}; WoodTooFar() {(Object.FindAnyObjectByType<WoodAxe>()?.WoodTooFar() ?? false)}" : "";
                  rows.Add($"{Time.time - t0:0.000} s: Swings {sw0} -> {sw}, Strikes {st0} -> {st}, AxeMachineHits {mh0} -> {mh}; {Act76()}{at}"); sw0 = sw; st0 = st; mh0 = mh; }
            }
            In64.Buttons = 0; K76(Key.W, false); K76(Key.LeftCtrl, false);
            yield return Seconds(1.5f); keep76 = false; ear76 = false;
            Say($"  {name}: IN THE FRAME OF THE PRESS: {pressNote76}");
            if (dived) Say($"  {name}: THE DIVE: {atDive}");
            Say($"  {name}: machines IN the arc at the press: {arcAtPress76}{(arcAtPress76 == 0 && !name.StartsWith("B") ? " (NOT VALID as a strike on a machine)" : "")}");
            Say($"  {name}: WHILE LMB WAS HELD (game s from the press): {(rows.Count == 0 ? "no swing and no strike counted" : string.Join(" / ", rows))}");
            Say($"  {name}: AFTER (1.5 s after the release): {Dig76s()}; {Swarm76()}; {Act76()}");
            Say($"  {name}: sounds that started ({heard76.Count}): {(heard76.Count == 0 ? "none" : string.Join(" / ", heard76.Take(20)))}");
            Say($"  {name}: the game's log lines ({logs76.Count}): {(logs76.Count == 0 ? "none" : string.Join(" / ", logs76.Take(20)))}");
        }
        // the nearest living machine of the swarm (its own position array)
        static Vector3? Machine76()
        {
            var sw = CrashWatchPatrol.I ? CrashWatchPatrol.I.Swarm : null; if (!sw) return null; var me = Me76; Vector3? best = null; float bd = 1e9f;
            for (int k = 0; k < sw.Count; k++) { if (!sw.IsAlive(k)) continue; float m = new Vector2(sw.Pos[k].x - me.x, sw.Pos[k].z - me.z).magnitude; if (m < bd) { bd = m; best = sw.Pos[k]; } }
            return best;
        }
        static IEnumerator C2_76(string st)
        {
                { int valid = 0; var m0 = Machine76(); var axe0 = Object.FindAnyObjectByType<WoodAxe>(); WoodAxe.Standing t0 = null; float d0 = 1e9f;
              if (m0 != null && axe0) foreach (var t in axe0.Trees) { if (t == null || !t.Go || t.Falling) continue; float d = new Vector2(t.At.x - m0.Value.x, t.At.z - m0.Value.z).magnitude; if (d < d0) { d0 = d; t0 = t; } }
              if (t0 == null) Say($"  C2 ({st}): no machine or no standing tree: not run");
              else
              {
                var toM = new Vector3(m0.Value.x - t0.At.x, 0f, m0.Value.z - t0.At.z).normalized; var at0 = t0.At - toM * 5f; float yaw0 = Mathf.Atan2(toM.x, toM.z) * Mathf.Rad2Deg;
                Say($"  C2 ({st}): the standing tree nearest the machine at ({t0.At.x:0.0}, {t0.At.z:0.0}), {d0:0.0} m from it; FORCED: he is placed 5 m from that tree on its far side from the machine, facing the tree");
                yield return Place76(at0, yaw0); float w1 = Time.time; int a = 0;
                int miss76 = 0;
                while (valid < 3 && Time.time - w1 < 360f && a < 12)
                {
                  if (Machine76() == null) { Say($"  C2 ({st}): NO LIVING MACHINE left: stopped"); break; }
                  yield return Aim76(new Vector3(t0.At.x, Me76.y + 1.8f, t0.At.z), true);
                  float w2 = Time.time; bool ready = false;
                  while (Time.time - w2 < 30f) { if (ArcN76() > 0) { Press76(); if (pressTree76 && pressTooFar76) { ready = true; break; } } yield return null; }
                  if (!ready) { Say($"  C2 ({st}): 30 game s with no frame where a machine was in the arc AND the ray ended on far wood (the last check: {pressNote76}); {Swarm76()}; aiming again");
                    if (++miss76 % 2 == 0) { var m1 = Machine76(); WoodAxe.Standing t1 = null; float d1 = 1e9f; if (m1 != null) foreach (var t in axe0.Trees) { if (t == null || !t.Go || t.Falling) continue; float d = new Vector2(t.At.x - m1.Value.x, t.At.z - m1.Value.z).magnitude; if (d < d1) { d1 = d; t1 = t; } }
                      if (t1 != null) { t0 = t1; var toM1 = new Vector3(m1.Value.x - t0.At.x, 0f, m1.Value.z - t0.At.z).normalized; Say($"  C2 ({st}): FORCED: placed again, 5 m from the standing tree nearest the machine now, at ({t0.At.x:0.0}, {t0.At.z:0.0}), {d1:0.0} m from it"); yield return Place76(t0.At - toM1 * 5f, Mathf.Atan2(toM1.x, toM1.z) * Mathf.Rad2Deg); } }
                    continue; }
                  a++; yield return Swing76($"C2 ({st}) try {a}, a machine in the arc and far wood under the crosshair", -1f);
                  bool ok = pressTree76 && pressTooFar76 && arcAtPress76 > 0;
                  Say($"  C2 ({st}) try {a}: THE SWING ON THE PRESS: {(firstSwing76 >= 0f && firstSwing76 <= 0.5f ? $"YES, the swing began {firstSwing76:0.000} s after the press" : firstSwing76 > 0.5f ? $"NO: refused in the first 0.5 s; a swing began only {firstSwing76:0.000} s into the hold (that frame is logged)" : "NO: no swing in the whole 1.5 s hold")}");
                  Say($"  C2 ({st}) try {a}: {(ok ? $"VALID as case 2 (valid try {valid + 1} of 3)" : $"NOT VALID as case 2: {(arcAtPress76 == 0 ? "no machine in the arc at the press; " : "")}{(!pressTree76 ? "the crosshair's ray did not end on a standing tree at the press (it hit the machine, the snow or nothing); " : "")}{(pressTree76 && !pressTooFar76 ? "the wood was not too far by the game's rule; " : "")}")}");
                  if (ok) { valid++; yield return Snap55($"C2_{st.Split(' ')[1]}_{valid}", $"C2 ({st}) valid try {valid}: {pressNote76}"); }
                  yield return Seconds(1f);
                }
              }
              Say($"  C2 ({st}): {valid} valid tries of 3");
            }
        }
        // B: far wood, no machine near
        static IEnumerator B76()
        {
                var axe = Object.FindAnyObjectByType<WoodAxe>(); var me = Me76; WoodAxe.Standing far = null; float fd = 1e9f;
            if (axe) foreach (var t in axe.Trees) { if (t == null || !t.Go || t.Falling) continue; float m = new Vector2(t.At.x - me.x, t.At.z - me.z).magnitude; if (m >= 3f && m < fd) { fd = m; far = t; } }
            if (far == null) Say("  B: no standing tree at all: not run");
            else
            {
                if (fd > 4.5f) { var off = new Vector3(me.x - far.At.x, 0f, me.z - far.At.z).normalized; var at = far.At + off * 4f; float yaw = Mathf.Atan2(-off.x, -off.z) * Mathf.Rad2Deg;
                    Say($"  B: the nearest standing tree is {fd:0.0} m away: FORCED: placed 4 m from it, facing it"); yield return Place76(at, yaw); me = Me76; fd = new Vector2(far.At.x - me.x, far.At.z - me.z).magnitude; }
                Say($"  B: a standing tree at ({far.At.x:0.0}, {far.At.z:0.0}), {fd:0.0} m flat; the crosshair aimed at its trunk, 1.8 m up");
                yield return Aim76(far.At + Vector3.up * 1.8f, true); Say($"  B: the aim {aimNote76}"); yield return Swing76("B, far wood under the crosshair, no machine", -1f); Say($"  B: case 1 {(maxArc76 == 0 ? "VALID: no machine in the arc in any frame of the hold" : $"NOT VALID: a machine was in the arc during the hold (up to {maxArc76} at once)")}; THE SWING ON THE PRESS: {(firstSwing76 >= 0f && firstSwing76 <= 0.5f ? $"YES, {firstSwing76:0.000} s after the press" : firstSwing76 > 0.5f ? $"NO in the first 0.5 s; a swing began {firstSwing76:0.000} s into the hold" : "NO swing in the whole hold")}");
                yield return Snap55("B_far_wood", $"B: {Cross76()}");
            }
        }
        static IEnumerator Run76()
        {
            dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-5/{Game64}/{(dive76 ? "axe_step1/play3_dive" : picked76 ? "axe_step1/play2_rifle_picked_up" : only2_76 ? "axe_step1/play1_rifle_lying" : "axe_step1")}/seed{seed}/")); Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0;
            Application.logMessageReceived -= Log76; Application.logMessageReceived += Log76; EditorApplication.update -= Ear76; EditorApplication.update += Ear76;
            Say($"=== OFFICE-RETEST-5 step 1: the axe and the strike while diving, seed {seed}, game {Game64}: scripted input events, NOT a hand play ===");
            yield return First63("first_play", false);
            In64.Begin(); FocusGame66(); yield return null;
            hold63 = true; Say("  FORCED from here on: his warmth and health held at 100 every frame");
            yield return Settle55(60f); yield return Seconds(1f);
            { var fc0 = T ? T.Camera : null; float y0 = fc0 ? fc0.Yaw : 0f; In64.Delta = new Vector2(20f, 0f); yield return null; In64.Delta = Vector2.zero; yield return Seconds(0.3f);
              Say($"  BEFORE A CLICK: {Cur66()}; the mouse moved: the view turned {(fc0 ? Mathf.Abs(Mathf.DeltaAngle(y0, fc0.Yaw)) : -1f):0.00} deg");
              In64.Buttons = 1; for (int i = 0; i < 3; i++) yield return null; In64.Buttons = 0; yield return Seconds(0.5f);
              y0 = fc0 ? fc0.Yaw : 0f; In64.Delta = new Vector2(20f, 0f); yield return null; In64.Delta = Vector2.zero; yield return Seconds(0.3f);
              Say($"  AFTER ONE CLICK (LMB, hands empty): {Cur66()}; the mouse moved: the view turned {(fc0 ? Mathf.Abs(Mathf.DeltaAngle(y0, fc0.Yaw)) : -1f):0.00} deg"); }
            // A: the axe
            var rig = CrashWatchRig.I; var me = Me76; var ax = rig ? rig.AxeAt : Vector3.zero;
            if (rig) { var off = (new Vector3(me.x, 0f, me.z) - new Vector3(ax.x, 0f, ax.z)).normalized; if (off.sqrMagnitude < 0.5f) off = Vector3.back; var at = ax + off * 2.0f; float yaw = Mathf.Atan2(-off.x, -off.z) * Mathf.Rad2Deg;
                Say($"  A: the axe's bundle at ({ax.x:0.00}, {ax.z:0.00}); FORCED: placed 2.0 m from it, facing it"); yield return Place76(at, yaw); yield return Aim76(ax + Vector3.up * 0.1f); Say($"  A: the aim {aimNote76}"); }
            var inv = Object.FindAnyObjectByType<LoopInventory>();
            { bool aimed = inv && inv.BundleAimed(out var bb); var cam = Camera.main; float ang = cam ? Vector3.Angle(cam.transform.forward, ax - cam.transform.position) : -1f;
              Say($"  A: before F: the bundle aimed {aimed}; the camera's angle to the bundle {ang:0.0} deg; he is {new Vector2(Me76.x - ax.x, Me76.z - ax.z).magnitude:0.00} m from it flat; the keyboard now '{Keyboard.current?.name}' (In64's '{In64.Kb?.name}'); {Cross76()}"); }
            K76(Key.F, true); for (int i = 0; i < 4; i++) yield return null; K76(Key.F, false); yield return Seconds(1f);
            if (!(inv && inv.Inv != null && Enumerable.Range(0, inv.Inv.Size).Any(i => inv.Inv.Slots[i].Id == "axe")))
            { Say("  A: F took nothing"); } int slot = -1; if (inv && inv.Inv != null) for (int i = 0; i < inv.Inv.Size; i++) if (inv.Inv.Slots[i].Id == "axe") slot = i;
            Say($"  A: F pressed: the axe in slot {slot}; {Hands76()}");
            if (slot >= 0 && slot < 9) { var k = (Key)((int)Key.Digit1 + slot); K76(k, true); for (int i = 0; i < 4; i++) yield return null; K76(k, false); yield return Seconds(0.8f); }
            Say($"  A: its digit pressed: {Hands76()}");
            if (slot < 0) { Say("  A: NO AXE in the bar: B, C and D not run"); }
            else
            {
                if (!only2_76) yield return B76();
                // C and D: machines
                string[] names = { "C, a machine in the arc, standing", "D1, the same strike 0.10 s into a dive", "D2, 0.25 s into a dive", "D3, 0.40 s into a dive" };
                float[] dives = { -1f, 0.10f, 0.25f, 0.40f };
                { var pt = CrashWatchPatrol.I; float w0 = Time.time; while (Machine76() == null && Time.time - w0 < 200f) yield return null;
                  Say($"  C/D: waited {Time.time - w0:0.0} game s for a machine; the first patrol came {(pt ? pt.Patrol1AtS : -1f):0.0} s after waking; {Swarm76()}"); }
                // C2 (the Lead 12-26): a machine in the arc AND far wood under the crosshair: the mend says he swings and hits the machine.
                // No tree stands near the camp, and with the axe in hand the view looks 12 deg down (the ray meets the snow about 8.6 m out), so:
                // FORCED, he is placed 5 m from a standing tree, facing it, on its far side from the machines; they come to him round the tree.
                // The press comes only in a frame where a machine is IN the arc and the crosshair's ray ends on that tree (checked every frame).
                if (!picked76) { yield return C2_76("rifle lying"); if (only2_76) yield return B76(); }
                if (picked76) { var pt = CrashWatchPatrol.I; Machine76(); if (dive76) Say("  the third Play: the rifle picked up, the dive only (D1 to D3)");
                  if (pt && pt.RifleLies)
                  { var ra = pt.RifleAt; var me2 = Me76; var off = new Vector3(me2.x - ra.x, 0f, me2.z - ra.z).normalized; if (off.sqrMagnitude < 0.5f) off = Vector3.back; float yaw = Mathf.Atan2(-off.x, -off.z) * Mathf.Rad2Deg;
                    Say($"  C2: the rifle lies at ({ra.x:0.0}, {ra.z:0.0}): FORCED: placed 1.0 m from it, facing it, to take it with F");
                    yield return Place76(ra + off * 1.0f, yaw); K76(Key.F, true); for (int i = 0; i < 4; i++) yield return null; K76(Key.F, false); yield return Seconds(1f);
                    Say($"  C2: F pressed at the rifle: {Hands76()}");
                    var inv2 = Object.FindAnyObjectByType<LoopInventory>(); int axs = -1; if (inv2 && inv2.Inv != null) for (int i = 0; i < inv2.Inv.Size; i++) if (inv2.Inv.Slots[i].Id == "axe") axs = i;
                    int h0 = DigI76("AxeTooFarHolds");
                    for (int press = 1; press <= 3 && axs >= 0 && axs < 9; press++)
                    {
                        var pt2 = CrashWatchPatrol.I; bool axeIn = inv2.Inv.Selected == axs; // the axe selected; the gun's frame is logged
                        if (axeIn) break;
                        var k = (Key)((int)Key.Digit1 + axs); K76(k, true); for (int i = 0; i < 4; i++) yield return null; K76(k, false);
                        for (int i = 0; i < 6; i++) { yield return null; Say($"  C2: press {press} of the axe's digit, frame +{i + 1}: {Hands76()}; AxeOtherTarget {((DigV76("AxeOtherTarget") as System.Func<bool>) != null ? "set" : "not set")}; AxeTooFarHolds {h0} -> {DigI76("AxeTooFarHolds")}"); }
                        yield return Seconds(0.5f);
                    }
                    yield return Seconds(0.8f); Say($"  C2: the axe back in his hands with the rifle picked up: {Hands76()}");
                    if (!dive76) yield return C2_76("rifle picked up");
                  }
                  else Say($"  C2: the rifle does not lie (HasRifle {(pt && pt.HasRifle)}): the second state not run"); }
                if (only2_76 && !picked76) names = new string[0];
                if (dive76) { names = names.Skip(1).ToArray(); dives = dives.Skip(1).ToArray(); }
                for (int i = 0; i < names.Length; i++)
                {
                    var m = Machine76();
                    if (m == null) { Say($"  {names[i]}: NO LIVING MACHINE: not run"); continue; }
                    var c = new Vector3(m.Value.x, 0f, m.Value.z); me = Me76; var off = (new Vector3(me.x, 0f, me.z) - c); off.y = 0f; off = off.sqrMagnitude < 0.01f ? Vector3.back : off.normalized;
                    var at = c + off * (dives[i] >= 0f ? 1.0f : 1.6f); float yaw = Mathf.Atan2(-off.x, -off.z) * Mathf.Rad2Deg;
                    Say($"  {names[i]}: the nearest machine at ({c.x:0.0}, {c.z:0.0}); FORCED: placed {(dives[i] >= 0f ? 1.0f : 1.6f):0.0} m from it, facing it");
                    yield return Place76(at, yaw, 0.3f); var now = Machine76(); yield return Aim76((now ?? m.Value) + Vector3.up * 0.5f); Say($"  {names[i]}: the aim {aimNote76}");
                    yield return Swing76(names[i], dives[i]);
                    if (arcAtPress76 == 0 && dives[i] >= 0f && tries76 < 2) { tries76++; Say($"  {names[i]}: no machine in the arc at the press: again (try {tries76 + 1} of 3)"); i--; yield return Seconds(1f); continue; }
                    tries76 = 0;
                    yield return Snap55($"{names[i].Substring(0, 2).Trim(',')}_machine", $"{names[i]}: {Cross76()}");
                    yield return Seconds(2f);
                }
            }
            In64.End(); Application.logMessageReceived -= Log76; EditorApplication.update -= Ear76;
            Say($"RESULT cw63 axe seed {seed}: done; {shots55} stills; game {Game64}");
            Done(0);
        }

        // ===== no hull spot has room =====
        static FieldInfo NoHull76 => typeof(CrashWatchRig).GetField("ProbeNoHullSpot", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        static bool SetNoHull76(bool on) { var f = NoHull76; if (f == null || f.FieldType != typeof(bool)) return false; f.SetValue(null, on); return true; }
        static IEnumerator Run77()
        {
            dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-5/{Game64}/no_hull/seed{seed}/")); Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0;
            Application.logMessageReceived -= Log76; Application.logMessageReceived += Log76; EditorApplication.update -= Ear76; EditorApplication.update += Ear76;
            Say($"=== OFFICE-RETEST-5 step 1: no hull spot has room, seed {seed}, game {Game64} ===");
            var f = NoHull76;
            Say(f == null ? "  CrashWatchRig.ProbeNoHullSpot is NOT in this build: COULD NOT BE STAGED without a change to game code; nothing run" : $"  FORCED: CrashWatchRig.ProbeNoHullSpot = {f.GetValue(null)} (set by Play63 before Play)");
            if (f == null) { Done(0); yield break; }
            keep76 = true; logs76.Clear(); heard76.Clear(); ear76 = true;
            yield return First63("first_play", false);
            In64.Begin(); FocusGame66(); yield return null; yield return Seconds(2f);
            var rig = CrashWatchRig.I; var fire = W;
            Say($"  AWAKE? the black up {CrashWatchRestart.BlackUp}, keys dead {CrashWatchRestart.KeysDead}; HullNightLaid {(rig ? rig.HullNightLaid : false)}, HullNightNote '{(rig ? rig.HullNightNote : "-")}'");
            Say($"  THE RIFLE: {Hands76()}");
            var p0 = Me76; float y0 = T && T.Camera ? T.Camera.Yaw : 0f;
            K76(Key.W, true); In64.Delta = new Vector2(5f, 0f); yield return Seconds(1.5f); K76(Key.W, false); In64.Clear(); yield return Seconds(0.5f);
            Say($"  MOVE AND LOOK (W and the mouse 1.5 s): walked {new Vector2(Me76.x - p0.x, Me76.z - p0.z).magnitude:0.00} m, the view turned {(T && T.Camera ? Mathf.Abs(Mathf.DeltaAngle(y0, T.Camera.Yaw)) : -1f):0.0} deg");
            var fc = T ? T.Camera : null;
            Say($"  WHAT STAYS ON: the line on screen '{(fire ? fire.LastSay : "-")}'; the camera's room {(fc ? fc.RoomNow.ToString("0.00") : "-")}; the hull fire's wood {(rig && rig.HullFireWood != null ? rig.HullFireWood.Count : -1)}; {Cur66()}");
            ear76 = false;
            var loops = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Where(s => s && s.isPlaying).Select(s => $"'{(s.clip ? s.clip.name : "-")}' on '{s.gameObject.name}'{(s.loop ? " (loop)" : "")}").ToList();
            Say($"  SOUNDS PLAYING NOW ({loops.Count}): {string.Join(" / ", loops.Take(30))}");
            Say($"  sounds that started since Play ({heard76.Count}): {string.Join(" / ", heard76.Take(30))}");
            Say($"  the game's log lines since Play ({logs76.Count}): {string.Join(" / ", logs76.Where(l => l.Contains("hull") || l.Contains("Hull") || l.Contains("rifle") || l.Contains("Warning")).Take(30))}");
            yield return Snap55("no_hull_awake", $"no hull spot: 2 s after the lift; {Hands76()}");
            keep76 = false; In64.End(); SetNoHull76(false);
            Say($"  CrashWatchRig.ProbeNoHullSpot set back to {NoHull76.GetValue(null)}");
            Application.logMessageReceived -= Log76; EditorApplication.update -= Ear76;
            Say($"RESULT cw63 nohull seed {seed}: done; game {Game64}");
            Done(0);
        }
    }
}
