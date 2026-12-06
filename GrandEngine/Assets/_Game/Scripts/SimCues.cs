namespace GrandEngine
{
    // Recode part 2 (audit "the sim plays sounds"): the sim raises a cue and the view reacts (Sfx today; a client later).
    // New cues go at the end.
    public enum Cue : byte { Boom, Craft, Stage }
    public static class SimCues
    {
        public static event System.Action<Cue> On;
        public static void Fire(Cue c) => On?.Invoke(c);
    }
}
