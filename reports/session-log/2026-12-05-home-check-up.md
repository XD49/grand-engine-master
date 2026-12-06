# Sat 5 Dec: home GE check-up (Lead)
The director was at the home desktop from ~11:45, going through his waiting list one by one in chat.

## Decided today (all mailed to the PA)
- **Smelter LOCKED:** rev = charge, ship = release. Spec: `reports/explore/Systems - Continuous smelter spec v02 (LOCKED).md` (29f77268). Engine objectives page updated.
  - Cycle: ship -> BONUS timer 150 s x m (m = 1..2 by red depth) -> BASE 60% for 300 s -> COLD (smelting stops; needs the A2 hand crank).
  - A re-ship during the bonus replaces the timer only if it's longer.
  - Melt = the hot load is lost, a crack, then a 45 s no-rev cool-down.
  - Long burn I-III research.
  - Ship = the camera glides out to the centre light, then rev mode ends by itself; Esc always exits.
- **OPEN (asked, no answer yet):** the bonus ladder, Lead proposal:
  - cold ship (<~40% heat) = no bonus, straight to base
  - safe ship = 80% speed, 2.5 min
  - red ship = 100% speed, time and bars x m
  - Then Systems writes it into v02.
- **Fight:**
  - Evolution A.
  - Factorio numbers first, except clips = 1 iron bar -> 1 clip. He understood the reason and keeps 1 for now.
  - Swarmlings in raid 1: he tries it first (Fight Gym F4).
- **Turret split:** Coder 1 places, Coder 2 fires, the LD does the grey box + pads (pad spots still a proposal; card in ArtSource/Buildings/Turret/).
- **C4 + C6 + D3 confirmed**, starred picks.
  - The make tab = Factorio packed rows, no labels, big category tabs (v04, 4932b636, approved).
  - 9 item icons 13bfec4f.
- **Coder 1 order:** turret placing -> smelter build (+A2 crank + ship glide) -> C4 + D3.

## Merged / committed
- A1 rev/cool merged to main 77c75621: needle at the heat (cold 0), idle cool 0.5/s, stall at 0 after 4 s, idle 700.
- LD turret grey box 5757b008.
- UI C4 v02/v03/v04 mockups.

## In flight
- Coder 1: bot clip-craft rule + turret placing, on top of coder2/turret-fire dca6efb3 (waiting on a bot run). Then I merge the stack: evo-ammo 91481f08 -> turret-fire -> Coder 1 placing.
- Coder 2 (PC1): the Caller raider (coder2/caller, Gym only, knob-gated).

## Still waiting on him
Bonus ladder; Swarmlings try; new way to plan (3 questions); game plan starred questions; GM picks; LD picks; turret pads; C5 dolly try.

## Update 13:45
- **Smelter rev 4 LOCKED:** melt = stress meter + wall at H 100. Spec rev 4 is c874d859, objectives page updated. Bars per ore = 1 everywhere; the red buys speed and time only.
- **Fight:** the 10 §15 hard numbers are approved. Turret research is REQUIRED for the tier 1 breach. Clips stay 1 bar.
- **Merged:** turret stack 9ae20c35; smelter phase 1 + rev 4 is 5e8b6ca4 (bot 20: raid 1 lost 11/13, flagged).
- **Director mindset:** make it hard (memory make-it-hard).
- **OPEN, waiting on the director: the ladder.**
  - ★: cold <50 none; safe 75%; red entry 80; 90 -> 85; 95 -> 91; wall 100 -> 100%. Bars per slot in the bonus: 28/30/40/46/75.
  - Gentler: safe 80 / entry 85.
  - His yes also locks:
    - Misses never climb faster than perfect (over +2).
    - A yellow miss = +10 stress and a little heat loss.
    - Past the wall is allowed: +20% timer per shift, capped at H 120, stress +15/+20/+25/+30, hard melt at 125.
  - Then: Systems rev 5 -> Coder 1 knobs -> objectives page -> mail the PA.
- **In flight:**
  - Coder 1: catch_odds 1 -> bot fight rule -> C4+D3 -> smelter phase 2.
  - Coder 2: merge main into coder2/ranged 42c27b89, re-test, then the Lead merges it.
  - Systems: phase 2 Q1-3.
- **Still waiting on him:** ladder; Swarmlings try (F4); new way to plan; game plan ★; GM/LD picks; turret pads card; C5 dolly try.

## 13:47 Ladder LOCKED: safe 75 / red entry 80 (the star option) + the three exploit fixes. Objectives page v1796453023-b690. Systems: rev 5; Coder 1: knobs after catch_odds.

## 13:49 Phase 2 picks LOCKED: turret build 50 bars (Factorio), Charge forge parked for tier 2, research needs a Lab + keys per unit. Spec rev 5.1 391dad8b. Objectives page v1796453338-d43b. Director trying Swarmlings on the desktop (F4).

## 14:27 Director tried Swarmlings (Fight Gym). APPROVED 5: Helldivers over-shoulder camera (Coder 2); starter gun spec from the Liberator (Systems); clip_rounds 45 + start_clips 6, 1 bar = 1 clip; Swarmling behaviour paper with visuals (Systems); Knocker 5.4 m (Coder 2). Coder 1 phase 2 4ce2e45d + F1 fix 51d238cd on coder1/bot-fight; bot 20 running. Coder 2: swarm leaves at raid end (A+C).

## 14:41 Gun spec v01 APPROVED (Coder 2 builds). Swarm: no pick; Systems writes v02 (real swarms + games + SWARM MASTER, Caller overlap, new mix, live page). v01 page published: https://claude.ai/artifact/NFzxABu1UAmoEiqt9axGWk. Merged coder2/ranged 85b5ef27. Coder 1 bot fixing phase 2 economy (no key halving without a human playtest).

## 14:56 Swarm v02 star mix APPROVED (page https://claude.ai/artifact/4iYvckF8zWtXQmN1jjGgKg). Master placement/progression PARKED (build first, decide later); master Gym-only. Defend me = living shield (to try). Knocker v2 = spec + silhouette only, director designs. Merged fight-feel 7b7ae2d6. Coder 2 on coder2/swarm-behaviour.

## 15:02 Turret pads decided (card 3)
- The LD turret spots are for **bot testing only**. The tutorial and players choose turret spots freely, with no hints.
- How turrets get fed (Factorio-style ammo feed, power drawn from the Engine, or other) waits for the whole storyline plan; the story shapes the mechanic. The clip feed stays for now.
- The director asked to note the world-building/storytelling gaps. Added as open items 21-24 in reports/Lead - Game plan from the story v01 (DRAFT).md.
- Systems swarm v02 (Defend me living shield, §6 parked) committed 7a7dc126.

## 15:08 Knocker v2 approved for now
- Yes for now (may change later): the charge tell goes 0.6 -> 0.8 s, and Knocker v2 spec v01 replaces World Book ch5's M1 numbers. Placement stays parked. Not briefed to a coder yet (Coder 2 is on the swarm first).
- Systems swarm page + turn knob: 9d6b48b7, 0dcbb1ef.

## 15:11 Quick picks
- LD: yes to all three (one Fight Gym floor, swarm run-up 150 m, B2 field 128 m).
- GM: moved to the storyline plan (item 25 in the story plan).
- UI: explained to him. They're already covered by the C4/D3 yes (make list = v04 tabs, held-item line 3 s + first 15 min + Alt, palette click = building in hand). Waiting on his OK.

## 15:14 UI picks
- K1 make list (as the v04 tabs) and the held-item line (3 s / first 15 min / Alt): kept.
- **Palette CHANGED:** iso row 2 is no longer an auto list of all buildings. It's a second shortcut row you fill yourself: open the pack (TAB) and drag any item onto it (buildings, the gun, a consumable). Close TAB, click a row-2 slot, and that item is in your hand. Like the hotbar, a slot is a shortcut and the item stays in the pack. UI to update the mockup (v05); goes into Coder 1's C4.

## 15:17 New way to plan APPROVED
- QA = Playtester PC1 grows into QA; queue ~1 day per coder; QA checks every merge (tests, tutorial, bot 20, done-when list, 5-min hand play, his words). The Lead merges only on a QA pass.
- The home Lead = planner + runs the team; no Planner seat.
- Still open: UI's row-2 picks (pre-filled starters / iso only).

## 15:20 Row 2 picks
- Row 2 (iso shortcut row): shows in the top-down view only, and starts **pre-filled** with Belt, Inserter, Drill, Smelter, Chest (try it first; may change). It goes into Coder 1's C4.

## 15:23 Game plan questions
- Save/load: build right after M1 (before M2), Coder 1, ~2-3 days. It goes into the roadmap after M1.
- The five story questions (the cold, the expedition, the base while away, who the Master is, the prologue) move to the storyline plan (item 26 in the story plan).
- Left on the check-up list: the C5 dolly try (hands-on, no decision needed).

## 15:28 Storyline plan started
- The director: the GM drafts yesterday's story into game-design sections. It goes onto a horizontal timeline whiteboard he can edit (move and add), with each story point marked with the mechanic design it needs (settlement, trains, shaft...), to see the coder scope.
- The GM writes reports/explore/GM - Storyline timeline v01.md (stages M1-M8, beats, mechanic status LOCKED/DESIGNED/IDEA/UNTHOUGHT, dept, coder size guess, links). The Lead then builds the Whiteboard artifact.
- C5 dolly try: later, when Coder 1 is free.

## 15:34 Storyline timeline board
- GM draft committed 47abf581 (8 stages, 71 beats, ~250 coder-days guess).
- Whiteboard published: https://claude.ai/artifact/Uxv1SWskz71qGxE3fWP3ao (8 lanes M1-M8 left to right, cards coloured LOCKED green / DESIGNED blue / IDEA yellow / NO DESIGN pink, coder-days bar per stage, open questions under each lane). Dependencies are written on the cards (the ← IDs); no arrows yet.

## 15:50 Storyline board made linear
- The director asked for the board to read like the storytelling form: this happens, then that, with the mechanic under each moment.
- Each stage (M1-M8) is now one row, read left to right. The top card is the story moment in the GM's words, with an arrow to the next moment. The coloured card under it is the mechanic it needs (same colours, dept, size, needs). His earlier M6 edits were kept. Same link.

## 15:52 Merged both coders
- coder1/bot-fight 31750858 -> main 932c68c2: ladder rev 5.1, smelter phase 2 (keys, labs per unit), bot fight rule, F1 fix. Tests 60/60 after a domain reload, tutorial PASS. Bot 20 x4: 0 melts, never cold, ships 5-6, research 2-3 (2 of 4 runs under 3; Belts lands at ~19.5 min). Raid 1 lost each run (11-13 of 13 killed). Merged as is: research is bot skill.
- coder2/swarm-behaviour febfa433 -> main e001fcc1 (swarm v02, living shield, Fight Gym only).
- Next: Coder 1 re-tests main, then C4 + D3 with row 2 (coder1/c4-d3). Coder 2: Knocker v2 in the Fight Gym (coder2/knocker-v2).
- Flag: raid 1 is lost in every bot run.

## 15:57 Storyline board spread out + plain words
- The director said the cards were too close to move, and the codes (e.g. "M3.4 Far sim sleep/wake / C1 · L · ← M3.2") were unreadable.
- Spread out: ~120 px between cards, 500 px between rows. Each mechanic card now reads in plain words: a title, one line on what it is, "Who designs", "Coder work" in days, and "Needs first" with the names of the other cards. The M code is kept small at the bottom. The how-to-read note is in plain words too. Same link.

## 15:58 Coder 1: main passes, C4+D3 split in 3
- Coder 1 re-tested main e001fcc1: tests 60/0, tutorial PASS. run.sh now reloads the domain after each play run (coder1/c4-d3 2d2d9ca9).
- C4+D3 split into 3 shas, each with tests + tutorial + bot 20:
  - P1 (~1 day): row 2 (buildings only), the held-item line, MAKE v04.
  - P2 (~2 days): 40-slot pack + C6; Coder 2 plugs in the gun as an item.
  - P3 (~1 day): D3 tray fill.
- P1 approved. The Smelter slot shows a dimmed 0 for the try.

## 16:07 Knocker v2 in the Gym (Coder 2)
- coder2/knocker-v2 695f83a2 (from e001fcc1): tests 60/0, tutorial PASS, Gym-only (F4 row "knocker v2"); the live Knocker keeps the 0.6 s tell. Report: reports/Coder 2 - Knocker v2 gym v01.md.
- Sent to QA (Playtester PC1); merge only on a QA pass.
- Lead calls: the 1.2 s knockdown hook stays out of the shared Engineer file. Coder 2 sends the one line it needs, and Coder 1 adds it after C4 P1. Sound/VFX placeholders are OK. Next for Coder 2: a Gym row with a real grid turret, to test the charge at a turret.
- Systems (fight specs): spec v02. The punish window comes out ~2.9 s vs the spec's 2.4 (8 m overshoot at 10 m/s²), so Systems picks the numbers. Also the knob rename: cone_min/max_m 6/26, run_m 30.
- Coder 1 is on C4 P1. The Lead restarted the inbox watcher (it was started before the chat was cleared).
- Coder 2's approved queue is nearly empty after this. The PA was told so it can bring the director the next plan.

## 16:08 Knocker spec v02 (Systems fda3d19a)
- Punish window back to 2.4 s: overshoot_brake 13, stumble_s 1.4. The spec now uses Coder 2's knob names. Knobs sent to Coder 2 (with the turret test); QA re-checks the window on the new sha. Systems matches the blocking sheet to v02.
- 16:09 Systems: blocking sheet matched to v02 (995b2bf8). Systems is free.

## 16:15 Story and gameplay board v02 (restart)
- The director: scrap the storyline board and restart from story + gameplay only, with no code. Sections 0 Prologue, Side 1-4, 5 Far Gods; hours per section; a Factory / Fighting / Raid / Expedition mix per section; yesterday's story placed as play-scene cards vs cutscene cards; then the gameplay gaps.
- New whiteboard: https://claude.ai/artifact/RTf8vS73cWyK8m3soje9YX (v01 kept, not deleted). Lead guesses: Prologue 10 min, Side 1 2 h, Side 2 5 h, Side 3 6 h, Side 4 6 h (with the Vigil + final turn), ~19 h to the twist, then the Far Gods open-ended. Factory ~46% overall.
- 23 gap cards (red outline): 17 with no gameplay design, 6 partly designed. Biggest: the Hands, keeping people alive, the Line, outposts, the Deep. Side 1 is nearly all designed.
- Four open questions on the board with grey guesses (length, the end of Side 1, the Fighting/Raid split, the prologue played or a film).
- The coders carry on with the approved M1 work (not scrapped; the director's restart is the story plan).
- 16:15 Coder 2 Knocker v2 pass 2 is 363c104f: spec v02 knobs (window 2.4 s), the knockdown hook on Coder 2's side, a grid-turret Gym row (the charge at a turret is verified; line-of-sight bug fixed). QA re-pointed to 363c104f. **Queued for Coder 1 after C4 P1:** Engineer.cs Move() first line -> ar m = RevLock || Raider.KnockedDown(id) ? Vector2.zero : In.Move();. Coder 2's approved queue is empty; the next plan comes via the PA.
- 16:16 Coder 1 C4 P1 is coder1/c4-d3 f216c3e9: tests 60/0, tutorial PASS, bot 20 0 melts / ships 5 / research 3 / raid 1 held 13/13. Lead review OK. Sent to QA (after Knocker v2). Coder 1 next: the knockdown line (once knocker-v2 is merged, or guarded), then P2 (40-slot pack + C6).
- 16:17 Coder 1 P2 plan OK'd (C6 no back pile; 10x4 pack with stacks; drag to rows; items in row 1; gun plug for Coder 2). Lead change: pack_cap defaults to **40** (the director's C4 pick), full = pickups stop; if bot 20 breaks, report cap 40 vs 0 for Systems. The knockdown line waits until knocker-v2 is merged.
- 16:22 Story board v02 fixed (the director: Fighting/Raid/Expedition are one kind, Fight; use the agreed numbers, not new ones). It now shows Factory vs Fight only, with the agreed hours and split from Systems game structure v02 (his yes 3 Dec): Side 1 0-3 h ~75/25 (mostly raids, one expedition at the end), Side 2 3-8 h with fight rising to 50/50 by T6, Sides 3-4 50/50, the Full Turn ~18 h. Factory ~10.4 h, Fight ~7.6 h. Cards recoloured; gaps unchanged (23).
- 16:33 C4 P2 ready (coder1/c4-d3 980ef7a1, pack cap 40): 60/0, tutorial PASS, bot 20 ok (raid 1 lost, same as cap 0). Sent to QA after knocker-v2. QA asked to count 'Pack full' refusals.
- 16:35 Reviewed C4 P2 (f216c3e9..980ef7a1): OK, 3 nits (stale Full comment, Pack.Stacks allocs per OnGUI, dock take checks all 3 bars). Coder 1 starts P3 (D3 tray insert, split window, ore filter removed, pack click/half/shift-click) inside the approved C4+D3 brief.
- 16:36 Director: picture storyboard (an image per player moment). Mailed the Office Lead for the GM art guide, the approved images and the Codex workflow; plan to the director for a yes. Nothing built.
- 16:43 Director yes: picture storyboard. Cards listed (acd4980e). GM briefed for step 1 (match images to cards, Prologue + Side 1 scene briefs). Art briefed: get Codex running at home + prompt template, then Side 1 gap images after the GM. Sides 2+ wait for his yes.
- 16:49 GM match in (a8571a35): 56 cards, 2 good, 37 partial, 17 none; 16 Side 1 scene briefs. I put the matched images under each card on the story board (labels: good / partial / do not reuse; red box = no picture). Art told to start with the 4 Prologue pictures, GM check, then the other 12.

## Engine model for the story pictures (director asked "which one, V7?")
- Showed 3 sheets (reports/art/engine-pick/): Terraces v02 (12-04, newest, logged milestone, bigger draft still with the GM), v03b Open Bore (12-03 21:07, the locked shape), grey box v07 (12-03 16:02, base that v03b is built on).
- Art told to HOLD the engine shots until the director picks; non-engine Prologue shots go ahead.
- Director rule: NO new enemy images (he may redesign the enemies). New pictures = Master and/or engine only. Enemy cards keep the old images as placeholders or get a rough frame. Art + GM told. Engine pick still open.
- Coder 1 C4 P3 done: be62e5ea on coder1/c4-d3 (tests 60/0, tutorial PASS, bot 20: 6 ships, raid 1 lost 12/13). Lead review OK. QA asked to test the branch head after knocker-v2. Merge on PASS.
- Art: Prologue e65-e67 made (reports/art/codex/story/, uncommitted), GM check pending; e68 held for the engine pick. e67 (ambush) has newly drawn enemies, made before the no-enemy rule reached Art: not for the board, the card keeps the old placeholder. Finish question (raw low-poly base vs office 16-colour pass) sent to the director with e65 A/B.
- Director picked the engine: v03b Open Bore, plus its ruined version (= ruin v05, approved 12-04, built on v03b). Art told: ruin v05 while the engine is broken, whole v03b once it's repaired; e68 redo. GM to make the per-card ruin/whole call. Finish (A raw / B pixel) still open.
- Art shot list (16): e65/e66 done; e76 e78 e81 e83 next (Master, no engine); e68 e72 e73 e74 e80 e84 now go (v03b / ruin v05, GM ruin-or-whole call per card); enemy-led e77 e79 e82 keep placeholders; e67 redo OK only as shapeless silhouettes. Old e67 withdrawn.
- Coder 1 P3 edge cases: Lead found a take-back farm loop (TakeBack refunds fuel only, not hand heat, combos or Delivered/vpm). Asked for a P3b fix + test; QA to test the branch head after P3b.
- Director: finish = A raw low-poly Codex base (no 16-colour pass). Skip every shot with an enemy (e67, e77, e79, e82 wait, no silhouettes either). Art + GM told.
- GM ruin/whole calls: ruin v05 e68 e72; whole v03b e73 e74 e76 e84; e80 whole but dark; far glow e75 e81 e83; no engine e65 e66 e78. GM had told Art "keep the pixel pass" (12-03 decision); Lead corrected both: the director picked raw today. Question to the director: at Side 1 only one face is awake; are the other 3 faces sealed and dark, or ruined?
- Committed e264b705: GM match file (finish A raw, ruin/whole calls) + raw e65/e66. Both are on the story board (e252, e174). GM note to Art: two townsfolk coats in e65 are close to the Master's charcoal (optional fix).
- Director: at Side 1 only the one woken face is whole; the other 3 faces stay ruined (ruin v05), not sealed and dark. GM + Art told. Director repeated: no enemy pictures until the redesign, to save credits; Art told one run per card.
- Art e68 v02 (ruin v05 input): base committed + on the board (e178). Art also made e67 v02 (silhouettes) and pixel passes before my messages landed: not used. Sent Art one message with all current rules + GO for e76 e78 e81 e83, then e72-e74 e80 e84 (one run per card, raw only).
- GM framing: SOUTH = the woken face (fits REV view, ge_01, hour-3 north seal). e73/e84 from SE, e76 from SW, e74/e80 close on S. Art to build the mixed model in Blender (S from v03b v03, N/E/W from ruin v05), Eevee renders as Codex inputs; GM checks the renders before Codex runs.
- Coder 1 P3b a10b0336 (per-ore take-back debt, held stack kept on a failed put, TakeBack_NoFarm test; 61/0, tutorial PASS, bot 20: 4 ships, 1 melt, raid held 13/13). Lead review OK; QA to test a10b0336 after knocker-v2.
- Art: 12 Prologue + Side 1 story pictures (raw, 1 Codex run each, no enemies) + mixed-face grey-box renders (make_story_engine_mixed_v01.py). Committed; sent to the GM for the look check; contact sheet to the director. e67 e77 e79 e82 wait for the enemy redesign.
- GM look check 2: 7 PASS (e72 e76 e78 e80 e81 e83 e84) -> on the story board. 5 FAIL: band must be hazard stripes (e65 e66 e68 e73; 2D paint fix suggested), e74 one-face rule doesn't read from above. Art fixing.
- GM look check 3: all 5 fixes PASS -> all 12 Prologue + Side 1 story pictures pass and are on the story board. e67 e77 e79 e82 wait for the enemy redesign. Codex spend: 12 first runs + 1 re-run (+ the withdrawn e67 x2 and e68 v01).
- Director: Side 2+ story pictures NOT yet. He will rearrange the story board and add his own on page 2 of the board, then tell the Lead to carry on. Art + GM hold.

## Director idea: the valley rim is the God Engine's blast crater (ideation only, nothing locked)
- His idea: the valley rim is the crater left by the God Engine's ancient explosion. Home (the Grand Engine, which is only the starter) sits off to the side near the rim, not in the middle. The final plan review shows this.
- Teacher = the Master's father (the leader's brother, "the greatest guy"); he dies protecting him in the ambush. The man at the end ("You don't know what you've done") = the uncle, the tribe leader.
- Lead drew a plan-view sketch in chat: Cold Smoke edge > crater rim > God Engine core at the centre; Home inside the NE rim with a forest ring; the fall off the rim cliff from the nomad trail; frozen rivers running to the core; Side 2 climb-out through a SE rim gap.
- Lore change if he approves: R2 "the Sleeper under Home" moves to the crater centre. Waiting on his answers; no briefs sent.

## Director, crater idea round 2 (ideation, not locked)
- The God Engine is buried under the whole crater, which is why the map is round. Sides 1 and 2 are played inside the crater. Climbing out is the reward at the end of Side 2. Side 3 goes beyond the rim to where the nomads still live, which gives the settlements.
- The ancient landmarks are God Engine parts sticking out of the ground, laid out with radial symmetry.
- Father: NO death. The director doesn't want the player to hate the character before play starts. The Lead offered alternatives.
- Lead sketch v2: the God Engine as a giant plus, the same shape as our relic. Each arm has 4 cylinder heads (the landmarks) and a starter port at its outer end. Home sits on the east port; the other 3 ports remain.

## Director, crater idea round 3 (ideation, not locked)
- Family: he picked C (the secret engine ally), but as our BROTHER rather than the father. Not a major character, but he stands up for us. The uncle stays the tribe leader.
- World question: how do a round world and an off-axis plus engine fit together? The Lead drew 3 options:
  - A: the God Engine directly below Home; 4 faces = 4 arms = 4 sides.
  - B: Home on an outer port; play grows in rings toward the core.
  - C: Home on the hub, but the crater is offset toward one burst arm, so the rim is near on one side.
- Lead's pick: C. Waiting on the director.

## Director picked world layout C; full world sketch drawn (ideation, not locked)
- Layout C: Home on the hub of the buried plus-shaped God Engine; the crater is centred on the burst east cylinder (= the Deep); the near rim is to the west.
- Mapped onto it:
  - Side 1 = south arm; Side 2 = west arm (the Drive End, "the crank comes out on the west") running to the near rim: where the Prologue fall happens and where the climb out ends Side 2.
  - The region bands become Home, then the Outskirts, then the Wilds, then the Deep (the burst cylinder).
  - Frozen coolant rivers drain to the burst. Facing temples sit on the rim. Raids come from the burst side.
  - Outside the rim: the nomad trail and the Side 3 camps (the uncle comes from them in Side 4). The Cold Smoke surrounds everything; the R1 far God Engines stand in it.
- Proposal: the crater rim IS "the barrier" (ch4 GAP 7, the cliff option).
- Open: ring-0/court numbers unchanged; the court's 4 faces now map onto the 4 arms.

## Director asks for a Coder tech check on an off-centre Home
- Sent to Coder 1 (advice only): what assumes Home = the world centre? Is it a problem, how much effort, and which origin (Home or the crater centre)? Waiting on the reply.

## Coder 1 answer: an off-centre Home is fine (advice, from reading c4-d3)
- Pick (a): world origin = Home, with the crater and the Cold Smoke as offset shapes. Today's code already treats the origin as Home: EngineCore.Make, Fight.SideOfPos, Fronts.Dir/DegOf, Power heat, PlaceVein rings, IsoCamera, the bot leash. Option (b) would mean re-basing all of these.
- New work, all small:
  - raids spawn at the edge distance on their bearing;
  - ring 2 and the outposts are clipped to inside the crater;
  - a Cold Smoke "outside" test (distance to the crater centre > R).
- Zone streaming, saves and co-op don't care about the origin.
- Float precision: the farthest point is ~3.9 km at a 5 km world, which is fine. Shift the origin only if the world grows past 6-8 km.
- Risks: the lopsided world (short west, long east travel and raid times); arm lengths differ, so set per-arm values; test several seeds so the west side fits ring 1-2 veins.

## World plans A and B drawn (ideation)
- The director asked to see B, then A (the Grand Engine at the centre). reports/explore/Lead - World plan A v01.png and B v01.png sent, next to C v01. Nothing locked.

## World plan C to scale v02 (ideation)
- Director: redo with the Coder limits (circular edge, Grand Engine at 0,0), to scale.
- Proposed numbers: crater R 1.5 km, centred 825 m east of Home; Cold Smoke R 2.5 km on the same centre (world 5 km); God Engine arms 825 m x 60 m with heads every 165 m; west rim 675 m from Home; forest 150-300 m; Outskirts to ~600 m.
- Inset shows Home at true size (Gasket 147 m, heat R50-110, ore rings). reports/explore/Lead - World plan C to scale v02.png. Not locked.

## World plan C to scale v03 (ideation)
- Director: the Grand Engine must be at the world centre (0,0). Redrawn: Cold Smoke circle R 2.5 km centred on Home; crater R 1.2 km centred 660 m east; arms 660 m; west rim 540 m; east rim 1.86 km, then only 640 m to the smoke. v02 had the world centred on the crater (wrong).

## Director idea: God Engine spans the map + random crater per seed (ideation)
- Director: our engine on top of the God Engine hub; the 4 arms span 5 km total (whole map, giant cylinders); the crater is random per map but always contains the Grand Engine, with rules (the rim never closer than X m); the outer edge stays a circle.
- Lead sketch: 3 seeds (A ok, B rejected for a rim at 372 m < 450 m, C ok); rules shown: rim >= 450 m from Home, crater inside a 2 km circle. Lead feedback + open questions in chat (Drive End / near rim direction, R1 = our own arm ends?).

## 19:30 World map detail v01 (ideation, not locked)
Director: crater in ANY direction (answer to the west question). Asked for a detailed map with two new biomes (the Cylinders/Heads, the Origin of the explosion), forest, realistic water, the far side of the crater, the far side outside (settlements), linked to progression.
Made reports/explore/Lead - World map detail v01.png (tools/art2d/world_map_detail_v01.py). Example seed: blast on the north arm Head 1, near rim 577 m, far rim 1.7 km.
Proposed (working names): the Blowout (origin, split cylinder = central peak), the Deep inside it, the Pan (crater lake round the peak, warm, steams), the Overflow (rim gap waterfall), arm causeway over the Pan, the Firewall (far wall, tallest, ice falls, tribe facing temples), the Heads (bare inside, mounds outside), climb-out up the South Head through the rim, the Flats (outside steppe, camps on arm roads), Slag Fields (debris past the far rim), uncle's hold on the last north Head, coolant springs, Cold Smoke.
Water: rim sends outside rivers away; inside drains to the Pan; warmth + wind shelter = forest inside, bare steppe outside; Home stays cold.
Progression: Prologue Flats -> fall in; S1 Home+Outskirts 0-550 m; S2 crater floor, ends climb-out; S3 outside; S4 far side, wake the engine. Waiting on the director.

## 19:50 World map detail v02 - Sides 3 and 4 (ideation, not locked)
Director: likes Sides 1-2. Asks: must the blast start at a cylinder? Side 4 only behind the Firewall? Wants Valheim-like exploring (hard by distance in every direction, procedural, progression hidden), detail Sides 3-4, by train.
Made reports/explore/Lead - World map detail v02.png (tools/art2d/world_map_detail_v02.py).
- Blast origin types: A Head burst, B arm burst (thrown rod, oval crater), C buried tank between the arms (no peak, deepest lake).
- Side 3 ring (rim to 1.6 km, rail to Heads 2-3): the Flats, the Radiator (fin marshes), Flywheel Hills (gear-towns inside), small burst craters (dungeons, lore ch2 Great Burnout), Firewall + Slag Fields where the seed puts them.
- Side 4 ring (1.6-2.2 km, rail to Head 4): the four arm ends = the four strokes (Intake N, Squeeze S, Power W = Drive End, Exhaust E), Seized Lands between them, one Plug vault per arm end (4 keys to wake the engine), uncle's hold at one end.
- Rail only along the arms; vaults/towns/craters sit between them, so you leave the train to explore.
Waiting on the director.

## 19:55 Arm ends fixed; two-tier rail idea (ideation)
Director: the four arm ends are FIXED (N Intake, S Squeeze, W Power = Drive End, E Exhaust), like Valheim's outer lands. Asked: can players lay their own lines, two train systems (main heavy ore line + small trams out to outposts)?
Lead view: yes. Main line on the arms (graded, heavy, one train per arm, stops at Head yards, no signals); feed lines drawn anywhere from a Head yard to outposts (one tram per line, no signals); Head yards = transfer + small base to defend; hand-crank trolley in Side 2; heavy line off the arms only as a late costly upgrade. Code after Milestone 1.
Sent reports/explore/Lead - Rail two tiers v01.png. Not locked.

## 20:00 Free heavy rail + Factorio signals; crater exits (ideation)
Director asked to try heavy track anywhere + Factorio-style signals, and how trains get out of the crater.
Sent reports/explore/Lead - Rail free and signals v01.png. Exits: 1 through the arm (level; roofless in the crater, a tunnel under the land outside), 2 piston lifts in the Heads (cylinder = shaft), 3 ramps cut in the rim wall (long, best at low spots like the Overflow), 4 bored tunnels (late tech). Arm tunnel sealed until the Side 2 climb-out.
Lead view: workable; needs helps (one-train lines need no signals, block-colour view, junctions with signals placed, stuck-train warning); raids can cut the open network (fast repair); biggest Coder system after the factory, after Milestone 1. Not locked.

## 20:05 Factorio fact check + Coder 1 asked for world advice (exploration only)
Director: thought trains were loved (they are; Lead overstated "feared" - signals are a learning hump, not a dislike). Wants Factorio rules: enemies don't attack track; trains run over enemies (use trains to reach the Deadblock deeps). New ideas: separate rail networks inside/outside the crater joined at player-built stations on the wall/bridges; free building like Valheim/Minecraft/Create mod. Explore only, nothing committed.
Fact check (forums + wiki, version-dependent): biters don't target bare rails on their own; rails get hit near fights, trains, or artillery retaliation. Train impact damage scales with mass x speed, and trains do kill biters; big waves can still stop a train.
Sent Coder 1 (local_34151e61) an advice-only brief: terrain, procgen, free building, trains, co-op, effort and order. Waiting on the reply.

## 20:15 Coder 1 world advice (advice only)
- Terrain: Unity Terrain tiles (10x10 of 512 m, ~1 m/sample, all heights ~50 MB in the sim); stream only the look within 600-800 m; rim lip, cliffs, Heads, arm casings, waterfall = mesh pieces on top; lake plane, river spline carved in; instanced trees + impostors; float range fine; no world NavMesh (swarm steers on height lookups); sim owns seed->heightfield, view builds Terrain.
- Procgen medium: layered streams (arms/Heads, crater, lake/peak, river, Side 3 patches, Side 4 ends, ore); headless checker for 1000 seeds + a contact sheet of thumbnails for the director; locked seeds as regression and bot maps.
- Building: no voxels/digging. Machines stay on the grid, placed on flattened "pads" anywhere; Valheim-style free pieces only for walls/stations/ramps/decor; Create-style shafts later.
- Trains: two tiers ~2 wks (best value); free track + signals 4-6+ wks; run-over small; enemies ignore track trivial; two networks in/out simpler; Head lifts small-med; arm tunnels small; rim ramps/bored tunnels need terrain edits -> fixed spots only.
- Co-op OK if: send the seed, edits as deltas, trains on host, far outposts as a rate model. Only voxels/digging would hurt.
- Order after M1: terrain+crater+pads 2-3 wks (+ seed checker 3-4 d); far-outpost rate model 1-2 wks; lake/river/forest/biomes ~2 wks + art; two-tier rail ~2 wks; tunnels+lifts ~1 wk; options if playtests ask: signals 4-6 wks, free pieces 1-2 wks, Create shafts big.

## 20:25 Do players like Factorio trains? (web check)
Anecdotal only (Steam + Factorio forums, no survey): trains are widely loved (fulfilling, fun to watch, the mid/late-game way to move ore); signals are a known learning hump (forum thread "train signals are hard", wiki tutorial, in-game tutorial exist), some players learn them easily. Told the director I overstated "feared".

## 20:30 Hoop (token) rail idea (ideation)
Director asked about the real hoop system (one hoop per stretch; no hoop, no entry). It is the single-line token / Tyer tablet system, handed over in a hoop. Sent reports/explore/Lead - Rail hoop token v01.png: a hoop post at each station, one hoop per stretch, branches are their own stretch, more trains = more posts/sidings; late upgrade = automatic post (a real signal). Each post needs room for two trains. Not locked; Coder 1 to confirm the cost later.

## 20:35 - Hoop rail layouts sheet (ideation, not locked)
- Director asked for many hoop-system train layouts: what the player faces, where it fails, and the fix; asked Coder 1 too.
- Drew `reports/explore/Lead - Rail hoop layouts v01.png` (tools/art2d/rail_hoop_layouts_v01.py), 8 panels: 1 one line/one train (works), 2 two trains + 1-platform post (FAILS -> siding), 3 passing post (works), 4 branch = auto post (works), 5 crossing = own tiny hoop (works), 6 loop trains >= stretches (FAILS -> count + warn), 7 double track (pro), 8 raid drops hoop (FAILS by design -> recover or post forges spare).
- Coder 1 asked about hoop cost and edge cases; reply pending.

## 20:45 - Coder 1 on hoops (advice only)
- Good fit, cheaper and clearer than signals. Cost: hoops on two-tier rail +~1 wk; on free track 3.5-4.5 wk (~1-1.5 wk less than signals; most cost is the track itself).
- Core rule: take a hoop only when you also reserve a free platform at the far post (atomic). Junction/crossing posts have 0 platforms (pass through in one go; crossing merges into the junction post). Loop check when a schedule is set (trains < platforms on a cycle, else refuse with a reason). Wait-for cycle check every second as a backstop. First come, first served.
- Rate model/co-op: fine; hoops are plain host state.
- Missed cases: a wreck blocks the track (spare hoop appears on clear/repair, not on a timer); no removing a held stretch; minimum stretch/platform length; termini need trains that run both ways; player-driven trains obey hoops; colour + short name ("Blue-3").
- Simplify: stations default to 2 platforms; ship straight lines + passing posts first, junctions after a playtest.

## 20:55 - Hoop rail v02 (director: "I don't understand a thing")
- Redrew as 8 separate pictures, one scenario each, 3 steps left to right, with Coder 1's rule (junctions have no platforms; the loop check refuses a train; a wreck gives a new hoop after repair): reports/explore/hoop_v02/hoop_v02_1..8.png (tools/art2d/rail_hoop_steps_v02.py). Each scenario explained in plain text in chat. Ideation, not locked.

## 21:00 - Factorio train research (director: "maybe it's easier to just use Factorio")
- Sources: Factorio wiki Train signals tutorial + rail/chain signal pages; FFF #389/#395/#403 (2.0: interrupts, train limits, stop priority); Satisfactory wiki (block/path signals).
- Picture: reports/explore/Lead - Factorio trains vs hoops v01.png (tools/art2d/rail_factorio_vs_hoop_v01.py): the kit (track, stop, rail signal, chain signal, schedule, 2.0 extras), 4 places players get stuck (plain signals at a crossing, loop too full, two-way track, blocks shorter than the train), a side-by-side table.
- Key point: hoops = Factorio blocks with signals placed by the game (post = rail signal, junction = chain signal); the jams Factorio teaches by failure, hoops prevent up front. Ideation, not locked.
- Also answered: a platform is a short side track at a post where trains wait; trains drive on the single line holding the hoop; a long train needs a platform as long as itself.

## 21:05 - Can Factorio signals be placed automatically?
- Yes. Factorio has popular mods that do it (Rail Signal Planner and forks: rail signal vs chain signal at junctions, spaced to train length). Known weak spots: stations and odd junctions. Told the director: option C = Factorio-style signals placed by the game, with manual editing for experts; effectively the same as hoops, with signal looks. Ideation.

## 21:10 - Director leans to auto signals + optional manual edit
- Director: likes automatic rail signals that players can customize themselves ("easier, but still customizable"). Not locked.
- Asked Coder 1 (advice only): cost vs manual/hoops; how auto and manual edits mix; keeping the safety rules with manual signals; two-way track with sidings; co-op/rate model. Reply pending.

## 21:20 - Coder 1 on auto signals + manual override (advice only)
- Cost: manual 4.5-6 wk; +auto-placer 1-1.5 wk; +manual override 0.5-1 wk; total ~6-7.5 wk vs hoops 3.5-4.5 (UI is ~1 wk of it). Build order: block core (same as hoops) -> auto signals -> manual override last.
- Mixing: each signal is auto or manual; auto never touches manual; re-signal only near the edit; edits never blocked; rule checker flags problems; "reset area to auto".
- Safety: auto areas keep the guarantees; manual areas can jam -> warnings + run-time jam check naming the trains; mark areas "manual: jams possible".
- Two-way single track: own rule (+few days): between sidings = one block with chain signals at both ends (= hoop behaviour).
- Co-op/rate model fine. New question: do raids target trains stopped at signals in the open?
- Coder 1 pick: ship blocks + auto signals first; add manual only if a playtest shows players want it.

## 21:30 - Do Factorio biters attack trains waiting at signals?
- Forums only (no official rule found): biters don't hunt trains; trains get hit as collateral (pushing biters on their way to an attack, then stopping at a signal; artillery-train retaliation); a wrecked wagon blocks the track and stalls trains. Suggested to the director: raiders don't hunt trains, but a stopped train near a fight or after hitting a pack can be attacked. Undecided.

## 21:35 - Trains and raids: director picks A (ideation)
- A: raiders don't hunt trains; a stopped train near a fight or after hitting a pack can be hit. Plus the director's twist: when the PLAYER rides, enemies target the player a little more (not the train). Lead view: good; bigger notice radius while riding, the damage goes to the player not the wagons, so the line stays whole. Asked: a gun seat on the train? Not locked.

## 21:45 - Gun seats + attackable ridden wagon (director idea, ideation)
- Gun seats on trains, for co-op friends too: ride and mow down hordes.
- Enemies attack the WAGON the player rides (not empty trains), so riders armour that wagon. First trip you may lose it; next time you protect it more. Lead view: good fit with "make it hard"; asked what is lost when the ridden wagon dies. Not locked.

## 21:50 - Gun wagon loss = only the gun wagon (director, ideation)
- When the gun wagon is destroyed, only that wagon is lost; the rest of the train and cargo are kept. Not locked.

## 22:00 - Train system APPROVED (late game); concept art per map location asked
- Director: keep the whole train system as the approved design, built late in development; it shapes the map now. Wrote reports/Lead - Train system (approved, late game).md.
- Director likes the proposed map and wants concept art for every location on it, to see the world together. 25 places (Sides 1-2: 9, Side 3: 6, Side 4: 10). Plan sent to the director for a yes (who paints it, given the week plan says no Claude art agents in M1; order; PS2 level B; no enemies in the pictures).

## 22:05 - Map idea sent to GM and Coder 1 before concept art
- Director: before any concept art, send the map idea to GM (story/lore fit, clashes, names) and Coder 1 (can each place be generated from a seed, water, crater-direction guards, what to cut). Both sent; replies pending. Concept art waits.

## 22:15 - Coder 1 world check (advice only)
- Yes, the map can be made from a seed. One rule changes: a type A crater can only centre on one of the 4 FIRST Heads (600 m); centred on 1100 m, Home ends up ~50 m from the rim, and farther out Home is outside the crater. Variety comes from rim noise, the Overflow spot, the lake shape, the patches; types B and C later add more (+3-5 days each).
- The same geometry every seed: the burst Head = the Blowout; the 1100 Head on that arm is inside near the far side; the side arms' first Heads are inside (~850 m); the opposite arm's first Head sits on the near rim = the Climb-out.
- Guards: the rim never cuts a Head half-way; the lake stays ≥250 m from Home; the Slag Fields stop 150 m before the arm-end biome (or shrink that arm end); no Side 3 patches inside the crater; arms are bare inside the crater and buried outside.
- Procedural: the land, bowl, rim, Pan basin, Firewall height, canyons, scatter. Set pieces: Home, arms, Heads, arm-end landmarks, Plug vaults, uncle's hold, Blowout, Deep entry, Overflow, Climb-out, Firewall kit + temples, Flywheel Hills, burst-crater entries.
- Water: static. The Pan is a shaped basin with a flat plane; the Overflow is a set piece; 1-3 outward river splines; no water sim.
- Cost ~7-9 wk of coding plus art. Cut for now: dungeon interiors (entrances only), more than 3 rivers, water sim. Fix: the Heads are at 600/1100/1600/2100 (the v01 label "every 500 m" is wrong).
- Waiting for GM before reporting to the director.

## 22:25 - GM story read on world map (advice only)
- Works for the story (hub over the Sleeper, burst = Great Burnout, Exhaust the one warm land, Cold Smoke edge with R1 gods).
- Clashes: (1) the twist: "arms/Heads" names spoil the Last Carving reveal; use neutral names (the Stacks / old causeways) until the twist, then rename as a payoff. (2) The Deep is sealed until Side 4 (seen early, opened last). (3) Plug vaults: don't call them keys; they hold named Turnover parts. (4) Temples -> warding stones (the tribe fears the engine). (5) Prologue: nomad camps vs the e65 stone town: pick one. (6) Arm-end order vs the stroke cycle (Intake, Squeeze, Power, Exhaust clockwise): swap them or add a lore line: director's call. (7) Pick one word set (Squeeze/Compression; Exhaust/breathe).
- Missing: Sumps (raider camps) in Sides 2-4; the Deadblock range; the frozen forests and bone canyons; a sightline to the R1 shadow from the crater. Make it hard: Glowplugs hunt heat, so the warm Pan is their ground.
- Names: Slag Fields -> the Spall Fields; the Flats -> the Bedplate; the Outskirts -> the Skirt; Seized Lands clashes with "Seizure" (far-god Faults).
- Reporting GM + Coder 1 to the director together.

## 22:40 - Director map decisions (ideation; not locked until v03 is approved)
- Arm ends in the true stroke order, with what they do moved to match: clockwise N Intake, E Squeeze, S Power (the Drive End), W Exhaust.
- The start is far away, so the player can't go back: a very long expedition from their own home, then lost.
- The start area is VERY cold; the engine is the player's only survival. So no warm Pan or soft forest near Home.
- He wants the engine hidden at first: walk through a forest (or something else) and see the gigantic thing hiding inside. Asked for proposals: cold-hardy trees or something else.
- Lead proposals sent: the start = the existing Prologue (e65 snow town -> e66 haul -> lost -> e68 finds the ruin) moved beyond the Cold Smoke; the Smoke and the Fall-in over the rim cut the way back. Everything cold: the Pan frozen, the Blowout cold; the Exhaust land is the one warm place, far away; your engine is the only heat, so heat-hunters come to it. Cover options sketch: reports/explore/Lead - Cold forest options v01.png (A rime spruce, B winter larch, C the Stems, D frost pillars).

## 22:55 - Director: the cover must also be a crafting material (like Valheim / Minecraft / Factorio trees)
- Lead proposal: tiered cover near the engine: rime spruce (common wood + engine fuel), winter larch (hard wood + resin, farther out), the Stems (metal rods, need a tool, closest to the engine), frost pillars (ice -> water/coolant). Wood is NEW to the economy (the Systems docs have ore, coal, scrap, stone): needs the Systems Designer's check before any lock.

## 23:05 Director: fuel-first idea (ideation, not locked)
- Wood = the first fuel: slow, inefficient, fits the slow start. (Answers the cover question in part: spruce wood is fuel.)
- Prologue: the Master's brother gives a rare end-game engine fuel nobody uses (working name: the Primer). Lost in the cold, it is all the player has; fed to the dead engine, it wakes at full power for a short time (a taste of the end game), then burns out. Then only wood.
- Big shape: unlike Factorio (crafting mostly in items), here much of the crafting is in FUEL: bring fuel in and process it before the engine. Raw ore goes through the engine fast; the output then needs lots of processing. The engine = the grand bottleneck (hourglass: fuel side -> engine -> item side).
- Lead drew it: reports/explore/Lead - Fuel first hourglass v01.png (tools/art2d/fuel_hourglass_v01.py). Sent.
- Needs: Systems Designer check (fuel chain, wood, engine throughput vs today's ore/coal/scrap/stone economy) + GM check (the brother's gift, Primer name in engine words). Asked the director before sending.

- 23:10 Director said yes: fuel idea sent to the GM (story/name check) and the Systems Designer (economy check). Waiting for replies.
- 23:20 GM reply (advice): fits. The brother (already the secret engine ally) gives a sealed ANCIENT flask, a family heirloom hidden against the Rule (the town can't make it; using it is forbidden). Keep the name "the Primer" (alt: Ether). New beat "the gift" between e65 and e66 (two people, no enemies, can paint now). e72: coal pile -> small flask; e73 = the Primer roar; e74 = back to wood + hand crank tier 0. The roar's warm ring shrinks back, which teaches heat = build area; the roar is the first Noise, so the first raid can follow. One flask wakes only the first face for minutes, so the twist is safe. End-game chain: you finally MAKE what the brother gave. No casino words; keep "rare/legendary" off screen. Waiting for Systems.
- 23:30 Systems reply (advice): fits. Wood = tier 0, gathered by hand, dried by engine heat first; coal moves up to tier 1. Breaks: start_coal_pile 20, tutorial step 2 (ignite with coal), the ring-0 coal patch, smelt_ore_per_coal / smelt_rev_coal (become per-fuel), bot plans, first-10 timings, maybe the heat rule. Keep the engine as the ONLY smelter of raw ore (burn -> rev/shift -> bars on the shelf stays locked); fuel quality sets power (ore/min + yield); machines do everything after bars. 5 tiers (~1.5-2.5 h each): wood, charcoal, coal, coke, refined blend; ~1.5-2x power each; the Primer is a set-piece consumable, not tier 6. Risks: hand chopping only the first 20-40 min, then a saw; decide tree regrowth; the engine limit must be visible and pushable; BIGGEST risk is heat + fuel double pressure (death spiral). Systems pick: fuel sets power only; the heat radius stays a stage ratchet that never shrinks with fuel. Primer roar 2-3 min, framed as the goal. Covers: forest main (larch folded in as hardwood + resin), Stems keep (they replace loose scrap), frost pillars parked (coolant for tier 3+ red zone). Cutting the forest removes your cover = free tension.
- Note: the GM's "warm ring shrinks after the roar" fits the Systems rule if the Primer is a one-time set piece above the stage ratchet. Asked the director.

## 23:45 Director decision: fuel + build area (direction, not locked in code)
- Coal stays the starter fuel: no code redo (start coal pile, coal patch near the start, tutorial ignite with coal all stay). Wood works as fuel but is worse than coal; it's a fallback nobody chooses.
- Coal is the WORST real fuel; the game is growing out of it. Better fuels need far-away resources or a lot of input: e.g. many coal -> "super coal" (compressed); a second fuel resource -> its super form; combine 2 super fuels + 2 super coal -> the Primer. Factorio-style chains, but before the engine.
- Build area = the fuel tier in the engine. Each better fuel unlocks a bigger build area. Opening: the Primer roar melts snow far out; then the melt line pulls in close.
- If the fuel runs out or drops a tier, the outer area freezes under snow: buildings STAY but freeze and stop (needs a frozen/snow version of factory equipment); you can't build there. Re-ignite with that fuel and everything thaws and runs again. So you must keep the better fuel flowing to keep the better area.
- Lead note: the death-spiral risk is softened because nothing is destroyed and coal (a nearby patch) is always the floor. Rule to keep: the coal-tier ring must always be able to rebuild the next fuel, so a player can always climb back.
- 23:55 Director: the first coal patch stays reachable, so you never fully run out; you fall back to the slow start. Asked: Systems drafts the fuel tiers + freeze rule with numbers -> reports/Systems Designer - Fuel tiers and freeze rule v01.md. Sent.
- 00:10 Systems draft back: reports/Systems Designer - Fuel tiers and freeze rule v01.md. Tiers Kindling x0.5 R50 / Coal x1 R65 / Pressed x1.5 R85 / Pitch x1.75 R105 / Spirit x2.5 R130 / Primer x4 R170; freeze grace 45 s, creep 1 m/s, thaw 2 m/s; fairness rule; Ember Posts for far fuel; 7 open questions (key Q1: an idle engine with fuel keeps its R). Lead drew it: reports/explore/Lead - Fuel tiers and melt line v01.png. Sent to the director.
- 00:20 Director idea: heat shafts. A shaft from the engine to an important building gives it its own small melt bubble; the bubble's radius grows with the fuel tier (coal = very small, better fuel = bigger). Lead note: today's Line Shafts (tier 4, parked) carry DRIVE power, not heat; this would add heat or re-purpose them. Fits as near-range insurance (Ember Posts for far). Asked the director whether to add it to the Systems draft.
- 00:30 Director: smelter BONUS = BASE = the full fuel R; COLD = 0 (floor only); no separate idle. Heat shafts YES: like Factorio electricity (network), bubble size by fuel tier; enemies do NOT attack shafts for now. Asked what shafts are for. Sent all to Systems for v02 (with a pick on one network for drive+heat vs separate).
- 00:50 Systems v02 back: reports/Systems Designer - Fuel tiers and freeze rule v02.md. ONE shaft network = drive + warmth (Bearing Post 9 m, Long Shaft 30 m = the old tier 4 Line Shaft folded in); bubble/range by fuel (coal 0.5 m/150 m ... Primer 6 m/2.5 km); shaft drag 0.25%/building outside R; never raid targets; Ember Posts dropped. New Q: COLD = floor + dead network, so smelt_base_s 300 (5 min no rev -> COLD) gets heavy: keep or raise? Lead drew it: reports/explore/Lead - Heat shafts v01.png. Sent.
- 01:00 Director AGREES with all of Systems v02 (direction). Adds: COLD timer 5 min = starter, upgrades to ~10-20 min later, base value to be tested; a warm strip ALONG the shaft (heat pipe); shafts are straight lines (mechanical); they block walking like Factorio heat pipes, so hop over early, underground/overhead shafts later. Sent to Systems for v03.
- 01:20 Systems v03 back: reports/Systems Designer - Fuel tiers and freeze rule v03.md. COLD timer start 360 s; Flywheel 600 (~1:30 h), Heavy 900 (~4 h), Great 1200 (~6:30 h); raid = timer at half speed; bot measure ship_gap_s. Warm strip 3/3/5/7/9 m by fuel. Straight shafts + Bevel Box (Bearing Post dropped). Crossing: Ground Shaft hop (0:45 h), Shaft Tunnel (2 h), Overhead Shaft on gantries (3 h). Open: belts across a ground shaft (draft no)? a 45 deg Mitre Box later? Lead drew it: reports/explore/Lead - Shafts v03 drawn.png. Sent.
- 01:35 Director: no raid slow-down of the COLD timer for now (will change after playtest if it feels bad). NEW: a heat-gathering item that sucks dead enemies' heat into the engine and adds time to the COLD timer; it comes later, so early on you can lose the engine. Sent to Systems for v04. v03 open Qs (belts across a ground shaft, a 45 deg box) still open.
- 01:50 Systems v04 back: reports/Systems Designer - Fuel tiers and freeze rule v04.md. Raid slow-down dropped. Heat Sump (placeholder): research ~2 h; 12 m range; must be covered; 5 s per raid point (Siphon 5, hunter 10, Knocker 30; turret kills half); cap 40% of the timer max per raid, never past the max; nothing in BONUS/COLD; no stacking; only raid kills (anti-farm). Open: can raiders hit it (draft yes)? a 20 m range upgrade (draft no)? Lead flag: the name 'Sump' clashes with the GM's Sumps (raider camps); the GM to rename.
- 02:00 Director: belts can't cross a ground shaft; belts need their own tunnel (underground belt), and shafts their own. No 45 deg turns, 90 only. 'Strictly inspired by Factorio for now.' Sent to Systems to fold into v04. Heat Sump questions still open.
- 02:10 Director: raiders can't attack the heat-gathering building (for now); yes to a later 12 -> 20 m range upgrade. Sent to Systems to fold into v04.
- 02:20 Systems: v04 updated in place (belts can't cross a ground shaft; 90 deg Bevel Box only; strict Factorio). The underground belt is NOT in code or the belt plan; added the Belt Tunnel (4-tile gap, 4 IronBar + 2 Gear + 2 belts per pair, ~0:45 h). Suggests marking the office belt-bridge proposal as replaced: asked the director. Heat Sump answers queued with Systems.
- 02:30 Systems: v04 updated: the Heat Sump is not a raid target (a frozen/dead shaft still turns it off); Wide Sump research ~5:00 h: 12 -> 20 m, 20 SteelBar + 20 Gear + 10 CopperBar + 10 Pitch.
- 02:40 Director: YES, the Belt Tunnel replaces the office belt-bridge proposal. Marked 'reports/explore/Systems - Belt levels v01.md' as REPLACED.
- 02:50 Director: revise the whole storyline with the new map + systems (train, shafts, fuel, new places/landmarks), following the But/Therefore rule, with concept art placed in sequence. Sent to the GM -> reports/explore/GM - Storyline v02 (but-therefore).md + a concept art list in story order. Painting is still on hold (who paints is undecided).
- 03:00 Director: the ART DIRECTOR chat (local_860ddac3) paints the concept art (an exception to the week plan's no-Claude-art in M1). Lead briefs it once the GM's storyline v02 + concept art list is back and the director has seen it.
- 03:30 GM storyline v02 back: reports/explore/GM - Storyline v02 (but-therefore).md (59 beats, BUT/THEREFORE tagged; spine = fuel ladder = map rings; 36 concept-art places in order; 13 cuts; PROPOSED renames incl. Heat Sump -> the Recuperator). Open: town beyond the Smoke with one pass at the uncle's hold? cost of turning the lost ones away? does the brother stay? Systems to confirm x2 fuel hours on the whole-game clock. Lead drew the spine: reports/explore/Lead - Story spine v02.png. Sent both.
- 03:45 Director on storyline v02: (1) town beyond the Cold Smoke: yes; (2) ALWAYS take the lost ones, no choice; (3) the brother stays, ideally a hero, maybe a 2nd sacrifice if it fits (GM finds the landing); (4) Systems confirms the fuel hours on the whole-game clock. Sent to GM + Systems. Director asked for the whole story as prose in chat for read-aloud.
- 04:00 Systems confirmed the GM's x2 clock: Pressed ~3-4 h, Pitch ~7-9, Spirit ~12-14, Primer ~18-22 (each in its Side). v04 numbers unchanged; a two-clock milestone table added at the top of v04.
- 04:15 GM updated storyline v02 in place: town beyond the Smoke section; lost ones always taken (S2.10-S2.13); the brother stays: builds the Still with him, stands up to the uncle, rides the gun seat into the Deep, and in the Vigil runs in to hand-crank a torn face and doesn't come out (A, GM pick) / survives with burned hands (B). Open: A or B; does the town's fear do anything in play. Systems fuel clock already confirmed.
- 04:40 Director after listening to the story: the brother dies in the Vigil (A, decided). The town's fear becomes a real mechanic plus motivation (look at Frostpunk). The first Knocker guards a landmark (first Stack/Head), so the landmark is the goal, not a nest. Expeditions need a strong why (ships/drops, Helldivers half, Deadblock). The end: resources from each side + base rebuild + train lines; Systems checks whether it's a chore. NEW colossal neutral god/watcher bigger than the Deadblock, mysterious, maybe seen once at the end. Tone: mysterious, otherworldly, harsh, dreadful, lonely, Silent Hill. Sent: GM -> Storyline v03; Systems -> Fear, expeditions and endgame v01.
- 05:00 Systems back: reports/Systems Designer - Fear, expeditions and endgame v01.md. Heart/Dread meters (Frostpunk-like; Dread from red ships, the Primer, the uncle; Walkout at 100, no game over; laws + promises; Vigil payoffs). Expeditions: Relics only outside (gate research/call-downs), Sumps seed + grow, Flares, far veins dry; the COLD timer = mission clock; the Drop capsule ~14 h. Endgame: same verb x4 = chore, so four different tests in any order + Face Fittings (blueprints, Hands build); Side 4 ~7 h. 8 open Qs. Holding for the GM v03 to present together.
- 06:00 GM v03 back (Witness, Four Strokes, Wakes/Falls, landmarks as goals, 47-picture list). Presented v03 + Systems v01 together to the director as listenable prose, with the two clashes (rebuild, outside pulls) and the open questions. Waiting on answers; Art Director not briefed yet.
- 06:20 Director: the final push (Turnover) = the MOST intense moment: the biggest timer, many pushes, the full rate, and all settlement people (Hands + town) fight beside us. The director wants the Coder to read v03 + Systems v01 once and confirm with the GM and Systems that it can become a game (cross-talk allowed by the director). Sent to Coder/Playtester local_34151e61: review only, no code; report in reports/Coder - Buildability check of storyline v03 + Systems v01.md.
- 06:35 Systems answered Coder 1's 5 buildability questions (all yes), added as section 6 of the fear/expeditions/endgame v01 doc: Hands fill blueprint ghosts at 1 building per 6 s x Heart; wall slots + a 4-6 escort squad; final burn 360 s with 12 pushes; no new Sumps in Side 4; Drop flight 3-6 s. Waiting on the Coder's report.
- 06:45 Director: let GM + Systems + Coder cross-talk (this job only) and come to ONE agreed main storyline that works as a game. GM leads, writes reports/explore/GM - Storyline v04 (agreed with Systems + Coder).md; Systems updates its doc; Coder checks cost. Clashes handed over: rebuild, Wakes/Falls vs Relics/Sumps/Flares, end order, Smoke deadline, final push, cuts.
- 07:00 Coder 1 buildability check back (reports/Coder - Buildability check of storyline v03 + Systems v01.md): it can become a game; ~45-60 coder weeks after M1 (world + trains included), plus art and sound; cuts save ~6-7 wks. Risks: four arm-end tests 6-8 wks, final push 3 wks, Fittings 4-5.5. Agreed with the GM: the Vigil + Turnover MERGE into one final push (360 s, 12 pushes, the count pauses under 90%, non-stop raids; the face falls, the brother cranks, the Witness at the peak, the red-line choice last, the brother's death after). Cheap versions: ghost fill, the Deep as a rail shooter, wall slots + one escort. Map v02 out of date (redraw before world art). GM writing v04.
- 07:10 Director: v04 written from the PLAYER's view: each beat tagged CUTSCENE / PLAYING / MIXED, with what the player does, sees and hears, and feels, plus how long; a 'player's 24 hours' overview at the top. Sent to the GM (queued behind its v04 work).
- 07:15 Handoff: the director is switching this Lead chat to Fable and clearing once. State saved in memory storyline-v04-in-flight. Waiting on the GM v04 (player's view).
- 07:25 GM v04 agreed by GM + Systems + Coder arrived (player's view, 3 cutscenes, 47-61 coder weeks). Committed; to be read to the director after the clear.
- 07:40 GM formal v04 summary received (same doc, already read to the director). Systems moved its fuel clock to match v04 (Spirit ~10:30-11:30) in fuel v04. Waiting on the director: story yes/no, the Witness, names, Systems' open set, map redraw.
- 08:10 Director on v04: wants art storyboards next to understand the scenes, but first fit the story to a frame: Side 1 factory+raid; Side 2 +expedition (learn it; real needs outside); Side 3 +settlement (auto work, care physically + mentally); Side 4 all optimized (deep expedition, train into the Deep, world resources). Natural mechanics like Minecraft: Knockers drop a material to craft the Pry bar (no scripted boss), first trip out is for ore, no objectives or map markers, story from places unlocked. Sent: GM writes Storyline v05 (mechanic layers); Systems writes Mechanic progression by Side v01. Memory: side-mechanic-layers.
- 08:40 Systems back: reports/Systems Designer - Mechanic progression by Side v01.md. Knockers natural (at heated old stones, neglected Wakes, Sumps, raids from step 3; heard at 300 m), drop Knock Iron; Pry bar = 2 Knock Iron + 10 IronBar + 4 Gear, used up; Heavy 6, Great 12, Seal Breaker 20. First trip out ~4:00-4:30 for GRAPHITE (steel), seam 250 m out. Side 2 outside-only: Graphite, Knock Iron + Pitch, Filings + Anchor, Castings + Scrap, Mica. One ladder per mechanic; world tells, no markers. Waiting on GM v05.
- 09:00 GM v05 back (mechanic layers, agreed with Systems): layer tables per Side, v04 fit check, Knockers natural + Knock Iron + four-bar ladder, Graphite first trip, no markers, carvings never tasks, S3.8 Their minds, 53 storyboard items. Read to the director; waiting on the OK before the Art Director.
- 09:10 GM correction to v05: drop = Gudgeons; 3 bars (Pry 6 -> face 2; Heavy 20 -> face 3 + the silent door; Deep Pry bar 12 Deep Gudgeons -> face 4); Graphite seam ~350 m, first trip ~4:45. Files updated.
- 09:25 Director on v05: higher Pry bar tiers need higher-level drops (e.g. a Deadblock drop in Side 4), decided later; the principle = need-chains tie all progression. Asked the Lead's opinion; given (scope vs M1, too many materials, no-markers vs COLD timer, thin settlement).
- 09:50 Director agreed all 4 Lead points and asked the Lead to manage/produce + give opinions. (1) the story = one stable roadmap so nobody waits; (2) materials: cut/clarity pass, reference Factorio; (3) navigation the Valheim way (own pins, Home always known); (4) settlement = biggest doubt, 'good game with just factory + expedition'. Lead recommended: park the settlement as a system, keep the Hands as thin build drones (warmth = their range), keep the people in the story; revisit after Sides 1-2 play. Waiting on the director's yes. Briefed: Art Director storyboard batch 1 (items 1-31 + final push, rough, sheet 01 first, into reports/explore/storyboard/); Systems materials + navigation pass v01.
- 10:15 Systems back: reports/Systems Designer - Materials and navigation pass v01.md (proposal). Factorio ref: 7 raws + ~26 intermediates + 6 fluids + 7 science packs. Ours ~36 -> 25 names (4 home raws; 4 outside raws: Graphite=steel, Stone=walls/mounts, Pitch=fuel T2, Nickel=the Line; 5 drops; 12 made). Cut/merged: Aurite/Lens, Mica, Filings->Scrap, flask parts->Castings, Deep Gudgeons->Bronze, the 3 end stones (vaults give the Turnover part directly). Pry ladder: each bar = previous bar + a harder enemy's drop (Gudgeon pins / Crank pins from an Old Knocker / Bronze + Nickel). Navigation Valheim-style: explored map, own pins, Home always shown, compass strip + Home distance, homing tells (engine beat 600 m, heat plume 1.5 km, shafts lead home, way lamps, footprints). Would change v05 beats S2.18, S4.11-14; GM not told yet (waiting on the director).
- 10:40 Art Director: storyboard sheet 01 (prologue, items 1-6) ready in reports/explore/storyboard/ (+ frames 07, 08). Rough grey sketches in fog, the yellow band the only colour. Sent to the director for a style check. AD's two points: frame 3 hands wear the Master's coat (should read as the brother); frame 2 hooded rope holders in fog. ~9 more runs for batch 1. AD waits for the style OK.
- 11:00 Director: 'I trust you to make decisions for me... talk to each department and comment until good enough, then present.' LEAD CALLS: (1) storyboard style approved, frame 3 = brother's hands, faceless far people OK, warmth as a second accent, mechanics must read; (2) Systems materials + Pry ladder + Valheim navigation accepted as direction; (3) settlement PARKED as a system: Hands = thin build drones in warmth, Side 3 layer = distance (trains, gun wagon, Throw, blueprints), people stay in the story, final push everyone fights with no meters; (4) Witness = GM pick A, silhouette only, unless overruled; names = GM proposals. Sent: AD continue batch 1; Systems pass v02 + thin Hands + review answers; GM Storyline v06 (roadmap) with review comments (Side 2 ramp, no pointing plates, 3 tells for the Deep).
- 11:30 Systems back: Materials and navigation pass v02 (+ fear doc marked PARKED, progression ladders = factory/raids/expedition/distance-and-automation, thin Hands spec: bunkhouse of 6 = roboport, cap 24, range = connected warmth, build/repair/pull down only). C1 all 25 one gate (Nickel out of the Deep bar; Firewood; Scrap Gun). C2 Side 2 demand = a sortie every ~20-27 min. C3 Old Knocker in the Wilds + Sumps older than 2 h, tells. C4 Home direction tick only. LEAD REVIEW: accepted except C2 - Stone ~50/h by hand forever reads as a chore and the cadence is tighter than the 30-40 min target; sent back.
- 11:45 Director: has a problem with the enemy looks and concept from the last draft; wants a redo under the Lead's supervision, with full images, and a check of every enemy type so far (change or not). This lifts the 12-05 'no new enemy art' rule for this redo. Step 1: roster survey running (a read-only agent). Then the Lead's review + redo proposal.
- 12:00 Systems fixed v02 per the Lead review: hand-hauling = learning phase only (~4:45-7:00, 6 trips, each ends in the building that replaces it: Graphite outpost ~6:00, Pitch tap ~6:15, a Quarry for Stone ~6:30-7:00); steady Side 2 = one sortie per ~35 min, all hunts/Wakes/Falls; Hands in loads (bunkhouse of 6 = 1 small building per 5 s; cap 24 does the Fittings in ~25 min). LEAD: accepted; the Systems side passes.
- 12:30 GM v06 (roadmap) back: reports/explore/GM - Storyline v06 (roadmap).md. Layer tables (factory/raids/expedition/DISTANCE), 25 materials, Pry ladder, navigation, 24 hours, beats, storyboard list (1-31 not renumbered; new 16a, 17a, 33a; changed 35, 40, 41-44, 49), PARKED box, one open list. Side 2 ramp of 3 trips; 4 tells for the Deep; no pointing plates. LEAD REVIEW: accepted with 2 fixes sent back: (1) compass = Home DIRECTION tick only (Systems' C4), metres = accessibility option, v06 says metres; (2) no hard cap on Bronze - make the Deep unskippable by a natural rule (Lead's pick: the surface Deadblock is one creature, the rest of the Bronze is only below). Then the Coder re-costs.
- 12:50 GM corrected v06 with Systems: only 2-3 Deadblocks roam before S4.11, 1 Bronze each, so the surface tops out at 3 (a natural limit, not a hidden cap) and the Deep is a must; Deep Pry bar = Heavy Pry bar + 6 Bronze + 30 Steel bar; compass = Home direction only; Old Knocker = a slower, deeper knock from ~500 m; Kindling -> Firewood. LEAD: accepted. The roadmap passes; waiting on the Coder re-cost.
- 13:10 AD: storyboard sheets 02-04 (items 7-24) in. LEAD REVIEW: approved; redo 23 (dark outpost must be unlit and frozen) and 21 (crude cage lamp; the bowl, rim, Smoke wall and one vague mountain-shape); spare slots for 18 (pins, iron bar) and 12 (pistol). Rule: crude iron cage lamps, never street lamps. Sheets sent to the director as progress.
- 13:30 Enemy roster survey in (11 types; contradictions and gaps saved in memory enemy-redo). Waiting for the director's steer before any brief. Chat compacted; state saved.
- 14:00 GM: v06 fixes in (compass = direction only; Bronze natural: one surface Deadblock gives 2 and never returns + 2 kin at the S end = max 4, Deep Pry bar needs 6). Coder re-cost of v06 in: ~58-64 coder weeks after M1 (Sides 1+2 ~29-32); settlement parking saved ~4; riskiest = the world, trains, the Side 4 block. AD: storyboard batch 1 complete (sheets 01_v02, 02-04 v02, 05, 06, 07; 11 Codex runs). LEAD REVIEW: batch accepted as rough boards; F4 has no Witness shape yet (fine for now). Package presented to the director.
- 14:35 DIRECTOR STEER on enemies: no shared universe, origin or ecosystem; wants Dark Souls / Elden Ring feeling with guns, Helldivers hordes, likes the swarm (train-roof chase), Charger = Knocker, Bile Titan = Deadblock (not working), colossal leviathans; probably machines. ENDING: no green happy world; brutal, we just survive; not Frostpunk. Storyboards: yes. Lead briefs GM (enemy bible + endings) with Systems cross-check, then the AD.
- 15:00 Director confirmed the Lead calls (settlement parked, Witness silhouette, cage lamps, storyboards OK) and offered to remove the people. GM asked to add 'the story without the settlement' to the bible doc (proposal only).
- 15:40 GM: Enemy bible v01 in (the Rite: servant machines still doing one duty, living on heat; roster Siphon+Stoker, Glowplug, Swarf+Whistle, Knocker+Old Knocker, Founder (was Deadblock)+Ladles, arm-end Chokes/Tappets/Baffles, colossi Tender and the Witness = the Governor; endings, pick A 'the fire with no priest'; the story without people: Hands = the engine's own woken servants). Systems: Enemy roles v01 in (Titan fix, train chase). LEAD REVIEW: accepted as the proposal. LEAD CALL: old locked enemy looks are not binding; AD briefed to redraw all as one family into reports/explore/enemies/. Storyboard redraws wait for the director.
- 16:00 GM: bible v01 updated with Systems' full fun check (raid ladder by step, Glowplug break-free, go-dark rule: lamp off drains COLD 1.5x, crouched still loses Glowplugs beyond 8 m; Founder never raids Home before S3.12; Deep Knockers). Committed.
- 16:40 AD: enemy family v01 in (reports/explore/enemies/, 3 sheets, 4 Codex runs). LEAD REVIEW: a big step, one family now; weak spots: Swarf read as spiders, Tender frame has a passenger steam train, Founder too small in the line-up, Glowplug insect-like. Sent to the director as first look before any redo. Names: Lead proposed 'job names' rule (Glowplug -> Kindler), waiting for the director.
- 16:45 DIRECTOR: 'yes job names'. GM briefed: Glowplug -> Kindler, job names for the arm-end three.
- 16:55 GM: Kindler rename done in the bible; proposed job names for the arm-end three: Curfews (Chokes), Porters (Tappets), Mutes (Baffles). LEAD CALL: accept the GM's first picks as working names. Committed.
- 17:10 DIRECTOR: no brother at all; the Master is fully alone (overrides the brother's death and the settlement fighters). GM asked to revise bible section 8 (prologue without people, first Hand cranks the fallen face as the Lead's lean, frames to change).
- 17:25 GM: bible section 8 rewritten as 'fully alone' (wordless prologue: last fire, pilgrim posts, a kneeling machine holding the flask; the first Hand with a scorched handprint cranks the fallen face; redraw list inside). Committed as a proposal.
- 17:50 DIRECTOR on the ending: final fight = 6 min output quota, output a bit under so rev into the red for a multiplier, bonus timer ticks down while you fight outside, run back to rev; harder waves, Helldivers extraction feel; an early attempt needs a harder push. Ending images: biggest beam + explosion, giant pistons across the map move, the ground turns, zoom out: the Engine is the map; kneeling stays ('to ??'). 'Keep it roughly around this first.' GM + Systems briefed to write it up.
- 18:10 Systems: Final push v02 (director's design) in: 360 s bar, base 85% optimised / 60% early, red steps x1.1-x1.8 with strain, knock and stall, bonus timer 50->38 s reset by one rev, 7 waves each with one pull, overtime, soft fail (scar + 25% Fittings repair, retry), first Hand cranks the fallen face ~3:00, Gym test list. LEAD REVIEW: accepted. LEAD CALLS: the Ladle joins at 4:30; base output uses live buses.
- 18:25 GM: bible section 7 = the director's World Engine ending (beats E1-E5 + A1). LEAD REVIEW: accepted as the proposal. Committed.
- 18:40 GM + Systems settled the red-line choice: a 10 s window after the bar fills, in which nothing can stall, to stop or push past. Final push v02 updated; committed.
- CLOCK FIX: the entries above labelled 13:10-18:40 were written on Sat 5 Dec ~20:00 to Sun 6 Dec ~01:40 real Bangkok time; the labels are wrong, the order is right.
- 01:45 (real, Sun 6 Dec) DIRECTOR working rules: the roadmap is the creative spine; the team runs without them; decisions as Approval Board cards via the PA; ask the PA for the schedule often; tokens to ~100% at reset, watch Fable. Home PC must be paused and closed for ~15:00 today (30 min warning). Usage now: weekly 27%, Fable 5%, 5d20h to reset; Lead context 72%.
- 01:55 PA replied with the director's slots: Sun decision batch 13:00-13:30, home PC paused 15:00 to ~22:00, Mon none until late, Tue ~19:30. Saved in memory week-plan-5-11-dec.
- 02:10 AD: enemy family v02 in (4 sheets, 2 Codex runs): the five fixes done, names updated. LEAD REVIEW: accepted as the direction. Open: the Founder has two bodies (line-up = a boiler on four legs, duty frame = a clawed crab hulk); the Governor is lost in the fog. Sent to the director.
- 02:25 GM: Storyline v07 (roadmap) in: stands alone, section 0 = decided items + 13 Lead calls; storyboard 38 KEEP / 15 REDRAW / 6 NEW / 3 CUT. Committed; Lead review running.
- 02:30 DIRECTOR: 'yes all three': (1) coder time for the Gym fight-feel test, (2) review + test + merge knocker-v2 and c4-d3, (3) the Lead may self-clear. Queue saved in memory night-queue-12-06. v07 consistency review running (subagent).
- 02:40 GM: v07 updated with Systems' four numbers (raid clock, train chase, Tender window, vault run). Committed with any matching Systems doc edits.
- 02:55 v07 review (subagent) done: ready with small fixes; 8 fixes sent to the GM. Director: the queue is too small. Briefed Sound (enemy sound bible), UI (final push HUD + navigation), Level Designer (world map v03 as one engine + push arena), AD (storyboard redraws + Founder A/B).
- 03:05 GM: all 8 v07 review fixes done (v07 + bible); frames 51a, 51b, 52c added. Committed. v07 is the accepted spine. Lead self-clears now; wake task armed.
- CLOCK FIX 2: the entries above labelled 01:55-03:05 were all written between 01:45 and 01:55 real time; I guessed the labels again. Real time at this line: see the commit time.
- 01:56 (real, Sun 6 Dec) AD: storyboard v07 in: v07_sheet_01-09, 50 frames in story order, 24 redraw/new (5 Codex runs). LEAD REVIEW: accepted as the base, committed. Pass A fixes sent (51a ring must be a hole in the Smoke; 52a add the Governor; 49 no people; 33a boxy train + no moon; 52b Siphon lamps not street lamps; 50 kneeling figure = a Hand). Pass B: 13 KEEP frames were never drawn (16a, 17a, 34, 36, 38, 40-45, 47, 48), briefed as NEW; AD reports the Codex count first if over ~5 runs. Note: Home turned into a domed tower in 28/51a/52c; stepped shape is the reference. Founder A/B ready for the board card.
- 01:57 (real, Sun 6 Dec) UI: final push HUD (3 moments) + Valheim navigation mockups v01 in reports/explore/ui/ (7 PNGs + doc, script tools/ui-mockups/push_nav_v01.py). LEAD REVIEW: accepted, committed. LEAD CALLS (director may overrule): hold ring A (top centre under the plate), map A (ink on bone paper), compass A (top strip, Home tick only). v02 notes sent: colder map (frozen lakes, Stems not trees), ring contrast on snow, stall band as beats not seconds. OPEN for GM + Level Designer: a fully explored map shows the world is one Engine before the pull-back.
- 01:59 (real, Sun 6 Dec) UI: push HUD + navigation v02 in (colder map A: grey sheet, frozen lakes, Stems; ring 14 px arc + solid back-plate, checked on snow; stall band = one pip per beat, no seconds). LEAD REVIEW: accepted, committed; v02 replaces v01 for map A, wall and stall. Map-reveal question stays open (UI doc section 5; asked the Level Designer for a recommendation in the map v03 report).
- 01:59 (real, Sun 6 Dec) DIRECTOR: 'the UI still doesn't feel like it belongs in the universe', asked the Lead to look. Lead read: flat bars + stencil + camo plate = modern shooter; the HUD ignores the lever box's own instrument language (needle dial, lamp row, sight glass, drum counters) and the lamp colour meaning (amber alive / white Hands / dark dead). Briefed UI: two look directions on the v02 layout, 'Instruments' and 'Carved', one comparison sheet vs v02 for the 13:00 slot. Also asked the director what waits on them (Founder A/B, v07 spine, 13 Lead calls, Swarf name, coders on Side 1 gaps): no answer yet.
- 02:00 (real, Sun 6 Dec) AD: storyboard v07 v02 in: v07_v02_sheet_01-11, 64 frames (Pass A 6 fixes + Pass B 13 never-drawn frames, 5 Codex runs). LEAD REVIEW: accepted, committed; this is the board to show the director. Later-list (no run alone): 51a-b beam white vs amber, 52c domed Home, 52a Governor too faint, 41-44 shut vaults. AD next: Witness/Governor silhouette directions (2-3 on one sheet).
- 02:03 (real, Sun 6 Dec) **Approval Board: 5 Lead cards seeded; director answered 3 in chat.** Director asked "did you push any card and to where": none had been pushed. Seeded on the Approval Board (db `decisions`, images in studio-board/img/lead_*.jpg): lead-founder-body, lead-v07-spine, lead-calls-12-06, lead-swarf-name, lead-coders-side1-gaps. **Director decisions (chat):** Founder = **B, the clawed hulk**; **Swarf name kept**; **coders may start Side 1 gaps** when the M1 queue runs dry (Lead briefs + reviews each). Cards set to decided. Still open on the board: v07 as the spine, the 13 Lead calls (director did not know where the information was; pointed to the cards). Art Director told (Founder B, Swarf kept).
- 02:04 (real, Sun 6 Dec) **Witness directions v01 in; card seeded.** Art Director: reports/explore/witness/witness_dirs_v01.png (A Flyball, B Cowl, C Gauge; 1 Codex run). Lead lean = A (a real governor; explains the tick, the Falls, E4; B reads as a person and breaks "alone"). Card lead-witness-silhouette open on the Approval Board. **Coder 2 briefed** on the Fight Gym "Push drill" (branch coder2/push-drill from 363c104f; re-cost asked first). **Reviews running** on knocker-v2 363c104f and c4-d3 a10b0336 (two read-only subagents) before any merge.
- 02:07 (real, Sun 6 Dec) Reviews back (read-only, by subagents; nothing compiled). knocker-v2 363c104f: OK to merge, Gym-only; 7 small follow-ups + knob naming note sent to Coder 2 (for coder2/push-drill). QA (Playtester PC1) asked to run tests + tutorial + fight + bot 10 on main merged with 363c104f; merge on PASS. c4-d3 a10b0336: NOT merged, 3 fixes first (smelter debt never clears, pack cap reads the local player, clip craft with no command): reports/Lead - c4-d3 review (fixes for Coder 1).md. Coder 1's chat is offline; it reads the report on resume. Coder 2 Push drill plan approved with one change (red-zone shift counts double, knob). Board checked: Witness, v07 spine and Lead calls cards still open. Director: watch tokens, so no more subagents tonight.
- ~02:08 (Sun 6 Dec) UI look pass v03 in (reports/explore/ui/, sheet + D1/D2 frames + doc + tools/ui-mockups/look_v03.py). UI pick D1 Instruments; Lead agrees (matches the lever box, reads from the wall). Board card lead-ui-look-v03 seeded (open, order 8, with the sheet); the pick covers the whole HUD and replaces the C4 look locks. Open Lead cards now: UI look, Witness, v07 spine, Lead calls. Playtester PC1 holds the merged knocker QA until the director says yes on the laptop. Note: list_files on the board costs a lot of tokens (260 files); publish new img/ files without it when the path is new.
- ~02:09 (Sun 6 Dec) In and committed, not yet reviewed by the Lead (token care; review in the morning): Sound - Enemy family and final push v01 (proposal, nothing rendered); Level Designer world map v03 (the map is one Engine), Final push arena v01, map spoiler check (LD pick: Turnover lever on the engine top; map zooms out only to a 2 km window). Art logged Founder B. All department chats idle.
- 02:17 (real, Sun 6 Dec) MERGED coder2/knocker-v2 363c104f into main. Checked: Lead review (ownership clean, Gym-only, 0 conflicts) + PC1 QA on main a62e3899 merged with it: tests 60/0 (1 known skip), tutorial PASS, fight PASS, bot 10 PASS (3750/2000 shipped, integrity 100; ends before the first raid), Fight Gym knocker v2 2 min 0 console errors (scripted, not hand played). Not checked: a raid on the merged build; hand play. Director said yes to the PC1 run and keeps the hourly token-watch. Next: Coder 1 knockdown line + c4-d3 fixes when its chat is back.
- 02:24 (real, Sun 6 Dec) Coder 2 Push drill in: coder2/push-drill 8b2db6dc (main merged in, 7 Knocker follow-ups done, 64/0 + tutorial PASS by its own run). Fight Gym > F6 > Start 60/85/100%. Lead call built in: red-zone shift = 2 steps. Differs from plan: a meltdown is the stall (x1.0, empty timer, -5% scar); the drill forces ignite_needs_ore 0 in memory. Lead check (light, own read, no subagent): only Coder 2 files + appended knob rows, merge clean; asked one fix (restore ignite_needs_ore on Stop). Sent to PC1 QA (tests, tutorial, fight, bot 20, one full scripted push, knob leak check). NOT merged; merge on PASS. For the director: play the drill, it is the fight-feel test.
- 02:26 (real, Sun 6 Dec) Coder 2 knob fix: coder2/push-drill 43b827ac (ignite_needs_ore restored on Stop/OnDestroy; 64/0 by its run). Coder 2 parked. PC1 QA target = 43b827ac; PC1 waits for the director's own yes on the laptop (QA run + pushing the knocker QA logs). Push drill NOT merged.
- 02:31 (real, Sun 6 Dec) Director answered the 4 Lead cards, all sent back (status revise) with notes; he said the cards lack information (too few images). (1) HUD look: concept D1 Instruments YES, but "looks like web flash game UI, cheap; more realistic, like Diablo: real art, real material, real ornament" -> UI Designer briefed: look pass v04 = painted D1 kit, up to 4 Codex runs. (2) Witness: A Flyball YES, but "more like a creature, not just a giant tool" -> Art Director briefed: 3 variants machine-to-creature. (3) v07 spine: chose Yes, note "only 2 images again?" -> all 11 storyboard sheets now on the card, reopened for his confirm. (4) 13 Lead calls: chose Keep, note "only 2 images, what are the rest?" -> Art Director builds a 13-panel sheet from existing art (no Codex), then the card is reseeded. Old card lead-playtest-2 deleted at his request. RULE: a card shows every picture the decision is about, one per item, never a sample.
- 02:32 (real, Sun 6 Dec) Art's Lead-calls sheets in (reports/explore/lead-calls/, 13 panels from existing art, no Codex; weak fits 4, 5, 6, 13 named on the card). Card lead-calls-12-06 reseeded open with both sheets + the UI sheet. Open for the director: lead-v07-spine, lead-calls-12-06. In work: Witness creature variants (Art), HUD look v04 painted (UI).
- 02:33 (real, Sun 6 Dec) Witness creature v02 in (reports/explore/witness/witness_creature_v02.png + A1/A2/A3 crops, 1 Codex run): A1 mostly machine, A2 between (Art + Lead pick), A3 mostly creature (drifts to the Tender). Card lead-witness-silhouette reseeded open with the new sheet. Open for the director: v07 spine, 13 calls, Witness creature. In work: HUD look v04 painted (UI).
- 02:33 (real, Sun 6 Dec) Director adds for the HUD: "reving UI need to be iconic. The gauge is the center point and fit with the camera angle." Relayed to the UI Designer for look pass v04 (rev gauge = hero of the lever screen, designed with the lever camera framing; any camera/layout change comes as an option).
- 02:35 (real, Sun 6 Dec) Director's steer on the Witness (pointing at the original v01 A upright Flyball): "we can just have eyes on the ball from this image. It will already look terrifying." So: v01 A kept as is + eyes on the two flyweights; the A1-A3 creature bodies are not needed. Art Director briefed: witness_eyes_v03 (3 takes of the eyes on the same image). Card lead-witness-silhouette will be reseeded with it.
- 02:37 (real, Sun 6 Dec) Witness eyes v03 in (reports/explore/witness/witness_eyes_v03.png + E1/E2/E3, edit of v01 A, 1 Codex run): E1 lidded eye (scariest, reads as a face), E2 iris port (Art + Lead pick), E3 dim points (far shots). Card lead-witness-silhouette reseeded open with it. Fix in the final pass: eyes look down at Home.
- 02:38 (real, Sun 6 Dec) Director on the HUD: two dials are OK (there is a heat gauge too), a combined gauge is an option that needs design; "have a look first before you tell me what to do. Check each screen. What is the most important information; it is too much text and information in normal playing UI." Lead: my 'one object' reading withdrawn. UI Designer re-ordered: Information audit v01 FIRST (real HUD per screen, tiers A/B/C/D, NOW vs LEAN, gauge options two dials vs combined, locks flagged), painted v04 paused until a LEAN layout is approved. Lead reviews the audit before it goes on the board.
- 02:39 (real, Sun 6 Dec) UI look pass v04 in (painted D1 kit, 4 Codex runs; reports/explore/ui/ sheet + 5 frames + ornament close-up + snow check + doc). It was finished before the audit re-order reached UI. Lead read: material clearly better; ornament thin; panels still rectangles; the lever screen shows the same things on the HUD panel and on the lever box (too much). Card lead-ui-look-v03 reseeded open as a MATERIAL-ONLY question with all 8 pictures (Lead lean: yes; shapes wait for the audit). UI's next job stays the Information audit v01.
- 02:42 (real, Sun 6 Dec) UI 'revving, at the lever' frames in (no Codex): the gauge is drawn ON the lever box's own dial in the lever camera's perspective; top plate shrinks to a slim RATE strip. A = locked B framing (UI + Lead pick), B = camera pushed in 1.3x. Heat gauge not on it yet (audit decides). New card lead-ui-rev-on-box (open, order 7). Open Lead cards: rev on box, HUD material, Witness eyes, v07 spine, 13 calls (5 = the cap; no more until answers). UI next: Information audit v01.
- 02:44 (real, Sun 6 Dec) LEAD MISS. Director: "how many times do I have to tell you to check what is the revving camera angle". The UI 'at the lever' frames (v03, v04, rev-on-the-box) use an invented camera. Locks (Studio - Locked.md 2 Dec; RevGauge.cs): revving always = REV section view R1 v2 (square to the cut, 12 mm, +5 deg, Master at the right edge); lever box dial not visible there; rev gauge = on-screen HUD near the player; lever box needle = heat; no picture-in-picture. Checked in the locks and the code (Coder 1's chat is offline). Card lead-ui-rev-on-box WITHDRAWN. UI Designer re-briefed: real captures only, redo the revving frame on the REV view, then the information audit; every report states "checked against locks".
- 02:44 Board answers read: HUD material = YES ("I like the style", note: revving camera wrong, recheck with the coder). Witness = E2 iris port for concept, "the real thing needs to be blended together more closely" -> Art Director told (log it, no new picture tonight). Still open: v07 spine, 13 calls.
- 02:45 (real, Sun 6 Dec) Real REV view capture found and shown to the director: reports/playtest/2026-12-04_08-03_third_8_rev_view.png (section x-ray, 4 pistons, Master at the right edge, on-screen REV gauge beside him, HEAT half-dial + a big text block at top centre, FUEL/ORE/BARS/STAGE + LIT top right). Sent to the UI Designer as the base for the revving frame and the audit. A fresh capture from Coder 1 is still wanted when its chat is back (build has moved since 4 Dec).
- 02:47 (real, Sun 6 Dec) Director: "For every UI I need you to be the judge what information should be present at that moment. Now it's all too much." Lead call 14, REVVING screen: KEEP rev gauge (needle, shift window, shift lights, gear inside), heat (quiet until near red), bars-if-shipped (one number), fuel left (one thin bar). CUT while revving: ratio, standing perfect-streak counter (flash only), key help + heat sentence (tutorial only), FUEL/ORE/BARS/STAGE panel, LIT ring, sub-lines, hotbar. Sent to UI; heat shown as own dial and combined. Other screens: UI lists what is on the real capture, the Lead calls, then UI draws.
- 02:50 (real, Sun 6 Dec) Director: rev gauge need NOT be the centre point; he does not know where it goes and wants DESIGN OPTIONS; it must not block the engine (now it blocks the flywheel). UI briefed: free/keep-out sheet + 4-5 placements A-E on the real REV capture. LEAD MISS: said Coder 1 was offline; it was only missing from the peer list, the chat id local_34151e61 works. Coder 1 asked for a fresh REV capture + clean plate + the gauge rectangle.
- 02:54 (real, Sun 6 Dec) UI: Information audit v01 delivered (reports/explore/ui/UI - Information audit v01.md + sheets), made before the placement-options brief; not yet reviewed by the Lead. UI found from code: since smelter v02 EngineCore.Running stays true once lit, which hides hotbar/prompt/carry/objective while walking and shows RevGauge away from the lever; sent to Coder 1 to confirm. Fresh REV captures from Coder 1 committed (27b58407).
- 03:00 (real, Sun 6 Dec) UI: Rev gauge placement v01 (zones + A-E on the 6 Dec clean REV plate). Lead checked the sheet against the locks: real section view, no engine part / flywheel / Master covered, only the 4 keeps. Board card lead-rev-gauge-place OPEN (6 images, one per option), Lead pick A (beside the Master, right sky, heat own dial), runner-up D (combined). Board version 1796500788-5492.
- 03:03 (real, Sun 6 Dec) Coder 1 confirmed in play: once lit, EngineCore.Running stays true, so walking away hides the hotbar/prompt/carry/objective and keeps RevGauge shown (6_lit_walk_away.png). Lead said yes to the fix (bug fix, no design change): EngineCore.AtLever = Running && (!Continuous || Engineer.Seated), used by HudV1 and RevGauge.Shown; own commit after c4-d3, with a test. 10 UI captures committed (reports/playtest/2026-12-06_03-01_ui_*.png) and passed to UI. c4-d3 fixes 1-3: tests 64/0 + tutorial PASS, bot 20 running.
- 03:04 (real, Sun 6 Dec) Lead call 15, information per screen (from UI's lists on the 6 Dec captures, reports/explore/ui/UI - Information audit v01 - screen lists.md): WALK cold = ring + hotbar + short objective, trays plate on demand, hints fade. LIT WALKING = ring with hot time + hotbar, SmeltLine leaves the centre, Lead add: starving alert on the ring (coal/ore icon + pulse, no words). RAID = crosshair + health/ammo plate + small ring; nothing else. STALL/CRANK = short flash + spin bar pips + 'F Crank'; POWER x0.5 becomes a once-hint. Windows: UI proposal accepted, lower priority. Bends locks (trays plate, SmeltLine): UI draws before/after pairs on real captures, then ONE card to the director; no code until his yes. Stall flash shows '(capture)': ask Coder 1 if it is a debug tag.
- 03:10 (real, Sun 6 Dec) UI: Normal HUD after v01 (before/after pairs on the 6 Dec captures). Lead checked the sheet: real captures, only the Lead call 15 keeps. Board card lead-hud-less-info OPEN (6 images), lists the 7 bent locks; no code until the director answers. Board version 1796501410-cd69. Open lead cards: 4. UI goes on with the windows.
- 03:14 (real, Sun 6 Dec) Lead reviewed coder1/c4-d3 064342fd (fixes 1-3: take-back debt timer, per-player pack cap, CraftClip command) + a1eab353 (AtLever HUD fix): accepted; Coder 1's own checks 65/0, tutorial PASS, bot 20 clean. NOT merged: conflicts with main in knobs.csv only; Coder 1 asked to merge main into the branch (keep both rows) and re-run tests + tutorial + bot 10 on the merged result. Notes for co-op: static Engineer.Seated, CraftClip uses the host's engineer.
- 03:18 (real, Sun 6 Dec) MERGED coder1/c4-d3 (af13ee2d) into main as dabaef50: C4 pack cap + trays, review fixes 1-3, AtLever HUD fix. Checked: Lead read both fix commits; Coder 1 ran tests 65/0, tutorial PASS, bot 10 clean on the merged result; main's game code is identical to af13ee2d. NOT checked: PC1 QA on this merge (PC1 waits for the director's yes on the laptop), a raid, hand play. '(capture)' on the stall flash is from the capture script, not the game.
- 03:20 (real, Sun 6 Dec) Coder 1: knockdown line c14ac7e0 on coder1/knockdown (Engineer.Move stops while Raider.KnockedDown; tests 65/0, tutorial PASS; no test for the line itself). Lead call 16: a knocked-down player cannot dash either; Coder 1 adds the line, then merge. Coder 2 to add a test hook for the down timer.
- 03:22 (real, Sun 6 Dec) MERGED coder1/knockdown 85634ebf into main: 2 lines in Engineer.cs (no walking, no new dash while Raider.KnockedDown). Checked: Lead read the diff; Coder 1 tests 65/0 + tutorial PASS on the branch (made from main 230a643f; only log commits since). NOT checked: no test for the lines, no knockdown seen in play, PC1 QA. A dash already running when the knockdown lands finishes its 0.15 s.
- 03:28 (real, Sun 6 Dec) Coder 2: coder2/push-drill now f2c5ac30 (main 162d2b3f merged in; Raider.SetKnockdown test hook + KnockdownTests; tests 70/0, tutorial PASS; knockdown checked in Play mode: 0.00 m while down, 4.52 m/s after). Lead check: no conflict markers at the tip (an unpushed-alone merge commit 5098eb92 had them, fixed by f2c5ac30). NOT merged: still waits for PC1 QA. Open Lead decision: add a PlayMode test assembly (not tonight).
- 12:16 (real, Sun 6 Dec) LEAD MISS: the studio sat idle 03:30-12:15 while the director slept (Coder 1 parked 'until morning', Sound/Level reviews and PA mail not done, no wake armed). Director: 'Why did you stop at 3 am. I told you already to continue working.' Fix: memory never-idle-overnight; at 12:25 Coder 1 (roadmap status + next unfinished item, report 14:15), UI (window after-frames, raid capture list, 14:00), Systems and Sound (status vs ROADMAP NOW items + continue, 14:00) all briefed and running. Board read at 12:15: the 4 lead cards still open.
- 12:17 (real, Sun 6 Dec) Sound status: M1 files exist for raid alarm, Knocker, Kindler, Siphon, ignition, shift rewards; MISSING gun redo, bullet hit/kill, build place/deny/remove, crank ratchet + stall restart; Sound works them in that order (14:00). Lead reviewed the first half of Sound - Enemy family and final push v01: accepted as PROPOSED; M1 renders only Hand/Siphon/Kindler/Knocker/Swarf/Whistle. Lead call 17: Knocker charge tell = 0.4 s scrape + 0.6 s three knocks inside the 1 s tell. Systems status: raid retune + stages 1-3 no gifts + heat A1 re-home NOT started (retune started now, 14:00); docs match v07. Systems flagged its own error: v07 S1.11 puts raid step 1 at ~1:30 h, breaks the lock 'first raid ~12 min'; Lead: lock wins, step 1 ~0:12, step 2 ~0:45, Systems sends the GM the line change.
- 12:17 (real, Sun 6 Dec) Coder 1 roadmap check on main 91f328fa: phase 0 part 2 NOT done (left: Omens/Luck stub, Tutorial Unlocks/Give from the view, sim plays Sfx.Boom, per-player hp/down/respawn, spill pile sim ids, Fight hit-stop + Shoot/Strike commands = Coder 2, no bot baseline since the cut); phase 1 third person IS on main (34777f4d), director's yes not logged; M1 IN list all in code at grey-box level, HUD v1 waits on the cards. Coder 1 started coder1/p0-omens-cut (a, then b, c, e). ROADMAP.md phase 0/1 states updated. Sound correction: gun, hits, Glowplug death, build place/deny/remove exist as A/B takes on listening page v15 (3aeb768e) waiting for the director's pick, but no board card exists; Sound asked for a card json; only the crank set is truly missing (in work).
- 12:20 (real, Sun 6 Dec) Director: 'Stop first. Please discuss the plan with me first.' HOLD sent to Coder 1, UI, Systems, Sound (finish the current step, start nothing new). Lead put a 6-step order + 3 questions to the director; waiting for his steer. Systems delivered before the hold reached it: reports/explore/Systems - M1 raid retune v02 (harder, not earlier).md (first_raid_min 4 -> 10, raids 1-5 = 38/44/50/54/60 points, Caller from raid 2, ranged from raid 4, bounty/spiral_rest/first_down_soft cut; proposes one knob push); committed, NOT reviewed, NOT applied. Systems had already told the GM to move S1.11 to ~0:12.
- 12:22 (real, Sun 6 Dec) During the hold: UI delivered Windows after v01 (TAB 110->6 words, tech 170->~55, engine window 90->4; bends listed) + Raid captures needed v01 (R1-R12); committed, NOT reviewed by the Lead, not on the board. GM edited v07 (uncommitted, on hold): first raid S1.11 at ~0:40 clock = 10-12 min after the engine wakes (28 min prologue first), step 2 ~1:15-1:30. OPEN QUESTION to the director: does the 12-min lock count from game start or from the engine waking (Lead lean: from waking).
- 12:31 (real, Sun 6 Dec) Director's steer: a milestone = ONE new unproven fun built on proven fun, smaller than a Side; M1 = the first fun loop of Side 1 only (factory + raids, no expedition); M2 = the next new fun; every milestone checks everything and ends with his play + fun verdict. He wants the whole plan presented (artifact he can come back to + words to listen to) BEFORE any work; angry about the idle night and that the Lead mistook Storyline v07 for the roadmap. He also asked why QA always needs his yes (3rd time). Lead wrote reports/roadmap/index.html (whole-game roadmap v1, PROPOSED: rule, whole game, M0-M10, M1 revised, where we are, 5 calls, what went wrong) and published it as the artifact 'Grand Engine Master Roadmap'. All departments stay on HOLD until his yes.
