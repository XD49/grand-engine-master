using System.Collections;
using System.IO;
using GE.Survival.Core;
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
        // the share of the picture (144 lines) whose first thing, not his own body, is nearer than `d`
        static float CamNearer(Camera cam, Walker pl, float d)
        {
            int nn = 0, n = 0;
            for (int j = 0; j < 9; j++) for (int i = 0; i < 16; i++)
            {
                var ray = cam.ViewportPointToRay(new Vector3((i + 0.5f) / 16f, (j + 0.5f) / 9f, 0f)); n++; float best = 1e9f; Collider bc = null;
                foreach (var h in Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Ignore)) { if (h.collider.name == "body keep-out" || h.distance >= best) continue; best = h.distance; bc = h.collider; }
                if (bc && !bc.transform.IsChildOf(pl.transform) && best < d) nn++;
            }
            return nn / (float)n;
        }
        // the Lead 12-27, the picture after a hop: (a) the share of the picture (144 lines) whose first thing, not his own body, is nearer to the camera than he is (his chest, less 0.25 m); `noFloor` leaves out things that face up (the floor between the camera and him)
        // CAM-TIGHT-1 (the Lead 12-27): his own body in the picture is judged by how near the camera is to his head and by his head being inside the frame. Call Tick right after CamCovered
        public const float OwnNearM = 1.0f; // a stand-in: nearer than this to his head for over 0.5 s is red (c)
        class OwnTrack
        {
            public float ownMax, nearM = 99f, nearRun, nearLong, headRun, headLong; public string why = ""; Animator an;
            public bool Red => nearLong > 0.5f || headLong > 0.5f;
            public void Tick(GE.Survival.Core.FollowCamera fc, Walker pl, float dt, string when)
            {
                if (!an) an = pl.GetComponentInChildren<Animator>(); var hb = an ? an.GetBoneTransform(HumanBodyBones.Head) : null; var head = hb ? hb.position + Vector3.up * 0.1f : pl.transform.position + Vector3.up * 1.7f; var cp = fc.Cam.transform.position;
                ownMax = Mathf.Max(ownMax, CamOwnShare); float d = (cp - head).magnitude; nearRun = d < OwnNearM ? nearRun + dt : 0f; nearLong = Mathf.Max(nearLong, nearRun);
                var vp = fc.Cam.WorldToViewportPoint(head + Vector3.up * 0.12f); bool headIn = vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f; headRun = headIn ? 0f : headRun + dt; headLong = Mathf.Max(headLong, headRun);
                if (d < nearM) { nearM = d; var rel = Quaternion.Inverse(Quaternion.Euler(0f, fc.Yaw, 0f)) * (cp - pl.transform.position); why = $"{when}: the camera {rel.z:0.00} m ahead, {rel.x:0.00} m right, {rel.y:0.00} m over his feet, arm {fc.DistNow:0.00}, side {fc.SideM:0.00}, slot {fc.SlotNow:0.00}, room {fc.RoomNow:0.00}, roof over him {(fc.RoofNow ? fc.RoofOverM.ToString("0.00") + " m" : "none")}, pressed down {fc.UpLowNow:0.00} m, last cut by {(fc.LastHit ? fc.LastHit.name : "none")}"; }
            }
            public string Say() => $"(c) his own body: fills at the most {ownMax:0.00} of the picture; the camera nearest the top of his head {nearM:0.00} m, nearer than {OwnNearM:0.0} m for {nearLong:0.00} s unbroken; the top of his head outside the frame for {headLong:0.00} s unbroken{(nearM < OwnNearM ? " (nearest " + why + ")" : "")}";
        }
        static float CamOwnShare; // the share of the picture his own body fills, from the last CamCovered
        static void CamCovered(Camera cam, Walker pl, out float all, out float noFloor)
        {
            int na = 0, nf = 0, n = 0, no = 0; float dHim = (pl.transform.position + Vector3.up * 1.1f - cam.transform.position).magnitude - 0.25f;
            for (int j = 0; j < 9; j++) for (int i = 0; i < 16; i++)
            {
                var ray = cam.ViewportPointToRay(new Vector3((i + 0.5f) / 16f, (j + 0.5f) / 9f, 0f)); n++; float best = 1e9f; RaycastHit bh = default; bool any = false;
                foreach (var h in Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Ignore)) { if (h.collider.name == "body keep-out" || h.distance >= best) continue; best = h.distance; bh = h; any = true; }
                bool own = any && bh.collider.transform.IsChildOf(pl.transform); if (own) { no++; continue; } if (!any || best >= dHim) continue; na++; if (bh.normal.y < 0.7f) nf++; // CAM-TIGHT-1 (the Lead 12-27, second ruling): two numbers, cover by the world (all, noFloor: red is judged on it) and cover by his own body (CamOwnShare: judged by OwnTrack)
            }
            all = na / (float)n; noFloor = nf / (float)n; CamOwnShare = no / (float)n;
        }
        // (b) of 16 points of his body (the bones named below), the share inside the frame, and the share inside it with nothing but himself on the line from the camera
        static readonly HumanBodyBones[] BodyPts = { HumanBodyBones.Head, HumanBodyBones.Neck, HumanBodyBones.Chest, HumanBodyBones.Hips, HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot };
        static bool CamBody(Camera cam, Walker pl, out float inFrame, out float seen)
        {
            inFrame = seen = 0f; Animator an = null; foreach (var a in pl.GetComponentsInChildren<Animator>()) if (a.isHuman) { an = a; break; }
            if (!an) return false; int n = 0, ni = 0, ns = 0; var cp = cam.transform.position;
            foreach (var b in BodyPts)
            {
                var t = an.GetBoneTransform(b); if (!t) continue; n++; var v = cam.WorldToViewportPoint(t.position); if (v.z <= 0f || v.x < 0f || v.x > 1f || v.y < 0f || v.y > 1f) continue; ni++;
                bool hid = false; foreach (var h in Physics.RaycastAll(cp, (t.position - cp).normalized, Mathf.Max(0f, (t.position - cp).magnitude - 0.15f), ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name != "body keep-out" && !h.collider.transform.IsChildOf(pl.transform)) { hid = true; break; }
                if (!hid) ns++;
            }
            if (n == 0) return false; inFrame = ni / (float)n; seen = ns / (float)n; return true;
        }
        // HULL-PICTURE-1 (the Lead 12-27: what puts the near wall across the picture and him at the bottom edge): the camera's own state in words, what covers the picture by name, and where his body points leave the frame
        static void CamWhy(GE.Survival.Core.FollowCamera fc, Walker pl, float yaw, string when)
        {
            var cam = fc.Cam; var body = pl.transform.position; var cp = cam.transform.position; var yawQ = Quaternion.Euler(0f, yaw, 0f); var rel = Quaternion.Inverse(yawQ) * (cp - body); var e = cam.transform.eulerAngles;
            float dHim = (body + Vector3.up * 1.1f - cp).magnitude - 0.25f; var by = new System.Collections.Generic.Dictionary<string, int>();
            for (int j = 0; j < 9; j++) for (int i = 0; i < 16; i++)
            {
                var ray = cam.ViewportPointToRay(new Vector3((i + 0.5f) / 16f, (j + 0.5f) / 9f, 0f)); float best = 1e9f; RaycastHit bh = default; bool any = false;
                foreach (var h in Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Ignore)) { if (h.collider.name == "body keep-out" || h.distance >= best) continue; best = h.distance; bh = h; any = true; }
                if (!any || bh.collider.transform.IsChildOf(pl.transform) || best >= dHim) continue; string nm = bh.collider.name + (bh.distance < 0.5f ? " (under 0.5 m)" : bh.distance < 1f ? " (under 1 m)" : ""); by.TryGetValue(nm, out int c0); by[nm] = c0 + 1;
            }
            string cov = ""; foreach (var kv in by) cov += $" {kv.Key} {kv.Value / 144f:0.00};"; if (cov == "") cov = " nothing";
            int below = 0, left = 0, right = 0, top = 0, behind = 0, n = 0; Animator an = null; foreach (var a in pl.GetComponentsInChildren<Animator>()) if (a.isHuman) { an = a; break; }
            string headAt = "?"; if (an) foreach (var b in BodyPts) { var t = an.GetBoneTransform(b); if (!t) continue; n++; var v = cam.WorldToViewportPoint(t.position); if (b == HumanBodyBones.Head) headAt = $"({v.x:0.00}, {v.y:0.00})"; if (v.z <= 0f) behind++; else if (v.y < 0f) below++; else if (v.y > 1f) top++; else if (v.x < 0f) left++; else if (v.x > 1f) right++; }
            string roofHim = CamLine(body + Vector3.up * 1.7f, body + Vector3.up * 7f, pl, out var rh, 0f) ? $"{rh.distance + 1.7f:0.00} m over his feet ({rh.collider.name})" : "none within 7 m";
            string walls = ""; { var chest = body + Vector3.up * 1.3f; foreach (var (nm, d) in new[] { ("behind", Vector3.back), ("right", Vector3.right), ("left", Vector3.left), ("ahead", Vector3.forward) }) walls += $" {nm} {(CamLine(chest, chest + yawQ * d * 6f, pl, out var wh, 0f) ? wh.distance.ToString("0.00") + " m " + wh.collider.name : "open")};"; }
            CamSay($"    why, {when}: the camera {rel.z:0.00} m ahead, {rel.x:0.00} m right, {rel.y:0.00} m over his feet; looks {Mathf.DeltaAngle(0f, e.x):0} deg down, turned {Mathf.DeltaAngle(yaw, e.y):0} from the asked view; arm {fc.DistNow:0.00} m (wanted {fc.WantDist:0.00}, whole {fc.Settings.back:0.00}), side {fc.SideM:0.00}, rise {fc.RiseNow:0.00}, slot {fc.SlotNow:0.00}, room {fc.RoomNow:0.00}; last thing that cut it: {(fc.LastHit ? fc.LastHit.name : "none")}; the roof over him: {roofHim}; walls at his chest in the view's frame:{walls} what covers the picture nearer than he is:{cov} his head in the picture at {headAt}; of {n} body points out of the frame: below {below}, left {left}, right {right}, top {top}, behind the camera {behind}");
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
            string line = $"  {place}, turn {k * 45,3} deg: camera {rel.z:0.00} m ahead, {rel.x:0.00} m right, {rel.y:0.00} m over his feet; {new Vector2(rel.x, rel.z).magnitude:0.00} m from his axis; looks {pitch:0} deg down, rolled {roll:0}, turned {yawOff:0} from the asked view; boom {fc.DistNow:0.00} m, rise {fc.RiseNow:0.00}, side {fc.SideM:0.00}, slot {fc.SlotNow:0.00}, room {fc.RoomNow:0.00}; a wall between his head and the camera: {(t.Wall ? "YES (" + wh.collider.name + ")" : "no")}; his body {t.Body * 100f:0}% of the picture, things nearer than 0.3 m {t.Near * 100f:0}%; the floor ahead:{fl}";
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
        // LOOK-THROUGH-1 (Coder 5; the Checker: "the look-through mend alone has not been run anywhere"): at his hull place, in each of 8 turns, a jump on Space, and for 2.5 s from the key:
        // is anything looked through (the free climber's count), is a wall between his head and the camera, is the camera out from under the roof he stands under
        // H3 judged by picture (the Lead 12-27): the game camera's own picture as it stands, and what five lines through it meet
        static void CamStill(GE.Survival.Core.FollowCamera fc, Component pl, string name)
        {
            var cam = fc.Cam; const int Wd = 1280, Ht = 720; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(outDir + $"{CamTag}_seed{seed}_{name}.png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            var cp = cam.transform.position; var hd = pl.transform.position + Vector3.up * 1.6f; var vp = cam.WorldToViewportPoint(hd);
            CamSay($"    still {name}: the camera {(cp - hd).magnitude:0.00} m from his head, {cp.y - hd.y:0.00} m over it; his head in the picture at ({vp.x:0.00}, {vp.y:0.00}){(vp.z < 0f ? " BEHIND the camera" : "")}; over the camera: {(Physics.Raycast(cp, Vector3.up, out var up, 8f, ~0, QueryTriggerInteraction.Ignore) ? $"{up.collider.name} at {up.distance:0.00} m" : "nothing within 8 m")}; felt for with a 0.2 m ball: {(Physics.SphereCast(cp, 0.2f, Vector3.up, out var upB, 8f, ~0, QueryTriggerInteraction.Ignore) ? $"{upB.collider.name} at {upB.distance:0.00} m" : "nothing within 8 m")}");
            foreach (var (nm, vx, vy) in new[] { ("the middle", 0.5f, 0.5f), ("left (0.25, 0.5)", 0.25f, 0.5f), ("right (0.75, 0.5)", 0.75f, 0.5f), ("top (0.5, 0.8)", 0.5f, 0.8f), ("low (0.5, 0.2)", 0.5f, 0.2f) })
            { var ry = cam.ViewportPointToRay(new Vector3(vx, vy, 0f)); CamSay($"      {nm} meets {(Physics.Raycast(ry, out var sh, 80f, ~0, QueryTriggerInteraction.Ignore) ? $"{sh.collider.name} at {sh.distance:0.00} m" : "nothing within 80 m")}"); }
        }
        // HULL-PICTURE-1 aim (the Lead 12-27): where the middle of the picture lands and whether a shot from the rifle goes there, at 2, 5, 10 and 30 m, in the hull and on open ground.
        // The crosshair point is the gun's OWN AimPoint (called by reflection); the muzzle is the gun's own; the round's line is this probe's copy of the gun's Pellet rule (first thing on the line from the muzzle that is not his own)
        static int shotTurns, shotOwn, shotNear, shotOff, shotBehind; static int[] shotBoardOf = new int[4], shotBoardOn = new int[4], shotBoardHit = new int[4];
        static void ShotMeasure(GE.Survival.Core.FollowCamera fc, Walker pl, GE.Survival.Loop.GunPlay.LoopGun gun, GameObject board, float yaw, string when)
        {
            const System.Reflection.BindingFlags BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
            var tG = gun.GetType(); var mAim = tG.GetMethod("AimPoint", BF); var pMuz = tG.GetProperty("Muzzle", BF); var mMine = tG.GetMethod("Mine", BF);
            if (mAim == null || pMuz == null || mMine == null) { CamSay("    the gun's AimPoint / Muzzle / Mine not found by name; not measured"); return; }
            var cam = fc.Cam; var cp = cam.transform.position; var fw = cam.transform.forward; var body = pl.transform.position; var chest = body + Vector3.up * 1.3f; var yawQ = Quaternion.Euler(0f, yaw, 0f); var rel = Quaternion.Inverse(yawQ) * (cp - body);
            System.Func<(Vector3 p, Collider c)> aim = () => { var a = new object[] { null }; var pt = (Vector3)mAim.Invoke(gun, a); return (pt, (Collider)a[0]); };
            System.Func<Vector3, Vector3, (Vector3 p, Collider c)> round = (o, to) =>
            { var d = (to - o).normalized; var hs = Physics.RaycastAll(o, d, gun.rangeM, ~0, QueryTriggerInteraction.Ignore); System.Array.Sort(hs, (x, y) => x.distance.CompareTo(y.distance));
              foreach (var h in hs) { if ((bool)mMine.Invoke(gun, new object[] { h.collider })) continue; return (h.point, h.collider); } return (o + d * gun.rangeM, null); };
            board.SetActive(false); Physics.SyncTransforms();
            var muz = (Vector3)pMuz.GetValue(gun); var mrel = Quaternion.Inverse(yawQ) * (muz - body); var (ap, ac) = aim(); var (rp, rc) = round(muz, ap);
            float aCam = (ap - cp).magnitude, aAhead = Vector3.Dot(ap - chest, yawQ * Vector3.forward), off = (rp - ap).magnitude, ang = Vector3.Angle(ap - muz, fw); float chestAlong = Vector3.Dot(chest - cp, fw);
            bool own = ac && (ac.name == "body keep-out" || ac.transform.IsChildOf(pl.transform)), near = ac && aCam < chestAlong, behind = aAhead < 0f;
            shotTurns++; if (own) shotOwn++; if (near) shotNear++; if (off > 0.3f) shotOff++; if (behind) shotBehind++;
            CamSay($"    aim, {when}: the camera {rel.z:0.00} m ahead, {rel.x:0.00} m right, {rel.y:0.00} m over his feet, looks {Mathf.DeltaAngle(0f, cam.transform.eulerAngles.x):0} deg down, side {fc.SideM:0.00}, slot {fc.SlotNow:0.00}, room {fc.RoomNow:0.00}, arm {fc.DistNow:0.00}; aiming {gun.Aiming}; the muzzle {mrel.z:0.00} m ahead, {mrel.x:0.00} m right, {mrel.y:0.00} m over his feet");
            CamSay($"      as the place stands: the crosshair is on {(ac ? ac.name : "nothing within range")} at {aCam:0.00} m from the camera, {aAhead:0.00} m ahead of his chest{(own ? " = HIS OWN BODY'S KEEP-OUT" : "")}{(near && !own ? " = NEARER THAN HE IS" : "")}{(behind ? " = BEHIND HIM" : "")}; the round from the muzzle lands on {(rc ? rc.name : "nothing")} {off:0.00} m from the crosshair point; the round's line is {ang:0} deg off the view's line");
            float[] D = { 2f, 5f, 10f, 30f };
            for (int i = 0; i < 4; i++)
            {
                var P = cp + fw * (chestAlong + D[i]); board.SetActive(false); Physics.SyncTransforms(); var (np, nc) = aim(); float nd = (np - cp).magnitude, bd = chestAlong + D[i];
                if (nc && nd < bd - 0.05f) { CamSay($"      board {D[i]:0} m ahead of his chest: not set, the crosshair meets {nc.name} first at {nd:0.00} m from the camera ({nd - chestAlong:0.00} m ahead of his chest)"); continue; }
                board.transform.SetPositionAndRotation(P + fw * 0.025f, Quaternion.LookRotation(fw)); board.SetActive(true); Physics.SyncTransforms(); var (bp, bc) = aim(); var (sp, sc) = round(muz, bp);
                bool on = bc && bc.gameObject == board, hit = sc && sc.gameObject == board; shotBoardOf[i]++; if (on) shotBoardOn[i]++; if (on && hit && (sp - bp).magnitude < 0.1f) shotBoardHit[i]++;
                CamSay($"      board {D[i]:0} m ahead of his chest: the crosshair on {(on ? "the board" : bc ? bc.name : "nothing")}; the round lands on {(hit ? "the board" : sc ? sc.name + $" ({(sp - muz).magnitude:0.00} m from the muzzle)" : "nothing")}, {(sp - bp).magnitude:0.00} m from the crosshair point");
            }
            board.SetActive(false); Physics.SyncTransforms();
        }
        static void ShotSum(string where)
        {
            string b = ""; float[] D = { 2f, 5f, 10f, 30f }; for (int i = 0; i < 4; i++) b += $" {D[i]:0} m: board set in {shotBoardOf[i]}, crosshair on it {shotBoardOn[i]}, round within 0.1 m of the crosshair {shotBoardHit[i]};";
            CamSay($"  AIM NUMBERS, {where}: of {shotTurns} measures: the crosshair on his own body's keep-out in {shotOwn}; on something nearer than he is in {shotNear}; on a point behind him in {shotBehind}; the round more than 0.3 m from the crosshair point in {shotOff}. Boards:{b}");
            shotTurns = shotOwn = shotNear = shotOff = shotBehind = 0; for (int i = 0; i < 4; i++) shotBoardOf[i] = shotBoardOn[i] = shotBoardHit[i] = 0;
        }
        static IEnumerator HullCamShot(Vector3 hb, float yawF, float p0)
        {
            var pat = CrashWatchPatrol.I; var r = CrashWatchRig.I; bool took = false; if (pat && T.Player) { T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, yawF); yield return Seconds(0.6f); took = pat.TakeRifle(); yield return Seconds(0.6f); }
            CamSay($"  FORCED: he was set down at the lying rifle and the game's own TakeRifle was called: {(took ? "he has the rifle" : "NOT taken")}; rifle in his hands: {(pat ? pat.HasRifle : false)}; the gun script on: {(pat && pat.Gun ? pat.Gun.enabled : false)}");
            if (!pat || !pat.Gun || !pat.HasRifle) { CamCheck(false, "aim: he has the rifle (without it nothing below is measured)"); yield break; }
            var gun = pat.Gun; var board = GameObject.CreatePrimitive(PrimitiveType.Cube); board.name = "aim board (probe)"; board.transform.localScale = new Vector3(4f, 4f, 0.05f); board.GetComponent<Renderer>().enabled = false; board.SetActive(false);
            foreach (var (nm, pitch) in new[] { ("start view", p0), ("level view", 0f) })
            {
                for (int k = 0; k < 8; k++)
                {
                    var pl = T.Player; var fc = T.Camera; if (!pl || !fc) { CamSay("  his body or camera is gone; the rest is not run"); yield break; }
                    float yaw = yawF + k * 45f; GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; pl.Teleport(hb + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = pitch; fc.ResetClip(); yield return Seconds(2.5f);
                    CamSay($"  in the hull, {nm}, turn {k * 45} deg"); ShotMeasure(fc, pl, gun, board, yaw, "from the hip");
                    GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return Seconds(1.2f); ShotMeasure(fc, pl, gun, board, yaw, "aiming (FORCED by the gate's aim switch)");
                    if (pitch == p0) CamStill(fc, pl, $"shot_turn{k * 45}_aiming"); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false;
                }
                ShotSum($"in the hull, {nm}, 8 turns, hip and aiming");
            }
            { var sp = r.SpawnAt; var away = Flat(sp - hb); away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward; Vector3 og = sp; bool found = false; var pl = T.Player; var fc = T.Camera;
              for (int i = 0; i < 40 && !found; i++) { var c = sp + away * (i * 3f); c.y = r.StandY(c.x, c.z); bool free = true; for (int k = 0; k < 16 && free; k++) { var d = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward; foreach (float hh in new[] { 1.2f, 2.4f }) if (CamLine(c + Vector3.up * hh, c + Vector3.up * hh + d * 8f, pl, out _, 0f)) free = false; } if (free) { og = c; found = true; } }
              CamSay($"  open ground: {(found ? "a spot with nothing within 8 m at 1.2 and 2.4 m height" : "NO free spot found, where he wakes is used")}, {Flat(og - hb).magnitude:0} m from his hull place");
              foreach (var (nm, pitch) in new[] { ("level view", 0f), ("start view", p0) })
                for (int k = 0; k < 4; k++)
                {
                    float yaw = k * 90f; GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; pl.Teleport(og + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = pitch; fc.ResetClip(); yield return Seconds(2.5f);
                    CamSay($"  open ground, {nm}, turn {k * 90} deg"); ShotMeasure(fc, pl, gun, board, yaw, "from the hip");
                    GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return Seconds(1.2f); ShotMeasure(fc, pl, gun, board, yaw, "aiming (FORCED by the gate's aim switch)"); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false;
                }
              ShotSum("open ground, level and start view, 4 turns each, hip and aiming"); }
            Object.Destroy(board);
        }
        // HULL-CAM-1 r9-3 (owed: why he stands 8 mm lower in the full run than alone): his height and the snow under his feet at his hull place, standing still and then set down again and again as the full run does
        static void SinkLine(Walker pl, string when)
        {
            var p = pl.transform.position; var g = pl.Ground; var f = g as IFirmGround;
            CamSay($"    {when}: his feet at height {p.y:0.0000}; the ground {g.GroundHeight(p.x, p.z):0.0000}, the snow on it {g.SnowDepth(p.x, p.z) * 1000f:0.0} mm, its top {g.SurfaceHeight(p.x, p.z):0.0000}; firm at {(f != null ? f.FirmHeight(p.x, p.z).ToString("0.0000") : "?")}, loose {(f != null ? (f.LooseDepth(p.x, p.z) * 1000f).ToString("0.0") : "?")} mm; his feet {(f != null ? ((p.y - f.FirmHeight(p.x, p.z)) * 1000f).ToString("0.0") : "?")} mm over the firm; place ({p.x:0.000}, {p.z:0.000})");
        }
        static IEnumerator HullCamSink(Vector3 hb, float yawF, float p0)
        {
            var pl = T.Player; var fc = T.Camera;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamSinkFar") >= 0)
            {   // the control: the same 60 s on snow far from any fire (is it the fire's heat or his standing that takes the snow down?)
                var r = CrashWatchRig.I; var away = Flat(r.SpawnAt - hb); away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward; var c = hb + away * 30f; c.y = r.StandY(c.x, c.z);
                pl.Teleport(c + Vector3.up * 0.1f, yawF); fc.Yaw = yawF; fc.Pitch = p0; fc.ResetClip();
                CamSay($"  C (control): set down once on snow {Flat(c - hb).magnitude:0} m from his hull place and its fire, then standing still 60 s"); yield return Seconds(1f); SinkLine(pl, "after 1 s");
                for (int i = 1; i <= 6; i++) { yield return Seconds(10f); if (!pl) { CamSay("    his body is gone (he died); stopped"); yield break; } SinkLine(pl, $"after {i * 10 + 1} s"); }
                yield break;
            }
            pl.Teleport(hb + Vector3.up * 0.1f, yawF); fc.Yaw = yawF; fc.Pitch = p0; fc.ResetClip();
            CamSay("  A: set down once at his hull place, then standing still 60 s"); yield return Seconds(1f); SinkLine(pl, "after 1 s");
            for (int i = 1; i <= 6; i++) { yield return Seconds(10f); SinkLine(pl, $"after {i * 10 + 1} s"); }
            CamSay("  B: set down again at the same place every 5.5 s, turned 22.5 deg each time, 16 times (as the full aim run does)");
            for (int k = 0; k < 16; k++) { if (!pl) { CamSay("    his body is gone (he died: the patrol reaches him unarmed); stopped"); yield break; } float yaw = yawF + k * 22.5f; pl.Teleport(hb + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = p0; yield return Seconds(5.5f); SinkLine(pl, $"set-down {k + 1}, after 5.5 s"); }
        }
        // GUN-KEEPOUT-1 (Coder 5, the Lead 12-27): real rounds FIRED (the gate's own trigger) in turns where the middle of the picture passes through the hold's "body keep-out" capsule, and in control turns.
        // Per turn: where the gun's own AimPoint is, one round with nothing added (where its tracer ends, which miss counter moved, his health), then one round with a stand-in enemy set on the middle line of the picture
        sealed class FireTarget : MonoBehaviour, IHit { public int N; public void Hit(float dmg, Vector3 point, bool weakPoint) { N++; } }
        static int fireCap, fireCapStop, fireCapEnemy, fireFree, fireFreeEnemy, fireRounds, fireOpen;
        static IEnumerator FireOne(GE.Survival.Core.FollowCamera fc, Walker pl, GE.Survival.Loop.GunPlay.LoopGun gun, FireTarget tgt, string place)
        {
            const System.Reflection.BindingFlags BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
            var tG = gun.GetType(); var mAim = tG.GetMethod("AimPoint", BF); var pMuz = tG.GetProperty("Muzzle", BF); var fTr = tG.GetField("tracers", BF);
            System.Func<(Vector3 p, Collider c)> aim = () => { var a = new object[] { null }; var pt = (Vector3)mAim.Invoke(gun, a); return (pt, (Collider)a[0]); };
            System.Func<(Vector3 a, Vector3 b, float t)> lastTrace = () => { Vector3 a = default, b = default; float best = -1f; foreach (var x in (System.Collections.IEnumerable)fTr.GetValue(gun)) { var L = (LineRenderer)x.GetType().GetField("L").GetValue(x); float t = (float)x.GetType().GetField("T").GetValue(x); if (t > best) { best = t; a = L.GetPosition(0); b = L.GetPosition(1); } } return (a, b, best); };
            var cam = fc.Cam; tgt.gameObject.SetActive(false); Physics.SyncTransforms();
            GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return Seconds(1.2f);
            var cp = cam.transform.position; var fw = cam.transform.forward; var (ap, ac) = aim(); bool cap = ac && ac.name == "body keep-out";
            // the middle line of the picture past his own things: what the + is on to the eye
            float seeD = gun.rangeM; string seeN = "nothing within range"; foreach (var h in Physics.RaycastAll(cp, fw, gun.rangeM, ~0, QueryTriggerInteraction.Ignore)) { if (CamMine(h.collider, pl) || h.distance >= seeD || h.distance <= 0.3f) continue; seeD = h.distance; seeN = h.collider.name; }
            var seeP = cp + fw * seeD; var body = pl.transform.position; var keep = ac && cap ? ac : null;
            CamSay($"  {place}: the gun's aim point is on {(ac ? ac.name : "nothing within range")} at {(ap - cp).magnitude:0.00} m from the camera{(cap ? " = THE UNSEEN CAPSULE ROUND HIM" : "")}; to the eye the middle of the picture is on {seeN} at {seeD:0.00} m; the two points are {(ap - seeP).magnitude:0.00} m apart{(keep ? $"; the capsule's parent chain holds a thing that takes hits: {(keep.GetComponentInParent<IHit>() != null ? "YES (" + keep.GetComponentInParent<IHit>().GetType().Name + ")" : "no")}" : "")}");
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1)
                {   // the stand-in enemy on the middle line: 6 m ahead of his chest, or 0.15 m in front of what the eye sees there if that is nearer
                    float d = Mathf.Min(Vector3.Dot(body + Vector3.up * 1.3f - cp, fw) + 6f, seeD - 0.15f);
                    tgt.transform.SetPositionAndRotation(cp + fw * d, Quaternion.LookRotation(Vector3.ProjectOnPlane(fw, Vector3.up).sqrMagnitude > 0.01f ? Vector3.ProjectOnPlane(fw, Vector3.up) : Vector3.forward)); tgt.gameObject.SetActive(true); Physics.SyncTransforms(); yield return Seconds(0.3f);
                    var (ap2, ac2) = aim(); CamSay($"    the stand-in enemy (a 0.6 x 1.8 m plate, 0.1 m thick, that takes hits) set on the middle line {d:0.00} m from the camera, {Flat(tgt.transform.position - body).magnitude:0.00} m from him; the gun's aim point is now on {(ac2 ? ac2.name : "nothing")} at {(ap2 - cp).magnitude:0.00} m");
                }
                int sh0 = gun.Shots, rs0 = gun.RifleShots, pe0 = gun.Pellets, hi0 = gun.Hits, ms0 = gun.MissSnow, mw0 = gun.MissWood, mh0 = gun.MissHard, su0 = gun.SelfHurts, n0 = tgt.N, mag0 = gun.InMag; float hp0 = gun.Hp, t0 = lastTrace().t; var muz = (Vector3)pMuz.GetValue(gun);
                GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = true; yield return null; yield return null; yield return Seconds(0.25f);
                var tr = lastTrace(); bool fired = gun.Shots > sh0 && tr.t > t0; fireRounds += gun.Shots - sh0;
                string where = "no round left the gun"; if (fired)
                {
                    float toAim = (tr.b - ap).magnitude, toSee = (tr.b - seeP).magnitude, len = (tr.b - tr.a).magnitude, back = Vector3.Angle(tr.b - tr.a, fw);
                    where = $"{gun.Shots - sh0} round(s) ({gun.RifleShots - rs0} rifle, {gun.Pellets - pe0} line(s)), the magazine {mag0} -> {gun.InMag}; the tracer runs {len:0.00} m from the muzzle and ends {toAim:0.00} m from the gun's aim point and {toSee:0.00} m from what the eye has under the middle; its line is {back:0} deg off the view's line";
                    bool atCap = false; foreach (var kc in Object.FindObjectsByType<CapsuleCollider>(FindObjectsSortMode.None)) if (kc.name == "body keep-out" && (kc.ClosestPoint(tr.b) - tr.b).magnitude < 0.05f) atCap = true;
                    where += atCap ? "; THE ROUND ENDS ON HIS OWN UNSEEN CAPSULE" : "; the round does not end on his capsule";
                    if (pass == 0) { if (cap) { fireCap++; if (atCap) fireCapStop++; } else { fireFree++; if (atCap) fireCapStop++; } }
                }
                CamSay($"    round {pass + 1}{(pass == 1 ? " (the stand-in enemy in line)" : " (the place as it stands)")}: {where}; hits on things that take hits {gun.Hits - hi0}, the stand-in enemy hit {tgt.N - n0} time(s); miss marks: snow {gun.MissSnow - ms0}, wood {gun.MissWood - mw0}, hard {gun.MissHard - mh0}; his own health in the gun's count {hp0:0.0} -> {gun.Hp:0.0}, hurt by himself {gun.SelfHurts - su0} time(s)");
                if (pass == 1 && fired) { if (cap && tgt.N > n0) fireCapEnemy++; if (!cap && tgt.N > n0) { fireFreeEnemy++; if (place.StartsWith("open")) fireOpen++; } }
                yield return Seconds(0.4f);
            }
            tgt.gameObject.SetActive(false); Physics.SyncTransforms(); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false;
        }
        static IEnumerator HullCamFire(Vector3 hb, float yawF, float p0)
        {
            var pat = CrashWatchPatrol.I; var r = CrashWatchRig.I; bool took = false; if (pat && T.Player) { T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, yawF); yield return Seconds(0.6f); took = pat.TakeRifle(); yield return Seconds(0.6f); }
            CamSay($"  FORCED: he was set down at the lying rifle and the game's own TakeRifle was called: {(took ? "he has the rifle" : "NOT taken")}; rifle in his hands: {(pat ? pat.HasRifle : false)}; the gun script on: {(pat && pat.Gun ? pat.Gun.enabled : false)}; aiming and the trigger are FORCED by the gate's switches (the real path is the mouse)");
            if (!pat || !pat.Gun || !pat.HasRifle) { CamCheck(false, "fire: he has the rifle (without it nothing below is measured)"); yield break; }
            var gun = pat.Gun; var box = GameObject.CreatePrimitive(PrimitiveType.Cube); box.name = "stand-in enemy (probe)"; box.transform.localScale = new Vector3(0.6f, 1.8f, 0.1f); var tgt = box.AddComponent<FireTarget>(); box.SetActive(false);
            fireCap = fireCapStop = fireCapEnemy = fireFree = fireFreeEnemy = fireRounds = fireOpen = 0;
            foreach (int deg in new[] { 45, 0, 180, 225 })
            {
                var pl = T.Player; var fc = T.Camera; if (!pl || !fc) { CamSay("  his body or camera is gone; the rest is not run"); yield break; }
                float yaw = yawF + deg; GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; pl.Teleport(hb + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = p0; fc.ResetClip(); yield return Seconds(2.5f);
                yield return FireOne(fc, pl, gun, tgt, $"in the hull, start view, turn {deg} deg");
            }
            { var sp = r.SpawnAt; var away = Flat(sp - hb); away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward; Vector3 og = sp; bool found = false; var pl = T.Player; var fc = T.Camera; if (!pl || !fc) { CamSay("  his body or camera is gone; the rest is not run"); yield break; }
              for (int i = 0; i < 40 && !found; i++) { var c = sp + away * (i * 3f); c.y = r.StandY(c.x, c.z); bool free = true; for (int k = 0; k < 16 && free; k++) { var d = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward; foreach (float hh in new[] { 1.2f, 2.4f }) if (CamLine(c + Vector3.up * hh, c + Vector3.up * hh + d * 8f, pl, out _, 0f)) free = false; } if (free) { og = c; found = true; } }
              CamSay($"  open ground (the control): {(found ? "a spot with nothing within 8 m at 1.2 and 2.4 m height" : "NO free spot found, where he wakes is used")}, {Flat(og - hb).magnitude:0} m from his hull place");
              foreach (int deg in new[] { 0, 180 })
              { GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; pl.Teleport(og + Vector3.up * 0.1f, deg); fc.Yaw = deg; fc.Pitch = p0; fc.ResetClip(); yield return Seconds(2.5f); yield return FireOne(fc, pl, gun, tgt, $"open ground, start view, turn {deg} deg"); } }
            CamSay($"  FIRE NUMBERS: {fireRounds} rounds fired. Turns with the aim point on the capsule: {fireCap}; rounds that ended on the capsule (within 0.05 m of it), all turns: {fireCapStop}; with the stand-in enemy in line it was hit in {fireCapEnemy} of {fireCap}. Turns with the aim point not on the capsule: {fireFree}; the stand-in enemy hit in {fireFreeEnemy} of {fireFree}");
            CamCheck(fireCap == 0, $"KEEP-OUT: the gun's aim point is never on his own unseen capsule ({fireCap} of {fireCap + fireFree} turns)");
            CamCheck(fireCapStop == 0, $"KEEP-OUT: no fired round ends on his own unseen capsule ({fireCapStop} rounds)");
            if (fireCap > 0) CamCheck(fireCapEnemy == fireCap, $"KEEP-OUT: where the gun's aim point is on the capsule, an enemy standing on the middle line is hit ({fireCapEnemy} of {fireCap})");
            CamSay($"  (hull turns with the aim point not on the capsule: the stand-in enemy is not always hit, a wall between the muzzle and it can stop the round; that is the camera standing off his shoulder, another matter: numbers above)");
            CamCheck(fireOpen == 2, $"control: on open ground the stand-in enemy on the middle line is hit in both turns ({fireOpen} of 2)");
            Object.Destroy(box);
        }
        static IEnumerator HullCamHop(Vector3 hb, float yawF, float p0)
        {
            var fcl = Object.FindAnyObjectByType<GE.Survival.AnimMix.FreeClimber>(); if (!fcl) { CamSay("  no free climber in the scene; not run"); yield break; }
            bool lookOffWant = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwLookOff") >= 0; int lookLost = 0; GE.Survival.AnimMix.FreeClimber.GateLookMendOff = lookOffWant;
            CamSay($"  the look-through mend for this run: {(GE.Survival.AnimMix.FreeClimber.GateLookMendOff ? "OFF (before, -cwLookOff)" : "on (after)")}");
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamRifle") >= 0)
            { var pat = CrashWatchPatrol.I; bool took = false; if (pat && T.Player) { T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, yawF); yield return Seconds(0.6f); took = pat.TakeRifle(); yield return Seconds(0.6f); }
              CamSay($"  FORCED (-cwCamRifle): he was set down at the lying rifle and the game's own TakeRifle was called: {(took ? "he has the rifle" : "NOT taken")}; rifle in his hands: {(pat ? pat.HasRifle : false)}"); }
            In5.Begin(); int turnsThrough = 0, turnsWall = 0, turnsOut = 0, turnsOutBad = 0, turnsCov = 0, turnsBody = 0, jumps = 0; float worstWall = 0f, worstThrough = 0f;
            for (int k = 0; k < 8; k++)
            {
                var pl = T.Player; var fc = T.Camera; if (!pl || !fc) { CamSay("  his body or camera is gone; the rest is not run"); break; }
                float yaw = yawF + k * 45f; pl.Teleport(hb + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = p0; fc.ResetClip(); yield return Seconds(2.5f); CamWhy(fc, pl, yaw, $"turn {k * 45} deg, standing 2.5 s, before the hop");
                float y0 = pl.transform.position.y, hi = 0f, tThrough = 0f, tWall = 0f, tOut = 0f, tOutBad = 0f, nearMax = 0f, near1Max = 0f, tNear = 0f, covMax = 0f, covNfMax = 0f, covRun = 0f, covLong = 0f, covNfRun = 0f, covNfLong = 0f, inMin = 9f, seenMin = 9f, inRun = 0f, inLong = 0f, seenRun = 0f, seenLong = 0f, bodyMin = 9f, t0 = Time.time; int fr = 0; string names = ""; bool outStill = false, outStill2 = false, midStill = false, tightStill = false, worstStill = false, haveBody = true; var own = new OwnTrack(); bool ownDummy = true;
                bool roofHim = CamLine(pl.transform.position + Vector3.up * 1.7f, pl.transform.position + Vector3.up * 7f, pl, out _, 0f);
                In5.Hold(Key.Space, true);
                while (Time.time - t0 < 2.5f)
                {
                    if (Time.time - t0 > 0.1f) In5.Hold(Key.Space, false); In5.Tick(); yield return null; fr++; float dt = Time.deltaTime;
                    if (GE.Survival.AnimMix.FreeClimber.GateLookMendOff != lookOffWant) { lookLost++; GE.Survival.AnimMix.FreeClimber.GateLookMendOff = lookOffWant; } // round 3: the switch is held every frame (one before run read as a run with the mend on)
                    hi = Mathf.Max(hi, pl.transform.position.y - y0); var cp = fc.Cam.transform.position;
                    if (fcl.Through > 0) tThrough += dt;
                    { CamCovered(fc.Cam, pl, out float cv, out float cvNf); own.Tick(fc, pl, dt, $"at {Time.time - t0:0.0} s"); covMax = Mathf.Max(covMax, cv); covNfMax = Mathf.Max(covNfMax, cvNf); covRun = cv > 0.25f ? covRun + dt : 0f; covLong = Mathf.Max(covLong, covRun); covNfRun = cvNf > 0.25f ? covNfRun + dt : 0f; covNfLong = Mathf.Max(covNfLong, covNfRun);
                      if (CamBody(fc.Cam, pl, out float bi, out float bs)) { inMin = Mathf.Min(inMin, bi); seenMin = Mathf.Min(seenMin, bs); inRun = bi < 0.5f ? inRun + dt : 0f; inLong = Mathf.Max(inLong, inRun); seenRun = bs < 0.5f ? seenRun + dt : 0f; seenLong = Mathf.Max(seenLong, seenRun); } else haveBody = false;
                      if (!worstStill && (covNfRun > 0.5f || inRun > 0.5f)) { worstStill = true; CamStill(fc, pl, $"hop_turn{k * 45}_over_a_limit_for_0.5s"); } }
                    { CamShares(fc.Cam, pl, out float bAll, out float nAll); nearMax = Mathf.Max(nearMax, nAll); float n1 = CamNearer(fc.Cam, pl, 1f); if (n1 > near1Max + 0.001f) { near1Max = n1; } if (!tightStill && Time.time - t0 >= 1.2f) { tightStill = true; CamStill(fc, pl, $"hop_turn{k * 45}_at_1.2s"); } bodyMin = Mathf.Min(bodyMin, bAll); if (nAll > 0.25f) tNear += dt; } // the Checker 12-27: the covered share in every frame of every turn, roof or not
                    if (CamLine(pl.transform.position + Vector3.up * 1.6f, cp, pl, out var wh, 0.02f)) { tWall += dt; if (names.IndexOf(wh.collider.name) < 0) names += " " + wh.collider.name; }
                    if (roofHim && !Physics.Raycast(cp, Vector3.up, 8f, ~0, QueryTriggerInteraction.Ignore)) { tOut += dt; CamShares(fc.Cam, pl, out float bodyS, out float nearS); var hv = fc.Cam.WorldToViewportPoint(pl.transform.position + Vector3.up * 1.6f); if (CamLine(pl.transform.position + Vector3.up * 1.6f, cp, pl, out _, 0.02f) || nearS > 0.25f || hv.z < 0f || hv.x < 0f || hv.x > 1f || hv.y < 0f || hv.y > 1f) tOutBad += dt; if (!outStill) { outStill = true; CamStill(fc, pl, $"hop_turn{k * 45}_camera_out_first_frame"); } if (tOut > 0.3f && !outStill2) { outStill2 = true; CamStill(fc, pl, $"hop_turn{k * 45}_camera_out_after_0.3s"); } }
                    if (!midStill && Time.time - t0 >= 0.6f) { midStill = true; CamStill(fc, pl, $"hop_turn{k * 45}_at_0.6s"); }
                }
                In5.Hold(Key.Space, false); In5.Tick(); if (hi > 0.15f) jumps++;
                if (tThrough > 0f) turnsThrough++; if (tWall > 0f) turnsWall++; if (tOut > 0f) turnsOut++; if (tOutBad > 0f) turnsOutBad++; worstWall = Mathf.Max(worstWall, tWall); worstThrough = Mathf.Max(worstThrough, tThrough);
                CamSay($"  hop at his hull place, turn {k * 45,3} deg ({fr} frames): he rose {hi:0.00} m; something looked through for {tThrough:0.00} s; a wall between his head and the camera for {tWall:0.00} s{(names == "" ? "" : " (" + names.Trim() + ")")}; the camera with no roof over it (he has one: {roofHim}) for {tOut:0.00} s, of that with him not seen or the picture covered {tOutBad:0.00} s; in all frames of the turn: the share of the picture nearer than 0.3 m at the most {nearMax:0.00}, over a quarter for {tNear:0.00} s; the share nearer than 1 m at the most {near1Max:0.00}; his body fills at the least {bodyMin:0.000} of the picture");
                bool redA = covNfLong > 0.5f, redB = haveBody && inLong > 0.5f; if (redA) turnsCov++; if (redB) turnsBody++;
                CamSay($"    picture, turn {k * 45,3} deg: (a) covered by the WORLD nearer than he is (his own body apart, see c): at the most {covMax:0.00} of the picture (without the floor {covNfMax:0.00}); over a quarter for {covLong:0.00} s unbroken (without the floor {covNfLong:0.00} s); (b) {(haveBody ? $"of 16 points of his body at the least {inMin:0.00} inside the frame, under half for {inLong:0.00} s unbroken; inside and not hidden at the least {seenMin:0.00}, under half for {seenLong:0.00} s unbroken" : "his body's bones were not found, not measured")}; {own.Say()}; at the Lead's starting limits: {(redA || redB || own.Red ? "RED" + (redA ? " (a)" : "") + (redB ? " (b)" : "") + (own.Red ? " (c)" : "") : "ok")}");
            }
            In5.End(); bool lookWasOff = GE.Survival.AnimMix.FreeClimber.GateLookMendOff; GE.Survival.AnimMix.FreeClimber.GateLookMendOff = false;
            CamCheck(jumps == 8, $"H0: he does jump in every turn ({jumps} of 8 rose more than 0.15 m); without a jump the lines below prove nothing");
            CamCheck(turnsThrough == 0, $"H1: after a hop inside the hull nothing is looked through ({turnsThrough} of 8 turns with something looked through, the longest {worstThrough:0.00} s)");
            CamCheck(turnsWall == 0, $"H2: after a hop inside the hull never a wall between his head and the camera ({turnsWall} of 8 turns, the longest {worstWall:0.00} s)");
            CamSay($"  NUMBERS, not yet a gate line (the Lead 12-27, starting limits): (a) more than a quarter of the picture covered by something nearer than he is, the floor left out, for longer than 0.5 s unbroken: {turnsCov} of 8 turns; (b) less than half of his body inside the frame for longer than 0.5 s unbroken: {turnsBody} of 8 turns; the look-through mend: {(lookWasOff ? "OFF (before)" : "on (after)")}; the switch was found changed and set again in {lookLost} frames");
            CamSay($"  note: the camera has no roof straight over it (a line with no width, straight up 8 m) in {turnsOut} of 8 turns; that alone is not a fault (the Lead 12-27: judged by picture)");
            CamCheck(turnsOutBad == 0, $"H3: where the camera has no roof over it after a hop inside the hull, he is still seen and the picture is not covered: no wall between his head and the camera, his head inside the picture, not more than a quarter of the picture nearer than 0.3 m ({turnsOutBad} of 8 turns fail this)");
        }
        static IEnumerator HullCam()
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var pl = T.Player; var fc = T.Camera;
            { float t = Time.time; while ((pat == null || !pat.Armed || !r.HullNightLaid) && Time.time - t < 90f) { pat = CrashWatchPatrol.I; yield return null; } }
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/anim/hull-cam-1/")); Directory.CreateDirectory(outDir); pre = $"{CamTag}_seed{seed}_";
            camLines = outDir + $"hull_cam_lines_{CamTag}_seed{seed}.txt"; camOpen = outDir + $"open_ground_pose_{CamTag}_seed{seed}.txt"; File.WriteAllText(camLines, ""); File.WriteAllText(camOpen, "");
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamOff") >= 0 && fc.Clip != null) fc.Clip.roomOn = false; // "before": the one switch off (the lines say so)
            string clipSet = ""; { var av = System.Environment.GetCommandLineArgs(); for (int ai = 0; ai + 1 < av.Length; ai++) if (av[ai] == "-cwClip" && fc.Clip != null) { var kv = av[ai + 1].Split('='); var fi = kv.Length == 2 ? fc.Clip.GetType().GetField(kv[0]) : null; if (fi == null) { CamCheck(false, $"-cwClip {av[ai + 1]}: no such number on the camera"); continue; } if (fi.FieldType == typeof(bool)) fi.SetValue(fc.Clip, kv[1] == "true" || kv[1] == "1"); else if (fi.FieldType == typeof(int)) fi.SetValue(fc.Clip, int.Parse(kv[1])); else fi.SetValue(fc.Clip, float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture)); clipSet += " " + av[ai + 1]; } } // CAM-TIGHT-1: one of the camera's numbers set for this run only (-cwClip name=value)
            /* TRUNK-MERGE-1: CAM-TIGHT-1 is behind its switch (cam.tight, off in the game); this probe measures it, so it turns it on unless -camTightOff */ GE.Survival.Core.FollowCamera.TightOn = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-camTightOff") < 0; CamSay($"  the CAM-TIGHT-1 switch (cam.tight) for this run: {(GE.Survival.Core.FollowCamera.TightOn ? "ON" : "OFF")}");
            bool camPlay = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamPlay") >= 0; if (camPlay && fc.Clip != null) { fc.Clip.roomAnyRoof = false; fc.Clip.roomKeepIn = false; fc.Clip.roomSlotArmM = 0f; } // CAM-TIGHT-1: the camera of the play branch (the room rule in its first form: no keep-in, no left shoulder, no looking-down pose), by its three switches
            CamSay($"=== HULL-CAM-1 ({CamTag}), seed {T.Seed}, {O.Clock.Face}: his own camera at his hull place; the slot rule on: {fc.Clip != null && fc.Clip.slotOn}, the room rule on: {fc.Clip != null && fc.Clip.roomOn}; {(clipSet != "" ? "SET FOR THIS RUN:" + clipSet + "; " : "")}{(camPlay ? "THE PLAY BRANCH'S CAMERA (-cwCamPlay: under any roof off, keep-in off, the looking-down pose off)" : "the camera of this branch")}; the camera's numbers: back {fc.Settings.back}, up {fc.Settings.up}, right {fc.Settings.right}, start view {fc.Settings.startPitchDeg} deg down ===");
            if (!r.HullNightLaid) { CamCheck(false, "the hull night is laid (his hull place exists)"); yield break; }
            var hb = r.HullBodyAt; var toF = Flat(r.HullFireAt - hb); float yawF = Mathf.Atan2(toF.x, toF.z) * Mathf.Rad2Deg; float p0 = fc.Settings.startPitchDeg;
            // how tight is it there: the room round him at chest height and over his head
            { string room = ""; var chest = hb + Vector3.up * 1.3f; for (int k = 0; k < 8; k++) { var d = Quaternion.Euler(0f, yawF + k * 45f, 0f) * Vector3.forward; room += $" {k * 45}: {(CamLine(chest, chest + d * 6f, pl, out var h, 0f) ? h.distance.ToString("0.0") + " m " + h.collider.name : "open")};"; }
              CamSay($"  his hull place ({hb.x:0.0}, {hb.y:0.0}, {hb.z:0.0}), the hull fire {toF.magnitude:0.0} m away: the room at chest height, degrees from facing the fire:{room} over his head: {(CamLine(hb + Vector3.up * 1.0f, hb + Vector3.up * 7f, pl, out var hu, 0f) ? (hu.distance + 1f).ToString("0.0") + " m over his feet, " + hu.collider.name : "open")}"); }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamTight") >= 0) { yield return TightCam(hb, yawF, p0); yield break; } // CAM-TIGHT-1: rooms that are not the hull
            if (Arg("-cwCamSide")) { yield return SideCam(yawF, p0); yield break; } // CAM-TIGHT-2: the side offset over a full turn
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamSink") >= 0) { yield return HullCamSink(hb, yawF, p0); yield break; } // r9-3: only the 8 mm
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamShot") >= 0) { yield return HullCamShot(hb, yawF, p0); yield break; } // HULL-PICTURE-1: only the aim
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamFire") >= 0) { yield return HullCamFire(hb, yawF, p0); yield break; } // GUN-KEEPOUT-1: only the fired rounds
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamHop") >= 0) { yield return HullCamHop(hb, yawF, p0); yield break; } // LOOK-THROUGH-1: only the hop inside the hull
            int W = 0, F = 0, FO = 0, B = 0; float MB = 0f;
            yield return CamPlace("his hull place, facing the fire", "hull_place", hb, yawF, p0, true, false, (w, f, fo, b, mb) => { W = w; F = f; FO = fo; B = b; MB = mb; });
            CamCheck(W == 0, $"1: at his hull place, 8 turns, start view: never a wall between his head and the camera ({W} of 8 turns with one)");
            CamCheck(FO > 0 && F == FO, $"1: ... the floor 1 to 2 m in front of him in clear view in every turn that has floor there ({F} of {FO} turns; a point behind a wall is not counted)");
            CamCheck(B == 0, $"1: ... his body never more than a quarter of the picture ({B} of 8 turns over 25%; the most {MB * 100f:0}%)");
            yield return CamPlace("his hull place, looking 35 deg down", "hull_place_down", hb, yawF, 35f, true, false, (w, f, fo, b, mb) => { W = w; F = f; FO = fo; B = b; MB = mb; });
            CamCheck(W == 0, $"2: the same looking 35 deg down (feeding the fire, picking up): never a wall between his head and the camera ({W} of 8)");
            CamCheck(FO > 0 && F == FO, $"2: ... the floor 1 to 2 m in front of him in clear view ({F} of {FO} turns)");
            CamCheck(B == 0, $"2: ... his body never more than a quarter of the picture ({B} of 8; the most {MB * 100f:0}%)");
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
