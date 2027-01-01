---
name: coder6-build-ready-1
description: Coder 6, 1 Jan 2027, BUILD-READY-1 built, proved and pushed, waits for the final joint: the hand-over game folder (quit key, full screen, start files, guide, proof run)
metadata:
  type: project
---

Order of the Lead: the built game as an OPTION for the director, for JOINT-17, hand-in 20:00 on 2 Jan. Branch `survival/build-ready-1` in worktree coder6-hud-sleeper, on office/joint-16-found (merge its final commit before hand-in).

- New code: `Hud/Built/` (BuiltGame.cs, Editor/MakeGame.cs, Editor/HandOver texts, Proof/BuiltProof.cs, Resources/BuiltKeep temporary materials).
- Build goes to `coder6-hud-sleeper/Builds/<name>/Grand Engine` (ignored by git). Scripts in the scratchpad: make.sh, proof.sh.
- Row to list for the office: `("glow_ring", "GE/SwarmGlowRing", new string[0], true)` in BuildKeep; then my temporary glow_ring material goes.
- State 06:00: f7d840dfd pushed; proof passed (full screen, window, PLAY.cmd); zip `coder6-hud-sleeper/Builds/hand/Grand Engine 1 Jan.zip` (126 MB); page reports/ready1/BUILD-READY-1.md. The particle shader sets have no row that cures them.
- **How to apply:** left to do: merge the final joint-16 commit, build again (make.sh, 2 min), proof.sh, hand in by 20:00 on 2 Jan. Earlier: [[coder6-lag-1]].
