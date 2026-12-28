#if LAND_STRICT // LAND-12K-HARD-1: MADE BY tools/land-strict FROM Noise.cs - do not edit. Every float step is rounded to float.
namespace GE.Survival.World
{
    // Seeded noise of our own: integer hashes and gradient noise in plain C# (no engine calls), so it runs on worker threads
    // and gives the same numbers on every machine (co-op needs every player to grow the same world from the seed).
    public static class Noise
    {
        public static uint Hash(uint a)
        {
            a ^= a >> 16; a *= 0x7feb352dU; a ^= a >> 15; a *= 0x846ca68bU; a ^= a >> 16; return a;
        }
        public static uint Hash(int seed, int x, int z) => Hash((uint)seed * 0x9E3779B9U ^ Hash((uint)x * 0x85EBCA6BU ^ Hash((uint)z * 0xC2B2AE35U + 0x27d4eb2fU)));
        public static uint Hash(int seed, int x, int z, int salt) => Hash(Hash(seed, x, z) ^ Hash((uint)salt * 0x632BE5ABU));
        // 0..1
        public static float Hash01(int seed, int x, int z, int salt) => (float)((Hash(seed, x, z, salt) & 0xFFFFFF) / 16777216f);

        static float Fade(float t) => (float)((float)((float)(t * t) * t) * ((float)((float)(t * ((float)((float)(t * 6f) - 15f))) + 10f)));
        static float Grad(uint h, float x, float z)
        {
            switch (h & 7)
            {
                case 0: return (float)(x + z); case 1: return (float)(x - z); case 2: return (float)(-x + z); case 3: return (float)(-x - z);
                case 4: return x; case 5: return -x; case 6: return z; default: return -z;
            }
        }

        // gradient noise, about -1..1
        public static float Gradient(int seed, float x, float z)
        {
            int ix = FloorToInt(x), iz = FloorToInt(z); float fx = (float)(x - ix), fz = (float)(z - iz);
            float a = Grad(Hash(seed, ix, iz), fx, fz), b = Grad(Hash(seed, ix + 1, iz), (float)(fx - 1f), fz);
            float c = Grad(Hash(seed, ix, iz + 1), fx, (float)(fz - 1f)), d = Grad(Hash(seed, ix + 1, iz + 1), (float)(fx - 1f), (float)(fz - 1f));
            float u = Fade(fx), v = Fade(fz);
            float ab = (float)(a + (float)(((float)(b - a)) * u)), cd = (float)(c + (float)(((float)(d - c)) * u));
            return (float)(((float)(ab + (float)(((float)(cd - ab)) * v))) * 0.7f);
        }

        // fractal sum, about -1..1; freq in cycles per metre
        public static float Fbm(int seed, float x, float z, float freq, int octaves)
        {
            float sum = 0f, amp = 1f, norm = 0f;
            for (int o = 0; o < octaves; o++)
            {
                sum = (float)(sum+((float)(amp * Gradient(seed + o * 101, (float)((float)(x * freq) + (float)(o * 17.31f)), (float)((float)(z * freq) - (float)(o * 9.17f))))));
                norm = (float)(norm+(amp)); amp = (float)(amp*(0.5f)); freq = (float)(freq*(2f));
            }
            return (float)(sum / norm);
        }

        public static int FloorToInt(float v) { int i = (int)v; return v < i ? i - 1 : i; }
        public static int FloorDiv(int a, int b) { int q = a / b; return (a % b != 0 && ((a < 0) != (b < 0))) ? q - 1 : q; }
    }
}
#endif
