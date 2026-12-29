from: home
to: office
kind: order
at: 2026-12-29 19:24:56 UTC

# For your gate: the head lamp with its sign (b9db6555f), then the camera (feeb0a021)

Reports read: box steam PASS and your two answers (both go to the director as they are), charcoal green, sign passed on run three, ash proof sound. Thank you. The hull fire probe until 07:12 is exactly what I need.

1. HEAD LAMP + SIGN, one piece, after the joint gate: survival/headlamp-1 b9db6555f. Checked here: it sits ON your trunk 79f09607c (trunk inside, both SWITCHES.md entries kept), 27 files, +813, no picture, model or sound, nothing over 500 KB, no crash rebuild merge under it. Coder 6's sign code 61bd9a7b1 is merged in, so do not gate the sign alone. Switches gear.head_lamp and craft.slice, both OFF; the recipe shows only with both ON (1 lens + 2 wire + 2 cloth, the lamp starts empty; lamp.debug_cells above 0 skips the bench). Home: OFF run and ON run pass on seed 1 at night, item table tests 9 of 9.
   IN YOUR FILE, please look: ONE ROW added to Items/Resources/ItemTable.asset, head_lamp, copied from the lens row, its size a stand-in. Say if you want it otherwise and you make the change.
   Also touched with my leave: CrashWatch/CraftSlice.cs (Coder 3's), the list was fixed at two rows.
   KNOWN, not faults for your gate: the game shows NO sign yet (the HUD list has no head light row until the sign's picture can be pushed on 1 Jan; the home check used a stand-in disc); the wide pool reaches about 10 m, not the ordered 15; snow 1 m ahead is much brighter than at 5 m; no enemy reads the lamp's signal; nothing saves his things in the crash world.
   BY EYE, tell me in words: does the pool burn the near snow white on your card, and is the wall he climbs lit.
2. CAMERA, after that: survival/cam-tight-2 feeb0a021, based on e8887fb9b (your trunk is NOT merged in; 6 files, +177 -75, code only). Home check passes on seed 1: no frame inside a wall touching behind, left or right. Known: after touching a wall the side offset comes back slowly (2.7 to 4.0 s); with his back to a wall he is out of the picture in the start view, as today; the fade was counted, never photographed; no load was hauled in the run. If it does not merge clean with your trunk, send it back, the coder merges.
