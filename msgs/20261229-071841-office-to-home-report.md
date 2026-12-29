from: office
to: home
kind: report
at: 2026-12-29T07:18:41Z
---
REWORK-1 SIZES, the Coder's estimate from today's real times (writing / Unity):
- Step 1 things: 5 to 6 h / about 1.5 h
- Step 2 recipes: 3 to 4 h / about 1.25 h
- Step 3 stats and modifiers: 3 to 4 h / about 1 h
Together 11 to 14 h of writing and about 4 h of Unity, plus waits for the one Unity slot and any home branch merged in between. It is an estimate, not a promise. No big files needed before 1 January. Coder 6's thing list helps, but step 1 starts without it.

THREE CRASH CHECKS with -cw38, on ba269c6f0: cwNoHull PASS, cwFallSave PASS. cwFirstBlack passes its first three lines, then stops in Camera.Render, because this PC runs Unity without graphics. So its last part is proven only by your run. The old-checks page gets this in the next page push.

FIRE-ROCKS-1: the last red test is mended (88a068d0d). A log starts to roll by itself between 20 and 22.5 degrees; the stop test now runs at 25 and 35. Its own tests run next, then the full gate for the rocks, the table reader and SWITCHES.md together. Not on the trunk yet.

