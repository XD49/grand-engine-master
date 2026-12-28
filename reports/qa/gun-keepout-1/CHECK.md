# Check: GUN-KEEPOUT-1, the stop in GunPlayGate mended (Coder 5)

**PASS WITH NOTES. Both faults were in the gate, as the page says, and the gate is green. The notes are small and hold nothing.**

Checked at `f09944d11` (`survival/gun-keepout-1`), 28 December, park read to add 521. I read the change, the page, the three output files, three full logs and the game's key and sound code. I ran no Unity.

## Notes

1. **With no rusher out, the gate now ends the whole run, not only the rush step.** The new line sits in the main routine (`GunPlayTools.cs` line 292), so `yield break` also skips step 7 (the hold in the hand) and step 8 (the bench). The FAIL line and the page say only that the rest of the rush step is not run. The gate would still be red, so nothing is hidden, but the words should be right.
2. **The page leaves out its best proof.** A run between the two mends lies in Coder 5's logs (15:04): with the switch set and the old sound name, 57 ok, and only the sound line is red. It shows that the switch alone mends Alt+M and the rush. Please name it.
3. **The two commits can be named.** The heavy shot came in `4cb486f6b` (20 December). The test switch on Alt+M and Alt+R came in `c7d82d0ea` (25 December). So the sound line can have been red since 20 December, and the rush since 25 December.

## Holds up

- Only the gate file changed. The game code is the same as at `0553ec26b`, so join 19 does not need this commit for the game.
- The game takes Alt+M and Alt+R in the gun only with the test switch on (`LoopGun.cs` lines 415 and 416).
- The gate now picks the sound name by the same rule as the gun (`LoopGun.cs` line 112).
- Before: 52 ok, three FAIL lines and the stop. After: 58 ok, no FAIL, GATE PASSED.
- "Shot 1 of the rush; 23 reached you" came the same in both runs with the switch on.

## Not proved, and not said on the page

- "Launcher + spread" is ok with 3 shells, 0 blasts and no hits. The gate asks only for 3 shells there. It was so before this mend.

This closes the ownerless exception from my check below.

---

## Older check

### Check: GUN-KEEPOUT-1, the three notes answered (Coder 5)

**PASS. The one-line mend may go to Coder 3.**

Checked at `0553ec26b` (`survival/gun-keepout-1`), 28 December, park read to add 519. The game code is the same as at `73a314bca`. I ran no Unity.

- **Rifle gate, seed 1, after the mend:** 20 ok, no FAIL, exit 0. Its log has no real exception. The 20 ok before the mend is Coder 3's record, and the page says so.
- **`Gun4SiegeGate`, after the mend:** passed, no errors logged. It was not run before the mend.
- **`GunPlayGate`, before and after:** the same four FAIL lines. The two files are the same to the letter, so I opened the two full logs. They are two separate runs, and the mend was taken out for the "before" run.
- This gate also fires the launcher with the mend: one shell, four targets down, the same as without it. That closes the launcher point in my older check below.
- The page now names seed 2 at 0, and says the hull camera card's aim counts need a new run.

## For the Lead

- `GunPlayGate` stops on an exception ("Index was out of range") in its step 6, the rush. Nothing after that point is run. It was so before this mend, and it has no owner.
- The hull camera card stays held until the aim is counted again on the mended gun, with both cameras.

---

## Older check

### Check: GUN-KEEPOUT-1, the gun took his unseen capsule for a target (Coder 5)

**PASS WITH NOTES. The fault is real, and the one-line mend removes it in both turns where it was found. It may go to Coder 3.**

Checked at `73a314bca` (`survival/gun-keepout-1`), 28 December, park read to add 519. I read the code change and recounted all six fired-round files (12 rounds each). I ran no Unity.

## Notes

1. **Three gate results have no file.** The page gives the rifle gate (20 ok), `Gun4SiegeGate` (passed) and `GunPlayGate` (the same four FAIL lines). No output of them is on the branch, so these are Coder 5's word. Please add the three outputs, and `GunPlayGate` before the mend as well.
2. **The other aim faults in the hull stay.** The page names seed 4 at 180. Seed 2 at 0 is one more: the round stops about 31.5 m short of the aim point, before and after. The enemy there was hit only because it stood nearer than the wall.
3. **The aim counts on the hull camera card (5 of 32 now, 9 of 32 proposed) were made with the old gun.** The mend changes what the gun aims at, so both counts need a new run before the card goes to the director. By the old table, seed 2 at 45 and seed 4 at 45 should leave the "now" list. The new numbers are not known.
4. **Small run.** Three seeds, one view, standing still, aiming and trigger forced. The page says so.

## Holds up

- Before: on seed 2 at 45 and seed 4 at 45 the aim point is the capsule, 1.73 m and 0.70 m from the camera. All four rounds there end on it, 160 to 176 degrees off the view. The enemy on the line is not hit.
- After: in both turns the aim point is the wall the eye sees, 0.00 m apart. The round ends there and the enemy is hit.
- His health stays at 100 in all 72 rounds.
- The other turns behave the same before and after. The enemy is hit in 15 of the 16 other turns before the mend. After it, the enemy is hit in 17 of all 18 turns. The one miss is seed 4 at 180, both times.
- The code change is one condition in `Mine`. `Mine` is used for the aim point, rounds, launcher shells and where an empty case lands. The capsule should count as his in all four. No number changed.
- It merges without a clash into the play branch `da0fae0c1`, and also into `origin/coder4/core-words`. I did not test the three together.

## Not proved

- The launcher and the empty cases with the mend: read in the code only.
- A real mouse, a real machine, and firing while he walks.

