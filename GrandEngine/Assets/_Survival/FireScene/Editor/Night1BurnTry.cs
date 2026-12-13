using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT1-FIX-2 (4) try: walk into the camp fire and stand 2 s: health falls about fireBurnHpPerS x 2; out of it, it stops.
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Fire2PlayGate.RunNight1BurnAndQuit -logFile Logs/burn.log
    public static partial class Fire2PlayGate
    {
        public static void RunNight1BurnAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-14_fix2/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); System.IO.Directory.CreateDirectory(Frames);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(NightBurn()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator NightBurn()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            var cb = r.GetComponent<ColdBody>(); var nh = r.GetComponent<NightHealth>(); cb.Hold = false; cb.Health = 100f;
            yield return Ticks(10);
            Check("the health bar is on", nh != null && ns.settings.healthBar);
            yield return Walk(ns.Camp, 0.15f); cb.Warmth = 100f; float h0 = cb.Health; bool inF = nh.InFire;
            yield return Ticks(60); float h1 = cb.Health;
            Log($"fix4: in the fire {inF}/{nh.InFire}, health {h0:0.0} -> {h1:0.0} in 2 s (rate {ns.settings.fireBurnHpPerS}/s), fire {ns.CampKw():0.0} kW");
            Check("standing in the fire burns", nh.InFire && h0 - h1 > 10f);
            yield return Walk(ns.Camp + (ns.StartAt - ns.Camp).normalized * 2.5f, 0.3f); float h2 = cb.Health; yield return Ticks(30);
            Log($"fix4: out of it: in the fire {nh.InFire}, health {h2:0.0} -> {cb.Health:0.0} in 1 s");
            Check("out of the fire it stops", !nh.InFire && cb.Health >= h2 - 0.5f);
            Shot("fix4_health_bar", "the health bar after 2 s in the fire");
            // bug 1: stand in the fire to 0: a death, then the wake at the start place
            int d0 = cb.Deaths; yield return Walk(ns.Camp, 0.15f);
            float end = Time.realtimeSinceStartup + 40f; while (cb.Deaths == d0 && Time.realtimeSinceStartup < end) { cb.Warmth = 100f; yield return Ticks(1); }
            yield return Ticks(60);
            Log($"bug1: deaths {cb.Deaths - d0}, said \"{r.LastSay}\", woke {Vector2.Distance(Xz(Body.position), Xz(ns.StartAt)):0.00} m from the start place, health {cb.Health:0}");
            Check("health 0 in the fire is a death, and you wake at the start", cb.Deaths > d0 && Vector2.Distance(Xz(Body.position), Xz(ns.StartAt)) < 0.6f && cb.Health > 99f);
            cb.Hold = true;
        }
    }
}
