# Office road map check (Office Lead, 2026-12-04)

The director asked for this check. It compares the office's work since 12-01 against the home Lead's road map, `reports/Lead - Road map (full).md` (da6417f).

**Inventory.** About 690 office commits were grouped into work items. Counts are approximate.

**Labels**
- **ON**: feeds phase 0 (the rebuild) or the M1 set.
- **AHEAD**: design for phases 3-6, asked for on the board. It is kept, but no more depth is needed now.
- **OVER**: an M1 item taken past grey box before the director's "fun".

## ON the road map
- Coder: plain data, brief 7, brief 8 (running).
- Raider 2D designs for Siphon, Glowplug and Knocker; raider size ladder.
- First-hour script; D1 fillers.
- Names the player sees.
- UI hotbar icons and fonts; HUD D1.
- Sound: Knocker tell, raid_warning, heat near red, LoudLog values.
- Engine grey box v05-v07.
- World Book core (foundation reference).

## OVER: on the road map, but past grey box
- Knocker 3D, ~27 commits: Meshy (35 credits) and Tripo tests, textured model, rig.
- Knocker animation v03-v07: Wan AI clips on our GPU (~2.5 h total).
- M1 needs the Knocker at grey box with run, attack, hit and death anims. The director now builds the Knocker themself.

## AHEAD of the road map (kept, park now)

| Item | Commits (approx) | Dept |
|---|---|---|
| Turntable v03-v07 + rules (Inserter swap waits for the director at home) | ~30 + GM reviews | Art, Sys, GM |
| Engine ruin v01-v05, Heart view, terraces, stairs, rebuild storyboard (M1 needs states as light/colour only) | ~12 + reviews | Art, GM, Sys |
| Engine v03 Tall God / v03b Open Bore redesign (home still has v05 as signed; see conflict 1) | ~8 + reviews | Art, GM |
| Belt pieces / belt levels (Gantry + Hoist unlock at Tier 4; M1 has one belt tier) | ~8 | Art, Sys |
| Logistics mock-ups, inserter options | ~8 | Art 3D |
| Seizer/Deadblock design, fight, cues (side 2) | ~15 | Art, Sys, GM, Sound |
| Tier 3/4, game structure, pacing hours 2-3, heat upgrades, jump start, nest raids, endgame | ~35 | Systems |
| Lore beyond M1: arcs, carvings, murals, Ancients, rebuild sequence | ~20 | GM |
| Concept gallery, Master options, Plainwork, PS2/Codex UI directions | ~15 | Art, UI |

**Rough share:** about half of the office's design commits since 12-01 are AHEAD. Most of that was asked for on the office board, so it is ahead rather than wrong. But it went to the board before the M1 set it should have waited behind.

## Conflicts to settle with the director
1. **The engine for M1.** Home's road map uses grey box v05. On the office board the director signed v07 (t195), then picked v03b Open Bore. Which one does M1 build?
2. **Turntable vs the Inserter in M1.** The director picked the Turntable on the office board. Home's rule says it waits for the director's word at home.

## M1 work the office has NOT done yet (home's NOW list)
- **Art 3D, stage 0:** Forge, Assembler, Lab, Splitter, Chest; wall v3; Siphon and Glowplug run, attack, hit and death anims at the ladder sizes. Engine v05 pieces go to the Coder through the LD rules.
- **Systems:** side-1 raid timing, rewards and difficulty curve; first-10-minutes tutorial numbers; bot test plans for M1.
- **GM:** only the on-screen names for M1; engine truth checks.
- **UI:** HUD v1 third-person-first, the rev gauge, the "too cold to build" message, the build-mode (iso) HUD.
- **Sound:** the M1 loop sounds: gun, hits, the 3 raiders, engine under load and heat, build placement.
