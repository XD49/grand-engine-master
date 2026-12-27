**Answer: the gate's bot is at fault, not the game and not batch without graphics.** cw40 stands him 1.2 m beside the lying tree. AXE-MIX-1 cut the axe's lying-wood reach to 1.3 m from his chest, so his chest is 1.35–1.67 m from the stem on every try: outside the reach. The game then does what AXE-MIX-1 round 3 asks: no target, no guide, and no swing. Stood 0.55 m from the stem, the same bot cuts the same tree at e0e19ed41 in batch `-nographics`. The mend is one line of gate code; the game needs none.

AXE-CUT-1, Office Coder, 2026-12-27. Branch `office/axe-cut-1` from e0e19ed41. Only gate logging and one gate switch were changed; no game file was touched. All runs: cw40, clothes, seed 1, run 1, batch `-nographics`, Unity 6000.6.10f1, one Unity at a time.

## The runs

| Commit | What it is | Cut step (5) | Result |
|---|---|---|---|
| 778586049 | the last join before AXE-MIX-1 | **ok**: 3 cuts, guide on the stem, 2 strikes each | **green**: CLOTHES ON |
| 8a0bed311 | AXE-MIX-1 comes in (merges 18079f1c6 / 840285b61: the reach goes from 2.4 m to 1.3 m) | not run | — |
| 809d9662a | hull camera round 2, just before the round-3 merge 27bf719d1 | FAIL: 12 tries, guide False, swings go into the air ("the axe bites only wood") | red |
| e0e19ed41, gate as it is | the join in question | FAIL: 14 tries, 0 strikes, 0 swings started | red |
| e0e19ed41, `-cwCutNear` | the same, but he stands 0.55 m from the stem | **ok**: 4 cuts in a row, guide on the stem, 2 strikes each | step 5 green; red later at step 6 (see below) |

Correction to the brief: the join just before AXE-MIX-1 is **778586049**, not 809d9662a. AXE-MIX-1 first came in at 8a0bed311, and that is where the reach cut landed. 27bf719d1 (round 3) only added the "quiet outside the reach" rule. The cw40 gate code is the same at 778586049 and 809d9662a (0 changed lines in CwProbeClothes.cs), so the change from green to red comes from the game's reach and not from the gate.

809d9662a shows the reach cut alone: the swing still starts, but finds no wood. e0e19ed41 adds round 3: the swing is held back (`AxeTooFarHolds`).

## Question 2: the 14 tries at e0e19ed41 (logged per try)

From `cut_lines_e0e19ed41_red.txt`, each try logged before and after the button:

- **His distance:** 0.99–1.26 m flat from the stem. Chest to the stem's bark: 1.35–1.67 m. The axe's lying reach (`pieceReach`, measured from the chest, `WoodAxe.cs:251`) is 1.30 m. **Out of reach on all 14 tries.**
- **Axe in hand:** True on all 14.
- **The axe's guide:** on nothing on all 14 (neither `OnPiece` nor `OnTree`). `WoodTooFar()` was True on all 14.
- **The crosshair ray:** it ends on the stem's own collider (`trunk`, CapsuleCollider) on 13 of 14 tries, 0.11–0.14 m from the mark. Try 1 ends on the ground 0.41 m from the mark. **So the aim is good.**
- **Did the swing start:** on try 1, 1 swing started with 0 strikes. On tries 2–14, 0 swings started. `dig.AxeTooFarHolds` rose by 210 on try 1 and by 241 on each later try, that is, on every frame the button was held. **The game held every swing back, as designed.**

Where this happens:
- `Dig2Rig.cs:406`: axe in hand, no other target, and `AxeWoodTooFar()` True, so `AxeTooFarHolds++; return;`. This is the round-3 rule.
- `WoodAxe.cs:251` (`PieceOk`) drops any piece with `SegDist(Chest, A, B) - R > pieceReach`, so `PickTarget` (`WoodAxe.cs:267`) can never pick the stem.

With `-cwCutNear` (`cut_lines_e0e19ed41_near.txt`): he stands 0.44–0.63 m flat from the stem, and chest to bark is 1.04–1.16 m. The guide is on the thin tree, `WoodTooFar` is False, 2 swings start each try with 2 strikes into wood, and `AxeTooFarHolds` rises by 0.

## Question 3: does home's green axe gate cut lying wood?

Yes. `Loop/Editor/AxeWorldGate.cs:186-200` lays a 3 m trunk 4 m ahead of him and checks two things:
- From 1.45 m (just outside the reach), holding the cut does nothing.
- From `AXE_AT_M` (default 0.9 m from the log's middle), the overhead cut cuts rounds off it.

So home's gate does test lying wood. But it places its own log and stands him inside the reach on purpose. It never meets cw40's 1.2 m side stand.

## Question 4: my CLOTHES-CW-1 gate

Its cut step is the same code. It also stands at `mark + perp * ±1.2 m` (`CwProbeClothes.cs:296` on office/clothes-cw-1) and aims at the same mark. It cut on 8ca10b18a only because the reach was still 2.4 m there. There is nothing to port except the stand distance, and `-cwCutNear` already does that on e0e19ed41: 4 cuts.

## The mend (gate only, for home)

In cw40 step 5b, change the stand from `±1.2f` to `±0.55f` and the arrive tolerance from 0.35 to 0.15 m, so his chest is inside `axe.pieceReach`. That is exactly what `-cwCutNear` does in this branch's commit. If home wants it to follow future reach changes, the stand can be taken from `axe.pieceReach` instead of a fixed number. This repeats the AXE-MIX-1 round-4 fix home already made to the old Loop gate (0f1b95144: "stands him inside the new reach, gate only"); cw40 was missed then. **No game change is proposed**, so there is no red-before / green-after game commit.

## Left open (not part of this job)

- **cw40 is still red after the mend, at step 6** ("the bench is built from 3 pieces carried to it by F in 480 s"). In the near-stand run he carried one piece per trip, got stuck once on the way (touching his own held log and the body keep-out), and the step's clock ran out with the bench at 3 of 4. 778586049 passed the whole run, so something between 778586049 and e0e19ed41 made the carrying slower. This was not studied here; it needs its own job.
- cw40 coat-only (`-cwClothes 0`) was not rerun here.

## Files

- `cut_lines_*.txt`: the cut and AXECUT lines of each run.
- Full logs are local only (`GE-axe-office/proof-logs/`, `GE-axeold-office/proof-logs/`).
- Gate code: `GrandEngine/Assets/_Survival/CrashWatch/Editor/CwProbeClothes.cs`:
  - an `AXECUT try N` line before and after each cut try
  - the `-cwCutNear` switch (default off, so the gate runs as before without it)
