---
name: coder6-item-base-1
description: Coder 6's item base order (1 Jan 2027) - every weapon, mod and magazine a systematic item; plan accepted, no code before the joint-17 tip
metadata:
  type: project
---

Lead's order, 1 Jan: one shared item type (id, class, rolled stats, mod slots, per-player ownership, no shared statics), rifle and magazine moved onto it first. Co-op step 3 ([[coder6-coop-base-1]]) runs inside it. Plan: `ITEM-BASE-1-plan.md` in the shared notes folder, version 4, all rulings in.

**Why:** the director wants every weapon, mod and magazine to be a systematic item of its class, many more to come, co-op ready ([[weapon-loot-decisions-12-19]], [[inventory-direction-12-16]]).

**Rulings 1 Jan:** my six differences from Systems' spec accepted. A reload still loses the rounds left (data flag). A weapon CAN lie in a pack slot, one slot, no stack (my "no" was reversed). Magazine stack 6, as a row.

**How to apply:** no code before the joint-17 tip. First landing alone, no switch, no play change: the IHit line, player passed in LoopGun and at CrashWatchPatrol.cs:278 with "cut" (agreed), four machine_* rows at the END of materials.csv (density 7800, source text, heat empty), and `IHit.OwnSums` (false) that stops the doubling in LoopGun.Land (replaces the renamed "eye" ball). The rest behind `gear.items`, OFF. It stands on Coder 5's `survival/worn-by-hand-17` (`GearThing`, `WornGear`, `ThingState`), which already puts the rifle in the pack; if that is not in joint-17 the plan waits or grows. Ask Coder 5 for the lines in `Loop/Wear` after reading the tip.

**State 1 Jan, night:** PUSHED `survival/item-base-1` (worktree coder6-hud-sleeper, from 34bb042aa): 4 steps (landing 1 alone first, item base, firing rules, then damage model `_Survival/Machines` + `PackMags` + level II stand-ins). Page `reports/gear/ITEM-BASE-1-ready.md` has weak points, touched files, stand-in list. 80 pure tests pass outside the editor; nothing run in Unity, nothing in play reads it. Overlap open: the office's enemy coder builds the same damage model in `Swarm/`. Next: rebase on the joint-17 tip when the Lead sends it, land 1 alone, then wire LoopGun, Wear, save, looks. Weapon ids are `rifle`, `shotgun`, `sniper`. No commas in csv note text: a comma refuses the whole table (I had that fault in materials.csv).

**PARKED 1 Jan, night (Lead):** until the director has judged the Shepherd fight. Start nothing new, no Unity. Resume note with the answer for Coder 3 (how to read a weapon's damage): `Coder6-RESUME-item-base-1.md` in the shared notes folder. Pushed at d8b9ebb16.
