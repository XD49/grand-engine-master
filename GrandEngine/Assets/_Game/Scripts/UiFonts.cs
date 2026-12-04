using UnityEngine;

namespace GrandEngine
{
    // HUD fonts (director yes 2026-12-02; SIL OFL 1.1, licence log fonts/Fonts - licence log.md). Resources/Fonts, OFL.txt beside each.
    // Barlow Condensed = text and numbers (Regular 400, SemiBold 600, Bold 700); Big Shoulders Display Black (a static 900 instance)
    // = L0 moment words. In use so far: the hotbar (slot counts, key numbers). The HUD-wide swap is a separate job (spec section 0).
    public static class UiFonts
    {
        static Font reg, semi, bold, black; static bool tried;
        public static Font Regular { get { Load(); return reg; } }
        public static Font SemiBold { get { Load(); return semi; } }
        public static Font Bold { get { Load(); return bold; } }
        public static Font Black { get { Load(); return black; } }
        static void Load()
        {
            if (tried) return; tried = true;
            reg = Resources.Load<Font>("Fonts/BarlowCondensed/BarlowCondensed-Regular");
            semi = Resources.Load<Font>("Fonts/BarlowCondensed/BarlowCondensed-SemiBold");
            bold = Resources.Load<Font>("Fonts/BarlowCondensed/BarlowCondensed-Bold");
            black = Resources.Load<Font>("Fonts/BigShouldersDisplay/BigShouldersDisplay-Black");
            if (!bold) LayoutModels.Placeholder("HUD font Barlow Condensed (the default font)");
        }
    }
}
