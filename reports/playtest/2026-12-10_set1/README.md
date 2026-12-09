# SET-1 bot runs (BuildThuCheck), Thu 10 Dec 2026, 01:20-03:40

Knobs: the EVENING set = PLAY-NOW's set + `ring1_look_wash 1` (start_zero, hud_lean, art_props, art_base, sled_window, gather_on, campfire_on, weather_on, look_v2, sleep_night, sleep_factory, turret_on, look_wash = 1); trunk defaults for the rest (place_cold, stacks_v2, build_sight, gun_click_open already 1). knobs.csv restored after every run.

| run | extra knobs | clip at | downs | errors | how far |
|---|---|---|---|---|---|
| run1 | none (true evening set) | never | 4 by min 15 (stopped at min 21) | 0 | raid 1 at min 6.6 wrecked stove + bench; smelter "Needs a bench"; no clip |
| run2 | none, bot fire held to 16 m | never | 1 by min 7.7 (stopped) | 0 | same: raid 1 wrecked stove + bench |
| run3_noraid | first raid at 3000 s | **8.9 min** | 1 (froze at the ore field, min 18) | 0 | field burner short of 1 scrap: the world ran out |
| run4_drill | first raid 3000 s, scrap chunks 20 | **9.9 min** | 0 | 0 | drill + burner made; burner set-down refused "Too far" (bot stood > reach) |
| run5_drill | as run4, bot stands at the drill | **9.9 min** | 0 | 0 | home stove OUT after the long ore trip, so the smelter stood cold-stopped and made 0 bars from 8 iron: no drill |
| run6_drill | as run5 (stopped at min 21) | **9.9 min** | 0 | 0 | same: stove out at 0 s, smelter cold-stopped; the bot's wood Put did not refuel it |

Stills: each run folder (`*_pre.png` = the frame before the pause). Build view: `run4_drill/9_build_view.png` (night). Drill standing cold at the field: `run4_drill/8_drill_burner.png` (no burner in that run). There is NO still of a lit field burner beside a running drill yet.

## What the runs say (frank)

1. **The evening set loses the base in raid 1 (min ~6.6).** One raider walks in, the bot cannot hold it, and the stove and bench are wrecked. Without a bench there is no smelter, so no clip. The rule says "the base can be lost in one raid", so this may be intended, but a new player at minute 7 has 10 rounds and nothing else.
2. **The gun barely hits at point blank.** run2: raider at 1.0 m, the game's own trigger (left held, the editor counted as focused, so the bot's own Shoot was not used) fired ~20 rounds; the raider went from hp 5 to 1. run1: 10 rounds gone in about a second at 29 m, no hits. It could be the bot's aim (pitch 4) and not the gun, but it is worth one hand test tonight. Raider movement and damage are Coder 4's (RAID-FIX-1), so I did not touch them.
3. **Scrap runs out before the drill.** The map holds about 31 scrap (14 chunks + 6-8 crates of 2-4 mixed, no respawn). This path spends 32: axe 2, pick 3, stove 6, bench 6, smelter 6, drill 4, field burner 5. A player who loses a stove or bench to a raid is out much sooner.
4. **The cold half of the drill rule works; the warm half is unproven.** At the field (71 m out, cold) the drill stands stopped and mines 0 (run4). The burner half is taught to the bot (steps 45-47) but no run reached it: run4 set the burner down too far from where the bot stood (fixed: it now walks to the drill first); run5/6 had no bars, because...
5. **Cold rule chain (worth knowing for the evening):** on a 70 m ore trip the home stove burns out, and then every machine in its circle stops, so the smelter turns 8 iron into 0 bars. A player who leaves for the ore field comes home to a dead base unless they stocked the stove. Intended or not, it is the first thing that will bite tonight.
6. **The dark box behind the start fire** is the gather supply crate (`World/Gather/Spot_Crate/Art_SupplyCrateA`, 1.6 x 0.8 x 1.0 m, at 8.4,-41.6, about 15 m out). A camera-ray probe through the box's pixel hit only it, and the probe still matches the run still pixel for pixel. It is a real scrap spot with Art's ART-2 model, not the pod (no pod on a plain start) and not a grey box, so it is NOT hidden. In the washed fog the crate reads as a plain dark block: that is Art's call.
