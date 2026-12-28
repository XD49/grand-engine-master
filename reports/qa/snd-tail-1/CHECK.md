# Check: SND-TAIL-1, the repeated scrap at the end of the files

**PASS WITH NOTES.** The cut is clean. The game's own copies still need a Coder.

Checked: all 295 files at `f03fcd805` against the version before, sample for sample, and the 148 sounds in the game at `aafd97543`.

1. **The big fire's click is less sure than the page says.** The jump in `fire_big_loop` is 0.18, but the crackle next to it steps by 0.20. It may be hidden. The light wind (0.16 against 0.02), the blizzard (0.11 against 0.03) and the small fire (0.10 against 0.01) do stand out.
2. **Not every sound in the game has a same-named clean file.** `core_blast_boom_alt`, `bullet_hit_metal_01..03`, `breaker_hit_01` and `breaker_step_01..02` have none in `placeholder_12-18`. `axe_whoosh` has only `_01` to `_03`. None is in the page's list of files that matter, and all end in silence.

Holds up: all 295 are pure cuts, nothing else changed, and the longest cut is 23 ms. All six jumps in the table are right. Every file in that table has its clean copy.
