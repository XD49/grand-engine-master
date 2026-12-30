# Crash site as a place kind (plan, no code)

Coder 3, 30 Dec 2026. The director's rulings: nothing is placed by hand any more; the first crash site stays where the player starts; other crash sites exist, some cold with no fire, and follow their own rule.

Line numbers: **T** = the trunk's code (today's wreck). **R** = the rebuild (`survival/crash-rebuild-clean`, switch OFF). Files are in `GrandEngine/Assets/_Survival/CrashWatch/` unless a folder is given.

## Weak points first

- The crash code knows ONE site. `CrashLayout.Current` (R, CrashLayout.cs:82), the wreck's root, its fires and his wake place are single fields. Making them a list is most of the work.
- This stands on the rebuild. Today's wreck is one fixed model and cannot be varied by rows. So nothing here can be played before the rebuild is on.
- The rebuild is not free of hand places either. Its wreck, fires, berms and lane come from rules, but the ammo cases, the bodies and the patrol's routes are still the old plan's points, carried over.
- Every site cuts the land. The land's stamps have one box round all of them (`Terrain/LandStamps.cs:81`), one snow grid (:74) and one set of torn-earth numbers (:63, :72). With sites kilometres apart that box covers most of the world, so every height reading walks through every stamp. It needs a small box per site, or making the land gets slower. Not measured.
- A wreck far off on a clear day may pop in when he comes near. I have not tested a hull standing on the far land.

## 1. What is set by fixed spots today

| What | Where | How it is fixed |
|---|---|---|
| The site | T CrashWatchRig.cs:253, 2060 | The night scene's start point. Ten seeds are refused because that point is bad there (:202) |
| Wreck parts | T CrashWatchRig.cs:447-478 | One model, `CrashSite_v02`, all parts in fixed places; only its turn varies |
| Banks of earth and snow | T same model, parts `BERM_`, `COL_BERM_` (:451, :507) | Modelled in place |
| Fires | T CrashWatchSettings.cs:95-106 | Nine points in plan metres. The model's own eight points and the plan's (CrashWatchRig.cs:597) are fitted to each other |
| Bodies, locker | T CrashWatchSettings.cs:138-145 | Eight points in plan metres, each with what it holds |
| Ammo cases | T CrashWatchSettings.cs:146-150, laid at CrashWatchPatrol.cs:100-112 | Five points in plan metres |
| Patrol's arrival | T CrashWatchPatrol.cs:53-58, CrashWatchOwnJob.cs:132-134 | Three routes in plan metres |
| First sleepers | T CrashWatchSleepers.cs:29, `Resources/CrashWatch/first_sleepers.txt` | A list per seed, measured from the crash |
| Axe | T CrashWatchRig.cs:1934 | A marker in the model, then moved near him |
| Rifle | T CrashWatchPatrol.cs:14, CrashWatchRifleSight.cs | Tied to the wake place |
| Metal, cloth, powder, plates | T CraftSlice.cs:125-145 | Already by seed, but always round this one hull; counts are settings, not rows |
| Cover rocks | T CrashWatchRocks.cs:97 | Already by seed, round the start point |

Already rules on the rebuild: the site's place and turn and which pieces lie where (R CrashLayout.cs:179, 234), the fires (`crash_fires.csv`), berms (`berms.csv`) and the felled lane (`crash_lanes.csv`).

## 2. One builder, fed by rows

**`crash_kinds.csv`**, one row per variant:

| id | wake | pieces | fires | berms | buried_share | soot | holds |
|---|---|---|---|---|---|---|---|
| first | yes | 3 hulls + parts | first | site | 0 | 1 | first |
| cold | no | 1 to 3 hulls + parts | none | site | 0.2 | 0.3 | cold |
| buried | no | 1 or 2 hulls | none | old | 0.6 | 0 | buried |
| burning | no | 1 to 3 hulls + parts | wild | site | 0 | 1 | cold |

The numbers are stand-ins for the director. `wake` is the only column that makes the first site special: his place in the Nose, the start fire, the wood pile.

**`crash_holds.csv`**: kind, thing (its id in `things.csv`), least, most, where (in a hull / by a hull / in the field), nearest and furthest metres. The rows for `first` are the approved tier 1 list. Bodies, ammo cases, axe, rifle, metal, cloth and powder all become rows, and every hand-set point in section 1 goes. Each thing is laid on dry, reachable ground by one shared check.

**Existing tables** get one more column, `set`, so a kind names the fires and berms it uses.

**The builder** makes a `CrashSite` object: kind, place, turn, its own seed, layout, pieces, fires, contents. The rig holds a list of them. The first site is number 0 in that list and keeps today's seed numbers, so the rebuild's first site must come out the same to the millimetre. That is the gate for the change.

## 3. Placing the other sites

**`crash_places.csv`**, one row per biome and kind: biome, kind, least, most, apart_m, from_first_m, slope_deg, even_m. The first site is the row `start, first, 1, 1`.

- The seed moves the places. The least count is guaranteed on every seed, as he ruled for biomes: no luck about whether something exists.
- Method: as Coder 4's boxes do it. One candidate per 50 m square, sorted by the seed, taken if the biome, slope and spacing fit. Then the crash's own tests: every piece dry, 10 m from water, all pieces reachable on foot, ground even enough.
- If the least cannot be met, the spacing is loosened first, and the log says so. The dry and reachable tests are never loosened.
- Order in the making of a world: bare land, biomes, crash sites, their cuts, then boxes, trees and rocks, which keep off the sites.
- Stand-in counts: 2 in the dead tree forest, 1 in each other biome, 1,200 m apart, 800 m from the first. Fixed counts, not a chance.
- A site gets bodies only when he is near, as the boxes do. Its cut in the land is there from the start.

**The save must keep:** the list of sites (id, kind, place, turn, seed), written whole at the first save. This is the office's "pinned" layer, so an update never moves a wreck. Also what was taken, plates cut, and any fire he lit there. The list must be read BEFORE the land is made, because the cuts depend on it.

## 4. The patrol and the Watcher at another site

- **Cold or buried: nobody comes.** There is no heat, light or noise, so there is no signal. It is quiet until he makes it loud.
- **He lights a fire, fires a shot or uses a lamp there:** the same signal as anywhere, and the same patrol behaviour: come, circle, sweep, look into openings. No rule of its own.
- **Burning:** its fires are signals, so machines may be there before him.
- What must change: the search reads one wreck (CrashWatchPatrolSearch.cs:58, branch `survival/patrol-search-trunk`) and arrivals use the three hand-set routes. Both must ask the nearest site for its hulls and openings, and come in from a point the land gives.
- Still missing: today a patrol only exists near the first site. At a far site one must come from somewhere. I would bring it from outside his sight, as the first one does.
- **The Watcher** does nothing about a wreck. It sees HIM there by the same sight rule as everywhere. Its resting beam points at the first site today (T CrashWatchRig.cs:2252); I would leave that alone.

**The list of places the patrol reads** (asked for by the office, 30 Dec). Today CrashWatchOwnJob.cs:79-84 asks only at the first site's crash fires and its one hull fire. In its place the rig gives one list, `CrashWatchRig.Places`:

| Field | What it is |
|---|---|
| Site | the site's number; 0 = the first |
| Kind | crash fire, hull fire, hull, opening |
| At | the point in the world |
| Name | the row it came from (F7, Nose), for the log |
| Out | which way an opening faces; empty for the rest |

- **Who fills it:** the crash builder, once per site, when the site is laid. It takes a site's entries out and puts them in again when the site is laid anew. Nobody else writes to it.
- **What it says:** where a thing CAN burn or be looked into. Whether a fire burns there now, and how hot, comes from the office's signals list, never from this one.
- **Who reads it:** the office's signals step reads the two fire kinds. The patrol's search reads hulls and openings, for the site nearest to the signal.
- **A cold or buried site** adds hulls and openings but no fires. A fire he lights himself is a signal like any other and needs no entry here.
- **With one site** the fire entries are the same points in the same order as today, so the patrol must play the same. A second site adds entries, not code.
- It can be built before step A, on the trunk, with the first site only.

## 5. Hours and clashes

My own working time, Unity runs included. The runs are most of it.

| Step | Hours |
|---|---|
| A. The rig holds a list of sites; the first comes out the same | 3 to 4 |
| B. Contents as rows; hand-set points gone | 2 to 3 |
| C. Land: a box, snow grid and torn earth per site | 1 to 2 |
| D. Placing by biome, 20-seed count, map sheet | 2 |
| E. Cold and buried kinds, with stills | 2 |
| F. Patrol asks the nearest site | 1 to 2 |
| **Sum** | **11 to 15** |

Not in it: the save (the office's store must exist first), burning sites, any new model from Art.

| Clash | File | Whose |
|---|---|---|
| Boxes keep off ONE crash point; they need the list | `Camp/BoxSites.cs` (branch `survival/box-loot-1`), column `crash_m` in `box_biomes.csv`; `LoopScene/World/CrashPlace.cs` | Coder 4 |
| Biome names differ: `dead_tree_forest` in the box table, `dead_forest` in my `biome_weather.csv` | I change mine | Coder 3 |
| Fires and shots move to the office's signals list | `Signals/Signals.cs`, my CrashWatchOwnJob.cs (branch `office/signals-1`) | Office |
| Site ids and the pinned list; the list must load before the land | `reports/office/kept-changes-1/KEPT-CHANGES-DESIGN.md`, sections 1 and 2 (branch `office/kept-changes-design-1`) | Office |
| Contents need thing ids | `Tables/things.csv` | Office; I would only add rows if allowed |
| Boxes per site in the land's stamps | `Terrain/LandStamps.cs` | Granted to me for stamps; Coder 4 should know |
| The cold's zero height reads one crash (`TerrainGen.CrashAt`, :180) | stays the first site's; no change | none |

## Questions for the director

1. **Are burning sites wanted at all?** The first wreck's fires die within 6 to 11 game hours. Another site that fell the same night is cold before he can reach it. My pick: all others cold or buried for now. A burning one comes later as an event: something falls while he plays, and he sees the smoke.
2. **What is a second site for?** My pick: more metal and powder than the forest gives, and one good find, so it is worth a day's walk.
3. **How many?** My pick: the stand-in counts above, then judged on the map sheet.

## Order

After the rebuild is on. Step A first and alone, because everything else rests on it.
