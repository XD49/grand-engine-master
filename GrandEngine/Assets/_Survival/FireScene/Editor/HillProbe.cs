using System.Collections;
using System.Collections.Generic;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // CUT-1b hill probe (read only): Survival_Fire2 in Play, the ground slope and snow depth at each standing tree and along the
    // straight walk from the camp start to it (the steepest 2 m stretch); the director's "pole hill". Logs HILL lines.
    public static class HillProbe
    {
        static IEnumerator job; static double t0;
        [MenuItem("Survival/CUT-1 hill probe")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("HILL: stop Play first"); return; }
            EditorSceneManager.OpenScene("Assets/_Survival/Scenes/Survival_Fire2.unity");
            job = Probe(); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 300) { End("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { if (!job.MoveNext()) End("done"); } catch (System.Exception e) { Debug.LogException(e); End("exception"); }
        }
        static void End(string why) { EditorApplication.update -= Step; Debug.Log("HILL done (" + why + ")"); EditorApplication.isPlaying = false; if (Application.isBatchMode) EditorApplication.delayCall += () => EditorApplication.Exit(0); }
        static IEnumerator Probe()
        {
            int f = Time.frameCount + 30; while (Time.frameCount < f) yield return null;
            var o = Object.FindAnyObjectByType<OneRig>(); var axe = Object.FindAnyObjectByType<WoodAxe>(); var g = o.Valley.Ground; var snow = o.Snow ? o.Snow.Field : null;
            float H(Vector3 p) => g.GroundHeight(p.x, p.z);
            float Snow(Vector3 p) => snow != null ? snow.DepthAt(p.x, p.z) : g.SnowDepth(p.x, p.z);
            float SlopeAt(Vector3 p) { float e = 1f, dx = (H(p + Vector3.right * e) - H(p - Vector3.right * e)) / (2f * e), dz = (H(p + Vector3.forward * e) - H(p - Vector3.forward * e)) / (2f * e); return Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz)) * Mathf.Rad2Deg; }
            var start = o.Valley.Player.transform.position;
            Debug.Log($"HILL start {start.x:0.0},{start.z:0.0}: ground slope {SlopeAt(start):0.0} deg, snow {Snow(start) * 100f:0} cm");
            var rows = new List<string>(); float worst = 0f, sumPole = 0f; int nPole = 0;
            foreach (var t in axe.Trees)
            {
                var d = t.At - start; d.y = 0f; float len = d.magnitude, steep = 0f, climb = H(t.At) - H(start);
                for (float s = 0f; s + 2f <= len; s += 0.5f) { var a = start + d.normalized * s; var b = start + d.normalized * (s + 2f); float ang = Mathf.Atan(Mathf.Abs(H(b) - H(a)) / 2f) * Mathf.Rad2Deg; steep = Mathf.Max(steep, ang); }
                float sl = SlopeAt(t.At); worst = Mathf.Max(worst, steep); if (t.Name == "pole") { sumPole += sl; nPole++; }
                rows.Add($"HILL {t.Name} {t.ButtCm:0} cm at {len:0.0} m: ground {sl:0.0} deg, snow {Snow(t.At) * 100f:0} cm, climb {climb:+0.0;-0.0} m, steepest 2 m of the walk {steep:0.0} deg");
            }
            foreach (var r in rows) Debug.Log(r);
            Debug.Log($"HILL poles: mean ground {(nPole > 0 ? sumPole / nPole : 0f):0.0} deg; steepest 2 m on any walk to a tree {worst:0.0} deg");
        }
    }
}
