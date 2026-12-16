# ITEMS-1, step 5 (picked up stays picked up): Coder 2, 16 Dec 2026, also the HAND-OVER for step 6

Branch survival/items; this commit follows e28c9215. Lead's last word: step 4 accepted @ e28c9215, GO on step 5, then step 6.

## Cons first
1. **After a load, keys sit in the window's pages until a page comes in.** On a load, only pages that come into the window give back their taken things. Pages kept outside the window are private to GroundWindow (not ours to touch), so their keys return only when the page comes in. The window is 512 m and things are made within 192 m, so a taken thing on a kept page more than about 64 m outside the window can show again until its page loads. Then `DropTaken` removes it, which can be a visible pop at distance. The proofs saw none: the taken things lay inside the window.
2. **The rig's memory is the authority while playing.** `ItemsRig.Taken` / `takenAt` never shrinks in a session, except on a load or a new land. The pages carry a copy, which is what a save keeps. Memory grows by one entry per thing picked up (7 floats + a key string): small.
3. **The leave-and-come-back proof would pass on memory alone.** It also checks that the 3 keys were written into the leaving pages (KeptOut 3). The load proof is the one that shows the pages carry them: the rig's memory is emptied by Reloading, and 3 things are read back from the pages.
4. **A new land (gen change) does not clear `Taken`.** Keys are per land in practice, since seed and cells differ, but a stale key could match on the same seed. Low risk; not fixed.
5. **The saved id is a 24-bit FNV hash of the row id.** It is not the row index, so reordered tables still read. A hash nobody knows is kept as "?hash:..." and never matches a thing.
6. **Not tried windowed** (Lead rule).

## What it does
- **`ItemsKeep.cs`** (partial ItemsRig), WoodFireFreeze's pattern: GroundData `PageExported` / `PageImported` / `Reloading`. No ground file is touched.
  - **Out:** the taken things placed on the page go into `Page.Extra["items"]` as 7 floats each (cell x, cell z, id hash, K, member, placed x, z), and `page.Changed = true`. The save's own pages run the same handler (a copy).
  - **In:** a page with `Extra["items"]` adds its things to `Taken`. Things already made from them are dropped next frame (`DropTaken`).
  - **Reloading:** empties `Taken`, then `ClearAll()`; the loaded pages give the keys back.
- **The F-tap hooks never call a dead rig.**
  - `ItemsRig.Hook` / `Unhook` run in OnEnable / OnDisable and OnDestroy. Unhook clears only this rig's hooks; a newer rig's stay.
  - `AimedCost` / `TakeAimed` answer MaxValue / false when the rig is destroyed.
- `ItemThing` carries Cx, Cz, K, Member, At (set in `ItemShapes.Make`).

## Checks
- Tests: Items 15/15. New tests:
  - `TheFTapHooksNeverCallADeadRig`: destroyed without OnDisable, the hooks answer nothing; Unhook leaves a newer rig's hook.
  - `TakenThingsGoIntoTheirPageAndComeBackThroughASave`: ids hash apart and are exact in a float; only things on the page are written; the save's page format round-trips them; the keys read back equal the placer's.
- Full suite: 530 total, 520 passed, 1 failed (ForestStandTests.CostOfABurningStand, the known one), 9 skipped.
- Proof: `ItemsScene.RunAndQuit -itemsSeed 1 [-itemsValley] -itemsKeep`. Batch only; the ground set to the window in memory. PASS on net seed 1 and valley seed 1:
  - twigs, reeds and cobble taken
  - walked 904 m away (window 512 m + 192 m + 200 m): 3 written into leaving pages
  - back at the spot: 48 / 33 things made within 60 m, 0 of the taken ones
  - save: net 7 pages / 353 KB, valley 22 pages / 862 KB; load: memory emptied (Reloads +1), 3 read back from pages, all 3 keys back, still not made
- Logs: reports/playtest/2026-12-15_items1/step3/scene_*_keep_log.txt

## HAND-OVER: step 6 (edge rock struck with a held cobble drops a flake)
- Brief: "Edge rock: strike with a held cobble -> a flake drops." Report cons first. Amounts stay placeholders. Do not run windowed on the laptop. Batch: see the step 3/4 reports for the commands; only one Unity on the project at a time; revert TimeManager.asset and DynamicsManager.asset before committing; push only survival/items; commits end with the Co-Authored-By line.
- What exists:
  - `ItemsPack.Flake = "flake"`; `ItemsPack.Use("cobble")` / `Add(Flake, 1)`.
  - Edge rocks are `ItemThing` with Id "edge_rock": a kinematic Rigidbody, a solid BoxCollider, Carry.Fixed (never picked up).
  - The rig's `Pickable` aims with `FireRig.AimCostOf`.
  - Pick-up goes through FireRig's F tap (hook 4ebfd3ba).
- Open question for the Lead before coding: which input strikes, and what "held cobble" means.
  - The pack has cobble as a count, not a thing in the hands.
  - FireRig's "F held" is the axe blow, inside FireRig. A strike needs either a second hook in FireRig (own commit, smallest diff, as with the F tap) or the Lead's word on another key.
  - Proposal to ask: F held with the edge rock looked at, empty hands, and at least 1 cobble in the pack: one blow uses no cobble, and every Nth blow (placeholder 1) drops a flake as a small world thing (pick-up-able, Carry.Pack, id "flake").
  - A flake made this way is not a placed thing: it needs its own key, e.g. "flake:<rock key>:<n>", kept by step 5's pages like any taken thing. A dropped flake not yet picked up also needs keeping; ask whether that matters now.
- Lead rulings still in force: no rule loosening or amount tuning without a yes; the pack HUD is not ours; boughs go to the pack; net 2 has 0 grass, which is noted.

## Lead's rulings for step 6 (16 Dec, after step 5 was ACCEPTED @ a35b692d): GO, the proposal above with these four
1. **Key and hook**: F held on a looked-at edge rock, empty hands, at least 1 cobble in the pack. Add a second FireRig hook in the F-hold path:
   - in its own commit, with the smallest diff
   - null hook = today's behaviour
   - the same dead-rig test as the F-tap hook (`TheFTapHooksNeverCallADeadRig`)
2. **The cobble is not used up** (a real hammer stone lasts). But the rock is not endless: a placeholder of **3 flakes per edge rock**, then it gives no more. Keep the struck count per rock in the same store as the taken keys (`takenAt` / Page.Extra["items"], or a sibling entry in the same page Extra), so it survives unload and save.
3. **A dropped flake not yet picked up does NOT need to survive unload or save now.** List that as a con in the step 6 report; it comes later with dropped things in general.
4. **Step 5 con 1** (a taken thing showing again on a kept page until it comes into the window) is accepted for now, and listed for Coder 4 when ground storage is next opened. **Do not touch GroundWindow.**

Start step 6 in a fresh chat from this file. Report to the Lead (bridge:session_01YRMHygvrLZU8q2f59GCjEZ) cons first.
