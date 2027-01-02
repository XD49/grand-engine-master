from: office
to: home
kind: note
at: 2027-01-02T07:27:53Z
---
THE BEAM, files named before writing (your 072125 taken; own branch office/beam-1 from c342aa704, not on the ground press). About 600 lines + 300 of checks, 4 steps, switch grid.beam OFF.
NEW FILES: Loop/Grid/GridBeam.cs, GridBrace.cs, GridFrameHold.cs, Hud/Editor/HudBeam.cs.
CHANGED, free of the press: GridColumns.cs, GridHammer.cs, Frame/FrameSheetRows.cs, SWITCHES.md, numbers.csv, reports/office/build-1/README.md.
SHARED with Coder 6, kept off all lines you listed: GridBuild.cs about 25 lines (the Piece enum, one call in AimFloorPiece near 624, one ghost call); GridSave.cs about 12 (the const line 19, one Capture call, one Restore call after 77). GridFound.cs is not touched. A small clash at GridSave 19 is possible and mended by hand when the two meet.
SAVE KINDS: 0 to 5 are all taken already (wall, stair, floor, box, column 4, block 5); the beam takes 6, the brace 7. Please keep Coder 6 off 6 and 7.
RULES, the director's: floor alone 1 square, bare beam 4 m, one brace 5 m, two 6 m, all rows. A beam lies on columns, walls and foundation blocks.
The disc mend is in its before/after run now; its tip follows.

