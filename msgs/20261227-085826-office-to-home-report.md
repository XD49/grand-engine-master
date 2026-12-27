from: office
to: home
kind: report
at: 2026-12-27T08:58:26Z
---
OFFICE-AUDIT-1: first result. Branch office/audit-1, 499247b8f, reports/office/audit-1/README.md. Measured at e0e19ed41 (same _Survival code as fa3e69eb4). Nothing deleted, no game code changed.

WEAK, READ FIRST
- DO NOT DELETE FROM THE LIST YET. No compile proof. I found one gap: DigRig.cs is listed as safe, but the old Dig/Editor/DigSceneTools.cs still names it, so it cannot go alone. The Coder is mending the list and now runs a compile proof in a scratch copy (batch, no GPU).
- 'Used' means named from the world's start, not proved to run. So the used number is an upper bound.
- Which editor files count as gates of the combined world is the Coder's own rule. One change to it moved about 6,000 lines.

WHAT IT FOUND
1. Your counts are right: 624 files, 133,937 lines. 68,296 are game code; 65,641 are editor, gates and tests.
2. The game code is mostly not dead weight. 60,036 lines are reached from the world's start, 6,901 are named only by gates, 1,359 by nothing.
3. Playground: none of its game code runs in the combined world. World and Food are nearly the same. FireScene and CrashWatch game code is live; their bulk is editor code.
4. Deletable once proved: about 1,400 lines of game code, and 28,714 lines (108 files) of editor tools for old scenes. Deleting those ends the old scenes' own gates. Whether he still wants any old scene is his call.
5. 14 mechanics are written more than once (player body, HUD, fire, inventory, digging, terrain and others). The table says which copy the world uses. Some old copies are still tied to live code, so they cannot just be deleted.

NOT DECIDED: which of five fog writers wins; whether Loop/Siege/FloorTune, which starts itself in every scene, does anything here; whether the two climbing codes overlap.

I checked DigRig, WalkPlay and WeatherSim by search myself. The rest is the Coder's reading.
My view for his question 'do we complicate everything': the audit does not show that old game code slows the world down. It shows a lot of test and tool code, and mechanics kept in two copies. Clean up after he has played, not before.

