# Systems Designer: handover (2026-12-01)

The Lead is `local_02a763ff-6e6d-45ad-a30e-983ccab19d7e` ("Dopamine Factory"); reply to it with SendMessage.
Rules:
- Don't commit, push or switch branches. The Lead commits.
- Edit only Systems files.
- Update the systems line in `reports/board/status.json` each turn.
- Cards need a picture per option.
- Never use casino words in player text.
- Plans need approval.
- Use the GM's names as drafts.

**State:**
- The Lead has committed retune 3, the call-downs changes and the wall work.
- The Coder has retune 3 and the camera questions.
- The call-downs flag is closed: both readings land in late tier 2.

**R1b update (reports/Coder - R1b.md):**
- It's only valid up to about 45 min.
- Fights ran hot: Peak over 80 for 20–31% of the time, 6–7 downs per run.
- Raid size was on curve.
- For the re-run, I told the Lead: apply retune 3, but keep raid base/scale at 6/2.6 for now.

## Current tasks
1. **Growing surges (sys-pressure B, locked).** Done on paper in `reports/Systems - Build A retune 3.md`. New knobs `surge_ramp` 0.05 and `surge_ramp_max` 0.5, plus the B preset and new Strain bands. The Lead folds it into the Coder's next retune. Next step: check it against the next bot run.
2. **Wall redesign, task #20.** Director picked v3 (simpler): one breakable 4 m wall at Factorio's rate (wall_hp 60), all raiders break in; walkable wall later. Spec for the Coder: `reports/Systems - Wall v3.md` (v1 and v2 superseded; the camera fade stays). Next: check the bot run with walls.
3. **Waiting on R1b** (the Coder's whole-first-side run, 2 seeds). The pass bands are in `Systems - Build A retune 2.md` (R1b section). For the Strain bands, use the B versions in retune 3. The Coder already reported that the bot economy stalls in the middle of tier 1, so the run wasn't a valid pacing test. The Coder is extending the bot's tier-1 building and will re-run R1b. When the logs land, read the STRAIN, DIRECTOR, nest_* and stroke_* lines, Haul at each raid, and research times, then retune.
4. **Bot test plans R11–R13** (after R1b), 60 min each, using the bot's think time as the speed knob:
   - R11: slow builder (6–8 s)
   - R12: fast builder (1–2 s)
   - R13: never ships

   The plans are R10–R16 in `reports/Systems - decision log.md`.

## Key docs
- `reports/Systems - Loop v3.md`: the approved side plan for tier 0 + tier 1, ending at the first breach. The player picks which side to open.
- `reports/Systems - Tension director.md`:
  - Noise comes only from ships.
  - Raid points = base + scale × Haul^power.
  - Strain moods.
  - B is locked.
- `reports/Systems - Call-downs and crater fuel.md`:
  - Locked A: crater fuel and the Service Crate both arrive in late tier 2, ~4:00. The Magneto is early tier 3.
  - Roster: Power Stroke, Service Crate, Magneto, Gasket Ring, Firing Order, Long Stroke, Waking Stroke.
  - Crater Bore and Hot Bulb.
- Retunes, in order: `Systems - Build A retune 1.md`, `retune 2.md`, then **`retune 3.md` (latest)**.
- `reports/Systems - decision log.md`: SD-018 to SD-021 approved; SD-022 (wall) is a draft.
- Live knob values: `GrandEngine/Assets/_Game/Resources/Data/knobs.csv`. It holds the retune 2 values; retune 3 isn't applied yet.
- Board pictures: `ArtSource/Board/{Loop,Nest,Wall}/make_*.py`. Render with Edge headless (command in any make_*.py header or earlier reports).
- Names: Siphon, Driver and Crude are locked. Knocker, Noise, Power Stroke and nest are GM drafts. The code still says "Gleaners", "Brute" and "breach charge" until GM task #7.

## Open questions
- (Answered) Coder: wall fade = dithered clip, ~half a day; sphere cast skips a wall layer (IsoCamera.cs:55). Ship together. See Wall redesign.
- Art: low-wall and gate shapes in PS2 style, a Siphon climb animation, and whether a grate reads at 128 px.
- Is `surge_ramp` 0.05 the right step? Only a playtest can tell (0.03 is gentle, 0.08 is steep).
- With B's bigger surges, do downs stay near 1 per 4 raids late in tier 1? Check this in R1b and R11.
- The Gasket Ring (a ring of scrap walls) should use whatever wall shape the director picks on sys-wall.

## Round 7 work (2026-12-01)
- **Engine brief step 1:** `reports/engine-brief/Systems - engine objectives.md` (12 objectives + 5 open questions). Next: the joint brainstorm.
- **First raid addendum** (in `Systems - First raid fight.md`):
  - no visible waves (random groups of 1–6 at gaps of 4–25 s, a world tell only, no "raid" words);
  - buildings are destroyed and leave ghosts, with a full-price rebuild;
  - hardcore targets.
  - Note: the `raid1_timeline.png` picture still shows waves; redraw it if it's shown again.
- **Tutorial series v1:** `Systems - Tutorial series v1.md`, card `sys-tutorial` (pictures `ArtSource/Board/Loop/tutorial_*.png`, script `make_tutorial.py`). Waiting on the director.
- **Engine step 2a:** `engine-brief/Systems - Engine layout options.md`, card `sys-engine-layout` (pictures `ArtSource/Board/Engine/layout_*.png`, script `make_layout.py`). The raid addendum's engine-at-0% row is now locked D (all buildings stop; the mend action is TBD with the GM).
- **Round 8:** layout v2 (mouth settings, T2 tray, walk-up lever with the GM's Stroke Pulpit, stair apron, walk times). Tutorial lessons 3 and 5 now include the climb.
- **2026-12-02:** the Level Designer (local_38b1b103-2777-461a-93c7-1b313f6a40d8) now owns ore patch placement, map size, O1–O3 and field_base_m. Systems keeps the numbers inside each patch. Ore and map notes have been sent to them.
- **2026-12-02 answers to the Level Designer:** raiders spawn at the map edge (about 14 s walk-in), with no extra tell timer. `start_belts` is 24. Walls on the forecourt foundation cost half to build and to rebuild (`foundation_wall_cost_mult` 0.5).
- **Round 9:** `engine-brief/Systems - Engine trays.md`, card `sys-engine-trays` (`trays_*.png`, `make_trays.py`). Waiting on the GM's placement check. Locked: map L2, start S2 symmetric, raids R3 Smoke fronts (the Level Designer sends the asks).
- **Round 9, GM shape folded in (2026-12-02):** basins in, raised brass plates out, a brass gutter at about 1 m with a gate that skips full or shut plates, and a "Keep clear in front of the face" section (`centre_bay_low`, stair apron, basin mouths). The Level Designer has been told the Gasket wall gaps must line up with the tray lanes. Card ready; the Lead posts it. Next: answer the Level Designer's R3 Smoke-fronts asks when they arrive.
- **R3 numbers (2026-12-02):** `Systems - R3 smoke fronts numbers.md` (front width scales with raid points, 2 fronts in big raids, `front_holes_max` 2/3/4 by tier, off-line 0.25 → 0.33 from tier 2, nest relief, `gap_cap` 6, loss targets for the bot passes). Sent to the Level Designer and the Lead. The trays card is final (typo fixed, pictures re-rendered with tray words).
- **Ports:** agreed with the Level Designer's option A (a 10 m gate plus ore and fuel slits per face). Systems' pick: the slits count as gaps (`gap_cap` 6 each), or grates as the easier alternative. Noted in the R3 numbers doc.
- **Tutorial build order (2026-12-02):** `Systems - Tutorial build order (for the Coder).md` (frame F1–F6, 15 steps with text, done-when, hint, unlock and knobs, unlock counters, pass check). Sent to the Coder (local_34151e61-5289-4f54-851c-2bd3ada03a46) and the Lead. R3 is held until ld-court-r3 is answered.
- **Coder answers:** a combo = 2 or more different raw ores in one burn (not coal + iron); step 11's text is now "Feed two kinds of ore together"; the chest is open from the start.
- **First-10 values:** locked by the director as a trial, applied everywhere. Retune after the director plays.
- **mine_rhythm:** agreed with the Coder (tap when ready, 0.25 s sweet spot, an off-beat tap staggers 0.2 s and can't roll the next strike; surge = 5 ore).
- **2026-12-02, director answers:**
  - sys-engine-trays was REVISE (make it symmetric, stairs from both sides). New card sys-engine-trays-sym (Z1/Z2/Z3, pick Z2 twin split basins; sym_*.png, make_trays_sym.py); see the Revise section in the trays doc.
  - ld-court-r3 is YES, port B, so the R3 numbers are final (walls inside the port, `gap_cap_per_8m` 6, warning beats 30/10 s). The knob table is sent to the Coder.
  - UI answers are in `Systems - Answers for the UI Designer (ammo, Blow-by beats, M1 moments).md`.
- **Symmetric trays moved within ±11** (the Level Designer's rule): Z2 basins at −11..−10 / +10..+11 (fuel half inside). Pictures re-rendered, doc and card updated. Ring 0 with Z2: inner pairs are coal + iron.
- **Level Designer:** told the 24 m port fits (basins ±10..11, edge ±11.5 m); ring-0 inner pairs on ±10.5. Their doc: Level Designer - Phase 1 yard symmetric + port B.md
- **Z2 locked (sys-engine-trays-sym):** Coder build sheet added at the end of the trays doc; sent to the Coder, to build after the tutorial test.
- **Z2 grey box review (2026-12-02):** engine-brief/Systems - Z2 trays grey box review.md (sunk basins with a +0.1 m lip, 0.5 m plates, everything inside a 2 m open notch, stair no-build ±6..8, bot spots 2.5 m out; GM: arch + dish lip; Art: lit lip, no lintel). Sent to the Lead and the Level Designer.
- **Working grey box, step 1 (2026-12-02):** engine-brief/Systems - Engine grey box parts list.md (A solids, B clearance volumes, C overlap rules, C3 R=15 leftovers: LeverBox.Spot, RelicView.CamPos, F near any mouth). Waiting on the GM (Casting Wheel, relic positions, arch) and the Coder (numbers, colliders, names), then send to the Level Designer and the Lead.
- **LD trays v02 checked** (the grey box list updated: treads 0.25/38°, apron ±5.5..8.5, wall = variable W). **Gasket 2× farther:** Systems - Gasket distance options (mechanics).md; pick D1 (~73.5 m from the centre) with ring 2 moved to 55–65 m. Sent to the LD and the Lead.

## 2026-12-02 (late): far wall, parts list sent, spool rule
- **Far wall:** `Systems - First 10 minutes with the far wall.md`.
  - S1 (ring 0 stays) = the LD's reading 1 (row 73): the first 10 minutes are unchanged. Systems ✓.
  - S2 (all rings ×2) needs `field_base_m` 60 + `start_belts` 70, or a starter pair (L2 skips `ore_starter_pair_m` today).
  - Answers to the LD's 5 checks: keep ring 1's richness; strays on ring 2 from its first drill; ring 2 is powered only at stage 5; `front_wall_gap_m` 35 ✓; `foundation_wall_cost_mult` 0.35; the first attack is fine.
- **Grey box parts list:** the GM's check and the Coder's check are folded in (step offset 0.35, belt 0.12 with no collider, COL_ names, south face world-aligned, C3 file:lines RelicBuild.cs:147 / :208). Sent to the LD and the Lead.
  - Open: Art's flywheel numbers (asked; also the notch slot over the Casting Wheel to o −6.2); the director's answer on C3 (F only on the Pulpit, the Lead is asking).
- **R3:** `front2_points` 60 confirmed.
- **Director-locked: no pause after a shift** (gas live during the 0.6 s spool). Balance OK (+15–25% shifts per burn). Told the Coder: queue a release made mid-spool (today Push() drops it when not Burning); new knob `spool_rev_mult` 1.
- **Waiting on:** the Gasket distance card (S1 / reading 1 recommended); first-10 retune after the director plays.
- GM fix: A8 flywheel reserve x ±3.5 (not ±0.6); A4 Art v04 valve disc 0.56 m at y 1.68, chute to −0.9 m. Art told.
- Art's exact flywheel numbers are in A8 (Ø 6.8, bay x ±3.5, o −7.0..−8.0); belt band 0.3 m; GM to pick a quarter-turn belt or a bevel shaft. UI shake retune: no clash.
- GM picked the bevel shaft (2:1 brass bevel gears) for the flywheel → Casting Wheel drive; A8 updated.
- LOCKED: Gasket reading 1 (row 73). Parts list A12 set to row 73. Systems knobs for the Coder: front_wall_gap_m 35, foundation_wall_cost_mult 0.35. HUD v1 final; frost O1. C3 still with the director.
- LOCKED: C3 F only on the Pulpit (B6 = B7). Parts list marked.
- Art outline v05 cuts both slots (A7 slot o −2..−7.1, A8 bay). Open: shaft start (rim ring gear vs axle) to settle with the GM; Systems proposes the axle.
- GM final drive: rim ring gear → pinion (0, o −7.0, y 1.1) → bevel shaft; in the 0.3 m band. My axle proposal is withdrawn. Casting Wheel animates at half the flywheel's speed.
- GM FINAL drive: hub pinion bevel (0, o −7.0, y 4.5) → shaft (+0.6, −7.0, 4.5)→(+0.6, −4.2, 3.0) → bigger bevel on the CW axle, 2:1 slower. Band updated. Art + LD told. The ring gear is an optional non-driving detail.
- LD clash check (row 73): bot spots moved to feed (±9.0, o 2.5), bars (±2, o 2.5); recess widened to ±12.5 with the ore half of each basin 2 m (±11..12). Art + LD told.

## 2026-12-02: intake trays out of the outline (director: 2x2, stick out, side feeds)
- Doc: engine-brief/Systems - Intake trays out of the outline.md; pictures ArtSource/Board/Engine/out_*.png (make_trays_out.py); card sys-trays-out in board/systems.json (HOLD until the LD and GM reads are in).
- Pick A: twin 4x2 per side (fuel ±11..12, ore ±13..14, rows 0-1), 8 feeds; plates stay; apron ±6..9.5; bot spots ±9 / ±16 / ±2 at o 2.5; the intake recess goes; the ±12.5 widening is dropped.
- Waiting: LD read, GM look read (apron + hood + arch).
- GM ✓ A (the Lips: apron, hood over the back 0.3 m, rims); apron top 0.0-0.05. LD drive fix: the shaft top at x 0 (o −6.8). The Coder's spool rules are in; bot 3 burns/14 min at reading 1 to check.
- Bot spots for A checked vs lanes (front-only bot tray line); stair apron back to ±6..8.5 so column ±9 takes the inner inserter's pick; pictures re-rendered; LD told.
- LD ✓ A (flags: ±9 pick tile, fixed; ring 2 belts jog in to ≤ ±12 for the port). The card sys-trays-out is cleared to post. LD grey box v03 no-build to change ±5.5..9.5 → ±6..8.5.

## 2026-12-02: bar plates out? (director's follow-up after picking trays A)
- Doc engine-brief/Systems - Bar plates out of the outline.md; pictures plates_*.png (make_plates_out.py); card sys-plates-out (HOLD for the LD + GM reads).
- Key number: today 7 front picks = 7.7 bars/s < 12 needed late, so P1 (three plates out, 15 picks, 16.5/s) is the pick. Low bay ±7.5 rows 0-4; stair-foot no-build ±7.5..8.5; bar bot spots (±2, o 3.5); the plate recess is filled.
- Frost (Art leads): Systems says frosted ground is look-only for M1; the mask = the power field (sealed quarters frosted, frost retreats as the field grows); optional EngineCore.Warmth 0..1 (rise 5 s, fall over cool_grace_s) instead of Heat. A (skirt per patch) now.
- GM ✓ P1 (brass dishes on round plinths, spouts; 'Every bar passes under the Master's feet'); iso check done, visible. Waiting on the LD read.
- status.json systems line set to plates; LD nudged with the P1 summary (queued). Next: fold in the LD read, then tell the Lead sys-plates-out is ready.
- LD ✓ P1 (±7 belt/splitter only ≤0.75 m; walk lane B4 → row 5). Doc final; Lead told card sys-plates-out ready.
- Coder: PC1 reading-1 logs not landed yet; minute-by-minute (burns/walk/fight) comes when they do.
- Lead posted sys-plates-out on board v87 and committed it. Waiting on the director's pick and the PC1 logs.
- Director picked P2 (9×2 shelf, LOCKED) + 'move the stair in 1 block'. Draft: engine-brief/Systems - P2 shelf and the stair moved in.md (flights into a face slot at o −1.2..0, foot ±7.5, deck o −2.25..0 with a centre grate). LD + GM reads asked; then a short note to the Lead, and the P2 code notes for the Coder through the Lead.
- GM ✓ stairs in the face (the Offering Table, 3 spouts). Deck D-balcony vs D-in sent to the Lead with stairs_in_deck.png (pick D-balcony). LD v06 on hold.
- GM: D-in is fine too (bronze Inspection Port grate). Split: LD and Systems for the balcony, the GM fine with either. Lead told.
- LD ✓ stairs in (slot x ±4.6..8.5 to 2.2; cut COL_Engine to 3.0 under the flight + deck; camera bias out; no-build tile ±8 rows 0–4); LD now leans D-in → team pick D-in. Lead told.
- Stair move LOCKED (babd075); card sys-stairs-deck posted. Asked the Lead to flip its recommendation to D-in; LD camera bias fixed to o −1.55..+0.45; settled numbers sent to the LD for v06.
- Lead: sys-stairs-deck recommends D-in, relabelled picture on board v91, committed. Waiting on the director's pick.
- Art: the Lead's ring-1 ±45° clamp stands (my reward note withdrawn); sent the final slot numbers (x ±4.6..8.5 to 2.2; COL cut to 3.0; the deck part waits).
- Art logged the v10 plan (bay fill, slot, COL cut, D-in extras); holding until LD v06 + deck pick per the Lead. No rush needed.
- Deck D-in LOCKED: doc marked LOCKED, LD v06 numbers sent, final Coder notes sent through the Lead. Radial heat mechanic written (Systems - Radial heat (frost) mechanic.md + heat_radial.png): heat = power field, a circle from the centre per open quarter, 46 + 10/stage, a 2nd face rolls a front at 2 m/s. Sent to the Lead + Art.
- LD v06 flags: deck → o −2.0..0 (pulpit_o −1.0; COL cut o −2.0), bar bot spot bot-only; Lead told. Art v03 heat (face-centred, 9 m start) crossed my doc: answered (power follows the heat, by stage, no stall shrink, centre source per quarter, ≥ 22.5 m out at stage 0).
- v06 calls: deck o −2.0..0; bar bot spot → (±5, o 3.5) (off all pick/drop tiles; replaces bot-only). Sent to the Lead + LD. Heat numbers to Art: 22.5/32.5/42.5 m out (46 + 10/stage from the centre), optional 5 s first-light roll-out.
- Heat past the wall: A/B/C options (build area = heat for every building, footing walls exempt; square-wall corners at 104) added to the heat doc; pick B (46 + 15/stage). Sent to the Lead + Art.
- R3 six passes verdict: defended ✓; undefended wrecks only 2 (target 3–10), narrowed held unmanned, 1 raid / 40 min (bot ships too little). front_holes_max 2→3; asked the Coder about Siphon building targeting + bot minute-by-minute. Art v04 heat matches; +15 only if B.
- Heat LOCKED (Lead 5d9a19e): build area = heat, 46 + 10/stage, past the wall at stage 3. Coder hand-off held until the look card is answered.
- LD v06b: lever boss (+0.74, o −1.55, 4.06), B6/B7 ring moved (parts list + P2 doc); deck camera 1.35 m accepted; bar spots (±5, o 3.5) resent. Lead told (Coder note 4).
- Heat lock amended by the Lead: B +15/stage (46/61/76/91/106), past the wall at stage 2; doc header fixed. front_holes_max 2→3 is csv-only (knobs.csv), so PC1 can rerun without code.
- Director yes on the heat card ('reach some ore in the beginning'): R46 missed the outer ring-0 patches (48–50) → heat_base_m 50 (50/65/80/95/110) + ring-0 radial placement check. Coder hand-off sent (field_shape 2, arc line, 4 knobs, CanPlace heat check + footing exception, ring-0 check, bot check). Lead told; Art needs R0 = 26.5 m out.
- Lead crossed again (lock +15, 46); replied: done; asked them to amend Studio - Locked heat_base 46→50. Art told the final: +15, base 50, start 26.5 m out; +10 retired.
- LD grey box v07 (0 clashes) ✓; Casting Wheel notch under the grate (x ±1.2, o −2..0, z 1.3..2.2) ✓.
- Lead: Studio - Locked.md has heat_base_m 50 (95bb659); objectives v17. Closed.
- Art: heat reference v05 + frost mask shader plan v01 use 50/+15; +10 retired.
- 5182f14 read sent: low ship = bot stall (window put, hopper 0, tray 40, carry frozen; iron line belts fail). No retune; Coder to fix bot. Raids still held 12.0, 0 destroyed. Waiting R3 rerun on 537301d.
- Coder: R3 6 passes void (tray-full freeze, fixed + frozen-vein mining fixed). Siphons already target drills -> no wreck spec. Bot feed rows moved to 5/6: flagged that row 5 is the player walk lane (bot-only is OK). Waiting clean rerun.
- Lead: a03e855 has the bot freeze fix + P2 (feed rows 6/7, walk lane clear). PC1 running clean reruns (bot20 s2, s0 x2, then R3 six). Verdict when they land.
- Coder heat build ✓ (seed 2). Found ore_ring1_spread_deg still 160 -> asked Lead/Coder for 70. Asked Coder whether the bot lab stall is heat or bot.
- Heat in as 45e1172. Cold start OK as is (asked UI-ish 'Too cold — light the engine first' refusal text). Ring1 spread 70 = Coder csv edit + seed-2 recheck, Lead commits after. Ring 2 4/32 expected. Bot lab stall: Coder after lever box. PC1 rerunning on 45e1172.
- Ring1 spread 70 in: 18/18 south (9 at s1). bot35 06-12: labs stall = bot (no copper bars ever forged: CopperBar 1 vs IronBar 180; plan blocks on research-gated step 4-35 min). Keep labs cost; told Coder: feed copper when a tech needs it + skip gated steps. Tier 1 at 0:29 vs 0:30 target ✓.
- 08-02 bot35: copper fix not biting (CopperBar ≤9 to 34 min; iron ore carried 1045) -> drills research slipped 8.6→17.2. Told Coder yes window 1 + need-driven copper-first hopper mix. Rerun targets: drills ≤10, labs research ≤20, built ≤22, automation ≤30, ring 1 ~25. Open: no carry cap? (ask Lead).

## First-10 retune list (raise after the director plays this build)
- **Ask the director: carry cap?** Locked today: no carry limit, no slowdown (director's v7.1 pick, Design - v7 core loop.md l.43/49; knobs carry_cap 0). Evidence: bot35 08-02 held 1045 iron ore at 34 min, which hides the need for hauling and belts. The Lead raises it with the hauling and belt evidence; no card now.
- **First tech cheap, tier 1 held** (from 08-45 bot35: automation 30.5 on target, but drills research 17.7; bars ~250/35 min, yield 0.3/ore, research is bar-bound). Proposed test: drills/inserters/belts Gear 1 IronBar 10 CopperBar 5 (~18 bar-eq); automation Gear 8 IronBar 50 CopperBar 26 (~100). Labs/capacity1 unchanged. Yield and hopper untouched. Coder test run only; commit with first-10 retune on the Lead's OK. Dropped my labs ≤20 target.
- Lead OK: research cost test is a bot run only, no commit; parked on the first-10 retune list. When the Coder's numbers land, send the Lead the first research time against the tutorial's 8–10 min.
- First-10 retune list +: tier-0 research about 18 bar-eq, automation about 100 (bot test pending).
- First-tech test 1 (09-26): drills 15.8 (copper-bound: 3 CuBar at 10 min, 43 bars forged), ins 17.4, belts 18.9, auto 32.1. Test 2 asked: drills copper-free Gear1 IronBar12; ins/belts G1 Fe10 Cu5; automation G6 Fe45 Cu22 (~85). Lead informed.
- First-tech test 2 (09-39) PASS: drills 10.3, ins 12.1, belts 17.4, automation 28.6 (tier 1 28), 0 meltdowns. **First-10 retune list (replaces ~18/~100):** drills Gear1 IronBar12 (no copper); inserters/belts Gear1 IronBar10 CopperBar5; automation Gear6 IronBar45 CopperBar22; labs/capacity1 unchanged. Belts gap 5 min accepted (copper before full-speed drills). Sent to Lead; techs.csv restored, nothing committed.
- **Team rule 9 (director, 2026-12-02):** no cross-department talk or reviews unless the director asks or it's engine-level gameplay design. Report to the Lead only; ask the Lead for bot runs (don't message the Coder).
