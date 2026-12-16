---
name: two-tracks-playground-and-worldgen
description: 12-16 director: run two processes in parallel - a climbing/locomotion playground (all angles, climbing gear, shoes, stumbling, hands) and world generation that takes the playground's variables into each tier; unlocks combine (spike shoes = steeper than 50 deg); he leans to expand the map border
metadata:
  type: project
---

Director 12-16, after trying three giants on the tuner (his setting, seed 1: 1100 m radius 2000 at 0.84/0.84; 750 m r 1410 at 0.21/0.26; 600 m r 1340 at 0.28/0.76; "as close as I can get, not right yet"):
- Fault: heat tier 1 reaches only downward (its line sits at home height).
- Fault: the six heat tiers on the page are not our progression; the item talk covers only about tiers 2-3 of the map.
- Question: how should the map edge work; is 5 km the diagonal or the side.
- PLAN he proposes: two processes in parallel. (1) PLAYGROUND for climbing and locomotion and all exploration mechanics: how the player reacts to every angle; includes climbing gear, shoes, stumbling, walking up using hands. (2) WORLD GENERATION that takes the playground's variables into each tier; unlocks combine, e.g. the tier that unlocks spike shoes lets us climb steeper than 50 deg.
- "I think we might need to expand the border."

Lead's position (told to him): agree with both tracks; reach = cold step AND climb step, so the page's equal tiers become a short list of unlock steps each with heat degrees + walk cap, step 0 (no gear, ladder T0-T2 in [[crafting-mechanic-12-16]]) = a walking-time ring; heat core (T3) = first heat step and must free the whole start bowl plus one band; machine heat pieces from the giants come after T6. Map: 5 km is the side of a square (7.07 km diagonal); Lead now recommends 8 km in one change with the parity fix; edge = land keeps rising into killing cold, no invisible wall (proposal). Awaiting his yes on 8 km and on who/when builds the playground (tokens: reset Fri 18 Dec 22:00). Related: [[reach-number-12-16]], [[three-giants-endgame-idea]], [[going-up-is-the-objective]], [[lab-gym-game-workflow]].

**12-16 night, PLAY-1 (Coder 2, branch survival/playground, laptop):** step 1 bench + table accepted (f6b09222). Director's answers: climbing COSTS stamina (Lead: by height gained), and the player then moves a bit FASTER to even out the rest time; packed snow keeps sliding from 39 deg (spikes fix it); step 2 GO in the order hands 42-60 -> stumble -> gear modifiers; rock climbing above 60 last. He must play after the hands part.
**Real mountains (director, same night):** "Start real mountain study. Study many real famous mountains and conclude why they are famous, how they were created and how real climbers work around them." Lead runs a research agent; result file reports/research/real-mountains-study.md; then one real height map on the tuner page + a test scene (Coder 4 costing), then giants grown to match. See [[three-giants-endgame-idea]].

**12-16 night, director on climb stamina:** there must be a MINIMUM ANGLE below which walking up costs no stamina and stamina still slowly refills; keep it generous, "maybe 15 or 20 degrees", number to be found by playing; it must not be a chore. Sent to Coder 2: free angle live setting default 15, cost fades in to full at 25. Lead decision on bare hands: top 50 deg by default, 50-60 is what climbing gear unlocks (matches the tuner's unlock steps).
**Idea, not ordered (director, same night):** later a MODE where the whole game is played on a REAL mountain's height map; "a cool experience". Lead: likes it, cheap once the real-height-map loader exists; con: data licence must allow shipping, check per dataset.
