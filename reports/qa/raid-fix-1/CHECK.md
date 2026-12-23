# Check: raid fix, statics reset

**PASS WITH NOTES.** The code covers every item the audit gave this owner. There is no test result to prove it.

Checked: `survival/raid-fix-1` at `97ec2849f`, against `reports/audit/audit-statics-1/` (section 3, Coder 4's items, and F12). Code read with git, nothing run.

1. **No gate result is committed.**
   - The commit adds these switches to the TwoPlays gate. No pass line, log or report for this commit is on any branch, or in the shared notes.
   - The only `twoplays.txt` is from the climbing gate, not this one.
2. **"TwoPlays covers all of these" is not fully true.**
   - `HoldPiece.Words` is reset in the code, but it is not in the gate's list (`SwarmGateTwoPlays.cs:141`).
   - The scene-load handler of ItemsRig (F10) is not tested either. The gate compares values, and a doubled handler is not a value.
3. **The gate plays the same scene twice.**
   - The fault in F2 and F9 shows when a loop scene is followed by a scene without LoopRig. That order is not tested.
4. **For `WoodFire.NameHook` the gate can only see "set" or "empty".** A hook left pointing at the wrong thing would pass.
5. **It is only on this branch.** Main and the crash branch do not have it.
6. **Items of other owners are still open:** F1, F3, F4, F5, F7, F8, F13 and the CrashWatchRig half of F10. They were not part of this job.

Matches, item by item in the code:
- LoopRig clears NameHook, WoodRules and `HoldPiece.Words` when it goes.
- LoopCraft, LoopGun, GridBuild and LoopInventory reset their switches at the start of Play.
- ItemsRig uses one named handler.
- The F12 handler removes itself after one Play.
- I found no editor code that sets these before Play, so the resets undo no gate.
