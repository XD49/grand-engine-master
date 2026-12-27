**Part 2 answer: step 6 is also the bot, as a knock-on of the new stand, not the game.** At the close stand the bot's crosshair often fell off the 1.0 m mark. The axe cuts where the crosshair sets the ring (`WoodAxe.cs:220`, `Snap`), so cuts came off at 0.3–0.7 m. The 4 m trunk ran out, and he had to fell a second tree 102 m away. That long walk back, in the cold, is what failed step 6. With the gate mended (stand along the trunk, aim until the crosshair is on the mark), cw40 clothes is **green twice at e0e19ed41**: seed 1, runs 1 and 2, CLOTHES ON, 0 failed. **A player can build the bench at e0e19ed41 with normal keys: yes.** Nothing in the game refused or blocked him on the normal path.

**Part 1 answer:** the gate's bot is at fault, not the game and not batch without graphics. cw40 stands him 1.2 m beside the lying tree. AXE-MIX-1 cut the axe's lying-wood reach to 1.3 m from his chest, so his chest is 1.35–1.67 m from the stem on every try: outside the reach. The game then does what AXE-MIX-1 round 3 asks: no target, no guide, and no swing. Stood 0.55 m from the stem, the same bot cuts the same tree at e0e19ed41 in batch `-nographics`. The mend is gate code only; the game needs none.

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

In cw40 step 5b, change the stand from `±1.2f` to `±0.55f` and the arrive tolerance from 0.35 to 0.15 m, so his chest is inside `axe.pieceReach`. That is what `-cwCutNear` did in the part-1 commit. Part 2 found that this alone is not enough: see part 2 for the final mend. If home wants it to follow future reach changes, the stand can be taken from `axe.pieceReach` instead of a fixed number. This repeats the AXE-MIX-1 round-4 fix home already made to the old Loop gate (0f1b95144: "stands him inside the new reach, gate only"); cw40 was missed then. **No game change is proposed**, so there is no red-before / green-after game commit.

## Left open (not part of this job)

- **cw40 is still red after the mend, at step 6** ("the bench is built from 3 pieces carried to it by F in 480 s"). In the near-stand run he carried one piece per trip, got stuck once on the way (touching his own held log and the body keep-out), and the step's clock ran out with the bench at 3 of 4. 778586049 passed the whole run, so something between 778586049 and e0e19ed41 made the carrying slower. This was not studied here; it needs its own job.
- cw40 coat-only (`-cwClothes 0`) was not rerun here.

## Files

- `cut_lines_*.txt`: the cut and AXECUT lines of each run.
- Full logs are local only (`GE-axe-office/proof-logs/`, `GE-axeold-office/proof-logs/`).
- Gate code: `GrandEngine/Assets/_Survival/CrashWatch/Editor/CwProbeClothes.cs`:
  - an `AXECUT try N` line before and after each cut try
  - the close stand, first behind `-cwCutNear`. Since part 2 it is the default and `-cwCutFar` gives the old stand (see part 2)

---

# Part 2: why cw40 failed at step 6 (the bench)

All runs: cw40, clothes, seed 1, batch `-nographics`, at e0e19ed41 unless named otherwise.

## 1. The runs side by side

| Run | Cut step (5) | Second tree? | Trips (pieces each) | Carrying | Stucks | Result |
|---|---|---|---|---|---|---|
| 778586049, old gate | 3 cuts, 17 s, all 1.0 m | no | 4 (1 each) | 86 s | 1, at the crash site while searching for cloth | **green** |
| e0e19ed41, 0.55 m beside (`-cwCutNear`, part 1) | 6 cuts, 131 s; cuts 3 and 4 took only short ends (2.0 → 1.7 → 1.3 m) | **yes, 102 m from the bench** | 4 (1, 1, 1, 0) | 343 s, out of time at 3 of 4 | 1, on the way back from the far tree | red at 6 |
| e0e19ed41, first mend, run 1 (along the trunk, re-aim only) | cut 1 snapped to 0.7 m (crosshair stayed 0.80 m along after 5 re-aims) | yes, 102 m | 4 (1, 1, 1, 0) | out of time at 3 of 4 | 1 | red at 6 |
| e0e19ed41, first mend, run 2 | the same cut 1 | yes, 102 m | 3, then dead | — | 3, all on the way back from the far tree | DEAD (froze) |
| **e0e19ed41, final mend, run 1** | 3 cuts, 47 s, all 1.0 m | no | 4 (1 each) | 170 s total for step 6 | 1, the same crash-site stuck as at 778586049 | **green** |
| **e0e19ed41, final mend, run 2** | 3 cuts, 47 s, all 1.0 m | no | 4 (1 each) | 138 s total for step 6 | 0 | **green** |

So the longer walk is the cause, not a side issue. Every red run felled a second tree 102 m away and carried from there. Every run that cut the 4 m trunk into four 1.0 m lengths built the bench. (Lines: `step6_*.txt`, `cut_lines_*.txt`.)

## 2. One piece per trip

**It is not new, and it is not a refusal.** 778586049 also carries 1 piece per trip, 4 trips, and passes. The bot's carry loop takes a piece into his arms with F, walks, and sets it on the bench (`CwProbeClothes.cs`, step 6 loop). It does not try a second piece while his arms hold one. There is no refusing line to name, and nothing to compare between the two commits. Whether a player can carry two at once was not tested, because the gate never asks for it.

## 3. The stuck

- Every stuck in step 6 happened on the walk back from the **far tree**, at about (22–24, −130 to −136), 10–15 m short of the bench, with a log in his arms. The near run had 1 there. First-mend run 2 had 3 there, then froze before reaching the bench.
- The "touching" list includes `Hold (hosted)/log` and `Hold (hosted)/body keep-out`. Those are **his own carried log's colliders**. The gate's probe is a 0.75 m capsule, so they are listed on every stuck while he carries. They show he was carrying, not that the log blocked him. The ground rise ahead was small (0.00–0.16 m over 2 m).
- The gate calls it stuck when W is held and he moves less than 0.3 m in 3 s. It then jumps and steps 60° aside. In the near run he got free after one such move. In first-mend run 2 it took three, and the delay let the cold win.
- **778586049 never walks this path**: it needs no second tree. So the two commits cannot be compared there, and this is **not** a regression proved against 778586049.
- **A spot to check by hand:** a player who has to fetch wood from that far tree may snag at about (23, −133) with a log in his arms. With the trunk cut right, the normal bench path never goes there; the two green runs had 0 and 1 stucks, and the 1 was the old crash-site stuck.

## 4. Narrowing down by joins

Not needed. The difference is in how the bot cut (crosshair off the mark), and that shows run to run, not join to join. With the cuts right, e0e19ed41 builds the bench as fast as 778586049 did.

## Why the crosshair missed, and the mend (gate only)

- The cut length comes from where the crosshair lies along the stem (`WoodAxe.Snap`, `WoodAxe.cs:215-221`). It snaps to the nearest offered length (0.33, 0.7, 1.4 or 2.5 m, plus the ghost's 1.0 m).
- Stood 0.55 m beside the mark, the bot's single look often ended past the stem on the ground, 1.0–1.6 m from the mark. So the ring snapped to a short length.
- The camera's dig pitch cap (`Dig2Rig.cs:214`) was **off** in these runs (999 in the log), so it is not the cause.
- The mend in `CwProbeClothes.cs` step 5b, which is now the default (`-cwCutFar` gives the old 1.2 m stand):
  1. He stands 0.55 m beside the stem and 0.7 m past the mark along it.
  2. He reads the crosshair's place along the stem (`WoodAxe.AlongM`) and re-aims until it is within 0.12 m of the mark (up to 5 times).
  3. If it still can't reach, he steps 0.4 m further along and aims again (up to 2 times).
  4. Each try logs where the crosshair lies along the stem, the re-aims, the camera pitch and the cap.
- This is what a player does by watching the ring. In both green runs only try 1 needed the extra step.

## Left open

- Coat-only (`-cwClothes 0`) was not rerun.
- The far-tree stuck spot (about (23, −133), carrying a log) was not studied.
