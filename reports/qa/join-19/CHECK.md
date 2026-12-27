# Check: JOIN 19, the gun mend on the play branch (Coder 3)

**PASS WITH NOTES. The merge is clean, all counts are right, and the fault does not show in the turn where it was found. The notes are about what the page leaves out; none asks for new code.**

Checked at `fa3e69eb4` (`survival/sleeper-1`), 27 December, park read to add 525. I made the merge again on paper, recounted every gate file, compared them with join 18, and read all twelve fired rounds. I ran no Unity.

1. **The 31 m turn is a known open fault, and the page does not say so.** It is seed 2, turn 0. The hull wall stops the round 5.3 m from the muzzle, while the eye sees ground at 38 m. It is in my check of GUN-KEEPOUT-1 (`7166c0819`). The Lead now puts it with CAM-TIGHT-1 (add 525). The page calls it only "another matter".
2. **"6 of 6" does not mean he hits what he sees in every turn.** In turn 0 the gate set the stand-in enemy at 6.1 m, in front of that wall. By the same line, an enemy farther off than the wall would not be hit. That is my reading, not a run.
3. **The missing red run is not a real gap.** The page counts it as a weak point. Seed 2 at 45 is the turn that was red on Coder 5's branch. Here its aim point is the wall the eye sees, 0.00 m apart, and the enemy is hit.
4. **The mended `GunPlayGate` is not in this join.** It came later on Coder 5's branch (`09fea1c91`, gate file only). On the play branch that gate still stops on its own fault. The page says only that it was not run.

**Holds up**

- The merge gives the same files as mine. Against join 18 the game code differs by one condition, in `LoopGun.cs`.
- Counts: rifle 20, fired rounds 3, hold 157, first black 4, restart and raid 78, night 7, sound 20, gaps 4, axe 22. No red and no exception.
- All files with a join 18 twin are new runs, not copies. In the six I compared line by line (all but rifle, first black and fired rounds), the ok lines are the same but for the numbers.
- "I know of one such" is right: only `HoldRig.cs` (129 and 170) makes a collider with that name.
- My three lines on join 18 are now on the page, and they are right.

**Not proved**

- Seed 4 at 45 on the play branch, a shot fired by hand, firing while walking, and a quiet-PC round. The page names the first, the second and the last.

**For the Lead**

- Nothing here holds the first play.
- Seed 2 at 0 now belongs to CAM-TIGHT-1 (add 525). Does seed 4 at 180 go there too? It is the same kind of fault.
- GUN-KEEPOUT-1's later gate mend (`09fea1c91`) still has to come over some day. It holds nothing.
