using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // HULL-CAM-1 round 7 (the Checker's point: "a natural overhang with his back to it"): his own camera under the playground's overhang rock (a wall of 3.4 m, then 115 degrees out over him).
    // Only when asked for by name: FC_ONLY=under. It reads; one line can go red (a wall between his head and the camera)
    public static partial class FreeClimbGate
    {
        static bool UnderWall(out string name)
        {
            name = ""; var pl = H.Player.transform; Vector3 a = pl.position + Vector3.up * 1.6f, b = H.Camera.Cam.transform.position; float len = (b - a).magnitude - 0.02f; if (len <= 0f) return false; float best = 1e9f;
            foreach (var h in Physics.RaycastAll(a, (b - a).normalized, len, ~0, QueryTriggerInteraction.Ignore)) { if (h.collider.transform.IsChildOf(pl) || h.collider.name == "body keep-out" || h.distance >= best) continue; best = h.distance; name = h.collider.name; }
            return best < 1e8f;
        }
        static IEnumerator UnderCam()
        {
            if (!only.Split(',').Contains("under")) yield break;
            var cam = H.Camera; Log($"-- his camera under the overhang rock (part under): the room rule on: {cam.Clip != null && cam.Clip.roomOn}, a roof counts up to {(cam.Clip != null ? cam.Clip.roomRoofM : 0f):0.0} m over his feet; 8 turns (0 = facing the rock, 180 = his back to it), standing 2.5 s, then Space and 2.5 s more");
            if (cam.Clip == null) { Fail("under: no clip part on the camera"); yield break; }
            float ballR0 = cam.Clip.roomRoofR; if (only.Split(',').Contains("thinball")) { cam.Clip.roomRoofR = 0.05f; Log("   SWITCH: roomRoofR 0.05 for this run (round 11: the roof is felt for with the thin ball, over his head and along the arm; roomKeepIn as it stands)"); }
            bool keep0 = cam.Clip.roomKeepIn; if (only.Split(',').Contains("nokeep")) { cam.Clip.roomKeepIn = false; Log("   SWITCH: roomKeepIn off for this run (round 2's form: the camera is not held under the roof)"); }
            var foot = PlaygroundFreeClimb.OverhangFoot; int wallTurns = 0, n = 0; float wallMax = 0f;
            foreach (var (where, back) in new[] { ("0.4 m from the rock, under the overhang", 0.4f), ("0.9 m from the rock, under its lip", 0.9f), ("2.5 m from the rock, in the open", 2.5f) })
                for (int k = 0; k < 8; k++)
                {
                    var dir = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward; yield return Put(foot + Vector3.back * back, dir, false); Mv(0f, 0f); cam.Yaw = k * 45f; cam.ResetClip(); yield return Go(2.5f);
                    string line = $"   under, {where}, turn {k * 45,3} deg:"; bool roofOver = Physics.Raycast(H.Player.transform.position + Vector3.up * 1.7f, Vector3.up, out var ro, 8f, ~0, QueryTriggerInteraction.Ignore);
                    line += $" rock over his head: {(roofOver ? (ro.distance + 1.7f).ToString("0.0") + " m over his feet" : "none")};";
                    for (int pass = 0; pass < 2; pass++)
                    {
                        if (pass == 1) { Tap(Key.Space); }
                        int fr = 0, roofFr = 0, wallFr = 0, thruFr = 0, onWall = 0, camOut = 0, sides = 0; float armLo = 9f, armHi = -9f, freeLo = 9f, tw = 0f, tt = 0f, rise = 0f, camD = 0f, y0 = H.Player.transform.position.y, room = 0f; string wn = "";
                        for (float t0 = Time.time; Time.time - t0 < 2.5f;)
                        {
                            yield return null; fr++; float dt = Time.deltaTime; if (cam.RoofNow) roofFr++; room = Mathf.Max(room, cam.RoomNow); if (cam.RoofArmNow >= 0f) { armLo = Mathf.Min(armLo, cam.RoofArmNow); armHi = Mathf.Max(armHi, cam.RoofArmNow); freeLo = Mathf.Min(freeLo, cam.RoofArmFree); } sides = cam.SidesClosed(H.Player.transform.position + Vector3.up * 1.5f, 3f); if (F.OnWall) onWall++;
                            if (UnderWall(out var nm)) { wallFr++; tw += dt; wn = nm; } if (F.Through > 0) { thruFr++; tt += dt; }
                            if (!Physics.Raycast(cam.Cam.transform.position, Vector3.up, 8f, ~0, QueryTriggerInteraction.Ignore)) camOut++;
                            rise = Mathf.Max(rise, H.Player.transform.position.y - y0); camD = (cam.Cam.transform.position - (H.Player.transform.position + Vector3.up * 1.6f)).magnitude;
                        }
                        line += $" {(pass == 0 ? "standing" : "after Space")} ({fr} frames): the camera says a roof in {roofFr}, the room rule at the most {room:0.00}, a wall between his head and the camera for {tw:0.00} s{(wn != "" ? " (" + wn + ")" : "")}, something looked through for {tt:0.00} s, the camera with no rock over it in {camOut} frames, the camera {camD:0.00} m from his head at the end, the roof rule's arm {(armHi < 0f ? "not given" : $"{armLo:0.00} to {armHi:0.00} m (the free arm at the least {freeLo:0.00} m)")}, {sides} of 8 level ways closed within 3 m of his head{(pass == 1 ? $", he rose {rise:0.00} m, on the wall in {onWall} frames ({F.Note})" : "")};";
                        if (tw > 0f) wallTurns++; wallMax = Mathf.Max(wallMax, tw); n++;
                    }
                    Log(line); if (F.OnWall) { Tap(Key.LeftCtrl); yield return Go(1f); }
                }
            cam.Clip.roomKeepIn = keep0; cam.Clip.roomRoofR = ballR0;
            Log($"   under, in all: a wall between his head and the camera in {wallTurns} of {n} readings, the longest {wallMax:0.00} s");
            if (wallTurns > 0) Fail($"under the overhang: a wall between his head and the camera in {wallTurns} of {n} readings (the longest {wallMax:0.00} s)");
        }
    }
}
