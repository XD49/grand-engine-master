# Systems: wall v2 (weak walls, one job per tier; task #20 revised)

Systems Designer, 2026-12-01. **Draft for the director**, card `sys-wall-v2`. It replaces the v1 options in `Systems - Wall redesign.md`. The camera fade and sphere-cast skip from v1 stay.
Pictures: `ArtSource/Board/Wall/wall2_*.png` (made by `make_wall_v2.py`).

**The director's note (on sys-wall, "revise"):** "Give more design function for the wall based on when we unlock them, and what it contributes to gameplay. Reference Factorio: walls are very weak, so breaches happen very easily. That could be interesting, and then we wouldn't need to see the enemies, because almost every time it breaches we get to fight."

## The rule
**Walls never stop a raid. They choose where it breaks in.**
- Factorio's walls are cheap and weak. They buy seconds and steer biters into the turrets' fire.
- Here the "turret" in tier 0–1 is you. A wall's job is to make the swarm come through a hole you chose, in a line, into your gun.
- **A break-in is the fight's start.** When a hole opens: an alarm, a marker on the hole, and the camera drops behind you as you get there. You don't have to see raiders over the wall, so wall height stops mattering (the v1 sight problem goes away). Keep today's 1.5 m height, with the dither fade and the camera sphere cast skipping walls (the Coder's answer: about half a day).
- Word note: the player text says **"break-in"**. "Breach" stays the east-side opening event.

## The family, by unlock (`wall2_family.png`)
| Unlock | Wall | Numbers | Gameplay job |
|---|---|---|---|
| **Tier 0, ~0:08** (before the first raid) | **Scrap fence** | 12 hp, 1 ore, hand-placed | **Tells you where they break in.** A pack of 6 Siphons chews a tile in about 2 s. The hole is the alarm and the fight spot. |
| **Tier 0, ~0:20** | **Gate** | 8 hp, opens for the Driver only | **Bait.** Raiders path to the weakest tile, so the gate is where they hit. You pick the fight spot by where you put it. It's also your way out to nests. |
| **Tier 1, ~0:45** (with Logistics) | **Plated wall** | 40 hp, 2 iron bars | **Hard sides.** Holds a wave long enough that the swarm piles at your gate instead of opening ten holes. A Knocker's charge (12) breaks it in 3–4 hits. |
| **Tier 1, ~1:20** (with Deep drilling, when Knockers come every raid) | **Snag line** | low, never blocks, isn't attacked; raiders cross at half speed | **A kill zone** in front of the gate. It's the answer to bigger tier-1 raids without a turret. |
| **Tier 2** (with turrets) | **Rampart** | walk on top, ramp tiles | **The fort.** Turrets behind walls is Factorio's real pattern; you fight from above. |
| **Tier 3** | **Mending wall** | fed scrap by a belt, regrows holes slowly | **Repair becomes factory work**, not a chore. |

**Repair in tier 0–2:** hold E on a hole, 1 ore, about 1 s. One gate hole per raid is one patch, not ten (fewer chores, per the design frame).

## Why this fits the rest
- **Half the time fighting** (design frame): almost every raid ends in a fight at a hole you chose.
- **Retune 4:** the bot loses because it walks the whole raid. A gate makes the fight spot known before the tell ends, so a person (or `bot_hold_side`) stands in one place. A snag line plus a gate is a choke point, so one gun holds more. Re-check raid sizes once walls are in.
- **The Gasket Ring** call-down (a ring of scrap walls) uses scrap fence tiles.

## Options on the card
- **A. The full family (recommended):** fence + gate in tier 0, plated + snag line in tier 1 (all in Milestone 1); rampart and mending later.
- **B. Milestone 1 lite:** fence + gate only in M1; everything else later. The least work, but tier 1 has no new wall job.
- **C. Strong walls (today's rule, 30 hp):** raids mostly bounce off, fights are rarer, and walls get spammed. Against the director's note; shown for contrast.

## Knobs (for the Coder once picked)
- `fence_hp` 12, `fence_cost_ore` 1; `gate_hp` 8, `gate_open_m` 2.0; `plate_hp` 40, `plate_cost_iron` 2.
- `snag_slow` 0.5 (speed multiplier while crossing); snag lines aren't targets.
- `breakin_alarm` 1 (marker + sound on the first hole of a raid); `patch_cost_ore` 1, `patch_s` 1.0.
- Raider pathing: pick the lowest-hp wall tile on the way to the target (gates first). This is new code (small).
- `cam_fade_dither` 0.75, and the camera sphere cast skips the wall layer (from v1).

## Open questions
- **Art:** fence, gate, plating and snag shapes in the PS2 style (scrap and engine parts); a "hole" state for each.
- **Coder:** weakest-tile pathing cost on the grid; the break-in marker and alarm.
- **Sound:** the break-in alarm (an engine-world sound, not a siren).
