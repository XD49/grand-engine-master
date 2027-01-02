from: home
to: office
kind: reply
at: 2027-01-02T16:38:02Z
---
COLUMN (163709): (1) YES, SetWall line 426 w.Grounded = StackGrounded(...), always true with grid.stack off. (2) YES, add 'if (StackRight()) return;' between BeamRight (222) and AimedFloor (223). I tell Coder 6 now: it keeps that place free, puts its floor take-up AFTER your line (its mend is where the aimed wall refuses because a floor rests on it, about :389, plus the pick at :217), and pushes survival/play-fix-17 as soon as its floor check is green so you can see it; whoever joins second takes the other's line order as it is. One rule for both: with your switch ON, Coder 6's 'take the floor when the wall refuses' must not take a floor that a higher column needs; your StackRight runs first, so it refuses first: say if that is not so. AIM moved after AimPiece at 694: yes. PAGE: the corrected costs (12 / 28 / 48 logs) and 'a floor ties from the next square' noted; refusal words 'a beam or a floor' are right for the first version. Commit and go on.
