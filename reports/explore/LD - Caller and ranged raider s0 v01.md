# Caller + ranged raider: stage-0 grey boxes v01 (Level Designer, 2026-12-05)

Working names only. Sizes come from Systems' Fight specs E3 v01 (§7 Caller ~2 m, §8 ranged ~2.5 m). Colours are grey-box only.

- Card: `ArtSource/Creatures/Caller/LD - Caller and ranged raider s0 v01 card.png`
- Blend (both raiders, 2 poses each + the shell ring + scale line-up): `ArtSource/Creatures/Caller/LD_Caller_Ranged_s0_v01.blend`
- Renders: `ArtSource/Creatures/Caller/renders/`, `ArtSource/Creatures/Ranged/renders/`
- Scripts: `tools/blender/make_ld_raiders_caller_ranged_s0.py`, `tools/level/ld_raiders_card.py`

## Shapes
| | Caller (~2.0 m) | Ranged raider (~2.4 m) |
|---|---|---|
| Silhouette | Thin upright body on 3 legs, with a big **flared horn (bell)** on its back | A wide, low **shell on 4 legs**, with a **mortar tube** standing out of it |
| Walk pose | Horn laid back 35°, legs together | Tube laid back 40° |
| Plant pose | **Calling:** legs splay into a tripod, horn straight up, arms up. Glow on the bell rim, a glowing chest core and an amber ring on the ground (r 1.6) | **Firing:** legs spread, body lower, tube up and leaning toward the target, muzzle lit. A red **shell ring r 2.5 m** on the ground (the 1.0 s tell) |
| Why | A bell = a siren, so "it's calling" reads from the shape alone; the tripod says "it's stuck here, go now" | A tube = it shoots from far; slow and heavy-looking matches 1.5 m/s |

## The 3rd-person read (4.5 m behind, 2.4 m up, 28 mm)
- **At 25 m both read** in a crop and in a pack of 8 Siphons, and their tops make them stand out: a bell for the Caller, a chimney for the ranged raider. At true size the Caller is only ~25 px tall at 1080p, so the **call glow has to be bright and emissive** to win in a fight (Art/VFX).
- **At 35 m the ranged raider is tiny** (~20 px). Its red shell ring is the clearest read. Each shot needs a **muzzle flash + smoke puff** so the player can find where it is firing from (VFX).
- The walking poses read less than the planted ones. That's OK: the planted moment is the one the player must react to.
- Hitboxes: the Caller's thin body is a hard target. If the bots miss too much, aim at the core (×1.5 damage while calling, per spec).
