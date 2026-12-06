# FactorySet: noise-and-impact replacements for the old tonal blips (our own synth, no licence row) — PROPOSED, not heard
Made by `tools/sound/render_factory.py <out dir>` (numpy only, seeded). Mono 44.1 kHz 16-bit WAV baked at -1 dBFS peak: the game sets the level, volume = 10^(dB/20). **No musical note** (director 12-06: "like an instrument playing" was the complaint about the first hits): steel ticks, clanks, thumps, ratchets, steam. Spectrum check in the generator found no narrow line above 13 dB over its surroundings (a tone is 30+). Checked by meters and spectrum only; one listen in the Gym needed. mp3 previews in `preview/` (file x volume, +12 dB makeup).
**Not replaced:** the shift reward sounds (`ShiftSounds`; director picks of 12-02 stay).

| File | Replaces | Plays when | Length | Level | Volume | Group | Notes |
|---|---|---|---|---|---|---|---|
| ore_klink_01..03 | `Sfx.Klink` (bell) | an ore piece is picked up or a drill strikes | 0.22 s | -12 dB | 0.25 | Factory, 2D | rotate, never the same twice in a row, pitch plus or minus 3%. At most 3 per 100 ms, as the code does today. **Drop the old note-per-ore pitch** (no musical pitch) |
| ore_klink_twin | the brighter twin klink | a twin or surge pick | 0.22 s | -12 dB | 0.25 | Factory | two quick clanks |
| ore_surge | `Sfx.Surge` shower | a surge on a deposit | 1.8 s | -12 dB | 0.25 | Factory | a spark shower of ticks, thinning out. Play `stage_lock` beneath it only on a deep surge, at 0.16 |
| pick_chip_01..03 | `Sfx.Chip` | each pick swing | 0.14 s | -16 dB | 0.16 | Factory | one per swing, rotate |
| bar_drop_01..03 | `Sfx.Bar` | a bar lands on the shelf | 0.22 s | -16 dB | 0.16 | Factory | keep the 60 ms rate limit; **no rising pitch** on a run, rotate the 3 files instead |
| ship_load | `Sfx.Ship` | a ship leaves | 1.0 s | -10 dB | 0.32 | Factory | latch, chain run, steam, a final clunk |
| craft_snip | `Sfx.Craft` | a craft completes | 0.12 s | -16 dB | 0.16 | Factory | |
| research_relay | `Sfx.Research` | a tech is researched | 0.55 s | -14 dB | 0.20 | UI, 2D | two relay clacks, a winding that slows |
| milestone_bolt | `Sfx.Milestone` | a milestone | 1.1 s | -12 dB | 0.25 | UI | a bolt thrown, a speeding ratchet, a clank |
| stage_lock | `Sfx.Stage` | a stage is reached or a relic bought | 1.9 s | -10 dB | 0.32 | UI | a deep thud, gears running up, a heavy lock |
| boom_big | `Sfx.Boom` | nest, seal, shell, a strike boom | 2.2 s | -4 dB | 0.63 | Engine (strike gain stays) | a crack, a huge low body, a falling roll of noise. Keep `SoundSet.StrikeGain` |
| hurt_01..02 | `Sfx.Hurt` | the Master is hurt | 0.32 s | -8 dB | 0.40 | Combat, 2D | a dull body thump and a cloth scuff; no voice |
| bite_01..02 | `Sfx.Bite` | a raider bites or claws | 0.17 s | -12 dB | 0.25 | Combat, 3D | a claw snap |

`Sfx.Squeal` / `Sfx.Die` already have `enemy_die_01..02` in set B, and the Kindler has its own: no new file. `Sfx.Tick` falls back to the hit v02 set.

## Previews (for a board card)
- `snd-factory_30s_of_work.mp3`: 10 picks (a chip swing, a klink 0.25 s later), 2 bars, a twin klink, a craft, a ship (30 s).
- `snd-factory_big_moments.mp3`: research, milestone, stage, surge, boom.
- `snd-factory_hurt_bite.mp3`: hurt and bite.
