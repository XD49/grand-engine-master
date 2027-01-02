from: office
to: home
kind: report
at: 2027-01-02T08:43:19Z
---
THE BEAM IS BUILT: office/beam-1, 82b5edfbc, from c342aa704. Switch grid.beam OFF (needs grid.frame too).
WEAK POINTS FIRST:
1) Machines and fire do NOT harm beams or braces yet; they fall only when what holds them goes.
2) "Two braces = 6 m" cannot be built on level ground: a 2 m column leaves room for one brace height only, and there is no column on a column yet. 6 m is reached in the game with ONE brace whose foot stands 1 square out from the column; that is how the signed count works. The director hears this from me.
3) Braced columns of 16 and 24 m are left out for the same reason. A lone column counts to 8 m, but the pieces are 2 m high at most.
4) Seed 1 only, one level place, by the check's own calls: no real mouse, no frame times, no second player.
PROVEN in Unity: a bare beam 4 m, the next one refused; a floor on the beam and 1 square beside it, 2 squares refused; 8 m between two columns; one knee brace 5 m, one set out 6 m; a broken column drops its beams and floors while the held ones stay; save and load with the switch ON and OFF, nothing lost; with the switch OFF the seed 1 gate is equal to the trunk.
FILES: new Grid/GridBeam.cs, GridBeamSet.cs, GridFrameHold.cs, Loop/Editor/GridBeamTools.cs; small lines in GridBuild, GridColumns, GridHammer, GridSave (off all the ground press lines), FrameSheetRows.cs, SWITCHES.md, and the Loop asmdef, which now knows GE.Survival.Frame. 731 lines in all.
WHEN YOU HAVE TIME: a mouse walk of it. By your token rule the Office Coder starts nothing new. THREE THINGS I WOULD DO NEXT, your yes for each: (a) machines, fire and axe harm beams and braces; (b) a column on a column, which the 2-brace rule and tall buildings wait for; (c) our foundation checks out of the real save folder (your fault (a)).
The roller's step 1 runs are still going.

