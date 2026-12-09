namespace GrandEngine
{
    // ZERO-1 (Lead/director 12-10): the stripped "fire only" build. ring1_fire_only 1 (ships 0) implies the start-zero set (Knobs.FireOnlySet);
    // this is the one switch for what has no knob of its own: no raids or enemies, no pistol, no build view, no crafting, no ore.
    // Nothing is deleted: every gate reads On and the full game comes back at 0.
    public static class Ring1FireOnly
    {
        static readonly KnobF k = new KnobF(Knobs.FireOnlyKey, 0f);
        public static bool On => k.I == 1;
    }
}
