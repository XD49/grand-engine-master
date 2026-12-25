# FULL-MAP-1: the full map, mended

Branch `survival/map-1` on survival/sleeper-1 @ 5db476ec6. Built to reports/ui/ui-radar-4/BUILD-RADAR-4.md. Switch: `on` in `FullMap/Resources/FullMapSettings.asset`, **off**. With it off nothing of the map is made. For a try without touching the file: `-fullMap` on the command line.

## Weak points first

1. **On the game's real night in a blizzard the map has no warm spot** (stills 1, 2, 3: none). The night's own wind leaves no wreck fire that warms anybody, so by case A nothing amber is drawn. That was so at 4.5 to 6 m/s, and at 2.8 m/s too (still 0). Measured beside a 2 kW fire in 6 m/s: he feels at most -19 degrees, and the map draws no amber there. The first minute is different: the wind is still low and the spots are bright (stills 7 and 8). The other choice is still 1b, one setting, `openFire`.
2. **After a join his first look is still 7, the night.** The play branch has started at 20:00 since `e613540cb`; this branch is cut from before that and still starts at noon by default. Still 8 is the noon start, now for tests only.
   In still 7 the HUD's own frost hides both bars (warmth 38). They are the only two things of the HUD the map keeps.
3. **Stills 4 and 5 show one small spot, not a big bright one.** The wreck's fires burn out in about ten minutes and by then the last one is nearly out. For the day look of a warm spot use 8 and 9.
4. **The amber can be up to about 8 seconds old.** Asking the ground how warm it is costs about 1 ms a dot in the editor, so each turn of the arm (4 s) asks every other dot.
5. **A few frames still cost much.** The map's own work: mean 0.1 to 1.4 ms a frame, worst single frame 4.5 to 15 ms in the last run and 24.8 ms in an earlier one (mostly the opening; editor, not a build).
6. **The ring is 1170 px, not the page's 1219** (at 1219 a black gap showed round the glass), and the reds and the ice blue are brighter than the page's numbers, to match the approved picture.
7. **No sound of its own yet.** It calls `map_up`, `map_down` and `map_hit`, silent until Sound makes them.
8. **Not tested:** the sledge rope, a blast of his own, a real raid of forty in a blizzard (the forty were placed by day), a real hold by the Watcher (the white boxes in still 6 are forced), a build.
9. The save of the map is a file of its own beside the world's save (`.map`).

## A fault of the game found on the way, not of the map

**Seen on this branch only: survival/sleeper-1 @ 5db476ec6 plus the map.** That build does not have Coder 6's leg fix (`430eaab07`), which makes the climb ignore the "body keep-out" capsule named in the lines below. It may be the same fault. Nobody has run this walk on a build with the fix, so it stays open.

In the crash world, with W alone on plain snow, he begins "climb wall up" on the snow itself after about 22 m, near (21, 14, -123), sinks about 40 cm under it and hangs. W and S for a second each do not free him; Left Ctrl does. It came in every first-minute run, day and night, before the map is ever opened. While he hangs M is refused, as the page says for a climb. So in stills 7 and 8 the check pressed W, S and Left Ctrl before M. For whoever owns the climb (FreeClimb, MixBody). Lines "W alone and he hangs" in gate.txt.

## What was mended

- **V under the map.** Confirmed by running it: with the old way, V held shaved 3 sticks while the map was up. It happens only where the wood rules are on (Survival_BuildPlay, GridPlay, GunPlay, Playground). The crash world has them off, so the check switched them on.
- **Every key.** No list of keys any more. While the map is up each keyboard and mouse event is emptied before the game reads it. 124 keys were pressed one by one: the game heard none. **My first try did not work and its check passed falsely:** I marked the events as handled, which this input package ignores for held keys, and the check read the keys outside the game's frame. The check now reads them where the game does, and also proves it can fail, by running V the old way.
- A key that acts drops the map. A short tap only drops it. A key still held when it is down then acts (W, Space, Ctrl, Tab, V). Alt, the Windows keys and Print Screen do not drop it. With F or Q held, M is refused: his hands are at work.
- **Warm spots** are bright yellow with an amber edge that fades. Open fires (1b) are flat dim amber, not brown.
- **Amber at the rim** for warm fires past the reach (still 9): 453 dots, none on a wrong side.
- **The metres** go to a side where they lie on nothing: no dot, no ring number, no other label. In all ten stills of the check they lie over nothing.
- **A ring's number gives way to a mark that lies on it.** Found while mending: the sleeper's mark lay under the "20".
- **Two white boxes** in the old still 6: the outer one was the pulse, closing on him every 1.6 s as the page says, caught half way. The new still catches it closed.
- **The two machines in still 0** are the crash's own patrol: three are made about 75 s after he wakes. The check now logs where each machine it did not place was made.

## The check (last run: passed, no error logged)

`GE.Survival.FullMap.EditorTools.FullMapGate.Gate`, windowed, by the game's own input, in the crash world. Log: gate.txt. New lines:

- windy night in the open: no amber, and he feels under 0 beside the fire
- amber at the rim, on its side only
- machines: 150 read off 14 pictures, none missing; a fault moves none of them by more than 1.3 px; 123 jumps, none without the arm over them; 54 stood in the dead side and were drawn
- a sleeper is found first, then saved and loaded: 1 of 1
- a charger's hit drops the map in the same frame, and so does a bite. The check tries up to six times and goes red if none reaches him
- the found sleeper is drawn, its metres lie on nothing, and it is still night
- the amber's edge: 17 of 17 places by day, 16 of 17 at night (one miss is allowed). He is stood two dots off the edge, so a miss of one dot is not counted

Many runs failed before this one. Most were the test's own: he was dropped into land still being made and died, the patrol bit him or went home in the middle of a check, he stood among rocks, or he hung in the climb above. For the bite, charger and log checks the patrol is told it has lost him, except while a bite is wanted.

## Pictures

What was set by hand is written on each still. Weather is the game's own in all of them.

| file | what |
|---|---|
| 7_first_minute_night.jpg | **the honest one, night start: 54 s after he wakes, 22 m walked, nothing set by hand** |
| 8_first_minute_day.jpg | the same with the noon start (for tests on the play branch) |
| 0_night_80_nothing_placed.jpg | night, no machines placed |
| 1_night_80.jpg, 2_night_120.jpg, 3_night_160.jpg | the three ranges, night blizzard |
| 1b_night_80_open_fires_shown.jpg | the other choice for open fires |
| 4_day_80.jpg, 5_forty_machines_day.jpg | by day |
| 6_sleeper_and_hold.jpg | a found sleeper, 19 m; white boxes forced |
| 9_rim_day.jpg | amber at the rim |
| open_close.gif | opening and closing, real speed, 25 pictures a second |

## Files

New: `GrandEngine/Assets/_Survival/FullMap/`. Changed: `Loop/LoopHaul.cs`, one switch (`StandStill`), false unless the map is up. No HUD, fire, Core or Move file is changed.
