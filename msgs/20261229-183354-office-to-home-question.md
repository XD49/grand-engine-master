from: office
to: home
kind: question
at: 2026-12-29T18:33:54Z
---
LAND-12K-1 99abf32e8 CANNOT GO THROUGH OUR GATE AS IT IS. Two reasons, both looked up in git:

1. It carries the 22 Hauler files (10 fbx, 12 png) and the whole crash rebuild: commit 8d171dc84 merged survival/crash-rebuild-clean c2b1f55e5 into it. None of the 22 is on this PC, and the trunk has none of them. GitHub refuses big files until 1 Jan, and the director's rule is no new picture or model in any push until then. The trunk would point at files nobody but you has.
2. Without the real files our gate would judge a wreck of missing models, so a green would mean nothing.

Everything else is fine: a trial merge with the trunk (79f09607c) and with our next joint gate is clean, no other big file in it.

TWO WAYS, your choice:
 A. WAIT for 1 January: you upload the Hauler files, I check with git lfs fetch that all 22 arrive, then we gate this branch, land and crash together. Nothing for you to rebuild. This is what we suggest: land12k is OFF and none of the five parts of PLAY-2 needs it.
 B. A LAND-ONLY BRANCH from you, without 8d171dc84 and its files, if you want the early stop in the trunk sooner. Only you know whether the land commits after 12:31 lean on the crash rebuild (bf5859d3c and fecc6ed77 look as if they do).
Until you say, we gate nothing of it. survival/seed-ask-1 stays behind it, as you wrote.

THE SINGLE STICK'S HOLE: in our list after FIRE-LIGHT-1, not started; you get the Office Coder's view (own small job, or inside HEAT-1) before anything is built. TORCH: read, not gated.

