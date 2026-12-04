# GM handoff to home (2026-12-04)

**Grand Mechanist, office PC.** Branch `office/gm` (worktree `wt-gm`). All paths are under `reports/`. Commits are office/gm unless marked.

## 1. State
The GM's office work is all committed and pushed; nothing is uncommitted. M1 work (re-pointed 12-04 to the road map NOW list) is the on-screen names, the engine truth check (now against **Engine v03b Open Bore**, the M1 engine) and the Art review loop. Ruin v05 was approved in r1. Brief 10 and brief 11 (world rules) are answered. Lore beyond M1 is parked but kept in full in the World Book. GM work is in `handover/GM - state.md` (one line per job).

## 2. M1 work
**Done**
- On-screen names (HUD, the 10 buildings, the 3 raiders, engine parts): `explore/GM - M1 on-screen names v01.md` (ddc7fcdf). Inserter stays "Inserter" in M1; no Smelter.
- Engine truth check v02 vs v03b: `explore/GM - M1 engine truth check v02.md` (545538fb). v01 is superseded (b9ff266c).
- ch3 updated: T2 (Open Bore ruin ships in M1), T5 (towers, grey box 19.5 m), T8 (stairs 3.0 m wide, deck 7×3, positions from Art's v03b file): `world-book/03 - The Grand Engine.md` (545538fb).
- Ruin v05 spec + r1 review APPROVED, with 4 notes: `explore/GM - Engine ruin v05 spec.md` (2bb64f59; Art office/art eb83ec9a).
- World-scale rules check (brief 10, 5-line understanding + 13 rows): `explore/GM - World-scale rules check v01.md` (eb3e4279).
- Brief 11: A2 Deadblock sim token (d7f92234); B7 rebuild camera for the firing player only (d7fe0122, relabelled 6259cb63); C11 = truth check v02.
- Raider hp in ch5 set to the M1 target 3 / 10 / 40 + Knocker front plate (5727d765). The code is still 3/6/12 until the home bot runs.

**Half-done**
- Batch 3 building renames (Stamp, Big stamp, Drag chain, Manifold, Parts bin, Fitter, Test bench): card text in names v01 §6. PROPOSED; the director hasn't picked.
- Engine state words (Cold · Running · Hot · Redline · Stalled): PROPOSED, waiting on UI.

**Next (for home)**
- Ruin v05 board card (after Art fixes the 4 notes).
- ch3 tower row: replace the DRAFT look with v03b values once the 19.5 m vs 31 m question is answered.
- An eye-height third-person check of the Bore Cut, the towers and the Gasket gate (rule 7).

## 3. Not-M1 work with the director (keep)
| Item | Status | Commit · path | Director's words / note |
|---|---|---|---|
| World Book ch1–6, ch11 (+ phone pages ch1–11) | Living reference; locks marked per row | ch1 e9993ff1, ch2 f89f34d5, ch3 545538fb, ch4 b12318a8, ch5 5727d765, ch6 2939a2e4, ch11 a229ebac · `world-book/` | Parked as new lore; kept up to date with locks |
| Engine lore: "the heart never broke; the stone body fell" | DECIDED (ch3) | ch3 · `world-book/03` | Also the reason the cut stone shows a running engine |
| Engine v03b Open Bore | DECIDED, it IS the Grand Engine | 28582950 · `explore/GM - Engine v03b open bore spec.md` (Art 8992eb62) | "the Grand Engine design will use the latest" |
| Ruin / the Choke (stage 0) | Ruin v04 APPROVED; v05 APPROVED r1 | d6af0d6b, 2bb64f59 · `explore/GM - Engine ruin v04/v05 spec.md` | Heart view REJECTED: "I think heart view is not working, we need a new solution" |
| The Ancients (history, worked the engine, stairs) | ch2 SIGNED rows; lore notes PROPOSED | f89f34d5 · `world-book/02`; c84f2595, 2bba656f · `Lore note - …` | P2-3 "They never gave themselves faces" SIGNED 12-04 |
| Carvings story arc / murals | v02; Figures DECIDED B (faceless human figures in murals) | 6cb67a19 · `world-book/Story arc - reading the carvings v02.md` | 12-04 figures B |
| Emblem: the Turn (G/G4) | Shape picked; story v01; "no face, figure or letter" signed | abc65009 · `world-book/Emblem story - the Turn v01.md` | Broken Turn = dead god (on the Deadblock) |
| Engine motifs / rite icons (no stripes on Ancient parts) | Look rule; hazard stripes allowed again only on Master builds | a47b110b · `explore/GM - Engine motifs (no stripes).md` | The director reversed the stripe ban; the Frostpunk look stays banned (cb7433cc) |
| Look brief Ancient vs Master | v03 current | c84f2595 · `world-book/Look brief - Ancient vs Master v03.md` | Ancient = calm cast bronze/stone; Master = bolted grey steel |
| Rebuild sequence | v03 DECIDED; keystone watch-only DECIDED; B7 co-op change asked | 6259cb63 · `world-book/Rebuild sequence v03.md` | "don't cut to fixed": first time never skippable |
| Deadblock arc (3 meetings) | Name + look DECIDED 12-03; arc v02; A2 token amendment; PARKED for M1 | d7f92234 · `explore/GM - The Deadblock arc v02.md` | "no Deadblock in the first hour or at the factory"; meeting 3 "so we know how [badly off] we are" |
| Giant rung (Deadblock body) | PROPOSED | 184469b6 · `world-book/05b - Giant rung (PROPOSED).md` | Size ladder B DECIDED (Deadblock 8–10 m) |
| Turntable | DECIDED as the Inserter replacement, after M1 | a4a75da9 · `world-book/Turntable v01.md` | Art v07 APPROVED r2 |
| Belt levels: Gantry / Hoist | DECIDED (D, 2.2 m); names SIGNED | 2939a2e4 · `explore/GM - Belt levels names v01.md` | Art work parked (brief 11 C12) |
| Lexicon / names | ch6 = the Lexicon; batch 3 PROPOSED; call-down (G2), nest = Sump (DECIDED), regions (G8), the mend, upgrades | `world-book/06 - Names.md`; `explore/GM - Names batch 3`, `Call-down names (G2)`, `Nest name (G1)`, `Region names (G8)`, `The mend names v01`, `upgrade names check` | Batch 3 answer "b": rename the Factorio words, with new concepts that fit the world |
| Who the Siphons are, the Master | PROPOSED lore | ea9a405f · `explore/GM - Who the Siphons are v01.md`, `The Master v01.md` | "the Master" = a title (co-op: a crew of Masters) |
| Endgame, structure, rare ore rings/train ride, Cooling terraces v03 | PROPOSED / parked | 15b9fdbd, c84f2595, 57f24b38, 40f58d35 · `explore/` | Tier 4 shafts, trains tier 5+ (the travel question is with home) |
| 40 concepts, Logistics concepts | Idea banks | 36c2b088, c84f2595 · `world-book/` | — |

## 4. Locked rules I follow
- Every name comes with its lore, game job and look. Engine words only; no casino words ("wheel", "spin") in player text (GM charter).
- New ideas are PROPOSED; locked items change only by the director. Flag gaps, never fix them silently. A version bump means a new file name, with an exists-check first.
- Clashes go to the home Lead as questions, never as "needs the director" (director 12-04).
- Report only to the Office Lead; no messages between departments (director 12-04). Keep tokens low.
- Every doc ends with a "World rules check" line (brief 11 E). Check the road map NOW list before anything goes on the board.
- All Art goes through the GM loop (max 5 rounds) before the board. AI animation references need a GM check and then the director's yes.
- The Knocker 3D is the director's own build; office Knocker work is closed (12-04).
- M1 = road map NOW list (home da6417f / 267ac8b); M1 engine = Engine v03b Open Bore (home baaa943).
- Nothing in `GrandEngine/Assets`; no Blender, ComfyUI or GPU; never touch the main `grand-engine` folder.

## 5. Open questions for home · uncommitted files
1. **Towers:** is 19.5 m the M1 grey box height only, with v03b's 31 m as the final? (The Governor clearance must be rechecked at the final height.)
2. **T1:** are the v05 changes (stairs 3.0, deck 7×3, Lectern 0.55 back, flywheel 1.25×) all in grey box v08?
3. **T4:** which tray version is in v08 (ch3 says v06)?
4. **T9 (Systems):** raise the FCamCut top to ~36 m for the Governor at full revs.
5. **B7:** may the rebuild camera move only for the player who fired the lever?
6. **Brief 10 rows:** the Deadblock nest as a zone record, and early travel before tier 5 trains.
7. Batch 3 renames and the engine state words are waiting for a pick.
- **Uncommitted files:** none.

## 6. Tools and scripts
- Card and page builders (Python + PIL): `world-book/img/gm-build-*.py` (ch1–11 phone pages, batch 3 cards, call-down card). They write into `world-book/img/`.
- Reading Art files: `git show <commit>:reports/art/... | git lfs smudge > scratch/file.png` (LFS pointers), into the scratchpad only.
- Sound refs in `world-book/snd/`; the 40 concepts data in `world-book/concepts-40-v01.json`.

**World rules check:** n/a for a handoff; the docs it lists carry their own checks (brief 10/11 rows 1–13, A2, B7, C11).
