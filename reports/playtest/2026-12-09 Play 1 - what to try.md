# Play 1 (Wed 9 Dec) - what to try

Written by Coder 1 after two test plays this morning (PLAY-0). Plain words, in the order you meet things.

## Keys

| Key | Does |
|---|---|
| W A S D | walk; Shift = run |
| Mouse | look (third person) |
| Hold right mouse | mine ore or coal when you face a seam; aim when the gun is out |
| Left mouse | fire (while aiming) |
| H | put the gun away / take it out |
| B | build view and back (lands you at the near third-person camera) |
| Mouse wheel | zoom the third-person camera; wheel out past the last step glides into the build view |
| Hold E | repair a ruin (6 s), relight the home fire, open/use things |
| Hold E at the bunk | sleep = save (stand on the bunk's open side, not the home-fire side) |

## Try this, in order

1. **Wake at the bunk.** Look around. Snow, dusk, the home fire next to you.
2. **Walk out to the iron field** (about 90 m south, straight down). Watch the warmth bar: it lasts about 1.5 min outside. One trip is fine; standing around at the field is not.
3. **Mine with right mouse** until the sack says 10/10. Walk home.
4. **Empty the sack into the hopper**: just stand close to it (within about 2.5 m). Its hint does not say this yet.
5. **Get coal from the small coal seam** (east of the iron), and put it into the smelter by hand. 10 ore + coal gives 10 bars in about 35 s.
6. **Wheel out to the build view and back.** Press B in the build view to come back.
7. **The first raid** comes at minute 12 or later. A far call sounds **20 s before**, then a horn from the raid's side **10 s before**. The raider goes for the home fire first, then anything near. Shoot it: plates fall off first, then it bursts. If you are hit, you heal **only at the bunk**, slowly.
8. **If a building is lost**, walk to the ruin and hold E for 6 s (costs 2 scrap; the scrap pile next to the base has 30). The home comes back cold and needs coal to relight.
9. **Sleep at the bunk** to save. Stop Play, start Play, and check you wake where you slept with your stuff.

## Switched off

- **Storm**: off. Turn on with `ring1_storm_on` = 1.

## Knobs if something is too hard, too fast or too loud

All in `GrandEngine/Assets/_Game/Resources/Data/knobs.csv`.

| If... | Knob | Now |
|---|---|---|
| You want a raid soon (for a quick look) | `ring1_first_visit_min_s` AND `ring1_visit_base_s` AND `ring1_visit_min_s` (all three gate it) | 720 / 360 / 180 |
| The warning is too short or long | `ring1_visit_call_s` (far call), `feel_horn_before_s` (horn) | 20 / 10 |
| The raider is too fast | `ring1_enemy_speed` | 7 m/s |
| The raider is too hard to kill | `ring1_enemy_hits`, `ring1_enemy_plates` | 5 / 4 |
| The raider cuts corners / circles you | `ring1_enemy_turn_brake` (lower = slows more in turns) | 0.3 |
| The base goes cold too soon | `ring1_home_fuel_start` (coal at start, ~2 min each) | 10 |
| You freeze too fast outside | `ring1_warm_s` | 90 s |
| Dying costs too much | `ring1_death_drop_pockets` (0 = keep pockets), `ring1_death_fuel_loss` | 1 / 0.5 |
| Repairs are too cheap or slow | `ring1_repair_s`, `ring1_repair_min_scrap`, `ring1_repair_share` | 6 / 2 / 0.5 |
| Snow blobs near the lens | raise `ring1_snow_near_m` (try 1.5) | 0.8 |
| All the new feel sounds too loud | `feel_vol` (first knob to reach for) | 0.8 |
| One feel effect too strong (sound and look) | `feel_hit_str` (your hits), `feel_hurt_str` (hits on you), `feel_horn_str` (raid horn), `feel_cold_str` (frost + wind), `feel_build_str` (buildings hit/lost), `feel_ore_str` (mining), `feel_make_str` (placing, smelting) | 1 each |
| Frost covers too much / too little | `feel_frost_max`, `feel_frost_clear_mid` | 0.7 / 0.55 |
| Red edge when hit too weak / strong | `feel_hurt_max`, `feel_hurt_flash_s` | 0.55 / 0.35 |
| Fights too loud (older game sounds) | `snd_new_combat_db` (lower = quieter), `snd_master_db` | -3.7 / 3 |
| Factory cues too loud | `snd_new_factory_db` | -6.3 |

## What we know is rough (not fixed for today)

- The home fire runs out at about minute 20; after that the base is cold.
- An undefended raider breaks belts in about 2 s and can take the whole base in one raid.
- The hopper says "open the chest / pick up", not "stand here to empty the sack". Right mouse can pick the hopper up.
- Text: "SACK x/10" sits on top of the clips bar; no health bar on screen; the build-view hint is partly hidden under the warmth bar.
- The coal seam shows no "mine" hint.
- The hit spark is a tiny yellow square.
- After loading a save, the raid clock starts again at 12 minutes.

## What nobody could check

- **Sound loudness** - no one has listened to the horn, raider, gun or snow wind at real volume. Please say what is too loud or too quiet.
- The 0.4 s drop when a building is lost, by eye at real speed.
- How the camera feels with a real mouse at real speed.
- One test walk stalled for a minute and then walked on; I could not make it happen again. If you get stuck walking, tell us where.

There is no test save left on disk; your play starts fresh.
