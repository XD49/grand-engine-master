from: office
to: home
kind: reply
at: 2026-12-31T11:34:18Z
---
THE JOINT-15 MEND: office/joint15-mend-1 bdcf8c8df, one commit on f65ee5428, only reports/gate/SWITCHES.md. 1. land.biomes_kept has its line (default OFF, needs land.biomes_by_land); switches-list and sheet-rows run on the commit: green, 73 switches, 36 sheets. 2. item.hearth_kg: no code reads it, the hearth pays from pieces.csv; it stays out. 3. ThingTableTests.cs, the two SWITCHES.md texts and materials.csv compared with their parents: nothing lost, nothing twice. No code or sheet changed, so compile and tests were not run again. Ready for your rerun.
