using System.Collections;
using GE.Survival.Fire;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT1-FIX-2 (3) try: take a stick, walk 10 m away, die (health 0): you wake at the start place, warmth and health full;
    // the stick lies where you fell; the clock ran on; the camp fire is as it was (it still burns).
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Fire2PlayGate.RunNight1DieAndQuit -logFile Logs/die.log
    public static partial class Fire2PlayGate
    {
        public static void RunNight1DieAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-14_fix2/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); System.IO.Directory.CreateDirectory(Frames);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(NightDie()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator NightDie()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            var cb = r.GetComponent<ColdBody>(); cb.Hold = true;
            yield return Ticks(10);
            WoodPiece stick = null; float bd = 1e9f;
            foreach (var p in r.W.Pieces) if (p.Kind == "stick" && !p.AnyHot && !p.Held) { float d = Vector3.Distance(p.Mid, Body.position); if (d < bd) { bd = d; stick = p; } }
            if (stick == null) { Log("STUCK no cold stick"); yield break; }
            yield return Walk(stick.Mid + (Body.position - stick.Mid).normalized * 0.9f, 0.3f); yield return AimAt(stick.Mid, 0.8f); yield return Tap(Key.F); yield return Ticks(10);
            Check("a stick in the hands", r.Hands.Contains(stick));
            var away = Body.position + (Body.position - ns.Camp).normalized * 10f; yield return Walk(away, 0.5f);
            var fell = Body.position; float kw0 = ns.CampKw(); string clock0 = O.Clock.Face; int wood0 = r.W.Pieces.Count;
            cb.Hold = false; cb.Health = 0f; cb.Warmth = 0f;
            float end = Time.realtimeSinceStartup + 30f; int d0 = cb.Deaths; while (cb.Deaths == d0 && Time.realtimeSinceStartup < end) yield return Ticks(1);
            yield return Ticks(90); cb.Hold = true;
            Log($"fix3: died {Vector3.Distance(fell, ns.Camp):0.0} m from the camp at {clock0} (fire {kw0:0.0} kW, wood {wood0}); woke at {O.Clock.Face} {Vector2.Distance(Xz(Body.position), Xz(ns.StartAt)):0.00} m from the start place, warmth {cb.Warmth:0}, health {cb.Health:0}; the stick {Vector2.Distance(Xz(stick.Mid), Xz(fell)):0.0} m from where you fell, held {stick.Held}; fire {ns.CampKw():0.0} kW, wood {r.W.Pieces.Count}");
            Check("woke at the start place", Vector2.Distance(Xz(Body.position), Xz(ns.StartAt)) < 0.6f);
            Check("warmth and health full", cb.Warmth > 99f && cb.Health > 99f);
            Check("the stick lies where you fell", !stick.Held && !r.Hands.Contains(stick) && Vector2.Distance(Xz(stick.Mid), Xz(fell)) < 1.5f);
            Check("the clock ran on (not reset)", O.Clock.Face != "08:48");
            // the dead-fire branch: the camp put out (every hot piece there cold), die again: the starter fire is laid at the same place
            foreach (var p in r.W.Pieces) if (!p.Held && Vector2.Distance(Xz(p.Mid), Xz(ns.Camp)) < 1.6f) for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; if (g.S == SegState.Burning || g.S == SegState.Ember) { g.S = SegState.Cold; g.Heat = 0f; g.Kw = 0f; p.S[i] = g; } }
            yield return Ticks(30); float kwDead = ns.CampKw();
            cb.Hold = false; cb.Health = 0f; cb.Warmth = 0f; end = Time.realtimeSinceStartup + 30f; d0 = cb.Deaths; while (cb.Deaths == d0 && Time.realtimeSinceStartup < end) yield return Ticks(1);
            yield return Ticks(30); cb.Hold = true;
            bool emberAt = false; foreach (var p in r.W.Pieces) if (!p.Held && p.AnyHot && Vector2.Distance(Xz(p.Mid), Xz(ns.Camp)) < 0.8f) emberAt = true;
            Log($"fix3 dead fire: camp {kwDead:0.00} kW after putting it out; woke: camp {ns.CampKw():0.00} kW, a hot piece at the camp {emberAt}, {Vector2.Distance(Xz(Body.position), Xz(ns.StartAt)):0.00} m from the start place");
            Check("a dead camp gets the starter fire laid again at the same place", kwDead <= 0.05f && emberAt);
        }
    }
}
