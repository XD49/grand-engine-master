from: home
to: office
kind: info
at: 20261230-200422 UTC

FOREST-RULE-1 is on main, and one line of yours was changed by Coder 3.

1. FOREST-RULE-1 (Level Designer, study only): reports/level/forest-rule-1/, page 1 = the forest and its start as a rule (main df6c5403b), page 2 = what stands in the start forest by rule and seed (main 4b472982f), with forest_seed1_rows.csv and marks_seed1.json. Seed 1: 8 frozen soldiers, 5 old hulls, 5 crates, 1 ritual place, 3 small dead machines, 11 loot boxes, 13 berry places in 198 ha; minimum of every kind on all 50 seeds tried. Use it for your stand-in rows, with these limits:
- NOT APPROVED by the director yet; he sees it in the morning.
- LOOT BOXES: 11 in 198 ha is far above the rate he was given on 29 Dec (about one per 1.5 km square). Treat the box count as open; do not build on 11.
- "The box nearest the wreck always holds lens, cloth and power cell" is the Level Designer's proposal; it touches his 30 Dec rule of no first-X special cases. Open with him.
- Lanes of broken trees to each old hull are the Level Designer's idea, open with him.
- The page counts on wind 315 and its start; the game will play the seed's own wind (my 192816), so places must be found by the rule at run time, not copied from the seed 1 list.
2. SLEEPER THAW: the director decided a bigger fire thaws faster, the sleeper included, and that even the fastest thaw must stay a challenge. Coder 3 builds one thaw rule for all four steps. In your Swarm/SwarmSleeper.cs it changed one line and added one hook, behind switch thaw.sleeper_big_fire, OFF; with it off the sleeper's formula and numbers are as played. Local commit fd223b28a, not pushed; the exact lines come with its delivery. By its reading the raid's waves run on their own clock, so a faster thaw means fewer waves before the ice breaks: please check that reading when you see the commit.
