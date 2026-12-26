# Check: CORPSE-COUNT-1, how many dead machines can lie (raider coder)

**PASS WITH NOTES.** The table, the trap counts and the loot counts match the logs. The headline counts are the best of four noisy runs, and the page should say how few runs reach them.

Checked at `34045ea63`, 27 December, park read to add 476. I rebuilt the batch and live rows from the four count files, read the four fact logs and the three test scripts, and opened the three pictures.

1. **Each headline count is reached in only one run of the four.** (page lines 8 and 19) At 1,600 swarm machines in batches, spread, the four runs added 3.0, 10.7, 13.3 and 3.7 ms. In heaps they added 2.8, 38.3, 12.9 and 3.8 ms. "1,600 or more" needs 3.5 ms or less. About 700 chargers also fit in one run only, spread or heaped. Taking the lowest run is explained, but these ranges are not shown. A run on a quiet PC would settle it.
2. **The bug is named too small.** (line 11) The page says 1 of 30 heaps. With gear he was trapped in heaps 1 and 4, not in heap 14. So 3 of the same 30 heaps trapped the real player in one of the two states. The page gives both counts but not that the heaps differ.
3. **"That removes the trap" is not run with the real player.** (line 98) Only the plain body was run with colliders off. Line 76 says so, but the recommendation does not repeat it.
4. **Looting was tested from the top of the heap down only.** (line 84, `CorpseCountLoot.cs`) The test sorts the bodies by height and takes the highest first. It also aims exactly at each body's middle, from up to 12 sides. Picking one from under others was not tried, and the page does not say so.
5. **The 8 to 13 ms for the crash world has no source.** (line 15) No file or commit is named. The page also does not say if a raid was running, and a raid is when most bodies fall.
6. **The page never says how many bodies one raid leaves.** The counts cannot yet be called enough or too few.
7. **The trap picture shows heap 0, not heap 14.** (line 107) He got out of heap 0. The caption should say so.

**Holds up**

- The batch and live rows match the files, within 0.1 ms.
- Trapped: plain body 6 of 30, real player 1 of 30 with bare hands and 2 of 30 with gear. The checksum lines say the heaps are equal.
- Heap 14 is one of the plain body's six, so "5 of the 6" is right.
- The player's body and move code is the same as in the play build `395e1f927`.
- Crossing: 16 of 16 swarm, 9 of 16 charger.
- Living chargers: stunned in 6 of 6 with colliders on, reached him in 6 of 6 with them off.
- Looted singly: 25 and 5. Left lying and drawn: 1,575 and 1,595.
- Bodies on others: 489 (31 %) and 262 (16 %).
- Memory, the 418 ms step and run 1's pile times match.
- The play build's 8 s, 384 bodies and 12 s are in the code.
- "Bodies stay" is the director's decision of 26 December (`story-holy-foundry.md`, "bodies stay after a fight and are collected for recasting").

**Not checked:** I ran no Unity. The rows for own objects and merged piles were not rebuilt in full. Final models, a finished build and the crash world are untested, as the page says.

**For the Lead**

- Nothing here is merged, and the page does not ask for it.
- Walking through a dead charger, and being slowed in it, is the director's choice.
