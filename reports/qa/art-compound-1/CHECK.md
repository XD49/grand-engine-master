# Check: ART-COMPOUND-1, the five page mends (c68ed88d1) (Art)

**PASS.** All five notes of my last check that asked for a page change are mended, and the new lines match what I ran. Text only, 27 Dec.

---

## Older check

### Check: ART-COMPOUND-1, fifth version: modules that connect by rule (Art)

**PASS WITH NOTES.** What the Lead ordered is there: a rule in plain words, three variants of three stations, three mixed layouts, eye views. Every number I ran comes out. My nine notes on version 4 are mended.

Checked at `33fb5bb9c`, 27 Dec, park read to add 461. I opened the 13 new pictures. I ran `joints.py`, `variants.py`, `compound.py` on seeds 2, 12 and 22, and `count.py 2`. Nothing was run in the game.

1. **"Any two fit in any order" is wider than the rule.** By the page's own table the loading yard has doors at its back only. Product hall, casting hall and melt house must follow each other. Pipe ends are kept only at the loading yard, the breaking yard, the power house and the melt house (`joints.py`, `PIPE`); the table does not name them.
2. **1,156 door places counts some twice.** 361 of them are the same doors again with a neighbour's work inside. Without the repeats it is 795. No fault in either.
3. **The test does not cover all seven joints.** It tests the door, the room behind it, the pipe end, and the rail for the loading yard. The hot end, the covered way and the yard hood are not in it. They are only tested when a layout is built.
4. **The number of blocks that fall is tried at three places on each side, not at all 1,156.** The worst is 12, at loading yard A. That is exactly the limit Art set, so there is no room left there.
5. **Melt house A breaks the 3 m rule by itself.** `variants.py` finds 26 blocks that hang too far out in it, and none in the other eight variants. The clean-up takes them away later. Weak point 22 gives the clean-up's totals, not that one hand-made module causes some of them. The 7,015 blocks in the table include the 26.
6. **The states and the fortress are still version 4.** The page says so. Crippled and dead have no picture with the new variants.

## Holds up

- Seeds 2, 12 and 22: variants, stations left out, wall box, blocks, walks (259, 255, 200 m) and cleaned-up blocks (68, 79, 56) are the same. No fault.
- The three together show all nine variants, as the page says.
- Seed 2: triangles 223,922 as drawn, 109,708 merged, 215 chunks.
- All nine variants: size, top, blocks and triangles.
- The boss room picture now shows the room, its ceiling and its beams.
- Every fog that was changed is written on the page. The numbers in the scene scripts fit it.

## Not checked

The 40 seeds, the 26 not run again, the 1,629 thrown away, the times, the 26 % seen from a door, the states on seeds 2, 12 and 22.

---

## Older check

### Check: ART-COMPOUND-1, fourth version, with the machine beam of ART-KIT-2 (Art)

**PASS WITH NOTES.** All five things Art asked me to count again come out. One picture does not show what the page says, and changed fog is no longer written on the page.

Checked at `09468f4c0`, 26 Dec 2026, park read to add 449. I opened all 20 pictures. I ran `fortress.py` on seeds 1 to 12, `bite.py 1`, `states.py` on seeds 1 to 3, `count.py` and `order.py`, and three counts of my own. Nothing was run in the game.

1. **The boss room picture does not show the boss room.** `eye_boss_room_seed12.jpg` shows a yard between two high walls, with open sky, a saw-toothed roof and a stack behind. There is no ceiling and no beam in it. So the ceiling is proved by the script's test only, and by no picture.
2. **The page does not say that the fog was changed.** `fortress_scene.py` lines 111 to 113 use half the usual fog for every fortress view at eye height, and almost none from the side and from above. The view of a compound from above has almost none too (`compound_scene.py` line 107). The third version wrote this under each picture. The rule is that anything forced is written with the still.
3. **So "depth on the white day" is not shown for a normal white day.** The line stands at the top of the page as something new. The script's own remark says the top does not show in the usual fog.
4. **Weak point 10 is too mild.** It names two seeds where the melt house is not the deepest place. By the same runs it is six of twelve: the watch house on seeds 2, 5, 8 and 11, the power house on seeds 4 and 9.
5. **Weak point 15 does not match the code.** It says the work of a left-out station is not drawn in the neighbour. `stations.py` has it (`BREAK_in`, `STORE_in`, `COLD_in`), and both the compound and the fortress build it. One of the two is out of date.
6. **The blocks taken away before the test are not on the page any more.** The fortress build removes 90 to 168 blocks that hung out too far, 110 on seed 1. The third version said its number. "Nothing hangs in the air" is true after that step.
7. **The beam rule on the page leaves out two things the code allows.** A beam may rest on a wall that another beam carries: 25 beams on seed 1 do. And 3 of 1,033 beam runs on seed 1 have one end that does not rest on a standing block. They pass as an ordinary overhang of up to 3 m. Systems has not taken the rule in, as weak point 20 says.
8. **"816 orders" and "39 different daughters" count different things.** The 816 leave out which links are yards, and the 39 count it. Without the yards, seeds 1 to 40 give 33 different orders.
9. **Two differences from SYS-LANDMARKS-1 version 4 are not in the weak points.** Systems says half of a crippled one's lamps are dark. Here 28 of 41 lamps, eyes and ears are out on seed 1, 32 of 40 on seed 2, and 23 of 38 on seed 3. Systems also has a second kind of dead one: shut down, tidy, gates closed. Only the beaten kind is drawn, and the page does not say so.

## Holds up

- **Beams:** the longest is 15 m on all twelve seeds, so none breaks the 16 m limit. Nothing hangs out more than 3 m.
- **Lone posts:** at most 4 m on all twelve seeds. Posts with a neighbour were also counted: none stands more than 1 m past its neighbour.
- **Bite, seed 1:** 91 stretches, the middle one drops 207, the worst 1,088, and 56 blocks to get through. Systems' 125 for the old posts is quoted correctly.
- **States, seed 1:** cold stations, holes, breaches, dark lamps and block counts match. Seeds 2 and 3 also end with no fault.
- **The change after the twelve runs:** on the final code seeds 1 to 11 need 0 to 3 throws, and seed 12 needs 12. All twelve end with no fault.
- **Tables:** blocks, triangles, chunks, terrace heights and walks match for the three fortresses and the five compounds. There are only two sets of terrace heights in twelve seeds, as said.

## Not checked

- The 40 compound layouts, the 1,774 thrown away, the 23 % and the build times.
- The walk from the low flap and the smallest circle, which Art did not count again either.
- The bite on any seed but 1.
- Park add 445 (connection rule, variants of three stations, mixed layouts) is a later order and is not in this version.

---

## Older check

### Check: ART-COMPOUND-1, third version: the fortress on posts and steps (Art)

**Mends read at `850252a7d`, 26 Dec: PASS.** Notes 1 to 5 and 7 are on the page with the right numbers. Note 6 is mended in the scene script, and all four new pictures were opened: the ground is bare earth under the floors, the rail and the gate steps. I did not run the scene again. Still open, and said on the page: the boss room's ceiling, the terrace depth, the lift, the drain and the heart test.

**PASS WITH NOTES.** The fortress now follows "posts and steps", and every number I ran comes out. The boss room's ceiling is a real open fault in both forms, and the page is honest about it.

Checked 26 Dec 2026: `28c43fe5d`, park read to add 429. I opened the four fortress pictures and the slope picture. I ran the fortress test, `extra.py`, `depth.py`, `count.py F` and the kit's `posts.py`, and four counts of my own. Nothing was run in the game.

1. **The boss room's ceiling breaks the 3 m rule in the compounds too, and the page gives no size for it there** (weak point 1). By my count about 250 blocks would fall in seed 1 and seed 2 and 240 in seed 3. In the fortress it is 1,262, as the page says. My two earlier checks missed this as well. The compounds' own test line, "Nothing hangs in the air", is not true until this is settled.
2. **Weak point 3 reads SYS-POSTS-1 too hard for most posts and too soft for some.** The mended Systems page (`4cde3d5e4`) says that columns side by side tie each other all the way up. So the piers of 2 x 3 blocks keep full reach at any height. The posts that break the length rule are the ones that stand alone. I count 78 of 2,045 columns. 75 are over 4 m, 63 are over 8 m, and the longest is 32 m.
3. **The other clash with Systems stays.** Systems asks for floors no deeper than about 7 m up the slope at 35 degrees, or blocks. The four terraces here are 18 to 35 m deep. The page names both ways out and has built neither.
4. **What falls when a post goes can already be said** (weak point 5). I took out 25 single columns one at a time: nothing fell in 18 cases, and at most 3 blocks. I took out 25 whole piers: nothing fell in 4 cases. For piers of up to 8 columns the worst were 108 and 100 blocks. One joined group of 63 columns took 537. This is the same 3 m rule, not a game run.
5. **The open space under the floors has no way up on foot** (weak point 4). With the three gates shut, no station is reached from the snow or from under the floors. Almost all of that space can be walked, 5,283 of 5,312 standing places. I did not count climbing or digging.
6. **The ground under the floors is drawn as snow.** It is decided that a roof keeps snow off everything under it, everywhere (park add 425). In `fortress_under_floors.jpg` and `fortress_scene.py` the snow runs on under the terraces, and the page does not say so.
7. **The build takes away 102 blocks before the test passes.** They are roof and wall pieces that hung out too far. For the compound this is rule 11. For the fortress the page does not say it.
8. **Three old notes stay open, now named as weak points 9, 10 and 11:** the lift, the drain against the breaking yard, and the heart test.

## The slope part of ART-KIT-2

- 25 new pieces, 248 in all, with triangles as listed. The six small buildings give the blocks, triangles and posts in the table, and all six are walked through.
- By the script every post foot stands at least 0.5 m deep.
- The weak points name what is missing: the import list, `place()`, a rebel stair, and bare rock.

## Holds up

- Blocks 68,877, posts 28,457 (41 %), longest 34 m, mean 14 m, 398 more posts under walls, wall 354 m, 177 chunks, and all triangle counts.
- The posts go in 0.69 to 1.62 m at the shallow edge. No foot is under half a metre, and none stands on another block.
- The walks: melt house 347 m, power house 391 m, 215 m from inside the drain. At most 4 % of the next station is seen.
- The test repeats with no fault. The ceiling is let through on purpose, and the page says so first.
- The title and the table now go by the ground. The row over 35 degrees is marked as the Lead's proposal.
- Changed fog is said for three of the four fortress pictures.

## Not checked

The compounds were not run again in full, because they did not change. The slag tip on the right wall was not counted again, as weak point 15 says.

## For the Lead

- Who settles the boss room's ceiling: more pillars, or a machine beam that reaches further? It changes the 3 m rule for machines, and it touches the compounds too.
- May the fortress keep terraces of 18 to 35 m on long piers, or must it be stepped as Systems asks?

---

## Older check

### Check: ART-COMPOUND-1, second version: compound and fortress (Art)

**Mends read at `ec6f87501`, 26 Dec: still PASS WITH NOTES. Notes 1, 2 and 8 are mended, and note 7 is on the page.** I ran `openings.py` on seeds 1 to 40 and the fortress, and its numbers hold. They replace my walks below. I started from a wide strip along the wall, and in the fortress partly inside the joining hall, so my walks came out too short. The right ones: low flap 165, 182 and 170 m on seeds 1 to 3, fortress drain 210 m, not 187. The slag climb beats the gate on 5 of 40 seeds, not 8. The flap beats it on 39, not 40. The circle is 251 to 320 m. Still open: note 3 (title), 5 (lift), 6 (drain and breaking yard) and 9 (heart test of the fortress).

**PASS WITH NOTES.** The tests and counts are right on all 40 seeds and on the fortress. But the slag climb line is still wrong, the ways in through the low openings are not told, and the choice by "low" and "high" daughter is out of date.

Checked at `f77e5b4d1`, 26 Dec, park read to add 427. I opened all nine pictures, ran seeds 1 to 40, the fortress test and the counts, and measured the walks and the slag tip myself. Nothing was run in the game.

1. **"It is a short way to the heart" is still wrong for the slag climb.** From its inner side to the inside of the melt house I count 223, 243 and 246 m on seeds 1 to 3. From a gate it is 220, 230 and 242 m. Over 40 seeds the climb is shorter on only 8. I counted walking only, not climbing over the melt house's own wall.
2. **The low opening is the short way, in both forms, and the page does not say so.**

| Way to the melt house | From a gate | From inside the low opening |
|---|---|---|
| Compound, seeds 1, 2, 3 | 220, 230, 242 m | 148, 176, 164 m |
| Fortress | 269 m | 187 m |

   The flap is shorter on all 40 seeds. The test "the melt house is the deepest place" does not try it, because its walker needs 2.4 m of height.
3. **The form goes by the terrain, not by low or high daughter.** The title says "the low daughter as a compound, the high daughter as a fortress". The director: "It depend on the terrain available" (`one-building-kit`, add 425). The table by degrees does follow him. Only the title is out of date.
4. **Building on slopes is now decided: posts and steps together.** The decision came four minutes after this commit (add 427), so it is late news and not a fault. The fortress has steps, but no posts. Its lowest terrace is cut about 17 m into the hill at the back. The Lead should say if that may stay.
5. **The lift does not stand over its start.** The shaft on the top terrace is about 65 m further up the hill than the frame in the loading yard. So it cannot go straight up, and no way between the two is drawn. Weak point 8 says only that nothing moves in it.
6. **In the fortress the drain leads into the joining hall's terrace.** Systems lets the scavengers in by the low flap to the breaking yard. Breaking is in the loading yard here, one terrace down and 70 m of walking away. The page does not name this.
7. **No compound fits a 250 m circle.** The long side is right at 240 to 256 m, but corner to corner the 40 layouts need 253 to 322 m. The Level Designer must know this before the next count. "About 250 m across" can be read as the side, so this is no breach.
8. **Coal and her finished part still have no route, and the page does not name them.** Weak point 14 names only the crates.
9. **The heart test is softer for the fortress.** It passes if the melt house or the power house is deepest. The power house is, at 313 m against 269 m. The page says "the same kind of tests".

## Your three places

- **One fortress, placed by hand:** true, and said first. Systems wants the order on the ground to come from the seed, so this and weak point 9 stay open.
- **The rule between flat and 35 degrees:** its rises are right (3.5 m at 10 degrees, 9.3 m at 25 degrees, for 20 m). Nothing shows that it works. It now has to agree with posts and steps.
- **The slag tip:** your guess is too low. I count at least 5.5 m of wall left above the slag, not 3 m. That is still over your own test's limit of 5 m.

## Holds up

- All 40 seeds end with no fault: 8 on the first full build, 268 thrown away, 266 for a pipe. At most 14 % of the next station is seen. The time was 9 to 208 s a seed with nine runs at once.
- The wall sizes now include the wall. The pictures' 100 m bar agrees.
- Blocks, triangles, wall lengths, sensors and chunks are right on seeds 1 to 3 and the fortress.
- The fortress test repeats with no fault, and the boss room is reached on foot.
- The 8 buildings are Systems' smallest plant, joined as Systems says.
- No written words stand in the scene, and no beam. The half fog of the view from below is said on the page.

## For the Lead

- May the fortress stay cut into the hill, now that posts and steps are decided?
- Does the 1.5 m opening stand against the 2.4 m rule? It is in both forms now, and it is the shortest way in.
- The Level Designer needs these sizes: 253 to 322 m corner to corner for a compound, 70 x 109 m for the fortress.

---

## Older check

### Check: ART-COMPOUND-1, the daughter as a walled plant (Art)

**PASS WITH NOTES.** The rules run and the counts are right. But the size in the table leaves out the wall, the slag climb is not a short way to the heart, and the director's 250 m is not on the page.

Checked at `d6876fe81`, 26 Dec, park read to add 424. I opened all six pictures, ran the layouts for seeds 1 to 40 and the block counts for seeds 1 to 3, and measured the wall and the walks myself. Nothing was run in the game.

1. **"Box round the wall" is the box round the stations.** The wall stands 7 m further out on every side.

| | On the page | With the wall |
|---|---|---|
| Seed 1 | 209 x 198 m | 223 x 212 m |
| Seed 2 | 158 x 204 m | 172 x 218 m |
| Seed 3 | 211 x 207 m | 225 x 221 m |

   The 100 m bar on the pictures agrees with the right column. "150 to 210 m a side" is short by the same 14 m.
2. **The size is decided, and the page still picks one.** The director: "Compound size 250" (`one-building-kit`, add 422). The Lead sent it to Art 13 minutes before this commit. The page says "A larger one adds only empty yard and wall". The rule itself stops at 215 m without the wall (`compound.py`, `plan`).
3. **The slag climb is not "a short way to the heart".** It lands in the lane behind the melt house, and no door opens there. On foot from its inner side to the inside of the melt house I count 371, 264 and 302 m on seeds 1 to 3. From a gate it is 238, 245 and 240 m.
   - The short way is the **low flap**: 180, 130 and 128 m from its inner side. The page does not say so.
   - The test for "the melt house is the deepest place" starts outside the wall and uses only the two gates. It does not try the flap or the climb.
   - I counted walking only, not climbing over the melt house's own 11 m wall.
4. **It does not match the Level Designer's count.** LD-DAUGHTER-BIOME-1 uses plots of 20 m and says: "If Art's stations are wider than 20 m, count again." Nine of the eleven are, up to 45 m. Also, 17 of the 40 layouts do not fit inside a 250 m circle with their wall. The widest needs 299 m.
5. **The walk does not follow the metal, as ordered.** The Lead asked for the spine of rail and metal first, and stations on it in production order. The rules place the walking order first and lay the pipes at the end. Weak point 2 gives the reason. It is the Lead's call.
6. **Three goods have no route, and only one is named.** Weak point 3 names the crates. Systems' list also sends coal to the power house and the melt house, and her finished part back to the loading yard. Neither is drawn or named.
7. **"Indoors and outdoors alternate on any way" is not met** on the way to the heart. Weak point 4 says so. No test looks for it.
8. **The low flap is 1.5 m high.** The Lead's rule is "nothing he walks through under 2.4 m" (add 317). The page names it as the one exception. Systems asks for it too, but no one has allowed it yet.
9. **Still owed, and not said on the page:** the fortress on a 35 degree slope, with its two views, its rule and its counts. It was ordered at 17:06, so this is late news and not a fault.

## Your four weak points

- **The order never changes:** true in the code, `CHAIN` and `SIDE` are fixed. Seeds 1 and 3 do look like mirror images. The director asked for a place "where we dont know what to see next", so this one matters most for him.
- **Power by pipe:** Systems says the power house stands beside the melt house, and her power goes by a cable. In the layouts it stands across the product hall from it, joined by a pipe.
- **The ring:** from above the melt house reads as an eight-sided ring in all three pictures. "No rings on buildings" is the rule, so it is the director's question.
- **The slag climb:** see note 3.

## Holds up

- All 40 seeds end with no fault, 11 on the first full build, 123 thrown away, 122 of them for a pipe. At most 9 % of the next station is seen.
- Blocks, shares, triangles, wall lengths, sensors and chunks are right on all three seeds.
- The wall, the rail gate, the loading yard, the lamps, eyes and ears are there. No written words stand in the scene, and no beam.
- The stations carry Systems' eleven names. The seconds on my machine were 5 to 63 a seed.

**Not checked:** the Blender file, how it looks with merged cubes, and any cost in the game.

## For the Lead

- Does the 1.5 m flap stand?
- May the man's way differ from the metal's?
- The Level Designer needs Art's real station sizes and the wall before the next count.
