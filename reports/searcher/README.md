# SEARCHER-1: the flying searcher (a test)

Switch `watch.searcher`, OFF by default. Off is the Watcher on the summit as before.
On, one big flying machine searches the dead forest with a light. The summit's eye, beam and glow are off.

## How to play

1. Write these rows in `GrandEngine/my-switches.csv`:
   - `watch.searcher,1`
   - `land.biomes_by_land,1`
   - `land.start_low,1`
2. Press Play. The last two rows give seed 1 its dead forest and the new start in it.
3. **Delete** is a test flash. It uses up no flashbang.

## What it does

| | |
|---|---|
| Top speed | 4.52 m/s (1.3 x his fastest sprint on packed ground, 3.48) |
| His run in the forest's own snow | about 3.05 m/s |
| Time to top speed | 6 s |
| Body turns / lamp turns | 15 / 40 degrees a second |
| Up and down | 2 m/s at the most; about 14 s to come down on him |
| Height over the treetops | 20 m searching, 8 m when it has found him |
| Flash | it searches nowhere for 15 s (10 blind, then 5 still). Running, he was free after 50 s, about 149 m away. Standing still, he was found again after 18 s |
| To shoot it down | 180 rounds of 10 = 4 magazines; it drops one lens; a new one comes after 5 minutes |
| A fire under it when low | wood burns away about 2.6 times as fast instead of 1.3; from 24 m to the side nothing changes |

## Rows

All are `searcher.*` at the end of `numbers.csv`. All are stand-ins except `speed_x` and `health`, which were ordered.

- Flight: `high_m` `low_m` `size_m` `speed_x` `gather_s` `turn_deg_s` `climb_ms`
- Light: `lamp_deg_s` `lamp_reach` `light_m` `light_slant` `sway_m` `sway_s` `seen_s`
- Flash and hiding: `flash_s` `flash_stay_s` `hide_frees_x`
- Coming and going: `reach_m` `start_m` `health` `back_s` `drop_n`
- Wind, snow, sound: `wash_ms` `blown_snow_x` `sound_x`

## Co-op

- **World state:** the machine: its id `searcher/<seed>/<number>`, place, health, up or down, when the next one comes.
- **Per player:** how long each one has been seen. It hunts the nearest living player of the list.
- **Damage:** only through `IHit.Hit`, the path every other target uses.
- **Not co-op ready:** what comes after it has found someone (the gaze, wanted, the raid) still knows one player, as it does for the Watcher.

## Openings in others' code, empty while the switch is off

- `WatchGaze/GazeHosts.cs`: the interface `IGazeMover`.
- `WatchGaze/GazeRig.cs`: `MakeHost` and its reset; `Call`; the sight line ends at a near eye; the host's choice in `Update`; the end of `Blind`; how `Wanted` falls; `lm.Light`; `Turn`.
- `WatchBeam/WatchBeamRig.cs`: `Near` and its reset; one line that sets the shader; one line in `Aim`.
- `WatchBeam/WatchBeamLight.shader`: the variant `WB_NEAR`, a cone that begins at the lamp.

## Weak points

- Body and sounds are stand-ins. The crash is quieter than the flight.
- In its light a brown log goes nearly white by day, as in the Watcher's light. The light's strength is untouched.
- The cold does not feel its wind. That needs wind by place in `Snow/SnowRig.cs`.
- Blown snow is only seen. The snow's depth does not change.
- A rise in the land can bring it lower over the trees ahead of it than 20 m. It climbs slowly.
- A save does not keep it.
- Shot down, it ends the raid, and no raid can come until the next one is there.
- Falling, it hurts nobody.
- A second flash works only after the gaze's own rest of 20 s.
- Once he is found, hiding alone never frees him (`hide_frees_x` 0). That is how I read "only the flashbang shakes it".
- Checked on seed 1 only, by a bot. Whether it is fun is for the director.

## It blows the ground snow (an opening, nobody listens yet)

Each searcher keeps one record in the world's list `GE.Survival.Core.LocalWinds.All` (Core/LocalWinds.cs): its Id, where it is, the rim (6 m), the wind along the ground at the rim, its height over the ground. The record is there while it blows and gone when it is shot down, taken away or switched off.

- The wind: 16 m/s up to 22 m over the ground, less above (`searcher.snow_wind_ms`, `searcher.snow_full_m`). The searcher lowers it itself; a reader does not do it again.
- The snow's wall at the rim: full up to 22 m, lowest from 45 m on (`searcher.snow_low_m`). `LocalWind.Low` gives 1 to 0 between them.
- Fires still read their own number (`searcher.wash_ms`, 11): the director is asked whether they may read this one.
- `LocalWinds.Over(place)` = all local winds together at a place in the open. The world's own wind and the walls are not in it.

`SnowRig.LookWalls` is the second list of blockers: what stops the wind he sees and not the cold (floors, roofs, debris). Nobody fills it yet.

## It hears heavy shooting (`watch.searcher_hears`, off; needs `watch.searcher`)

- The noise of a place is counted in rifle shots: a shot 1, a blast 10. It loses 0.4 a second. At 40 (`hear_calls_at_shots`) the searcher is called: round 42 of one magazine held down.
- It flies to the newest shot of that place, searches round it for 90 s within 80 m.
- If it found nobody it turns away once, and for 180 s (`hear_rest_s`) its rounds are round a place at least 180 m from the nearest player. New noise still calls it. Then its rounds are near him again, as in SEARCHER-1.
- While it is called, 10 more shots move it to the newer place.
- The axe, a falling tree and running are never asked about.
- The count belongs to the place. Every gun in the world adds to it.
- While it has found somebody nothing is counted, so the fight itself does not call it back.
- A bursting round counts as its shot only (`hear_blast_m`).
- He can tell it is coming by its own engine, louder from its side. No new sound was made.

Weak points:

- In the rest it is told nothing of him: if he walks after it, it can find him.
- One magazine held down is enough, so an ordinary patrol fight can call it.
- It hears a shot at any distance; `hear_far_m` can shorten that.
- A blast's place is where it goes off, not where he stands. A core's blast counts too.
- While it lies shot down it hears nothing.
- A save does not keep the noise.
- Two players' guns were not tried, only read in the code.

## The check

`-executeMethod GE.Survival.Searcher.EditorTools.SearcherGate.RunAndQuit -seaOut <folder> [-seaOff | -seaClip | -seaHear] -mySwitches <csv>`
