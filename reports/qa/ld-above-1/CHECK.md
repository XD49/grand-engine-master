# Check: LD-ABOVE-1 version 2, the way above the cliff

**PASS WITH NOTES.** Every number on seeds 1 to 3 is right. But the rule for the generator fails on seeds 4 to 6, and the page and SYS-WRECK-3 disagree on seeds 2 and 3.

Checked at `cc37b1a1c` (version 2; it replaces `f70f5f4ce`): the README and all three maps. I ran `above1.py` again on seeds 1 to 3: same numbers, and the maps match byte for byte. I also ran seeds 4 to 6. I ran no Unity.

1. **The rule for the generator does not work on seeds 4, 5 and 6.** The page says they are not tested. I ran them with the page's own script.
   - Rule 3 (820 m and back in at most 19 minutes) finds no place on any of them. The best is 28, 55 and 23 minutes.
   - On seeds 4 and 6 the script then stops with an error, because no place for the camp fits.
   - On seed 5 it puts the wreck 0.6 minutes past the top. The camp is then 21 minutes further.
2. **On seed 3, rule 3 and SYS-WRECK-3 cannot both hold.** Systems asks for a wreck at most about 14 minutes from the crash, 3.8 minutes past the top (`8078ed733`, pushed after this page). From there, 820 m and back takes 26 minutes. One of the two rules must give way.
3. **Seed 2 is worse in SYS-WRECK-3 than here.** This page has him at the wreck with 1 warmth and full health. Systems has 0 warmth and 65 health, because it counts 30 seconds for taking the suit. That time is a guess, but this page counts none.
4. **He walks by day, and by day the lamp is off today.** So the row "the wreck's lamp first shows" and "he can follow the next lamp" hang on a yes to the day lamp. The page says this only in the last section. The land is 22 to 26% visible through the day fog at those distances, so the lamp's strength matters too.
5. **The night needs wood, and the page does not say where it comes from.** SYS-WRECK-2 counts 6 pieces: 2 lie in the wreck and he carries 4 from the crash.
6. **"Systems counts +14 from its own wreck" is out of date.** It never held on seed 2, where Systems had more than +20. SYS-WRECK-3 now replaces it with 13, 21 and 14, counted from the cold camp.

Holds up:
- The deaths without the suit, the warmth with it, the deaths at 1.4 m/s and the nights.
- "He must light the fire at once" is safe advice. In the wreck by day he has some minutes: with the fire lit at dusk he loses no health on any seed.
- The way lies in the Watcher's sight all along, and it sees 85, 81 and 81% of the upper land.
- The clash with SYS-WRECK-2 over the suit is stated openly. SYS-WRECK-3 now also uses the marked way.

For the Lead:
- The page's director question is already on your card "Your first trip above the cliff" (park note, add 41 and 44). It should not go out twice.
- Findings 1 and 2 belong in LD-ABOVE-2, which your park note has in the queue.

Not proved: nothing was walked in the game. Rocks, trees, load and deep snow are not in the numbers. The small wreck counts as closed as the crash hull.
