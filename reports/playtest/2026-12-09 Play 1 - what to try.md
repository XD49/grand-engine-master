# Play 1 (Wed 9 Dec) - what to try

Written by Coder 1 after two test plays this morning (PLAY-0). Plain words, in the order you meet things.

## Keys

Bottom left: SACK count, the warmth bar (blue) and the health bar beside it (no numbers).

| Key | Does |
|---|---|
| W A S D | walk; Shift = run |
| Mouse | look (third person) |
| Hold right mouse | mine ore or coal when you face a seam; aim when the gun is out |
| Left mouse | fire (while aiming) |
| H | put the gun away / take it out |
| J | make a clip (4 iron bars = 10 rounds); the hint "J: make a clip" shows when you run low and carry bars |
| B | build view and back (lands you at the near third-person camera) |
| Mouse wheel | zoom the third-person camera; wheel out past the last step glides into the build view |
| Hold E | repair a ruin (6 s), relight the home fire, open/use things |
| Hold E at the bunk | sleep = save |

## Try this, in order

1. **Wake at the bunk.** Look around. Snow, dusk, the home fire next to you.
2. **Walk out to the iron field** (about 90 m south, straight down). Watch the warmth bar: it lasts about 1.5 min outside. One trip is fine; standing around at the field is not.
3. **Mine with right mouse** until the sack says 10/10. Walk home.
4. **Empty the sack into the hopper**: just stand close to it (within about 2.5 m); it says "Empty sack".
5. **Get coal from the small coal seam** (east of the iron), and put it into the smelter by hand. 10 ore + coal gives 10 bars in about 35 s.
6. **Wheel out to the build view and back.** Press B in the build view to come back.
7. **The first raid** comes at minute 12 or later. Twenty seconds before, nothing plays yet (the old far call is muted). The horn sounds from the raid's side **10 s before** they come, and a harder horn when they hit the first building. The raider goes for the home fire first and keeps at a building for about 6 s before it looks again; if you are near, it comes for you. Shoot it: plates fall off first, then it bursts. If you are hit, you heal **only at the bunk**, slowly.
   **Raid 1 = 1 raider, raid 2 and later = 2** (about 6 min apart). Two raiders go for **two different buildings**, so you cannot hold one spot. A dead raider breaks apart and leaves a small **scrap heap with an ember glow**: walk over it to pick up 2 scrap. With the gun out, your body turns to face where you aim. Fight from open ground: in the middle of the base the raider is on you fast. **Before each bite the raider rears up (about half a second): step back and the bite misses.** Dying wakes you at half health. The bunk heals 0.5 a second, also while you warm at the home fire beside it.
8. **If a building is lost**, walk to the ruin and hold E for 6 s (the home fire costs 10 scrap, other buildings 2; the scrap pile next to the base has 30). The home comes back cold and needs coal to relight.
9. **Sleep at the bunk** to save. Stop Play, start Play, and check you wake where you slept with your stuff.

## Switched off

- **Storm**: off. Turn on with `ring1_storm_on` = 1.

## Knobs if something is too hard, too fast or too loud

All in `GrandEngine/Assets/_Game/Resources/Data/knobs.csv`.

| If... | Knob | Now |
|---|---|---|
| You want a raid soon (for a quick look) | `ring1_first_visit_min_s` AND `ring1_visit_base_s` AND `ring1_visit_min_s` (all three gate it; set them in the file before Play, a change in Play waits out the old hold) | 720 / 360 / 180 |
| The warning is too short or long | `ring1_visit_call_s` (far call), `feel_horn_before_s` (horn) | 20 / 10 |
| The raider is too fast | `ring1_enemy_speed` | 7 m/s |
| The raider is too hard to kill | `ring1_enemy_hits`, `ring1_enemy_plates` | 5 / 4 |
| The raider cuts corners / circles you | `ring1_enemy_turn_brake` (lower = slows more in turns) | 0.3 |
| The base goes cold too soon | `ring1_home_fuel_start` (coal at start, ~2 min each) | 10 |
| You freeze too fast outside | `ring1_warm_s` | 90 s |
| Dying costs too much / too little (FUN-1d) | `ring1_death_drop_pockets` (0 = keep pockets), `ring1_death_fuel_loss`, `ring1_wake_hp` (health on waking) | 1 / 0.5 / 50 |
| Healing at the bunk too slow / fast (FUN-1d) | `ring1_bunk_heal_hps`, `ring1_bunk_heal_m` (how far from the bunk it heals; reaches the home fire) | 0.5 / 4.5 |
| Bites come too fast / the rear-back is too short (FUN-1d) | `ring1_enemy_swing_s` (gap after a bite), `ring1_enemy_windup_s` (the rear-back before it) | 1 / 0.3 |
| The J hint (FUN-1d) | `ring1_clip_hint` (0 = off) | 1 |
| Repairs are too cheap or slow | `ring1_repair_s`, `ring1_repair_home_scrap`, `ring1_repair_min_scrap`, `ring1_repair_share` | 6 / 10 / 2 / 0.5 |
| The raider flips between targets / sticks too long | `ring1_enemy_commit_s` (0 = re-picks every half second) | 6 |
| Snow blobs near the lens | raise `ring1_snow_near_m` (try 1.5) | 0.8 |
| Everything from the feel pass too loud | `feel_vol` (first knob to reach for) | 0.8 |
| One feel effect too strong (sound and look) | `feel_hit_str` (your hits), `feel_hurt_str` (hits on you), `feel_horn_str` (raid horn), `feel_cold_str` (frost + wind), `feel_build_str` (buildings hit/lost), `feel_ore_str` (mining), `feel_make_str` (placing, smelting) | 1 each |
| The white frost frame is too much | `feel_frost_max` (try 0.5), `feel_frost_clear_mid` | 0.7 / 0.55 |
| Red edge when hit too weak / strong (the only red on a hit now; the old hard red frame is gone in ring 1) | `feel_hurt_max`, `feel_hurt_flash_s` | 0.8 / 0.35 |
| Fights too loud (older game sounds) | `snd_new_combat_db` (lower = quieter), `snd_master_db` | -3.7 / 3 |
| Factory cues too loud | `snd_new_factory_db` | -6.3 |
| The kill break is too much / not enough (FUN-1) | `ring1_enemy_break_on` (0 = old fall-apart), `ring1_enemy_break_speed` (throw), `ring1_enemy_break_life_s` (pieces lie this long) | 1 / 1.6 / 8 |
| Too many pieces bouncing (FUN-1) | `ring1_enemy_break_phys_max` (tumbling at once), `ring1_enemy_break_rest_s`, `ring1_enemy_break_sink_s` | 12 / 2.5 / 1.5 |
| Sparks too big / small (FUN-1) | `feel_spark_size`, `feel_spark_len`, `feel_break_sparks_mult` (kill burst) | 0.16 / 2.5 / 5 |
| The warm flash at a hit (FUN-1) | `feel_hit_light` (0 = off), `feel_hit_light_int`, `feel_kill_light_int` | 1 / 6 / 14 |
| The raider jerk on a hit (FUN-1) | `ring1_enemy_flinch_on` (0 = off), `ring1_enemy_flinch_s`, `ring1_enemy_flinch_cap` (most slow-down from fire), `ring1_enemy_flinch_gap_s` (how often it jerks) | 1 / 0.12 / 0.05 / 0.48 |
| The low far sound 20 s before a raid (FUN-1) | `feel_farcall_on` (0 = off), `feel_farcall_vol` | 1 / 0.45 |
| A dead raider drops scrap (FUN-1b: on) | `ring1_enemy_kill_scrap` (scrap per kill; walk over it to pick up), `ring1_kill_scrap_glow` (ember top, 0 = none) | 2 / 1.5 |
| Raids too big / too small (FUN-1b/1c) | `ring1_visit_grow` (0 = one raider every time), `ring1_visit_grow_max` (most per raid; 3 is in the code), `ring1_visit_spread_m` | 1 / 2 / 4 |
| Two raiders split up / stick together (FUN-1c) | `ring1_enemy_split` (0 = both go for the same building), `ring1_enemy_split_m` (how near the second building must be) | 1 / 40 |
| Body and arms with the gun out (FUN-1b/1c) | `cam_body_follow_aim` (body turns to the aim), `cam_body_follow_s`, `cam_gun_out_aim_pose` (arms in the aim pose whenever the gun is out; 0 = only while aiming) | 1 / 0.15 / 1 |
| Camera jumps in when a raider is behind you (FUN-1b) | `cam_cast_skip_mobs` (0 = old camera cast) | 1 |
| Pieces on buildings / in the ground (FUN-1b) | `ring1_enemy_break_roof_m`, `ring1_enemy_break_off_s`, `ring1_enemy_break_bed_m` | 0.3 / 0.4 / 0.03 |

## What we know is rough (not fixed for today)

- The home fire runs out at about minute 20; after that the base is cold.
- An undefended raider breaks belts in about 2 s and can take the whole base in one raid.

## What nobody could check

- **Sound loudness** - no one has listened to the horn, raider, gun or snow wind at real volume. Please say what is too loud or too quiet.
- The 0.4 s drop when a building is lost, by eye at real speed.
- How the camera feels with a real mouse at real speed.
- One test walk stalled for a minute and then walked on; I could not make it happen again. If you get stuck walking, tell us where.

There is no test save left on disk; your play starts fresh.
