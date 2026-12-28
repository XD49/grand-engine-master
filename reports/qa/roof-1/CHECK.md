# Check: ROOF-1, the answers to the eight notes (Coder 2)

**PASS WITH NOTES. The line in `GroundRoof.Far` is right, and the notes on the page are met.** The ground snow is still not measured in the game, so it is not ready to merge.

Checked at `1b62f66ee` (code) and `bafe4d4c6` (page), 27 Dec, park read to add 474. I read the new line, both new tests, the walk and the page, and ran `hull.py` on the fourth night's log. I ran no Unity.

**The kept answer is right by reading.** The window has its new place before the catch-up asks. Two cells of one window cannot share a slot in the store. The covered cells are filled again in the same frame.

1. **The mend has a price that is not on the page.** An "open" answer given before a wreck has its collider now counts as known. Before, such a cell was unknown and was looked at first. Now it waits for the slow pass, which starts only when no unknown cell is left: about 35 s, longer after a jump. The 24 m square round him is not touched by this.
2. **The jumps may prove nothing about late colliders.** The walk jumps 45, 300 and 1000 m east. If no wreck or rock stands there, "0 under a roof now" is empty. Print how many cells were told roofed, and send one jump to a place with a known wreck. The jump back to the hull is one, if its land was unloaded.
3. **The two new tests and the walk are compiled, not run.** The page says so. The test for a moved ground asks the right things: the roof over its land, new land under a roof, new land beside it.

**Holds up**
- The ground's four tests pass, 360 of 361; the red one is the known pile, seed 1.
- Fourth night: my run of `hull.py` gives the page's table line for line. 7,571 looks while snow fell, 593 counts, none too long, 453 s. The two wrong numbers are taken back openly.
- The mouth walks, the 35 s, the 23 ms and the 0.16 ms are on the page as they should be.

**Not proved:** cost near and far in the game, the snow the wind lays in the hull, trees and rocks as roofs, stored wood in a walk.

---

## Older check

### Check: ROOF-1, the second runs and the two ground snow lines (Coder 2)

**PASS WITH NOTES for the second runs. The two granted lines in the snow code are right by reading, and may be built on.** The ground snow itself has not run, so it is not passed.

Checked at `fe8ead5ba` (runs at `eb63550f3`) and `28f32231b`, 27 Dec, park read to add 472. I compared the page with the fact files, and read the ground commit with `SnowField.cs`, `SnowRig.cs`, `DriftRules.cs` and `GroundData.cs`. I ran no Unity.

## The two lines

- **`SnowField.CatchUp`:** right. The cell counts as up to date and no snow lands. Snow that fell while the roof stood does not come later.
- **`DriftRules.FallRow`:** right. It stops falling snow only. The wind and the sliding of snow are not touched.
- With both fields null the code does what it did before.
- The covered cells are filled after the snow has moved its window, and the next step comes a frame later. So no step uses the old place of the window.
- The answers are kept by their place in the world. The ground moves its origin and the land stays, so the key is right by reading.

## Notes on the ground commit

1. **The move of the ground's own window is not tested.** The third test moves only the drift window. Add one with `Data.Shift`.
2. **Land that comes in new gets all the snow since the start in one go.** The roof is asked at that moment only. If a wreck or rock there gets its collider later, all that snow lands under it. The order in the game is not checked.
3. **The jump of the window can be worked out.** 14,400 looks at 1.6 us are about 23 ms in one frame. Near built wood it is more. Measure it.
4. **An answer from the catch-up is thrown away.** The same cell then counts as open in the window until it is looked at again.
5. **Past the 24 m square a changed roof takes long to be seen.** The slow pass does at most 16 cells a frame over about 33,900, so about 35 s at 60 frames a second. Say so on the page.

## Notes on the second runs

6. **The fourth night has no file.** 9,515 looks, 603 counts and 453 s stand only on the page. Nights 1 to 3 have their files.
7. **The first mouth walk without the mend was not really right.** It said 184 s and 168 were left: 9.5 % too long, just under the 10 % rule. So all three walks without the mend said too much (16, 45 and 60 s), and the two with it 7 s too much and 2 s too little. This speaks more for the mend than the page does. It is still two walks.
8. **"At most 0.12 ms" for stored wood uses the mean price of a look.** In the worst frame a look cost 8.0 us (0.951 ms / 119), so 20 looks are about 0.16 ms.

## Holds up

- 226 of 227 tests; the red one is the known pile, seed 1, log 16.
- Lean-to: 16 of 16 squares at all four turns.
- Lean-to over a big fire: 0.052 ms mean, 0.951 worst. In the open 0.018 and 0.434.
- Stored wood: 180 g beside the roof, at most 0.03 g under it. 5,000 squares known, none lost, at most 20 looks a frame.
- Mouth: 0 of 168, 38 of 204, 0 of 167, 0 of 157.
- My older notes on the price of a look, the kept answers, the sheltered fire and the 5 s rule are answered.

**Not proved:** the ground snow in a run and its cost, wind-laid snow in the hull, stored wood in a walk, trees and rocks as roofs, the merge.

**For the director, already with the Lead (add 472):** with the hull's roof two branches lasted to dawn in 2 of 4 nights.

---

## Older check

### Check: ROOF-1, the first runs (Coder 2)

**PASS WITH NOTES for the fire part as a finding. Not ready to merge.** Under the hull the falling snow no longer takes heat from the fire. Two tests were red, and the mend for one of them has not run. Stored wood is built and not run. The ground is not built.

Checked at `57495031a` (runs at `399ce7671`), 26 Dec, park read to add 447. I compared the page with the stored walks, the cost run and the tests, and read `e28aa1d26` and `f1b1ce3f8`. I ran no Unity.

1. **One look costs up to 9 times more than the page says.** "About 1.6 us" is the look round the hull. The page's own cost run gives 4.9 us in the open (0.0171 ms x 1048 frames / 3671 looks) and 14.4 us with a lean-to of 21 pieces (0.1195 x 729 / 6040). The cost comes from asking every built piece, so it grows with what he builds. The smoke section uses 1.6 too. `e28aa1d26` should lower it; not measured.
2. **Stored wood: the memory of answers is emptied all at once.** Answers are kept for 4,096 squares and never removed one by one; past that all are dropped (`GridWoodSnow.cs:95`). Stored wood then counts as "no roof" until it is asked again, at 20 looks a frame. With little wood that is a moment. With more than 4,096 squares of wood it would come back again and again, and wood under a roof would gather some snow. The world in the cost run had 91 to 103 pieces, so not today. The test has 12 pieces and cannot show it.
3. **"In a calm" at the hull's mouth is a blizzard outside.** The log says Blizzard at that fire. Point 2 of the page should say "sheltered". The wind at the fire is not in the stored files.
4. **"Over 10 % too long" is counted with 5 s more on top** (`facts/hull.py`: 1.1 times and 5 s). The page does not say so. It changes nothing for the hull walks, where the worst is 3 s.
5. **The three walks before and the three after are not the same nights to the second.** Wood came up to 20 s apart. The table of two branches shows a clear step, but only three walks each, and the page says that the right column is a count, not a burnt fire.
6. **Notes of the older check:** 1 (breaker, raider) settled by the run. 2 and 3 settled. 4 (stored wood) built, not run. 5 (ground) open. 6 (merging without the words) described on the page, not tried.

**Holds up:**
- Blizzard: the snow took 0.27 to 0.29 kW of 4.0 to 4.3 before, 0 after, with every hot part told as under a roof.
- 1,795 counts after the last wood, none too long by that rule, worst 3 s; short by up to 87 s.
- Mouth: 72 of 210 too long, worst 270 s said and 210 left.
- Tiles: 9 of 13 parts, 0.06 against 0.58 kW, 235 s against 133 s; 0.36 s after the fall no part counts as under them; 131 s said, 82 s real.
- Three sleepers asked: 5 to 9 of 36 points at 10 cm, none from 30 cm.
- By reading, the lean-to mend closes gaps up to 35 cm, and its test now turns the lean-to four ways.

**Not proved:** both mends since the runs, the new cost, stored wood, the ground, how much snow the wind lays inside the hull, the merge.

---

## Older check

### Check: ROOF-1, the hull as a roof over the fire (Coder 2)

**26 Dec, decided after this check (add 425): the roof is a world rule for fire, stored wood and ground.** "Yes.. and that is how roof work everywhere". So notes 4 and 5 are no longer picks. They are owed work, and stay open until it is built and shown. The present runs test the fire part only.

**Test read at `2e58fa1c9`, 26 Dec: not run, no verdict.** It can show whether a sleeper is a roof. My sleeper line below is too wide: it holds on level ground only. The box is 3.6 m wide and its bottom is level, set from the height at its middle. Where the ground falls more than 0.1 m, or a fire has melted down into the snow, the wood can lie under the box, and then the sleeper would count. So all sleepers in the world should be asked, not one.

**Read again at `d759f68ec`, 26 Dec: still no verdict, no run yet. Note 1 is mended by reading:** anything with a rigid body or that the gun can hit is no roof. The new run tries a real breaker and a real raider box. The mouth and grid runs now also print the heat the snow takes with and without the roof (note 3). The sleeper box has neither mark, but it starts below the snow (`SwarmSleeper.cs:151`), so wood beside it lies inside the box and a ray from there should not meet it. One case in the same run would show that.

**No verdict yet: the code is read, nothing has run.** The rule fits the director's decision. One fault to mend before the runs: a machine over the fire counts as a roof.

Checked at `71eb0f6e3` on `survival/roof-1`, 26 Dec, park read to add 422. I read all seven changed files, and the hull, the raid machines and the snow ground they touch. It is compiled outside Unity only, says Coder 2.

1. **A breaker over a fire is a roof.** The code's comment says a monster is no roof, but it knows a monster only by an Animator or a CharacterController on the collider or above it (`GridWoodSnow.cs`, `Still`).
   - The breaker has neither: a plain box, 2 m by 3 m, from 0.6 m up (`SwarmBreaker.cs:94`).
   - The raiders' hit boxes have neither too, and their bodies are kinematic, which the rule accepts as still (`SwarmRig.cs:1052`).
   - Then the fire takes no snow, and a count made in that moment says too long.
   - The test for a monster gives the slab an Animator, so it cannot find this.
2. **The tests for 2 and 4 branches half under the edge cannot show the snow's part.** In the stored fire tests such piles burn 225.1 s with or without snow. They prove only that each part is asked for itself. The single branch carries the rest.
3. **The grid roof run and the mouth run use two branches too.** The burning time alone may not show whether the roof worked. Each needs the same fire without a roof, or the heat the snow takes from each part, beside it.
4. **Cold wood under the hull still gathers snow.** Only wood that burns, glows, or gets heat is kept free. The decision speaks of a fire, so this is no breach. It is a pick, and it belongs on the page: spare wood in the hull is snowed on.
5. **The snow on the ground is unchanged:** it has no rule for a roof, so it still settles inside the hull. In the three hull walks it never covered the burning wood. After a fire is out it can.
6. **The branch stands on FIRE-WORDS-1.** Its words stay out of the play branch for now, so ROOF-1 cannot be merged there alone as it is.

**Holds up, by reading:**
- The hull can be met from inside: its collider has faces on both sides. The ray leaves out triggers.
- Built wood counts, loose wood does not. A built piece is no roof for itself.
- The fire and its count ask the same function, on the live world.
- Wind, cold and slow drying are untouched, as the decision says.
- The answer is kept 0.5 s, so the words can lag about 1.5 s when a roof goes, plus the count's own time.

**Not proved until the runs:** the map of the hull, the mouth fire, the grid roof and its fall, the three night walks, the cost, and every new test.

**For the Lead:** Coder 2's picks: bare poles keep snow off in strips, gaps under 25 cm count as closed, and point 4.
