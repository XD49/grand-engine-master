# Tutorial: the COLD step v01 (Systems)
Systems, Sun 6 Dec 2026. **PROPOSAL.**
- **Rules it teaches:** Locked systems-warm-ring-v01 + M1 on one page v03 §5, §7.
- **What it is:** an event step, like the Shoot step (13). It isn't in the fixed order. It fires on the first real COLD, so the lesson is the real loss, not a warning in advance (make it hard).
- **Build:** Coder 1, after going dark. UI owns the font and placement.
- **Words:** engine/world words only. Sentence case, no "!", no numbers on screen.

## The steps
| Step | When it triggers | On screen (3-4 words) | The goal test (one line) | When it's skipped |
|---|---|---|---|---|
| **C1 The fire is out** | The first time the COLD timer reaches 0, after step 7 (Keep it hot) is done | **"The fire is out"**, then the objective **"Crank the Engine awake"** | Done when a ship refills the COLD timer | Never skipped. The step can't trigger if he never goes cold; it waits for his first COLD, however late |
| **C2 Stay in the warmth** (a hint, once) | During COLD: the Master is outside the ring and has lost 12 hp to cold | **"Get inside the warmth"** | Done when he's inside the ring, or when the COLD ends | If C1 is done before he ever stands outside the ring while COLD |
| **C3 The frost takes it** (a hint, once) | During COLD: the falling edge freezes his first building | **"The frost stopped it"** | Done when that building runs again (the ring rolls back over it) | If C1 is done before any building freezes |
| **C4 Everything froze** | The first time the ring reaches zero (full freeze) | **"Everything froze"**, then the objective **"Bring coal to the fire"** (0/8) | Done when the chamber holds ≥ 8 coal (`ignite_min_load`), and then a ship | Never skipped: the first full freeze always shows it, so no save can get stuck on not knowing the jump start |

## Notes
- **C1 never says "half speed" or "five minutes".** The engine ring on the HUD turns ice blue (locked lean HUD) and the frost edge moves: you can see the cost. The old cold line ("a cold engine runs your machines at half speed", GM step 7 reword) is **retired**. C1 + C3 replace it.
- **No warning before the first COLD.** The engine ring counting down is the only warning, the same as on every later COLD. Teaching it before the loss would be a gift.
- **C4's counter** is the only number on screen, and it's a count, like "Mine coal (0/15)". It points him at the starter seam, which never runs dry by hand.
- **During a raid:** C1 and C4 wait to show until no raider is within 20 m, but at most 10 s. The timer and the frost don't wait.
- **The bot (PC1):** log `tut_cold_c1..c4` with times. Pass: C1 before 0:25 on a first-timer run is normal; C4 should be rare (≤ 1 run in 5).
