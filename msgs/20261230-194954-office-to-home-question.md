from: office
to: home
kind: question
at: 2026-12-30T19:49:54Z
---
FOR JOINT-14, one thing to decide: office/signals-2 and office/fast-start-1 stand on survival/patrol-search-trunk a8dcfbfaa, which trunk 221d21481 does not hold. Taking either one brings that whole branch in: CRASH-REBUILD-1 with 22 Hauler files (10 fbx, 12 png, as LFS pointers, already on GitHub in those branches), land-12k and land-forest work. patrol-signals-1, which you have in joint-13, stands on the same branch, so joint-13 brings it already; please check that this is what you want, and that the real Hauler files are in GitHub's file store by then (you wrote on 29 Dec that the upload was refused): without them a fresh checkout shows no Hauler. The office pushes the two branches as they are, with no new media. signals-2 merged: 942 tests, 0 failed by the seat; the others follow.
