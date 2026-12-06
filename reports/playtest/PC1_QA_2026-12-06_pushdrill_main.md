# PC1 QA, 2026-12-06: push-drill f2c5ac30 and main baseline

Standing OK from the director (his words in the PC1 chat): "yes aand stand yes yes for all requiest from home lead".

## Push drill: f2c5ac30 merged locally into main 0428f20f (merge not pushed)
| Check | Result |
|---|---|
| Edit-mode tests | PASS: 70 passed, 0 failed, 1 skipped (known) |
| Tutorial | PASS (2026-12-06_13-18_tutorial.txt) |
| Gym push drill, start 85%, scripted revs, waves on | PASS: log PC1_2026-12-06_pushdrill_gym.txt |
| Ignite needs ore after leaving the Gym | PASS |

Gym drill (script lit the engine on the lever deck, revved every 6 s, God on):
- The bar filled from 0 to 100% and ended FULL at 6:44 (revs 25, so output ran up to x1.5).
- Steps rose to 8 (best held 8); bonus timer 50/45. Two melts, so two stalls (x1.0, step 0, a face scarred). After the 2nd stall the engine sat cold and my script did not crank it; the bar kept filling at base only.
- Waves arrived on the clock: 0:04 wave 1, 0:50 wave 2, 1:40 wave 3, 2:30 wave 4, 3:02 a face falls, 3:24 wave 5, 4:12 wave 6, 4:34 the Ladle, 5:00 wave 7, then overtime 1 at 6:06. Alive raiders rose to 35 at most.
- Ignite knob: ignite_needs_ore was 1, set to 0 when the drill started, back to 1 when it ended, and 1 after leaving the Gym into the normal game with the drill still running. In the normal game with 10 coal and no ore the hint read "add ore to ignite" (IgniteBlock "ADD ORE TO IGNITE").
- Console, first Play session after a recompile: 0 errors, 0 warnings.

Findings:
1. The panel's Start button leaves the Driver on the floor 2.5 m south of the lever stand. F does nothing there: the engine only lights on the lever deck (Layout.AtLever), and the Gym also starts with the gun out (Fight.On). Without climbing the stair and holstering, the drill runs at base output with no revs. Hint at the spot: "Up the stair at the lever, hold F: ignite the engine".
2. In later Play sessions in the same editor (no recompile between), Swarm.Draw threw MissingReferenceException ("Material has been destroyed") every frame, 40-57k errors per run. It happens with a plain swarm and no drill too (4-trial test), and Swarm.cs is not in the branch diff, so it looks like a stale static Material after re-entering Play mode. Editor only; first run after a recompile is clean.
3. The drill's bar fills at 85% with no revs at all (7:21), so the bar alone does not show whether revs matter much at the base level; with revs the bar filled at 6:44 after two melts.

## Main baseline at ce13ac49 (head when run; the Lead named 7c2494e7)
- Tests: 66 passed, 0 failed, 1 skipped (known).
- Tutorial: PASS (2026-12-06_13-55_tutorial.txt).
- bot 20 (2026-12-06_13-56_bot20.txt): raid 1 at 12.0 HELD (13/13 killed, downs 0), raid 2 at 20.0 (15 pts); shipped 6810/2000, burns 6, meltdowns 1 (the first charge at 1.0 min, "MELTDOWN (load lost)", stage 90/2000), flameouts 0, bars 164, teleports 0.
- Earlier on main 0428f20f (2026-12-06_13-12_bot20.txt): tests 65/0, tutorial PASS, raid 1 LOST (12 of 13 killed), meltdowns 0, integrity 100, teleports 1.
