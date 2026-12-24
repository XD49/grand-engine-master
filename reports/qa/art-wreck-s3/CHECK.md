# Check: ART-WRECK-S3, the wreck T, third version

**PASS WITH NOTES.** The lift, the hole, the snow, the wind and the room all repeat.

Checked at `62cd17e7b`: the page, the sheet, the fbx files, and Art's own tests run again in Blender. I ran no Unity.

1. **"With everything in place" does not include the wood.** The function in `check3.py` has a setting for wood and never uses it. I put both wood plans in and counted again. Nothing changes: 0.46 m at the locker is still the tightest. So the claim is true, but Art's test did not show it.
2. **The four loose pieces lie 2.5 to 2.6 m from the fire, not 3 m.** 3 m is to the middle of a piece. The eight under the bed are 1.7 to 1.9 m from it, and the page does not say so. In today's code wood that no flame touches cannot catch from a small fire (`WoodFire.cs`, `noContactHeatMax`). So "cannot catch" holds for both plans, but because of that rule, not the distance.
3. **The far swap at 120 m has little room, and only one slope is counted.** The page says both. LD-ABOVE-2 puts five wrecks on 12 to 15 degrees, so those worlds are not covered.
4. **"Use the nearest file" leaves gaps between slopes.** The files are for 3, 11, 15 and 20 degrees. On 7 degrees the nearest is 4 degrees off, and no picture shows such a mismatch.
5. **The lamp and the hole at night are not shown.** The caption line says day light outside and firelight inside. The wreck is where he spends a night.

**Holds up:**
- The whole lift table, the ramp at 27 degrees at most, the mound's foot at 8.0 and 14.5 m on 20 degrees.
- The hole: 1.42 m from the fire, its top edge 7 cm under the 2.7 m ceiling.
- Snow lines that reach the fire: 0% straight down and at 15 and 30 degrees, 5 to 6% from 45 on. Version 2: 67% straight down.
- Wind stopped: 88, 86 and 87%, worst 56%.
- Triangles: 1,368, snow 412 and 32, far 632.
- The far swap, 16 directions, door shut and open: worst 7.3 at 100 m, 2.8 and 2.7 at 120, 3.0 at 140. The 140 m is right on the limit.
- The crewman and the pistol are marked as proposals.

**About the doubt on version 2's far count:** its camera was not under the snow. That count stood on level ground (`render2.py`, line 39). It simply says nothing about slopes.

**For the Lead:**
- The pistol breaks the rifle-only rule (first-raid-one-fun). You already lean to dropping it.
- The wood plan: your order to Art takes 2 loose and 8 under the bed. The file has places for 4 loose and 8 under the bed, so two loose places are over.

**After the director's answer (24 Dec, card sys-finds-1):** ten pieces of wood are approved, so 2 loose and 8 under the bed stands. A worn light gun in this wreck is approved too, if a coder confirms that it exists in that world. The pistol itself was not named.

**Not proved:** smoke and snowfall in the game. The page says so.
