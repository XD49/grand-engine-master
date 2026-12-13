using System.Collections;
using GE.Survival.Fire;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT1-FIX-2 (2) try: F on the burning torch at the camp does not take it; a cold stick taken and then set burning in the
    // hand is let go at once.
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Fire2PlayGate.RunNight1HotAndQuit -logFile Logs/hot.log
    public static partial class Fire2PlayGate
    {
        public static void RunNight1HotAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-14_fix2/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); System.IO.Directory.CreateDirectory(Frames);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(NightHot()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator NightHot()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            var cb = r.GetComponent<ColdBody>(); if (cb) cb.Hold = true;
            yield return Ticks(10);
            var torch = ns.Torch; Log($"fix2: the torch burning {torch != null && torch.AnyHot}");
            if (torch != null)
            {
                var end = Vector3.Distance(Body.position, torch.A) < Vector3.Distance(Body.position, torch.B) ? torch.A : torch.B;
                yield return Walk(end + (Body.position - end).normalized * 0.9f, 0.3f); yield return AimAt(end, 0.8f); yield return Tap(Key.F); yield return Ticks(10);
                Check("F on the burning torch does not take it", !r.Hands.Contains(torch) && r.Dragged != torch && !torch.Held);
            }
            WoodPiece stick = null; float bd = 1e9f;
            foreach (var p in r.W.Pieces) if (p.Kind == "stick" && !p.AnyHot && !p.Held) { float d = Vector3.Distance(p.Mid, Body.position); if (d < bd) { bd = d; stick = p; } }
            if (stick == null) { Log("STUCK no cold stick"); yield break; }
            yield return Walk(stick.Mid + (Body.position - stick.Mid).normalized * 0.9f, 0.3f); yield return AimAt(stick.Mid, 0.8f); yield return Tap(Key.F); yield return Ticks(10);
            Check("a cold stick is taken", r.Hands.Contains(stick));
            var lr = r.W.Light(stick, stick.Mid, false); Log($"fix2: a match / flame on the stick in the hand: {lr}, hot {stick.AnyHot}");
            Check("a piece in the hands cannot be lit", !stick.AnyHot && r.Hands.Contains(stick));
            yield return Walk(ns.Camp + (Body.position - ns.Camp).normalized * 0.7f, 0.2f); yield return AimAt(ns.Camp, 0.8f); yield return Ticks(150);
            Log($"fix2: 5 s held at the fire's edge: hot {stick.AnyHot}, in the hands {r.Hands.Contains(stick)}");
            Check("held at the fire it does not catch", !stick.AnyHot && r.Hands.Contains(stick));
        }
    }
}
