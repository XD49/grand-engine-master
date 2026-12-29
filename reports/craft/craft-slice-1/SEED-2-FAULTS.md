# Craft slice, seed 2: the four faults (for the office Coder)

Coder 5, 29 Dec 2026. Work on this stops here: the crafting code moves to the office.

**Weak points first**
- One fault is in the game and is **not fixed**: fault 4.
- The corrected probe ran on seed 2 before trunk `ba269c6f0` was merged in. It was not run again on the merged branch.
- Only seeds 1 and 2 were looked at.
- Seed 1 passes with the corrected probe.

First run on seed 2, trunk `6039b6ff2`: 4 failed. With the corrected probe: 1 failed, fault 4.

| | The red line | Cause | Where | State |
|---|---|---|---|---|
| 1 | a held F takes all that lies near: scrap metal 0 to 0, cloth 0 to 0 | The probe pressed F during the first black screen. The game drops keys then. | the probe | fixed |
| 2 | a tap of F takes that one piece: scrap metal 0 to 0 | the same | the probe | fixed |
| 3 | the bench is offered under the crosshair | The probe measured the floor wrongly, so he looked from the wrong place. | the probe | fixed |
| 4 | he walks to 0.9 m in front of the bench: his feet +30 cm from the bench's foot height | The bench stands on the snow bank at the hull's nose. | the game | **open** |

The probe fix is "CRAFT-SEED2-1" (`20b5bf794`) on `survival/craft-seed2-1`, in `CrashWatch/Editor/CwProbeCraft.cs`.

## Fault 4: the bench stands on a slope

- The floor at the bench's corners, against its foot: front left -42 cm, front right +63 cm, back left -56 cm, back right +54 cm.
- On seed 1 the corners are within 15 cm.
- The bench's spot is chosen in `CrashWatch/CrashWatchRig.cs`, lines 1841 to 1858 (Coder 3's file; the crash site is locked).
- That code checks the floor at the spot's middle and at one point in front. It never checks the four corners.
- On seed 2 it tried 120 spots, 2 to 4 m from his wake place. One fitted, and that one is on the bank. 101 were refused as not on his floor.
- So a corner check alone would leave seed 2 with no bench spot.

**My proposal, not decided:** search wider than 4 m and add a corner check. Both are needed.

## To run it again

The switch `craft.slice` must be on, from a switches file given with `-mySwitches`.

    Unity -batchmode -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw31 -cw38 -cwCraft -cwSeed 2 -mySwitches <file> -logFile <log>
