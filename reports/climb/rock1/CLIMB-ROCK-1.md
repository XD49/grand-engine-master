# CLIMB-ROCK-1: Art's crag, bare hands, in the climb playground

Six tries from each side, by the bot, on the game's own climbing. Numbers: `gate.txt`, `gate_search.txt`.

**Newest: the jump's catch is repaired, and all numbers here are from the run with the repair.**

## Weak points first
1. **The top is never reached: 0 of 12.** The search finds no way above 9.0 m. The next ledges, at 9.0 and 9.6 m, stop him.
2. **The find's ledge (8.8 m) is reached in 3 of 6 tries from the front and 4 of 6 from the left.** Before the repair it was 4 and 4. One try fewer may be chance; I did not look for a cause. All five failures are tries where he got stuck, not falls.
3. **He sticks at small steps.** The worst places are 0.3 m, 0.8 m, 0.9 m and 1.7 m up, close to the foot, and 7.1 m up on the lumps. He stands under half a metre from the next stone, and neither W nor Space brings him there. The causes are in `../speed1/CLIMB-SPEED-1.md`.
4. **The lumps' top is reached in 3 of 6, and those end at 9.7 m.** Before the repair: 1 of 6. The highest place the search knows is 10.2 m; within 1 m of it counts. The three that fail all stop at 7.1 m, where the walk holds him.
5. **Fewer ledges than Art's test says.** Art's model test reaches 41 of 51 ledges. The game's search reaches 29 of those and no others.
6. **Stamina never matters here.** It stayed at 100 in every try, so this crag cannot test the rule of a resting ledge every 10 m.
7. **These numbers are worse than the ones I gave before** (find 5 of 6 and 4 of 6, lumps 3 of 6). Those were made with a fault in the walk rules, since repaired.
8. **It is a bot.** A player may find a way that it does not, or stick where it does not.

## The repair of the jump's catch
- **What was wrong.** On the ground the game reads the ledge about 2.25 m up and jumps for it. In the air it read the rock again, half a metre higher and up to 0.44 m closer, met other stones and refused the ledge ("steep slope", "too thin", "blocked").
- **What he does now.** He keeps the ledge that he jumped for. The look in the air still goes first. If it has refused by the top of the jump, he takes the kept ledge, but only when it is still there, within his reach, at most 0.3 m to the side, and he faces it.
- **The same grid of 27 places twice, in one run** (`gate_catch.txt`):

| | The ground promised the ledge | He got up | By the jump's own catch |
|---|---|---|---|
| Repair off | 20 | 3 | 1 |
| Repair on | 20 | 20 | 20 |

- In the tries of the gate he missed that jump 53 times before, and not once now.
- **The ledge is looked at again for room** (added after the Checker's note). In a third pass a block is put on the ledge while he is in the air: he refused it in 20 of 20 and stayed down.
- `catch_1` to `catch_3`, from the side, no fog: 20 frames after the catch (a), 45 (b) and 100 (c).
- **The pictures do not show that the movement looks right.** They show that he gets up. In (a) and (b) no hand is seen gripping the edge and he is bent double. The rifle stands off his back. In (c) he is on his feet, but his head is out of the picture.
- **It is on by default.** The switch is `catchKeep` in the climb settings.
- **A machine standing on the ledge is not noticed.** He walks through every machine, and the room check passes what he walks through. Only solid things like a block stop him.
- **Not tested:** a ledge taken away while he is in the air, and a player's hand.

## The pictures
- `pic_*_front25` and `pic_*_left25` are from 25 m, `pic_find` is at the find.
- They are in clear air, not in the approved white day with fog.
- The old climbing wall that was declared void stands in the back of three of them. It is not part of this.
- `crag_*` are the sheets of each try.
- **The camera goes into the rock or the snow** in some of them (second picture of `crag_front_3`, `crag_front_4` and `crag_left_1`). A player would see that too. It is not repaired; the camera is not part of this job.

## Checks
- The crag gate is red, 3 lines: the search stops at 9.0 m, and the top is not reached from either side. That is the finding, the same as before.
- The full climb gate PASSED on the repair (`../runs/climb_gate_catch_repair.txt`), and again with the room check and the leg fix (`../runs/climb_gate_final.txt`). `../gate_full.txt` is from older code.
- The crag tries and the search above were not run again after the room check and the leg fix. Only the catch grid was.
- **The older climb gate (ANIM-2) is red with 65 lines.** I ran it with the repair off and on: the same 65 lines, word for word (`../runs/anim2_gate_catch_on.txt` and `_off.txt`). The list saved in the repository has 54, from older code; I have not traced the difference.
