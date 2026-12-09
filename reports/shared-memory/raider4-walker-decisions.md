---
name: raider4-walker-decisions
description: "12-09 director's picks for the four-legged raider: spike legs, glow eye (no gun), gallop when fast, breaks into pieces on death; code-driven movement"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-08T18:58:46.914Z
---

Director, Wed 9 Dec 2026, on the four-legged raider (his own model, `ArtSource/Creatures/Raider4/`):

- Legs end in spikes (no foot part; two moving parts a leg). He may model one leg; the Lead mirrors/splits with `tools/art/raider4_split_legs.py` and `raider4_spike_legs.py`.
- The gun barrel is gone: a glowing eye instead. This version is melee (the Lead's pick: leg stab; he has not objected). A gun walker would be a later, second enemy kind.
- Fast run = gallop (he asked to try it; Blender test `v02/Raider4_s0_v04_gallop.mp4`, gallop above 3 m/s). He has not yet said he likes the look.
- Death: **explode into pieces** ("agree.. explode to pieces"), not ragdoll. Lead's notes: halve the throw distance, cap and fade the pieces.
- Armour that falls off when shot first: he asked if it is possible (yes); not yet ordered.

**How to apply:** the Unity movement job (one Coder session, bench scene, after ring 1 pass 1) carries walk + gallop + leg stab + break-apart death; movement is by rules, no hand animation. See [[enemy-must-be-aggressive]], [[art-method-rigid-machines]], [[models-not-code]].

**Update, Wed 9 Dec (later):** the Unity bench exists (RAID-1 + RAID-2 by Coder 2, merged into explore/frontier-ring1 c907aa27; `Raider4Body` is the adapter). The director ordered the **swap into the game** ("I want the raider swap in"): job RAID-3 for Coder 1, right after W1 and before SNOW-1, behind knob `ring1_enemy_raider4`. Still open: raider faster than the player, eye size (6 cm now), armour fall-off.

**12-09 13:00:** director asked Art to REDO the raider model with Tripo ("mine doesn't look that good"), keeping procedural animation; concepts first, his pick, then the model. The decisions above still hold.

**12-09 ~13:30, concepts round 1:** director: "I don't like Bell for head, same as monitor for head ... I like it to be more like A [tick: hub body, X legs, dome head] however we need to find a way to make it unique to our game." Rule: no object-as-head designs. Round 2 = A's body plan plus one idea from our world (halo ring gear, radial-engine body, stolen ember core).

**12-09 ~13:20, round 2 pick:** director: "I like B1 Ring bearer. But make the gear full circle. This one. Looks crookeed. And can it rotate the gear really fast to attack us ?" Lead read it as A1 (ring-bearer tick; B1 was the wolf) and told him. So: tick body + a true full-circle, level gear ring that spins fast as its attack (ring saw). Concept revision first, then the ~100 credit model. The snow wolf stays an idea for a later enemy.
