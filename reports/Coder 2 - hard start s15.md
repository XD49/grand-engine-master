# Coder 2 - hard start (E3 §15)

Coder 2, Sat 5 Dec 2026. Branch `coder2/ranged` (main merged in). **Not merged.** The director said yes to all 10 hard starting numbers in Systems' fight spec §15. These are the ones in my files.

## Applied
| # | What | Knob | Was | Now |
|---|---|---|---|---|
| 2 | Start clips | `start_clips` | 10 | **5** |
| 3 | A down drops half your clips in a pile (the soft first down keeps them) | `down_clip_drop` (new) | - | **0.5** |
| 4 | Siphon speed | `fight_siphon_speed` | 5 | **6.5** |
| 4 | Swarmling speed (faster than your 6.75 sprint) | `fight_swarm_speed` (new row) | 5.5 (code) | **7** |
| 5 | Wrench bash damage | `bash_dmg` | 2 | **1** |
| 6 | Killing a Caller early earns nothing | `caller_kill_next_mult` | 0.9 | **1** |
| 8 | Evolution starts sooner and grows more | `evo_points_start` / `evo_grown_share_max` | 34 / 0.5 | **25 / 0.7** |
| 9 | A raid at least every 8 min (start to start), even with Noise low | `smelt_raid_max_gap_min` (new, Director.cs) | - | **8** |
| 10 | Raid 1 brings 16 Swarmlings, 20 s after the tell | `first_raid_swarm` / `first_raid_swarm_after_s` (new) | - | **16 / 20** |

- **Not mine:** #7 (turret cost, 20 Plug research keys) is Coder 1's. `tut_make_clips` is the tutorial's.
- **Knob names:** the spec says `swarm_speed` and `melee_dmg`. The game's knobs are `fight_swarm_speed` and `bash_dmg`, so I used those.
- **Also fixed:** Swarmlings weren't cleared on a fight reset. They carried over between bot sessions in one editor (16, then 32, then 48 alive). `Swarm.Clear()` is now in the Fight reset.

## Checks (Play mode, editor)
- Start: 10 in the mag + 4 clips.
- A down with 8 clips: 4 left and 1 pile on the ground. Picking up the pile adds the clips back.
- Swarmlings run at 7 m/s.
- Edit-mode tests: 50 passed, 1 skipped.

## bot20 (real ammo, 20 min)
| Seed | Raid 1 | Killed | Ore lost | Downs | Gun hits | Ships |
|---|---|---|---|---|---|---|
| 1 | **LOST** | 6/13 | 10 | 1 | 30/70 | 11 |
| 2 | held | 11/13 | 2 | 0 | 50/100 | 9 |
| 3 | **LOST** | 7/13 | 8 | 0 | 28/130 | 10 |

The golden before §15 (endless ammo): 12 ships, raid 1 held 13/13.

- **Downs in raid 1: 0.33 a raid** (1 in 3). That's **below the 0.5-1 target**. The one down was the soft first down, so `down_clip_drop` never fired.
- **But raid 1 is lost 2 times out of 3.** The bot doesn't die; it loses the raid. Raiders get away with ore and buildings get broken.
- **Ships fell from 12 to 9-11.**
- **The bot is a weak judge here:**
  - It doesn't turn and fight Swarmlings well.
  - It doesn't hunt Callers or ranged raiders.
  - Those rules are BotPlayer, Coder 1's file.
- **Not softened** (as asked).
- **Not played by a human.**

## Files
`Fight.cs`, `Director.cs`, `Swarm.cs`, `Raider.cs`, `knobs.csv` (changed values plus new rows at the end). No shared files.
