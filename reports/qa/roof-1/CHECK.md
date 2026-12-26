# Check: ROOF-1, the first runs (Coder 2)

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
