# Check: AUDIT-STATICS-1

**PASS WITH NOTES.** Every line I looked up says what the report says. The notes are small.

Checked: `reports/audit/audit-statics-1/` at `8e60ce4ed` against `219e5ff20` (tip of survival/siege-join), `305a41f00` and `c48cb579a`.

**Spot check: more than ten claims, all right.** Among them:

| Claim | Result |
|---|---|
| F1 `FakeBounce.cs:22` | right |
| F2 `WoodFire.cs:266` | right |
| F3 `SnowIntensity.cs:28`, and `LookTest.cs:163` does not clear it | right |
| F4 `ViewOptions.cs:7,8,14`, reset only from `TerrainOne.cs:80` | right |
| F5 `TrunkRig.cs:218` | right |
| F6 `LoopCraft.cs:214` | right |
| F7 `GateRun.cs:11,15-16` | right |
| F8 `CursorGate.cs:9` | right |
| F9 `LoopInventory.cs:76`, set from `LoopRig.cs` | right |
| F10 `ItemsRig.cs:73`, `CrashWatchRig.cs:24` | right |
| F12 `SwarmGateFirstRaid.cs:225` on `305a41f00` | right |
| F13 `DirectorWalk.cs:21,38` | right |
| F0: the raid resets are on `305a41f00` and not on siege-join | right |

I also searched the runtime code for static fields myself. Every changeable field my search found has a row in the appendix.

1. **No leak has been seen happening** (line 6). The severities come from reading code. The report says so and names the cheapest proof (line 204).
2. **The fix for F4 leaves one switch out** (line 148: "call the existing `Reset()`").
   - `Reset()` does not touch `DebugKeysNeedAlt` (`ViewOptions.cs:12`).
   - The appendix (line 122) says `OneRig.cs:169` rewrites it each frame. That holds only in a scene with `OneRig`.
   - This is the same kind of leak as F4, in a scene without that rig.
3. **F7 has two ratings.** The gaps list puts it under "six smaller leaks" (line 12). The table says Medium (line 35).
4. **Gap 2 can be misread.** It names three leaks, F1 to F3. The table has four more at Medium (F8, F7, F12, F13), each only after a stopped gate or a menu.
5. **One changeable container has no row,** although line 199 says all have one: `FireView.cs:586 keyAt`, a fixed array. I did not trace whether it can matter.

Matches: the totals (14 + 41 + 31 + 12 + 42 + 116 = 256), the project setting, and which branch holds what.
