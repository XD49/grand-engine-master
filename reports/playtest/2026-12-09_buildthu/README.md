# BUILD-THU: the combined Thursday build, scripted fresh world (Coder 3, Wed 9 Dec)

**Build.** coder3/import-1 46fd08c5, which is trunk f3c02fb8 plus IMPORT-1 and the trunk collider.

**Knobs.** In the working knobs.csv the run turned on start_zero, art_props, hud_lean, weather_on, look_v2, sleep_night and sleep_factory. Everything else stayed at 0: auto_take, raider5, inv_slots, turret, storm, and save_load (fresh world). knobs.csv was restored afterwards.

**Driver.** `GrandEngine/Assets/_Game/Editor/BuildThuCheck.cs` plays the session in batch. It walks with `In.FakeMove` and holds E with `In.FakeHeld` to gather, chop, mine and feed. It uses the windows' own calls: `Cmds.CraftAdd`, `Cmds.Apply` SetDown and Place, and `Cmds.Put`.
- It logs every change of on-screen text: the prompt band as the lean HUD shows it, plus every string field in the `Hud*` classes.
- At each step it pauses. A watcher outside the editor then captures the game view with the HUD (`unity command capture game_view`).

## Runs
| run | what the bot does | result |
|---|---|---|
| 1 (`run1_log.txt`) | gathers and never goes back to the fire | **froze to death at 1.7 game min**, 10 m from home |
| 2 (`run2_log.txt`) | + warms up when warmth < 30 s | fight input dead (my bot's problem), so it was killed every 13 s at the home spot, beside the raider |
| 3 (`run3_log.txt`, stills here) | + its gun works, + a trip home to empty a full sack | steps 1-6 done, step 7 not reached; 27 game min, **0 errors, 0 exceptions** |

## Run 3 timeline (game minutes)
- **0.0 Wake.** The fire is lit, 90 s of fuel, 3.4 m away. Warmth 90 s. Pistol with 10 rounds, 0 spare clips.
- **0.1-0.7 Bare hands.** Logs and scrap near the fire. A tree says "Needs an axe".
- **0.7 Campfire.** Made in 1 s and set down 17 m from home. It stays unlit because the 3 wood went into making it.
- **0.9-1.0 Tools.** Axe, then 5 chops fell a tree for 6 wood, then the pick.
- **1.0-2.6 Stove.**
  - The bot warmed up twice. It ran out of warmth every ~50-60 s of work; each warm-up took 9-34 s.
  - Coal, then the stove (made in 4 s, it stands at home), then hold E: lit, 120 s of fuel.
  - The bench row shows after that.
- **4.1 Bench.** Made and set down 4 m from home.
- **4.4-12 Ore.**
  - The iron field is 71 m from home. On the walk out the bot stuck once, 50 m short, and was teleported.
  - **Sack full (10) at 5 iron.** Wood 21, coal 5 and iron 5 fill it.
  - Holding E at the stove did not take the wood (sack unchanged). There is no other way to empty the sack. So the smelter (6 scrap + 10 iron) could not be paid, and **step 7 (smelter, bars, clip) was not reached.**
- **6.6 Raid 1.** One raider came from 116 m. All 10 pistol rounds missed at 27-20 m; that is bot aim, not judged. The wrench killed it in 4 hits. Player hp 86, nothing wrecked.
- **12.6 Raid 2.** Two raiders.
  - The player went down 15 m from home and dropped 31 items, the axe and pick among them.
  - 3 ruins. The stove went out with 0 coal.
- **13.5-27 Death spiral.**
  - There was no lit fire anywhere, the prompt said "No coal", and the tools were on the ground. The player froze 4 more times.
  - The run has no way back without coal, which needs the pick, which lies where the player fell.

## Prompts a player sees (lean HUD on; full text in brackets)
| step | prompts |
|---|---|
| wake | "Click: Open" [Click: open the chest  Hold right mouse: pick up]. This is on the dying campfire. |
| bare hands | "E: Take" [Hold E: take logs / take scrap], "Needs an axe" (at trees), "E: Feed" [E: Feed (0/4)] at the fire |
| pops | "NEW RECIPE": "Pick, Bench, Campfire, Axe, Bunk" at 0.1 min, then "Heater II, Field burner, Bench, HomeStove, Burner drill, Smelter" at 0.5 min, then "Sledge" at 4.7 min |
| tools | "E: Chop" [Hold E: chop the tree (0/5)] |
| stove | "E: Take" [take coal], "E: Open" [Hold E: open the crate], "E: Eat" [Hold E: eat a ration], "E: Feed" [E: Feed (0/20)], "Feeding" [Feeding (0/20)] |
| ore | "Hold right mouse: mine iron" [... (300 left)], "Sack full" [Sack full (10)] |
| raid | "WASD move  SHIFT run  LEFT fire  RIGHT aim  H holster  B build view" (one-time hint) |
| after loss | "YOU WENT DOWN  31 items spilled where you fell", "E: Relight", "No coal" [Out. It needs coal to relight (in it or in your sack)], "E: Repair" [Ruined chest: 4 scrap to repair, you have 0], "Needs a pick", "E: Pick" [E: Pick up], "Home heat source: burning, 0/20 coal" |

## Reads wrong
1. **The campfire is called a chest.**
   - At the wake the first prompt is "Click: Open", whose full text is "open the chest".
   - Its ruin reads "Ruined chest". This comes from SetDown.KindOf: a campfire is a BKind.Chest.
2. **The NEW RECIPE pop at 0.5 min** lists Heater II, Field burner, Burner drill and Smelter.
   - These are things a zero-start player cannot make yet.
   - "HomeStove" is a code name.
3. **"Hold right mouse: mine iron"** is not cut by the lean rule; every other prompt is.
   - `HudLean.Prompt` strips "Hold " and then compares the rest with "Hold right mouse", so it never matches.
   - This is a one-liner. I did not make it.
4. **"Home heat source: burning, 0/20 coal"** shows full length (it has no key cap). "0/20 coal" while burning reads like empty.
5. **"E: Take"** is the same for logs, scrap and coal. That is fine for lean, but says nothing about what you take.
6. **"E: Feed (0/4)"** at the first fire after 2 wood had gone in (wood 7 to 5). Fuel stayed 63 s. I did not dig into it.

## Plays wrong (judgement for the Lead)
- **Warmth is 90 s and the bot drains it in about 60 s of work.** A naive player freezes at 1.7 min. Is that the intent?
- **The 10-item sack plus a 71 m ore field.** The smelter needs 10 iron, and there is no drop key. Holding E at the stove did not eat the extra wood. A player who chopped trees cannot carry the ore.
- **A lost raid is unrecoverable.**
  - The stove goes out and the tools spill where you fell, so there is no coal and no pick nearby: repeated cold deaths.
  - The first raid with 1 raider is easy with the wrench. The second, with 2 raiders at 12.6 min, took the base.
- **Something blocks the straight walk** about 20-50 m out (one stuck at 21 m, one at 71 m).
  - It may be the new trunk colliders or terrain; not checked.
  - A player steers round it, the bot does not.

## Verdict
**Playable: yes, for steps 1-6.**
- The start explains itself through short prompts.
- There were no errors in 27 game minutes.

**Step 7 (smelter to a clip) was not proven** because of the sack limit.

The build is hard in the way the director asked. The risk for Thursday is the death spiral after a lost raid: with no fire, no coal and no tools, the only way out is a new world.

## Stills (run 3, 1920x1080, with the HUD)
`1_wake`, `2a_log_pile`, `2b_tree_no_axe`, `3_campfire`, `4a_chopping`, `4b_tree_felled`, `5a_coal`, `5b_stove_lit`, `6a_mining_iron`, `6b_raider`. Batch time is frozen at each still, so flames and particles don't show.
