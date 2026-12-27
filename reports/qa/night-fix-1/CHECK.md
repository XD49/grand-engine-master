# Check: NIGHT-FIX-1, the axe mend (Coder 3)

**PASS WITH NOTES. The axe is mended and the night can be played. But the first clothes got much harder on seed 1, and the wake move is why.**

Checked at `978068266`, 27 December. I read the diff and Coder 3's logs of tonight and of 25 December. I ran no Unity.

**Mended**

- The axe on seed 1: "0 cm above the ground" (was -35). Start and Alt+R pass on seed 1 (`y_fb_1.log`). No picture.

**Faults, none stops the night**

1. **The bench has no wood near it now, seed 1.** On 25 December a lying tree lay 5.1 m from the bench, and that was enough wood. Tonight the bench stands by the hull, and the game sends him to a standing tree 139 m off. The rule looks for lying wood within 20 m of the bench (`ClothesTeach.cs`, `LyingM`). The bench moved 40 m. So the page's "possible cause, not shown" is too weak for this part. The bot froze dragging that tree back: warmth 63 to 1.
2. **The game says "the fire is dead" as he wakes.** It is in the log of every start and restart on seed 1 tonight, and the clothes gate read it as the line on seeds 1 and 3. It speaks of the old wake fire that was taken out (`LoopFeedback.cs`, `FireState`), while his hull fire burns beside him. The 25 December log does not have it. I did not see if it still shows once the black lifts in a normal start. It does not end the run: `runEndsWhenFireDies` is 0.
3. **The page is wrong on the seed 3 death gate.** It says "Facing his way out did not free him". The gate turns the camera toward the OLD wake spot by itself (`CwProbeRestart.cs`, 241 to 242), about 227 degrees. His way out is 207 degrees. So W along his way out was not tested.

**Now shown, seed 1**

- The bot walked out of the hull to the wreck and back in, by real keys. It was stuck 4 times inside the nose and got free each time.

**Not proved**

- The same on seeds 2 and 3. The wood pile walk. A look in a window.

---

## Older check

### Check: NIGHT-FIX-1, axe, bench and facing (Coder 3)

**SEND BACK for one line: on seed 1, the seed he plays, the axe is laid 35 cm under the ground surface.**

Checked at `972ad05f3`, 27 December. I read the diff against `81afdc34f`, the page and the run file. I ran no Unity.

**The fault**

- The log says of the axe on seed 1: "-35 cm above the ground". That is below it.
- Cause: `AxeTick` in `CrashWatchRig.cs` now takes the height from `StandY`. `StandY` starts from the coarse land height, not from the fine ground (`SurfaceHeight`) the axe lay on before.
- On seed 1 the fine ground is 35 cm higher there, so the axe goes under it. On seed 3 it lies 44 cm above, on a floor or bank.
- F can still take it: the reach is counted flat, and no line of sight is asked. But he may not see it.
- The mend: never lower than the fine ground. Proof: the same log line at 0 cm or more on seed 1.
- My limit: no picture was taken. The axe model's own height over the ground is not in the log, so a part of it could still show.

**What holds**

- The axe waits until the hull is laid, on a start and on a restart.
- The bench is placed round the hull place: 3.0 m from him on seed 1, open sky, 4.2 m from the hull fire.
- He faces his way out on seeds 1 and 3. The way to the pile is found on both.
- Start and Alt+R pass on seeds 1 and 3.
- Wind, fire and cold are not touched by this diff.

**Notes**

- The first patrol comes 45 s after he takes the axe, or 75 s after he wakes. With the axe beside him it can now come up to 30 s sooner than with the axe 40 m off. The page does not say so.
- The page gives the clothes gate red as "the bot froze". It leaves out two other reds: seed 1 "the cloth is on the standing tree", seed 3 "the cloth on him is gone once taken (3 -> 3)". Their cause is not known. The diff does not touch those parts.
- Not shown: a walk from the hull to the pile, on any seed. Seed 2 after this change. A look in a window.
- The death gate on seed 3 was still running.

---

## Older check

### Check: NIGHT-FIX-1, the mend (Coder 3)

**PASS WITH NOTES for his play tonight, on seed 1. I found nothing in the code or the runs that would break his play. No one has seen it in a window yet.**

Checked at `81afdc34f`, 27 December, park read to add 553. I read the code change, the page and the run files. I ran no Unity.

**The two faults**

- **Wind number after a restart: mended.** In all five runs, seeds 1 to 3, every restart and every end of Play puts back 6.0 m/s, and the next life starts from 6.0.
- **Old fire at the start: mended.** 0.0 kW burns at the old wake spot in every start logged.
- **But it is not "one fire".** A 24 kW crash fire burns 3.9 m from him on seed 1 (4.3 m on seed 2, 6.6 m on seed 3), next to the 9 kW hull fire. Other crash fires burn further off.

**Start and Alt+R**

- First black gate with Alt+R twice: passes on seeds 1, 2 and 3. The black stays 7.6 to 12.8 s after a restart.
- Death and restart by itself: the whole gate passes on seed 1.
- Seed 3 has one red. With W held toward the old wake spot he walked 1.0 m, wanted over 2 m. Coder 3 reads it as the gate's straight line, not the game. No run shows him walking out of the hull on seed 3.
- Snow blocks at the hull: my first point is answered. On seed 1 none are added with him standing there.

**The night, seed 1**

- At the hull fire, fed 5 pieces, his warmth stays 100 all night. Lowest feels-like +8.7.
- He was held in place, with patrols off and health held. The run is from before this last mend, which only takes away a fire 40 m off.

**Not proved**

- A fire never fed runs low. With the 24 kW fire so near, the night may be milder than the hull fire alone. No run shows it.
- An open fire in the starting zone after the fix.
- The HUD and the look in a window.

**He may notice**

- The axe lies 40 m from where he wakes, by the old spot.
- The bench help still points to the old spot and says "by the fire".
- He wakes facing the fire at 1.3 m, so W walks him at it.
- The low wind goes by where he stands, not by where the fire is.

---

## Older check

### Check: NIGHT-FIX-1, first read of the code (Coder 3)

**NO VERDICT YET. The code does the three parts the director agreed to. Do not update the laptop folder before point 1 is read in the run logs.**

Checked at `354f311f3` (parts 1 and 2 `7a047272c`, part 3 `354f311f3`), 27 December, park read to add 551. I read the code change and what uses it. There is no page and no run log yet. I ran no Unity. The decision is in `first-night-fire-and-shelter` (27 Dec late).

**Faults and risks, by reading**

1. **The last gap reading now runs with him standing in the hull.** `GapsFinal` runs as the black lifts and lays snow plugs in gaps round the hull. Before, he stood 38.7 m away, and the logs I looked at say "0 cells more". Now he stands at the hull place itself. The code's own note above `GapsLateTick` warns of this: with him 3 m from the hull the same reading found 159 more cells on seed 3, and closing them ran on to 234. `GapsLateTick` skips the reading within 10 m. `GapsFinal` has no such guard. The risk is extra snow walls round him at the start. The log line "CW gaps: the last reading of this life" gives the count. It is needed on seeds 1, 2 and 3, at the first start and after a death.
2. **The world's night wind may not be put back after a death.** `ZoneWindBack` needs the night scene to be alive still. When the scene is loaded again, the night scene can be gone before the rig. Then the shared settings keep the zone's wind. The balance sheet writes 6 again at the next start, so play is right while the sheet is on. The sheet then keeps the low number as the one to put back at the end of Play. The order was not run.
3. **The bench help still goes by the old wake spot.** `ClothesTeach.Offer` looks for a place round `SpawnAt`, "where he woke". No fire burns there now, and it is about 39 m from him. The text still says "the bench by the fire".
4. **The wind goes by where HE is, not where the fire is.** Past 600 m from the crash, a fire he left at the hull also gets the 6 m/s wind. Within 400 m, every fire gets 2 m/s.

**What holds, by reading**

- Part 1: he is moved in the same step that lays the hull night, behind the black. The black waits for a burning fire within 8 m of him, and the hull fire is that fire now.
- If no hull spot is found, he wakes at the old place and F1 still burns.
- Part 2: the zone's wind is never above the world's. The sheet's check rows still read the world's 6 m/s.
- Part 3: at 6 m/s a fire with no shelter keeps 55% of its felt heat, before 38%. At 2 m/s it keeps 82%.
- An older last good numbers file is not refused for lacking the new row.

**Not proved**

- That he lives through the first night with a fire fed a few times, and that a fire never fed runs low.
- First black, and a death with a new start.
- How it looks in a window.

**For the Lead**

- The ruling says "the ONE start fire". The hull fire is his start fire now, but Coder 3 says eight other crash fires still burn in the open. Is that as meant?
- The axe lies about 39 m from where he now wakes. Coder 3 names this too.
