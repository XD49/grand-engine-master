---
name: no-videos-in-commits
description: Coders keep video files (mp4 clips) out of git commits; send the path instead
metadata:
  node_type: memory
  type: feedback
  originSessionId: 8304b5d5-1c47-464d-95d7-036072211dda
  modified: 2026-12-11T04:04:24.912Z
---

Do not commit videos (e.g. the 30 s FLAME clip, 15 MB mp4) to the repo; leave them untracked in reports/playtest and give the Lead the path.

**Why:** 2026-12-11 the Lead noted the FLAME LOOK clip went into git as a plain 15 MB blob (not LFS) on survival/flame (merged as ee277c3a).
**How to apply:** when staging reports/playtest folders, stage stills and sheets only; check `git status` for *.mp4 before committing. Related: [[coder-split-and-merge-check]].
