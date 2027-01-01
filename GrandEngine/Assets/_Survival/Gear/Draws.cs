namespace GE.Survival.Gear
{
    // Chance that is the same on every PC. The world gives one seed for one event (a shot, a machine that dies). All that is drawn for it comes from that seed.
    public static class Draws
    {
        /// <summary>The nth number of this seed, from 0 up to 1 (never 1)</summary>
        public static float Of(ulong seed, int n)
        {
            unchecked
            {
                ulong x = seed + (ulong)(n + 1) * 0x9E3779B97F4A7C15UL;
                x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL;
                x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL;
                x ^= x >> 31;
                return (x >> 40) / (float)(1 << 24);
            }
        }
    }
}
