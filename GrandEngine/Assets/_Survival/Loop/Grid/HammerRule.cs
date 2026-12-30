using System;

namespace GE.Survival.Frame
{
    // BUILD-1 step 3: the hammer's counting, as plain C# (page BUILD-SYSTEM-1, 7a; the director's decision of 30 Dec).
    //   A piece always holds exactly Back(health) of the materials it cost. Take-down gives that back.
    //   Damage lowers health, so what it holds falls at a line. Mending across a line takes one material first; without it the mending stops at the line.
    //   Rounded up: a standing piece gives at least 1, and a piece of cost 1 has no line, so it mends for nothing.
    // No scene, no Unity type. Nothing here knows a number of the game: cost and health come from the piece's row of pieces.csv.
    public static class HammerRule
    {
        const double Near = 1e-4; // health this close over a line still counts as on the line (float rounding of the line itself)

        /// <summary>What take-down gives, and what the piece holds: cost x health share, rounded up. 0 only for a piece that is gone</summary>
        public static int Back(int cost, float health, float full)
        {
            if (health <= 0f || full <= 0f || cost <= 0) return 0;
            if (health >= full) return cost;
            int b = (int)Math.Ceiling(cost * (double)health / full - Near);
            return b < 1 ? 1 : b > cost ? cost : b;
        }

        /// <summary>The most health a piece can have while it holds this many materials</summary>
        public static float Line(int cost, int held, float full) => held >= cost ? full : (float)(full * (double)held / cost);

        /// <summary>Mend by `add` health with `have` materials to pay with. Gives the new health and how many materials were taken.
        /// A piece at 0 is gone and is not mended</summary>
        public static float Mend(int cost, float health, float full, float add, int have, out int paid)
        {
            paid = 0;
            if (health <= 0f || add <= 0f || health >= full) return health;
            float to = Math.Min(full, health + add);
            int held = Back(cost, health, full), want = Back(cost, to, full);
            while (held + paid < want && paid < have) paid++;
            if (held + paid < want) to = Math.Min(to, Line(cost, held + paid, full));
            return to < health ? health : to;
        }

        /// <summary>How many materials a mend to full would take from here</summary>
        public static int MendCost(int cost, float health, float full) => health <= 0f ? 0 : cost - Back(cost, health, full);
    }
}
