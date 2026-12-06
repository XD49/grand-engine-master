# Tutorial unlock fix v01 (Systems)
Systems, Sun 6 Dec 2026. **PROPOSAL.** Fixes Coder 1's audit rows A7-A9 so steps 6-10 can be done in order.
- **No gifts:** the piles stay 12 / 6, and `start_belts` stays 14 (M1-11, Lead call).
- **Locks checked:** sys-tutorial (15 lessons with the objective line), First-10 trial (ignite_min_load 8, mine_time 0.8).

| Row | Fix | Why it's not easier |
|---|---|---|
| **A7** (the drill needs 20 mined + 9 bars; the pile has 6 ore) | **The one new line: step 6b "Mine iron ore ({n}/{goal})", goal 10**, between step 6 (coal 15) and step 7 (the ship). Mined 15 + 10 = 25 ≥ `unlock_mine_n` 20, so the drill unlocks during 6b. The 6 pile ore + 10 mined iron = 16 ore → ~12-16 bars after step 7's ship, which pays for the drill (9) with a few left for clips. **Step 8's text becomes "Craft a drill [Tab], place it on coal"** (a reword, not a new line) | Nothing is given: he digs the iron. It adds ~15 s of digging plus walking. `unlock_mine_n` stays 20 |
| **A9** (belts need 30 hand-fed; ~20-25 by step 9) | **Keep `unlock_carry_n` 30.** With 6b he feeds the pile (18) + the step 7 load (~12 coal + ~10 ore) ≈ **40 by step 9**. Bot check: if any run reaches step 9 with fewer than 30 fed, set it to 24 | No change to the knob; the iron step feeds it |
| **A8** (the inserter needs 20 belts placed; 14 given) | **`unlock_belt_n` 20 → 12**: below the shortest pinned run (13-14), so one drill line always unlocks it | M1-11 meant one drill line, then the inserter. 20 would force ~9 iron of crafted belts, with no step that says so |

**Also (from the same audit):** gate the J key (C6) on `BuildStamp.Dev`. A hidden 1 bar → 1 clip key silently eats the iron that step 8 needs. The clips hint "Make clips from bars" teaches clip-making after raid 1 instead.

**The check (PC1, tutorial bot, seeds 1-20):** steps 6 → 10 in order with no dead-end on any seed, and step 10 done by ~0:09 for the bot.
