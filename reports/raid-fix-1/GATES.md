# raid-fix-1: gate results, 2026-12-23

Game code as in `97ec2849f` (AUDIT-STATICS-1). The commit that adds this file changes only the TwoPlays gate (checks TWO7 and TWO8), its assembly reference and this file. TwoPlays and SiegeTwo below were run on that code, windowed, after a clean batch compile. The lines are copied from the Unity logs.

## Correction
The message of `97ec2849f` says TwoPlays covers all of its items. It did not: `HoldPiece.Words` and ItemsRig's scene-load handler were not tested. TWO7 and TWO8 test them now.

## Still not covered
- The gate plays the same scene twice. A loop scene followed by a scene without LoopRig (F2, F9) is not played; TWO7 and TWO2 read the hooks before the second scene loads.
- For `WoodFire.NameHook` it sees only "set" or "empty".
- LoopRig's own clean-up of `WoodRules` is not told apart from the reset at Play start.
- The life gate was not run on this code. Earlier on 12-23 its check 5 (the wall row) failed on the branch and on the base, and 2c came and went on both.

## SwarmGate.TwoPlays
```
SWARMB ok: TWO0: Play starts without a domain reload (else this gate proves nothing)
SWARMB ok: TWO1: the blast-off gate's switch took in the Play it was armed for
SWARMB ok: TWO7: Play 1: HoldPiece.Words before the scene says 'twig' for a twig (its own word: twig), with LoopRig there 'kindling' (kindling)
SWARMB ok: TWO8: Play 1: ItemsRig's scene-load handlers: 1 (want 1)
SWARMB ok: TWO6: the Play after a blast-off gate has its last pulse blast again
SWARMB ok: TWO7: Play 2: HoldPiece.Words before the scene says 'twig' for a twig (its own word: twig), with LoopRig there 'kindling' (kindling)
SWARMB ok: TWO8: Play 2: ItemsRig's scene-load handlers: 1 (want 1)
SWARMB ok: TWO2: statics before the scene loads, Play 1 against Play 2: 45 of Swarm, BreakCells and the loop read, 0 differ (46 of the other owners' differ, listed as 'TWO other')
SWARMB ok: TWO3: Play 2's first wave came before Play 1's last cue (13.3 s) had run out: the cue check below can fail
SWARMB ok: TWO4: the raid twice: 19 things compared, 0 differ
SWARMB ok: TWO5: Play 1's raid did what a raid does (a wave with its cue, a breaker, a wind-up, the blast): not two empty raids
SWARMB DONE: all ok
```

## SwarmGate.TwoPlays with the LoopRig and ItemsRig fixes taken out (not committed)
The new checks can fail:
```
SWARMB NOT: TWO7: Play 2: HoldPiece.Words before the scene says 'kindling' for a twig (its own word: twig), with LoopRig there 'kindling' (kindling)
SWARMB NOT: TWO8: Play 2: ItemsRig's scene-load handlers: 2 (want 1)
SWARMB NOT: TWO2: statics before the scene loads, Play 1 against Play 2: 45 of Swarm, BreakCells and the loop read, 1 differ: GE.Survival.Fire.WoodFire.NameHook: null -> set (46 of the other owners' differ, listed as 'TWO other')
SWARMB DONE: 3 NOT: TWO7: Play 2: HoldPiece.Words before the scene says 'kindling' for a twig (its own word: twig), with LoopRig there 'kindling' (kindling) | TWO8: Play 2: ItemsRig's scene-load handlers: 2 (want 1) | TWO2: statics before the scene loads, Play 1 against Play 2: 45 of Swarm, BreakCells and the loop read, 1 differ: GE.Survival.Fire.WoodFire.NameHook: null -> set (46 of the other owners' differ, listed as 'TWO other')
```

## SwarmGate.SiegeTwo
```
SWARMB ok: T1: the wave went for him (tickets 12): chasing 12 of 30, came to 3.0 m of him (it started 30 m off, running at the fire)
SWARMB ok: T2: out of reach (79 m): kept on him 3.0 s (hold 3.0), then none chasing; to the fire 16 -> 11 m in 3 s
SWARMB ok: T3: back within reach (15 m): 12 on him again within 2 s
SWARMB ok: T4: the breaker: hunting out of reach False, in reach True; let him go 3.0 s after he left; to the fire 7 -> 7 m
SWARMB ok: H1: lit: thaw 0.200 -> 0.385 (face 69 C), pulses 1 -> 2
SWARMB ok: H2: out (0.0 s after the douse): thaw held 0.386 -> 0.386 over 12 s (face 0 C), pulses 2 -> 2 (the whine is the pulse's: silent)
SWARMB ok: H3: lit again (0.1 s): thaw 0.386 -> 0.548, pulses 3 -> 4
SWARMB ok: S Sleeper A (bank): he 0.2 m behind its back; 200 spawned, 200 alive after 20 s: 176 round him (12 m), waiting in the crowd at the fire 2; stuck (still, further, not at the fire) 0; no-way cells 0; slides 8612
SWARMB ok: S Sleeper B (open): he 0.2 m behind its back; 200 spawned, 200 alive after 20 s: 181 round him (12 m), waiting in the crowd at the fire 15; stuck (still, further, not at the fire) 0; no-way cells 0; slides 1734
SWARMB ok: M1: a 1.0 m ledge: Space with W held climbed it: climbs 1, rose 1.02 m (ledge 0.99), busy (no shooting) True, stamina spent 8.0 (cost 8); still True
SWARMB ok: M1b: a 2.0 m wall: no climb (climbs 0, rose 0.00 m, seen as too high 1)
SWARMB ok: M1c: one tap of Space in the open, walking: no jump, no dive, no climb (dives 0, climbs 0)
SWARMB ok: M2: dives on the flat, Left Ctrl, 4 ways x 2 (on the walk, from a stand): 8/8 right; went 2.95-3.12 m the held way (asked 3.0), lay 0.80 s at least, busy and prone each time; stills True/True
SWARMB ok: M2c: double-tap Space, 4 ways: no dive (dives 0), a jump each way 4/4 (jumps 4)
SWARMB ok: M3: a dive in the deepest snow found here (walk share x0.90 as he threw himself; the siege scene has no waist-deep snow): asked 2.71 m (= 3.0 x 0.90), went 2.85 m (flat 2.95); still True
SWARMB ok: M4: no stamina (3): no dive, a stumble seen True, heard: effort_breath, cant_thud
SWARMB ok: M5: 5 charges dodged by a late dive: dodged 5, crashed 5, eye open while stunned 5, line held (no turn) 5; stunned 2.50-2.52 s (slider 2.5); stills True/True [1: Ctrl+S pressed at 7.4 m, moving at 4.9 m (0.41 s before), dove 2.9 m (1.00 of it across the line), 2.9 m off the line (-2.6 m ahead of its middle) at the last frame before any hit, hit 0, crashed into a sleeper  (want a sleeper) after 22.6 m, turned 0.0 deg, eye open True] [2: Ctrl+A pressed at 7.4 m, moving at 5.3 m (0.45 s before), dove 2.9 m (0.94 of it across the line), 2.7 m off the line (-1.8 m ahead of its middle) at the last frame before any hit, hit 0, crashed into a rock gate rock (want a rock) after 22.8 m, turned 0.0 deg, eye open True] [3: Ctrl+W pressed at 7.5 m, moving at 5.0 m (0.42 s before), dove 2.9 m (1.00 of it across the line), 2.9 m off the line (-2.6 m ahead of its middle) at the last frame before any hit, hit 0, crashed into a sleeper  (want a sleeper) after 22.6 m, turned 0.0 deg, eye open True] [4: Ctrl+D pressed at 7.5 m, moving at 5.6 m (0.47 s before), dove 2.9 m (0.77 of it across the line), 2.2 m off the line (-0.8 m ahead of its middle) at the last frame before any hit, hit 0, crashed into a rock gate rock (want a rock) after 22.7 m, turned 0.0 deg, eye open True] [5: Ctrl+A pressed at 7.3 m, moving at 5.0 m (0.42 s before), dove 2.9 m (0.98 of it across the line), 2.9 m off the line (-2.3 m ahead of its middle) at the last frame before any hit, hit 0, crashed into a rock g
SWARMB ok: M6: heard: climb_ledge, footstep_packed, effort_breath, dive_snow, getup_snow_rustle, cant_thud; the crash: breaker_crash; clips missing: none
SWARMB ok: R: 3 machines killed, he goes over each: scraps dropped 3, taken 3; pack: 'machine_scrap' +3, cloth 'scrap' 1 -> 1 (unchanged)
SWARMB ok: R: the pack's words: machine scrap 3 | machine scrap | cloth scrap 1 (no raw id)
SWARMB ok: P7: back-off: a hunter hit for 4 (alive) 3.2 m from him backed off to 5.7 m, then came again to 4.1 m; back-offs 1; calls on refill 29
SWARMB ok: P1: hunters with 80 alive while he stood 60 s and killed 29: 10-12, mean 11.2 (tickets 12, refill 1.5 s; refills taken 29)
SWARMB ok: P2: biting at once at most 3 (tickets 3); bites 72, wind-ups 77
SWARMB ok: P3: stuck: flow-stuck most 0, bodies standing 10 s away from the fire 0
SWARMB ok: P4: the rest (68 not hunting; roles now fire 64, walls 0, guard 4): 61 at the fire, 2 at their wall or guard round, 5 on the way, 0 elsewhere; gnaws 2533, drags 6
SWARMB ok: P8: keep-out 2.5 m: the nearest non-biter's shell edge came to 2.50 m of him; non-biters in the camera's wedge (body-frames) 0; ring hunters' centres never closer than 1.02 m (floor 0.92; tolerance: under it for at most 3 frames in a row, never under the shell width; longest run 0 frames); a biter squeezing past came to 1.02 m (shell width 0.63; tolerance: down to 0.50 m for at most 3 frames in a row; longest run 0 frames) (keep-apart 1.35, floor 1.08); body 1.05 long, 0.63 wide, back at 0.96 m; the bot is immune here (bites land, no health taken); worst in: look 0, Run, hunt -1, bite -1, ring 0.0, back -274.5, t 10.3; worst pair: 14/56: Chase/Chase, look 1/1, bite -1/-1, at 3.6 m from him, t 11.5
SWARMB ok: P9: the fence (8 pieces, 30 m from the fire): gnawed 2533 frames, pieces down 8; bodies at it now 0; wall role now 0
SWARMB ok: P6: two breakers in reach for 8 s: both hunting 0 frames, one hunting 571 frames; the other 6 m from the fire (deferred 578 frames)
SWARMB ok: C1: a fence one piece high (20 pieces, 1.2 m) between him and 10: climbs started 27, over 26, first over after 6.3 s; went over at 8 places along it (1 m apart: 0 1 -2 -1 -3 2 3 -4), most on it at once 4, sent to a free place 19; one climb took 1.00-1.01 s (slider 1.0); on his side now 10 of 10; gnaw frames 0, pieces down 0; clips swarm_scrabble_wood_01..03 True; stills True/True; not climbing and inside a piece 0 body-frames, nearest shell to a piece 0.85 m (half width 0.53); pushed out 1696
SWARMB ok: C1b: a fence one piece high (20 pieces, 1.0 m) between him and 10: climbs started 16, over 16, first over after 5.7 s; went over at 7 places along it (1 m apart: 0 1 -2 -1 2 3 -3), most on it at once 5, sent to a free place 11; one climb took 1.00-1.02 s (slider 1.0); on his side now 10 of 10; gnaw frames 0, pieces down 0; clips swarm_scrabble_wood_01..03 True; stills True/True; not climbing and inside a piece 0 body-frames, nearest shell to a piece 0.54 m (half width 0.53); pushed out 1696
SWARMB ok: C2: a fence two pieces high (10 x 2, 2.4 m, ends open): climbs 0; came round to him (on his side within 4 m) after 8.0 s (nearest 0.7 m); gnaw frames 473, pieces down 0
SWARMB ok: C3: him up on a block two pieces high (he stood 2.44 m up, lowest 0.02): while it all stood: climbs 0, bites 0; round the block (within 4 m) at most 10 of 10; first piece gnawed down after 9.4 s; after: climbs 0, bites 2; gnaw frames 2326
SWARMB ok: C4: him in a pen three pieces high (1.0 m pieces, 3.0 m, 7 x 7, no gap): gnaw frames 3570; first piece down after 11.0 s; pieces down 18; first body inside after 13.9 s; first bite after 14.8 s (45 s); climbs 0; broke with the one under them 17; left hanging 0; not climbing and inside a piece 0 body-frames (nearest shell 0.48 m)
SWARMB DONE: all ok
```

## LoopTools.SiegeGate (the bot siege), run on 97ec2849f and its base 219e5ff20
Branch: passed 2 of 4 (the first run was on the same code before its commit). Base: passed 2 of 4.
```
siege_mine_0: LOOPC NOT: 5: the run: escaped False in 10 s, 35 m from the sleeper; died on the way 1
siege_mine_0: LOOPC GATE FAILED
siege_mine_1: LOOPC NOT: 5: the run: escaped False in 14 s, 35 m from the sleeper; died on the way 1
siege_mine_1: LOOPC GATE FAILED
siege_mine_2: LOOPC ok: 5: the run: escaped True in 44 s, 150 m from the sleeper; died on the way 0
siege_mine_2: LOOPC GATE PASSED
siege_mine_3: LOOPC ok: 5: the run: escaped True in 45 s, 150 m from the sleeper; died on the way 0
siege_mine_3: LOOPC GATE PASSED
siege_base_1: LOOPC NOT: 5: the run: escaped False in 9 s, 35 m from the sleeper; died on the way 1
siege_base_1: LOOPC GATE FAILED
siege_base_2: LOOPC ok: 5: the run: escaped True in 46 s, 150 m from the sleeper; died on the way 0
siege_base_2: LOOPC GATE PASSED
siege_base_3: LOOPC ok: 5: the run: escaped True in 44 s, 150 m from the sleeper; died on the way 0
siege_base_3: LOOPC GATE PASSED
siege_base_4: LOOPC NOT: 1: walked 35 m to sleeper A's fire in 40 s
siege_base_4: LOOPC NOT: 2: the slab set in front of the fire:  cells ( flat); stones 12 -> 12
siege_base_4: LOOPC GATE FAILED
```
