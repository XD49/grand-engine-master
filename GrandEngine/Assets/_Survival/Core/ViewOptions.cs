namespace GE.Survival.Core
{
    // SCALE-1 (director 12-14, Survival_Terrain1b): live view options the scene's keys set and the snow rig reads, so the land can
    // be judged through the weather. FogEndM 0 = the weather's own fog; FlakeMul 1 = the weather's own falling snow, 0 = none.
    public static class ViewOptions
    {
        public static float FogEndM = 0f;
        public static float FlakeMul = 1f;
        public static void Reset() { FogEndM = 0f; FlakeMul = 1f; }
    }
}
