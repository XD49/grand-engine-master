# PIT-DROP-1: the tree let go at the fire pit

Branch survival/pit-drop-1, from coder4/gates-3 @ 580e4eb6b. Test 14e23a215, mend d0b87537f. Not merged anywhere.

## Weak points first
1. **The mend brings a new fault: the tree cuts into the snow bank.** The end now goes down into the pit, so the middle passes through the pit's edge. Over 5 cm in 2 of 13 let-gos: 7.4 cm (run 5, bearing -110, along 0.64 m) and 5.8 cm (run 4, bearing 0, along 0.20 m). The tree is 10.8 cm thick. Not mended. Picture: run5_pit_-110.png.
2. **Three clean runs took six.** Runs 1, 3 and 5: three of three. Runs 4 and 6: two of three, because the tester never got hold of the tree at bearing 110. Run 2 crashed.
3. **The Loop gate is still red in every run** on two other lines (the axe's swing; the slow frames at night). Both were red in the one run before the mend.
4. The test CostOfABurningStand is red before and after (a time limit: 0.232 and 0.296 ms a tick against 0.200). Crib seed 1 is red before and after (known).
5. I had told the Lead of two other callers. There are more: see "Callers".
6. The pictures at bearing 0 do not show the bank: the camp's rocks stand in front on both sides.

## The fault and the mend
`WoodFireHold.DropEndInPit` lowers the tree's end into the pit and calls `WoodBodies.Put(p, false)`. For a body still awake, `Put` called `Freeze`, which first copies the body's old pose back into the tree. The end was up again: put at 0.060 / 0.600 m, it lay at 0.600 / 0.600 m.
Now `Put` with settle = false stops the body without copying the old pose back. No other line changed; no fire rule, no heat rule.

## Condition 1: red before, green after, then the gate
Tests (FireScene + Fire): 183 of 188 before, 186 of 188 after. The three pit tests turned green.

| run | bearing 0 | 110 | -110 | deepest in the bank (0 / 110 / -110) |
|---|---|---|---|---|
| 1 | lit, 12 s | lit, 13 s | lit, 12 s | 2.4 / 0 / 0 cm |
| 2 | crashed, about 1 minute in | | | |
| 3 | lit, 12 s | lit, 12 s | lit, 13 s | 3.4 / 0 / 0 cm |
| 4 | lit, 12 s | not taken | lit, 13 s | **5.8** / - / 0 cm |
| 5 | lit, 13 s | lit, 13 s | lit, 16 s | 3.3 / 0 / **7.4** cm |
| 6 | lit, 13 s | not taken | lit, 14 s | 0 / - / 4.9 cm |

Every tree that was let go at the fire lit: 13 of 13.
- **Not taken (runs 4 and 6):** the tester stopped 0.93 and 0.94 m from the tree's end and the game said "out of reach". In the runs where it took it, it stood 0.89 to 0.90 m away. The tree was freshly laid and had not been in the pit, so the mend had not touched it.
- **Crash (run 2):** Unity died showing a frame (D3D12SwapChain::Present, inside dxgi). None of our code is in the listed stack. An editor crash on 23 December ended in the same Unity call. Cause not found.

The gate file had extra print lines and one picture for these runs, put in at run time and not in this branch.

## Condition 2: the callers of Put(…, false)
- **The shelter's fixed pieces** (Structures/WoodFireHands.cs:46): its unit tests are green but never call Put. So I ran its own gate, LeanToGate, before and after: 18 of 18 both times, and no printed LEANTO line differs.
- **The crib test:** the same result before and after (seed 1 red at log 16, 3.4 min).
- **Through PlaceAt(…, false), read and not run on their own:** the scene's laid wood (WoodFireRig.cs:203) and a new bar piece (LoopInventory.cs:297) have a new body, already stopped, so nothing changes. The crash site's LayStill (CrashWatchRig.cs:518) writes the place again itself. A monster dragging wood (SwarmLife.cs:447): if the piece is still awake, it now goes to the jaws at the first frame instead of one frame later.

## Condition 4: the older GATES-2 reds
It explains one kind: bearing -110, the tree in the fire but its end lying level above the wood (heat 0.95, not lit in 120 s). It does not explain the older reds where the tree never came to the fire (inner end 3 m and 16 m from the mark, or not taken). Those stay open.

## Facts
facts/tests.txt, loop_gate.txt (the five finished runs), loop_gate_before.txt, run2_crash.txt, shelter_gate.txt. Pictures: run5_pit_-110.png, run5_pit_0.png, run5_pit_110.png (Loop gate, snow falling, the debug figure).
