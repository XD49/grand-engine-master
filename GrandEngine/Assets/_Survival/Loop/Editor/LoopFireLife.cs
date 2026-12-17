using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // Lead 12-17: how long the camp fire of Survival_Loop lasts unfed, and with what laid on it. Nobody touches it; every 15 s
    // the camp's kW and the wood within 1.6 m (kinds, kg, burning, ash) are logged till the run's own "fire dead" test is true.
    // Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FireLife (batch is fine: no input)
    public static partial class LoopTools
    {
        public static void FireLife()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            var st = System.Type.GetType(SceneTools);
            st.GetMethod("Make", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            var path = (string)(st.GetField("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) ?? st.GetProperty("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null));
            EditorSceneManager.OpenScene(path);
            jobs.Clear(); jobs.Push(FireLifeRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static string CampWood()
        {
            var c = N.Camp; var near = W.W.Pieces.Where(p => Flat(p.Mid - c).magnitude < 1.6f && !p.Held && !p.Carried).ToList();
            return $"{near.Count} pieces {near.Sum(p => p.Kg):0.0} kg ({near.Count(p => p.AnyHot)} burning, {near.Count(p => p.AllAsh)} ash): " +
                string.Join(", ", near.GroupBy(p => p.Kind).Select(g => $"{g.Count()} {g.Key} {g.Sum(p => p.Kg):0.0} kg {g.Min(p => p.Cm):0}-{g.Max(p => p.Cm):0} cm"));
        }
        static IEnumerator FireLifeRun()
        {
            float t = Time.time; while ((W == null || !W.Ready || N == null || L == null) && Time.time - t < 120f) yield return null;
            yield return Seconds(1f);
            float start = Time.time; Debug.Log($"LOOPC FIRE start: {N.CampKw():0.0} kW; laid: {CampWood()}");
            float peak = 0f, next = 0f;
            while (!L.CampDead() && Time.time - start < 3000f)
            {
                Warm(); peak = Mathf.Max(peak, N.CampKw());
                if (Time.time - start >= next) { next += 15f; Debug.Log($"LOOPC FIRE {Time.time - start:0} s: {N.CampKw():0.0} kW; {CampWood()}"); }
                yield return null;
            }
            float life = Time.time - start;
            Debug.Log($"LOOPC FIRE {(L.CampDead() ? "dead" : "still alive")} after {life:0} s ({life / 60f:0.0} min) unfed, peak {peak:0.0} kW; left: {CampWood()}");
            Check(true, $"the camp fire unfed: {life:0} s");
            Done();
        }
    }
}
