# CLOTHES-CW-1: can he make the clothes in the crash world, and do they carry him to sleeper 1?

Branch `office/clothes-cw-1`, cut from `8ca10b18a` (survival/sleeper-1). Seed 1, the start line, the clock set to 12:00.
Gate: `CwProbe -cw31` (`CrashWatch/Editor/CwProbeClothes.cs`). It uses real keys and the mouse, and nothing keeps him alive.
Commits: `a3b1d1f8b` (the gate) and `41af42809` (bot fixes). **No game code changed. No balance changed.**

## Red lines first

1. **Not a fully real-mouse run.** The runs were batch mode with `-nographics` only (no GPU, as told). In batch mode `Cursor.lockState` can never be `Locked`. Three game checks need it: the walker's mouse look, the axe swing (`LoopCraft.cs:190`) and the rifle (`LoopGun.cs:420`). The gate passes those checks through the game's own gate hooks: `CursorGate.Driven`, `LoopCraft.GateChop`, `LoopGun.GateHold`/`GateTrigger`.
   - Each hook is set only while the gate's own left mouse button is down. The frames are counted in every facts file ("batch stand-in use").
   - The Input System is also pumped once a frame (manual update mode), because batch mode does not process the queued key events by itself.
   - A run with no stand-ins needs a window and the GPU: XD MAN's OK.
2. **The coat-only walk took much longer than a player's would.** The bot stuck on the hull tail for about 230 s before it got off the crash (31-38 stuck counts), losing warmth the whole time. The estimate for a player who walks straight off is further down.
3. **The noon patrol is at the crash.** A machine came within 1-6 m in all 3 clothes runs, once each: twice while cutting the trunk, once at the bench. The bot fought it each time and lived. Health fell to 76 in clothes run 3. In the coat-only runs the fight came later, on the walk.

## Can he make the clothes from the start line? Yes. 3 of 3.

The recipe, every step done with keys and the mouse:

| step | what he does | time (s) |
|---|---|---|
| 1 | hold F on the crewman in the seat row: the coat (+3 C) | 7 |
| 2 | F: the axe | 17 |
| 3 | hold F on 3 dead men: 3 cloth scraps (4 hold cloth) | 107 |
| 4 | fell a thin tree 107 m off (14 cm, 3.6 m, 4 strikes) | 152 |
| 5 | Tab, click the BENCH row, F sets the ghost; the axe cuts the trunk to 1 m by the ghost's guide (2-3 cuts) | 174-177 |
| 6 | carry 4 pieces to the bench, F on each (1 from the bar, 3 in the arms) | 202 (218 in run 3, after the fight) |
| 7 | F on the built bench: "made clothes from the scraps: worn (+6 warmer)" | **203-220 s (3.4-3.7 min)** |

Nothing is missing in the code. One thing a player must find out alone: the felled trunk is 3.6 m, too long for the bench (pieces must be 0.6-1.6 m long and 4-18 cm thick). Only after the bench ghost is set does the axe show the 1 m cut guide on the lying stem. Until then the tree gives just one bench piece.

## Warmth on arrival at sleeper 1

| case | runs | arrived | warmth at the start of the walk → on arrival (lowest) | health on arrival | feels-like on the walk |
|---|---|---|---|---|---|
| made clothes (+6) | 3 | 3 of 3 | 65 → 54, 65 → 54, 60 → 49 | 100, 100, 100 | 0.0 to -1.7 C |
| coat only (+3) | 3 | 3 of 3 | 100 → **0**, 100 → **0**, 100 → **0** | 52, 31, 43 | -3.0 to -4.7 C |

- **Clothes:** he loses about 35 warmth while gathering and making (3.4 min in the open at -6 C, coat only). On the walk, feels-like stays at 0 C on the flat (a warmth rate of 0.00/s). He loses only about 11 warmth on the climb past point 5 (air -7.5 C). The dry way is 429 m in 211 s, stuck 0 times, 0 fights, never in the water (wet 0.00). He arrives at 16:10-16:20.
- **Coat only:** the warmth rate is a steady -0.31/s at -3 C feels-like, and -0.44/s or worse on the climb. Warmth hits 0 at about 324 s, near point 6 (77 m out). After that, health falls about 1.3 a second.
  - **Estimate, not run:** a player who walks straight off the crash and skips the bot's 230 s on the hull tail would walk about 230 s. That costs roughly 70-75 warmth, so he would arrive near 25-30 warmth with full health. That is close to cw30's coat result (97 → 11 on its walk).
- In both cases the ice was crossed dry (15 cm of ice near point 2) and the deepest water was 0.00 m.

## What the director would see

- **With clothes:** about 3½ minutes at the crash. He loots the coat and the axe, strips 3 of the dead for cloth, fells a thin tree 100 m east and cuts it up, builds the bench, and makes the clothes. Then a calm 3½-minute walk to sleeper 1 that barely touches the warmth bar. The patrol interrupts once at the crash.
- **Coat only:** a walk where the warmth bar drains the whole way. With a clean start he arrives cold but alive (estimate). With any delay, like the bot's on the hull tail, he arrives frozen and losing health.

## What I did not run

- No windowed or GPU run, so no run without the batch stand-ins above (needs XD MAN's OK).
- No seed but 1. No start time but 12:00 (the clock is forced). No running: walk speed only.
- The straight line over the ice (cw30's route) with clothes was not run; only the dry way was.
- The coat-only walk without the bot's hull-tail delay was not run; the figure above is an estimate from the -0.31/s rate.
- No dev or game balance was tested or changed.

## Files

- `facts_clothes_run1-3.txt`, `facts_coat_run1-3.txt`: one line every 10 s with warmth, health, feels-like (with its parts), wind (open and on him, shelter), height, ice and water, and the clock.
- `run_*.log`: the Unity logs. `runs.txt`: one line per run, with DEV and INVALID notes for the dev runs, which are kept in `dev/`.
- Re-run: `Unity.exe -batchmode -nographics -projectPath <GrandEngine> -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw31 -cwSeed 1 -cwRun N [-cwClothes 0] -logFile <log>`
