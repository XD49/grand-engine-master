using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // OFFICE tests (not gates), office/crate-2:
    //  -cw42 : the seed 2 way proof. Why cw34's route rule (WayOnFoot) finds no way from his hull place to the wood pile while cw33's flood finds one:
    //          the same flood on four grids (cw33's 24 m square, that square cut to cw34's box, cw34's own box, cw34's grid widened), with and
    //          without the world's fixed things; cw33's way point by point; its narrowest place for his real body; then 5 walks along it by W and the mouse.
    //  -cw43 : the nose spot on seed 1. Does the carried lath have a collider that meets his body; walks from the pile to his hull place with a lath
    //          in his hands (about 10) and without (4), W and the mouse; when he is held: what his capsule overlaps and how deep, the move asked against
    //          the move got, and Coder 6's push test (20 steps of 3 cm to 8 sides, overlap recovery on, then off).
    public static partial class CwProbe
    {
        static bool Cw42o => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw42open") >= 0;
        static bool Cw42w => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw42wake") >= 0;
        static bool Cw42r => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw42rise") >= 0 || Cw42l;
        static bool Cw42l => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw42look") >= 0 || Cw42p;
        static bool Cw42p => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw42panel") >= 0 || Cw42push;
        static bool Cw42push => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw42push") >= 0;
        static bool Cw42 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw42") >= 0 || Cw42o || Cw42w || Cw42r;
        static bool Cw43 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw43") >= 0;
        static Transform site42;
        static string W42(Vector3 p) { if (!site42) return ""; var l = site42.InverseTransformPoint(p); return $"wreck ({l.x:+0.0;-0.0}, {l.z:+0.0;-0.0})"; }
        static string P42(Vector3 p) => $"({p.x:0.00}, {p.y:0.00}, {p.z:0.00})";

        // the wreck rule's own test (StandFree), for any body radius; world = the world's fixed things too
        static Collider Block42(CrashWatchRig r, Vector3 at, float rad, float head = 1.8f)
        {
            float y = at.y; var root = r.CrashRoot;
            foreach (var c in Physics.OverlapCapsule(new Vector3(at.x, y + 0.45f, at.z), new Vector3(at.x, y + head - 0.3f, at.z), rad))
                if (c && !c.isTrigger && root && c.transform.IsChildOf(root) && !CrashWatchRig.WalkBank(c)) return c;
            return null;
        }

        sealed class Grid42 { public float x0, z0; public int nx, nz; public bool[] free, world; public float[] hy; public Collider[] by; }
        static IEnumerator MakeGrid42(CrashWatchRig r, float x0, float z0, int nx, int nz, Grid42 g)
        {
            const float cell = 0.25f; g.x0 = x0; g.z0 = z0; g.nx = nx; g.nz = nz; g.free = new bool[nx * nz]; g.world = new bool[nx * nz]; g.hy = new float[nx * nz]; g.by = new Collider[nx * nz];
            for (int j = 0; j < nz; j++)
            {
                for (int i = 0; i < nx; i++)
                {
                    float x = x0 + i * cell, z = z0 + j * cell, y = r.StandY(x, z); int k = j * nx + i; g.hy[k] = y;
                    g.free[k] = r.StandFree(x, y, z, 1.8f, out var c); g.by[k] = c; g.world[k] = g.free[k] && r.WorldThingAt(new Vector3(x, y, z), 1.8f);
                }
                if (j % 6 == 0) yield return null;
            }
        }
        // the route rule's flood (WayOnFoot's: 8 neighbours, a step of at most 0.3 m, no diagonal past a taken corner, the ends at the nearest free cell
        // within 0.75 m); box = only cells inside it count; world = the world's fixed things block too
        static List<Vector3> Flood42(Grid42 g, Vector3 from, Vector3 to, Rect? box, bool world, bool corner, out int reach, out float nearTo, out string why)
        {
            const float cell = 0.25f; int nx = g.nx, nz = g.nz; reach = 0; nearTo = 99f; why = "";
            bool Ok(int k) { if (!g.free[k] || (world && g.world[k])) return false; if (box.HasValue) { float x = g.x0 + (k % nx) * cell, z = g.z0 + (k / nx) * cell; if (!box.Value.Contains(new Vector2(x, z))) return false; } return true; }
            int Near(Vector3 p) { int best = -1; float bd = 0.75f * 0.75f; for (int k = 0; k < nx * nz; k++) { if (!Ok(k)) continue; float dx = g.x0 + (k % nx) * cell - p.x, dz = g.z0 + (k / nx) * cell - p.z, d = dx * dx + dz * dz; if (d < bd) { bd = d; best = k; } } return best; }
            int a = Near(from), b = Near(to); if (a < 0 || b < 0) { why = a < 0 ? "no free cell within 0.75 m of his place" : "no free cell within 0.75 m of the pile"; return null; }
            var prev = new int[nx * nz]; for (int k = 0; k < prev.Length; k++) prev[k] = -2; var q = new Queue<int>(); prev[a] = -1; q.Enqueue(a);
            while (q.Count > 0)
            {
                int k = q.Dequeue(); reach++; int ki = k % nx, kj = k / nx; nearTo = Mathf.Min(nearTo, new Vector2(g.x0 + ki * cell - to.x, g.z0 + kj * cell - to.z).magnitude);
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue; int ni = ki + di, nj = kj + dj; if (ni < 0 || nj < 0 || ni >= nx || nj >= nz) continue; int n = nj * nx + ni;
                    if (prev[n] != -2 || !Ok(n) || Mathf.Abs(g.hy[n] - g.hy[k]) > 0.3f) continue; if (corner && di != 0 && dj != 0 && (!Ok(kj * nx + ni) || !Ok(nj * nx + ki))) continue;
                    prev[n] = k; q.Enqueue(n);
                }
            }
            if (prev[b] == -2) { why = "the pile's cell is not reached"; return null; }
            var way = new List<Vector3>(); for (int k = b; k >= 0; k = prev[k]) way.Add(new Vector3(g.x0 + (k % nx) * cell, g.hy[k], g.z0 + (k / nx) * cell)); way.Reverse(); return way;
        }

        static IEnumerator Up42()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || !r.AxeLaid) && Time.time - t < 240f) yield return null; }
            if (r != null) { float t = Time.time; while (r.S.hullNight && !r.HullNightLaid && Time.time - t < 30f) yield return null; }
            yield return Seconds(4f);
            site42 = r && r.CrashRoot ? (r.CrashRoot.Find("CrashSite_v02") ?? Find41(r.CrashRoot, "CrashSite_v02")) : null;
        }

        // ---- when he is held: what he overlaps, how deep, the move asked against the move got (every 0.5 s, n times) ----
        static IEnumerator Held42(Vector3 aim, int n)
        {
            var pl = T.Player.transform; var cc = pl.GetComponent<CharacterController>(); var cam = T.Camera;
            for (int s = 0; s < n; s++)
            {
                var me = pl.position; Vector3 c0 = me + cc.center; float hh = Mathf.Max(cc.radius, cc.height * 0.5f - cc.radius); float rr = cc.radius + cc.skinWidth;
                var hits = Physics.OverlapCapsule(c0 + Vector3.up * hh, c0 - Vector3.up * hh, rr, ~0, QueryTriggerInteraction.Ignore).Where(c => c != cc && !c.transform.IsChildOf(pl)).ToList();
                var lines = new List<string>(); Vector3 sum = Vector3.zero;
                foreach (var c in hits)
                {
                    bool ign = Physics.GetIgnoreCollision(cc, c);
                    if (Physics.ComputePenetration(cc, pl.position, pl.rotation, c, c.transform.position, c.transform.rotation, out var dir, out float d))
                    { if (!ign) sum += dir * d; lines.Add($"{c.name} {d * 100f:0.0} cm toward ({dir.x:+0.00;-0.00}, {dir.y:+0.00;-0.00}, {dir.z:+0.00;-0.00}){(ign ? " [ignored]" : "")}"); }
                    else lines.Add($"{c.name} within the skin, no overlap{(ign ? " [ignored]" : "")}");
                }
                var want = Flat(aim - me).normalized; var got = Flat(cc.velocity);
                Say($"      held +{s * 0.5f:0.0} s at {P42(me)} {W42(me)}: asked toward ({want.x:+0.00;-0.00}, {want.z:+0.00;-0.00}) at walk speed, got {got.magnitude:0.00} m/s ({(got.magnitude > 0.01f ? $"{Vector3.Dot(got.normalized, want):+0.00;-0.00} along" : "still")}); overlaps: {(lines.Count > 0 ? string.Join("; ", lines) : "none")}; the pushes add up to {sum.magnitude * 100f:0.0} cm{(lines.Count > 1 && sum.magnitude < 0.005f ? " (they cancel)" : "")}");
                { float t = Time.time; while (Time.time - t < 0.5f) { Aim30(cam, aim + Vector3.up * 1.2f, 30f); yield return null; } } // 12-25: keep steering while printing (it walked where the camera last faced)
            }
        }
        // the last 2 s before a hold, every 0.25 s: where he is, the direction asked, the speed, what he touches
        struct Pre42 { public float t; public Vector3 at, want, got; public string touch; }
        static readonly List<Pre42> pre42 = new List<Pre42>(); static float preT42;
        static string Touch42(Transform pl, CharacterController cc)
        {
            Vector3 c0 = pl.position + cc.center; float hh = Mathf.Max(cc.radius, cc.height * 0.5f - cc.radius); float rr = cc.radius + cc.skinWidth + 0.03f;
            var hits = Physics.OverlapCapsule(c0 + Vector3.up * hh, c0 - Vector3.up * hh, rr, ~0, QueryTriggerInteraction.Ignore).Where(c => c != cc && !c.transform.IsChildOf(pl) && !Physics.GetIgnoreCollision(cc, c)).Select(c => c.name).Distinct().ToList();
            return hits.Count > 0 ? string.Join(", ", hits) : "nothing";
        }
        static void Note42(Transform pl, CharacterController cc, Vector3 aim)
        {
            if (Time.time - preT42 < 0.25f) return; preT42 = Time.time;
            pre42.Add(new Pre42 { t = Time.time, at = pl.position, want = Flat(aim - pl.position).normalized, got = Flat(cc.velocity), touch = Touch42(pl, cc) });
            while (pre42.Count > 0 && Time.time - pre42[0].t > 2.1f) pre42.RemoveAt(0);
        }
        static void SayPre42()
        {
            Say($"      the last 2 s before the hold:");
            foreach (var x in pre42) Say($"        -{Time.time - x.t:0.00} s at {P42(x.at)}: asked ({x.want.x:+0.00;-0.00}, {x.want.z:+0.00;-0.00}), got {x.got.magnitude:0.00} m/s ({(x.got.magnitude > 0.01f ? $"{Vector3.Dot(x.got.normalized, x.want):+0.00;-0.00} along" : "still")}), touching {x.touch}");
        }
        // Coder 6: from where he is held, the bare controller pushed 20 steps of 3 cm to each of 8 sides, overlap recovery on, then off (FORCED: test moves)
        static IEnumerator Push42()
        {
            var pl = T.Player.transform; var cc = pl.GetComponent<CharacterController>(); var at = pl.position; bool rec0 = cc.enableOverlapRecovery;
            GateInput.Hold(Key.W, false); yield return Seconds(0.2f);
            Say($"      PUSH TEST (FORCED, Coder 6's) from {P42(at)}: CharacterController.Move, 20 steps of 3 cm to each of 8 sides; he is put back at the spot before each side");
            foreach (bool rec in new[] { true, false })
            {
                cc.enableOverlapRecovery = rec; var got = new List<string>();
                for (int a = 0; a < 360; a += 45)
                {
                    cc.enabled = false; pl.position = at; cc.enabled = true; yield return null;
                    var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; var s0 = pl.position;
                    for (int k = 0; k < 20; k++) { cc.Move(d * 0.03f + Vector3.down * 0.01f); }
                    got.Add($"{a}:{Flat(pl.position - s0).magnitude:0.00}");
                }
                Say($"        overlap recovery {(rec ? "ON " : "OFF")}: metres got of 0.60 by side (0 = north): {string.Join(" ", got)}");
            }
            cc.enableOverlapRecovery = rec0; cc.enabled = false; pl.position = at; cc.enabled = true; yield return null;
            Say($"        overlap recovery set back to {cc.enableOverlapRecovery}");
        }
        // walk a list of points with W held and the mouse on the next point; held = under 0.3 m in 2.5 s
        static bool walkThrough42; static int walkSkip42, walkPinch42; static float walkNose42; static int walkHeld42; static float walkS42, tr42; static int tightF42, nF42;
        // near a wreck part: any solid thing within 2.5 m that is not the ground, his own body or the body keep-out
        static bool NearWreck42(Transform pl, CharacterController cc)
        {
            foreach (var c in Physics.OverlapSphere(pl.position + Vector3.up * 0.9f, 2.5f, ~0, QueryTriggerInteraction.Ignore))
            { if (c == cc || c.transform.IsChildOf(pl) || c.name.StartsWith("Chunk") || c.name.Contains("ground") || c.name == "body keep-out" || Physics.GetIgnoreCollision(cc, c)) continue; return true; }
            return false;
        }
        static GE.Survival.Move.MoveBody Body42() { var pl = T.Player; var b = pl ? pl.GetComponentInChildren<GE.Survival.Move.MoveBody>() : null; if (b) return b; foreach (var m in Object.FindObjectsByType<GE.Survival.Move.MoveBody>(FindObjectsSortMode.None)) if (m.Settings && m.Spec == m.Settings.player) return m; return null; }
        static string BodySay42(GE.Survival.Move.MoveBody b) => b ? $"MoveBody: slope {b.SlopeDeg:0.0} deg, refused {b.Refused}, scramble {b.Scramble}, sliding {b.Sliding}, hands {b.Hands}, sprinting {b.Sprinting}, speed share {b.SpeedShare:0.00}, sunk {b.Sunk:0.00}, plough {b.Plough:0.00}, loose {b.Loose:0.00}, kind {b.Kind}, stamina {b.Stamina:0}, exhausted {b.Exhausted}, cap {(b.Settings ? b.Settings.slope.walkCapDeg : -1):0}, refuse-up {(b.Spec != null ? b.Spec.refuseUpDeg : -1):0}, stretch {b.Stretch:0.00}" : "no MoveBody found";
        // the real surface (first hit down, not him), every 0.25 m along a heading
        static string Profile42(Vector3 at, Vector3 dir, float from, float to, Transform pl)
        {
            var o = new List<string>(); float prevY = float.NaN;
            for (float m = from; m <= to + 1e-3f; m += 0.25f)
            {
                var q = at + dir * m; float y = float.NaN; string nm = "-";
                foreach (var h in Physics.RaycastAll(q + Vector3.up * 6f, Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance)) { if (h.collider.transform.IsChildOf(pl) || h.collider.name == "body keep-out") continue; y = h.point.y; nm = h.collider.name; break; }
                float deg = float.IsNaN(prevY) || float.IsNaN(y) ? float.NaN : Mathf.Atan2(y - prevY, 0.25f) * Mathf.Rad2Deg; prevY = y;
                o.Add($"{m:+0.00;-0.00}:{y:0.00}{(float.IsNaN(deg) ? "" : $"({deg:+0;-0})")}{(nm.StartsWith("Chunk") ? "" : " " + nm)}");
            }
            return string.Join(" ", o);
        }
        static IEnumerator Walk42(List<Vector3> pts, float maxS, string what, bool pushTest)
        {
            var pl = T.Player.transform; var cam = T.Camera; walkThrough42 = false; walkHeld42 = 0; float t0 = Time.time, progT = Time.time; var progAt = pl.position; int k = 0; bool tested = false;
            GateInput.Hold(Key.W, true); pre42.Clear(); preT42 = -9f; var cc42 = pl.GetComponent<CharacterController>(); tightF42 = 0; nF42 = 0; walkSkip42 = 0; walkPinch42 = 0; walkNose42 = 999f;
            { float bd = 1e9f; for (int q = 0; q < pts.Count; q++) { float dq = Flat(pts[q] - pl.position).magnitude; if (dq < bd) { bd = dq; k = q; } } }   // 12-25: start at the nearest point (the first can lie behind him or in the pile)
            int kB = k; float bestD = 1e9f, bestT = Time.time;
            while (Time.time - t0 < maxS && !Dead30)
            {
                var me = pl.position; bool tight = NearWreck42(pl, cc42); walkNose42 = Mathf.Min(walkNose42, Flat(me - new Vector3(-23.2f, 0f, -151.6f)).magnitude, Flat(me - new Vector3(-22.8f, 0f, -151.7f)).magnitude); float passR = tight ? 0.35f : 0.9f, aheadM = tight ? 0.8f : 3f; if (tight) tightF42++; nF42++;
                while (k < pts.Count - 1 && Flat(pts[k] - me).magnitude < passR) k++;   // 12-25: open snow 0.9 m (0.45 was inside the circle he turned round a point); near wreck parts 0.35 m (Lead: the gaps are as wide as he is)
                if (k == pts.Count - 1 && Flat(pts[k] - me).magnitude < 0.35f) { walkThrough42 = true; break; }
                {   // 12-25: the way lost, not a hold: moving but not closing on the point for 3 s -> the next point (logged; not counted as held)
                    float dk = Flat(pts[k] - me).magnitude; if (k != kB) { kB = k; bestD = dk; bestT = Time.time; } else if (dk < bestD - 0.1f) { bestD = dk; bestT = Time.time; }
                    else if (Time.time - bestT > 3f && Flat(cc42.velocity).magnitude > 0.3f && k < pts.Count - 1) { walkSkip42++; var tch = Touch42(pl, cc42); System.Func<string, bool> Solid = t => t.Split(new[] { ", " }, System.StringSplitOptions.None).Any(n => n != "nothing" && !n.EndsWith(" ground") && !n.Contains("body keep-out")); bool solid = Solid(tch) || pre42.Any(x => Solid(x.touch)); if (solid) walkPinch42++;
                        Say($"      {what}: {(solid ? "NOT CLOSING, TOUCHING (counts as HELD)" : "the way lost (touching only the ground)")} at {P42(me)} {W42(me)}: moving at {Flat(cc42.velocity).magnitude:0.00} m/s but not closing on point {k} of {pts.Count} at {P42(pts[k])} ({dk:0.00} m) for 3 s; touching now: {tch}; on to the next point");
                        SayPre42(); pre42.Clear(); k++; }
                }
                int ka = k; while (ka < pts.Count - 1 && Flat(pts[ka] - me).magnitude < aheadM) ka++;   // 12-25: steer from his body to a point 3 m on, aimed 20 m out (from the camera behind him a near point swung round)
                var hd = Flat(pts[ka] - me); if (hd.magnitude < 0.05f) hd = Flat(pts[k] - me); var steer = me + hd.normalized * 20f + Vector3.up * 1.2f;
                Aim30(cam, steer, 30f); Note42(pl, cc42, pts[k]);
                if (Cw42o && Time.time - tr42 > 1f) { tr42 = Time.time; var dd = steer - cam.transform.position; float yw = Mathf.Atan2(dd.x, dd.z) * Mathf.Rad2Deg; var v = Flat(cc42.velocity);
                    Say($"      t+{Time.time - t0:0} s at {P42(me)}: point {k}/{pts.Count}, {Flat(pts[k] - me).magnitude:0.0} m to it; camera yaw {cam.Yaw:0} want {yw:0} (off {Mathf.DeltaAngle(cam.Yaw, yw):0}), pitch {cam.Pitch:0}; speed {v.magnitude:0.00} m/s heading {(v.magnitude > 0.05f ? (Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg).ToString("0") : "-")}; W {Keyboard.current?.wKey.isPressed}, cc on {cc42.enabled}, grounded {cc42.isGrounded}, timeScale {Time.timeScale}"); }
                if (Flat(me - progAt).magnitude > 0.3f) { progAt = me; progT = Time.time; }
                else if (Time.time - progT > 2.5f)
                {
                    walkHeld42++; Say($"    {what}: HELD at {P42(me)} {W42(me)}, {Flat(pts[pts.Count - 1] - me).magnitude:0.0} m from the end, aiming at point {k} of {pts.Count}");
                    SayPre42();
                    if (pushTest && !tested) { tested = true; GateInput.Hold(Key.W, false); yield return Push42(); GateInput.Hold(Key.W, true); }   // from the very spot he is held at
                    yield return Held42(pts[k], 6);
                    {   // 12-25: does S free him? W off, S held 1 s (he faces the way, so S is straight back), then W again 1.5 s
                        GateInput.Hold(Key.W, false); var s0 = pl.position; GateInput.Hold(Key.S, true); yield return Seconds(1.0f); GateInput.Hold(Key.S, false); var s1 = pl.position; yield return Seconds(0.2f);
                        GateInput.Hold(Key.W, true); yield return Seconds(1.5f); var s2 = pl.position;
                        Say($"      S for 1 s: moved {Flat(s1 - s0).magnitude:0.00} m (to {P42(s1)}); then W 1.5 s: moved {Flat(s2 - s1).magnitude:0.00} m, now {Flat(pts[k] - s2).magnitude:0.0} m from the point he was held short of; S {(Flat(s1 - s0).magnitude > 0.15f ? "FREES him" : "does NOT free him")}");
                    }
                    progAt = pl.position; progT = Time.time; pre42.Clear();
                    if (walkHeld42 >= 3) break;
                }
                yield return null;
            }
            GateInput.Hold(Key.W, false); walkS42 = Time.time - t0; yield return Seconds(0.3f);
            if (Cw42o || Cw42w || Cw42r) Say($"      {what}: the careful steering near wreck parts on {(nF42 > 0 ? 100f * tightF42 / nF42 : 0f):0}% of frames");
        }
        static List<Vector3> Thin42(List<Vector3> w, float every = 0.75f) { var o = new List<Vector3>(); if (w == null || w.Count == 0) return o; o.Add(w[0]); foreach (var p in w) if (Flat(p - o[o.Count - 1]).magnitude >= every) o.Add(p); if (o[o.Count - 1] != w[w.Count - 1]) o.Add(w[w.Count - 1]); return o; }
        static void Noon42()
        {
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Say("  FORCED: the clock set to 12:00 for the walks (the machines keep off by day)");
            cb30 = Object.FindAnyObjectByType<ColdBody>(); deaths30 = cb30 ? cb30.Deaths : 0; phase30 = "office walks";
            CrashWatchPatrol.ProbeHold = true; if (CrashWatchPatrol.I && CrashWatchPatrol.I.Swarm != null) CrashWatchPatrol.I.Swarm.Clear(); Say("  FORCED: the machines are cleared and held for the walks (a measuring test, not a gate: this is about his body and the wreck)");
        }

        // ================= cw42open (12-25): the steering proof: walks on open snow must arrive =================
        static IEnumerator Run42Open()
        {
            yield return Up42(); var r = CrashWatchRig.I; if (r == null || T == null) { Say("the world did not come up"); Done(2); yield break; }
            Say($"=== OFFICE-WALK-PROOF seed {T.Seed}: Walk42 with the steering kept on while printing and the last 2 s before each hold printed; open snow away from the wreck ===");
            Noon42(); GateInput.Begin(); yield return Seconds(1f); yield return GateInput.Click(); yield return Seconds(0.5f);
            var pl = T.Player.transform; var cc = pl.GetComponent<CharacterController>(); var dir = Flat(r.SpawnAt - r.HullMid).normalized; int ok = 0, n = 0;
            for (int leg = 0; leg < 4 && !Dead30; leg++)
            {
                var a = pl.position; var d = Quaternion.Euler(0f, leg * 90f, 0f) * dir; var pts = new List<Vector3>();
                for (float m = 0.75f; m <= 25f; m += 0.75f) { var q = a + d * m; pts.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); }
                var block = new List<string>(); foreach (var q in pts) { var c0 = q + Vector3.up * 1.0f; foreach (var c in Physics.OverlapCapsule(c0 + Vector3.up * 0.5f, c0 - Vector3.up * 0.5f, 0.45f, ~0, QueryTriggerInteraction.Ignore)) if (c != cc && !c.transform.IsChildOf(pl) && !c.name.Contains("ground") && !block.Contains(c.name)) block.Add(c.name); }
                Say($"  leg {leg + 1}: 25 m from {P42(a)} toward ({d.x:+0.00;-0.00}, {d.z:+0.00;-0.00}); colliders along it above the ground: {(block.Count > 0 ? string.Join(", ", block) : "none")}");
                n++; yield return Walk42(pts, 60f, $"open leg {leg + 1}", false); if (walkThrough42) ok++;
                Say($"  leg {leg + 1}: {(walkThrough42 ? "ARRIVED" : "NOT arrived")} in {walkS42:0.0} s, held {walkHeld42} times, {Flat(pts[pts.Count - 1] - pl.position).magnitude:0.00} m from the end");
            }
            GateInput.End();
            Say($"RESULT cw42open seed {T.Seed}: {ok} of {n} open-snow walks arrived");
            Done(0);
        }

        // ================= cw42wake (12-25): the careful steering near the wreck: seed 1, the wake spot to his hull place (the first ten run: 0 holds) =================
        static IEnumerator Run42Wake()
        {
            yield return Up6(); { float t = Time.time; while ((CrashWatchRig.I == null || !CrashWatchRig.I.CrashLaid || T == null || T.Player == null) && Time.time - t < 240f) yield return null; }
            var r = CrashWatchRig.I; if (r == null || T == null) { Say("the world did not come up"); Done(2); yield break; }
            cb30 = Object.FindAnyObjectByType<ColdBody>(); deaths30 = cb30 ? cb30.Deaths : 0;
            Say($"=== OFFICE-WALK-PROOF near the wreck, seed {T.Seed}: Walk42 from the wake spot to his hull place along the game's way on foot; nothing forced (no clock, no machines held) ===");
            GateInput.Begin(); yield return Seconds(1f); yield return GateInput.Click(); yield return Seconds(0.5f);
            var pl = T.Player.transform; var hb = r.HullBodyAt; var way = r.WayOnFoot(pl.position, hb);
            Say($"  from {P42(pl.position)} to {P42(hb)}: {(way == null ? "NO way on foot" : way.Count + " points")}");
            int ok = 0;
            for (int n = 0; n < 1 && way != null; n++)
            {
                var pts = Thin42(way, 0.5f); pts[pts.Count - 1] = hb;
                yield return Walk42(pts, 120f, "wake to hull", false); if (walkThrough42) ok++;
                Say($"  wake to hull: {(walkThrough42 ? "ARRIVED" : "NOT arrived")} in {walkS42:0.0} s, held {walkHeld42} times, {Flat(hb - pl.position).magnitude:0.00} m from his place");
            }
            GateInput.End(); Say($"RESULT cw42wake seed {T.Seed}: {ok} of 1 arrived"); Done(0);
        }

        // ================= cw42rise (12-25): the leg 3 hold on open snow at (22.5, -154.8), three times =================
        static IEnumerator Run42Rise()
        {
            yield return Up42(); var r = CrashWatchRig.I; if (r == null || T == null) { Say("the world did not come up"); Done(2); yield break; }
            Say($"=== OFFICE-RISE seed {T.Seed}: the open-snow hold 20 m east of the wreck, 3 tries; how steep, what MoveBody says, and W to the side, Shift, a jump ===");
            Noon42(); GateInput.Begin(); yield return Seconds(1f); yield return GateInput.Click(); yield return Seconds(0.5f);
            var pl = T.Player.transform; var cc = pl.GetComponent<CharacterController>(); var cam = T.Camera; var b = Body42();
            Say($"  {BodySay42(b)}; the controller: slope limit {cc.slopeLimit:0} deg, step {cc.stepOffset:0.00} m, radius {cc.radius:0.00}");
            var start = new Vector3(31.4f, 0f, -154.8f); var west = Vector3.left;
            System.Func<Vector3, List<Vector3>> Line = a => { var l = new List<Vector3>(); var d = Flat(start - a); for (float m = 0.75f; m < d.magnitude; m += 0.75f) { var q = a + d.normalized * m; l.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); } l.Add(new Vector3(start.x, r.GroundY(start.x, start.z), start.z)); return l; };
            for (int tr = 1; tr <= 3 && !Dead30; tr++)
            {
                yield return Walk42(Line(pl.position), 60f, $"try {tr}: to the start at (31.4, -154.8)", false);
                var pts = new List<Vector3>(); for (float m = 0.75f; m <= 25f; m += 0.75f) { var q = start + west * m; pts.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); }
                yield return Walk42(pts, 30f, $"try {tr}: west with W", false);
                var at = pl.position; bool held = !walkThrough42;
                Say($"  try {tr}: {(held ? $"HELD at {P42(at)}" : $"went through to {P42(at)}")}, {Flat(at - new Vector3(22.5f, 0f, -154.8f)).magnitude:0.00} m from the first hold place");
                if (!held) continue;
                Say($"  try {tr}: {BodySay42(b)}");
                Say($"  try {tr}: the surface along his way (m from him: height(deg) [thing if not the ground]): {Profile42(at, west, -2f, 4f, pl)}");
                Say($"  try {tr}: the surface 1 m to each side: north {Profile42(at + Vector3.forward, west, 0f, 3f, pl)} | south {Profile42(at + Vector3.back, west, 0f, 3f, pl)}");
                // what a player tries: W a little to each side, Shift+W, Space with W
                foreach (var (how, yaw, shift, jump) in new[] { ("W 25 deg north of it", -25f, false, false), ("W 25 deg south of it", 25f, false, false), ("Shift+W", 0f, true, false), ("Space with W", 0f, false, true) })
                {
                    var a0 = pl.position; var dir = Quaternion.Euler(0f, yaw, 0f) * west; float t = Time.time; int jumps = 0; float jt = -9f; bool sawRef = false, sawScr = false, sawSl = false;
                    GateInput.Hold(Key.W, true); if (shift) GateInput.Hold(Key.LeftShift, true);
                    while (Time.time - t < 4f) { Aim30(cam, pl.position + dir * 20f + Vector3.up * 1.2f, 30f); if (jump && Time.time - jt > 1.2f) { jt = Time.time; jumps++; yield return GateInput.Tap(Key.Space); } if (b) { sawRef |= b.Refused; sawScr |= b.Scramble; sawSl |= b.Sliding; } yield return null; }
                    GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); yield return Seconds(0.4f);
                    float west2 = a0.x - pl.position.x;
                    Say($"    {how}: {Flat(pl.position - a0).magnitude:0.00} m moved, {west2:+0.00;-0.00} m further west, up {pl.position.y - a0.y:+0.00;-0.00} m{(jump ? $", {jumps} jumps" : "")}; refused seen {sawRef}, scramble {sawScr}, sliding {sawSl}; now {P42(pl.position)}");
                    // back to the hold spot along W (no teleport) for the next way
                    yield return Walk42(new List<Vector3> { new Vector3(at.x + 0.6f, at.y, at.z) }, 10f, "back to the hold spot", false);
                }
                // then walk back east 10 m before the next try
                var back = new List<Vector3>(); for (float m = 0.75f; m <= 10f; m += 0.75f) { var q = pl.position - west * m; back.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); }
                yield return Walk42(back, 20f, "back east", false);
            }
            GateInput.End(); Say($"RESULT cw42rise seed {T.Seed}: done"); Done(0);
        }

        // ================= cw42look (12-25): the face at (22.5, -154.9) from his own camera: noon there, noon 15 m east, 20:00 there =================
        static string Path42(Transform t) { var o = t.name; while (t.parent) { t = t.parent; o = t.name + "/" + o; } return o; }
        static IEnumerator Run42Look()
        {
            yield return Up42(); var r = CrashWatchRig.I; if (r == null || T == null) { Say("the world did not come up"); Done(2); yield break; }
            var dir = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../reports/office/first-ten-1/rise-stills/")); System.IO.Directory.CreateDirectory(dir);
            Say($"=== OFFICE-RISE-LOOK seed {T.Seed}: the face west of (22.5, -154.9) from his camera; FORCED clock and held machines (stills only) ===");
            Noon42(); GateInput.Begin(); yield return Seconds(1f); yield return GateInput.Click(); yield return Seconds(0.5f);
            var pl = T.Player.transform; var cam = T.Camera; var start = new Vector3(31.4f, 0f, -154.8f); var hold = new Vector3(22.5f, 0f, -154.9f); var west = Vector3.left;
            System.Func<Vector3, Vector3, List<Vector3>> Line = (a, b) => { var l = new List<Vector3>(); var d = Flat(b - a); for (float m = 0.75f; m < d.magnitude; m += 0.75f) { var q = a + d.normalized * m; l.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); } l.Add(new Vector3(b.x, r.GroundY(b.x, b.z), b.z)); return l; };
            // what the rays hit on the face
            foreach (float m in new[] { 1.0f, 1.5f, 2.0f })
            {
                var q = hold + west * m; var hs = Physics.RaycastAll(new Vector3(q.x, 40f, q.z), Vector3.down, 60f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance).ToList();
                Say($"  the face {m:0.0} m west of the hold, rays down from 40 m: {string.Join("; ", hs.Select(h => $"'{Path42(h.collider.transform)}' at {h.point.y:0.00} ({h.collider.GetType().Name}, normal up {h.normal.y:0.00}, renderer {(h.collider.GetComponent<Renderer>() ? h.collider.GetComponent<Renderer>().sharedMaterial?.name : "none")})"))}");
            }
            { var o = hold + Vector3.up * (r.GroundY(hold.x, hold.z) + 1.0f); if (Physics.Raycast(o, west, out var h, 5f, ~0, QueryTriggerInteraction.Ignore)) Say($"  level ray west from 1 m up at the hold: '{Path42(h.collider.transform)}' {h.distance:0.00} m away, normal ({h.normal.x:+0.00;-0.00}, {h.normal.y:+0.00;-0.00}, {h.normal.z:+0.00;-0.00})"); else Say("  level ray west from 1 m up at the hold: nothing within 5 m"); }
            var near = new List<string>(); foreach (var rd in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) { if (!rd.isVisible && false) continue; var b = rd.bounds; if (Flat(b.ClosestPoint(hold) - hold).magnitude < 3f && !rd.transform.IsChildOf(pl)) near.Add($"'{Path42(rd.transform)}' ({b.size.x:0.0} x {b.size.y:0.0} x {b.size.z:0.0} m)"); }
            Say($"  renderers within 3 m of the hold: {string.Join("; ", near.Take(20))}");
            IEnumerator Shot(string name, string note) { float t = Time.time; while (Time.time - t < 1.5f) { Aim30(cam, pl.position + west * 20f + Vector3.up * 1.6f, 2f); yield return null; } yield return Seconds(0.3f); ScreenCapture.CaptureScreenshot(dir + name); yield return null; yield return null; Say($"  still {name}: {note}; at {P42(pl.position)}, camera yaw {cam.Yaw:0} pitch {cam.Pitch:0}"); System.IO.File.AppendAllText(dir + "stills.txt", $"{name}: {note}; at {P42(pl.position)}\n"); }
            yield return Walk42(Line(pl.position, start), 60f, "to the start", false);
            yield return Walk42(Line(pl.position, hold), 30f, "to the hold", false);
            yield return Shot("01_noon_at_the_hold_looking_west.png", "noon, his camera at the hold, looking west at the face");
            yield return Walk42(Line(pl.position, hold - west * 15f), 30f, "15 m east", false);
            yield return Shot("02_noon_15m_east_looking_west.png", "noon, his camera 15 m east of the hold, looking west");
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 20.5f)); Say("  FORCED: the clock set to 20:30"); yield return Seconds(2f);
            yield return Walk42(Line(pl.position, hold), 30f, "to the hold", false);
            yield return Shot("03_2030_at_the_hold_looking_west.png", "20:30, his camera at the hold, looking west at the face");
            GateInput.End(); Say($"RESULT cw42look seed {T.Seed}: 3 stills"); Done(0);
        }

        // ================= cw42panel (12-25): the panel at the foot of the face: before/after he walks there, and which renderer it is =================
        static IEnumerator Run42Panel()
        {
            yield return Up42(); var r = CrashWatchRig.I; if (r == null || T == null) { Say("the world did not come up"); Done(2); yield break; }
            var dir = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../reports/office/first-ten-1/panel-stills/")); System.IO.Directory.CreateDirectory(dir); System.IO.File.WriteAllText(dir + "stills.txt", "");
            Say($"=== OFFICE-PANEL seed {T.Seed}: the shape at the foot of the face; FORCED noon, held machines, renderers switched off one at a time (a look test) ===");
            Noon42(); GateInput.Begin(); yield return Seconds(1f); yield return GateInput.Click(); yield return Seconds(0.5f);
            var pl = T.Player.transform; var cam = T.Camera; var A = new Vector3(37.33f, 0f, -154.88f); var hold = new Vector3(22.6f, 0f, -154.9f);
            var P = new Vector3(23.4f, r.GroundY(23.4f, -154.9f) + 0.5f, -154.9f);
            System.Func<Vector3, Vector3, List<Vector3>> Line = (a, b) => { var l = new List<Vector3>(); var d = Flat(b - a); for (float m = 0.75f; m < d.magnitude; m += 0.75f) { var q = a + d.normalized * m; l.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); } l.Add(new Vector3(b.x, r.GroundY(b.x, b.z), b.z)); return l; };
            int shot = 0;
            IEnumerator Shot(string name, string note, Vector3? at = null) { float t = Time.time; while (Time.time - t < 1.2f) { Aim30(cam, at ?? (pl.position + Vector3.left * 20f + Vector3.up * 1.6f), 2f); yield return null; } yield return null; yield return null; var fn = $"{++shot:00}_{name}.png"; ScreenCapture.CaptureScreenshot(dir + fn); yield return null; yield return null; Say($"  still {fn}: {note}; at {P42(pl.position)}"); System.IO.File.AppendAllText(dir + "stills.txt", $"{fn}: {note}; at {P42(pl.position)}\n"); }
            string Under() { var c = cam.Cam; if (!c) return "no camera"; var ray = c.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); var hs = Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Collide).OrderBy(h => h.distance).Where(h => !h.collider.transform.IsChildOf(pl)).Take(4); return string.Join("; ", hs.Select(h => $"'{Path42(h.collider.transform)}' {h.distance:0.0} m{(h.collider.isTrigger ? " (trigger)" : "")}")); }
            // there, by a way that keeps away from the hold: north-east first
            yield return Walk42(Line(pl.position, new Vector3(40f, 0f, -138f)), 60f, "to the north-east", false);
            yield return Walk42(Line(pl.position, A), 40f, "to the spot of still 02", false);
            Say($"  the crosshair ray before he has been there: {Under()}");
            yield return Shot("before_he_walks_there", "the spot of still 02, BEFORE he has walked to the foot of the face this Play");
            var seen = new HashSet<Renderer>(Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None));
            // to the foot and back
            yield return Walk42(Line(pl.position, hold), 30f, "to the foot of the face", false);
            Say($"  the crosshair ray at the foot, looking west: {Under()}");
            yield return Shot("at_the_foot", "at the foot of the face, as still 01");
            if (Cw42push)
            {   // 12-25 (Lead): push at the face as long as the rise run did: 3 tries of walking into it, then W 25 deg north, W 25 deg south, Shift+W, Space+W, 4 s each, then 10 m back east
                var west = Vector3.left; float pushS = 0f;
                for (int tr = 1; tr <= 3; tr++)
                {
                    var pts = new List<Vector3>(); for (float m = 0.75f; m <= 12f; m += 0.75f) { var q = pl.position + west * m; pts.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); }
                    float tw = Time.time; yield return Walk42(pts, 20f, $"push try {tr}: west into the face", false); pushS += Time.time - tw;
                    foreach (var (pdir, shift, jump) in new[] { (Quaternion.Euler(0, -25, 0) * west, false, false), (Quaternion.Euler(0, 25, 0) * west, false, false), (west, true, false), (west, false, true) })
                    {
                        float t = Time.time, jt = -9f; GateInput.Hold(Key.W, true); if (shift) GateInput.Hold(Key.LeftShift, true);
                        while (Time.time - t < 4f) { Aim30(cam, pl.position + pdir * 20f + Vector3.up * 1.2f, 30f); if (jump && Time.time - jt > 1.2f) { jt = Time.time; yield return GateInput.Tap(Key.Space); } yield return null; }
                        GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); pushS += 4f; yield return Seconds(0.4f);
                    }
                    Say($"  push try {tr}: now at {P42(pl.position)}");
                    var back = new List<Vector3>(); for (float m = 0.75f; m <= 10f; m += 0.75f) { var q = pl.position - west * m; back.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); }
                    yield return Walk42(back, 20f, $"push try {tr}: back east", false);
                }
                Say($"  pushed at the face for about {pushS:0} s in all, as the rise run");
            }
            yield return Walk42(Line(pl.position, A), 30f, "back to the spot of still 02", false);
            Say($"  the crosshair ray after: {Under()}");
            yield return Shot("after_he_walked_there", "the spot of still 02, AFTER he walked to the foot and back");
            // what is new since he walked there
            var sp = Object.FindAnyObjectByType<GE.Survival.Core.SnowPrints>();
            Say($"  the fine snow layer: {(sp ? $"'{Path42(sp.transform)}', tiles {sp.Tiles}, pressed points {sp.PressedPoints}, ground points hidden under it {sp.HiddenPoints}, drawn {sp.Drawn}" : "none found")}");
            var fresh = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(x => x && x.enabled && x.gameObject.activeInHierarchy && !seen.Contains(x) && !x.transform.IsChildOf(pl)).ToList();
            float Off(Vector3 v) { foreach (var h in Physics.RaycastAll(v + Vector3.up * 3f, Vector3.down, 8f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance)) if (h.collider.name.EndsWith(" ground")) return v.y - h.point.y; return float.NaN; }
            var rows = new List<(Renderer rd, float far, Vector3 at, float near)>();
            foreach (var rd in fresh)
            {
                var mf = rd.GetComponent<MeshFilter>(); var mesh = mf ? mf.sharedMesh : null; float worst = 0f; Vector3 wAt = rd.bounds.center;
                if (mesh && mesh.isReadable) { var vv = mesh.vertices; int step = Mathf.Max(1, vv.Length / 400); for (int i = 0; i < vv.Length; i += step) { var w = rd.transform.TransformPoint(vv[i]); float d = Off(w); if (!float.IsNaN(d) && Mathf.Abs(d) > Mathf.Abs(worst)) { worst = d; wAt = w; } } }
                rows.Add((rd, worst, wAt, Mathf.Min((rd.bounds.ClosestPoint(P) - P).magnitude, (rd.bounds.ClosestPoint(hold) - hold).magnitude)));
            }
            Say($"  renderers that are NEW since he walked to the foot: {fresh.Count}");
            if (Cw42push)
            {
                foreach (var x in rows.Where(x => x.near < 4f).OrderBy(x => x.near)) { var b = x.rd.bounds; Say($"    '{Path42(x.rd.transform)}': bounds {b.size.x:0.00} x {b.size.y:0.00} x {b.size.z:0.00} m from ({b.min.x:0.0}, {b.min.y:0.00}, {b.min.z:0.0}) to ({b.max.x:0.0}, {b.max.y:0.00}, {b.max.z:0.0}); its highest point above the ground collider {x.far:+0.00;-0.00} m at {P42(x.at)}; {x.near:0.0} m from the foot"); }
                GateInput.End(); Say($"RESULT cw42push seed {T.Seed}: {shot} stills"); Done(0); yield break;
            }
            foreach (var x in rows.OrderBy(x => x.near).Take(14))
            {
                var mf = x.rd.GetComponent<MeshFilter>(); var b = x.rd.bounds; var col = x.rd.GetComponent<Collider>();
                Say($"    '{Path42(x.rd.transform)}' {x.rd.GetType().Name}, mesh '{(mf && mf.sharedMesh ? mf.sharedMesh.name + "' " + mf.sharedMesh.vertexCount + " verts" : "-'")}, material '{(x.rd.sharedMaterial ? x.rd.sharedMaterial.name + "' shader '" + x.rd.sharedMaterial.shader.name : "-")}', bounds {b.size.x:0.00} x {b.size.y:0.00} x {b.size.z:0.00} m from ({b.min.x:0.0}, {b.min.y:0.00}, {b.min.z:0.0}) to ({b.max.x:0.0}, {b.max.y:0.00}, {b.max.z:0.0}), {x.near:0.0} m from the foot; collider {(col ? col.GetType().Name : "none")}; layer {x.rd.gameObject.layer}; the farthest from the ground collider {x.far:+0.00;-0.00} m at {P42(x.at)}");
            }
            foreach (var x in rows.OrderBy(x => x.near).Where(x => x.near < 3f).Take(6))
            {
                x.rd.enabled = false; yield return null; yield return null;
                yield return Shot($"off_{x.rd.name.Replace(' ', '_').Replace(',', '_')}", $"FORCED: '{Path42(x.rd.transform)}' switched off (its renderer)");
                x.rd.enabled = true; yield return null;
            }
            foreach (var x in rows) if (x.rd.name.StartsWith("Snow prints")) x.rd.enabled = false;
            yield return null; yield return null;
            yield return Shot("off_all_new_snow_prints_renderers", "FORCED: every new 'Snow prints' renderer (tiles and sheets) switched off; the ground chunks still hide their points under them");
            foreach (var x in rows) if (x.rd) x.rd.enabled = true;
            if (sp) { sp.SetDrawn(false); yield return Seconds(0.5f); yield return Shot("fine_layer_off", "FORCED: SnowPrints.SetDrawn(false): the fine layer off, the chunks draw their own points again"); sp.SetDrawn(true); yield return Seconds(0.5f); }
            var Nn = new Vector3(27f, 0f, -146f); var Ss = new Vector3(27f, 0f, -164f); var look = P;
            yield return Walk42(Line(pl.position, Nn), 40f, "to the north side", false); yield return Shot("from_the_north", "about 10 m north-east of the foot, looking at it", look);
            yield return Walk42(Line(pl.position, new Vector3(37f, 0f, -155f)), 40f, "east again", false); yield return Walk42(Line(pl.position, Ss), 40f, "to the south side", false); yield return Shot("from_the_south", "about 10 m south-east of the foot, looking at it", look);
            var hb = r.HullBodyAt; var way = r.WayOnFoot(pl.position, hb);
            if (way != null) { var pts = Thin42(way, 0.5f); pts[pts.Count - 1] = hb; yield return Walk42(pts, 120f, "to the hull", false); }
            var all = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(x => x && x.enabled && x.gameObject.activeInHierarchy && x.name.StartsWith("Snow prints")).ToList(); int odd = 0;
            foreach (var rd in all)
            {
                var mf = rd.GetComponent<MeshFilter>(); var mesh = mf ? mf.sharedMesh : null; if (!mesh || !mesh.isReadable) continue; var vv = mesh.vertices; float worst = 0f; Vector3 wAt = rd.bounds.center; int step = Mathf.Max(1, vv.Length / 400);
                for (int i = 0; i < vv.Length; i += step) { var w = rd.transform.TransformPoint(vv[i]); float d = Off(w); if (!float.IsNaN(d) && Mathf.Abs(d) > Mathf.Abs(worst)) { worst = d; wAt = w; } }
                if (Mathf.Abs(worst) > 0.25f || rd.bounds.size.y > 1.2f) { odd++; if (odd <= 20) Say($"    off the ground: '{rd.name}' {rd.bounds.size.x:0.0} x {rd.bounds.size.y:0.00} x {rd.bounds.size.z:0.0} m, centre {P42(rd.bounds.center)}, {worst:+0.00;-0.00} m off the ground collider at {P42(wAt)}"); }
            }
            Say($"  fine snow pieces drawn now (he walked east, to the foot, and to the hull): {all.Count}; standing more than 0.25 m off the ground collider or over 1.2 m tall: {odd}");
            GateInput.End(); Say($"RESULT cw42panel seed {T.Seed}: {shot} stills"); Done(0);
        }

        // ================= cw42: the seed 2 way proof =================
        static IEnumerator Run42()
        {
            yield return Up42(); var r = CrashWatchRig.I;
            if (r == null || !r.CrashLaid || WorldPlayer.I == null || !r.HullNightLaid) { Say($"the crash world did not come up (rig {(r ? "ok" : "none")}, hull night {(r && r.HullNightLaid)})"); Done(2); yield break; }
            Vector3 a = r.HullBodyAt, b = r.PileAt; const float cell = 0.25f;
            Say($"=== OFFICE-WAY-42 the way from his hull place to the wood pile, seed {T.Seed} (build 69ea87f19 + office test) ===");
            Say($"  his place {P42(a)} {W42(a)} in {r.HullPart}; the pile {P42(b)} {W42(b)}; straight {Flat(b - a).magnitude:0.0} m");
            var crate = Find41(site42, "DEB_Mid_Crate1"); var seatsR = Find41(site42, "DEB_Mid_SeatsR"); var seatsL = Find41(site42, "DEB_Mid_SeatsL");
            foreach (var t in new[] { crate, seatsR, seatsL }) if (t) { var c = t.GetComponentInChildren<Collider>(); var m = c ? c.bounds.center : t.position; Say($"  {t.name}: middle {W42(m)}; nearest to the straight line {SegD42(a, b, m):0.00} m"); }
            // cw34's box: the two points + 5 m; cw33's square: 24 m about the middle
            var box = Rect.MinMaxRect(Mathf.Min(a.x, b.x) - 5f, Mathf.Min(a.z, b.z) - 5f, Mathf.Min(a.x, b.x) - 5f + Mathf.Min(240, Mathf.CeilToInt((Mathf.Abs(a.x - b.x) + 10f) / cell)) * cell, Mathf.Min(a.z, b.z) - 5f + Mathf.Min(240, Mathf.CeilToInt((Mathf.Abs(a.z - b.z) + 10f) / cell)) * cell);
            Say($"  cw34's box (WayOnFoot): x {box.xMin:0.00} to {box.xMax:0.00}, z {box.yMin:0.00} to {box.yMax:0.00}; cw33's square: x {(a.x + b.x) * 0.5f - 12f:0.00} to {(a.x + b.x) * 0.5f + 12f:0.00}, z {(a.z + b.z) * 0.5f - 12f:0.00} to {(a.z + b.z) * 0.5f + 12f:0.00}");
            var g33 = new Grid42(); yield return MakeGrid42(r, (a.x + b.x) * 0.5f - 12f, (a.z + b.z) * 0.5f - 12f, 96, 96, g33);
            var g34 = new Grid42(); int extra = 28; yield return MakeGrid42(r, box.xMin - extra * cell, box.yMin - extra * cell, Mathf.RoundToInt(box.width / cell) + 2 * extra, Mathf.RoundToInt(box.height / cell) + 2 * extra, g34);
            List<Vector3> best = null;
            foreach (var (nm, g, bx) in new (string, Grid42, Rect?)[] { ("cw33's 24 m square, cw33's grid", g33, null), ("cw33's grid cut to cw34's box", g33, box), ("cw34's own box and grid", g34, box), ("cw34's grid widened by 7 m each side", g34, null) })
                foreach (bool world in new[] { false, true })
                    foreach (bool corner in new[] { true, false })
                    {
                        if (!corner && world) continue;
                        var w = Flood42(g, a, b, bx, world, corner, out int reach, out float near, out string why);
                        Say($"  {nm}, {(world ? "the wreck AND the world's fixed things" : "the wreck alone")}{(corner ? "" : ", diagonals past a taken corner ALLOWED")}: {(w != null ? $"a WAY of {Len42(w):0.0} m" : "NO way (" + why + ")")}; {reach} cells reached, the nearest {near:0.00} m from the pile");
                        if (w != null && best == null && !world && corner && bx == null && g == g33) best = w;
                    }
            { bool keep = CrashWatchRig.WayIgnoresWorld; var w1 = r.WayOnFoot(a, b); CrashWatchRig.WayIgnoresWorld = true; var w0 = r.WayOnFoot(a, b); CrashWatchRig.WayIgnoresWorld = keep;
              Say($"  the game's own WayOnFoot now: {(w1 != null ? "a way" : "NO way")}; with the world's things ignored: {(w0 != null ? "a way" : "NO way")}"); }
            Say("  the corner rule: cw33 (CwProbeWay.cs) refuses a diagonal step past a taken corner, the same line as WayOnFoot");
            if (best == null) { Say("  cw33's flood found no way on this build: nothing to walk"); Say($"RESULT cw42 seed {T.Seed}: measured, no way"); Done(0); yield break; }
            // the way point by point, its bounds against cw34's box
            float mnx = best.Min(p => p.x), mxx = best.Max(p => p.x), mnz = best.Min(p => p.z), mxz = best.Max(p => p.z);
            Say($"  cw33's way, {best.Count} cells, {Len42(best):0.0} m: x {mnx:0.00} to {mxx:0.00}, z {mnz:0.00} to {mxz:0.00}; outside cw34's box: {(mnx < box.xMin ? $"WEST by {box.xMin - mnx:0.00} m " : "")}{(mxx > box.xMax ? $"EAST by {mxx - box.xMax:0.00} m " : "")}{(mnz < box.yMin ? $"SOUTH by {box.yMin - mnz:0.00} m " : "")}{(mxz > box.yMax ? $"NORTH by {mxz - box.yMax:0.00} m " : "")}{(mnx >= box.xMin && mxx <= box.xMax && mnz >= box.yMin && mxz <= box.yMax ? "nowhere" : "")}");
            for (int i = 0; i < best.Count; i += 8) Say("    " + string.Join("  ", best.Skip(i).Take(8).Select((p, j) => $"{i + j}:({p.x:0.00}, {p.z:0.00}){(box.Contains(new Vector2(p.x, p.z)) ? "" : "*")}")));
            Say("    (* = outside cw34's box)");
            // the narrowest place for a real body: at each cell, the widest radius the wreck rule leaves free (0.20 to 0.60 m)
            float minR = 9f; int minK = -1; string minBy = "";
            for (int i = 0; i < best.Count; i++)
            {
                float fr = 0.19f; Collider hit = null; for (float rr = 0.20f; rr <= 0.605f; rr += 0.01f) { hit = Block42(r, best[i], rr); if (hit) break; fr = rr; }
                if (fr < minR) { minR = fr; minK = i; minBy = hit ? hit.name : "-"; }
            }
            var cc = T.Player.transform.GetComponent<CharacterController>();
            Say($"  the narrowest place on cw33's way: point {minK} {P42(best[minK])} {W42(best[minK])}: free to a radius of {minR:0.00} m (a gap of {2f * minR:0.00} m if centred; the cell may sit off-centre), next taken by {minBy}; his body: radius {cc.radius:0.00} + skin {cc.skinWidth:0.00} = {cc.radius + cc.skinWidth:0.00} m ({2f * (cc.radius + cc.skinWidth):0.00} m wide); the rule's body 0.30 m");
            // walks: 5 from his place to the pile along cw33's way, back along it in between
            Noon42(); Time.captureFramerate = 30; yield return Seconds(1f); GateInput.Begin(); yield return null; yield return GateInput.Click(); yield return null;
            var pl = T.Player.transform; var pts = Thin42(best); var back = new List<Vector3>(pts); back.Reverse();
            { var cc0 = pl.GetComponent<CharacterController>(); cc0.enabled = false; pl.position = a + Vector3.up * 0.1f; cc0.enabled = true; yield return Seconds(0.5f); Say("  FORCED: put at his hull place to start the walks (a measuring test: the trip in from the wake spot ran him into the fire, he burned, and a death stops the world on this build)"); } Say($"  at his place: {(Flat(pl.position - a).magnitude < 0.8f ? "there" : "NOT there, " + go30Why)} ({Flat(pl.position - a).magnitude:0.0} m off)");
            int ok = 0, heldN = 0;
            for (int i = 0; i < 5; i++)
            {
                if (Flat(pl.position - a).magnitude > 0.8f) { yield return GateInput.LookAt(T.Camera, a + Vector3.up * 1.2f, 1f, 120); yield return Walk42(back, 40f, $"back to his place {i}", false); if (Flat(pl.position - a).magnitude > 0.8f) { yield return Go32(a, 0.5f, 60f); } }
                yield return GateInput.LookAt(T.Camera, pts[Mathf.Min(1, pts.Count - 1)] + Vector3.up * 1.2f, 1f, 120);
                yield return Walk42(pts, 40f, $"walk {i + 1}", false);
                if (walkThrough42) ok++; heldN += walkHeld42;
                Say($"  walk {i + 1} his place -> the pile, W and the mouse: {(walkThrough42 ? "ARRIVED" : "NOT arrived")} in {walkS42:0.0} s, held {walkHeld42} times, the way lost {walkSkip42 - walkPinch42} times (ground only), not closing while touching {walkPinch42} times; nearest the nose spots {walkNose42:0.00} m{(walkNose42 > 0.6f ? " (NOT a test of the nose)" : "")}; he ends {Flat(pl.position - b).magnitude:0.0} m from the pile");
                { int kb = 0; float bd = 1e9f; for (int q = 0; q < back.Count; q++) { float dq = Flat(back[q] - pl.position).magnitude; if (dq < bd) { bd = dq; kb = q; } } yield return GateInput.LookAt(T.Camera, back[Mathf.Min(kb + 1, back.Count - 1)] + Vector3.up * 1.2f, 1f, 120); }   // 12-25: turn to the way back first (facing exactly away, the aim never turned him)
                yield return Walk42(back, 40f, $"back {i + 1}", false);
                Say($"  back {i + 1} the pile -> his place: {(walkThrough42 ? "ARRIVED" : "NOT arrived")} in {walkS42:0.0} s, held {walkHeld42} times");
            }
            GateInput.End();
            Say($"RESULT cw42 seed {T.Seed}: {ok} of 5 walks along cw33's way arrived at the pile; held {heldN} times");
            Done(0);
        }
        static float Len42(List<Vector3> w) { float l = 0f; for (int i = 1; i < w.Count; i++) l += Flat(w[i] - w[i - 1]).magnitude; return l; }
        static float SegD42(Vector3 a, Vector3 b, Vector3 p) { var ab = Flat(b - a); float t = Mathf.Clamp01(Vector3.Dot(Flat(p - a), ab) / Mathf.Max(1e-4f, ab.sqrMagnitude)); return Flat(a + ab * t - p).magnitude; }

        // ================= cw43: the nose spot on seed 1, with a lath =================
        static void Body43(string when)
        {
            var pl = T.Player.transform; var cc = pl.GetComponent<CharacterController>(); var wf = W;
            string piece = "-";
            if (wf != null && wf.Live != null)
            {
                var tw = wf.GetType().GetMethod("TwinOf")?.Invoke(wf, new object[] { wf.Live }) as Component; var col = tw ? tw.GetComponent<CapsuleCollider>() : null; // by reflection: the hold's assembly is not referenced here
                piece = col ? $"the {wf.Live.Name}'s collider {col.GetType().Name}: enabled {col.enabled}, trigger {col.isTrigger}, layer {LayerMask.LayerToName(col.gameObject.layer)}, its rigidbody kinematic {(col.attachedRigidbody ? col.attachedRigidbody.isKinematic.ToString() : "none")}; ignores his controller {Physics.GetIgnoreCollision(col, cc)}; layers collide {!Physics.GetIgnoreLayerCollision(col.gameObject.layer, cc.gameObject.layer)}; its box {col.bounds.size.x:0.00} x {col.bounds.size.y:0.00} x {col.bounds.size.z:0.00}, its middle {Flat(col.bounds.center - pl.position).magnitude:0.00} m from him"
                                 : "the piece in the hands has no collider twin";
            }
            Say($"  BODY {when}: at {P42(pl.position)}; controller radius {cc.radius:0.000}, skin {cc.skinWidth:0.000} (width with skin {2f * (cc.radius + cc.skinWidth):0.00} m), height {cc.height:0.000}, centre ({cc.center.x:0.00}, {cc.center.y:0.00}, {cc.center.z:0.00}), step {cc.stepOffset:0.00}, slope {cc.slopeLimit:0}, overlap recovery {cc.enableOverlapRecovery}, layer {LayerMask.LayerToName(cc.gameObject.layer)}, excludeLayers {cc.excludeLayers.value}, includeLayers {cc.includeLayers.value}, detectCollisions {cc.detectCollisions}; hands {(wf != null ? wf.Hands.Count : -1)}; {piece}");
        }
        static IEnumerator Run43()
        {
            yield return Up42(); var r = CrashWatchRig.I;
            if (r == null || !r.CrashLaid || WorldPlayer.I == null || !r.HullNightLaid) { Say($"the crash world did not come up (rig {(r ? "ok" : "none")}, hull night {(r && r.HullNightLaid)})"); Done(2); yield break; }
            Vector3 a = r.HullBodyAt, b = r.PileAt; var spots = new[] { new Vector3(-22.8f, 0f, -151.7f), new Vector3(-22.6f, 0f, -152.3f), new Vector3(-22.7f, 0f, -151.9f), new Vector3(-24.3f, 0f, -153.1f) };
            for (int i = 0; i < spots.Length; i++) spots[i].y = r.StandY(spots[i].x, spots[i].z);
            Say($"=== OFFICE-NOSE-43 the nose spot, seed {T.Seed} (build 69ea87f19 + office test) ===");
            Say($"  his place {P42(a)} {W42(a)} in {r.HullPart}; the pile {P42(b)} {W42(b)}; straight {Flat(b - a).magnitude:0.0} m; the reported stick spots: {string.Join(", ", spots.Select(s => P42(s) + " " + W42(s)))}");
            // the gap at the spot: from (-22.8, -151.7), the free run across between HULL_Nose and the bank, at the knee, chest and head
            foreach (var s in spots.Take(1).Concat(spots.Skip(3)))
            {
                var near = Physics.OverlapSphere(s + Vector3.up, 3f, ~0, QueryTriggerInteraction.Ignore).Where(c => c.name.Contains("HULL") || c.name.StartsWith("COL_") || c.name.StartsWith("BERM_")).Select(c => c.name).Distinct();
                Say($"  within 3 m of {P42(s)}: {string.Join(", ", near)}");
                float bestW = 99f; int bestA = 0; string ends = "";
                for (int ang = 0; ang < 180; ang += 5)
                {
                    var d = Quaternion.Euler(0f, ang, 0f) * Vector3.forward; float lo = 0f, hi = 0f; string e1 = "-", e2 = "-";
                    for (float m = 0f; m < 3f; m += 0.02f) { var c = Hit43(s - d * m); if (c) { lo = m; e1 = c.name; break; } lo = 3f; }
                    for (float m = 0f; m < 3f; m += 0.02f) { var c = Hit43(s + d * m); if (c) { hi = m; e2 = c.name; break; } hi = 3f; }
                    if (lo + hi < bestW) { bestW = lo + hi; bestA = ang; ends = $"{e1} | {e2}"; }
                }
                Say($"  the narrowest line through {P42(s)}: {bestW:0.00} m free from the knee to the head, at {bestA} deg from north, between {ends}; his body 0.78 m wide with the skin");
            }
            var wf = W; var pl = T.Player.transform; var cc = pl.GetComponent<CharacterController>();
            Say("  THE LATH, from the code (69ea87f19): the wreck laths are hosted pieces made by HoldRig.NewPiece, which sets Physics.IgnoreCollision(piece, his controller) once. WoodFireRig.HoldTake turns the piece's collider on when he takes it (t.Col.enabled = true); Stow turns it off for the lower pieces of an armful; the rest rule turns it off and on for a dragged piece. Unity forgets an IgnoreCollision pair when a collider is turned off, so the printout below is what holds in play.");
            Body43("before the walks, empty hands");
            var way = r.WayOnFoot(b, a); Say($"  the route rule's way from the pile to his place: {(way != null ? $"{Len42(way):0.0} m; it passes {way.Min(p => Flat(p - spots[0]).magnitude):0.00} m from (-22.8, -151.7)" : "NONE")}");
            if (way == null) way = new List<Vector3> { b, a };
            Noon42(); Time.captureFramerate = 30; yield return Seconds(1f); GateInput.Begin(); yield return null; yield return GateInput.Click(); yield return null;
            int ok = 0, heldN = 0, n = 0, lathOk = 0, lathHeld = 0;
            for (int i = 0; i < 14; i++)
            {
                bool lath = i < 10; var off = Vector3.Cross(Vector3.up, Flat(a - b).normalized) * ((i % 5) - 2) * 0.15f;
                // to the pile (the walk gate's mover), take a lath as the night gate does (TakeIntoHand), then walk back to his place
                { var tgt = b + Flat(a - b).normalized * 0.9f + off; var cc0 = pl.GetComponent<CharacterController>(); cc0.enabled = false; pl.position = new Vector3(tgt.x, T.Gen.Height(tgt.x, tgt.z) + 0.1f, tgt.z); cc0.enabled = true; yield return Seconds(0.4f); if (i == 0) Say("  FORCED: put at the pile before each walk (a measuring test, like Coder 6's placed tests; the walk itself is W and the mouse)"); }
                if (Flat(pl.position - b).magnitude > 2.5f) { Say($"  walk {i + 1}: he could not reach the pile ({go30Why}); skipped"); continue; }
                if (lath && wf.Hands.Count == 0) { var piece = r.PileWood.Where(p => p != null && !p.Held).OrderBy(p => Flat(p.Mid - pl.position).sqrMagnitude).FirstOrDefault(); bool tk = piece != null && wf.TakeIntoHand(piece); yield return Seconds(0.6f); if (!tk) Say($"  walk {i + 1}: the lath did not come into his hand"); }
                if (!lath && wf.Hands.Count > 0) { wf.SetDown(); yield return Seconds(0.6f); }
                if (i == 0 || i == 10) Body43(lath ? "with the lath in his hands, at the pile" : "hands empty again, at the pile");
                List<Vector3> pts;
                if (i % 2 == 0) pts = Thin42(way).Select(p => p + off).ToList();
                else { pts = new List<Vector3> { spots[0] + off, spots[1] + off, a }; }   // through the reported spot, toward (-22.6, -152.3), as Coder 3's bot went
                pts[pts.Count - 1] = a;
                yield return GateInput.LookAt(T.Camera, pts[0] + Vector3.up * 1.2f, 1f, 120);
                yield return Walk42(pts, 25f, $"walk {i + 1} ({(lath ? "lath" : "empty")})", true); n++;
                if (walkThrough42) ok++; heldN += walkHeld42; if (lath) { if (walkThrough42) lathOk++; lathHeld += walkHeld42; }
                if (lath && i == 0) Body43("after the first walk, the lath still in his hands");
                Say($"  walk {i + 1} the pile -> his place, {(lath ? "the LATH in his hands" : "hands EMPTY")}, {(i % 2 == 0 ? "along the route rule's way" : "through (-22.8, -151.7) toward (-22.6, -152.3)")}, {((i % 5) - 2) * 0.15f:+0.00;-0.00;0} m to the side: {(walkThrough42 ? "ARRIVED" : "NOT arrived")} in {walkS42:0.0} s, held {walkHeld42} times, the way lost {walkSkip42 - walkPinch42} times (ground only), not closing while touching {walkPinch42} times; nearest the nose spots {walkNose42:0.00} m{(walkNose42 > 0.6f ? " (NOT a test of the nose)" : "")}; ends at {P42(pl.position)}, {Flat(a - pl.position).magnitude:0.0} m from his place; hands {wf.Hands.Count}");
            }
            GateInput.End();
            Say($"RESULT cw43 seed {T.Seed}: with the lath {lathOk} of 10 arrived, held {lathHeld} times; in all {ok} of {n} arrived, held {heldN} times");
            Done(0);
        }
        static Collider Hit43(Vector3 p)
        {
            foreach (var c in Physics.OverlapCapsule(p + Vector3.up * 0.3f, p + Vector3.up * 1.75f, 0.02f, ~0, QueryTriggerInteraction.Ignore))
                if (c.name.Contains("HULL") || c.name.StartsWith("COL_") || c.name.StartsWith("BERM_") || c.name.StartsWith("DEB_")) return c;
            return null;
        }
    }
}
