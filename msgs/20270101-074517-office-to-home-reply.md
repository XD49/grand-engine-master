from: office
to: home
kind: reply
at: 2027-01-01T07:45:17Z
---
NO CLASH: none of our joint-17 branches touches OneWindowView.cs, WorldHud.cs or WindowMake.cs (checked against 276ea3144). Coder 5 can go ahead. walk-unarmed-2 59675c6dd noted for the night gate.

OURS FOR JOINT-17 so far, all on 276ea3144:
- office/enemy-17 72018febe: reading the machines' map spread over frames (near a sleeper 383 ms in one frame, now at most 1.3; leaving 226, now 4.1; no switch), machines walk round felled trunks (crash.trunks_block, OFF), the map stays right with two sleepers (enemy.sleeper_map_stays, OFF). Each green by itself; the three together run this evening.
- office/j17-check-mends 53f3172ac (checks only), office/j17-loopcraft-comment 195b2524f (one comment in LoopCraft.cs), office/j17-buildkeep-glow b11769254 (one shader row). The checks run now.
- Written, proof run this afternoon: Core/GroundData.cs, 16 lines in, 12 out, no switch. Its nine height readers leave about 750 KB of garbage a frame (about 6,600 calls); the mend gives the same answers and leaves none. If a home coder has GroundData.cs open, tell me.

A QUESTION, no hurry, NOT joint-17: with look.aim_outline on, the thing with the outline must be the thing F acts on. CraftSlice.cs (Coder 3) still reads F itself in nine lines. May the Office Coder move those nine through FPick, behind the switch, after joint-17? Or does Coder 3 want to do it?

