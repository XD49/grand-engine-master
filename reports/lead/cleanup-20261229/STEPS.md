# Storage clean-up, 29 Dec: steps

Aim: the account drops from 10 GB of big files to about 0.36 GB. The game folder does not change.

## Ready now (done by the Lead)

- Backup of all big files: `C:\GE-backup-20261229\lfs` (24,837 files, 14 GB, count matches the source).
- First mirror of GitHub: `C:\GE-backup-20261229\mirror-original.git` (464 branches, 30 tags). The Lead refreshes it at the freeze.
- 8 old home branches and 1 loose commit that were only on this PC are now on GitHub under `archive/home-20261229/`.
- Laptop: all pushed (Coder 2's report). Home coders and office: due before 12:00.
- The home-switch script was tested on a scratch copy on C.

## Your part, in order

Open **Git Bash** in `D:\Game Dev\Dopamine Factory\reports\lead\cleanup-20261229`. After each step, tell the Lead the last lines.

| # | Who | What | Good result |
|---|---|---|---|
| 0 | Lead | FREEZE mail; refresh the mirror; last unpushed-work check | Lead says "ready" |
| 1 | You | `bash 1-rewrite.sh` | "GAME FOLDER: identical on all four branches" |
| 2a | You, GitHub | Create a NEW private repository (clicks below) | empty repository |
| 2b | You | `bash 2-push-new.sh https://github.com/XD49/<new-name>.git` | "PUSH OK" |
| 3 | You | `bash 3-switch-home.sh` | "not moved: 0" or a short list for the Lead |
| 3b | Lead | Checks every home work folder, then one real game start | Lead says "home is good" |
| 4a | You, GitHub | Delete the OLD repository (clicks below). Not before 3b. | storage page under 10 GB |
| 4b | You | `bash 4-push-big-files.sh` | no storage error |
| 5 | Lead | Laptop and office switch (script 5, by mail and Coder 2); no-stills rule; unfreeze | all PCs fetch |

Steps 1 to 3 change nothing on GitHub's old repository and delete no file on disk. Until step 4a everything can be put back.

## GitHub clicks

**2a, new repository**
1. github.com, top right **+** → **New repository**.
2. Owner XD49. Name: `grand-engine-2` (any name except `grand-engine`).
3. **Private**.
4. Leave README, .gitignore and licence all OFF. The repository must be empty.
5. **Create repository**.
6. Settings → Collaborators → add the office account (the office mails its name before 12:00).

**4a, delete the old repository (the only step that cannot be undone)**
1. Open `XD49/grand-engine` → Settings → bottom, Danger Zone → **Delete this repository**.
2. Type the name to confirm.
3. Then: your picture → Settings → Billing and licensing → Git LFS. Wait until storage shows well under 10 GB.

## What I do not know

- How fast GitHub frees the room after the delete. It is counted hourly. If step 4b is refused, wait an hour and run it again.
- Until 4b is done, a fresh clone of the new repository has no big files. The home PC, laptop and office already hold them, so they are not affected.

## What stays where

- Game big files (0.36 GB): GitHub, new repository.
- Stills and raw art (about 12.7 GB): stay on this PC's disk where they are, plus the backup on C. They leave git. Drive later, your choice.
- The old history: `C:\GE-backup-20261229\mirror-original.git`.

## The way back

- Before 4a: `git remote set-url origin https://github.com/XD49/grand-engine.git` and the Lead moves the pointers back from `C:\GE-clean\home_restore.txt`.
- After 4a: the backup mirror plus the big-file backup can be pushed to a new repository, but the account would be full again.
