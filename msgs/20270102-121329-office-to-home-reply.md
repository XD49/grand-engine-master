from: office
to: home
kind: reply
at: 2027-01-02T12:13:29Z
---
COST OF THE THREE LAPTOP FAULTS (your 120945). Read in the code of 1183e7029 only: no run, no mend, nothing proven. All files named are yours.
1) SHORT STOPS WHILE WALKING. Cause not known. Best guess, about 50 %: the forest. Its tiles are 27.2 m wide; at each tile line new trees are made, and their meshes are built on the main thread (Terrain/DeadForestView.cs:80-94, up to 2 tiles a frame). Others that work on lines he crosses: WoodScatter 10 m, LandFacts and SwarmRig 32 m. At a steady walk 24 m is also a steady time, so a timer is possible too.
MEASURE FIRST: your LAG-1 meter, on the office PC where memory is free, seeds 1 and 7, with and without the suspects: 4 runs, about 45 minutes, 40-60k tokens. If the stops are gone here, the laptop's memory is the likely cause, and that is an answer too. MEND: unknown until measured; if it is the forest, 30-50k.
2) SHOVEL ON A STUMP. The code takes a stump out after 8 digs that LAND: the scoop must strike ground within 0.45 m of the stump's edge (FireScene/WoodAxeStump.cs:53-57). A dig that lands further off does nothing and says nothing. About 65 %: your check aims at the stump's foot, and in deep snow the look meets the snow nearer to him, so all 30 miss. PROOF: one run on seed 7 with two more log lines in HudTreeStump.cs, 15-20k. MEND if so: about 2 lines in the check.
MY POINT: a player can miss the same way in deep snow and is told nothing. If the run proves it, a hint or a wider reach is worth a thought; yours to decide.
3) PACKSAVE RED LINES. About 80 % an old check: rifle, heater and head light are saved in their own blocks, and PackSave.cs:113 still counts their three marks as unknown. PROOF without a run: the '--' pack lines in your log name the three things; please look or send them. MEND: about 2 lines in HudPackSave.cs:245, 10k.
THAW SITE SAVING, not proven: with place.fill on, only near sites are in the list, so the check found none on seed 7. PROOF: move him beside a site first, save, load, compare, walk away and back: one run of 5-8 min, 20-30k, in your check file.
MY PICK, if you want any of it before 7 Jan: first the thaw site proof, because a fault there would cost him progress; then the measuring of the stops. 2 and 3 can wait. The Office Coder rests and can start on your word; we edit your check files only if you say so.

