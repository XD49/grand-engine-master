using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrandEngine
{
    // Test maps plan phase 1 (studio-board/test-maps-plan.html): F1 opens the "Test maps" menu in the normal build.
    // Game = the normal map (Bootstrap.Build), Gym = the bench stations (GymScene). Playground and Zoo come later.
    // Both maps are built in code into the same Graybox scene, like Shift.Restart does, so no scene file is needed.
    public enum TestMap { Game, Gym, FightGym }

    public class TestMapsMenu : MonoBehaviour
    {
        public static TestMapsMenu I;
        public static TestMap Current = TestMap.Game;
        public static bool Open;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (I || SceneManager.GetActiveScene().name != "Graybox") return;
            var go = new GameObject("TestMapsMenu");
            DontDestroyOnLoad(go); // survives the map swaps (they destroy the scene's root objects)
            I = go.AddComponent<TestMapsMenu>();
            Current = TestMap.Game;
        }

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f1Key.wasPressedThisFrame) Open = !Open;
            if (Open && kb != null && kb.escapeKey.wasPressedThisFrame) Open = false;
        }

        public static void Load(TestMap map)
        {
            Open = false;
            Telemetry.Log("test_map", "map", map.ToString());
            Current = map;
            if (map == TestMap.Game) { Cmds.Restart(); return; } // the normal restart path: clear, then Bootstrap.Build
            EngineTree.GiveCores();
            Time.timeScale = 1;
            GameState.Reset();
            Grid.Clear();
            Deposit.All.Clear();
            In.FakeClear();
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects()) Destroy(go);
            if (map == TestMap.FightGym) FightGym.Build(); else GymScene.Build();
        }

        void OnGUI()
        {
            if (!Open) return;
            GUI.depth = -100;
            float s = Mathf.Max(1f, Screen.height / 1080f), w = 340 * s, h = 298 * s;
            var r = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h);
            GUI.Box(r, ""); GUI.Box(r, "");
            var title = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            var btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(18 * s) };
            var note = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(13 * s), alignment = TextAnchor.MiddleCenter, wordWrap = true };
            GUI.Label(new Rect(r.x, r.y + 10 * s, w, 34 * s), "Test maps", title);
            float y = r.y + 54 * s, bx = r.x + 30 * s, bw = w - 60 * s, bh = 40 * s;
            if (GUI.Button(new Rect(bx, y, bw, bh), (Current == TestMap.Game ? "> " : "") + "Game  (the normal map)", btn)) Load(TestMap.Game);
            y += bh + 8 * s;
            if (GUI.Button(new Rect(bx, y, bw, bh), (Current == TestMap.Gym ? "> " : "") + "Gym  (G1 Rev Bench)", btn)) Load(TestMap.Gym);
            y += bh + 8 * s;
            if (GUI.Button(new Rect(bx, y, bw, bh), (Current == TestMap.FightGym ? "> " : "") + "Fight Gym  (raiders + swarm)", btn)) Load(TestMap.FightGym);
            y += bh + 8 * s;
            if (GUI.Button(new Rect(bx, y, bw / 2f - 4 * s, bh), "Stage 2  (Lab + factory)", btn)) { DevStage.Pending = 2; Load(TestMap.Game); } // PF-7 item 8
            GUI.enabled = false;
            GUI.Button(new Rect(bx + bw / 2f + 4 * s, y, bw / 2f - 4 * s, bh), "Zoo", btn);
            GUI.enabled = true;
            y += bh + 10 * s;
            GUI.Label(new Rect(r.x + 10 * s, y, w - 20 * s, 44 * s), "Zoo comes later.\nF1 or Esc closes this menu.", note);
        }
    }
}
