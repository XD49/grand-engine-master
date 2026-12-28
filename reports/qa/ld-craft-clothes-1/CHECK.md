# Check: LD-CRAFT-CLOTHES-1 version 2, where the cloth for made clothes lies

**PASS WITH NOTES.** All seven notes on version 1 are answered, and the numbers agree with the data file and with my own runs.

Checked at `012b9e3cf`: the page, the picture, `cloth_40.json` and `cloth.py`.

1. **"The beat keeps its 63%" is out of date.** The director ruled on 24 December that ordinary trees do not count (`beat-rule-and-terrain-v2-12-14`). The places here come from the rule of LD-BEAT-3, so they must be laid again when LD-BEAT-4 is done.
2. **He needs both soldiers, and the page counts one.** One of them shows from the edge of the crash field on 22 seeds. Both show on only 3 of 40.
3. **"Two dead soldiers near the crash" can be far.** The farthest is 289 m away.
4. **The page does not say which cloth goes away.** SYS-WRECK-1 (lines 69 to 76) puts the four on hold crewman 2, the nose pilot and two outer bodies. With 1 cloth left, three of these bodies need something else or nothing.
5. **"The coat on the seat row body, as the director agreed" says too much.** The director agreed that the coat can be worn at once (`wreck-finds-decisions`). The seat row body is Systems' place.

**Holds up:** 37, 36 and 17 of 40 in the coat alone, none on a windy day. 7 and 15 of 40 for the parachute, middle 3.4 minutes, worst 10.6. 10 of 80 soldiers in a full square. The json now comes from the script. The first line names the land.

**Not decided, and the page says so for the first two:** the torn suit, 1 cloth at the crash, and the parachute that gives cloth.

**Not proved:** anything in the game.

---

## Older check

### Check: LD-CRAFT-CLOTHES-1, where the cloth for made clothes lies

**SEND BACK, for three things the page does not say.** The counts are right. But the coat alone often gets him past the first step, the rule weakens the beat, and it moves the coat away from the crash.

Checked at `14ec581c9`: the page, the picture, `cloth_40.json`, `cloth.py` and `cloth_draw.py`. I ran the Level Designer's own trip and beat scripts again on the same land files, with the changes named below. I did not run Unity.

1. **"He must make something before he can go higher" does not hold for the first step on a calm day.** In the coat alone, starting at 07:00 with full warmth, he reaches the pilot alive on 37 of 40 seeds. The suit lies there. If he puts on the torn suit after 10 seconds, he comes home alive on 36 of 40. After a full minute it is 17. So he can skip the warm clothes, at the price of some health. On a windy day (2 m/s) the step holds: he dies on the way up on all 40. The page counts none of this. (`trip1.py`'s body and ways, coat +3, torn suit +9 that keeps out 2 m/s.)
2. **The rule weakens the beat of LD-BEAT-3, and the page does not say it.** "No thing moves" is true, but tall burnt trees and rocks become dead soldiers of 0.9 m. With `beat3.py`, 20 walks per seed, the share with something in sight falls from 69, 68 and 65% to 63, 65 and 56% on seeds 1 to 3. Seeds 4 to 6 fall from 58, 61 and 72% to 51, 53 and 58%. The approved number is about 60 to 70%.
3. **It takes the coat out of the crash.** SYS-WRECK-1 (line 69) puts it on the seat row body beside the first fire. There he has it 7 seconds after the start of the first evening, and it takes away the greedy player's cold damage. The director said yes to that effect (`wreck-finds-decisions`, point 2). The page puts the coat on a soldier outside and names no conflict. The question to the director asks only about the cloth.
4. **He cannot see the soldiers from the crash.** They lie 70 to 239 m away, the middle one 94 m. LD-BEAT-3 says that a lone soldier shows from 55 m. In my run on seeds 1 to 6 none is seen from the crash point. The page counts how often the parachute is seen, but not the soldiers, and the first step hangs on them.
5. **The data file does not come from the script as saved.** `cloth.py` writes `man` and `way`. `cloth_40.json` has `soldiers`, `parachute` and `was`. The step between them is missing.
6. **"Only 7 of 40 by chance" has no file in the repository.** I get the same 7 from the Level Designer's working files.
7. **The parachute hangs on a dead tree, as Systems writes.** On 27 of 40 seeds its place was not a burnt tree before, mostly a rock (18). The page does not say that a tree must come with it.

**Holds up:**
- All 40 seeds have two soldiers under 25 m (highest 12.7 m) and a parachute at 25.1 to 44.5 m.
- 10 of 40 seen on the way, 12 of 40 over 5 minutes, middle 3.1, worst 9.8 on seed 23.
- First soldier about 1 minute, second at most 2.8.
- The amounts and heights are those of SYS-CLOTHES-CRAFT-1.
- The page says that it is the 8 km land, not the game, and that the torn suit is not decided.
- The rule serves no hand-made plan: places come from the seed.

**For the Lead:** the question to the director should wait for points 1 to 3. Point 3 is a second question: does the coat stay by the first fire?

**Not proved:** anything in the game. My runs use the Level Designer's walking speed and Systems' cold sums, so they share their faults.
