# patrol-player-2: the patrol goes by the player, on top of map-read-1

Switch: `patrol.by_player`, OFF. It works only with `crash.patrol_search` on.
**State: compiled outside Unity, NOT run. Nothing here is proven yet.**

## What is new against office/patrol-by-player-1
- The rule's own map moves use the spread reading of map-read-1 (`enemy.map_read_ms`), so a move no longer stops the game for one whole reading.
- The checks below.

## How often the patrol moves the machines' map (read from the code)
The map does not follow him. The place they search is taken once, when a patrol is made.
- A night is 10 real minutes and has at most 3 visits.
- One visit moves the map once to what drew them and once back to the wreck. It moves once more if they go on to a building over 20 m away.
- So 6 moves in a 10 minute walk, 9 at most when nothing happens.
- On top: 1 for each time they find him, lose him and search over 20 m from the map's middle, or hear a shot that far off; 2 for each sleeper he passes within 90 m.
- One move is about 0.3 to 0.43 s of work, spread at 1 ms a frame, so about 5 to 11 s until the new map is there. Until then machines off the map walk straight, as before.

## Checks, ready to run
| check | what it asks |
|---|---|
| `HudGate.NoEnemy -hoPart places` | Near and far from the wreck and at a sleeper, with and without a fire: a patrol is made out of his sight, goes to him or his fire, is heard from a machine, and the map is there. Last, a fire on a sleeper's own place: the raid still comes |
| the same with the switch off | They go to the wreck, and none is made while he is at a sleeper: as today |
| `HudGate.NoEnemy -hoPart walk` | One night on foot, 10 minutes, no fire, no light: at least 2 visits, at least one within 30 m. It counts the map moves |
| `CwProbe -cw38 -cwPSearch fire, steel, break` | The wreck checks, with the switch on |
| `CwProbe -cw29 -cw19` | The raid at a sleeper, with the switch on. One line changed: with a patrol out the map may lie round what it searches |
| `CwProbe -cw39 -cw19`, `PatrolSightCheck` | Sound, and his sight numbers: 35 and 18 m outside, 20 and 10 m in the forest |

`-hoSeed n` picks the seed, `-mySwitches file` the rows.
