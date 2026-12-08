using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R8: the key part (mechanics sheet section 11; walkthrough 27). Behind ring1_on.
    //   The FIELD tab has a Heater III recipe (recipes.csv heater_iii, sheet section 2: "needs a ring 2 key part"). One of its
    //   inputs is OreType.KeyPart: a dark part with no name ("???"). Nothing in the slice gives it: no recipe makes it, no ore
    //   field, pile or drill holds it, so the recipe can never be made here.
    //   Trigger (the simplest): the player clicks the Heater III tile to make it (the Craft command) while carrying everything
    //   else it needs. The sim then marks the slice as reached, and the view shows a plain end card. Enter keeps playing.
    public static class Ring1End
    {
        public static bool Reached;   // the sim's flag (once per world)
        public static bool CardOpen;  // the view's card is up
        // job 2d (Lead call: the end came at 14 min): the try also needs a drill line. DrillOre counts every ore a drill mined in
        // ring 1 (BurnerDrill); under ring1_end_drill_ore the try is refused with the count, so it cannot come before the line has run
        public static int DrillOre;
        public static int DrillNeed => Knobs.GetI("ring1_end_drill_ore", 400);
        public static void Reset() { Reached = false; CardOpen = false; DrillOre = 0; }
        // the refusal while the drills have not done their share yet (null = no drill gate in the way)
        public static string Short(Craft.Recipe r) => Ring1.On && NeedsKey(r) && DrillOre < DrillNeed ? $"Drills: {DrillOre} / {DrillNeed}" : null;

        public static bool NeedsKey(Craft.Recipe r) => r != null && r.ins != null && System.Array.IndexOf(r.ins, OreType.KeyPart) >= 0;

        // the Craft command calls this first: true = the player tried the key recipe with everything else in hand
        public static bool Try(Craft.Recipe r, Engineer en)
        {
            if (!Ring1.On || !en || !NeedsKey(r) || Short(r) != null) return false;
            foreach (var t in r.ins)
            {
                if (t == OreType.KeyPart) continue;
                int need = 0; foreach (var u in r.ins) if (u == t) need++;
                if (en.CountOf(t) < need) return false;
            }
            if (!Reached) { Reached = true; CardOpen = true; Telemetry.Log("ring1_slice_end", "recipe", r.id); }
            return true;
        }
    }

    // the end card: a grey box, a few words, Enter to keep playing
    public class Ring1EndCard : MonoBehaviour
    {
        public static Ring1EndCard Make(Transform parent)
        {
            var g = new GameObject("Ring1EndCard"); g.transform.SetParent(parent, false);
            return g.AddComponent<Ring1EndCard>();
        }
        void Update() { if (Ring1End.CardOpen && In.Down(K.Confirm)) Ring1End.CardOpen = false; }
        void OnGUI()
        {
            if (!Ring1End.CardOpen) return;
            GUI.depth = -100;
            float s = Screen.height / 720f, w = 620 * s, h = 230 * s;
            var r = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            var old = GUI.color; GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = new Color(0.22f, 0.22f, 0.24f, 0.97f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = old;
            var big = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(26 * s), alignment = TextAnchor.MiddleCenter, wordWrap = true, fontStyle = FontStyle.Bold };
            var small = new GUIStyle(big) { fontSize = Mathf.RoundToInt(16 * s), fontStyle = FontStyle.Normal };
            big.normal.textColor = new Color(0.9f, 0.88f, 0.82f); small.normal.textColor = new Color(0.75f, 0.74f, 0.7f);
            GUI.Label(new Rect(r.x, r.y + 20 * s, w, 50 * s), "END OF THE FIRST RING", big);
            GUI.Label(new Rect(r.x + 30 * s, r.y + 75 * s, w - 60 * s, 90 * s), "The heater needs a part you have never seen.\nIt is not in this ground. It is somewhere further out, in the cold.", small);
            GUI.Label(new Rect(r.x, r.yMax - 45 * s, w, 30 * s), "ENTER  keep going", small);
        }
    }
}
