using GE.Survival.Fire;

namespace GE.Survival.Loop.Grid
{
    // A stick in his hand counts for a building piece as the pack's do. The pack pays first; the hand's stick goes only when the
    // pack alone is one short, so his hand stays as it was whenever it can.
    public static class BuildSticks
    {
        // bundle: how many sticks are tied in the piece (1: a single one). A burning one is his torch, not wood to build with
        public static bool Counts(WoodPiece hand, int bundle) => hand != null && hand.Kind == "stick" && bundle <= 1 && !hand.AnyHot && !hand.AllAsh;

        public static int Have(int pack, bool hand) => pack + (hand ? 1 : 0);

        public static bool HandPays(int pack, int need, bool hand) => hand && pack < need && pack + 1 >= need;
    }
}
