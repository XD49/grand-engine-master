using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using GE.Survival.FireScene;
using GE.Survival.One;

namespace GE.Survival.CrashWatch
{
    // ONE-WORLD-1 (Lead 12-25): a restart in the sleeper world is the same world (same seed) exactly as at the first wake-up:
    // the scene is loaded again. Alt+R does it (One/OneRig asks RestartHook first; every other world keeps its own start-over).
    // A scene load alone is not a fresh Play: the code's statics are cleared and its rigs are put on by Unity's start-up
    // methods (RuntimeInitializeOnLoadMethod), which run once a Play. So the restart runs them again, in Unity's order:
    //   the old scene out -> every SubsystemRegistration method (the statics) -> every BeforeSceneLoad method -> the scene in
    //   -> every AfterSceneLoad method (the rigs that are added to the scene's objects).
    // Only methods of GE.Survival types are run; each already guards against running twice.
    public sealed class CrashWatchRestart : MonoBehaviour
    {
        public static int Count { get; private set; }           // restarts done in this Play
        public static float LastTookS { get; private set; } = -1f; // real seconds from the key to the new scene in
        public static string LastWhy { get; private set; } = "";
        public static bool Busy => driver;
        static CrashWatchRestart driver; static List<MethodInfo> resets, before, after; string why;

        // not SubsystemRegistration: a restart runs those, and the count must live through it
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)] static void NewPlay() { CrashWatchRig.ForgetLays(); Count = 0; LastTookS = -1f; LastWhy = ""; driver = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Hook() { OneRig.RestartHook = FromKey; }
        static bool FromKey() => Go("Alt+R");

        /// <summary>Loads the sleeper world again. False: this is not the sleeper world, nothing is done</summary>
        public static bool Go(string why)
        {
            if (driver) return true;
            if (!CrashWatchRig.PlayOn || !CrashWatchRig.I) return false;
            var go = new GameObject("CrashWatch restart"); DontDestroyOnLoad(go); driver = go.AddComponent<CrashWatchRestart>(); driver.why = why; driver.StartCoroutine(driver.Run());
            return true;
        }

        IEnumerator Run()
        {
            float t0 = Time.realtimeSinceStartup; Time.timeScale = 1f; CrashWatchDeath.Clear();
            var old = SceneManager.GetActiveScene(); string path = old.path; int index = old.buildIndex;
            Debug.Log($"CW restart {Count + 1}: {why}; the scene '{old.name}' is loaded again (the same seed, a fresh start)");
            yield return null; // this frame ends with the old world whole
            var gap = SceneManager.CreateScene("restart " + (Count + 1)); SceneManager.SetActiveScene(gap);
            var op = SceneManager.UnloadSceneAsync(old); while (op != null && !op.isDone) yield return null;
            Fill(); foreach (var m in resets) Call(m); foreach (var m in before) Call(m);
            bool loaded = false; UnityEngine.Events.UnityAction<Scene, LoadSceneMode> on = null;
            on = (s, m) => { if (s.path != path) return; SceneManager.sceneLoaded -= on; foreach (var a in after) Call(a); loaded = true; };
            SceneManager.sceneLoaded += on;
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(index, LoadSceneMode.Single);
#endif
            while (!loaded) yield return null;
            Count++; LastTookS = Time.realtimeSinceStartup - t0; LastWhy = why;
            Debug.Log($"CW restart {Count}: the scene is in again after {LastTookS:0.0} s ({resets.Count} static clears, {before.Count} + {after.Count} start-up methods run again)");
            driver = null; Destroy(gameObject);
        }

        static void Call(MethodInfo m) { try { m.Invoke(null, null); } catch (System.Exception e) { Debug.LogError($"CW restart: {m.DeclaringType.FullName}.{m.Name} threw: {(e.InnerException ?? e)}"); } }

        static void Fill()
        {
            if (resets != null) return; resets = new List<MethodInfo>(); before = new List<MethodInfo>(); after = new List<MethodInfo>();
            const BindingFlags all = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!asm.GetName().Name.StartsWith("GE.Survival")) continue;
                System.Type[] types; try { types = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types; }
                foreach (var t in types)
                {
                    if (t == null || t == typeof(CrashWatchRestart) || t.Namespace == null || !t.Namespace.StartsWith("GE.Survival") || t.Namespace.Contains("EditorTools")) continue;
                    foreach (var m in t.GetMethods(all))
                    {
                        if (m.GetParameters().Length != 0 || m.IsGenericMethod) continue;
                        var a = m.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>(); if (a == null) continue;
                        if (a.loadType == RuntimeInitializeLoadType.SubsystemRegistration) resets.Add(m);
                        else if (a.loadType == RuntimeInitializeLoadType.BeforeSceneLoad) before.Add(m);
                        else if (a.loadType == RuntimeInitializeLoadType.AfterSceneLoad) after.Add(m);
                    }
                }
            }
        }

        GUIStyle st;
        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            GUI.color = Color.black; GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
            st ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(18, Screen.height / 36) };
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "Starting again ...", st);
        }
    }

    // His death in the sleeper world (Lead 12-25): the world stops as he falls, one plain line names the key, and that key
    // starts the world again. The old wake-up by the fire (FireScene/ColdBody, 2.5 s after the fall) never comes here.
    public sealed class CrashWatchDeath : MonoBehaviour
    {
        public static bool Stopped { get; private set; }   // he lies dead and the world stands still
        public static string Line { get; private set; } = "";
        public const float AutoAfterS = 3f;                 // real seconds the line stands before the restart comes by itself (the Lead 12-25: death restarts by itself, no key)
        public static bool AutoRestart = true; float stoppedReal;
        public const float StopAfterS = 2.2f;               // game seconds of the fall he sees (the old wake-up came at 2.5)
        ColdBody cb; float diedAt = -1f, nextFind; GUIStyle st;
        public static void Clear() { Stopped = false; Line = ""; }
        void OnDestroy() { if (Stopped && !CrashWatchRestart.Busy) { Time.timeScale = 1f; Clear(); } }

        void Update()
        {
            if (!CrashWatchRig.PlayOn || CrashWatchRestart.Busy) return;
            if (!cb) { if (Time.unscaledTime < nextFind) return; nextFind = Time.unscaledTime + 0.5f; cb = FindAnyObjectByType<ColdBody>(); if (!cb) return; }
            if (diedAt < 0f) { if (cb.Dying) diedAt = Time.time; return; }
            if (!Stopped && Time.time - diedAt >= StopAfterS)
            {
                Stopped = true; string cause = string.IsNullOrEmpty(cb.Cause) ? "" : $" ({cb.Cause})";
                Line = AutoRestart ? $"You died{cause}." : $"You died{cause}. Press Alt+R to start again."; stoppedReal = Time.unscaledTime;
                Debug.Log($"CW death: the world stands still; the line reads: {Line}");
            }
            if (!Stopped) return;
            Time.timeScale = 0f; // every frame: nothing else may let the world run on under a dead man
            var kb = Keyboard.current;
            if (kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed) && kb.rKey.wasPressedThisFrame) CrashWatchRestart.Go("Alt+R after his death");
            else if (AutoRestart && Time.unscaledTime - stoppedReal >= AutoAfterS) CrashWatchRestart.Go($"by itself, {Time.unscaledTime - stoppedReal:0.0} real seconds after the line came");
        }

        void OnGUI()
        {
            if (!Stopped || Event.current.type != EventType.Repaint) return;
            GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
            st ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(20, Screen.height / 30), wordWrap = true };
            GUI.Label(new Rect(Screen.width * 0.1f, 0, Screen.width * 0.8f, Screen.height), Line, st);
        }
    }
}
