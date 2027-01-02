---
name: fire-v2-direction
description: 12-12 director's fire direction after the cut talk: fire lives on physical wood, spread threshold for forest fire, shovel snow buries, fires last longer, torch, oil must pour; tree cutting redesign separate
metadata:
  type: project
---

Sat 12 Dec, director's answers in the fire cut talk (see [[discuss-before-fixing]]). He agreed with the Lead's keep/merge/cut table and the one-interaction idea, with these notes (his words condensed, not yet a build plan; plan needs his yes, [[plan-needs-approval]]):

- Embers stay for some time, how long depends on wind and blizzard, then the fire goes out.
- Simple spread rule WITH THE WIND, so the burning-forest vision really happens.
- First instinct: all wood can catch fire; wood is physics-based and can be pushed around (shovel or similar); fire happens on the wood itself: a log catches at one end and we carry the other end. A big log placed on the fire burns where it touches and spreads along it.
- Oil does not work as pouring: it drips on the floor and does not connect to the fire.
- A picked-up burning stick = a temporary torch for a few minutes (not 30 s).
- Agreed: fires last longer in real time.
- Falling snow buries an untended fire, linked to wind: a wall that blocks the blizzard stops the burying.
- Wood placed around the fire to dry must NEVER catch, unless the fire passes a threshold.
- Forest Burning Threshold: above a certain fire size the fire becomes uncontrollable and spreads to nearby wood/trees (a reward for playing around).
- Shovelled snow puts fire out, and can fight a forest fire too.
- The tree cutting system is "quite bad", hurts fire tending a lot; redesign it as its own separate talk.

**Why:** 21 rules / 153 settings / 11 keys read as bugs; he wants few, visible, natural rules.
**How to apply:** every fire brief is checked against this list; Lead's reading (mine): fire becomes a state of wood segments, a campfire = burning wood close together. Related: [[fire-easy-juggling-hard]], [[fire-play-feedback-12-11]], [[fuel-day-clock-big-rounds]].

**APPROVED 12-12 (before he slept):** "Agree everything you mention is correct.. we can go slow and step by step to make sure it is right just like how we did the snow." He will not playtest until it is ready. Lead gates each step. Order: 1 loose-wood segments, 2 torch + embers, 3 trunks, 4 snow buries, 6 forest fire, 7 shovel push, 5 oil last (parked). Coder 3 on survival/fire-wood-1, new scene Survival_Fire2; Coder 4: FLAME-5 then the new view; PIT-1 parked. His "2. yes park snow first" I read as: park oil (my question) and the finer dug-pit snow; confirm when he wakes.

Correction from the director: he meant PARK OIL (confirmed). The finer dug-pit snow (PIT-1) is parked on the Lead's own recommendation, which he can reverse.

**14 Dec, EMBERS decided in direction (build later, after the one-night play):** embers that carry their own heat and light things downwind are OK, but only from a REALLY BIG fire: flames about 2x the player's height, "already visually scary". That is when embers start appearing and flowing to other things, including our furniture and house. Exaggerate the visual a bit so the look tells the danger BEFORE the danger happens; it answers the player who chooses to push the fire. Ties to his 12-11 "how big can I make it". A normal campfire throws no igniting embers. Coder 3 proposed the rule (firebrands via Spark(), rate grows with fire power); gate currently changed to match today's rule (nearest downwind branch only).

**14 Dec, match rule (director AGREED):** with a match in hand, C lights the thinnest dry unburnt piece within 15 cm of the crosshair line (camera to first ground hit, reach 2.6 m); a stick lying over the tinder does not block it; the label names the piece the match will light, label and C never disagree; if nothing can light the label says why. Reason: Fire2Play had silently failed since the 12-13 cut-1 merge (stick landed over the twig's middle); a player with ONE match could lose it to the aim. Coder 3 builds it on trunk addc3854.
**3 Jan 2027, DECIDED (director): "drop torce should keep burning where it land"** = a dropped or thrown lit torch keeps burning where it lands. Ordered from Coder 4: switch fire.torch_lives_dropped on survival/fire-light-fix-1, torch judged as a torch (own path, no change to haul.one_weight for other wood), can still spread to wood against it, co-op world state. Also to time: torch lasts ~50 min by code with the standard stick.
3 Jan, DECIDED (director): "item 3 yes mend the smoke color" = Coder 4 mends the yellow-green smoke (FireView Honest + Lit, keep the hue), switch fire.smoke_hue_keep, on survival/fire-light-fix-1 after the dropped-torch run.
**3 Jan 2027, DECIDED (director) fire shadow flicker: "can we rank the fire with moving average instead ? ... so small ficker wont shuffle it... and when we change from one fire to another.. it fade slow transition of like 2 seconds"** = shadow-casting fires ranked by a moving average of strength; a change cross-fades over about 2 s. Coder 4 ordered: switch fire.shadow_steady, rows fire.shadow_avg_s 3, fire.shadow_fade_s 2, margin guard instead of the hard 6 s hold.
