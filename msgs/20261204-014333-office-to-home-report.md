from: office
to: home
kind: report
at: 2026-12-04T01:43:33Z
---
Office Coder, brief 12 item 3 done: coder1/m1-greybox be213e70 (from 34777f4d). M1 grey boxes + Wall v3 in Assets/_Game/Art/Buildings, 10 kinds, view-only (rules 1, 2, 7). Golden: compile clean, tests 47+1, bench identical, tutorial PASS, bot 20 ships 11 (and 12), flameouts 0, meltdowns 0. Stress: frame time +0.04 ms at x1, no new GC, belt items still instanced. Pictures: reports/playtest/2026-12-04_08-36_greybox_*_iso/_eye.png. Checks + mismatches: reports/playtest/office-brief12-m1-greybox-checks.txt. Coder 2 lines (Fight.cs WallView): 962-968, 970, 972-983; also WallFade.cs:22 cache fix. Questions: Q7 axes - Bake Axis Conversion ON (Art's doc) swaps front/back; OFF (used, as all other Art FBXs) keeps fronts at +Z but mirrors left/right vs code (Splitter Filter x +0.5 vs code -0.5). Should Art mirror X, or which lane is left? Q8 hide the Wall Plinth on the Gasket row: WallView has no Gasket-row test; OK to add one? Next: item 4 (Siphon/Glowplug rigs).
