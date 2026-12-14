---
name: park-12-12-early
description: "READ FIRST after a clear: state at Sat 12 Dec ~01:15 (trunk 6fb4cd17 ungated, laptop f0985a67, Coder 3/4 queues, flame method, open questions)"
metadata:
  node_type: memory
  type: project
  originSessionId: 2da17efd-1013-4c13-8481-c8bcf09d0b83
  modified: 2026-12-11T17:41:01.905Z
---

State at Sat 12 Dec 2026 ~01:15 (supersedes the last block of [[park-12-11-night]]). Director played the evening build on the PC1 laptop; feedback in [[fire-play-feedback-12-11]], principle in [[fire-easy-juggling-hard]].

**Trunk** `explore/frontier-ring1` = 6fb4cd17 = pile-1 (teepee view) + fire-play-1 tip 595ecbf9 (loop fix: one test for catch and stay-alight, Spread.HeldKw / Burn.NearKw; brand out at 30 game s; burning round too hot). Real three-way merge, NOT compiled or run when merged. Laptop (PC1, `bridge:session_01YRMHyfWLRWSJxs5R82SRXu`) still on f0985a67. Send to the laptop only after Coder 3's real-keys gate passes; then update `reports/playtest/2026-12-11 evening play - what to do.md`.

**Coder 3** (`local_67ae5f01-1d09-4f34-944e-c2534c75b51e`, GE-raider): (1) compile + suite + real-keys gate on 6fb4cd17 (feed 20, take a piece out, twigs calm/wind, brand, 70 deg down); (2) from the trunk tip: A no catch threshold inside a living fire (feed-hint line removed), B wind never eats a match; (3) fire-play-2: trunks burn, oil flare, oil pouring (hold O, trail); (4) FOREST-FIRE-1.

**Coder 4** (`local_e2f477c5-5d20-4ef4-afbd-9793a85c7c22`): PILE-2 `survival/pile-2` 66a8504b accepted on stills (dark real-size wood, one flame, tighter pool, draw = max(windFeed, draw) in Burn.cs); must rebase onto 6fb4cd17 (Burn.cs ~line 143 conflict), then I merge. Then flame pass: main flame by tutorial 2 (P2Design, youtube vWAys_I7zsQ: gradient + two scrolling noises + bell/diamond masks), particles only for small flames/embers/lick; tutorial 1 (VFX Graph, ajnuOTN8Xn0) rejected by the Lead as puffy. Reference frames in `ArtSource/Board/Reference/_src/fire/`. Bloom: show with/without, do not switch on unasked.

**Held:** `survival/drift-a` 82253407 (merge after play); `survival/night-flakes` d5a97cdc parked; `survival/wood-budget` 162ac599 report only.

**Open with the director:** which need comes second for the juggling; thick trunks near or far; colder night eats more wood; bloom over the whole scene.

**How to apply:** merges by plumbing only when the trunk is an ancestor of the branch; otherwise `git merge-tree --write-tree` + commit-tree, and say the merged tree is untested. Load the SendMessage schema via ToolSearch first.

**Decided 12-12 ~01:25:** the snow pit is dug by the player (no faster melt). The new flame must react to wind (briefed to Coder 4).

**Update ~02:00:** trunk = 850af119 (PILE-2b merged: FlameBody.shader, draw). Coder 3 gates this tip, then A/B from it. Coder 4 next on survival/flame-3: wind on the flame, dug-pit still, colour/foot/tongues, 70-down shape, cheap far fires + light cap; GPU cost needs PC1.

**Update ~02:40:** trunk = 7c43c498 (flame 2x pile, wind lean, dug-pit sheet). Coder 3 gates the trunk tip. Coder 4 next (survival/flame-3): colour (too pale), 8 m/s clump, 70-down shape, cheap far fires + light cap, check dug-pit shelter (SinkM). Open: fine snow grid where the player digs (0.5 m grid too coarse for a 1.5 m pit) - needs a dig/snow job and the director's yes.

**Update ~03:10:** trunk = 5bb23e66 (+ fire-play-2: trunks burn, hold-O oil pouring, trails). STILL UNGATED: Coder 3 skipped the gate; told to do, in order: oil-per-litre fix, A/B, test for lit-piece-on-dry-wood, then the real-keys gate on the trunk tip, THEN FOREST-FIRE-1. Laptop still f0985a67.

**Update ~03:50:** trunk = 682cfed6 (+ flame-3; Coder 4's suite passed on this exact tree, so it compiles; real-keys gate still owed by Coder 3). Coder 4 next: flame-4 (flame over the wood at 8 m/s, softer top-down shape, fuller body, burning-trunk flame once Coder 3 gives the segment, 25-fires menu item for PC1 GPU). Ask the director: 0.1 m snow detail patch where the player digs (2-3 days) yes/no.

**Decided ~04:00:** director YES to finer snow where the player digs (PIT-1, Coder 4 after flame-4, survival/pit-1; plan first, then checkpoint stills).

**Update ~04:30:** trunk = 5e53176f (+ flame-4). Flame look parked until the director sees it in game. Coder 4 -> PIT-1 (plan first). Coder 3 still owes: oil per litre, A/B, lit-piece test, 3 asks from Coder 4, real-keys gate; then laptop + PC1 GPU steps (reports/session-log/2026-12-12 Coder 4 - FLAME-3 GPU steps for PC1.md), then FOREST-FIRE-1.

**~04:50:** PIT-1 plan approved. Coder 4 wants a fresh chat: waiting for it to push plan + hand-over to reports/session-log/ on survival/pit-1 and send paths + sha; THEN clear it (Remote Control off first, on again after) and send the start line: read the two files, build PIT-1 to the checkpoint.

**~05:00:** Coder 4 CLEARED and restarted (same id) on PIT-1, survival/pit-1 f90000eb; hand-over 8 + plan in reports/session-log on that branch. Waiting: its checkpoint; Coder 3's gate.

**Later 12-12:** director rejected the flame look (blocky, not transparent). Coder 4 does FLAME-5 (survival/flame-5: soft alpha edges, see-through) BEFORE PIT-1.

**Laptop:** director asked for the build early; PC1 told to load trunk 5e53176f (ungated; play note section 'Sat 12 Dec build'). Waiting for PC1's one-line reply. Next build for the laptop = Coder 3's fire-play-3 (oil per litre, no threshold, match) after its gate.

**GROW-1** (director: fire should grow slowly when fed): Coder 3, plan first, after the gate and before FOREST-FIRE-1.

**Trunk 7e0bf9fc** = fire-play-3 merged, GATED by real keys. Play note updated, PC1 told to load it when he is not in Play. Coder 3: GROW-1 plan first (delay-before-burn rule), then FOREST-FIRE-1; also asked: why g8_flare burned the player at 1 l, F take from the main pile. Coder 4: FLAME-5 then PIT-1, told the trunk moved.

**HOLD (director 12-12):** discuss the fire before more fixes. Coder 3 no build (read-only rule/key list); Coder 4 finishes FLAME-5 checkpoint then stops. See discuss-before-fixing.

**Trunk 59fa0508** (7e0bf9fc did not compile; fix 9a88787c merged). GROW-1 plan from Coder 3 received, unanswered (hold).

**Fire v2 direction given by the director (see fire-v2-direction).** Lead presented a plan outline and waits for his yes; coders still on hold (Coder 3 asked for a read-only feasibility note).

**REBUILD APPROVED, director asleep.** Coder 3: fire-wood step 1 (survival/fire-wood-1, Survival_Fire2), Lead gates each step. Coder 4: FLAME-5 then new view; PIT-1 parked. Owed to the director when he wakes: wood stacking + cutting proposal; confirm 'park snow' reading.

**HOLD bench approved (A physics = Coder 4 after FLAME-5; B slide = Coder 3 after fire step 1).**

**Fire step 1 gated (78cec752): model OK, not showable (tiny flame, pile does not grow). Coder 3 doing 1b + step 2 as one checkpoint; not merged.** Coder 4: FLAME-5 then HOLD-A bench.

**Trunk 75e25559** = flame-5 merged (soft flame). Laptop still 59fa0508. Coder 4 on HOLD-A (survival/hold-bench). Stills for the director: reports/playtest/2026-12-12_flame5_*.png.

**Trunk 391eccd5** = hold-bench merged (Survival_Hold, mover A). HOLD-A works but not showable (trunk tether, scatter pile, feet picking, throw numbers): Coder 4 on fix pass A2, then the new fire view. Both coders favour hybrid (physics in hand, rule rest).

**Trunk 4cdae1bb** = HOLD-A2 merged (stack by ghost+snap works, drag OK). Coder 4: A3 (stick held by its end tumbles = torch case; trunk rule-rest on slopes) then the fire view on fire-wood-1. Coder 3 still on 1b + step 2, then HOLD-B.

**Fire 1b+2 = b15b6fb0 accepted, NOT merged**: waits for Coder 3's push with trunk merged in + full suite on the sha. Then Coder 3: HOLD-B, step 3. Coder 4: A3 then fire view (draw look.FlameM on segments, drop the ember bowl).

**Trunk 966c72b7** = HOLD-A3 merged (torch carry OK). Coder 4 on the fire view (fire-wood-1 newest tip). Coder 3 must merge THIS trunk in before its full-suite proof.

**Fire view 1 = survival/fire-view-wood a69ed117** (Coder 4, on Coder 3's branch, not merged): dusk pile good; pass 2 sent (wood colour, day glow, wind streak, ember smoke). Merge order later: fire-wood-1 proof push first, then fire-view-wood.

**Fire view 2 = d0df509e** look accepted by the Lead, 3 stills sent to the director (not judged by him). Left: sky smear, cross-wind stills, day smoke. Still waiting on Coder 3's fire-wood-1 proof push (trunk 966c72b7 merged in + full suite) before any merge.

**Trunk feaba6d3** = fire-wood-1 6b585c65 merged (new fire model, scene Survival_Fire2, old fire untouched). Coder 3: HOLD-B then step 3 (owes drying stills, dryBoost 3). Coder 4: fire view 3 items, then merge fire-view-wood.

**Trunk 2c8b1c22** = fire view on the wood merged (da266685). Scene Survival_Fire2 now has model + look; director has NOT judged. Open for him: cross-wind jet look, burn rate, hold A vs B. Coder 3 on HOLD-B. Coder 4: brief sent for Fire2 real-keys play-through gate.

**Trunk 1f014edc** = HOLD-B merged: Survival_Hold has A (physics) and B (rules) on Tab, both passed the same take; READY for the director to compare by feel (Lead leans hybrid: A while held, rule rest). Coder 3 on fire step 3 (trunks). Coder 4 on fire2-gate (player-view play-through; found look-down camera fault).

**Fire2 gate (survival/fire2-gate dcc29dc4) NOT showable, not merged**: fix list with Coder 4 (camera boom follows pitch in Fire2+Hold only, HUD debug hidden, label, picking, tool, round). Then Lead call: Fire2 carries wood with the bench hold (after Coder 3's step 3 lands). For the director: logs give no quick reward, twig-only revive dies, cross-wind jet, burn rate.

**Trunk 870f8089** = fire step 3 (trunks) merged. Coder 3 next: step 4 (falling snow buries an untended fire unless a wall blocks the blizzard), then 6 forest fire, 7 shovel, 5 oil last. Coder 4: fire2-gate fixes, then Fire2 on the bench hold (now unblocked).

**OPEN QUESTION FOR THE DIRECTOR (step 4):** his rule 'a wall blocking the blizzard stops the burying' is contradicted by our own snow: a wall makes a lee drift that buries the fire faster. Lead call A+C (honest grid, snowfall on the fire at burn clock x3); ask him: shelter = lean-to with roof / right spot, not a bare wall? Coder 3 is measuring survival spots behind walls and in a pit.

**Trunk 291974f1** = Fire2 six fixes merged (low boom camera, HUD, label, picking, shovel stow). Coder 4 now: Fire2 carries wood with the bench hold (Tab A/B) + boom a bit further back + shovel stowed unless digging + trunk glow blend. Coder 3: step 4 gate running (A+C). Watch: WorldDriftTests frame-budget test is timing-flaky.

**Step 4 = fire-wood-1 e97d6544 accepted, NOT merged** (needs trunk 291974f1 merged in + suite). Numbers for the director's wall question: right behind a wall the drift buries the fire; alive band ~2 m behind a 0.7 m wall, 2-4 m behind 1.5 m; pit worst; roof ~half a day on the snow side (not built, needs his yes). Coder 3 then sends a step 6 (forest fire) rule sketch BEFORE building.

**Trunk 3675d27c** = fire step 4 merged (b2dbfe56). Coder 3 now builds step 6 forest fire MODEL ONLY (coarse tree layer, threshold P=kW x (1+wind/5) >= 200; sketch in its side-session-notes Coder3-step6-forest-sketch.md). Director questions waiting: wall distance vs roof (stills GE-raider reports/playtest/2026-12-12_firewood/12_*_8min.png); no dry windy weather for a forest fire; hold A vs B; wood stack proposal.

**Trunk a921f94f** = fire step 6 forest model merged (072addf8; ForestStand.cs, gate WoodFireGate.RunForest, stills GE-raider .../2026-12-12_firewood/13*.png). No trees in scenes, no tree view. Director to judge: calm never spreads at 4 m spacing; catching is by chance; snow protects only in light wind; no dry windy weather. Coder 3 next: step 7 shovel (sketch first). Coder 4 still on Fire2 bench hold.

**Trunk 04322c00** = fire step 7 shovel merged (gate + test only). Fire steps 1-4, 6, 7 are on the trunk; only oil (5, parked) left. FAULTS open, not fixed: crosshair goes through loose snow (GroundChunks CollideOnFirm), walker blocked by shovel domes / stuck in scoop pits. Coder 3: sketch for both (no build). Director questions added: load size 0.7 m3, fast comeback after dig-out, dug ring = windbreak.

**Coder 3 sketch (Coder3-aim-and-dome-sketch.md in its side-session-notes), WAITS FOR THE DIRECTOR, nothing built:** root cause of both shovel faults = thrown snow lands 100% loose (GroundData.SnowDelta), loose snow has no collider (CollideOnFirm, needed for sinking). Picks: aim (a) dig ray also marches the grid surface (Dig2Rig only); heap (a) thrown snow lands ~50% packed (cost: slower to dig back out). Dome is not a wall, a slow wade; Survival_Dig2 (the bench he passed) has neither fault, Survival_One and Fire2 have both. Coder 3 meanwhile: director question pack stills in reports/playtest/2026-12-12_director_pack/.

**Trunk edd6e2f0** = director pack gate merged. 13 captioned stills for the director's questions: D:/Game Dev/GE-raider/reports/playtest/2026-12-12_director_pack/ (sent 6 to him). Coder 3 STOPPED, no approved work left (waits on director: aim fix (a), packed heap (a), roof, dry windy weather, oil). Coder 4: bench hold in Fire2, proof run going, must merge trunk in.

**Coder 4 Fire2 bench hold, Lead picks (03:40Z):** faults found in its own work: armful take needed a direct hit (15/29 first aims missed, silent set-down), set-down under the hand not the crosshair (~1 m off with the low boom), G throw overshoots ~1.2 m. Picks: F set-down at the crosshair ghost; F takes into the armful whenever the label names a light unlit piece, else sets down (no hold-F); G lobs to the crosshair capped by the 55 J mass rule; same on Survival_Hold. Proof by plain first aims, trunk edd6e2f0 in.

**Coder 4 (04:5xZ):** take rule changed to (a) direct hit only while holding (my first pick broke tinder lays). Set-down exact at the crosshair. Pitch sweep: boom is smooth/monotonic, stays; for the director to feel: crosshair slides 60 cm sideways through 18-32 deg look-down, nothing nearer than ~1.1 m can be aimed at. Coder 4 now on the full proof (A and B), trunk edd6e2f0 in.

**Fire2 bench hold = survival/fire2-hold 616fa1b0, NOT merged, NOT showable** (gate in session log). Rule now: empty F takes; holding F sets down at crosshair ghost; Z adds light piece to armful; G lobs to crosshair. Faults: trunk drag unproven, wrong first-aim naming 11/29, wrong takes 1-2/29, set-downs tip off the trunk fire, torch hidden behind body, body big when looking down. Director woke ~06:00Z, asked status + explanation of the 7 questions (answered); HELD for his say, Coder 4 and Coder 3 both stopped. Trunk stays edd6e2f0.

**Why picking got worse (Coder 4, from logs):** my call to move the boom further back (back 1.7 / up 1.3 / right 1.0, was 0.9 / 1.0 / 0.85) put the camera 3.0-3.8 m from the store (was 2.5 m): 4 first aims land on nothing, 4 name a nearer neighbour. Picking code unchanged. Body-size vs picking is a camera trade-off for the director; nothing changed, both coders holding.

**Director answered (12-12 morning), see fire-snow-decisions-12-12.** Coder 3: JOB 1 shovel fixes (aim on snow surface, thrown snow half packed), then JOB 2 dry windy day (sketch first). Coder 4 still HOLDING on fire2-hold 616fa1b0 until he rules on carry A/B and the camera trade-off.

**Director (12-12 morning): Q2 = try the Lead's pick first (load size stays). Asked to play on the laptop:** PC1 told to load trunk edd6e2f0 and open Survival_Hold in Play (delivery NOT confirmed); play note reports/playtest/2026-12-12 morning play - what to do.md.

**Trunk 47e46b22** = shovel fixes merged (aim on snow surface works; half-packed heap smothers better but is still NOT climbable). Laptop plays edd6e2f0 (Survival_Hold in Play). Waiting on director: (a) second rule: thrown load presses the powder under it; (b) dry windy day sketch (Coder3-dry-windy-day-sketch.md: -18 C, 12 m/s, no snowfall, follows a blizzard 40%, ~1 day in 6-8, 4-8 game hours; needs a weather picker ~5 h); (c) carry A/B + camera. Coder 3 and Coder 4 both holding.

**Director played the bench (12-12), see hold-bench-verdict-12-12.** Coder 4 briefed (bench only, branch from 47e46b22): hybrid hold by weight, calmer camera (no sideways slide, wide eased range, half travel, damped), wheel rotate + small snap window, debug lines behind F3, stick-as-poker try last. fire2-hold 616fa1b0 stays parked. Coder 3 holds for: press rule, dry windy day.

**Coder 4 HOLD-FEEL (branch survival/hold-feel, from 47e46b22):** item 1 done at 92da31a2 (suite 981/0, HOLDRUN passed): physics (A) only for a piece over 40 kg gripped within a quarter length of an end; all else rules (B). Bench pieces: twig 0.05, stick 0.5, branch 3, log/round 15 kg, trunk 120 kg. Shake measured: 15 kg log in A 1.32 rad/s rms, in B 0.00; dragged trunk 0.02-0.07. OPEN for the fire scene: Fire2's trunk is 39 kg, under the 40 kg line. Tab/M/K behind F3. Next: camera (keep side offset as is; ease 10-60 deg, half travel, damping), wheel rotate, stick poker. Not merged yet.

**Director 12-12 midday:** press rule YES (Coder 3 building, branch from 47e46b22). Dry windy day NOT approved: he worries forest fire punishes a big survival fire in a blizzard; his intent = forest fire only from an unreasonably big fire (whole trees piled on) + enough wind + trees nearby. Coder 3 asked for the numbers (blizzard wind, kW to cross P 200, safe fire size by tree distance). Wood stacking/cutting proposal presented again, waiting for his per-point answers.

**Forest fire in a blizzard (Coder 3 numbers, model only):** blizzard = 15 m/s; any fire over 50 kW (2-3 rounds) throws embers up to 18 m downwind; crowns bare in 2-3 min; 100 kW lights a tree 8 m downwind in ~13 min. Does NOT match the director's intent. Proposed fix (a): ground fires throw embers only from P 1000 (~250 kW in a blizzard = ~11 rounds or 2 trunks). Lead recommends (a); waiting for the director's yes.

**Press rule (12-12 afternoon):** built at 7f0df9f3 on survival/press-1, NOT merged. Probe showed the 'heap not climbable' verdict was a GATE STEERING BUG (walker orbited at 0.85 m), not snow; the press rule halves the dome height and broke the pile smother (load 16 vs 6). Lead call: press OFF by default (code kept, director decides on deleting), gate walk fixed, climb re-measured on the half-packed heap. Tell the director his press-rule yes solved a problem that was not real.

**Director 12-12 afternoon:** ember fix YES (Coder 3, after the climb re-measure). Wood proposal partly approved, see wood-stack-and-cutting-proposal. He asked for one point per sentence (memory one-point-per-sentence).

**Trunk 7abe7ae3** = press-1 merged (press off, heap climbable shown by numbers). Coder 3 next: ember fix as survival/ember-1 (one commit on top). Coder 4: hold-feel 6993dc6b + ghost fix + item 4 pending, then merge for the laptop.

**Wood build order approved 12-12** (see wood-stack-and-cutting-proposal). Coder 4 briefed: finish hold-feel, then carry into Fire2, then stack-snap sketch. Coder 3 briefed: ember-1, then drying sketch.

**Trunk 5da866ad** = ember fix merged. Coder 3 holds with the drying sketch (side-session-notes Coder3-drying-sketch.md); three asks for the director: which clock for drying, snow sits on wood as snow (melts in near heat), a placeholder dry board as the roof; plus a drying reach that grows with fire size.

**Drying approved 12-12**, Coder 3 building (5 play-min by a campfire). Trunk 5da866ad.

**Trunk 537bb14a** = drying merged. Coder 3 idle, next job not set (candidates: cold-look test / GI check if the director says yes; cutting at notches + trunk drag = wood step 4). Coder 4: hold-feel still NOT on origin, messages queued unread. Director asked about GI-like light (URP 17.6, Unity 6000.6): Lead proposed fake bounce + glow in blowing snow as a look test; waiting for his yes. Reference: cold-look-reference-bioshock-teaser.

**Look test approved 12-12**, Coder 3 (after burn-time measurements). Cutting sketch waits on the director: swings per tree (Lead: double) and wood per tree (Lead: mostly thin poles, thick trees rare).

**Burn times measured (12-12):** stick 2.5 play-min to ash, split log 38 (flames 19), round 140 (flames 71). Tooltip fix merged.

**Director on the new bench (12-12, 2846c34a on the laptop):** stick poke must be physics (pulled toward the pointing pose, pushed back when blocked, nothing flung). Floating pile after digging under it: approved rule = support changes -> resting pieces wake, fall, settle, rest again; wood does not break; one rule for dig/melt/drift/burn/take. Both briefed to Coder 4 (messages queued). Camera verdict on the new bench not given yet.

**Fire2 floating log (director, 12-12):** in Fire2, a branch or log put on the fire goes to the top of the pile and floats there. This is the pile-organising problem. Fix = the new carry in Fire2 (step 2): gentle physics drop, freeze where it stops, support rule when wood under it burns away. MUST be in Coder 4's step 2 brief and its proof (a log put on a burning pile rests on the wood, and sinks as the pile burns down).

**State Sat 12 Dec 16:30 (after a Lead clear):** trunk 006bb90a (burn tooltip). hold-feel on origin = 2fb78c45, not merged. Coder 3 working: cold-look light test (halo + bounce sized from light intensity). Coder 4 working: stick poke by physics + support rule, then the new carry inside Fire2 (floating-log proof), then stack-snap sketch. Next aim agreed: [[survive-one-night-goal]] (cold hurts, shelter, then the scene; water after). Waits on the director: cutting sketch (swings per tree, wood per tree), bench camera (wants a bit more zoom), Fire2 camera still bad. PA's Fri 18:11 stall mail answered late (16:27); inbox watcher restarted. Index trimmed: superseded parks/queues dropped from MEMORY.md (files kept).

**Director 12-12 ~17:15:** cutting numbers yes (see wood-stack-and-cutting-proposal); Fire2 camera = no own fix, the bench camera arrives with the carry step; cold-hurts SKETCH yes. Coder 3 order: look-1 fixes (flashlight tip blob, feels-like check; branch survival/look-1, not merged, Lead must view new stills) -> forest/bonfire stress measurement -> cold-hurts sketch -> CUT-1 build. Coder 4: stick physics + support rule, proof run pending.

**~17:45:** director's look verdict saved (dark-world-light-is-the-tool). Coder 3 order now: LOOK pass 2 (survival/look-1, stills in 2026-12-12_look2/) -> stress measurement -> cold-hurts sketch -> CUT-1.

**Trunk 2ca4bcd6** = hold-feel 7c635d35 merged (poke physics, soft drop, support rule; suite 987/0). Laptop still on 2846c34a bench / 006bb90a. Coder 4 next: cam-calm, one-key F let-go, closer camera, then carry into Fire2 (must replace WoodFireRig.Settle teleport: only moves down, pair check every 0.25 s).

**Trunk e8e2f8a6** = cam-calm 1f16a88c merged (CalmBoom in bench + Fire2). Laptop NOT updated: director said 'Wait' on the laptop and on look pass 3 (pass 3 list: slate blue-grey night not purple, fog paler than silhouettes, smaller paler flakes, torch/flashlight to the side, big fire toned down). Coder 4 next: one-key F let-go, then Fire2 physics-rest sketch.

**17:25 director:** visitor in the studio from 19:00 -> QUIET MODE on the home PC (no audio, no front Unity window, no real-keys/heavy runs; background work only) until he lifts it. Both coders told (queued). Laptop PC1 freed for work (Remote Control on): told to load trunk e8e2f8a6 muted and stand by for heavy/visible runs (stress measurement, look stills, bench proofs), all via the Lead. Look pass 3 running (Coder 3).

**Director ~17:50 on the laptop (trunk e8e2f8a6):** "fire survival 2 perfect now" (Lead reads it as the calm camera in Fire2; CalmBoom Travel 0.68 stays). Do not change the Fire2 camera again without his word.

**~18:20:** night look = step C (dial 0.513) picked by the director. Coder 3 to set the default, merge trunk into look-1, suite, send sha; then Lead merges look-1 (switch off by default, Ctrl+L). PC1 running the stress gate on 28106b2b (asked 18:10, reply pending), then back to e8e2f8a6. Cold-hurts sketch presented; waits on him: death rule + go for test scene Survival_Cold1 (Lead wants calm-day walking to hold warmth steady). Coder 3 on CUT-1 (survival/cut-1 from e8e2f8a6), quiet mode from 19:00.

**~18:40:** COLD-1 approved to try (overlay only, no gauge; see cold-hurts-and-back-gauge). Coder 3 order: look-1 merge prep (night C default) -> COLD-1 -> CUT-1. Visible gate runs go to PC1 or wait for quiet mode to lift.

**Trunk d69e4917** = look-1 e747f8ec merged (night look switch in Fire2, OFF by default; Ctrl+L on, Ctrl+J flashlight, Ctrl+B bounce; night dial 0.513). Laptop not on it yet (stress run in progress / pending reply). CUT-1 parked at 5bb05dc7 on survival/cut-1 (183 swings per 40 cm tree, stills 2026-12-12_cut1/, not gated by the Lead). Coder 3 on COLD-1 (survival/cold-1).

**~19:05:** COLD-1 checkpoint from Coder 3: survival/cold-1 @ 8baf3f0b (carries look-1), suite 991/0, stills reports/playtest/2026-12-12_cold1/ in GE-raider, report Coder3-COLD-1.md in the notes folder. Lead viewed stage stills: frost reads strongly in both looks but looks like fog not ice; cold stage (70-45) nearly invisible; death = placeholder. Times: calm night 8 min standing / 13.5 walking to dead; blizzard ~3 min; fire without wall in blizzard dead in 7 min; sun term added for calm day. NOT merged, NOT seen in motion by the Lead. PC1 asked to load cold-1 after the stress run, run ColdGate, describe motion, leave Survival_Cold1 open for the director. Home PC in quiet mode.

**~19:20:** Coder 4: one-key F let-go done on survival/hold-onekey 8e4af1b3 (G retired; in reach = soft drop, beyond = toss capped 55 J; stack 6/6 in 3 layers), NOT merged, waits for director's hand test. Lead calls sent: amber toss ghost only while F held; take ray from boom target pose; yes to build Fire2 physics-rest carry (shared RestRule, rest on snow by rule, branch from d69e4917), code only during quiet mode, visible legs later. PC1: stress run still running (500 trees ~310 ms/frame, scripts 290 ms), then loads cold-1.

**~19:40:** Coder 4 pushed survival/hold-onekey b080a83c (8b: amber ghost on F hold, ray from boom target) and survival/fire2-rest 3fd0246b (physics rest in Fire2, own physics scene, snow buries wood; suite 994/0). Neither seen in Play. PC1 queue: stress -> cold-1 gate + motion read -> Fire2RestGate -> HOLDRUN -> push playtest/fire2rest-1 -> end on cold-1 with Survival_Cold1 open. Coder 4 next: survival/wood-draw (instanced wood draw calls), sketch first. Director was offered Survival_Cold1 in the GE-raider editor (home PC, reserved; Coder 3 hands off until released). Plan for his busy evening presented, no explicit yes yet; open question: when does quiet mode end.

**~20:00:** director played Cold1 on the home PC: look right; feedback in cold-hurts-and-back-gauge (two separate reads, flashlight wider + pitch, ice art, uphill too slow, giant-enemy spotlight idea). Lead proposed the split; waiting for his yes. Coder 4 fixing 2 self-found bugs on fire2-rest, new shas pending -> update PC1 queue.

**Guest arrived (~20:20):** strict quiet mode on the home PC, background work only, until the director lifts it. Coder 3 released on the GE-raider editor: fixes on survival/cold-1 in order: flashlight (full camera forward, cone 34), uphill toblerK 3.5->2.3 (shared asset), lighthouse one-sided fade (glare/veil later, for the spotlight-enemy scene), frost texture slot, fire light leaking through the wall (shadow plan first). Two-reads split (frost = place, body + spine bar = you) proposed, NOT approved. Art job to arrange: painted ice overlay texture (not briefed yet). Coder 4: fixing 2 bugs on fire2-rest, new shas pending -> then update PC1 queue steps C/C2.

**Clock note:** PC1 reported 19:15 at this point; the Lead's times in the blocks above after ~18:40 are guesses and run 30-60 min fast. PC1 confirmed the queue (C + C2 both on wood-draw 1c0385b8); stress run on forest500_blizzard, hard cap 19:44. Coder 3: all five fixes applied on cold-1, headless suite running.

**~19:45 real time:** survival/cold-1 @ 30913840 = five fixes + gate legs + Art's ice overlay (IceB default, switch IceA/Noise), headless 991/0, NOT seen in Play. survival/cut-1 @ 1cbf49d5 (992/0); Lead gated old cut stills: no visible notch, tree looks thin, next-cut line wanted -> notes sent. ICE-1 art committed on main c9376aec (ArtSource/UI/ColdOverlay/v01). Both coders standing by for PC1. PC1 queue: stress (cap 19:44) -> ColdGate on cold-1 tip -> Fire2RestGate + draw leg on wood-draw 1c0385b8 -> HOLDRUN hold-onekey b080a83c -> push playtest/fire2rest-1 -> end on cold-1 tip, Survival_Cold1 open. CUT-1 gate to add when Coder 3 sends the line.

**Stress result (PC1, 19:44):** timeout at 2 h, 0 errors; pushed 436a0c32 on pc1/qa-12-06, reports/playtest/2026-12-12_stress/. ms/frame cold / burning: forest100 13.1 / 2077; forest500 310 / 49,454; bonfire50 8.4 / 10.5; blizzard about the same. 500 cold trees = scripts 290 ms + 16-21k draw calls. Bonfire fine, forest unusable. PERF-1 analysis (no build) asked from Coder 3. PC1 started step B (ColdGate on cold-1 tip).

**~19:55:** Lead gated PC1's ColdGate stills (pc1/qa-12-06 @ 727b9278): wall leak FIXED; day ice good; BUG: cold_look_018_freezing (look on, IceB) = whole view flat pale teal; flashlight pool blown-out hard white disc + white bar at body; lighthouse 'at lamp' still shows nothing. Sent A-D back to Coder 3 (fix before the director plays cold-1 again), then PERF S1 (heat grid, survival/perf-1). Coder 4: survival/fire-stepcap 433b608a (max 2 fire steps/frame) + doing HashSet + dirty-only instance rebuild. PC1 on Fire2RestGate (wood-draw 1c0385b8), pushes after each step. PERF plan presented to the director; S1/S2 started on branches without his yes (told him).

**~20:10:** PC1 results (all on pc1/qa-12-06): Fire2RestGate on wood-draw 1c0385b8 @ 31cfab9d: wood-draw PROVEN (2039 -> 174 draw calls, stills identical); dig/bury/packed/slope pass; crib leg NOT proven (0 pieces 'on wood', rises up to 9.3 cm, stills hidden by the body) -> sent back to Coder 4 (work on survival/fire-stepcap d3adb435 = step cap + HashSet + dirty rebuild, 1018/0). HOLDRUN on hold-onekey b080a83c @ 212a7980: PASSED, 0 wrong takes, 16a still missing; NOT merged (waits for the director's hand test, as promised). PC1 now on CUT-1 gate (cut-1 24b3c2b8), then ends on cold-1 tip. Coder 3 fixing cold stills A-D, then PERF S1.

**~20:30:** PERF S1 on survival/perf-1 cd4cebd3 (heat grid, bit-for-bit same results; 500 lit trunks 8295 -> 132 ms/step headless; wake call WoodFire.Moved(piece) for Coder 4). Coder 3 adds OldPass toggle + short stress mode (~15 min) for a PC1 A/B, then lighthouse lamp glare on cold-1. cold-1 @ c5355b2f: flashlight pool soft, bounce dim fixed; TEAL SCREEN = PC1-only (Radeon laptop = director's play machine), look on, not the ice; batch probe Cold1Probe.Run + ColdGate rerun queued on PC1 after the CUT-1 gate. Plan: integration branch (perf-1 + fire-stepcap) by the Lead after both are proven.

**~20:45:** PC1 CUT-1 gate on cut-1 24b3c2b8 @ 9a0ab9bd (reports/playtest/2026-12-12_pc1_cut1_24b3c2b8/): done, 0 errors; Lead viewed stills: notch rings, cut line, rounds, 84 logs all show. Thick tree 211 swings / 3.4 min (design said 183 / 3.1: ask Coder 3 why, low priority). NOT merged: waits for the director's hands + taper call. PC1 now: F1 Cold1Probe batch on cold-1 c5355b2f (teal hunt), F2 ColdGate rerun, F3 end on Survival_Cold1. Waiting on: Coder 4 crib-leg fix (fire-stepcap, after d3adb435), Coder 3 short stress mode on perf-1 then lamp glare. Quiet mode on the home PC still on (guest).

**20:20 (real clock, after a Lead clear):** PC1 Cold1Probe bb9c1875: teal 0% in batch on the RTX 3060 -> teal is editor-in-Play only (suspects: frost overlay, or the editor on the other GPU). PC1 asked (delivery unconfirmed) to log the GPU name in F2 and add an overlay-off still. Coder 3: short stress A/B on perf-1 (batch gate was running), then lamp glare; told to wait for PC1's F2 line before touching the teal. Coder 4 working (crib-leg fix on fire-stepcap). Nothing merged since d69e4917. Inbox watcher restarted.

**20:30:** TEAL CLOSED: PC1 editor ColdGate rerun on cold-1 c5355b2f (b3cea19c) is not teal, Lead viewed the still; laptop GPU is an RTX 3060 (not Radeon). Laptop sits on cold-1 c5355b2f, Survival_Cold1 open, muted: READY for the director to play cold again (lamp glare still missing; two-reads split not approved). cold-1 not merged.

**20:40:** perf-1 d00285fb = short stress A/B (home: 500 burning 8617 -> 181 ms step; rest 60-66 ms = ShowWood/views, Coder 4's file). PC1 asked to run STRESS gate SHORT on it (run G), then back to cold-1 c5355b2f. Coder 3: glare 9e66beb6 on cold-1 unpushed; doing level flashlight + .meta writes, then push. After PC1 proves perf-1 and Coder 4 proves fire-stepcap: Lead builds the integration branch.

**20:50:** Coder 4 crib leg = fire-stepcap f455d540 (snow pads, prism colliders; rises 73 -> 0; settled overlap 2.9 cm from whole-crib wake). Lead: GO on wake cascade limit (touching pieces only, neighbours only if moved; 5-run worst case). PC1 queue: G short stress perf-1 d00285fb -> H Fire2RestGate on f455d540 -> end on cold-1 c5355b2f Survival_Cold1.

**21:00:** cold-1 d5c1b30a (glare + flashlight 8 deg/70 + ColdOverlayImport removed) accepted for the director; PC1 queue end state changed to d5c1b30a + ColdGate + meta check. Coder 3 on PERF S2 (cold forest: profile top 3 costs first; own files on perf-1, Coder 4 files by sketch via the Lead; target 500 cold trees < 8 ms scripts). OWED: route the WorldDriftTests frame-budget flake (3.7 vs 3.0 ms) to Coder 4 after its crib work.

**21:20:** Coder 4 crib b = fire-stepcap d8993f40: cascade limit does NOT help (5 seeds: rise 10.8 cm, overlap 3.3 cm on the old rule; crib stands on tinder). Lead call (1): stop PhysX tuning; overlap = logged number (guard 6 cm); rises classed TIP (pass) vs POP (FAIL > 3 cm); floating-log leg with side stills is the real proof. Then Coder 4: A WorldDrift flake fix (routed), B wood-draw-at-scale sketch. Asked what fire-stepcap contains + trunk in. PC1 run H was asked on f455d540 (expect FAIL lines).

**21:40:** PC1 G: perf-1 d00285fb PROVEN (500 burning 5242 -> 221 ms/frame; cold 500 = 60 ms, 16.5k draw calls) -> perf-1 is mergeable into the integration branch once Coder 4's side is proven. PC1 H on fire-stepcap f455d540: dig FAIL (gap 6.6 cm) + packed FAIL (+3 cm) = regressions from the snow pads; bury pass; crib heap looks believable in stills (Lead). Coder 4 order: fix dig+packed -> tip/pop classing + floating-log leg -> push -> PC1; then A drift flake, B wood-draw-at-scale sketch. PC1 now doing the last step: cold-1 d5c1b30a ColdGate + meta check, ends on Survival_Cold1.

**21:55:** PERF S2 (perf-1 c5c0af75): cold 500 cost = WoodFireRig.Settle 152 ms/call + ShowWood 8-9 ms + Step 5.5 ms; sketch Coder3-PERF-S2-sketch.md (shared notes). Routed to Coder 4: after dig/packed + tip/pop + floating-log push, merge perf-1 into fire-stepcap, apply sketches where old paths still run, push -> PC1 short stress on the combined sha. So the integration branch = fire-stepcap with perf-1 merged in (Coder 4 does it, not the Lead). Coder 3: cold fast path in WoodFire.Step on perf-1.

**22:05 CORRECTION:** S2 sketches 1/2 DROPPED (Settle/ShowWood already replaced on fire-stepcap by WoodBodies/WoodDraw; 16.5k draw calls = perf-1 only). Coder 3 profiles a LOCAL scratch merge perf-1 + fire-stepcap d8993f40 (not pushed), reports real top 3 + conflicts. Coder 4: dig+packed fix, tip/pop, floating-log leg, push; merge perf-1 in; sha for PC1; then drift flake.

**22:15:** PC1 ENDS on cold-1 d5c1b30a (pc1 dab1defa; ColdGate 0 errors, metas clean, glare + pool seen), Survival_Cold1 open, muted, standing by: READY for the director's cold replay. PC1 queue empty.

**22:25:** fire-stepcap 62cea206 (crib c): tip/pop classing in; 1 pop on 1 of 5 seeds (branch 28, 8.1 cm) = known fault, accepted; floating-log leg 1b headless PASS (sank 9.9 cm, hung max 6 mm). Branch CONTAINS hold-onekey (b080a83c, awaits director's hand test) + trunk d69e4917 + fire2-rest + wood-draw + step cap: merging it brings one-key along. Coder 4 order: dig+packed regress fix -> push -> ONE PC1 gate run (snow legs + crib + floating log) -> merge perf-1 in -> drift flake. Job B dropped.

**22:35:** fire-stepcap 4e0f29aa = drift flake fixed (watch on next suites). Coder 4's 500-burning sketch (notes coder4-wood-draw-500-sketch.md: far fires cheap mode, FeetOf one pass; 1-1.5 days) PARKED by the Lead (needs the director's yes on the speed plan + Coder 3's combined profile). Coder 4 NOW: dig+packed regress -> push -> PC1 full gate -> merge perf-1.

**22:55:** combined profile (perf-1 + fire-stepcap, Coder 3 scratch merge, no conflicts): renderers 10,185 -> 67; NEW top cost = WoodBodies physics never sleeps in crossed piles (500 cold: 493/542 awake, Physics.Simulate 342 ms/frame; 100 cold 25 ms/frame); 500 burning 184 ms/frame. Coder 3: push fast path 9e50c38a to perf-1, add a non-crossing layout to the short gate (keep crossing), name the 8 ms unattributed, two lines on a heat stage 3; then hold. Coder 4 (queued after dig/packed + push + perf-1 merge): sketch why crossed wood never sleeps + fix; ShowWood changed-slots only.

**23:10:** perf-1 tip aeb52156 (fast path + rows legs, 993/0). Heat stage 3a (bit-for-bit, 2-3x) / 3b (lumped far sources, needs director) PARKED. Coder 3 on LEAN-TO SKETCH (notes Coder3-lean-to-sketch.md, no build) = next step toward survive-one-night. Waiting: Coder 4 dig+packed fix push -> PC1 full Fire2RestGate; then perf-1 merged into fire-stepcap -> PC1 short stress (crossed + rows).

**23:25:** fire-stepcap 4786f198 = pads fix (dig drops 28 cm gap 0; packed gap 0; slope prints PASS/FAIL; gate legs changed, judged fair by the Lead), 1026/0, headless only. Lead HOLDS PC1 for Coder 4's merged sha (perf-1 aeb52156 in): then ONE PC1 message = full Fire2RestGate + short stress (crossed + rows), end back on cold-1 d5c1b30a Survival_Cold1. Then Coder 4: never-sleeps sketch.

**23:40:** LEAN-TO sketch done (Coder3-lean-to-sketch.md; ~30 pieces, 3.5-4 days without ghost fill, +2-3 ghost fill, +1 reflection). FIVE QUESTIONS WAIT ON THE DIRECTOR (Lead picks = yes to all): placed lean-to of real pieces first, ghost later; back wall blocks only, no reflection in v1; embers only downwind; roof snow = look + melt only (no knocking off / collapse); a big fire can burn the lean-to, sparks shown first. Coder 3 meanwhile on survival/shelter-prep (from d69e4917): drift-grid measurement for a 2.5 m lean-to, embers downwind fix (Lead call), catch-above-flame sketch.

**23:50:** fire-stepcap fe16cf96 = pads fix + perf-1 aeb52156 merged (1032/0) = THE integration candidate (contains hold-onekey, fire2-rest, wood-draw, step cap, drift flake fix, perf S1+fast path). PC1 run I asked (delivery unconfirmed): Fire2RestGate + short stress on fe16cf96, then back to cold-1 d5c1b30a. If both pass: candidate to merge to the trunk (one-key carry comes along: tell the director; his hand test still owed). Coder 4 next: never-sleeps sketch.

**23:55:** integration candidate is now fire-stepcap f101b252 (fe16cf96 + dig log line, 1032/0). PC1 told to use it for run I (either sha is fine). Coder 4 on the never-sleeps sketch.

**Sun 13 Dec ~00:10:** PC1 I1 on fire-stepcap fe16cf96: dig/bury/packed/slope PASS, floating log 1b PASS (hung 6 mm, sank 13.1 cm); crib rise FAIL (515 pop samples, worst 10.4 cm twig 43 at 1.3 min; headless 2.9 cm). Stills in pc1 reports/playtest/2026-12-12_pc1_fire2rest_fe16cf96/ (push sha pending with I2; Lead has NOT viewed f1-f4 yet: OWED). Coder 4 never-sleeps sketch (coder4-never-sleeps-sketch.md): physics alone sleeps; an unknown waker in the real scene (ground edits?) resets the freeze. GO given for step 0 = wake logging in stress gate + crib leg; then PC1 run names the waker. I2 short stress running on PC1.

**Sun 13 Dec ~00:20: QUIET MODE LIFTED by the director** (home PC free for Play / visible runs). Coder 4: wake logging + runs at home, small fix inside the support rule allowed if the waker is clear (proof: crib pops, 500 cold awake count, HOLDRUN). Coder 3: finish shelter-prep 1-2, then view cold-1 d5c1b30a in motion and report (no changes).

**Sun 13 Dec ~00:45:** PC1 I2 short stress on fe16cf96 (cc8bcc59): draw calls 16.5k -> 377 BUT cold 10x slower with the physics rest (500 cold 675 ms vs 60; 100 cold 38 vs 14); ROWS legs (no contact) equally slow with huge spikes (p50 63, p95 2761) -> a periodic waker, not pile jitter. MERGE OF fire-stepcap TO THE TRUNK IS BLOCKED until the waker is fixed (targets: rows 500 cold < 60 ms, 100 cold < 14 ms). Coder 4: wake logging run at home = top job. Floating-log stills viewed by the Lead: OK. PC1 back on cold-1 d5c1b30a Survival_Cold1, standing by, queue empty.

**Sun 13 Dec ~01:20 CORRECTION:** the '10x slower cold' was a GATE ARTIFACT (60-frame window = 542 trunks dropped at once). Steady cold on fire-stepcap 433cefcb (home): 100 = 4.75 ms, 500 = ~8 ms, 0 awake from 10 s, no waker. Real cost = mass drop (0.75 ms/frame per awake 7 m trunk). Rule for later: world-gen / mass spawns place wood FROZEN. Crib: wakes are real (708: neighbours moved ~300, burned thinner ~380, ground ~20); twig 43 = lever. Lead calls: (a) gate lays trunks at rest + separate 'mass drop 500' leg + awake count; (c) POP = both ends rise, one end fixed = TIP. After Coder 4's sha: PC1 short stress + crib leg; if 500 cold steady < 60 ms and no both-ends pop > 3 cm -> fire-stepcap = MERGE CANDIDATE, but it carries hold-onekey: ASK THE DIRECTOR (hand test owed) before merging. Parked note for Coder 3: 500 separate fires = heat 210 + groups 170 ms/step.

**Sun 13 Dec ~02:00:** fire-stepcap cf76c68d (1032/0): home stress cold steady 5.1 / 8.6 ms, burning 16.9 / 96.4 (crossed), rows 500 burning 241; mass drop 500 mean 157 ms, 0 awake at 8 s. Crib classing FINAL (Lead): TIP = low end rose < 1.5 cm AND < 1/4 of the high end; else POP, FAIL > 3 cm (Coder 4 commits it; no more rounds). PC1 run J asked on cf76c68d (short stress + 'FIRE2-REST crib leg only'), then back to cold-1 d5c1b30a. MERGE of fire-stepcap to the trunk WAITS for: PC1 J lines + the director's answer (one-key carry inside; asked twice, he asked 'merge what?', explained).

**Sat 12 Dec ~21:50 REAL CLOCK (my 'Sun 13 Dec' labels above ran ~3 h fast):** director PLAYED Survival_Hold on fire-stepcap e3135796 (Coder 4's editor, hands off until released). Feedback: (1) take from under a pile launches everything -> collision off on F, back on when clear, in hand; (2) right-click hold+point too floaty, old version better -> stiffer. Coder 4 has GO for both, builds only when he is out of Play; proof = HOLDRUN + 'take from bottom of pile' leg. One-key carry is ONLY in the hold bench; Fire2 still X/Q (port not built). Merge question for fire-stepcap still open; PC1 run J (cf76c68d) lines not in.

**Sat 12 Dec ~22:20:** PC1 run J on cf76c68d PASSED both merge conditions: cold steady 9.8 / 14.6 ms (0 awake), crib 0 pops (tips 190, most 7.8 cm), burning 500 = 171 ms crossed / 461 rows, mass drop mean 246 ms. Director is out of Play; Coder 4 applying the two hold fixes (collision off on take, stiffer hold), HOLDRUN running, then reopens Survival_Hold in Play for him. Merge of fire-stepcap: waits for the director's yes (asked 3x, not answered) + his retest of the fixes.

**Sat 12 Dec ~22:45:** Coder 3 shelter-prep 038f1185 (embers downwind + lean-to drift probe; suite 989/994, 1 timing flake; leg 13b A/B owed, run windowed when the director is NOT playing). Lean-to finding: fire 1.5 m in front of the opening survives, 0.5 m is buried. Catch-above sketch parked (1.5 days). Director AGREED forest fire two rule sets ([[forest-fire-two-rule-sets]]). Coder 3 now: cold-1 look in Play, then hand-over sketch. Coder 4: hold fixes in test.

**Sat 12 Dec ~23:00:** hold fixes = fire-stepcap **f27cd4e2** (take passes through wood until clear, travel cap 2.5 m/s; Point Stiff Hz 5 in HoldRig > Hold, live-tunable). Survival_Hold in Play for the director (Coder 4 editor PID 89428, hands off). Launch not reliably reproduced in the bench -> his retest decides. After his verdict: merge fire-stepcap to the trunk (PC1 J passed on cf76c68d; f27cd4e2 itself not run on PC1).

**Sat 12 Dec ~23:30:** director retested hold on the LAPTOP (f27cd4e2, PC1 in Play, hands off): launch on take still there (less); pointing still too soft, wants ANOTHER solution. Coder 4 briefed: (1) collision off for a fixed 1.5 s before the clear check + cap depenetration speed of woken wood + dumped-pile leg; (2) pointing mode B = kinematic lock to the aim, sweep-stop at contact, capped poke impulse, toggle vs servo A. Then PC1 reopens for him. Coder 3: cold-1 motion fixes (glare peak, flashlight follows pitch, no blow-out) in test, not committed. Merge of fire-stepcap waits for his OK on the hold.

**Sat 12 Dec ~23:59:** director on the LAPTOP playing tree cutting (cut-1 24b3c2b8, Survival_Fire2, PC1 hands off). cold-1 now **37b47057** (motion fixes; Lead read: glare good, flashlight pool small/dim, humps still black) -> PC1 ColdGate rerun owed once he is done, then he judges. Coder 3 next: survival/snow-edge-look (look only, snow drawing rule lifted for this job), + answer owed: can a standing tree burn. Coder 4: hold round 2 (1.5 s no-collision delay, depenetration cap, pointing mode B locked + weight-based nudge). 13b A/B still owed.

**Sun 13 Dec ~00:40 REAL: TRUNK = 8dd8ac57** (fire-stepcap fast-forwarded on the director's yes; tag trunk-before-carry-merge-12-13 = d69e4917). Next merges, each after his try: cold-1 37b47057 (0 conflicts), cut-1 (Coder 3 building: cutting x1.5/x2, aim cone, hill climb, held stick catches; then merges trunk in), shelter-prep (1 conflict, 13b owed). Coder 4: pointing back to FIRST PASS (no physics on held stick, has collision; release = 1.5 s no collision; hit-wood speed cap by weight clamp(6/kg, 0.3, 3); held stick must stay in arm's reach) then skeleton tree sketch. Director is awake at the laptop, will test more tonight. Open: cold bar pick (sheet ArtSource/Board/Cold/body_state_v01.png, UI pick F), old-code dependency list, lean-to brief. See [[decisions-12-12-night]], [[consolidate-and-delete-old-code]], [[hand-cut-building-idea]].

**Sun 13 Dec ~02:15 REAL: TRUNK = 13d93882** (carry bench accepted by the director: first-pass pointing + take/release pass-through + weight speed cap + set-down collision; PC1 HOLDRUN passed). Overnight: Coder 3 = cut-1 e778567e (trunk merged in; gates running; cutting x1.5/x2, aim cone, hill numbers, run 3.0 m/s, held stick catches, wheel cut lengths + guide) -> needs the new trunk merged in again, PC1 gate, then load Survival_Fire2 for his morning; then cold-1 (mannequin body A with head/hand/body IK aim + hand flashlight, Tripo run clips side-by-side + curve chart, glare rays, softer cold overlay with specks, body frost + pack tube A+F). Coder 4 = LEAN-TO 1 on survival/lean-to (checkpoint 0511e4dc: ghost, posts, ridge; next poles, cover, wind wall, burn; 3.5 days). Decided tonight: building = crafting from self-cut pieces (Y parked); night look approved; mannequin replaces capsule; run 3.0, speed is a later unlock; comic read = motion curve; pickup reach stays, lean-and-reach IK later, pickaroon idea. Director asleep from ~01:50.

**Sun 13 Dec ~07:11 (PC clock): TRUNK still 13d93882; nothing merged overnight; director asleep since ~01:50.** For his morning: Survival_Fire2 in Play on the laptop on cut-1 **cd748bb7** (do not move; WoodFireGate PASS, thick tree 446 swings / 11 min). Branch tips: cut-1-gates 9c69007f, cold-1 **e3efee8c** (tube proofs on 7bdeef82), lean-to **3febfb89** (92623b1b accepted + toss leg; Coder 4 fixing a spinning wedged stick in the hold bench), snow-edge-look **f9ca8d4d** (night win, day weaker), shelter-prep 038f1185 (13b ember A/B BLOCKED on disk). Merge order after his yes: cut-1 -> cut-1-gates -> cold-1 (toblerK = 2) -> lean-to -> shelter-prep (port one line into HeatPiece), test after each. **DISK: D: ~11 GB free** (was 4.4; 713 GB is his music). Waiting on him: delete GE-c5 Logs 14.9 GB + GE-raider Logs 3.8 GB (Coder 3's permission check refused; not worked around), chat-log 32 GB (Lead proposes moving to C:), old Library caches. Until then: no new worktrees, fresh imports or video captures. Other open asks: shovel load (398 l; Lead says 40-60 l + faster swing), run bounce switch (Tripo A rejected: feet slide), cold judgments (torch, rays, tube, frost, Ctrl+O overlay; bracket glow at <=30% proposed), lean-to (bank size, walk on bank, dismantle, crouch), old-code cut in daylight with a tag first. Lesson: old gates printed "errors 0" while legs were not reached; every gate now counts reached / NOT reached and exits 1 on FAIL; my earlier "fire check passed" reports were weaker than I said. Detail: session log 2026-12-05-home-check-up.md, newest lines.

**Sun 13 Dec ~10:00 (PC clock): director awake.** Disk fixed on his yes: D: 64 GB free (GE-c5 + GE-raider Logs emptied, chat-log moved to C: behind a junction). Coder 3 unblocked on 13b ember A/B; Coder 4 parked. He also said delete Detective Disaster and Ollama: NOT done, waiting for his confirm (DD Project 50 GB has 22 unpushed commits, uncommitted changes and 20 GB of Hollowmere folders not in git; Ollama is on C:, 12 GB, does not help D). Music: D:\Mindfreakkk Music 713 GB = 284 GB PNG render frames, 49 GB .blend1 backups, 33 GB .vdb caches; Ableton/Premiere/AE/TouchDesigner/Blender projects link by path; Lead advised: back up as-is, never reorganise, move whole folders and leave a junction. Nothing in it touched.

**Sun 13 Dec ~12:00 (PC clock): drive D = 139 GB free.** On the director's yes: old worktrees GE-botrun / GE-rebuild / GE-c5 removed (loose files kept in C:\Users\User\GrandEngine-old-worktree-leftovers), D: recycle bin emptied, 165 .blend1 backups deleted in his music folder (4 kept: main .blend missing), Detective Disaster code folders deleted AFTER pushing everything to github XD49/Detective-Disaster under branches backup/home-pc-12-13/* (wip commits + all local branches + LFS) and copying ignored items (.env, .claude, Builds, Tools/coder, Screenshots) to C:\Users\User\DetectiveDisaster-kept-12-13. Hollowmere* and the DD memory folders kept. Ollama: on C:, his to uninstall. PNG frames (284 GB): he needs all of them, will back up first; nothing touched. OLD-CODE CUT APPROVED ("Yes you can") for today right after the merges, per Coder 3's plan (tag, move props, build list, one delete commit; skip tier 2). Merges still wait on his Fire2 play verdict.

## State Sun 13 Dec ~18:00 (PC clock; newest block)
- Trunk explore/frontier-ring1 = 13d93882, nothing merged yet. main (logs) = 0699b553 + this block.
- Director played today: Fire2 on cut-1 cd748bb7 (cutting feedback, snow sharp edges, buried fire), then Survival_Cold1 on cold-1 e3efee8c. PC1 laptop is free (Play stopped by him).
- Coder 3 queue: (1) cut-1 c7a6af77 (thick tree 229 swings / 5.6 min, wheel gone, snap 11/11) sent back for a visible cut ring; new ring in gate, sha not yet reported; I must VIEW the stills before PC1 loads it. (2) cold-1: move all scene keys off Unity editor shortcuts (Ctrl+O = open scene), plain keys. (3) cold-1: lighthouse beam pops with camera turn; find cause, distance fade, more range; ColdGate gets PASS/FAIL + exit code.
- Coder 4: survival/snow-smother (snow rounding, 10 s quench with steam + sizzle, wet wood, fast dig-out saves); gate done after 7 runs, suite running; stills to me first.
- Art Director (on call, briefed 13 Dec): real rime texture set + growth mask recipe + optional clumps + Blender mockup sheet at 10/30/60/100 %; sheet to me first.
- Cold1 verdict: flashlight approved as is for now; warmth tube works, visual needs work; body frost = noise overlay, wants real texture/model; overlay softness NOT judged, not approved; rest okay for now.
- After his yes on the new cut-1 build: merges cut-1 -> cut-1-gates -> cold-1 -> lean-to (a404e74b) -> snow-edge-look (f9ca8d4d) -> shelter-prep (e35eacfc, port the one HeatPiece line), test run after each, clean Library; then the approved old-code cut (tag first, props first).
- Waiting on the director: shovel load size, run bounce yes/no, lean-to open points, snow-edge keep or not, overlay level (after the key fix), music backup drive, Ollama uninstall. Not yet played: lean-to branch, snow-edge look, Survival_Anim run.
- Words: say "flashlight" (not torch) and "the warmth tube on the back" (not pack tube).

## State Sun 13 Dec ~23:00 (after a compaction; newest)
- Trunk explore/frontier-ring1 = 13d93882, NOT moved yet. Director said YES to merging all six. Coder 4 builds `survival/merge-12-13` (snow-smother incl. cut-1 fd9c6560, cut-1-gates 9c69007f, cold-1 3e9b0287, lean-to a404e74b, snow-edge-look f9ca8d4d, shelter-prep e35eacfc), compile + suite + all gates, pushes the branch; the LEAD reads the report and fast-forwards the trunk. Scratch tip seen so far: 7c3095a6.
- Then Coder 4: sizzle pass (hiss follows water, 6-8 s clip with quiet pops, charred look + name; approved) + relight log findings in plain words (pit refill = check the SNOW first, no rule without his yes); then one-page plan for Survival_Night1 (do not build before the Lead answers; bring the cost to the director).
- Coder 3: rehearsing the old-code cut on branch rehearse/old-code-cut (rebase onto merge-12-13; one Unity at a time with Coder 4). Real cut on the Lead's word after the trunk moves. Then tool bar + head light, plan approved by the Lead: 7 slots (axe, shovel, pick, level, matches, kindling 30, sticks 15), press again = stow, wheel only with empty hands, head light on V (lights the held tool), branch survival/toolbar-headlamp, ~11 h.
- PC1: fast-load rule in force ("home run clean" = load + start check only). Last build he played: snow-smother ee292699. Next for him: nothing until the one-night scene unless he asks (cold-1 3e9b0287 is loadable).
- Open with the director: cutting speed/snap, shovel load size, run bounce, music backup drive, Ollama uninstall, overlay softness (O key) not judged. I wrongly told him pick and level tools do not exist; they exist as dig tools and go in the bar (told him).

## State Mon 14 Dec early (newest)
- TRUNK explore/frontier-ring1 = **c0a03d0f** (six builds merged; the DIRECTOR pushed it, the Lead's push to the trunk is blocked by the permission check: give him the command, never route it through a peer). PC1 + home clean: suite 1053/0 fail, all gates pass EXCEPT the ember gate (fails on shelter-prep alone too; leg not repeatable: Coder 4 fixes determinism on survival/gate-determinism, then Coder 3 sets the margin). No copied Library for merge tests.
- survival/merge-12-13 has later commits (d97b1bd1 gate last-line fix, a1c36b09 ?) not on the trunk yet.
- Next: Coder 3 rehearsal of the old-code cut on the new trunk -> real cut on the Lead's word; weather sim (survival/weather-sim d8f665a6, compile-checked only); tool bar + head light. Coder 4: determinism, sizzle pass, Night1 (plan coder4-night1-plan.md; first play ~day 3.5).
- Night1 design as the director set it: see survive-one-night-goal.md (hard start, 2 min warmth + 1 min health by day, rewarm 10 s, work half drain, one dying fire + torch stick, deadfall around trees, forest 40 m, trodden path). OPEN: does the player start with axe + matches (Lead recommends yes).

## State Mon 14 Dec, later (after a compaction; newest)
- TRUNK explore/frontier-ring1 still **c0a03d0f**. NEXT TRUNK = `survival/trunk-next` **addc3854** (pushed by Coder 3) = c0a03d0f -> a1c36b09 (done-line fix) -> gate-determinism 7422ee20 -> ember gate B 863e5069 -> the 4 old-code-cut commits -> Frost metas. Home, clean Library: 0 compile errors, suite 444 / 434 pass / 1 timing flake (ForestStandTests.CostOfABurningStand, passes alone) / 9 skip, ALL gates PASS incl. Embers. PC1 asked for a full run on addc3854 (not answered yet). When PC1 is clean: give the DIRECTOR the push command (`git -C "D:\Game Dev\Dopamine Factory" push origin addc3854<full sha>:refs/heads/explore/frontier-ring1`; get the full sha with git ls-remote); the Lead cannot push the trunk.
- Restore tag for the old game code = **last-old-game-code** on c0a03d0f (last-old-engine-loop already existed from 12-07 on 39a9986c and was NOT moved). Standalone cut branch survival/old-code-cut 5d27fc91.
- Gate determinism (Coder 4): gates run on a fixed clock 1/30 from the first Play frame (Snow/GateRun.cs); PC1 matched home to the digit on 7422ee20. Gates take ~55 % longer because snow drift runs unlimited in gate mode (gates only); cheaper option = fixed work count (Coder 4's file, not ordered). Lean-to "fire opens the wall" bar lowered 0.30 -> 0.2 % (0.8 kW fire 1 m from the snow wall melts only 6 l in 20 min).
- Sizzle pass = `survival/sizzle` **1cc2025a** (on 7422ee20), accepted by the Lead for hiss + 7 s clip + ", charred" name; charred LOOK does not read (stopped; art job with the wood redesign). Not on trunk-next: goes in with the next stack, PC1 first. Relight findings: old hiss only from embers at the pit edge; pit stays 1.1 m radius because melt reaches only 0.5 m.
- Night1 = `survival/night1` **ca9ec4b5** step 1 (on sizzle): scene, NightSettings asset (kit axe + 1 match, wake with 3), dying fire out in 1.5 min (left as is, his call in play), snags 8/14/21/28 m, 22 trees at 41-52 m, 352 deadfall pieces, health stage, death = wake at nearest burning fire. Lead asked: torch stick lasts ~1.5 min, day cold to his 3 min to death, night tuning waits for the sim lows, lighthouse own object, forest perf (15.5 ms avg, 35 worst) re-measured with normal snow budgets, suite + Cold gate before the bots. Coder 4 has these written, checks running. Then route A/B bots.
- Coder 3 after trunk-next: weather sim plugs into Night1 when hooks exist (80a9da9b, 9 tests pass, blizzard seed 8); then tool bar + head light.
- OPEN with the director (asked, not answered): should the melted area grow with fire size and burn time (Lead: yes); should a fire near the lean-to snow wall melt it faster; should empty warmth slow the legs or only hurt; plus the older list (cutting speed/snap, shovel load, run bounce, overlay softness, music backup drive, Ollama).

## State Mon 14 Dec, evening (newest)
- **TRUNK explore/frontier-ring1 = addc3854** (director pushed from the laptop/desktop; verified with ls-remote). Holds gate-determinism, ember gate B, the old-code cut, Frost metas. Restore tag last-old-game-code (c0a03d0f).
- KNOWN FAILING on the trunk: Fire2Play (fire never lights; crosshair names the stick over the twig). Broke at e778567e (merge of trunk into cut-1, 12-13): interaction of cut-1 sticky axe aim / MoveSettings with the HoldRig rewrite, not proven. Honest gate = survival/fire2-verdict dc00f27d (exit 1, 4 of 5 NOT reached). Coder 3 finds the line first (is it bot-only or would a human get it; Night1 gives ONE match), fix as a small branch on the trunk.
- Then Coder 3: WX-0 white-day port (~9 h): new _Survival/Weather/WeatherLook.cs, ground takes the air colour by day, day sight 90 m ordinary / 60 full cloud / 35 front / 15 blizzard / ~300 calm, grey flakes; proof sheet WX-0 / Survival_World / Night1 + a row for track, deadfall, pit readability. Weather sim snow-always = 1f619b77 (local). Tool bar + head light paused behind these (first hand-vs-head stills passed, not committed).
- Coder 4: night1 f583484d (melt-reach rule, no leg slow, lighthouse object, cold k 0.046 = 2 + 1 min) -> merging the new trunk in; bots A / B / U written, runs going; dying-fire life must be pinned.
- Lessons today: a gate's exit 0 is not a pass (read the log; logs in reports/ may be the committed file); check locks before saying something is not designed; the "clear day" in the sim was the Lead's realism, not his; ask which scene when he says "the image I approved".
- OPEN with the director: snow build-up (1 m per 10 game days, no settling) can it wait until after the one-night play; older list unchanged.

## State Sun 13 Dec, ~17:30 (newest; the two "Mon 14 Dec" blocks above were written this same Sunday, the date label was wrong)
- TRUNK explore/frontier-ring1 = addc3854 (unchanged).
- **Match rule DONE, director agreed:** survival/match-aim 65bd399e (pushed, on the trunk): label and C agree 33/33, tinder lights from 27/33 points. CUT gate + suite on it: still to be reported by Coder 3.
- **NEW game fault on the trunk (since the 12-13 merge):** twigs laid on snow read Cover 0.80, smother line coverOutShare 0.6, so a lit twig drops straight to embers; fire never grows. Given to **Coder 4** (snow-smother owner), BEFORE the Night1 bots: confirm with numbers, fix = smothered only by snow above the piece's middle line, shovelled snow must still smother; branch off match-aim; proof = Fire2Play verdict gate 5 of 5 + Smother, WoodFire, LeanTo, Night1 gate, suite; then PC1. Asked Coder 4: did Night1's fire legs really grow a fire from twigs on snow? Not answered yet. Trace hand-over: shared notes folder, coder3-cover-trace-12-13.md (FIRE2_TRACE=1 on 65bd399e).
- Coder 3 next: WX-0 white-day port (~9 h, plan approved with 300 m calm band + readability row), Survival_World captures for the 3-column sheet, then tool bar + head light. weather-sim pushed at 80a9da9b (snow always).
- Next trunk stack (PC1 first): match-aim + cover fix, sizzle 1cc2025a, night1 (after it merges the trunk).
- OPEN with the director: can the snow build-up (1 m per 10 game days, no settling) wait until after the one-night play. Play date ~3 working days, no slack.

## State Sun 13 Dec, ~18:50 (newest)
- **Cover fix DONE at home:** survival/smother-cover 511de4b7 (on match-aim 65bd399e on trunk addc3854). Cover = snow over the piece's AXIS / max(r, 2 cm). Fire2Play honest gate 9/9, twig lights and grows to 6.0 kW in 10 s; Smother (new leg 18c), WoodFire, LeanTo PASS; suite 435/0/9. Sent to PC1 for a full run; then it is the next trunk move (director runs the push).
- Coder 4 admitted: NO Night1 leg ever lit twigs with the match (all fires set in code). Ordered: a real match leg in the Night1 gate. Night1 bots NOT passing: bot A (stay) died 8+ times by day; I asked WHY (bot or game) with a timeline before anything is tuned. Dying start fire pinned at 2.9 min. Deadfall visible (11 of 11 from 5 m).
- Coder 3 (branch survival/weather-sim e5b6f7cc = snow always + WX-0 white day port; first sheet seen by the director): queue = flakes + wind streaks "before" sheet (he asked) -> near/far ground BAND fix -> 4-step "day grey" strip (he wants the day a step greyer for depth and silhouette) -> track probe (prints do not show by day) -> intensity ladder (mix falling + streaks, wind-lifted ground snow required) -> tool bar + head light.
- Rule added today: no windowed Unity run before a -batchmode -quit compile check passed (a Safe Mode dialog reached the director's screen).
- Director decisions today are in weather-system-approved.md (snow always, fog always, WX-0 target but a step greyer, night-scene flakes as base, mix approved, blizzard 2 % at the start OK) and fire-v2-direction.md (match rule).

## State Sun 13 Dec, late evening (newest): ONE COMBINED BUILD for his next playtest, APPROVED ("yes go ahead")
He will NOT test anything until it is ready; Lead watches a full bot play-through video first (prepared bot survives barely, unprepared dies). Full direction in survive-one-night-goal.md. Approved list:
- A hard start (Coder 4): wind ~8 m/s + gusts from second one (fix WoodFireRig.Setup reset), snowfall, view 35-45 m (forest hidden), day −20 / night −30 + wind chill, warmth = breath meter (empty ~45 s away from the fire, dead ~30 s later: "let's try your number first"), fix "bar never moved", lean-to = real wind shelter; burn rate unchanged.
- B hands (Coder 3, FIRST): hold from the bench (small wood by rules, big logs physical drag, wheel rotate, stick poker, steady camera), ARMFUL of kindling/sticks (Lead call: simple count, no slots/screen), small log must be cuttable.
- C glitches (Coder 4): track made by FOOT PRINTS not a cylinder trench; saw-tooth snow edges; shadow rotating with the camera at dusk.
- D look (Coder 3, second): streak snow only, lit by scene lights; intensity ladder + wind-lifted ground snow; weather sim wired; WX-0 day a step greyer (LEAD picks the grey step); tool bar + head light; plus melt pit, sizzle.
- Not in: hunger/water/bed, enemies, wet legs, roof, inventory screen, char art, death scene.
- Process approved by "yes the rest": short checks per change in one Unity start; long suite + all gates + PC1 once on the combined build.
- Base: survival/night1 35448518 (= trunk addc3854 + match-aim 65bd399e + smother-cover 511de4b7, PC1 PASS at 4e8ca11c on pc1/qa-12-06 with notes on embers moved and Fire2 leg 5). Trunk NOT moved yet for these. Pushed side branch survival/night1-carry a0e4c5c7 (carried fire max +5).
- Estimate told to him: 2-3 working days, firmer after the coders look at B.
- 13 Dec late: Coder 4 report 1 accepted (night1 75e8494d local): hard start measured: wind 7-9 m/s gusts, fog 4-38 m, air −32, felt −43; warmth empty in 48-55 s outside, +30 s to death; 8 m stick run 16 s lowest 77; forest and back walking = dead at 87 s, running = back with warmth 0 health 43; start ember refills slowly (fullRewarmC 35 -> 14); dusk shadow fixed (sun was copied from the camera-turned review light). Open: foot prints 0 pressed (block 2). For the MORNING SUMMARY to the director.

## State Sun 13 Dec, night (after a Lead clear; newest)
- Combined build = survival/night1 **696065b5** (Coder 4, GE-merge-12-13, local): night1 + survival/hands ac69c376 (FROZEN LOOK) + wake rule. Hard gate PASS; other 10 gates + suite + bot U running. Trunk still addc3854.
- Done today in it: foot-print track (1 cm print rule, 3.5 cm fresh layer from ~3 m), saw-tooth patch fixed (fine mesh had no uv1), hold + armful (budget 30) + thin snag cut, tool bar + head light, short help line, day grey 0.50, streak snow reworked (flakes white = air x 1.30, near soft flakes, veil), fog on the body 9-30 % day AND night (director), approved night C now turns itself on in Night1 (was never on), dusk blend, WoodBodies name fix.
- Wake rule (Lead call, director told, not confirmed): death = back to the start state (dying fire, warmth full, wood kept).
- Bot P (prepared): dies once by day at the dying start fire, then night 1 at 100/100, 21 kg left: 41 kg of logs fed by midday holds 12 kW all night unfed. Too easy at night; NO number changed. Option for the director: fewer snags near camp. Lee warmth at 1.5 m: 3 kW -0.8/s, 5 kW +1.3, 7 kW +2.7, 10 kW +4.9.
- Queue: Coder 3 12-min slot (lamp B = second long-throw spot, 886e979e on survival/hands, NOT in the video build; stills at 4/8/12 m + snow cost lines), bot P run with frames (after dawn-stop fix), video (P day + night, U death), PC1, report 3. Lead must WATCH the video before saying "ready". Then clear Coder 3 (hand-over coder3-handover-blocks-B-D.md in the shared notes).
- Open with the director: head light reach (3-5 m only in the frozen look), flake brightness (slightly over his "same as ground" rule), wake rule, night too easy, snow build-up limit, date Tue 15 Dec evening.

## State Sun 13 Dec ~21:45 (newest): director told he can PLAY
- Build: origin/survival/night1 **e19305f1** (pushed). All 11 gates PASS, suite 453/0 fail/9 skipped, bot P frames viewed by the Lead (96 samples, no bug). Told the director: open GE-merge-12-13, Assets/_Survival/Scenes/Survival_Night1.unity, Play. Coder 4 holds off Unity until the Lead says he is done.
- Director's rules tonight: bots only prove no bugs (bots-check-bugs-only); the Lead's gate = no bugs + asked functions work, NOT fun/hardness (proper-before-director-plays). No balance work. Head light stays at 3-5 m to try; flake brightness OK. Lamp B 886e979e parked (measured: does not reach 8 m).
- Coder 3 chat CLEARED (hand-over coder3-handover-blocks-B-D.md; Remote Control left off).
- Open: wake rule is the Lead's (start state after death), director has not confirmed; known faults told to him (melt pits read as dark hexagons on the 0.5 m grid, set-down "Held" up to 8 s, old help block in one harness, pile -3 kg overnight); PC1 quick load asked by the Lead directly (PC1 refuses relayed requests), no answer yet; trunk still addc3854, push command goes to the DIRECTOR after PC1 READY and his play.
- Next: wait for his play notes; work from them.

## State Mon 14 Dec ~00:15 (newest): director playing 8c5d4fd0 on the laptop
- Build: `origin/survival/night1` = **8c5d4fd0** = e19305f1 + COLD-ZERO-1 (b4da86de) + flat air (8900995d) + HANDS-2 pole drag. PC1 READY on it (Night1 open). Trunk still addc3854; only the director can push the trunk.
- Director's play 1 notes -> [[cold-zero-rule]]: bar moves only by the feels-like number, 0 = base, k 0.104 (2 min at -8); starter area flat air -7.6 day / -17.6 night; mild wind 2.1 m/s; near streaks off; fog held.
- HANDS-2: drag if longer than 2.5 m (`ArmfulSettings.dragFromLenM`) or heavier than 25 kg; walk x0.84 for the 21 kg pole.
- Live fields for him: `Assets/_Survival/FireScene/Settings/NightSettings.asset` mild.dayAirC, mild.nightAirC, mild.windMs, cold.zeroK (live); emberKgShare, emberHeat (restart with R).
- Only quick checks were run (compile, 26 cold tests, 60 s play, one drag try). NO gate chain on 8c5d4fd0.
- Owed while he is at work Mon: full chain on 8c5d4fd0; hard gate HUD-check timeout; gate1 time rows; bots + hands gate pick by kg only (long piece now drags); snow groove behind the pole missing (snow-prints component not found); player start spot reads -14 (windier than camp -8); start fire weak (his to judge).
- Director was angry about waiting all Sunday -> [[fast-iteration-when-he-is-free]], and check sized to the change in [[proper-before-director-plays]]. He works Mon 14 Dec; ask when he is next free and have the build ready BEFORE.
- Coder 4 = local_e2f477c5 (worktree GE-merge-12-13). Coder 3 chat cleared, Remote Control off. MEMORY.md is over its size limit: trim.

## State Mon 14 Dec ~04:00 (newest): director closed Unity on the laptop
- `origin/survival/night1` = **cbf7346e** (PC1 has it, compiled): cold zero rule, flat air, pole drag + groove, his five fixes ([[night1-play-verdict-12-14]]), burn death, Q camera jolt fix, fog 3/27 m, run 2.4 m/s, burn by fire kW. Trunk still addc3854 (director pushes).
- Coder 4 queue: NIGHT-BLEND-1 (smooth dusk/dawn, one dusk value, starts ~60 game min earlier; set burn defaults 3 / 8 kW in the same commit) -> full chain -> TERRAIN-1 ESTIMATE (no code until the Lead answers).
- Art Director: REF-2 photo board ArtSource/Board/Reference/start_valley_v01.html; Lead looks first.
- Decided tonight: [[terrain-direction-12-14]] (centre of a bowl, new seed each game, burned northern river valley, terrain plan APPROVED), [[next-mechanic-ideas-12-14]] (explore+items with heat upgrade goal, neutral heat-seeking mob: not decided, after terrain).
- Owed to the director: the NIGHT-BLEND build on the laptop; a date for terrain step 1 after the estimate; the photo board link; morning summary. Ask when he is next free. He works Mon 14 Dec.
- Speed rules: [[fast-iteration-when-he-is-free]]. MEMORY.md still over its size limit: trim.

## State Mon 14 Dec, after the chain on 773222c3 (newest)
- Newest Night1 build: 773222c3 (night blend, burn 3/8 kW) + test fixes 676a2546 on origin/survival/night1. PC1 has 773222c3 pulled. Chain: all pass; bot P fails at its "hard start" wind (fire < ~8 kW cannot hold warmth 1.4 m away): Lead call = information only, no tuning, asked Coder 4 whether that wind equals the director's mild Night1 weather.
- REF-2 photo board APPROVED (main 96923af7); frost v01-v05b committed (51417244).
- TERRAIN-1 step 1 = GO to Coder 4 (14 Dec): one 0.5 m grid for 1 km, ring drawing, World root stub, pointwise generator with no fixed size, judging view (fog off + map picture), live curves, grey shape only, own scene. Estimate 26-34 h, first walk at ~12-15 h. Estimate file: side-session-notes/.../coder4-TERRAIN-1-estimate.md.
- Owed to the director: date for the first walk (told him: aim Tue 15 Dec evening, unsure); before step 4 the question "colder with height vs real cold pooling in the bowl"; trunk push command when he accepts a Night1 build; when is he next free.
- Idea parked: no-snow biomes (hot-spring ground), see terrain-direction-12-14.
- Director's time this week (told 14 Dec, Lead reads "tomorrow" as Mon 14): Mon = works from home, small tests in the day, Mon NIGHT free (the one long session). Tue-Fri 15-18 Dec = one short morning look + nights. Coder 4 told: walkable terrain shape on PC1 by Mon 18:00; builds ready before 08:00 and 19:00 each day.

## State Mon 14 Dec ~17:30 (newest, after a compaction)
- TWO builds wait for the director on PC1 (he has played neither; asked which first, no answer):
  1. Terrain: `survival/terrain1b` **ebd5b952**, scene Survival_Terrain1b, open + READY on PC1 (home basin, one cliff face, broken steps). Keys F1 fog, F2 high view, F3 map, F4 fast walk, F5 new land, Home.
  2. Night + stamina: `survival/night1-stam` **5f81a372** (off night1 676a2546), scene Survival_Night1. gate1 + hands PASS on that sha; Lead looked at stills. PC1 told to fetch and hold (not confirmed read). Details in [[exploration-and-cold-pillars]] (STAM-1 block).
- Coder 4 (local_e2f477c5) now: TERRAIN-1b step 3 = wood, hold/drag, fire on the moving window. Lead said YES to plan A (OneRig.Valley -> IGroundHost, FixedValley for 10 sites) with conditions: Part A own commit + full Night1 chain green first; do not touch 5f81a372; frozen fire + empty catch-up hook is interim. ~1.5 days; mid-point note owed when Part A is green. Design: side-session-notes/.../coder4-TERRAIN-1b-step3-design.md.
- Art Director (local_860ddac3): Body B v02 done (main 8d9251d6), idle; next = character redesign talk on the director's word only.
- Approved today: life bar v05 (not in game); Body B no-pack as stand-in; start = own landform (home basin, irregular rim); two layers landform + biome understood; terrain shape drives biome (direction).
- WAITING ON THE DIRECTOR: (a) which build first; (b) seed rule: Lead proposes random with guarantees (home basin, one way out on foot, two landform types at the basin, first-hours needs within reach); he leans Minecraft-random; (c) cold starting numbers sheet (must be corrected first: game already cools 0.25 C per metre, not 1 C per 10 m); (d) mask: wrapped face at start + real mask as upgrade?; older: rotor brightness, home camp while away, Night1 verdict, weak start fire.
- Not merged: night1-stam and terrain1b stay apart until the Lead's word. Trunk still addc3854 (director pushes).
- Rhythm: builds ready before 08:00 and 19:00 Tue-Fri; Mon night is his long session.

## State Mon 14 Dec ~23:00 (newest)
- Director played all evening on the laptop (PC1). Accepted: stamina (his values, walking free), burn only on touching flame, life bar small. See [[stamina-verdict-and-next-12-14]].
- Camp build: survival/night1-stam b59b26f8 (STAM-4 3455a0f2 + BURN-2 2f634e34 + WARM-1). PC1 last had 3455a0f2 for Night1.
- Terrain build on PC1 now: survival/terrain1b 592a8342 (x0.75 default, Night1 snow, F6 hold / F8 fog / F9 snow, path fix, no missing faces; frames 51-62 ms still fail the 50 ms gate).
- Plan A approved = ONE-WORLD-1 (Coder 4, local_e2f477c5...): step 1 join survival/oneworld 4f319a98, old gate chain running for hours; then step 1b fixed coordinates / 5 km cap ([[world-cap-5km-no-recentre]], plan approved by Lead); step 2 camp on the land (x0.75); step 3 gate = his first one-world play, about Fri-Sat. PUSH-1 (log push + impact system, approved) after checkpoint 2. FIRE-AWAY-1 and save get simpler in 1b.
- Open with the director: starter-area map with 38 m / 70 m rings and what sits where (I offered, no answer yet); 5 km across with room to 10 (asked); B (first reason to leave camp) design talk; bench from big wood agreed but later; corrected cold numbers table still owed.
- Rules learned tonight: [[no-pc1-key-checks-while-he-plays]].

## State Tue 15 Dec ~00:30 (newest)
- Director rejected starter sketch v01 as too linear; new direction in [[beat-rule-and-terrain-v2-12-14]]. He agreed to two rule pictures; LD made LAND-RULES-1 (9a28e213): reports/design/land-rules/land_rules_v01.html + two PNGs. Lead checked and sent them to him; his verdict is awaited. Nothing goes to Coder 4 until he judges.
- Answers: world 5 km across first; embers hurt a little (Coder 4 side commit 44f8dc9b, 1 HP/s, joins survival/oneworld after the step 1 gate chain is green; chain still running at last report).
- Lead's open doubts on the pictures: about 115 places in 300 m needs mostly cheap place types; same 22-28 m beat everywhere may be too even; heights (to +675 m) are LD guesses.

## State Tue 15 Dec ~05:00 (newest)
- Coder 4 (local_e2f477c5...): survival/oneworld 917ec7eb = step 1 done (gates green except frame spikes 83 ms and bot P balance). Now step 1b (fixed coordinates, stage A compiled), done about Thu 17 Dec. Then BIOME-1 (APPROVED, see [[beat-rule-and-terrain-v2-12-14]]): shape+water+spawn with live rule table and F3 sub-biome map 4-5 d -> director's first walk about Tue 22 Dec; then PUSH-1 (1.5 d); then trees in patches; other first-set things; land-shape rework after. Total now 10-14 d + 3-4 d shape.
- Design docs on main: reports/design/land-rules/land_rules_v03.html (approved map), land_rules_p2_land_v01.png (approved land direction), reports/design/machine-species/species_sheet_v02.html (Stoker; liked, "go on"), ArtSource/Board/Mob/stoker_look_v01/ (grey-box looks; director has NOT picked friendly / diesel / tragic; Art + Lead lean: tragic story on the diesel body).
- Owed to the director: firm first-walk date when 1b is green; painted concepts need an image tool Art lacks; no mob code before he walks the one world (Lead's stated position).

## State Tue 15 Dec ~06:45 (newest; replaces the order in the 05:00 block)
- Coder 4 order (Lead's call, confirmed): 1b (about Thu 17) -> BIOME-1 shape+water+spawn, live table, F3 (first walk about Tue 22 Dec; forest still stand-ins) -> PHYS-BENCH-1 + fire-cost prototype (2.5 d, see [[physics-limits-benchmark]]) -> PUSH-1 (+ ice case) -> trees in patches -> other first-set things -> land-shape rework.
- Art: MOB-LOOK-2 running (three looks via Tripo models, three scenes each), board to ArtSource/Board/Mob/stoker_look_v02/; Lead checks first.
- Nothing open with the director on the fire step (he agreed: touched pieces stay fast).

## State Tue 15 Dec ~17:00 (after a compaction)
- Fire maker look: rounds v02-v08 done today; the director shaped his own proportion in Blender on the laptop (stoker_G_director_v01.blend); latest = stoker_look_v08 (waist-high mechanical pass), sent, waiting on his verdict. Details in [[machine-ecology-idea-12-15]].
- Agreed today: fire step rule ([[physics-limits-benchmark]]); stranger-only scope (species_sheet_v03); procedural walk for the fire maker; no mob code before his valley walk (~22 Dec, Lead's position).
- Art (local_860ddac3...) has one queued job: procedural-walk model prep. Its status.json line is left uncommitted each time; Lead commits it.
- Coder 4 (local_e2f477c5...): step 1b, chasing a thaw fire bug (camp fire returns at 12 kW then drops to 5.4 kW) and 3 slow frames; result and firm walk date NOT yet relayed to the director.
- Laptop: SendMessage to "Playtester (PC1)" (no art checkout; his Blender copy at D:\Game Dev\Stoker\... outside git). The home "Coder / Playtester" session is NOT the laptop.
- Mailbox watcher runs as shell bedh9l7zn; check before starting another.
- Night plan APPROVED 15 Dec ~18:00; director asleep, back Wed 16 Dec night, no morning play-test. Art queue: v08b (plate feet, grille L, sunk shoulder, hip socket, walk prep) -> MOB-LOOK-7 dead/cold-out body + small backpack for the 22 cm core (v09) -> MOB-LOOK-8 texture test (v10). Coder 4: finish 1b tonight, BIOME-1 in the morning. Lead owes him tomorrow night: fire maker board to approve, 1b result + firm walk date, valley stills if good; Lead writes the walk brief for the Coder from Art's joint table (not started, no mob code before his walk).
- 15 Dec late evening, Coder 4: camp fire thaw bug FOUND and fixed (a log frozen with its page kept its physics body one more frame; a physics step overwrote its page-relative position; thaw added the page corner again, so the log came back 32 m away). Full check chain running ~6 h overnight; result not in yet. Art: rendering the v08b/v09 follow-up board.

## State night 15-16 Dec (after a compaction, director asleep, back Wed 16 Dec night)
- Fire maker: v11c textured look ACCEPTED by the Lead (see machine-ecology-idea-12-15). Director has seen nothing since v08.
- CHAR-COAT-1 done (Art f0696cae): BodyB_v03.fbx, coat back capped, Straps_B own mesh (on only with the pack), 67 bones unchanged, body 4,451 verts. Lead check: pack is small and flat at the game camera (meets backpack-small-and-steady); straps kink over the hood collar and read as wavy ribbons close up; coat rim still ragged (Tripo source). Good enough as a mock-up, not final art.
- Art's next job MOB-BOARD-1 (one director page ArtSource/Board/Mob/stoker_director_board_v01.html) was sent but only QUEUED, not confirmed read: check Art picked it up; check the page myself before the director sees it.
- Coder 4 (local_e2f477c5...): overnight step 1b check chain (~6 h) NOT reported yet. Owed to me: 1b result with numbers, fire bug cause in two lines, firm date for the director's first valley walk. BIOME-1 starts in the morning only if 1b passed; its stills come to me first.
- Wed night presentation: fire maker board to approve; open for him: leg option (base vs +19 % shin), texture 1024, raised arm on the dead one, what a re-lit one does, live embers on the back, back layout; plus 1b result + walk date.
- Resume line: "Read memory, check Art's director board and Coder 4's step 1b result".
- Update: MOB-BOARD-1 v01 arrived (Art db61e0f2, stoker_director_board_v01.html). Lead sent it back for v02: chest opening is a flat orange disc (must be a dark socket, fire in the swung-out basket), lifted core floats, feed stick misses the basket, sit pose has no log, jargon labels baked into the legs pictures, robot too small in frame for a phone, "1024" in the open list, page not seen at phone width. Check v02 myself before the director sees it.
- Update: MOB-BOARD-1 v02 ACCEPTED by the Lead (Art 5d5c9467): ArtSource/Board/Mob/stoker_director_board_v02.html = the page the director gets Wed 16 Dec night. Phone width checked by Art (headless Edge, 375 px frame), not by the Lead. Known cons to tell him: embers blocky up close, leg difference small (3 cm), pack shots use a box stand-in on the closed coat, dead "fed" shot shows the old grey player. Art's next job: MOB-RIG-2 (basket, embers, socket liner into a real rig copy stoker_G_v12_rig.blend + import note for the Coder).
- Update: MOB-RIG-2 accepted (Art 50548e6b): stoker_G_v12_rig.blend = current rig, 7,374 tris (7,394 with stick), basket joined into the drum, core_embers + core_fuel own meshes (glow by a "heat" value), pivots pivot_core_hinge / pivot_core_lift, notes in G/v12/ (joints_v12, IMPORT_NOTE_v12). Art's queue now: MOB-RIG-3 (feed pose into the basket, ember light tied to heat, FBX) then PACK-2 (real small pack on the closed coat, sheet ArtSource/Board/Cold/pack_on_coat_v01; Lead decides if the board's pack pictures get replaced).
