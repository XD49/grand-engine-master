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

**30 Dec, deep research done** (report: reports/GitHub LFS quota after deletion.md, notes in research_notes/ same name). GitHub docs: storage accrues hourly, "not recalculated" after a mid-month delete, resets 00:00 UTC on the 1st = 07:00 Thailand 1 Jan 2027. $0 budget blocks LFS for the rest of the month; raising it resumes (community: works at once for some, 12+ h or never for others; fix = delete all LFS budgets, create one). Prices 0.07 USD/GiB storage, 0.0875/GiB bandwidth; our overage ~0.002 USD. OPEN RISK, undocumented: a deleted repository may still be metered in its 90-day restore window (one such report for Actions storage, none for LFS). CHECK 1-2 Jan on Billing > Usage: January total near zero, only grand-engine-master in the daily lines, test LFS push works. If the deleted repo still shows: Support ticket "Billing and payments" (slow on Free) + move LFS out via .lfsconfig (Cloudflare R2 + proxy, or synced folder + lfs-dal). Lead's recommendation given: wait, pay nothing.

**30 Dec ~17:30: director set a Git LFS budget ("I did it").** Test push OK; Lead uploaded the 30 Hauler big files of crash-rebuild-clean a6b6ac4c7 (52 MB, git lfs push --object-id). The whole-game upload (git lfs push --all origin, = step 4) was BLOCKED for the Lead by auto mode (sensitive information leakage): asked the director to approve or run 4-push-big-files.sh himself on the home PC. Office told by mail 0c8664c2d (mail78, next = 79). No-new-media rule NOT lifted yet.

**30 Dec ~15:10 PC clock: WHOLE-GAME UPLOAD DONE.** The director ran step 4 in his terminal on the home PC: "Uploading LFS objects: 100% (1239/1239), 375 MB, done. DONE." (the script counted 1240 to send; the one off is not explained, likely a count line). Not yet verified from a second PC: the office is asked to run `git lfs fetch origin survival/trunk-next` (mail83 7f90c72ef). RULE LIFTED BY THE LEAD, game files only: a push may carry a new picture/model/sound only if the running game loads it (GrandEngine/Assets), lowest size; proof stills, sheets, videos, raw art stay out of git for good; guard stays on; ask the Lead above 50 MB per push. Told: office (mail83), Coder 4, Coder 6, laptop Coder 2 (delivery not confirmed). Still to do 1–2 Jan: check Billing > Usage with him.
