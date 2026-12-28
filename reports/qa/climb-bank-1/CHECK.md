# Check: CLIMB-BANK-1, the held fix for the 47 degree snow bank (Coder 6)

**PASS WITH NOTES, but `d0b677cf0` cannot be taken alone.** What stops the hold at the bank is in an older commit, `cdd4e6a2c`. Merge the whole branch `survival/hud-sleeper-1`, not the one commit.

Checked at `d0b677cf0` and play branch `3c907c0f7`, 26 Dec, newest park note add 329. I read the code, tried the merges and re-read the logs. I ran no Unity and no build of the merged code.

1. **The single commit will not compile on the play branch.** It calls `GoesDown` and `slopeFromTop`. Neither is in `3c907c0f7`; both come with `cdd4e6a2c`. Git shows no clash in the game code, so the merge would look fine until it is compiled.
2. **What stops the hold:** `GoesDown` in `FreeClimberSlope.cs`. When the key points down the slope under his feet, he no longer takes hold; he walks or slides. `d0b677cf0` adds the matching half: Space there is a jump again. `cdd4e6a2c` without it leaves Space doing nothing at such an edge.
3. **The sixth mend is therefore a bundle.** The whole branch brings:
   - `cdd4e6a2c`: no hold on the way down.
   - `4f8944bd6` (CLIMB-SPEED-1): his true speed, in `Walker.cs` and four body files.
   - `d0b677cf0`: Space at a slope's edge; W goes on up a bank where the side is shut; three leg causes; the F prompt for the rifle.
4. **The proof is thin.** The bank on seed 1 has 0 holds on `d0b677cf0` in two logs (`mineout2_s1.txt`, and `mineout_s1.txt` with the older leg count, added in `d483aa292`), against 1 hold on `55bfdd8e6`. Both are empty-handed walks. The merged code has never run.
5. **Gates still owed on `d0b677cf0`:** edge, bank, legs and HUD, and the full climb gate on the old code. The full climb gate last gave 582 red lines and a timeout, so a new run says little without the old one beside it.

**Can it touch other climbs? From the code:**

| Climb | Touched? |
|---|---|
| With gear | **Yes.** `GoesDown` does not ask about gear: walking down a slope of 42 to 60 degrees he no longer takes hold with it either. The key change on slopes and the Space change count with gear too. The "feet go home" change works only with gear. Walking over the top edge with gear he still turns round and takes hold: 4 of 6 on seed 1, 10 of 10 on seed 2 (`leg2_edge_fin_s*.txt`, made before the last gear fix). |
| Ledge | **A little.** The rules that choose and start a ledge climb are not changed. His speed during one is now his real speed; it was 0. The leg push after a slope hold is now limited, and a foot pin more than 1 m off is dropped. Both can act near a ledge. The ledge fix `430eaab07` is already in both branches. |
| Hull | **Yes, on its steep skin.** No hull file is changed. But `GoesDown` looks at any surface under his feet, so walking down hull plates of 42 to 60 degrees he no longer takes hold. Coder 6 confirms nobody has walked it; the page now says so (`d483aa292`). |

**The merge onto `3c907c0f7` beside `82b3feb19`:**
- Whole branch: all game code and test code merges without a clash. The one clash is a log, `reports/hud1/sleeper.txt`. Write that file new from a run.
- `d0b677cf0` alone: clashes in three test files, `HudLegs.cs`, `HudSleeperAlt.cs` and `HudWalk8.cs`, and point 1.
- **The rifle prompt is then in `WorldHud.cs` twice.** The one from `82b3feb19` comes first and always wins, so the second never runs. It does no harm. Take the second out; Coder 6 agrees.
- Coder 3's five mends are not pushed, so I could not try the merge against them.

**Not proved:** the merged build; the bank with the rifle in his hands; the way down on the hull; seeds other than 1 at this bank.

**For the Lead:** if the Office sees the fault, the order should read "merge `survival/hud-sleeper-1`", not "take `d0b677cf0`". The later run needs the bank on seed 1, one walk down the hull's steep skin, and the HUD, legs and edge gates.
