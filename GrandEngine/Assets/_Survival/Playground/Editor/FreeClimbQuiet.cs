using GE.Survival.AnimMix;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    // B16: the walker's own gate (PlaygroundClimb.Gate) moves him from test to test without letting go of a free-climb hold,
    // and its slope lines measure the old crawl. FC_QUIET=1 runs it with the free climb switched off for that run only.
    [InitializeOnLoad]
    static class FreeClimbQuiet
    {
        static FreeClimbQuiet()
        {
            string how = System.Environment.GetEnvironmentVariable("FC_QUIET");
            if (how == "1") EditorApplication.update += Step;
            if (how == "release") EditorApplication.update += Watch;
        }
        // FC_QUIET=release: the free climb stays ON, and a hold is let go when that gate moves him to its next test
        static void Watch()
        {
            if (!EditorApplication.isPlaying) return;
            foreach (var f in Object.FindObjectsByType<FreeClimber>(FindObjectsSortMode.None))
            {
                if (f.GetComponent<FreeClimbGateRelease>()) continue;
                f.gameObject.AddComponent<FreeClimbGateRelease>().Of = f;
                Debug.Log("FC_QUIET=release: a hold is let go when the gate moves him");
            }
        }
        static void Step()
        {
            if (!EditorApplication.isPlaying) return;
            foreach (var f in Object.FindObjectsByType<FreeClimber>(FindObjectsSortMode.None))
            {
                if (!f.enabled) continue;
                if (f.S) f.S.slope = false;
                f.Gear = false;
                f.enabled = false;
                Debug.Log("FC_QUIET: the free climb is switched off for this run");
            }
        }
    }
    [DefaultExecutionOrder(-10000)]
    sealed class FreeClimbGateRelease : MonoBehaviour
    {
        public FreeClimber Of;
        public static int Count;
        Vector3 was;
        bool has;
        void Update() { Check(); }
        void LateUpdate() { Check(); }
        void Check()
        {
            var w = Of && Of.Climber ? Of.Climber.Player : null;
            if (!w) return;
            Vector3 p = w.transform.position;
            if (has && (p - was).magnitude > 3f && Of.OnWall)
            {
                float yaw = w.transform.eulerAngles.y;
                Of.LetGo("moved by the gate");
                w.Teleport(p, yaw);
                Count++;
                Debug.Log($"FC_QUIET=release: let go of a hold, the gate moved him {(p - was).magnitude:0.0} m ({Count})");
            }
            was = w.transform.position;
            has = true;
        }
    }
}
