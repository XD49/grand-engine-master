# Coder 1 - Sat 5 Dec SAFE items
Branch `coder1/sat-safe` in GE-rebuild, from main 8fa6d92a. Not merged or pushed (the Lead merges).

## Commits
| sha | item |
|---|---|
| d351b52b | **B1, messages.** Locked texts say the real way. In the tutorial: "Locked: place 20 belts (18/20)", "hand 30 ore in to the engine (n/30)", "mine 20 ore by hand (n/20)", "feed two kinds of ore to the engine together" (Lab), "kill 10 raiders (n/10)" (Wall). Outside it: `Locked: research "X" (T)` from the node that really unlocks it. The old lookup sent Inserter to "Better inserters". Used by the hotbar, the builder and the craft window. |
| ceb19d42 | **E1 + E2.** A raider you hit turns on you for 6 s (`fight_hit_aggro_s`); raiders within 10 m of it join (`fight_hit_aggro_group_m`). A Siphon goes for you within 12 m (`fight_siphon_aggro_m`, was 8). |
| b7a2c1a5 | **Recode 2a, pause/restart.** `CmdKind.Restart`, host only (player != 0 is refused). While a modal pauses the game (timeScale 0), `Sim.Advance` still applies pause-ok commands (only Restart for now), so a restart works from a paused screen. It runs after the rest of the queue. The Hud wake button, F10/F11 layout switch and test-maps menu send it. Shift.cs not touched. |
| c7f47df6 | **Recode 2b, per-player hp/down/respawn.** New `Players.cs`: a plain `PlayerState` per player id (hp, down timer, hurt timer, life), ticked in `Sim.Step` (regen, down timer, respawn). Hurt/Down/Die run there. `Engineer` keeps `hp`, `deadT`, `Dead`, `HurtAgo`, `Hurt`, `Die` as forwarders (no caller changed) and plays only the view: hide body, flash, drop pod, back at the pod. |
| 02f94382 | **Recode 2c, spill ids.** Spill piles get a sim id and `Spill.ById`. `PickUp` carries the pile id; the host takes from that pile if it is still in reach, else the nearest (id 0). |
| bb77280d | **B1b, Lab rule (Lead: option a).** Once the "labs" research is done, research needs a powered Lab. With none, a click queues instead of starting, the queue waits, and the tech window says "BUILD A LAB: research needs a powered Lab". Before "labs" it runs by hand as today. The tutorial gives the Lab building early but not the "labs" research, so it is unchanged. Knob `research_needs_lab_after_unlock` (1 on, 0 off), in case B2 changes this. |

## E1/E2: every fight-file line touched (Coder 2's Gleaner.cs, + knobs.csv)
Gleaner.cs, line numbers after the change:
- 19-32: new `angryT`, `Angry`, `Provoke(spread)` (sets the timer, stops a flee, logs `raider_aggro`, spreads to raiders within 10 m).
- 146: `if (angryT > 0f) angryT -= dt;` in Update.
- 202: strike reach `!Calm` -> `(!Calm || Angry)` (a calm stray you shoot fights back).
- 224: the age-150 flee gets `&& !Angry`.
- 247: Think: `if (Angry && playerOk) { targetPlayer = true; return; }` before the breach check.
- 256: Siphon aggro default 8 -> 12 (knob), comment updated.
- 637: `Provoke(true);` in `Hit()` after `hp -= dmg`.

knobs.csv: `fight_siphon_aggro_m` 8 -> 12; new `fight_hit_aggro_s,6` and `fight_hit_aggro_group_m,10`.

**Note:** E2 covers Siphons only. Knockers (brutes) still go for walls/the engine first unless you shoot them (then E1 applies). Say if Knockers should get the 12 m rule too.

## Open
- Not done (per brief): omen/gift cut, tutorial steps, sim sounds, engine burn/ship/report, tray input.
- For later (not today): turret placing half (hotbar, research unlock, heat check); spec in `reports/explore/Systems - Fight specs E3 ammo turrets v01.md`.

## Checks
All at bb77280d (the last commit) unless noted.
- **Editor tests:** 49 pass + 1 known skip (casino words).
  - A stale Sfx pool left by a play-mode session can fail ReplayTests ("AudioSource destroyed"). A script reload clears it. This is not caused by the change.
- **Tutorial:** steps 1..12 in order, done=True; Belt, Drill, Inserter, Lab and Wall all unlocked (`reports/playtest/2026-12-05_09-25_tutorial.txt` in GE-rebuild).

| bot 20 run | ships | flame-outs | meltdowns | place fails | shipped | raid result |
|---|---|---|---|---|---|---|
| Baseline 8b4fcab | ~11 | 0 | 0 | 0 | | |
| At 02f94382 | 11 | 0 | 0 | 0 | 2900 | held, 13/13 kills, 0 downs |
| At bb77280d | 13 | 0 | 0 | 0 | 3820 | held, 13/13 kills, 0 downs |

Both bot runs ended with research 3/26 and 0 labs.

- **Play-mode checks:**
  - **E1/E2:** a shot raider at 35 m turned and closed to 17 m. Mates within 10 m joined; others didn't.
  - **Restart:** works while paused; a client's restart is refused.
  - **Players:** hit 30 hp → 70, then regen; down → body hidden, 4 s; respawn at the pod with 100 hp; blast death.
  - **PickUp:** by id takes from the named pile; a pile out of reach is refused; id 0 takes the nearest.
  - **Lab rule:** off before "labs", on with labs done and 0 powered labs, off with the knob at 0.
- The bot runs' playtest logs and the three 12-03 playtest files that show as modified in GE-rebuild are not committed. They are not mine.
