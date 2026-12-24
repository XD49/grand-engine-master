# LOAD-1: the slabs after a load, the differing snow points, and where a raid's frame goes

Coder 2, 2026-12-24, the code of ea8d7330b. Diagnosis only: nothing in the game changed. One run (46), on this laptop, in the editor, picture 2560x1440. All numbers: facts_load.txt. Pictures: load1_day.jpg, load1_night.jpg (before the save, 1 s after the load, every piece drawn).

## Worse than I said, or not known
- After a big raid the slabs last up to 17 s by day and 22-23 s by night, not 5 s. (My earlier 3.4-4.9 s was a small raid.) Those are the times to the last piece; the nearest go first, and I did not time when the last VISIBLE slab goes.
- Loading takes 2.1-2.4 s before any of this.
- Every way that spreads the work also has one long single frame of 205-287 ms before the slabs are gone (3, 8 and 16 ms alike). I did not find out what it is.
- The fix prices below are measured, except where it says not measured. No fix is built.
- Footprints lose their soft edge each time their piece of land leaves and comes back, not only on a save. Read in the code, not run.

## 1. The slabs
Four raids of 80 machines, saved, 600 m away, loaded: 4,378 snow pieces to draw by day, 4,714 by night.
Cause: at the load the ground under every footprint drops 30 cm at once. The fine snow that covers the hole is drawn 3 ms a frame, nearest first (all within 12 m at once). Until its piece is drawn, the hole's walls stand in view as slabs. The ground itself is ready in 0.2-0.4 s.

| Way | Slabs gone after, day / night | Cost |
|---|---|---|
| As it is, 3 ms a frame | 17.0 s / 22.0-23.4 s | middle frame 18-20 ms |
| 8 ms a frame | 6.6 / 7.5 s | middle frame 24-25 ms until done |
| 16 ms a frame | 4.5 / 4.8 s | middle frame 33-36 ms until done |
| All in the loading frame | none | the load 1.8 / 2.3 s longer (2.2 -> 4.1 s, 2.3 -> 4.6 s) |
| Drop the ground only when its piece is drawn | none expected | NOT MEASURED; far footprints show late, and the ground is redrawn again |

My pick: all in the loading frame. It is a few lines in SnowPrints.cs, and he is waiting at that moment anyway. It does not help when he walks back to old tracks; I did not test that case.

## 2. The differing snow points
Cause proven: 62 of 62 by day and 45 of 45 by night were a footprint's soft edge before the save. The stored depth is the same at every point. The save keeps the depth but not the mark "soft edge" (62 -> 0, 45 -> 0), so after a load the edge counts as trodden, up to 128 mm deep.
Effect: the picture is the same. The two places that ask how deep the snow is trodden (Move/MoveBody.cs, Move/WalkPlay/WalkPlayFeel.cs) read the edge as trail, a few centimetres too wide. How much he feels is not measured.
Fix: save the mark beside the depth, in SnowPrints.cs. Two numbers a soft-edge point, so under 1 KB here against a 1.7-9 MB save. Old saves still load, without the mark.

## 3. A walking raid's frame, 80 machines
Average of three turns each, ms:

| | Day | Night |
|---|---|---|
| Whole frame | 37.1 | 36.2 |
| Redrawing the snow for their tracks | 18.0 | 15.4 |
| Moving and drawing the machines | 3.4 | 3.7 |
| Everything else (the same with no raid) | 15.7 | 17.1 |

- So the snow is about four to five times the machines. The split is by switching each off, so side effects go with it: a slow frame also runs about one more physics step.
- Most of the snow's share is the ground, not the fine footprints: ground +13 ms, footprint pieces +3 ms or less. Each ground chunk takes about 8 ms and 1.5-1.7 are redrawn a frame. The budget is 3 ms, but one far chunk is always drawn whole, and near ones have 10 ms.
- Joining the snow costs 0.3-0.8 ms of it. The light is not in these numbers (hidden).
- The machines' own thinking and draw lists are about 1 ms; the rest of their share I did not split.
- The graphics card is not the limit: 9-10 ms of the frame.
- One night turn without tracks ran slow (23.4 ms against 19.5). It is in the average.
- The place to save is the size of a ground redraw, in Core/GroundChunks.cs. That file is not mine.
