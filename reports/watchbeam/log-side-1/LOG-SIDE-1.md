# LOG-SIDE-1: a log keeps the side it lies on (Coder 2, 27 December)

**Not proved yet:**
- **Nothing has run in Unity.** The mend and all its tests are compiled only. The laptop is the director's now.
- **The log on two logs has no number yet,** before or after. The test is written; "about 4 cm" is still only arithmetic.
- Only the save's reader and writer have run, outside Unity, on one made page. No real old save file has been loaded.
- The branch stands on survival/fire-words-1, because the log mend it builds on is there. It cannot be merged without that one.

**The fault** (found by reading, FIRE-WORDS-1): a log's body made new, after a load or when land comes back into the window, began on a level side. On a slope or on other logs it had lain on another one, so it tipped at its next wake.

**The mend (c5e4a7123):** the piece keeps the side as one number (`Side`, degrees, -1 = not known). The body writes it as it moves and begins on it when made new. Wood with no side known begins as before.

**The save: the format number is NOT changed.** The reader leaves out all wood of another number. So the sides stand at the very end, behind everything the old reader reads:

| save | read by | pieces | old numbers the same | side |
|---|---|---|---|---|
| old | this build | 4 of 4 | yes | not known, begins as now |
| new | an older build | 4 of 4 | yes | not read |
| new | this build | 4 of 4 | yes | kept |

(`facts/trip.txt`. The middle row matters because older builds may be opened on the same saves.)

**The tests** (`LogSideTests.cs`): the three rows above; wood with no side begins on a level flat; a log in the groove between two logs, the right one 20, 14 or 10 cm thick, three directions, bodies made new five times. Beside it the same log only woken, so what it moves anyway is known.

**Owed when the laptop is free, in this order:**
1. ca7f01f54 (the tests, no mend): the log on two logs BEFORE.
2. c5e4a7123: the same AFTER, with the 8 slope tests of WoodRollTests, which were red.
3. All tests on the tip, and a true save and load in the game.

The 33.75 degree fire stays red and known; not looked at (the Lead).
