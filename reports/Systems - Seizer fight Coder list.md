# Seizer fight (v2 "parts", shape B): Coder list and bot plan (for home)
office-Systems, 2026-12-03. The rules:
- `reports/explore/Systems - Seizer fight v2 (Bile Titan study).md` (§3 and §7);
- v1 `Systems - Seizer boss fight.md` as the base.

The director picked "parts" on of-sys-seizer-fight, on Art's shape B (crab, arms raised). **Start from Step 4 of `Systems - Raider ladder v1 Coder list.md`** (spawn, body, hp, walk, seize, fed/cold, camera). This list adds what v2 and shape B change. Every number is a knob.

---

## Step 1. Grey box in shape B (until Art's model lands)
- A wide, low body on 8 legs. Two arms raised high over the hump with open claws. Two big stacks on the hump (the feed chutes). The firebox low in front (~2–3 m up), violet `#A86CFF`.
- Hit boxes: body (×0.1), firebox door, 2 chutes, 2 shoulder couplings (~5–7 m up).
- Movement: it **sidles** sideways at full `seizer_speed` 1.5 and turns at 45°/s.

## Step 2. Breakable parts
| Part | Hp | Takes | Broken = |
|---|---|---|---|
| Feed chutes (2) | `seizer_chute_hp` 15 each | gun ×1 | Both broken: feeders can't refuel it, so once cold it stays cold |
| Arm couplings (2) | `seizer_coupling_hp` 25 each | gun ×`seizer_coupling_gun_mult` 0.3, Stroke ×2 | One: that arm hangs, grab and Hurl tells +0.4 s. Both: no seizing, no grab, no Hurl |
- Part damage also counts toward body hp at `seizer_part_to_body` 0.5.
- **The Power Stroke counts as a vertical column** over its radius, so it reaches couplings high up.
- Telemetry: `seizer_part_break` (part, time awake, by gun or Stroke).

## Step 3. Moves changed for shape B
| Move | Tell | Knobs |
|---|---|---|
| Grab the Master | The claws open wide and draw back, and the firebox flares (1.2 s). Then the claw comes down from above. Escape as v1: 10 damage to the door, or a Stroke | v1 grab knobs |
| Stomp | The front legs rear up and the body slams down (1.0 s); 40 damage in a 3 m circle in front | v1 stomp knobs |
| **Hurl** (new) | One claw lifts a seized building or a slag lump above the hump and glows (1.5 s), then throws it up to 30 m: 30 damage in a 3 m splash, knockback. A thrown building is lost. At most once per 10 s | `seizer_hurl_range_m` 30, `seizer_hurl_dmg` 30, `seizer_hurl_r` 3, `seizer_hurl_tell_s` 1.5, `seizer_hurl_cd_s` 10 |

## Step 4. Death and the wreck
- Sways for 1 s, then the legs splay and the claws crash forward: 40 damage to anything 6 m in front and under the body (`seizer_fall_m` 6, `seizer_fall_dmg` 40).
- The violet fire streams to the engine: heat set to 90 on the carry-over curve with a ×1.5 lift (`seizer_kill_heat`, `seizer_kill_lift`).
- The wreck stays as a solid object. Hand-salvage it for `seizer_wreck_gears` 20 + `seizer_wreck_circuits` 4.

## Step 5. The march and the engine grip (v1 §4)
- After `seizer_march_after_min` 10 it marches on the base with its Knocker escort.
- At the engine it grips the face: heat H drains to cold in `seizer_engine_drain_s` 10, ignition is blocked, and there's **no integrity damage**.
- 20 damage drives it off, or kill it.

## Step 6. For Art (through the Office Lead)
v2 §7 shape needs:
- couplings visible in a lighter metal;
- 2 big chute stacks;
- claws that open and close, plus a hold-above-the-hump pose;
- a broken-arm pose;
- front legs that rear up;
- a lying-wreck pose;
- the firebox kept low and in front.

## Bot plan (PC1, home; batch L3 extended)
The bot needs to:
- shoot the chutes and feeders first;
- dodge during grab and Hurl tells;
- aim at the door.

| Batch | Runs | Measure | Pass |
|---|---|---|---|
| S1 | 4 seeds × 60 min, the bot attacks nest 2 | fight length, downs, parts broken and their order | 60–120 s; ≤ 1 down per fight |
| S2 | Same | hurls landed vs dodged, buildings lost to hurls | ≥ 60% of hurls dodged |
| S3 | Parts-first bot vs door-only bot | fight length | Parts-first is ≥ 30% faster |
| S4 | The bot ignores the nest for 10 min | marches that reach the engine, heat lost | Runs where the bot attacks within 10 min have no march |

## If the body becomes concept 13 + B's arms (card of-art-seizer-13-or-b, open)
See v2 §8. Swaps:
- 2 feed chutes → **1 tail ramp** (`seizer_ramp_hp` 30; broken = it can't be refuelled);
- Siphons climb the spine in a line, and those knocked off die;
- the firebox sits ~4 m up, front-facing, between the arms;
- **no sidle**: it walks forward and turns at 45°/s;
- **add a tail sweep** (`seizer_tail_dmg` 25, 4 m arc behind, 1.0 s tell, every 8 s);
- bot S1 also measures ramp-break time and tail-sweep hits.
