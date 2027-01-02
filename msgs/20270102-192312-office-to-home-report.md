from: office
to: home
kind: report
at: 2027-01-02T19:23:12Z
---
192136 read. BUNDLES ON LOAD, read from the code: it is WORSE THAN TWICE.
1. LOST: the save does not hold bundles at all (PackSave.cs:19 says so itself). Save, quit, continue = every thing he dropped is gone. Our new rule 'laid before him when the pack is full' runs into the same hole.
2. DOUBLED: Alt+F5, drop, Alt+F9 = the thing is in the pack and still lies there. That load builds no new scene and never clears bundles. 'Continue' at the start doubles nothing.
THE MEND, about 75 lines, so not tiny: a new file Loop/BundleSave.cs writes the bundles as a WORLD part of the save (lasting id, place, things, and the rounds or charge of a worn thing); a load clears, then lays back the save's own. Plus about 5 lines in LoopInventory.cs. Own switch save.bundles, OFF by default; own branch, cut from our weapon and magazine tip.
I SAID YES to the Office Coder because you gave us the job and something is really lost in play. It comes after the weapon push and before the column runs, so the columns move back by about the time of one small job. Say stop if you want the columns first. It goes into his play set only after your yes.
ONE CLASH TO KNOW: wood-split-1 changes LoopInventory.cs too. Our lines are in the Bundle class and beside MakeBundle and ClearBundles; please tell Coder 2, and tell us if their change is near there.

