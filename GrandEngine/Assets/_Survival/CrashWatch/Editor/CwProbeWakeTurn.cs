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
        static float SolidY(Vector3 p, Transform self) { float y = -99f; foreach (var h in Physics.RaycastAll(p + Vector3.up * 0.8f, Vector3.down, 2f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(self) && h.collider.name != "body keep-out" && !(h.collider is CharacterController) && h.point.y > y) y = h.point.y; return y; }
        static IEnumerator RunWakeTurn()
        {
            { var ar = System.Environment.GetCommandLineArgs(); int ox = System.Array.IndexOf(ar, "-cwOut"); if (ox >= 0 && ox + 1 < ar.Length) { outDir = ar[ox + 1].TrimEnd('/') + "/"; System.IO.Directory.CreateDirectory(outDir); } }
            CrashWatchRestart.ProbeFocus = true; { double w0 = EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count < 1 && EditorApplication.timeSinceStartup - w0 < 600) yield return null; }
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; if (CrashWatchRestart.Lifts.Count < 1 || !r || !pat || !pat.RifleLies || !T.Player) { Say("RESULT cwWakeTurn: 1 FAILED (the world did not come up, or no rifle lies)"); Done(1); yield break; }
            CrashWatchPatrol.ProbeOff = true; pre = $"waketurn_seed{T.Seed}_{(CrashWatchPatrol.RifleInSight ? "on" : "off")}_"; var pl = T.Player; var at = pl.transform.position; float yaw0 = pl.Yaw; yield return Seconds(1f);
            var to = Flat(pat.RifleAt - at); float off = Vector3.SignedAngle(Quaternion.Euler(0f, yaw0, 0f) * Vector3.forward, to, Vector3.up); int n0 = BeamInPicture(Cam(), pat, out int all0, out string s0); ShotOwn("0_as_he_wakes", "the game's own camera as he wakes, untouched");
            Say($"  seed {T.Seed}: he wakes facing {yaw0:0} deg; the rifle lies {to.magnitude:0.0} m off, {Mathf.Abs(off):0} deg to his {(off > 0f ? "RIGHT" : "LEFT")}; of the beam in his picture as he wakes: {n0} of {all0} points{(n0 > 0 ? " (heights, m:" + s0 + ")" : "")}; {pat.RifleSightNote}");
            // nothing of it in sight: the picture read point by point, what solid stands there and how far off (over 6 m: "far")
            if (n0 == 0) for (float vy = 0.9f; vy > 0f; vy -= 0.13f) { string row = ""; for (float vx = 0.05f; vx < 1f; vx += 0.1f) { var ray = Cam().ViewportPointToRay(new Vector3(vx, vy, 0f)); ray.origin = CrashWatchPatrol.NearPoint(Cam(), ray.GetPoint(5f)); string nm = "-"; float bd = 60f; foreach (var h in Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Ignore)) if (h.distance < bd && h.collider.name != "body keep-out") { bd = h.distance; nm = h.collider.name; } row += $" | {nm.Replace("HULL_", "H_").Replace("COL_BERM_", "B_")} {bd:0.0}"; } Say($"  picture height {vy:0.00}, left to right:{row}"); }
            var an = pl.transform.root.GetComponentInChildren<Animator>(); Animator hu = null; foreach (var a in pl.transform.root.GetComponentsInChildren<Animator>()) if (a.isHuman) { hu = a; break; } int good = 0;
            for (int k = 0; k < (CwTurnAll ? 24 : 0); k++)
            {
                float turn = k <= 12 ? k * 15f : k * 15f - 360f, yw = yaw0 + turn; pl.Teleport(at + Vector3.up * 0.02f, yw); T.Camera.ResetView(yw); yield return Seconds(1.2f); int n = BeamInPicture(Cam(), pat, out int all, out string seen); if (n > 0) good++;
                string feet = "no human body found"; if (hu) { var lt = hu.GetBoneTransform(HumanBodyBones.LeftToes) ?? hu.GetBoneTransform(HumanBodyBones.LeftFoot); var rt = hu.GetBoneTransform(HumanBodyBones.RightToes) ?? hu.GetBoneTransform(HumanBodyBones.RightFoot); if (lt && rt) { float ly = SolidY(lt.position, pl.transform.root), ry = SolidY(rt.position, pl.transform.root); feet = $"floor under his toes left {ly:0.00}, right {ry:0.00}: {Mathf.Abs(ly - ry) * 100f:0} cm apart"; } }
                Say($"  turned {turn:+0;-0;0} deg ({(turn < 0f ? "left" : "right")}): beam {n} of {all} points in the picture{(n > 0 ? " (m:" + seen + ")" : "")}; camera {Vector3.Distance(Cam().transform.position, at):0.0} m from him; {feet}"); if (n > 0 || k == 21) ShotOwn($"turn_{turn:+0;-0;0}", "FORCED: turned on the spot; the game's own camera");
            }
            bool ok = n0 > 0; Say($"RESULT cwWakeTurn seed {T.Seed} {(CrashWatchPatrol.RifleInSight ? "ON" : "off")}: {(ok ? "PASS" : "1 FAILED")}: the beam is in his picture as he wakes, without a step: {ok} ({n0} of {all0} points); {(CwTurnAll ? $"facings of 24 that show it: {good}" : "the 24 facings not asked (-cwTurnAll)")}"); CrashWatchRestart.ProbeFocus = false; Done(ok ? 0 : 1);
        }
    }
}
