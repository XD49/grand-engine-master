# Check: SLEEPER-1 step 3, the walk gate (cw30), 10 runs

**SEND BACK, the page only.** The ten results are true: 10 of 10 died and no core came home. But the page blames the Level Designer's sheet for water that is not on its way, and some numbers do not match the fact files.

Checked at `8ca10b18a` on `survival/sleeper-1`: the page, all 19 fact files, `CwProbeWalk.cs`, the game change, and the four stills. I did not run Unity.

1. **Con 4 is wrong about the Level Designer's sheet.** The sheet does not use the straight line. Its way to seed 1, place 1 bends west at the river. It says 19 m of ice and 0 m of open water (`sleepers_game_land_40.json`, field `way`).
   - The bot went into deep water at (18, 43). That is 16 m from the sheet's way.
   - The bot crossed dry at (2, 41) to (3, 59). That is 1 to 3 m from the sheet's way.
   - So on this crossing the gate supports the sheet. The code comment "the Level Designer checked that line" (`Go30`) is wrong too.
2. **The bot still leaves the sheet's way after the river.** Run 5 stuck on a bank at (28, 170). The sheet's way passes about 26 m to the east there. So run 5 does not show that the sheet's way is blocked.
3. **"It kills 12 to 21" is wrong.** Run 2 killed 5, with 71 rounds in the raid. The range is 5 to 21. "6 to 10 rounds a kill" also leaves run 2 out: it needed 14.
4. **"At thaw's end 27 to 40 machines are alive" is not what was measured.** Only run 9 of the ten reached the thaw's end, with 33 alive after the blast. The 27 is from run 1, which ended at thaw 0.92. The 40 is from the run home.
5. **The page leaves out how weak he is when the raid starts.** In all six runs that lit the fire, health was 23 to 37 and warmth 0 to 6 at that moment. The cold did part of the work before the raid. So these deaths do not measure the raid alone.
6. **"No other red line" is not true for the kept files.** `first_whole_loop` has three and `0800_run2` has one. Two of those three checks were then reworded and passed in run 9: the blast "frees him" became "blinds the Watcher", and wood "went on the fire" became "caught where he set it down". The page does not say so.
7. **Two of the four stills do not say that the clock was forced:** `1_at_the_sleeper` and `2_tree_felled`. The gate leaves the words out (lines 284 and 320). On the other two the HUD text lies over the words. The page does not name the stills.
8. **The night result is one run without the coat.** Con 2 does not say that; only the table does. Night with the coat was not tried.
9. **"At 08:00 and at 12:00 alike" is loose.** He arrives with 10 to 12 at noon, and with 2, 5, 12 and 13 at 08:00.
10. **Two things in the gate are not on the page.** It runs at a fixed 30 pictures a second of game time (`captureFramerate`), so it says nothing about real speed. And `coat_on_the_line.txt` is kept but not in the table.

**Holds up:**
- All ten ends in the table match the fact files.
- The gate uses the start line's own four switches, so the new body was tested. That closes note 1 of my merge check for this gate.
- I found nothing in the gate that heals him, warms him or gives him rounds. Its two other helps, given matches and a fire lit by the gate, were not needed in any of the ten runs.
- The core goes into the pack, and it lies on the snow after his death (run 9).

**For the Lead:**
- Your note says "LD's sheet wrong" about the water. For this crossing the files say the opposite, so the order LD-PLAY-MAP-3 may need a change.
- The cold by day: the decision is "No cold by day on low ground (once clothed)". The dead man's coat is +3, half of full clothes (+6), and the flat day is -6. So some cold with only the coat follows from the decided numbers. But the stills show -5 with the coat and no wind, not -3. The missing 2 degrees are not explained. Whether the coat alone counts as "clothed" is not decided.
- The approved road says "walls yes, winnable by day or dusk". The bot builds no walls. So the ten runs do not show whether the raid can be won.

**Not proved:** the core arriving home, the Watcher letting him go, feeding the fire (0 times in every raid), walls, night with the coat, sleepers 2 and 3, other seeds, and the old gates after this push. The page or the message says most of these; feeding is not named.
