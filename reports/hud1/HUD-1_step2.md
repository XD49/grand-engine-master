# HUD-1 step 2: the one HUD in every scene, one pack screen (Coder 6, 12-24)
Base: survival/one-1 beebf173b.

## The top of the screen (UI-TOP-BUILD-1, 12-24, e050abeda)
Built from UI's sheet 274b2abfa. Checker: PASS WITH NOTES (reports/qa/hud-1/CHECK.md).
Cons:
- The frost lies over the HUD. After 25 s of blizzard it covers the warmth bar and the top of the ring. Over or under: open, the Lead's question.
- Nobody gives these yet: fed, oiled, burning by oil, wanted, locked on, blind. On the stills they are set by hand.
- Too heavy shows its sign in the world, but the weight does nothing there yet.
- The words "out of breath" still show, with their sound (LoopFeedback.cs, an older rule). The sign is gone.
- The cold lowers his highest stamina. The glass hides at that height, so a frozen man who stands still has no glass.
- Half-clear parts match the sheet exactly for one brightness behind them only: 0.65 by day, 0.2 at night.
- Shade or gutter behind the wanted line: open, one switch (HudTopLook.asset, `behind`).
- Every still says on it what is set by hand. HudGate.Stills makes them bare: run tools/hud/label_stills.py after it.
- OPEN FAULT: on the dark night stills the near snow stays pale while the rest goes dark. Cause not known. The still script jumps the clock, so it could be the cause; a night reached by playing would show it. Keep these three stills off the board.

The wind blocks, corrected (UI's sheet a33318f89; HudGate.Wind, wind.txt):
- The first block goes off under 0.6 m/s, the others under 2.5, 6.5 and 10.5.
- The game's clear dusk is 0.5 m/s: no block. The day before it is 1.2 m/s: one block.
- The weather table's own "Calm" is 1.0 m/s, not 0.5, so it shows one block.
- Flicker of the first block: none in the game as it is, because the area's wind has no gusts. With gusts set by hand it changed at most 5 times a minute (0.7 m/s, gusts 0.5), and never stayed under 4.4 s. One minute each.
- The gutter was checked against the sheet's new note: same metal, 19 px wide, 13 px darkened to 0.42, a rim on both edges. Nothing changed.

Gates: Hud (with the top), Pack, Food, Cost, Stills passed. After the wind change only Top, Wind and Stills were run again. The climbing glass on a wall at 60 and 15 stamina (FreeClimbGate linescreen) passed. Count: the same 10 red as below.

World gates run again on this code. The red lines of the base and of now are both in world_gates.txt. Nothing is red that was not red in step 2:
| Gate | Result |
|---|---|
| LoopTools.GunPlayGate | 1 red, the same on the base |
| LoopTools.PlayT0 | 4 red, the same on the base |
| LoopTools.Gate | 20 red, 19 the same on the base. The other: the first strike on a burnt tree counts 2 for 1. It is the check, not the HUD (below) |
| LoopGate | not finished: stopped at 25 min, as every time. 9 red so far, 8 the same on the base. The other: the twig at -3 cm, on the check's limit, where the base passes. The check of slow frames was not reached |

The double first strike, timed in three runs (strike_times.txt): the first strike lands at 0.46 to 0.52 s, the next one about 1.6 s later. The check stops counting at 2.09 to 2.11 s and wants one. Run 3 had its second strike at 2.081 s and was red; runs 1 and 2 stopped just before it and passed. The game is right. The check's window (LoopTools.cs 297) should end sooner; I have not changed it.
Slow frames are OPEN: it is not known if the HUD adds them. In step 2, 22 of 3154 frames were over 50 ms. The base run and the last run stopped before that check.
LoopGate, 9 red the same in step 2 and 8 now: the one that is gone is "the stick thrown (G) rests on the snow top". It was reached and passed: 0 cm now, -4 cm before.

## Gaps
- The clock is off the screen. F3 brings the old rows. "Feels like" and the wind are back since the top was built (below).
- Key hints, the gun's effect and key lines and the test lines show only with H.
- Weight is shown in the world, but being too heavy does nothing there. Only the playground has that rule.
- Item places show names, not pictures.
- Art's pack_panel.png is not used. The plate is drawn flat.
- The gun's name stands 12 px left of the v4 picture: PISTOL ran into a spare count of two figures.
- The life bar shows the lower of two counts (LoopGun.Hp and ColdBody.Health). They should become one.
- The Playground has two packs once ONE-1 sha 3 is in: joined after that sha.
- `machine_scrap` and `twig` have no row in Systems' table. They keep the old stacks, 5 and 20.

## Stack sizes, now from Systems' table (Inventory/Resources/CarrySettings.asset)
| Thing | Old | New |
|---|---|---|
| matches | 20 | 50 |
| stick, world | 10 (50 under the build rules) | 50 |
| stick, playground | 10 | 50 |
| stick, the table's own row | 0 | 50 |
| kindling | 20 | 50 |
| cobble, reeds, scrap, component, powder | 5 | 50 |
| burnt wood, tin, officer's find, shell, flare, flashbang | 5 | 10 |
| bar, stone, metal | 5 | 20 |
| magazine (mag) | 5 | 16 |
| rifle magazine | 5 | 6 |
| injector | 5 | 2 |
| rifle, launcher | 5 | 1 |
| core, axe | 1 | 1 |
Any other thing was 5 and has its row's value. Pack places in the world: 20 to 30, and 10 in the bar as before.

## Gates on this code
| Gate | Result |
|---|---|
| HudGate.Hud, Pack, Food, stamina line on the screen | passed |
| Pack pictures; stamina line in batch; Build, Grid, easy Siege; Swarm Life and SiegeTwo | passed, before the last small edits (two guards, StandDown, the gun name's margin) |
| HudGate.Count, six scenes, two Plays each | one HUD, nobody else draws. 10 red: the old body in the five world scenes (ONE-1) |
| Clicks in the world's pack (new), five scenes | passed: axe by hand, move, half, drop |
| LoopTools.GunPlayGate | 1 red, the same on the base |
| LoopTools.Gate | 20 red, 19 the same on the base. The other: the first strike counted 2 for 1 in the check's window |
| LoopTools.PlayT0 | 4 red, the same on the base |
| LoopGate | stopped at 25 min on both. 9 red the same. Two only here: the twig at -3 cm (the base passes at -3 cm), 22 of 3154 frames over 50 ms (the base did not get that far) |

Cost, Survival_Loop in the editor, by turns: old drawing 12.4 ms a frame, the one HUD 13.1 ms; 2 and 3 frames over 50 ms. See cost.txt.

Checks corrected with the new HUD: SwarmGate R (the count is no longer in the name's text), FreeClimbGate linescreen (measures the HUD's glass), the pack gate (stick from the table).
