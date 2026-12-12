---
name: fire-play-feedback-12-11
description: 12-11 evening play on 74bda288 - director likes playing with fire ("how big can I make it"); his list of faults and wishes, incl. burn the whole forest
metadata:
  type: project
---

Director's evening play, Fri 11 Dec 2026, build 74bda288 (Survival_Fire with the Deadtree Forest test). His words: "overall I like it. It almost feels like playing with real fire, however it's still not there yet." The first fun he felt: "how big can I make the fire" - an innate wish to play with fire.

His notes:
- Laid twigs near the fire to dry them; they caught (spread rule) and became side fires. He could not pick the leftovers up or move them into the main fire.
- X cannot be aimed: new sticks went into the outer side fire, never the main one.
- Wants to look down further to aim at the floor; fine if the character's head fills more of the view.
- Dragged a whole log into the fire and poured oil on it: it did not catch. Wants that to work.
- Wants to be able to burn the whole forest ("that would be so cool").
- A big fire burns him when feeding: the feed reach must grow with the fire.
- Asked earlier whether there is a maximum of wood on a fire (there is none).

**Why:** this is the first time he named a core fun in the survival build; fire as a toy is the thing to protect and grow. Links: [[fire-realistic-oil-weapon]], [[systemic-game]], [[start-camp-dead-tree-forest]].
**How to apply:** judge fire work by "does it let him play with it and see it answer". Lead's proposal (waiting for his yes as of 12-11 evening): 1) small fixes (look down, aimed X, reach grows, take pieces back, side fires merge, smoke before catching); 2) trunks burn + oil on them; 3) trees and forest burn, with real cost (the wood supply).

**Correction from the director (same evening):** twigs catching beside the fire is OK and very realistic, not a problem. The bug is the result: a side fire and dark charcoal he can do nothing with (cannot move it or make it one fire with the main one). Do not weaken the spread rule; fix the handling. FIRE-PLAY-1 briefed to Coder 3 on that basis (take pieces back, side fires join, aimed X, reach grows, look down). Steps 2 (trunks + oil burn) and 3 (forest burns) still wait for his yes.

**Approved by the director (same evening):** "I want to be able to carry the fire" (lit piece in the hands = brand, a feature). Approved both next jobs: FIRE-PLAY-2 trunks + oil on trunks burn; FOREST-FIRE-1 standing trees and the forest burn (Coder 3 sends a short plan to the Lead first). New request: wood placed on the fire must stack and spread, not overlap in one spot, "because that's how fire grows too" -> PILE-1, Coder 4, survival/pile-1 (pile places + footprint grows with the pile).

**Brand cost approved (same evening):** a carried burning piece goes out after about 30 game seconds; a burning round is too hot to carry. Briefed to Coder 3 inside FIRE-PLAY-2.

**Later the same night (12-12 early):** director approved the oil plan (hold O to pour where you look, trail while walking, flame runs along it, oil soaks what it lands on) -> into FIRE-PLAY-2. Bigger note, his words: the fire interaction "still bothers me... a bit too complicated and not responsive somehow". He wants to slowly add wood and watch a small fire turn into a tall teepee bonfire, and "having more air means bigger fire". Reference picture: ArtSource/Board/Reference/_src/fire/2026-12-12_director_teepee_bonfire_in_snow.webp (teepee of sticks, tall flame, melted snow pit glowing orange, dusk). **How to apply:** every piece added must visibly answer within about a second; shape of the pile drives the flame; cut labels, thresholds and keys the player must hold in his head.

**Approved 12-12 early:** remove the catch threshold (every dry piece catches on a living fire, slower when thick; the "fire too low" warning goes) and remove wind eating a match (a match always gives its flame; whether the lay takes stays on the rules). Brand: hard end at 30 game s (Coder 3 had built minutes-long brands before the decision reached it). Direction to remember: he prefers fewer hidden rules and instant answers over simulation punishment.

**12-12 on the new flame stills (director, verbatim):** "I dont think the fire is anywhere near good enough yet. I think the edge has to has more gradient in alpha. Currently it looks very blocky. Not transparent." Flame must be see-through with soft alpha edges; do not call the flame look done or freeze it before he says so (Lead did, wrongly).

**12-12 play of 5e53176f:** "the fire burn instantly is abit weird": wood thrown in must make the fire GROW SLOWLY to the new size (real seconds, visible). Asked if snow can be thrown on the fire (V does it; he did not know).

**GROW-1 rule (director 12-12):** the real-seconds catch time per piece type is a delay before burn-down starts; nothing burns down before it is burning.
