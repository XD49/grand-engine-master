# Check: ART-CRASH-FIX, the crash hulls face outward

**PASS WITH NOTES.** The model is right and can go to a Coder. The Coder steps leave out two places to test.

Checked: `42a2c7eac`, the page and sheet, the old and new files with Art's own comparison and with a face test of mine in Blender, and the game code on `survival/one-1`. Not run in Unity.

1. **The snow banks need a walking test, not only a look.**
   - In the crash world, a bank he can stand on gets a collider from this same mesh (`CrashWatchRig.cs` line 299).
   - Only the hulls get a collider that works from both sides. The banks do not.
   - So turning the banks can change how feet, shots and climbing meet them. The steps ask only to look at the banks.
2. **The playground yard uses the same model** (`PlaygroundYard.cs` line 81). The steps name only the crash world. The new file changes both, so the yard's checks must run again too.

Holds up:
- 132 objects before and after, with the same names, places, shapes and materials.
- 19 parts were inside out: 3 hulls and 16 banks. Now none are.
- No part has faces that point both ways.
- The old file is the one the game uses today, so the swap is like for like.
- The hulls do sink 25 cm in the game settings.
- The gaps are stated openly: not seen in Unity, the floor may show, and the builder script still has the fault.

No decision of the director is touched.
