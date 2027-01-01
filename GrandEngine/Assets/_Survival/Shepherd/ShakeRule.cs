namespace GE.Survival.Shepherd
{
    /// <summary>How much of a shake is left m away: all of it beside the place, none at reach</summary>
    public static class ShakeRule { public static float At(float strength, float m, float reach) => reach <= 0f || m >= reach ? 0f : strength * (1f - m / reach); }
}
