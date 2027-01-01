# Joint-17 trial merge: the clashes and how each was settled (office, 1 Jan)

Trial branch `office/joint-17-try` from `276ea3144`, plain merges in the Lead's order. 15 branches, 13 clean, all assemblies compiled after each (105/105). For tomorrow's real merge, repeat exactly this:

1. **numbers.csv** (at `survival/joint-17-coder5` f5b65d7e0, and again at `survival/searcher-17` 4e481ca13): both sides only added new rows at the same place. **Keep both sides' rows**, all of them (the Lead's rule). No key is doubled; check with a count of keys after.
2. **Hud/Editor/HudPutDown.cs** (at `office/putdown-check-17` 8006899b3; same claim as `office/j17-check-mends`): **take the j17-check-mends side** (place AND turn both measured at Q, one moment for both, `gYaw = gYawQ`, limits 1 cm / 0.5 deg unchanged). From putdown-check-17 take **only its message text** ("where the ghost showed at Q"). That branch holds nothing else, so it leaves the list after this merge.
3. **CrashWatch/Editor/CrashWatchPatrol.cs about line 674** (only when the patrol branches come on top): for the real merge `patrol-map-1` and `patrol-player-3` come as **one branch, `office/patrol-both-1`, from the Enemy Coder**, who writes the union there (`MapAnew` kept - it comes from patrol-map-1 - and `siteWhere = null` added) and the same change at `CrashWatchPatrolPlayer.cs:116`, which git does not flag. **Do not resolve this by hand**; the office's scratch union is dropped. If only one of the two is green, merge that one's own branch.

Also, when fire-words comes on top: merge **`office/fire-words-run`** (not fire-words-1). Against fire-words-1 it holds only files equal to j17-check-mends' (already in joint-17), the FIRE-STATUS check file `Loop/Editor/FireStatusGate.cs`, and one read-only line in `FireScene/WoodFireLast.cs` (`LastPendingWhy`, for the check). With fire-words-1 itself, FireStatusGate clashes; settle it with fire-words-run's file.

Left out of the trial (until green): fire-words, patrol-map-1, patrol-player-3, playground-check-17. On top, in a scratch copy: playground-check-17 and old-save-1 merge clean; fire-words-run merges clean.
