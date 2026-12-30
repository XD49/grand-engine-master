using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // TRAP-CHECK (12-30): can he get away from a place? cw40's bot stood fast 126 times at one spot on the mid hull, whatever way it pressed. He is set down there on every floor there is, then W is held
    // for 2.5 s in 16 directions, walking; and where that leaves him within 0.8 m in all 16, again with Space tapped. -cwTrap <x> <z> [y]: with y, there and nowhere else, whether the free-standing test likes it or not
    static partial class CwProbe
    {
        static bool CwTrap => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwTrap") >= 0 || CwRoofs;
        static bool CwRoofs => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwRoofs") >= 0;
        // -cwWallWatch (any check): the frame he comes to stand with the wreck close on both sides of his middle line (nearer than his own radius), his last steps are written down
        static readonly bool wallWatch = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwWallWatch") >= 0; static readonly List<string> wallSteps = new List<string>(); static bool inWall; static int inWallN;
        static void WallWatch()
        {
            if (!wallWatch || T == null || !T.Player || Time.timeScale == 0f) return; var pl = T.Player; var me = pl.transform.position; string act = pl.TryGetComponent(out GE.Survival.Move.MoveAct ma) ? ma.Now.ToString() : "-";
            wallSteps.Add($"t {Time.time:0.00} ({me.x:0.00}, {me.y:0.00}, {me.z:0.00}) {act}"); if (wallSteps.Count > 60) wallSteps.RemoveAt(0);
            bool bf = Physics.queriesHitBackfaces; Physics.queriesHitBackfaces = true; bool now = false; string side = "";
            bool Near(Vector3 d, out string n) { n = ""; foreach (var h in Physics.RaycastAll(me + Vector3.up, d, 0.24f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pl.transform) && h.collider.name != "body keep-out" && !h.collider.GetComponentInParent<GE.Survival.Swarm.SwarmRig>() /* a machine against him is not a wall (30 Dec: ten false readings) */) { n = $"{h.collider.name} {h.distance:0.00}"; return true; } return false; }
            for (int k = 0; k < 8 && !now; k++) { var d = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward; if (Near(d, out var a) && Near(-d, out var b)) { now = true; side = a + " | " + b; } }
            Physics.queriesHitBackfaces = bf; if (now && !inWall) { inWallN++; Say($"  IN A WALL ({inWallN}): {side}; his last steps:"); for (int i = Mathf.Max(0, wallSteps.Count - 60); i < wallSteps.Count; i += i < wallSteps.Count - 12 ? 6 : 1) Say("  IN A WALL    " + wallSteps[i]); }
            inWall = now;
        }
        static IEnumerator KeysUp() { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.KeysDead && UnityEditor.EditorApplication.timeSinceStartup - w0 < 600) yield return null; }
        // -cwRoofs <hull name>: set down all over its top, W held 4 s in 8 directions with Space tapped in every other one: does he ever end inside its wall?
        static IEnumerator RunRoofs()
        {
            var ar = System.Environment.GetCommandLineArgs(); int ir = System.Array.IndexOf(ar, "-cwRoofs"); string hull = ar[ir + 1]; bool dense = ar.Length > ir + 3 && float.TryParse(ar[ir + 2], NumberStyles.Float, CultureInfo.InvariantCulture, out _); float dx = 0f, dz = 0f; if (dense) { dx = float.Parse(ar[ir + 2], CultureInfo.InvariantCulture); dz = float.Parse(ar[ir + 3], CultureInfo.InvariantCulture); } float step = dense ? 0.3f : 1.5f, leg = dense ? 1.8f : 4f; /* with x z: every 0.3 m within 1.6 m of there */ yield return KeysUp(); In5.Begin(); CrashWatchPatrol.ProbeOff = true; var pl = T.Player; Physics.SyncTransforms();
            Collider hc = null; foreach (var c in Object.FindObjectsByType<Collider>()) if (c.name == hull && c.enabled) hc = c; if (!hc) { Say($"RESULT cwRoofs: 1 FAILED: no {hull}"); Done(1); yield break; }
            var b = hc.bounds; var starts = new List<Vector3>(); for (float x = b.min.x + 0.5f; x < b.max.x; x += step) for (float z = b.min.z + 0.5f; z < b.max.z; z += step) if ((!dense || new Vector2(x - dx, z - dz).magnitude < 1.6f) && hc.Raycast(new Ray(new Vector3(x, b.max.y + 1f, z), Vector3.down), out var h, b.size.y + 2f) && h.normal.y > (dense ? 0.5f : 0.7f) && h.point.y > b.min.y + 1.5f) starts.Add(h.point);
            Say($"=== ROOFS seed {T.Seed} {hull}: {starts.Count} places on top"); int held = 0, runs = 0; bool sp = false; var cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); int ifz = System.Array.IndexOf(ar, "-cwFuzz"); if (ifz >= 0) { yield return RunFuzz(hull, starts, int.Parse(ar[ifz + 1]), dx, dz, cold); yield break; }
            for (int i = 0; i < starts.Count; i++) for (int k = i % 2; k < 8; k += 2)
            {
                float yaw = k * 45f; bool jump = (i / 2 + k / 2) % 2 == 0; pl.Teleport(starts[i] + Vector3.up * 0.05f, yaw); T.Camera.ResetView(yaw); yield return Seconds(0.2f); if (cold) { cold.Hold = true; cold.Warmth = cold.Health = 100f; } wallSteps.Clear(); runs++; float t = Time.time; In5.Hold(Key.W, true);
                while (Time.time - t < leg) { if (jump) { bool want = Mathf.Repeat(Time.time - t, 0.9f) is > 0.3f and < 0.45f; if (want != sp) { sp = want; In5.Hold(Key.Space, sp); } } In5.Tick(); yield return null; }
                In5.Hold(Key.W, false); if (sp) { sp = false; In5.Hold(Key.Space, false); } In5.Tick(); yield return Seconds(0.3f); if (inWall) { held++; Say($"  HELD: from ({starts[i].x:0.0}, {starts[i].y:0.0}, {starts[i].z:0.0}) toward {yaw:0} deg, jumping {jump}: he ends in the wall at {pl.transform.position}"); }
            }
            Say($"RESULT cwRoofs seed {T.Seed} {hull}: {(held == 0 && runs > 0 ? "PASS" : $"{held} FAILED")}: {held} of {runs} walks end inside its wall; he was in a wall {inWallN} times; set back by the wall net {CrashWatchRig.I.WallOuts} times (switch {(CrashWatchRig.WallOutOn ? "on" : "off")})"); In5.End(); Done(held == 0 && runs > 0 ? 0 : 1);
        }
        // -cwFuzz <n>: from those places on the roof, n walks of 7 s with a new heading every 0.25 to 0.9 s, running or not, jumping or not, always turned back toward the place: how a hunted player scrambles. Seeded
        static IEnumerator RunFuzz(string hull, List<Vector3> starts, int n, float dx, float dz, GE.Survival.FireScene.ColdBody cold)
        {
            var pl = T.Player; var rnd = new System.Random(7); float R() => (float)rnd.NextDouble(); int held = 0, done = 0; var r = CrashWatchRig.I; CrashWatchPatrol.ProbeOff = true; CrashWatchPatrol.Lay(r); yield return null; if (starts.Count == 0) { Say("RESULT cwFuzz: 1 FAILED: no place on the roof"); Done(1); yield break; }
            for (int i = 0; i < n; i++)
            {
                var s0 = starts[rnd.Next(starts.Count)]; float yaw = R() * 360f; pl.Teleport(s0 + Vector3.up * 0.05f, yaw); T.Camera.ResetView(yaw); wallSteps.Clear(); yield return Seconds(0.15f); if (cold) { cold.Hold = true; cold.Warmth = cold.Health = 100f; } float t = Time.time, next = 0f; bool jump = false, run = false, slow = i % 2 == 1; /* every other walk: small steps to a point, as one who looks for a thing under him (cw40 came into the wall so) */ float goA = R() * 360f, goM = R() * 1.6f; In5.Hold(Key.W, true); int net0 = r.WallOuts;
                while (Time.time - t < 7f)
                {
                    if (slow)
                    {
                        var me = pl.transform.position; var go = new Vector3(dx, 0f, dz) + Quaternion.Euler(0f, goA, 0f) * Vector3.forward * goM; var to = Flat(go - me); if (to.magnitude < 0.3f) { goA = R() * 360f; goM = R() * 1.6f; }
                        yaw = Mathf.MoveTowardsAngle(yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 180f * Time.deltaTime); T.Camera.ResetView(yaw); if (Time.time > next) { jump = !jump; next = Time.time + (jump ? 0.06f + R() * 0.2f : 0.05f + R() * 0.25f); } In5.Hold(Key.W, jump);
                    }
                    else if (Time.time > next) { next = Time.time + 0.25f + R() * 0.65f; var me = pl.transform.position; float home = Mathf.Atan2(dx - me.x, dz - me.z) * Mathf.Rad2Deg; yaw = new Vector2(dx - me.x, dz - me.z).magnitude > 1.2f ? home + (R() - 0.5f) * 90f : R() * 360f; T.Camera.ResetView(yaw); jump = R() < 0.4f; bool wr = R() < 0.4f; if (wr != run) { run = wr; In5.Hold(Key.LeftShift, run); } In5.Hold(Key.Space, jump); }
                    In5.Tick(); yield return null;
                }
                In5.Hold(Key.W, false); In5.Hold(Key.Space, false); In5.Hold(Key.LeftShift, false); In5.Tick(); yield return Seconds(1.2f); done++;
                if (inWall && r.InWreckWall(pl.transform.position)) { held++; Say($"  HELD: walk {i} from ({s0.x:0.0}, {s0.y:0.0}, {s0.z:0.0}): he ends in the wall at {pl.transform.position:0.00}"); } else if (r.WallOuts > net0) Say($"  set back by the net in walk {i}: {r.WallOutNote}");
            }
            Say($"RESULT cwFuzz seed {T.Seed} {hull}: {(held == 0 && done > 0 ? "PASS" : $"{held} FAILED")}: {held} of {done} scrambles end inside its wall; he was in a wall {inWallN} times; pieces between the skins {r.WallSolidN}; set back by the net {r.WallOuts} times"); In5.End(); Done(held == 0 && done > 0 ? 0 : 1);
        }
        static IEnumerator RunTrap()
        {
            if (CwRoofs) { yield return RunRoofs(); yield break; }
            var ar = System.Environment.GetCommandLineArgs(); int ix = System.Array.IndexOf(ar, "-cwTrap"); float x = float.Parse(ar[ix + 1], CultureInfo.InvariantCulture), z = float.Parse(ar[ix + 2], CultureInfo.InvariantCulture);
            yield return KeysUp(); In5.Begin(); CrashWatchPatrol.ProbeOff = true; var pl = T.Player; var r = CrashWatchRig.I; Physics.SyncTransforms();
            var floors = new List<float>(); foreach (var h in Physics.RaycastAll(new Vector3(x, r.GroundY(x, z) + 12f, z), Vector3.down, 14f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pl.transform.root) && h.collider.name != "body keep-out" && r.StandFree(x, h.point.y, z, 1.7f, out _)) floors.Add(h.point.y);
            if (ar.Length > ix + 3 && float.TryParse(ar[ix + 3], NumberStyles.Float, CultureInfo.InvariantCulture, out float yy)) { floors.Clear(); floors.Add(yy); } int traps = 0; Say($"=== TRAP-CHECK seed {T.Seed} at ({x:0.0}, {z:0.0}): {floors.Count} floors he can stand on; the ground there {r.GroundY(x, z):0.00}");
            foreach (float y in floors)
            {
                if (r.StandFree(x + 1.5f, r.StandY(x + 1.5f, z), z, 1.7f, out _)) { pl.Teleport(new Vector3(x + 1.5f, r.StandY(x + 1.5f, z) + 0.05f, z), 0f); yield return Seconds(1f); } // a free place first, as in play
                pl.Teleport(new Vector3(x, y + 0.03f, z), 0f); yield return Seconds(1f); { var me = pl.transform.position; var on = new HashSet<string>(); foreach (var c in Physics.OverlapCapsule(me + Vector3.up * 0.35f, me + Vector3.up * 1.6f, 0.75f, ~0, QueryTriggerInteraction.Ignore)) if (!c.transform.IsChildOf(pl.transform)) on.Add(c.name); Say($"  set down at {y:0.00}, a second later at ({me.x:0.00}, {me.y:0.00}, {me.z:0.00}); round him: {string.Join(", ", on)}"); ShotOwn($"trap_{y:0.0}", "where he is held"); }
                {   // what stands round him: from his middle line out, at four heights, front and back faces: distance, lean of the face (0 = floor, 90 = wall, 180 = roof), b = seen from its back
                    bool bf = Physics.queriesHitBackfaces; Physics.queriesHitBackfaces = true; var me = pl.transform.position;
                    string Hit(Vector3 o, Vector3 d, float m) { string best = "-"; float bd = m; foreach (var h in Physics.RaycastAll(o, d, m, ~0, QueryTriggerInteraction.Ignore)) if (h.distance < bd && !h.collider.transform.IsChildOf(pl.transform) && h.collider.name != "body keep-out") { bd = h.distance; best = $"{h.distance:0.00}/{Vector3.Angle(h.normal, Vector3.up):0} {h.collider.name}"; } return best; }
                    Say($"  under his feet: {Hit(me + Vector3.up * 0.5f, Vector3.down, 6f)} (from 0.5 m up); over his head: {Hit(me + Vector3.up * 0.5f, Vector3.up, 8f)}");
                    foreach (float up in new[] { 0.05f, 0.4f, 1.0f, 1.6f }) { string s = ""; for (int k = 0; k < 16; k++) s += $" {k * 22.5f:0}:{Hit(me + Vector3.up * up, Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward, 1.5f)}"; Say($"  round him at {up:0.00} m:{s}"); }
                    Physics.queriesHitBackfaces = bf;
                }
                bool away = false; foreach (bool jump in new[] { false, true })
                {
                    if (away) break; int left = 0; float best = 0f; string row = "";
                    for (int k = 0; k < 16; k++)
                    {
                        float yaw = k * 22.5f; pl.Teleport(new Vector3(x, y + 0.03f, z), yaw); T.Camera.ResetView(yaw); yield return Seconds(0.3f); var a = pl.transform.position; float t = Time.time; In5.Hold(Key.W, true); bool sp = false;
                        while (Time.time - t < 2.5f) { if (jump) { bool want = Mathf.Repeat(Time.time - t, 0.8f) is > 0.3f and < 0.45f; if (want != sp) { sp = want; In5.Hold(Key.Space, sp); } } In5.Tick(); yield return null; }
                        In5.Hold(Key.W, false); if (sp) In5.Hold(Key.Space, false); In5.Tick(); yield return null; float m = Flat(pl.transform.position - a).magnitude; best = Mathf.Max(best, m); if (m > 0.8f) left++; row += $" {yaw:0}:{m:0.0}";
                    }
                    away = left > 0; Say($"  floor {y:0.00}, {(jump ? "W and Space" : "W alone")}: away in {left} of 16 directions, the furthest {best:0.0} m (deg:m{row})");
                }
                if (!away) traps++;
            }
            Say($"  set back by the wall net: {r.WallOuts} times (switch {(CrashWatchRig.WallOutOn ? "on" : "off")}): {r.WallOutNote}");
            Say($"RESULT cwTrap seed {T.Seed}: {(floors.Count > 0 && traps == 0 ? "PASS" : "1 FAILED")}: {traps} of {floors.Count} floors hold him"); In5.End(); Done(floors.Count > 0 && traps == 0 ? 0 : 1);
        }
    }
}
