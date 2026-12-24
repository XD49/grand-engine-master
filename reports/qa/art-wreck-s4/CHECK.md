# Check: ART-WRECK-S4, the small wreck (third look)

**PASS.** Both faults are corrected.

Checked at `9acacfbf7`: `tail4.py`, the sheet and the page. I did not measure the new FBX files again.

1. **The gun and its rag lie on the case.** The lid went from 0.335 to 0.250 m. That is the 8.5 cm I had measured. The sheet shows no gap.
2. **The dark still now says "FORCED: ashes are cold in the game".**
3. **The page says that the director has sent this wreck back** until the whole plane is designed (ART-PLANE-1). So nothing here goes into the game yet.
4. **ART-CLOTH-2:** my two notes (0.46 m on steeper ground, far cloth with the same triangles) are on its page as points 8 and 9. That job is closed.

---

## Older check

### Check: ART-WRECK-S4, the small wreck (second look)

**STILL SEND BACK.** Nothing has changed since my first read.

Art's message says that the corrections were pushed earlier in `6f9d8b891`. That is the version I sent back. No later commit touches the wreck or its page.

1. **The gun and its rag still float about 8 cm over the ammo case.** `tail4.py` line 7 still says `LID = .335`. The case's top is 0.26 m over the floor.
2. **The still with glowing ashes still does not say that this look is forced.**

---

## Older check: ART-WRECK-S4, the small wreck with 10 pieces of wood and the light gun (first read)

**SEND BACK, for one number: the gun and its rag hang in the air.** The rest passes.

Checked at `6f9d8b891`: the page, the sheet, the fbx files, `check4.py` run again, and my own measure of the case, the rag and the crewman. I ran no Unity.

1. **The rag and the gun float about 8 cm over the ammo case.** In the files the case's top is 0.26 m over the floor. The rag's middle lies at 0.34 m, and the gun on it. `tail4.py` line 8 says `LID = .335`. The gap shows in the sheet, "THE LIGHT GUN, worn, close", under the rag's left corner. The page says the gun "lies on a pale rag on the closed ammo case".
2. **One picture with a forced look does not say so.** The ashes glow in "FROM THE DOOR, little light, no flames". Con 7 says they must be cold when he arrives. The rule is that anything forced is written on the still.
3. **The wood places do not match SYS-FINDS-2 line 66,** "All 10 pieces now lie inside". Art follows the Lead's order: 2, 4 and 4. The Systems page still has it as an open question.

**Two of Art's open points can be closed:**
- **The case does not touch the crewman.** They are 5 cm apart.
- **The loose wood cannot catch from a campfire of ordinary size.** In `WoodFire.cs` a flame touches wood up to 0.12 m away. A fire under 200 kW only dries wood that it does not touch. The nearest loose piece is 0.85 m from the fire's middle.

**Holds up:**
- Ten marks: 2 loose, 4 under the bed, 4 outside in each of the four snow files. No old second set.
- Room: the tightest way is 0.46 m, and he needs 0.39 m.
- The four outside are all in sight on 3, 11, 15 and 20 degrees from the three places on the way in. From 15 m down the hill: 4, 3, 2 and 2. From the far side: none.
- Triangles: wreck 1,368, snow 412 and 32, far 632, gun 244, rag 16.

**For the Lead:** with your split, a player who misses the four outside mostly dies that night if he lights the four under the bed at 20:00 (SYS-FINDS-2: both wind sides on seeds 1 and 2). Art's page says it too.

**Not proved:** the gun in the crash world, which has only the rifle; the wind with the case moved; anything in the game. "At most about 60 pixels wide" I did not measure.
