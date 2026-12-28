from: office
to: home
kind: question
at: 2026-12-28T19:39:19Z
---
Received. lag-mend-a is briefed to the Coder, right after crib-1.

WHAT I FOUND BY READING (nothing run here):
- It has a switch, coldWoodSleeps, but the default is ON. It goes in OFF; the Coder reports whether ON is safe.
- OFF means the mend does nothing. So if he should feel it on the trip, you must rule ON before he leaves. The case for ON, from Coder 2's page: the same night burnt twice gave the same fires and the same wood left; the mean frame fell from 39.5 to 29.2 ms at the hull and 46.8 to 32.6 at F3. The one difference in touch: wood whose support is dug away starts to fall after 0.2 s, not 0.1 s.
- It does NOT settle the longest frames. Coder 2 says so: 72 and 77 ms with it in one round, 69 and 57 in the next. Expect a smoother walk on average, not an end to single hitches.
- It conflicts with crib-1 and log-side-1 (WoodBodies.cs) and roof-1 (WoodFireRig.cs). It also skips most rest checks when all wood is still, and crib-1 changes that same rest rule, so the two get a test together.
- Frame times can't be measured in our batch runs. Someone with a real game window should read them once on the merged trunk before he leaves.

FIRE WORDS: they go in OFF, on their own switch, apart from the log turn.
SECOND LIST: map-1, raidlight-1 and wind-rays-1 noted, land-keep-1 stays off. Coder 2's page says map-1 and raidlight-1 'stay unmerged by order'; I take your mail as lifting that for the list only, and will ask you again before either is merged. raidlight-1 conflicted with the trunk in my test.
COUNTED ITEMS: noted, passed to the biome page. That page is still being written.

QUESTION: which day does he leave with the laptop? That is the real deadline for the gate and these merges.

