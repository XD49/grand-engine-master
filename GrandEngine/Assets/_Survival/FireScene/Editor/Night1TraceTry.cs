using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT1-FIX-2 (5) try: walk 8 m on fresh snow: the prints are joined by a shallow drag trace (pieces pressed, its depth
    // between two prints against the loose snow there).
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Fire2PlayGate.RunNight1TraceAndQuit -logFile Logs/trace.log
    public static partial class Fire2PlayGate
    {
        public static void RunNight1TraceAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-14_fix2/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); System.IO.Directory.CreateDirectory(Frames);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(NightTrace()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator NightTrace()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            var cb = r.GetComponent<ColdBody>(); cb.Hold = true;
            var cm = Object.FindAnyObjectByType<ColdMannequin>(); var sp = O.Move ? O.Move.Prints : null; if (!cm || !sp) { Log("STUCK no ColdMannequin or prints"); yield break; }
            yield return Ticks(10);
            var a = Body.position; var dir = (a - ns.Camp); dir.y = 0f; dir.Normalize(); var b = a + dir * 8f;
            int p0 = cm.Prints, t0n = cm.TracePresses;
            yield return Walk(b, 0.3f); yield return Ticks(15);
            float most = 0f, loose = 0f; for (int k = 1; k < 40; k++)
            {
                var m = Vector3.Lerp(a + dir, b - dir, k / 40f); float top = sp.UntouchedTop(m.x, m.z), drawn = sp.TopHeight(m.x, m.z);
                if (top - drawn > most) { most = top - drawn; loose = top - sp.Data.SurfaceHeight(m.x, m.z); }
            }
            Log($"fix5: walked {Vector3.Distance(a, Body.position):0.0} m: prints {cm.Prints - p0}, trace pieces {cm.TracePresses - t0n}; deepest cut on the line {most * 100f:0.0} cm in {loose * 100f:0} cm loose");
            Check("the walk leaves a joined trace", cm.TracePresses - t0n > 10);
        }
    }
}
