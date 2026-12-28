# Check: ART-DRIFT-3, the withdrawn page and the loose panels (Art)

**PASS WITH NOTES.** The withdrawal is clear, and no bank goes in. The distances in the new table are right. They do not yet show that the panels cause the gaps.

Checked at `64e571eed`, 26 Dec. I measured the nine seed 1 places again on `CrashSite_v05.fbx` and its collider file, on level ground. I opened the picture.

1. **"Loose panels make most of these gaps" is stronger than the proof.** The table shows what lies near, not what closes the way. The page says "not proved", but its headline and "So five of nine are a loose panel lying against a snow bank" read as found.
2. **Two of the five are weak.**
   - (-31,-157): the panel is 0.7 m away, while two snow banks are nearer, `COL_BERM_E_08` at 0.1 m and `COL_BERM_NoseBank` at 0.4 m. It may be a gap between two banks.
   - (-24,-140): the panel is 0.9 m away. Its neighbour (-24,-139) is at the panel, so both may be one gap.
3. **(-33,-153) is not empty ground.** The page says "nothing within 1.6 m". The snow bank `COL_BERM_NoseBank` is 0.1 m away. "No steel within 1.6 m" would be right.

**Holds up:**
- `DEB_Panel_28` 0.7 m, `DEB_Panel_14` 0.1 and 0.3 m, `DEB_Panel_25` 0.9 m and beside the place, the nose 0 to 0.4 m: my numbers agree to about 0.3 m.
- The three panels stand up to 0.64 to 0.77 m above the level ground.
- The picture shows real game stills, with a low tilted plate beside the snow in three of the four.
- `ART-DRIFT-2.md` and the head of `gap.py` say the banks are withdrawn.

**Not proved, and the page says so:** that a gap goes away when a panel is laid flat, and what it does on other seeds. Only the game's gap check (cw44) can show it.

**For the Lead:** the panel change is not built and needs your yes. The first version's points 3 to 9 fall away with the models.

---

## Older check

### Check: ART-DRIFT-3, a bank between two walls (Art)

**SEND BACK.** The models are as the page says. But the page says the game does not print its outside gaps, and it does. The gaps nearest the wood pile on seeds 1 and 2 do not look like the two flat walls the bank was made for.

Checked at `3f192ef05` (`main`), 26 Dec, park read to add 288: the page, the scripts, both pictures, the FBX measured in Blender, the game's rule and reports at `55bfdd8e6`. No Unity.

1. **The outside places are printed.** Weak point 2 says "The game's reports do not print where its outside gaps are."
   - `reports/sleeper1/gaps_cw44_seed1.txt` line 21 lists all closed places, "to the nearest metre". So do the files of seeds 2, 3, 7 and 13.
   - On seed 1 these are outside by my comparison with the 12 cells printed for the hull: (-31, -157), (-20, -156), (-20, -155), (-19, -155), (-33, -153), (-28, -148), (-27, -147), (-24, -140), (-24, -139).
   - There are stills too: `reports/world/crash-watcher/gaps_seed1_1_the_closed_gap_nearest_the_pile_day.png`, at (-28.5, -148.3), and the same for the other seeds.
2. **A real gap has no two upright walls in those stills.** On seed 1 I see rounded snow and one low, flat piece of wreck. On seed 2 I see snow on one side and the wreck on the other. The bank's cut sides are open, up to 0.91 m high. Beside low snow they could show. The page names this risk (weak point 3), but as an exception.
3. **Step 4 for Coder 3 can leave an unseen wall.** "If one side hits nothing within 1 m, draw nothing there." The box stays, so he is stopped by nothing he can see. The game's rule also counts ground that rises more than 0.3 m as a wall (`CrashWatchRig.cs`, `Run` in `NarrowGaps`). A ray 0.6 m up can miss such a wall.
4. **The page does not say how to find "across".** The game keeps only the cells of a run, not the direction (`NarrowGaps` returns places, `PlugRuns` holds places). A run of one cell has no direction at all. Without it, steps 2 and 3 cannot be done.
5. **The ray can hit the game's own boxes.** Each closed cell has a box named `PLUG_snow`, up to 1.3 m high, and a gap can be two cells wide. The page must say to leave them out.
6. **Only seed 1 is counted.** "Most will be the small one" rests on 7 runs over 12 cells. The report of seed 2 has 36 runs over 189 cells, about 5 a run. The table stops at 7 cells and says nothing for a longer run.
7. **Level ground is not named as a limit of the bank.** Its edge goes only 0.15 m under the ground. The game lets the ground step up to 0.3 m from one cell to the next, and the bank is 1.85 to 3.1 m long. On a slope one end could hang free.
8. **The small bank is hardly seen.** In `2_three.jpg` no snow shows in its gap, and in `1_through_the_wall.jpg` only a strip. The page expects it to be used most.
9. **Small: the slopes are steeper once scaled.** In a 0.5 m gap I measure 67 degrees for `LOW_Gap_M` and 64 for `LOW_Gap_L`. The page gives 59 to 62.

**Holds up:**
- Sizes, triangles and slopes at full width agree with the table and `stats.json`.
- By the shader's rule no rock shows, also when the banks are scaled to gaps of 0.5, 0.75 and 1.0 m.
- Between two flat walls the new bank stays inside, and the old one does come through. The picture shows both.
- The ART-DRIFT-2 page now says not to use its `LOW_` banks.
- Both pictures say "Blender, not the game".

**Not checked:** the count in `gaps.py` (11 of 12 cells, 34 in all); I did not run it.

**For the Lead:** please hold this from Coder 3 until the bank is tried at real places. My ART-DRIFT-2 check asked only about the ends of the short bank; Art found the larger fault.
