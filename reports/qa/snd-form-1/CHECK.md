# Check: SND-FORM-1 version 2, one sound, one clip, one picture

**PASS WITH NOTES.** All eight faults of version 1 are repaired. The first card, `raid_01` to `raid_07`, has no fault left that I can see.

Checked at `3554329ac`, with the clips on this PC (written 24 Dec 22:46 to 22:47). I looked at one frame of 58 clips: every sound's new or only clip, except the 19 vehicle clips, and the first four old raid clips. I measured all 76. I cannot hear them. Newest park note: add 164.

## Notes, none on the first card

1. **One line on the page is not true for every clip.** It says each clip tells when the HUD is not in his world yet. Three do not: `state_01a` and `wind_03` show the new dial, and `state_02a` shows it dim behind the frost. All three are on hold.
2. **`state_03b` is already repaired.** The Sound Designer's message says the note is missing. The clip has it: "The HUD and the words on the fire are not in your world yet."
3. **The picture column on the page is behind the clips.** For `raid_03`, `raid_04` and `state_03b` it says only "test still from the game".
4. **`raid_09` and `raid_15` still share one picture.** The page says so. Both are marked as stand-ins.
5. **The burning sound was made for burning clothes.** The page says so and holds it back.

## Holds up

- `raid_02`: ice in the picture, and the line now fits the sound's own rule (from a quarter of the thaw to the end). `raid_03` and `raid_04`: first half and last half.
- `state_01a` and `01b`: the lines now fit when the sign comes and goes in `WorldHud.cs`.
- 18 stand-ins are marked, in the page's table and in its list. 15 Blender pictures.
- The test's own text is gone from the raid, state and wind pictures. The playground's signs remain on "too heavy", marked as playground.
- 76 files, the same names as the page, 3 to 8 s, 1280 x 720, H.264 and AAC, 11.1 MB.
- The page names one first card, 7 sounds as 11 clips. The Lead has put it on the board as snd-raid-2 (park add 164).

## Not proved

How any clip sounds. How they play on the board or on a phone. That the sound is unchanged since version 1 is the Sound Designer's word; I did not compare. The vehicle clips were not looked at again.

## Older check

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
