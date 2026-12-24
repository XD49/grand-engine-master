# CLIMB-ROCK-1: Art's crag, bare hands, in the climb playground

Six tries from each side, by the bot, on the game's own climbing. Numbers: `gate.txt`, `gate_search.txt`.

## Weak points first
1. **The top is never reached: 0 of 12.** The search finds no way above 9.0 m. The next ledges, at 9.0 and 9.6 m, stop him.
2. **The find's ledge (8.8 m) is reached in 4 of 6 tries from the front and 4 of 6 from the left.** All four failures are tries where he got stuck, not falls.
3. **He sticks at small steps.** The worst places are 0.3 m, 0.8 m and 1.7 m up, close to the foot, and 7.1 m up on the lumps. He stands under half a metre from the next stone, and neither W nor Space brings him there.
4. **The lumps' top is reached in 1 of 6, and that one ended at 9.7 m.** The highest place the search knows is 10.2 m; within 1 m of it counts. Five tries end between 1.4 and 7.1 m.
   - **The most common failure of all: the jump and catch from 3.3 m to the ledge about 2.25 m higher. Missed 53 times, made 7 times.**
   - **The catch is wrong, not the finder.** The ledge is real: he stands on it after each good catch. On the ground the game reads it and jumps for it. In the air it reads the rock again, half a metre higher and up to 0.44 m closer, and refuses it. All 17 misses of the test below end on "steep slope", some after "blocked" or "too thin".
   - I tested it from a grid of places under that ledge (`gate_catch.txt`): the game promised the catch 20 times and made it 3 times. The good ones start 3.1 to 3.2 m in, but most from there missed too; nothing closer to the wall worked.
   - Two of the three good ones read "caught in the air 0". That number counts only the catch that belongs to the jump, and there it was refused, as in the misses. He got up by another start, from about 0.4 and 0.5 m over the ground, which the test does not count. So **the jump's own catch worked 1 time in 20.** Which start it was, I did not measure.
   - A likely repair, not built or tested: the catch keeps the ledge that the ground read found, instead of asking again. That is in the climb's own code.
5. **Fewer ledges than Art's test says.** Art's model test reaches 41 of 51 ledges. The game's search reaches 29 of those and no others.
6. **Stamina never matters here.** It stayed at 100 in every try, so this crag cannot test the rule of a resting ledge every 10 m.
7. **These numbers are worse than the ones I gave before** (find 5 of 6 and 4 of 6, lumps 3 of 6). Those were made with a fault in the walk rules, since repaired.
8. **It is a bot.** A player may find a way that it does not, or stick where it does not.

## The pictures
- `pic_*_front25` and `pic_*_left25` are from 25 m, `pic_find` is at the find.
- They are in clear air, not in the approved white day with fog.
- The old climbing wall that was declared void stands in the back of three of them. It is not part of this.
- `crag_*` are the sheets of each try.
- **The camera goes into the rock or the snow** in some of them (second picture of `crag_front_4` and of `crag_front_6`). A player would see that too. It is not repaired; the camera is not part of this job.

## Checks
- The crag gate is red, 3 lines: the search stops at 9.0 m, and the top is not reached from either side. That is the finding.
- The full climb gate PASSED on the same code (`../gate_full.txt`), with its known faults named in it.
