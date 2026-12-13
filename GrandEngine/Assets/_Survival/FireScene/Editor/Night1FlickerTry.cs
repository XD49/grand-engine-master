using System.Collections;
using GE.Survival.Fire;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT1-FIX-2 bug 2 probe: an armful of sticks, then Q one at a time; each frame around a Q the camera's offset from the
    // body and what its casts hit, so a jump is named.
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Fire2PlayGate.RunNight1FlickerAndQuit -logFile Logs/flick.log
    public static partial class Fire2PlayGate
    {
        public static void RunNight1FlickerAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-14_fix2/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); System.IO.Directory.CreateDirectory(Frames);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(NightFlicker()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator NightFlicker()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            var cb = r.GetComponent<ColdBody>(); cb.Hold = true; var cam = O.Valley.Camera;
            yield return Ticks(10);
            var got = new System.Collections.Generic.HashSet<WoodPiece>();
            for (int n = 0; n < 6; n++)
            {
                WoodPiece stick = null; float bd = 1e9f;
                foreach (var p in r.W.Pieces) if ((p.Kind == "stick" || p.Kind == "twig") && !p.AnyHot && !p.Held && !got.Contains(p)) { float d = Vector3.Distance(p.Mid, Body.position); if (d < bd) { bd = d; stick = p; } }
                if (stick == null) break; got.Add(stick);
                yield return Walk(stick.Mid + (Body.position - stick.Mid).normalized * 0.9f, 0.3f); yield return AimAt(stick.Mid, 0.8f); yield return Tap(Key.F); yield return Ticks(10);
            }
            Log($"flicker: hands {r.Hands.Count}");
            var away = (Body.position - ns.Camp); away.y = 0f; away.Normalize();
            int jumps = 0; float worst = 0f; string worstBy = "-";
            for (int q = 0; q < 6 && r.Hands.Count > 0; q++)
            {
                var side = Vector3.Cross(Vector3.up, away); yield return AimAt(q % 2 == 0 ? Body.position + away * 1.6f + Vector3.down * 0.3f : Body.position + away * 1.2f + side * 0.6f + Vector3.up * 0.4f, 0.6f); yield return Ticks(5);
                Vector3 last = cam.transform.position - Body.position; var lastRot = cam.transform.rotation; float lastFov = cam.Cam.fieldOfView;
                var live = r.Live; Vector3 lastP = live != null ? live.Mid : Vector3.zero; int h0 = r.Hands.Count;
                for (int f = -3; f < 25; f++)
                {
                    if (f == 0) keys.Add(Key.Q); if (f == 2) keys.Remove(Key.Q);
                    cam.LastHit = null; yield return Ticks(1);
                    var off = cam.transform.position - Body.position; float jump = (off - last).magnitude; last = off;
                    string by = cam.LastHit ? cam.LastHit.name + (cam.LastHit.attachedRigidbody ? " (body)" : "") : "-";
                    if (jump > 0.05f) { jumps++; Log($"flicker: Q{q} frame {f}: camera moved {jump * 100f:0} cm against the body; cast hit {by}; hands {r.Hands.Count}"); }
                    float turn = Quaternion.Angle(lastRot, cam.transform.rotation); lastRot = cam.transform.rotation; float fov = cam.Cam.fieldOfView - lastFov; lastFov = cam.Cam.fieldOfView;
                    float pj = live != null ? (live.Mid - lastP).magnitude : 0f; if (live != null) lastP = live.Mid;
                    if (turn > 0.3f || Mathf.Abs(fov) > 0.05f || pj > 0.15f) Log($"flicker: Q{q} frame {f}: camera turned {turn:0.00} deg, fov {fov:+0.00;-0.00}, the set-down piece moved {pj * 100f:0} cm, pitch {cam.Pitch:0.0}, hands {r.Hands.Count}");
                    if (jump > worst) { worst = jump; worstBy = by; }
                }
            }
            Log($"flicker: hands at the end {r.Hands.Count}");
            // the director's case: walk in, stop, Q fast with a full armful, pieces landing at the feet; world space
            got.Clear();
            for (int n = 0; n < 6; n++)
            {
                WoodPiece stick = null; float bd = 1e9f;
                foreach (var p in r.W.Pieces) if ((p.Kind == "stick" || p.Kind == "twig") && !p.AnyHot && !p.Held && !got.Contains(p)) { float d = Vector3.Distance(p.Mid, Body.position); if (d < bd) { bd = d; stick = p; } }
                if (stick == null) break; got.Add(stick);
                yield return Walk(stick.Mid + (Body.position - stick.Mid).normalized * 0.9f, 0.3f); yield return AimAt(stick.Mid, 0.8f); yield return Tap(Key.F); yield return Ticks(6);
            }
            var startW = Body.position + away * 5f; yield return Walk(startW, 0.4f); yield return Ticks(5);
            Log($"flicker W: hands {r.Hands.Count}, walking in");
            int wj = 0; float wworst = 0f; string wby = "-"; Vector3 lc = cam.transform.position, lb = Body.position, ldc = Vector3.zero, ldb = Vector3.zero;
            var goal = ns.Camp + away * 1.6f; bool walking = true; int qf = 0, qs = 0;
            cam.Pitch = 50f; yield return Ticks(3); lc = cam.transform.position; lb = Body.position;
            keys.Add(Key.W);
            for (int f = 0; f < 200; f++)
            {
                if (walking) { var to = goal - Body.position; to.y = 0f; cam.Yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; if (to.magnitude < 0.6f || f >= 120) { Log($"flicker W: stop at frame {f}, {to.magnitude:0.0} m from the goal"); keys.Remove(Key.W); walking = false; qf = f; } }
                else
                {
                    int k = f - qf;
                    if (k % 4 == 0 && qs < 8) keys.Add(Key.Q); if (k % 4 == 2 && keys.Remove(Key.Q)) qs++;
                    if (k > 60) break;
                }
                cam.LastHit = null; yield return Ticks(1);
                var dc = cam.transform.position - lc; var db = Body.position - lb; lc = cam.transform.position; lb = Body.position;
                float jerk = (dc - ldc).magnitude, bj = (db - ldb).magnitude; ldc = dc; ldb = db;
                string by = cam.LastHit ? cam.LastHit.name : "-";
                if (f > 2 && (jerk > 0.04f || bj > 0.04f)) { wj++; Log($"flicker W: frame {f} ({(walking ? "walking" : $"stopped +{f - qf}")}): camera step {dc.magnitude * 100f:0} cm (change {jerk * 100f:0} cm), body step {db.magnitude * 100f:0} cm (change {bj * 100f:0} cm); cast hit {by}; hands {r.Hands.Count}"); }
                if (f > 2 && jerk > wworst) { wworst = jerk; wby = by; }
            }
            keys.Remove(Key.W); keys.Remove(Key.Q);
            Log($"flicker W: {wj} frames with a jolt over 4 cm, worst camera change {wworst * 100f:0} cm (cast hit {wby}); set down {qs}, hands {r.Hands.Count}");
            Check("walk in, stop, fast Q: no camera jolt", wj == 0);
            Log($"flicker: {jumps} jumps over 5 cm, worst {worst * 100f:0} cm (cast hit {worstBy})");
            Check("no camera jump around Q", jumps == 0);
        }
    }
}
