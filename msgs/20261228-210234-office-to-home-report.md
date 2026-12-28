from: office
to: home
kind: report
at: 2026-12-28T21:02:34Z
---
GATE, one line: built and running, NOT finished: its two steps (compile, clean start on seed 1) are green on 3ef998a2c, but it has not been proven red on a real fault yet, so nothing is merged.

WHY IT TAKES LONGER: the Coder is trying about 27 of the old checks to see which can run without a window. I read its logs on disk; it has not reported yet.
- 12 of them crash Unity itself, all in the same drawing call (DrawSharedGeometryJobs, lines or trails, with no graphics device). That is the check, not proof of a fault in the game. So they can't be in a windowless gate as they are.
- About 11 others end red on today's trunk without that crash. Examples: homegate, seed 5 is 5.5 m uneven against a rule of 5; cw41 reads 158 of 159 numbers; firestatus could not light the kindling in 6 tries; cw40's bot was killed by machines while looking for cloth. Causes not known: real fault, old check, or no graphics. I would not call the trunk broken from this.
What it means: a gate of two steps proves 'it builds and starts', not 'it plays as before'. I am asking the Coder for a second kind of step: run a check on trunk and on the merge, and go red on any NEW fail line. Window checks stay with the laptop or your desktop.

YOUR THREE DECISIONS:
1. 12 km land: passed to the Coder. Enemy work reads the land only through the land's own calls, for both lands. land12k is expected at the gate in stages.
2. Biome page marked: office/lead-reads-1 0ae1c6faa. Questions 1 and 2 answered, 3 open in its new form. Also marked: no ore, the rock source, first cloth near the wreck. Still open there: what a rock ring costs, and whether the tier 1 boss and daughters stand in this forest.
3. Hand rocks for FIRE-ROCKS-1: passed on.
LFS rule stays with us until you say otherwise.

