# Check: LD-CLIFF-FREE-1, free cliffs with finds on the rock

**PASS WITH NOTES.** The land follows the director's words, and every number that I ran again repeats. But one claim is wrong: the trip to the pilot and the small wreck does not fit in one day on most worlds.

Checked at `fa8f2efdd`: the page, the picture, `finds.json` and the four scripts. I ran `free1.py` again on all 40 worlds and `free2.py` on seven. I ran no Unity.

1. **"All of it fits in one day of 20 minutes" is wrong.** I walked the page's own places with the page's own cold rule: crash, pilot, wreck, home, with one minute at each place, starting at first light on a calm day.
   - It takes 15.6 to 31.7 minutes, 24 on the middle world. Only 8 of 37 worlds stay within 20.
   - On 19 of 37 worlds he dies in the night on the way home. On 3 more he comes home with no warmth left.
   - On the page's own three worlds: 18.1 minutes on seed 1, 29.6 on seed 2 (dies), 25.9 on seed 3 (dies). The wreck and the pilot often lie on opposite sides of the crash.
   - The wreck alone, there and back, takes more than 20 minutes on 12 worlds.
   - Making the clothes first is not counted either. A night inside the wreck would change this, but the page does not say so.
2. **"He can see it" leaves out the fog.** The script only asks whether a hill stands in the way. The wrecks counted as seen from the crash stand 396 to 931 m away. LD-FAR-1 says that only 19 to 22% comes through at 290 to 405 m, and it ends all sight at 820 m. The same goes for the lamp: it stands 303 to 455 m away, and no fog was counted.
3. **The table hides that most finds within 15 minutes are out of reach.** It gives 20 finds on the middle world, with no line for coming home warm. In `finds.json`, 32% of them bring him home warm in the suit, and 26 of 820 in made clothes. The red lines in the picture show it, the table does not.
4. **The rule for the pilot and the small wreck is not on the page.** The script picks the pilot's place by walking time (4 to 8 minutes), the lamp's view and his clothes. It picks the wreck so that the suit gets him home and made clothes do not. "The generator has no rule about the player" is true for the land, not for these two places.
5. **The wreck stands where Systems says the wood gets tight.** SYS-FINDS-2, point 2: from 80 m up, ten pieces keep him warm only as two fires, one by day and one by night. All 37 wrecks stand at 80 to 97 m. The page does not name it.
6. **On seed 31 the wreck's ground is 21 degrees.** Art's limit is 20. The page gives "16 to 21" and "at most 20" but not which world fails.
7. **Small: "the highest place he reaches" is not the very highest.** The script leaves out the top half percent, and looks at one land point in nine.

**Holds up:**

- `free1.py`: the number of finds is the same on 40 of 40 worlds. The nearest rock is 392 m away on the middle world (106 to 624).
- `free2.py`: pilot, wreck and all counts are the same on seeds 1, 2, 3, 5, 9, 13 and 17. The cold table is the same on seeds 1 to 3.
- 71% by bare hands, 77% longer than one bar on the whole map, 40% within 15 minutes: as the page says.
- No closed line, no gate, no planned way in the land. Cold is the gate, and the finds are on the rock, as he asked.
- Bare hands stop at 60 degrees, as decided. The picture says that it is counted, not the game.

**For the Lead:**

- Note 4: his words were about forcing the land. Is a rule that places the pilot and the wreck by walking time and clothes all right? The land itself does not bend for it. I found no decision about it.
- The page's three questions are real ones. No decision answers them.

**Not proved:** the look, any ledge, cliffs under 10 m, windy days, and the game's own walk. The page says so. I did not run the 100 m square (335 finds) or `free3.py`.
