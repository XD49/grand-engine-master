---
name: lfs-storage-full
description: 29 Dec: GitHub LFS storage hit 100% of 10 GB; measured 13.1 GB of big files, 7.9 GB stills under reports, 4.8 GB raw ArtSource, only 0.2 GB needed by the game; no new LFS files in commits until decided
metadata:
  type: project
---

29 Dec 2026: the director got GitHub's alert, 10.01 of 10 GB Git LFS storage used this cycle for the account (resets 1 Jan 2027); beyond it he is billed unless a $0 budget blocks LFS. He asked about Google Drive for big files and how much a clean-up gives back.

Lead's measurement (all history, unique objects): 13.12 GB in 23,458 files. reports (stills, proofs) 7.90 GB; ArtSource (raw art) 4.82 GB; GrandEngine (what the game needs) 0.21 GB, of which the play build uses 0.18 GB; boards 0.2 GB. By type: png 11.0 GB. So about 98% of the store is not needed to run the game.

Standing order since then: no new LFS file (png, jpg, fbx, blend, wav...) in commits; stills stay on disk, paths are sent. Coders 3, 4, 5, 6, the office and the laptop were told.

**Why:** every proof still was committed and all png go through LFS.

**How to apply:** game files stay in LFS (his one-line fetch depends on it); stills, proofs and raw art belong outside git (Google Drive was his idea). Not verified: GitHub may keep counting old objects after they leave the branches; getting space back may need the repository recreated. Budget and clean-up are his decisions, not made yet. Related: [[no-videos-in-commits]], [[laptop-travels-play-only]].

**30 Dec DECIDED (director):** "I think i want to wait for github reset". No LFS budget is set; no new picture, model or sound in any push until 1 Jan 2027, then he reruns the step 4 upload. Held until then: Coder 6's lamp sign picture (local commit 4f2574020), the office's 22 missing Hauler files.

**30 Dec, LEAD ERROR, corrected by the director ("didnt we delete the big respotory already?"):** YES. On 29 Dec the clean-up was DONE: history rewritten, new repository XD49/grand-engine-master holds only what the game needs (about 0.36 GB of big files), the old XD49/grand-engine was deleted by him, backup at C:/GE-backup-20261229. After a compaction I told him we still store 13 GB, that waiting for 1 Jan would not help, and that a history rewrite + new repository was still to do: all wrong. TRUE STATE: the quota is full only because December's count already includes the old repository's hours (GitHub: storage accrues hourly, the accrued total resets to zero on the 1st; stored files keep counting from zero). From 1 Jan only ~0.36 GB counts, far under the free 10 GB, so no payment is needed after the reset. Paying now (budget with a cap) only buys the two days until 1 Jan. Step 4 (4-push-big-files.sh from C:/GE-clean) still has to be rerun once pushes are allowed. Always read this file and git-only-what-the-game-needs before speaking about storage.
