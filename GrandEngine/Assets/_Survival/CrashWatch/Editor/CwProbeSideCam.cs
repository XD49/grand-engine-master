using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.Grid;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CAM-TIGHT-2 (Coder 5, the Lead's order 12-29; the director: "we should always stay the same place shoulder wise and moving in and out instead"):
    // the camera's side offset in his own view's frame over full turns at five places, with cam.tight on. It must stay within 2 cm of CameraSettings.right.
    // FORCED and said so in the lines: the wall and the trees are stood up by the probe (the game's own wall pieces and WoodAxe.PlantAt), he is set down by
    // teleport, the view is turned by the probe through FollowCamera.Look, the machines are held off and his warmth is kept up.
    //   ... -cw31 -cw38 -cwCam -cwCamSide -cwCamTag <tag> -cwSeed 1
    public static partial class CwProbe
    {
        sealed class SideSum { public float Off, OffAt, Slid, SlidLong, Faded, BackS, Step, StepAt; public int Wall, Line; public string WallAt = ""; public float Near = 9f, NearAt, Jump, JumpAt, Shut, In, All, InLong, Seen, CovMax; public int Frames; }
        // the camera or a corner of its picture inside something solid (his own body and the ground's own skin not counted out: the ground counts)
        static readonly Collider[] sideHits = new Collider[16];
        static bool SideInWall(FollowCamera fc, Vector3 at, Walker pl, out string name) // with the near clip the picture is really drawn with: the look writes 0.1 into the camera each frame, the follow camera's own (NearDrawn) goes in right before it draws
        {
            var cam = fc.Cam; float n = fc.NearDrawn > 0f ? fc.NearDrawn : cam.nearClipPlane, h = n * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad), w = h * cam.aspect; int k = Physics.OverlapSphereNonAlloc(at, Mathf.Sqrt(n * n + h * h + w * w), sideHits, ~0, QueryTriggerInteraction.Ignore); name = "";
            for (int i = 0; i < k; i++) if (!CamMine(sideHits[i], pl)) { name = sideHits[i].name; return true; } return false;
        }
        // one full turn of the view, 90 deg a second to the right, as the mouse does it
        static IEnumerator SideTurn(Vector3 at, float yaw0, float pitch, bool aim, SideSum o, List<string> rows, string tag)
        {
            var pl = T.Player; var fc = T.Camera; pl.Teleport(at + Vector3.up * 0.1f, yaw0); fc.Yaw = yaw0; fc.Pitch = pitch; fc.ResetClip(); GE.Survival.Loop.GunPlay.LoopGun.GateAim = aim; yield return TightWait(1.5f);
            float slidRun = 0f; Vector3 relWas = Vector3.zero; bool haveRel = false; float turned = 0f, inRun = 0f, set = fc.Settings.right, dWas = -1f; int next = 0;
            while (turned < 360f)
            {
                float dt = Time.deltaTime, step = Mathf.Min(90f * dt, 360f - turned); fc.Look(new Vector2(step / fc.Settings.mouseSens, 0f)); turned += step; TightKeep(); yield return null;
                var cp = fc.Cam.transform.position; var him = pl.transform.position; var rel = Quaternion.Inverse(Quaternion.Euler(0f, fc.Cam.transform.eulerAngles.y, 0f)) * (cp - him); float off = Mathf.Abs(rel.x - set);
                float d = (cp - (him + Vector3.up * 1.6f)).magnitude; bool solid = CamLine(him + Vector3.up * 1.6f, cp, pl, out var hs, 0f); o.Frames++; o.All += dt;
                bool slid = fc.PullNow < 1f; if (slid) { o.Slid += dt; slidRun += dt; o.SlidLong = Mathf.Max(o.SlidLong, slidRun); } else slidRun = 0f; if (fc.HimFaded > 0f) o.Faded += dt;
                if (SideInWall(fc, cp, pl, out var wn)) { o.Wall++; if (o.WallAt == "") o.WallAt = $"{wn} at {turned:0} deg"; } if (CamLine(him + Vector3.up * 1.6f, cp, pl, out _, 0f)) o.Line++;
                if (haveRel && (rel - relWas).magnitude > o.Step) { o.Step = (rel - relWas).magnitude; o.StepAt = turned; } relWas = rel; haveRel = true;
                if (!slid && off > o.Off) { o.Off = off; o.OffAt = turned; } if (d < o.Near) { o.Near = d; o.NearAt = turned; } if (dWas >= 0f && Mathf.Abs(fc.DistNow - dWas) > o.Jump) { o.Jump = Mathf.Abs(fc.DistNow - dWas); o.JumpAt = turned; } dWas = fc.DistNow;
                if (fc.SideShut) o.Shut += dt; if (solid) { o.In += dt; inRun += dt; o.InLong = Mathf.Max(o.InLong, inRun); } else inRun = 0f;
                var vp = fc.Cam.WorldToViewportPoint(him + Vector3.up * 1.5f); if (vp.z > 0f && vp.x > 0f && vp.x < 1f && vp.y > 0f && vp.y < 1f) o.Seen += dt;
                if (turned >= next) { rows.Add(FormattableString($"{tag},{next},{rel.x:0.000},{-rel.z:0.000},{rel.y:0.000},{fc.DistNow:0.00},{d:0.00},{(fc.SideShut ? 1 : 0)},{(solid ? hs.collider.name + " " + hs.distance.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "-")}")); next += 15; }
            }
            GE.Survival.Loop.GunPlay.LoopGun.GateAim = false;
        }
        static string FormattableString(System.FormattableString f) => f.ToString(System.Globalization.CultureInfo.InvariantCulture);

        static IEnumerator SideCam(float yawF, float p0)
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var fc = T.Camera; float set = fc.Settings.right;
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/anim/cam-tight-2/")); Directory.CreateDirectory(outDir); pre = $"{CamTag}_seed{seed}_"; camLines = outDir + $"side_lines_{CamTag}_seed{seed}.txt"; File.WriteAllText(camLines, "");
            bool took = false; T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, yawF); yield return Seconds(0.6f); took = pat.TakeRifle(); yield return Seconds(0.6f);
            CrashWatchPatrol.ProbeHold = true; if (pat.Swarm) pat.Swarm.Clear(); tightGun = pat.Gun; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f));
            CamSay($"=== CAM-TIGHT-2 ({CamTag}), seed {T.Seed}: the side offset over full turns, set value {set:0.00} m; cam.tight {(FollowCamera.TightOn ? "ON" : "OFF")}; rifle taken {took}. FORCED: 13:00, the machines held off, warmth and health kept, set down by teleport ===");
            // an open flat place, big enough for all five
            var open = new TightRoom { Name = "open ground", Nx = 10, Nz = 10, Levels = 0 }; var used = new List<Vector3>();
            if (!TightFind(open, r.SpawnAt, r.HullBodyAt, used)) { CamCheck(false, "an open flat place is found"); yield break; }
            var mid = used[0]; Vector3 G(Vector3 p) { p.y = TightY(p.x, p.z); return p; }
            // the wall: 9 of the game's wall pieces in a row along x, 3 high, its face at z = -0.1875 of the row (a piece is 0.375 m thick)
            var root = new GameObject("CAM-TIGHT-2 wall (probe)").transform; var rows = new List<string> { "place_turn,deg,side_m,behind_m,over_feet_m,arm_m,from_head_m,shut,solid_between_head_and_camera" };
            { var sh = Shader.Find("Universal Render Pipeline/Lit"); var wood = new Material(sh); wood.SetColor("_BaseColor", new Color(0.36f, 0.27f, 0.18f)); var dark = new Material(sh); dark.SetColor("_BaseColor", new Color(0.15f, 0.11f, 0.07f));
              for (int i = -4; i <= 4; i++) for (int lv = 0; lv < 3; lv++) { var at = G(mid + new Vector3(i, 0f, 3f)); at.y = mid.y - 0.05f + lv * GridWall.LevelH; var w = GridWall.Make(root, at, 0f, wood, dark, (wl, st) => { }); var nb = new bool[4]; for (int d = 0; d < 4; d++) nb[d] = GridWall.D4[d].y == 0 && Mathf.Abs(i + GridWall.D4[d].x) <= 4; w.Shape(nb, true); } }
            var axe = Object.FindAnyObjectByType<WoodAxe>(); var tr = G(mid + new Vector3(0f, 0f, -5f)); int planted = 0;
            if (axe) for (int k = 0; k < 4; k++) { axe.PlantAt(G(tr + Quaternion.Euler(0f, 45f + k * 90f, 0f) * Vector3.forward * (k % 2 == 0 ? 0.9f : 1.3f)), 40f, 25f, 7f, "tree (probe)"); planted++; }
            Physics.SyncTransforms(); yield return TightWait(0.5f);
            float face = mid.z + 3f - 0.1875f; { var a = mid + new Vector3(0f, 1.3f, 0f); if (CamLine(a, a + Vector3.forward * 5f, T.Player, out var hf, 0f)) face = hf.point.z; CamSay($"  BUILT by the probe: a wall 9 m long and 3 pieces high, its face {face - mid.z:0.00} m from the middle; {planted} trees 40 cm thick round one spot, 0.9 and 1.3 m from him"); }
            Vector3 By(float m) => G(new Vector3(mid.x, 0f, face - m)); float touch = Mathf.Max(0.32f, (T.Player.Settings != null ? T.Player.Settings.radius : 0.3f) + 0.03f);
            var spots = new (string n, string f, Vector3 at, float yaw)[] {
                ("open ground", "open", G(mid + new Vector3(0f, 0f, -1f)), 0f), ("back to a wall, 0.9 m", "back09", By(0.9f), 180f), ("back to a wall, touching", "back_touch", By(touch), 180f),
                ("wall on his right, 0.9 m", "right09", By(0.9f), 270f), ("wall on his right, touching", "right_touch", By(touch), 270f), ("wall on his left, 0.9 m", "left09", By(0.9f), 90f), ("wall on his left, touching", "left_touch", By(touch), 90f), ("between four trees", "trees", tr, 0f) };
            float worst = 0f, nearest = 9f; string nearestAt = "", worstAt = "";
            foreach (var s in spots)
            {
                foreach (var (nm, pitch, aim) in new[] { ("start view", p0, false), ("35 deg down", 35f, false), ("aiming", p0, true) })
                {
                    var o = new SideSum(); string tag = s.f + " " + nm; yield return SideTurn(s.at, s.yaw, pitch, aim, o, rows, tag);
                    if (o.Off > worst) { worst = o.Off; worstAt = tag; } if (o.Near < nearest) { nearest = o.Near; nearestAt = $"{tag}, turned {o.NearAt:0} deg"; }
                    CamSay($"  {s.n}, {nm}: he stands {(T.Player.transform.position - s.at).magnitude:0.00} m from the asked spot; {o.Frames} frames; side off the set value at most {o.Off * 100f:0.0} cm (turned {o.OffAt:0} deg); nearest to his head {o.Near:0.00} m (turned {o.NearAt:0}); the arm's biggest change in a frame {o.Jump * 100f:0} cm (turned {o.JumpAt:0}); no free place at the set side {o.Shut:0.00} s of {o.All:0.00}; slid in toward his head {o.Slid:0.00} s, longest {o.SlidLong:0.00} s; he is fading or gone {o.Faded:0.00} s; frames inside something solid {o.Wall}{(o.Wall > 0 ? " (" + o.WallAt + ")" : "")}; frames with something solid between him and the camera {o.Line}; the camera's biggest step round him in a frame {o.Step * 100f:0} cm (turned {o.StepAt:0}); something solid between his head and the camera {o.In:0.00} s, unbroken {o.InLong:0.00} s; his chest inside the frame {o.Seen / Mathf.Max(0.01f, o.All) * 100f:0}% of the time");
                    CamCheck(o.Off <= 0.02f, $"S: {s.n}, {nm}: the side offset stays within 2 cm wherever a place at the set side is free ({o.Off * 100f:0.0} cm)"); CamCheck(o.Wall == 0 && o.Line == 0, $"W: {s.n}, {nm}: 0 frames inside a wall and 0 with a wall between him and the camera ({o.Wall}, {o.Line})"); if (!s.f.Contains("touch")) CamCheck(o.Slid <= 0f, $"K: {s.n}, {nm}: he does not touch a wall, so the camera never leaves its set side ({o.Slid:0.00} s slid)");
                }
                O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); T.Player.Teleport(s.at + Vector3.up * 0.1f, s.yaw); fc.Yaw = s.yaw; fc.Pitch = p0; fc.ResetClip(); yield return TightWait(2f); CamStill(fc, T.Player, s.f);
            }
            CamSay($"  ALL PLACES: side off the set value at most {worst * 100f:0.0} cm ({worstAt}); nearest to his head {nearest:0.00} m ({nearestAt})");
            { // the check can see a camera in the wall: the same count at places 8 cm and 2 cm before its face and in its middle
                var c0 = new Vector3(mid.x, mid.y + 1.5f, face); bool before = SideInWall(fc, c0 + Vector3.back * 0.08f, T.Player, out _), edge = SideInWall(fc, c0 + Vector3.back * 0.02f, T.Player, out _), deep = SideInWall(fc, c0 + Vector3.forward * 0.15f, T.Player, out _);
                CamCheck(!before && edge && deep, $"W0: the same count sees a camera 2 cm before the wall's face ({edge}) and inside it ({deep}), and none 8 cm before it ({before}); the picture is drawn from {fc.NearDrawn * 100f:0} cm on");
            }
            // the check can see a slide: today's old camera at the wall on his right
            { bool was = FollowCamera.TightOn; FollowCamera.TightOn = false; var o = new SideSum(); yield return SideTurn(By(touch), 270f, p0, false, o, rows, "OLD CAMERA right_touch"); FollowCamera.TightOn = was; CamCheck(o.Off > 0.05f, $"S0: the same count on the old camera (cam.tight off), touching the wall, does see its side slide ({o.Off * 100f:0} cm)"); }
            File.WriteAllLines(outDir + $"side_turns_{CamTag}_seed{seed}.csv", rows); Object.Destroy(root.gameObject); CrashWatchPatrol.ProbeHold = false;
        }
    }
}
