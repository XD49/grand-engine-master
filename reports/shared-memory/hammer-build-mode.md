---
name: hammer-build-mode
description: 30 Dec DECIDED: building by a hammer tool (held = build mode), no build tab; pieces have health + a material tag; hammer repairs; take-down refund scales with health
metadata:
  type: project
---

Director, 30 Dec 2026: "Yes hammer and drop the build tab. All building pieces should have health and their tag of what kind of material they are so it react to the world according to its property. So this means the hammer need to be able to repair the buildings too. And if we take down a building with full health we get the full material back. If we taken of half health building part we get less materials back."

- **Hammer** = a tool on the work bar; holding it is build mode (Valheim-style): pick the piece type, pay with materials from the pack or the area nearby. No BUILD tab in the make list; pieces are never items.
- **Every piece has health and a material tag** (wood, rock, later others); it reacts to the world by that tag's properties (fits [[systemic-game]]: fire, wind, bites, cold act on the property, not on the piece's name).
- **Hammer repairs** damaged pieces.
- **Take-down refund scales with health:** full health = all materials back; half health = less.

Lead's stand-ins (not his words): refund = share of health, rounded down; repair costs the missing share of the piece's material; hammer made by hand (stick + rock); the bench is a hammer piece; no bench needed in reach to build (his 16 Dec ruling). Piece menu look + key go into the office's BUILD-SYSTEM-1 page.

**Why:** the pack and bar stay free of piece items; logs (hauled, never in the pack) can pay for beams; one way to build, repair and remove.
**How to apply:** never propose a build tab or crafted building pieces. Related: [[crafting-mechanic-12-16]], [[inventory-direction-12-16]], [[work-mode-weapon-mode]].

**30 Dec night:** the director saw the office's finished BUILD-SYSTEM-1 plan and drawings in the office chat and typed "Start this plan" (office mail 153658): office/build-system-1 a850d8549, fourteen steps, 43-56 days (office guess), all behind switch grid.frame OFF. He then asked the Lead "can we let office continue do it?" (building was a home coder's job; OWNERS had Loop/Grid + BuildPlay as "Lead holds"). Lead ruled YES: the office owns Loop/Grid and BuildPlay for this job; OWNERS.md to be updated with the next trunk move. The Lead has NOT read the plan a850d8549 yet.

**31 Dec (director):** "When detailing the building system. Can we add procedule edge decal too ? So event column doesnt look the same ?" -> in the DETAILING step, each building piece gets its own edge look by rule so no two columns look the same. Lead's proposal sent to the office (mail 31 Dec, plan step + picture of four columns first, nothing built before he sees it): seed from the piece's grid place drives edge wear, chips, grain, frost in the piece's own material, plus 2-3 mesh variants; no separate decal objects; must keep batching. Not for the first pieces.

**31 Dec DECIDED by the director in the office chat (office mail 034546): look of the two wood tiers.** Stick tier = horizontal thin poles between round log posts, bark on, year rings on the cut ends. Plank tier = square posts, upright boards, worn edges, knots. Walls thinner than columns; today's proportions stay (post 0.5 m, wall 0.375 m). No two pieces alike. Fable (office) builds it in the edge-look step of BUILD-SYSTEM-1; size, colliders, cost, health unchanged. Same day (home chat): machines MAY break bench, box, hearth; the office writes one shared breakable part in BuildExtras. Tier rules are in [[forest-item-list-12-31]].
