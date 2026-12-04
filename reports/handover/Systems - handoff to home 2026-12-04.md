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

**World rules check:** a handoff only; it changes no design. Every listed design follows brief 10's rules after the brief 11 fixes. The far raids (rule 4), co-op (rule 6) and travel (rule 8) are covered by the locked B6/B8/D and A1–A3. Rules 1–3, 5, 7, 9 and 10: n/a or already passing.
