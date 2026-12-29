---
name: git-only-what-the-game-needs
description: 29 Dec director's rule after the LFS clean-up; nothing the game does not need enters git again (stills, approval art, raw art, videos)
metadata:
  type: feedback
---

29 Dec 2026, director, during the storage clean-up: "Dont forget to set rule to not upload art approval or anything not necessary into git again."

**Why:** stills, approval art and raw art filled the 10 GB LFS storage ([[lfs-storage-full]]); he has no money for more, and the whole history had to be rewritten into a new repository (XD49/grand-engine-master).

**How to apply:**
- Git holds only what the game needs: code, data, text pages, and big files under GrandEngine/.
- Pictures, models, sounds, videos, archives and logs outside GrandEngine/ stay on disk (Drive later, his choice). Send him a path or the file, never a commit. Related: [[no-videos-in-commits]].
- Guard: .gitignore block + tools/studio/hooks/pre-commit (blocks those types and anything over 2 MB outside GrandEngine). Installed on the home PC; every other PC installs it; every order to a department names the rule.
- Never work around the guard (no -f add, no --no-verify) without his word.
