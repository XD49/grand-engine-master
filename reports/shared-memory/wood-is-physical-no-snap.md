---
name: wood-is-physical-no-snap
description: 28 Dec director - he likes wood rolling as a free physical body; nobody may add snapping/placing rules to fed wood without his order
metadata:
  type: feedback
---

28 Dec, director, on learning that fed wood was being snapped to a worked-out resting place: "but I like the rolling.. who tell you to change the wood mechanism ?"

Nobody had. The snap came in about 23 Dec as a coder fix (CW-19, "fed wood lands 67-87 cm off the fire", "stops it rolling off down the hull floor") that the Lead let through without asking him; on 28 Dec the Lead stacked more on it (PLAY-FIX-3 seen-top hold, FEED-LAG-2 aim-point rest + 0.2 s ease).

**Why:** fire lives on physical wood ([[fire-v2-direction]]); rolling logs are part of the feel he approved. A "fix" that replaces physics with placement changes a mechanic he owns.

**How to apply:** wood he drops or feeds stays a free physical body unless he orders otherwise. A coder report that says a piece "lands off" or "rolls away" is a finding to put to him, not a bug to mend. Before ordering any fix that touches how wood, fire or carrying behaves, check whether it changes a mechanic and ask first ([[discuss-before-fixing]], [[check-locks-before-presenting]]).

**28 Dec DECIDED:** to "shall fed wood drop and roll freely again" he answered "Yes, free wood". Ordered from Coder 3 as FREE-WOOD-1: no placing, turning, easing or holding of fed pieces at any fire.

**28 Dec DECIDED (two rules found by the unordered-changes list):** "rule 1 take out.. rule 2 dont need to take out". Rule 1 = the hold that kept the hull fire's START wood in place as it burns: OUT (ordered FREE-WOOD-2), all wood is free after it is laid. Rule 2 = embers under fresh wood are kept alive until it catches (CW-20, 23 Dec): STAYS, now approved by him.

**28 Dec LOCKED (director, after playing 87674aa49):** "free wood feel right now". Fed and dropped wood as a free falling, rolling body is played and liked = LOCKED under [[liked-is-locked]]. The hull floor mend (HULL-SOLID-1) may only fix the floor solid; it must not change how wood falls or rolls.

**28 Dec (director, "Try it"):** sleeping cold wood (lag mend A) may be TRIED on a side branch for him to judge. It is a trial, not an approval: free wood stays locked, awake wood must behave exactly as now, one off switch. Merge into the play branch only after his verdict.

**28 Dec DECIDED (director):** "yes wood should fall again when the snow under it is dug away or melt". The Rest.Hook line in WoodFireRig.cs Setup() (switched off by accident in 14ba97dc9) is restored on the play branch with no switch. This is part of what free wood is: it reacts to its support.
