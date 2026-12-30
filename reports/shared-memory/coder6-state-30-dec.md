---
name: coder6-state-30-dec
description: Coder 6's work in flight on 30 Dec (torch, charcoal, soot at fires) and what each branch still waits for
metadata:
  type: project
---

Coder 6 state, 30 Dec 2026 (nothing here was run in Unity at home: the editor stays closed until the Lead says so).

- `survival/torch-1` 94f466191: laptop run 4 PASSED, with the office. 7e015b2b5: run 5 FAILED (thrown stick left the pile). Mend 037ef3567 pushed (TorchRest = rest on two logs; gate throws 5 times on a fixed clock, own limit 7200 s): NOT run yet, waits for the laptop; no fire files touched, so the office takes it on top of 94f466191 + 7e015b2b5.
- `survival/charcoal-1` 7d5d14d1e: behind `fire.charcoal`, off. Waits for the office's one line in Fire/WoodFire.cs and a Unity proof.
- `survival/soot-fire-1` c6abbbcb9: not to be merged before Coder 4's soot gate passes; then take in their newer soot-1 and make a Unity soot proof.
- Parked until the Lead's word: forest boulder, STAND-1, UI-MEND-1, LEG-RIVER-2.

**Why:** the chat was compacted, details drop out.
**How to apply:** check the branch heads on origin first. See [[torch-burns-down]] and [[charcoal-from-dead-fires]].

**30 Dec, later:** Lead sent the Unity runs to the LAPTOP (Coder 2), not home: torch-1 7e015b2b5, HudGate.FireSoot on soot-fire-1 c6abbbcb9, and my new charcoal look run `HudGate.Charcoal` on `survival/charcoal-look-1` 8ff0132be (trunk 67f20c377 + gate + reports/charcoal/CHARCOAL-LOOK-1.md with the plan for soot and charcoal). Waiting for results; no Unity at home. The SootGate clash and WindShelter far fire are with the Lead / Coder 4.

**Later still:** soot-fire-1 = e67e76e16: trunk 67f20c377 + soot-gate-1 75dbba8f9 merged, plus the mark of a torch burnt down to the hand. The laptop runs HudGate.FireSoot and SootGate (on and off) on it. Next after the charcoal pictures: lumps drawn with the hand stone's shape.
**30 Dec, evening:** torch-1 tip 177ef9788 (row `fire.torch_two_logs`, on; laptop runs a = as is, b = two_logs 0 + fire.log_turn 1; I advised c = two_logs 0 alone). `survival/old-gates-1` from trunk 67f20c377: three old Loop/Editor gates mended (KeepAlive in LoopKeepAlive.cs), compiled only, not run. H worktree stands on old-gates-1.
- `survival/wall-hand-stick-1` c190eebb9 (GridBuild counts the hand stick; taken by the Lead for the office gate). old-gates-1 now also has Coder 5's rifle patch for SleeperWorldGate (tip: see git). All compiled only, not run. IDLE until the laptop reports (Lead). H worktree stands on old-gates-1.
- old-gates-1: SleeperWorldGate walks now start on open ground clear of fires (after bd15dfd28; tip in git), compiled only.
- soot-fire-1: FireSootTests [SetUp] clears marks (on e67e76e16). My runner $S/trun now keeps one object per class and runs SetUp/TearDown like Unity.
- soot-fire-1 tip = "soot follows the melt edge" (rows soot_edge_m/ragged/downwind, stick 1.5 / 0.5 m), compiled + FireSootTests outside Unity; laptop reruns HudGate.FireSoot after the torch runs. Coder 4 does the shader half (charred bare ground).
- soot-fire-1 tip NOW 103625207 (merged soot-ground-1 2473eeb1b + trunk d702ba628); run list (FireSootTests, SootGate on/off, HudGate.FireSoot) sent to Coder 2, runs after charcoal + torch. Idle until the laptop reports.
- charcoal-look-1 tip a1c85015a: lump look (CharcoalLook.cs, 4 rows), gate mended (CursorGate.Driven was missing). Sent to Coder 2 for the END of its queue.
- old-gates-1 tip 8050e389f: SleeperWorld + TrailWorld gates wait for the start's black to lift. OWED when I next touch the fire files (charcoal-look-1): cylinder still drawn for charcoal with instancing off; lump texture + material never destroyed with the rig. Office said YES to a1c85015a.
- torch-1 tip 276e2a3ca: fire.torch_two_logs now OFF by default (Lead 30 Dec, laptop 3/5 vs 4/5), torch gate mended (level spots, crosshair, list). Not run in Unity; goes to the office's torch gate.
- 30 Dec: survival/charcoal-look-1 polish pass pushed 2cd2fbf78 (greys, contact dark, glow cracks, low flame, sign, pack picture, cylinder fallback + material mends); laptop look run asked of Coder 2; heat answer: lump_cm 6 burns 2.64x faster, proposed row fire.charcoal_burn_cm 11, NOT built, waits for the Lead
- 30 Dec: charcoal-look-1 looks pushed 7c7fcdddc, NO laptop run sent yet: waits for the Lead's word on the one FireCm line in Fire/WoodFire.cs (FuelHeat.ThickOf); power patch = scratchpad power/code.patch + n_full.csv (heat_x 2.3, burn_cm 12)
- 30 Dec: Lead said yes to the FireCm line: bbfd6910d (line alone) + 31b1e4095 (power rows) pushed on charcoal-look-1; ONE laptop run asked of Coder 2 (C:\ge-runs\charcoal3); then to the office
- 30 Dec: laptop passed 31b1e4095; fault: heap of lumps goes out (thickness 12 raised KeepNeed .59->1.08 kW). Mend READY, uncommitted in coder6-hud-sleeper + scratchpad power/heap.patch: LifeCm in WoodFire.cs + WoodFireAway.cs (office files, asked the Lead's leave), tests, gate check. On yes: page, commit, push, fire-only laptop run (no GE_CHARCOAL_OUT)
- 30 Dec: Lead said yes; heap mend pushed on charcoal-look-1: bcfd425ec (LifeCm lines) + 6883956ac (tests, gate check); fire-only laptop run asked (charcoal4). 1 kg lumps alone flame 85 REAL min at 1.8 kW (wood_lasts_x 3): Lead may rule shorter via fire.charcoal_burn_cm/heat_x
- 30 Dec: away fire reads charcoal heat: 588fcb444 on charcoal-look-1 (Lead's yes; office reads it before a gate). AwayCharcoalTests run at home only with WoodFireRig.cs:161 PropertyToID stubbed (restore after)
- 30 Dec BATTERY-BAR-1: survival/battery-bar-1 14b5b5b36 pushed (hud.battery_bar OFF; Hud/HudBatteries.cs, WornDevices.cs, gate HudGate.Battery). Picture run asked of Coder 2 (C:\ge-runs\battery1), no result yet; Coder 2's charcoal fire-only run on 6883956ac also still owed to the Lead in three lines. Lead has old-gates 8050e389f.
- 30 Dec: SOOT-RING-1 pushed, survival/soot-ring-1 e6284e1ab from trunk-next 0db59028d: soot_per_min 0.15, soot_edge_m 2; look not seen. Battery bar 14b5b5b36 gate passed on the laptop (17/17), stills on the laptop only, weak points: worn place looks stray, bars thin; waits for the Lead.
- 30 Dec: battery bar mended, survival/battery-bar-1 d3eb31bdb: bar 7 px + line, empty = red outline, worn place in pack frame + WORN; laptop run asked of Coder 2. Worn place is a stand-in, do not grow it (equipment panel being discussed).
- 30 Dec: battery bar final mend 95939b0f3 (all bars 42 px long for 1 to 9 things, empty line 2 px); tests 19/19, no laptop run by order; the Lead mails it to the office.
- 12-30 MODES-1 (work/weapon mode, one key): plan sent to the Lead, no code until the Lead says go; pick X, 1-5 in weapon mode, first test = my LoopModes.cs + WorldHud + 2 spots in Coder 3 CrashWatchPatrol/Mags.
- MODES-1 BUILT, pushed survival/modes-1 (426b78f0b code, then the gate HudGate.Modes): 76 assemblies 0 errors, Loop.Tests 40/40, NOT run in Unity. WAITS for Coder 3's half (GunTick + CrashWatchMags:185); when its sha comes: merge into survival/modes-1, compile, tests, then ask Coder 2 for the laptop run (GE_TORCH_OUT outside git). Laid stick stays lit only with fire.torch ON.
- Coder 3's half d0b304262 merged into survival/modes-1 = d6d821dc9, 40/40; laptop run asked of Coder 2.
- MODES-1 key change (Lead, the director's word): Tab = mode, I = pack, only with play.two_modes ON; pushed on survival/modes-1 after d6d821dc9. Laptop run of d6d821dc9: 43 tests found, 3 failed (my home runner skipped [TestCase]; mended in trun/r.cs), gate 2 FAIL (shot read too late; no climb found). WAITS for Coder 3: CraftSlice.cs:319 without Tab + CwProbeModes on LoopModes.SwitchKey; then merge, compile, one laptop run (tests, HudGate.Modes, -cwModes).
- MODES-1: Coder 3's efa93cec0 merged, 53/53 (cases included); laid torch: found stick 11.1 m/s, split 7.3, same as in the hand; gate has its own wall; laptop run 2 asked of Coder 2.
- MODES-1 88a868daa on laptop: 53/53 + HudGate.Modes green; -cwModes fails 1 line (gate builds no bench; asked Coder 3). Frost/-9: a dropped stick stays Held (hand cap 4.9 C, not 13.9) until its body rests, max AirMaxS 8 s (WoodFireHold.cs:365,373-387); confirming with Coder 2. Mend idea: lay the lit stick flat at once in LoopModes.EmptyHands; waits for the Lead's yes.
- MODES-1 now 5fcf6c61e (gate only changed since 88a868daa: picture waits for the landing; Coder 3's ea9caeae1 bench). Late heat PROVEN: 3 of 4 drops hit AirMaxS 8 s. No behaviour change without the Lead's word. Laptop run 3 asked.
- 5fcf6c61e laptop: -cwModes PASS both sides incl. craft list; my gate all game lines ok, 1 FAIL = Unity sign-in web error. Sent to Lead for the office. Laid torch forced at 7.9 s both times.
- MODES-1 mend on top of 5fcf6c61e (that sha is mailed to the office): LayLit in LoopModes.cs (LetFall+PutAway+Freeze+PlaceAt), 54/54; needs a laptop run of HudGate.Modes. Still falls the old way on a built floor, a step over 0.6 m, or a wall ahead.
- 06893f59c laptop: HudGate.Modes PASS, laid torch 4.9 -> 14.0 C within 1 s, slope 1 deg, 0 forced rests, no frost in stick_after. Told the Lead: ready for the office on top of 5fcf6c61e.
- 30 Dec: modes-1 7553924e8 (torch to his right + flame in sight, split stick = found stick's wind 11.1, small flame only while warmth rises; 54/54, laptop HudGate.Modes asked). soot-ring-1 c0ca9dfd3 = ring rows + Coder 4 d4d00310f + new gate HudGate.SootNight (asked of Coder 2); Lead chooses rows after.
- 7553924e8 laptop: HudGate.Modes PASS (flame in sight 0.61/0.40 m). Open: stick slopes 17 deg and its distance goes 1.0 -> 0.6 m in 60 s; asked Coder 2 for the log lines. Soot night running.
- modes-1 a40d82540 = gate only: measures the laid stick's drift (0.4 m in 60 s on a slope; suspect: each wake lays it on an edge since fire.log_turn is OFF, WoodBodies.Along). Asked Coder 2; if log_turn cures it, propose both switches together.
- soot-ring-1 c0ca9dfd3 laptop SootNight PASS: 0.15/min gives near-black blot after a night (10 min), 5 min picture better. My pick to the Lead: fire.soot_per_min 0.075, edge stays 2 m; Lead chooses. Four-pointed shape + hard near rim noted. a40d82540 run next.
- 30 Dec: soot-ring-1 **4832574da** (corners came from my own waves in FireSoot.Share; soot_per_min 0.075, new row fire.soot_most 0.75). One home sheet ordered by the Lead, output scratchpad/soot-4832574da; waits its turn behind other Unity runs.
- 30 Dec: modes-1 **407ba360d** (a stick laid by Tab is put back over its place each cm; laptop a40d82540 showed fire.log_turn does not stop the slide). Laptop run asked of Coder 2; only then name it as joint-12 head.
- 30 Dec: Lead rules a laid torch rests where it is laid; modes-1 now **3-line later head after 407ba360d** (still each frame). New branch survival/stick-trace-1 **0a9819891** (trunk 923c1fb4a + gate HudGate.StickTrace only): does the trunk's own dropped burning stick move, and why. Both asked of Coder 2, trace first. Extra worktree scratchpad/wt (sparse, code only; cscw.py compiles it).
