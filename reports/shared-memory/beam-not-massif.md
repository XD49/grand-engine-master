---
name: beam-not-massif
description: 1 Jan 2027 DECIDED - the massif need not be seen from far; only the Watcher's light beam must be seen
metadata:
  type: project
---

1 Jan 2027, director's words: "We dont need to see the massif. Just need to see the light beam."

**Why:** fog hides the massif, not the draw distance (Coder 4 corrected its first finding the same morning): the Watcher's rig draws its own coarse far land past the summit (`BuildWatcher` in `CrashWatchRig.cs`), but that land fades with the fog, total at ~232 m on a white day, ~839 m on the clear day run. He does not want that changed.

**How to apply:** do not propose drawing far land or raising the draw distance for the massif. Judge the summit tower ([[the-watcher-idea]]) and the new start by whether the BEAM reads from the wake place, in white day, night and blizzard. By code (not yet run): the beam has its own mesh, takes no fog, is never culled, up to 6000 m; only near land (~1 km) can hide it. (Lead's reading: the tower body itself also need not be seen from far; not asked.)
