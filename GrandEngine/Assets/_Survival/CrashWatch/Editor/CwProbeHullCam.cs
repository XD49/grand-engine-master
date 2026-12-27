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
            In5.Begin(); int turnsThrough = 0, turnsWall = 0, turnsOut = 0, jumps = 0; float worstWall = 0f, worstThrough = 0f;
            for (int k = 0; k < 8; k++)
            {
                var pl = T.Player; var fc = T.Camera; if (!pl || !fc) { CamSay("  his body or camera is gone; the rest is not run"); break; }
                float yaw = yawF + k * 45f; pl.Teleport(hb + Vector3.up * 0.1f, yaw); fc.Yaw = yaw; fc.Pitch = p0; fc.ResetClip(); yield return Seconds(2.5f);
                float y0 = pl.transform.position.y, hi = 0f, tThrough = 0f, tWall = 0f, tOut = 0f, t0 = Time.time; int fr = 0; string names = "";
                bool roofHim = CamLine(pl.transform.position + Vector3.up * 1.7f, pl.transform.position + Vector3.up * 7f, pl, out _, 0f);
                In5.Hold(Key.Space, true);
                while (Time.time - t0 < 2.5f)
                {
                    if (Time.time - t0 > 0.1f) In5.Hold(Key.Space, false); In5.Tick(); yield return null; fr++; float dt = Time.deltaTime;
                    hi = Mathf.Max(hi, pl.transform.position.y - y0); var cp = fc.Cam.transform.position;
                    if (fcl.Through > 0) tThrough += dt;
                    if (CamLine(pl.transform.position + Vector3.up * 1.6f, cp, pl, out var wh, 0.02f)) { tWall += dt; if (names.IndexOf(wh.collider.name) < 0) names += " " + wh.collider.name; }
                    if (roofHim && !Physics.Raycast(cp, Vector3.up, 8f, ~0, QueryTriggerInteraction.Ignore)) tOut += dt;
                }
                In5.Hold(Key.Space, false); In5.Tick(); if (hi > 0.15f) jumps++;
                if (tThrough > 0f) turnsThrough++; if (tWall > 0f) turnsWall++; if (tOut > 0f) turnsOut++; worstWall = Mathf.Max(worstWall, tWall); worstThrough = Mathf.Max(worstThrough, tThrough);
                CamSay($"  hop at his hull place, turn {k * 45,3} deg ({fr} frames): he rose {hi:0.00} m; something looked through for {tThrough:0.00} s; a wall between his head and the camera for {tWall:0.00} s{(names == "" ? "" : " (" + names.Trim() + ")")}; the camera with no roof over it (he has one: {roofHim}) for {tOut:0.00} s");
            }
            In5.End();
            CamCheck(jumps == 8, $"H0: he does jump in every turn ({jumps} of 8 rose more than 0.15 m); without a jump the lines below prove nothing");
            CamCheck(turnsThrough == 0, $"H1: after a hop inside the hull nothing is looked through ({turnsThrough} of 8 turns with something looked through, the longest {worstThrough:0.00} s)");
            CamCheck(turnsWall == 0, $"H2: after a hop inside the hull never a wall between his head and the camera ({turnsWall} of 8 turns, the longest {worstWall:0.00} s)");
            CamCheck(turnsOut == 0, $"H3: after a hop inside the hull the camera never stands out from under the roof ({turnsOut} of 8 turns)");
        }
        static IEnumerator HullCam()
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var pl = T.Player; var fc = T.Camera;
            { float t = Time.time; while ((pat == null || !pat.Armed || !r.HullNightLaid) && Time.time - t < 90f) { pat = CrashWatchPatrol.I; yield return null; } }
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/anim/hull-cam-1/")); Directory.CreateDirectory(outDir); pre = $"{CamTag}_seed{seed}_";
            camLines = outDir + $"hull_cam_lines_{CamTag}_seed{seed}.txt"; camOpen = outDir + $"open_ground_pose_{CamTag}_seed{seed}.txt"; File.WriteAllText(camLines, ""); File.WriteAllText(camOpen, "");
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCamOff") >= 0 && fc.Clip != null) fc.Clip.roomOn = false; // "before": the one switch off (the lines say so)
            CamSay($"=== HULL-CAM-1 ({CamTag}), seed {T.Seed}, {O.Clock.Face}: his own camera at his hull place; the slot rule on: {fc.Clip != null && fc.Clip.slotOn}, the room rule on: {fc.Clip != null && fc.Clip.roomOn}; the camera's numbers: back {fc.Settings.back}, up {fc.Settings.up}, right {fc.Settings.right}, start view {fc.Settings.startPitchDeg} deg down ===");
            if (!r.HullNightLaid) { CamCheck(false, "the hull night is laid (his hull place exists)"); yield break; }
            var hb = r.HullBodyAt; var toF = Flat(r.HullFireAt - hb); float yawF = Mathf.Atan2(toF.x, toF.z) * Mathf.Rad2Deg; float p0 = fc.Settings.startPitchDeg;
            // how tight is it there: the room round him at chest height and over his head
            { string room = ""; var chest = hb + Vector3.up * 1.3f; for (int k = 0; k < 8; k++) { var d = Quaternion.Euler(0f, yawF + k * 45f, 0f) * Vector3.forward; room += $" {k * 45}: {(CamLine(chest, chest + d * 6f, pl, out var h, 0f) ? h.distance.ToString("0.0") + " m " + h.collider.name : "open")};"; }
              CamSay($"  his hull place ({hb.x:0.0}, {hb.y:0.0}, {hb.z:0.0}), the hull fire {toF.magnitude:0.0} m away: the room at chest height, degrees from facing the fire:{room} over his head: {(CamLine(hb + Vector3.up * 1.0f, hb + Vector3.up * 7f, pl, out var hu, 0f) ? (hu.distance + 1f).ToString("0.0") + " m over his feet, " + hu.collider.name : "open")}"); }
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
