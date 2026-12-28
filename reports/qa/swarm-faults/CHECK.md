# Check: swarm faults, the cleaned sounds, fair deaths

**PASS WITH NOTES.** The three faults are found and fixed, with a line before and after for the sounds and the shot. The drawing change is the weak part.

Checked at `755fee438` on `survival/env-1`: `SWARM-FAULTS.md`, `gates.txt`, `siege_deaths.txt`, `RAID-CLOCK.md`, the code, and Coder 2's `facts_raid.txt`. I compared all 145 sound files with the old ones and with Sound's. I ran no Unity.

1. **"It draws less" is true in one of three places.** It is the page's first gap line.
   - Behind the camera: 422 to 404 draw calls. That is less.
   - In front: 456 to 459. That is the same.
   - Round him, 2-20 m: 423 to 456. That is more, and it is where a raid ends up.
   - The table shows it. The sentence does not.
2. **"The tracks in the snow are the bigger cost" holds only by draw calls, or with the machines far off.** Coder 2 also measured the time of the light, in ms at 2560x1440:

   | | Day | Night |
   |---|---|---|
   | Before a raid | 0.70 | 0.95 |
   | Tracks only | 1.07 | 0.89 |
   | 80 machines far off | 1.17 | 1.05 |
   | 80 machines | 1.51 | 1.25 |

   - By day 80 machines add 0.44 ms on top of the tracks. The tracks add 0.37.
   - At night there were tracks from the day before the test began, so that column cannot show what tracks cost.
3. **Measured with 80 machines only.** The raid's limit is 40. The page does not say it.
4. **Two fair deaths end with "GATE PASSED".** The UNPROVEN line is printed above it, but the last line and the exit code are green. Whoever reads only the last line will think the escape was seen.
5. **The second run is not the same test as the first.** The gate puts him back at the core with full health and warmth, and the machines stay where they are. The page says only "done once more from the core".
6. **"Not stuck" means he stood still for less than 2 s when he died.** The page does not give the number.
7. **RC11 shows one sleeper going on, not two.** Sleeper A went on from wave 2 to 3. Sleeper B had already finished all nine. `RAID-CLOCK.md` says "each went on where it had stopped". The code treats both the same.
8. **"Every swarm gate" leaves one out.** `MeasureGate` in `SwarmTools.cs` does not look for exceptions.
9. **The longest frame of the siege is not on the page:** 985 ms, in `gates.txt`. The cause is not given.

Holds up:
- Sounds: all 145 are the same as Sound's files at `f03fcd805`. Against the old ones each is only cut shorter at the end; nothing before the cut changed. No `.meta` changed.
- The sound exception: 4 before, 0 after. The two loops left sounding are quiet.
- The shot through a far machine: 0 of 43 before, 43 of 43 after. He cannot meet it in the old siege either: its limit is 80, and the fault needs more than 96.
- The bounds: no part sticks out, the closest 2.59 m from the edge.
- Five sieges passed. The one fair death is in `siege_deaths.txt`, and he had not stood still.

My four raid clock notes are closed. Number 7 above is only about the wording.

For the Lead: the 32 m squares cost 33 draw calls near him and save 18 behind him, with no gain in frame time that could be measured. Coder 2's scene must decide whether they stay on. Setting the size to 0 brings the old way back.

Not proved, and the page says so: Coder 2's scene, and how the sounds are to listen to.
