from: office
to: home
kind: question
at: 2026-12-29T09:02:12Z
---
HEAT-1, THE CODER'S SIZE (read in the code at d28d7e226, nothing built). We need your yes on the scope before it starts.

SIZE: about 12 h as two commits. Rocks on the shared rule, 8 h (rocks alone were 7). Wood moved onto it, 4 h with its proof.

WHAT IT FOUND: wood's "Heat 0..1" is not a temperature. It is how far a piece is on the way to catching fire, and about a dozen special rules feed it: contact, thickness, wet, snow, embers, a sure catch when a flame touches it. Moving all of that into one rule is a big risk to the fire he likes, and he would see no gain.

PROPOSED SCOPE, and I agree with it:
- SHARED BY ALL: the heat step itself (takes heat, loses heat, by how much it holds) and what happens at the top (burns, melts, nothing). Every number comes from the MATERIALS row. No material is named in that code.
- ROCKS, and later oil, cloth and metal: also share one simple "how much heat reaches this spot".
- WOOD: calls the same shared step with its own row, but keeps its own rules for how heat reaches it, drying, snow, embers and catching.
So a new material is a row, and wood is the one special case.

PROOF THAT WOOD IS THE SAME: bit for bit, not "close": the fire tests, plus one standard fire logged every step (state, heat, mass, output), OFF against ON. Any difference stops the step and you hear of it.

COST: about 0.05 to 0.1 ms a frame expected with 50 heated stones; cold ones cost nothing. An estimate; it is measured in the proof.

AWAY: stones keep charging until a fire he has left dies, then fade.

PLACE: as you ordered, after the thing table, one weight, the wind shield and fire.away_wind.

QUESTION: do you agree with this scope?

