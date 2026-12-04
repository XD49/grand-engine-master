# Coder handover (updated 2026-12-03 ~21:00, Coder 1 going idle until Fri 12-04 12:00)

## RESUME HERE (2026-12-03): rebuild, plain-data step next
- **State:** coder1/sim-split at **821d9be** (pushed). Days 1-12 are merged, plus the day 12 wall check. Day 13 is done: it was the short-shift check, noise, so the bot 60 short range is now 6-12 (1166ac7 on night). Nothing of mine is uncommitted in GE-rebuild except old untracked 12-03 16-15/16-16 playtest files there. Leave those.
- **Golden check on 789d838:** PASS.
  - Tests 46 pass, 1 skip; bench identical; tutorial PASS.
  - bot 20 ×3 is in range. bot 60 ×3 is in range apart from noise.
  - walls.cs A/B/C OK.
  - Ranges: reports/explore/Coder 1 - Golden numbers.md.
- **Next:** the base to plain data. Plan (OK'd by the Lead, option a): reports/explore/Coder 1 - Plain-data base plan.md.
- **Worktrees:**
  - D:/Game Dev/GE-rebuild (branch coder1/sim-split): compile, tests, bench, stress.
  - D:/Game Dev/GE-botrun (detached): bots.
  - Never open one folder in two editors. `cd` into the project before any `unity` command, and `export UNITY_PROJECT_PATH`.
- **Commands** (from the project dir):
  - Compile: `unity recompile . --timeout 400`
  - Tests: `unity command test run --mode editor --filter GrandEngine.Tests --timeout 500` (expect 46 pass, 1 skip)
  - From the checkout root: `bash tools/bot/run.sh bench | tutorial | bot 20 8 | bot 60 8 | stress`
  - Summaries: `python tools/bot/golden.py <txt>`
  - walls.cs: Play mode, then `unity command script eval "$(cat ../tools/bot/walls.cs)" --timeout 280`
- **Gotchas for plain data:**
  - EngineCore must stay a MonoBehaviour. Make the existing plain EngineDock the grid building, and swap the 34 `is EngineCore` checks for one helper.
  - A plain building doesn't turn Unity-null when removed. Add `b.Alive` (`Grid.Get(b.id) == b`) and use it wherever code relied on `b == null` after a Destroy: Gleaner targets, WreckMarker, cached neighbours, BotPlayer, walls.cs.
  - Today the views share the building's GameObject (Views.Spawn does AddComponent on b.gameObject). They need their own GO at Grid.ToWorld(origin), so check the view children's positions against the 16-15 view screenshots.
  - Gleaner.cs 275/276 take from a chest or drill directly, without Version++ or Touch. Make them host calls.
  - Coder 2's files (Fight, Gleaner, Nest, Fronts, Gasket) get mechanical lines only. List every line for Coder 2's review.
  - Keep every file's BOM and CRLF. Never commit the URP GlobalSettings asset. The belt rate is locked at 3.24/s (bench B and D steady 3.24).
  - Eval-script strings: a `\n` written through a bash heredoc can turn into a real newline. Use the Write tool, or `(char)10`.
  - Player builds work again since 686a356 (Engineer `BotOn` guard). The stress player build is in D:/Game Dev/GE-stressbuild.
- **Still open after plain data:** the speed fixes for Views/ItemDraw LateUpdate (0.65-0.91 ms per frame) and the gen-0 GC count.

## Older notes (2026-12-02)

## RESUME HERE (2026-12-02 ~14:50)
- State: everything I built is COMMITTED by the Lead: 15cd8f5 (Rev Bench phase 1 + HUD rev gauge + continuous revs, F1
  menu, Gym, tuning panel) and 2fd8dd0 (one shift hint, tutorial hint says green). Nothing of mine is uncommitted.
- Tonight: the director plays the Gym Rev Bench and the REV view. Fixes come after the clear: wait for the Lead's list.
- How to get there: play Graybox; F1 = Test maps menu (Game / Gym G1 Rev Bench); F2 = tuning panel on the bench. Hold Q gas,
  E shift, hold F ship. The bench keeps the engine fed, auto-closes the burn report, logs each graded rev to
  reports/playtest/rev-bench/attempts_<yyyy-MM-dd>.csv (Lab format: t,r,e,grade,rev,center,half,perfect_half,gear,heat,
  in_red,map,knobs). The director's tries will be there; sample_bot_test_2026-12-02.csv is mine (scripted, not his).
- Tuning knobs (knobs.csv, rows after spool_rev_mult; current = Draft 1): rev_time_s 1.05, win_center_lo 0.77,
  win_center_hi 0.93, win_half 0.045, rev_punch 0.5, rev_top_end 0.5, rev_speed 0.5, rev_gear_slow 0.15, rev_bog_s 0.35,
  lever_needle_ease 18. TuningPanel Save (editor only) rewrites only the value column; if the director saved, knobs.csv
  shows as modified - check its diff first, do not overwrite it.
- Key files: RevGauge.cs (on-screen Lab tach, beside the Master, shown = Running && !Fight.On && !TestMapsMenu.Open),
  RevBench.cs, TuningPanel.cs, GymScene.cs, TestMapsMenu.cs; EngineCore (continuous Rev tick, RevGraded event, CatchRev
  0.18, bog); HudBurn hides its small rev bar while RevGauge.Shown; HudV1 skips its first-burn shift line then.
- Locks: the lever box needle stays HEAT; the rev gauge is on-screen only (NO picture-in-picture of the 3D dial);
  don't touch studio.html; stay out of Coder 2's fight files; don't commit (the Lead does).
- Open items / ideas: (a) the gauge could widen a touch more if LEDs feel cramped (bw = 2.7R now); (b) FIXED 2026-12-02 eve (uncommitted): the gear number lagged for a shift
  released mid-spool (queued; old gear shown up to 0.6 s, climb used the old gear's slow-down). New EngineCore.Gear counts it; RevGauge/RevBench use it; (c) Playground / Zoo maps not built
  (greyed in F1); (d) Gym has no factory - Telemetry still logs a session per Gym load.
- Checks: tests 28 pass / 1 skipped (unity command test run --mode editor --filter GrandEngine.Tests); tutorial bot
  tools/bot/tutorial.cs in play mode passes 1-12. Capture scripts are in my temp scratchpad (lost on clear): gauge.cs
  set phases via In.FakePress(K.Gas)/FakeTap(K.ShiftUp) and ScreenCapture into reports/playtest/rev-gauge-2026-12-02/.
- File edits: keep BOM + CRLF (Hud.cs, Engineer.cs BOM; EngineCore, HudV1 CRLF). Use a byte-preserving replace.

Role now (director split 2026-12-02): FACTORY + ENGINE coder. Coder 2 (PC1) = FIGHT (Fight, Fronts, Nest, Gleaner, Gasket,
Director, HudFight, HudSurges): stay out. I own the shared files (GameState, Knobs/knobs.csv, In, IsoCamera, Hud, Bootstrap,
Layout, EngineCore, Engineer); Coder 2 may append fight_* rows at the END of knobs.csv only. Queue item 4 (later, after the
director picks R1/R2): F camera REV view, then B2, then the x-ray.

## NOW (2026-12-02 ~23:20) Lead queue after the restart: 1 v13 DONE, 2 integrity-0 plan SENT (waiting a/b/c + Fight.cs OK), 3 pile spec DONE, 4 sound trims, 5 hotbar icons + fonts
- All uncommitted (the Lead commits): knobs.csv, BarDrop.cs, HudAlt.cs, PH_EngineOutline_s0_v13.fbx(+meta), shots in reports/playtest/notes/.

## NOW (2026-12-03 ~11:00): RAID WARNING done, waiting for the Lead to commit (Knocker test = c74e81a).
- Sfx.RaidWarning(side) replaces the retired horn Sfx.Alarm (clip + method removed) at both Fight.cs call sites (first break-in, breach start).
  Resources/Sfx_engine/raid_warning.wav; 3D source "RaidWarning" at Out(side) x (Half + Power.Radius), y 2, flat rolloff, prio 0, never ducked.
- Sfx.WindDip: the -16 dB wind envelope (0.1-0.7 s down, back 4.5-5.3 s). No wind bed exists yet; it is the hook.

## Earlier NOW (2026-12-03 ~07:00): KNOCKER A PROD TEST done (test scene only), waiting for the Lead to commit. Playtest 3 = f842d07.
- Art/Creatures/KnockerA/: KnockerA_anim_v03.fbx (Generic, scale 1, no anim compression, clips idle/walk/smash/hit_react/death,
  smash event "Smash" at frame 30 = 1.000 s), T_ textures (Point, no mips, uncompressed), M_KnockerA_prod_v01.mat (URP Lit,
  emission #FF3B2E x3), KnockerA_test.controller. Scene Assets/_Game/KnockerTest.unity (not in build settings) + Scripts/KnockerTest.cs.
- Live Knocker (Gleaner brute) untouched. Setup/check scripts: scratchpad knocker_setup.cs, knocker_play.cs, knocker_play2.cs.
- NEXT when the Lead sends the path: raid alarm Sfx.Alarm (Sfx.cs:194) -> the decided raid_warning sound.

## Earlier NOW (2026-12-03 ~04:30): PLAYTEST 3 items 1+2 DONE (after-ship voice + F entry idle), waiting for the Lead to commit.
- EngineCore: IdleRpm (idle_rpm 750, 0 = off) / HotRpm (idle_rpm_hot 1400 at the red start); HeatRpm(h), HeatRev(h), GaugeRpm(x), RevAt(rpm).
  IdleHold: from the catch until the first Q the needle sits at HeatRev(max(Heat, base)) (was CatchRev 0.18 then falling to 0 = 205 rpm).
- FCamCut.HeatSpin: with idle_rpm on, = NeedleSpin(HeatRev(h)) above base, scaled by h/base below (pistons match the needle; no jump at the catch).
- EngineVoice: after a ship pitch = idle_rpm x (1 + voice_hot_rise x hot share), held voice_hot_hold_s, eased over voice_come_down_s;
  level ambG = voice_after_gain (0.45) outside the F camera, voice_f_gain (1) while RelicView.ActiveSide >= 0; glide voice_gain_glide_s.
- F2: third panel "Engine idle + after-ship voice" (7 rows + live needle/voice readout). knobs.csv +8 rows.
- Checks: tests 31+1 skip; tutorial done=True; bot20 159 bars, 0 meltdowns; Gym numbers in the Lead report (scratchpad pt3check.cs / pt3hot.cs).

## Earlier NOW (2026-12-03 ~03:40): heat carry-over STEPS 2-4 DONE, waiting for the Lead to commit (step 1 = ba2bbca).
- Step 2: Power.Lift (0..1) set by EngineCore.HeatTick from LiftFrac = (H - base)/(hShip - base); Level = lerp(1, SurgeMult, Lift).
  Power.Surge/SurgeTime removed (RuleTests HeatEdge test now sets Power.Lift). Keep-hot = HotHeat (H > base + hot_margin);
  warm/dryT, GameState.CoolGrace, knobs cool_grace_s/_t1_s removed; CoolIn = time until H < base + margin.
- Step 3: Ignite sets Heat = StartHeat (base + carry_frac (H - base), cap RedStart - carry_red_margin; cold = HeatIdle);
  telemetry ignite_heat. No extra red arc (the heat dial already shows the red zone).
- Step 4: Shift.Luck / AddLuck (luck_per_heat), Reward.big packs; stage end turns floor(Luck) offers big; telemetry luck_bank/stage_luck.
- tools/bot/bot_run.cs + tutorial.cs: cool_grace prints -> hot_margin. F2 heat panel +4 rows.
- Checks: tests 31+1 skip; tutorial done=True; bots 129 / 146 bars (step 1: 129); luck 3.2-4.1 per stage (always 3 big: too generous);
  Gym trial 6 shifts: re-ignite 1 s after ship 2/12 melts (start 50.9), 90 s after 0/12 (start 28.4). Bots never re-ignite < 20 s.

## Earlier NOW (2026-12-03 ~02:50): heat carry-over A1 STEP 1 DONE, waiting for the Lead to commit. Step 2+ NOT started.
- Spec: reports/Systems - Heat carry-over Coder list.md (step 1 + point 8). Piston fix A + 12/18/30 sliders committed (58a81dc); defaults follow 30 / top 6.
- EngineCore: H (= rev Heat while running; after a ship HeatAt(hShip, t, coolT): base + half-life, cooling from CoolStart over CoolFade,
  raid pauses the cool clock (Fight.RaidLive), floor heat_min_on_min). Cold = EverLit && !Running && H <= 0 (ColdAfter 40 s gone).
  HeatOut() on meltdown + Shift.EngineDark (no cold flash for those). ColdPower = knob cold_power. Power's 40 s Surge untouched (step 2).
- FCamCut.HeatSpin/HeatFollow (piston_heat_follow 3) + RelicRig follow H after the ship; EngineVoice stays alive on H (idle sags
  below base, cough at cold). HudV1 gauge "until cold" = ColdIn (was the 20 s keep-hot window). F2: second panel with 5 heat
  sliders + live curve + now marker. knobs.csv: 9 new rows.
- Trace: ship at H 75.5 -> 58.7 @10 s, 41.4 @30, 32.8 @60, 30.0 @150, cooling 190-210, COLD at 210.0 s. Raid 30 s -> cold +30 s.
  Tests 31 + 1 skip; tutorial done=True; bot 20 min: 0 colds (was 10), bars 129 (was 138, 1 meltdown).

## Earlier NOW (2026-12-03 ~01:10): piston fix A DONE, waiting for the Lead to commit. Do NOT start heat carry-over (B) or point 8.
- Files (uncommitted): knobs.csv (piston_idle_tps 0.6, piston_top_tps 4.0, piston_follow 12), FCamCut.cs (NeedleSpin/Follow;
  running = lerp with the needle, one follow rate both ways; after-ship spin + wind-down unchanged), RelicRig.cs (same, Update -> LateUpdate).
- Rev Bench (scratchpad pistons2.cs proxies / pistons2r.cs relic built with RelicBuild.Make): follow 12 -> proxies worst 0.090 t/s,
  shifts 0.087-0.091 s PASS; relic worst 0.146, shifts 0.144-0.157 s (just over). follow 18 -> proxies 0.083 / 0.061 s, relic 0.097 / 0.109-0.119 s, both pass.
  Offered the Lead piston_follow 18. Tests 31 pass + 1 skip; tutorial bot done=True.

## Earlier NOW (2026-12-03 ~00:20): IDLE. Queue empty; the director is playtesting the pushed build on PC1.
- Lead committed items 1-4 + LoudLog split (item 8 = 79bdbcb).
- REVERTED (Lead/director: decisions made with the office studio are not applied yet): snd_shift_cue_db -4 and the per-event
  shift reward sets. Tree clean. The notes below are kept for when they are approved.

## PARKED (2026-12-03 ~00:15): shift sounds, built then reverted
- snd_shift_cue_db -4 (new mix): ShiftSounds gear clunk + rev ticks only. Peaks barely moved (A -16.0, B -13.2): the loud layer is the
  perfect reward chime bonus-2/3 (~10 dB over the clunk). Asked Sound: also cut the rewards (a2), or accept. Scratchpad shiftclips.cs.
- Locked snd-shift-rewards: SoundSet.Mode 0 Picked (default) / 1 all A / 2 all B; F8 cycles; PlayerPrefs key snd_set_mode.
  SoundSet.BFor(evt, def) reads knobs snd_shift_good_b 0, snd_shift_perfect_b 0, snd_shift_miss_b 1. SoundSet.B = Mode 2 (other cues A in
  Picked, like today's default). SetMode(m) for scripts (loudA/loudB use it). Check: scratchpad shiftsets.cs.
- Raider clips are temporary (director: too comic; Sound redoes them); Sfx.KnockerTellClip swaps.
- Lead: listener on the Driver, behind low-pass, tell duck = not now (director's ear at the playtest).

## (2026-12-03 ~00:30): Lead's list 1-4 (Knocker clip, LoudLog split, item 7, item 8), all uncommitted, reported
- 1 Knocker clip: Resources/Sfx_engine/knocker_charge_tell_1p9m.wav (+meta). Sfx.KnockerTell(go) = 3D AudioSource on the Knocker
  (RaiderSet 3D rule: blend 1, spread 0, doppler 0, prio 0, custom rolloff full to 15 m, -12 dB at 40 m), -4 dB x set-B combat gain,
  one constant Sfx.KnockerTellClip (size B swaps to knocker_charge_tell). Sfx.Knock() removed. NO HUD flare (director): the hook stays.
  Not built: Sound's duck (not approved), listener on the Driver + behind low-pass (asked the Lead).
- 2 LoudLog: Part tag (Sfx / VoiceOneShot / Shift), 4 csv columns at the end (eng_voice/oneshot/sfx/shift). Shift cues peak -15.6 A /
  -13.3 B while running; voice -25. Office Sound picks (a) cue knob or (c) accept.
- 3 Item 7: Power.HeatSources (sum of sources; upgrades add), BurnReach gone. Test HeatEdge_IgnoresPowerLevel_AndSumsItsSources.
  Check: 4 ships, HeatR flat 50 (old formula would swing 6.8 m).
- 4 Item 8: Nest.Range/OreClear/PickSpot; knobs nest_gasket_gap_m 15, nest_edge_m 10, nest_ore_clear_m 8 (after nest_bounty_max).
  Band 88.5..110 m in the side's quarter. Check (scratchpad nest50.cs): 400 digs all in band, ore >= 8.0 m, front pulled to the nest.
- Naming (Locked of-gm-names-3): Gasket openings are 'gates'; 'port' = only the Inspection Port.

## (2026-12-02 ~23:50) after the Lead's long list
- Committed by the Lead: items 1-6, item 2 (dark engine), dark rule test + BotPlayer.MendDark (bot_dark_at_min test knob), snd_new_engine_run_db -14.3.
- Uncommitted, sent: item 9 Knocker charge tell (Gleaner tellT/KnockAt, Fight.OnKnockerTell, Sfx.Knock placeholder, knob
  fight_knocker_charge_tell_s 0.6 at the end of knobs.csv, test KnockerTell_ThreeKnocksSpreadOverTheTell). Tests 30/1, tutorial pass.
- Waiting: items 7 (heat swell: my pick drop BurnReach) + 8 (nest outside the Gasket, 88.5-110 m) plans at the director;
  engine-voice peaks: the shift cues (ShiftSounds, snd_new_engine_db) peak over the ignition, not the voice; Sound picks a/b/c.
- For the big rename pass (Locked code-casino-words, GM's word list): odds on screen at HudBuilding.cs:194 (drill panel "1 in N")
  and HudSurges.cs:14 ("Surge 1 in N"). Not now.
- Not now (Lead): HUD-wide font swap, the "TAB  Craft more" prompt. Leave Art's ore v05/v06 files + .meta untracked.

## DONE 2026-12-02 ~23:30: item 5 hotbar M1 icons + fonts (uncommitted)
- Icons: Resources/UI/Hotbar/ICON_hotbar_<Kind>_v01.png (11, import GUI, uncompressed, no mips). HudWindows.Slot(..., icon): flat steel,
  icon 44 of 68 px, ran out = 35% + steel "0", count in Barlow Condensed Bold. Used in the hotbar, inventory and craft list.
- Rack + Combo arm out of M1: Quick.InM1(k); Quick.Set refuses them, a saved slot shows empty, hotkey skips, inventory hides,
  craft "Engine" tab hidden while empty, Engineer hints gated. Default slot 8 = Forge (was Rack).
- Fonts: Resources/Fonts (Barlow Condensed 400/600/700 + Big Shoulders Display Black, a static 900 instance cut with fontTools; OFL.txt
  beside each, README). UiFonts.cs loads them. In use only in the hotbar (counts, key numbers); the HUD-wide swap is a separate job.
- Not done: icon set proposal 1 "TAB  Craft more" prompt on pressing an empty slot (not in 9F).
- Shots _coder_hotbar_m1_icons.png, _coder_hotbar_m1_inventory.png. Tests 28/1, tutorial pass.

## DONE 2026-12-02 ~23:20: item 4 LoudLog re-run (trims were already in bc2cba6; uncommitted LoudLog fix: 4 iron ore so tier 0 ignites)
- Trims check out; NEW: running engine voice about 10 dB over the ladder since 2fde151 (voice follows the needle). Notes _coder_loudness_round3_*.

## DONE 2026-12-02 ~23:15: Systems bar pile spec (gaps vs 8a41521 closed; uncommitted)
- knobs: shelf_pile_on 1, shelf_pile_cap 14 (separate from shelf_zone_cap), shelf_pile_hide_s 0.4, bar_pile_dull 0.08; bar_drop_life = glow fade.
  My old bar_pile_col_m/row_m/o_m/layer_m knobs are gone.
- BarDrop: spec slot table (8 bottom 4x2 + 6 top 3x2, front row o 1.4 first), fixed per-slot yaw +-8; drop rests on slot min(shown+inFlight, cap-1);
  over-cap bar lands on top and shrinks out in 0.4 s (opaque mats, so scale not alpha); pile bar glow fades to col*dull, never goes;
  shared glow mat per source + MaterialPropertyBlock. HudAlt: second line "14 on the shelf" when a zone is over the cap.
- Check: 40 bars -> 40 pile objects; 48 -> 42 (capped), labels 16 + "14 on the shelf"; E at the shelf took 46 in 1 s, pile shrank.
  Shots _coder_pile_spec_hot.png, _coder_pile_spec_alt.png. Tests 28/1, tutorial pass.

## DONE 2026-12-02 ~22:55: outline v13 (uncommitted)
- PH_EngineOutline_s0_v13 in Art/Layout, outline_model_ver 13. Holes at x -3/+3 on all faces, centre = Casting Wheel notch; COL_Engine still solid.
  Shots _coder_outline_v13_front.png / _east.png.

## DONE 2026-12-02 ~22:45: Art's bar ingot in (Lead)
- PH_BarIron_s0_v01 / PH_BarCopper_s0_v01 copied to Art/Props; BarDrop.MakeBar loads the newest via LeverStand.Model (now public,
  pin knob bar_model_ver), root at the bar centre, model 0.15 down (pivot bottom centre); "any" and other bars use iron. Falling bar
  glows on instance copies of its materials. Cube + Placeholder log only if the model is missing. Shot _coder_shelf_piles_model.png.

## DONE 2026-12-02 ~22:30: plans 4 + 5 (director "yes plan 4, yes plan 5"; committed)
- Plan 4, no card hand: HudBurn Hand() gone (only ArmPrompt for the parked combo arm, Tune.Combos), Engineer Cards/FeedCard/FeedIndex/FeedKeys
  gone, 1-6 are the quickbar in burns (Builder), bot no longer feeds a coal card when starving. `Engineer.FeedMode => false` is a STUB
  kept only because Fight.cs (Coder 2) reads it; Coder 2 can drop that read, then delete the stub. Racks/combo arm code parked, not deleted.
- Plan 5, bar piles: BarDrop.Piles (GameObject "BarPiles") shows each zone's waiting bars as a pyramid (2 rows, 3/2/1/1 columns, layers),
  max shelf_zone_cap 14 per zone; count keeps going. Follows ShelfZones() so hand/inserter takes shrink it. Drops land on their pile slot
  (BarDrop.Slot). Bar = code cube, logged PLACEHOLDER "bar ingot (BarIngot)" until Art's model. Knobs bar_pile_col_m/row_m/o_m/layer_m.
- Taking: Layout.NearShelf (shelf_hand_reach_m 1.6 to a shelf tile centre, front or sides), nearest zone with bars, lit or not; the
  mouth/face take is gone when the shelf is on. TrayFull / TrayCap removed everywhere (smelt pause, IgniteBlock, hints, HUDs, bot).
- Bot ShelfSpot(): one tile past the shelf's outer row at x 0. Checked: 28 pass/1 skip, tutorial 1-12, play check (50 bars → piles 42 incl.
  flying, E at front and at the side x -5 works, 2 m out does not), bot 12 min (tray emptied at the shelf, 0 teleports).
  Shot: reports/playtest/notes/_coder_shelf_piles.png.

## DONE 2026-12-02 ~22:15: director rev playtest bugs 1, 3, 6, 7 (Lead list; committed)
- 1 sound: EngineVoice x = Rev 1:1 (the hot-idle floor 0.18+0.2*heat held the pitch flat to ~7-8 on the gauge). Rumble/rattle still use heat.
- 3 rev camera: Engineer.RevLock (player F ignite, not Fight, not the bot) = no movement/dash from ignite until the report is
  closed and the F camera is Off; IsoCamera no longer leaves the rev view on a move key while locked. Fight toggle still allowed.
- 6 soft lock: tray 40 -> smelting pauses -> queue (2) full -> CanIgnite false, F silent. Gym bench never took bars and its feed
  loop added 120 fuel/frame (the 78k-coal burns). RevBench clears the tray + feeds only while fuel is missing; EngineCore.IgniteBlock
  says why F can't light (flash on the press). Real cure = design 5 (bars on the P2 shelf never block).
- 7 shadows: iso camera sat 60 m back, URP shadow distance 50 -> the ground was past the cut-off, the stairs bias swept it.
  Knob iso_cam_back_m 30 (ortho, same picture). COL_ meshes are off (not the cause).
- Q2 answer: during the black box, F only closes it; after that, while bars still smelt, F ignites unless queue/tray block (now said).
- Checks: tests 28/1 skipped; tutorial 1-12 pass; play-mode script: W moves 0.00 in the rev, voiceX = rev, F flash on a block.

## DONE 2026-12-02 ~20:20: F9 screenshot markup (Lead job, director-approved; uncommitted)
- New MarkUp.cs (added to the HUD object on the first F9): F9 pauses, grabs the frame at its end, then shows it full screen with
  Pen / Box / Text (click, type, Enter), red/yellow/white, Undo (and Ctrl+Z), Clear. TYPE row required: Feeling (old feeling buttons) /
  Design / Art / Technical; note line for all. Save = reports/playtest/notes/<date>/<HHmmss>_<type>_marked.png + _clean.png +
  Telemetry "mark" (type, feel, note, paths, t, map, engine, gear, rev, heat, in_red, raid, fight, x/y/z). Esc/Cancel = no save
  (Esc while typing a text mark drops only that text). GUI.depth -1000, eats mouse/keys. F9 is ignored while a text box has focus
  or the F1 menu is open. HudWindows lost the old Mark panel (Hud.Noted flash kept); Hud.cs: report-close keys ignored while open.
- IMGUI gotcha: label normal.textColor was ignored (red came out grey) - tint with GUI.contentColor.
- Samples: reports/playtest/notes/_samples_coder/ (Lead moved them; the dated folders hold only the director's notes). Tests 28/1 skipped.

## DONE 2026-12-02 ~14:40: one shift hint (Lead; uncommitted)
- hints.csv "band": now "Hold Q, press E when the needle is in the green" (quoted; the tutorial bot shows it).
- HudV1 GradeTag: the first-burn line "Hold Q to rev, press E in the window" is skipped while RevGauge.Shown, so the REV
  view keeps only HudBurn's "SHIFT: hold Q, press E when the needle is in the green". Director: no picture-in-picture of
  the lever dial; the gauge is on-screen only. Tests 28/1 skipped; tutorial 1-12 pass; game_1..4 shots re-taken.

## DONE 2026-12-02 ~14:20: Lab-style HUD rev gauge (director lock via the Lead; uncommitted, sent to the Lead)
- New RevGauge.cs (on the HUD object; Bootstrap + GymScene add it). Copy of the Lab DASH tach: needle = e.Rev every frame,
  no smoothing; track, red zone, green window + perfect band, x100 rpm labels (I6 preset scaled), gear number, 10 shift
  LEDs (Lab lightsState: green/yellow climb, blue in window, white blink on perfect, all red over). Lab dark colours.
- Size R = 11.5% of screen height, box 2.7R x (2.4R+40k), drawn with GL + IMGUI labels; sits beside the Master's screen
  position (towards the centre), clamped, eased 8/s. Shown = engine Running, no raid on, F1 menu closed.
- HudBurn: the small rev bar (window, perfect, red end, white tick) is hidden while the gauge shows; label now "SHIFT: hold
  Q, press E when the needle is in the green". The lever box needle stays HEAT (locked).
- Shots: reports/playtest/rev-gauge-2026-12-02/ (gym_1..4, game_1..4: climb lights, in window, after shift, over).
- Tests 28 pass / 1 skipped; tutorial bot steps 1-12 pass. Open: the tutorial hint still says "Let go when the needle is
  in the band" (Tutorial text, not changed).

## DONE 2026-12-02 ~14:15: Rev Bench phase 1 (test maps plan; uncommitted, sent to the Lead)
- Needle lag, measured: not fps (~400 editor), not input (Q revs on the same frame), not the curve (= Lab). Causes:
  (1) PORT BUG, fixed: Rev froze after E (Q still held: stuck at 0.841 for 3 s+, needed a fresh Q press), froze after
  Q-up, snapped to 0 on cancel. Now continuous like the Lab's EN.x: EngineCore ticks Rev every burn frame (gas climbs,
  off-gas falls), shift = gearDrop 0.62 (top gear x0.8), short shift = bog (rev_bog_s), held Q re-revs at once
  (Engineer: In.Held + BeginRev(quiet)), ignite Rev = 0.18. EngineVoice x = max(hot idle, Rev).
  (2) CHOICE, asked the Lead: the lever box dial needle shows HEAT (it never moves on Q). Waiting: show rev instead?
- F1 Test maps (TestMapsMenu.cs, DontDestroyOnLoad): Game = Shift.Restart; Gym = GymScene.Build (same scene, built in
  code; Fight.Make then Fight.I.enabled = false = no raids; no factory/ore/tutorial). Playground/Zoo greyed.
- RevBench.cs: keeps the engine fed, auto-closes the report, Lab feel strip + readout, logs every graded rev via
  EngineCore.RevGraded to reports/playtest/rev-bench/attempts_<date>.csv (t ms, r, e = (rev-centre)/half, + knobs).
  sample_bot_test_2026-12-02.csv = my scripted 8 shifts (not the director's).
- TuningPanel.cs (F2): live sliders for knobs rev_punch, rev_top_end, rev_time_s, rev_speed, rev_gear_slow,
  win_center_lo/hi, win_half, rev_bog_s, lever_needle_ease; Save writes the value column of knobs.csv (editor only).
  These were consts (DraftOne / Tune) and are now knob properties; RevCurve rebuilds when its inputs change.
  RuleTests: H is a property now (Tune.WinHalf is no longer const).
- Checks: 28 tests pass / 1 skipped; tutorial check passes 1..12. Shots: reports/playtest/rev-bench/1..5.

## DONE 2026-12-02 ~23:30: F camera v2 + dial ticks (uncommitted, sent to the Lead)
- IsoCamera: RelicCamera phase machine Off/In/Rev/Ship/Out (old relicK glide removed). F burn view -> In (glide 1.3 s, +2 m arc)
  -> Rev (REV pose, 12 mm, pitch +5, shift 0.08) -> on EngineCore.LeverShipped (a completed pull only) Ship: glide to B2 1.2 s
  -> Out after ship_beam_delay_s + relic_cam_beam_hold_s -> Off. A move key leaves for the rest of that burn (F can't exit: F hold = ship).
  X-ray cut open whenever the phase is not Off (closes after the camera has left). Knobs: relic_cam_in_s/_in_arc_m/_ship_s/
  _ship_arc_m/_beam_hold_s/_out_s, ship_beam_delay_s 1.6 (Systems owns it).
- RelicBuild.RelicView: RevPos/RevFwd/RevHFov/RevShift, B2Pos/B2Aim/B2HFov, Lens()/NoLens() (physical camera), CamOn (grey box too).
  RelicPreview uses Lens. EngineCore: LeverShipped event, beam delayed (BeamIn, FireBeam; pod+embers rise from the Core on the grey box).
  Hud hides the BlackBox during the Ship shot.
- FCamCut.cs (new): grey box x-ray = Step1..3 swapped to Section materials with a box limit (Section.shader _Axis/_Range) +
  PLACEHOLDER code cylinder proxies (rule 17, logged): case, jacket, 4 bores, pistons, rods, crank, spinning with revs. They are
  needed: without them the cut is an empty trench. Remove when Art/LD's cylinder model arrives.
- Captures: reports/playtest/f-camera-v2-2026-12-02/ (0..8 phases, 9 dial ticks). Tests 28 pass / 1 skipped; tutorial not re-run.
- Dial ticks: v04 Dial_Ticks was inside out (42/42 tops faced in); LeverStand.OutwardTicks makes a flipped copy on load (cached).
  Tick geometry is identical to v02 (all 21: 0..3 mm proud of the face, same sizes), so the FBX only differs in winding.
- Open: real beam not built (pod+embers stand in). Seen, not mine: NRE in HudV1.cs:90 (EngineCore.I null) on play stop/start.

## DONE 2026-12-02 ~22:00: lever box v04 (uncommitted)
- ArtSource/Props/LeverBox/PH_LeverBox_s0_v04.fbx copied to Art/Props (newest wins, lever_box_ver 0); its .meta = v02's import
  settings + material remaps with a new guid. Collider unchanged (1.24 x 0.78 x 1.3). Shots: reports/playtest/leverbox-v04-2026-12-02/.

## DONE 2026-12-02 ~21:45: grey box v08 + bar drop/fountain + hopper drop-in (uncommitted)
- v08: LD_EngineGB_s0_row73_v08.fbx copied to Art/Layout/. LayoutModels.Trays: greybox_model 2 (new default) = v08,
  1 = v07c, 0 = LD_Trays_Z2_s0 (now exact names, not prefix-newest). Checked in play: 4 faces, 4 HopperMouth/Throat + 4
  COL_Hopper MeshColliders each; BarMouth_* at (-3/0/+3, 1.3/1.5/1.3, z -23.2), BarSpout (0, 7, -22.5).
- New BarDrop.cs: Fountain(bar) = one ParticleSystem (URP Particles/Unlit, additive) Emit per bar at BarSpout + one point light
  fading 0.3 s; Drop(bar, zone) = scripted slide out of the zone's mouth, fall to shelf (bar_drop_shelf_y), decel slide to a rest
  spot in the zone, Klink, glow fades, gone after bar_drop_life. Cap 40, 0.05 s stagger. Knob fallbacks if the empties are missing.
  EngineCore.ProcessQueue: with a shelf -> Fountain + Drop(zone = ShelfZones() last); no shelf -> old BarFly throw.
- New HopperDrop.cs: each fed item (EngineCore.Take from a belt/inserter cell, HandFeed from the engineer) emits one cube chunk
  from the nearest HopperMouth of its kind (coal = fuel) falling ballistically into its HopperThroat (lifetime = flight time).
- Knobs: fountain_*, bar_drop_*, bar_mouth_*, hopper_drop_* added after greybox_model.
- Captures reports/playtest/greybox-v08-bardrop-2026-12-02/ 1..6. 28 tests pass, tutorial passes.

## (older) (updated 2026-12-02 ~21:15)

## DONE 2026-12-02 ~21:15: item 4 ore scatter (director: "always pairs side by side"; uncommitted)
- Layout.PlaceRings: knob ore_scatter 1 = ScatterRing per ring, 0 = the old fixed shapes (kept). Same vein pool per ring as the
  shapes (count, ore mix, vein size), cut into random clusters: size ore_cluster_min/max_rN, blob or strand (ore_strand_odds,
  bend ore_strand_bend_deg), spacing vein+1+0..ore_vein_gap_max at any angle, mixed last vein (ore_mix_edge_odds, totals kept),
  cluster gap >= 2 (wants ore_cluster_gap_rN). Ring 0 lays a coal cluster, then iron, first; VeinOk keeps ring 0 in the field and
  warm (radial heat). FrozenSlots unchanged. Failed clusters fall back to singles (ring 1/2 single may go 3 veins further out).
- Own System.Random: ore_seed, else world_seed*7919+17, else fresh (Telemetry "ore_seed"). MakePatchLooks: one blob per vein
  (ore_blob_per_vein; Blob() split out). 16 knobs added after ore_ring0_max_m in knobs.csv.
- Checks: seed 2 = 82 veins / 578 tiles with the same per-ring ore counts as before; same seed replays (same fingerprint);
  seed 4242 differs. Captures reports/playtest/ore-scatter-2026-12-02/1_before_seed2.png, 2_after_seed2.png, 3_after_seed4242.png.
  28 tests pass; tutorial passes. Q-path for bug 1 checked: Q adds no cost (405-460 fps in the director's sequence).
- Note: Knobs.Set before play is lost to the domain reload; to try an ore_seed edit knobs.csv + AssetDatabase.Refresh.

## DONE 2026-12-02 ~20:45: director playtest bugs 1-3 (uncommitted)
- 1 Ignition fps: HudV1.EngineCorner called EnsureTex(0.5f) and HudBurn.BurnUI EnsureTex(RedStart/RedEnd): the 256x136 dial
  texture flipped between two ratios and was rebuilt with SetPixel (and leaked) on every GUI pass of a burn. Found by toggling
  root objects in play (HUD off = render 20 ms -> 0.6 ms). Fix: EnsureTex(-1) skips the dial; old dial destroyed on rebuild.
  Burn fps in the editor 46 -> 432 (idle 475). Also EngineVoice's one-shot AudioSource moved to a child (a 2nd source next to
  OnAudioFilterRead logged a warning + stack trace per Play).
- 2 Lever box: no mirror (det +1 on all 4, import scale 1). Art's Lectern mesh: 5 of 6 body faces wound inward (only +X end and
  the plinth are right) = Art's fix, FBX not edited. LeverStand.AddBodyCollider: BoxCollider fitted to Lectern (1.24 x 0.78 x 1.3);
  player stops at the box; AtLever still true from the pulpit.
- 3 Mining: tutorial hand mining unlocked only on "ship"; a first burn that flamed out never counted, so step 6 "Mine coal" opened
  with mining locked and a blank hint. Now ship or flameout (or a mined:* step) unlocks it. Hint "Hold E: mine coal" (drill rate
  only once drills are unlocked); locked vein says "Hand mining opens after your first burn"; frozen vein has its own hint.

Role: Coder / Playtester. Branch `night/engine-draft1-unity`. Never commit, push or switch branches; the Lead commits.
Report to the Lead (`local_02a763ff-6e6d-45ad-a30e-983ccab19d7e`) in under 10 lines. Only update the coder line in `reports/board/status.json`.
Rule 14 "Lock, then build": build only from locked rows in `reports/Studio - Locked.md`.

## DONE 2026-12-02 ~19:45: grey box v07c in the game (uncommitted)
- LD_EngineGB_s0_row73_v07c.fbx copied to Art/Layout/ (default importer, as the trays).
- LayoutModels.Trays is now a property: knob greybox_model 1 = "LD_EngineGB_s0" (v07c), 0 = the old LD_Trays_Z2_s0.
- Placed 4x with FaceRot. Checks: 64 nodes; 40 Drive_* (10 per face); Lever_pivot (0.74, 4.06, -21.95); LeverBox_root and InspectionPort_root as in the LD brief; COL_ colliders on.
- Checks: 28 tests pass; tutorial check passes; bot 15 min has 0 place fails, 0 teleports, drills 9.0, raid held.
- Captures: reports/playtest/greybox-v07c-2026-12-02/1_iso_south_face.png, 2_f_view_south_lever.png.

## DONE 2026-12-02 ~19:20: first-tech costs in techs.csv for tonight's playtest (director yes; uncommitted)
- drills Gear 1 + IronBar 12 (no copper).
- inserters, belts: Gear 1, IronBar 10, CopperBar 5.
- automation: Gear 6, IronBar 45, CopperBar 22.
- labs and capacity1 unchanged.
- Checks: 28 tests pass (1 skipped: casino words); tutorial check passes steps 1-12.
- Pace on these costs (09-39_bot35): drills research starts 9.3, done 10.3; inserters 12.1; belts 17.4; automation 28.6.

## DONE 2026-12-02 ~19:00: frost edge v04, fade centred on the build line (uncommitted)
- Heat.hlsl FrostFromS: `s >= 0` early-out removed; t = saturate((-s - (blob - 0.5) * wobble + 0.5 * blend) / blend). The mid tone sits on the line; look only, build/power still follow s >= 0.
- FrostGround.shader: the build grid is now drawn after the frost mix, so it shows over the light frost inside the line. Headers updated.
- M_FrostGround values unchanged. Source record: tools/unity/Frost/v04/.
- Captures 3e (build off) and 3f (build mode).
- Pixel walk: brown to about 1.3 m inside, frosty from the line out, full by about 2 m outside. The edge noise narrows the visible fade to about ±2 m.

## DONE 2026-12-02 ~18:40: frost edge v03 (Art a471e9f; uncommitted)
- Copied tools/unity/Frost/v03/Heat.hlsl + FrostGround.shader to Art/Shaders/Frost/.
- M_FrostGround: _FrostBlend 8, _FrostWobble 1.5, _EdgeNoise 0.45, _EdgeNoiseTile 3.
- Shader compiles with 0 messages.
- Captures 3c (build off) and 3d (build on) in morning-2026-12-02/.
- Pixel walk: warm ground everywhere inside the line; frost starts about 3 m outside and is full by about 7 m.

## DONE 2026-12-02 ~18:20: copper-free first tech test (bot only; techs.csv restored)
- Test costs:
  - drills: Gear 1, IronBar 12.
  - inserters, belts: Gear 1, IronBar 10, CopperBar 5.
  - automation: Gear 6, IronBar 45, CopperBar 22.
- Results (log 09-39_bot35):
  - drills 10.3; inserters 12.1; belts 17.4; automation 28.6.
  - 0 meltdowns; 2 raids held. All of Systems' targets are met; belts is +5 min after inserters.
- No start-kit gear: the bot crafts the first gear at 2.9 min. Copper bars: 5 at 10 min, 0 at 14, 1 at 16.
- The real techs.csv retune waits for the Lead's OK after the director plays.

## DONE 2026-12-02 ~18:00: Systems' cheap-first-tech test (bot only; techs.csv restored)
- Test costs:
  - drills, inserters, belts: Gear 1, IronBar 10, CopperBar 5.
  - automation: Gear 8, IronBar 50, CopperBar 26.
- Results (log 09-26_bot35):
  - drills 15.8 (target ≤ 11); inserters 17.4; belts 18.9; automation 32.1.
  - 0 meltdowns; 2 raids held.
- 43 bars forged by 10 min. At 10 min the bot carries 13 iron bars but only 3 copper bars: early copper ore (hand-mined, crude copper drills) is the limit.
- Sent to Systems with options: a copper-free first tech, or a starting copper drill near the engine.

## DONE 2026-12-02 ~17:30: Systems' copper rerun (uncommitted)
- knobs: bot_research_window 1; new bot_cu_ahead 2.
- BotPlayer:
  - copper-first hopper: while the copper bars on hand are short of what the next 2 techs need, loads put copper first, up to half the hopper; iron leaves room for the copper being carried.
  - load what is carried before mining more.
  - holdBuild: the next building's full ore is held back from the hopper. wantBuild is only what is still missing; using it fed a carried inserter's ore into the hopper, and nothing was built in 35 min (08-19).
  - collect a short bar from the tray or the output chests (with an output line, the tray was only emptied when full: 29 bars sat in it).
  - the snapshot shows the hopper split (fe/cu, copper-short).
- Best run is 08-45_bot35: 5 builds by 12.0 min; research 4/26 (drills 17.7, inserters 20.6, belts 23.9, automation 30.5 = tier 1 on target); labs not reached.
- Tried and reverted: a hard iron cap at half the hopper. Copper sat at 12/12 from 18 min, but early burns lost ore (drills 19.3 min).
- Finding: the limit is now the engine's bar output (about 250 bars per 35 min at yield 0.3) against research cost (about 280 bar-equivalents through labs). That is Systems' economy, not the bot.

## DONE 2026-12-02 ~16:30: frost v02 + Systems' two bot fixes (uncommitted)
- Frost v02 (Art): Heat.hlsl + FrostGround.shader from tools/unity/Frost/, M_FrostGround _FrostBlend 0.6 / _FrostWobble 0.8. No frost inside the build line (pixel check). Shots 3 + 3b in reports/playtest/morning-2026-12-02/.
- Bot (BotPlayer.cs; EngineCore.ForgeInOf added):
  - Bars come from the engine: research/build bars -> barNeed -> wantFeed ore (bot_feed_ore_per_bar 1.5); LoadEngine puts feed ore first; no hand-smelting for research.
  - Plan steps gated on research are passed over (CurPlan, planDone; "WAITING ON RESEARCH" note) and taken up when the tech lands.
  - Rolling research queue (bot_research_window 2) so cheap techs don't eat the parts for automation/labs.
  - Gather: build ore before feed ore; chests holding the short ore first; other chests only at 300+ while an ore is short; coal only to the burn minimum while a build is short; BuildFirst also for raw-ore builds.
  - Bot 35 min (08-02_bot35): 7 builds by 14.6 min (3rd copper drill), research 5/26 (automation 32.7 min), 27 burns, 2 raids held. Labs not yet (next in queue); 202 copper ore carried but 20 copper bars: the copper feed is still too thin.
- RuleTests.Tiers_AreALadder: Tech.Done cleared before Pacing.Begin (a bot run that researched automation left it in the statics). 28 pass.
- Editor note: `./tools/bot/run.sh` right after `unity recompile` can hit "No Pipeline instance" (domain reload); check the output and rerun.

## DONE 2026-12-02 ~14:30: morning captures + blackout frost creep (uncommitted; 6987fff has the earlier work)
- Morning captures in reports/playtest/morning-2026-12-02/ (1 F view at the south Pulpit = the burn swoop, relic is off; 2 iso south face; 3 frost edge build mode stage 0; 4 Too cold cursor).
- Blackout frost creep (Power.cs, look only): Power.Creep 0..1 rises over the 25 s blackout and falls at heat_warm_mps after; only the shader's _HeatR uses LookR(). FaceR/HeatS/Covers unchanged. Knob heat_blackout_creep 1 (share of the way from the edge to the face). Check: look R 50 -> 36.7 (12.5 s) -> 23.5 (25 s, the face) -> back to 50 in 13 s; true R 50 throughout.

## DONE 2026-12-02 ~13:30: lever box v02, inspection ports, frost values, Too cold UI, bot stall (uncommitted)
- Lever box v02: PH_LeverBox_s0_v02.fbx + Art/Props/LeverBox/ (LB_DialBand.shader compiles; T_LB_Digits_v02 Point; T_LB_Glyphs_v04 on M_LB_Glyphs_v04; importer remaps DrumDigits->_v02, Glyphs->_v04, DialRed->M_LB_DialBand). Needle = Heat/RedEnd (same as the HUD dial); band _RedStart = RedStart/RedEnd, _RedEnd 1, _Pulse = Closeness while InRed. Drums roll with lever_box_drum_sign -1 (digit d at -36*d deg); live reads 1.00 / 001.
- Inspection ports: LeverStand.MakePorts puts PH_InspectionPort_s0 (newest vNN; inspection_port_ver pins, inspection_port_on 0 = off) on every LD InspectionPort_root, zero local transform, colliders removed (deck collider stays). 4 on the deck.
- M_FrostGround.mat: Art's 5 values. Power.cs hides the field LineRenderers on the frost ground (heat_lines_on_frost 0), so the shader line (build mode) is the only edge.
- Too cold UI (UI Designer spec): Builder ColdFirstSays/ColdHereSays by EverLit, cold ghost, refused click = RefusedAt + Sfx.Deny (clunk); HudV1 cold blue #9CC8F0 label, 2 px edge, frost icon, +-4 px nudge 0.15 s, timer restart; first-cold prompt 4 s once per world (no save system yet), skipped on Tutorial.OnIgniteStep.
- Bot stall (not "two labs", not heat): research could not craft while a raw-ore build waited. Fixes in BotPlayer: RawOnly builds let research craft on; no hand-smelting of ore the next burn needs (OreSpare); drill chests are not emptied when a wanted ore is short and the chest holds none of it (copper was never mined); Wishlist labs moved after automation; BuildFirst() gate (bot_build_first_s 30); snapshot shows the plan. Bot 35 min (06-12_bot35): research 6/26, labs next at 29.7 min, 17 burns, 2 raids held. Labs still not built: 25 copper bars, all bot drills are iron (Systems' economy call). Ring 1 not reached in 35 min.
- Tests: 28 pass (casino-words test skipped as before).

## DONE 2026-12-02 ~12:00: lever box wired + ring 1 spread 70 (uncommitted)
- New LeverStand.cs: one Art PH_LeverBox_s0 per face (newest vNN in Art/Props; lever_box_ver pins one; v02's LB_DialBand gets _RedStart/_RedEnd from e.RedStart/RedEnd). Parented to the LD's LeverBox_root at zero local transform with IDENTITY rotation (the root already has the FBX axis turn; adding the model's -90 X put it upside down). Fallback = knob spot (lever_box_a/o/y/yaw). Layout calls LeverStand.MakeAll(root) after the trays.
- Wired: Needle (revs 0..1 = left..right; lever_box_needle_sign -1 from an axis probe), Lever (pulls toward the player while F held at that face; sign 1, lever_box_pull_deg 50), Lamp_Shift_0..6 by revs, Lamp_Fire_1/3/4/2 by shift grade, FuelFill = coal/capacity, Drum_Ratio/Bars roll 36 deg a digit. Lever world spot = the LD's Lever_pivot (0.74, 4.06, -21.95) exactly. Drums show blank faces: v01 has no digit texture (Art).
- knobs: lever_spot_model 1, lever_box_* (from_ld, a, o, y, yaw, ver, pull_deg, lever_sign, needle_sign), bot_lever_front_m 1.1 (BotPlayer ToDeck stands that far in front of the lever).
- ore_ring1_spread_deg 160 -> 70 (Systems): seed 2 ring 1 = 18/18 in the south quarter, bearings -38..41, 58-73 m; 9/18 warm at stage 1 (R 65), the rest at stage 2.
- NOTE: after a sed edit to knobs.csv run `unity recompile .` (asset refresh) or play mode still reads the old CSV.

## DONE 2026-12-02 ~10:30: radial heat + frost ground (uncommitted)
- knobs: field_shape 2, heat_base_m 50, heat_per_stage_m 15, heat_warm_mps 2, heat_face_bonus_m 0.
- Power.cs: HeatR (base + per stage x stage + face bonus, x burn swell); FaceR[4] per face (0 = sealed / not lit; the front rolls out from Half at heat_warm_mps from the face's open time, south = first ignite via EngineCore.EverLit); HeatS mirrors Art's Heat.hlsl; Covers (shape 2) = outside the engine && HeatS >= 0. Radius = HeatR - Half for the old callers (Fight, Nest, HUD).
- Field line: arcs per lit quarter (diagonal where the neighbour is sealed or colder), fill per quarter, sealed quarters a dashed arc at R. Telemetry heat_r on each stage change.
- Frost: Power sets _HeatR / _HeatCentre (0) / _HeatWarmth (saturate(Level-1) while burning) / _HeatBuild (Builder on) each tick; Bootstrap puts Resources/Frost/M_FrostGround on Ground. Art's FrostPreview.cs (+ meta) removed.
- Builder.TooCold: "Too cold to build here" for every kind, except a wall on a Gasket footing or sill tile; drills judged at the vein centre.
- Layout.PlaceOne ring 0: farthest footprint corner <= heat_base_m - 1.
- Bot: HeatReady gates the plan list (built once, so it must wait for the heat) and builds; before the first fire it burns and hand-loads any ore. Snapshot shows heat R + faces.
- Checks: 28 tests; play: R 50/65/80/95, ring 0 8/8 warm at stage 0, ring 1 6/18 at stage 1 (the other 12 lie in the sealed E/W quarters on seed 2), ring 2 4/32 at stage 3; frost edge and arc line match in a screenshot. Bot 20 (seed 2): 0 too-cold fails, 0 place fails, first burn 0.8 min, 15 burns, raid held. The bot never reached ring 1: its plan stalls at "two labs" (research 1/26), a bot plan-order issue.
- Not done: the blackout frost creep (look only), a ring-1 bot check.

## DONE 2026-12-02 ~09:00: bot freeze fix + outline v12 (uncommitted)
- BotPlayer.ReadyToBurn: false while E.QueueFull || E.TrayFull (the 9-16 min freeze: tray 40 -> Burn -> LoadEngine loop, all 6 R3 passes + PC1).
- BotPlayer.Mine: skips d.Frozen veins (second freeze).
- Bot feed rows 6 (coal) / 7 (ore): row 5 is the walk lane (Systems).
- outline_model_ver 12; climb check: up one flight, deck y 3.98, down the other; 28 tests pass.
- Checks: 14-min bot = 5 plans, 7 burns (1 meltdown), held 13/13, 0 place fails, 0 teleports, no freeze, ignites from the deck. 7-min bot rows 6/7 clean.
- Next: radial heat + Art's frost globals (remove FrostPreview.cs, ping Art), then lever box wiring (LD pivot 0.74, o -1.55), then Systems' minute-by-minute from PC1's clean bot 20.

## DONE 2026-12-02 ~08:00: P2 bar shelf, stairs in, deck D-in (uncommitted)
- outline_model_ver 11 (COL cut to o -2.0). LD trays v06 checked in play: stairs o -1.55..-0.35, foot +-7.5 to top +-2.75, deck x +-2 o -2..0 top 3.9, grate, rails; the player walks up one flight, across the deck (y 3.98) and down the other.
- Shelf: trays.csv `Z2,shelf,out,-4,9,2,0,zoned` (replaces outL/out/outR). Claimed by the engine (rows 0-1). Zones iron -4..-2 / any -1..1 / copper 2..4 (shelf_any_half 1). `Layout.ShelfTile`, `ShelfPick` (the inserter's Back must be a shelf tile), `OutputAt` uses it. `EngineCore.ShelfZones()` puts each waiting bar in a zone in order: no sort = any, spill to the emptier end (shelf_zone_cap 14); upgrade `shelf_sort` (knob shelf_sort 1 = test switch; nothing grants it in game yet) = iron/copper to their zones, a full zone spills to any. Inserter takes only from its zone. Zones are recomputed live, so bars "slide" to refill (a free pick takes the spill).
- Hand collect: NearMouth checks both shelf rows (bar spot (5, o 3.5) is in reach). HUD Alt: 3 labels (iron bars / bars / copper bars, n/14).
- Zones: stair no-build tile +-8 rows 0-4 (stair_apron_from 8, along 1, out 5); low bay edges +-6.5 rows 0-4 (centre_bay_half 6, depth 5) and chests are low parts now.
- Deck/lever: knobs lever_spot_x 0, lever_spot_o -0.75 (LeverBox.Spot uses them; lever_spot_model 1 = the LD's Lever_pivot, now at (0.74, 4.06, -21.95)), lever_use_r 1.5, ignite_on_deck 1 = F ignites only at the lever (Engineer `near`; hint "Up the stair at the lever, hold F"). pulpit_o, stair_o knobs.
- Camera: `Layout.OnStairs` (o -2.0..+0.45, |x| <= 8.5, y > 0.3) pushes the iso focus out by stair_cam_bias_m 1.5. There is no 3rd-person factory camera, so the bias is on the iso one.
- Bot: bar spot (5, o 3.5) knobs bot_spot_bar_x/o; OutputLine = 3 lanes (picks 0, -3, +3 on row 2, belts rows 3-4, chests row 5); FullestOut() empties the fullest; ToDeck() climbs the + flight before ignite, WalkTo goes OffDeck() first when y > 1.5.
- MakeTrays fallback (no LD model) moved to the P2 layout.

## DONE 2026-12-02 ~06:30: outline v09 + ore v09 (uncommitted)
- knobs: outline_model_ver 9 (intake A, hood <= 1.80, solid face behind trays v04; no collider over the pits, checked by rays), ore_model_ver 9 (darker coal).
- LayoutModels cache is now keyed by prefix + pin (it outlived Play mode, so a knob change kept loading the old version).
- Bot 6 min: 0 teleports; 3 place fails = "no Belt in stock" on the iron line (first run to reach it). It's a bot economy gap, not the trays: the lanes are shorter now (end at row 2).
- Trays v05 (LD, 1fee210) checked: the basins are unchanged (±10.5..14.5, z -23.5..-25.5). The shelf is now in the model (Plate_shelf x ±4.48, out of the face, top 0.5; PlateZone_iron/any/copper); Lever_pivot is at (0, 3.9, -22.75) and LeverBox.Spot reads it. The code still has the 3 out mouths on row 0: they change with P2.
- Queue item 5 (after P2/stairs/deck): wire PH_LeverBox_s0_v01 (director-locked art-leverbox-v01, 7f65ed1): needle, dial window, lamps, number wheels, FuelFill, lever; red zone from e.RedStart/RedEnd (never 0.86); position + facing as knobs until the LD re-places it.
- P2 corrections (Lead): deck o -2.0..0 (pulpit_o -1.0), COL cut o -2.0..0, bar bot spot (±5, o 3.5). No radial heat (draft).
- NEXT (Lead order): P2 brass shelf + stairs in the face + deck D-in, from "Systems - P2 shelf and the stair moved in.md" (For the Coder, LOCKED), once Art's outline v10 and the LD's v06 FBX land. Lever box v01 (Art/Props/PH_LeverBox_s0_v01.fbx): wire it, don't place it; the red zone comes from e.RedStart/RedEnd, never 0.86.

## DONE 2026-12-02 ~06:00: A trays, v08 ore patches, Alt labels, carry auto-hide, state icons (uncommitted)
- Models: gasket_model_ver 7; outline_model_ver pinned to 7 (v08/v09 are on disk and "0 = highest" would load v09 before the LD's clash check).
- A trays (trays v04): trays.csv inL split -14 w4, inR split 11 w4. A split tray = inner half fuel (+-11..12), outer half ore (+-13..14) (`Layout.SplitFuel`); the old extra ring-tile ore mouth only for 2-wide trays. `Layout.ClaimTrays` (called in EngineCore.Make) puts the pit tiles (rows 0-1) in the grid as the engine: nothing can be built there, and `InputAt` takes an item when the belt / inserter on `from` points (its Front) into a tray tile of the right kind (`TrayTile`, `TrayFed`). Side feeds work from columns +-10 (fuel) / +-15 (ore), front feeds from row 2.
- Stair apron: knobs stair_apron_from 6, stair_apron_along 3 = x 6..8.5 rows 0-2; column 9 buildable.
- Bot: spots from knobs bot_spot_out_m 2.5, bot_spot_fuel_x 9, bot_spot_ore_x 16, bars at (2, o 2.5); its tray lane ends on row 2 (B - SplitDepth). MakeTrays fallback boxes now sit out of the face.
- Ore patches: knob ore_model_ver 8 (v09 waits). `LayoutModels.PlaceOrePatch` loads Art/Ore/PH_OrePatch_<Ore>_s0_vNN, makes the decals alpha-blended + point-filtered. `Layout.OrePatchModel` swaps the code blob for every ring-0 5x2 pair (south ones thawed, 12 frozen); `Deposit.UseModelFrost` replaces the Crust/Ice boxes; Frost hides on thaw (checked: north open -> 4/4 hidden).
- HUD (`Scripts/HudAlt.cs`): building virtuals `AltInfo` / `AltRoute` / `RawState` (Grid.cs Building + Drill, Smelter, Forge, Chest, Inserter, Lab, Assembler). Hold Alt (not in fight) -> labels 20 px, nearest wins, never over the player or the prompt band, engine basins + bar plates per open side, the state icon leads; prompt band "ALT: Held: ..." the first 3 holds. State icons: ICO_State_*_v01 point-filtered, >= 32 px x s, brightness pulse 1 s, grace state_icon_grace_s 1.5, fight shows Damaged only. No fuel (3) is unused: no building burns fuel today. Carry plate auto-hides (carry_show_s 3, carry_near_cap 0.8 of carry_cap 0 = off: no carry cap exists, carry_always 0), change shown as +N / -N. `Hud.AltForce` is a test hook.
- Checked: compile clean, 28 tests pass, screenshots (Alt on/off, icons, carry +2, frozen + thawed patches), bot 5 min x2: coal lane ends at (-11,-26) into the fuel pit, 12/12 coal, 0 place fails, 0 teleports.
- Waiting: PC1 reading-1 logs for Systems' minute-by-minute (none newer than 03:00); bar plates out (sys-plates-out card) not locked, plates still inside.

## DONE 2026-12-02 ~04:45: HUD v1 + #41 + chained-shift feedback + C3 R=15 fixes (uncommitted)
- New `Scripts/HudV1.cs` (palette, plates, objective + research + L4 hint top left, engine gauge with the Noise ring + trays plate top right, carry/power bottom left, prompt band 918-958 with key caps and a progress underline, build label at the cursor, F12 debug block, spiked star markers, chained-shift helpers). Flag is `Hud.DebugOn` (not `Debug`: it would hide UnityEngine.Debug).
- Hud.cs OnGUI: old top-left/top-right panels, controls line and H-282 labels gone. HudWindows: hotbar 10 x 68 on the edge (H-76), no panel, item name 1.5 s; help line removed; craft queue bottom right (4 x 44). Slot() restyled (also used by the inventory).
- #41: breach banner gone (objective "Get to / Hold the <side> seal" + bar = Fight.BreachFill); "SEAL CRACKS" flash, other waves Kick 0.15; prompt "Hold E: Pry open the <side> seal" + one-time going-down hint; fight strip only in F12. Layout test tag only in F12. Tutorial hints: 1.5 s + 0.3 s/word (min 3); TutorialHud's old draw is off (Hud draws it).
- Chained shifts: no per-shift flash; grade tag 0.45 s in a fixed slot; firing-order dots 1-3-4-2 replace the shift log; ratio roll 0.25 s + 1.12 pop; gold ring 0.3 s on perfect; RHYTHM BROKEN 0.6 s; tier word 1.0 s, its sentence a one-time hint. Shake: perfect 0.08 (cap 0.15/s), clean 0, short + over-rev = 0.35+0.04*Pushes + red burst.
- C3: LeverBox.Spot = the trays' Lever_pivot (0, 3.9, -24.4) when trays are on, else (1.5, 0, -(Half-0.5)); RelicView.CamPos = Blender pos x RelicBuild.ArmScale. The relic is not built in the layout-bed world, so these only act when it is. F-on-Pulpit still waits for the lever station.
- Checked: compile clean, 28 tests pass, screenshots (build, F12, fight, prompt band, burn), bot 4 min 0 teleports.
- Not done: world decals (FULL stamp, frost ring) wait on Art; mode slide for the tray rows (they just hide in fight); 4:3 / 5:4 only by formula, not eyeballed.

## DONE 2026-12-02 ~04:00: Systems shift rules + Gasket reading 1 (uncommitted)
- Release mid-spool: graded at release, held (queuedShift, telemetry shift_held), lands in SettleSpool's end; a ship drops it. spool_rev_mult knob (1); the mid-spool rev uses the next gear. The 0.2 kick per shift is gone (UI rule 9).
- Reading 1: gasket_half_m 73.5 (row 73), gasket_model_ver 6 (Seal_<face> toggled by Tick, code seals only if missing), L2 preset ring 2 56-66 + map 120, front_wall_gap_m 35 in Fight.EdgeFar (= 108.5), foundation_wall_cost_mult 0.35.
- Bots: 14 min with models (row 49): raid held, 0 destroyed, 4 place fails, 2 teleports. 14 min reading 1: raid held, 0 teleports, but only 3 burns (8 before): watch on PC1.
- NEXT: HUD v1 + #41 with UI chained-shift rules; C3 R=15 fixes (RelicBuild.cs:147 LeverBox.Spot, :208 RelicView.CamPos); F-on-Pulpit waits for the lever station.

## DONE 2026-12-02 ~03:40: no-pause shift + 25 m port + nest relief + layout model import (uncommitted; R3 is fb01ade)
- No pause after a shift (director lock A): EngineCore keeps State = Burning through the spool (private `spooling`, public `Spooling`); the heat eases in the background; SettleSpool() applies the grade/step at spool end, or first when the next shift (Push) or a ship lands mid-spool; RollWindow moved to Push so a rev started mid-spool grades on a fixed window. HudBurn uses e.Spooling. Bot post-shift wait 0.15-0.4 s. Bot 6 min: shifts graded right, ~3 s apart.
- 25 m port: gasket_half_m 49.5 (row 49 = 48.5..49.5), gasket_corner_m 4 (wall ends 45.5 like Art v05), TooClose band = Row +-0.5, fallback piers at 13.5.
- nest_clear_relief 0.2 + nest_clear_raids 2: Nest.Kill -> Fronts.NestCleared; Fight.StartRaid -> Fronts.Relieve (bot note RELIEF).
- Import hook (rule 17): new LayoutModels.cs. Loads Assets/_Game/Art/Layout/<prefix>* (highest, or pinned: gasket_model_ver 5, outline_model_ver 0 = highest; layout_models 0 = code boxes). COL_* -> hidden MeshCollider (trays + Gasket on Wall layer 10; COL_Engine default layer). Outline v05 replaces code steps + root BoxCollider; EngineCore.BindOutline drives its Intake_0..3 / Core / Socket_0..5 / CoreLight / FireAt. Trays module x4 (FaceRot). Gasket v05 + code rubble seals (PLACEHOLDER log until Seal parts). Ground = cut mesh with holes under trays meshes below -0.1 (basins). Missing file -> code boxes + "PLACEHOLDER:" log.
- Mouth pads/slots (code boxes) are no longer drawn with the trays model.
- Open: Gasket v06 (far wall, row 73) not used; v06 has seals. Builds need Resources/Layout copies.

## DONE ~03:05: R3 smoke fronts + frozen ore BUILT + TESTED (uncommitted). Stopped here: usage limit.
- Files: new Fronts.cs (fronts + BlowBy bank), Fight.cs, Gleaner.cs (gap-seek, PickChew per front, Solid), Gasket.cs (Barrier/FindGap/TestWalls), Deposit.cs (frozenFace, frost crust, Nearest skip), Layout.cs (FrozenSlots), Builder.cs, BotPlayer.cs (bot_wall_mode), knobs.csv (+26 R3 rows), tools/bot/run.sh + bot_run.cs (knob=value args), tools/bot/README.md (6 passes).
- Tests 28 pass. Play check: 24 frozen copies N/E/W, front 30 s tell, raiders use port + corner gaps. Bot 14 min port 8 m: 23 test walls, raid 12.2 from front 26 deg, 0 broken, 0 downs.
- NOT done: nest_clear_relief 0.2 (Nest.Kill hook); port 25 m (knob gasket_half_m 48.5 -> 49.5, row 49); front2_points 60 is my number. Frost crust + BlowBy are code visuals (flag PLACEHOLDER).
- NEXT: import hook (world-aligned FBX at origin, COL_* -> hidden MeshColliders; trays south-face module rotated x4; ground holes at basins; PH_Gasket_s0_v05, PH_EngineOutline_s0_v03), code boxes = PLACEHOLDER fallback. Then HUD v1 + #41.
- Axis pick sent to Art + LD (world-aligned); Systems answered (stepOffset 0.35, belts 0.12).

## DONE 2026-12-02 ~02:45: build line A + Gasket v04 + ore knobs BUILT + TESTED (uncommitted)
- Files: Power.cs (field_shape 1: Covers = square ring by quarter, ties on the diagonal go to either open face; Tick draws open quarters solid + merged with open neighbours + a faint fill (Sprites/Default, field_fill_alpha 0.025; a runtime-transparent Lit material blew out the post effects), sealed quarters dashed + dim; calls Gasket.Tick), new Gasket.cs (footing on tile row 48 = Art's 48..49 snapped half a metre in, port |a|<=12 sill, piers +-12.8, stroke dots, corner gap 3 m each face, rubble seal on sealed ports; BuildSays: footing = walls only, sill = walls/belts/splitters, sealed port refuses; WallIsFree = foundation_wall_cost_mult 0.5; TooClose for the ore rule), Layout.cs (L2 preset 14.5/16.5/32, Gasket.TooClose in PlaceOne, PatchBlob + MakePatchLooks = 28-point blob per patch + loose stones; tray graybox heights fixed: Prim.Box pivots at the bottom), Deposit.cs (flush base when blob), Builder.cs (Gasket rules + half-price walls), Bootstrap.cs (Gasket.Make before the veins, MakePatchLooks after), knobs.csv (field_shape, field_fill_alpha, ore_gasket_clear_m 5, ore_ring0_min/max 14.5/16.5, ore_ring1_min 32, patch_look 1, patch_pad_m 1, patch_noise 0.15, patch_scatter_n 4, gasket_on, gasket_half_m 48.5, gasket_port_half_m 12, gasket_corner_m 3, gasket_h_m 0.6, foundation_wall_cost_mult 0.5).
- Tests: 28 pass. Check (seed 2): 18 patches, 0 within 5 m of the Gasket (min 5.5). Bot 20 min: 4 failed placements, 0 teleports, no Gasket refusals, raid 12.0 held, 9 ships. Shots: reports/board/img/Coder - build line A south quarter.png, Coder - Gasket port south.png.
- Not built: patch_look 2 cluster (draws as squares); Art's final blob look; raiders don't treat the footing as a wall yet (R3 does the ports).
- NEXT: R3 + frozen ore (`reports/Systems - R3 smoke fronts numbers.md`, "Final R3 knob values"; Blow-by look A rolling bank).

## DONE 2026-12-02 ~02:30: Z2 trays BUILT + TESTED (uncommitted; the Lead commits)
- Files: Layout.cs (Mouth.opens + live `open`, Tray list, Upgrades/BeginWorld/Upgrade, TrayLayout/TraysOn/TrayOverride, LoadTrays: one mouth per column, split = inner fuel + outer ore + an extra ore tile past the outer column; ZoneSays: stair apron 2x3 at |offset| 7..8 = "Keep the stair foot clear", low bay |offset|<=5 x 4 out = belts/inserters/splitters/walls only; F10 toggles trays; LayoutMarks.MakeTrays graybox basins/plates/2 stairs/Pulpit+lever/aprons), Builder.cs (ZoneSays first), Bootstrap.cs (Layout.BeginWorld), Tutorial.cs (text "a|b" = mouths|trays), BotPlayer.cs (feed rows 1 tile further out; bar output = inserter + 3 belts + chest past the bay), new Resources/Data/trays.csv, tutorial.csv step 2, knobs.csv (tray_layout 2, tray_side_out 0, split_fuel_cap 6, split_ore_cap 12, stair_count 2, stair_apron_along 2, stair_apron_out 3, pulpit_h 3.9, lever_use_r 1.5, centre_bay_low 1, centre_bay_half 5, centre_bay_depth 4).
- Tests: compile clean, 28 pass; tutorial walk passes (step 2 = "Fill the fuel and ore basins"); bot 14 min: no zone refusals, first raid 12.0 held 0 downs, 7 ships, iron line 8 failed placements (was 9 before trays).
- Not built: per-half caps (halves share chamber 12 / hopper 24), tray_sort, out_faces_start/max, the side_out upgrade in the tech tree (knob tray_side_out 1 opens it for tests), the Pulpit lever function (held). Stairs are visual (no walk-time check possible yet).
- NEXT: build line A + Gasket v04 + ore knobs (`reports/Level Designer - Phase 1 build line symmetric.md`; no Gasket code exists yet).

## DONE 2026-12-02 ~02:20: tutorial + retune TESTED (after the PC restart)
- Compile clean, tests 28 pass (1 skipped as before). tut_t1.cs: steps 1-12 all advance in order, unlocks fire (belt +24, drill, inserter, lab, wall), the hint queue works; live values mine 0.8 / eat 2.5 / grace 20 / tier 0 'load 8 more to ignite'. Fixed: a step 2 finished by an ignite now also counts for step 3 (Tutorial.CheckNow carries the also-event); the objective box grows to fit (it clipped '(0/30)').
- Bot 20 min (tutorial off, L2, retune b): first raid 12.2 min via first_raid_by_min (Noise alone didn't get there), held 11/13 killed, 0 downs; 12 burns, 1 flame-out; research 0/26 in 20 min (bot); iron line 9 failed placements as before.
- Not checked: 'bot reaches step 12 by 8:00 with tutorial_on 1' (the bot forces the tutorial off); the mine_rhythm 1.3x tapper check (needs a scripted tapper).

## Earlier NOW (2026-12-02, after 5th compaction): tutorial frame + first-10 retune
- **Unity PID 4636 hung** (0% CPU, every `unity command` times out) since ~00:52 on the first tutorial play eval (`<scratchpad>/tut_t1.cs`). Lead: DON'T kill it until the Lead replies (the director may have unsaved work in it). Background job btd8oe3m5 is still waiting on it.
- **Tutorial frame built, compiles (last good recompile), never run.** New: Scripts/Tutorial.cs (static Tutorial + TutorialHud), Resources/Data/tutorial.csv (steps 1-12: step,text,counter,goal,also), hints.csv (id,trigger,text,skip_if). Hooks: Progress.cs Telemetry.Log -> Tutorial.Tele; Engineer.cs pickup / bars_taken / hand_in / mined events, hand mining gated by Tutorial.CanMine (opens on the first ship); EngineCore.Take -> belt_in / ins_in; Bootstrap -> Tutorial.Begin(world); BotPlayer.Start -> Tutorial.Off() (the bot plays tutorial_on 0); HudWindows.Quickbar draws locked slots empty + unlock glow.
  - Begin: locks Belt, Inserter, Drill, Wall, Lab (chest stays open: Systems), zero belts, a 30-item pile (start_coal_pile 20 + start_ore_pile 10) at (2.5, 0, -Half-2.5). Unlocks: ship 1 -> mine; mine 20 -> drill; carry 30 -> belt (+start_belts); belt 20 -> inserter; combo 1 -> lab; kill 10 -> wall.
  - Combo (Systems): a ship/flame-out whose burn held >= combo_min_types (2) kinds of RAW ore; EngineCore now logs "ores" on the ship line. Step 11 = "Feed two kinds of ore together", hint mix = "Mix two ores for a combo".
  - Step 13 shows when a Siphon is within 6 m of a drill; hints fire once each (skip_if step>N / unlocked:Kind / count:ev>=N), queued, hint_show_s 6.
  - Fallback texts that are mine: step 2 "Feed the engine past the line", step 3 "Wake the engine: hold F" (Systems OK), step 10. Not built: chuff, twin, tray_type, inserter_edge, bars glint, steps 14-15 checks, Part 2 hint triggers beyond the list in Tutorial.Tick.
- **First-10 retune = director option (b), Locked 2026-12-02: Systems' values everywhere as a trial, all knobs** (code defaults = the new values): mine_time_s 0.8 (GameState Tune.MineTime), burn_eat_s 2.5 (Tune.BurnEat), cool_grace_s 20 in tier 0 / cool_grace_t1_s 10 (Tune.CoolGrace; Pacing.Tier0 = tier 1 Automation not reached), first_burn_floor_s 60 / second_burn_floor_s 40 (EngineCore.BurnNo; the last chamber item isn't eaten before the floor), ignite_min_load 8 + ignite_needs_ore 1 (tier 0 only: EngineCore.LoadNeed, CanIgnite; the F hint says "load N more" / "add ore"), first_raid_by_min 12 (Director: first raid only, even with Noise low). mine_rhythm 1 BUILT per Systems (Engineer.RhythmStrike): hold E = plain strike each time the pick is ready; a fresh tap within mine_sweet_s 0.25 of ready rolls a twin (mine_twin_odds 1/6, 2 ore) or a surge (mine_surge_odds 1/30, mine_surge_n 5 + SurgeColumn glint, no text); a late tap is plain; an early tap is off-beat (ready +mine_offbeat_s 0.2, the next strike can't roll; telemetry mine_strike kind=offbeat; 3 in step 6 -> hint 'twin'). Pass check to run: a steady tapper is about 1.3x holding, a masher is below 1x. mine_rhythm 0 = the old hold-to-mine with Surges.StrikeHand.
- **Queue after the tutorial (Lead, court card locked 2026-12-02):** ld-court-r3 = port B: one wide 24 m port per face, frozen ore, R3 smoke fronts (R3 + frozen ore unblocked; R3 knob values are final: `reports/Systems - R3 smoke fronts numbers.md`, section "Final R3 knob values" (fronts, holes, off-line group, port B 24 m / corner 6 m, gap_cap_per_8m 6, foundation walls x0.5, tell beats; 3 bot passes with loss targets in that doc)). Blow-by look A = rolling bank (dense dark wall). HELD: Gasket + court geometry, mouths (stay 0); the tray layout and phase 1 build area are being redrawn symmetric by LD + Systems.
- **Queue (Systems 2026-12-02): Z2 trays (twin basins)** after the tutorial is TESTED (until then the tutorial keeps today's mouths). Sheet: last section of `reports/engine-brief/Systems - Engine trays.md` ("LOCKED: Z2 ... Coder build sheet"): split basins +-10..11 (fuel inner), side plates +-3..4 on side_out, centre plate -1..+1 under the Pulpit, 2 stairs +-7..8 with 2x3 aprons, low bay -5..+5 4 tiles out; trays.csv rows + knobs in the sheet; new role `split`; step 2 text becomes "Fill the fuel and ore basins". Check its row in Studio - Locked.md before building (rule 14).
- **Queue order (Lead 2026-12-02):** Unity -> tutorial test -> bot first-raid minute -> Z2 trays -> build line A + Gasket v04 + ore knobs (`reports/Level Designer - Phase 1 build line symmetric.md`: ore_gasket_clear_m 5, new ring bands, blob patch look knobs, build order; Gasket hold lifted) -> R3 + frozen ore -> HUD v1 LAST (`reports/UI Designer - HUD v1 build spec (for the Coder).md`: layout A, hotbar 8 px from the bottom at 1080p, #41 'wave 1/3' banner fix in HudFight/Fight/Engineer, start with the F12 Hud.Debug flag; fight-word text changes wait for the Lead's OK, the GM is confirming).
- **Hang cause FOUND + fixed (2026-12-02 ~01:50):** endless recursion Tutorial.Check -> Telemetry.Log(tutorial_done) -> Tutorial.Tele -> Ev -> Check (stack overflow, the editor locks at 0% CPU). Fix: Tele ignores tutorial_*/hint* lines + a re-entry guard on Check. Unity PID 2764 hung from it; waiting for the director to close it.
- **Next when Unity is back:** recompile; tests (some may ignite with < 8 items: fix tests or the bot, not the rule); run tut_t1.cs (event-driven walk through steps 1-12 + screenshots); tutorial_on 0 check; bot run -> first-raid minute to the Lead (target 8-12, step 12 by 8:00 with the tutorial); then status.json coder line + report to the Lead.

## Earlier NOW (2026-12-02, after 4th compaction)
- Test bed + raid addendum committed by the Lead (4525f1e).
- Sound round 2 done, uncommitted: knobs snd_new_catch_db 3.4, snd_new_strike_db 5.2, snd_master_db 3, snd_b_factory_old_db 2.3 (set B has no chip/place/craft clips, so the set-A chip dominated factory B), snd_b_factory_db 8.5, snd_b_combat_db 5.7 (gun B was ~0.35, not clamped, so raised the knob instead of re-baking). SoundSet CatchGain/StrikeGain/MasterGain/GainOld; EngineVoice catch lerp; Sfx boom x StrikeGain. FIX: MasterLimiter was lost after a world restart (Ensure found the dying listener); Bootstrap now adds it to the new camera. LoudLog 00-27-58 (A) / 00-28-50 (B) sent to Sound.
- K1 done, uncommitted: new Scripts/TankBurst.cs (AddTank on Siphon/Knocker bodies, not Glowplugs; Make = flame pillar + point light + ore-coloured hot nuggets that arc, land, cool; Gusher taller + fountain; camera kick). Gleaner.cs: AddTank in Make, TankBurst.Make at the death drop, hoard Flash -> "GUSHER!   a Siphon's full tank". Visual only: armoured, no weak spot, no chain blast. Shots: reports/board/img/Coder - K1 tanks / tank burst / gusher.png. Tests 28 pass.
- L2 Three Rings built, uncommitted (Locked ld-map-rings): ore_layout 4 = L2 and is now the default; F11 cycles 0-4. Layout.PlaceRings: rings from a FIXED square (ring_ref_half_m 23.5) so ore stays put at 2x; reserve_m 14.5; ring 0 = 4 pairs over 60 deg inside the field (iron, coal, iron, copper), ring 1 = 6 lines over 160 deg, ring 2 = 8 blocks all round, sealed pockets coded but OFF (sealed_pockets_per_side 0, Lead: court card on frozen ring-0 slots pending; 2 = LD proposal); gaps 8/10/12 (best-of-60 tries). New knobs ring_ref_half_m, reserve_m, ore_ring0/1_spread_deg, ore_ring0/1/2_n, patch_shape_r0/1/2 (1 pair 2 line 3 block 4 L), patch_gap_r0/1/2, sealed_pockets_per_side. start_belts 24. Check (with pockets on): 24 patches, 76 veins, min 16 m from ref, min gap 10. Shots: reports/board/img/Coder - L2 three rings top / south.png.
- NOT built (not locked or held): raid_arc_deg / nest_site / spawn at the map edge (raids are R3 Smoke fronts, LD reworking); frost crust on sealed pockets (Systems note, not in the locked row); mouths (mouth_layout 0, becoming trays).
- Sound round 3 trims done (knobs): B strike -4 dB = new knob snd_b_strike_db -4 (SoundSet.StrikeB, the boom clip is shared by both sets); A factory -3 dB = snd_new_factory_db -6.3, and snd_b_factory_old_db 5.3 (+3) so the set-A cues B still plays stay where they were. Nothing else changed. The mix locks after the UI sounds are in the script.
- NEXT: tutorial when Systems sends the build order (sys-tutorial approved, 15 lessons). Mouths/lever held.

## Older NOW (after 3rd compaction, 2026-12-01 night)

- #36 hunter + dash: pushed 82eb4f1.

- **Order: engine layout test bed (step 2b) -> K1 (visual only) -> finish the raid addendum.**

- **Raid addendum: built, uncommitted, in the tree.** Files: Ruin.cs (new), Fight, Gleaner, Grid, Builder, Hud, HudFight, Engineer, knobs.csv. First-raid test: 10 Siphons + 3 hunters, 272 s, ruins made, no wave text, quiet end line. Still to do: editor tests + report.

- **Layout test bed: built (uncommitted).**

  - New: Scripts/Layout.cs (Layout + LayoutMarks), Resources/Data/mouths.csv.

  - EngineCore.R is now static (15 x engine_scale, 23 at 1.5); Half is a property. MakeOutline = stepped grey pyramid.

  - Mouth checks in CanTake / OutputOpen / InReach / HandAccepts; Engineer takeOut at the out mouth; Engineer.PodPos follows Half.

  - Bootstrap: Knobs.Reload first; map_half_m; Layout.PlaceVeins; start_belts.

  - Power.BaseReach = field_base_m - Half (from the centre); Fight.EdgeFar = past ring 2.

  - BotPlayer: L-shaped lines to mouths (LinePath), rows relative to B; FeedSpots.

  - Keys: F10 cycles the mouths (M1/M2/M3/off), F11 the ore layout (O1/O2/O3/today). Both restart the world.

  - Screenshots: reports/board/img/Coder - layout M1 O2 iso.png and overview.png.



- Round 8: mouths HELD (mouth_layout 0, F10 removed; code stays data-driven). Glowplug used in the raid note.
- Bot 30 min: M1+O2 first belt 2.1 min, first raid 16.5 (lost, 4 destroyed); no mouths+O2 first belt 2.0, first raid 16.4 (held). Raid comes later than the 8-12 band.
- Sound offsets applied (snd_new_engine_run_db -10.3, A combat -3.7 / factory -5.6, B +2.9 / +3.9); LoudLog loudness_2026-12-02_00-17-01 (A), 00-18-31 (B) sent to Sound.
- Editor tests 28 pass, 1 skipped (BotRoute test now scales with Half). NEXT: K1, then tutorial when Systems sends the order.

## Older NOW (after 2nd compaction, 2026-12-01 late)
- Done + committed by Lead: wall v3 (6142529), wall gather (1b2874a), sound A/B + Sfx fix, rename batch 1.
- Done, reported, NOT yet committed: sound jobs (EngineSet clips, LoudLog.cs), engine brief `reports/engine-brief/Coder - engine objectives.md`.
- **DONE (uncommitted, reported): #36 hunter core** from `reports/Systems - First raid fight.md`: third Gleaner type (hunter flag), circle at 6-8 m, one-pouncer token in Fight, pounce tell 0.5 s / 4 m leap / 12 dmg / 1.5 s stuck, bite 6 dps, hp 8, speed 6; dash on Space in Fight mode (dash_m 3, dash_cd_s 1). Wave framing (addendum A) and base damage (addendum B) wait for the Lead.
- **IN PROGRESS: raid addendum** (Lead order after #36): random groups (raid_block in Fight.StartRaid/WaveTick), no raid/wave text, quiet end line, Ruin.cs (destroyed at 0 hp, spill, ruin + click rebuild at full price), building_hp 25 / chest_hp 15, Siphons bite empty drills, Knockers go straight to the engine, spiral rest. Engine at 0% stays as today. Hole is now a tile (Fight.Hole is Vector3?).
- Then K1 kill reward (visual only), spec in reports/Mechanist files.
Do NOT build: first-10 retune, 1.5x engine scale, Casting Wheel. Queued: #8 (waits engine design), #28 fps test.

## Older notes below
## R1b, in progress (the Lead is waiting on this report)
- **Seed 1 is done:** `GrandEngine/PlaytestLogs/bot_2026-12-01_15-00-57.txt`.
- **Seed 2** runs in Unity Play mode, started at about 15:01 by `BotPlayer.Run(8f, 140f)`. Its log is the newest `PlaytestLogs/bot_*.txt` after `15-00-57`. Check it with:
  `unity command script eval "return GrandEngine.BotPlayer.I.Status + \" t=\" + GrandEngine.Fight.T + \" fin=\" + GrandEngine.BotPlayer.I.Finished;"` (t is in seconds; it ends at 8400).
- When it ends:
  1. Stop Play mode: `unity command editor.playmode stop`.
  2. Run the analyzer on each log: `python <scratchpad>/r1b.py <log>`. It prints Peak band %, Peak over 80, Strain > 5 %, the longest Strain-0 stretch, and haul/points at 40, 80 and 120 min. The scratchpad may be gone; the script just parses the `[mm.m] STRAIN s mood M noise n alive a haul h points p` lines.
  3. Also grep the logs for: `FINISH|PACE|FIGHT:|DIRECTOR:|RESEARCHED|NEST|POWER STROKE|RAID:|RAID HELD|RAID LOST|BREACH`.
  4. Compare with the pass bands in `reports/Systems - Build A retune 2.md` (R1b section).
  5. Write `reports/Coder - R1b.md`, then report to the Lead.

**Seed 1 results (vs the bands):**
- Automation at 0:24 (band 0:30–0:45, early). First nest dug in at 34 min (band 45–60) and was killed at 50.6. 4 nests, 3 killed, about 45–57 s each with 1 stroke + gun.
- Raid points: 27 at 40 min, 31 at 80, 32 at 120 (bands about 30 / 45–55 / 70–90). Raids held/lost 2/8, 7 downs in 10 raids.
- Tier 1 not complete (3 left). No breach.
- Strain: Peak in band 31%, Peak over 80 31%, Strain > 5 for 13% of the run, longest Strain-0 stretch 30.8 min (from 74 min).
- **Main finding, a bot limit, not a game bug:** from 72 to 106 min the bot never burned. The hopper was empty because all its iron went into hand-crafted research parts. Its build plan stops after "two labs": no assemblers, no more iron drills. So Haul stalled at about 960–1140 and the raids stopped growing.
- **Proposed next (needs the Lead's OK, it's a big change):** extend the bot's build plan for tier 1 (assembler gear and circuit lines, more iron drills), then re-run R1b.

## Uncommitted (my work)
- **New:** `GrandEngine/Assets/_Game/Scripts/Director.cs`, `Knobs.cs`, `Nest.cs` (plus their .meta files), `reports/Coder - Build A items 2, 4, 7.md`, this file.
- **Changed:** Fight, Gleaner, StrikeCall, BotPlayer, EngineCore, Surges, Hud, HudFight, Pacing, Progress (.cs); `Resources/Data/knobs.csv` (about 66 rows, retune 1 + 2); `techs.csv` (retune 1 costs); `Editor/Tests/RuleTests.cs`; the coder line of status.json.

## What's built (Build A complete: items 1–8, retune 1 + 2)
- **Tension director:** `Director.cs`. Noise comes from ships, plus a floor. Points = 6 + 2.6 × Haul^0.33. Strain and moods. 2 waves 12 s apart. Strays: at most 1 visit between raids, none before the first raid, and they never bite.
- **Nest:** `Nest.cs`. Digs in 10 min after Automation, at least 60 m from the Driver; spotted within 20 m. The herald Knocker guards the first one. Health 45, guns ×0.2, spits Siphons while hit, regenerates. The warm crater (`WarmCrater`) stays after a kill.
- **Power Stroke:** `StrikeCall.cs`. Unlocks when the first nest is spotted, with 1 free stroke. Ships charge it (1 per 10 average ships), it holds 2, 15 s floor. In Fight mode: Q to rev, E to shift.
- **Knobs:** every loop number is in `Resources/Data/knobs.csv`, read by `Knobs.Get(key, default)` and re-read in `Pacing.Begin`.
- **Gotcha:** a MonoBehaviour must not have a static `Reset()`; Unity calls it on AddComponent. That's why it's `Nest.ResetAll`.

## Tests and tools
- `unity command test run --mode editor --filter GrandEngine.Tests --filter-type testName`: 28 pass, 1 skipped (casino words, until the rename).
- Recompile: `unity command script recompile`, then poll `script recompile_status`.
- **Bot run:**
  - Start Play mode, then `script eval "await Wait.Until(() => GrandEngine.Engineer.I != null); GrandEngine.BotPlayer.Run(8f, MIN); return \"started\";" --timeout 120`.
  - Real time: 40 game min ≈ 17 real min; 140 game min ≈ 30–60 real min.
  - Watch for the log with a background loop of at most 10 min, and relaunch it when it times out.
- **Edits:** python scripts in the scratchpad with exact-count replacements; .cs files are LF, knobs.csv is CRLF.

## Next tasks (in order, each after the Lead says go)
1. Finish the R1b report (above).
2. #9 placeholder sounds. Rule: the engine is loud only at ignition, quiet otherwise but never silent.
3. #13 and #16 grey-box swaps (see the Lead's working plan, `reports/Lead - Team working plan.md`).
4. The rename pass: casino words and the GM's names (Gleaner→Siphon, Brute→Knocker, Attention→Noise, and so on), after the GM's names card. Then un-ignore the casino-words test.
5. The relic engine, once the director picks it.
6. **Board FYI:**
   - Raid pressure will become "surges and rests, each a little stronger" (a Systems knob is coming).
   - The second call-down comes in late tier 2.
   - The wall is being redesigned for third person; Systems may ask for camera facts, such as whether walls can fade or cut away.

## Done 2026-12-01 late: Playtest 1 fixes 5, 6, 8, 11 (director: "fix them now")
- 5: Space no longer revs (only closes the report), `Engineer.EngineKeys`. Bot now revs with Q (Gas) and shifts with E (ShiftUp).
- 6: F worked in third person, but the burn then ran in Fight mode where Q/E are stroke keys. Igniting now calls `Fight.ToEngine()`; the engine hint shows "Hold F: ignite" even while carrying ore.
- 8: `RelicBuild.FitToFootprint` scales each arm so the deck edge = `EngineCore.Half` (14.5 -> 15.5 m, about 7%); lever boxes not scaled.
- 11: louder, longer `Sfx.Shot`/`Sfx.Pick`, new `Sfx.Chip` on each pick swing. Sound's real clips can replace them.
- 12 shake: close-view shake scales `IsoCamera.ShakeRelic` 0.6 / `ShakeFight` 0.5 (were 0.12 / 0.15) and a light 0.03 rumble for the whole burn (`EngineCore`). 1.5 cm spread at low heat, more when hot.
- 8 was done before the Lead said "wait for item 13"; it self-fits to `EngineCore.Half`, so a size change re-fits it. The Lead may ask to revert.
- Diagnosis of 7, 10, 12: `reports/Coder - Playtest 1 diagnosis.md` (not built; waits for the director).

## Done 2026-12-01 night: Playtest 1 items 7, 9, 10 (director yes; 12 glow on hold)
- **Next (Lead, rule: build only from locked rows in Studio - Locked.md, see Team - how we work rules 14-16):** #34 wall v3 (`reports/Systems - Wall v3.md`) + #25 in-game sound A/B switch (`reports/Sound - Test switch list.md`). NOT yet: first-10 retune, 1.5x engine scale, Casting Wheel.
- 9/10 `EngineVoice.cs`: hot idle floor xIdle = 0.18 + 0.2 x clamp01(Tell), smoothed 1.5 s; sub rumble layer (catch burst 0.45 decaying over 4 s to 0.08, follows thr); rattle from Tell 0.7 (max 0.18); going cold = 0.3 s sag + `Sfx.Cough` placeholder. Loads `Resources/Sfx/eng_ignite_rumble` and `eng_cold_cough` when Sound delivers them (then the synth burst / cough placeholder step aside).
- 12 glow: ON HOLD (engine design not locked). A relic-parts version was built and removed again. Proposed instead: a global heat value any model reads (see report to the Lead).
- 7 needle: `RevCurve.cs` = lab naturalPts/interp/torque/TQK with Draft 1 values (Punch 0.5, Top end 0.5, Rev speed 0.5, Gear slow 0.15, 8 gears in `DraftOne`). A rev starts at 0.12. Time to the green zone: ~2.1 s in gear 1, ~4.2 s in gear 8 (was ~1 s). Bot ships earlier so a rev isn't cut off by an empty chamber.

## Paused 2026-12-01 late: retune 5 batch (`reports/Systems - Build A retune 5.md`, `reports/Systems - Bot test plans R11-R13.md`)
- Applied: knobs strain_per_raider 3, wave_gap_s 14, raid_size_scale 2.2, bot_hold_side 1 (also the code default); new knob `bot_no_ship` (BotPlayer.Burn: no revs, no coal, no ship, burns flame out). Tests 28 pass.
- **Paused at 22:28 for the Playtest 1 fixes.** Done: R1b s1 `bot_2026-12-01_20-30-40`, R1b s2 `21-17-42`, R11 s1 `21-44-59`, R11 s2 `22-10-03`, R12 s1 partial 45.6 of 60 min `22-28-14`. Left: R12 s1 (re-run), R12 s2, R13 s1, s2. Not analyzed yet.
- Batch script `<scratchpad>/batch5.sh` (background job bqrzlhj6f, stopped): R1b seed 1, 2 (140 min), then R11 (think 6/8), R12 (1/2), R13 (no ship), each on seeds 1 and 2 for 60 min. It sets world_seed in knobs.csv per run and puts it back to 2 at the end. Each run prints its log path.
- After the batch (code edits recompile and would break the run): #25, wire Sound's engine reward set (`ArtSource/Sound/RewardSet-engine/`, README has the replacement table) behind a switch such as `ShiftSounds.EngineSet` that loads `Sfx` or a new `Sfx_engine` folder. Keep the old bells and the same volumes; the old set stays the default.
- **Queue after the batch report (Lead, in this order):**
  1. Wall v3 (`reports/Systems - Wall v3.md`): one wall, 4 m, `wall_hp` 60 knob; all raiders chew through and crowd the first hole; break-in alarm + marker on the first hole; dither fade and sphere-cast skip required at 4 m; keep cost and mend-by-walking.
  2. #25: in-game A/B sound switch (director tests new sounds against their own recorded ones); Sound sends a list of events. Supersedes the plain EngineSet switch above.
  3. Rename pass batch 1: Siphon, Knocker, Noise, Power Stroke, Pry bar; edge zone = "Cold Smoke". Final list: `reports/Mechanist - Rename list batch 1.md` (on-screen text only, with file:line; class, field and telemetry names may stay).
  - The director playtests on PC1 from the pushed branch: report commit-ready changes to the Lead promptly.
- Then analyze with r1c.py against the retune 5 bands, write `reports/Coder - retune 5 batch.md`, report to the Lead in under 10 lines.

## Done 2026-12-01 night: retune 4 + R1c (report `reports/Coder - R1c.md`; bot freeze fixed after: a ship press lost while downed, now re-pressed in BotPlayer.Burn. Next: wait for Systems retune 5, then R11-R13) (`reports/Systems - Build A retune 4.md`)
- Applied: retune 4 knobs; a 3rd small iron vein at (-8, wall-9) in `Bootstrap.cs`; `shots, hits, fire_s` on RAID HELD/LOST lines (`Fight.cs`); bot knob `bot_hold_side` (`BotPlayer.HoldSide`, spot `bot_hold_dist` 8 m out from the wall); new knob `world_seed` (2 for R1c; 0 = random world).
- R1c: 80 min each, hold 0, then hold 1, run back to back by one background job (started about 18:50). Logs = the two newest `bot_*.txt`. Check that the hold-1 log's DIRECTOR line has hold trips > 0.
- Temporary pass bands: at least 1 raid in 3 held, at most 1 down per 2 raids. Raid points 26–32 at 0:40. Also check copper carried stays under ~60, and that iron isn't the only thing short.
- Then report to the Lead in under 10 lines and write `reports/Coder - R1c.md`.
- **Queued after R1c (Lead, Work list):** #8 engine = option 2 Flywheel Throne, plan the four code changes (build waits for GM's #26); #28 night-swarm light test (emissive only vs real point lights, fps at 30/60/100 enemies); #25 wire Sound's new reward-sound set as a switch next to the old bells.

## Done 2026-12-01 evening: R1b re-run
- Report: `reports/Coder - R1b re-run.md`. Logs `bot_2026-12-01_17-06-40.txt`, `bot_2026-12-01_17-52-51.txt`.
- Bot: assembler lines, big iron drills, the engine fed first after Automation, impossible steps skipped. Retune 3 in knobs.csv (raid size kept at 6/2.6) + the surge ramp in Director.cs.
- Analyzer: `r1c.py` (adds the retune 3 bands); it reads `r1b.py` from the same folder. Both are in the session scratchpad and may be gone.
- Open: the circuit belt jams (copper blocks iron); raids held 0/23; waiting on Systems.

## Previous task (Lead approved, 2026-12-01)
R1b was not valid: the bot's economy stalls mid tier 1 (see `reports/Coder - R1b.md`). Do this:
1. Extend the bot's tier-1 build: gear and circuit assembler lines, more iron drills, and keep the engine loaded before hand-crafting.
2. Pick up `reports/Systems - Build A retune 3.md` if Systems has handed it to you.
3. Re-run R1b with 2 seeds and the same analysis, then report to the Lead in under 10 lines.
