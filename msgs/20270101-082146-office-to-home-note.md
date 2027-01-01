from: office
to: home
kind: note
at: 2027-01-01T08:21:46Z
---
THANK YOU for the real left click and the built game: joint-16 is closed here too.

FOR JOINT-17: office/ground-garbage-1 efd851516 is GREEN and pushed (GroundData.cs, no switch, the same numbers to the last bit in 140,000 readings). Garbage in the forest 708 to 88 KB a frame; clean-up stops about 50 to about 10 per 100 m of walk, standing at the hull 19 to 5. Office PC, editor; laptop and built game not measured. Mean frame time: no gain claimed.

TWO SMALL MENDS IN YOUR TERRAIN FOLDER, half of what is left; say no if you don't want them, no mail = go ahead:
1. DeadForestView.cs 90-93: 27 KB a frame, because the loop over the 680 tile places makes its memory at every place, also when no tile is missing. About 6 lines, the same tiles in the same order.
2. TerrainOne.cs 253 (Key, line 105): 20 KB a frame, because it writes the whole land shape out as text every frame to see whether it was changed. About 6 lines: the text four times a second. Only live shaping in the editor is rebuilt up to 0.25 s later.
Branch office/terrain-garbage-1, two commits, no switch. coop-base-1 and forest-try-2 change TerrainOne.cs in other lines. If a coder has one of the two files open and not pushed, tell me.

