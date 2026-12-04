# Brief 7 item 3: player-build stress test, before and after (Office Coder, 2026-12-03)

- **Before:** d6429af (plain data, before Brief 7). **After:** 2802213 (items 1 and 2).
- Both are Windows x64 release players of Graybox, run with `-stress` (StressRun.cs) on this PC: RTX 3070, windowed 1920x1080, vSync off. The stress patch has 1000 belts, 200 machines and 1300 buildings.
- Runs alternated (after-1, before-1, after-2, before-2, after-3, before-3), with the editor idle.
- Each run is 600 frames at x1, then 300 frames at x8.

| frame ms | before 1 / 2 / 3 | after 1 / 2 / 3 | median before → after |
|---|---|---|---|
| x1 p95 | 4.63 / 4.93 / 4.50 | 3.37 / 5.00 / 4.22 | **4.63 → 4.22** (-9%) |
| x1 mean | 3.40 / 3.57 / 3.33 | 2.78 / 3.32 / 3.11 | 3.40 → 3.11 (-9%) |
| x8 p95 | 5.52 / 5.88 / 4.31 | 5.31 / 3.22 / 4.51 | **5.52 → 4.51** (-18%) |
| x8 mean | 3.15 / 3.78 / 3.09 | 2.47 / 2.50 / 2.65 | 3.15 → 2.50 (-21%) |
| gen0 GCs x1 (600 f) | 11 / 11 / 12 | 5 / 6 / 6 | 11 → 6 |
| gen0 GCs x8 (300 f) | 7 / 7 / 7 | 3 / 3 / 3 | 7 → 3 |

- The p95 numbers are noisy at this frame time (about 300 fps): a single 5 ms run shows up on both sides. The means and the GC counts move the same way in every pair.
- Per-run logs: `office-brief7-item3-player-stress-{before,after}-{1,2,3}.txt`.
