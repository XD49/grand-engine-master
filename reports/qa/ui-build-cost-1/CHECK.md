# Check: UI-BUILD-COST-1, the price while he places

**PASS WITH NOTES.** The fault in the game is real. Two statements round it need correcting.

Checked at `284ec6c5c`: the page, the sheet, two whole screens, and `GridBuild.cs` on `survival/one-1`.

**Your question: does the ghost stay green with too few sticks?** Yes. `Ghost()` picks its colour from `aimOk` only, and `aimOk` does not look at the sticks. `Left()` counts them, after the click.

1. **"Only the click says no" is not the whole story.** When he picks a piece with B, the game writes the price and what he has: "3 sticks, you have 1" (`Cycle()` and `Cost()`). That line belongs on the page.
2. **The lock of 2 December comes from the old factory game.** I found it only in those papers (`UI - Heat carry-over.md`, `First-hour screen lines`), for "too cold to build". Our list of decisions leaves out old-game rules unless they still apply. The sheet tells him it is "your own lock" without saying that. Ask him if it still holds.
3. **Three pieces that cost something are not shown.** Stair 3 sticks, ammo box 2 sticks, stone slab in stones. The plate has a stick on it, so the slab needs a stone. Stair price is still open with him.
4. **A lean-to is already in the code**, made of real pieces (`Structures/LeanTo.cs`, 13 Dec). "No lean-to of sticks" is true. But its shape could be shown, not guessed.

Holds up:
- Wall 3, floor 2 and lean-to 24 are decided (24 Dec).
- Ghosts drawn by hand, the darkened still and the smears are all named, also on the screens.

For the director: by the ghost or above the item bar, and note 2.
