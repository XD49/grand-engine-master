using UnityEngine;

namespace GrandEngine
{
    // UI-TRIM-1 (Lead 12-09, director: "the HUD clean, only the necessary things"). Behind ring1_hud_lean (ships 0; 0 = the HUD as it was).
    //   Rule for every screen: 3-4 things, icons over text, no sentences. This class holds the knob, the short prompt words and
    //   the plain code-drawn icons (flake, cross, sack, clip, scrap): ART PLACEHOLDERS, Art replaces them later.
    public static class HudLean
    {
        static readonly KnobF kOn = new KnobF("ring1_hud_lean", 0f);
        public static bool On => kOn.V > 0.5f;
        // a fight = the gun is out or a ring 1 raider is alive
        public static bool Fighting => Fight.On || Ring1Enemy.Alive > 0;

        // ---- prompts (item 6, 10): key cap + at most two words
        public const string NotNow = "Not now";
        public const string NoCoal = "No coal";

        // the repair cost the prompt band draws after "E: Repair" (set by Ring1Hold.Hint under lean)
        public static int RepairScrap, RepairScrapHave, RepairBars, RepairBarsHave; static float repairAt = -9f;
        public static void SetRepair(int scrap, int scrapHave, int bars, int barsHave) { RepairScrap = scrap; RepairScrapHave = scrapHave; RepairBars = bars; RepairBarsHave = barsHave; repairAt = Time.unscaledTime; }
        public static bool RepairFresh => Time.unscaledTime - repairAt < 0.5f;

        static readonly char[] WordEnd = { ' ', '(', '.', ',' };
        static readonly string[] Cuts = { " (", ". ", "   " };
        static readonly string[] FightHidden = { ": Break", ": Open", ": Take", ": Repair", ": Rebuild", ": Store", ": Pick", ": Collect", ": Mine" };

        // the short form of a prompt: "Hold E: break the snag" -> "E: Break". Pure (tests).
        public static string Prompt(string t)
        {
            if (string.IsNullOrEmpty(t)) return t;
            if (t.StartsWith("Not while")) return NotNow;
            if (t.StartsWith("Out. It needs coal")) return NoCoal;
            if (t.StartsWith("Ruined ")) return "E: Repair";
            if (t.StartsWith("Chest:")) return "Click: Open";
            int colon = t.IndexOf(':');
            if (colon > 0)
            {
                string cap = t.Substring(0, colon);
                if (cap.StartsWith("Hold ")) cap = cap.Substring(5);
                if (cap == "right mouse") cap = "Right mouse"; // START-1b: "Hold right mouse: mine iron" -> "Right mouse: Mine" (was compared after "Hold " was gone: never cut)
                bool key = cap.Length <= 5 && cap.ToUpper() == cap;
                if (key || cap == "Click" || cap == "Right mouse")
                {
                    string body = t.Substring(colon + 1).TrimStart();
                    int sp = body.IndexOfAny(WordEnd);
                    string w = sp > 0 ? body.Substring(0, sp) : body;
                    if (w.Length == 0) return cap;
                    return cap + ": " + char.ToUpper(w[0]) + w.Substring(1);
                }
            }
            // no key: cut the sentence at the first bracket, full stop or wide gap
            int cut = t.Length;
            foreach (var m in Cuts) { int i = t.IndexOf(m); if (i > 0 && i < cut) cut = i; }
            return t.Substring(0, cut).TrimEnd('.', ' ');
        }

        // item 10: these prompts are gone while a fight is on
        public static bool HiddenInFight(string shortPrompt)
        {
            if (string.IsNullOrEmpty(shortPrompt)) return false;
            foreach (var v in FightHidden) if (shortPrompt.EndsWith(v)) return true;
            return false;
        }

        // item 7: the sleep lines, no "The world is kept."
        public static string SleepLine(WeatherSleep.Woke why) => why == WeatherSleep.Woke.Dawn ? "Dawn."
            : why == WeatherSleep.Woke.Raid || why == WeatherSleep.Woke.Warning ? "Something woke you."
            : why == WeatherSleep.Woke.FireOut ? "The fire is out." : "Slept.";

        // ---- the code-drawn icons (ART PLACEHOLDERS: flake, cross, sack, clip, scrap)
        static void Fill(Rect r, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = o; }
        static void Shadow(System.Action<Rect, Color> draw, Rect r, Color c) { draw(new Rect(r.x + 1, r.y + 1, r.width, r.height), new Color(0f, 0f, 0f, 0.6f * c.a)); draw(r, c); }

        // a snow flake: a plus, short cross ticks at the four ends, four diagonal dots
        public static void Flake(Rect r, Color c) => Shadow(FlakeRaw, r, c);
        static void FlakeRaw(Rect r, Color c)
        {
            float t = Mathf.Max(2f, r.width * 0.14f), cx = r.center.x, cy = r.center.y, h = r.width * 0.5f;
            Fill(new Rect(cx - t / 2, r.y, t, r.height), c); Fill(new Rect(r.x, cy - t / 2, r.width, t), c);
            float k = r.width * 0.3f;
            Fill(new Rect(cx - k / 2, r.y + t, k, t * 0.8f), c); Fill(new Rect(cx - k / 2, r.yMax - 1.8f * t, k, t * 0.8f), c);
            Fill(new Rect(r.x + t, cy - k / 2, t * 0.8f, k), c); Fill(new Rect(r.xMax - 1.8f * t, cy - k / 2, t * 0.8f, k), c);
            float d = h * 0.62f, ds = t * 1.1f;
            Fill(new Rect(cx - d - ds / 2, cy - d - ds / 2, ds, ds), c); Fill(new Rect(cx + d - ds / 2, cy - d - ds / 2, ds, ds), c);
            Fill(new Rect(cx - d - ds / 2, cy + d - ds / 2, ds, ds), c); Fill(new Rect(cx + d - ds / 2, cy + d - ds / 2, ds, ds), c);
        }

        // a plain health cross
        public static void Cross(Rect r, Color c) => Shadow(CrossRaw, r, c);
        static void CrossRaw(Rect r, Color c)
        {
            float t = r.width * 0.36f;
            Fill(new Rect(r.center.x - t / 2, r.y, t, r.height), c); Fill(new Rect(r.x, r.center.y - t / 2, r.width, t), c);
        }

        // a sack: a wide body, a narrow tied neck, a little knot
        public static void SackIcon(Rect r, Color c) => Shadow(SackRaw, r, c);
        static void SackRaw(Rect r, Color c)
        {
            float w = r.width, h = r.height;
            Fill(new Rect(r.x + w * 0.38f, r.y, w * 0.24f, h * 0.12f), c);            // knot
            Fill(new Rect(r.x + w * 0.3f, r.y + h * 0.12f, w * 0.4f, h * 0.16f), c);  // neck
            Fill(new Rect(r.x + w * 0.12f, r.y + h * 0.28f, w * 0.76f, h * 0.1f), c);  // shoulders
            Fill(new Rect(r.x, r.y + h * 0.38f, w, h * 0.52f), c);                     // body
            Fill(new Rect(r.x + w * 0.1f, r.y + h * 0.9f, w * 0.8f, h * 0.1f), c);     // round bottom
        }

        // an ammo clip: a tall box, a notch line, three rounds on top
        public static void ClipIcon(Rect r, Color c) => Shadow(ClipRaw, r, c);
        static void ClipRaw(Rect r, Color c)
        {
            float w = r.width, h = r.height;
            for (int i = 0; i < 3; i++) Fill(new Rect(r.x + w * (0.2f + i * 0.22f), r.y, w * 0.16f, h * 0.22f), c);
            Fill(new Rect(r.x + w * 0.1f, r.y + h * 0.26f, w * 0.8f, h * 0.74f), c);
            Fill(new Rect(r.x + w * 0.2f, r.y + h * 0.5f, w * 0.6f, Mathf.Max(1f, h * 0.06f)), new Color(0f, 0f, 0f, 0.5f * c.a));
        }

        // scrap: two crooked rusty plates
        public static readonly Color Rust = new Color(0.72f, 0.42f, 0.26f);
        public static void ScrapIcon(Rect r, Color c) => Shadow(ScrapRaw, r, c);
        static void ScrapRaw(Rect r, Color c)
        {
            float w = r.width, h = r.height;
            Fill(new Rect(r.x, r.y + h * 0.45f, w * 0.7f, h * 0.4f), c);
            Fill(new Rect(r.x + w * 0.3f, r.y + h * 0.15f, w * 0.7f, h * 0.38f), c * 1.2f);
        }

        // an iron bar: a flat ingot
        public static void BarIcon(Rect r, Color c) => Shadow(BarRaw, r, c);
        static void BarRaw(Rect r, Color c)
        {
            float w = r.width, h = r.height;
            Fill(new Rect(r.x + w * 0.15f, r.y + h * 0.3f, w * 0.7f, h * 0.15f), c * 1.25f);
            Fill(new Rect(r.x, r.y + h * 0.45f, w, h * 0.3f), c);
        }
    }
}
