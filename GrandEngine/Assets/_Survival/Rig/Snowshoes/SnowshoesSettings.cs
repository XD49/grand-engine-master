namespace GE.Survival.Rig
{
    /// <summary>The snowshoes' numbers: every one a stand-in for the director to judge, and a row shoes.* in numbers.csv (RigSheetRows)</summary>
    public sealed class SnowshoesSettings
    {
        /// <summary>The one set the game uses: the sheet writes into it</summary>
        public static readonly SnowshoesSettings Live = new SnowshoesSettings();
        // what a pair costs at the bench
        public float costStick = 4f, costCloth = 2f;
        // his weight over the shoes' area. Real: boots about 15 to 25 kPa (through the loose snow), snowshoes about 4 (part way). MoveSettings.bearing turns it into how deep he sinks
        public float kPa = 4f;
        // the trail he packs is this many times as wide as in boots
        public float trackX = 1.3f;
        // the shoe itself, m; and how much of the foot's own tilt it follows (it hangs from the toes: the tail drags)
        public float longM = 0.62f, wideM = 0.22f, pitchShare = 0.35f;
    }
}
