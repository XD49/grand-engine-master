# ENEMY-GROUND-1: how the machines meet the ground, against how he does

Office Coder, 29 Dec 2026. Branch `office/enemy-ground-1`, made from `origin/survival/sleeper-1` at **3ef998a2c**. Home's ORDER 1 (msgs/20261228-185424).

**Later note (29 Dec, Enemy Coder):** the "small reader in `Swarm/`" below was dropped. Since SHEET-READER-1 the charger's two shares are rows in `Swarm/SwarmSheetRows.cs`, and G1 to G4 are switches in `reports/gate/SWITCHES.md`.

**Step A is this page, and it changes no code.** Everything here is **read** from the code and assets at 3ef998a2c, unless a line says **run**. No Unity run has been made for step A.

## In short

- **Most of it is built.** Coder 3's e443c9555 (28 Dec) is in the play head. Behind one switch, SwarmRig `groundRules`, which is ON in his game, it does the following:
  - The machines read his own snow rule, his slope rule and his sinking.
  - Deep snow costs more on their map.
  - Drift banks are closed to them, except within 5 m of the hull fire.
- **Why they were not slower to reach him:** two causes in the code.
  1. **Snow already slowed them before e443c9555, by the same rule.** `snowSlows` (SWARM-5) was already on, using his own snow rule at share 1. `groundRules` at share 1 gives the same snow speed, so the switch added nothing to their snow speed. What it added was the sinking (look only), the map cost, the banks and the slope rule.
  2. **The slope slowing acts on one frame per metre.** It is applied only in the frame a machine crosses from one 1 m map cell into the next. The next frame it speeds back up at 18 m/s². So the slope cuts their speed far less than the rule says, and less still at a higher frame rate.
- **The gaps** are small and all lie in `Swarm/`. None needs the crash code, except the sheet rows, and for those there is a way round (below).

## 1. Each thing that slows him, against the machines

The player's numbers are in `Move/Settings/MoveSettings.asset` (the asset the combined world's scene uses) and are read by `Move/MoveRules.cs`. "His" means the player. "Swarm" means the swarm machines (patrol and raid); the charger is in section 3.

| what slows him | his rule and its number (file:line, value) | what the swarm machines do today (file:line) | verdict |
|---|---|---|---|
| **Snow depth** | `MoveRules.Ground` (MoveRules.cs:78). The speed falls with loose depth ÷ his leg, along `ground.snow` (MoveSettings.asset:17-34): ratio 0 → 1.0, 0.18 → 0.8, 0.53 → 0.5, 0.88 → 0.22, … → 0. His leg is 0.85 m (asset:163). The plough drag is ×0.85 between ratios 0.325 and 0.535 (asset:47-49). | The same function with his spec, at their feet: `SnowShares` (SwarmRig.cs:630-642) and `SnowSpeedAt` (SwarmRig.cs:616), multiplied into their run speed (SwarmRig.cs:498). The share is `enemy.snow_slow_share` 1. A quarter of them are read each frame. | **same** |
| **Sinking** | `MoveRules.SinkShare` (MoveRules.cs:72), by ground pressure. | Drawn sunk by depth × his sink share × `enemy.sink_share` 1, at most their belly height (SwarmRig.cs:642; the draw, line 1016). **Look only:** the body is not lower for anything else. | **same** (look) |
| **Packed trail** | His passes press the snow (`MovePack.Pass`, MovePack.cs:34). `pack.passShare` 0.55 and `density` 0.4 (asset:104-105). Only the loose snow slows. | They read his pack's loose depth (`mb.Pack.LooseDepth`, SwarmRig.cs:618 and 637), so on his trail they are as fast as he is. **But the deep-snow cost on their map is read only when the map is read** (`ReadCells`, SwarmRig.cs:187-196). A trail he packs later is faster to walk, but their way does not choose it. His own reading also counts footprints as trodden (`MoveBody.LooseUnder`, MoveBody.cs:250); theirs does not. | **partly** (speed yes, the way no) |
| **Slope uphill** | `MoveRules.Slope` (MoveRules.cs:98), Tobler curve `toblerK` 2 (asset:53). He scrambles from 35° at 0.25 speed (asset:57-58), refuses at his `refuseUpDeg` 42° (asset:169), and **all of it is stretched by the walk cap 50° (SLOPE-50)**: the angle is divided by 50/42 = 1.19 (MoveBody.cs:47, used at MoveBody.cs:110). So he scrambles from about 42° and is refused at 50°. | `SlopeSpeed` (SwarmRig.cs:623) calls the same rule with `enemy.slope_slow_share` 1, **but without the stretch**: they scramble from 35° and are "refused" at 42°, which they meet at 0.25 speed, not as a wall. **The slowing applies in one frame per cell only** (SwarmRig.cs:578; then `MoveTowards` at 18 m/s² brings them back, SwarmRig.cs:517). | **partly** (weaker than the rule says; stricter angles than his) |
| **Slope downhill** | `downBonus` 0.15: up to 15 % faster down to 6° (asset:54). | Nothing (the rule is read only for rise > 0). | **missing** (small; they are not slowed by it, so nothing to go round) |
| **Slope over the walk limit** | Refused at 50° (stretched). | A step of more than `maxStepM` 0.9 m per 1 m cell (42°) is closed on their map (`StepCost`, SwarmRig.cs:202-206). They go round. Between 42° and 50° they go round ground he can walk up. | **same or stricter** (never through it) |
| **Drift banks and berms** | He walks over them. | Closed on their map (CrashWatchPatrol.cs:362-363), **except within `bankOpenNearHullM` 5 m of the hull fire** (Lead 12-28: with every bank closed they could not reach him there). | **same as ordered** ("go round banks for now") |
| **Water** | He swims deeper than 0.72 of his height, at `swimMs` 0.8 m/s (Core/WaterSettings.cs:13-15), and climbs out at a bank no higher than 0.6 m (WaterSettings.cs:17-18). | **Not closed on their map in the combined world.** The patrol sets `Blocked = RockAt` (CrashWatchPatrol.cs:528), which knows rocks, the wreck and banks but not water. They walk the bed at the bed's snow speed. (The ice scene closed water with `IceField.WaterCell`; the crash world does not.) | **missing** |
| **Ice** | On bare ice (snow under `bareUnder` 0.03 m) his speed is 1.0 (MoveRules.cs:81). He slides on ice from 9° (asset:63). Thin ice creaks and breaks under him (`Terrain/ThinIce.cs`, "for him only"). | They read the ground kind as frozen soil always (SwarmRig.cs:619 and 639). On bare ice the loose depth is near 0, so their speed is 1.0, **the same**. They do not slide, and ice never breaks under them. | **same** for speed; **missing** for the slide and the break (not part of the director's words; a design question if wanted) |

## 2. Is the switch on in the scene he plays?

**Yes, by reading:**
- The patrol makes its SwarmRig in code at run time (`MakeSwarm`, CrashWatchPatrol.cs:527). So the code defaults are what he plays: `groundRules = true` and `snowSlows = true` (SwarmRig.cs:57-58).
- No scene or asset stores it, and no sheet row turns it off.
- The only off switch is the probe flag `-cwNoGround` (CrashWatchPatrol.cs:534).
- The four shares are on the sheet, all 1 (StreamingAssets/Balance/numbers.csv:132-135). They are read in at CrashWatchSheet.cs:157-160.
- Coder 3's own run logged "75 % of their speed … drawn 20 cm sunk … 8713 cells cost more" on seed 1 (ONE-WORLD-1.md:1700). That is his run, not mine; step B's run will repeat it.

## 3. Machine types in the combined world, and whose shares

| type | made by | how it moves | ground rules today |
|---|---|---|---|
| **Swarm machine** (patrol and raid) | `SwarmRig` (patrol: CrashWatchPatrol.cs:527; raid machines through the same rig, `FromRaid`) | the flow map, 1 m cells | all of section 1 |
| **Charger** (the wall breaker) | `SwarmBreaker.Make`, from a thawing sleeper (`sleeper.breakers_max`) and from raid wave 8 (`raid.charger_wave`) | straight at him, 2.2 m/s walk, 12 m/s charge (SwarmBreaker.cs:21-23); it stops at a rock face | **none**, except open water slowing it to 0.35 (SwarmBreaker.cs:26 and 299). **It walks through deep snow and up slopes at full speed.** |
| Sleeper | `CrashWatchSleepers.cs:140` | does not move | — |

Raider, hunter and biter are moods of the same swarm body (`Look`, SwarmRig.cs), not types. They share one settings object.

**The shares are one for all:** the four `enemy.*` rows act on the swarm's settings only. The charger has no row.

## 4. The gaps, and the smallest mend for each

Every mend sits behind its own switch, **OFF**, so today's play is unchanged until the director says otherwise. This is because of LIKED IS LOCKED: a mend that changes when or how fast they reach him at the hull is a finding with numbers, not something to slip in. Every new number starts at the value that gives today's behaviour.

| # | gap | smallest mend | files | changes reach at the hull? |
|---|---|---|---|---|
| G1 | slope slowing acts one frame a metre | apply the slope share to the run speed every frame (from the rise between its cell and the next one on its way), in place of the one-frame cut | Swarm/SwarmRig.cs | **yes:** slower uphill. Switch off; numbers for home |
| G2 | slope angles without his SLOPE-50 stretch | divide the angle by his mover's `Stretch` (the same value he uses) | Swarm/SwarmRig.cs | yes, a little: faster on 35° to 42° slopes. Switch off |
| G3 | the way ignores trails packed after the map was read | read the deep-snow cost again, every few seconds, for the cells within a few metres of him (where his trail is made) | Swarm/SwarmRig.cs | yes: they may come along his trail. Switch off |
| G4 | open water is walkable to them | close a map cell where the water is deeper than their belly (they go round, as with banks); shallower water slows them by a share | Swarm/SwarmRig.cs (the water depth comes from the ground host, as the charger reads it) | only where water lies between them and him. Switch off |
| G5 | the charger has no ground rules | the same snow rule and slope rule at its feet, multiplied by a charger share | Swarm/SwarmBreaker.cs | no while the share is 0 (today's behaviour) |
| G6 | one set of shares for all types | the swarm keeps the four `enemy.*` rows as they are. New rows `enemy.charger_snow_share` and `enemy.charger_slope_share` start at **0** (the charger ignores the ground today). The new switches (G1 to G4) are rows too, starting at 0 = off | numbers.csv plus the reader below | no |
| — | the downhill bonus; the ice slide and break | **not mended:** not in the director's words, and adding speed downhill would be a change of feel. A design question if wanted | — | — |

### The sheet rows, and the way round the crash code

The sheet is read in CrashWatchSheet.cs, which is crash code: each row needs an `H<…>` line there. **What the file does with a row the game does not know:** it is listed as "a name the game does not know", with a yellow warning line and a line in F12. **It does not refuse the sheet** (CrashWatchSheet.cs:55 and 313). So there is no SHEET REFUSED line.

**The smallest way round:** a small reader in `Swarm/` reads its own rows from the same file (`StreamingAssets/Balance/numbers.csv`, the same 5-cell form and the same range check) when the machines are made, and only in the crash world.
- Nothing in `CrashWatch/` changes.
- **What it costs:** the new rows show as "names the game does not know" (warnings, not a refusal). The sheet's one-second read-back does not cover them. A wrong value is said by the Swarm reader's own log line, not by the red band.
- **The clean way** is four or five `H<…>` lines in CrashWatchSheet.cs. That is the Lead's or home's call, after Coder 3. I do not take it.

**The gate** (step B) goes in `Swarm/Editor/`, not in `CrashWatch/Editor/`. The cw probe's dispatch is crash code, so the gate needs its own entry method that starts the crash world through the existing command-line flags.

## 5. What only a window could show

- How deep they look in the snow, and whether that reads well: the sinking is drawn only.
- Whether a machine going round a bank or a pond looks like a choice or like a stall.
- The feel of a charger slowed by snow.

A batch run can prove the speeds, the closed cells and the bite times. It cannot prove any of the looks.

## Weak points

- **All of step A is read, not run.** The 75 % line is Coder 3's run.
- **"Not slower to reach him" is explained by the code, not measured.** Step B's gate measures the one-frame slope cut directly, by timing a machine uphill.
- **Banks within 5 m of the hull fire stay open.** That is the Lead's own rule from 12-28, kept as it is.
- **Water in the crash world:** I have not checked how much open water lies within their range on seed 1. If none does, G4 is cheap but proves little on seed 1.
