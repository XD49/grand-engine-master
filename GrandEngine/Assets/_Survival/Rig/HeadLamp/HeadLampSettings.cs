namespace GE.Survival.Rig
{
    /// <summary>HEADLAMP-1: the head light's numbers. Every one is a stand-in for the director to judge, and a row lamp.* in numbers.csv (RigSheetRows).</summary>
    public sealed class HeadLampSettings
    {
        /// <summary>The one set the game uses: the sheet writes into it</summary>
        public static readonly HeadLampSettings Live = new HeadLampSettings();
        // charge it uses in a minute of light (a power cell holds cell.power_cell_charge: 30 = three of the game's 10 min nights); the last share of the cell flickers
        public float drainPerMin = 1f, flickerShare = 0.1f, flickerHz = 7f, flickerLow = 0.15f;
        // power cells he is given with the switch on, until the item exists
        public float debugCells = 2f;
        // the wide soft pool he walks by
        public float poolM = 15f, poolDeg = 120f, poolLight = 16f, poolDownDeg = 28f, poolAheadM = 0.3f;
        // the bright centre; nearLight: the most light the nearest thing in it gets (light / distance squared), so near snow never burns white
        public float centreM = 30f, centreDeg = 36f, centreLight = 900f, nearLight = 0.6f, nearFromM = 2f, shadow = 1f, shadowNearM = 0.5f;
        // where it points: viewShare 0 = only the head's own way, 1 = only the crosshair's; the head turns this far from the body; eased over these seconds
        public float viewShare = 0.7f, yawDeg = 60f, upDeg = 60f, downDeg = 50f, bobS = 0.3f, turnS = 0.06f;
        // on the head: the strap's middle over the head bone's joint
        public float strapUpM = 0.13f;
        public float red = 1f, green = 0.95f, blue = 0.86f;
        // the signal: how far off a lit lamp can be seen (nothing reads it yet)
        public float seenFromM = 40f;
    }
}
