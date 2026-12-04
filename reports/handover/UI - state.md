# UI Designer: state (office PC)

Updated 2026-12-02. Worktree `wt-ui`, branch `office-ui`. Files stay uncommitted here; the Office Lead commits and pushes them as `office/ui`.
Report to the Office Lead only, in under 10 lines. History: `reports/session-log/UI Designer - handover.md`. Handover: `reports/handover/UI - handover to office.md`.

## Same-page check
Passed (Office Lead, 2026-12-02). One correction: **taking the Rack and the Combo arm out of the M1 hotbar is NOT locked.** It goes on the card as a question, not as a default.

## Open tasks
| # | Task | Status | Files | Done when |
|---|---|---|---|---|
| 1 | Card **ui-hotbar-icons-m1**: slot finish A (flat steel, my pick) vs B (bolted brass rim), side by side. Plus a separate question on the Rack and the Combo arm (keep them or take them out for M1) | **Done 2026-12-02**: picture re-rendered (Q1 A vs B, Q2 keep/out, no default); section 4 of the icon set md rewritten as the card doc; spec 9F marked "not locked yet". `mock.py` output path fixed (it pointed at the old "Dopamine Factory" folder; now repo-relative). Committed (office/ui e64f2e9). **Decided: A flat steel + Rack/Combo arm OUT (11 kinds).** Spec 9F locked; 11 icons exported as 64 px transparent PNGs to `tools/ui-mockups/export/hotbar-m1-64px/` (`export_icons.py`), uncommitted, to the Coder via the Office Lead | `tools/ui-mockups/icons2.py` → `reports/board/img/UI Designer - Hotbar icons M1 card.png`; section 4 of `reports/UI Designer - Hotbar icon set v1.md` | The card doc and picture go to the Office Lead, then the director answers |
| 2 | HUD v1 build check (spec sections 1-9) | Waiting on the Coder's build (home) | `reports/UI Designer - HUD v1 build spec (for the Coder).md` | Screenshot checked: RevGauge in the Lab look, hotbar hidden only during the rev lock, bars = shelf count with no cap, short shelf prompt |
| 3 | Fonts | **Downloaded 2026-12-02** after the director's OK (via the Office Lead) and the user's yes in this chat. Uncommitted; the Coder imports them later through the Office Lead. Mockups can switch from Bahnschrift later | `fonts/` + `fonts/Fonts - licence log.md` | Office Lead commits; Coder imports |
| 4 | Art building state icons v02 | Waiting on Art (one nit: NoInput colour #343A44 is too dark) | section 3 of the icon set md | v02 checked |
| 5 | World Book: cross-check every chapter for on-screen words and voice; later own the UI chapter | **Book approved 2026-12-02.** Rule 9 is lifted for the book: notes may go straight to the GM (local_5fa89177-4b61-4cae-a703-a59670819970), copying the Office Lead. **Ch 01 + 05a Glowplug checked** (2026-12-02): `reports/world-book/05a - Glowplug - UI.md` (no raid banner; hint wording; spike flare PROPOSED; wave/lull never on screen). **The GM applied all 4 notes**, and also fixed the Lexicon Blow-by row. Hint wording, stuck hint and spike flare are PROPOSED, waiting for a card. **Director order (2026-12-02): the World Book is the only job; other HUD work waits.** **Ch 09 written** (uncommitted): `reports/world-book/09 - On-screen voice.md` + 2 pictures in `reports/world-book/img/` (`tools/ui-mockups/wb9.py`). Pick H2 (Master's stencils); open: glyph objective mark yes/no. **Ch 02-05 checked** (2026-12-02): `reports/world-book/02-05 - UI cross-check.md`, notes sent to the GM (copy to the Office Lead). New GAPs: two danger reds (#FF3B2E world vs #E8553C HUD), meltdown/cracked L0 words, "can't build" ghost = cold blue (next HUD pass). Ch 09 pushed (office/ui f2f8e4e); the H1/H2/H3 card is with the director. **Ch 06 Names checked**: `reports/world-book/06 - Names - UI.md` (Noise = ring only; Driver = team word; Governor = crown; "the Blow-by" as the codex heading instead of "raid"). Flagged to the Office Lead: the Coder's old "RAID HELD … BOUNTY" end line breaks locked rules. The raid end is already "Quiet again" in the build; **the breach win (Fight.cs WinBreach, "X SIDE OPEN! BOUNTY … x3 at 1 in 10") is still loud**: **closed: home says it isn't locked, so it becomes "East side open." (queued for Coder 1); noted in ch 9 §9.** Pushed office/ui d75bc2c. Budget open until 02:00 UTC 3 Dec. **The GM applied all ch 2-6 notes** (2026-12-02); the ch 6 on-screen column gets merged next pass; my GAPs are in ch 11 §4/§6 ("Wake the next stage" confirmed, "raid" stays a design word). The batch 3 tech list comes to me before naming (give label length limits). **Ch 11 UI rows answered** (2026-12-02): `reports/world-book/11 - Open questions - UI.md`. U1+U2 become one card, "World Book HUD items" (ghost, hints, spike flare incl. the Knocker charge); U3 is on the H card; U4 waits for C1. Nest twin line: proposed "Nest cleared." "Nest cleared." went to home for Coder 1 with the breach line (pushed office/ui 2ec7d78). **Card of-ui-wb-hud-items made** (2026-12-02): `reports/board/ui-office.json` + `reports/board/img/UI Designer - WB HUD items card.png` (`tools/ui-mockups/wbcard.py`). Pick "all": cold blue ghost, hint 1 (hint 2 after a playtest), white-heat flare. On a yes, write the lines into the HUD v1 spec. On the board (office/ui 38a5d7a). Knocker charge tell locked at home (C4: 0.6 s, three knocks, fires an event for the flare); card text and picture updated to say so. **Director (2026-12-02): of-ui-wb-hud-items = "wait"**: only the ghost, dim grey + hatch (HUD v1 spec §10A written); the flare is dropped (study: `reports/UI Designer - How Helldivers warns you of an attack.md`); hints wait for the first playtest. **of-ui-hud-hand = H2, revise for a realistic texture**: H2 v2 made (v2a worn = pick, v2b heavy, v1 flat) in `ui-office.json` + `reports/board/img/UI Designer - H2 v2 worn steel.png`. Words decided: face = the building, side = a direction, arm = lore only, gates = the Gasket openings (spec §10B, ch 9). "Too cold to build" in bone is in spec §10A as PROPOSED (Office Lead OK). Big Shoulders Stencil: **downloaded 2026-12-03** (director's yes via the Office Lead + the user's yes in chat) to `fonts/BigShouldersStencil/` with OFL.txt; logged in the licence log; uncommitted. Pushed office/ui 215d93c; the H2 v2 card is on the board. **2026-12-03:** heat carry-over UI answer `reports/explore/UI - Heat carry-over.md` (+ point 8 strip, aligned with Systems/GM/Art). **of-ui-hud-hand revise 2** (director: worn, but PS2 pixel style): study `reports/UI Designer - PS2-era HUD study.md`, card picture + 2 frames `reports/board/img/UI Designer - H2 PS2 *.png` (`tools/ui-mockups/wbps2.py`); pick P2 960x540 grid; bitmap font bake PROPOSED. Director: screen stays sharp, only textures PS2, so P1 is out and P2 fits (texel note in study §3, pushed fee5db4). **PS2 screens sprint (2026-12-03):** card `of-ui-ps2-screens` (log Knocker entry, world map, off-screen markers M1/M2/M3 with pick M2 size ladder, build menu) in `ui-office.json`; pictures `reports/board/img/UI Designer - PS2 screens*.png`; note `reports/explore/UI - PS2 screens.md`; script `tools/ui-mockups/wbscreens.py` (reuses wbps2). Uncommitted. Waiting: director picks on hud-hand rev 2, ps2-screens, font pixel cut. Next: the batch 3 list (length limits) | `reports/world-book/` | Each chapter checked; UI chapter written |
| - | Parked | Q-held mini rev dial in fights; alert row; minimap (wait for the big map) | HUD research md | The Lead or the director asks |

## Codex UI directions (done 2026-12-03, waiting on the director)
- Card `of-ui-codex-directions` (D1 Cast plate recommended); notes in `reports/explore/UI - Codex UI directions.md`; prompts in `reports/UI Designer - source log.md`.
- Tools: `tools/ui-mockups/codex_ui_jobs_v01.py` (the prompt goes on stdin; `-i` takes many files) and `codex_ui_pass_v01.py`.
- Codex CLI: `C:/Program Files/WindowsApps/OpenAI.Codex_26.1123.12889.0_x64__2p2nqsd0c76g0/app/resources/codex.exe` (not on PATH).
- After a pick: set the real text, then run one Codex job for the map and markers, then update the HUD card.

- 2026-12-03: the director lifted the black-and-yellow stripe ban (relayed by the Lead). The Frostpunk-look rule still holds. The office rule file `Office - rule - no hazard stripes.md` and the office memory still say banned; the Lead is updating them.

## Hour-3 HUD check (2026-12-03, uncommitted, PROPOSED)
- `reports/board/img/UI Designer - Hour 3 side 3 opens v01.png` (`tools/ui-mockups/hour3_side3_v01.py`), from Systems' third-hour sheet R1/R2.
- Hint line "A second pry bar. The north seal will give." ("north" = sample). A map + world seal marks (pick; compass stays Blow-by only) vs B one compass pulse.
- Open: show the line when the bar can be used (~195), not when earned; else prompt "The seal won't give yet."
- Also: D1 filler hint mock pushed d52d813 (board v25). Batch 3 length check done (all fit; Deeper tray, Charge sockets I/II too). The Rack is out of M1 (hotbar decision 12-02), so it isn't named.

## Director answers 2026-12-02 (relayed 12-03)
- **HUD accent DECIDED (b) #F2B226.** `wbps2.PAL["brass"]` is now #F2B226 (key name kept), `brass_d` #A97D1B, new `bronze` #6E5236 for the tick ring and the map's engine square. Re-runs (v02): H2 PS2 P1/P2/resolution card, PS2 screens (4 + card), D1 fillers hint, Hour 3, Tier 3 column; ch6 card 8 v04. Spec §1 palette + §10C; Coder: `HudV1.cs:11 CBrass`. Flag: the fleeing Siphon marker uses CBrass (proposed white-heat).
- **Hour-3 seal DECIDED (a)** (spec §10D).
- **Tier 3 names DECIDED** (GM's list).
- **Rite icons REVISE:** square layout + carved-boss colours. **Codex directions REVISE:** cast plate clean/grime + field tags details/palette/brass-like edging, no hanging tag.
- Not re-run (historic, pre-PS2 or comparison cards): hud_accent_v01, wb9, blowby/fight/research HTML mocks.

## Codex mix v02 (2026-12-03, item 3 of the 12-02 answers)
- Card of-ui-codex-mix (rec M2 Copper caps; M1 brass caps drew small and near the #F2B226 bar yellow). 7 Codex images (1 test with red creatures, kept out in `_codex/try1_v02/`).
- Scripts: `tools/ui-mockups/codex_ui_jobs_v02.py` (3 images attached: layout + D1 v01 + D2 v01), `codex_ui_pass_v02.py`. Prompts in the source log.
- Siphon fleeing marker → white-heat #FFD98A: Lead OK, spec §10C says PROPOSED until the director sees it.
- **Answered 2026-12-03 20:52 UTC: "other", director: "I like D1 cast plate more now.. Final".** D1 Cast plate is the final UI art direction. M1/M2 and D2 are out; the v02 mix files are history only.
- Next: set real text in our fonts on D1, then the map + markers job (≤10 images), after the D1 brass clean-up below is ruled.


## Clean stop (2026-12-03, after 204878f)
- Everything is committed. Nothing left that doesn't wait on the director or another dept.
- Waiting on the director: hud-hand rev 2, ps2-screens, font pixel cut (codex-mix since answered: D1 final). Next: set real text in our fonts, then the map + markers Codex job (≤10 images).
- Waiting on others: the Coder's HUD v1 build (check sections 1-9), Art's NoInput colour fix (icon v03, queued; Art tells me when it's done). The Rack is out of M1 on purpose (hotbar decision 12-02); it gets a name only when its feature returns.

## Rite icons DECIDED (2026-12-03): S1 riveted square
- Final masters in `reports/board/img/rite-icons-final/` (`tools/ui-mockups/rite_icons_final.py`); the spec is in `reports/explore/UI - Rite icons.md` §Final. GM was told to swap the ch3 card 8 and ch7/ch10 page builds from page v02 to page v03.

## Art state icons: NoInput v03 checked (2026-12-03)
- `wt-art/reports/art/ui/state_icons/ICO_State_NoInput_v03.png`: 64 px, hard alpha, 7 colours; the hopper reads at 32 px. Nit closed.
- Frames: the Lead ruled #F2B226 (Master-built things; #D8A24A is the Ancients' only, ch9 Locked + 12-03 accent). v04 had stray #E8553C edge pixels (27 NoPower, 1 NoInput); **v05 passes** (2026-12-03): 7 colours each, #F2B226 frames, no red, hard alpha, 64 px. Use NoPower/NoInput v05 + the other three v01.

## D1 Cast plate is final: brass clean-up (2026-12-03, DECIDED)
- **Director said yes to the D1 clean-up card (12-03): all of the below is DECIDED** (dark bronze #5A4230/#6E5236 with wear #8E7352, labels bone dim, red corner out, no brass rub on the HUD). Written into HUD spec §13. Next: set real text in our fonts on D1, then the map + markers job.
- D1 is the panel surface and H2 stays the lettering voice (ch9, the Master's stencils). These are separate layers; the Lead agrees.
- D1 paints brass in places where the look rule keeps brass for the Ancients. What each part becomes:
  - **Rivets** (HUD plates, gauge ring, Log frame): **R1 steel, DECIDED (director, D1 rivets card, 2026-12-03).** Head #8E9199, lit #B4B7BE, shade #4C4F57, with a 1 px ink #15171A ring; 5 × 5 grid px. This replaces my R2 dark bronze pick. The rest of the cast-plate look is unchanged.
  - **Rite icons:** their 2 × 2 corner rivets are dark bronze #5A4230 (S1, DECIDED earlier). Steel applies there too (Lead, 12-03). Masters v02 with steel rivets: `reports/board/img/rite-icons-final-v02/` (`rite_icons_final_v02.py`). v01 is kept; use v02.
  - **Edge inlays** (the short strips on the Log frame's top and bottom bars) and **Build corner caps:** dark bronze #6E5236 with wear #8E7352 (was #86673F).
  - **Build panel inner border line and divider:** dark bronze #6E5236. In yellow they would blur what yellow means.
  - **Field labels** (WANTS/TELL, COST/SIZE/HEAT): bone dim #B0A896, DECIDED. Yellow there also blurs what yellow means.
  - **Keep #F2B226** (the Master's HUD accent, not brass): bars, the gauge arc, the selected tab/slot/list frame, the objective pip.
  - **Also out:** the red corner D1 painted on the Log's top-right. Red is for danger only.
- Picture: `reports/board/img/UI Designer - D1 rivet colour check v01.png` (`tools/ui-mockups/rivet_check_v01.py`). The rivet card is answered (R1). Inlays, corner caps, border and labels above are DECIDED (D1 clean-up card, 12-03).
- Wear on dark bronze: **#8E7352** (Art; the Lead agreed 12-03), replacing #86673F. No brass rub on the HUD; the gauge cap stays as it is; the v02 edging is moot.
- Before/after for the director's card: `reports/board/img/UI Designer - D1 clean-up v01.png` (`tools/ui-mockups/d1_cleanup_v01.py`, a pixel recolour of the D1 images inside hand-set boxes, true 1080p).
- Names batch 3 v03: all 7 fit (see the name-limits doc).

## Plainwork UI test v01/v02 (2026-12-03): DROPPED, archive only
- **Director: Plainwork is dropped. The UI direction is D1 Cast plate, as locked:** R1 steel rivets, #F2B226 as the HUD accent, rite icons S1 (v02 steel-rivet masters), plus the D1 clean-up (DECIDED). Nothing from Plainwork is used; the v01/v02 sheets and scripts stay as an archive.
- History below, for reference only:
- Director GO (via Lead): Plainwork = worn ~100-year-old Rams/Braun/TE language for what the Master builds. Sheet: `reports/board/img/UI Designer - Plainwork test sheet v01.png` (HUD, build menu, D1 as nameplates, Ancient "Old Plainwork" glyph panel, locked-items strip). 4 Codex calls, logged in the source log.
- Open notes: HUD shows one key row (not a multi-row grid); the build menu's hazard stripe is a second, dull yellow (stripes allowed); the red creatures are the layout scene's, not UI. Waiting on the director's read.
- **v02 (closer to Rams, accent only):** `reports/board/img/UI Designer - Plainwork test sheet v02.png`. Light warm-grey modules, grilles, scale lines, LED dots; the only UI colour is #F2B226; the heat dial has a yellow overheat band, no red. The hooded Master is shown from behind. 4 Codex calls, logged. Flags: the FUEL/ORE bar fills are yellow too (spec: bars are #F2B226); the scene's tower lamps and red creatures are world, not UI; the locked "Stop in time" rite icon keeps its red. Waiting on the director's read.

## M1 re-point (2026-12-04, director YES via the Lead): NOW list
Source: road map `git show da6417f:"reports/Lead - Road map (full).md"` §2–3. Design third person first and co-op ready (2–4 players). D1 look as locked, PIL hand-drawn, no Codex. Each mock-up goes to the Lead as a board card draft (one true-1080p picture + the question, 2–4 options + a pick).
1. **Next:** third-person HUD v1 layout around the Master from behind: gauge, trays, objective, hint slot, prompt band, plus a co-op ally strip (player tags, carry pips). 3 options. ~1 h.
2. Build-mode (iso) HUD: the 11 hotbar kinds as flat steel slots (locked), place/rotate prompts, the "Too cold to build" grey hatched ghost with its bone label (spec §10A). 2 slot-bar options. ~1 h.
3. Big rev gauge (rev lock): size, position, what hides while it's up, room for a second player's gauge. 2–3 options. ~45 min.
Parked: outposts, world map, trains, co-op lobby, late menus, Plainwork. The HUD juice pass comes in M1 polish.
