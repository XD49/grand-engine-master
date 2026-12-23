# SND-VEH-1: engines for the four test vehicles, and the sledge

Sound Designer, 24 Dec 2026. For the director, the Checker and Coder 4. Vehicles from `origin/coder4/veh-1` and `SYS-VEHICLE-1.md`.
19 clips and 1 demo in `ArtSource/Sound/snd_veh_1/`.
**Version 2, after the Checker's note.** All four starts are now 5.0 s, the warm start time. Two sources are replaced: one had people talking in it, one was built in music software.

**Hear this first:** `demo_vehicles.wav` (89 s). Each vehicle starts, idles, pulls and stops.

| At | Vehicle |
|---|---|
| 0:01 | Light scout |
| 0:21 | Sledge hauler. Sledge on firm snow from 0:28, on loose snow from 0:34 |
| 0:46 | Heavy crawler |
| 1:07 | Wheeled truck |

## Cons first

1. **Nobody has listened to these.** I checked shape, level and joins only.
2. **Two of the four are not steam.** The hauler and the crawler are real steam engines. The scout is an old tractor and the truck is an old lorry. I put a wood fire under them, but they are oil or petrol engines. A lorry on wood gas would sound close to this. That is my excuse, not a fact I checked.
3. **The crawler idle repeats.** It is one real steam beat, 3.46 s long, played three times over a deeper bed that does not repeat inside the loop.
4. **The loops are 6 to 12 s.** On a long drive he will learn them. The changing pitch hides it only partly.
5. **The hauler was recorded driving past at a show.** I evened out the level. Some change of tone may be left.
6. **The crawler's load loop comes from a museum recording.** I saw no voices in it, but I have not heard it.
7. **The truck and the scout start fast.** They sound like a starter or a crank, not like a boiler. The 25 s cold start needs the fire sound before it (see wiring).
8. **The sledge has no knock of logs.** It only scrapes. The runners are a sled and a plastic sled on snow, slowed down.
9. **One version of each.** Two scouts side by side will sound the same. Different pitch helps.
10. **The idles are weak against a blizzard.** The scout's idle is about level with it. All load loops win clearly. See the table.

## The clips

Mono, 44.1 kHz.

| Vehicle | Start | Idle loop | Load loop | Stop | Character |
|---|---|---|---|---|---|
| **Light scout** | `veh_scout_start_01`, 5.0 s | `veh_scout_idle_loop_01`, 6.3 s | `veh_scout_load_loop_01`, 6.0 s | `veh_scout_stop_01`, 6.0 s | Small, rattling, about to fall apart |
| **Sledge hauler** | `veh_hauler_start_01`, 5.0 s | `veh_hauler_idle_loop_01`, 7.8 s | `veh_hauler_load_loop_01`, 6.2 s | `veh_hauler_stop_01`, 5.8 s | Steam. Firebox door, hiss, then puffs that get closer together |
| **Heavy crawler** | `veh_crawler_start_01`, 5.0 s | `veh_crawler_idle_loop_01`, 10.4 s | `veh_crawler_load_loop_01`, 11.8 s | `veh_crawler_stop_01`, 7.6 s | Big, slow steam. Each beat is a blow. Sighs out when it stops |
| **Wheeled truck** | `veh_truck_start_01`, 5.0 s | `veh_truck_idle_loop_01`, 9.7 s | `veh_truck_load_loop_01`, 7.3 s | `veh_truck_stop_01`, 7.7 s | Heavy lorry. Growls under load, sputters out |

| Clip | Length | Use |
|---|---|---|
| `sledge_drag_firm_loop_01` | 6.0 s | Runners on firm snow. A dry scrape |
| `sledge_drag_loose_loop_01` | 8.0 s | Runners in loose snow. A dull, soft push |
| `veh_tracks_loop_01` | 2.6 s | **Not ordered.** Track links, for the scout and the crawler. Without it they slide silently |

**The loops are cut exact.** Each is joined on the same point of the engine's beat, so the rhythm does not trip. There is no stray end piece.

## Wiring, for Coder 4

There is no sound code on the vehicles yet. Names below are fields in `VehicleBody`.

**Missing code, needed first:**
- **Engine on and off.** `VehicleBody` has neither, so nothing can trigger a start or a stop clip.
- **Cold or warm engine.** It decides between the 25 s and the 5 s start.
- **A one-shot without pitch change.** `Sfx` shifts every one-shot by up to 6%, so the start clip will not meet the idle loop in pitch. SND-STATE-1 needs the same change.

1. **`Sfx.SetLoop` sets volume and place, not pitch.** Set `.pitch` on the `AudioSource` that `Sfx.Loop` returns.
2. **How hard it works:** `work = max(|Throttle|, |Speed| / top speed * 0.5)`. Smooth it over 0.4 s.
3. **Both engine loops run all the time while it is on.** Fade between them, equal power: idle `cos(work * 90 deg)`, load `sin(work * 90 deg)`.
4. **Pitch, both loops:** 0.9 at a standstill, 1.15 at top speed. Play the start and stop clips at 0.9 too, so they meet the loop.
5. **Uphill or towing:** load up to full, pitch down by 0.1. A heavy pull sounds slower, not faster.
6. **`Spinning`:** pitch up by 0.15 over 0.3 s. He hears the grip go before he sees it.
7. **Start:** play the start clip. Fade the idle loop in over its last 0.7 s.
8. **Cold start, 25 s:** play `fire_small_loop` at 0.5, growing, for the first 18 to 20 s. Then the start clip, so it ends at 25 s. Warm or oil, 5 s: the start clip alone. At pitch 0.9 it lasts 5.6 s, so the idle takes over in its fade.
9. **Stop:** fade both loops out over 0.3 s and play the stop clip. `Parked` alone is not "off": a parked engine may still idle.
10. **Tracks:** volume from 0 to 0.4 and pitch 0.6 to 1.1 with `|Speed|`. Silent below 0.3 m/s. Crawler pitch 0.2 lower.
11. **Sledge:** on the towed sled, from its own `Speed`. Volume 0 to 0.8 over 0 to 4 m/s, pitch 0.8 to 1.05. Fade firm to loose by its `LooseNow`, over 0.3 s. Silent below 0.2 m/s.
12. **Sledge on ice or rock:** no clip made. Use firm at half volume for now.
13. **Distance:** `Sfx` is silent past 45 m. I propose 90 m for the crawler and 60 m for the others, for the player's ears only. In the rules machines hunt an engine by its heat, not its noise.

**Volumes to start with** (load loop): scout 0.6, hauler 0.7, crawler 1.0, truck 0.8. Idle at 0.8 of that.

## Loudness against a blizzard

Decibels over the blizzard bed at 0.5, whole loop, at the volumes above.

| Clip | Volume | 60-200 Hz | 200-600 | 600-2k | 2-8k |
|---|---|---|---|---|---|
| `veh_scout_idle_loop_01` | 0.48 | -2 | +3 | 0 | -1 |
| `veh_scout_load_loop_01` | 0.60 | 0 | +7 | +12 | +9 |
| `veh_hauler_idle_loop_01` | 0.56 | -4 | -1 | +3 | +7 |
| `veh_hauler_load_loop_01` | 0.70 | -1 | +5 | +11 | +19 |
| `veh_crawler_idle_loop_01` | 0.80 | -1 | +3 | +6 | +13 |
| `veh_crawler_load_loop_01` | 1.00 | +9 | +13 | +18 | +23 |
| `veh_truck_idle_loop_01` | 0.64 | -1 | +7 | +12 | +11 |
| `veh_truck_load_loop_01` | 0.80 | +8 | +12 | +17 | +18 |

## Sources

All CC0. Each page was opened today and says so. No synthesis: cutting, joining, slowing, filtering and layering only.

| Freesound | Title, by | Used in |
|---|---|---|
| 637890 | tractor old throaty rattly, kyles | scout, all four |
| 407391 | Passing Steam Traction Engine 2, mike_stranks | hauler, all four; crawler load |
| 206088 | Steam Tractor (early 1900s), Bansemer | crawler, all four |
| 675308 | S24-07 Old steam engine train idling, craigsmith | crawler start, idle, stop |
| 487161 | R19-48 Old Large Truck Start Idle Out, craigsmith | truck idle |
| 438085 | G14-16 Old Truck with Sputtering Idle, craigsmith | truck start, load, stop |
| 513337 | Stove door1, babuhr | scout start |
| 112843 | metal_door_boiler_01, xdrav | hauler start |
| 209460 | close stove door, fkurz | crawler start |
| 493558 | steam_safety_valve, Engineer_815 | hauler and crawler start and stop |
| 624429 | closed_wood_stove_heating_up_01, wwstudioswastaken | hauler and crawler stop |
| 849062 | tracks moving, christerljung | tracks |
| 450847 | sled inuit drag across snow, kyles | sledge, firm and loose |
| 718116 | plastic toy sled pulled 002, ilmari_freesound | sledge, firm |
| 845998 | Drag Branch On Crunchy Snow, Dakenber | sledge, loose |

The fire under every engine is our own `fire_big_loop` (OpenGameArt, CC0, in `placeholder_12-18/sources.md`).

**Turned down:** 460783 "boiler room" has people talking. 539514 "Clicking Engine Cooldown" was built in music software. 558259 "Steam engine" is a person's mouth noises. 379883 "Forwarding tracks" is music software. 692937 "Victorian fire engine" is a finished scene with a siren.

## Measurements

From the saved files. "Fastest rise" for a loop is only its first sample, so ignore it there.

| File | Seconds | Peak | RMS | Centre | Below 200 Hz | Above 3 kHz | Fastest rise in 10 ms | Gap at the loop |
|---|---|---|---|---|---|---|---|---|
| `sledge_drag_firm_loop_01` | 6.000 | 0.50 | 0.103 | 737 Hz | 8% | 2% | 33 dB | 0.003 |
| `sledge_drag_loose_loop_01` | 8.000 | 0.42 | 0.111 | 496 Hz | 17% | 0% | 35 dB | 0.000 |
| `veh_crawler_idle_loop_01` | 10.377 | 0.50 | 0.087 | 827 Hz | 26% | 5% | 39 dB | 0.038 |
| `veh_crawler_load_loop_01` | 11.783 | 0.65 | 0.224 | 1065 Hz | 30% | 8% | 32 dB | 0.037 |
| `veh_crawler_start_01` | 5.000 | 0.71 | 0.170 | 981 Hz | 22% | 9% | 38 dB | - |
| `veh_crawler_stop_01` | 7.600 | 0.60 | 0.121 | 1111 Hz | 29% | 12% | 22 dB | - |
| `veh_hauler_idle_loop_01` | 7.768 | 0.45 | 0.095 | 684 Hz | 34% | 1% | 29 dB | 0.005 |
| `veh_hauler_load_loop_01` | 6.187 | 0.60 | 0.162 | 1273 Hz | 17% | 10% | 35 dB | 0.044 |
| `veh_hauler_start_01` | 5.000 | 0.65 | 0.136 | 1022 Hz | 24% | 8% | 34 dB | - |
| `veh_hauler_stop_01` | 5.812 | 0.55 | 0.110 | 1239 Hz | 20% | 12% | 40 dB | - |
| `veh_scout_idle_loop_01` | 6.295 | 0.45 | 0.146 | 363 Hz | 35% | 0% | 35 dB | 0.011 |
| `veh_scout_load_loop_01` | 6.023 | 0.55 | 0.206 | 587 Hz | 16% | 0% | 34 dB | 0.009 |
| `veh_scout_start_01` | 5.000 | 0.65 | 0.184 | 686 Hz | 12% | 1% | 29 dB | - |
| `veh_scout_stop_01` | 6.000 | 0.55 | 0.131 | 541 Hz | 18% | 0% | 26 dB | - |
| `veh_tracks_loop_01` | 2.570 | 0.50 | 0.148 | 851 Hz | 13% | 0% | 33 dB | 0.006 |
| `veh_truck_idle_loop_01` | 9.673 | 0.45 | 0.162 | 713 Hz | 13% | 1% | 35 dB | 0.006 |
| `veh_truck_load_loop_01` | 7.264 | 0.60 | 0.287 | 643 Hz | 26% | 1% | 37 dB | 0.068 |
| `veh_truck_start_01` | 5.000 | 0.65 | 0.229 | 693 Hz | 27% | 2% | 16 dB | - |
| `veh_truck_stop_01` | 7.674 | 0.55 | 0.152 | 615 Hz | 40% | 2% | 22 dB | - |

**The joins.** Level in the 50 ms windows across the join, against the normal range of the same loop:

| Loop | At the join, dB | Normal range, dB |
|---|---|---|
| `sledge_drag_firm_loop_01` | 6.000 | 0.50 | 0.103 | 737 Hz | 8% | 2% | 33 dB | 0.003 |
| `sledge_drag_loose_loop_01` | 8.000 | 0.42 | 0.111 | 496 Hz | 17% | 0% | 35 dB | 0.000 |
| `veh_crawler_idle_loop_01` | 10.377 | 0.50 | 0.087 | 827 Hz | 26% | 5% | 39 dB | 0.038 |
| `veh_crawler_load_loop_01` | 11.783 | 0.65 | 0.224 | 1065 Hz | 30% | 8% | 32 dB | 0.037 |
| `veh_hauler_idle_loop_01` | 7.768 | 0.45 | 0.095 | 684 Hz | 34% | 1% | 29 dB | 0.005 |
| `veh_hauler_load_loop_01` | 6.187 | 0.60 | 0.162 | 1273 Hz | 17% | 10% | 35 dB | 0.044 |
| `veh_scout_idle_loop_01` | 6.295 | 0.45 | 0.146 | 363 Hz | 35% | 0% | 35 dB | 0.011 |
| `veh_scout_load_loop_01` | 6.023 | 0.55 | 0.206 | 587 Hz | 16% | 0% | 34 dB | 0.009 |
| `veh_tracks_loop_01` | 2.570 | 0.50 | 0.148 | 851 Hz | 13% | 0% | 33 dB | 0.006 |
| `veh_truck_idle_loop_01` | 9.673 | 0.45 | 0.162 | 713 Hz | 13% | 1% | 35 dB | 0.006 |
| `veh_truck_load_loop_01` | 7.264 | 0.60 | 0.287 | 643 Hz | 26% | 1% | 37 dB | 0.068 |

The crawler idle is loud at the join because its steam beat falls exactly there.

## Not verified

- Not listened to by anybody.
- Not in the game. I did not open Unity or change the vehicle code.
- Volumes, pitches and distances are starting values.
- Not tested against the blizzard. The numbers above are sums from the files.
