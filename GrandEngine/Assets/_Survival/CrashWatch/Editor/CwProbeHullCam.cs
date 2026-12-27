using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // HULL-CAM-1 (Coder 5, the Lead's order 12-25): his own third-person camera inside the crash hull. -cwCam goes with -cw31 -cw38 (the director's own
    // start line, 20:00, the rifle lying). FORCED and said so: he is set down by teleport, the view is turned by setting the camera's yaw (no mouse).
    // Nothing is checked here against a limit but what the order names: never in a wall, his body not filling the picture, the floor 1 to 2 m ahead in view.
    //   ... -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw31 -cw38 -cwCam -cwCamTag before|after -cwSeed 1
    public static partial class CwProbe
    {
        static bool CwCam => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCam") >= 0;
        static string CamTag { get { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-cwCamTag"); return i >= 0 && i + 1 < a.Length ? a[i + 1] : "run"; } }
        static string camLines, camOpen;
        static void CamCheck(bool ok, string what) { Check22(ok, what); File.AppendAllText(camLines, $"  {(ok ? "ok  " : "FAIL")} {what}\n"); }
        static void CamSay(string s) { Say(s); File.AppendAllText(camLines, s + "\n"); }
        static bool CamMine(Collider c, Walker pl) => c.transform.IsChildOf(pl.transform) || c.name == "body keep-out";
        static bool CamLine(Vector3 a, Vector3 b, Walker pl, out RaycastHit hit, float shortBy = 0.05f)
        {
            hit = default; float len = (b - a).magnitude - shortBy; if (len <= 0f) return false; float best = 1e9f;
            foreach (var h in Physics.RaycastAll(a, (b - a).normalized, len, ~0, QueryTriggerInteraction.Ignore)) { if (CamMine(h.collider, pl) || h.distance >= best) continue; best = h.distance; hit = h; }
            return best < 1e8f;
        }
        // the camera's picture, by rays through a 16 x 9 grid: the share that ends on his own body, and the share that ends on something nearer than 0.3 m
        static void CamShares(Camera cam, Walker pl, out float body, out float near)
        {
            int nb = 0, nn = 0, n = 0;
            for (int j = 0; j < 9; j++) for (int i = 0; i < 16; i++)
            {
                var ray = cam.ViewportPointToRay(new Vector3((i + 0.5f) / 16f, (j + 0.5f) / 9f, 0f)); n++; float best = 1e9f; Collider bc = null;
                foreach (var h in Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Ignore)) { if (h.collider.name == "body keep-out" || h.distance >= best) continue; best = h.distance; bc = h.collider; }
                if (!bc) continue; if (bc.transform.IsChildOf(pl.transform)) nb++; else if (best < 0.3f) nn++;
            }
            body = nb / (float)n; near = nn / (float)n;
        }
        struct CamTurn { public bool Wall, FloorOk; public float Body, Near; public int Floor, FloorOf; }
        static CamTurn CamMeasure(string place, int k, float yaw, bool open)
        {
            var pl = T.Player; var fc = T.Camera; var cam = fc.Cam; var body = pl.transform.position; var cp = cam.transform.position; var yawQ = Quaternion.Euler(0f, yaw, 0f);
            var rel = Quaternion.Inverse(yawQ) * (cp - body); var e = cam.transform.eulerAngles; float pitch = Mathf.DeltaAngle(0f, e.x), roll = Mathf.DeltaAngle(0f, e.z), yawOff = Mathf.DeltaAngle(yaw, e.y);
            var t = new CamTurn(); var head = body + Vector3.up * 1.6f;
            t.Wall = CamLine(head, cp, pl, out var wh, 0.02f); CamShares(cam, pl, out t.Body, out t.Near);
            string fl = "";
            foreach (float d in new[] { 1.0f, 1.5f, 2.0f })
            {
                var at = body + yawQ * Vector3.forward * d + Vector3.up * 1.0f; float fy = float.NaN, best = 1e9f;
                foreach (var h in Physics.RaycastAll(at, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore)) { if (CamMine(h.collider, pl) || h.distance >= best) continue; best = h.distance; fy = h.point.y; }
                if (float.IsNaN(fy)) { fl += $" {d:0.0} m: no floor found;"; continue; }
                var p = new Vector3(at.x, fy + 0.03f, at.z);
                if (CamLine(body + Vector3.up * 1.2f, p + Vector3.up * 0.1f, pl, out var bh)) { fl += $" {d:0.0} m: behind {bh.collider.name}, not counted;"; continue; }
                t.FloorOf++; var vp = cam.WorldToViewportPoint(p); bool inPic = vp.z > 0f && vp.x > 0.03f && vp.x < 0.97f && vp.y > 0.03f && vp.y < 0.97f; bool hid = false; string by = "";
                { float len = (p - cp).magnitude - 0.08f, b2 = 1e9f; if (len > 0f) foreach (var h in Physics.RaycastAll(cp, (p - cp).normalized, len, ~0, QueryTriggerInteraction.Ignore)) { if (h.collider.name == "body keep-out" || h.distance >= b2) continue; b2 = h.distance; by = h.collider.transform.IsChildOf(pl.transform) ? "his body" : h.collider.name; hid = true; } }
                // beside his line too (0.4 m left and right): the floor in front of him is a patch, and on open ground his own body hides the point on his line
                bool seen = inPic && !hid; string how = seen ? "seen" : !inPic ? "out of the picture" : "hidden by " + by;
                foreach (float sx in new[] { -0.4f, 0.4f })
                {
                    if (seen) break; var q = p + yawQ * Vector3.right * sx; string sd = sx < 0f ? "left" : "right"; if (CamLine(body + Vector3.up * 1.2f, q + Vector3.up * 0.1f, pl, out var wq)) { how += $", {sd} behind {wq.collider.name}"; continue; }
                    var v2 = cam.WorldToViewportPoint(q); if (!(v2.z > 0f && v2.x > 0.03f && v2.x < 0.97f && v2.y > 0.03f && v2.y < 0.97f)) { how += $", {sd} out of the picture"; continue; }
                    bool h2 = false; float l2 = (q - cp).magnitude - 0.08f; if (l2 > 0f) foreach (var h in Physics.RaycastAll(cp, (q - cp).normalized, l2, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name != "body keep-out") { if (!h2) how += $", {sd} hidden by {(h.collider.transform.IsChildOf(pl.transform) ? "his body" : h.collider.name)}"; h2 = true; }
                    if (!h2) { seen = true; how = $"seen {(sx < 0f ? "0.4 m left" : "0.4 m right")} of his line (on it: {how})"; }
                }
                if (seen) t.Floor++; fl += $" {d:0.0} m: {how};";
            }
            t.FloorOk = t.FloorOf > 0 && t.Floor == t.FloorOf;
            string line = $"  {place}, turn {k * 45,3} deg: camera {rel.z:0.00} m ahead, {rel.x:0.00} m right, {rel.y:0.00} m over his feet; {new Vector2(rel.x, rel.z).magnitude:0.00} m from his axis; looks {pitch:0} deg down, rolled {roll:0}, turned {yawOff:0} from the asked view; boom {fc.DistNow:0.00} m, rise {fc.RiseNow:0.00}, side {fc.SideM:0.00}, slot {fc.SlotNow:0.00}, room {fc.RoomNow:0.00}, {(fc.RoomSideNow < 0f ? "left" : "right")} shoulder, a roof over him: {(fc.RoofNow ? "yes" : "no")}; a wall between his head and the camera: {(t.Wall ? "YES (" + wh.collider.name + ")" : "no")}; his body {t.Body * 100f:0}% of the picture, things nearer than 0.3 m {t.Near * 100f:0}%; the floor ahead:{fl}";
            CamSay(line);
            if (open) File.AppendAllText(camOpen, $"{place} turn {k * 45}: camera from his feet ({(cp - body).x:0.000}, {(cp - body).y:0.000}, {(cp - body).z:0.000}) m, angles ({e.x:0.00}, {e.y:0.00}, {e.z:0.00})\n");
            return t;
        }
        static IEnumerator CamPlace(string place, string file, Vector3 at, float yaw0, float pitch, bool stills, bool open, System.Action<int, int, int, int, float> sum)
        {
            var pl = T.Player; var fc = T.Camera; pl.Teleport(at + Vector3.up * 0.1f, yaw0); fc.Yaw = yaw0; fc.Pitch = pitch; fc.ResetClip(); yield return Seconds(3f);
            int wall = 0, floor = 0, floorOf = 0, big = 0; float maxBody = 0f;
            for (int k = 0; k < 8; k++)
            {
                float yaw = yaw0 + k * 45f; fc.Yaw = yaw; fc.Pitch = pitch; yield return Seconds(1.5f);
                var t = CamMeasure(place, k, yaw, open); if (t.Wall) wall++; if (t.FloorOf > 0) { floorOf++; if (t.FloorOk) floor++; } if (t.Body > 0.25f) big++; maxBody = Mathf.Max(maxBody, t.Body);
                if (stills) ShotOwn($"{file}_turn_{k * 45:000}", $"{CamTag}: his own camera as the game holds it, the game's own light, {O.Clock.Face}. FORCED: he was set down by teleport at {place} and the view turned {k * 45} degrees by setting the camera's yaw (view {pitch:0} deg down); nothing else is touched");
            }
            sum(wall, floor, floorOf, big, maxBody);
        }
        // round 4 (the Checker's check f2e0a0e6a: "walking by keys, how long the picture is blocked in a fast turn ... are still not run"). No stills, no checks that judge: lines for the reader
        // round 6 (the Lead 12-26, "aiming from the left shoulder"): at his hull place, the rifle in his hands, 16 turns; in each the camera settles 3 s, then he aims 2 s.
        // Read every frame of the aim: which shoulder the camera is on, a wall between his head and the camera, his own body on the crosshair's line, and whether the shot's line (muzzle to the crosshair's point) is stopped short
        // round 7: one line of the camera's state, for the trace of one aim turn
        // round 9: the game camera's own picture, as it stands (not moved), for the still of the bad aim turn
        static void CamStill(Camera cam, string name)
        {
            const int Wd = 1280, Ht = 720; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(outDir + $"{CamTag}_seed{seed}_{name}.png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            // round 10 (the Checker's note 2): what the middle of this very picture meets, and three lines to its right and below (the orange shape's place in the round 9 still)
            foreach (var (nm, vx, vy) in new[] { ("the middle", 0.5f, 0.5f), ("right of the middle (0.75, 0.5)", 0.75f, 0.5f), ("low right (0.7, 0.25)", 0.7f, 0.25f), ("low middle (0.5, 0.25)", 0.5f, 0.25f) })
            { var ry = cam.ViewportPointToRay(new Vector3(vx, vy, 0f)); CamSay($"    still {name}: {nm} meets {(Physics.Raycast(ry, out var sh, 80f, ~0, QueryTriggerInteraction.Ignore) ? $"{sh.collider.name} (under {(sh.collider.transform.root ? sh.collider.transform.root.name : "-")}) at {sh.distance:0.00} m" : "nothing within 80 m")}"); }
        }
        static string AimTrace(string when, FollowCamera fc, Walker pl)
        {
            var ct = fc.Cam.transform; var head = pl.transform.position + Vector3.up * 1.6f; var d = ct.position - head; bool wall = CamLine(head, ct.position, pl, out var hw, 0.02f);
            var pp = pl.transform.position; return $"    trace {Time.time:0.00} {when}: he at ({pp.x:0.000}, {pp.y:0.000}, {pp.z:0.000}) facing {pl.transform.eulerAngles.y:0.0}, view {fc.Yaw:0.0}/{fc.Pitch:0.0}; the camera {d.magnitude:0.00} m from his head, {Vector3.Dot(d, ct.right):0.00} m to its right of him, {Vector3.Dot(d, Vector3.up):0.00} m over his head; view angle {fc.Cam.fieldOfView:0}; shoulder {(fc.RoomSideNow < 0f ? "LEFT" : "right")} ({fc.RoomSideNow:0.00}); room {fc.RoomNow:0.00}; roof {fc.RoofNow}; a wall between: {(wall ? hw.collider.name + " at " + hw.distance.ToString("0.00") + " m from his head" : "none")}";
        }
        // round 7 (the Lead 27 December): his camera while he stands close against the snow bank in the hull's mouth, where he stops on seed 1. No key is held; the hang is Coder 6's
        static IEnumerator HullCamBank(Vector3 hb, float yawF, float p0)
        {
            var fc = T.Camera; var pl = T.Player; if (fc.Clip == null) { CamSay("  no clip part on the camera; not run"); yield break; }
            Collider bank = null; foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None)) if (c.name == "COL_BERM_Wedge_Nose_Open") bank = c;
            CamCheck(bank != null, "K0: the snow bank in the hull's mouth (COL_BERM_Wedge_Nose_Open) is there"); if (!bank) yield break;
            var places = new System.Collections.Generic.List<(string, Vector3)>();
            if (T.Seed == 1) { places.Add(("the stop going in (round 6)", new Vector3(-21.3f, 15.8f, -153.6f))); places.Add(("the stop going out (round 6)", new Vector3(-20.4f, 16.7f, -153.4f))); }
            { // on any seed: where a straight line from his hull place first meets the bank, 0.5 m before it and 0.5 m onto it
                var cen = bank.bounds.center; var dir = Flat(cen - hb).normalized; bool met = false; Vector3 at = default;
                for (float u = 0.4f; u < 2.4f; u += 0.3f) foreach (var h in Physics.RaycastAll(hb + Vector3.up * u, dir, 12f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider == bank && (!met || (h.point - hb).sqrMagnitude < (at - hb).sqrMagnitude)) { met = true; at = h.point; }
                CamSay($"  the bank: its middle {Flat(cen - hb).magnitude:0.0} m from his hull place; a straight line to it meets it: {met}");
                if (met) foreach (var (nm, off) in new[] { ("0.5 m before the bank, from his hull place", -0.5f), ("0.5 m onto the bank", 0.5f) })
                { var q = at + dir * off; if (Physics.Raycast(q + Vector3.up * 3f, Vector3.down, out var g, 8f, ~0, QueryTriggerInteraction.Ignore)) places.Add((nm, g.point)); else CamSay($"  no ground found for: {nm}"); }
            }
            int n = 0, wallN = 0, blockN = 0, swapN = 0; float wallMax = 0f, blockMax = 0f; var cb = Object.FindAnyObjectByType<ColdBody>(); int kept = 0; var fcl = Object.FindAnyObjectByType<GE.Survival.AnimMix.FreeClimber>();
            foreach (var (name, at) in places)
                for (int k = 0; k < 8; k++)
                {
                    pl = T.Player; fc = T.Camera; if (!pl || !fc || fc.Clip == null) { CamSay("  his body or camera is gone (the world began again?); the rest is not run"); yield break; }
                    float yaw = yawF + k * 45f; pl.Teleport(at + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = p0; fc.ResetClip(); yield return Seconds(1f); var stood = pl.transform.position;
                    int fr = 0, roofFr = 0, swaps = 0; float tw = 0f, tq = 0f, bodyMax = 0f, dMin = 9f, dMax = 0f, sgn = Mathf.Sign(fc.RoomSideNow); string wn = "";
                    for (float t0 = Time.time; Time.time - t0 < 2.5f;)
                    {
                        yield return null; fr++; float dt = Time.deltaTime; if (cb) { if (cb.Health < 60f || cb.Warmth < 60f) kept++; cb.Health = Mathf.Max(cb.Health, 60f); cb.Warmth = Mathf.Max(cb.Warmth, 60f); }
                        var head = pl.transform.position + Vector3.up * 1.6f; var ct = fc.Cam.transform; if (fc.RoofNow) roofFr++;
                        if (CamLine(head, ct.position, pl, out var hw, 0.02f)) { tw += dt; wn = hw.collider.name; }
                        CamShares(fc.Cam, pl, out float body, out float nr); if (nr > 0.25f) tq += dt; bodyMax = Mathf.Max(bodyMax, body);
                        float d = (ct.position - head).magnitude; dMin = Mathf.Min(dMin, d); dMax = Mathf.Max(dMax, d);
                        float sn = Mathf.Sign(fc.RoomSideNow); if (sn != sgn) { swaps++; sgn = sn; }
                    }
                    n++; if (tw > 0f) wallN++; if (tq > 0f) blockN++; if (swaps > 0) swapN++; wallMax = Mathf.Max(wallMax, tw); blockMax = Mathf.Max(blockMax, tq);
                    CamSay($"  bank, {name} ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}), turn {k * 45,3} deg from facing the fire ({fr} frames, no key): he moved {(pl.transform.position - stood).magnitude:0.00} m while standing{(fcl ? $", the climber {fcl.Now}" : "")}; a wall between his head and the camera for {tw:0.00} s{(wn != "" ? " (" + wn + ")" : "")}; more than a quarter of the picture nearer than 0.3 m for {tq:0.00} s; his body fills at the most {bodyMax:0.00} of the picture; the camera {dMin:0.00} to {dMax:0.00} m from his head; the camera says a roof in {roofFr} frames; {fc.SidesClosed(pl.transform.position + Vector3.up * 1.5f, 3f)} of 8 level ways closed within 3 m of his head; the roof rule's arm at the end {fc.RoofArmNow:0.00} m (-1 = not given; free arm {fc.RoofArmFree:0.00} m); shoulder changes {swaps}");
                }
            if (kept > 0) CamSay($"  FORCED: his health and warmth held at 60 in {kept} frames");
            CamCheck(wallN == 0, $"K1: standing close against the bank, never a wall between his head and the camera ({wallN} of {n} turns, the longest {wallMax:0.00} s)");
            CamCheck(blockN == 0, $"K2: standing close against the bank, never more than a quarter of the picture nearer than 0.3 m ({blockN} of {n} turns, the longest {blockMax:0.00} s)");
            CamCheck(swapN == 0, $"K3: standing still against the bank the camera does not change shoulder ({swapN} of {n} turns)");
        }
        static IEnumerator HullCamAim(Vector3 hb, float yawF, float p0)
        {
            var pat = CrashWatchPatrol.I; var fc = T.Camera; var pl = T.Player; if (fc.Clip == null) { CamSay("  no clip part on the camera; not run"); yield break; }
            if (!pat.HasRifle && pat.RifleLies) { pl.Teleport(pat.RifleAt + Vector3.up * 0.1f, yawF); yield return Seconds(0.5f); } bool took = pat.HasRifle || pat.TakeRifle(); yield return Seconds(1.5f); pat.ProbeHands(true); yield return Seconds(1f);
            var gun = pat.Gun; bool rifle = gun && gun.enabled && gun.FrameNow == GE.Survival.Loop.GunPlay.GunFrame.Rifle;
            CamSay($"  aim: FORCED by the probe: he is set down at the rifle and takes it (took {took}); in his hands: {rifle}; aim by the gate's own aim switch (not the mouse)");
            CamCheck(rifle, "A0: the rifle is in his hands for the aim turns; without it the lines below prove nothing"); if (!rifle) yield break;
            Transform muzzle = null; if (gun.Held) foreach (var t in gun.Held.GetComponentsInChildren<Transform>(true)) if (t.name == "muzzle") muzzle = t;
            var cb = Object.FindAnyObjectByType<ColdBody>(); int kept = 0;
            int[] turns = new int[2], aimed = new int[2], wallT = new int[2], bodyT = new int[2], shortT = new int[2], swapT = new int[2], blockT = new int[2]; float[] wallMax = new float[2], bodyMax = new float[2], shortMax = new float[2], blockMax = new float[2], headMin = { 9f, 9f };
            int traceK = -1; { var ar = System.Environment.GetCommandLineArgs(); int ti = System.Array.IndexOf(ar, "-cwCamAimTrace"); if (ti >= 0 && ti + 1 < ar.Length) int.TryParse(ar[ti + 1], out traceK); }
            for (int k = 0; k < 16; k++)
            {
                pl = T.Player; fc = T.Camera; if (!pl || !fc || fc.Clip == null) { CamSay("  his body or camera is gone (the world began again?); the rest is not run"); break; }
                if (traceK >= 0 && k != traceK && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamAimAll") < 0) continue; /* -cwCamAimAll: all 16 turns, the one turn traced */ GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; float yaw = yawF + k * 22.5f;
                pl.Teleport(hb + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = p0; fc.ResetClip(); yield return Seconds(2f);
                bool trace = k == traceK, stillDone = false; float twPre = 0f; string preN = ""; int tf = 0; // round 7: the last second before he aims, and one turn printed frame by frame
                for (float t0 = Time.time; Time.time - t0 < 1f;) { yield return null; if (CamLine(pl.transform.position + Vector3.up * 1.6f, fc.Cam.transform.position, pl, out var hp, 0.02f)) { twPre += Time.deltaTime; preN = hp.collider.name; } if (trace && tf++ % 6 == 0) CamSay(AimTrace("before aim", fc, pl)); }
                int side = fc.RoomSideNow < 0f ? 1 : 0; float sgn = Mathf.Sign(fc.RoomSideNow); turns[side]++;
                GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return Seconds(0.3f);
                int fr = 0, swaps = 0, aimFr = 0; float tw = 0f, tb = 0f, ts = 0f, tq = 0f, head = 9f, shortBy = 0f, aimD = 0f; string wallN = "", shortN = "";
                for (float t0 = Time.time; Time.time - t0 < 2f;)
                {
                    yield return null; fr++; float dt = Time.deltaTime; if (cb) { if (cb.Health < 60f || cb.Warmth < 60f) kept++; cb.Health = Mathf.Max(cb.Health, 60f); cb.Warmth = Mathf.Max(cb.Warmth, 60f); }
                    if (gun.Aiming) aimFr++; var ct = fc.Cam.transform; var headAt = pl.transform.position + Vector3.up * 1.6f;
                    if (CamLine(headAt, ct.position, pl, out var hw, 0.02f)) { tw += dt; wallN = hw.collider.name; if (trace && tw > 0.5f && !stillDone) { stillDone = true; CamStill(fc.Cam, $"aim_turn{k}_wall_on_the_line"); CamSay(AimTrace("STILL taken, the wall on the line for 0.5 s", fc, pl)); } }
                    CamShares(fc.Cam, pl, out _, out float nr); if (nr > 0.25f) tq += dt;
                    var vp = fc.Cam.WorldToViewportPoint(headAt); if (vp.z > 0f) head = Mathf.Min(head, new Vector2(vp.x - 0.5f, vp.y - 0.5f).magnitude);
                    // the crosshair's point: the first thing on the centre ray that is not his own; his own body nearer than that = his body on the crosshair's line
                    var ray = fc.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); float best = 200f, mine = 1e9f;
                    foreach (var h in Physics.RaycastAll(ray, 200f, ~0, QueryTriggerInteraction.Ignore)) { if (CamMine(h.collider, pl)) mine = Mathf.Min(mine, h.distance); else if (h.distance > 0.3f && h.distance < best) best = h.distance; }
                    if (mine < best) tb += dt; aimD = best; var aimPt = ray.GetPoint(best);
                    if (muzzle && CamLine(muzzle.position, aimPt, pl, out var hs, 0.05f)) { float sb = (aimPt - hs.point).magnitude; if (sb > 0.3f) { ts += dt; if (sb > shortBy) { shortBy = sb; shortN = hs.collider.name; } } }
                    float sn = Mathf.Sign(fc.RoomSideNow); if (sn != sgn) { swaps++; sgn = sn; }
                    if (trace && fr % 6 == 0) CamSay(AimTrace("aiming", fc, pl));
                    if (trace && !stillDone && Time.time - t0 >= 1.95f) { stillDone = true; CamStill(fc.Cam, $"aim_turn{k}_no_wall_at_the_end"); CamSay(AimTrace("STILL taken at the end of the aim, no wall on the line for 0.5 s", fc, pl)); }
                }
                GE.Survival.Loop.GunPlay.LoopGun.GateAim = false;
                if (aimFr > 0) aimed[side]++; if (tw > 0f) wallT[side]++; if (tb > 0f) bodyT[side]++; if (ts > 0f) shortT[side]++; if (swaps > 0) swapT[side]++; if (tq > 0f) blockT[side]++;
                wallMax[side] = Mathf.Max(wallMax[side], tw); bodyMax[side] = Mathf.Max(bodyMax[side], tb); shortMax[side] = Mathf.Max(shortMax[side], ts); blockMax[side] = Mathf.Max(blockMax[side], tq); headMin[side] = Mathf.Min(headMin[side], head);
                CamSay($"  aim at his hull place ({fc.SidesClosed(pl.transform.position + Vector3.up * 1.5f, 3f)} of 8 level ways closed within 3 m of his head), turn {k * 22.5f,5:0.0} deg, the camera on his {(side == 1 ? "LEFT " : "right")} shoulder when he begins ({fr} frames, aiming in {aimFr}): in the second before he aims a wall between his head and the camera for {twPre:0.00} s{(preN != "" ? " (" + preN + ")" : "")}; aiming: a wall between his head and the camera for {tw:0.00} s{(wallN != "" ? " (" + wallN + ")" : "")}; more than a quarter of the picture nearer than 0.3 m for {tq:0.00} s; his own body on the crosshair's line for {tb:0.00} s; his head at the nearest {head:0.00} of the picture's height from the crosshair; the crosshair's point {aimD:0.0} m away; the shot's line from the muzzle stopped more than 0.3 m short of it for {ts:0.00} s{(shortN != "" ? $" (by {shortN}, at the most {shortBy:0.0} m short)" : "")}; the camera changed shoulder {swaps} times while he aimed");
                yield return Seconds(0.3f);
            }
            if (kept > 0) CamSay($"  FORCED: his health and warmth held at 60 in {kept} frames");
            CamSay($"  aim, in all: on the right shoulder {turns[0]} turns, on the LEFT {turns[1]} turns; muzzle found: {muzzle != null}");
            CamCheck(aimed[0] + aimed[1] == turns[0] + turns[1], $"A1: he does aim in every turn ({aimed[0] + aimed[1]} of {turns[0] + turns[1]})");
            CamCheck(turns[1] > 0, $"A2: the camera is on his left shoulder in at least one turn ({turns[1]} of {turns[0] + turns[1]}); with none, nothing below is shown for the left shoulder");
            for (int sd = 1; sd >= 0; sd--)
            {
                string w = sd == 1 ? "LEFT" : "right"; if (turns[sd] == 0) continue;
                CamCheck(wallT[sd] == 0, $"A3 {w}: aiming from the {w} shoulder never a wall between his head and the camera ({wallT[sd]} of {turns[sd]} turns, the longest {wallMax[sd]:0.00} s)");
                CamCheck(bodyT[sd] == 0, $"A4 {w}: aiming from the {w} shoulder his own body is never on the crosshair's line ({bodyT[sd]} of {turns[sd]} turns, the longest {bodyMax[sd]:0.00} s; his head at the nearest {headMin[sd]:0.00} of the picture's height from the crosshair)");
                CamCheck(shortT[sd] == 0, $"A5 {w}: aiming from the {w} shoulder the shot's line from the muzzle is never stopped more than 0.3 m short of the crosshair's point ({shortT[sd]} of {turns[sd]} turns, the longest {shortMax[sd]:0.00} s)");
                CamCheck(swapT[sd] == 0, $"A6 {w}: beginning on the {w} shoulder the camera does not change shoulder while he aims ({swapT[sd]} of {turns[sd]} turns)");
                CamSay($"  not judged, {w}: more than a quarter of the picture nearer than 0.3 m while aiming in {blockT[sd]} of {turns[sd]} turns, the longest {blockMax[sd]:0.00} s");
            }
        }
        static IEnumerator HullCamNew(Vector3 hb, float yawF, float p0)
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var fc = T.Camera; var pl = T.Player; if (fc.Clip == null) { CamSay("  no clip part on the camera; not run"); yield break; }
            // 1: fast turns, the picture read EVERY frame: for how long is more than a quarter (and more than half) of it nearer than 0.3 m
            foreach (var (name, degS, keep) in new[] { ("fast turn 360 deg/s", 360f, true), ("flick 720 deg/s", 720f, true), ("fast turn 360 deg/s with roomKeepIn OFF (round 2)", 360f, false), ("flick 720 deg/s with roomKeepIn OFF (round 2)", 720f, false) })
            {
                pl = T.Player; fc = T.Camera; if (!pl || !fc || fc.Clip == null) { CamSay("  his body or camera is gone (the world began again?); the rest is not run"); yield break; }
                bool keep0 = fc.Clip.roomKeepIn; fc.Clip.roomKeepIn = keep0 && keep;
                pl.Teleport(hb + Vector3.up * 0.1f, yawF); fc.Yaw = yawF; fc.Pitch = p0; fc.ResetClip(); yield return Seconds(3f);
                int fr = 0, q = 0, h = 0, wall = 0, swaps = 0; float tq = 0f, th = 0f, run = 0f, maxRun = 0f, maxNear = 0f, t0 = Time.time, sgn = Mathf.Sign(fc.RoomSideNow), tw = 0f;
                for (float a = 0f; a < 1080f; a += degS * Time.deltaTime)
                {
                    fc.Yaw = yawF + a; yield return null; fr++; float dt = Time.deltaTime;
                    CamShares(fc.Cam, pl, out _, out float nr); maxNear = Mathf.Max(maxNear, nr);
                    if (nr > 0.25f) { q++; tq += dt; run += dt; maxRun = Mathf.Max(maxRun, run); } else run = 0f; if (nr > 0.5f) { h++; th += dt; }
                    if (CamLine(pl.transform.position + Vector3.up * 1.6f, fc.Cam.transform.position, pl, out _, 0.02f)) { wall++; tw += dt; }
                    float sn = Mathf.Sign(fc.RoomSideNow); if (sn != sgn) { swaps++; sgn = sn; }
                }
                float secs = Time.time - t0; fc.Clip.roomKeepIn = keep0;
                CamSay($"  {name}, three turns round at his hull place ({secs:0.0} s, {fr} frames, {secs / Mathf.Max(1, fr) * 1000f:0} ms a frame): more than a quarter of the picture nearer than 0.3 m in {q} frames ({tq:0.00} s in all, the longest stretch {maxRun:0.00} s), more than half in {h} frames ({th:0.00} s), the most {maxNear * 100f:0}%; a wall between his head and the camera in {wall} frames ({tw:0.00} s); the camera changed shoulder {swaps} times");
            }
            // 2 (round 5, the Lead 12-26): he walks by the keys (W held, the view turned to where he goes) out through the mouth and in again, three times.
            // "line": straight at the end, as round 4, once out and in, and where he stands still the probe says what is in front of him. "way": along the rig's own way on foot (CrashWatchRig.WayOnFoot), point by point
            var outAt = pat.RifleOnWayIn ? pat.RifleSeenFrom : hb; if (Flat(outAt - hb).magnitude < 1.5f) { CamSay("  walking by keys out and in: no place outside known on this seed (the rifle is not on his way in); not run"); yield break; }
            var wayOut = r.WayOnFoot(hb, outAt); CamSay(wayOut == null ? "  the rig finds NO way on foot from his hull place to the place outside" : $"  the rig's way on foot from his hull place to the place outside: {wayOut.Count} points, {WayLen(wayOut):0.0} m (straight {Flat(outAt - hb).magnitude:0.0} m), body radius used {CrashWatchRig.WayRUsed:0.00} m");
            foreach (var (how, keep) in new[] { ("line", true), ("way", true), ("way", false) })
            {
                if (how == "way" && wayOut == null) continue;
                pl = T.Player; fc = T.Camera; if (!pl || !fc || fc.Clip == null) { CamSay("  his body or camera is gone (the world began again?); the rest is not run"); yield break; }
                bool keep0 = fc.Clip.roomKeepIn; fc.Clip.roomKeepIn = keep0 && keep;
                pl.Teleport(hb + Vector3.up * 0.1f, yawF); { var d0 = Flat(outAt - hb); fc.Yaw = Mathf.Atan2(d0.x, d0.z) * Mathf.Rad2Deg; } fc.Pitch = p0; fc.ResetClip(); yield return Seconds(3f);
                var cbK = Object.FindAnyObjectByType<ColdBody>(); int kept = 0; In5.Begin(); int fr = 0, q = 0, wall = 0, swaps = 0, roofCh = 0, got = 0, legsN = how == "line" ? 2 : 6; float tq = 0f, tw = 0f, run = 0f, maxRun = 0f, maxNear = 0f, maxMS = 0f, minGap = 1e9f, lastSwapT = -1e9f, sgn = Mathf.Sign(fc.RoomSideNow), walked = 0f, t0 = Time.time; bool roof = fc.RoofNow; var last = fc.Cam.transform.position; var lastP = pl.transform.position; string legs = "", at = "", stops = "";
                for (int pass = 0; pass < legsN; pass++)
                {
                    var pts = new System.Collections.Generic.List<Vector3>(); if (how == "way") { pts.AddRange(wayOut); if (pass % 2 == 1) pts.Reverse(); pts.Add(pass % 2 == 0 ? outAt : hb); } else pts.Add(pass % 2 == 0 ? outAt : hb);
                    var goal = pts[pts.Count - 1]; var mbL = pl.GetComponent<GE.Survival.Move.MoveBody>(); var fclL = Object.FindAnyObjectByType<GE.Survival.AnimMix.FreeClimber>(); int nH = 0, nR = 0, nS = 0, nE = 0, nC = 0, nSt = 0; float minStam = 999f; int wi = 0; float tl = Time.time, tStill = Time.time; var stillAt = pl.transform.position; In5.Hold(Key.W, true);
                    while (Flat(goal - pl.transform.position).magnitude > 0.6f && Time.time - tl < 30f && Time.time - tStill < 6f)
                    {
                        while (wi < pts.Count - 1 && Flat(pts[wi] - pl.transform.position).magnitude < 0.45f) wi++;
                        var to = Flat(pts[wi] - pl.transform.position); fc.Yaw = Mathf.MoveTowardsAngle(fc.Yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 240f * Time.deltaTime); In5.Tick(); yield return null; fr++; float dt = Time.deltaTime; if (cbK) { if (cbK.Health < 60f || cbK.Warmth < 60f) kept++; cbK.Health = Mathf.Max(cbK.Health, 60f); cbK.Warmth = Mathf.Max(cbK.Warmth, 60f); } /* the swarm bit him to death on the walk at night (seed 1): the probe keeps him alive, and says how often */
                        if (Flat(pl.transform.position - stillAt).magnitude > 0.3f) { stillAt = pl.transform.position; tStill = Time.time; nH = nR = nS = nE = nC = nSt = 0; } else { nSt++; if (mbL) { if (mbL.Hands) nH++; if (mbL.Refused) nR++; if (mbL.Scramble) nS++; if (mbL.Exhausted) nE++; minStam = Mathf.Min(minStam, mbL.Stamina); } if (fclL && fclL.Now != GE.Survival.AnimMix.FreeClimber.Mode.Off) nC++; } /* round 5b (the Checker): what his walk and the free climber say in the frames since he last moved 0.3 m */
                        var cp = fc.Cam.transform.position; maxMS = Mathf.Max(maxMS, (cp - last).magnitude); last = cp; walked += Flat(pl.transform.position - lastP).magnitude; lastP = pl.transform.position;
                        CamShares(fc.Cam, pl, out _, out float nr); maxNear = Mathf.Max(maxNear, nr); if (nr > 0.25f) { q++; tq += dt; run += dt; maxRun = Mathf.Max(maxRun, run); } else run = 0f;
                        if (CamLine(pl.transform.position + Vector3.up * 1.6f, cp, pl, out _, 0.02f)) { wall++; tw += dt; }
                        float sn = Mathf.Sign(fc.RoomSideNow); if (sn != sgn) { swaps++; sgn = sn; minGap = Mathf.Min(minGap, Time.time - lastSwapT); lastSwapT = Time.time; at += $" {(pass % 2 == 0 ? "out" : "in")} {Flat(pl.transform.position - hb).magnitude:0.0}"; }
                        if (fc.RoofNow != roof) { roof = fc.RoofNow; roofCh++; }
                    }
                    float left = Flat(goal - pl.transform.position).magnitude; bool ok = left <= 0.6f; if (ok) got++; legs += $" {(pass % 2 == 0 ? "out" : "in")} {(ok ? "reached in " + (Time.time - tl).ToString("0.0") + " s" : "NOT reached (" + (Time.time - tStill >= 6f ? "he stood still 6 s" : "30 s") + "), " + left.ToString("0.0") + " m short")};";
                    if (!ok)
                    {   // what is in front of him where he stands: the nearest thing toward where he heads at five heights, within 1.2 m, and the floor 0.4 and 0.8 m on
                        var pp = pl.transform.position; var to = Flat(pts[Mathf.Min(wi, pts.Count - 1)] - pp); var d = to.sqrMagnitude > 1e-4f ? to.normalized : Vector3.forward; string f = "";
                        foreach (float hh in new[] { 0.15f, 0.35f, 0.6f, 1.0f, 1.5f }) f += $" {hh:0.00} m up: {(CamLine(pp + Vector3.up * hh, pp + Vector3.up * hh + d * 1.2f, pl, out var bh, 0f) ? bh.distance.ToString("0.00") + " m " + bh.collider.name + " (slope " + Vector3.Angle(bh.normal, Vector3.up).ToString("0") + " deg)" : "free")};";
                        foreach (float fd in new[] { 0.4f, 0.8f }) f += $" the floor {fd:0.0} m on: {(Physics.Raycast(pp + d * fd + Vector3.up * 1.5f, Vector3.down, out var fh, 4f, ~0, QueryTriggerInteraction.Ignore) ? (fh.point.y - pp.y).ToString("+0.00;-0.00") + " m " + fh.collider.name + " (" + Vector3.Angle(fh.normal, Vector3.up).ToString("0") + " deg)" : "none")};";
                        var mb = pl.GetComponent<GE.Survival.Move.MoveBody>();
                        stops += $" [{(pass % 2 == 0 ? "out" : "in")}, leg {pass + 1}: he stands at ({pp.x:0.0}, {pp.y:0.0}, {pp.z:0.0}), {Flat(pp - hb).magnitude:0.0} m from his hull place, heading to way point {wi + 1} of {pts.Count}; in front:{f} in the {nSt} frames since he last moved 0.3 m: on hands {nH}, refused {nR}, scramble {nS}, exhausted {nE}, the free climber on in {nC}; stamina now {(mb ? mb.Stamina.ToString("0") : "?")} (the least {minStam:0}); at the stop: Hands {(mb && mb.Hands)}, Refused {(mb && mb.Refused)}, Exhausted {(mb && mb.Exhausted)}, the free climber {(fclL ? fclL.Now + " '" + fclL.Note + "'" : "none")}{(fclL && fclL.Now != GE.Survival.AnimMix.FreeClimber.Mode.Off ? $"; the face he holds: {fclL.FaceDeg:0} deg, its normal ({fclL.N.x:0.00}, {fclL.N.y:0.00}, {fclL.N.z:0.00}); his view is {Vector3.SignedAngle(Flat(-fclL.N), Quaternion.Euler(0f, fc.Yaw, 0f) * Vector3.forward, Vector3.up):0} deg to the right of straight into the face; his way's next point is {Vector3.SignedAngle(Flat(-fclL.N), Flat(pts[Mathf.Min(wi, pts.Count - 1)] - pl.transform.position), Vector3.up):0} deg to the right of it; takes of hold so far {fclL.Attaches}, let-gos {fclL.LetGos}, the last way out '{fclL.LastExit}'; {fclL.Dbg}" : "")}]";
                    }
                    In5.Hold(Key.W, false); In5.Tick(); yield return Seconds(0.3f);
                }
                In5.End(); float hold = fc.Clip.roomSwapHoldS; fc.Clip.roomKeepIn = keep0; float secs = Time.time - t0; string form = keep ? "round 3 on" : "roomKeepIn OFF (round 2)";
                CamSay($"  walking by keys out through the mouth and in, {legsN / 2} times, {(how == "line" ? "straight at the end" : "along the rig's way on foot")}, {form} ({Flat(outAt - hb).magnitude:0.0} m straight, W held, the view turned to where he goes; {secs:0.0} s, {fr} frames, he walked {walked:0.0} m): he reached {got} of {legsN} ends ({legs}); the roof over him came or went {roofCh} times; the camera changed shoulder {swaps} times (at{(at == "" ? " none" : at)} m from his hull place; the shortest time between two changes {(swaps > 1 ? minGap.ToString("0.00") + " s" : "none")}); the camera's biggest move in one frame {maxMS:0.00} m; more than a quarter of the picture nearer than 0.3 m in {q} frames ({tq:0.00} s, the longest stretch {maxRun:0.00} s), the most {maxNear * 100f:0}%; a wall between his head and the camera in {wall} frames ({tw:0.00} s); FORCED: the probe held his health and warmth at 60 or more in {kept} frames (the swarm bites him out there at night)");
                if (stops != "") CamSay("  ... where he stood still:" + stops);
                if (keep) CamCheck(swaps <= 1 || minGap >= hold - 0.05f, $"2d: walking by keys ({(how == "line" ? "straight" : "the way on foot")}) the camera never changes shoulder sooner than the hold of {hold:0.0} s after the last change ({swaps} changes, the shortest {(swaps > 1 ? minGap.ToString("0.00") + " s" : "none")})");
                if (keep && how == "way") CamCheck(got == legsN, $"2e: along the rig's way on foot he reaches every end by the keys ({got} of {legsN})");
            }
        }
        static float WayLen(System.Collections.Generic.List<Vector3> w) { float l = 0f; for (int k = 1; k < w.Count; k++) l += Flat(w[k] - w[k - 1]).magnitude; return l; }
        static IEnumerator HullCam()
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var pl = T.Player; var fc = T.Camera;
            { float t = Time.time; while ((pat == null || !pat.Armed || !r.HullNightLaid) && Time.time - t < 90f) { pat = CrashWatchPatrol.I; yield return null; } }
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/anim/hull-cam-1/")); Directory.CreateDirectory(outDir); pre = $"{CamTag}_seed{seed}_";
            camLines = outDir + $"hull_cam_lines_{CamTag}_seed{seed}.txt"; camOpen = outDir + $"open_ground_pose_{CamTag}_seed{seed}.txt"; File.WriteAllText(camLines, ""); File.WriteAllText(camOpen, "");
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamOff") >= 0 && fc.Clip != null) fc.Clip.roomOn = false; // "before": the one switch off (the lines say so)
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamNoAnyRoof") >= 0 && fc.Clip != null) fc.Clip.roomAnyRoof = false; // round 2's switch off: the first form of the rule
            if (fc.Clip != null) CamSay($"the switches: roomOn {fc.Clip.roomOn}, roomAnyRoof {fc.Clip.roomAnyRoof}");
            CamSay($"=== HULL-CAM-1 ({CamTag}), seed {T.Seed}, {O.Clock.Face}: his own camera at his hull place; the slot rule on: {fc.Clip != null && fc.Clip.slotOn}, the room rule on: {fc.Clip != null && fc.Clip.roomOn}; the camera's numbers: back {fc.Settings.back}, up {fc.Settings.up}, right {fc.Settings.right}, start view {fc.Settings.startPitchDeg} deg down ===");
            if (!r.HullNightLaid) { CamCheck(false, "the hull night is laid (his hull place exists)"); yield break; }
            var hb = r.HullBodyAt; var toF = Flat(r.HullFireAt - hb); float yawF = Mathf.Atan2(toF.x, toF.z) * Mathf.Rad2Deg; float p0 = fc.Settings.startPitchDeg;
            // how tight is it there: the room round him at chest height and over his head
            { string room = ""; var chest = hb + Vector3.up * 1.3f; for (int k = 0; k < 8; k++) { var d = Quaternion.Euler(0f, yawF + k * 45f, 0f) * Vector3.forward; room += $" {k * 45}: {(CamLine(chest, chest + d * 6f, pl, out var h, 0f) ? h.distance.ToString("0.0") + " m " + h.collider.name : "open")};"; }
              CamSay($"  his hull place ({hb.x:0.0}, {hb.y:0.0}, {hb.z:0.0}), the hull fire {toF.magnitude:0.0} m away: the room at chest height, degrees from facing the fire:{room} over his head: {(CamLine(hb + Vector3.up * 1.0f, hb + Vector3.up * 7f, pl, out var hu, 0f) ? (hu.distance + 1f).ToString("0.0") + " m over his feet, " + hu.collider.name : "open")}"); }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamBank") >= 0) { yield return HullCamBank(hb, yawF, p0); yield break; } // round 7: only the turns against the snow bank
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamAim") >= 0) { yield return HullCamAim(hb, yawF, p0); yield break; } // round 6: only the aim turns
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamNew") >= 0) { yield return HullCamNew(hb, yawF, p0); yield break; } // round 4: only the two tests the Checker names as not run
            int W = 0, F = 0, FO = 0, B = 0; float MB = 0f;
            yield return CamPlace("his hull place, facing the fire", "hull_place", hb, yawF, p0, true, false, (w, f, fo, b, mb) => { W = w; F = f; FO = fo; B = b; MB = mb; });
            CamCheck(W == 0, $"1: at his hull place, 8 turns, start view: never a wall between his head and the camera ({W} of 8 turns with one)");
            CamCheck(FO > 0 && F == FO, $"1: ... the floor 1 to 2 m in front of him in clear view in every turn that has floor there ({F} of {FO} turns; a point behind a wall is not counted)");
            CamCheck(B == 0, $"1: ... his body never more than a quarter of the picture ({B} of 8 turns over 25%; the most {MB * 100f:0}%)");
            yield return CamPlace("his hull place, looking 35 deg down", "hull_place_down", hb, yawF, 35f, true, false, (w, f, fo, b, mb) => { W = w; F = f; FO = fo; B = b; MB = mb; });
            CamCheck(W == 0, $"2: the same looking 35 deg down (feeding the fire, picking up): never a wall between his head and the camera ({W} of 8)");
            CamCheck(FO > 0 && F == FO, $"2: ... the floor 1 to 2 m in front of him in clear view ({F} of {FO} turns)");
            CamCheck(B == 0, $"2: ... his body never more than a quarter of the picture ({B} of 8; the most {MB * 100f:0}%)");
            // round 3: a turn all the way round at his hull place, start view: the shoulder changes, the camera's biggest move, the most near things, and what the camera costs (casts and ms a frame, the Checker)
            foreach (var (name, degS, keep) in new[] { ("a slow turn", 60f, true), ("a fast turn of the mouse", 360f, true), ("a slow turn with roomKeepIn OFF (round 2), for the cost only", 60f, false) })
            {
                if (fc.Clip == null) break; bool keep0 = fc.Clip.roomKeepIn; fc.Clip.roomKeepIn = keep0 && keep;
                var plR = T.Player; var fcR = T.Camera; plR.Teleport(hb + Vector3.up * 0.1f, yawF); fcR.Yaw = yawF; fcR.Pitch = p0; fcR.ResetClip(); yield return Seconds(3f);
                int swaps = 0, fr = 0, maxCasts = 0, casts = 0; float sgn = Mathf.Sign(fcR.RoomSideNow), maxMS = 0f, maxNear = 0f, nearAt = 0f, minGap = 1e9f, lastSwapT = -1e9f, t0 = Time.time, maxDt = 0f; var last = fcR.Cam.transform.position; string at = ""; double ms = 0, maxMs = 0;
                FollowCamera.Meter = true;
                for (float a = 0f; a < 360f; a += degS * Time.deltaTime)
                {
                    FollowCamera.MeterCasts = 0; FollowCamera.MeterMs = 0; fcR.Yaw = yawF + a; yield return null; fr++;
                    casts += FollowCamera.MeterCasts; maxCasts = Mathf.Max(maxCasts, FollowCamera.MeterCasts); ms += FollowCamera.MeterMs; if (FollowCamera.MeterMs > maxMs) maxMs = FollowCamera.MeterMs; maxDt = Mathf.Max(maxDt, Time.unscaledDeltaTime);
                    var cp = fcR.Cam.transform.position; maxMS = Mathf.Max(maxMS, (cp - last).magnitude); last = cp;
                    float sn = Mathf.Sign(fcR.RoomSideNow); if (sn != sgn) { swaps++; sgn = sn; minGap = Mathf.Min(minGap, Time.time - lastSwapT); lastSwapT = Time.time; at += $" {a:0}"; }
                    if (fr % 6 == 0) { CamShares(fcR.Cam, plR, out _, out float nr); if (nr > maxNear) { maxNear = nr; nearAt = a; } }
                }
                FollowCamera.Meter = false; fc.Clip.roomKeepIn = keep0; float secs = Time.time - t0;
                CamSay($"  {name} all the way round at his hull place ({degS:0} deg/s, {secs:0.0} s, {fr} frames): the camera changed shoulder {swaps} times (at{(at == "" ? " none" : at)} deg; the shortest time between two changes {(swaps > 1 ? minGap.ToString("0.0") + " s" : "none")}), the camera's biggest move in one frame {maxMS:0.00} m, the most of the picture nearer than 0.3 m {maxNear * 100f:0}% at {nearAt:0} deg (read every 6th frame)");
                CamSay($"  ... the camera's cost in it: {casts / Mathf.Max(1, fr)} casts a frame (the most {maxCasts}), {ms / Mathf.Max(1, fr):0.000} ms a frame (the most {maxMs:0.000} ms); the whole frame {secs / Mathf.Max(1, fr) * 1000f:0.0} ms (the longest {maxDt * 1000f:0.0} ms, this PC under other loads)");
                if (keep) CamCheck(swaps <= 2, $"2b: in {name} all the way round the camera changes shoulder at most twice ({swaps} changes; the hold of {fc.Clip.roomSwapHoldS:0.0} s lets up to {Mathf.FloorToInt(secs / Mathf.Max(0.1f, fc.Clip.roomSwapHoldS))} through)");
            }
            // round 3 (the Checker's point 3): out through the hull's mouth and in again, three times, at a walk, the view along the walk. When the roof is lost the shoulder goes back at once, past the hold: count the changes
            {
                var outAt = pat.RifleOnWayIn ? pat.RifleSeenFrom : hb; var way = Flat(outAt - hb); float len = way.magnitude;
                if (len < 1.5f) CamSay("  out and in through the mouth: no place outside known on this seed (the rifle is not on his way in); not run");
                else
                {
                    var plW = T.Player; var fcW = T.Camera; var dir = way / len; bool clear = !CamLine(hb + Vector3.up * 1.2f, outAt + Vector3.up * 1.2f, plW, out var blk, 0f);
                    plW.Teleport(hb + Vector3.up * 0.1f, yawF); fcW.Yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; fcW.Pitch = p0; fcW.ResetClip(); yield return Seconds(3f);
                    int swaps = 0, roofCh = 0, fr = 0; float sgn = Mathf.Sign(fcW.RoomSideNow), minGap = 1e9f, lastSwapT = -1e9f, maxMS = 0f, maxNear = 0f, nearAt = 0f; bool roof = fcW.RoofNow; var last = fcW.Cam.transform.position; string at = "";
                    for (int pass = 0; pass < 6; pass++)
                    {
                        bool goOut = pass % 2 == 0; float yw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg + (goOut ? 0f : 180f);
                        for (float m = 0f; m < len; m += 1.5f * Time.deltaTime)
                        {
                            var p = hb + dir * (goOut ? m : len - m); p.y = r.StandY(p.x, p.z); plW.Teleport(p, yw); fcW.Yaw = Mathf.MoveTowardsAngle(fcW.Yaw, yw, 240f * Time.deltaTime); yield return null; fr++;
                            var cp = fcW.Cam.transform.position; maxMS = Mathf.Max(maxMS, (cp - last).magnitude); last = cp;
                            float sn = Mathf.Sign(fcW.RoomSideNow); if (sn != sgn) { swaps++; sgn = sn; minGap = Mathf.Min(minGap, Time.time - lastSwapT); lastSwapT = Time.time; at += $" {(goOut ? "out" : "in")} {(goOut ? m : len - m):0.0}"; }
                            if (fcW.RoofNow != roof) { roof = fcW.RoofNow; roofCh++; }
                            if (fr % 6 == 0) { CamShares(fcW.Cam, plW, out _, out float nr); if (nr > maxNear) { maxNear = nr; nearAt = goOut ? m : len - m; } }
                        }
                    }
                    CamSay($"  out and in through the mouth, 3 times ({len:0.0} m each way at 1.5 m/s, he is moved along a straight line, {(clear ? "the line is clear at chest height" : "THE LINE IS NOT CLEAR at chest height: " + blk.collider.name)}): the roof over him came or went {roofCh} times, the camera changed shoulder {swaps} times (at{(at == "" ? " none" : at)} m from his hull place; the shortest time between two changes {(swaps > 1 ? minGap.ToString("0.0") + " s" : "none")}), the camera's biggest move in one frame {maxMS:0.00} m, the most of the picture nearer than 0.3 m {maxNear * 100f:0}% at {nearAt:0.0} m");
                    CamCheck(swaps <= 1 || minGap >= 1f, $"2c: out and in through the mouth the camera never changes shoulder twice within 1 s ({swaps} changes, the shortest {(swaps > 1 ? minGap.ToString("0.0") + " s" : "none")})");
                }
            }
            { var at = pat.RifleOnWayIn ? pat.RifleSeenFrom : hb; var to = Flat(pat.RifleAt - at); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
              yield return CamPlace("on his way in, facing the rifle (Coder 3's still)", "way_in", at, yw, p0, true, false, (w, f, fo, b, mb) => { W = w; F = f; FO = fo; B = b; MB = mb; });
              CamCheck(W == 0 && FO > 0 && F == FO && B == 0, $"3: on his way in, 8 turns: a wall between {W} of 8, the floor ahead in clear view {F} of {FO}, his body over 25% in {B} of 8 (the most {MB * 100f:0}%)"); }
            // open ground: a spot with nothing within 8 m at 1 and 2 m height, found outward from where he wakes
            { var sp = r.SpawnAt; var away = Flat(sp - hb); away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward; Vector3 og = sp; bool found = false;
              for (int i = 0; i < 40 && !found; i++) { var c = sp + away * (i * 3f); c.y = r.StandY(c.x, c.z); bool free = true; for (int k = 0; k < 16 && free; k++) { var d = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward; foreach (float hh in new[] { 1.2f, 2.4f }) if (CamLine(c + Vector3.up * hh, c + Vector3.up * hh + d * 8f, pl, out _, 0f)) free = false; } if (free) { og = c; found = true; } }
              CamSay($"  open ground: {(found ? "a spot with nothing within 8 m at 1.2 and 2.4 m height" : "NO free spot found, where he wakes is used")}, {Flat(og - sp).magnitude:0} m from where he wakes, {Flat(og - hb).magnitude:0} m from his hull place");
              yield return CamPlace("open ground", "open", og, 0f, p0, false, true, (w, f, fo, b, mb) => { W = w; F = f; FO = fo; B = b; MB = mb; });
              CamSay($"  open ground, start view: a wall between {W} of 8, the floor ahead in clear view {F} of {FO}, his body over 25% in {B} of 8 (the most {MB * 100f:0}%)");
              yield return CamPlace("open ground, 35 deg down", "open_down", og, 0f, 35f, false, true, (w, f, fo, b, mb) => { W = w; F = f; FO = fo; B = b; MB = mb; });
              yield return CamPlace("open ground, 20 deg up", "open_up", og, 0f, -20f, false, true, (w, f, fo, b, mb) => { W = w; F = f; FO = fo; B = b; MB = mb; });
              ShotOwn("open_ground", $"{CamTag}: his own camera on open ground, {O.Clock.Face}. FORCED: set down by teleport"); }
        }
    }
}
