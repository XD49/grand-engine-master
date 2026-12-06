# M1-11: stages 1-3 + the tutorial with no gifts, v01 (Systems)
Systems, Sun 6 Dec 2026. **PROPOSAL.**
- **Locked 12-04 cut-omens-gifts:** omens and gifts are cut, and nothing replaces them. Systems retunes stages 1-3 and the tutorial, and re-homes or drops heat A1 'luck'.
- **The code cut is done:** `reports/Coder - Omen and gift cut.md`, branch `coder1/omen-gift-cut`. A stage end is now a flash, and play goes on.
- Hard rule: 100% = the stage's optimum.

## 1. What the gifts used to give, and what replaces it
| Lost | Was | Now (hard, no gifts) |
|---|---|---|
| Stage-end gift pick | Free stock or a mend, every stage | **Nothing.** The stage end is the Engine waking one step (a sound and a flash) and the warm ring growing 15 m (coal 50 m × 0.3 per stage, Locked systems-warm-ring-v01). That growth is the reward, and it's earned. **It's kept only while the Engine is warm:** COLD shrinks the ring to zero in 5 min, so a stage's extra room can be lost |
| Omens | Multipliers on drills, belts and ore | Nothing. The factory runs at its honest rate |
| The mend pick | Integrity back for free | You mend by hand-feeding parts and shipping (locked coder-integrity-0). No change |

## 2. The stage clock (the quota stays; we check it, not soften it)
- **Code:** stage n wants `FirstQuota 2000 × 3^(n-1)`, so 2,000 / 6,000 / 18,000.

| Stage end | Optimum | First-timer (×1.3) | What it shows |
|---|---|---|---|
| 1 | ~0:15 | ~0:20 | Coal by hand + the first drill is enough |
| 2 | ~0:30 | ~0:40 | It needs belts + inserters at the Engine |
| 3 | ~0:45 | ~0:58 | It needs the shaft out to the iron + a combo feed. This is the M1 session's end |

- **Evidence today:** bot20 reached stage 2 at ~20 min with no gifts (12 ships, 12-05). The bot plays like a first-timer, so stage 1 fits.
- **The check (PC1, bot 45 min):** log `stage_end` times.
- **The only tuning knob is `quota`** (×0.8-1.2):
  - if the bot is past stage 3 before 0:45, raise it;
  - if it doesn't reach stage 3 by 1:00, lower it;
  - never add a hand-out.

## 3. The tutorial: free stock cut down
| Knob | Now | New | Why |
|---|---|---|---|
| `start_coal_pile` | 20 | **12** | One lighting (load 8, = the warm-ring `ignite_min_load`) + 4. The rest you dig (S1.6 "coal by hand"), which also teaches the jump start |
| `start_ore_pile` | 10 | **6** | Enough for the first ore + coal load (`ignite_needs_ore`) |
| `start_belts` (given at the belt unlock) | 24 | **8** | Enough to join one drill at ≤ 8 m. More belts are crafted from iron |
| `start_clips` | 6 | 6 (locked, director 12-05) | |
| `first_down_soft` | 1 | **0** (retune v02 §5) | The first down spills like any other |

The unlock-by-doing counts stay (mine 20 → drill, carry 30 → belt, place 20 belts → inserter, combo 1 → lab, kills 10 → wall). They teach; they don't give.

## 4. Heat A1 'luck': DROP
- **`luck_per_heat` 0.01 → 0.** It banked "luck" for a bigger stage-end offer, and the offers are gone, so it has nothing to feed.
- **Not re-homed.** Running hot is already rewarded honestly: the locked smelter's BONUS stage gives more output while the heat is high. A second hidden reward would be a gift.
- **Code (Coder 1, with the engine-core recode):** delete `Shift.AddLuck`, the `luck_bank` / `stage_luck` telemetry and the knob row. Delete the 4 `Omens` constants at the same time.

## 5. Pass marks
- **Bot 45 min:**
  - stage 3 between 0:45 and 1:00;
  - no stall from running out of coal before raid 1, even with the smaller pile;
  - log `ring_r` and `full_freeze` events. A first-timer bot may go cold; it must never reach a full freeze before stage 1 ends;
  - the tutorial done=True.
- **Human:**
  - "I had to dig before I could light it twice" is right;
  - "I ran out of belts" is right.
