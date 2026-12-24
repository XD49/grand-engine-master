---
name: first-raid-verdict-12-20
description: 12-20 director's verdict on the first raid (siege-join 1ee9fd5a) - fun as it is but rough, felt tension, high ground + ammo nearby is very nice; four asks (last pulse blast, real fire for thaw, swarm pile-climb try, fences joining into a solid box)
metadata:
  type: feedback
---

Director, 20 Dec 2026 ~03:10, after playing survival/siege-join @ 1ee9fd5a (first-raid preset, ammo box refill, speed x1.45). Locked as git tag `first-raid-fun-12-20`.

"I think it is fun now as it is but it still very rough... however I did feel the tension.. and if I place myself nicely on the high ground with ammo nearby then it is very nice."

His four points:
1. **Last pulse blast:** when the core is ready to take, the last pulse should be strong, pushing and killing some nearby enemies, so the area near the core is empty for a moment and he can choose to run in and escape without killing everything. In his play he never got a chance to run in; he had to kill all of them.
2. **Thaw vs fire:** he expects embers do not count, a real fire is needed. That is already the rule (SwarmSleeper: a flame within 2.5 m of the fire spot; fire out = thaw stops at once, progress held, pulses and waves stop).
3. **Swarm walking on each other and climbing walls:** wants to TRY it, does not expect it to work; the old version must stay available ("it is already fun but want to try more").
4. **Fences placed 2x2 or 2x3 join into a solid box**, so there is a floor without a new block type. He asked the Lead's opinion; not decided.

**Why:** the first-raid fun check ([[first-raid-one-fun]]) now passes for him in rough form; the fun he names is positioning (high ground, ammo near) and tension.
**How to apply:** protect that fun: any new swarm ability that removes high-ground safety goes behind a switch, off by default, until he says otherwise. Keep balance levers his ([[bots-check-bugs-only]]). Lead's own opinion on 4, not his: yes to try, but only together with an answer to built high ground (pile-climb or gnawing), and a ring bigger than 2x3 inside stays a hollow pen.

**Same night, his answers ("agree all"):**
- Final blast also stuns the enemies for about 2 seconds.
- Point 4 CHANGED by him: not a solid box. A FLOOR piece rests on the walls (2x2 of walls gets a flat top), plus a structure system: when the swarm gnaws down a wall or column, the floor crumbles unit by unit. "It would look cool to start losing your floor while fighting." Sketch ordered from Coder 2 (FLOOR-1), he sees it before any build.
- Swarm pile-climb try: agreed as proposed (off by default, old version kept).
- **Player body:** he prefers the grey Mannequin, "because it is not distracting". He was right that the one world shows it: CampRig forces body "Mannequin" at runtime (CampSettings.plainBody), and the siege scene has no CampRig, so it showed the hooded "B no pack". The Lead and Coder 4 had told him both scenes were the same from the scene files; that was wrong. Lesson for the Lead: a scene-file comparison misses runtime overrides; when he says what he saw, check the runtime path before contradicting him. Fix ordered: AnimSettings.defaultBody = "Mannequin" (one source).

**2026-12-24 ~19:00, director: "Yes, ammo box at the sleeper".** The crash-world sleeper raid gets the ammo box of the 12-20 raid (tag first-raid-fun-12-20), behind a live switch. Why: the walk-gate bot died 10 of 10 with ~128 rounds against ~310 needed, and Systems' earlier count (585 rounds) that his "ammo as is" answer rested on was wrong. The five cases at the crash stay.
