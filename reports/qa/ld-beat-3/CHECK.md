# Check: LD-BEAT-3 version 2, something worth walking to 60 to 70% of the time

**SEND BACK. A ruling of the director overtakes it.** The counts are right, but the 63% counts what the director now says does not count.

Checked at `012b9e3cf`, with the data of `60f05c760`: the page, the seed 1 map, `beat_checks_40.json` and the script.

1. **The page's question is already answered: no.** The director on 24 December: "I think normal scattered rocks and trees shouldnt count in this." Only interesting things count: made by people, or one-off nature (`beat-rule-and-terrain-v2-12-14`, commit `99aacc567`). The rule places 51 burnt trees and 11 things made by people on a middle world. So 63% is not the number asked for.
2. **By the page's own test the share is then 31, 11 and 24% on seeds 1 to 3.** That still counts reeds. The 40 seeds have no such number. LD-BEAT-4 is ordered for it.
3. **The wreck table leans on the same trees.** "With the rule" means that he walks from burnt tree to burnt tree. The row "nothing else on the land" is the only one without them.
4. **Two other pages use the 63%:** LD-CRAFT-CLOTHES-1 says that its places cost the beat nothing. That was true for this rule only.

**Holds up:**
- 63% mean, 48 to 78%, ten seeds under 55%, 16 seeds between 60 and 70% when rounded.
- 37% with one try, 68% with one empty square in seven, 62 and 47% with rocks.
- The kinds fit Systems' list on average: 2 crates, 1 camp, 4 soldiers, 4 torn pieces. Four seeds have no camp.
- The fin is counted now, and the question about a tail is gone.

**Not proved:** the fog, "15 lines tall", and anything in the game. The page says so.

---

## Older check

### Check: LD-BEAT-3, something worth walking to 60 to 70% of the time

**SEND BACK, for two inputs.** The counting is right, but both questions to the director rest on numbers that do not fit the other departments' pages.

Checked at `ef0cd5d83`: the page, the three maps, the three data files and both scripts. I could not run the scripts, because the land files are not in the repository.

1. **The small wreck already has a tall tail that stands up.** Question 2 asks for "a tail of about 6 m that stands up", because the page counts the wreck as 4.5 m high. Art's model (`tail5.py`, version 5) has an upright fin. Its top is 8.2 m above the model's zero height, which lies about at the ground. The Level Designer's own script says it too: "its fin is thin and stands about 7.6" (`wreck_seen.py:6`). So the 43 and 48% are counted without the fin, and the page does not say so. The real wreck may already be near the 72 and 69%.
2. **All rocks are counted, but most of them show nothing to take.** SYS-SMALL-FINDS-1 says that a rock with nothing to see on it does not count as "something in sight", and that 2 of 3 rocks have no stones. The data files hold 21, 26 and 25 rocks, and all count, at 3.4 m high. The page repeats the rule of Systems, but not that its own share breaks it. With a third of the rocks the 65 to 69% must be lower. How much is not counted.
3. **Few single walks are near 60 to 70%.** The share is a mean over 20 walks. Single walks go from 15 to 99% on seed 1, from 27 to 91% on seed 2 and from 37 to 90% on seed 3. Only 2, 2 and 4 of the 20 lie between 60 and 70%. The maps show the emptiest and the fullest walk, but the page does not say it in words.
4. **"Today" means two things only: the mast and the wreck.** The page does not say that. The dead soldiers that the game already places are not in it. So "5 to 12%" is a low starting point.
5. **The kinds do not fit Systems' list, only the sum does.** Systems wants 2 crates under a chute and 1 camp. Seeds 1 and 3 have no crate, and seed 3 has no camp. Seed 3 has 7 lone soldiers, Systems about 4. The rule draws each kind by chance.
6. **An older ruling is not named.** On 15 December the notes say "biome landmarks do not count as beat places" (`beat-rule-and-terrain-v2-12-14`). Here rocks, burnt trees and reeds are 52 to 58 of the 64 to 70 placed things. His words of 24 December, "so many big and small things", may allow it. Question 1 should name both.
7. **The new wreck place is not decided.** The table uses "the good place soonest from the pilot". That is a proposal in LD-WRECK-SEEN-1, which is sent back.
8. **Three claims have no data file:** the table for the standing tail, "more torn pieces did not help", and "with only one try ... the share fell by about half".

**Holds up:**
- Every other number in the first table, the weak points and the wreck table agrees with the data files.
- The distances at which things are seen come out the same from the page's fog model.
- No line leads to the wreck, and each square follows from the seed alone. That fits the rulings on hand-made plans and on trails.
- The first line and the maps say that this is the new land and not the game.

**Not proved:** the fog, "15 lines tall", the land, and anything in the game. The page says the first two.
