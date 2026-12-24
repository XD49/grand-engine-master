# OFFICE-COREHOME-1: bringing a core home

Base: survival/sleeper-1 @ 70c76666c050ea97abdff46acb9d6d44763a346a. This branch holds test code only (CwProbeWalk.cs). There is no game code and no balance change.
Mode: `-cw30 -cwHome`. Every run is windowed with graphics, real keys and mouse only, from the noon start, sleeper 1.

**Result: the bot brought the core home in 5 of 5 runs with the final code: seed 1 three of three, seed 2 and seed 3 once each.** Before this job the count was 0 of 11.

## Weak points first

1. **The warmth bar barely covers the walk home on seed 1.** All three seed 1 wins arrived at **warmth 0**, with health 61, 71 and 51. Health falls about 1.2 a second at zero warmth, so another 40 to 60 s of walking kills him. He leaves the sleeper at warmth 100 and walks about 362 m in about 258 s, and warmth runs out around 240 s.
   - Over the last ~60 m his speed falls to 0.4 to 0.7 m/s with stamina at 60 to 70. *Guessed:* the cold slows him once warmth is under ~25. A player hits the same thing.
   - Seeds 2 and 3 arrived with warmth 49 and 8, both at health 100.
   - Any lost time on seed 1 (a snag, a detour, a fight) means death.
2. **The wreck snags him.** His search path through the seat row and the hold left him stuck against DEB_Mid_SeatsR / HULL_Mid for 60 s in run 7, which killed that run.
3. **The pile logs are not reliable.** In runs 5, 7 and on seed 3 the sleeper's split logs would not come off with F, although the crosshair was on them at 0.4 m. *Read:* `pile: could not take the split log ... the crosshair is on split log 0.4 m`; in other runs the same pile gave 3 or 4 logs. The bot gives up after one failed take. Not looked into, since it is game code.
4. **The breaker can only be killed while it is stunned or winding up.** Standing on the block, the bot gets the breaker to charge the sleeper and crash; it is stunned 2.5 s with the vent open, and the bot shoots the vent then. Before the bot learned this, the breaker was the one death on the way home with nothing else alive (run 6).
5. **The plain cw30 gate (without -cwHome) still dies of the patrol** while carrying wood. See the corrected part 1 below.
6. **The gate itself sets the clock to 12:00** at the start: an existing cw30 line, "FORCED: the clock set from 20:00 to 12:00". That matches the director's noon start but is not a key press. The first night is not part of this gate.
7. **My first part 1 note was wrong.** It came from a batchmode run, where the virtual mouse does not turn the camera, so the bot could not steer (runs `cw30base` and `home_r1`). Those two runs are void. The windowed rerun is `cw30base_w`.

## Part 1, corrected: why no bot brought a core home (cw30, seed 1, windowed)

`traces/cw30base_w_seed1.txt`:
- At the crash: axe, coat (+3), matches (5) and the case magazine (2 spare), all taken. *Read.*
- The walk: 401 m in 229 s, dry over the ice (deepest 0.06 m), warmth 96 to 11, no fights. *Read.*
- The tree: felled 27 m from the sleeper, 14 strikes in 43 s. *Read.*
- **The death:** carrying wood, 32 m from the sleeper, 335 m from the crash, about 5 minutes in. The cause was **machines: the 3-machine patrol** ("the machines tore you down", nearest 3.0 m, 3 alive). *Read.*
  - The take before it failed: "the thin tree is out of reach (2.6 m)". *Read.*
  - The bot does not fight while carrying, and it was still at warmth ~11. *Read.*
  - *Guessed:* the same pattern as Coder 3's runs. Felling and carrying come before the fire, so the patrol finds him on the ground, cold and with his hands full.

## Part 2: the whole trip as a player would do it (`-cwHome`)

1. **At the crash** (unchanged from cw30): the axe, the coat, the matches, the ammunition case.
2. **The walk:** the same route and pace as cw30. Patrol machines within 25 m are fought with the rifle out, standing still.
3. **Fire first.** He arrives at warmth 5 to 20, so the tree is left standing. A match lights the sleeper's laid fire.
4. **Logs from the pile beside it**, at most 30 s. He stops at the first failed take or the first machine within 30 m.
5. **Onto the block.** From behind, W held and Space, then he stands near the right edge. The bot fires short bursts:
   - At the eye when its collider is up; at the body otherwise.
   - The crosshair must sit within the target's size.
   - The trigger is let go while the spread blooms.
   - During the raid it takes 3.3 to 6.6 rounds a kill. In run 2, holding the trigger down, it took 14.6 (395 rounds for 27) and ran dry.
   - The box's magazines come while he stands within reach on top.
6. **The breaker:** when its vent glows (wind-up or stunned after it crashes into the sleeper), the vent comes first. He does not step down while a breaker is alive.
7. **Clearing:** he stays on top until the raid table is done, no machines are alive and no breaker is within 150 m.
8. **The core:** taken from the top of the block, holding F.
9. **Home by his own footsteps.** On the way out he records his path every 4 m, from the wake spot through the wreck. Home he walks it in reverse and cuts to the furthest point ahead within 12 m, so the zig-zags collapse. He stops 8 m from the crash.

What a player could not know: nothing is used. The bot reads where machines are, as he would see them; the breaker's glow, which is seen; and his own warmth, health and ammunition, from the HUD. No teleporting, no health, warmth or ammunition added, no danger switched off.

## Every run

| Run | Seed | Code | Result | Where / of what | Notes |
|---|---|---|---|---|---|
| cw30base | 1 | plain cw30, **batchmode (void)** | dead | at the crash, searching for matches, patrol (machines) | the camera did not turn; he never reached the axe |
| home_r1 | 1 | -cwHome, **batchmode (void)** | dead | same | same |
| home_r2 | 1 | tree first, rifle held down | dead | walk home, 4 m from the sleeper, machines (20 alive) | held the raid on top with 0 bites; 64 kills with 13 magazines, then out of rounds |
| home_r3 | 1 | + bursts | dead | lighting the fire, **froze** | felled and carried first at warmth ~10 |
| home_r4 | 1 | + fire first, pile logs | dead | walk home, 190 m out, **froze** | 87 killed, 2 bites; walked a straight line into water (wet 1.00) |
| home_r5 | 1 | + footsteps home | dead | feeding the fire, machines | pile log would not come off; kept trying while the first wave arrived |
| home_r6 | 1 | + short pile feed | dead | walk home, 27 m out, **breaker** (2 charges, 45 each) | it had crashed into the sleeper 4 times; the bot ignored the open vent |
| home_r7 | 1 | + breaker vent | dead | 18 m from the crash, **froze** | breaker killed; snagged on the wreck for 60 s |
| home_r8 | 1 | + footsteps from the wake spot | dead | 7 m from the crash, **froze** | zig-zag through the wreck at 0.4 to 0.7 m/s; walked past the 10 m line |
| **home_r9** | 1 | final | **HOME** | 363 m in 260 s | warmth 0, health 61; 0 bites; 87 killed + breaker |
| **home_r10** | 1 | final | **HOME** | 362 m in 256 s | warmth 0, health 71; 0 bites |
| **home_r11** | 1 | final | **HOME** | 362 m in 258 s | warmth 0, health 51; 0 bites |
| **home_s2_r1** | 2 | final | **HOME** | 352 m in 172 s | warmth 49, health 100; 0 bites |
| **home_s3_r1** | 3 | final | **HOME** | 390 m in 237 s | warmth 8, health 100; pile log would not come off (fed 0) |
| cw30base_w | 1 | plain cw30, windowed | dead | carrying wood, 32 m from the sleeper, patrol (machines) | the corrected part 1 baseline |

Final-code raid numbers: 0 bites in all 5 runs, never off the top, 26 to 47 kills during the raid on 148 to 171 rounds, all 87 machines and the breaker killed in each, the whole trip 9.5 to 12 minutes of play.

## Traces

`traces/<run>.txt` holds the gate lines (CWPROBE) and the game's one-line events (BREAKER, RAIDCLOCK, SLEEPER, WOODFIRE). Stack traces, repeated prompts and file paths are removed, and the traces were scanned for personal details.

## How to run

```
Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw30 -cwHome -cwSeed 1 -cwRun 1
```
Run it **windowed** (no -batchmode). `-cwFellFirst` restores the old order, tree before fire.
