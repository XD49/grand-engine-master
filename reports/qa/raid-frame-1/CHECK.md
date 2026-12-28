# Check: RAID-FRAME-1, where a raid frame goes

**Update at `b1aa6786e`: PASS.** All four corrections are on the page, and each new number matches `frames.txt`. Only the page changed.

- The notes "For the Lead" and "Not proved" below still stand.
- Neither cut is ordered or in the game.

## Older check, at `3f2bd27ee`

**PASS WITH NOTES.** The frame times, the split and both savings match the logs. Three lines about the cuts say more than was measured.

Checked at `3f2bd27ee` (survival/raidframe-1), which sits on the play build `4a89f59e5`. I recounted every average from `frames.txt` and `split.txt` and read the probe. I did not run Unity.

1. **"In quiet play too" was not measured for cut 2 (the snow drift).** The probe changes the settings only after the "before the raid" frames are taken. The quietest frames with the cut are wave 1, with 2 machines alive. There it saves about 0.6 ms (15.4 to 14.9), not 1.5.
2. **The two savings do not add up, and the page does not say so.** At wave 6 cut 1 alone gives 19.3 ms and both give 18.7. So on top of cut 1, the drift cut adds about 0.6 ms at wave 6 and 0.2 ms at wave 7. That is within the spread between launches.
3. **"Single long frames of 40 to 60 ms stay" is too low.** The worst raid frame is 103.5 ms as it is (`base_2`, wave 1), 67.4 ms with cut 1 (`half_3`, wave 9) and 62.1 ms with both (`both_4`, wave 6). Frames over 50 ms are too few to say whether a cut helps them.
4. **The "trodden snow" share is firm at wave 6 only.** The 5.5 of 8 ms comes from the profiler at wave 6. The direct test, with footprints off, ran after wave 9 in one launch. It saved 0.9 to 3.6 ms of the 3.2 to 4.9 ms the machines cost. The page gives both numbers but not that they are from different moments.

**Holds up:**
- Only a probe and the page were added. No game code or settings file changed.
- 14.0 ms before the raid and 22.3 ms at 40 alive, over 6 launches. The graphics card needs 6.1 ms.
- The top five costs, over 3 profiler launches.
- Cut 1: 22.3 to 19.3 ms. All 3 launches with it are faster than all 6 without it.
- Cut 2: 22.3 to 20.9 ms at wave 6. Its slowest launch (21.6) and the fastest without it (21.5) touch.
- One ground piece a frame saves nothing.
- By the code, a drift step does cover all the time since the last one. The page is right that the amount of snow moved was not measured.

**For the Lead:**
- Cut 1 makes the machines' trails thinner. In his play the director said that feet do not mark the snow yet. That was about the player's own feet, but it is worth telling him with this cut.
- No decision sets a frame limit for a raid, so I cannot say whether 22 ms is good enough.

**Not proved:** a raid with shooting and deaths, a moving player, night, a blizzard, other seeds, a real build, and how either cut looks. The page names all of these except the moving player's effect on the ground redraw.

## AXE-1, the two page notes

**Both are repaired** at `26a98e2ff` (survival/watch-beam-1). The code that forces the slow frames is in `reports/watchbeam/axe_watch/` as text, with how to run it. The table now says "contacts counted for 3 blows".

Still owed: pictures of the arm after a late frame, and the full gates.
