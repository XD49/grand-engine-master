# BUILD-THU on the office PC (office test runner, Wed 9 Dec 2026)

**Build.** coder3/build-thu ce4b431a merged locally onto trunk 780c0ae7 = local 86c832a8. The merge was clean and is not pushed.

**Knobs.** The same as home run 3: start_zero, art_props, hud_lean, weather_on, look_v2, sleep_night and sleep_factory = 1. Everything else is 0, including save_load (fresh world). They were set in the working copy only.

**Editor.** Unity 6000.6.10f1. The run used the GUI editor with `-executeMethod GrandEngine.BuildThuCheck.Run`, not batch, so a screen-capture watcher could take the stills with the HUD.

## Suite (EditMode, 86c832a8)
| knobs.csv | total | pass | fail | skip | time |
|---|---|---|---|---|---|
| as committed | 591 | 590 | 0 | 1 | 63 s |
| play knobs on | 591 | 544 | 46 | 1 | 64 s |

The 46 failures are expected. The tests assume ship knobs, for example ItShipsOff and KnobOff_*. They are not a build fault: the suite must run with knobs.csv as committed.

The suite also dirties ProjectSettings/TimeManager.asset (6 lines). I reverted it.

## BuildThuCheck run 1 vs home run 3
| | home run 3 | office run 1 |
|---|---|---|
| steps 1-6 | pass | pass, same prompts |
| stuck walking | 21 m and 71 m | 21 m (1.73 min) and 71 m (4.62 min), both teleported |
| sack full | 10 at 5 iron | 10 at 5 iron (6.30 min); wood 21, coal 5, iron 5 |
| step 7 | not reached | not reached |
| raid 1 (6.6 min, 1 raider) | wrench kill, hp 86 | **player went down**, 34 items spilled 30 m out |
| raid 2 | 12.6 min, 2 raiders, base lost | **never came** in 50 game min |
| death spiral | after raid 2 | **after raid 1**: 37 deaths, from 9.5 min at 3 m from home, every ~1.25 min, warmth -1 |
| errors / exceptions | 0 | 0 |
| game min per 50 real min | 27 | 49.7 (ended by the 50 min real-time cap) |

## Why raid 1 differs
- The bot met the raider frozen: warmth 0, hp 38 and falling. Its warm-up check did not fire while it was mining 71 m out.
- It fired all 7 rounds in about 1 s, all of them missed, and it never switched to the wrench. The raider (hp 5) took the player from hp 38 to 0 in 0.12 game min.
- The difference is bot and timing (frame-rate) drift, not the game. The outcome is the same death spiral, one raid earlier.

## Read wrong on screen (stills here)
- Everything in the home README's "Reads wrong" list shows the same here.
  - Wake: "Click: Open" on the campfire.
  - "Home heat source: burning, 0/20 coal" at full length.
  - "Sack full".
- 5b_stove_lit: the home stove is still a grey box with art_props on.
- 6b_raider: the HUD shows a 0 clip counter and empty bars. There is no on-screen cue that the cold is what kills you mid-fight.

## Stills (1920x1048, editor window with the HUD)
1_wake, 2a_log_pile, 2b_tree_no_axe, 3_campfire, 4a_chopping, 4b_tree_felled, 5a_coal, 5b_stove_lit, 6a_mining_iron, 6b_raider.

The game is paused (timeScale 0) for each still; the watcher answers in about 1 s.

`office_run1_log.txt` holds the BTHU lines only.
