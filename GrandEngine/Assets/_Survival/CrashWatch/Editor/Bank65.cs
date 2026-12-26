using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.AnimMix;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.OfficeRetest5
{
    // OFFICE-RETEST-5 on 3c907c0f7 (the Lead, 12-26, places from Coder 6): the seed 1 snow bank by the crash, walked DOWN.
    // Start (6.6, -129.2), to (18.7, -121.3), then towards (37.8, -111.8); the 47 degree face, take-hold expected near (19.7, -121.0).
    // W alone by real input (the GateInput keyboard), the view turned by real mouse delta (the GateInput mouse), no Shift, no Space, no climbing gear.
    // Each frame to a csv: place, state, slope, both toes over the ground and against his hips, and in front or behind his hips.
    // A finding: any take-hold (free climb on the wall, or a climb), or a toe within 0.20 m under his hips or over them.
    // Built on Coder 6's LegRiver (claude/coder6-freeclimb-0f9443 @ 2eaf606e3), kept as a test only.
    // Env: BANK_RIFLE=1 the rifle in his hands from the start (FORCED, CrashWatchPatrol.ProbeRifleInHand), BANK_WALKS (clean walks wanted, 3), BANK_TO (folder name).
    public static class Bank65
    {
        const float High = -0.2f;
        static readonly Vector2 Start = new Vector2(6.6f, -129.2f), Mid = new Vector2(18.7f, -121.3f), End = new Vector2(37.8f, -111.8f), Hold = new Vector2(19.7f, -121.0f);
        static readonly float[] Shift = { 0f, 0.6f, -0.6f, 0.3f, -0.3f, 0.9f, -0.9f };

        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> errors = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static string to, game;
        static double t0;
        static OneRig O;
        static ColdBody Cold;
        static MixClimber Climb;
        static FreeClimber Free;
        static Camera cam;
        static bool dead, rifle;
        static int strips;

        public static void Run()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = 1;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            rifle = Environment.GetEnvironmentVariable("BANK_RIFLE") == "1";
            game = Environment.GetEnvironmentVariable("BANK_GAME") ?? "?";
            to = Path.GetFullPath(Application.dataPath + "/../../reports/office/retest-5/3c907c0f7/bank/") + (Environment.GetEnvironmentVariable("BANK_TO") ?? (rifle ? "rifle" : "bare")) + "/";
            Directory.CreateDirectory(to);
            t0 = EditorApplication.timeSinceStartup;
            if (rifle) CrashWatchPatrol.ProbeRifleInHand = true;
            jobs.Push(All());
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(960, 540, "bank 960x540");
        }

        static void Log(string s)
        {
            log.AppendLine(s);
            Debug.Log("BANK65 " + s);
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Log && type != LogType.Warning) errors.Add(msg);
        }
        static void Tick()
        {
            int code = -1;
            try
            {
                GateInput.Tick();
                if (EditorApplication.timeSinceStartup - t0 > 1500) throw new Exception("timeout 1500 s");
                while (jobs.Count > 0)
                {
                    var top = jobs.Peek();
                    if (!top.MoveNext()) jobs.Pop();
                    else if (top.Current is IEnumerator inner) jobs.Push(inner);
                    else break;
                }
                if (jobs.Count == 0) code = 0;
            }
            catch (Exception e)
            {
                Log("EXCEPTION " + e);
                code = 1;
            }
            if (code < 0) return;
            EditorApplication.update -= Tick;
            Application.logMessageReceived -= OnLog;
            Log($"errors logged {errors.Count}{(errors.Count > 0 ? ": " + errors[0] : "")}");
            Log($"RESULT bank seed 1, {(rifle ? "rifle" : "empty hands")}: done; game {game}");
            File.WriteAllText(to + "bank.txt", log.ToString());
            EditorApplication.Exit(code);
        }
        static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }
        static void Keep()
        {
            if (!Cold) return;
            Cold.Warmth = Mathf.Max(Cold.Warmth, 70f);
            Cold.Health = Mathf.Max(Cold.Health, 85f);
        }

        static IEnumerator All()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            if (rifle) CrashWatchPatrol.ProbeRifleInHand = true;
            yield return Frames(5);
            while (true)
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                if (O && O.Ready && Cold && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid && CrashWatchSleepers.Made.Count > 0) break;
                yield return null;
            }
            TerrainOne.DebugHud = false;
            GateInput.Begin();
            double go = EditorApplication.timeSinceStartup + 8;
            while (EditorApplication.timeSinceStartup < go) yield return null;
            yield return GateInput.Click();
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            Climb = WorldPlayer.I.Rig.Climber;
            Free = WorldPlayer.I.Rig.Free;
            Log($"OFFICE-RETEST-5 the seed 1 snow bank, walked DOWN; game {game}; test Bank65");
            Log($"FORCED: {(rifle ? "the rifle in his hands from the start (ProbeRifleInHand)" : "nothing in his hands (the rifle lies at the hull as in the game)")}; warmth held at 70 or more and health at 85 or more every frame; the clock set to midday; he is placed at each walk's start (standing, W up); the machines are NOT removed");
            Log($"in his hands: the rifle out {!Climb.Mix.RifleStowed && Climb.Mix.RifleOn}; climbing gear {Free.Gear}; slopes with bare hands {Free.Able}; the cursor {Cursor.lockState}; unity frame step 1/60");
            Log($"input: W by the GateInput keyboard, the view by the GateInput mouse's delta (the walker's own look); the cursor locked by one left click before the first walk");
            Time.captureFramerate = 60;
            int want = int.TryParse(Environment.GetEnvironmentVariable("BANK_WALKS"), out var w) ? w : 3, clean = 0, n = 0;
            while (clean < want && n < Shift.Length && !dead)
            {
                bool counted = false;
                yield return Walk(n, ok => counted = ok);
                if (counted) clean++;
                n++;
            }
            Log($"walks that met the 47 degree face: {clean} of {n} walked");
            Time.captureFramerate = 0;
        }

        static object Val(string f)
        {
            var fi = typeof(MixBody).GetField(f, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            return fi != null ? fi.GetValue(Climb.Mix) : "?";
        }
        static string Feet() => string.Join(", ", new[] { "footUpL", "footUpR", "footOutL", "footOutR", "hip", "landLift", "floorHip" }.Select(f => $"{f} {(Val(f) is Vector3 q ? q.ToString("0.00") : Val(f) is float x ? x.ToString("0.00") : Val(f))}"));
        static string Doing()
        {
            var m = Climb.Mix;
            if (Free.OnWall) return $"TAKE-HOLD free climb ({Free.Now}, {Free.Note})";
            if (m.Climbing || m.ClimbExiting) return $"TAKE-HOLD climb '{(m.ClimbNow != null ? m.ClimbNow.name : "?")}'{(m.ClimbExiting ? " out" : "")}";
            return O.Valley.Player.Grounded ? "walk" : "in the air";
        }
        static bool Holding() => Free.OnWall || Climb.Mix.Climbing || Climb.Mix.ClimbExiting;
        static float Top(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);
        static float Slope(Vector3 p)
        {
            const float d = 0.3f;
            return Mathf.Atan(new Vector2(Top(p.x + d, p.z) - Top(p.x - d, p.z), Top(p.x, p.z + d) - Top(p.x, p.z - d)).magnitude / (2f * d)) * Mathf.Rad2Deg;
        }

        static IEnumerator Walk(int n, Action<bool> counted)
        {
            var him = O.Valley.Player;
            var fc = O.Valley.Camera;
            var an = Climb.Mix.Anim;
            var hip = an.GetBoneTransform(HumanBodyBones.Hips);
            var toeL = an.GetBoneTransform(HumanBodyBones.LeftToes) ?? an.GetBoneTransform(HumanBodyBones.LeftFoot);
            var toeR = an.GetBoneTransform(HumanBodyBones.RightToes) ?? an.GetBoneTransform(HumanBodyBones.RightFoot);
            // a slightly different line each walk: the start and the bend moved sideways
            var dir = (Mid - Start).normalized;
            var side = new Vector2(-dir.y, dir.x);
            var way = new List<Vector2> { Start + side * Shift[n], Mid + side * Shift[n], End };
            string name = $"walk {n + 1} ({(rifle ? "rifle" : "empty hands")}, line moved {Shift[n]:+0.0;-0.0;0.0} m)";
            var csv = new StringBuilder("t_s,x,y,z,state,slope_deg,ground_y,toeL_over_ground,toeR_over_ground,toeL_vs_hip,toeR_vs_hip,toeL_ahead,toeR_ahead,hold\n");

            // placed at the start, W up, facing the bend; then W down
            GateInput.Hold(Key.W, false);
            float y0 = Mathf.Atan2(way[1].x - way[0].x, way[1].y - way[0].y) * Mathf.Rad2Deg;
            O.Move.Place(new Vector3(way[0].x, Top(way[0].x, way[0].y), way[0].y), y0);
            fc.ResetView(y0);
            yield return Frames(90);
            O.Move.Place(new Vector3(way[0].x, Top(way[0].x, way[0].y), way[0].y), y0);
            yield return Frames(40);
            Log($"{name}: FORCED placed at ({way[0].x:0.0}, {way[0].y:0.0}); bend at ({way[1].x:0.0}, {way[1].y:0.0}); then towards ({End.x:0.0}, {End.y:0.0})");
            GateInput.Hold(Key.W, true);
            float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);

            int at = 1, frames = 0, holds = 0, ups = 0, overHip = 0, highFor = 0, stripLeft = 0, still = 0, stuck = 0;
            float top = -9f, maxSlope = 0f, nearHold = 1e9f, metres = 0f;
            string topAt = "", firstHold = "", nearAt = "";
            bool was = false, met = false;
            Texture2D topShot = null;
            var last = him.transform.position;
            var mark = last;
            var ring = new List<Texture2D>();
            string stripName = "";
            while (at < way.Count && frames < 60 * 70)
            {
                var pos = him.transform.position;
                float want = Mathf.Atan2(way[at].x - pos.x, way[at].y - pos.z) * Mathf.Rad2Deg;
                float ey = Mathf.DeltaAngle(fc.Yaw, want);
                if (Mathf.Abs(ey) > 0.5f) GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -4f, 4f) / sens, 0f));
                yield return null;
                if (!him || Cold.Dying)
                {
                    dead = true;
                    Log($"{name}: HE DIED at {last:0.0}");
                    break;
                }
                Keep();
                frames++;
                var p = him.transform.position;
                metres += new Vector2(p.x - last.x, p.z - last.z).magnitude;
                last = p;
                if (new Vector2(p.x - way[at].x, p.z - way[at].y).magnitude < 1.2f) at++;
                float dh = new Vector2(p.x - Hold.x, p.z - Hold.y).magnitude;
                if (dh < nearHold) { nearHold = dh; nearAt = $"{frames / 60f:0.0} s at ({p.x:0.0}, {p.z:0.0})"; }
                float sl = Slope(p);
                if (sl > maxSlope) maxSlope = sl;
                var face = Quaternion.Inverse(Quaternion.Euler(0f, him.transform.eulerAngles.y, 0f));
                float gy = Top(p.x, p.z);
                float lH = toeL.position.y - hip.position.y, rH = toeR.position.y - hip.position.y;
                float lG = toeL.position.y - Top(toeL.position.x, toeL.position.z), rG = toeR.position.y - Top(toeR.position.x, toeR.position.z);
                float lA = (face * (toeL.position - hip.position)).z, rA = (face * (toeR.position - hip.position)).z;
                string doing = Doing();
                bool h = Holding();
                csv.AppendLine($"{frames / 60f:0.000},{p.x:0.00},{p.y:0.00},{p.z:0.00},{doing.Replace(',', ';')},{sl:0.0},{gy:0.00},{lG:0.00},{rG:0.00},{lH:0.00},{rH:0.00},{lA:0.00},{rA:0.00},{(h ? 1 : 0)}");
                string where = $"{frames / 60f:0.00} s, ({p.x:0.00}, {p.y:0.00}, {p.z:0.00}), {doing}, the snow {sl:0} deg, {dh:0.0} m from (19.7, -121.0)";
                bool newHold = h && !was;
                was = h;
                if (newHold)
                {
                    holds++;
                    met = true;
                    if (holds == 1) firstHold = where;
                    Log($"   TAKE-HOLD {holds}: {where}; the face {Free.FaceDeg:0} deg; W held");
                    Log($"      {Feet()}");
                }
                float up = Mathf.Max(lH, rH);
                bool leftUp = lH >= rH;
                highFor = up > High ? highFor + 1 : 0;
                bool newUp = highFor == 3;
                if (newUp)
                {
                    ups++;
                    if (up >= 0f) overHip++;
                    Log($"   TOE UP {ups}: the {(leftUp ? "left" : "right")} toe {up:+0.00;-0.00} m against his hips, {(leftUp ? lA : rA):+0.00;-0.00} m {((leftUp ? lA : rA) >= 0f ? "IN FRONT of" : "behind")} his hips, {(leftUp ? lG : rG):0.00} m over the ground: {where}");
                    Log($"      {Feet()}");
                }
                if (frames > 5 && up > top)
                {
                    top = up;
                    topAt = $"the {(leftUp ? "left" : "right")} toe, {(leftUp ? lA : rA):+0.00;-0.00} m {((leftUp ? lA : rA) >= 0f ? "in front of" : "behind")} his hips, {(leftUp ? lG : rG):0.00} m over the ground, at {where}";
                    if (frames % 3 == 0)
                    {
                        if (topShot) Object.Destroy(topShot);
                        topShot = Film(hip.position, him.transform.forward);
                    }
                }
                if ((newHold || newUp) && stripLeft == 0 && strips < 20)
                {
                    strips++;
                    stripLeft = 12;
                    stripName = $"{strips:00}_walk{n + 1}_{(newHold ? "takehold" : $"toeup{up * 100f:+0;-0}cm")}";
                    ring.Add(Film(hip.position, him.transform.forward));
                }
                if (frames % 5 == 0)
                {
                    ring.Add(Film(hip.position, him.transform.forward));
                    if (stripLeft > 0 && --stripLeft == 0)
                    {
                        Strip(ring, to + stripName + ".png");
                        Log($"      still {stripName}.png: 1 s before to 1 s after, side view, a picture every 5 frames");
                        ring.Clear();
                    }
                    while (stripLeft == 0 && ring.Count > 12)
                    {
                        Object.Destroy(ring[0]);
                        ring.RemoveAt(0);
                    }
                }
                still++;
                if ((p - mark).magnitude > 0.5f)
                {
                    mark = p;
                    still = 0;
                }
                if (still < 240) continue;
                stuck++;
                Log($"   {name}: stood still 4 s at ({p.x:0.0}, {p.z:0.0}) ({doing}); Ctrl tapped if on the wall, then on to the next point");
                if (Free.OnWall) yield return GateInput.Tap(Key.LeftCtrl);
                at++;
                still = 0;
            }
            GateInput.Hold(Key.W, false);
            if (stripLeft > 0 && ring.Count > 0) Strip(ring, to + stripName + ".png");
            else foreach (var t in ring) Object.Destroy(t);
            ring.Clear();
            if (topShot)
            {
                File.WriteAllBytes(to + $"walk{n + 1}_highest_toe.png", topShot.EncodeToPNG());
                Object.Destroy(topShot);
            }
            File.WriteAllText(to + $"walk{n + 1}_frames.csv", csv.ToString());
            if (maxSlope >= 40f && nearHold < 2.5f) met = true;
            Log($"WALK {n + 1}: {name}: {metres:0.0} m in {frames / 60f:0.0} s, reached {at} of {way.Count} points; stood still {stuck} times");
            Log($"      TAKE-HOLD: {(holds > 0 ? $"YES, {holds} times; the first at {firstHold}" : "none")}");
            Log($"      toe up by his hips (within 0.20 m under them or over): {ups} times; at hip height or over: {overHip}");
            Log($"      the highest toe: {top:+0.00;-0.00} m against his hips: {topAt} (still walk{n + 1}_highest_toe.png)");
            Log($"      nearest to (19.7, -121.0): {nearHold:0.0} m, {nearAt}; the steepest snow under him {maxSlope:0} deg");
            Log($"      {(met ? "COUNTS: he met the 47 degree face" : "DOES NOT COUNT: he missed the 47 degree face (steepest under him " + maxSlope.ToString("0") + " deg, nearest " + nearHold.ToString("0.0") + " m); walked again")}");
            counted(met);
            yield return Frames(20);
        }

        static Texture2D Film(Vector3 mid, Vector3 on)
        {
            if (!cam)
            {
                cam = new GameObject("bank cam").AddComponent<Camera>();
                cam.enabled = false;
                cam.fieldOfView = 40f;
                cam.nearClipPlane = 0.05f;
            }
            on.y = 0f;
            var side = Vector3.Cross(Vector3.up, on.normalized);
            float right = Physics.Raycast(mid + side * 0.6f, side, out var a, 2.6f, ~0, QueryTriggerInteraction.Ignore) ? a.distance : 2.6f;
            float left = Physics.Raycast(mid - side * 0.6f, -side, out var b, 2.6f, ~0, QueryTriggerInteraction.Ignore) ? b.distance : 2.6f;
            cam.transform.position = (right >= left ? mid + side * (0.5f + right) : mid - side * (0.5f + left)) + Vector3.up * 0.3f;
            cam.transform.LookAt(mid);
            var rt = RenderTexture.GetTemporary(300, 340, 24);
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = null;
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(300, 340, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 300, 340), 0, 0);
            t.Apply();
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(rt);
            return t;
        }
        static void Strip(List<Texture2D> shots, string file)
        {
            int down = (shots.Count + 7) / 8;
            var all = new Texture2D(8 * 300, down * 340, TextureFormat.RGB24, false);
            for (int i = 0; i < shots.Count; i++)
            {
                all.SetPixels(i % 8 * 300, (down - 1 - i / 8) * 340, 300, 340, shots[i].GetPixels());
                Object.Destroy(shots[i]);
            }
            all.Apply();
            File.WriteAllBytes(file, all.EncodeToPNG());
            Object.Destroy(all);
        }
    }
}
