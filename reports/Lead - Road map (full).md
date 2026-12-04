# Grand Engine Master: the full road map (Home Lead, 2026-12-04, v2)

**v2 (12-04):** the director's answers from the office check (office/lead 33ca8292).
- The office is re-pointed to the section 2 NOW list.
- The engine is the latest office design, Engine v03b Open Bore, on grey box v07.
- The ruin isn't parked until the director sees it.
- Turntable comes after M1, and M1 has 10 building kinds with no Smelter (later 12-04).

The office asked for this on the director's behalf, to check office jobs since 12-01 against it.

**Sources.** It pulls together the approved plans and the locked rows:
- `reports/Lead - Team working plan.md` (v3, 12-01)
- the working plan board page (lock, then build, 12-01)
- `reports/Studio - Locked.md`, up to the row of-engine-greybox-v05
- Coder 1's rebuild plan (`reports/explore/Coder 1 - Sim-view split plan.md`)
- the world plan rows (world-size, world-rebuild-first, coop-plan, main-pov-3rd)

**Where this replaces older plans.** The 12-01 team plan v3 is partly overtaken by the 12-03 decisions:
- rebuild first
- the Valheim-size world
- co-op ready
- third person as the main view

This file is the order that holds now. Where something is my reading rather than a locked row, it says **(Lead's reading)**.

---

## 1. Phases in order

| # | Phase | State | Done when |
|---|---|---|---|
| 0 | **Factory rebuild** (sim/view split, co-op ready; the same game on the same 240 m map) | **IN NOW**, nearly done | The merge check passes (golden numbers), the director plays 15 min, and it's merged into night |
| 1 | **Third person as the main view** (iso = build mode) | **NEXT** (the first M1 item, right after the merge; ~6-8 days Coder 1 + 2-3 days Coder 2) | The director plays in third person and says yes |
| 2 | **Milestone 1: the first side, polished** (tier 0 + tier 1, everything before the east breach, ~0:00-1:45 h). Build the factory, feed and rev the engine; raids interrupt; defend in third person; repair, upgrade, next raid harder | **NEXT** after 1 | The director plays a 30-minute session and says "this is fun, move on". Steps: rough loop, then feel pass, then tune (repeat), then polish |
| 3 | **The world**: save/load (blocker #1), a seed world at 3-5 km (Valheim style, engine at the centre, 64 m zones), Factorio-style outposts that keep producing, trains, a world map | **LATER**. Not planned in detail; needs its own approved plan first | The 3-5 km test plan is approved; the 240 m map stays locked until then |
| 4 | **Side 2 and beyond**: the east breach (tier 2, ~1:45-3:30 h), nests 2+, the Deadblock, tier 3 Grow, tier 4, heat upgrades, the jump start | **LATER** (designed at the office, not applied) | — |
| 5 | **Full co-op for 2-4 players** (networking, lobby, fight sync; ~2-3 months) | **LATER** (only the co-op-ready base is built now) | — |
| 6 | **The rest** of the 16-24 h arc to waking the engine, then the open-ended late game | **LATER** | — |

**Parked until M1 is fun** (lock-then-build, 12-01):
- the God Engine reveal details
- the sky, night and flashlight (#23, #28)
- the land before/after (#27)
- lore names not shown on screen
- music
- RGB mocap (#43)

### Inside phase 0 (the rebuild): what's left
1. Find the cause of the bot 20 meltdowns (office brief 8, now).
2. Coder 2 reviews the plain-data line list (PC1).
3. PC1 runs bot 60, and re-takes the golden numbers with the new bot.
4. The director plays 15 minutes.
5. Home merges into night.

### Inside phase 2 (M1): the build order (Lead's reading of the locks)
Tracks in order (working plan, 12-01): **first 10 minutes**, then **the engine**, then **fight feel**.
- **First 10 minutes:** the tutorial series and the retune.
- **The engine:** the **latest office design, Engine v03b "Open Bore"** (office/art 8992eb6, GM 2858295 "v03b DECIDED"; the director 12-04: "the Grand Engine design will use the latest"). It sits on top of grey box v07: towers 19.5 m, stairs 3.0 m, deck 7×3, Lectern back, flywheel 1.25×. It adds the bronze bridge over each cut end and the cylinder heads stepping up 0 / 1.8 / 3.6 / 5.4 m. Built as models from Art/LD, with:
  - the hoppers, the P2 bar shelf and the bar pile
  - the Lectern lever box and the big on-screen rev gauge
  - the REV camera R1 v2 and the x-ray
  - the heat hook (#35)
- **Fight feel:**
  - the 3 side-1 raiders at their size ladder
  - nest 1 with its herald Knocker
  - smoke-front raids (R3)
  - wall v3
  - integrity at 0 stops everything
  - kill reward K1 (visual only)
  - the loop sounds
- **HUD v1:** the 10 hotbar kinds (no Smelter), as the flat steel slots.
- **Feel workflow** for each feel item: Mechanic Lab, then a Unity Gym bench, then the game, then lock.

---

## 2. Each office department: now / next / not yet

**The rule since 12-03:** the director's office-board decisions are locked as "not applied yet" and are not briefed to the home coders until the director says so at home. Every department designs for **third person first** and for **several players** (co-op ready).

| Dept | NOW (needed now) | NEXT | NOT YET |
|---|---|---|---|
| **Coder (office)** | Brief 8: the bot 20 meltdown cause on coder1/sim-split. Hand back Fri 12:00 | After the merge, home Coder 1 does third person; the office takes coding again only by a new brief | No new features on the rebuild branch. No Turntable A swap until the director says so at home. No world, save, or co-op networking |
| **Systems** | M1 numbers only: side 1 (tier 0-1) raid timing, rewards and difficulty curve; the first-10-minutes tutorial numbers; the bot test plans that judge M1 | The pacing spec for tier 2 (Middle) once M1 is tuned | Tier 3 Grow, the hour-3 seal, tier 4 Line Shafts, nests 2-11, the heat upgrade tree, outposts and trains. They're designed and locked, so park them; no more depth until M1 is fun |
| **GM** | Only the names the M1 player sees on screen (HUD, the 10 buildings, the 3 raiders, the engine parts you touch); engine truth checks | The World Book stays as the reference; keep it up to date with locks | New lore chapters, god lore and reveal, side-2+ lore, region names beyond side 1 |
| **Art 2D** | Pictures for M1 cards only (mockups when a looks decision is asked) | The PS2 redraw of the 10 hotbar icons and the raider readability sheets | Concept galleries for later regions, the land before/after, the God Engine, night/sky palettes |
| **Art 3D** | **Stage-0 game models for M1:** the Engine v03b Open Bore pieces (for the Coder via the LD rules); Siphon, Glowplug and Knocker at the ladder sizes with pivots; the 10 buildings; wall v3 | Stage 1 detail (PS2 128 px textures) for the same M1 set, after the director plays it in grey box | The Deadblock model and animation, logistics/train mock-ups, outposts, giants, anything beyond side 1 |
| **UI** | HUD v1 for M1 (the third-person-first layout), the rev gauge, the "too cold to build" message, the build-mode (iso) HUD | The HUD juice pass in the M1 polish step | Screens for outposts, the world map, trains, co-op lobby, late-game menus |
| **Sound** | The M1 loop sounds: raid alarm, gun, hits, the 3 raiders, engine under load and heat, build placement, shift rewards (already chosen) | The mix pass in M1 polish | Music (paused until M1 is fun), Deadblock cues, side-2+ ambiences |

---

## 3. Assets the next playable build needs (M1, after the rebuild merge)

**Quality key:**
- **G** = grey box / stage 0: mechanic first; size, pivots, collision and interaction spots right; flat colour from the grey-box colour plan.
- **P** = production / stage 1+: PS2 look, 128 px textures, per-metre budgets.

**M1 is played in G first.** P comes only after the director's "this is fun" on the G build, piece by piece.

| Group | Asset | Quality for the next build | Notes |
|---|---|---|---|
| **Engine** | **Engine v03b Open Bore** (office/art 8992eb6) on grey box v07 (towers 19.5 m, stairs 3.0 m, deck 7×3, Lectern 0.55 m back, flywheel 1.25×), one face mirrored ×4 | **G** | Models from Art/LD, never code boxes; the Coder does colliders and triggers |
| Engine | Hoppers (intake trays as funnels), the P2 bar shelf, the bar pile, bar mouths | G | Locked 12-02 |
| Engine | Lectern lever box (lamps, firing row, dial, floor lever) | G (v02 as locked) | — |
| Engine | Relic x-ray set for the REV view | as now | Only changes if the director picks Open Bore v03b and says the relic must match |
| Engine | **States:** ruin / cold / running / hot / near red / stalled, shown by light, colour and sound (one heat value) | G (emissive + light only) | **The ruin look is not parked yet.** The director: "Let me see the ruined version first before parking it." Art ruin v05 is coming as a board card |
| **Raiders (side 1 only)** | Siphon (1.3 m, 3 hp), Glowplug (~3 m long, 10 hp), Knocker (~5 m, 40 hp, front plate) | **G** with the run/attack/hit/death anims needed to read the fight | **The Knocker charge tell is locked.** Knocker anim v04 exists (office) |
| Raiders | **Not in M1:** the Deadblock (side 2, the expedition raid) and nests 2+ | — | — |
| **Machines** | The **10** M1 kinds: Drill, Big drill, Belt, Splitter, Inserter, Chest, Forge, Assembler, Lab, Wall (**no Smelter**, the director 12-04, as the code plays now) | **G** (Drill, Big drill, Wall, Belt and Inserter stage 0 exist in ArtSource) | Rack, Combo arm and Smelter are OUT of M1. **Turntable comes after M1** (the director 12-04); the Inserter stays. Forge, Assembler, Lab, Splitter and Chest still need stage 0 **(Lead's reading; Art to confirm)** |
| **Belts** | One start tier belt, 3.24 items/s, items drawn instanced | G | No second belt tier in M1 **(Lead's reading)** |
| Walls | Wall v3 (on the Gasket footing; wreck and ruin looks) | G | Wreck look exists in code |
| **World (M1)** | Today's 240 m map, ore rings L2, the start area (S2 forecourt), the Gasket wall at 49 m with a 25 m port, smoke-front raid entries, frost/heat circle | G | No 3-5 km world in M1 |
| **Player** | The third-person Master: walk, gun, build mode, hand feed, lever | G | Mocap parked |
| **HUD** | HUD v1, the 10 hotbar icons (64 px drafts), the rev gauge | Drafts as locked | The PS2 redraw comes later |

---

## 4. Office work I already know we won't use soon

These are **not wasted**: they are locked and kept. But no more depth is needed until the phase that uses them.
- **Tier 3 Grow, the hour-3 seal, tier 4 Line Shafts, research pacing Middle** (Systems): phases 4-6.
- **Nest raids 2-11, the Seizer/Deadblock fight and its 8-10 m model, rename and art redesign, its sound cues** (Systems, GM, Art, Sound): side 2.
- **Heat upgrade tree (4 branches), the jump start, heat carry-over A1** (Systems): after M1's core is fun. The heat carry-over playtest is still open.
- **Logistics 3D mock-up v01, train and outpost ideas** (Art 3D, Systems): phase 3, the world.
- **World Book chapters beyond what M1 shows** (all depts): a reference, not build input now.
- **The 40-concepts gallery, region names, motifs, landmarks v1** (GM, Art, LD): later regions. Landmarks v1 is still waiting on the director.
- **Open Bore engine v03b** is now the M1 engine (12-04), so it's no longer parked. Open: should the relic x-ray step its heads to match?
- **Turntable A code swap** (~30 files): **after M1** (the director 12-04). Earlier note: The director picked it on the office board, but under the rule it waits for the director's word at home. It gets added to phase 2 when they say so. **12-04:** the director likes it a lot but asked whether it gets too complicated with 100 or 1,000 running at once. Office Systems is writing a sim and draw cost answer. It stays out of M1 until the director decides after that answer.

---

## How to use this for the check
**Before the rebuild merge**, an office job since 12-01 was **on the road map** if it fed one of these:
- phase 0 (the rebuild)
- phase 2's M1 set (the first 10 minutes, the engine for side 1, fight feel with the 3 raiders, HUD v1, the M1 sounds)
- a foundation rule (density, palette, loudness, naming)

Design work for phases 3-6 was **ahead of the road map**. It's not wrong if the director asked for it on the board; flag it as "ahead" rather than "off".
