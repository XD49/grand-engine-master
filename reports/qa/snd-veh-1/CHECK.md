# Check: SND-VEH-1 version 2, engine and sledge sounds

**PASS WITH NOTES.** All six earlier notes are answered. One table on the page is broken. The clips are fine to wire.

Checked at `d75e20948`: the page, all 19 clips and the demo by meter, and the Freesound pages of the four new sources. I cannot listen.

1. **"The joins" table shows the wrong numbers.** It has three columns, "at the join" and "normal range" in dB. The rows are copied from the measurements table: seconds, peak, loudness. The first version (`913c8dfb6`) had the right rows. The line about the crawler's loud join now has no number behind it.
2. **The board card must get the new demo.** Card snd-veh-1 was made before version 2, and the old starts used the recording tagged as talking. This is for the Lead.

Holds up:
- All four starts are exactly 5.000 s and end in silence.
- Lengths, peaks, loudness and loop gaps match the measurements table for all 19 clips.
- Three rows of the blizzard table, summed again by me, are within 2 dB.
- 460783 and 539514 are out of the source list. The four new sources are Creative Commons 0, and none mentions voices or music software.
- Missing code is named: engine on and off, cold or warm, a one-shot without pitch change.

For the director: listen to the new demo (89 s). Nobody has.

---

## Older check: SND-VEH-1, engine and sledge sounds

**PASS WITH NOTES.** The clips can go to Coder 4. Fix the start timing and the voice question first.

Checked: the page and all 19 clips plus the demo at `913c8dfb6`, the 13 Freesound pages, `VehicleBody.cs` on `origin/coder4/veh-1`, `Sfx`, and SYS-VEHICLE-1. I measured the files. I did not listen to them.

1. **A source of three start clips may hold voices.** 460783's title on Freesound says "talking (Polish)". It is in the scout, hauler and crawler starts. The page leaves that out of the title and warns only about the crawler load loop. Somebody must listen.
2. **Every start clip is longer than the 5 s warm start.** Scout 5.3 s, hauler 5.7 s, truck 7.4 s, crawler 7.6 s. Wiring step 8 cuts only the crawler. The truck needs about 2.4 s cut, the hauler 0.7 s, the scout 0.3 s.
3. **Nothing in the code can trigger start or stop yet.** `VehicleBody` has `Throttle`, `Speed`, `Spinning`, `Parked` and `LooseNow`, but I found no engine on or off and no cold or warm engine. Step 9 says only that `Parked` is not "off". The page should name this as missing code.
4. **The start clip will not match the idle in pitch.** A one-shot from `Sfx` gets a random pitch of 0.94 to 1.06. The idle loop starts at 0.9. The page does not say so.
5. **"No synthesis" is not fully true.** 539514 says on its own page that it was built from samples in music software. The page turned down 379883 for being music software.
6. **"Machines hunt it" is about heat, not sound.** SYS-VEHICLE-1 line 359: a running engine counts as a fire, and noise is left out at first. So 90 m and 60 m are the Sound Designer's own proposal for the player's ears.

Holds up:
- Lengths, peaks and levels match the table. The loop joins are small.
- The crawler's loud join is real beat: its three beats are equally loud, within 0.3 dB.
- All 13 source pages say CC0.
- `Sfx.SetLoop` sets no pitch, as step 1 says. The four vehicle names match the presets.

Not proved, and the page says so: nobody has listened, nothing ran in Unity, no number against the blizzard.
