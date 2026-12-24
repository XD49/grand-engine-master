# Check: LD-SLEEPER-LIST-4, near sleepers on the game's land

**PASS WITH NOTES.** I counted all 120 places again and every number I compared is the same. One loss is not said on the page: on seeds 8 and 35 the first sleeper is no longer an easy one.

Checked at `474db2fec` on `main`. I used my own script on the Level Designer's 1 m land files, and the copy of the game's place check on the 15 seeds with a change. I did not run the game.

1. **Seeds 8 and 35 lost their only easy place, and the page does not say so.**
   - In list 3 their place 1 was marked easy. In list 4 all three places on both seeds are marked not easy (list file, seeds 8 and 35, fourth number of each place).
   - "Easy" in the script means: enough trees near, a gentle way, a short walk home, no water on the way, and few open sides (`sleeper_game2.py:20`).
   - So four seeds now have no easy sleeper at all: 6, 8, 9 and 35. In list 3 it was two, 6 and 9.
   - `table.md` has no "easy" column.
   - The page must say which part of "easy" fails on the four seeds. Too few trees would matter most, because he needs wood for the thaw.
2. **The play map and the page give two limits.** The map calls everything over 40° "Too steep to climb" (`play_map_seed1.png`). The page says he walks up to 42° and goes on his hands to 50°. The bank on the straight line is 50° at its steepest. The map's words are the safe side, but they are not the game's rule.
3. **The change on seed 26 is only half told.** Its place 3 is also new, and it went from easy to not easy. The page names only place 1.
4. **Steep ground lies close beside two lines.** 5 m to the side of the line to place 1 the ground reaches 50° on seed 19 and 45° on seed 23. The page says in general that drifting to the side can meet a bank, but names no seed.
5. **Direction is answered.** The Lead has ordered LIST-5 with 30° between the sleepers (park add 135). By my count six seeds are under 30°: 35 (3°), 15 (9°), 9 (19°), 8 (20°), 6 (22°) and 39 (26°). Notes 1 to 4 can go into that list.

Holds up:
- Place 1 has open water or too steep ground only on seed 1. All others stay 10 m or more from open water.
- 43 straight lines have open water. The longest dry detour is 48 m. Three first places are over 20 m up.
- The smallest distances (160, 164, 177, 180, 192, 212 m) and the 15 far places to leave out.
- The 15 changed seeds: all 45 places stand where the list puts them.
- Seed 1's steep part: 292 to 305 m, 14 m long, 11 m of it over 42°.
- The slope limits, and the ice sums: 6.4 cm holds 143 kg, he weighs 80 kg with an empty pack and 180 kg with a full one. Only the ice test scene uses that rule.

For the Lead: the five extra moves (19, 25, 28, 30, 35) follow from the sideways limit of 39°, which is the Level Designer's own. Seed 35 lost its easy place through one of them.

Not proved: the walk in the game, rocks and trees in the way, and everything on the 8 km land.
