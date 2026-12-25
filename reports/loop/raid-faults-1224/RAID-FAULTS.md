# Two raid faults from the join

Coder (raider), 24 Dec 2026. Branch `survival/env-1`. Run lines are in the two text files beside this page.

## 1. Life gate F, "three breaker deaths in a row": a real game fault, already fixed

- **Cause:** the breaker takes bare snow ground for a rock. It crashes after 0.0 m, stands up, and crashes again. So it never reaches him in round 3.
- **It needs the right slope.** That is why it is chance.
- **It is older than the join.** The join did not cause it.
- **The fix** is in `37a1c3e91` on `survival/env-1`. The join `beebf173b` does not have it.

| Code | F alone, 4 runs | Full gate | Crashes into bare ground |
|---|---|---|---|
| `14ab78a70`, before the join | 4 good | 1 of 1 good | 0 |
| `beebf173b`, the join | 4 good | 1 of 2 good | 8, all in the bad run |
| The join with the ground fix | 4 good | 2 of 2 good | 0 |

- Coder 5's three bad runs show the same: 5 to 8 crashes into bare ground in each, all in round 3.
- **Not proved by count:** two full runs with the fix are few. The strong proof is the slope test in ENV-1: 8 of 8 crashed before, 8 of 8 ran after.
- F alone never went bad. Only the full gate shows this fault.

**Line 2 (rifle into the clump, 0 killed)** went red once here too, in a join run where F was good. The old line needs a kill in a random crowd. `survival/env-1` already has a better line 2, with two machines standing in line. **Line 5 (the wall row)** went red once on `14ab78a70`. The join already has the newer line.

## 2. Siege line 5, the escape run: the bot, not the game

- **The bot ran blind, in one straight line.** When machines stood on that line, he ran into them and died.
- **On other lines he ran into a steep bank** (3.3 m high, 2 m deep) and stood there with W held.
- **Now he looks:** at the machines, at a charging breaker, and at banks. He gets no extra health and the machines are unchanged.

| The bot | Died on the way out |
|---|---|
| Blind, straight line (3 of 7 before, 3 of 4 on the join, 1 of 4 today) | 7 of 15 |
| Sees machines, not banks | 4 of 10 |
| Sees machines and banks | 1 of 10 |

- **The line can still go red.** The one death in the last ten was fair: two breaker charges. The bot does not dodge well and does not shoot on the way out.
- **I did not loosen the check.** If a red here should not stop a merge, a fair death could count as a measurement only. That is the Lead's call.
