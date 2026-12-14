using System.Collections;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // HANDS-2 try (Lead 12-13): Survival_Night1 from its start; fell the snag nearest the camp, F on the near end of its pole: it
    // must be dragged (longer than ArmfulSettings.dragFromLenM), not carried. Walk 8 m with it, turn 90 deg and walk 5 m: log the
    // pull, the walk's share and speed, how far the far end trails, and the groove under it. Two stills: walking away (from behind)
    // and after the turn (the pole across the view).
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Fire2PlayGate.RunNight1DragAndQuit -logFile Logs/drag.log
    public static partial class Fire2PlayGate
    {
        public static void RunNight1DragAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-13_hands2/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            System.IO.Directory.CreateDirectory(Frames);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Fire2Gate 1280x720");
            jobs.Clear(); jobs.Push(NightDrag()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator NightDrag()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; var axe = r.GetComponent<WoodAxe>(); SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            if (!grab) { grab = r.gameObject.AddComponent<WoodGateGrabber>(); grab.OnEnd = EndOfFrame; }
            var cb = r.GetComponent<ColdBody>(); if (cb) cb.Hold = true;
            yield return Ticks(10);
            WoodAxe.Standing snag = null; float sd = 1e9f;
            foreach (var t in ns.Snags) { if (t == null || !axe.Trees.Contains(t)) continue; float d = Vector2.Distance(Xz(t.At), Xz(ns.Camp)); if (d < sd) { sd = d; snag = t; } }
            if (snag == null) { Log("STUCK no snag standing"); yield break; }
            yield return Walk(snag.At + (Body.position - snag.At).normalized * 1.1f, 0.3f);
            int felled0 = axe.Felled; axe.GateTree = snag;
            yield return ChopUntil(axe, () => axe.Felled > felled0, () => snag.At + Vector3.up * 0.4f, 40, n => { });
            axe.GateTree = null; yield return Ticks(30);
            var pole = axe.LastStem; Check("the snag fell", pole != null); if (pole == null) yield break;
            float kg = ArmfulSettings.KgOf(pole);
            Log($"hands-2: the pole {pole.Len:0.0} m, {kg:0.0} kg (drag from {ArmfulSettings.Live.dragFromLenM:0.0} m or {r.handsMaxKg:0} kg): drag only {r.DragOnly(pole)}");
            Check("the pole is drag only", r.DragOnly(pole));
            var near = Vector3.Distance(Body.position, pole.A) <= Vector3.Distance(Body.position, pole.B) ? pole.A : pole.B; var tip = near == pole.A ? pole.B : pole.A;
            var away = Xz3(near - tip).normalized; if (away.sqrMagnitude < 0.01f) away = Vector3.forward;
            yield return Walk(near + away * 0.9f, 0.3f); yield return AimAt(near + away * 0.15f, 0.8f); yield return Tap(Key.F); yield return Ticks(10);
            Check("F on the pole's end: dragged, not carried", r.Dragged == pole && !r.Hands.Contains(pole));
            if (r.Dragged != pole) { Log($"took: dragged {(r.Dragged != null ? r.Dragged.Kind : "none")}, hands {r.Hands.Count}"); yield break; }
            var w = O.Valley.Player; var g0 = O.Move && O.Move.Prints ? O.Move.Prints : O.HostObject.GetComponent<GE.Survival.Core.SnowPrints>(); var s0 = Time.time;
            var p0 = Body.position; var to = p0 + away * 8f; float pullSum = 0f, shareSum = 0f, spSum = 0f; int n = 0;
            for (int k = 0; k < 600 && Vector2.Distance(Xz(Body.position), Xz(to)) > 0.4f; k++)
            {
                AimStep(to + Vector3.up * 1.2f, 3f); keys.Add(Key.W); yield return Ticks(1);
                if (k > 20) { pullSum += r.DragPullNow; shareSum += r.DragShareNow; spSum += w.Speed; n++; }
                if (k == 90) yield return Shot("h2_drag_behind", "dragging the pole, from behind");
            }
            keys.Remove(Key.W);
            float walked = Vector2.Distance(Xz(Body.position), Xz(p0)), secs = Time.time - s0;
            Log($"hands-2 straight: {walked:0.0} m in {secs:0.0} s; pull {pullSum / Mathf.Max(1, n):0} N, walk share x{shareSum / Mathf.Max(1, n):0.00}, speed {spSum / Mathf.Max(1, n):0.00} m/s (loose snow under the far end {O.Valley.Ground.LooseDepth((r.Dragged ?? pole).A.x, (r.Dragged ?? pole).A.z):0.00} m)");
            Check("dragging slows the walk", n > 0 && shareSum / n < 0.99f);
            var side = Vector3.Cross(Vector3.up, away).normalized; var p1 = Body.position; var to2 = p1 + side * 5f; float trailMax = 0f;
            for (int k = 0; k < 400 && Vector2.Distance(Xz(Body.position), Xz(to2)) > 0.4f; k++)
            {
                AimStep(to2 + Vector3.up * 1.2f, 3f); keys.Add(Key.W); yield return Ticks(1);
                var far = r.Dragged == pole ? (Vector3.Distance(pole.A, Body.position) > Vector3.Distance(pole.B, Body.position) ? pole.A : pole.B) : Body.position;
                float behind = -Vector3.Dot(Xz3(far - Body.position), side); trailMax = Mathf.Max(trailMax, behind);
                if (k == 60) yield return Shot("h2_drag_turn", "turning 90 deg: the pole swings round behind");
            }
            keys.Remove(Key.W); yield return Ticks(10);
            float farAway = r.Dragged == pole ? Mathf.Max(Vector3.Distance(pole.A, Body.position), Vector3.Distance(pole.B, Body.position)) : 0f;
            var farNow = Vector3.Distance(pole.A, Body.position) > Vector3.Distance(pole.B, Body.position) ? pole.A : pole.B;
            var nearNow = farNow == pole.A ? pole.B : pole.A; var inward = nearNow - farNow; inward.y = 0f; inward.Normalize();
            float groove = -1f;
            if (g0) for (float u = 0.05f; u <= 0.6f; u += 0.05f) { var q = farNow + inward * u; groove = Mathf.Max(groove, g0.PressDepth(q.x, q.z)); }
            Log($"hands-2 turn: 5 m at 90 deg; the far end {farAway:0.0} m off, trailing up to {trailMax:0.0} m behind the new way; the groove under the far end {groove * 100f:0.0} cm");
            Check("after the turn the pole trails behind", trailMax > 1f);
            Log($"hands-2 groove: calls {R.GrooveCalls}, presses {R.GroovePresses}, deepest asked {R.GrooveDeepest * 100f:0.0} cm, last {R.GrooveWhy}; last press {Vector3.Distance(R.GrooveAt, farNow):0.0} m from the far end, read there {(g0 ? g0.PressDepth(R.GrooveAt.x, R.GrooveAt.z) * 100f : -1f):0.0} cm");
            Check("the far end leaves a groove (under it now, or along its track where the snow was loose)", groove > 0.005f || (g0 && R.GroovePresses > 0 && g0.PressDepth(R.GrooveAt.x, R.GrooveAt.z) > 0.005f));
            yield return Tap(Key.F); yield return Ticks(10); Check("F lets it go", r.Dragged == null);
        }
        static Vector3 Xz3(Vector3 v) { v.y = 0f; return v; }
    }
}
