# Check: VEH-1, vehicle playground

**PASS WITH NOTES.** The gate files show no failure. There is no report page, so the weak results below are said nowhere.

Checked: branch `coder4/veh-1` at `d5ee00a47`: `gate.txt`, `speed.txt`, `quick.txt`, all 5 pictures, the four presets, and the hand-over note. Nothing was run.

1. **Towing on the game's own land ends at 0.0 m/s with all four vehicles, in both Plays.**
   - `gate.txt`: 32, 13, 20 and 13 m in 9 s, then stopped. Without the sledge they cover 118 to 195 m there.
   - The gate passes it and gives no cause. It may be how the test ends; the file does not say.
2. **No report and no list of gaps.** The hand-over is for coders. It does not name any result below.
3. **The worst frame is left out.**
   - `gate.txt`, Play 2, 60 cm, ruts only: one frame of 272.9 ms. The panel picture shows "worst 82.1".
   - The hand-over says only "peaks not better".
4. **The full gate ran one commit earlier.**
   - 1,125 s at `d455cb8d0`. The final sha ran the short gate: one preset, and one towing.
   - The hand-over calls its numbers "measured, final sha". Its 3.8 to 4.6 ms are from the earlier full gate.
5. **The design's steepest slopes are not tested.** SYS-VEHICLE-1 says 21 degrees packed and 16 loose for the sled. The course has 15, 25 and 35 only.
6. **The truck does 13.3 m/s.**
   - SYS-VEHICLE-1 sets 10 m/s as the limit for the sled, and has no truck. The preset says "my own guess, for contrast".
   - I am not sure 10 was meant for every vehicle.
7. **It is not yet a playground by his rule.** Every new one needs the same player, keys, inventory and UI (`one-body-one-world-first`). This has the old body and no pack or HUD. The Lead already holds it back for the one rig.
8. **Four of the five stills are not marked.** Grey boxes, old body, plain grey sky. Only `panel.png` says "PLACEHOLDER hull, stand-in rider pose".
9. **Ice hardly matters for speed.** The top speed on ice equals packed snow for all four. Only the grip time differs. Not mentioned.

Matches: live sliders, save and copy of presets, four types, the towed sledge marked as a stand-in, crawler 4 m/s and up 25 degrees, scout stops at 25.
