namespace GE.Survival.Core
{
    // STAM-1 (director 12-14): the body's one stamina value, as other systems see it. Movement (MoveBody) owns it; work (the dig
    // rig's swings) spends it and is slowed by it; the cold lowers its top. No exertion heat: the cold rule reads the felt number only.
    public interface IStamina
    {
        float Value { get; }      // now, 0 .. Top
        float Max { get; }        // the bar's full length
        float Top { get; }        // the most it can refill to now (low warmth lowers it)
        bool Exhausted { get; }   // emptied: a plain walk, no run, slower swings, until it is back over the settings' recoverAt
        // stamina spent per metre walking up this slope on firm ground, carrying nothing (0 on the flat and downhill)
        float SlopeCost(float deg);
        // a work swing starts (axe, pick, shovel): spends its cost and holds the refill while it lasts, s
        void Swing(float seconds);
        // swing time x this (1; more when exhausted)
        float SwingTimeMul { get; }
        // the body's warmth 0..100 (the cold sets it; the top follows the settings' curve). Unset = full
        float Warmth { set; }
    }
}
