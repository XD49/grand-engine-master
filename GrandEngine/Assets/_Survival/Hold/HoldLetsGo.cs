using System.Collections.Generic;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Hold.QLetsGoRows))]

namespace GE.Survival.Hold
{
    // PLAY-FIX-17 (3): Q LETS GO. The director, 2 Jan: "Log when press Q near by fire.. instant teleport log to the fire and stuck there...
    // remove this features... log always roll around".
    // On: whatever Q lets go of leaves the hands as a body from where the hands hold it, flies to the crosshair (as hard as the arms throw it
    // at the most), falls and rolls. It is never put onto the ghost's place, never laid on a fire as a crib, no trunk's end is pulled into a pit,
    // and it is not laid to rest while it still moves. Off: as before.
    // The fire's burn, heat and spread are not touched: wood that comes to lie in the flames burns as any other.
    public static class QLetsGo
    {
        public static bool On;
        public static QLetsGoNumbers N => QLetsGoNumbers.Live;
    }

    public sealed class QLetsGoNumbers
    {
        public static readonly QLetsGoNumbers Live = new QLetsGoNumbers();

        // after 8 s awake a piece is laid to rest only under this speed (a piece trembling on a pile would else never stop)
        public float stillMs = 0.15f;

        // and after this long whatever it does: nothing stays a moving body for ever
        public float moveMaxS = 30f;

        // the share of its roll about its own length a let-go piece keeps each physics step on the snow (lying wood: 0.2; 1 = all)
        public float rollKeep = 0.97f;
    }

    static class QLetsGoRows
    {
        static void Rows()
        {
            SwStatic("hold.q_lets_go", () => QLetsGo.On, v => QLetsGo.On = v);
            Where<QLetsGoNumbers>(Live);
            H<QLetsGoNumbers>("hold.q_still_ms", s => s.stillMs, (s, v) => s.stillMs = v);
            H<QLetsGoNumbers>("hold.q_move_max_s", s => s.moveMaxS, (s, v) => s.moveMaxS = v);
            H<QLetsGoNumbers>("hold.q_roll_keep", s => s.rollKeep, (s, v) => s.rollKeep = v);
        }
        static IEnumerable<QLetsGoNumbers> Live()
        {
            yield return QLetsGoNumbers.Live;
        }
    }
}
