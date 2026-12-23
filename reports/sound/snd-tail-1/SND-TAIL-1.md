# SND-TAIL-1: a repeated scrap at the end of my sound files

Sound Designer, 24 Dec 2026. The Checker found it in the Watcher loops. I then looked at every file I have made.

## What was wrong

The tool I save with (Blender's audio writer) wrote the last part-block of a file twice. So a file ended with up to 23 ms of itself again. In a loop the sound jumps there, once every round, and that is normally heard as a click.

I missed it because I measured the loops before saving, not after.

## What I did

The scrap is cut off all my files in `placeholder_12-18`, `snd_night_1`, `snd_watch_1` and `snd_env_1`: 295 files. Nothing else in them changed, sample for sample. New files are saved another way and read back.

The other sound folders have no loop with this fault and no audible scrap.

## Still in the game: a job for a Coder

I did not touch the game's own copies. On `survival/env-1`, 145 of 148 sounds have the scrap (a few of these only in silence). These matter:

| File in the game | Jump, part of full scale | How bad |
|---|---|---|
| `swarm_bed_loop_02` | 0.30 | hidden in its own noise |
| `fire_big_loop` | 0.18 | maybe a click every 4.4 s. Its own crackle beside the join steps by 0.20, so it may hide |
| `wind_light_loop` | 0.16 | likely a click every 5.2 s |
| `wind_blizzard_loop` | 0.11 | likely a click every 7 s |
| `fire_small_loop` | 0.10 | likely a click every 3.1 s |
| `hum_buried_loop` | 0.04 | maybe a faint tick every 9.5 s |
| `pickup_rustle_01`, `_02` | - | a short stutter at the end |
| `axe_chop_wood_01`, `_02`, `core_blast_boom` | - | the same, weaker |

`drag_wood_snow_loop`, `rifle_auto_loop_01` and `swarm_legs_loop_01` have the scrap too, but almost no jump.

**To fix:** copy the same-named files from `ArtSource/Sound/placeholder_12-18/` over the game's. `core_blast_boom` is `core_blast_boom_01` there. Keep the `.meta` files. No code changes.

**No same-named clean file exists for these:** `core_blast_boom_alt`, `bullet_hit_metal_01` to `03`, `breaker_hit_01`, `breaker_step_01` and `02`, `axe_whoosh`. They end in silence, so the scrap does no harm. Leave them.

Not heard, only measured. If the director has mentioned a tick near the fire or in the wind, this is the likely cause.
