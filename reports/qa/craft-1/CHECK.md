# Check: CRAFT-1 v3, the seven notes mended

**PASS.** All seven notes are mended at `33a18c54e`, and nothing is open.

Checked 26 Dec: the changes in the pages and csv files, the new SYS-DAUGHTER-1 picture, and the live tabs Crafting (rows 17 to 50) and The dead (row 6, which Systems had not read back). They agree. The new chest picture I did not open.

**Not proved by me:** "ALL PASS" on the rebuilt workbook. The stored `test_out.txt` did not change in this commit; it says ALL PASS too.

**New questions for the director on the page:** the chest's 24 places and 10 sticks (4), the loot of a small fight at night (5), building from chests (6).

---

## Older check

### Check: CRAFT-1 v3, approved, with the chest rule

**PASS WITH NOTES.** The director's two notes are in. But Systems already has a storage box on another page with other numbers, and four stand-ins are called agreed that the card did not ask.

Checked at `fe6a36f9c`, 26 Dec, park read to add 371: the page, both pictures, the csv files, THE-DEAD-1, SYS-DAUGHTER-1 with its picture, the live tabs Crafting and The dead, and the card with his answers. Code read on `survival/sleeper-1` at `3c907c0f7`. I ran no Unity.

**Marked agreed, but not asked**

1. **"He agreed to start with these on 26 December" covers rows 1 to 12. The card asked only eight things.** These four rows were not among them:
   - row 6, one shell plate in a charger
   - row 7, 8 metal in the crashed plane (visible in the card's picture, marked new)
   - row 8, the sledge's 4 logs and 6 reeds (also only in the picture)
   - row 12, the bench price. The card itself said "The bench price is unclear".

**The chest rule: what is missing**

2. **SYS-CARRY-1 already has this chest, with other numbers.** Line 203: "The storage box at home has 24 places and no weight limit. It costs 10 sticks. The bench and building use what is in boxes within 5 m."
   - CRAFT-1 says 20 places, calls it new, and says the chest has no price. Question 4 asks the director for one.
   - SYS-CARRY-1 still lists the 5 m question as open (its question 1). He has now answered it for the bench.
3. **Building is a missing clash.** SYS-CARRY-1 lets building use the boxes too. On 11 December he spoke of crafting and building in one rule (`proximity-crafting-and-camp`). CRAFT-1 speaks only of the bench. It does not say whether a wall can be paid from a chest.
4. **The ammo box is a missing clash.** The game has a box he builds for 2 sticks that holds magazines (`GridBuild.cs`, lines 26 and 49). The page does not say whether it is a chest or a second kind of box.
5. **"It has no model" is not quite true.** A grey box from the old factory game exists: `ArtSource/Buildings/Chest/PH_Chest_s0_v01.fbx`, 4 December. That no chest is in the game's code is true; I found none either.

**Until night**

6. **The night is not true for a small fight.** By Systems' own stand-in the hauler goes to one place only, and only if 20 bodies or more lie there. So the loot of a smaller fight, or of a second place, lies on after that night. `drops.csv` and the tab say "night" for every body.
7. **One picture still shows the choice as open.** `SYS-DAUGHTER-1_picture.png` says "A. Until night (my pick)" beside B and C. The text under it says he chose A.

**Holds up:**
- His answers on the card: "Yes and include the one in chest too. Likes terraria" and "Until night".
- The other marks "Decided" and "Agreed" that I traced have a source: the click, logs only hauled, things under snow, wood in a fire.
- No other page under `reports/systems` or `reports/ui` calls the night unconfirmed.
- Scavengers by day stand as open on both pages and in the sheet.
- The live tab Crafting, rows 5 to 14 too, matches `recipes.csv`, `drops.csv` and `bench.csv`. That covers the cells Systems had not read back.
- The game counts logs only, within 4.5 m, and ignores height, as the page says.

**Not proved:** Systems' `test_out.txt` says ALL PASS. My own rerun gave 58 passes and no failure, then ran out of my time limit at the Crafting part.

**For the Lead:** the memory `story-holy-foundry` still says "Lead's reading (not confirmed)" about the night. It is confirmed now.

---

## Older check

### Check: CRAFT-1 v2, the bench and the first four recipes

**PASS WITH NOTES.** Six of my seven notes are mended everywhere I looked. The bench price is now on the card, but its number is not the crash world's.

Checked at `bbd48a095` on main: the page, both pictures, `recipes.csv`, the tabs Crafting and Gear tier 1, and the changed scripts. Code read at `fbb1c412a`. I ran no Unity.

1. **"12, as in the game" (page row 12) is wrong for the crash world.**
   - The bench costs 12 sticks only where the wood rules are on (`LoopCraft.cs` 326 and 327, `LoopRig.cs` 71).
   - `Survival_Loop.unity`, the scene the crash world plays in, does not have that switch saved. So it is off there, and I found no code that turns it on there.
   - The crash world's own run says it too: "the bench rule 4 pieces of thin dead wood" (`reports/loop/clothes_craft/facts40clothes_seed1.txt` line 6).
   - 12 sticks is true in the playground and in the build, grid and gun test scenes.
   - The tab Gear tier 1, row 5, has the same fault: it shows 12 sticks as "In the game".
   - The approved wood rules of 18 December say "bench costs sticks". So 12 sticks may be where the game should go. It is not what he plays today.
2. **The tab Crafting still shows "night" in the column "The part lies until".** The last line of the same tab says that this is not confirmed. The two cells carry no mark of their own beyond "stand-in".

Mended, checked one by one:

- The 3 s is a stand-in on the page, on the sheet picture, in the tab and in the card (row 11). `recipes.csv` now says "amount agreed", so the mark no longer covers the time.
- "Until night" is no longer called decided on the page, on the picture or in the tab's last line.
- The reach says 4.5 m, for logs only, and reeds from the pack.
- A whole raid gives 4 or 5 leg spikes, with the reason.
- The 8 metal in the plane now counts in Gear tier 1. By hand: the dearest way needs 44, two high wrecks bring 34 and the plane 8, so one low wreck trip stays. The tab says 1.

Not proved: Systems' `test_out.txt` says ALL PASS. My own rerun had not finished when I wrote this, so I do not confirm it. I did not open the live Google sheet.

For the Lead: the question "which bench price is the game's" is answered. It is 4 pieces of thin dead wood in the crash world, and 12 sticks in the playground. The UI Designer's 4 is right for today's crash world. Which one it should be is still a choice.

---

## Older check

### Check: CRAFT-1, the bench and the first four recipes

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
