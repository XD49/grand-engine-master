using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    // OFFICE-RETEST-5 on 3c907c0f7 (the Lead, 12-26, places from Coder 6): the seed 2 snow bank east of the hull, walked UP.
    // Start (38.4, -113.7), straight about 8 m: heading 63 deg to about (45.5, -110.1), 3 walks; heading 76 deg to about (46.2, -111.8), 3 walks.
    // W alone (GateInput keyboard), the view by the GateInput mouse delta; no Shift, no Space, no climbing gear. Expected place about (42.0, -111.9), 4 to 6 s after W.
    // The fault: hanging still, under 0.3 m of movement in 3 s with W held. On a hang, one way off is tried, each from a fresh hang:
    // all keys let go 2 s; S 2 s; Space once; the view turned away and W; left Ctrl.
    public static class Bank68
    {
        static readonly Vector2 Start = new Vector2(38.4f, -113.7f), Spot = new Vector2(42.0f, -111.9f);
        static readonly float[] Heads = { 63f, 76f };
        static readonly float[] Shift = { 0f, 0.3f, -0.3f };
        static readonly string[] Ways = { "all keys let go 2 s", "S held 2 s", "Space once", "the view turned 120 deg away, then W 3 s", "left Ctrl once" };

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
        static bool dead, hangShot;
        static int nextWay;
        static readonly List<string> table = new List<string>();

        public static void Run()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = 2;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            game = Environment.GetEnvironmentVariable("BANK_GAME") ?? "?";
            to = Path.GetFullPath(Application.dataPath + "/../../reports/office/retest-5/3c907c0f7/bank_seed2/");
            Directory.CreateDirectory(to);
            t0 = EditorApplication.timeSinceStartup;
            jobs.Push(All());
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(960, 540, "bank 960x540");
        }

        static void Log(string s)
        {
            log.AppendLine(s);
            Debug.Log("BANK68 " + s);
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
            Log($"RESULT bank seed 2: done; game {game}");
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
        static void AllUp()
        {
            foreach (var k in new[] { Key.W, Key.S, Key.A, Key.D, Key.Space, Key.LeftShift, Key.LeftCtrl }) GateInput.Hold(k, false);
        }

        static IEnumerator All()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            yield return Frames(5);
            while (true)
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                if (O && O.Ready && Cold && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid) break;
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
            Log($"OFFICE-RETEST-5 the seed 2 snow bank east of the hull, walked UP; game {game}; test Bank68");
            Log("FORCED: warmth held at 70 or more and health at 85 or more every frame; the clock set to midday; he is placed at each walk's start (standing, W up, facing the heading); the machines are NOT removed; nothing in his hands (the rifle lies at the hull as in the game)");
            Log($"in his hands: the rifle out {!Climb.Mix.RifleStowed && Climb.Mix.RifleOn}; climbing gear {Free.Gear}; slopes with bare hands {Free.Able}; the cursor {Cursor.lockState}; unity frame step 1/60");
            Log("input: W by the GateInput keyboard, the view by the GateInput mouse's delta (the walker's own look); no Shift, no Space while walking");
            Time.captureFramerate = 60;
            int n = 0;
            foreach (var h in Heads)
                foreach (var s in Shift)
                {
                    if (dead) break;
                    yield return Walk(++n, h, s, true);
                }
            // more walks only to get a fresh hang for each way off not yet tried
            int extra = 0;
            while (!dead && nextWay > 0 && nextWay < Ways.Length && extra < 10)
            {
                extra++;
                yield return Walk(++n, Heads[extra % 2], Shift[extra % 3], false);
            }
            if (nextWay > 0 && nextWay < Ways.Length) Log($"ways off NOT TRIED (no fresh hang in 10 more walks): {string.Join("; ", Ways, nextWay, Ways.Length - nextWay)}");
            Log("TABLE");
            foreach (var t in table) Log("  " + t);
            Time.captureFramerate = 0;
        }

        static bool Holding() => Free.OnWall || Climb.Mix.Climbing || Climb.Mix.ClimbExiting;
        static string Doing()
        {
            var m = Climb.Mix;
            if (Free.OnWall) return $"TAKE-HOLD free climb ({Free.Now}, {Free.Note})";
            if (m.Climbing || m.ClimbExiting) return $"TAKE-HOLD climb '{(m.ClimbNow != null ? m.ClimbNow.name : "?")}'{(m.ClimbExiting ? " out" : "")}";
            return O.Valley.Player.Grounded ? "walk" : "in the air";
        }
        static float Top(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);
        static float Slope(Vector3 p)
        {
            const float d = 0.3f;
            return Mathf.Atan(new Vector2(Top(p.x + d, p.z) - Top(p.x - d, p.z), Top(p.x, p.z + d) - Top(p.x, p.z - d)).magnitude / (2f * d)) * Mathf.Rad2Deg;
        }
        static IEnumerator Turn(float yaw)
        {
            var fc = O.Valley.Camera;
            float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);
            for (int i = 0; i < 120; i++)
            {
                float ey = Mathf.DeltaAngle(fc.Yaw, yaw);
                if (Mathf.Abs(ey) < 1f) break;
                GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -6f, 6f) / sens, 0f));
                yield return null;
            }
        }

        static IEnumerator Walk(int n, float head, float shift, bool main)
        {
            var him = O.Valley.Player;
            var fc = O.Valley.Camera;
            var dir = new Vector2(Mathf.Sin(head * Mathf.Deg2Rad), Mathf.Cos(head * Mathf.Deg2Rad));
            var side = new Vector2(-dir.y, dir.x);
            var a = Start + side * shift;
            var b = a + dir * 8f;
            string name = $"walk {n} ({(main ? "" : "for a fresh hang, ")}heading {head:0} deg, line moved {shift:+0.0;-0.0;0.0} m)";
            var csv = new StringBuilder("t_s,x,y,z,state,slope_deg,moved_last_3s\n");
            AllUp();
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), head);
            fc.ResetView(head);
            yield return Frames(90);
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), head);
            yield return Frames(40);
            Log($"{name}: FORCED placed at ({a.x:0.0}, {a.y:0.0}); straight to ({b.x:0.0}, {b.y:0.0})");
            GateInput.Hold(Key.W, true);
            float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);
            var trail = new List<Vector3>();
            int frames = 0, holds = 0;
            float nearSpot = 1e9f, maxSlope = 0f;
            string firstHold = "", nearAt = "", hang = "";
            bool was = false;
            Texture2D nearShot = null;
            Vector3 hangAt = Vector3.zero;
            while (frames < 60 * 20)
            {
                var pos = him.transform.position;
                if (new Vector2(pos.x - a.x, pos.z - a.y).magnitude >= 8f) break;
                float want = Mathf.Atan2(b.x - pos.x, b.y - pos.z) * Mathf.Rad2Deg;
                float ey = Mathf.DeltaAngle(fc.Yaw, want);
                if (Mathf.Abs(ey) > 0.5f) GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -4f, 4f) / sens, 0f));
                yield return null;
                if (!him || Cold.Dying) { dead = true; Log($"{name}: HE DIED"); break; }
                Keep();
                frames++;
                var p = him.transform.position;
                trail.Add(p);
                float moved = trail.Count > 180 ? (p - trail[trail.Count - 181]).magnitude : 9f;
                float sl = Slope(p);
                if (sl > maxSlope) maxSlope = sl;
                string doing = Doing();
                csv.AppendLine($"{frames / 60f:0.000},{p.x:0.00},{p.y:0.00},{p.z:0.00},{doing.Replace(',', ';')},{sl:0.0},{(moved > 8f ? "" : moved.ToString("0.00"))}");
                string where = $"{frames / 60f:0.00} s after W, ({p.x:0.00}, {p.y:0.00}, {p.z:0.00}), {doing}, the snow {sl:0} deg";
                bool h = Holding();
                if (h && !was) { holds++; if (holds == 1) firstHold = where; Log($"   TAKE-HOLD {holds}: {where}; the face {Free.FaceDeg:0} deg; W held"); }
                was = h;
                float ds = new Vector2(p.x - Spot.x, p.z - Spot.y).magnitude;
                if (ds < nearSpot)
                {
                    nearSpot = ds; nearAt = where;
                    if (frames % 3 == 0) { if (nearShot) Object.Destroy(nearShot); nearShot = Film(p + Vector3.up * 0.9f, him.transform.forward); }
                }
                if (moved < 0.3f)
                {
                    hang = where; hangAt = p;
                    Log($"   HANG: under 0.3 m in 3 s with W held ({moved:0.00} m): {where}");
                    break;
                }
            }
            File.WriteAllText(to + $"walk{n}_frames.csv", csv.ToString());
            if (nearShot) { File.WriteAllBytes(to + $"walk{n}_near_spot.png", nearShot.EncodeToPNG()); Object.Destroy(nearShot); }
            string off = "-";
            if (hang != "")
            {
                if (!hangShot)
                {
                    hangShot = true;
                    var t = Film(hangAt + Vector3.up * 0.9f, him.transform.forward);
                    File.WriteAllBytes(to + $"walk{n}_HANG.png", t.EncodeToPNG());
                    Object.Destroy(t);
                    Log($"      still walk{n}_HANG.png: side view of the hang");
                }
                if (nextWay < Ways.Length)
                {
                    int w = nextWay++;
                    yield return Way(w, hangAt, r => off = $"{Ways[w]}: {r}");
                    Log($"   WAY OFF: {off}");
                }
                else off = "all five ways already tried";
            }
            AllUp();
            var end = him.transform.position;
            Log($"WALK {n}: {name}: ended at ({end.x:0.0}, {end.z:0.0}), {new Vector2(end.x - a.x, end.z - a.y).magnitude:0.0} m from the start in {frames / 60f:0.0} s; steepest snow under him {maxSlope:0} deg");
            Log($"      TAKE-HOLD: {(holds > 0 ? $"YES, {holds} times; the first at {firstHold}" : "none")}");
            Log($"      HANG: {(hang != "" ? hang : "none")}; way off: {off}");
            Log($"      nearest to (42.0, -111.9): {nearSpot:0.0} m, at {nearAt}");
            table.Add($"| {n} | {head:0} | {shift:+0.0;-0.0;0.0} | {(holds > 0 ? "yes: " + firstHold : "no")} | {(hang != "" ? hang : "no")} | {off} | {nearSpot:0.0} m |");
            yield return Frames(20);
        }

        static IEnumerator Way(int w, Vector3 at, Action<string> said)
        {
            var him = O.Valley.Player;
            var fc = O.Valley.Camera;
            switch (w)
            {
                case 0: AllUp(); yield return Frames(120); break;
                case 1: AllUp(); GateInput.Hold(Key.S, true); yield return Frames(120); GateInput.Hold(Key.S, false); break;
                case 2: GateInput.Hold(Key.W, false); yield return GateInput.Tap(Key.Space); yield return Frames(120); break;
                case 3:
                    GateInput.Hold(Key.W, false);
                    yield return Turn(fc.Yaw + 120f);
                    GateInput.Hold(Key.W, true); yield return Frames(180); GateInput.Hold(Key.W, false); break;
                case 4: GateInput.Hold(Key.W, false); yield return GateInput.Tap(Key.LeftCtrl); yield return Frames(120); break;
            }
            var p = him.transform.position;
            float m = (p - at).magnitude;
            bool hold = Holding();
            bool freed = m >= 0.5f || !hold && O.Valley.Player.Grounded;
            said($"{(freed ? "FREED" : "STILL HANGING")}: {m:0.00} m from the hang place, now {Doing()} at ({p.x:0.00}, {p.y:0.00}, {p.z:0.00})");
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
            var rt = RenderTexture.GetTemporary(480, 540, 24);
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = null;
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(480, 540, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 480, 540), 0, 0);
            t.Apply();
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(rt);
            return t;
        }
    }
}
