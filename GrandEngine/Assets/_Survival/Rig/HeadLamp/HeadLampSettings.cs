namespace GE.Survival.Rig
{
    /// <summary>HEADLAMP-1: the head light's numbers. Every one is a stand-in for the director to judge, and a row lamp.* in numbers.csv (RigSheetRows).</summary>
    public sealed class HeadLampSettings
    {
        /// <summary>The one set the game uses: the sheet writes into it</summary>
        public static readonly HeadLampSettings Live = new HeadLampSettings();
        // charge it uses in a second of light: a power cell of 100 then gives 30 min, three of the game's nights; the last share of the cell flickers
        public float drainPerS = 0.05556f, flickerShare = 0.1f, flickerHz = 7f, flickerLow = 0.15f;
        // for a test world without a bench: above 0 he wears the lamp from the start and has this many cells
        public float debugCells = 0f;
        // what one costs at the bench (CraftSlice.HeadLight); it is made empty
        public float costLens = 1f, costWire = 2f, costCloth = 2f;
        // the forward cone he walks by, brightest a few steps ahead (HEADLAMP-2; before: a pool of 174 deg all round him)
        public float poolM = 20f, poolDeg = 76f, poolLight = 18f, poolDownDeg = 8f, poolAheadM = 1f, poolSoft = 0.05f, poolNearLight = 0.45f;
        // the same pool on a wall right before him (he climbs): this far back into his head, this even, this bright at most
        public float wallDeg = 174f, wallBackM = 0.15f, wallSoft = 0.7f, wallLight = 3f;
        // on a wall and looking down: a narrower cone down the wall to his footholds, this bright at most
        public float footDeg = 90f, footLight = 3f, footAheadM = 0.4f, footOffM = 0.15f;
        // the weak wide spill (the Lead 12-30): the snow at his feet and the wall round his hands, dimly; its back edge hangs straight down, so nothing behind his heels
        public float spillM = 3.5f, spillDeg = 120f, spillLight = 0.22f, spillWallLight = 0.6f, spillSoft = 0.4f;
        // it starts this share of the lamp's height lower and this far ahead, under his hands and his gun, so it never lights them; this much of it is left while he aims
        public float spillDrop = 0.3f, spillAheadM = 0.25f, spillAimShare = 0.5f;
        // the bright centre; nearLight: the most light the nearest thing in it gets (light / distance squared), so near snow never burns white
        public float centreM = 60f, centreDeg = 40f, centreLight = 1850f, centreSoft = 0.16f, centreUpDeg = 4f, downShare = 0.45f, nearLight = 0.85f, nearFromM = 0.5f, shadow = 1f, shadowNearM = 0.5f;
        // where it points: viewShare 0 = only the head's own way, 1 = only the crosshair's; the head turns this far from the body; eased over these seconds
        public float viewShare = 0.85f, yawDeg = 60f, upDeg = 60f, downDeg = 50f, bobS = 0.3f, restS = 1.5f, meetM = 5f, turnS = 0.06f, turnDegS = 300f;
        // the lamp itself, seen: the glow at the lens (0 light = none of it). In full from this share of straight before him (1 = straight on, 0 = square from the side), none from this far behind the side
        public float glowM = 0.16f, glowLight = 0.8f, glowFull = 0.35f, glowBehind = 0.15f;
        /// <summary>His head at the strap's height, m from its middle, every 15 degrees from the front round to the back, one side (cut from Mannequin_v03, both sides are alike)</summary>
        public static readonly float[] HeadShape = { 0.105f, 0.094f, 0.090f, 0.083f, 0.074f, 0.072f, 0.074f, 0.074f, 0.078f, 0.090f, 0.097f, 0.097f, 0.105f };
        // on the head: the strap's middle over the head bone's joint
        public float strapUpM = 0.13f, strapAheadM = 0.135f, strapBehindM = 0.074f, strapSideM = 0.077f;
        public float red = 1f, green = 0.95f, blue = 0.86f;
        // the signal: how far off a lit lamp can be seen (nothing reads it yet)
        public float seenFromM = 40f;
    }
}
