# What survives from the current build v01 (Lead)
Mon 7 Dec 2026. **PROPOSAL for the director. No department works from this yet.**

**How this was made:** a cheaper reviewer chat read the code on main (93 script files, about 26,000 lines) and the four waiting coder branches. It did not run the game or the tests. I spot-checked four of its findings in the code and they held; the rest I have not checked line by line. The keep, rework and drop calls are mine.

---

## 1. The short answer
**More survives than I expected. The rebuild of last week was the right work.**

- The game already has a clean split between the rules and the picture, a build grid, belts, arms, chests, drills, a Fitter with recipes, a Lab, a tech tree, turrets, walls, the third-person fight and the enemies.
- **A placeable smelter already exists in the code.** It was simply never given a recipe, because the Engine did the smelting.
- What goes is the Engine as a smelter and everything hung on it: about 5,000 lines of trays, crank, stages and cold timer, plus the tutorial and the bot that follow that loop.
- The real new work is three things: **two-lane belts, heat as an amount, and warmth that spreads.**

---

## 2. System by system

| System | State today | Call | What changes |
|---|---|---|---|
| Rules and picture split, 20 steps a second, command queue | Clean in most places | **Keep** | The fight and the nest still run on frame time; finish the split there |
| Build grid and placing | Works | **Keep** | Remove the rule that ties some buildings to the Engine's ring |
| Build camera | Tilted, 35 degrees | **Rework, small** | Straight down, as you decided |
| Belts | One lane. Splitter exists. No underground | **Rework, the biggest factory job** | Two lanes; add the underground belt |
| Arms, chests | Work, with filters | **Keep** | - |
| Drills, ore fields | Iron, copper, coal and a third ore. No stone. Ore sits in single spots of 2 x 2 or 3 x 3, endless | **Rework, medium** (director, 7 Dec) | **Ore patches as in Factorio:** a field of ore tiles, each holding an amount, with drills placed over it in count. Add stone. Remove the ties to the Engine's sealed sides. Needs a bigger starting map |
| Hand mining | Works, but locked until the first "ship" | **Keep** | Open from second one |
| Placeable smelter | In the code, no recipe, never used | **Keep and switch on** | Give it a recipe from stone |
| Engine as smelter: trays, crank, stages, quotas, cold timer, freeze, meltdown | About 5,000 lines | **Drop from play** | The code stays in the history. The rev screen and gauge are **parked for Milestone 2**, not thrown away |
| Hand crafting and the Fitter | Work, with Factorio's hand times | **Keep** | New recipe list from the numbers page |
| Lab, study packs, tech tree | Work: 22 technologies, two packs | **Rework, medium** | About half the technologies are Engine upgrades; replace the list with tier 1. Add the three free unlocks |
| Heat | A circle around the Engine | **Rework, the second big job** | An amount, Taps, Ground Shafts, the slow-down. Slowing machines by a share is already how buildings tick, which helps |
| What starts a raid | A "noise" meter filled by shipping bars from the Engine | **Rework, the third big job** | Warmth from machines that spreads and is spent by the Sump. There is already no raid clock in the code |
| Sump (nest) | One at a time, timed after a research | **Rework, small** | Placed in the world from the start, at its distance |
| Siphon, its loot stealing, pack behaviour | Works; pack is on a waiting branch | **Keep** | - |
| Kindler, Knocker, swarm | In the code | **Keep, switched off** for Milestone 1 | Back with expeditions |
| Turrets, walls, building health, repair | Work | **Keep** | Repair is paid from Engine fuel today; change what it costs |
| Player, gun, clips, health, respawn | Work. Respawn is a drop pod at the Engine | **Keep** | The buildable respawn point comes later |
| HUD and windows | About 3,000 lines, built around the Engine | **Rework, medium** | Factory windows carry over; Engine and rev panels go. Add your play notes |
| Tutorial | 12 steps, all about feeding and revving the Engine | **Drop and rewrite** | In Factorio the free unlocks do the teaching; ours can be much shorter |
| Bot player | 1,500 lines, plays the Engine loop | **Rework, medium** | It must play the new first 30 minutes, or QA has no cheap gate |
| Tuning sheet | 851 values | **Keep the system** | Many values die with the Engine loop |
| Tests | About 97; the biggest group tests the Engine smelter | **Rework** | The smelter tests go; new ones for lanes, heat and warmth |
| Save and load | **Does not exist** | Not in Milestone 1 | A 30-minute sitting does not need it. It must come before a long world |

---

## 3. The four waiting branches

| Branch | What it is | Call |
|---|---|---|
| Coder 2, push 2 | Siphons and Kindlers go for heat; Siphons take the nearest loot, then wreck the yard; a switch for nests off | **Merge after review.** It is the new direction already, only pointed at the Engine as the heat source |
| Coder 2, push 3 | Push 2 plus the Siphon pack rules | **Merge after review** |
| Coder 1, stack fix | Lean HUD, cold tutorial, sound sets, fixes; about 7,000 lines over 221 files | **Split.** Take the HUD and general fixes. Leave the cold tutorial and the Engine-loop parts |
| Coder 1, one line for turret health | Needs push 2 first | **Merge after push 2** |

These are the right first test for the cheaper reviewer, as I proposed with the lean team.

---

## 4. What this means for Milestone 1

| Build step (from the Milestone 1 page) | Size, now that I have seen the code |
|---|---|
| 1. Hand mining, smelters in count, two metals, top-down camera, ore patches on a bigger map | **Medium.** Switching on and unlocking what exists, plus stone, plus ore as patches |
| 2. Burner drill, burner arm, two-lane belts, chests | **Large**, because of the two lanes. The rest exists |
| 3. Heat as an amount, Taps, Ground Shafts | **Large.** New |
| 4. Free unlocks, Lab, first study pack | **Medium.** The Lab and tree exist |
| 5. The seven technologies, underground belt | **Medium** |
| A. Warmth that spreads, the Sump spends it | **Large.** New, but the raid and the Siphons exist |
| B. Turret, wall, first guns behind research | **Small.** They exist |
| Around it: remove the Engine loop from play, new bot, new tests, short tutorial, HUD | **Medium to large**, and easy to underestimate |

**My estimate, with low confidence:** two to three weeks of the two coders at the lean team's pace. Step 1 can be playable in the first days, so you would be playing "smelters in a row" early and the work loop (play, list annoyances, fix) starts then.

What would make it slower: the two-lane belts turning out harder than they look, and the Engine being referenced in 18 places across the other systems, which have to be untangled one by one.

---

## 5. What I need from you
1. The keep, rework and drop calls in section 2: any you disagree with?
2. Merge Coder 2's two pushes after review, and split Coder 1's stack: yes?
3. Is the planning finished enough to write the department jobs and update the locks and the roadmap? That is the last step before the team starts.
