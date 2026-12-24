# Check: SND-FORM-1, one sound, one clip, one picture

**SEND BACK, small.** The form is right and the counts are right. Four lines on the clips do not match the game or the sound's own rule, and some stand-in pictures are not marked.

Checked at `5b400a3f8`, with the clips on this PC. I looked at one frame of all 76 and measured every file. I cannot hear them. Newest park note: add 163.

## Faults

1. **`raid_02`: the line and the picture are wrong.** "When the ice is nearly gone." SND-RAID-1 step 1 plays this sound from 25% thaw to the end. The picture shows no ice at all. It is the same machine picture as `raid_05`.
2. **`raid_04`: the line is wrong.** "Just before it is free." SND-RAID-1 step 2 plays it on every beat from half of the thaw on. With a 120 s thaw that is the last minute.
3. **`state_01a` and `state_01b`: the game has no burning clothes.** The lines say that a spark sets his clothes on fire, and that snow or water puts him out. In `WorldHud.cs:190-191` the sign comes when a fire hurts him now, so when he stands too close. It ends soon after he steps away.
4. **Stand-ins without a mark.** The page counts 14. I count at least three more:
   - `raid_09` "You got away" and `raid_15` "A machine answers, far" use the same picture: a man alone in fog. No core and no machine can be seen.
   - `state_07b` "Back in the wind" is a bare snow slope. `wind_02` "The wind blows" uses the same one.
   - `state_06b` shows a dead fire and no man. That fits "the fire dies", so I do not count it.
5. **`raid_07` still shows part of a test's own text** at the top edge ("... not in this gate)"). Grey letters of the test panel stand at the lower left on `raid_07`, `08`, `09`, `14`, `15` and others. A stranger will ask what they are. The clips do not say that these stills come from tests.
6. **`raid_04` and `raid_06` show "Lasts the night".** That sign is not in the world he plays yet. One line on the clip is enough.
7. **The first card is 11 clips, not 10.** `raid_01` to `raid_07` are 7 sounds, 4 of them with old and new.
8. **The page and the message ask for two different cards.** The page says five pairs (`raid_03`, `05`, `07`, `09`, `14`). The message says `raid_01` to `raid_07`. The page also still calls the form a proposal. The director chose it (park add 162).

## Can a stranger tell the sounds apart?

By name and line: yes, once 1 to 3 are repaired. By picture alone: no for `raid_02`, `raid_05`, `raid_09`, `raid_15`, `state_07a`, `state_07b` and the oil clips.

## Holds up

- 57 sounds, 76 clips, 19 with old and new. All are 3 to 8 s, 1280 x 720, H.264 and AAC, 11.1 MB. None is clipped.
- The new raid clips from `raid_01` to `raid_07` hold the right files. `raid_05` has the blast in both, old and new, so that pair is fair.
- The old `raid_07` and `raid_09` hold what `SwarmSleeper.cs` plays today.
- The wiring count: 24 + 19 + 13, and 1 that the game has, is 57. The raid calls are in `SwarmSleeper.cs` as the page says.
- All six body states of part B are fed on `survival/hud-sleeper-1` (`WorldHud.cs:183-192`).
- The Watcher's raid is off by default. The vehicle test: one red run, cause not proven, as VEH-2 says.

## For the Lead

Which card goes first: `raid_01` to `raid_07` (11 clips), or the five pairs (10 clips)?

## Not proved

How any clip sounds. How they play on the board or on a phone. I did not check the 19 vehicle clips against their source files.
