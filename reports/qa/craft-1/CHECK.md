# Check: CRAFT-1, the bench and the first four recipes

**PASS WITH NOTES.** The page meets the order: paper only, its picks are marked, and the tables agree with the sheet. Two lines stand as decided that are not, and the card's ten numbers leave out at least one.

Checked at `b939b5d77` on main: the page, both pictures, the three csv files, the sheet and its scripts. Code read at `fbb1c412a`. I ran no Unity and did not open the live Google sheet.

**Marked decided, but not**

1. **"It takes 3 s" is marked "(Decided, UI-BENCH-3)".** The director was asked "one click, or hold for 3 s?" and chose the click. I find no answer on the time. UI-BENCH-3 line 38 says "Only the magazine's 3 s are from Systems. The others are my guess." The game makes clothes at once today. In `recipes.csv` the clothes rows say "agreed 25 Dec / in the game" over the 3 s and the 5 m too; only the cloth and the coat were agreed.
2. **"Their bodies are the loot until night" stands under "Decided on 26 December".** The page's own weak points call it the Lead's reading, and so does the memory: "Lead's reading (not confirmed)" (`story-holy-foundry`). The sheet's last line repeats it as decided. Decided is only: bodies stay, the hauler comes only at night, losing the loot is the only cost.

**Left out of the ten numbers**

3. **The 3 s for each thing.** See note 1.
4. **The bench's own price.** The page says he makes the bench by hand, and gives no price. The tab Gear tier 1 has 12 sticks. `LoopSettings.cs` holds two prices: 12 sticks (line 57), or 4 pieces of thin dead wood (line 98). Which one is the game's is still an open question to the Lead.
5. **The reach is two numbers, and the card asks one.** Row 10 asks 5 m. The sledge's logs count within 4.5 m, and its reeds only from the pack. The page's "Materials count from his pack and from 5 m" is not true for the sledge.

**Numbers**

6. **"A whole raid gives 4" does not follow from the page's rule.** The first body, then one in 20, in a raid of 84 is bodies 1, 21, 41, 61 and 81: five. The sheet counts 84 / 20 rounded down and leaves the first one out. It is 4 only when his first body came before the raid. The sheet's sieges do not change, because the cores decide them.
7. **The 8 metal in the plane is not in the tab Gear tier 1.** That tab still counts metal only from wreck trips (row 46). Today it changes no count: 10 and 44 metal are needed, and the trips stay 0 and 1. If the 8 is raised to 10, the long way loses its low wreck trip, and the tab will not show it.

**Holds up:**
- Decided, with a source: the bench as the place for tools, the click, the magazine from powder and metal, the machine part in the pickaxe, one part for each kind of machine, metal from wrecks, 3 cloth with the coat and 6 without.
- The crash holds the coat, 4 cloth and 5 powder (`CrashWatchSettings.cs:117-129`).
- Small machines drop "machine scrap" today, by a chance of 0.2.
- The magazine has two names in the code, as the page says.
- SYS-BRUTE-1 line 20 does call the big machine "the Hauler".
- Walking over a part to take it follows "Agree to all" of 25 December.
- Nothing of the tab goes to the game's files.
- I ran `test.py` on a copy: 53 of 55 pass, all 8 Crafting tests among them. The two that fail compare `numbers.csv` and `homes.csv` with an older commit, which my copy could not read from its folder. Neither file changed in this commit.

**Not proved, and the page says so:** reeds in the crash world, and how many bodies can lie at once.

**For the Lead:** the page's own question on the loot (until night, or until day) is the director's. Row 8 of the card says the sledge is "as in the game", so it needs an answer only if he wants a change.
