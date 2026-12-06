# Build A check list (roadmap M1-12)

Branch `coder1/build-a`. Coder 1 wrote this without Unity (home PC quiet); PC1 does the first real build.

## Build it (PC1)
1. Pull main with the branch merged. Close the editor if you use batch mode.
2. Either:
   - **Editor:** menu **Grand Engine > Build A**. It opens the folder when done.
   - **Batch:** `Unity.exe -batchmode -quit -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.BuildA.Batch -logFile build_a.log`. Exit code 0 means it built; search the log for `BUILD A`.
3. Out: `Builds/BuildA_<date>_<short sha>/GrandEngine.exe` (`Builds/` is git-ignored), with `build_info.txt`: stamp, size, time, errors.
   - Windows 64-bit, development build off, one scene: `Assets/_Game/Graybox.unity` (the game).
   - The stamp reads `A <short sha> <date>`. A `+` after the sha means the build had local edits: rebuild from a clean checkout before it goes to the director.
4. Zip the whole folder for the director. Don't copy only the exe.

## First 2 minutes (PC1, then once on the director's PC)
- [ ] It starts with no dev overlay and no "Development Build" mark bottom right.
- [ ] **Fresh save:** `first_run.txt` appears next to the exe on the first launch. No cores or relics from earlier, and the sound set is A with the old mix (the defaults). Delete `first_run.txt` to make the next launch fresh again.
- [ ] **Log:** `PlaytestLogs/session_<date>_<time>.jsonl` appears next to the exe and grows while you play. Its first line `session_start` carries `"stamp":"A <sha> <date>"` and `"editor":false`.
- [ ] **Pause:** with nothing open (no window, not at the lever, nothing in hand, not in build mode), Esc pauses. The screen dims and time stops; `PAUSED`, "Esc: back to the game" and a Quit button show, with the stamp small in the bottom-right corner. Esc resumes. The stamp is never on the HUD.
- [ ] **Esc order:** Esc in a window closes the window only, and Esc at the lever steps out only; neither pauses.
- [ ] **Quit:** Quit closes the game, and the log ends with `quit` then `session_end`.
- [ ] The first-10 opening plays as in the editor (start pile, ore, the crank, the first fire). Frame rate stays steady at the target resolution.

- [ ] **Dev keys off:** F1, F2, F6, F7, F8, F9, F10, F11 and F12 do nothing. Launch with `-dev` and they work again. session_start says `"dev_on":false` (true with `-dev`). Bot arguments still work.
- [ ] **Sound picks with no switch touched:** the gun is take B, the Kindler death is take B, and hits play the v02 armour/weak clips. Good and perfect shifts keep the old (A) sounds and a missed shift plays B. The loudness mix is the new one: the factory ducks in a fight.

## After the director's 30 minutes
Collect `PlaytestLogs/session_*.jsonl` from the build folder. One file per launch. The F9 markers are the director's "feeling" notes.

## Not covered yet
- The log name is `session_<date>_<time>.jsonl`, not `.log`: the existing bot and report tools read the jsonl.
- J (craft a clip) is still a live key. It is in Coder 2's Fight.cs and not a debug view.
