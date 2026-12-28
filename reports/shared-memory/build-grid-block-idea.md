---
name: build-grid-block-idea
description: 12-19 DECIDED the whole building system is the grid block (was an idea): a placeable block turns the ground in a radius into a build grid, Minecraft-style sandbox for fortress design; maybe only flat ground counts; goal = many blocks, player fine-tunes (PoE/Factorio addiction)
metadata:
  type: project
---

Director, 19 Dec 2026: a machine / placeable block that, placed, makes the ground within a radius a GRID, so fortress building is one cell size and sandbox like Minecraft, not many odd-sized pieces. Open in his mind: the grid must work on any land incl. the mountain, OR only where the land is flat (10 m radius but only 5 m flat = you can build only on that; the limit is the point). Aim: give many blocks and options, the player fine-tunes what is best; "that's what makes the game addictive", like Path of Exile and Factorio.

Lead's position given (awaiting his answer):
- Agree with the grid; pick "only ground you have made flat counts", because we already have dig/level ([[foundation-terrain-decisions]]) and it makes a mountain site real work and site choice matter.
- The block sets the grid's direction; radius grows by tier; small steps allowed (terraces) rather than one flat plane.
- Proposal: the block IS the thing we protect (fire, later the thaw machine) so the grid = the fortress site ([[thaw-siege-design]]).
- Cons told: blocky look vs realistic world; two grids at different angles do not join; piece count vs frame rate ([[physics-limits-benchmark]]); options alone do not make fine-tuning, it needs a measured result (wind let through, heat kept, how long the wall held) shown after each siege.
- Fits building day 2 (grid was already planned there); cell size proposed 1 m.

**12-19 director's answer: AGREED, and wider.** The WHOLE building system is the grid block: one system for the camp and for the thaw machine/fortress, because one system is easier to understand. Before placing the first camp the player needs the first grid block. Stepped land (terraces) agreed. Building a fortress costs resources, so it must be prepared. Numbers agreed: nerdy players who fine-tune must get the chance.
Lead's follow-up proposal (awaiting answer): the first grid block = a stone hearth made from river rocks (cheap, minutes in), small radius (~4 m); loose fire by match stays possible anywhere but nothing can be built around it; later blocks = bigger radius, the thaw machine is one. Not on the grid: dropped wood, stacks, hauled logs. Building day 2 order changes to: grid block first, flat-cell check, then stick walls on cells.

**12-19, further: stone hearth as the first grid block AGREED.** Director: the hearth must be the same place as the fire (it later becomes the thaw machine). His idea: the hearth is the PLATFORM for the fire; same position, different vertical level (stacked blocks), so the heat radius and the grid radius share one centre and never overlap off-centre ("annoys my OCD"). Home feeling like Minecraft's crafting table + furnace. The mechanic of how the fire sits on the hearth, and how it grows into a big thaw machine, still to be designed.
Lead's proposal given (awaiting answer): a "stack" on one spot. Bottom = base (sets the grid radius): stone slab -> scrap base -> machine base. Top = heat source (sets the heat radius): open wood fire on the slab -> fire basket -> thaw burner. Two rings from one centre, upgraded separately. Cheap first step: the slab is just a flat raised stone surface, the existing wood fire burns on it unchanged (fire rules untouched; fire is discuss-first). Slab gains proposed: fire off the snow (no sinking/wet), fixed centre. Open: at a siege the frozen wreck is fixed in the land, so the stack stands beside it; bench as the second "home" block.

**12-19: "agree to all".** DECIDED: one spot, two levels, upgraded separately. Base sets the grid radius (stone slab -> scrap base -> machine base); top sets the heat radius (open wood fire -> fire basket -> thaw burner); both rings share one centre. First step = flat raised stone slab, existing wood fire burns on it unchanged. Bench = the second home block. At a siege the stack stands beside the fixed frozen wreck. Names of the tiers are the Lead's placeholders.

**12-19 after siege play 1: FENCE DECIDED (replaces the edge wall).** Exactly the Minecraft stone wall shape, in wood; mock-up approved: reports/mockups/fence_minecraft_wall_wood_v1.png. Piece in the middle of a 1 m cell: alone = pole 0.5 m; joined = opaque plank arms 0.375 m thick, 0.875 m high; straight runs lose the middle poles; corners/ends keep the pole. One cell high, STACKABLE to any height; windows = 3x3 with the middle left empty. **Enemies climb any wall 1 piece high**, so the player must build up (2+ high, high ground). Lead's earlier "full block" and edge walls were wrong; always check his brief ([[check-locks-before-presenting]]).
