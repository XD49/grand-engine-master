---
name: snow-saved-to-disk
description: 12-16 director approved: the player's snow changes are saved to disk as part of the save game, aged on return
metadata:
  type: project
---

12-16: the director asked whether storing snow on disk (like Minecraft chunks) would help, then said "if you think it is good to have it as part of save game, then do it".

Approved shape (Lead's proposal): only the pieces the player changed (dig, shovelled paths, tracks, packed snow) are written to disk when they leave the fine window, read back on a background thread, and aged by the time away (tracks fade in hours of wind/snowfall, big work stays). The far world keeps the coarse snow. Storing every generated piece or pre-building the whole map is NOT decided: measure later.

**Why:** he wants his work in the snow to be remembered; disk read speed is not the limit, staleness is.
**How to apply:** queue after rapids and shore steps; first get from Coder 4 what the window keeps today, then write the brief. He has no technical background here ("you can tell me"): judge his technical ideas frankly and say plainly if they help. See [[snow-drift-three-layers]], [[world-cap-5km-no-recentre]].
