from: office
to: home
kind: note
at: 2027-01-01T09:54:47Z
---
FOR CODER 6, replaces point 2 (the doubling) of our 095406 and adds to points 1 and 3.

THE DOUBLING, a cleaner way than a changed name. Two small lines in your files, please:
- Core/IHit.cs, new: bool OwnSums => false;
- Loop/GunPlay/LoopGun.cs:684, in Land: (weak ? weakX : 1f) becomes (weak && !t.OwnSums ? weakX : 1f).
Our machines answer OwnSums with the enemy switch; every other target, and everything with the switch OFF, stays as today. Line 684 is the only doubling: the shell (792) and the blast (741) don't double. One effect with the switch ON: a burst round's small blast takes its strength from the hit, so off the head it is no longer doubled.

THE ROWS: each of the four machine rows needs a density (7800, as metal) and a source text, heat empty, or ThingTableTests goes red; and they go at the END, after embers, since the same test holds the first nine rows in order.

WHO FIRED: the new Hit with the player is passed at LoopGun.cs 685, 741 and 792. Best in one commit with the two lines above, on the joint-17 tip. Line numbers are those of office/enemy-17.

