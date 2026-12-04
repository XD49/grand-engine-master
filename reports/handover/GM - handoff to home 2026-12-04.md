# GM handoff to home (2026-12-04)

**Grand Mechanist, office PC.** Branch `office/gm` (worktree `wt-gm`). All paths are under `reports/`. Commits are office/gm unless marked. §7 lists everything since the first office day.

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

## 7. Everything since the first office day (12-02 to 12-04)
The office GM started on 2026-12-02 (first commit e415d35d). Nothing was left only at home.

### 7a. Decisions made in the office (director, unless marked)
- **12-02:** "face" = the building quarter, "arm" = lore only, "side" = a direction (of-gm-names-3 "both"). Names batch 2 (Ancient part names) decided (of-gm-names-4). Size ladder B (Siphon 1.3 < Master 1.8 < Glowplug ~3 < Knocker ~5 < Deadblock 8–10 m). Raider looks: Siphon a knuckle-walking hunch, Glowplug a finned wolf with a plug head, Knocker one giant hammer arm. The edge name "the Cold Smoke" is locked. World Book plan approved with changes. Rite icons S1, a riveted square (of-ui-rite-icons-r2).
- **12-03:** Seizer renamed to **the Deadblock**; look v1; the 3-meeting arc, with no Deadblock in the first hour or at the factory. The nest on screen = **Sump**. Cooling terraces SIGNED (S0 frozen / S1 dry and hot / S2 coolant falls). The ruin may show broken towers and the crown down (visual only, rebuilt on wake). Batch 3 answer "b": rename the Factorio words. The world is seeded Valheim-style: rings, 64 m zones, a 3–5 km test (home 6995cda). Raiders may hide an animal breath layer in Sound, felt and never heard as an animal. Pyramid profile: 4 bands (GM look call, delegated).
- **12-04:** Engine v03b Open Bore IS the Grand Engine (cut x ±3.0). Ruin v04 approved. Heart view REJECTED. Turntable replaces the Inserter, after M1. Belt levels D: Gantry / Hoist SIGNED. Keystone = watch only. Figures in murals B (faceless). P2-3 "They never gave themselves faces" SIGNED. Hazard stripes allowed again (Master builds only). The director builds the Knocker themself (office Knocker work closed). No Smelter in M1. M1 re-point to the road map NOW list. Report only to the OL. Clashes become questions for the home Lead.

### 7b. Art reviews run by the GM (max 5 rounds; full log in `handover/GM - state.md`)
- Engine: v02 profile, cooling terraces, ruin v03/v04/v05, v03b Open Bore, storyboard v03 (G4 Turn on the keystone), the stairs/Pulpit, falls and dot row: all APPROVED in r1–r3.
- Raiders: Siphon, Glowplug and Knocker designs and idles; Knocker anim v07 r2 APPROVED (then withdrawn when the director took the Knocker); Knocker director reference v01 PASS.
- Factory: the Turntable v07 APPROVED r2 (rigid arm), the Master's look (grey forged steel, no brass), Belt levels board APPROVED r2.

### 7c. Every GM file touched in the office
Status = the strongest tag in the file's header (auto-read; the World Book rows inside a file carry their own tags). First = date + first office commit; Last = the latest commit.

| File (under `reports/`) | First | Last | Status |
|---|---|---|---|
| `Mechanist - Lexicon v0.md` | 12-02 e415d35d | a4a75da9 | DRAFT |
| `Mechanist - Loop names v2.md` | 12-02 294500cf | a3756c38 | reference |
| `Mechanist - Lore Bible outline.md` | 12-02 e415d35d | e415d35d | DRAFT |
| `Mechanist - Lore whole picture v0.md` | 12-02 e415d35d | b3bdd757 | DRAFT |
| `Mechanist - Names batch 2 (Ancient part names).md` | 12-02 20255efa | 69e1fe23 | DRAFT |
| `Mechanist - World environment v0.md` | 12-02 33fae5e0 | a3756c38 | reference |
| `world-book/01 - The world in one page.md` | 12-02 20255efa | e9993ff1 | PROPOSED |
| `world-book/02 - History and the Ancients.md` | 12-02 4f444dfe | f89f34d5 | PROPOSED |
| `world-book/03 - The Grand Engine.md` | 12-02 f60819db | 545538fb | PROPOSED |
| `world-book/04 - Places.md` | 12-02 a37184d1 | b12318a8 | PROPOSED |
| `world-book/05 - Creatures and raiders.md` | 12-02 9e6b2b7e | 5727d765 | PROPOSED |
| `world-book/05a - Glowplug (sample entry).md` | 12-02 20255efa | 5727d765 | PROPOSED |
| `world-book/05b - Giant rung (PROPOSED).md` | 12-02 0f01a67e | 184469b6 | DECIDED |
| `world-book/06 - Names.md` | 12-02 a04f21be | 2939a2e4 | PROPOSED |
| `world-book/11 - Open questions.md` | 12-02 cdf776e8 | a229ebac | DECIDED |
| `world-book/Research - How world and art bibles are presented.md` | 12-02 af63987a | af63987a | reference |
| `Mechanist - Grand Engine design v1.md` | 12-03 a3756c38 | a3756c38 | SUPERSEDED |
| `Mechanist - Hunter name v0.md` | 12-03 a3756c38 | a3756c38 | reference |
| `Studio - Locked.md` | 12-03 3fc37c00 | 3fc37c00 | reference |
| `explore/GM - Call-down names (G2).md` | 12-03 7d7a017f | 7d7a017f | PROPOSED |
| `explore/GM - Endgame options v01.md` | 12-03 ea9a405f | 15b9fdbd | DRAFT |
| `explore/GM - Engine motifs (no stripes).md` | 12-03 6449cc85 | a47b110b | PROPOSED |
| `explore/GM - Factory and raid v01.md` | 12-03 12ea9874 | c84f2595 | PROPOSED |
| `explore/GM - First hour words v01.md` | 12-03 15b9fdbd | 15b9fdbd | PROPOSED |
| `explore/GM - First hour words v02.md` | 12-03 3a6ec5fc | 57f24b38 | PROPOSED |
| `explore/GM - Frostpunk check.md` | 12-03 cb7433cc | cb7433cc | reference |
| `explore/GM - Heat carry-over.md` | 12-03 cf4e4796 | 631962cf | PROPOSED |
| `explore/GM - Names batch 3 (tier 0-2).md` | 12-03 77d2db68 | 184469b6 | DECIDED |
| `explore/GM - Nest name (G1).md` | 12-03 9fb519b2 | 9fb519b2 | PROPOSED |
| `explore/GM - Progression board v01.html` | 12-03 c863027b | c84f2595 | reference |
| `explore/GM - Rare ore rings and the train ride v01.md` | 12-03 0d80fbca | 57f24b38 | DECIDED |
| `explore/GM - Region names (G8).md` | 12-03 38227b4c | b3bdd757 | PROPOSED |
| `explore/GM - Seizer new names v01.md` | 12-03 8e8d6c98 | 8e8d6c98 | DECIDED |
| `explore/GM - Structure notes v01.md` | 12-03 12ea9874 | c84f2595 | PROPOSED |
| `explore/GM - The Deadblock arc v02.md` | 12-03 57f24b38 | d7f92234 | DECIDED |
| `explore/GM - The Master v01.md` | 12-03 ea9a405f | ea9a405f | reference |
| `explore/GM - The Seizer arc v01.md` | 12-03 d096e3b6 | 7711dedc | PROPOSED |
| `explore/GM - The Seizer arc v02.md` | 12-03 3a6ec5fc | 3a6ec5fc | PROPOSED |
| `explore/GM - The mend names v01.md` | 12-03 ea9a405f | 15b9fdbd | DECIDED |
| `explore/GM - Tutorial step 7 reword.md` | 12-03 38f0ff44 | 38f0ff44 | PROPOSED |
| `explore/GM - West face (side 2).md` | 12-03 9fb519b2 | 9fb519b2 | PROPOSED |
| `explore/GM - Who the Siphons are v01.md` | 12-03 ea9a405f | ea9a405f | DECIDED |
| `explore/GM - upgrade names check.md` | 12-03 a93c8f72 | b1b21b1b | PROPOSED |
| `world-book/Concepts - 40 ideas v01.md` | 12-03 36c2b088 | 36c2b088 | PROPOSED |
| `world-book/Emblem story - the Turn v01.md` | 12-03 48e9f1bb | abc65009 | PROPOSED |
| `world-book/Gaps - what is missing v01.md` | 12-03 bc013b3d | a229ebac | reference |
| `world-book/Logistics concepts v01.md` | 12-03 9ef3b6f6 | c84f2595 | DECIDED |
| `world-book/Look brief - Ancient vs Master v01.md` | 12-03 d42ac014 | d42ac014 | PROPOSED |
| `world-book/Look brief - Ancient vs Master v02.md` | 12-03 4d59d02c | d3f5ecf6 | SIGNED |
| `world-book/More like this - lore v01.md` | 12-03 b41615d4 | b41615d4 | PROPOSED |
| `world-book/Pages - plan for ch 2-4.md` | 12-03 a47b110b | a47b110b | PROPOSED |
| `world-book/Pages - plan for ch 6 + 11.md` | 12-03 3ae1c158 | 3ae1c158 | DECIDED |
| `world-book/Samples - plan for ch 1 + ch 5.md` | 12-03 a9bb5543 | 16813a22 | PROPOSED |
| `world-book/Story arc - reading the carvings v01.md` | 12-03 d7bad1d3 | d7bad1d3 | PROPOSED |
| `world-book/WB ch1 - phone page (linked).html` | 12-03 f41c341c | e9993ff1 | reference |
| `world-book/WB ch1 - phone page.html` | 12-03 b3eecd49 | b3eecd49 | reference |
| `world-book/WB ch10 - phone page (linked).html` | 12-03 e9993ff1 | b41615d4 | reference |
| `world-book/WB ch11 - phone page (linked).html` | 12-03 71843a65 | 184469b6 | reference |
| `world-book/WB ch2 - phone page (linked).html` | 12-03 f41c341c | 7794567c | reference |
| `world-book/WB ch3 - phone page (linked).html` | 12-03 799b7ca5 | a229ebac | reference |
| `world-book/WB ch4 - phone page (linked).html` | 12-03 799b7ca5 | 184469b6 | reference |
| `world-book/WB ch5 - phone page (linked).html` | 12-03 2e8f4581 | 184469b6 | reference |
| `world-book/WB ch6 - phone page (linked).html` | 12-03 71843a65 | 184469b6 | reference |
| `world-book/WB ch7 - phone page (linked).html` | 12-03 e9993ff1 | bcd89e09 | reference |
| `world-book/WB ch8 - phone page (linked).html` | 12-03 631962cf | 631962cf | reference |
| `world-book/WB ch9 - phone page (linked).html` | 12-03 e9993ff1 | 184469b6 | reference |
| `world-book/WB more - phone page (linked).html` | 12-03 b41615d4 | b41615d4 | reference |
| `world-book/snd/snd-wb5_card9_how_they_sound.mp3` | 12-03 e9993ff1 | e9993ff1 | reference |
| `explore/GM - Belt levels names v01.md` | 12-04 4fe7152c | 2939a2e4 | DECIDED |
| `explore/GM - Cooling terraces spec v01.md` | 12-04 c25d8e6f | c25d8e6f | SIGNED |
| `explore/GM - Cooling terraces spec v02.md` | 12-04 afd3d980 | 0ca3077b | SIGNED |
| `explore/GM - Cooling terraces spec v03.md` | 12-04 bd58fc4f | 40f58d35 | SIGNED |
| `explore/GM - Engine ruin v04 spec.md` | 12-04 28582950 | d6af0d6b | DECIDED |
| `explore/GM - Engine ruin v05 spec.md` | 12-04 2939a2e4 | 2bb64f59 | REJECTED |
| `explore/GM - Engine v03 vision spec.md` | 12-04 c11d3f3e | d47aac83 | DECIDED |
| `explore/GM - Engine v03b open bore spec.md` | 12-04 7554c6dc | 28582950 | DECIDED |
| `explore/GM - Heart view fade look v01.md` | 12-04 2ed8ca90 | 2939a2e4 | REJECTED |
| `explore/GM - Inserter options v01.md` | 12-04 234ee952 | c84f2595 | DECIDED |
| `explore/GM - M1 engine truth check v01.md` | 12-04 5eb620b4 | b9ff266c | SUPERSEDED |
| `explore/GM - M1 engine truth check v02.md` | 12-04 b9ff266c | 545538fb | DRAFT |
| `explore/GM - M1 on-screen names v01.md` | 12-04 f71bc7b2 | ddc7fcdf | DECIDED |
| `explore/GM - Rebuild camera co-op v01.md` | 12-04 d7fe0122 | 6259cb63 | DECIDED |
| `explore/GM - World-scale rules check v01.md` | 12-04 eb3e4279 | eb3e4279 | DECIDED |
| `world-book/Look brief - Ancient vs Master v03.md` | 12-04 6cb67a19 | c84f2595 | SIGNED |
| `world-book/Lore note - how the Ancients worked the engine v01.md` | 12-04 8751d774 | c84f2595 | PROPOSED |
| `world-book/Lore note - the Ancient stairs v01.md` | 12-04 2bba656f | 2bba656f | PROPOSED |
| `world-book/Rebuild sequence v01.md` | 12-04 76b41092 | 76b41092 | DECIDED |
| `world-book/Rebuild sequence v02.md` | 12-04 3ad6c127 | fea655b2 | DECIDED |
| `world-book/Rebuild sequence v03.md` | 12-04 c7291e54 | 6259cb63 | DECIDED |
| `world-book/Story arc - reading the carvings v02.md` | 12-04 6cb67a19 | 6cb67a19 | PROPOSED |
| `world-book/Turntable v01.md` | 12-04 c84f2595 | a4a75da9 | DECIDED |


**World rules check:** n/a for a handoff; the docs it lists carry their own checks (brief 10/11 rows 1–13, A2, B7, C11).
