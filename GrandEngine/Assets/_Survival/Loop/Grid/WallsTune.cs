using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.Grid
{
    // WALLS-CW-2: the walls' live numbers in the one world. A small "Walls" button at the top right, under "Watcher": Esc (or Tab, the
    // pack) frees the mouse, click it; no key. What he sets is kept for the next Play (PlayerPrefs). A gate, or batch mode, neither
    // reads nor writes it.
    public sealed class WallsTune : MonoBehaviour
    {
        public const string HisKey = "GE.WallsTune.1"; public static string GateKey; // a gate that tests the keeping uses a key of its own, never his
        static string Key => GateKey ?? HisKey;
        [System.Serializable] public class Kept { public bool wallStarts, closedShelters; public float joinM, landSpreadM, legM, buryM, stairLegM, stairDropM = 0.25f, stepCapM = 0.3f; }
        public bool Open; GridBuild g; Kept own; string last; GUIStyle st;
        public static bool Mine => GateKey == null && (Application.isBatchMode || GridWorld.ForceOn);
        static Rect Button => new Rect(Screen.width - 112f, 74f, 100f, 26f);

        void Start()
        {
            g = GetComponent<GridBuild>(); own = Take(); last = JsonUtility.ToJson(own);
            if (!Mine && PlayerPrefs.HasKey(Key)) { var k = JsonUtility.FromJson<Kept>(PlayerPrefs.GetString(Key)); if (k != null) Put(k); last = JsonUtility.ToJson(Take()); }
        }
        public Kept Take() => new Kept { wallStarts = g.wallStarts, closedShelters = g.closedShelters, joinM = g.joinM, landSpreadM = g.landSpreadM, legM = g.legM, buryM = g.buryM, stairLegM = g.stairLegM, stairDropM = g.stairDropM, stepCapM = g.stepCapM };
        public void Put(Kept k) { g.wallStarts = k.wallStarts; g.closedShelters = k.closedShelters; g.joinM = k.joinM; g.landSpreadM = k.landSpreadM; g.legM = k.legM; g.buryM = k.buryM; g.stairLegM = k.stairLegM; g.stairDropM = k.stairDropM; g.stepCapM = k.stepCapM; }
        void Update()
        {
            var ms = Mouse.current;
            if (ms != null && ms.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) { var m = ms.position.ReadValue(); if (Button.Contains(new Vector2(m.x, Screen.height - m.y))) Open = !Open; }
            var now = JsonUtility.ToJson(Take()); if (now == last) return; last = now; if (!Mine) { PlayerPrefs.SetString(Key, now); PlayerPrefs.Save(); }
        }
        void LateUpdate() { if (Open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }
        float Row(ref float y, string name, float v, float min, float max)
        {
            GUI.Label(new Rect(20f, y, 260f, 24f), name, st); float nv = Mathf.Round(GUI.HorizontalSlider(new Rect(285f, y + 8f, 150f, 20f), v, min, max) * 100f) / 100f;
            GUI.Label(new Rect(445f, y, 50f, 24f), nv.ToString("0.00"), st); y += 26f; return Mathf.Approximately(nv, Mathf.Round(v * 100f) / 100f) ? v : nv;
        }
        void OnGUI()
        {
            if (!g) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            GUI.Box(Button, GUIContent.none); GUI.Label(new Rect(Button.x + 24f, Button.y + 2f, 80f, 24f), Open ? "Walls  x" : "Walls", st); // the click is read in Update
            if (!Open) return;
            var box = new Rect(10f, 172f, 495f, 306f); GUI.Box(box, GUIContent.none); GUI.Box(box, GUIContent.none); float y = 180f;
            GUI.Label(new Rect(20f, y, 460f, 24f), "the walls    kept for the next Play", st); y += 28f;
            g.wallStarts = GUI.Toggle(new Rect(20f, y, 460f, 24f), g.wallStarts, g.wallStarts ? "  the first wall starts the grid (no stone slab)" : "  a stone slab first (3 stones)"); y += 28f;
            g.closedShelters = GUI.Toggle(new Rect(20f, y, 460f, 24f), g.closedShelters, g.closedShelters ? "  a closed box always shelters him and his fire: ON" : "  a closed box always shelters him and his fire: off"); y += 28f;
            g.joinM = Row(ref y, "a wall joins a grid this near, m", g.joinM, 1f, 20f);
            g.landSpreadM = Row(ref y, "steepest cell, m of height", g.landSpreadM, 0.1f, 1.5f);
            g.legM = Row(ref y, "level tops: longest foot, m", g.legM, 0f, 2f);
            g.buryM = Row(ref y, "level tops: snow up the foot, m", g.buryM, 0f, 1f);
            g.stepCapM = Row(ref y, "biggest step in walls and floors, m (0 off)", g.stepCapM, 0f, 1f);
            g.stairLegM = Row(ref y, "a stair's bottom over the snow, m", g.stairLegM, 0f, 0.3f);
            g.stairDropM = Row(ref y, "a stair's top under the floor at most, m", g.stairDropM, 0f, 0.6f);
            if (GUI.Button(new Rect(20f, y, 160f, 24f), "back to defaults")) Put(own);
        }
    }
}
