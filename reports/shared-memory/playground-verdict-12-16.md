---
name: playground-verdict-12-16
description: 12-16 director played the climbing bench; did not want to walk up anything; faults in his order = base speed slow, deep snow extremely slow, uphill slower again
metadata:
  type: feedback
---

Director played the Playground hands build (e46cc321) on 2026-12-16 late: "I don't want to walk up anything at all."

His three faults, in his order:
1. Speed with no penalty is already slow (walk 1.73 m/s).
2. Walking in snow is extremely slow; crossing 80 cm on the flat just to reach a lane was already annoying.
3. Uphill is slower again; the snow penalty alone stopped him from even trying the slopes.

**Why:** penalties stack (base speed x snow depth x slope curve x stamina x exhausted crawl); each is realistic alone, together they kill the wish to go up, which is the game's objective ([[going-up-is-the-objective]]).
**How to apply:** never add a movement penalty without showing the stacked result at the worst common case. Lead's proposals told to him (NOT decided): faster base move, snow depth as a softer penalty answered by early gear (snowshoes) and by packed trails from your own footprints, one price uphill (stamina only). Supersedes the "realistic slow" reading of [[realistic-movement-greybox-body]] where they clash; see [[giant-scale-verdict-12-16]]. Also 12-16: home beside a river instead of a lake is fine.

**Later the same night (important, softens the above):** he really likes the feeling of the first night and is NOT sure he wants the base numbers changed; "barefoot I don't want to walk anywhere, which might be the right feeling". Scaling to a high mountain needs "a lot of transition". He wants gear to try against the barefoot numbers before judging. Lead's stance told: keep today's numbers as tier 0; progression = each gear removes one penalty (snowshoes: snow depth; spikes: slope; etc.); the "kind set" is what full gear gives, not a new base. Snowshoes test key (G) ORDERED on the bench from Coder 2.

**VERDICT after trying the snowshoes key (12-16 late):** "this is the right direction, already feel the relief from it". So: base (barefoot) numbers STAY as the harsh tier 0; relief comes from gear, each piece removing one penalty; the relief itself is the reward. Snowshoes test: depth x0.4, no help above 25 deg.

**12-17:** director likes the walk/run multiplier he set himself on the laptop that night and wants it saved as the new default (value: x1.45 = walk 2.18, run 3.48 m/s on firm flat ground). He notes the faster base also helps now that the starter base has more slope (120 m flat start).

**31 Dec 2026, first play of the one window (director): "can we have walking lose less walk speed ? about half less" + "walking up hill".** DECIDED: walking uphill loses HALF as much speed (new number move.uphill_loss_share 0.5, stand-in he tunes). Lead's reading, told to him: only uphill walk/run speed; stamina cost uphill, refuse and scramble angles, snow slowing, load and wind stay; machines keep their share of the player's slowing, so they gain the same. Ordered at the office on office/play-fix-1.
**31 Dec night, more from the same play (director), DECIDED as stand-ins he tunes:** (1) "Walk in snow.. less penalty = Halved" (move.snow_loss_share 0.5; this softens the 16 Dec "harsh on purpose" by his own word). (2) "Hauling wood = less penalty * 0.3 (I want penalty amount to only 30 percent of today)" (haul.loss_share 0.3). (3) Bench = 4 sticks, "bench should be the easiest" (was 6 wreck metal). (4) BUILDING NEEDS A REGROUP, his words: "building is very confusing... I cant seem to build on the actual game land.. it wont allow me to place on the uneven surface for the wall.. and I cant seem to be able to get wood to the camp.. so i cant build column too.. we need alot of woods now.. the process is by walking first.. it felt like it taking too long". Lead asked the office for facts (what refuses uneven ground, every piece's cost, wood and minutes for a first 2x2 shelter, three cheapest changes); nothing built before his yes. Lead's note: halving the sticks the same night works against (4).
**CORRECTED minutes later (director): "No. The problem is not halving the stick. I also have 50 stick in my pack too. And the bundle that sitting neatly nearby the wreck. That can all go too. Only leave the stick for me to pick from the real world generation. It is still plenty. The problem for me building is i cant place the wall. That is it."** So: sticks are PLENTY even halved (do not propose more sticks or cheaper pieces); the hand-laid stick bundle at the wreck goes (sticks only from world generation, fits no-hand-placing); the ONE building fault = a wall cannot be placed on real uneven land. Ordered at the office as a mend tonight: wall/post taken on any walkable ground, foot goes down to the ground. Lead's lesson: he named one fault; I widened it into a wood-economy problem that he does not have.
**Same minute: "Remove the stick in my pack too": a new world starts with NO sticks in the pack (he had about 50) and no bundle at the wreck. Ordered at the office.**

**1 Jan 2027 ~01:30, play of 67923c3d4 (director), six points:** (1) FAULT "cant light a match on any kindling"; (2) FAULT "dont encounter enemy at all.. heard that they came but cant find it.. didnt come to my fire"; (3) IDEA "rocks formation are some landmark.. need to have some loots there.. or maybe it spawn with dead corpses"; (4) IDEA "can we haul dead body.. and put it into the fire ? also robot body ?"; (5) CHECK "i spawn quite high.. walked down 3-4 cliffs and still not at the bottom"; (6) "remove the watcher old giant body, now it is a light house" (ordered; beam and gaze stay). 1, 2, 5, 6 sent to the office (cause first); 3 and 4 in talk, nothing built.
