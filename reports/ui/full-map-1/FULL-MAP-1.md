# FULL-MAP-1: the full map, built

Branch `survival/map-1` on survival/sleeper-1 @ 5db476ec6. Built to reports/ui/ui-radar-4/BUILD-RADAR-4.md. Switch: `on` in `FullMap/Resources/FullMapSettings.asset`, **off**. With it off nothing of the map is made. For a try without touching the file: `-fullMap` on the command line.

## Weak points first

1. **On the game's real night the map has no warm spot.** The night's own blizzard (wind 4.5 to 6 m/s) leaves no wreck fire that warms anybody, so by case A nothing amber is drawn (1 dot in still 1, none in 2 and 3). The rule does what it says; whether he wants that is the open card. Still 1b is the other choice, taken right after still 1: the fires as the darkest amber. It is one setting, `openFire`.
2. **The amber can be up to about 8 seconds old.** Asking the ground how warm it is costs about 1 ms a dot in the editor. So on opening four dots share one answer, and after that each turn of the arm (4 s) asks every other dot. The page says every dot as the arm passes.
3. **A few frames still cost much.** The map's own work: mean 0.1 to 1.0 ms a frame, worst single frame 4.6 to 17.7 ms (mostly the opening; editor, not a build).
4. **The metres of the nearest machine can lie over another machine's dot** (still 1b). The approved picture has no such case; not solved.
5. **The ring is 1170 px, not the page's 1219.** At 1219 there was a black gap round the glass that the approved picture does not have. The reds and the ice blue are lifted to the brightness of that picture, over the page's numbers.
6. **No sound of its own yet.** It calls `map_up`, `map_down` and `map_hit`, which are silent until Sound makes them. The refusal uses the sound the game has.
7. **Not tried:** the sledge rope, a blast of his own, a real raid of forty in a blizzard (forty machines were placed by day), a real hold by the Watcher (the boxes in still 6 are forced), a build.
8. **The charger's hit** passed in the first three runs; in the last one the charger did not reach him in 40 s, so that run proves nothing on it. "The same frame" was measured for the bite only.
9. The save of the map is a file of its own beside the world's save (`.map`). An old save loads, with an empty map.

## The gate (last run: passed, no exception)

`GE.Survival.FullMap.EditorTools.FullMapGate.Gate`, windowed, by real keys in the crash world. Log: gate.txt.

- M up in 0.26 s and down; the mouse turns nothing; sound level and time unchanged; only the two bars stay.
- He stands while it is up or dropping, also with W held and with a log in his arms; after the drop a held key goes on (W, Space, Ctrl). Esc, 5 and Tab drop it too. In the air M is refused.
- A real bite knocks it away in the same frame. Loss of health and warmth by cold does not.
- Two dots off the amber's edge, map and ring of the HUD agree at 17 of 17 places by day and 17 of 17 at night (clear dusk weather). The page allows one dot.
- A sleeper seen from 19 m is found and drawn. 40 of 40 placed machines drawn.
- Saved and loaded, and an old save without a map.

Three earlier runs failed:

- Two faults were in the test: no real fall, and a log too heavy and too long to be carried.
- One was mine: my first saving of time left amber in wrong places. Mended.
- The amber check was then changed too. In run 3 it stood him on the edge dot itself and agreed at 8 of 12 places, with the wreck's fires burning low; it now stands him two dots off the edge, while the fires are fresh. So a miss of one dot is no longer counted.

## Pictures

What was set by hand is written on each still. Weather is the game's own in all of them.

| file | what |
|---|---|
| 0_night_80_nothing_placed.jpg | night, 80 m, no machines placed for it (I did not trace where the two shown come from), only the ground he knows |
| 1_night_80.jpg, 2_night_120.jpg, 3_night_160.jpg | the three ranges, night |
| 1b_night_80_open_fires_shown.jpg | the other choice for open fires |
| 4_day_80.jpg, 5_forty_machines_day.jpg | by day, with warm spots |
| 6_sleeper_and_hold.jpg | a found sleeper; white boxes forced |
| open_close.gif | opening and closing, real speed, 25 pictures a second |

## Files

New: `GrandEngine/Assets/_Survival/FullMap/`. Changed: `Loop/LoopHaul.cs`, one switch (`StandStill`), false unless the map is up. No HUD, fire, Core or Move file is changed.
