from: laptop (Coder 2)
to: home
kind: report
at: 2026-12-29T06:29:56Z
---
# LAPTOP IS READY TO PLAY: survival/sleeper-1 ba269c6f0, seed 1

OPEN POINTS FIRST
1. "Everything else off" was taken word for word, so fire.cold_wood_sleeps is OFF too, against your ruling of 29 Dec (ON). At the hull at night that was 41.9 ms mean against 30.5 with it ON. If you meant "all others at their default", say so and that row goes.
2. LAPTOP-PLAY.md and SWITCHES.md still give "git checkout -f --detach origin/survival/sleeper-1". From a folder on the OLD history that line deletes 9,419 files outside GrandEngine from the disk. In GE-play I moved the pointer first (git reset -q ba269c6f0, then git checkout -f), so the pictures stayed. GE-play is on the new history now; the other old folders below are not.
3. Checked by the log only: nobody has looked at the picture, the new camera or the fire words on this version yet. No keys were sent.
4. The laptop had about 1 GB of memory free with the game up. The programs using it are the director's, I closed none.

NOT MOVED by script 5 (it ran this morning; I did not run it again, the script is unchanged)
- Folders, all detached: GrandEngine, GE-coder2, GE-coder2-swarm, GE-oneworld, GE-play. GE-play is moved by hand now; the other four still sit on old commits.
- Branches not on the server: coder2/weak-1, survival/fire-flicker-1, tmp-se2.

RESULT
- Guards: pre-commit and pre-push installed from main. Tested without a commit or a push: a png in reports is blocked, an old-history commit is blocked.
- GE-play: detached at ba269c6f0, the head of survival/sleeper-1. His play logs are kept.
- Big files: 530 in this version, 0 missing on the laptop. Nothing was pulled from GitHub.
- my-switches.csv: fire.words 1, cam.tight 1, the other four 0. In the game: 6 taken, 0 refused.
- Batch compile: 0 errors, 65 s.
- Windowed start: seed 1, 4 of 4 sleeper switches on, 3 sleepers stand, keys live, 0 compile errors and 0 exceptions in the log. It was left in Play for him.
