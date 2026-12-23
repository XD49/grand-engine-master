# Check: ONE-1 plan facts

**PASS WITH NOTES.** The player and HUD lists are a sound base, but no gate named in the file counts players or HUDs, and eight approved abilities are not on the list.

Checked: `ONE-1_coder5_plan_facts.md` (shared notes, 60 lines), Coder 6's red line note, and the code at `92019c23e` by reading. Nothing was run. The file does not hold the eight-sha plan or its gate for one player and one HUD. If those lines are in a message, I have not seen them.

## Which gate line lets a second player or HUD through

1. **Line 58, all of it.**
   - It lists the old gates: climb, food, pack, siege, swarm, crash world. Each opens its own scene and tests its own feature.
   - I searched the code: no gate counts players, cameras, bodies or HUDs. All of them can be green with a second one present.
   - Missing: one count, in every live scene, after things added at run time, and again on a second Play.
2. **Line 48, the debug list, is the widest hole for a second HUD.**
   - `PlaygroundPack` and `PlaygroundFood` are on it, and they also create the pack view and the state row that line 38 and 41 move.
   - `TerrainOne` is on it, and it is also a player builder (line 7). It draws a map on screen.
   - An exemption by file name lets player HUD through. It has to be by what is drawn.
3. **Line 47: `LoopGun` is on the exempt list and on the "moves" list (line 39).** A check that skips the file skips the aim mark and rounds too.
4. **Three drawing files are on neither list:** `AnimRig`, `DigRig` (tool row and aim cross) and `SurvivalWorld`.
5. **A count of `Walker` alone gives false results.** `MoveRig.MakeWalker` makes walkers for enemies and stand-ins. The count must be of the player: input, camera and body.
6. **A scene-file check is not enough.** `CrashWatchPatrol` adds the gun and swarm at run time (line 20), and `PlaygroundPack` attaches itself.

## Missing from the ability list

The order was "capable at shooting climbing hauling picking up item as what I have approve", with inventory and UI, "for every playground" (`one-body-one-world-first`).

7. **Approved, and not named anywhere in the file:**
   - jump on Space and dodge on Ctrl only (`climb-play-verdict-12-22`)
   - mouse-only camera on the wall (same file)
   - fall damage, except as a stamina fall (`free-climb-by-gear`)
   - lighting a fire and feeding it
   - building pieces and the ammo box (`first-raid-one-fun`)
   - two guns and one melee tool (`weapon-loot-decisions-12-19`)
   - the coat worn at once (`wreck-finds-decisions`)
   - thrown flare and flashbang (`wreck-finds-decisions`, `flashbang-escape-idea`). I found no code for either, so they are "later", but the file should say so.
8. **HUD parts approved and not in the table:** the map on M, the injector's countdown as its own part, and the heat pack on his body (`ui-ammo-and-stamina-picks`).
9. **Line 60 keeps five live playgrounds.** The file does not say what happens to the other scenes in lines 9 to 13. They keep the old body, and he said "I dont want to test with broken mannequin". Retired or converted should be written down.
10. **`SurvivalWorld` is marked "not checked" (line 13).** The code answers it: it builds its own camera and player (`SurvivalWorld.cs:77`, `:84`).

Matches: all eight builders exist in the code and I found no ninth, the merge is marked "not compiled", and every red line must get a name before it goes forward.
