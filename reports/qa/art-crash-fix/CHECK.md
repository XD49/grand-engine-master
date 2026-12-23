# Check: ART-CRASH-FIX in the game, Coder 3's hull swap

**PASS WITH NOTES.** The swap is good and shelter did not change. But the bare floor is worse than the page's table says, and one still does not show what its caption says.

Checked at `9a3eaa482`: the page, `CwProbeHull.cs`, the fact files, and all 25 hull stills. Nothing was run.

1. **The table leaves out the worst floor.** The bot counts the floor only up to 35 cm over the snow. Anything higher is dropped from the area and from the average.
   - Seed 2, middle hull, shows it. The table gives it the smallest bare area, 5.1 m². `hull_seed2_HULL_Mid_into_end_a.png` shows its open end up in the air, with the underside in view.
   - There the floor was found under only 19 of 69 m².
   - The page says "the real highest can be more". It does not say that the areas and averages are too low as well.
   - Gap 4 gives two reasons for floor not found. This is a third, and the likely one here.
2. **`hull_seed1_bank_he_stands.png` shows nobody on the bank.** The caption says "he stands on the snow bank". The fact file has him 205 cm under its top. The page tells of the 2 m, but the still and caption must be changed or removed.
3. **The one solid bank does not sit the same on each seed.** Its top is 0.1 m over the snow beside it on seed 1, 1.4 m under it on seed 2, and 1.6 m over it on seed 3. The page does not say this.
4. **The bot's PASS says nothing about the floor.** It only asks that some floor is found. So "PASS" on three seeds is not a sign that the hulls sit right.
5. **Shelter was compared on seed 1 only.** The page's heading says so. "The shelter did not change" is proved for that seed.
6. **The playground yard was not run.** It loads the same model. My earlier note asked for it, and the page says it is not done.

Holds up:
- The table copies the fact files correctly.
- The shelter numbers, old against new, match both fact files.
- The outside stills show closed hulls on all three seeds.
- The crash checks pass on seeds 1 to 3.
- My earlier note on the banks is half answered: lines and a falling body hit the solid one. Walking and climbing are not tested, and the page says so.

For the director, after finding 1 is measured again: sink the hulls deeper (today 25 cm), leave the floor out of the model, or keep the bare floor. **Sinking alone may not do it:** on seed 2 the ground falls away under one end.

---

## Older check: ART-CRASH-FIX, the crash hulls face outward

**PASS WITH NOTES.** The model is right and can go to a Coder. The Coder steps leave out two places to test.

Checked: `42a2c7eac`, the page and sheet, the old and new files with Art's own comparison and with a face test of mine in Blender, and the game code on `survival/one-1`. Not run in Unity.

1. **The snow banks need a walking test, not only a look.**
   - In the crash world, a bank he can stand on gets a collider from this same mesh (`CrashWatchRig.cs` line 299).
   - Only the hulls get a collider that works from both sides. The banks do not.
   - So turning the banks can change how feet, shots and climbing meet them. The steps ask only to look at the banks.
2. **The playground yard uses the same model** (`PlaygroundYard.cs` line 81). The steps name only the crash world. The new file changes both, so the yard's checks must run again too.

Holds up:
- 132 objects before and after, with the same names, places, shapes and materials.
- 19 parts were inside out: 3 hulls and 16 banks. Now none are.
- No part has faces that point both ways.
- The old file is the one the game uses today, so the swap is like for like.
- The hulls do sink 25 cm in the game settings.
- The gaps are stated openly: not seen in Unity, the floor may show, and the builder script still has the fault.

No decision of the director is touched.
