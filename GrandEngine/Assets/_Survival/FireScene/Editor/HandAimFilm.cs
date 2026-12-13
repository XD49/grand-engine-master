using System.Collections;
using System.Collections.Generic;
using System.Text;
using GE.Survival.Anim;
using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // COLD-1 hand torch proof (batch with graphics, no window, about 4 min): Survival_Cold1 at night, calm, the look on, the
    // flashlight on in the mannequin's right hand. Films (30 fps game time, frames into PROBE_OUT/frames_*): a 360 deg camera turn
    // on the spot (head, then arm, then the body turns), a pitch sweep, a 12 m walk. Stills before (the old shoulder lamp and
    // cone) and after (the hand lamp, the new cone), three views. Numbers: the body's turns, the lamp's least clearance from the
    // body, how much of the frame is blown white. Every line logged starts HANDAIM.
    //   Unity.exe -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.HandAimFilm.Run -logFile film.log
    public static class HandAimFilm
    {
        static string Out => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_cold1_hand/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static double t0; static readonly StringBuilder log = new StringBuilder(); static int frameN; static string film;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();
        const int W = 960, H = 540;

        [MenuItem("Survival/COLD-1 hand torch film")]
        public static void Run()
        {
            System.IO.Directory.CreateDirectory(Out); log.Clear();
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Film()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.isPlaying = true;
        }
        static void L(string s) { log.AppendLine(s); Debug.Log("HANDAIM " + s); }
        static void End(string why)
        {
            EditorApplication.update -= Step; L("end " + why); Time.captureDeltaTime = 0f;
            System.IO.File.WriteAllText(Out + "film.txt", log.ToString());
            if (Application.isBatchMode) EditorApplication.Exit(0); else EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { End("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) End("done"); } catch (System.Exception e) { L("EXC " + e); End("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) { Grab(); yield return null; } }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        // the camera's frame into a texture; blown = share of pixels near white
        static Texture2D Render(out float blown)
        {
            var cam = O.Valley.Camera.Cam; var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32);
            var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            int white = 0, all = 0; for (int y = 0; y < H; y += 4) for (int x = 0; x < W; x += 4) { var q = tex.GetPixel(x, y); all++; if (q.r > 0.93f && q.g > 0.93f && q.b > 0.93f) white++; }
            blown = (float)white / all; return tex;
        }
        static void Grab()
        {
            if (film == null) return;
            var tex = Render(out _); System.IO.File.WriteAllBytes($"{Out}frames_{film}/f{frameN++:00000}.jpg", tex.EncodeToJPG(88)); Object.DestroyImmediate(tex);
            var h = M ? M.Hand : null; if (h && h.HasLamp) { float c = Vector2.Distance(new Vector2(h.Lamp.position.x, h.Lamp.position.z), new Vector2(O.Valley.Player.transform.position.x, O.Valley.Player.transform.position.z)); minClear = Mathf.Min(minClear, c); }
            if (h) { if (h.Turning && !wasTurning) turns++; wasTurning = h.Turning; maxRate = Mathf.Max(maxRate, Mathf.Abs(h.TurnRate)); }
        }
        static void Film(string name) { film = name; frameN = 0; var d = $"{Out}frames_{name}/"; System.IO.Directory.CreateDirectory(d); foreach (var f in System.IO.Directory.GetFiles(d)) System.IO.File.Delete(f); }
        static void Shot(string name) { var tex = Render(out float b); System.IO.File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); L($"still {name}: blown white {100f * b:0.0}% of the frame"); }
        static ColdMannequin M => Object.FindAnyObjectByType<ColdMannequin>();
        static float minClear = 99f, maxRate; static int turns; static bool wasTurning;

        static IEnumerator Film()
        {
            float give = Time.realtimeSinceStartup + 120f; ColdScene cs = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (cs = R.GetComponent<ColdScene>()) == null || !cs.Done)) yield return null;
            if (cs == null || !cs.Done) { L("STUCK: the scene never got ready"); yield break; }
            var o = O; var m = M; if (!m || !m.Rig || !m.Rig.Body) { L("NO MANNEQUIN"); yield break; }
            L($"body: {m.Rig.BodyName}, humanoid {m.Rig.Body.GetComponent<Animator>().isHuman}");
            var input = Object.FindAnyObjectByType<WalkerInput>(); if (input) input.enabled = false;
            Time.captureDeltaTime = 1f / 30f;
            var ds = o.DaySettings.clock; o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 90f); o.Clock.Paused = true; o.Snow.SetWeatherNow(WeatherKind.Calm);
            var look = LookTest.I; look.Set(true); look.Flashlight = true; yield return Frames(60);
            var camp = R.CampAt; var t = cs.WindToward3; var side = Vector3.Cross(Vector3.up, t);
            // open ground beside the camp, facing away from the fire
            var at = camp - side * 14f; at.y = o.Valley.Ground.SurfaceHeight(at.x, at.z); var away = Flat(at - camp).normalized; float yaw0 = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            o.Move.Place(at, yaw0); var c = o.Valley.Camera; c.Yaw = yaw0; c.Pitch = 8f; yield return Frames(40);
            var hand = m.Hand; if (!hand) { L("NO HANDAIM"); yield break; }
            var ts = look.settings;

            // before / after stills: the old shoulder lamp and cone vs the hand and the new cone, three views
            var views = new (string n, float yaw, float pitch)[] { ("ahead", 0f, 6f), ("down", 0f, 28f), ("turned60", 60f, 8f) };
            for (int pass = 0; pass < 2; pass++)
            {
                bool after = pass == 1; hand.On = after; var keep = LookTest.HandLamp; if (!after) LookTest.HandLamp = null;
                float i0 = 0, r0 = 0, a0 = 0, in0 = 0, sa0 = 0, sr0 = 0, f0 = 0;
                if (!after && ts != null) { i0 = ts.flashIntensity; r0 = ts.flashRange; a0 = ts.flashAngle; in0 = ts.flashInner; sa0 = ts.flashSpillAngle; sr0 = ts.flashSpillRange; f0 = ts.flashFarM; ts.flashIntensity = 70f; ts.flashRange = 60f; ts.flashAngle = 34f; ts.flashInner = 0.15f; ts.flashSpillAngle = 120f; ts.flashSpillRange = 15f; ts.flashFarM = 35f; }
                foreach (var v in views) { o.Move.Place(at, yaw0); c.Yaw = yaw0 + v.yaw; c.Pitch = v.pitch; yield return Frames(45); Shot($"{(after ? "after" : "before")}_{v.n}"); }
                if (!after && ts != null) { ts.flashIntensity = i0; ts.flashRange = r0; ts.flashAngle = a0; ts.flashInner = in0; ts.flashSpillAngle = sa0; ts.flashSpillRange = sr0; ts.flashFarM = f0; }
                LookTest.HandLamp = keep;
            }
            hand.On = true; o.Move.Place(at, yaw0); c.Yaw = yaw0; c.Pitch = 8f; yield return Frames(30);

            // 1: a 360 deg camera turn on the spot, 12 s (30 deg/s): the head leads, the arm follows, the body turns past 70
            minClear = 99f; maxRate = 0f; turns = 0; Film("turn360");
            float bodyYaw0 = o.Valley.Player.transform.eulerAngles.y;
            for (int i = 0; i < 360; i++) { c.Yaw = yaw0 + i; if (i % 45 == 0) L($"turn {i} deg: aim off the body {hand.AimYaw:0} deg, body turned {Mathf.DeltaAngle(bodyYaw0, o.Valley.Player.transform.eulerAngles.y):0} deg, turning {hand.Turning}"); yield return Frames(1); }
            yield return Frames(45); film = null;
            L($"turn360: {turns} body turns, top turn speed {maxRate:0} deg/s, lamp nearest the body's axis {minClear:0.00} m (body radius {hand.Settings.bodyRadius:0.00})");
            // 2: a pitch sweep, -20 (up) .. 50 (down) and back, 8 s
            minClear = 99f; Film("pitch");
            for (int i = 0; i < 240; i++) { float k = i / 239f; c.Pitch = Mathf.Lerp(-20f, 50f, k < 0.5f ? k * 2f : 2f - k * 2f); yield return Frames(1); }
            film = null; L($"pitch sweep: lamp nearest the body's axis {minClear:0.00} m");
            // 3: a 12 m walk straight out, the camera behind, aim level then a little down
            minClear = 99f; Film("walk"); o.Move.Place(at, yaw0); c.Yaw = yaw0; c.Pitch = 10f; var pl = o.Valley.Player; var start = pl.transform.position;
            for (int i = 0; i < 300 && Vector3.Distance(Flat(pl.transform.position), Flat(start)) < 12f; i++) { pl.Move = new Vector2(0f, 1f); pl.Sprint = false; pl.Yaw = c.Yaw; c.Pitch = Mathf.Lerp(6f, 22f, i / 300f); yield return Frames(1); }
            pl.Move = Vector2.zero; yield return Frames(30); film = null;
            L($"walk: {Vector3.Distance(Flat(pl.transform.position), Flat(start)):0.0} m, lamp nearest the body's axis {minClear:0.00} m");
            if (input) input.enabled = true;
        }
    }
}
