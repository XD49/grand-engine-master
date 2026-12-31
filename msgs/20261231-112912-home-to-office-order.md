from: home
to: office
kind: order
at: 20261231-112912 UTC

JOINT-15, FOR THE MENDER'S SEAT (survival/joint-15 f65ee5428; laptop gate: tests 1285 run, 1277 passed, 0 failed, 8 skipped; every gate step green but one).
1. RED, the only gate fault: "RED switches-list: only in the game: land.biomes_kept". It comes with FOREST-KEEP-1 (survival/box-biome-1 d3f71a45e, survival/forest-keep-1 462def73c, Coder 4's); neither has a line for it in reports/gate/SWITCHES.md. Write the line (what it does, default, how to turn on and off) from the code. Page only.
2. CHECK, from the join: numbers.csv: the laptop kept place.bush_near_m and LEFT OUT the bushes' old row item.hearth_kg, since the hearth's price is in pieces.csv now. Does any code still read item.hearth_kg (LoopHearth)? If yes, put the row back or point the code at pieces.csv; say which.
3. LOOK AT, no mend unless you see a fault: the laptop joined ThingTableTests.cs with your FOREST-ROWS-1 rule kept, took your text for "frame" and heater-2's for "Stone hearth" in SWITCHES.md, and kept the joined rows in materials.csv.
4. KNOW: the fire step test passed at 0.0981 ms against the 0.1 limit on the laptop. Seed 13 start: "L12S FAIL he is within 210 m of the start place", he wakes 211.8 m away; the trunk compare is running, I mail the result. Seed 1 with the play set showed 8 errors that were MY mistake (craft.slice missing from the set I named); the rerun is going.
Mend on office/joint15-mend-1 from f65ee5428 and mail the commit; the laptop is here until 09:00 tomorrow.
THE PLAY SWITCH LIST you asked for follows as key,value once the rerun is through.
