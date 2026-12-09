# Play 1 (Wed 9 Dec) - what to try

One page, in the order you meet things. Your play starts fresh (no save on disk).

## Keys

| Key | Does |
|---|---|
| W A S D | walk; Shift = run |
| Mouse | look (third person) |
| Hold right mouse | mine when you face ore or coal; aim when the gun is out |
| Left mouse | fire (while aiming) |
| **S (step back)** | **when a raider rears up and its eye flares, step back: the bite misses** |
| **J** | **make a clip: 4 iron bars = 10 rounds. "J: make a clip" shows when you run low and carry bars** |
| H | gun away / out |
| B, mouse wheel | build view and back; the wheel zooms the camera |
| Hold E | repair a ruin, relight the home fire, use things; **at the bunk: sleep = save** |

Bottom left: sack count, warmth bar (blue), health bar.

## Try this, in order

1. **Wake at the bunk.** Snow, dusk, the home fire beside you.
2. **Walk to the iron field** (about 90 m south). Warmth lasts about 1.5 min outside: go, mine, come back.
3. **Mine with right mouse** to 10/10, walk home, stand by the hopper to empty the sack.
4. **Coal from the small seam** east of the iron into the smelter. Take the bars and **press J** for clips.
5. **The first raid comes at minute 12 or later.** A low far sound 20 s before, a horn from the raid's side 10 s before. Raid 1 = 1 raider, later raids = 2, about 6 min apart; two raiders go for two different buildings.
6. **Fight from open ground.** Plates fall off first, then it bursts and leaves 2 scrap (walk over it). **Before each bite its eye flares and it whines: step back.**
7. **If hit, heal at the bunk** (slow). Dying wakes you at half health and costs home coal.
8. **A lost building:** hold E on the ruin for 6 s (home fire 10 scrap, others 2; the pile by the base has 30).
9. **Sleep at the bunk**, stop Play, start Play: you wake where you slept, with your stuff.

## Switched off tonight

- **Storm** (`ring1_storm_on` 0).
- **Three raiders**: raids top out at 2 (`ring1_visit_grow_max` 2).
- **Start**: the plain ring 1 start (small warm base, no Engine yet).
- **Heavy raider**: not in this build.

## Knobs worth turning

In `GrandEngine/Assets/_Game/Resources/Data/knobs.csv`; change them before Play.

| If... | Knob | Now |
|---|---|---|
| You want a raid soon | `ring1_first_visit_min_s`, `ring1_visit_base_s`, `ring1_visit_min_s` (all three) | 720 / 360 / 180 |
| The raider is too fast / too hard | `ring1_enemy_speed`, `ring1_enemy_hits` | 7 / 5 |
| The bite comes too fast to step back | `ring1_enemy_windup_s` | 0.3 |
| The raider is hard to see in the dark | `ring1_enemy_min_lit` (try 0.3), `ring1_enemy_rim` | 0.22 / 0.25 |
| The bite warning too strong / weak | `ring1_enemy_tell_eye`, `ring1_enemy_tell_eye_size`, `feel_tell_vol` | 3 / 3 / 0.9 |
| You freeze too fast / the base goes cold too soon | `ring1_warm_s`, `ring1_home_fuel_start` | 90 / 10 |
| Raids too big | `ring1_visit_grow` (0 = always 1) | 1 |
| Everything too loud | `feel_vol` | 0.8 |

## Known rough

- The home fire runs out at about minute 20 if you never feed it.
- An undefended raider can take the whole base in one raid.
- Far from the base lights the raider is dim at 20 m: you see its shape and legs, not detail.
- A raider's last 20 m takes about 3 s: stand where you can see it coming. Two raiders on you at once bite in turns: about 3 s from full health to down if you stand still.
- Nobody has listened at real volume: tell us what is too loud or too quiet.
