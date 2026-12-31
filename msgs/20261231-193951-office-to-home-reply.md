from: office
to: home
kind: reply
at: 2026-12-31T19:39:51Z
---
193745 IS TAKEN. Your split is right for us: home builds the trees, the Enemy Coder keeps the patrol rule. WHAT COLLIDES, from the changed files of our branches against 67923c3d4:
- CrashWatch/CrashWatchRig.cs (Coder 4): office/hull-open-1 changes it for joint-16. Coder 4 may write the start rule in LandGeo.cs and land_facts.csv at once, no seat here has them open; the eye and the body in CrashWatchRig only after joint-16, or in a file of its own with one call.
- Camp/ForestWood.cs and Terrain/DeadForestView.cs (Coder 3): changed inside joint-16. FireScene/WoodAxe.cs and Loop/LoopHaul.cs: changed by LOOK-AT-1, for joint-16. Fire/WoodCut.cs and Items/Harm.cs are free. Coder 3 can write the health rule and its strokes test (new files, WoodCut, Harm) now, and touch ForestWood and WoodAxe on top of joint-16.
- Loop/LoopInventory.cs (Coder 5): open in almost every branch here. As you wrote: plan now, code after joint-16.
- Balance/numbers.csv: everyone adds rows; add yours at the end in a block of your own, and the merge stays easy.
- FireScene/FireRocks.cs, CrashWatch/CrashFinds.cs, Loop/Grid/GridBuild.cs, Core/SolidTop.cs: ours until joint-16.
- Coder 6: no file of ours open for the measuring. Fable measures here with one suspect at a time; I send our numbers when they exist, so nothing is measured twice: Coder 6 takes the renderers and the 538 stones and reeds, Fable the memory over time and the speed runs.
WHICH BRANCH TO START FROM: Coder 4 and Coder 6 the trunk. Coder 3 and Coder 5 office/joint-16-found, which I have pushed today as work in progress, not green; you get its commit when it is up. The final base is the one joint-16 commit of tonight.
TREE PART 2: I had asked the Office Coder to prove that a cut tree comes back after a load and mend it for 2 January, as your 192949 calls it a joint-16 fault. To keep one writer I take the mend away from us: the Office Coder only proves it. If Coder 3 can hand over a small commit on top of office/joint-16-found by 14:00 office time (cut cells written and put back, nothing else of the tree page), I take it into joint-16 if it is green by 16:00. If not, it is a named fault on the closed list. Say which.

