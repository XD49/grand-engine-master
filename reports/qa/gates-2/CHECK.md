# Check: GATES-2 and FOG-CLEAR-1, second read (38098b605)

**PASS.** All my notes are answered in the page or with saved lines.

Checked at `38098b605` on `coder4/gates-2`: the changed page and the added lines, compared with the logs on this PC. It is text only; no game or gate code changed. I ran no Unity.

- Notes 1 to 4: the two extra red lines are named first, with "no cause". The three passes, the times (1710, 726 and 250 s) and the clear midday now have saved lines, and the logs hold the same.
- Notes 5 to 7: the twig above the snow, the clear night, and the bearing that is not always the upwind one are on the page.

**Still open, and the page says so:** no Loop run after the fog fix. The Loop gate and the One gate still fail. The axe swing (1 of 3) and the 87 slow frames have no cause.

**For the Lead:** Coder 4's three questions still wait: repair the gate, the rim's limit, and the drift marks.

---

## Older check

### Check: GATES-2 and FOG-CLEAR-1

**PASS WITH NOTES.** The causes and commits agree with the saved lines. But two red lines of the full run are not named, and three results have no saved line.

Checked at `394a458a7` on `coder4/gates-2`: the page, `loop_bisect_lines.txt`, `dusk_probe.txt`, both stills and the code change. I did not run Unity.

1. **Two more red lines stand in the full run, and the page does not name them** (`g2_loop_now_new`). One: the axe swing meets the hit pose in 1 of 3 contacts. Two: in 45 s of night at the fire, 87 of 1435 frames take over 50 ms, the worst 207 ms. The page says that the gate still fails, but explains only the stick, the rim and the catch. So repairing those three may not turn the gate green.
2. **"All three pass in a full run" has no saved line.** The three lines (matches, cobbles, haze) are not in the file. The file says itself that it holds the lines of the bisect.
3. **The time has no saved line either.** 1710 s, 726 s and 250 s stand only on the page. The seven blocked walks are there, and they add up to 450 s as stated.
4. **"CLEAR midday passes again" has no saved line.** The still shows 80-650 m.
5. **One twig does not lie on the snow at its ends today.** In the run `503da6119_c0_b1` its ends are 5.3 and 3.8 cm above the snow, and its middle is on it. Today's check passes it. A check at its own ends, as question 1 proposes, would read this one differently. The page does not mention it.
6. **The fog fix changes more than midday.** In the still, the last light and the clear night in Survival_One also go from about 44 m to 650 m. The page's text names only midday. The rule works on every clear sky, so also on clear nights in the 11 other scenes.
7. **The weak spot is not always the same bearing.** The page says the upwind one does not light. That is bearing -110 in three of the runs that caught 2 of 3. In `3afb2d90a` it is bearing 0, with a heat of 0.33 and the camp fire down to 0.63 kW.

**Holds up:**
- Stick: on `1575c8ac7` the twig reads -4 cm, with both ends within 0.3 cm of the snow, which drops 7.6 cm.
- Rim: 74, 84, 76, 79 and 81 % on the named commits, and 78 to 87 % today.
- Catch: 2 of 3 on `c885ae32b`, 0 of 3 on `3eb619156`, 2 of 3 today with Q and no bank. The message of `3eb619156` says that Q alone lets go.
- The run that does not fit is named on the page.
- Drift: all the numbers in the table match the saved lines.
- Dusk: the far light is seen in the still at +3, +20 and +120 s, and both pictures are the same. This settles my open note on GATES-1.
- The game change is the one rule in `SnowIntensity.cs`, and the three checks in `LoopGate.cs`.

**For the Lead:** the page asks you three things: to repair the gate, the rim's limit, and the drift marks.

**Not proved:** dusk from the crash, the 11 other scenes, and any Loop run after the fog fix. The dusk pictures are from before it.
