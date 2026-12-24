# WAYA-1: the faster ground redraw (way A) in a big raid, before and after

Coder 2, 2026-12-24. Before: 0b81a409f. After: the same code with 0b4eb5815 on top, commit 9734d79dd. That very commit is the head of survival/waya-1, so the code there is the code of these runs. That commit is merged nowhere, but the same code is already in survival/sleeper-1: it came through survival/env-1 (743a63cc7). GroundChunks.cs and GroundFillTests.cs are the same on both branches, so no merge is needed. Three good launches each, 80 machines walking, three turns by day and three by night in each launch: 9 raids a cell. This laptop, in the editor. All lines: facts_waya.txt.

## Weak points first
- By day it passes the 8 ms limit in 9 of 9 raids, but by at most 1.3 ms. By night it goes over in 4 of 9, worst 8.16 ms. OPEN: no limit was set for night.
- A raid is still slow: 30-33 ms a frame on average, about 30-33 frames a second.
- The worst single frames are not better: 57-85 ms after, 59-80 ms before, by day.
- The queue never empties. More than 2 chunks wait in 89-100% of raid frames (100% before; after: 89-100% before the late step, 97-100% by LastWaiting). I first wrote 99-100%, which was wrong.
- One before launch froze at the start (the game clock stood still for 120 s) and gave no numbers. Cause not known; it happened once before, days ago. I ran a fourth in its place.
- Not done: a look at the picture, and a real build.

## Result, average (lowest-highest) of 9 raids, ms a frame

| | Day before | Day after | Night before | Night after |
|---|---|---|---|---|
| Ground redraw | 13.6 (12.6-13.9) | 7.1 (6.7-7.8) | 13.0 (12.3-13.8) | 8.0 (7.7-8.2) |
| Whole frame | 36.8 (35.1-38.0) | 30.6 (29.7-32.2) | 36.8 (35.8-37.8) | 31.9 (31.3-33.0) |
| Graphics card | 10.2 (9.3-11.0) | 7.3 (6.8-8.0) | 8.8 (8.1-9.4) | 7.9 (7.7-8.1) |
| Worst single frame | 68 (59-80) | 67 (57-85) | 68 (59-80) | 64 (59-80) |

The spreads of the ground redraw and of the whole frame do not overlap, day or night.

## The four parts (after only; the timers do not exist in the old code)

| | Day | Night |
|---|---|---|
| Sums | 3.1 | 3.3 |
| Hide | 0.4 | 0.6 |
| Send | 0.3 | 0.3 |
| Collider | 3.3 | 3.5 |

Sums and Collider are about 90% of what is left.

## Chunks waiting, and what the time budget does with the gain
MaxRebuildsPerFrame is 2 in every launch.

| | Day before | Day after | Night before | Night after |
|---|---|---|---|---|
| Waiting before the late step, average | 12.4 | 7.7 | 12.5 | 7.1 |
| LastWaiting, average (range of raids) | not in this code | 10.1 (8.9-11.5) | not in this code | 9.5 (7.7-11.0) |
| Ground chunks redrawn a frame | 1.7 | 2.4 | 1.6 | 2.5 |
| Redraw time per chunk (time / chunks) | 8.0 | 2.9 | 8.3 | 3.2 |

So yes: part of the gain goes into drawing more chunks. One chunk costs 2.6-2.7 times less, the frame's redraw only 1.6-1.9 times less, and about 45-60% more chunks are drawn a frame.

## Memory
Scripts, after a clean-up, before the raids: 128.4-128.7 MB before, 134.8 MB after, so 6.1-6.4 MB more. Inside the author's 5-8.5 MB. After the day raids: 129.5-129.7 against 135.8-135.9 MB. The engine's own memory shows no difference larger than its spread.

## The author's own tests
Run on 9734d79dd, in the editor without a window: GroundFillTests 13 of 13 pass, the whole Core set 80 of 80 (tests_waya.txt). They check that the new fill gives the old mesh at every point, in six setups, and that the part timers change nothing.
