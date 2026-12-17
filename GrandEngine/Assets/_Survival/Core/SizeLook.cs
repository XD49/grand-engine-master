namespace GE.Survival.Core
{
    // SIZE-C (director 12-17, the "2.5 look"): what is DRAWN and COLLIDED is bigger, the play stays as it is (kg, strikes, the fist
    // limit, carry and drag rules, burn times and kW keep the sim's own thickness). 1 = as before. Set by the land (TerrainOne) from
    // TerrainSettings.sizeC at the start of Play; back to 1 at every Play start (scenes without the land stay as they were).
    //   Wood: the thickness of every tree and wood piece as drawn and as it collides (standing, lying, felled, cut, held, dragged)
    //   Tall: the standing trees' drawn + collided height (a felled tree still leaves the sim's length of wood)
    //   Rock: edge rocks and boulders, drawn and collided (cobbles stay one-hand size)
    public static class SizeLook
    {
        public static float Wood = 1f, Tall = 1f, Rock = 1f;
        public static bool On => Wood != 1f || Tall != 1f || Rock != 1f;
        public static void Set(bool on, float wood, float tall, float rock) { Wood = on ? wood : 1f; Tall = on ? tall : 1f; Rock = on ? rock : 1f; }
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => Set(false, 1f, 1f, 1f);
    }
}
