# Check: WALK-UNARMED-1, the walk with the rifle on his back

**Update at `ef5d6083d`: PASS WITH NOTES.** All four repairs are on the page. The new table of sideways and backward steps matches the gate file.

- **Sideways is now measured before and after, and it is not smaller.** Before, he was turned 50 to 65 degrees to the right on every side step. Now he is turned 45 to 70 degrees into the step. The page says this openly.
- **The crash-world gate has its lines now:** passed, 0 errors. But it never walks him with the rifle on his back. It puts the rifle there, takes one still and brings it back. So it shows that nothing else broke. The new walk itself is proved on the bench only.
- **Wood in his arms** is on the page as not tested.

**For the Lead, still open:** the crouch, 1.95 or 1.89 m/s (note 2 below). The new gate lines confirm 1.89 in the crash world.

## Older check

**PASS WITH NOTES.** What the director saw is repaired for standing, walking and running forward: he no longer walks turned to the right. One claim has no proof in the folder.

Checked at `3079d2bb6` (branch `survival/walk-unarmed-1`): the page, the gate lines, the code change, the settings file and 16 of the stills. I did not run Unity.

1. **"Crash-world gate passed, 0 errors, 0 exceptions" has no file.** The folder holds the walk gate and the two lists of red lines from the bench. Please add the crash-world gate's lines. This is the gate that matters most for the merge.
2. **For the Lead: this change also makes him crouch 3% slower,** 1.95 to 1.89 m/s. `MixBody.cs:608` takes his crouch speed from this number, so it is his real speed and not only the picture. Nobody ordered it. The page says so and offers to put it back. The cause is one crouch clip that was measured again. The backward walk, 1.98 to 1.82 m/s, is only the speed of the clip. I found no use of it as his own speed.
3. **Walking with wood in his arms is not named as untested.** The gate only lets his arms hang. In this loop he walks far with wood, so it is a common case without the rifle.
4. **There are no "before" numbers for sideways and backward.** The page is honest that he still looks turned there (shoulders 44 and 42 degrees). It cannot say if that is better or worse than before. Backward it gives the hips, 37 degrees off. The shoulders are 45 off in the gate file.
5. **Weak point 9 does not add up as written.** 2.18 over 1.67 is x1.31, not x1.17. The gate line shows why: 13% of the run is mixed in. One clause repairs it.

**Holds up:**
- Every number in the table is in the gate file.
- The stills agree. Before, he stands and walks with his body turned and one leg out. Now he is square from behind and from the side. With the rifle in his hands he looks as before.
- The two bench lists are the same 21 climb lines, with the switch on and off.
- The code matches the text: the 0.5 s wait, the 0.4 s blend, and the chest turn that goes off with the plain set. `plainWalk` at 0 gives the old walk.
- The settings file changed in many lines. Apart from the clip rows, the only old values that moved are the two crouch numbers. The removed lines are read nowhere in that code.
- The missing clip `climb stand to freehang` was already missing in the controller on `survival/sleeper-1`.

**The higher idle limit, 5 to 8 degrees:** it is said openly. The result, 5.2, would have failed the old limit by 0.2.

**Not proved:** a walk by hand in the crash world, sprint, crouch, running sideways, wood in his arms, and the walker gate. All but the wood are on the page.
