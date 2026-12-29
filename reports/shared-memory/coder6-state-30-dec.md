---
name: coder6-state-30-dec
description: Coder 6's work in flight on 30 Dec (torch, charcoal, soot at fires) and what each branch still waits for
metadata:
  type: project
---

Coder 6 state, 30 Dec 2026 (nothing here was run in Unity at home: the editor stays closed until the Lead says so).

- `survival/torch-1` 94f466191: laptop run 4 PASSED, with the office. 7e015b2b5: run 5 FAILED (thrown stick left the pile). Mend 037ef3567 pushed (TorchRest = rest on two logs; gate throws 5 times on a fixed clock, own limit 7200 s): NOT run yet, waits for the laptop; no fire files touched, so the office takes it on top of 94f466191 + 7e015b2b5.
- `survival/charcoal-1` 7d5d14d1e: behind `fire.charcoal`, off. Waits for the office's one line in Fire/WoodFire.cs and a Unity proof.
- `survival/soot-fire-1` c6abbbcb9: not to be merged before Coder 4's soot gate passes; then take in their newer soot-1 and make a Unity soot proof.
- Parked until the Lead's word: forest boulder, STAND-1, UI-MEND-1, LEG-RIVER-2.

**Why:** the chat was compacted, details drop out.
**How to apply:** check the branch heads on origin first. See [[torch-burns-down]] and [[charcoal-from-dead-fires]].

**30 Dec, later:** Lead sent the Unity runs to the LAPTOP (Coder 2), not home: torch-1 7e015b2b5, HudGate.FireSoot on soot-fire-1 c6abbbcb9, and my new charcoal look run `HudGate.Charcoal` on `survival/charcoal-look-1` 8ff0132be (trunk 67f20c377 + gate + reports/charcoal/CHARCOAL-LOOK-1.md with the plan for soot and charcoal). Waiting for results; no Unity at home. The SootGate clash and WindShelter far fire are with the Lead / Coder 4.

**Later still:** soot-fire-1 = e67e76e16: trunk 67f20c377 + soot-gate-1 75dbba8f9 merged, plus the mark of a torch burnt down to the hand. The laptop runs HudGate.FireSoot and SootGate (on and off) on it. Next after the charcoal pictures: lumps drawn with the hand stone's shape.
**30 Dec, evening:** torch-1 tip 177ef9788 (row `fire.torch_two_logs`, on; laptop runs a = as is, b = two_logs 0 + fire.log_turn 1; I advised c = two_logs 0 alone). `survival/old-gates-1` from trunk 67f20c377: three old Loop/Editor gates mended (KeepAlive in LoopKeepAlive.cs), compiled only, not run. H worktree stands on old-gates-1.
- `survival/wall-hand-stick-1` c190eebb9 (GridBuild counts the hand stick; taken by the Lead for the office gate). old-gates-1 now also has Coder 5's rifle patch for SleeperWorldGate (tip: see git). All compiled only, not run. IDLE until the laptop reports (Lead). H worktree stands on old-gates-1.
- old-gates-1: SleeperWorldGate walks now start on open ground clear of fires (after bd15dfd28; tip in git), compiled only.
- soot-fire-1: FireSootTests [SetUp] clears marks (on e67e76e16). My runner $S/trun now keeps one object per class and runs SetUp/TearDown like Unity.
- soot-fire-1 tip = "soot follows the melt edge" (rows soot_edge_m/ragged/downwind, stick 1.5 / 0.5 m), compiled + FireSootTests outside Unity; laptop reruns HudGate.FireSoot after the torch runs. Coder 4 does the shader half (charred bare ground).
- soot-fire-1 tip NOW 103625207 (merged soot-ground-1 2473eeb1b + trunk d702ba628); run list (FireSootTests, SootGate on/off, HudGate.FireSoot) sent to Coder 2, runs after charcoal + torch. Idle until the laptop reports.
- charcoal-look-1 tip a1c85015a: lump look (CharcoalLook.cs, 4 rows), gate mended (CursorGate.Driven was missing). Sent to Coder 2 for the END of its queue.
