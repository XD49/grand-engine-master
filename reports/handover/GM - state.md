# Grand Mechanist (GM): state (office PC)
Kept current after every work stretch, so the GM can move back home at any time (home weekly resets 2026-12-04 15:00 UTC).
Worktree: `D:/Game Dev/Grand Engine Master/wt-gm`, branch `office-gm` (from `origin/night/engine-draft1-unity`). Files stay uncommitted; the Office Lead commits them as `office/gm`. Report to the Office Lead only.

## Status (2026-12-02)
- Same-page check passed (Office Lead, 2026-12-02).
- Edge name: **the Cold Smoke** is locked (gm-edge-name, 2026-12-01). The home handover line saying "still open" was stale; **no edge-name card is needed**. The Office Lead is asking the Home Lead to fix that line and to close #33.
- **Lexicon catch-up: done (2026-12-02),** with the Office Lead's go.
  - Lexicon v0: new "Locked names catch-up" section, every row citing its Locked row; §2 and §5 marked SUPERSEDED.
  - Lore whole picture v0: catch-up banner; Noise and Knocker marked locked; Glowplug, Blow-by, Gasket and warm ring added; Backdraught, Governors, Vigil, Awakening and Sleeper tagged DRAFT.
  - Lore Bible outline: STALE banner with an old-name → locked-name map, plus one inline fix (Siphons come from the Cold Smoke).
  - Nothing deleted, no new names.
- Lexicon catch-up committed by the Office Lead (office/gm e415d35).
- **Names batch 2 card doc: done (2026-12-02), uncommitted.**
  - File: `reports/Mechanist - Names batch 2 (Ancient part names).md`.
  - Covers the six DRAFT names. GM picks: Offering Table · Intake Basins · Casting Wheel only · plates B (Watch-lamps, Verse, Throw + plain words) · the Pulpit · the Sleeper.
  - Two pictures are missing (the brass Offering Table; a labelled overview).
  - Lexicon Sleeper row corrected: "Sleeper" first named silhouette L3.
- Batch 2 overview picture made: `board/img/Mechanist - Names batch 2 overview.png` (PIL text overlay on grey box v07; script in the scratchpad `names2_overview.py`). The brass Offering Table picture stays missing.
- Next for batch 2: wait for the director's answer on the card, then lock the picks in the Lexicon.
- **World Book approved with changes** (plan: `reports/world-book/00 - Plan (approved with changes).md` on origin/office/lead).
  - Chapters 1-6 are joint GM + Art + Sound, with GM leading; UI and Systems cross-check.
  - Rule 9 is lifted for book notes: Sound, UI and Systems directly, always copying the Office Lead. **Notes to Art go through the Office Lead** (2026-12-02); never message Art directly.
  - Other departments write `<nn> - <title> - <Dept>.md` in their own worktrees; the Office Lead merges, the GM assembles.
- **Samples done (2026-12-02, uncommitted):**
  - `reports/world-book/01 - The world in one page.md`
  - `reports/world-book/05a - Glowplug (sample entry).md`
  - Art sections say "pending". Cross-check notes sent to Sound, UI and Systems.
- **Cross-check applied (2026-12-02):**
  - All of Systems' fixes are in: frost grows per rebuild, circling at 5.5 m, 2 pouncers 0.35 s apart, flank dash 14 m/s, kill charge 0.03 (built, so 05a GAP 2 is closed), first raid 10+3 ×0.75, death streak visual only.
  - Sound's parts (`01 ... - Sound.md`, `05a ... - Sound.md` in wt-sound) are cited in §5 and §6.
  - New ch1 GAPS: cylinder count (4×4 lore vs the "6 in a row" sound), frost-return time, raid world tell (combined proposal, no birds).
  - Sound was told to fit 05a to the live knobs; Systems was thanked and asked to set the frost-return time.
- **UI cross-check applied (2026-12-02)** (`05a - Glowplug - UI.md` in wt-ui):
  - No raid banner (HUD v1 §6 beats); the count line is codex-only, so 05a GAP 4 is closed.
  - The hint is reworded to UI's sentence-case version (PROPOSED).
  - The marker is the locked red spike; a white-heat tell flare is PROPOSED and needs a card.
  - In ch1 §6, "wave"/"lull" are never on screen; a raid ends with "Quiet again".
- Frost return (ch1 GAP 6) closed by Systems: no frost return after a stall; a meltdown blackout gives a look-only creep (25 s in, 2 m/s back). World environment v0 is marked SUPERSEDED on that line.
- Pushed: office/gm 6c1b2af; UI notes office/ui ace6d5a. The samples go to the director once Art's layer lands; the names card is posted at home.
- Office Lead committed office/gm 20255ef (batch 2 card, overview, Lexicon, state, samples). The later edits above are uncommitted.
- Art Director is started: it will draw the Offering Table (DRAFT) and add Art parts beside the samples.
- Sound's 05a part now matches the live knobs (05a GAP 6 closed).
- **Art layers are in (wt-art):** `01 ... - Art.md`, `05a ... - Art.md`, `Art - Offering Table v02.png` (DRAFT; v01 is history; the bronze is fixed to the Inspection Port model). They are cited in ch1 §4 and 05a §5, and the batch 2 doc points to the picture.
- GM answers to Art:
  - ember eyes #B8452E: yes;
  - con-rod forelegs: yes;
  - Offering Table pillars in one row: yes (they read as an inline-4 cylinder bank);
  - the bronze must match the Inspection Port model (#A57A3E).
- **Bar mouth gap (Art, 2026-12-02):** the lock says "a mouth", Art outline v13 has 2 holes at ±3, and the GM gutter has 3 spouts. Art proposes one mouth at x 0 (sill about 1.5) feeding the 3 spouts. GM said yes on lore (one gift, under the Master); the plain word "mouth" gets no lore name.
  - The messages crossed twice. The **FINAL** is the one in the Systems doc "Bar shoot-out landing options" (top update; I checked the file):
    - **3 openings at −3 / 0 / +3, as built in v08.** The centre one is the Casting Wheel notch.
    - It needs no change to the grey box or the code.
    - Art keeps the ±3 holes and adds the centre. A gutter look behind them is optional (Art + GM).
  - The lore line stays: one wheel gives, through three openings into one gutter; the plain word is "mouth".
  - GAP: the Locked row says "a mouth" while three are built. That's a wording fix for the Home Lead.
- **Director's order (2026-12-02 ~16:00Z): the World Book is everyone's main job; do nothing else. Don't wait for the sample check.**
- **Chapters 2-6 drafted (2026-12-02, uncommitted)**, all in `reports/world-book/`, each with Locked → body → Art/Sound briefs → asks → PROPOSED → GAPS:
  - `02 - History and the Ancients.md`: five ages named after the four strokes plus the Stall (P2-1), story carriers (P2-2), no figures (P2-3).
  - `03 - The Grand Engine.md`: every face part with its game job, lore and look; steps = strokes; ruin → whole; the rite in play. Gaps: two "Governors", Design v1's stale layout, side stages vs heat stages, the mend.
  - `04 - Places.md`: the court and the Gasket, ore rings, regions, points of interest, the Cold Smoke and the barrier, heat in the land. Gaps: two meanings of Warm Crater, night frost, region names not locked.
  - `05 - Creatures and raiders.md`: family rules, Siphon, Knocker, the nest, the Blow-by, later ideas. Gap: the silhouettes clash (proposal: tall hunch / flat arrow / block).
  - `06 - Names.md`: locked rules and the master list, card names, DRAFT names, names to make. Gaps: "the Ancients" not locked, Noise on screen, Driver.
- Art and Sound parts are pending for ch2-5. Briefs are in each file, and notes to Art go through the Office Lead. UI and Systems cross-checks have been requested.
- Pushed by the Office Lead: ch3 office/gm f60819d, ch6 a04f21b. The Locked sys-bar-landing row now says "3 openings" (ch3 GAP 3 closed).
- **Systems cross-check of ch2 + ch3 applied (2026-12-02):**
  - ch1: the frost pulls back each time a **stage** ends (the stage quota shipped), not "each rebuild".
  - ch2: "cooling" is lore only; no Burnout craters in M1.
  - ch3: the ship queues the batch, the beam fires at about 1.6 s, then bars come one per forge tick; Siphons steal from the shelf; **two clocks** (heat = shipping stages, faces = breach raids, not 1:1; ch10 GAP 8); cracked to 0% ends the run in code vs Locked "all stop" (code gap, ch10 GAP 9); feeding parts mends integrity at each ship (built).
- **Ch10 (Systems, `wt-systems/reports/world-book/10 - World rules in play.md`) lore-checked:** all names right; 7 notes sent (Noise is a ring on screen; Warm Crater lore; GAP 4 can close; Knocker target order and timing; a lore line for the 40 s lift).
- Sound has parts for 02-06 + ch08 in `wt-sound/reports/world-book/`, written before my chapters. I asked Sound to align them, and its "sound signature" column goes into ch6 once merged.
- Waiting on: UI cross-check of ch2-6; Systems' cross-check of ch4-6; Art parts for ch2-5.
- **NEXT JOB: ch11 "Open questions and contradictions"** (Office Lead's order).
  - Gather every GAP from ch1-6 (mine), ch7-10 (Art, Sound, UI, Systems) and the Art/Sound/UI part files into one list, **grouped by who decides**: director / Systems / Art / UI / Sound / Home Lead (wording fixes) / GM.
  - Mark the closed ones. Ch0 is the Office Lead's.
  - Then: fold in the remaining notes, merge Sound's signature column into ch6, and gather the PROPOSED items into cards (at most 5 "answer first").
- **DONE 2026-12-02: ch11 written** (`world-book/11 - Open questions.md`): every GAP grouped by Director / Systems / Art / UI / Home Coder / GM, plus the Closed list and the top 5 to answer first. UI's ch2-6 notes and Systems' ch4-6 notes are applied to ch2-6. Ch3 GAP 4 is fixed: an open face DOES light its quarter, so faces follow the pry-bar clock.
- **Next:** merge UI's on-screen column into ch6 §2 (wt-ui `06 - Names - UI.md`); do the G-items in ch11 §6 (stale notes in my own files, the nest-name card); send UI the batch 3 list early; add ch7 (Art) gaps to ch11 once it is written.
- Pushed: ch11 + ch2-6 fixes at office/gm cdf776e. C2 sent home as urgent (the Nest.cs twin added; Systems' pick is a flat reward). Sound uses the two beams.
- **Final one-word pass done (2026-12-02, uncommitted):**
  - "warm ring" → "warm ground" (ring = map rings only);
  - hopper → tray in ch3;
  - the guardians lose "Governor" in ch5;
  - ch6 has a pass table + P6-3 (face/arm/side) + P6-4 (Gasket gates) + GAPs 8, 9; ch11 G9.
- Card **of-gm-names-3** (P6-3 face/arm/side + P6-4 Gasket gates; rec "both") is on the office board (order 2) and pushed. On the pick: update ch6 GAPs 8-9 + ch11 G9, and tell UI.
- **DECIDED 2026-12-02: of-gm-names-3 "both"** (face = the building, arm = lore only, side = a direction; Gasket gates; port = only the Inspection Port). Applied to ch3, ch4, ch6 and the Lexicon (the Locked-row quotes keep their wording with a note). Ch6 GAPs 8-9 and ch11 G9 are closed. Home is adding it to Locked.
- **of-wb-samples = REVISE** (the director wants research on how world/art bibles are presented). DONE: `world-book/Research - How world and art bibles are presented.md`. Proposal A: picture-led phone pages per chapter on top of the text bible; ch1 + ch5 as the new samples. Pushed af63987; on the board as **of-wb-samples v2** (A/B/C, A recommended). If A: GM + Art build ch1 + ch5 as the picture-led samples (GM captions/cards, Art images).
- Size study: the Seizer is settled with Systems (05b, ch11 D17). Art's ch7/7b gaps are in ch11 (D15, D16, A16-A19).
- **Waiting:** Art's ch7 (add its gaps to ch11); merge UI's on-screen column + Sound's signature column into ch6 §2.
- (Old) **Paused here (2026-12-02):** the chat got long, so per the rule I updated this file, told the Office Lead and stopped. Start ch11 from this list.

## Open tasks
| Task | Status | Files | Done looks like |
|---|---|---|---|
| **Lexicon catch-up** | **Done** 2026-12-02 (uncommitted) | `Mechanist - Lexicon v0.md`, `Mechanist - Lore whole picture v0.md`, `Mechanist - Lore Bible outline.md` | Every name locked in `Studio - Locked.md` has a Lexicon row (on-screen word, lore line, where it shows); stale lines are marked |
| **Names batch 2** (#7) | Card doc done, waiting on the director | `Mechanist - Names batch 2 (Ancient part names).md` | Director picks; then Lexicon rows move from DRAFT to locked |
| **Names batch 3** (later) | Not started | Rename list batch 1, HUD v1 spec | Most-used on-screen names still unnamed (e.g. the 67-tech rename) |
| **#31 lore per part + Governor crown** | After the engine shape step | `engine-brief/GM - Engine details lore list.md` | A lore-per-part list ready for Art's shape pass |
| **Cracked-engine mend** | Ideas only; J4 (hot plug) fits the locked Glowplug | `Mechanist - Cracked engine mend lore v0.md` | A card agreed with Systems, when the Lead opens it |
| **#33 kill reward** | Decided (K1, visual only); the row can close | — | — |
| **World Book** chapters 1-6 (GM lead; Art + Sound joint) | **Main job (director).** Ch 1 + 05a cross-checked; ch 2-6 drafted, waiting on Art/Sound parts and the UI/Systems cross-checks | `reports/world-book/` | Each chapter: Locked section with cited rows, then PROPOSED, then the Art/Sound parts merged, then GAPS |
| Parked | #22 env v2, #29 Sleeper + R2, #27 land before/after | — | — |

## Lexicon gaps found (2026-12-02 reading)
- **No row, or a thin one:** Offering Table ("bar shelf" on screen), Inspection Port, the Lectern (lever box) and its plates, Casting Wheel (lore name: the Offering Wheel), Gasket, Blow-by, Glowplug (in the lore), Sleeper, REV view, rev gauge, heat line = build line = frost line.
- **Stale:**
  - Lore Bible outline: Prime Mover, the Redline, "the Fall", "Grand Ignition", the relic.
  - Lore whole picture §3: Knocker and Noise are listed as draft (both are locked).
  - Lexicon §2/§5: old style options and old decision lists (already decided).
- **Still draft (keep as draft; any new names go on a card):** the Backdraught, the Governors (the guardians and the crown), the Vigil, the Lips, the Stroke Pulpit (on screen it is "the lever").

## Decisions and facts not yet in a report
- Face frame for engine numbers:
  - a = along the face (+ east); o = out from the face line (23.5 m from the centre; minus = into the engine); h = height.
  - South face in Unity: (a, h, −(23.5 + o)).
- Guardian side numbers: south 1, east 3, north 4, west 2.
- The four-stroke glyph reads clockwise from the top left: intake → squeeze → power (bottom right) → breathe.
- ~~On screen, raid words are "wave" / "lull"~~ (corrected by UI, 2026-12-02): "wave" and "lull" are never on screen. A raid ends with "Quiet again". "Surge" is on screen only for the hand-mining burst, never for raids.

## 2026-12-02: size card B decided (director)
- ch5 ladder now DECIDED B: Siphon 1.3 < Master 1.8 < Glowplug ~3 m long < Knocker ~5 < Seizer 8-10 m. Knocker grey-box note says it grows to ~5 m.
- ch5 new §5b: the giant rung is decided direction (nest guard from the 2nd nest on; 1st nest keeps its herald Knocker). 05b stays as working notes.
- ch11: D14 closed; D17 closed for shape. Still open: the name "Seizer" (needs a names card) and the violet firebox `#A86CFF` (colours card with D15/D16).
- Uncommitted: world-book/05, 05b, 11, handover/GM - state.md.

- 2026-12-02: wrote board/of-gm-names-4.json (giant name card: Seizer rec / Big End / Hydrolock). Violet goes on Art's colour card.
- 2026-12-03: director exception added to ch5 family rules (+ pointer in 05a): hidden pitched-down animal breath layer OK inside raider metal sounds, felt not heard; no open roar.
- 2026-12-03: explore answer for the director brief "heat carry-over" -> reports/explore/GM - Heat carry-over.md (rec A: two heats, cold = sleep, overheat = meltdown, upgrades water jackets + Governor). Uncommitted.
- 2026-12-03: director picked A (samples). Plan written: world-book/Samples - plan for ch 1 + ch 5.md (cards, pictures, captions, Art missing list, PS2 look rule). Names-4 reopened with Art Seizer v01 picture (Office Lead).
- 2026-12-03: the Seizer name DECIDED (director, of-gm-names-4, 12-02 18:06Z). Marked in ch6 §2 (new row), ch5 §5b, 05b, ch11 D17, samples plan. Locked row pending at home. Violet still on the Art colour card.
- 2026-12-03: PS2 card answered "sharp" (full-res screen; PS2 in textures/models; UI matches pixel textures). Recorded in ch11 Closed + samples plan. Ch7 is Art's file (not in wt-gm): Art should mark any low-res screen line there as not chosen.
- 2026-12-03: Concepts - 40 ideas v01 (.md + concepts-40-v01.json) for Art/Codex night sprint; 10 starred; all PROPOSED.
- 2026-12-03: name check of Systems heat upgrade tree -> reports/explore/GM - upgrade names check.md (rename Heat sink->Water jackets, Guards->Governor, Hot pay->Running hot, Hot hands->Stoker's pace; soft Better picks->Advanced timing).
- 2026-12-03: added to the upgrade names note: codex screen name (rec The Service Book) and build categories (GUARD -> DEFEND).
- 2026-12-03: no-hazard-stripes order: motifs + replacement list -> reports/explore/GM - Engine motifs (no stripes).md (top 3: temper band = Master mark, redline arc = danger, bore row = Ancient/logo). Replacements not applied yet.
- 2026-12-03: Frostpunk check (list only) -> reports/explore/GM - Frostpunk check.md. Key: Locked "Frostpunk-like is OK" (ch1/ch4) contradicts the new rule (director). Stripe + Frostpunk rewrites both held until director picks.
- 2026-12-03: Frostpunk Locked line re-worded (director) in ch1, ch4, Studio - Locked, World environment v0. Look fixes wait for the motif card.
- 2026-12-03: motif lore lines added (top 3) to explore/GM - Engine motifs (no stripes).md. Next: WB phone-page plans ch2-4.
- 2026-12-03: WB phone-page plans ch2-4 -> world-book/Pages - plan for ch 2-4.md. Next: ch6-11 page plans (ch7-10 belong to other depts; GM does captions).
- 2026-12-03: WB page plans ch6 + ch11 -> world-book/Pages - plan for ch 6 + 11.md; ch11 D18 (stripe motifs) + D19 (boiling river) added. GM page plans now cover ch1-6 + ch11.
- 2026-12-03: drew the 6 flat diagrams (PIL, CPU only) into `reports/world-book/img/gm-*.png` (name wall, face/arm/side/gate, on-screen words, decision tiles, two clocks, reward line), plus the script `img/gm-diagrams.py`. Built the ch1 phone page `reports/world-book/WB ch1 - phone page.html` (one file, about 250 KB, images embedded; builder `img/gm-build-ch1-page.py`). Uncommitted; the Office Lead publishes it. Flag to Art (via the OL): `Art - WB ch1 three materials v01.png` shows a black-and-yellow hazard stripe on the "yours" tile, so it is not used on the page.
- 2026-12-03: Systems S1: wrote `reports/explore/GM - Tutorial step 7 reword.md` (step 7 ★ "Feed it again. Keep the needle out of the red."; cold line ★ "Keep it fed. A cold engine runs your machines at half speed."; gap: step 2 "basins" vs Locked "tray"). Uncommitted.
- 2026-12-03: linked versions: `WB ch1 - phone page (linked).html` (8 KB, images img/gm-ch1-*.jpg) and new `WB ch2 - phone page (linked).html` (8 KB, img/gm-ch2-*.jpg; builder img/gm-build-ch2-page.py). Ch2 sheet v02 already has the tally wall + service plate, so the plan's "missing" item 3 is covered; the unfinished works are still missing. Uncommitted.
- 2026-12-03: DIRECTOR (via OL): black-and-yellow stripes are ALLOWED again; the ban is lifted. Stripe lines in the world book (03 l.36, 04 l.40, 07 l.33/39) stay as they are; no rewording. The motifs carry on as extra engine marks (not replacements). The Frostpunk-look rule still holds. The held stripe-rewrite list in `explore/GM - Engine motifs (no stripes).md` is no longer needed.
- 2026-12-03: built `WB ch3 - phone page (linked).html` and `WB ch4 - phone page (linked).html` (8 KB each; img/gm-ch3-*.jpg, gm-ch4-*.jpg; builder img/gm-build-ch3-ch4-pages.py). Ch4 lead uses Art's new "L2 map heat as ground v01" (the plan's missing item 6 is covered). Still missing: ch3 step marks, six rite icons, the Governor; ch4 points of interest. Uncommitted. Next: ch5 page, then ch6 + ch11.
- 2026-12-03: ch1 + ch2 committed (f41c341) and published by the OL (ch1 claude.ai/artifact/VDEttBaKLNPLVHdoM8wxQV, ch2 claude.ai/artifact/WzPrD6QLwodBJwR5vYRr7B). WAITING: check UI's final words for the D1 filler lines (Snatch, Cold Snap, Hauler; Systems card of-sys-d1-fillers) for engine words when UI sends them.
- 2026-12-03: built `WB ch5 - phone page (linked).html` (9 KB; img/gm-ch5-00-lead.jpg, 01-08 .jpg; builder img/gm-build-ch5-page.py, reuses the ch3/ch4 builder). Uses Art's new "WB ch5 size ladder B v01" (lead) and "four lights v01", plus the ch5 v02 nest day/night/cleared row, so the plan's missing items for ch5 are covered. Re-cropped the creature tiles in gm-name-wall.png (trimmed a sliver of the next panel). Uncommitted. Next: ch6 + ch11 pages.
- 2026-12-03: D1 fillers checked for UI (cc OL): OK, but Snatch "fog" -> "smoke" ("Siphons took bars. Their trail leads into the smoke."). Cold Snap "The cold bites. Keep it fed." and Hauler "A spill, out in the frost. Gears and copper." OK.
- 2026-12-03: ch3 + ch4 committed (799b7ca) and published (ch3 claude.ai/artifact/2fnmjiEM7QNjTVueVTUwHJ, ch4 claude.ai/artifact/7uUK4Vhubhb1nPhA72qjpD). Ch1 card 4 now uses Art concept 17 (Master heat states) as img/gm-ch1-04.jpg; ch1 linked page rebuilt. Waiting for Art v03 three-materials for the ch1 truth-3 swatch. NOTE: the img/gm-ch*.jpg files were not in the OL commits (still untracked).
- 2026-12-03: ch5 published (claude.ai/artifact/1HzHdBwou6y3f1o2Q8Gx4V); ch1 v2 republished; all images committed by OL. Built `WB ch6 - phone page (linked).html` and `WB ch11 - phone page (linked).html` (8 KB each; img/gm-ch6-*.jpg, gm-ch11-*.jpg; builder img/gm-build-ch6-ch11-pages.py). Ch11 card 7 uses Art concept 07 (boiling river). GAP for me: `11 - Open questions.md` D18 row still says "no-stripe motifs"; it needs updating to "stripes allowed; motifs as extra marks" (waiting for the OL's OK). Ch4 points of interest could now use Art concepts 06 + 01.
- 12-03: ch3 card 8 now shows UI's rite icons (style B, page v01 from wt-ui, uncommitted there) as img/gm-ch3-08.jpg; ch3 linked page rebuilt (ch4 rebuilt unchanged). Lore check OK: engine parts only, red only on Stop in time, caption kept. GM agrees with B.
- 12-03 (OL yes to both): D18 row in `11 - Open questions.md` updated (stripes allowed again; motifs are extra marks). Ch4 card 8 = Art concepts 06 + 01 side by side (img/gm-ch4-08.jpg; builder got a `two_up` helper). `.chip-partly` styled (decided colours, dashed edge) in the shared builder CSS; ch3-6 and ch11 rebuilt. Ch1 card 7 = Art three materials v03 (gm-ch1-07.jpg).
- 12-03: built ch7 (Art), ch8 (Sound), ch9 (UI), ch10 (Systems) linked phone pages; builder img/gm-build-ch7-ch10-pages.py. Ch7 at 375 px: no side scroll, no broken images.
- GAPS found (flagged, not fixed): (1) Art ch7 says the value floor #383838 and Siphon amber are DECIDED 12-02, but Studio - Locked has no rows and ch11 D15/D16 still say open. (2) Art three materials v03 says the Ancients' metal is dark bronze, not brass; ch1 truth 3, ch7 §3, ch9 and the Lectern still say brass. (3) Sound ch8 word notes: "the Driver" (the player is the Master), "warm ring" (now "warm ground"), "Stall / going cold" (the engine goes cold; the Stall is the age).
- 12-03: ch6 cards 4 + 8 = UI's no-casino pair and codex page mock (wt-ui, uncommitted). Ch5 card 9 has Sound's 14 s clip as an <audio> play button (copied to world-book/snd/; source committed 57856a9 on office/sound). Lore notes to UI: card 4 footer "pays out" echoes "payout"; card 8 plate carries English words, but the Ancients' hand has no letters.
- 12-03: Systems tier 3 lore help: GM names PROPOSED A Clinker (crater fuel; A as "new ore" clashes with Locked sys-nest "fuel beyond coal"; GM pick), B Liner iron (burst cylinder walls), C Seizer bearings (salvage). Hot-cast steel OK as tier 2 lore (keep the steel window under the red).
- 12-03 (OL answers): D15/D16 DECIDED 12-02 → closed in ch11 (md + page); ch5 open row and ch7 cards 3/9 fixed. Metal order (12-03 look rule: stone and iron, dark bronze, brass only where hands wear it) applied in ch1 truth 3 (md + card 7), ch3 + ch6 Lectern rows, ch5 raiders line, ch7/ch9 page captions. Art's ch7 §3 and UI's ch9 text are theirs to reword. Ch8 waits for Sound's word fixes. Rebuilt ch1, ch5, ch6, ch7-10, ch11.
- Still says brass in GM files (not in the OL's list; flagged, not changed): tray "lit brass rim", shelf "brass top", flywheel "brass spokes", the Governor's "brass balls", the shelf sound "brass on brass", D4's "faint brass trace", A12 "brass gutter".
- 12-03: Sound fixed ch8 words (Master, warm ground, goes cold; checked by grep). Ch8 page rebuilt; its word-notes open row replaced with the ruin-stages question.
- 12-03: ch6 cards 4 + 8 swapped to UI v02 (footer "gives"; plate marks only, reading under it). Ch6 rebuilt.
- 12-03 (OL): flywheel spokes, Governor balls, D4 trace, A12 gutter → dark bronze (per the 12-03 look rule) in ch3, ch11, explore Heat carry-over. Tray rim + shelf top keep brass (hands). No page text touched, so no rebuild.
- 12-03: Art reworded ch7 §3 to the metal order; ch7 page rebuilt (open row now: the v02 sheet still shows old brass swatches).
- 12-03: UI reworded ch9 to dark bronze; ch9 page rebuilt (open row: rite icons re-colour). Gave UI Art's bronze hexes. Flagged: HUD spec §10C makes #D8A24A "the Master's accent" = Art's Ancient worn brass vs Art rule 3 (Master never uses their brass). GM leans: HUD is paint, not metal; one line in both files.
- 12-03: rite icons swapped to UI v02 (dark bronze) on ch3 card 8, ch9 card 6, ch10 card 7; ch9 open row = HUD accent (a)/(b). Rebuilt ch3, ch4 (unchanged), ch7-10. Asked UI for ch6 card 8 v03 with bronze icons.
- 12-03: Systems tech names (PROPOSED): Hot casting, Clinker firing, Steel plate, Refining IV, Heat cores, Bolted plating, Steam lines, Heavy charges, Engine tolerance IV; parts tempered steel + heat core; tier 3 row "Clinker and the north" (side 3 = north in play order). Director picked CLINKER + GROW.
- 12-03: ch6 card 8 swapped to UI v03 (bronze icons); ch6 rebuilt.
- 12-03: OL committed ch6 v03 (afbcf65) and republished ch3/6/7/9/10. Waiting on Art: ch7 sheet v03 + HUD accent (a)/(b).
- 12-03: ch7 swapped to Art's look sheet v03 (dark bronze swatches); stale 'old brass' note and Sheet open row removed; ch7 rebuilt (ch8-10 unchanged).
- 12-03: ch7 committed bcd89e0. HUD accent: Art picks (b) #F2B226, director card by UI; ch9 open row updated, ch9 rebuilt.
- 12-03: Systems tier 4 lore (PROPOSED): A Ring Belt (Frostpunk ring risk), B Line Shafts (GM pick, old Ancient shaft sockets), C Belt Run-under; row 'Shafts and the west'. GAP: west face has no lore/resource.
- 12-03: ch11 G6 stale notes added in GM files: Loop names v2 (Knocker numbers, Noise 72), Hunter v0 numbers, World environment warm crater (OPEN pointer to ch4 item 1). Lexicon §2/§5 already marked.
- 12-03: Grand Engine design v1 got a SUPERSEDED layout note. G6 left: Design - enemy concepts.md ('no nests'), not GM's, routed via OL.
- 12-03: UI batch 3 length limits (PROPOSED): building <=11, tech <=24, codex heading <=22 incl 'The', no abbreviations. Tier 4 C renamed Underrun (Systems told). All other proposed names fit.
- 12-03: G5 done: ch5 §3 Siphon Codex row (PROPOSED) + Game row names the bar shelf. G1 nest-name card ready: explore/GM - Nest name (G1).md + board/img/Mechanist - Nest name card v01.png (A Sump GM pick, B Ash pit, C Crankcase). ch11 rows updated.
- 12-03: ch1 truth 3 already had Art three materials v03 (rebuild = no change). West-face card drafted: explore/GM - West face (side 2).md + board/img/Mechanist - West face card v01.png (A The Drive End GM pick, B The Coolant Side, C The Exhaust Side). UI kept series numerals (rule 5).
- 12-03 (director via OL): HUD accent DECIDED (b) #F2B226; tier 3 names DECIDED (ch6 §2 block + ch6 page card + ch11 Closed). REVISE notes: rite icons square (ch3 c8, ch9, ch10), codex look (ch6 c8, ch9), Knocker multi-view (ch11 Closed note only). Rebuilt ch3, ch6, ch9, ch10, ch11. 'Hour-3 seal (a)' not found in WB: asked OL.
- 12-03: Art's WB pictures in: ch2 card 8 tally wall + service plate codex page, new ch2 card 9 unfinished works (concept 09); ch3 new card 1 cutaway (numbered), step marks + Governor fill the missing cards. ch4 already had POI + L2 map. Rebuilt ch2, ch3 (ch4 unchanged).
- 12-03: hour-3 north seal DECIDED (of-ui-hour3-seal A): new ch9 card (UI picture v02 crop A) + R2 open row; ch11 Closed (md + page). Art pictures on ch2/ch3 already in 7794567; ch4 had them. ch2 not yet republished.
- 12-03: tier 5 (B) names to Systems (PROPOSED): Cooled bearings, Spring pump, Coolant cask, Quench, Quenched steel. Sweep ch1-6: ch3 l.66 'stone or bronze', l.92/105 STALE notes + GAP (Inspection Port #A57A3E vs dark bronze #6E5236, Art to say). Seal/gate usage consistent. Next: G8 region names card.
- 12-03: G8 region names card ready: explore/GM - Region names (G8).md + board/img/Mechanist - Region names card v01.png (A plain places GM pick, B heat gauge, C crank's travel). ch11 G8 row updated. Quench fix agreed with Systems (steel bar + coolant).
- 12-03 (Art via OL): Inspection Port = dark bronze #6E5236/#5A4230/worn #86673F, #A57A3E retired. Fixed ch3 (l.23, 44, 47, 105), ch6 (port, Casting Wheel), ch2 service plates. No page captions affected. Flagged: Art's 'brass on the Lectern' vs ch3 'Lectern dark bronze, brass lever+quadrant'; Art - Inspection Port game model s0.md still #A57A3E (Art's file).
- 12-03: G3 confirmed ("Wake the next stage"; no smelt/score in the objective); ch11 G3 row + Lexicon "loads" STALE note (after the table). G2: call-down names card v01 (Piston Ring, Full Cycle renames; rest kept), explore md + script; ch11 G2 row. Batch 3 needs Systems' live tier 0-2 list (asked). D2/D5/C1 still block the rest. All uncommitted.
- 12-03: OL settled flag 1: Lectern body dark bronze, brass on lever, quadrant and rails. ch3 l.48/92/105 and ch6 l.41 now say so (uncommitted). Art told by OL (Lectern + port s0 file).
- 12-03: STALE note on the old lore region map + timeline (Lore whole picture v0, l.7); G8 explore note updated. Waiting on Systems' tier 0-2 list for batch 3.
- 12-03: Batch 3 (tiers 0-2) card v01 + explore md + script from Systems' live list: Lab->Test bench, Circuit->Coil, Electronics->Coil winding; rest kept; flags Rack, Batch queue I, Charge sockets I, Combo arm. ch11 G2 row. Uncommitted.
- 12-03: Batch 3 card v02 (Systems' answers): Batch queue I -> Deeper tray; Charge sockets II/III -> I/II on screen; Rack GAP ("cards in your hand" vs cards gone). UI: all lengths fit. md + ch11 updated. Uncommitted.
- 12-03: UI: Deeper tray (68/160 px) and Charge sockets I/II (97/101) fit. Batch 3 lengths all checked; only Rack waits (job GAP).
- 12-03: WB sweep: ch3 (wheel + Lectern metal), ch4 (region names on board, old map STALE), ch5 (nest on board), ch6 (call-down + batch 3 cards, new gm-ch6-10/11.jpg; still-to-make trimmed), ch10 (call-downs carded) rebuilt. Builders updated + scratch masters synced. Uncommitted.
- 12-03: OL republished ch3 v6, ch4 v3, ch5 v4, ch6 v6, ch10 v4 (d7c0096). **Clean stop.** Waiting on director picks: nest (G1), west face, region names (G8), call-down names, names batch 3. Then: apply picks to ch4/5/6/10/11 + Lexicon. Still blocked: Ancients' name (D2), barrier (D5), mend (C1), Rack (out of M1), tier 5 (pacing card).
- 12-03: Director picks applied (Sump, regions A, Drive End, call-downs A, D18 stripe only, pacing Middle; tier 4 REVISE noted): ch3/4/5/5b/6/11 md + Lexicon; pages ch4/5/6/10/11 rebuilt (new gm-ch4-10.jpg, ch4-09 now the west card). New: More like this - lore v01.md + WB more page (15 concepts, original pictures). Uncommitted.
- 12-03: Rite icons DECIDED (of-ui-rite-icons-r2, S1 riveted square): v03 picture swapped in ch3 card 9, ch9, ch10; ch11 note. Pages ch3/ch9/ch10 rebuilt. Uncommitted.
- 12-03: OL published WB more (T6NQNeCgs94HbVGJDTbTAy) + ch3 v7, ch4 v4, ch5 v5, ch6 v7, ch9 v7, ch10 v5, ch11 v5. Board ids of-gm-nest-name / of-gm-west-face swapped into md + Lexicon (ch4 builder note too; page picks it up on next rebuild). ch11 tier 4 note -> of-sys-tier4-trains. **Clean stop.** Next: director answers on names batch 3 and of-sys-tier4-trains (lore help if Systems asks); More-like-this picks. Blocked: D2, D5, C1, Rack, tier 5.

- 12-03 evening: board sweep. Seizer look v1 low crawler DECIDED (of-art-seizer-v1-refined open; GAP: 8-10 m is now claw height, back ~3.5 m); Knocker Tripo model in production test, pick not final; UI look D1 Cast plate final (of-ui-codex-mix; GAP: D1 brass rivets vs brass rule, D1 vs H2); tier 4 shafts now, trains later. md ch5/5b/6/11; pages ch4/5/6/9/11 rebuilt (ch9 new card 6, jpgs 06-09 renumbered). Batch 3 v03 DRAFT card (Factorio check: Rocker, Manifold, Machine shop, Belt drives, Lens grinding + v02 renames). Uncommitted.
- 12-03 evening: whole-game gap report `world-book/Gaps - what is missing v01.md` (16 areas; top 5: endgame, first hour script, the Master, C1 mend, D4). Uncommitted.
- 12-03 overnight (director: do top 5 with art): explore/ GM - Endgame options v01 (A Turnover pick, B Long Line, C Cycle), GM - The Master v01 (A Keeper pick, B Stranger, C Last Driver; heat states), GM - The mend names v01 (Stitch pick, Refit, Overhaul; jump start A already DECIDED), GM - Who the Siphons are v01 (C lost tenders pick, A last tenders, B smoke-born), GM - First hour words v01 (for Systems' script). Art briefs sent to OL; endgame + first hour sent to Systems. Waiting on Systems' endgame structure. Uncommitted.
- 12-03: director answered batch 3 "b" (rename near-matches too) + asked for logistics concepts. Wrote world-book/Logistics concepts v01.md (lines: Drag chain pick, Sled rail, Hook line, Steam tube; arms: Jib pick, Pushrod, Rocker; b renames: Drag chain, Jib, Manifold, Fitter, Parts bin, Stamp, Cog, Chain drives). Flag: "arm" on screen vs lore. Waiting on Systems' throughput check. Uncommitted.
- 12-03: checked Art's engine_concepts_locked_v01 vs the World Book (read-only). Fixes sent to the OL: L20/L22/L24/L12 are DRAFT, not Locked; L13 tray rims drop (and shelf brass vs the OL brass line is a WB conflict, flagged); L18/L19 wording; missing: Seizer v1, D18 stripe, Drive End, size ladder B. Open: if the board picked raider looks A, update ch5.
- 12-03: ch5 updated: raider looks A DECIDED (Siphon knuckle-walking gorilla hunch, Glowplug finned wolf with plug head, Knocker one giant hammer arm), words from Art's A refined build guides; GAP 5a Glowplug 1.8 m vs ~2.8 m; 'raiders get no stripes' PROPOSED. Rite icons: new img/Mechanist - Rite icons strip v02.png (UI v02 steel rivets); ch34 + ch7_10 builders point to it; pages NOT rebuilt (next pass). ch5 page cards still use old raider art (next pass).
- 12-03: Systems' logistics check folded into Logistics concepts v01 §6 (Drag chain + Jib 1:1; C free crossing no; B crowded; D hides jams). Renames (PROPOSED): Long jib → Quick jib, Chain drives → Running gear, Deep drilling → Deep stamping. Cog: mend list + bearing text follow if picked.
- 12-03: 05a Glowplug length → ~2.8 m (size B DECIDED, OL); ch5 GAP note closed. OL committed 5 files as 0a97ec1.
- 12-03: Systems asked for 3rd-side settlers lore; answered (PROPOSED, ties to Master take A): the Hands, they call him the Chief; goods Rations, Lamp oil, Spares, Work coats; Bunkhouse. Not yet written into the WB/Lexicon (waits on director).
- 12-03 late: director comments in chat. Agreed: post-game far gods, side 3 Settlement, raids give gear, side = stroke. New PROPOSED notes: explore/GM - Structure notes v01.md (Full Turn load + push ladder + redline bronze; free side order + 1-3-4-2 egg; trains from T8: Tank engine, Truck, Halt, Semaphore) and explore/GM - Factory and raid v01.md (finds Salvage/Fittings/Relics, rare ore Nickel/Graphite/Mica, hot bricks, Rivet gun, Tractor, Patterns). ch11 bullet added. Sent to OL + Systems.
- 12-03: Systems' answers (structure v02, F&R numbers v01, 2bec8dc) folded into both notes (§5 / §6). Blowtorch coal until T7; Bolt turret runs dry ~60 s; Mica = Magneto II only. Flag: 4 faces vs 3 rare ores.
- 12-03: director asked: compare bronze models + a phone board. Structure notes §6: v02 one pour has a post-game hole (keys 2+); GM recommends director's bronze-by-the-shift after a one-time Turnover; Ancient metal era post-game needs truth 3 time limit (director decision). Board: explore/GM - Progression board v01.html, artifact https://claude.ai/artifact/DN6CGmDF4grev347WuS2Hf (#progression, #factory-raid).
- 12-03: Systems bronze numbers (v02 §3b, e37a78d) added to Structure notes §6 and the board (republished).
- 12-03: director: rare ore far out in rings + train-ride feel / Unity. Note explore/GM - Rare ore rings and the train ride v01.md (Outskirts/Wilds/Deep rings; Deep ~1.5-3 km; 60-120 s ride). OL asked to relay Unity question to Home Lead; Systems asked for seam numbers. Flag: map 240 m Locked.
- 12-03: Systems ring numbers (508e537) added to the rare ore note §5 and the board (republished). Systems' map shape: Home 240 m + separate far map.
- 12-03: world size DECIDED (Home 6995cda): seeded Valheim-style world, rings by distance+noise, 64 m zones, 3-5 km test. Logged in rare ore note §6, ch4 GAP 4, ch11. Told Systems (OL asked).
- 12-03: director: drop "sortie", use "raid" for now. Swapped in GM Structure notes, Factory and raid, Rare ore note, board (republished). Board defines raid = Master goes out; base raid = they come. Systems' files untouched (told them).
- 12-03: Seizer arc (director, in chat): side 1 no longer ends on the Seizer. New `explore/GM - The Seizer arc v01.md` (meeting 1 wander/flee or die, meeting 2 hunt w/ drops+gadgets, GM: side 3, meeting 3 Vigil, Siphons bring it). ch5 §5b + ch11 bullets; board v5 (T3, side 3, T12). Flags: D17 B nest-guard part replaced; built nest-2 Seizer (~42 min) must move; first-hour words. Sent to Systems + OL; Art via OL.
- 12-03: Systems' Seizer numbers (7564c03) added as a section in the Seizer arc note; board v6. Nest 2 = Knocker pair; hunt tools T6, hunt side 3 (matches GM); haul pile 600 s. Told OL + Sound.
- 12-03 RULE (OL, token-saving mode): every work request for Art, Sound or UI goes through the OL, never direct; the director approves each new job with a token estimate first. Sound's Seizer cues are on hold. OL committed the Seizer arc + board v6.
- 12-03: Sound sent Seizer cues (wt-sound, uncommitted); pointer added to the arc note. The lore fits. Clip drafts wait for the director's yes via the OL.
- 12-03: director picked A+B for a Seizer dying in the base: Stolen fire surge into the engine + Seizer hulk to strip (Wilds keeps Warm Crater). Logged in arc note + ch11; board v7. Systems asked for numbers (cc OL). Art shot waits for approval via OL.
- 12-03: Systems' base-death numbers (c2b6bd2) are added to the Seizer arc note. Flag: post-game bronze per kill depends on the open bronze-model pick.
- 12-03: OL job (director rule, said 3x: no Seizer in hour 1 or at the factory; meeting 1 = side 2, expedition raid). New First hour words v02 + Seizer arc v02 (v01s kept); board v8 moves meeting 1 from T3 to T5 (side 2), hunt tools noted at T6.
- 12-03: OL job: Seizer new names v01 (10 names; top: Deadblock, Wrecker, Bellcrank, Dog). Nothing renamed elsewhere.
- Seizer -> Deadblock (director 12-03); old docs keep the old name as history. Renamed in: Deadblock arc v02 (new file; Seizer arc v02 kept), First hour words v02, Factory and raid, Rare ore rings, ch5, ch6 Names, board v9. Not touched: code ids (Home), older GM notes, built WB pages/scripts, ch11 log, Sound/Systems files.
- 12-03: director dropped the worn Rams look ("Plainwork"); the factory goes back to the concept gallery style, the UI to D1. No Plainwork lore or name; truth 3 unchanged. (GM only gave an opinion; no docs were written.)
- 12-03: OL job (director yes): world-book/Look brief - Ancient vs Master v01.md for Art (Ancients ~1000 y PROPOSED, no bolts, bronze dark + green streaks under drips + gold where touched; Master = many small bolted steel pieces + stripe; 8 one-look rules; 4 director questions).
- 12-03: Look brief v02 (director: yes all four + human-chisel carving rule) signed; mural lore PROPOSED; ch11 log line.
- 12-03: director: GM owns the mural story. Look brief v02 §3b rewritten: Run walls (one stroke, one cut; rings quartered by a plus; gaps = missed beats; stop mid-ring at the Burnout; bronze chisel in the last cut). PROPOSED. ch11 line updated.
- 12-03: director: the circle+plus is the brand mark. world-book/Emblem story - the Turn v01.md (PROPOSED): name 'the Turn', = the Grand Engine from above; Master lights an arm per face (progress meter); must carry 4 equal arms, hub, lit quarters, chisel line; optional 16 ticks, TDC notch, 1-3-4-2 dots; brand-safety cautions (no bent arms, no thin sight).
- 12-03: OL job (director's story idea, GM polish): world-book/Story arc - reading the carvings v01.md (PROPOSED): learn-by-doing carvings, 4 kinds, the Great Plan floor uncovered by the frost line, twist = our Turn meshes a giant ring (God Engine); conflicts incl. no-figures vs Mayan (A/B/C); who the player is parked.
- 12-04: director picked B, figures in murals. Look brief v03 (rule 7 + §3c faceless figures, PROPOSED) and Story arc v02 (figure murals as the 5th kind; city/push/Burnout/last-lever walls). v02/v01 kept. Ch2 P2-3 to be replaced with 'never gave themselves faces' after the director's yes.
- 12-04: director Yes to faceless figures: SIGNED in look brief v03 §3c; ch2 §3 + P2-3 now 'they never gave themselves faces'. Mural order stays PROPOSED.
- 12-04: Lore note - the Ancient stairs v01 (PROPOSED): stone flight per face + bronze rungs, fell in the Burnout; the Master's steel stairs are bolted over the old line; a mural of climbing tenders.
- 12-04: OL job: Lore note - how the Ancients worked the engine v01 (PROPOSED; supersedes stairs v01): ~50 tenders a shift in four orders + crown keepers; stations table; cast rungs/hub landing survive, stone flights fell (rubble slope at start); the factory is the Master's crowd; stairs pick STONE (dark cast metal as option). 'The river' read as coolant: asked.
- 12-04: 'the river' on hold: the OL thinks it is voice-to-text for 'lever'; asking the director. Don't change the note until the answer comes.
- 12-04: director: 'the river' = 'the lever'. Removed the coolant/river bullet from the how-the-Ancients-worked note (v01, no other change); stairs = how they reached the lever.
- 12-04: director dropped the river idea (GM gave a frank view: good story, wrong shape); focus is now engine design. No lore changes.
- 12-04 ROLE: GM reviews Art's engine work (ruin v02 first). Art sends sheet path + commit + changes; GM checks vs WB/look brief/how-the-Ancients-worked/signed rules, replies straight to Art (local_d3c1a941-4b4c-4d24-9b0b-138f557add92) APPROVED or fix list; on approval one line to the OL. Limits: no AI on the engine, locked parts fixed, stairs wait for the director, river dropped; director decisions go to the OL. Max 5 rounds.
- 12-04 UPDATE: Art may use any method for the engine (AI paint-overs and concepts OK); GM judges the result, not the tool, and may ask for a paint-over, concept or model change. Credits/downloads still need the director's yes via the OL.
- 12-04 QUEUE (director): after the engine is approved, the same review loop with Art on (1) factory parts, (2) factory modules, (3) the Master; up to 5 rounds each. The Master's story pick (Keeper/Stranger/Last Driver) stays the director's: send anything that depends on it to the OL.
- 2026-12-04: Review loop round 1, Art ruin v02 (office/art d3a7eff): NOT APPROVED. 7 fixes sent to Art: outline bite exposing the cast heart, gravity rubble (few huge pieces), grit-worn edges, frost and ash drifts, burn rays and north-foot impact (ch3 §6), north-heavy damage (which face is +y?), paint-over test. Asked the OL for a director pick: may the ruin show broken towers (L32) and the crown down (L31) as a visual state only? GM recommends yes.
- 2026-12-04: NEW RULE (director via OL): GM approves ALL Art work (2D Art local_d3c1a941 + Art 3D local_157d8181) before it reaches the OL. Same loop: APPROVED or concrete fixes, max 5 rounds per piece, then one line to the OL. Director-only picks (board-card design choices, credits, downloads) still go to the OL.
- 2026-12-04: Art 3D review round 1: JOB A Knocker video test (office/art 3a71022) APPROVED (pose matches concept; Wan 14B smash+punch; walk not usable, marked). JOB B logistics mock-up v02 (8af0b08) NOT APPROVED: no brass on the Master's work, grey forged steel + stripe, countable bolts, no wood (flag if needed), frost outside the warm yard, ore heaped to read, Master figure = placeholder; A/B/C pick stays the director's. One line to the OL sent.
- 2026-12-04: DECIDED (director via OL): the ruin may show broken towers + crown down (visual state only, rebuilt on wake). Logged in ch3 §4. Spec sent to Art for ruin v03. NEW POWER: GM leads Art's visual vision; decides look/design questions (incl. how locked parts look in a state) and tells the OL in one line. Still the director's: money/credits, downloads, open board picks, big signed gameplay/function changes.
- 2026-12-04: Rebuild sequence v01 (PROPOSED) -> world-book/Rebuild sequence v01.md: Ancient bronze swing crane folded in each tower (the Jib's grandfather) lifts stones one course per 1-3-4-2 beat; face ~15 s, first fire ~8 s (south crack stays), side 4 ~25 s with all four cranes seating the crown; Master throws the lever and holds; forever-broken list; 6 key frames. GAPS flagged: face order (ch3 1-3-4-2 vs emblem any-side-first); Turn arms on a crown that is down (GM proposes the carved Turn on the crown seat).
- 2026-12-04: Rebuild sequence v02 (v01 kept): face order now free per the signed 12-03 structure (south always first; 'side 4' = 4th face woken); the hidden 1-3-4-2 bonus PROPOSED (cranes lift in one unbroken bar, seat dots flash; Systems sets the reward). DECIDED (GM look call): Turn carved into the bare crown seat lights per face until the crown seats. Fixed the ch3 side-numbers line + an emblem note pointer.
- 2026-12-04: Art 3D logistics mock-up v03 (office/art 438697d) APPROVED round 2 for the board A/B/C pick; production note: stripe only on danger/hand points, rims mostly bare. JOB A walk marking checked. OL told.
- 2026-12-04: GM look calls (Back-with-GM items): STAIRS = A stone APPROVED (Art 9df06e8); Master's steel on Ancient steps only laid loose, never fixed into stone; B's gold rub kept as polished stone. EMBLEM G4 (solid hub + shorter arcs, wide gaps; Art fcc58e0) APPROVED; emblem note adds: the four gaps are where the arms pass through, not a break; a dead Turn = one arc cracked and scratched over. Trademark clearance stays the director's (later).
- 2026-12-04: Crane opinion sent to the OL (director's question): no to a block-by-block crane rebuild; yes to a timed keystone/crown beat on rails; yes to jibs as our inserter; risk = crane physics. Engine ruin v03 (office/art 40d4f65) APPROVED round 2 as ruin grey box; SE = the south tower (GM call); carry: burn-ray decals, stairs A + rubble slope, crown ribs dark bronze, keep the crane well.
- 2026-12-04: explore/GM - Inserter options v01.md (PROPOSED): A Jib (swing crane), B Ram (piston kicker on the engine beat), C Wheel (6-bucket, never 4 = Turn), D Nodder (rocking beam). Sent to OL + Art 3D for flat-shaded mock-ups; returns through the GM review loop.
- 2026-12-04: Tower rebuild storyboard v01 (office/art 30221ac) round 1 NOT APPROVED: lower/nearer hero camera (tower + crane against the sky), thaw by frames 5-6 (heat = frost line), rebuilt-not-renewed (soot, worn edges, one gap, cracks). Confirmed east = NE; crane design sheet is Art's next item.
- 2026-12-04: Told Art to use Systems Rebuild timing v01 (office/systems 0abed61; trigger = first ship, agreed); keystone frame labelled open. Knocker idle redo (office/art 0af39e8) APPROVED round 1: idle matches design3 left; smash approved; punch ref (push anticipation); walk = rig keyframe job, s304 timing ref only. OL told.
- 2026-12-04: Frank take to the OL on the director's engine comments: tiers = cooling terraces (GM pick; B stroke bands as trim; C player sockets = no for now); south start more ruined YES at ~half the north's damage (south tower stands cracked, Pulpit ramp clear, first fire maybe 10-12 s). Inserter options v01 mock-up (office/art f978c95) round 1 NOT APPROVED: close-up per option at mid-transfer, Master + 1.6 m scale line, Ram fixed to the belt frame, close-up GIFs.
- 2026-12-04: explore/GM - Cooling terraces spec v01.md (director SIGNED cooling terraces + more-ruined south): S0 frozen ruin / S1 dry+hot (steam from first fire) / S2 coolant falls return (coolant_on flag; Systems to confirm gate = Coolant jacket module or coolant-spring tier ~T5); heat-dial display table; 11-item must-not-break list. Sent to Systems for timing; Art after Systems confirms.
- 2026-12-04: Cooling terraces spec v02 (v01 kept): Systems confirmed coolant_on = T5 (~5-6 h, pending structure card), steam on the A1 heat value (shimmer/glow before T5), first fire 10 s (Rebuild sequence v02 note updated). Sent to Art to build.
