# 13:15 GE check-up: agenda (Sat 5 Dec)
Lead, 10:40 Bangkok. Everything in one talk (the PA's note: the 15:00 batch moved here). **Most-unblocking first. ★ = Lead's pick.** Each answer unlocks the work listed next to it.

## 0. Done since this morning (FYI, no decision)
- B1 locked messages, E1/E2 raiders fight back, recode part 2a-c: on main (05eec77e).
- Fight Gym + 300-Swarmling test (167 fps): on main (efb2af49). Fight Gym 2 (dummies, raid replay, swarm start 20/75/150 m): on main (8266306e). **Try it:** F1 → Fight Gym, F4 panel.
- LD Gym sketches, UI hotbar/inventory mockup, GM names + story cross-check, Systems fight specs: committed.

## 1. The smelter (~10 min). Unlocks Coder 1 for ~4-5 days
**Test result** (throwaway branch `lab/smelter-continuous`; report `reports/Coder - Throwaway smelter test.md` on that branch):
- It works. Idle 9.5 bars/min; held hot 56-73 bars/min; 0 meltdowns. Pause on empty/full, out after ~4 min starved, F relights.
- **Surprise:** even idle, it smelts faster than today's ore supply (~7-8 bars/min). So a speed boost mostly empties the trays and then waits.
- Real build: **~3.5-4 days** (+0.5-1 for slots, recipes, drill boxes). The bot, tutorial and stage gifts all need rework.

**Decision 1a: what does heat buy?**
- A. Speed + extra bars per ore (your original words).
- ★ B. **Extra bars per ore + noise only.** Speed stays fixed, a bit above supply, and grows by research (slots).
  - Revving always pays: it turns scarce ore into more bars.
  - The price is coal and raids ("the roar calls them").
  - Coder 1's idea; the Lead agrees.
- **Want to feel it?** Coder 1 can open the branch on this PC with `smelt_on 1` for a 5-min try before you pick.

**Decision 1b: the 10 picks, all at once** (yes to all ★ / change any):
1. Output full → pause, keep fuel, lamp ★
2. Fuel burns only while smelting ★
3. Ore in by hand + belts + inserters ★
4. Raids drawn by rev/heat noise ★
5. Heat fades over ~2-3 min ★
6. Report screen removed; a toast ★
7. Slots 1 → 2 → more by research; 3.2 s per bar ★
8. Factorio recipes; B2 folded in ★
9. Bigger drill boxes (50 / 150) ★
10. First drill on any ore; iron + coal first ★

**Decision 1c:** cracks past the red: ★ hidden as today / a visible drip.
**Note:** ~3× more bars → Systems re-prices all tech and building costs (part of the spec job).

## 2. Fight picks (Systems, 5). Unlocks Coder 2
1. Evolution A ★
2. Swarmlings in raid 1, a pack of 16 ★
3. 1 bar → 2 clips ★
4. Turret researched at 18-25 min ★
5. Hand-craft make list ★
- Plus: **the plain-data raider sim goes into recode part 2** (Coder 2) ★ yes.
- Plus: turret split: Coder 1 does the placing, Coder 2 the firing. Needs an LD grey box ★ yes.

## 3. New way to plan (his version). Unlocks QA + the roadmap rewrite
`reports/Lead - New way to plan v01 (PROPOSED).md` (v02 inside).
1. QA = ★ grow Playtester PC1 / a new chat
2. Approved queue depth ★ ~1 day per coder / ~2 days
3. QA checks ★ every merge / only big ones

## 4. Game plan from the story (the planning job; we work it until tonight)
`reports/Lead - Game plan from the story v01 (DRAFT).md`: M0-M8, each with a creative goal + technical objectives.
Start with the 7 starred questions that unblock the most:
1. Smelter (above)
2. Save/load: ★ right after M1
3. The cold: a body-warmth meter / mood only
4. An expedition = the same world further out / a separate area
5. The base while he's away: ★ fights alone with turrets / pauses / hit harder
6. Who the Master is: ★ D, the Apprentice
7. Prologue: played / told

## 5. Quick picks (yes to all ★ / change any)
- **GM:**
  - Names Whistle / Slinger / Swarf ★
  - Pry bar opens a face, not a "key" ★
  - Only the how-to plates readable at 0:00 ★
  - Beats follow the count of faces opened ★
  - Lost ones become the Hands ★
- **UI:**
  - K1 make list ★
  - Held-item line for 3 s ★
  - A palette click puts the building in your hand ★
- **LD:**
  - One Fight Gym floor ★
  - Swarm run-up 150 m ★ (you can now feel 75 vs 150 in F4)
  - B2 field 128 m ★
- **FYI:** B1 option (a): a Lab is needed only once "labs" is researched.
