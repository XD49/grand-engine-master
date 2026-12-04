# Systems: handoff to home, 2026-12-04
office-Systems → home Lead. Director order (via the Office Lead): Systems goes back to home. Branch `office/systems`. Running log: `reports/handover/Systems - state.md`. Code baseline read: coder1/sim-split 1a6a920d (read only; Systems wrote no code).

## 1. State
All Systems work is committed and pushed to office/systems, with no uncommitted files. The office worked to home's road map M1 list (da6417f §2–3: tier 0+1, ~0:00–1:45, the 240 m map, engine v07, now Engine v03b Open Bore per home baaa943). The M1 numbers sit in one place, M1 pack v01, with the OL's Q1–Q4 answers. Briefs 10 and 11 are answered: A1–A5 are fixed in their docs, and B6, B8 and D are LOCKED (Lead, delegated, home reply 235650). Nothing has been run in Unity: all bot plans wait for PC1 at home.

## 2. M1 work
**Done**
| What | Commit | Path (reports/) |
|---|---|---|
| M1 pack v01: first 10 min, raid timing, rewards, difficulty, bot suite, supersede table | 5eaa0a36 | explore/Systems - M1 pack v01.md |
| Q1–Q4 (OL, 12-04): no Smelter (10 kinds); Forge shown locked; no Power Stroke in M1; hold pay 30 s PROPOSED, bots test it | b488e341 | handover/Systems - state.md |
| Tutorial (first 10 min, locked as a trial 12-02) | aaa697f5 | Systems - Tutorial series v1.md; Systems - Tutorial build order (for the Coder).md; Systems - First 10 minutes v1.md |
| Tension director (Noise, Strain, moods; shape B lock) | e2b8e165 | Systems - Tension director.md |
| Retune 5 (raid size, max_alive, strain bands) | 7f7271f9 | Systems - Build A retune 5.md |
| Bot plans: R11–R13, R3 fight surge, P1+P2 v02 | 7f7271f9 / c5424ed9 / f01264b7 | Systems - Bot test plans R11-R13.md; Systems - Bot plan R3 fight surge.md; explore/Systems - Bot run brief P1+P2 v02.md |
| Build view options (iso, after Heart view was rejected) + v03b height note | 3c30409b | explore/Systems - Build view options v01.md |

**Half-done**
- **The M1 bot suite (M1-T, R, F, W, S, D)** is specified in M1 pack §5 but **never run**. Order: T + R first, then F (needs ladder B: hp 3/10/40, still 3/6/12 in code), then W, S, D.
- **The first-10 retune list** waits on the director's play (state file row "first-10").
- **The build view pick** (1 + 2, or 3) is with GM's card. Correction pending: home says the towers are 19.5 m in M1, but my v03b note used GM's 31 m. At 19.5 m, the hidden ground behind the towers is ~28 m, not ~44 m.

**Next (home)**
- Apply ladder B and the new knobs: `first_raid_by_min` 10, `raid_hunter_share` 0.3→0.5 by 90 min, `raid_hold_pay_s` 30.
- Run M1-T and M1-R on 4 seeds, and check the 8–10 min first raid and the 5–8 min gaps.

## 3. Not-M1 work home must keep
| Item | Status | Commit | Path (reports/explore unless noted) | Director's words |
|---|---|---|---|---|
| Turntable rules v01–v04 | PROPOSED; DECIDED **after M1** (M1 keeps the Inserter) | 724b66c2 / 94925bf5 / 40cf8048 / 06495f6a | Systems - Turntable rules v01–v04.md | "just needs to look realistic" (a single rigid arm is OK) |
| Turntable at scale | Filed for later; StressRun not needed now | 84ee50a5 | Systems - Turntable at scale v01.md | "will it be too complicated when we have 100 or 1000 running at the same time?" → safe with conditions |
| Tier 3 (Clinker) + Grow | DECIDED (CLINKER, GROW, names) | 14eae704 | Systems - Tier 3 content plan.md; ../Systems - Tier 3 and Grow Coder spec.md | — |
| Tier 4 (Line Shafts) | PROPOSED; **parked until phase 3** (home 235650) | e61a46b8 | Systems - Tier 4 content plan.md | "is line shafts our version of the train… do we have outpost?" |
| Game structure v02 | PROPOSED (60% load by train from T10 is flagged for phase 3) | ff044ce5 | Systems - Game structure v02.md | comments on v01 given via GM |
| Pacing hours 2–3 v02 + Pacing v03 | Pacing DECIDED Middle; sheets PROPOSED; A1/A2 fixes in | d304938d / 4bdf6122 | Systems - Hours 2-3 pacing sheet v02.md; Systems - Pacing v03.md | "deadblock can be at the nest. But very far away… a big big nest" |
| Heat upgrade tree | DECIDED "four" (names PROPOSED); parked for M1 | 113ae3fe | Systems - Heat upgrade tree.md; ../Systems - Heat upgrade tree Coder list.md | — |
| Heat carry-over | DECIDED A1 (cold = half speed) | 7c0800f3 | Systems - Heat carry-over.md | — |
| Jump start | DECIDED A (Lab hand crank); parked for M1 | bf549721 / 187ece96 | Systems - Jump start.md; Systems - Jump start crank tuning sheet.md | "realistic hand crank, many taps, tunable" |
| Nest raids 1–5 (+ Grow 6–11) | DECIDED "heat"; v02 (no Seizer at nests) PROPOSED | f01264b7 | Systems - Nest raids 1-5 v02.md | "no Seizer at nests or the factory" |
| Deadblock (ex-Seizer) fight + arc | Fight DECIDED v2 "parts" on Art shape B; arc numbers PROPOSED; A2 token rule in Pacing v03 | 6a8d5e20 / c2b6bd26 | Systems - Seizer fight v2 (Bile Titan study).md; Systems - Seizer arc numbers v01.md | REVISE: "study the Bile Titan" |
| Rebuild timing | PROPOSED; A3 fix in (engine zone freeze); scene YES as GM d7fe0122 (home 235650) | e130b53b | Systems - Rebuild timing v01.md | — |
| Endgame | PROPOSED (pick A + road B later, NG+; 16–24 h flag) | f79e5a8f | Systems - Endgame options v01.md | — |
| World-scale fixes | Brief 10 check; brief 11 A1–A5 fixed; B6/B8/D LOCKED (Lead, delegated) | 868bd80f / 7447ced1 | Systems - World-scale rules check v01.md; Systems - World rules fixes B and D v01.md | — |
| Radial heat (frost) | LOCKED 12-02; B8 swell look-only now LOCKED | b8e5e0f2 | ../engine-brief/Systems - Radial heat (frost) mechanic.md | — |
| Belt levels (Gantry on Hoists) | DECIDED D, T4; parked | (state file, 12-04) | ../handover/Systems - state.md | — |

## 4. Locked decisions and rules I follow
- **Road map** da6417f (+ v2 267ac8b): M1 NOW list only. Parked: tier 3/4, the hour-3 seal, nests 2–11, the heat tree, the jump start, outposts/trains, Gantry/Hoist.
- **Raider ladder B** (of-sys-raider-size): 3 / 10 / 40 + plate ×0.25. Hp never scales.
- **Shape B** (sys-pressure): relax 120 s, no strays, band 20/80. **SD-019** Noise. **R3** smoke fronts.
- **Brief 10 world rules** (inbox 20261203-234350) and **brief 11 fixes** (235244); home decisions 235650 (dice roll far raids; per-player Strain; travel order: near outposts ~500 m, then a tractor before the Wilds).
- **Office rules:** specs only (no code, nothing in `GrandEngine/Assets`, no GPU); a new version = a new file with an exists-check; engine words, never casino words; GM owns the story; the later lock wins; report only to the OL; every new doc ends with a World rules check; no "DIRECTOR QUESTION"s, so questions go to the home Lead.

## 5. Open questions for home; uncommitted files
1. Hold pay 30 s: keep it after the M1-R/M1-S bot runs?
2. Tractor speed: 10 m/s proposed (D table). Final numbers at phase 3 planning.
3. M1 tower height: confirm 19.5 m (home T5) vs 31 m (GM v03b), for the build view numbers.
4. Ladder B in code: who applies 3/10/40 + plate before M1-F?
5. Forge: shown locked at 6000 research. Is a cheaper M1 Forge wanted later?
- **Uncommitted files: none.**

## 6. Tools and scripts
- `tools/balance-sim/sim.js` (+ `sim_v1.js`): the Node pacing/raid sim used for the pacing sheets.
- `tools/bot/`: the bot harness the plans target (runs at home on PC1).
- Board images: `reports/board/img/Systems - *.png`.


## 8. Everything Systems made or decided in the office (12-02 → 12-04)
All files under `reports/` that office-Systems created or edited since the first office commit (545e7a2e, 2026-12-02). First / last = commits. Work from before the office (Tension director, Retunes 1–5, Tutorial series, First 10 v1, Radial heat, Loop v3, decision log) is home's and is not listed here.

| Path (reports/) | First | Last | Status |
|---|---|---|---|
| Systems - Bar pile on the shelf (Coder spec).md | e4ef8f08 | e4ef8f08 | DECIDED (director yes 12-02) |
| Systems - Bar shoot-out landing options.md | ac4d88f0 | a426c353 | DECIDED (fountain VFX only, director 12-02) |
| Systems - Bot plan R3 fight surge.md | c5424ed9 | c5424ed9 | Plan; waits for PC1 |
| Systems - Call-downs and crater fuel.md | a1e9bfc5 | e61a46b8 | DECIDED sys-calldowns A / Warm Crater; parts STALE |
| Systems - Heat carry-over Coder list.md | 7c0800f3 | 7c0800f3 | DECIDED A1 |
| Systems - Heat upgrade tree Coder list.md | 113ae3fe | 7c0800f3 | DECIDED four (names PROPOSED) |
| Systems - Jump start Coder list.md | bf549721 | bf549721 | DECIDED A; parked |
| Systems - Nest raids Coder list.md | 113ae3fe | 7c0800f3 | DECIDED heat |
| Systems - Pacing Middle Coder spec.md | e61a46b8 | e61a46b8 | DECIDED |
| Systems - Raider ladder v1 Coder list.md | 10f6cec9 | 10f6cec9 | DECIDED B |
| Systems - Seizer fight Coder list.md | 7c0800f3 | 6a8d5e20 | DECIDED v2 parts |
| Systems - Ship-to-beam beat.md | c5424ed9 | c5424ed9 | Done (keep 1.6 s) |
| Systems - Tier 3 and Grow Coder spec.md | a1973b2d | 14eae704 | DECIDED |
| board/img/Systems - Endgame options timeline v01.png | e48e7bc1 | e48e7bc1 | Board image |
| board/img/Systems - Game structure v01.png | 64dc5b7a | 64dc5b7a | Board image |
| board/img/Systems - Game structure v02.png | 2bec8dc7 | ff044ce5 | Board image |
| board/img/Systems - Tier 3 resource sources.png | 0893ed22 | 0893ed22 | Board image |
| board/img/Systems - Tier 4 leap options.png | 8c9f7d2e | 8c9f7d2e | Board image |
| board/img/Systems - Tier 4 shafts vs trains.png | e61a46b8 | e61a46b8 | Board image |
| board/img/Systems - Tier pacing vs plan.png | 8c9f7d2e | 8c9f7d2e | Board image |
| explore/Systems - Belt levels v01.md | 40cf8048 | 40cf8048 | DECIDED D (Gantry on Hoists, T4); parked |
| explore/Systems - Bot run brief P1+P2 v02.md | f01264b7 | f01264b7 | Plan; waits for PC1 |
| explore/Systems - Bot run brief P1+P2.md | bea57625 | bea57625 | Superseded by v02 |
| explore/Systems - Bot run checklist P3 (tier 3 + Grow).md | f9c75fdc | f9c75fdc | PROPOSED |
| explore/Systems - Build view options v01.md | 23d6092a | 3c30409b | PROPOSED |
| explore/Systems - Dead spot D1 fillers.md | 7324139b | 66424ac4 | PROPOSED |
| explore/Systems - Endgame options v01.md | e48e7bc1 | f79e5a8f | PROPOSED (pick A + road B later) |
| explore/Systems - Factory and raid numbers v01.md | 2bec8dc7 | ff044ce5 | PROPOSED |
| explore/Systems - Failure and the mend spec v01.md | 58c92c17 | f79e5a8f | PROPOSED |
| explore/Systems - First hour pacing sheet v02.md | f01264b7 | f01264b7 | PROPOSED |
| explore/Systems - First hour pacing sheet.md | fd16fbb1 | fd16fbb1 | Superseded by v02 |
| explore/Systems - First hour script v01.md | 58c92c17 | f79e5a8f | PROPOSED |
| explore/Systems - First hour script v02.md | ebf064b1 | 7564c037 | PROPOSED |
| explore/Systems - Game structure v01.md | 64dc5b7a | afce31f4 | PROPOSED |
| explore/Systems - Game structure v02.md | 2bec8dc7 | ff044ce5 | PROPOSED |
| explore/Systems - Heat carry-over.md | 9bb6a39a | 7c0800f3 | DECIDED |
| explore/Systems - Heat upgrade tree.md | cd294e22 | 113ae3fe | DECIDED |
| explore/Systems - Hours 2-3 pacing sheet v02.md | f01264b7 | d304938d | PROPOSED |
| explore/Systems - Jump start crank tuning sheet.md | 187ece96 | 187ece96 | DECIDED A; parked |
| explore/Systems - Jump start.md | 6fecc166 | bf549721 | DECIDED |
| explore/Systems - Logistics redesign check v01.md | 32db210a | ebf064b1 | PROPOSED (crossings stay a cost) |
| explore/Systems - M1 pack v01.md | 5c26cd6b | 5eaa0a36 | PROPOSED |
| explore/Systems - Nest raids 1-5 v02.md | f01264b7 | f01264b7 | PROPOSED change to DECIDED card |
| explore/Systems - Nest raids 1-5.md | cd294e22 | 113ae3fe | DECIDED heat (v01 kept) |
| explore/Systems - New knobs for the Coder.md | e70d0dd3 | e70d0dd3 | PROPOSED |
| explore/Systems - Pacing v03.md | e16d7d6f | 4bdf6122 | PROPOSED; pacing DECIDED Middle |
| explore/Systems - Rebuild timing v01.md | 22b0db07 | e130b53b | PROPOSED |
| explore/Systems - Second hour pacing sheet.md | a4ccba25 | a4ccba25 | Superseded by Hours 2-3 v02 |
| explore/Systems - Seizer arc numbers v01.md | 7564c037 | c2b6bd26 | PROPOSED |
| explore/Systems - Seizer boss fight.md | cd294e22 | 7c0800f3 | Superseded by fight v2 |
| explore/Systems - Seizer fight v2 (Bile Titan study).md | bf549721 | 6a8d5e20 | DECIDED v2 parts, Art shape B |
| explore/Systems - Third hour pacing sheet.md | 6b98c816 | a1973b2d | Superseded by Hours 2-3 v02 |
| explore/Systems - Tier 3 content plan.md | 45c50b18 | 14eae704 | DECIDED |
| explore/Systems - Tier 4 content plan.md | 335ce905 | e61a46b8 | PROPOSED; parked to phase 3 |
| explore/Systems - Turntable at scale v01.md | 84ee50a5 | 84ee50a5 | Filed for later |
| explore/Systems - Turntable rules v01.md | 5ba132ad | 724b66c2 | PROPOSED; Turntable after M1 |
| explore/Systems - Turntable rules v02.md | 94925bf5 | 94925bf5 | PROPOSED; after M1 |
| explore/Systems - Turntable rules v03.md | 40cf8048 | 40cf8048 | PROPOSED; after M1 |
| explore/Systems - Turntable rules v04.md | 06495f6a | 06495f6a | PROPOSED; after M1 |
| explore/Systems - West face Drive End salvage check.md | 1de543dd | e61a46b8 | DECIDED A |
| explore/Systems - World rules fixes B and D v01.md | ba7ac348 | 7447ced1 | LOCKED (Lead, delegated) |
| explore/Systems - World-scale rules check v01.md | 868bd80f | 868bd80f | Done (brief 10) |
| handover/Systems - state.md | 545e7a2e | 3c30409b | Running log |
| world-book/Systems - Raider size and toughness ladder v0.md | 05c304a1 | b5ab9083 | Superseded by v1 |
| world-book/Systems - Raider size and toughness ladder v1 (decided).md | 10f6cec9 | a256f8b3 | DECIDED B |
| world-book/Systems - play facts for cross-check.md | 7b1914a8 | 4cc519a3 | Reference for GM |

**World rules check:** a handoff only; it changes no design. Every listed design follows brief 10's rules after the brief 11 fixes. The far raids (rule 4), co-op (rule 6) and travel (rule 8) are covered by the locked B6/B8/D and A1–A3. Rules 1–3, 5, 7, 9 and 10: n/a or already passing.
