using UnityEngine;

namespace GE.Survival.Playground
{
    // ANIM-2: a square of the game's own generated land (TerrainGen), baked by PlaygroundTools.MakeScene so the playground does not run the generator at every Play.
    // Heights are metres over the square's lowest point. The playground lays it into its ground east of the climb yard.
    public sealed class PlaygroundPatch : ScriptableObject
    {
        public int seed, n; public float cell = 0.5f; public Vector2 worldAt; public string note = ""; public float[] height;
        public float Size => (n - 1) * cell;
        public float Sample(float x, float z)
        {
            if (height == null || n < 2) return 0f; float fx = Mathf.Clamp(x / cell, 0f, n - 1.001f), fz = Mathf.Clamp(z / cell, 0f, n - 1.001f); int i = (int)fx, j = (int)fz; float u = fx - i, v = fz - j;
            return Mathf.Lerp(Mathf.Lerp(height[j * n + i], height[j * n + i + 1], u), Mathf.Lerp(height[(j + 1) * n + i], height[(j + 1) * n + i + 1], u), v);
        }
    }
}
