# Check: LD-SLEEPER-1, version 3.1, corrected on 24 Dec

**My pass below no longer stands for the places of seeds 1 to 3.** I repeated the count on the same 9.8 m cells, so I missed the same faults.

1. **The land is not in the game.** The list was counted on the new 8 km land. The crash world runs the old one. The page now says so on top.
2. **Seven of the nine places of seeds 1 to 3 fail the game's check on 1 m ground**, by water or by banks. The check can move five of them clear. Seed 1 places 2 and 3 stay beside water.
3. **The list must be made again on 1 m ground** when the 8 km land goes in. The page says so.

For the first play use LD-RAID-GROUND-1. See `reports/qa/ld-raid-ground-1/CHECK.md`.

---

# Check: LD-SLEEPER-1, version 3.1, the fixes

**PASS WITH NOTES.** All four of my notes are answered, and the numbers repeat.

Checked at `4bc944baf`: the page, the list, and `sleeper2.py` run again on seeds 2, 9, 31 and 37. The proof places and both counts came out the same. I ran no Unity.

1. **The proof places are still picked by the second method.** `three` in `sleeper2.py` picks them, and then they are put first in the rule's list. So the list now fits them, and no two places are closer than 150 m. But the plain rule alone would not give them.
2. **So the rule for the whole world now carries a part made for the first proof:** three places 300 to 600 m from the crash, in three directions, one of them easy. The page puts this inside the rule. The order of today is that no rule makes the generator serve a hand-made plan. My own note led to this, so it is a question for the Lead, not a fault of the Level Designer.
3. **Seed 37 has one easy place, and the other two cross lake ice** for 137 and 157 m. The page's table shows it.

**Holds up, over all 40 seeds:**
- Nearest proof place to the crash: 301 m. The rule itself now keeps 150 m.
- 86 of 120 proof places are easy, and every seed has one.
- 16 ways go over 25 degrees, 10 cross ice, 17 have ground over 10 degrees near the sleeper.
- Directions 75 degrees or more apart on seeds 9, 24, 31 and 37, and 90 on the others.
- 83 of 120 sleepers face the side he comes from. The page says seven in ten.
- Places within 1 km: 24 / 35 / 42. On the whole map: 216 / 252 / 275.

**For the Lead:** may the three first places stay in the world rule, or are they only for the proof?

**Not proved:** how far he sees a sleeper in the snow, and the game's own walk. The page says both.

---

## Older check: versions 2 and 3

### Check: LD-SLEEPER-1, versions 2 and 3, where sleepers stand

**PASS WITH NOTES.** The ground numbers repeat. The three places for the first proof do not come from the rule on the page, and the page does not say so.

Checked at `b5a99fbf5` (version 2) and `e5662d1ae` (version 3): the page, the four pictures, the list, `sleeper1.py` run again on 8 worlds and `sleeper2.py` on 9. I ran no Unity.

**Version 3:**

1. **The three proof places are picked by a second method.** The page says "one rule that gives all good places". But the script has its own function for the three (`three` in `sleeper2.py`). It scores the way, the ice and the distance.
   - On 9 worlds, 25 of the 27 proof places are not among the rule's places. They lie 14 to 127 m from the nearest one.
   - So a coder who uses the rule's places and the three together breaks the page's own 150 m.
   - The Lead's order was a rule that can be run again for the first proof too.
2. **The rule may put a sleeper 100 m from the crash.** The page asks for 150 m from everything he has built, because he has escaped at 150 m. On 7 of the 9 worlds the rule has a place closer than 150 m, the nearest 104 m. A fight there reaches his home.
3. **Two worlds have no easy place among the three: seeds 9 and 31.** Easy means here: dry, no more than 20 degrees on the way, no more than 10 near the sleeper. Version 2 has an easy one on both. The page gives the three faults apart, but not which worlds have no good choice.
4. **The three do not say which way the sleeper faces.** The fire stands 2.2 m in front of its face (`SwarmSleeper.cs`), and Art's drift lies on its back. A coder needs a direction for each place.

**Holds up:**
- Version 2: 8 of 8 worlds give the same place and the same numbers. On the 39 good ones the walk is 3.9 to 4.4 minutes, at most 15 degrees, no ice.
- Version 3: 9 of 9 worlds give the same three places and the same counts.
- 19 of 120 ways over 25 degrees, 10 over lake ice, 18 places with more than 10 degrees near.
- The second run with 20 used places works.
- Nothing uses the closed cliff line, a gate or a hand-made way.
- The director's answers are on the page.

**Not proved:** small banks, how far he sees a sleeper in the snow, and the game's own walk. The page says all three.
