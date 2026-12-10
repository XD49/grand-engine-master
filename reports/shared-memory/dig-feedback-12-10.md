---
name: dig-feedback-12-10
description: Director's official Survival_Dig2 playtest notes (12-10): bigger tools, aim follows during the swing, snow placement control, explore levelling
metadata:
  type: project
---

Director played Survival_Dig2 on 2026-12-10 (official pass). His words, condensed:
- **Shovel:** likes picking snow up and putting it down, but it is hard to use when he cannot control where the snow lands. Debating (a) no side pile at all, or (b) two steps: scoop, then drop at the same crosshair. Work area too small for gameplay: twice as big, both pickup and pile.
- **Pick:** double the area and double the depth per swing. The hit must follow the crosshair while the swing plays (he turns with the mouse during the swing); it was fixed at the click.
- **Raise:** double the area and double the height.
- **Level:** wants the mechanic explored more; reference = Valheim (levels to the height the feet stand on).
- No verdict yet on ground option A/B/C.

**Why:** tools felt too small and imprecise for gameplay. **How to apply:** dig tool sizes are gameplay-first, not realistic-small; any tool with a wind-up resolves its target at impact, not at click. Related: [[foundation-terrain-decisions]], [[realistic-movement-greybox-body]].

**Same evening, follow-up:** saw no difference between ground options A/B/C (Lead takes A, the cheapest). Flattening ladder as he pictures it: a hand solution by late early game; a vehicle in mid/late game that flattens a whole base easily (support Valheim-style players who flatten everything before building). Purpose = base building, not travel. On how much digging matters: he says he may be biased by Valheim (ore mining, trenches against trolls), has no answer, wants to "try a little bit".

**Decided same evening:** levelling uses a planted STAKE as the height reference (his "good idea"), never the feet height, because we stand on snow or platforms (his Valheim complaint). Job S0-DIG-3 approved and briefed to Coder 4.

**12-11 Survival_One play (laptop), director:** tools "still a bit wonky". Level tool keeps making a snow pile nearby, landing on ground he just flattened ("quite buggy"); his idea: when levelling, make the snow flat too or turn it into packed ice. Snow/ground "very pixelated" (0.5 m one-grid steps, near-black bare ground in blocks). Holding left click keeps scooping with snow on the blade, read as a bug. He also asked what he should be looking for in a test scene: give him a short "what to judge / what to ignore" list with every scene.
**Approved 12-11 ("go ahead with both"):** LEVEL-PACK = the level tool packs loose snow in place (about a third of its depth, flat, no pile; shovel is the only tool that moves snow; packed is not blown and walks at full speed), plus a clear loaded-blade cue; SMOOTH-1 = drawing-only smoothing of the 0.5 m grid (soft snow edge, frozen-earth ground colour). Both with Coder 4.
**12-11 shovel rule (director's design):** hold left click = ONE big scoop (grows to about 2-3 normal scoops), carried on the blade while held, never digs again during the hold; release = throw at the aim point. Reason: the repeating dig ate the pile he was aiming at when he turned to drop. With Coder 4 inside LEVEL-PACK.
