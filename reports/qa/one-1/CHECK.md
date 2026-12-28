# Check: ONE-1 sha 2, one player rig

**PASS WITH NOTES.** Accept. The gate file shows one player, one camera, one body and one listener at every moment it counts.

Checked: `survival/one-1` at `1e017d397`: the report, `player_rig_gate.txt`, `PlayerRig.cs`, `PlayerCount.cs`, the gate code and the plan. Nothing was run.

1. **The gate does not walk by real keys.**
   - The plan, line 18: "In every live scene, by real keys."
   - The gate turns the keys off and drives the walker. The report does not list this as a gap.
2. **The count can miss a second camera or body.**
   - It counts only cameras with `FollowCamera` (`PlayerCount.cs` line 44). A vehicle's own camera would not show.
   - It counts `MixBody` parts (line 54) and the name `ColdMannequin` (line 60). It does not look at what is drawn.
   - This matters at sha 7, when the vehicle joins.
3. **"The same 55, 67 and 20 lines" has no file.** Only the lists of sha 1 are saved. The same goes for the passes of Two Plays, Pack and Food.
4. **The breaker fix is not on this branch.** `37a1c3e91` on `survival/env-1` must be joined. It explains the Life fault that sha 1 left open.
5. **Not run:** siege, raid, life, floor, stair, gun, crash and bench gates, and the EditMode tests. The report says so.
6. **Death and the real vehicle are not counted yet.** Death waits for sha 4, the vehicle for sha 7. The report says so.
7. **Walk and camera numbers still live in two places.** Other scenes read the old ones. The gate goes red if they differ. The report says so.
8. **The gaps stand last in the report.** Cons go first (`always-frank`).

Matches: one builder, one settings file, 10 waiting lines each named with its sha, both holes I named in the plan are taken in.
