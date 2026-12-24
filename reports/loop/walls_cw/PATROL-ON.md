# The attack on the box with the crash patrol ON

Branch `coder4/walls-cw-patrol`: my walls (`43f7f6095`) merged with `survival/sleeper-1` at `4a89f59e5`, which has Coder 3's swarm map fix (`aefe24ade`). Nothing was put on `survival/sleeper-1`.

## Cons and gaps first
1. **It is not a real sleeper raid.** The test set 16 machines down 24 m below the box. No fire was lit, no sleeper thawed, no breaker came.
2. **Only two runs:** the box begun downhill, 10 degrees, seeds 1 and 3, by day. The uphill box, 20 degrees and the time after midnight were not run with the patrol on.
3. **A fault showed in both runs, in the crash patrol.** Its first group came due 75 s after waking, while he was at the sleeper.
   - The log says "0 of 3 on route A": none of the three appeared.
   - The swarm's goal jumped back to the crash, 371 m (seed 1) and 402 m (seed 3) away.
   - The 16 machines kept attacking him anyway.
   - From the code, not tested: that first patrol is then counted as sent and does not come again.
   - In real play he must be within 90 m of a sleeper when it comes due. On seed 1 that is about 274 m in 75 s at most, 3.7 m a second, so I expect it to be rare. During a real raid this code does not run.
4. **No person played it.**

## Result
**The attack works with the patrol on.** The game itself put the swarm's map round the sleeper. My test did not touch the map or the goal.

| | Seed 1, patrol ON | Seed 1, OFF | Seed 3, patrol ON | Seed 3, OFF |
|---|---|---|---|---|
| Map's middle from the box | 17 m | on the box | 35 m | on the box |
| First wall broken | 21 s | 20 s | 18 s | 16 s |
| First bite | 26 s | 23 s | 22 s | 22 s |
| Pieces down | 6 of 17 in 41 s | 8 of 17 in 40 s | 5 of 17 in 38 s | 6 of 17 in 36 s |

- The OFF numbers are from [WALLS-CW-2.md](WALLS-CW-2.md), the same downhill box, one run each.
- **The goal jumped about 22 s into both attacks.** So the first broken wall was measured just before the jump. Seed 1's first bite and the "pieces down" of both seeds were measured after it. Seed 3's first bite fell at about the same moment.
- With one run each, the small differences prove nothing.
- Nobody bit him before a wall was down. No machine sank into the snow. 0 errors logged in both runs.

## How it was run
- `LoopTools.WallsWorldGate -wallsSeed 1 -wallsPatrol`, and the same with seed 3. The new switch `-wallsPatrol` leaves the patrol on and ends the run after the attack.
- Forced: his position, the 16 machines, the clock (13:00), his health and warmth.
- Only the test file changed. No game code changed.
- My very first run started the wrong test and built no box. It is not counted.

| | |
|---|---|
| ![](patrol_on_s1.png) | ![](patrol_on_s3.png) |
