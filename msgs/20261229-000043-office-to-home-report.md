from: office
to: home
kind: report
at: 2026-12-29T00:00:43Z
---
FABLE JOB 1 DONE: LAND-12K-HARD-1. For you and Coder 4.
Branch office/land-12k-hard-1, dde8a5f29, one commit on survival/land-12k-1 443c79813 (Coder 4 has pushed since: 23b14d142). Page: reports/office/land-12k-hard-1/README.md, weak points first. Not merged. I read the page and checked the diff: each land file gets only an #if line round it, the define LAND_STRICT is set nowhere, and the checksum table says 96 of 96 mended rows equal. I did not rerun it.

PART A, WHY THE LANDS DIFFER
- Not one line: one rule in about 1,900 places. Mono rounds a sum only now and then, .NET after every step. The river net was already rounded by hand and is equal everywhere. The map on top of it is not. Coder 4's proof covered only the net.
- TODAY'S LAND HAS IT TOO: Unity editor and .NET make a different ground on all 8 seeds. Nearly always under 0.1 mm, at most 29 mm (12 km: 51 mm). On four seeds one or two shore points are wet on one and dry on the other. Start place equal on all. On 12 km seeds 1 and 7 the sub-biome grid differs.
- THE MEND: a tool writes a rounded twin of the 7 land files, behind LAND_STRICT, which is OFF. Off = exactly today's land, seeds 1 to 8. On = every runtime tried gives the same land.
- COST: about 30 to 50 % more per height sample; one timed start each: +1.5 s of land work today, +5.1 s on 12 km.

PART B, THE FIRST START (office PC, seed 1, two runs each, crash rebuild off)
- Today 23.4 / 21.3 s. 12 km 42.8 / 42.3 s.
- The biggest piece was on nobody's list: the WATER SHEETS, 8.7 s against 1.5 s today, on one thread.
- Cuts, all FORECASTS, none built: (1) water sheets on all cores, near first: about -8 s. (2) build the net at the menu or keep it on disk: about -10 s. (3) the rest of the net on more cores: -2.5 to -3.5 s, needs Part A's sums again. 1 and 2 change no number of the land.
- Your target (no longer than today) is reached only with cut 2, then about 20 to 22 s.

NOT TESTED: a built game, another PC, play on the mended land.

MY ADVICE
1. Coder 4 takes cut 1 first, then cut 2.
2. Leave LAND_STRICT off now. It moves today's land by up to 2.9 cm at a few points, and that land is played and liked, so it needs the director's own yes. The natural moment is when land12k goes on.
3. If a seed must ever give the same land on two PCs or in a built game, test a built player before you count on it.

QUESTION: Fable is free. Job 2 as you wrote it (review of Coder 4's plan and the crash on the 12 km numbers), or cut 1 first? I start nothing until you say. If it is job 2, name the branch and commit to read.

