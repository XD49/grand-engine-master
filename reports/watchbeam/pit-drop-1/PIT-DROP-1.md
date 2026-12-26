# PIT-DROP-1: the tree let go at the fire pit

Branch survival/pit-drop-1, from coder4/gates-3 @ 580e4eb6b. Test 14e23a215, mend d0b87537f. Not merged anywhere.

## Weak points first
**Which runs burn wood as the game does (read from scenes and code).** The runs at the fire pit (all bearings) are the Loop gate in Survival_Loop itself: game rules, wood lasts x3, no sticks joined. The unit tests (PitDropTests), LeanToGate (Survival_Fire2) and the monster runs (Survival_Swarm) have no camp, so wood burns there three times as fast as in the game (x1); no sticks are joined there either. The tests only look at where the tree lies, LeanToGate at a structure, the monster runs at how a piece is dragged, so I do not expect the wood life to change those answers; not tried.

**Not settled at bearing -110 (Coder 4's runs, 26 December, after mine).** With this mend, 2 of Coder 4's 3 Loop runs lit there (6 and 8 s) and one did not in 120 s: hottest part 0.95, no slide, the inner end 0.74 m from the mark. Coder 4's one run without the mend was red too (0.65 m). In my five runs the tester let the tree go nearer the mark, 0.45 to 0.61 m, and all five lit. So the 13 of 13 below holds only for let-gos that near. The red one looks like the fault this mend was for (hot, not lit), but why it stayed is not known. Lines: branch coder4/gates-3 at ec9dbbb1b, reports/gates3/tree_end_takes.txt.

1. **The mend brings a new fault: the tree cuts into the snow bank.** The end now goes down into the pit, so the middle passes through the pit's edge. Over 5 cm in 2 of 13 let-gos: 7.4 cm (run 5, bearing -110, along 0.64 m) and 5.8 cm (run 4, bearing 0, along 0.20 m). The tree is 10.8 cm thick. Picture: run5_pit_-110.png. The Lead, after the picture: not a bug, it reads as a tree lying in snow; the 5 cm limit is lifted for a tree at the pit's edge. No mend.
2. **Three clean runs took six.** Runs 1, 3 and 5: three of three. Runs 4 and 6: two of three, because the tester never got hold of the tree at bearing 110. Run 2 crashed.
3. **The Loop gate is still red in every run** on two other lines (the axe's swing; the slow frames at night). Both were red in the one run before the mend.
4. The test CostOfABurningStand is red before and after (a time limit: 0.232 and 0.296 ms a tick against 0.200). Crib seed 1 is red before and after (known).
5. I had told the Lead of two other callers. There are more: see "Callers".
6. The pictures at bearing 0 do not show the bank: the camp's rocks stand in front on both sides.

## The fault and the mend
`WoodFireHold.DropEndInPit` lowers the tree's end into the pit and calls `WoodBodies.Put(p, false)`. For a body still awake, `Put` called `Freeze`, which first copies the body's old pose back into the tree. The end was up again: put at 0.060 / 0.600 m, it lay at 0.600 / 0.600 m.
Now `Put` with settle = false stops the body without copying the old pose back. It also calls `Moved` on the fire model, now for a piece that already lay still too, so that piece's heat is worked out again at the next step. No fire rule and no heat rule changed.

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

Every tree that was let go at the fire lit: 13 of 13. The mend was used in 11 of them: at bearing 110 in runs 1 and 3 there is no "pit drop" line, so those two lit without it.
At -110 in runs 5 and 6 the tree did not slide onto the hot wood ("no slide"), the only two of the 13. Its end dropped most there (0.67 and 0.65 m), it cut 7.4 and 4.9 cm into the bank, and it lit last (16 and 14 s). Why it did not slide is not known.
- **Not taken (runs 4 and 6):** the tester stopped 0.93 and 0.94 m from the tree's end and the game said "out of reach". In the takes that worked at that last try it stood 0.88 to 0.94 m away, so this is the edge of the reach (0.95 m). The tree was freshly laid and had not been in the pit, so the mend had not touched it.
- **Crash (run 2):** Unity died showing a frame (D3D12SwapChain::Present, inside dxgi). None of our code is in the listed stack. An editor crash on 23 December ended in the same Unity call. The 23 December stack came there through CheckDeviceStatus and this one inside dxgi, so they may be two causes. Cause not found.

The gate file had extra print lines and one picture for these runs, put in at run time and not in this branch.

## Condition 2: the callers of Put(…, false)
- **The shelter's fixed pieces** (Structures/WoodFireHands.cs:46): its unit tests are green but never call Put. So I ran its own gate, LeanToGate, before and after: 18 of 18 both times, and no printed LEANTO line differs.
- **The crib test:** the same result before and after (seed 1 red at log 16, 3.4 min).
- **Through PlaceAt(…, false).** Read, not run on their own:
  1. WoodFireRig.cs:203, the scene's laid wood: a new body, already stopped. Nothing changes.
  2. LoopInventory.cs:297, the next bar piece laid for the hand: a new body, already stopped. Nothing changes.
  3. CrashWatchRig.cs:518, LayStill: it writes the place again itself after the call. Its end place is the same.
  4. SwarmLife.cs:447, a monster dragging a piece: it calls this every frame. If the piece is still awake at the first call, it now goes to the jaws at once; before, it stayed where it lay for that one frame. **Shown (`facts/monster_drag.txt`):**

     | run (Swarm life gate, check 4) | sticks a monster took | lay behind the jaws at the first call | later slips |
     |---|---|---|---|
     | without the mend, bodies woken by the probe | 5 | all 5, by 0.36, 0.36, 1.23, 1.47 and 1.46 m | 19, the most 0.16 m |
     | with the mend, bodies woken by the probe | 6 | none | none |
     | with the mend, as the game has it | 5, two of them awake by themselves | none | none |

     So the mend also ends the slips while a stick is dragged, which I had not foreseen. The gate's check 4 passes in all three (4 of 6, 4 of 6 and 5 of 6 sticks moved over 1.5 m, the farthest 4.5, 4.4 and 4.1 m).
     **The gate as a whole is red in all three runs, with and without the mend, on one line: C3, the take of the core** (`facts/monster_gate_lines.txt`, all result lines). It wants the word "the core: hold F to take it" on the screen
     and reads another there ("the fire is down to embers: feed it" without the mend, "machine scrap" twice with it); the core is taken all the same. 29 other lines pass in each run. The mend did not make it; why another word stands there I did not look into (the gate is Coder 4's).
     All three runs went to the end. The run without the mend has no drag line after frame 8397 because the probe writes only a piece's first four calls and calls on a body still awake, and none came later there.
     Weak: one run each; no run without the mend and without the probe's waking, so how often he would have seen it before is not known. A stick still goes from where it lies to the jaws in one frame, over a metre at times;
     that was so before (one frame later) and is in the monster's code, Coder 4's. Read from numbers, not seen.
  5. CrashWatchRig.cs:637, settle passed in (found by the Checker): the piece is new there, so no change is expected. Not run on its own.

## Condition 4: the older GATES-2 reds
It explains one kind: bearing -110, the tree in the fire but its end lying level above the wood (heat 0.95, not lit in 120 s). 
The older reds where the tree never came to the fire are the **test's** fault, of two kinds, with one part still open:
- **3 m and 16 m off:** the tester pressed F to let the tree go. In a world with the bag, F only takes and Q lets go (F-TAKE-ONLY, the director 19 December, LoopInventory.cs:115). So the tester still held the tree when it went for the other end, and the log says "dragged thin tree" at each of those takes. The tester presses Q since GATES-3 (8f6e23c48); the five finished runs here have no such red. In all three older runs the third bearing (-110) was "not taken" with the tester standing still 20.8 m from the tree, nothing in hand. It came after the tester had walked off with the second tree (16 m), and it has not come back in the five finished runs, but I did not find what held it there. That one stays open.
- **Not taken (runs 4 and 6):** the game refuses a take over 0.95 m (takeReachM, measured flat from the body to the end) and says "walk to its end". The tester walks toward a point 1.6 m beyond the end and stops 0.8 m short of it, so it can stop up to 1.7 m away; it then creeps closer over seven tries and ends at 0.88 to 0.94 m. That is the edge of the reach: a print of 0.94 m was taken once and refused once. The tester prints its distance a few frames before the key, and the game measured more than 0.95 m at the key. A player can walk closer (the tester stood at 0.82 m in an older run), so nothing in the game stops the take. The mend belongs in the tester (LoopGate.cs, TakeEndOf, Coder 4's file): walk to a point at the end itself. Not done here.

## Facts
facts/tests.txt, loop_gate.txt (the five finished runs), loop_gate_before.txt, run2_crash.txt, shelter_gate.txt, older_reds.txt. Pictures: run5_pit_-110.png, run5_pit_0.png, run5_pit_110.png (Loop gate, snow falling, the debug figure).
