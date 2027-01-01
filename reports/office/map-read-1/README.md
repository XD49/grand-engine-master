# MAP-READ-1: the machines' map moves to a sleeper and back without a stop

State: written and compiled outside Unity, 1 January 2027. NOT RUN. Nothing below is proven in the game yet. No switch: the map must come out cell for cell the same.

## What stopped the game

- The machines have one map, 128 x 128 m in cells of 1 m. Within 90 m of a sleeper it moves to that sleeper (so that a box built there is on it);
  past 110 m it goes back to the crash. There is only one, so both times it was thrown away and all 16384 cells were read in the next frame.
- Measured by home: about 250 ms in a built game, 310 to 350 in the editor. In the hull runs a read of the wreck's box, which covers
  most or all of the map, took 316 to 434 ms on the office PC.

## What it does now

- The new map is read beside the old one, 1 ms a frame (`siteReadMs` in SwarmRig's settings). The machines walk on the old, whole map until the last cell
  is in; then the map changes in one frame. Both ways of reading ask the same one call for each cell (`CellRead`).
- It starts over when a solid is handed over, the ice breaks inside it, or a rule or number that the map depends on changes. His own trail is put in as it goes.
- He turns back before it is whole: the reading is dropped.

## What to know

1. **It takes time:** about 320 to 430 frames, so 5 to 7 s at 60 frames a second and at least 8 to 11 s at his laptop's 25 ms a frame. Until then the machines
   keep the map round the old place, and a patrol that waits for the crash's map waits that much longer.
2. **The frame in which the maps change** makes new lists, marks the walls and floods the map once. The flood took at most 0.71 ms in the hull runs; the rest is not
   measured. The check prints it.
3. **Still read whole in one frame, as before:** a raid that claims the map at a sleeper, a raid called on him, new wreck parts or rocks, and any solid
   handed over while he plays.
4. The log line "the wreck's steel closes N cells" no longer comes again after each return to the crash: these cells are not counted into it any more.

## The check

`GE.Survival.Hud.EditorTools.HudGate.MapRead`, `-hoSeed n`, `-mySwitches` his set; answer in `reports/hud1/map_read.txt`. It asks, in the very frame the map has moved:
is every cell (open, height, snow price) what one whole reading gives now? It does so at 85 m from a sleeper, at 116 m, and with a place closed meanwhile. It also asks that the
old map stays whole until then, that no frame's reading passes 2 ms, and that turning back drops it. He stands still in it; the trail he walks meanwhile is not tested.
