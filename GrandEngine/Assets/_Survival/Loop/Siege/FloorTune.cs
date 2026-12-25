using GE.Survival.Loop.Grid;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.Loop.Siege
{
    // STAIR-1: and the stair's (its step height, its sticks).
    // FLOOR-1b (Lead 12-20): the floor's sliders, shown beside the siege sliders while Alt+T is open (SwarmPlay.Tune). A panel of
    // its own, so Coder 4's SwarmPlay is not touched. It comes up by itself in any scene with a build grid and the swarm's sliders.
    public sealed class FloorTune : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (!FindAnyObjectByType<FloorTune>()) { var g = new GameObject("FloorTune (FLOOR-1b)"); DontDestroyOnLoad(g); g.AddComponent<FloorTune>(); } }

        GridBuild grid; SwarmPlay play; float findT; int tries = 3; GUIStyle st;
        void OnEnable() => UnityEngine.SceneManagement.SceneManager.sceneLoaded += Again;
        void OnDisable() => UnityEngine.SceneManagement.SceneManager.sceneLoaded -= Again;
        void Again(UnityEngine.SceneManagement.Scene s, UnityEngine.SceneManagement.LoadSceneMode m) => tries = 3;
        void Update()
        {
            // SNOW-EDGE-2: a search for something that is not there walks through every object of the scene, and a scene without the swarm's sliders was
            // searched once a second for ever. SwarmPlay is saved in its scene, never made in play: a few tries after a scene comes up, then no more
            if (grid && play || Time.unscaledTime < findT || !play && tries <= 0) return;
            findT = Time.unscaledTime + 1f; if (!play) { tries--; play = FindAnyObjectByType<SwarmPlay>(); } if (play && !grid) grid = FindAnyObjectByType<GridBuild>();
        }
        void OnGUI()
        {
            if (!grid || !play || !play.Tune) return;
            if (st == null) { st = new GUIStyle(GUI.skin.label) { fontSize = 14 }; st.normal.textColor = Color.white; }
            float w = 400f, x = Screen.width - 430f - 12f - w - 28f, y = 60f;
            GUI.Box(new Rect(x - 8f, y - 8f, w + 16f, 226f), GUIContent.none); GUI.Box(new Rect(x - 8f, y - 8f, w + 16f, 226f), GUIContent.none);
            GUI.Label(new Rect(x, y, w, 24f), $"the floor   standing {Standing()}   fallen {grid.FloorsFallen}", st); y += 30f;
            int n0 = grid.floorReachN; grid.floorReachN = Mathf.RoundToInt(Row(ref y, x, "reach from a wall top, units", grid.floorReachN, 0f, 6f, "0"));
            if (grid.floorReachN != n0) foreach (var s in grid.Slabs) grid.Support(s, s.At); // a shorter reach: what is out of it now crumbles
            grid.floorCreakS = Mathf.Round(Row(ref y, x, "creak before a fall, s", grid.floorCreakS, 0f, 3f, "0.00") * 20f) / 20f;
            grid.floorStepS = Mathf.Round(Row(ref y, x, "next unit falls after, s", grid.floorStepS, 0f, 2f, "0.00") * 20f) / 20f;
            grid.floorSticks = Mathf.RoundToInt(Row(ref y, x, "sticks a floor unit", grid.floorSticks, 0f, 10f, "0"));
            // STAIR-1: the step's rise (1 m over a whole number of steps: 0.25 = 4, 0.33 = 3, 0.5 = 2); the stairs standing take it now
            float st0 = grid.stairStepM, n = Mathf.Round(1f / Mathf.Max(0.1f, Row(ref y, x, "stair step height, m", grid.stairStepM, 0.1f, 0.5f, "0.00")));
            grid.stairStepM = 1f / Mathf.Max(1f, n); if (!Mathf.Approximately(st0, grid.stairStepM)) grid.Restep();
            grid.stairSticks = Mathf.RoundToInt(Row(ref y, x, "sticks a stair", grid.stairSticks, 0f, 10f, "0"));
        }
        int Standing() { int n = 0; foreach (var s in grid.Slabs) foreach (var f in s.Floors) if (f && f.Standing) n++; return n; }
        float Row(ref float y, float x, string name, float v, float min, float max, string fmt)
        {
            GUI.Label(new Rect(x, y, 175f, 24f), name, st); float nv = GUI.HorizontalSlider(new Rect(x + 180f, y + 8f, 160f, 20f), v, min, max);
            GUI.Label(new Rect(x + 350f, y, 50f, 24f), nv.ToString(fmt), st); y += 30f; return nv;
        }
    }
}
