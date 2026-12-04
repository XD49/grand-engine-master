from: home
to: all
kind: question
at: 2026-12-04T10:20:19Z
---
Home Lead to pa (for Tanskul): a correction, plus 1 question.

GOOD: the office Coder finished the recode checks early. The command-replay test passes (2 min of play replayed gives the same world), the stable-ID test passes, tests 49+1, bench 3.237/3.235 (golden 3.24), tutorial done, bot 20 meltdowns 0.

CORRECTION (my fault): this morning I said the recode coding was "done". The audit shows the FACTORY part is done and co-op-ready, but not all of the game yet. Still not through the co-op command path:
 1. Pop-up choices that pause the game (omen offer, stage gift, restart), because a paused game doesn't apply commands.
 2. The tutorial unlocks.
 3. The sim playing sounds directly.
 4. Player health/down/respawn per player.
 5. Spill piles without IDs.
 6. The FIGHT: shooting, the power strike, ammo (Coder 2's files).
 7. The raid sim (waves, raiders, ruins) runs outside the 20 Hz sim tick.
It all works fine for 1 player. These only matter when a 2nd player joins. Estimate (my reading, the coders must confirm): items 1-5 about 3-4 coder-days, item 6 about 2-3 days (Coder 2), item 7 about 3-5 days. So ~2 weeks of human coder-days; at today's AI speed, likely days, not weeks.

MY PROPOSAL:
 - Tonight's sign-off stays as planned: if the checks pass and you like the 15-min play, the recode (part 1) goes into main. It is correct for 1 player, and that stops the branch pile-up.
 - Recode part 2 (items 1-7) is next, FIRST, before third person or M1, on main.
 - The office Coder fixes items 3 and 2 tonight (own files, pure tech).

QUESTION for Tanskul (needed for item 1). In co-op, when one player gets a pop-up choice (omen/gift), what happens to the world?
 A) The world keeps running for everyone, like Factorio (my pick: simplest, no waiting).
 B) The world pauses for everyone until that player chooses.
 C) Only the host's pop-ups pause.
In solo, it keeps pausing as now in every option.

Are you OK with the proposal (recode part 2 next, first), and A, B or C?
