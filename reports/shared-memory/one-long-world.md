---
name: one-long-world
description: "Grand Engine is one long persistent world (Factorio-style), not short roguelite runs; map should be big, procedural, veins everywhere"
metadata:
  node_type: memory
  type: project
  originSessionId: 47bb8d65-1836-4434-bae2-1a5d56395a0e
  modified: 2026-11-30T05:39:52.418Z
---

Director, 2026-11-30: "It is always One long world." A "run" in the code (GameState.Runs) is one engine burn, not a world reset; the world only restarts when the engine goes dark (integrity 0). Bot tests use 40-minute windows only as a test length.

**Why:** the director wants a Factorio-like map: big, procedurally generated, rich veins everywhere, the player plans which to use, trains/train hub to bring ore home. No cliffs.

**How to apply:** never frame design around short runs or per-run map rolls. Plan for long play: a big map, distance-based richness, outposts, trains, save/load. Research: reports/Research - Factorio map.md. Related: [[grand-engine-project]], [[plan-needs-approval]].

**12-16 change:** the director decided the starter fire is permadeath (see [[permadeath-fire]]); the intended mode now has runs, the world is still one big persistent map within a run.
