using GE.Survival.FireScene;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.Loop.Grid
{
    /// <summary>BUILD-1 (home's yes of 30 Dec): with grid.frame ON the builder is also in the seeded world (Survival_Loop), where no scene file
    /// holds it. With the switch OFF nothing is added and the scene is today's. The pads that have the builder in their scene file are left alone.</summary>
    public sealed class GridBuildHome : MonoBehaviour
    {
        public const string Scene = "Survival_Loop";
        /// <summary>what the last look did, for the checks: "", "off", "added", "was there"</summary>
        public static string Last { get; private set; } = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Hook() { Last = ""; SceneManager.sceneLoaded -= OnScene; SceneManager.sceneLoaded += OnScene; }

        static void OnScene(Scene sc, LoadSceneMode mode)
        {
            if (sc.name != Scene) return;
            var go = new GameObject("GridBuildHome") { hideFlags = HideFlags.HideAndDontSave };
            SceneManager.MoveGameObjectToScene(go, sc); go.AddComponent<GridBuildHome>();
        }

        /// <summary>the one decision: off, nothing; on, the builder beside the world's fire rig unless one is there</summary>
        public static string Look(WoodFireRig rig)
        {
            if (!GridBuild.FrameOn) return Last = "off";
            if (FindAnyObjectByType<GridBuild>()) return Last = "was there";
            var g = rig.gameObject.AddComponent<GridBuild>(); g.startSticks = Mathf.RoundToInt(HammerSettings.Live.startSticks); g.looseSticks = Mathf.RoundToInt(HammerSettings.Live.looseSticks); g.startStones = Mathf.RoundToInt(HammerSettings.Live.startStones); g.looseStones = Mathf.RoundToInt(HammerSettings.Live.looseStones); g.startMags = Mathf.RoundToInt(HammerSettings.Live.startMags); g.startShells = Mathf.RoundToInt(HammerSettings.Live.startShells); g.startRifleMags = Mathf.RoundToInt(HammerSettings.Live.startRifleMags); /* PLAY-FIX-6: no stones in his pack, none beside him, no start ammunition */ // PLAY-FIX-4 (the director 12-31: no sticks in his pack, no neat stack by the wreck): the playground's gift, by the sheet here; the pads keep their own numbers
            Debug.Log("GRID the builder is in the seeded world (grid.frame is on)"); return Last = "added";
        }

        float t0 = -1f;
        void Update()
        {
            if (t0 < 0f) t0 = Time.realtimeSinceStartup;
            var rig = FindAnyObjectByType<WoodFireRig>();
            if (!rig || !rig.Ready) { if (Time.realtimeSinceStartup - t0 > 120f) Destroy(gameObject); return; }
            Look(rig);
            Destroy(gameObject);
        }
    }
}
