# Check: LD-FIRST-8, corrected after my send-back

**PASS WITH NOTES.** All six findings are answered, and the times to 300 m repeat.

Checked at `53e16f2a2`: the README, seed 1's maps and the script. I worked the times out again on seeds 1 to 3.

1. **The place of the wreck now differs between two pages.** This one says 8 to 10 minutes past the last gate. SYS-WRECK-2 says about 4. One of the two must give way before the director is asked.
2. **A stop half way does not give a day trip to the body and back.** From about 8 minutes past the gate I get 27, 20 and 24 minutes to 300 m and back. A day is 20. The README only promises a place to sleep out, so it is not wrong. The Lead should know it.

Holds up:
- From the crash to 300 m: 31, 30 and 28 minutes. From the first gate: 39, 31 and 21.
- The patrol, the open question about the closed line, and the lake on seed 2 are now in.
- Fault 2 says that the body was seen at 300 m on seed 3 only.

---

## Older check: LD-FIRST-8, the first two hours on the 8 km land

**SEND BACK.** The walking times near the crash hold. Two lines about the way to the Watcher are wrong, and the question to the director rests on one of them.

Checked at `379e4bc5f`: the README, the three maps, `first8.py`. I ran the script again on seeds 1 to 3: same numbers, and the maps match pixel for pixel. I read the fog on the Coder's branch (`1e017d397`). I ran no Unity.

1. **The Watcher's body does not show at 820 m.** The game's own log says "body not seen" there, by day, on seeds 1, 2, 3 and 7 (`reports/world/crash-watcher/facts3_seed*.txt`).
   - The body is fogged by the straight distance to each part of it (`WatcherBody.shader`). At 820 m along the ground its eye is about 1,200 m away.
   - Even at 300 m the body was seen on seed 3 only, not on seeds 1 and 2.
   - So "21 min" is the edge of the fog, not the first sight of it. The real walk is longer. This changes the table, fault 2, "10-13 minutes" and the white dot on the maps.
2. **"Past the gate" is not the first gate on seeds 1 and 2.** The 10 to 13 minutes start at the last gate on the first land. From the first gate to the 820 m spot I get 28.5 min on seed 1, 22.7 on seed 2 and 13.2 on seed 3. On seed 1 the first gate lies on the far side from the Watcher.
3. **So the pick for the director does not do what it says.** A wreck 3 to 5 minutes past the first gate is on the way to the Watcher on seed 3 only. It cannot mend fault 2 on seeds 1 and 2.
4. **The first night leaves out the patrol.** Decided 22 Dec: "A patrol of 3 to 5 comes" (`story-v5-rebel-crash`). The timetable has only hull, wood and fire for minutes 0 to 10.
5. **The closed cliff line is not decided.** All times use it. The README says "closed" but not that the director still has to choose. His older wish is a mountain foot he can walk up (`terrain-direction-12-14`).
6. **The ice fault leaves out seed 2.** On its second map the way to the Watcher also crosses a frozen lake.

Holds up:
- **The day fog is copied right.** I worked out the game's exact curve. `fog()` is within 3 points of it at every distance and height I tried.
- The sleeper lies 351 to 416 m out. The director decided about 400 m.
- The first trees at 100 to 130 m match the game's setting (`CrashWatchSettings.cs` 151).
- All shares of empty land and all empty stretches to coal and to the first gate repeat.
- The guesses are named, and the game's own trees and finds are said to be left out.
