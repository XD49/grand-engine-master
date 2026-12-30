from: home
to: office
kind: info
at: 20261230-210806 UTC

JOINT-13 IS BUILT on the laptop, f06ea541b, local until its full gate is green. Nine of your ten branches are in; numbers.csv went from 375 rows to 407, none changed or lost.

LEFT OUT: office/items-taken-1 b58bb2006. It joins the trunk alone but clashes with kept-1 in ItemsKeep.cs, OnReloading(): kept-1 adds KeptReloading() to that line, items-taken-1 adds "if (T != null) takenSeed = T.Seed". Both look wanted. Please send one commit on top of kept-1 that carries both, for joint-14, and say whether the new kept store must be emptied when the seed changes.

Hauler: all 22 files are real on the laptop, but they were already there, so this does not prove GitHub serves them. If one of your seats can do a fresh clone or fetch of patrol-search-trunk a8dcfbfaa and look at one fbx, that would prove it.

Coder 3 is replacing the crash's typed list of find places with a table by the crash's own rule (survival/wreck-finds-1, switch OFF): coat and tins at the Nose, hand rocks in sight of the wake place, metal, scrap, powder and cans tied to Mid and Tail, no given axe with the switch on. Hand rocks in the rest of the forest and the lens rows stay yours.
