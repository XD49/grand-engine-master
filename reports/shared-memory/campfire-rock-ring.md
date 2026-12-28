---
name: campfire-rock-ring
description: "29 Dec DECIDED: logs may tip and creep as sticks burn away, but a rock ring around the campfire comes first (collision stops wood rolling off, simple fire-life bonus per rock); tighter hull camera goes in"
metadata:
  node_type: memory
  type: project
  originSessionId: 13c47e6b-52ca-424f-9ac7-6bb1db73b7ab
  modified: 2026-12-28T19:13:18.595Z
---

**29 Dec, director (verbatim):** "log can tip and creeps around... however we have to build a way so we can put rocks around the campfire first.. and it has the collision to block the wood from rolling away... and we can also add bonus for how long fire is alive based on the amount of rocks around the campfire... (easy calculation.. do not need to be complex)". On the tighter hull camera (cam-tight-1): "yes go in". Craft prices: "Lets have full discussion after we finish talking about workflow".

So:
- The log changes in survival/log-side-1 (a log tips and creeps when sticks burn away under it) are accepted, but stay switched OFF until the rock ring exists.
- Rock ring: the player places rocks around a campfire; rocks have collision that keeps wood from rolling away; fire life gets a bonus by the number of rocks, by a simple rule.
- cam-tight-1 merges.

**Why:** wood is locked as he liked it on 28 Dec ([[first-night-fire-and-shelter]]); creeping logs without a way to hold them would roll out of the fire.

**How to apply:** order = rock ring first (FIRE-ROCKS-1), then the log switch on. Keep the bonus rule one line (Lead's stand-in: a flat percent per rock up to a cap; numbers are his to set). Where rocks come from and what placing costs are not decided. Related: [[trunk-workflow]], [[fire-easy-juggling-hard]].
