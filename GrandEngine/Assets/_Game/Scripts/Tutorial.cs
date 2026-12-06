namespace GrandEngine
{
    // DEL-1: the old tutorial (15 lessons, the rigged start, the hints) is gone with the Engine loop; a short new one comes later.
    // This stub stays because Coder 2's FightGym (and the Gym, the old bot) still call Off and clear the line and the hint.
    public static class Tutorial
    {
        public static bool Active => false;
        public static string Line = "";
        public static string HintNow = "";
        public static void Off() { Line = ""; HintNow = ""; }
    }
}
