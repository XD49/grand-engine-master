using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    // PLAY-1 tools.
    //   menu Survival/Playground                          makes Survival_Playground if missing, opens it (no Play)
    //   -executeMethod GE.Survival.Playground.EditorTools.PlaygroundTools.MakeSceneAndQuit
    //   -executeMethod GE.Survival.Playground.EditorTools.PlaygroundTools.Table   (no -quit) Play: 3 stills, then the walker up
    //        and down every lane on autopilot -> reports/playground/table.csv (+ table.txt, long_slope.csv). Exits by itself.
    // Game time is fixed at 60 frames a s (Time.captureFramerate), so the numbers do not depend on the machine. Lines start PLAY.
    public static class PlaygroundTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Playground.unity";
        const string Out = "../reports/playground/";

        [MenuItem("Survival/Playground")]
        public static void Open()
        {
            if (!File.Exists(ScenePath)) MakeScene();
            if (!EditorApplication.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        /// <summary>ONE-1 sha 3: the world's own rigs (snow, wood, fire, pack, bench, haul, building) stand in the playground. PG_BARE=1: without them (the walk and climb gates' old ground)</summary>
        public static bool WorldOn => System.Environment.GetEnvironmentVariable("PG_BARE") != "1";
        public static void MakeScene()
        {
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(Root + "/Settings/ValleySettings.asset");
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            if (!v || !m) { Debug.LogError($"PLAY scene: missing settings (valley {(bool)v}, move {(bool)m})"); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var host = new GameObject("Playground").AddComponent<PlaygroundHost>(); host.EditorSet(v, m); host.EditorSetClimb(PlaygroundClimb.Mix(), PlaygroundClimb.Patch()); // ANIM-2: the player's body and climbs, the baked square of generated land
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSetHost(host, m);
            EditorUtility.SetDirty(host); EditorUtility.SetDirty(move);
            if (WorldOn) PlaygroundWorldTools.Add(host, move);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("PLAY scene written: " + ScenePath);
        }
        public static void MakeSceneAndQuit() { int code = 0; try { MakeScene(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }

        // ---------------- the batch Play run ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = "";
        static double t0;

        public static void Table()
        {
            running = true; errors = 0; firstError = "";
            Directory.CreateDirectory(Out); File.Delete(Out + "stills.txt");
            Application.logMessageReceived += OnLog;
            MakeScene();
            EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureFramerate = 0;
            Debug.Log($"PLAY errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(code == 0 && errors == 0 ? "PLAY TABLE PASSED" : "PLAY TABLE FAILED");
            EditorApplication.Exit(code == 0 && errors == 0 ? 0 : 1);
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 7200) { Debug.Log("PLAY FAILED: timeout"); Done(1); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Debug.Log("PLAY FAILED: exception " + e); Done(1); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }

        static PlaygroundHost H => Object.FindAnyObjectByType<PlaygroundHost>();
        static MoveRig M => Object.FindAnyObjectByType<MoveRig>();

        // one pass over a lane, up (z grows) or down
        sealed class Pass
        {
            public float T0 = -1f, T1 = -1f, S0, S1, Y0, Y1, MaxY = float.MinValue, BestZ, LowStamina = 999f, ExhaustedS, MaxSlide, Time;
            public bool Refused, Scramble, Slid, Done, Stuck, Sprinted, Hands; public Vector3 End; public List<string> Long;
            public float Secs => T1 >= 0f && T0 >= 0f ? T1 - T0 : -1f;
        }

        static IEnumerator Drive(PlaygroundCourse.Lane l, bool up, Pass r, float limitS, bool sprint = false)
        {
            var h = H; var w = h.Player; var b = h.Body; var c = h.Course;
            float zFrom = up ? -6f : l.EndZ - 2f, zTo = up ? l.EndZ - 1f : -6f;
            float zIn = up ? 0f : l.Run, zOut = up ? l.Run : 0f;
            if (l.Ground == Footing.Ledge) { zIn = up ? -0.5f : 1f; zOut = up ? 1f : -0.5f; }
            h.Input.enabled = false;
            w.Place(c.At(l, zFrom), up ? 0f : 180f); h.Camera.ResetView(up ? 0f : 180f);
            yield return Frames(30);
            b.ResetStamina();
            r.BestZ = up ? float.MinValue : float.MaxValue; float bestAt = 0f, nextLog = 25f; var p0 = w.transform.position;
            while (true)
            {
                var p = w.transform.position; r.Time += Time.deltaTime;
                bool gained = up ? p.z > r.BestZ + 0.2f : p.z < r.BestZ - 0.2f;
                if (gained) { r.BestZ = p.z; bestAt = r.Time; }
                bool inside = up ? p.z >= zIn : p.z <= zIn;
                if (inside && r.T0 < 0f) { r.T0 = r.Time; r.S0 = b.StaminaSpent; r.Y0 = p.y; }
                if (up && r.T0 < 0f && p.z > zIn - 2f) r.Refused |= b.Refused; // refused at the foot (the forward probe reads the ramp ahead)
                if (r.T0 >= 0f && r.T1 < 0f)
                {
                    r.Refused |= b.Refused; r.Scramble |= b.Scramble; r.Hands |= b.Hands; if (b.Sliding) { r.Slid = true; r.MaxSlide = Mathf.Max(r.MaxSlide, w.FlatVelocity.magnitude); }
                    r.MaxY = Mathf.Max(r.MaxY, p.y); r.LowStamina = Mathf.Min(r.LowStamina, b.Stamina); if (b.Exhausted) r.ExhaustedS += Time.deltaTime;
                    if (r.Long != null && p.y - r.Y0 >= nextLog)
                    { r.Long.Add(Inv($"{nextLog:0},{r.Time - r.T0:0.0},{b.Stamina:0.0},{b.StaminaSpent - r.S0:0.0},{(b.Exhausted ? 1 : 0)}")); nextLog += 25f; }
                }
                bool outside = up ? p.z >= zOut : p.z <= zOut;
                if (r.T0 >= 0f && r.T1 < 0f && outside) { r.T1 = r.Time; r.S1 = b.StaminaSpent; r.Y1 = p.y; }
                bool arrived = up ? p.z >= zTo : p.z <= zTo;
                if (arrived || r.T1 >= 0f && r.Time > r.T1 + 0.5f) break;
                if (r.Time - bestAt > 6f) { r.Stuck = true; break; }
                if (r.Time > limitS) { r.Stuck = true; break; }
                // steer along the lane centre
                float dx = l.X - p.x; w.Yaw = Mathf.Atan2(dx, up ? 4f : -4f) * Mathf.Rad2Deg; if (!up && Mathf.Abs(dx) < 1e-3f) w.Yaw = 180f;
                w.Move = new Vector2(0f, 1f); w.Sprint = sprint; r.Sprinted |= b.Sprinting;
                h.Camera.Yaw = Mathf.LerpAngle(h.Camera.Yaw, w.Yaw, 0.1f);
                yield return null;
            }
            w.Move = Vector2.zero; r.End = w.transform.position; r.Done = true;
            if (r.MaxY == float.MinValue) r.MaxY = p0.y;
        }

        static string Inv(string s) => s;
        static string F(float v, string fmt = "0.00") => v.ToString(fmt, CultureInfo.InvariantCulture);

        static IEnumerator Run()
        {
            Time.captureFramerate = 60;
            while (H == null || !H.Ready || M == null || !M.Ready) yield return null;
            yield return Frames(20);
            var h = H; var c = h.Course;
            Debug.Log($"PLAY bound: {c.Lanes.Count} lanes; player walk {M.Settings.player.walkSpeed} m/s, refuseUp {M.Settings.player.refuseUpDeg} deg x stretch {h.Body.Stretch:0.000} (walk cap {M.Settings.slope.walkCapDeg})");

            // ---- stills ----
            yield return Shots();

            // ---- the table ----
            var csv = new StringBuilder("angle_deg,ground,gait,length_m,rise_m,up_speed_mps,climb_m_per_min,down_speed_mps,stamina_per_10m_height,refills_going_up,up_result,down_result,lowest_stamina_up,before_up_speed_mps,before_climb_m_per_min,before_stamina_per_10m,before_up_result,notes\n");
            var before = Before();
            var txt = new StringBuilder();
            txt.AppendLine($"{"lane",-22} {"gait",-6} {"up m/s",7} {"m/min",6} {"down m/s",8} {"stam/10m",8}  up / down");
            var longCsv = new StringBuilder("slope_deg,height_m,seconds,stamina,spent,exhausted\n");
            var realT = Time.realtimeSinceStartup;
            foreach (var l in c.Lanes) for (int gait = 0; gait < 2; gait++)
            {
                bool sprint = gait == 1; if (sprint && (l.Deg > 30.5f || l.Ground == Footing.Ledge || l.LengthM > 30f || l.Ground == Footing.Ice || l.Ground == Footing.Scree)) continue;
                bool isLong = l.LengthM > 30f, ledge = l.Ground == Footing.Ledge;
                var u = new Pass { Long = isLong ? new List<string>() : null };
                yield return Drive(l, true, u, isLong ? 1200f : 300f, sprint);
                var d = new Pass();
                yield return Drive(l, false, d, isLong ? 1200f : 300f, sprint);
                if (u.Long != null) foreach (var s in u.Long) longCsv.AppendLine(F(l.Deg, "0") + "," + s);

                float upS = u.Secs, dnS = d.Secs, rise = u.Y1 - u.Y0;
                string upSpeed = !ledge && upS > 0f ? F(l.LengthM / upS) : "", climb = !ledge && upS > 0f ? F(rise / upS * 60f, "0.0") : "";
                string dnSpeed = !ledge && dnS > 0f ? F(l.LengthM / dnS) : "";
                string per10 = upS > 0f && rise > 0.5f ? F((u.S1 - u.S0) / rise * 10f, "0.0") : "";
                string upRes = UpResult(l, u), dnRes = DownResult(l, d);
                string notes = (u.ExhaustedS > 0f ? $"exhausted {u.ExhaustedS:0} s up; " : "") + (d.Slid ? $"slide top {d.MaxSlide:0.0} m/s down; " : "") + (u.Slid ? $"slid going up (top {u.MaxSlide:0.0} m/s); " : "");
                string refills = upS > 0f ? (u.S1 - u.S0 <= 0.01f ? "yes" : "no") : "";
                before.TryGetValue(Key(ledge ? "L" + F(l.LedgeM, "0.0") : F(l.Deg, "0"), PlaygroundCourse.GroundName(l).Replace(",", ";"), sprint) + (isLong ? "|long" : ""), out string bf); bf ??= ",,,";
                string g8 = sprint ? (u.Sprinted ? "sprint" : "sprint (no run)") : "walk";
                csv.AppendLine(string.Join(",", ledge ? "" : F(l.Deg, "0"), PlaygroundCourse.GroundName(l).Replace(",", ";"), g8, ledge ? "" : F(l.LengthM, "0"), F(ledge ? l.LedgeM : l.Rise, "0.0"),
                    upSpeed, climb, dnSpeed, per10, refills, upRes, dnRes, F(u.LowStamina >= 999f ? 100f : u.LowStamina, "0"), bf, notes.TrimEnd(' ', ';')));
                txt.AppendLine($"{l.Name,-22} {(sprint ? "sprint" : "walk"),-6} {upSpeed,7} {climb,6} {dnSpeed,8} {per10,8}  {upRes} / {dnRes}{(notes.Length > 0 ? "  (" + notes.TrimEnd(' ', ';') + ")" : "")}");
                Debug.Log($"PLAY {l.Name} {(sprint ? "sprint" : "walk")}: up {upSpeed} m/s ({climb} m/min), down {dnSpeed} m/s, stamina/10 m {per10}; {upRes} / {dnRes}; {notes}");
            }
            File.WriteAllText(Out + "table.csv", csv.ToString());
            File.WriteAllText(Out + "table.txt", txt.ToString());
            File.WriteAllText(Out + "long_slope.csv", longCsv.ToString());
            Debug.Log($"PLAY table written ({Time.realtimeSinceStartup - realT:0} s real): {Path.GetFullPath(Out + "table.csv")}\n{txt}");
            Done(0);
        }

        // the table of the commit before the hands part (table_before.csv): up speed, climb, stamina/10 m, up result by angle + ground + gait
        static string Key(string deg, string ground, bool sprint) => deg + "|" + ground + "|" + (sprint ? "s" : "w");
        static Dictionary<string, string> Before()
        {
            var d = new Dictionary<string, string>(); string path = Out + "table_before.csv"; if (!File.Exists(path)) return d;
            var lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                var c = lines[i].Split(','); if (c.Length < 11) continue;
                bool sp = c[2].StartsWith("sprint"); string k = Key(c[0] == "" ? "L" + c[4] : c[0], c[1], sp);
                if (c[3] == "300") k += "|long";
                if (!d.ContainsKey(k)) d[k] = $"{c[5]},{c[6]},{c[8]},{c[9]}";
            }
            return d;
        }

        static string UpResult(PlaygroundCourse.Lane l, Pass u)
        {
            if (l.Ground == Footing.Ledge)
                return u.End.z > 0.5f && u.End.y >= l.LedgeM - 0.15f ? "up" : $"blocked (stopped {-u.End.z:0.0} m short)";
            if (u.T1 >= 0f) return u.Hands ? "up (hands)" : u.Scramble ? "up (scramble)" : u.Slid ? "up (slid on the way)" : "up (walk)";
            float h = Mathf.Max(0f, u.MaxY - u.Y0);
            string why = u.Refused ? "refused" : u.Slid ? "slid back" : "stopped";
            return u.T0 < 0f ? $"{why} at the foot" : $"{why} at {h:0.0} m up ({Mathf.Max(0f, u.BestZ) / Mathf.Max(0.01f, l.Run) * 100f:0}% of the ramp)";
        }
        static string DownResult(PlaygroundCourse.Lane l, Pass d)
        {
            if (l.Ground == Footing.Ledge) return d.End.z < -0.5f ? "down" : "stuck";
            if (d.T1 < 0f) return d.Stuck ? "stuck" : "did not get down";
            return d.Slid ? "down (slid)" : "down (walk)";
        }

        // ---- three stills from the game camera: overview, on a 40 ramp, at the 50 refuse ----
        static IEnumerator Shots()
        {
            var h = H; var c = h.Course;
            int Lane(string n) { for (int k = 0; k < c.Lanes.Count; k++) if (c.Lanes[k].Name == n) return k; return 0; }
            // overview: the camera high behind the run-ups
            h.GoToLane(Lane("40 rock"), -10f); yield return Frames(30);
            float mid = c.Lanes.Count * PlaygroundCourse.Pitch * 0.5f;
            Shot("01_overview", new Vector3(-45f, 75f, -80f), new Vector3(mid * 0.9f, 0f, 45f), "overview");
            // on the 40 packed ramp, walking up
            var l40 = c.Lanes[Lane("40 rock")]; var p40 = new Pass();
            var j = Drive(l40, true, p40, 300f); float stopAt = l40.Run * 0.45f;
            while (j.MoveNext()) { if (h.Player.transform.position.z >= stopAt) break; yield return j.Current; }
            h.Player.Move = Vector2.zero; yield return Frames(2);
            Shot("02_on_40_rock_ramp", null, null, Readout(h));
            // the 50 refuse: walk into the 50 packed ramp until it refuses
            var l50 = c.Lanes[Lane("50 rock")]; var p50 = new Pass();
            j = Drive(l50, true, p50, 300f); float refusedFor = 0f;
            while (j.MoveNext()) { refusedFor = h.Body.Refused ? refusedFor + Time.deltaTime : 0f; if (refusedFor > 1.5f) break; yield return j.Current; }
            Shot("03_refused_at_50_rock", null, null, Readout(h));
            h.Player.Move = Vector2.zero; yield return Frames(2);
            // the lane signs, from the run-up of 40 deg
            var l4 = c.Lanes[Lane("40 deep 45")];
            Shot("04_lane_signs", new Vector3(l4.X - 4f, 3.5f, -22f), new Vector3(l4.X + 3f, 3f, 0f), "signs: angle and ground over each lane foot, the angle painted on the run-up");
        }
        static string Readout(PlaygroundHost h)
        {
            var b = h.Body;
            return $"slope under the feet {b.FallDeg:0} deg (along {b.SlopeDeg:0}), speed {h.GroundSpeed:0.00} m/s, climb {h.ClimbRate:0} m/min, stamina {b.Stamina:0}, state {h.State(b)}";
        }
        static void Shot(string name, Vector3? camAt, Vector3? lookAt, string note)
        {
            var h = H; var fc = h.Camera; var cam = fc.GetComponent<Camera>(); var M0 = M;
            if (M0 && M0.Prints) M0.Prints.Flush();
            if (camAt.HasValue) { fc.enabled = false; cam.transform.position = camAt.Value; cam.transform.LookAt(lookAt.Value); }
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            fc.enabled = true;
            File.AppendAllText(Out + "stills.txt", $"{name}.png: {note}\n");
            Debug.Log($"PLAY still {name}: {note}");
        }
    }
}
