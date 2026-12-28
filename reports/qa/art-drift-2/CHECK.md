# Check: ART-DRIFT-2, the page corrections (Art)

**PASS.** The four page lines are in, and all three pictures now say "Blender, not the game". Checked at `66cae3bfd`, 26 Dec: the change and the three pictures.

- The slopes of the single banks (40, 67 and 61 degrees), the box top at 1.3 m and the length of the short bank are now told.
- The page now says that `HullPlugCells` is filled too late. Coder 3 has that fix.

**Still open, as the page says:** whether snow from the short bank's ends shows inside the hull, and whether a shot over the bank hits the unseen box.

---

## Older check

### Check: ART-DRIFT-2, level low bank and fallen lining (Art)

**PASS WITH NOTES.** The models are as the page says. As the game's code stands, the lining cannot be placed through the hook the page names. That is Coder 3's to mend, not Art's.

Checked at `671b44546` (`main`), 26 Dec, park read to add 266: the page, the scripts, all three pictures, Coder 3's hook at `55bfdd8e6`. I ran `check.py` again on the two FBX files. No Unity.

1. **The hook does not give the cells in the hull (For Coder 3, 2).** In `CrashWatchRig.cs` `DriftArt` is called on line 874. When it returns true, the function ends there. `HullPlugCells` is filled only on line 876. So Art's piece gets an empty list, or an older one. The fill must come before the call.
2. **The box stands 1.3 m over the ground, not 1.6 m (weak point 4).** It is 1.6 m high, but its middle is 0.5 m over the ground (`CrashWatchRig.cs`, `PLUG_snow`), so 0.3 m is under it. About 0.5 m of unseen box is left over the bank. The lining, 1.35 to 1.54 m, covers the box's height.
3. **"Its long side about 30 degrees" is not true for the single banks.** `check.json` gives `LOW_Alone_A` 40 degrees in the middle and 67 at the steepest, and `LOW_Alone_B` 61 at the steepest. The page says the short one will be used often.
4. **The short bank is much longer than the gap it is for.** A cell is 0.25 m, so 1 to 3 cells are 0.25 to 0.75 m, and the bank is 2.4 m. Its ends go into what stands beside the gap. Where that is the hull's thin steel, snow could show inside, where the Lead allows none. Nobody looked at it. The picture shows a gap of 1.3 m.
5. **The pictures carry no words.** The page says they are Blender and the night is Art's own. The pictures do not, as those of ART-DRIFT-1 did.

**Holds up:**
- My run of `check.py` gives the same numbers as `check.json`: 16 joints, no gap, shading step at most 0.8 degrees, no rock risk.
- The crest of the joining pieces stays between 0.75 and 0.85 m. This answers my note on the 0.6 m humps. `1_row.jpg` shows one bank.
- Sizes and triangles agree with `stats.json`.
- There is now a piece for the cells in the hull, and it is no heap of snow.
- The page of ART-DRIFT-1 points here.

**Not proved (the page says so):** anything in Unity, the direction after import, a shot over the bank.
