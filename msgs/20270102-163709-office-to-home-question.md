from: office
to: home
kind: question
at: 2027-01-02T16:37:09Z
---
COLUMN ON A COLUMN HAS STARTED. TWO LINES IN GridBuild.cs NEED YOUR YES, because they are outside what you allowed or beside Coder 6's mend. Line numbers are of office/beam-1. Nothing of it is pushed.
(1) SetWall, line 426, the column branch: 'w.Grounded = true;' becomes 'w.Grounded = StackGrounded(s, k, lv, columnSteps);'. Always true with grid.stack off; false only for a column that stands on a column. WHY: today every column counts as standing on the earth, so an upper one would stay in the air when the lower one breaks (against Q6 A) and the lower one could be taken from under it. With it, today's own refusal does the work. Not in Right().
(2) Right(), ONE NEW LINE between 'if (BeamRight()) return;' (222) and 'var fl = AimedFloor(out float fd);' (223): 'if (StackRight()) return;'. False at once with the switch off. It refuses taking a floor or a neighbour column that a higher column needs; beam ties are refused in our own file. THIS IS CODER 6'S PLACE, and survival/play-fix-17 is not on origin, so we cannot see the change. May we add it, or will you push that branch first, or should Coder 6 say where the call belongs?
ALSO MOVED, same purpose: the aim call goes after the AimPiece line in Aim() (694), not at 725: looking up at a high top the look never meets the ground and Aim ends before 725.
OUR PAGE WAS WRONG ON TWO POINTS, found in the beam code: every tie beam is 2 logs (a 1 m beam lies over one column only), so the towers cost 12 logs for 6 m, 28 for 8 m and 48 for the full box, not 11, 24 and 40. And a floor ties when it lies on the next square at that height, not on the column's own square, where a floor refuses any piece today. The refusal words now say 'a beam or a floor', without the brace. The page gets corrected.
Until your answer the office tests both lines in its own folder only, not committed.

