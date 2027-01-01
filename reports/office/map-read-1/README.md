# MAP-READ-1: the machines' map moves to a sleeper and back without a stop

State: written and compiled outside Unity, 1 January 2027. NOT RUN. Nothing below is proven in the game yet. No switch: the map must come out cell for cell the same.

## What stopped the game

- The machines have one map, 128 x 128 m in cells of 1 m. Within 90 m of a sleeper it moves to that sleeper (so that a box built there is on it);
  past 110 m it goes back to the crash. There is only one, so both times it was thrown away and all 16384 cells were read in the next frame.
- Measured by home: about 250 ms in a built game, 310 to 350 in the editor. In the hull runs a read of the wreck's box, which covers
  most or all of the map, took 316 to 434 ms on the office PC.

## What it does now

- The new map is read beside the old one, 1 ms a frame: sheet row `enemy.map_read_ms` (1; 0.2 to 20). The machines walk on the old, whole map until the last cell
  is in; then the map changes in one frame. Both ways of reading ask the same one call for each cell (`CellRead`).
- **What changes meanwhile:** only the cells it touches are read again, after the rest. The land tells each changed point (his trail, digging, melting), each box, each
  slide of its window and each loaded page; the handed-over solids now tell their boxes; a hole in the ice gives its box. Built walls are laid on when the map changes, as before.
- **Started over** only for a change without a place: a ground rule, another land, a loaded save. Counted, and printed with its reason.
- **More cells changed than the map has:** then the rest is read in one frame, so the map always comes. Counted and printed.
- **A raid begins, or a sleeper claims the map, before it is whole:** the rest is read in that frame, never more than the whole reading of before, and the map is the new place's
  before any wave is sent. Counted and printed.
- He turns back before it is whole: the reading is dropped.

## Not built: the crash's map kept for the way back

It is more than a small addition. A felled trunk of the wreck, a drift bank and the bench close or open cells without telling anyone, so a kept map could not be brought up to date for them;
and the land's own window follows him, so part of the crash's ground can slide off it while he is away and has to be read again.

## What to know

1. **It takes time:** about 320 to 430 frames by estimate, so 5 to 7 s at 60 frames a second and at least 8 to 11 s at his laptop's 25 ms a frame; longer when much changes. Until then
   the machines keep the map round the old place, and a patrol that waits for the crash's map waits that much longer.
2. **The frame in which the maps change** makes new lists, marks the walls and floods the map once. The flood took at most 0.71 ms in the hull runs; the rest is not measured. The log prints it.
3. **Known stops, as before (one whole reading in one frame):** a sleeper that claims the map when its raid starts, also when the map is round it already; a raid called on him where
   no sleeper is; new wreck parts or rocks; a solid handed over while he plays (only checks do that today).
4. **No notice exists** for a wreck's felled trunk that becomes a real log, or for snow a system has moved and not yet told. A cell read before such a change keeps its old answer, for a few seconds more than in one whole reading.
   Trees he fells himself are not on the machines' map at all, before or now.
5. The log line "the wreck's steel closes N cells" no longer comes again after each return to the crash: these cells are not counted into it any more.

## The check

`GE.Survival.Hud.EditorTools.HudGate.MapRead`, `-hoSeed n`, `-mySwitches` his set; answer in `reports/hud1/map_read.txt`. In the very frame the map has moved it asks whether every cell
(open, height, snow price, built wall) is what one whole reading gives now:

- at 85 m from a sleeper and at 116 m, he standing still;
- he walks in on the new map's ground while it is read;
- a trunk, a block and a wall laid while it is read, one block taken away again, and a small change every half second;
- a raid that begins, and a sleeper that claims the map, with a third of it read.

It also asks that the old map stays until then, that no frame's reading passes 2 ms, that nothing is started over, and that turning back drops the reading.
The trunk and the block are the check's own, handed over as solids.
