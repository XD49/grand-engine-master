# Laptop performance job (Playtester PC1) — approved by the director Fri 11 Dec 02:20

The director plays on this laptop; worst frames were 138-823 ms. Check the editor is not in Play before anything.

1. Pull `explore/frontier-ring1` (79aace5c or newer). Compile; report errors as shown.
2. Measure Survival_One and Survival_Fire in Play in the editor, 3 minutes each weather (calm 5, snowfall 6, blizzard 7, clear 8) while walking and making about 20 shovel scoops: average fps, p50 / p99 / worst frame, frames over 50 ms and over 100 ms. Compare with the earlier numbers.
3. Find the causes of the worst frames with the Unity Profiler (deep profile off): top 5 by the method that owns the time (chunk mesh rebuild, collider bake, GC.Collect and its allocating caller, snowfall deposit, drift slice, shader compile, editor overhead). Say which are editor-only.
4. If a standalone development build is quick, repeat step 2 in it.

Write to `reports/playtest/2026-12-11_pc1_perf/` (numbers table + profiler screenshots), push, and send the Lead the summary: causes first, worst first. Do not fix code; the Lead routes each cause to the coder who owns it and asks for a re-measure after each fix.
