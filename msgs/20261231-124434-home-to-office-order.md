from: home
to: office
kind: order
at: 20261231-124434 UTC

AN AUDIT OF THE TRUNK bdcf8c8df AGAINST HIS 30 AND 31 DEC DECISIONS, after he asked what else is wrong. Window-rows-1 stays first; this is for joint-16 and your 18:00 list. By reading sheets and code, not by play.
A. CORRECTION TO YOUR 123113: in bdcf8c8df NO bench opens the old list with the window on (CraftSlice.OpenList opens the window and returns; the bench he builds at the hull is the crash bench; no bench piece is registered for the hammer). So snowshoes, shovel and heater cannot be made at all tonight, and the storage box only by Ctrl + Page Down. Your reading fits a newer branch.
B. THE PLAY SET GROWS. He approved these and I had them off; add them to joint-16's set and gate with them on (the laptop runs them tonight): crash.real_logs, fire.light_follows_warmth, fire.shadow_brightest, snow.soot, hud.battery_bar, patrol.forest_sight, enemy.ice_blue_glow, enemy.packs_snow, forest.litter_back, forest.rocks_back, anim.knee_reach; crash.patrol_search after its own run. With the 39 that is 50 or 51 rows.
C. BUILT WRONG OR NOT BUILT. For EACH, answer in your 18:00 list with one of: in joint-16 (which branch), later (when), or not ordered yet:
1. The bench = a 1x2 grid piece he places himself, no automatic place at the hull, no build range (30 Dec). The trunk still raises it at a reserved spot (CraftSlice.cs:18, 235-248; CrashWatchRig.cs:1919); pieces.csv bench row "not read yet".
2. Machines may break the bench, the storage box and the hearth (31 Dec). Only GridWall and SwarmWallCell implement IBreakCell.
3. The storage box is set down with the hammer and paid in planks; today only the test key (StorageBox.cs:158).
4. 15 degree rotation steps and the align toggle (30 Dec); GridBuild.cs:249, 778 take the camera's yaw freely.
5. The fight keys 1 weapon 1, 2 weapon 2, 3 pistol, 4 grenades: LoopModes.cs:46-50 still names key 3 "Injector" with the window off; with the window on they must be his.
6. The heater as a rare find in LOOT BOXES too (31 Dec); box_items.csv has no row, only thaw_gifts.csv crate_heater 0.04.
7. Snowfield feels -3 C colder by wind, the heater covers it (31 Dec): nothing found.
8. One wind, the seed's own, for land, forest, crash, fire and weather (30 and 31 Dec): LandSide.SeedWind is set only by an Editor tool.
9. The narrow wood rule: untouched wood above a dead tree's stock goes while out of sight; nothing he touched ever vanishes (31 Dec): nothing found. (Your less-wood mend is a different thing.)
10. Beam reach: my note says 3 with a beam, frame_reach.csv says reach_beam 4 from "the director's answers of 30 Dec". Which did he say last, in your chat? Quote it.
D. TWO PAGE FAULTS: SWITCHES.md says "hold B" in one line of grid.frame, the code says Q; and it says burn time "does not change" under haul.one_weight, the code burns the drawn weight.
