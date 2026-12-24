# Check: SND-RAID-6, the boom without clipping and the level clips (fourth look)

**PASS.** Both notes from the third look are repaired in the sound itself.

Checked at `f6cbc4a3c`: all nine wavs and all eight mp4 clips measured, the page and the spectrograms read. Newest park note: add 192.

1. **For the Lead: the open card may still play the old boom.** Add 191 put the card up with the clips of `1af3b4bb2`, and the new clips were made after that. I did not open the board. `ending`, `boom`, `after_every`, `after_second` and `change` need the new files before he listens.
2. **Small: `ending` as a whole is still 0.3 dB lower than the other clips.** The balance inside it is right.

**Holds up:**
- The longest flat run in the boom is 2 samples. The biggest step is 0.152, against 0.50 before and 0.178 in the pulse. In the mp4 it is 0.150.
- Loudest 0.4 s: boom -8.0 dB, pulse -9.0. At game volumes the boom is 3.0 dB louder. Without the part below 250 Hz my filter gives 4.2 dB; the page says about 4.
- The boom still starts and ends at zero, and is near silent from 8 s.
- In the clips the pulse is at 0.80, the siren at 0.32 to 0.34 and the boom at 1.0. The pulse blow is -10.9 dB in `change`, `pulse_short` and `first_beat`. The siren alone is -20.4.
- All beat, siren and boom times are the same as in the third look.
- The four files named as unchanged are unchanged.

**Not proved:** nobody has listened. The boom has not been heard with the game's own ice crack, which plays at the same moment.

## Older check

# Check: SND-RAID-6, the new boom and the first beat (third look)

**PASS WITH NOTES.** The new boom is the loudest sound of the raid, as ordered. Note 1 matters when he listens.

Checked at `1af3b4bb2`: the page, all nine wavs measured, all ten Freesound pages opened. I also read the later page change `e529a8ff7`. Newest park note: add 191.

1. **The boom is clipped flat in its first half second.** 640 samples there sit at the top level, often three or more in a row. The biggest jump between two samples is 0.50, 3 ms after the start. In the pulse it is 0.18. After the first second nothing like it is left. The page says "very dense" and "may sound rough", but not that the tops are flat. The message to me says there is "no click inside it"; I cannot confirm that by numbers for the first quarter second.
2. **`change`, `pulse_short` and `siren_short` play at the old, louder level.** In `change` the pulse is at 1.0 and the siren at 0.42. In `ending` and the after-blast clips it is 0.80 and 0.34. So the same pulse is about 2 dB louder in `change`. The page does not say so.

**Holds up:**
- Loudest 0.4 s: new boom -6.8 dB, pulse -9.0, old boom -13.0. Without the part below 250 Hz my filter gives -12.9, -15.5 and -22.3. The order and the gaps are as on the page.
- The boom starts and ends at zero and is silent from about 9 s, before the next draw-in at 9.4 s.
- The first beat is the locked pulse from 2.12 s. Only its first 19 samples differ. The pulse is near silent there, so the cut is in a quiet place.
- All beats, sirens and booms in the four demos sit where the page says, at 0.80, 0.34 and 1.0. `ending` as a whole is about 0.3 dB lower.
- A siren and the next blow together reached 0.71 in my count, with gaps from 3.5 to 8 s. That is under the 0.75 on the page.
- All ten sources show Creative Commons 0 on their own page. 231765 does say it is synthesised.
- The old boom is untouched under its own name.
- The wrong line about the carried core is corrected in `e529a8ff7`: the beats stop when he takes the core.

**For the director:** the four points on the open card snd-raid-6 (add 191).

**Not proved:** nobody has listened. No beats were timed in a running game. The boom has not been heard with the game's own ice crack, which plays at the same moment.

## Older check

# Check: SND-RAID-6, the short pulse and the short siren (second look)

**PASS WITH NOTES.** All three faults are put right. Note 1 is a wrong line for the Coder, and I passed it myself the first time.

Checked at `5c1049be0`: the page, all six wavs measured, the spectrograms, and the code on `survival/sleeper-1` (`e8fe272f2`). Newest park note: add 189.

1. **The carried core makes no beat in his play.** The page says the gaps go from 6 to 20 s when he carries the core. That is the old raid. His Play button starts the sleeper world with the Watcher's raid on (`CwPlainPlay.cs:26`, `SleeperStart.cs:24`, `raidAtSleepers` in `WatchGazeSettings.cs:46`). Then "a pulled or dropped core is silent: no beat" (`SwarmSleeper.cs:49` to `51`, `55`, `240`). So the beats stop when he takes the core. My first check said the 6 to 20 s was right "in the code too". That was true only for the old raid.
2. **The drawn-in first beat delays more than the sound.** The same beat calls the Watcher's gaze (`GazeCalls.cs`, `OnSleeperBeat`). If the whole beat waits 2.12 s, the gaze and the raid come later too. The page asks the Lead about the first wave only.

**Holds up:**
- `ending`: gaps 9.2, 7.1 and 5.4 s, the boom 2.4 s after the last blow, and no siren on that beat.
- `after_every` and `after_second`: 10.0 s of quiet, then five beats 3.5 s apart, with sirens as named and 2.6 s after the blow.
- `change`: long, then short 12.0 s later.
- The quiet, the 3.5 s and the drop of a waiting siren fit the code.
- The two short sounds are unchanged since the first look.
- The new fault is real. `core_blast_boom.wav` in the game starts and ends at 0.139. Its loudest 0.4 s is 4.0 dB under the pulse, and 6.8 dB under without the part below 250 Hz.
- The second boom (`core_blast_boom_alt`, behind Alt+T) has clean ends, but it is quieter still: 5.2 dB under the pulse.

**For the Lead:**
- Whether the first beat waits 2.12 s or starts at the blow is your call.
- A repair of the boom is not ordered yet.
- A siren on every beat or every second one is question 2 for the director.

**Not proved:** nobody has listened. No beats were timed in a running game.

## Older check

# Check: SND-RAID-6, the short pulse and the short siren

**SEND BACK, for one clip and the numbers behind it.** The two short sounds are as the page says. But the clip `fast` is not at the speed of the game he plays.

Checked at `68046a823`: the page, all four wavs measured, the spectrograms, and `SwarmSleeper.cs`, `CrashWatchSleepers.cs` and `CrashWatchSettings.cs` on `survival/sleeper-1` (`e8fe272f2`). The order: park add 187. Newest park note: add 187.

1. **The thaw in his world takes 2 minutes, not 3.** The page counts with 180 s, the start value in `SwarmSleeper.cs:24`. The crash world sets it to 120 s (`CrashWatchSettings.cs:174`, `CrashWatchSleepers.cs:141`). I counted both with a full fire:

   | | Page, 180 s | His world, 120 s |
   |---|---|---|
   | Beats until the ice is gone | 14 | 9 |
   | Gaps between the last five beats | 7.5, 6.3, 5.3, 4.4 s | 11.7, 9.2, 7.1, 5.4 s |
   | Beats in the last 45 s | 7 | 5 |

   So "at their real speed" and "the game's own gaps" are wrong for his play. Question 1 asks him about just that. A weaker fire thaws more slowly and gives more beats, so a real run can lie between the two.
2. **What comes after the last beat is missing.** When the ice is gone, the game plays a blast with its own boom (`SwarmSleeper.cs:40`, `core_blast_boom`). Then it is quiet for 10 s. If the fire still burns and he has not taken the core, the beats go on every 3.5 s until he takes it. The page does not say any of this, though those are the fastest beats of all. In the 2 minute count the last beat is 2.4 s before the blast. So its siren, which waits 2.6 s, would start just after the boom.
3. **The first beat cannot be started early as the game is now.** It comes at the moment the thaw passes 0.08, or when the fire is lit again (`SwarmSleeper.cs:240` to `244`). Nothing knows that time 2.12 s before. The part for the Coder should say what happens to that one.

**Holds up:**
- The first 0.90 s of the blow is the same as in the locked pulse, sample for sample. The blow is at 0.60 s in the short file and 2.12 s in the long one.
- The short siren rises from about 580 to 790 Hz and falls to about 500 to 580. It is loudest 4.4 to 5.0 s after the blow.
- The blow is 9.5 dB louder than the siren, and 2.4 dB with everything under 250 Hz gone.
- Both demos are built as described: gaps 7.5, 6.3, 5.3, 4.4 and 12.0 s, the siren 2.6 s after each blow and at 0.42.
- In the fastest beats the sum peaks at 0.90, as the page says.
- With the core carried, the gaps go from 6 to 20 s in the code too.
- The locked files did not change, and no new source was used.

**For the Lead:** the rule "long if the next beat is 12 s away or more" works with both counts. In his world it gives 4 long beats and 5 short ones before the ice is gone.

**Not proved:** nobody has listened, and no beats were timed in a running game.
