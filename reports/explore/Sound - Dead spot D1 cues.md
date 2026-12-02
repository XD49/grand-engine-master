# Dead spot D1: one sound cue per filler (Sound, explore)
office-Sound, 2026-12-03. **PROPOSED.** This answers Systems' `reports/explore/Systems - Dead spot D1 fillers.md` (office/systems). There is one cue per event, built from sounds and scripts we already have. There are no downloads and no new art. Each cue is short, so it never stacks on a raid tell (Systems' bot check keeps events 3 min clear of a raid's tell).

## 1. The Snatch: "they came from somewhere new"
- **Cue (about 2 s):** the usual raid warning, but **panned to the side the Siphons come from**. Under it plays a quick burst of lantern rattle and scurrying (the Siphon sounds). There is no Knocker step in it, so the ear reads "small and fast", not "big fight".
- **When a Siphon grabs bars:** a short clink of bars, using the debris layer pitched up, then the sack swish as it runs. The sound gets quieter and duller as the Siphon reaches the smoke.
- **The trail:** each dropped bar makes a **soft, single clink** out in the smoke. The clink is low-passed by distance, so the player can follow it by ear toward the future nest.
- **We already have:** `raid_warning`, `lantern`, `scurry` and `siphon_moving` in `render_raiders_v2.py`, and the `debris` cuts.
- **New:** only the side pan and the bar clink, a re-pitch of existing debris.
- **Knob:** `snd_snatch_clink_db`, default -18, for the trail clinks.

## 2. The Cold Snap: "the cold is pushing back"
- **Start cue (about 3 s):** a gust of wind rises from silence, using the frost line place's wind bed. Then frost creaks across the edge, using the ice ticks from the same clip. Then the **engine idle sags**: the existing heat sound eases off and drops in pitch.
- **During the snap (120 s):**
  - The wind bed stays low under the mix.
  - The engine's heat sound falls **twice as fast**. The heat sound follows heat already, so this needs no extra work.
- **Each ship during the snap:** the normal ship sound, plus **one warm low chuff** from the engine. This is the existing `eng_ignite_rumble`, cut short and kept quiet. It tells the player that shipping is fighting the cold back.
- **End cue:** the wind falls away and one last ice tick sounds. There is no fanfare: the cold just lets go.
- **Never:** the `eng_cold_cough` during the snap. That sound means "gone cold" (A1), so it only plays if heat really reaches 0.
- **We already have:** `place_1_frost_line` (wind and frost ticks, `render_seizer_places.py`), the Lab heat sound, and `eng_ignite_rumble`.
- **Knobs:** `snd_snap_wind_db` (default -16) and `snd_snap_ship_chuff_db` (default -12).

## 3. The Spilled Hauler: "the gears are out in the cold"
- **Find cue (about 1.5 s):** one deep **metal groan** from the spill's direction, like a broken haul settling. It uses the iron groan from the Seizer and Cold Smoke clips, shorter and higher, so it doesn't sound like a creature. It is panned and distance-filtered so it points the way. After it comes the existing spill compass ping.
- **While gathering (~20 s):**
  - Each hand pickup clinks: gears ring higher, copper bars sound duller.
  - The frost line wind is louder out there than inside the warm ground, so the player *hears* they are outside.
- **Strays:** strays use their normal approach sounds. There is no new warning; the existing stray rule does the work.
- **Done cue:** the last pickup makes a slightly brighter clink, and the wind drops as the player walks back over the warm edge.
- **Compass ping:** our own synth (`ping()` in `tools/sound/render_d1_cues.py`): a soft metal tick and two bright partials, with a 0.2 s decay. `bell.wav` is not used, because its licence is UNKNOWN.
- **We already have:** the iron groan (`fs675486`, Freesound CC0, logged), the `debris` cuts, the wind bed, and the synth ping.
- **Knob:** `snd_hauler_groan_db`, default -10.

## Loudness and order
- All three cues sit **below the raid warning and the shift cue**, at about -14 to -18 (the running level).
- The Cold Snap wind sits under the engine, never on top of it.
- None of the cues uses an open roar, and none says "luck" or "treasure" in sound (no jingles).

## Rendered (12-03)
`tools/sound/render_d1_cues.py` renders four stereo clips (`d1_1_snatch`, `d1_2_cold_snap`, `d1_3_spilled_hauler`, `d1_4_compass_ping`) at gated RMS -20 dBFS. They are in listening v13, part 3. The Cold Snap is shortened to 17 s; in the game it lasts 120 s.

## Director, round 6 (12-03)
"Some right", note "only the compass sound.. too bright..". **Kept:** the Snatch, the Cold Snap, the Spilled Hauler. **Compass ping redo (PROPOSED):** `ping_dark()` in `render_d1_cues.py` makes it lower, duller and more like struck metal, with no bell ratio. Take A is a struck iron plate (520 Hz). Take B is a heavy pipe knock (330 Hz, with a low body). Both are on listening v14, Part 1.
