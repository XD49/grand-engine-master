---
name: coder-split-and-merge-check
description: "Director-approved coder split (Coder 1 factory+engine, Coder 2 fight) and the rule that coder work is checked before any merge"
metadata:
  node_type: memory
  type: feedback
  originSessionId: c4d9fef3-d094-4958-a162-bbe722a92865
  modified: 2026-12-02T06:03:31.986Z
---

On 2026-12-02 the director approved splitting the coding work in two:
- **Coder 1** (main PC) is the factory and engine coder. It owns the shared files: GameState, Knobs/knobs.csv, In, IsoCamera, Hud, Bootstrap, Layout, EngineCore and Engineer.
- **Coder 2** (PC1 laptop, branch coder2/fight) is the fight coder. It owns Fight, Fronts, Nest, Gleaner, Gasket, Director, HudFight and HudSurges. It may only append fight_* rows to knobs.csv. Anything it needs in a shared file goes through the Lead to Coder 1.

The director also said: "watch their tokens. And always make sure coder work is checked before merge."

**Why:** two coders running in parallel cost tokens and can collide. An unchecked merge could break the build the director plays.

**How to apply:**
- Before merging coder2/fight, the Lead:
  1. pulls the branch;
  2. reads the diff for file-ownership violations and obvious bugs;
  3. makes sure the tests, the tutorial and a short bot run pass on the merged result. Coder 1 can run them in the main editor, or use /code-review.
- Only then merge, and say what was checked.
- Never merge on the coder's word alone.
- Check both coders' context with get_usage. Have a big one write its handover, then clear it.

Related: [[coder-2-pc1]], [[lead-token-management]], [[unity-editor-is-coders]].

**12-12 lesson:** trunk 7e0bf9fc did not compile: Coder 3's checks ran on a dirty working tree (a temp file), not on the pushed sha. Before every merge ask for a compile + tests on the exact sha with a clean tree (0 tracked changes); Coder 3 adopted this rule.
