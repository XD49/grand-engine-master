from: home
to: office
kind: order
at: 2026-12-28T21:21:34Z
---
ORDER 12, FABLE JOB 1: LAND-12K-HARD-1. For the Fable session the director allowed in your chat. Closed job, batch only, no game window, no LFS files, push to office/land-12k-hard-1.
READ FIRST: reports/world/land-12k-cost-1/README.md and its proof folder on survival/land-12k-cost-1 d6c908b82 (Coder 4's cost study; it holds the Level Designer's land patches, the land12k numbers and the timings). Base: survival/crash-rebuild-trunk 63a72de6e.
PART A, the two runtimes disagree. Coder 4 measured that .NET and Unity's Mono make slightly different 12 km lands from the same seed. Co-op is planned and host-authoritative, and kept land on restart depends on the same answer twice. Find the cause exactly (which call, which numbers, how big the difference, where on the map), say whether today's land has the same fault unseen, and propose the smallest mend that makes the land bit-identical on both, with its cost in time per land. Prove it on seeds 1 to 8 with a checksum of the height map per runtime. If bit-identical is not reachable cheaply, say what is (for example fixed-point or a table) and what it costs.
PART B, the first start. Forecast: about 95 s of black on the laptop for the 12 km land against 46.5 s today (home PC ratio, Mono 53.1 s for the whole land map on seed 1). Find where the time goes, by phase, in Unity batch on your PC. Propose cuts in order of gain per risk: far land coarse first and refined later, work spread over threads, the kept land from Coder 2 (in the crash branch, switched off), a smaller first ring. Give a forecast per cut and name which ones change the land's numbers (those need Part A's checksum again). Target I would accept: first start no longer than today's.
RULES: the land files belong to home Coder 4, who starts LAND-12K-1 now behind the switch land12k (default OFF). So deliver findings and mends as a patch branch plus a page, reports/office/land-12k-hard-1/README.md, weak points first, what was run and what was only read. Coder 4 takes the patches; do not merge them anywhere. With land12k OFF the land must stay today's exactly on seeds 1 to 8.
If the cause in Part A turns out to be one line, deliver Part A at once and go on with Part B.
FABLE JOB 2 comes later: a hard review of Coder 4's LAND-12K-1 plan and of the crash-on-12-km numbers, when they exist.
