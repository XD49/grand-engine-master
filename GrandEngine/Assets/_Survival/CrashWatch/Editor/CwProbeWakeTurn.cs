using System.Collections;
using GE.Survival.Core;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // RIFLE-IN-SIGHT-1 (the Lead, 12-30): from where he wakes, which way must he face to have the rifle's beam in his picture without a step? He is turned on the spot
    // through 24 facings with the game's own camera; at each: how much of the beam is in the picture with nothing between, and the solid floor under his two toes.
    // -cwWakeTurn -cw38 [-cwTurnAll]. It moves nothing but him and his view
    static partial class CwProbe
    {
        static bool CwWakeTurn => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwWakeTurn") >= 0;
        static bool CwTurnAll => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwTurnAll") >= 0; // the 24 facings too
        static int BeamInPicture(Camera cm, CrashWatchPatrol pat, out int all, out string seen)
        {
            int n = 0; all = 0; seen = ""; for (float h = 0.1f; h < pat.DropBeamTopM; h += h < 3f ? 0.25f : 1f) { all++; var q = pat.RifleAt + Vector3.up * h; var v = cm.WorldToViewportPoint(q); if (v.z <= 0f || v.x < 0.04f || v.x > 0.96f || v.y < 0.04f || v.y > 0.96f || Hid38(CrashWatchPatrol.NearPoint(cm, q), q, out _)) continue; n++; seen += $" {h:0.0}"; } return n;
        }
        // the honest count: the picture drawn with the beam and without it, the points that differ (of 640 x 360 = 230,400). The rifle's name shows through walls and is hidden for both
        static int BeamPixels(Camera cm)
        {
            var ln = new System.Collections.Generic.List<LineRenderer>(); foreach (var l in Object.FindObjectsByType<LineRenderer>()) if (l.name.StartsWith("drop beam")) ln.Add(l); var a = Pic(cm); foreach (var l in ln) l.enabled = false; var b = Pic(cm); foreach (var l in ln) l.enabled = true;
            int n = 0; for (int i = 0; i < a.Length; i++) if (Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b) > 40) n++; return n;
        }
        static Color32[] Pic(Camera cam)
        {
            var rt = RenderTexture.GetTemporary(640, 360, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(640, 360, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 640, 360), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); var c = tex.GetPixels32(); Object.DestroyImmediate(tex); return c;
        }
        static float SolidY(Vector3 p, Transform self) { float y = -99f; foreach (var h in Physics.RaycastAll(p + Vector3.up * 0.8f, Vector3.down, 2f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(self) && h.collider.name != "body keep-out" && !(h.collider is CharacterController) && h.point.y > y) y = h.point.y; return y; }
        static IEnumerator RunWakeTurn()
        {
            { var ar = System.Environment.GetCommandLineArgs(); int ox = System.Array.IndexOf(ar, "-cwOut"); if (ox >= 0 && ox + 1 < ar.Length) { outDir = ar[ox + 1].TrimEnd('/') + "/"; System.IO.Directory.CreateDirectory(outDir); } }
            CrashWatchRestart.ProbeFocus = true; { double w0 = EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count < 1 && EditorApplication.timeSinceStartup - w0 < 600) yield return null; }
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; if (CrashWatchRestart.Lifts.Count < 1 || !r || !pat || !pat.RifleLies || !T.Player) { Say("RESULT cwWakeTurn: 1 FAILED (the world did not come up, or no rifle lies)"); Done(1); yield break; }
            CrashWatchPatrol.ProbeOff = true; pre = $"waketurn_seed{T.Seed}_{(CrashWatchPatrol.RifleInSight ? "on" : "off")}_"; var pl = T.Player; var at = pl.transform.position; float yaw0 = pl.Yaw; yield return Seconds(1f);
            var to = Flat(pat.RifleAt - at); float off = Vector3.SignedAngle(Quaternion.Euler(0f, yaw0, 0f) * Vector3.forward, to, Vector3.up); int n0 = BeamInPicture(Cam(), pat, out int all0, out string s0); int px = BeamPixels(Cam()); ShotOwn("0_as_he_wakes", "the game's own camera as he wakes, untouched");
            Say($"  seed {T.Seed}: he wakes facing {yaw0:0} deg; the rifle lies {to.magnitude:0.0} m off, {Mathf.Abs(off):0} deg to his {(off > 0f ? "RIGHT" : "LEFT")}; of the beam in his picture as he wakes: {n0} of {all0} points{(n0 > 0 ? " (heights, m:" + s0 + ")" : "")}; {px} points of the picture are the beam's; {pat.RifleSightNote}");
            // nothing of it in sight: the picture read point by point, what solid stands there and how far off (over 6 m: "far")
            if (n0 == 0) for (float vy = 0.9f; vy > 0f; vy -= 0.13f) { string row = ""; for (float vx = 0.05f; vx < 1f; vx += 0.1f) { var ray = Cam().ViewportPointToRay(new Vector3(vx, vy, 0f)); ray.origin = CrashWatchPatrol.NearPoint(Cam(), ray.GetPoint(5f)); string nm = "-"; float bd = 60f; foreach (var h in Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Ignore)) if (h.distance < bd && h.collider.name != "body keep-out") { bd = h.distance; nm = h.collider.name; } row += $" | {nm.Replace("HULL_", "H_").Replace("COL_BERM_", "B_")} {bd:0.0}"; } Say($"  picture height {vy:0.00}, left to right:{row}"); }
            // -cwLook: FORCED: the same picture by noon in the day's own fog and at the night's middle, and the beam from 12 and 30 m off, by day and by night, with the edge and without
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwLook") >= 0) foreach (bool night in new[] { false, true })
            {
                float day = GE.Survival.One.DayClock.DayS(O.Clock.S); O.Clock.Set(night ? day + 60f : day * 0.5f); yield return Seconds(4f); string w = night ? "night" : "noon"; ShotOwn($"look_{w}_wake", "FORCED hour; the game's own camera where he woke"); Say($"  {w}, where he woke: {BeamPixels(Cam())} points are the beam's; its colour {CrashWatchPatrol.DropBeam}");
                var fc = T.Camera; var cam = Cam(); var at2 = pat.RifleAt; float edge = r.S.dropBeamEdge; foreach (float d in new[] { 12f, 30f }) foreach (float ed in new[] { edge, 0f })
                {
                    r.S.dropBeamEdge = ed; if (fc) fc.enabled = false; Vector3 eye = at2; for (int k = 0; k < 72; k++) { var e = at2 + Quaternion.Euler(0f, k * 5f, 0f) * Vector3.forward * d; e.y = T.Gen.Height(e.x, e.z) + 1.9f; if (k == 0) eye = e; if (!Physics.Linecast(e, at2 + Vector3.up * 1.2f, ~0, QueryTriggerInteraction.Ignore)) { eye = e; break; } }
                    for (int f = 0; f < 3; f++) { cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at2 + Vector3.up * 3f - eye)); yield return null; } cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at2 + Vector3.up * 3f - eye)); int n = BeamPixels(cam); ShotOwn($"look_{w}_{d:0}m_edge{ed:0.0}", "FORCED hour and camera"); Say($"  {w}, {d:0} m off, edge {ed:0.0}: {n} points are the beam's");
                }
                r.S.dropBeamEdge = edge; if (fc) fc.enabled = true; yield return null;
            }
            var an = pl.transform.root.GetComponentInChildren<Animator>(); Animator hu = null; foreach (var a in pl.transform.root.GetComponentsInChildren<Animator>()) if (a.isHuman) { hu = a; break; } int good = 0;
            for (int k = 0; k < (CwTurnAll ? 24 : 0); k++)
            {
                float turn = k <= 12 ? k * 15f : k * 15f - 360f, yw = yaw0 + turn; pl.Teleport(at + Vector3.up * 0.02f, yw); T.Camera.ResetView(yw); yield return Seconds(1.2f); int n = BeamInPicture(Cam(), pat, out int all, out string seen); if (n > 0) good++;
                string feet = "no human body found"; if (hu) { var lt = hu.GetBoneTransform(HumanBodyBones.LeftToes) ?? hu.GetBoneTransform(HumanBodyBones.LeftFoot); var rt = hu.GetBoneTransform(HumanBodyBones.RightToes) ?? hu.GetBoneTransform(HumanBodyBones.RightFoot); if (lt && rt) { float ly = SolidY(lt.position, pl.transform.root), ry = SolidY(rt.position, pl.transform.root); feet = $"floor under his toes left {ly:0.00}, right {ry:0.00}: {Mathf.Abs(ly - ry) * 100f:0} cm apart"; } }
                Say($"  turned {turn:+0;-0;0} deg ({(turn < 0f ? "left" : "right")}): beam {n} of {all} points in the picture{(n > 0 ? " (m:" + seen + ")" : "")}; camera {Vector3.Distance(Cam().transform.position, at):0.0} m from him; {feet}"); if (n > 0 || k == 21) ShotOwn($"turn_{turn:+0;-0;0}", "FORCED: turned on the spot; the game's own camera");
            }
            bool ok = px > 300; Say($"RESULT cwWakeTurn seed {T.Seed} {(CrashWatchPatrol.RifleInSight ? "ON" : "off")}: {(ok ? "PASS" : "1 FAILED")}: the beam is in his picture as he wakes, without a step: {ok} ({px} of 230400 points of the picture; by lines {n0} of {all0}); {(CwTurnAll ? $"facings of 24 that show it: {good}" : "the 24 facings not asked (-cwTurnAll)")}"); CrashWatchRestart.ProbeFocus = false; Done(ok ? 0 : 1);
        }
    }
}
