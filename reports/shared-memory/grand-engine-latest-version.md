---
name: grand-engine-latest-version
description: The last Grand Engine version made together with the director is graybox-v7.4 on main; solo/overnight work goes on separate branches and never replaces it without approval
metadata:
  node_type: memory
  type: project
  originSessionId: 47bb8d65-1836-4434-bae2-1a5d56395a0e
  modified: 2026-11-29T20:24:20.466Z
---

As of 2026-11-30 the last version built **together with the director** is **graybox-v7.4** (commit fcb28b8 on `main`, GitHub prerelease graybox-v7.4). It contains the v7.3 perfect-streak fire, smelting queue and chain ignite; v7.4 milestones, ×10 score, faster research, and the crude-start belts/inserters/drills.

The director asked to keep that version first. Work Claude does alone (e.g. overnight runs) goes on its own branch (first one: `night/v7.5`) and its own prerelease clearly named as unreviewed. `main` stays on the last joint version until the director reviews and says to merge.

Director decisions on 2026-11-30 for what comes next: Engine tree shape 3 (run tree from engine XP + small permanent Cores/Relic layer); an enemy that is unique and NOT like Factorio's biters; a Factorio-style Lab to automate research.

On 2026-11-30 the director scrapped the v7.5 night build: `night/v7.5` now holds only the plan (`reports/Plan - night 2026-11-30.md`, commit e4f65fa). There is no v7.5 code and no v7.5 release. The Lab code built that night (commit 6aa073b, unpushed) survives only in the local reflog. Later that night the director approved: first a polish pass **v7.4.1** (branch `polish/v7.4.1`, built on v7.4; no new mechanics; crude belts, inserters and drills hand-made from raw ore; HUD fixes; procedural SFX; pacing). After that, v7.5 starts again from scratch **on top of v7.4.1**, following the night plan. Both are unreviewed prereleases and neither merges into main.

Done that night: graybox-v7.4.1-night (branch polish/v7.4.1) and graybox-v7.5-night (branch night/v7.5, commit ef70f9d: Lab, Engine XP + run tree on G, Cores/Relics in PlayerPrefs, enemy concepts doc). Both are pushed GitHub prereleases awaiting the director's review; the morning report is reports/Report - night 2026-11-30.md.

**Why:** the director wants a known-good version they shaped themselves to fall back on.
**How to apply:** never merge solo work into main or delete the graybox-v7.4 release without asking; when asked "the latest version", name both the latest joint version and any unreviewed branch builds. Related: [[grand-engine-project]].
