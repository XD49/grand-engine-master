# Art 3D: world-scale rules check (home brief 10)

Office Art 3D, 2026-12-04. Read from `origin/inbox:msgs/20261203-234350-home-to-office-brief.md`.

## What I understand (5 lines)
1. **Rule 1:** the sim is 20 Hz data. My clips, glows, UV scrolls and VFX only show the sim's state; they may freeze or skip far away, so nothing of mine may set a rate or a timer (the sim number wins; the anim is stretched to fit it).
2. **Rule 2:** no object per item. Item visuals are instanced near the player only, and any pile, rack or socket of mine shows a **count**, never real items. Rubble and spills are fixed meshes or decals, not physics.
3. **Rules 3-4:** idle buildings need a cheap "asleep" look with no anim. Far away there are no GameObjects or colliders, so raiders only exist near a player and must be cheap there (rigid rigs, no skinning, low tris, LOD-safe).
4. **Rules 6-7:** third person is the main view. I judge size and readability from eye height (1.6-1.8 m) first, iso second. Nothing of mine assumes one player or one camera.
5. **Rules 8-10:** flat ground, cliff/water/fog edges, and "something every ~200 m" later is a big Art cost. I promise no dense far-ring content now.

## Things of mine that break or bend a rule
| Asset | Rule | Issue | Fix (keeps the feel) |
|---|---|---|---|
| Hoist + Gantry v01 (PARKED) | 1 | Its up transit is 4.09 s against Systems' 3.77 s: the anim is setting the timing | When unparked: the sim sets the 3.77 s; I retime or let the code scale the clip. The bucket shows a count, not items |
| Forge `Socket_Charge1..3`, Chest `Socket_Contents`, Assembler `Socket_Work` | 2 | Fine if driven by counts. They'd break the rule if the code spawned real items there | Doc note for the Coder: count → mesh swap or instanced pile only |
| Wall v3 `Wreck` rubble | 2 | None: it's static mesh in the state group, not physics | None |
| Machine lamps and glow windows, Splitter chevrons | 1, 3 | None, but there is no "asleep" look yet | Stage 1: a dim lamp and no scroll when asleep, set by the code from the sim state |
| Siphon / Glowplug anims | 4 | None: near zones only; rigid rig, 280 / 400 tris | Far raids are a sim rule (Systems' call). No art is needed for them beyond the "arrived" look |
| All my s0 check renders | 7 | Hero and factory views are high iso-ish cameras; there is no eye-height view yet | From now on every check sheet adds a 1.7 m third-person view first |

Nothing of mine is a locked design, so none of it needs the director.

**World rules check:** this file is the check itself (all 10 rules). Replaced by brief 11's per-doc line; the eye-height views it promised are done (`*_eye.png`).
