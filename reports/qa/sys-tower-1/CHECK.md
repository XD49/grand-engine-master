# Check: SYS-TOWER-1, the scout tower's rules

**SEND BACK.** The counts are right, but the rules do not fit the tower Art built, and dead towers are counted as if their lamps burned.

Checked at `9df03b9df`, 27 December, park read to add 474. The page, the sheet and both scripts were read. Systems has a second round in work that is not pushed. I read that draft too, and say below what it already mends.

## Findings

1. **The page does not know Art's tower** (`333e47cac`, ART-SCOUT-1). The page's lamp turns all round and is blind only within 15 m of the legs. Art's lamp has ground hidden out to 51 m straight ahead and 115 m at worst, and the tall slab hides 84 degrees behind it. So the 40 s turn, the three passes and "sees him from any side" do not hold. *The draft mends this.*
2. **Dead towers are counted as lit.** `towers.py` gives all 18 towers a 150 m sight. On the 49 lands 256 of 882 towers are dead (29 %) and 190 are crippled (22 %). A dead one has no lamp. So "1.1 % of the land", "209 of 294 walks" and "46 against 20" all show more light than there is. *The draft still does this, as far as I read it.*
3. **The counts are for a clear day.** The Level Designer's page says fog is the usual weather (LD-DENSITY-1, line 69). In fog the tower sees 60 m, not 150. Section 6 does not say so. *Not in the draft.*
4. **"White belongs to the Watcher alone (decided)" is not decided.** Decided is that the Watcher's own light is white only (`the-watcher-idea.md`, line 45). Art's tower pictures show a white lamp, so the two pages disagree. *The draft mends the wording and asks the director.*
5. **A clash is missing: the flashbang.** Decided: the flash stuns everyone for about 2 s, the Watcher longer (`flashbang-escape-idea.md`). The page blinds the lookout, a machine, for 10 s. *Not in the draft.*
6. **A clash is missing: trees.** Decided: a blizzard and trees help hide him (`the-watcher-idea.md`, line 40). The page says land, a wall or a roof hides him, and trees are only named as left out of the count. *Not in the draft.*
7. **"He can see it from about 1.4 km, by the Level Designer's measure" is not measured.** It is the 41 m stack's 2.1 km scaled down to 27 m. It is size on the screen only. The same page says ridges hide things first. The game's own fog today is thicker than that on a clear day too. *Not in the draft.*
8. **Stair or climbing gear is missing from the clash list.** Art's tower has an open stair, the page asks for gear. *The draft mends this and asks the Lead.*
9. **"From zero that takes 100 s" is the longest case.** His number is seldom zero, and walking in the open adds 2 a minute by ATTENTION-1. So it is about 86 s from zero while he walks.

## Holds up

- Section 6's table, from Systems' stored files for all 49 lands: nearest tower, states, heights, walks, room, and 12 lands with a dead tower nearest home.
- The busy way: 46 against 20 of 174 walks, on seeds 2 to 29 and 31, as the page says.
- The sums: 3.3 s in the light, 138 s across, 64 to 75 s for the patrol, and 158 to 216 stamina from SYS-CLIMB-1's cost.

## Not checked

- I did not run the placement again from the land. My own run was too heavy for the PC while Unity was working, and I stopped it. So the counts are proved from the stored results, not from a second run.
- How many walks cross a working tower only. The stored files do not keep which tower was crossed.
- Nothing here was run in the game. Section 6 needs another count when the daughters move again.
