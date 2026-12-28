---
name: play-3-feedback-12-09
description: 12-09 late laptop play of a8ea30aa - outposts should take chest/wall/turret/arm/belt without heat (maybe no heat limit at all), sack overfill bug, build view must not see more than third person, raid wipes base too fast, respawn with ammo
metadata:
  type: project
---

Director, Wed 9 Dec 2026 ~23:40, after playing a8ea30aa on the laptop (third play of the day, see [[play-2-feedback-12-09]]).

**Wants (fix jobs briefed same night):**
- Outposts: chest, wall, turret, arm (inserter), belt must be placeable where there is no heat. He is also thinking of dropping the "no placing without heat" limit entirely, so the player can pick any spot as a starter area and turn it into the base ("it might be harder, that is all"). Not decided; Lead's position: place anything anywhere, machines only RUN while warm.
- Bug: put a drill down, start drilling, pick it up: sack shows 24/10. Picking up must respect the limit.
- Build mode (top view) must show no more than third person does (same fog/visibility), or players use it to spot enemies.
- In gun mode you must still be able to click a building to open its window.
- He died to a gang of raiders, respawned with no ammo, died again, whole base wiped. Buildings must take x2 to x3 longer to destroy; respawn with some starter ammo.

**Open:** "we should talk about the first progression a bit more. Let's discuss."

**How to apply:** heat is a condition for running and surviving, not a wall for placing, unless he says otherwise. A lost raid must leave a way back ([[make-it-hard]] still holds: hard, not unrecoverable).

**Batch 2, ~00:00 Thu 10 Dec:**
- DECIDED: one placing rule everywhere. Anything can be placed anywhere; machines run only where there is heat ("the same as electricity in Factorio"). The player may start the factory at the ore vein instead of the given start. His morning ask "smelter at the outpost" is replaced by this general rule. (Coder 3: ring1_place_cold ships 2.)
- What felt most wrong: the starting sequence and the items we unlock: timing and order of what we gather. Almost everything is unlocked at the start, so there is no progression, he does not know what to craft next, and it feels skippable.
- Moving items is the hard part, not the walking: items go into chests he did not want and he spent half his time taking them out again; loading and unloading ore on the sledge was the final straw (the dragging itself was fine). With the bugs, he could not continue.
- Wants every step thought through carefully: what the player does to reach the next step, and whether there are OPTIONS: build the factory first and defend, or explore first. There must be something to do for both factory and exploration at every moment.
- Verdict: mood OK, likes the blizzard; "the rest doesn't make me feel good yet", "still very bland".

**Lead's proposal given (not approved):** two unlock tracks: factory track opens by making things; exploration track opens by finding plans in the war zone's wrecks and bunkers (Subnautica-style); always one visible next goal on each track. Lead owes a one-page progression chart with pictures before any coding of it.
