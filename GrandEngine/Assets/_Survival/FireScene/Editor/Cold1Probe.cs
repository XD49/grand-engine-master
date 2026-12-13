using System.Collections;
using System.Collections.Generic;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.FireScene.EditorTools
{
    // COLD-1 fix A diagnosis (12-12): PC1's ColdGate stage stills with the look on came out flat teal (every surface within the
    // 45 m far clip one colour, the sky fine); the same run order renders right on the home PC. This batch probe (no window,
    // about 3 min) replays the gate's order, then at the stage view takes one still per look part switched off, scores how
    // much of the frame is teal and logs the machine, the lights and the air. Output: reports/playtest/2026-12-12_cold1_probe/.
    //   Unity.exe -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Cold1Probe.Run -logFile probe.log
    public static class Cold1Probe
    {
        static string Out => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-12_cold1_probe/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static double t0; static readonly StringBuilder log = new StringBuilder();
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        public static void Run()
        {
            System.IO.Directory.CreateDirectory(Out);
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.isPlaying = true;
        }
        static void L(string s) { log.AppendLine(s); Debug.Log("PROBE " + s); }
        static void End(string why)
        {
            EditorApplication.update -= Step; L("end " + why);
            System.IO.File.WriteAllText(Out + "probe.txt", log.ToString()); EditorApplication.Exit(0);
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 400) { End("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) End("done"); }
            catch (System.Exception e) { L("EXC " + e); End("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static IEnumerator Stand(Vector3 at, Vector3 look, float pitch)
        {
            at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z); var d = Flat(look - at); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw); var c = O.Valley.Camera; c.Yaw = yaw; c.Pitch = pitch; yield return Frames(8);
        }
        static void Shot(string name)
        {
            var cam = O.Valley.Camera.Cam; var rt = RenderTexture.GetTemporary(960, 444, 24, RenderTextureFormat.ARGB32);
            var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(960, 444, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 960, 444), 0, 0); tex.Apply(); RenderTexture.active = prev;
            var c = tex.GetPixel(480, 120); var g = tex.GetPixel(150, 300); int teal = 0, all = 0;
            for (int y = 0; y < 444; y += 6) for (int x = 0; x < 960; x += 6) { var q = tex.GetPixel(x, y); all++; if (q.g - q.r > 0.2f && q.b - q.r > 0.2f && q.g > 0.45f) teal++; }
            System.IO.File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); RenderTexture.ReleaseTemporary(rt);
            L($"shot {name}: teal {100f * teal / all:0}% of the frame; px(480,120) {c} px(150,300) {g}");
        }
        static void Lights(string tag)
        {
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                bool bad = float.IsNaN(l.intensity) || float.IsInfinity(l.intensity) || float.IsNaN(l.range) || float.IsNaN(l.color.r) || l.intensity < 0f || l.color.r < 0f || l.color.g < 0f || l.color.b < 0f;
                L($"{tag} light '{l.name}' {l.type} on {l.isActiveAndEnabled} I {l.intensity:0.###} R {l.range:0.##} col {l.color} sh {l.shadows} layers {l.renderingLayerMask} at {l.transform.position} {(bad ? "BAD" : "")}");
            }
            L($"{tag} fog {RenderSettings.fog} {RenderSettings.fogMode} d {RenderSettings.fogDensity} col {RenderSettings.fogColor} amb {RenderSettings.ambientMode} {RenderSettings.ambientLight} sky {(RenderSettings.skybox ? RenderSettings.skybox.name : "none")} refl {RenderSettings.defaultReflectionMode}");
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; ColdScene cs = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (cs = R.GetComponent<ColdScene>()) == null || !cs.Done)) yield return null;
            if (cs == null || !cs.Done) { L("STUCK"); yield break; }
            L($"machine: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}, {SystemInfo.graphicsDeviceVersion}); quality {QualitySettings.names[QualitySettings.GetQualityLevel()]}; pipeline {(GraphicsSettings.currentRenderPipeline ? GraphicsSettings.currentRenderPipeline.name : "none")}");
            var o = O; var rig = R; var cb = rig.GetComponent<ColdBody>(); var ds = o.DaySettings.clock; var snow = o.Snow;
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var t = cs.WindToward3; var camp = rig.CampAt; var side = Vector3.Cross(Vector3.up, t);
            float burnTill = Time.time + 40f; while (Time.time < burnTill && (rig.W.Groups.Count == 0 || rig.W.Groups[0].Kw < 12f)) yield return null;
            var open = camp - side * 22f; var wall = snow.WallCollider;
            var rows = new (float clockS, WeatherKind wx, Vector3 at, bool wallOn)[]
            {
                (DayClock.StartT(ds), WeatherKind.Calm, open, true), (DayClock.DayS(ds) * 0.5f, WeatherKind.Calm, open, true),
                (DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Snowfall, open, true), (DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Blizzard, open, true),
                (DayClock.StartT(ds), WeatherKind.Blizzard, open, true), (DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Blizzard, camp + t * 1.5f, false),
                (DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Blizzard, camp + t * 3f, true),
            };
            foreach (var r in rows) { o.Clock.Set(r.clockS); o.Clock.Paused = true; snow.SetWeatherNow(r.wx); wall.enabled = r.wallOn; yield return Stand(r.at, camp, 5f); yield return Frames(80); }
            wall.enabled = true; o.Clock.Paused = false;
            o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f); o.Clock.Paused = true; snow.SetWeatherNow(WeatherKind.Calm); yield return Frames(360);
            var view = camp + t * 3.2f + side * 1.2f; var look = LookTest.I;
            foreach (bool on in new[] { false, true })
            {
                look.Set(on); yield return Frames(20);
                foreach (float wv in new[] { 100f, 18f })
                {
                    cb.Hold = true; cb.Warmth = wv; yield return Stand(view, camp, 8f); yield return Frames(10);
                    Shot($"{(on ? "look" : "plain")}_{wv:000}"); if (on) Lights($"look{wv:000}");
                }
                cb.Hold = true; cb.Warmth = 5f; yield return Frames(10); cb.Hold = false; cb.Warmth = 50f; yield return Frames(30); cb.Hold = true; cb.Warmth = 100f;
            }
            // one part off at a time, at the stage view, look on, warmth 100
            cb.Warmth = 100f; yield return Stand(view, camp, 8f); yield return Frames(10); Shot("v0_look_all_on");
            var fs = Object.FindAnyObjectByType<FireLampShadows>();
            IEnumerator Try(string tag, System.Action off, System.Action on) { off(); yield return Frames(15); Shot("v_" + tag); on(); yield return Frames(15); }
            if (fs) yield return Try("no_lamp_shadows", () => fs.shadowsOn = false, () => fs.shadowsOn = true);
            yield return Try("no_lighthouse", () => look.Lighthouse = false, () => look.Lighthouse = true);
            yield return Try("no_lit_smoke", () => look.LitSmoke = false, () => look.LitSmoke = true);
            yield return Try("no_lit_flakes", () => look.LitFlakes = false, () => look.LitFlakes = true);
            yield return Try("no_big_lamps", () => look.BigLamps = false, () => look.BigLamps = true);
            yield return Try("no_rim", () => look.settings.rim = false, () => look.settings.rim = true);
            var glow = new List<Renderer>(); foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (r.name.StartsWith("Halo") || r.name.Contains("beam")) glow.Add(r);
            yield return Try("no_halos_beams", () => { foreach (var r in glow) r.forceRenderingOff = true; }, () => { foreach (var r in glow) r.forceRenderingOff = false; });
            var parts = new List<Renderer>(); foreach (var r in Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsSortMode.None)) parts.Add(r);
            yield return Try("no_particles", () => { foreach (var r in parts) if (r) r.forceRenderingOff = true; }, () => { foreach (var r in parts) if (r) r.forceRenderingOff = false; });
            var vols = new List<Behaviour>(); foreach (var bh in Object.FindObjectsByType<Behaviour>(FindObjectsSortMode.None)) if (bh.GetType().Name == "Volume") vols.Add(bh);
            yield return Try("no_post_volumes", () => { foreach (var v in vols) v.enabled = false; }, () => { foreach (var v in vols) v.enabled = true; });
            var cold = new List<Behaviour>(); foreach (var bh in vols) if (bh.gameObject.name.StartsWith("Cold")) cold.Add(bh);
            yield return Try("no_cold_volume", () => { foreach (var v in cold) v.enabled = false; }, () => { foreach (var v in cold) v.enabled = true; });
            yield return Try("fog_off", () => RenderSettings.fog = false, () => { });
            look.Set(false);
            o.Clock.Set(DayClock.DayS(ds) * 0.5f); yield return Frames(60); cb.Warmth = 18f; yield return Stand(view, camp, 8f); yield return Frames(10); Shot("day_018");
            o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f); yield return Frames(30);
            look.Set(true); cb.frostLook = ColdBody.FrostLook.IceA; cb.Warmth = 18f; yield return Frames(20); Shot("look_018_iceA"); Lights("iceA");
            cb.frostLook = ColdBody.FrostLook.IceB; cb.Warmth = 100f;
            // B: the bounce dimming, bounces on, standing behind the wall
            { var fsb = Object.FindAnyObjectByType<FireLampShadows>(); look.Set(false); look.BounceOn = true; look.Set(true);
              yield return Stand(wall.transform.position - t * 2.2f, wall.transform.position - t * 9f, 6f); yield return Frames(20);
              L($"bounces dimmed behind the wall: {(fsb ? fsb.BouncesHidden : -1)}"); look.Set(false); look.BounceOn = false; look.Set(true); }
            // C: the flashlight on the wall's dark far side, level and 25 down
            look.Flashlight = true; var c3 = o.Valley.Camera;
            yield return Stand(wall.transform.position - t * 10f, wall.transform.position, 0f); yield return Frames(20);
            foreach (float pitch in new[] { 0f, 25f }) { c3.Pitch = pitch; yield return Frames(30); var fl = look.FlashLight; L($"flashlight pitch {pitch}: intensity {fl.intensity:0.0} inner {fl.innerSpotAngle:0} of {fl.spotAngle:0}"); Shot($"flash_{(pitch == 0f ? "level" : "25down")}"); }
            look.Flashlight = false; c3.Pitch = 8f;
            // C2: open ground, looking level away from camp and wall: the tip down x the lamp strength
            { look.Flashlight = true; var away = camp - t * 14f - side * 10f; yield return Stand(away, away - side * 20f, 0f);
              float d0 = look.settings.flashDown, i0 = look.settings.flashIntensity;
              foreach (var (dn, inten) in new[] { (3f, 40f), (8f, 40f), (8f, 70f), (12f, 70f) })
              { look.settings.flashDown = dn; look.settings.flashIntensity = inten; c3.Pitch = 0f; yield return Frames(20); Shot($"open_down{dn:0}_i{inten:0}"); }
              look.settings.flashDown = d0; look.settings.flashIntensity = i0; look.Flashlight = false; c3.Pitch = 8f; }
            // D: in the lighthouse beam, at the lamp
            var h = look.HouseLight; var baseP = h.transform.position; baseP.y = o.Valley.Ground.SurfaceHeight(baseP.x, baseP.z);
            var toCamp = Flat(camp - baseP).normalized; var beamDir = Quaternion.Euler(0f, 60f, 0f) * toCamp;
            look.HouseYaw = Mathf.Atan2(beamDir.x, beamDir.z) * Mathf.Rad2Deg; yield return Frames(10);
            float hit = look.settings.lighthouseHitM, H = h.transform.position.y - baseP.y, dIn = Mathf.Clamp(hit * (1f - 1.9f / Mathf.Max(0.1f, H)), 5f, hit);
            var inBeam = baseP + beamDir * dIn;
            yield return Stand(inBeam, baseP, 4f); var cl = o.Valley.Camera.Cam.transform; var toLamp = h.transform.position - cl.position;
            o.Valley.Camera.Pitch = -Mathf.Atan2(toLamp.y, Flat(toLamp).magnitude) * Mathf.Rad2Deg; yield return Frames(20);
            var vp = o.Valley.Camera.Cam.WorldToViewportPoint(h.transform.position); L($"lighthouse lamp on screen at ({vp.x:0.00}, {vp.y:0.00}), {vp.z:0.0} m away");
            L($"glare in the beam: {look.GlareK:0.00}"); Shot("house_at_lamp");
            look.HouseYaw += 90f; yield return Frames(10); L($"glare from the side: {look.GlareK:0.00}"); Shot("house_side");
            look.HouseYaw = float.NaN;
        }
    }
}
