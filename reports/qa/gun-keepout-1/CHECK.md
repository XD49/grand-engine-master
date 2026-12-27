# Check: GUN-KEEPOUT-1, the gun took his unseen capsule for a target (Coder 5)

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

