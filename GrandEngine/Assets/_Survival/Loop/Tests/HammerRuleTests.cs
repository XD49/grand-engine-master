using NUnit.Framework;

namespace GE.Survival.Frame.Tests
{
    public class HammerRuleTests
    {
        [Test] public void Back_is_the_pages_table()
        {
            // cost 3 (wall, stair): 3 above 67 %, 2 above 33 %, else 1
            Assert.AreEqual(3, HammerRule.Back(3, 60, 60)); Assert.AreEqual(3, HammerRule.Back(3, 41, 60)); Assert.AreEqual(2, HammerRule.Back(3, 40, 60));
            Assert.AreEqual(2, HammerRule.Back(3, 21, 60)); Assert.AreEqual(1, HammerRule.Back(3, 20, 60)); Assert.AreEqual(1, HammerRule.Back(3, 0.01f, 60));
            // cost 2 (floor, beam): 2 above 50 %, else 1.  cost 1: 1 at any health above 0
            Assert.AreEqual(2, HammerRule.Back(2, 21, 40)); Assert.AreEqual(1, HammerRule.Back(2, 20, 40)); Assert.AreEqual(1, HammerRule.Back(1, 0.5f, 120));
            Assert.AreEqual(0, HammerRule.Back(3, 0, 60)); Assert.AreEqual(0, HammerRule.Back(3, -4, 60));
        }

        [Test] public void A_line_holds_what_it_says()
        {
            for (int cost = 1; cost <= 99; cost++) foreach (float full in new[] { 30f, 40f, 60f, 120f, 600f, 7f })
                    for (int held = 1; held <= cost; held++) Assert.AreEqual(held, HammerRule.Back(cost, HammerRule.Line(cost, held, full), full), $"cost {cost} full {full} held {held}");
        }

        [Test] public void Mending_over_a_line_takes_one_and_stops_without()
        {
            float hp = HammerRule.Mend(3, 35, 60, 10, 5, out int paid); Assert.AreEqual(45f, hp); Assert.AreEqual(1, paid);        // 35 -> 45 crosses 40
            hp = HammerRule.Mend(3, 35, 60, 10, 0, out paid); Assert.AreEqual(40f, hp, 1e-4f); Assert.AreEqual(0, paid);           // nothing to pay: stops at 40
            hp = HammerRule.Mend(3, 45, 60, 10, 0, out paid); Assert.AreEqual(55f, hp); Assert.AreEqual(0, paid);                  // a scratch above the top line is free
            hp = HammerRule.Mend(3, 5, 60, 100, 1, out paid); Assert.AreEqual(40f, hp, 1e-4f); Assert.AreEqual(1, paid);           // one stick lifts one line only
            hp = HammerRule.Mend(3, 5, 60, 100, 9, out paid); Assert.AreEqual(60f, hp); Assert.AreEqual(2, paid);                  // from almost 0 to full: 2 sticks
            hp = HammerRule.Mend(1, 5, 120, 500, 0, out paid); Assert.AreEqual(120f, hp); Assert.AreEqual(0, paid);                // a one-log piece mends for nothing
            hp = HammerRule.Mend(3, 0, 60, 10, 5, out paid); Assert.AreEqual(0f, hp); Assert.AreEqual(0, paid);                    // a piece at 0 is gone
            Assert.AreEqual(2, HammerRule.MendCost(3, 5, 60)); Assert.AreEqual(0, HammerRule.MendCost(3, 45, 60));
        }

        [Test] public void No_order_of_damage_mending_and_take_down_gives_more_than_was_paid()
        {
            var rnd = new System.Random(7);
            for (int run = 0; run < 20000; run++)
            {
                int cost = 1 + rnd.Next(4); float full = new[] { 40f, 60f, 120f, 600f }[rnd.Next(4)];
                int pack = 50, start = pack; bool stands = false; float hp = 0;
                for (int step = 0; step < 40; step++)
                {
                    int what = rnd.Next(4);
                    if (!stands) { if (pack >= cost) { pack -= cost; hp = full; stands = true; } continue; }
                    if (what == 0) { hp -= (float)(rnd.NextDouble() * full * 0.6); if (hp <= 0) { hp = 0; stands = false; } }
                    else if (what == 1) { hp = HammerRule.Mend(cost, hp, full, (float)(rnd.NextDouble() * full * 0.5) + 0.01f, rnd.Next(2) == 0 ? 0 : pack, out int paid); pack -= paid; }
                    else if (what == 2) { hp = HammerRule.Mend(cost, hp, full, 6f, pack, out int paid); pack -= paid; }
                    else { pack += HammerRule.Back(cost, hp, full); stands = false; hp = 0; }
                    Assert.LessOrEqual(pack + (stands ? HammerRule.Back(cost, hp, full) : 0), start, $"run {run} step {step} cost {cost}");
                }
            }
        }
    }
}
