# Check: ROOF-1, the hull as a roof over the fire (Coder 2)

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
