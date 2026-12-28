# Check: OFFICE-SNOW-RELOAD-1, the pond caption

**PASS.** My last note is closed.

Checked at `60ae5c52f` on `office/snow-reload-1`: one file changed. The picture now says on itself: "Player placed here with a test camera; he did not walk. World 1, 12:12."

## Older check

# Check: OFFICE-SNOW-RELOAD-1, page corrections and the pond stills

**PASS WITH ONE NOTE.** My wall count was wrong. The page's count is right.

Checked at `810fd23f7` on `office/snow-reload-1`: the page changes, the new traces and the still pair. I ran no Unity. Newest park note: add 220.

1. **The pond still does not say on itself that he was placed.** It reads only "before" and "after". The page says it, and the Lead's note says "placed, test camera". The rule is that anything forced is written on the still.

**My mistake:** I gave the climbed wall as 29 to 51 degrees with about 20 readings under 40. Counted again from the "on the wall" notes: 29 to 50 in `hill2`, 29 to 49 in `hill3`, 16 of 70 under 40 in each. The page stands.

**Holds up:**
- The seed 3 speeds are corrected.
- The pond pair shows the change clearly: grey bare ground before, snow after. The same place, camera and hour in both traces. Bare points round the patch: 2,690 of 2,822 before, 0 after.
- The speed number: the trace shows no camera bob and no old body in the crash world. The breath is from the code only, and the page says so.

## Older check

# Check: OFFICE-SNOW-RELOAD-1, seeds 2 and 3 and the corrected page

**PASS WITH NOTES.** My page corrections are in, and seed 3 shows the same fault and the same cure as seed 1.

Checked at `c85cb952f` on `office/snow-reload-1`: the changes since `188c3e6a2`, and the table counted again from the four new traces. I ran no Unity. Newest park note: add 216.

1. **The climbed wall reads 29 to 51 degrees, not "40 to 47".** The office's own correction names one point of 34. In `hill2_after_seed1.txt` about 20 of the 70 readings are under 40, and the lowest is 29. The page has the range in two places.
2. **Two speed ranges in the seed 3 table are too narrow.** Footsteps 70 to 86, without the fix: mostly 0.6 to 0.8 m a second, but single readings go down to 0.35. With the fix: 0.85 to 3.3, not 1.7 to 2.7. The result is the same: he is much faster with the fix.

**Holds up (counted by me):**
- Seed 3, readings of 0.45 m or more on the way home: 91 of 227 without the fix, 0 of 179 with it. All 91 lie between footsteps 70 and 86.
- Seed 2: 0 of 165 and 0 of 164. The page says itself that seed 2 does not test the fault.
- The bare-land counts at the start and after the window moves, for all four runs.
- All four runs got home with the core, 0 failed, with the clock forced to 12:00.
- The hill is the free climber. The trace now prints it. That closes my older notes 4 to 6. Where the wrong speed number comes from is still open, and the page says so.
- An old save can bring bare land back. The page now says so.

**Not proved:** no picture shows the change to the director. The page explains why the pond pair cannot.

## Older check

# Check: OFFICE-SNOW-RELOAD-1, the snow on a page the ground window fills

**PASS WITH NOTES. The fix is right and can be merged.** The notes are about two side findings on the page, not about the fix. I found the cause of one in the code and most likely the other.

Checked at `188c3e6a2` on `office/snow-reload-1` (fix alone: `129d2f449`): the page, the code change, the tests, all four traces and the stills. I ran no Unity. Newest park note: add 211.

1. **His feet leave no prints in the crash world because nothing presses them.** The page points at `AnimRig.Press`, but that is not his body here. Three facts from the code:
   - The scene sets "the feet make the track", which stops the body pressing its own track (`NightScene.cs:131`, `MoveBody.cs:179`; `LoopNight.asset` has it on).
   - The feet that should then press belong to the old body (`ColdMannequin.PressFoot`). The one player switches that body off (`WorldPlayer.cs`, `Make`).
   - The new body (`Anim/Mix`) has no line that presses a print.
   My older note also named `AnimRig`. That was wrong for this world.
2. **So this is a bug, not only a question for the director.** The track made by his feet was the director's order (HARD-1 C10, 13 December, quoted in `ColdMannequin.cs`). What he sees behind him now, I did not see in a picture.
3. **The trail reading is sound.** It asks every 0.1 m cell within 1.2 m, so a point between two prints cannot fool it. It was done at 4 points of his way, not at "any crumb"; the other points were asked only at their middle. With note 1 the result holds everywhere.
4. **The readings on the hill (285 to 312 m) are mostly frozen, and the page takes them as real.** From 189 s to 224 s the slope stays 28 degrees, the fall line 39 and the snow 0.12, while he climbs 11 m. In the same seconds "held" reads 0.00. So "a real thin cover", "not on his hands" and "on a 39-degree fall line" are not proved for that stretch.
5. **Most likely he is climbing there with the free climber.** It takes the walk rules off the body, which freezes those numbers (`FreeClimber.cs:298`), and it sets his walking to 0 (`MixClimber.cs:74`). The trace does not print the climb state, so this is not proved. One line would show it: `Rig.Free.OnWall` and `Mix.Climbing`.
6. **The wrong speed number then has a likely cause.** `Walker.Speed` is read from the controller's last move (`Walker.cs:193`), not from his walk. While he climbs, the walker still pushes him down against the slope each frame, and that push counts as speed.
7. **The wrong speed does not change his warmth.** `ColdBody.cs:110` calls him "running" from this number. But the zero rule is on, and it uses only the felt cold. The trace agrees: he loses about 0.5 a second before, during and after.
8. **"Old saves load as before" is true, but bare ground in them stays bare.** A page he changed is stored with its snow. If it was saved bare, it comes back bare. This is from the code; no old save was loaded.
9. **The still does not show the change.** The Lead wants a before and after for the director, because land near water gets its snow back from the first second. This pair is too faint for that.

**Holds up:**
- The cause. The old line kept the snow share only on water points. The new line gives every point what the first fill gives it (`TerrainGen.SetPoint`).
- Tests: without the fix 211 of 214, the three new ones red; with it 214 of 214, and 0 points differ on all three kinds of page.
- Feet at footsteps 82, 88 and 94 on the way home: 0.58 m without the fix, 0.20 m with it, in both pairs of runs.
- The bare-land counts at the start and at all nine window moves.
- The last 90 m: 107 s and 0.70 m a second without the fix, 41 s and 1.82 with it.
- Only one function of the game is changed, and the save format is not. It merges without a clash into `survival/sleeper-1` at `5db476ec6`.

**For the Lead:**
- The fix may go to Coder 3.
- The trail question for the director can wait. First his new body must press prints again; then ask whether his own trail should be easier to walk.

**Not proved:** any seed but 1; the look of the land after the fix; the climb on the hill (note 5).
