# Check: SYS-RAID-DAY-1, can he live through the first sleeper raid?

**PASS WITH NOTES.** The sums repeat line for line and the constants I looked up match the code. One column of the fight table is wrong, and the bot count mixes old bots with the good one.

Checked at `e04a45f2d`: the page, the sheet, `sums.py` run again in a copy, the code at `1e017d397`, and the bot logs on `survival/env-1`. I ran no Unity.

1. **The column "If he then stays and shoots" leaves out new waves.** In the code the beat starts again 10 s after the thaw if the core is still in the ice and the fire burns. At full thaw that is a wave of 16 every 3.5 s, up to 40 alive (`SwarmSleeper.cs`, `blastQuietS` and `Every`). `sums.py` sends nothing after 120 s. I added those waves and ran 150 fights a row:
   - 70% hits, on the snow: **0% live, not 46%.**
   - 70% hits, on the two-high stand: 0% live, not 98%. That number is only in `sums_out.txt`.
   - 30% and 50% hits: no change.
   - If he has already taken the core, no new wave comes, and the old numbers stand. The page should say which one the column means.
2. **"18 of 24 got away" adds four versions of the bot together** (weak point 3, and the sheet).
   - Blind, straight line: 3 of 4 got away.
   - Sees machines: 6 of 10.
   - Sees machines and banks: **9 of 10.**
   - The raider coder's page `RAID-FAULTS.md`, in the same folder as the log, says the early deaths were "the bot, not the game". The page does not mention it.
3. **So pick 3 rests on the wrong count.** It says to put the run out first on the bug list "because that is where the bot dies". The newest bot died once in ten, to the breaker. The danger in the first 10 to 20 s is still real.
4. **The page answers "at dusk: no", and the approved card says day or dusk.** Card sleeper-road-1 was approved today with "winnable by day or dusk". The director added: "Player shouldnt plan a siege at night anyway. Doing that should be very hard." This is for the Lead, see below.
5. **The bot siege has no source on the page.** The two numbers are in `reports/loop/swarm-faults/gates.txt` (77) and `reports/loop/watch-raid-clock/gates.txt` (69), on `survival/env-1`.
6. **The clock is a little too strict.** The page has him run the first 150 m in 45 s, but the cold sums walk all 400 m. Running that part saves about 25 s, which is 15 minutes on the game's clock.

**Holds up:**
- All nine waves, their times and sizes, worked out again from the code's formula: 84 machines, the last two at 112 and 118 s.
- One breaker, with wave 8. The blast at 8 and 16 m. 10 s of quiet. No new machines once he carries the core.
- Bites, tickets, the breaker's 45 health, the rifle, the climb over 1.5 m, 3 sticks a wall. Two big trees give 96 sticks.
- The deaths in the bot log: 6, between 11 and 29 s, two to the breaker.
- The clock times of the cold table.

**For the Lead:**
- Is "winnable at dusk" only the fight, or also the way home? On these sums he wins the fight and then freezes, in all three sets of clothes, when he lights the fire at 19:00.

**Not proved:** how often a player hits, the turn time, and how much of the fire's warmth reaches him. The page says so. Nobody has played this raid at 400 m from home.
