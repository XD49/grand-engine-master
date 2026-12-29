using System;

namespace GE.Survival.Fire
{
    // SOOT-1 (was ASH-1): a part of a piece has burnt out. The fire says where and how much wood it was; whoever listens marks the snow (FireScene/FireSoot).
    // Nobody listens while snow.soot is off. It reads only: the fire never asks anything back.
    public static class AshOut
    {
        // the fire it happened in (the rig's own, or a forecast's copy), the piece, the part as it was just before it became ash
        public static Action<WoodFire, WoodPiece, WoodSeg> Hook;

        // called with the part's weight still in it
        public static void Burnt(WoodFire w, WoodPiece p, in WoodSeg g) => Hook?.Invoke(w, p, g);

        // a part moved on to now after its page was away: tells only if it is ash now; was = the part as it froze
        public static void BurntAway(WoodFire w, WoodPiece p, in WoodSeg was, in WoodSeg now)
        {
            if (now.S == SegState.Ash && was.S != SegState.Ash) Burnt(w, p, was);
        }
    }
}
