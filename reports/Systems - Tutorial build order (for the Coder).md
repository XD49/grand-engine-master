# Systems: the tutorial build order (for the Coder)

Systems Designer, 2026-12-02.

**Sources:**
- `Systems - Tutorial series v1.md` (**approved**, with the objective line);
- `Systems - First 10 minutes v1.md` (the knobs);
- `engine-brief/Systems - Engine trays.md` (trays, **card pending**);
- `Design - hand crank.md`.

**Legend:**
- **[have]** = the knob is in `knobs.csv` today.
- **[new]** = add it to `knobs.csv` (default value shown).
- **[pending]** = it rides on a card that isn't answered yet. Build it behind its knob, with the fallback shown.

## Part 0: the frame (build first, then every step uses it)
| # | Build | Notes | Knobs |
|---|---|---|---|
| F1 | **Tutorial switch** | off = the old start (no pile, everything unlocked, no lines or hints). The bot and playtests use off. | `tutorial_on` 1 [new] |
| F2 | **Objective line** (top left) | one string + a counter, driven by a step list (`Resources/Data/tutorial.csv`: step, text, counter source, goal). Each step opens only when the one before is done. The line is gone after step 12. | — |
| F3 | **Hint table** (`Resources/Data/hints.csv`: id, trigger, text, skip_if) | shown **once** each. If skip_if is already true when the trigger fires, it never shows. One hint on screen at a time, 6 s. | `hint_show_s` 6 [new] |
| F4 | **Research by doing** | 6 trigger techs, each a telemetry counter reaching a goal, then the unlock. | the goals in the steps below [new] |
| F5 | **Build menu shows unlocked items only**, with a 2 s glow when a new one appears | — | `unlock_glow_s` 2 [new] |
| F6 | **The rigged start** | the spilled pile at the engine. Everything else is locked except the hand **and the chest** (the chest is open from the start: storage isn't a lesson, and the pile overflow needs it). | `start_coal_pile` 20 coal + `start_ore_pile` 10 iron ore [new]; `start_belts` 24 [new] |

**Player text:** no casino words, and never "wave" or "raid". Use the strings exactly as written below.

## Part 1: the steps
| # | What the player does (objective line) | Done when | Hint on trouble (trigger → text; skip if) | Unlocks | Knobs |
|---|---|---|---|---|---|
| 1 | "Gather the spilled coal and ore (0/30)" | 30 items picked up | no pickup for 20 s → the pile glints (no text) | — | `start_coal_pile`, `start_ore_pile` |
| 2 | "Fill the fuel and ore basins" | load ≥ `ignite_min_load` and it has ore | coal only in the trays → "Add ore: coal burns, ore becomes bars" | — | `ignite_min_load` 8 [new], `ignite_needs_ore` 1 [new]. Trays: `fuel_tray_cap` 12, `ore_tray_cap` 24 [pending sys-engine-trays]. **Fallback:** today's mouths, with the text "Feed the engine past the line". |
| 3 | "Climb to the lever and crank the engine awake" | ignite | 3 off-beat pulls → "Pull on the chuff" | — | hand-crank knobs (`Design - hand crank.md`). **Fallback if the crank isn't in:** a single key to ignite; pull every later step 20 s earlier. Lever on the Pulpit (`lever_pos` pulpit). |
| 4 | "Shift gears (0/3)" | 3 shifts | released too early twice → "Let go when the needle is in the band" | — | `first_burn_floor_s` 60 (burn 2: 40) [new]: burn 1 can't flame out |
| 5 | "Ship the burn, then walk down and pick up the bars" | first ship + bars picked up | bars on the ground 15 s → they glint | **ship once → hand mining tool** | — |
| 6 | "Mine coal (0/15)" | 15 coal mined by hand | 3 off-beat strikes → "Strike in time for a twin" | — | `mine_time_s` 0.8 [new, was `MineTime` 1.4], `mine_rhythm` 1 [new]. Vein at 17 m (start area S2). |
| 7 | "Feed it again before it cools" | second burn ships | it goes cold the first time → "Cold engine: the field runs at half speed" | **mine 20 by hand → drill** | `burn_eat_s` 2.5 [new, was `BurnEat` 1.5], `cool_grace_s` 20 in tier 0 [new, was `CoolGrace` 10] |
| 8 | "Place a drill on coal" | a drill placed on ore | placed off ore → a red outline (no text) | — | — |
| 9 | "Belt the drill to the engine" | a belt chain carries an item into a tray | a wrong item on a typed lane → "This tray takes coal" / "This tray takes ore" | **carry 30 by hand → belt** | `start_belts` 24 |
| 10 | "Put an inserter beside the ore tray" | an inserter drops into a tray | placed not touching a tray → the tray's edge tiles light up | **belt 20 tiles → inserter** | — (any edge tile works) |
| 11 | "Feed two kinds of ore together" | the first combo: a ship whose burn held **2 or more different raw ores** (e.g. iron + copper). Coal does not count: every burn already needs coal + ore | 3 burns with one ore only → "Mix two ores for a combo" | **first combo → research desk** | — |
| 12 | "Pick your first research" | a tech picked | — | the objective line ends here; research is the goal list from now on | — |
| 13 | "They're taking your ore. Stop them." (shown when the first Siphon group reaches a drill) | the attack is over | 5 s of no fire while they steal → "Click to shoot" | — | `first_raid_min` 4 [have]; `first_raid_by_min` 12 [new]; `first_raid_siphons` 10, `first_raid_hunters` 3, `first_raid_groups` 6 [have]; `group_gap_min_s` / `group_gap_max_s` [have] |
| 14 | (no line: the pounce tell shows itself) | — | hit by a pounce → "Dash to the side: [Space]" | — | `hunter_pounce_tell_s` 0.5, `dash_m` 3, `dash_cd_s` 1, `first_raid_hunter_dmg_mult` 0.75 [have] |
| 15 | "Rebuild from the outline" (only if a building was destroyed, otherwise skip) | the ruin is rebuilt | — | **kill 10 → wall** | `building_hp` 25, `ghost_on_death` 1 [have] |

**When it's quiet again**, the message is "Quiet again. Lost: …" (raid addendum A).

## Part 2: after step 15 (hints only, no more objective lines)
| Hint | Trigger | Text |
|---|---|---|
| wall | the first hole chewed in a wall | "They chew through walls. Mend it before the next push." |
| meltdown | the first meltdown | "Too hot: shift sooner, or feed less coal." |
| new side | the next engine side opens | "A new side of the engine is open." |
| Knocker | the first Knocker seen | "That one goes for the engine." |
| sockets | the first socket item picked up | "Fit it to the engine at the lever." |

## Part 3: the six unlock counters (research by doing)
| Tech | Counter | Goal | Unlocks | Knob |
|---|---|---|---|---|
| T1 | ships | 1 | hand mining tool | `unlock_ship_n` 1 |
| T2 | items mined by hand | 20 | drill | `unlock_mine_n` 20 |
| T3 | items carried into a tray by hand | 30 | belt | `unlock_carry_n` 30 |
| T4 | belt tiles placed | 20 | inserter | `unlock_belt_n` 20 |
| T5 | combo burns | 1 | research desk | `unlock_combo_n` 1 |
| T6 | kills | 10 | wall | `unlock_kill_n` 10 |

## Pass check (Coder's bot first, then someone who's never played)
- **Bot with `tutorial_on` 1:** reaches step 12 by 8:00 and the first attack at 8–12 min.
  - first ship by 2:00;
  - first drill by about 3:30;
  - first belt by about 5:00.
- **Each hint:** fires at most once. A clean bot run shows 0 hints.
- **`tutorial_on` 0:** gives today's game exactly (no regressions for the bot passes).

## Build order (the Coder's path)
1. F1–F6.
2. Steps 1–5 (needs the crank, or the fallback).
3. Steps 6–10 and the unlock counters.
4. Steps 11–12.
5. Steps 13–15 (needs the raid addendum A/B code).
6. The Part 2 hints.
7. The bot pass.

## Answers to the Coder (2026-12-02)
1. **The combo (T5):**
   - It counts when a ship's burn held 2 or more different raw ores. Coal + iron does not count.
   - Step 11's text is now "Feed two kinds of ore together".
   - The second ore comes from the start area's second vein (the Level Designer places it).
   - Today `Tune.Combos` is false. Count it in telemetry anyway, so T5 works with the combo line off.
2. **The chest:** open from the start, with no counter. The wall stays on kill 10.
3. **Fallbacks:**
   - Step 3 is hold F to ignite until the hand crank exists.
   - The first-10 retune values wait for the Lead's OK. The tutorial's done-when goals don't depend on them.
