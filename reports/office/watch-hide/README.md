# A storm and trees hide him from the Watcher (29 December 2026)

**In a storm, or among three trees, the Watcher sees him only poorly: it cannot lock on, and he is free after about a minute.** It is behind `watch.poor_sight`, OFF. With it off nothing changes. How to turn it on: `reports/gate/SWITCHES.md`.

It works only where the Watcher's gaze itself is on (`WatchGazeSettings`, off today).

## The rule

- **A storm** is blizzard weather with a wind of its own of 10 m/s or more (`watch.hide_storm_wind_ms`, office stand-in). An ordinary night is a blizzard by name, but has 6 m/s, so it does not hide him.
- **Its own wind** is the wind before the crash zone calms it. A storm hides him in the crash zone too, where the wind at him is only 2 m/s.
- **Trees:** 3 standing within 6 m of him (`watch.hide_trees_n`, `watch.hide_trees_m`, office stand-ins). A felled tree does not count, and a stump lower than 1.5 m hides nobody (`watch.hide_tree_min_m`, office stand-in).
- **Fog alone never hides him** (the director, 25 December).

## Proven (seed 1, one run, no window: `gate.txt`)

- **OFF is today:** nothing is made, and the gaze's hook is empty.
- **A real storm hides him:** 15 m/s before nightfall, and a night wind of 12 m/s in the crash zone, where only 2 m/s reaches him. The Watcher never locks on, and he is free after 60 s.
- **An ordinary night does not hide him** (22:36). The Watcher locks on and he stays wanted. With the wind limit at 0, the same night does hide him, so the wind decides.
- **Calm weather, a snowfall and thick fog do not hide him.** The calm and storm checks before nightfall ran at 20:04 (dusk), not at noon.
- **Trees:** two do not hide him, three do, and he is free after 60 s. With one of the three felled he is in plain sight again.
- **Stumps:** two trees and three stumps of 0.6 m do not hide him.
- **The check can fail:** with the rule broken on purpose, 7 checks fail (`gate_red.txt`).

## Proven in home's dead tree forest (30 December, seed 1, one run: `forest.txt`)

The forest is not in `survival/trunk-next` yet. I merged home's `survival/land-soot-1` (`0355791a9`) with this branch on the office PC only and ran the check there, with the forest switched on by the check. That merge is not pushed.

- **The forest hides him where it is thick enough.** He was put at 32 places: 11 had trees near, and he was hidden at 8 of those 11. Within 6 m stood 2 trees at the least, 4 in the middle, 10 at the most. At 1 place only the stumps would have made three.
- **Among 3 of its trees**, 130 m from where he woke, the Watcher never locks on and he is free after 60 s. With the switch off, at the same place, it locks on and he stays wanted.
- **He can cut his cover away:** with all but one felled he is in plain sight, and the forest does not put them back.
- **The burnt trees where he wakes do not hide him.**
- **The check can fail:** with the rule broken on purpose, 3 checks fail (`forest_red.txt`).

## Two weather findings, for whoever takes storms later

No weather code was changed. Paths are under `GrandEngine/Assets/_Survival`.

1. **Every night is "blizzard" from about 3 minutes after dusk.** `FireScene/Night/NightScene.cs:169` sets it. The kind is `nightKind` and the wait `duskCalmMin`, in `FireScene/Night/NightSettings.cs:26-29`. The wind is `world.wind_night_ms` (6), which the crash zone lowers to `zone.start.wind_night_ms` (2) in `CrashWatch/CrashWatchRig.cs:1762-1768`. Code that asks only "is it a blizzard?" gets yes on every night.
2. **No storm can come by itself today.**
   - The weather simulation (`Weather/WeatherSim.cs`) makes storms, but no scene runs it. Only its own tests create one, and nothing sets `WeatherSim.Live` (`WeatherSim.cs:132`).
   - A blizzard started by day is put back to the day's weather at once, in `FireScene/Night/NightScene.cs:174`. That line leaves other kinds alone, but the night's own kind is a blizzard, so it takes a day blizzard for one of its own.

So the only storm possible today is a night with `world.wind_night_ms` at 10 or more.

## Not proven

- **Trees on today's land.** The land has no place with 3 trees within 6 m (the closest three stand within 8.5 m), so trees hide him nowhere until the dead forest is in. The ordinary check plants its own.
- **The forest in the real trunk.** The forest check (`-hideForest -cwForest`) must be run again once the forest is in `survival/trunk-next`. In the trial merge 22 hauler files (10 models, 12 textures) were missing, because they are not on the server. All the forest's own files were there.
- **How it feels.** No window was open.

## What the director should look at

- Is about a minute the right time to be free?
- Can he tell that the storm or the trees are hiding him?
