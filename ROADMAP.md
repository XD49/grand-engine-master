# ROADMAP: Grand Engine Master

**Owner:** the home Lead. **Updated:** 2026-12-04.
**Read this before every task.** Every brief names the ROADMAP item it serves. Anything not on this page goes on the parked list, not into work.

## 1. Goal
A one-world factory + swarm-defence game. You build a factory that feeds a giant ancient Engine, rev it, and defend it in third person against raids. 16-24 h to wake the Engine, then open-ended.

**Rule #1 (the director, 2026-12-04): THE RECODE COMES FIRST.**
- The factory is reworked into a Factorio-style plain-data sim, built co-op ready.
- Nothing else moves on until it's signed off and on `main`.
- M1 is built only on the recode code, so nothing is built twice.

## 2. Phases
| # | Phase | State | Done when |
|---|---|---|---|
| 0 | **RECODE** (sim/view split): plain C# sim at 20 Hz; belt items as gap lists, drawn instanced (no object per item); sleep/wake. **Co-op READY only**: every player action is a command, stable IDs, host-authoritative. No networking (locked 2026-12-04). | **Part 1 DONE: merged into `main` 9e4809d3** (director's yes 12-05 01:15). **NOW: part 2** (12-06: modals cut + Restart command done; left: Omens/Luck stub, Tutorial unlocks from the view, sim plays sounds, per-player hp/respawn, spill pile ids, fight hit-stop + Shoot/Strike commands, new bot baseline; Coder 1 on `coder1/p0-omens-cut`). | The 4 sign-off steps below pass and it's merged into `main`. **Part 2** (after part 1 is on main): the audit's open co-op items + **cut omens and gifts** (locked 12-04), then one new bot baseline |
| 1 | **Third person** as the main view (iso = build mode) | **On main** (34777f4d; default view, B = build). Waits only for the director to play it and say yes (checked 12-06) | The director plays in third person and says yes |
| 2 | **M1: the first side, polished** (tier 0-1, ~0:00-1:45 h): build, feed and rev the Engine; raids; defend; repair; the next raid is harder | After 1. Grey-box work is started and **paused** on `coder1/m1-greybox` | The director plays 30 min: "this is fun, move on" |
| 3 | **The world:** save/load, a 3-5 km seed world (Valheim style), Factorio-style outposts, trains, a world map | Later. Needs its own approved plan | The test plan is approved |
| 4 | **Side 2+:** the east breach, nests 2+, the Deadblock, tiers 3-4, heat upgrades | Later (designed, parked) | — |
| 5 | **Real co-op** for 2-4 players (networking, lobby, sync; ~2-3 months) | Later | — |
| 6 | The rest of the 16-24 h arc, then the late game | Later | — |

### Phase 0 sign-off (the director's yes to all 3 checks, 2026-12-04)
1. **Office Coder (until 22:00, 12-04):** the co-op-ready audit (everything through commands), a command-replay test, a stable-ID test, and the full golden check.
2. **Coder 2 (PC1)** reviews the option-a line list (Fight, Fronts, Gleaner).
3. **PC1** re-takes bot 20/60 on the sign-off head.
4. **The director plays 15 min** on the recode build.

**Golden numbers:**
- tests all pass
- bench B/D 3.24
- tutorial done=True
- bot 20: ships 11-13, flameouts 0-1, meltdowns 0
- run.sh verbs pass

Then the recode merges into `main`.

## 3. M1 scope (phase 2)
**IN:**
- the 11 building kinds: Drill, Big drill, Belt, Splitter, Inserter, Chest, Forge, Assembler, Lab, Wall, **Turret** (director yes 12-05)
- the side-1 raiders (Siphon, Glowplug, Knocker) at the size ladder, plus nest 1; **new for M1 (director 12-04/05): the Caller, the ranged raider, the Swarmling** (working names; playtest plan E3)
- **the pistol + crafted ammo** (playtest plan E3g)
- Engine v03b "Open Bore"
- HUD v1
- the loop sounds
- today's 240 m map, the Gasket wall, smoke-front raids
- the first 10 minutes (tutorial)
- fight feel

**OUT:**
- Smelter, Turntable (after M1), Rack, Combo arm, Seizer
- the 3-5 km world, the Deadblock
- music, the sky/night, God Engine reveal details
- lore beyond on-screen names
- real co-op

## 4. M1 asset list
The full list (owner, G grey box / P PS2, file) is in `reports/Lead - Road map (full).md` section 3. M1 is played in G first; P comes only after the director's "fun".

## 5. Departments: now / next / not yet
All departments are at home; the office is overflow only, and only by a brief that names an item here.

| Dept | NOW | NEXT | NOT YET |
|---|---|---|---|
| Coder 1 | Recode sign-off (phase 0) | Third person review (phase 1), then M1 | Features before the recode is on main |
| Coder 2 | Line-list review (phase 0) | Fight feel on the recode (M1) | — |
| Systems | M1 numbers: the raid retune: **harder, not earlier** (the first raid stays ~12 min; director 12-04; playtest plan E3); **retune stages 1-3 + the tutorial with no gifts**, and re-home or drop the heat A1 'luck' (omens/gifts cut 12-04) | M1 tuning | Tier 3+, outposts, trains |
| GM | Names the M1 player sees | Keep the World Book current | New lore chapters |
| Art 2D / 3D | **No Claude art agents in M1** (director 12-05): the director makes the characters/enemies himself with one Art Claude on the laptop. Claude seats only do gameplay grey boxes (LD) and the **swarm poly test** (stand-in raiders at the final tri/vertex count) | Stage 1 PS2 for the M1 set after "fun" | Anything beyond side 1 |
| UI | HUD v1 for M1 | The HUD juice pass | Late-game screens |
| Sound | The M1 loop sounds | The M1 mix pass | Music |

## 6. Open decisions (the director)
- Ladder B (raider size ladder knob): on or off for M1?
- Turntable after M1 (waits for Systems' cost answer)
- The relic x-ray heads: step them to match v03b?

## 7. Locked
See `reports/Studio - Locked.md`. Latest:
- **cut-omens-gifts:** omens and gifts are cut, with no stage reward in their place (12-04)
- **coop-before-m1:** co-op-ready only (12-04)
- **recode first** (c49cef31)
- Engine v03b Open Bore is the M1 engine
- no Smelter in M1
- Turntable after M1
- third person is the main view
- the Valheim-size world comes after M1

## 8. Work rules
- Read this first; every brief names its item here.
- Plan first, then the director's yes.
- `main` is the one trunk. Every work branch is cut from `main`, and the Lead merges into `main` at least daily (or says why not). Old joint versions are tags.
- **Cost gate:** paid credits, GPU time over 30 min, and new 3D production need the Lead's OK and a locked design.
- A department moving seats (home ↔ office) gets its item list from here.
- No merges, deletes or force-pushes without the director's yes.
