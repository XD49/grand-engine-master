# Balance draft 1: enemy tiers, gun steps and co-op

Lead request, 12-19. Simulator only (`tools/balance/tiersim/`). No game code was changed. Nothing here is decided.
It turns the 12 rules of `poe-enemy-scaling-study.md` into numbers and tests them.
Every number is a slider default. The final table is in `tools/balance/tiersim/tiers_draft1.json`.

## Summary (12 lines)

1. **Tiers 1-6:** swarm health 40 / 50 / 65 / 80 / 110 / 140. Bite 14 / 17 / 20 / 24 / 29 / 35. Breaker health 100 / 130 / 170 / 220 / 285 / 370, hit 45 / 54 / 65 / 78 / 93 / 112.
2. **Health grows about x1.3 a tier, not the study's x1.5.** At x1.5 one tier with no new gun took a body from 4 shots to 6 and the hold rate from 70% to 0%.
3. **Gun steps:** damage x1.7 (10 / 17 / 29 / 49), found in tiers 2, 4 and 6. **Armour steps** in tiers 3 and 5. Every tier has one big find.
4. **The sawtooth:** shots to kill a body go 4, 5 then 3, 4, 5 then 3, 4, 5 then 3. Solo hold goes 70%, 14% then 97%, 76%, 24% then 97%, 76%, 24% then 97%.
5. **Tier 1 as decided is hard.** A plain rifle never holds it. It takes a kit worth four plain rifles on a crowd to hold it 70% of the time. With one breaker, not two, a kit worth three holds 92%.
6. **Bands:** body 3-4 shots on step, 5 just before a step. Breaker 6-9 s. Player dies to 8-11 bites or 3 breaker hits after an armour step, 5-8 bites or 2 hits before. Reloading 14-16% of the time. Hold 60-80% on step.
7. **Co-op:** body health fixed. Count x players. Breakers x players. Breaker health +75% per extra player. Damage unchanged. Tickets per player. Hold stays within 13 points of solo on average.
8. The study's "+0.6 count per extra player" was too easy here: 97-100% hold for 2 to 4 players. This simulator's players never waste shots on the same body, so the true value lies between 0.6 and 1.0.
9. **A player out for good, siege not resized: the team is wiped every time (0% hold).** One far away and still counted: 22-55%. So count only players near the fire, and re-count at every wave.
10. **Mixed strength:** never scale the world. A tier-4 guest in a tier-1 siege makes 75% of the kills and it is never lost. Optional lend-down brings it back to 88%. A tier-1 guest in a tier-4 siege drops it from 97% to 53%; a lent gun fixes it (99%).
11. **The five numbers that move the result most:** swarm speed, the kit's worth on a crowd, gun damage, swarm count, the number of breakers. Aim is sixth.
12. **Biggest risk:** the siege is a cliff. About 25% more or less killing power moves the hold rate from near 0 to near 100. Every gun step, mod and count change lands on that cliff, and body health sits on shot breakpoints.

## 0. How to read this

- **fact** = decided by the director. **draft** = proposed here. **assumed** = my guess for the simulator.
- "Hold" = the share of sieges where the thaw finishes with the fire alive and the players not wiped.
- "On step" = the player has the gun and armour step expected at that tier. "Behind" and "ahead" = one step less or more.
- The simulated player has average aim (60% on a body at 12 m, the modsim's "s60").
- The simulated player's kit is "worth 4 on a crowd": every bullet that lands also hurts up to three bodies within 3 m. That stands in for mods, walls, launcher and axe together. It does nothing against a breaker.
- Why 4: it is the kit that puts today's tier 1 inside the target band. See section 5.1. It is above the best rifle build in the modsim (x3.2).

Facts used:

| What | Value | Source |
|---|---|---|
| Swarm, tier 1 | 40 hp, 2.5 m/s (player walk speed), bite 14 every 1.1 s | fact |
| Swarm size | most alive 80, about 240 in a 180 s siege | fact |
| Tickets | 20 hunt each player, 5 may bite him at once, the rest go for the fire | fact |
| Eye hit | kills outright (4% of hits at average aim) | fact; share assumed (modsim) |
| Breaker, tier 1 | 100 hp, shell takes 8%, vent open in the wind-up (2.4 s) and 2.5 s after a crash, hit 45 and a knock-down, one hunts a player at a time | fact |
| Player health | **100**, heals 10 a second after 3 s unhurt | `LoopGun.cs` (`playerHp = 100`); the same in `tools/balance/modsim/data.json` |
| Pistol | 10 damage, 4 shots a second, 14 rounds, 1.4 s reload | modsim data |
| Rifle | 10 damage, 10 a second, 45 rounds, 2.0 s reload, 315 carried | fact (`weapon-rifle-sim-results.md`) |
| Launcher, axe | not simulated one by one | they are inside the "kit" number |
| Siege clock | 180 s thaw, pulses from 22 s apart to 3.5 s apart, breakers from half-way, 2 in a solo siege | `SwarmSleeper` defaults; wave sizes scaled to 240 |

## 1. Enemy tier table (draft)

| Tier | Swarm hp | Bite | Speed m/s | Count / most alive | Breaker hp | Breaker hit | Gun step expected | Armour step expected |
|---|---|---|---|---|---|---|---|---|
| 1 (fact) | 40 | 14 | 2.5 | 240 / 80 | 100 | 45 | G1 | A0 |
| 2 | 50 | 17 | 2.5 | 240 / 80 | 130 | 54 | G2 (found here) | A0 |
| 3 | 65 | 20 | 2.5 | 240 / 80 | 170 | 65 | G2 | A1 (found here) |
| 4 | 80 | 24 | 2.5 | 240 / 80 | 220 | 78 | G3 (found here) | A1 |
| 5 | 110 | 29 | 2.5 | 240 / 80 | 285 | 93 | G3 | A2 (found here) |
| 6 | 140 | 35 | 2.5 | 240 / 80 | 370 | 112 | G4 (found here) | A2 |

Growth, tier 1 to 6: swarm health x3.5, bite x2.5, breaker health x3.7, breaker hit x2.5.

What changed from the study's start values, and why:

- **Health x1.3 a tier, not x1.5.** I started at x1.5 health and a x2 gun step every two tiers.
  The simulator showed a cliff. At tier 1, 20% less gun damage drops the hold rate from 68% to 22%.
  At x1.5 a tier with no new gun moves the body from 4 shots to 6. That is far past the cliff. The tier becomes a wall, not a struggle.
  At x1.3 it moves from 4 shots to 5. The hold rate falls to 14-24%. That is the "behind, still possible" state the study asks for.
- **Health values are picked by shots to kill, not by formula.** 50, 65, 80, 110, 140 each sit at least 5% away from a breakpoint of the expected gun. Tier 1's 40 sits exactly on the rifle's fourth shot. That is a fact I did not change. It is fragile: any "10% less damage" drawback costs a whole extra shot.
- **Damage stays x1.2 a tier.** The study's rule (damage grows slower than health) holds: x1.2 against x1.3.
- **Count and speed do not grow with the tier.** Speed is the most sensitive number in the whole model. Count is the fourth. Growing them on top of health would stack three curves. Keep them for the dial the player turns himself and for new enemy roles.
- **Breaker health follows the swarm (x1.3).** Its time to kill then saws exactly like the swarm's shots to kill.
- **Breaker at "x6 swarm health" (study) is not used.** The fact is 100 hp behind an 8% shell. It is already a heavy.

One new enemy role per tier. **These are ideas only. None is simulated. None is decided.**

| Tier | Idea | What it asks of the player |
|---|---|---|
| 1 | Swarm and breaker (today) | shoot non-stop, dodge the charge, hit the vent |
| 2 | Idea: lobber. Stands off at 25 m and lobs slow shots at the player | pick a far target while the swarm bites |
| 3 | Idea: leader. While it lives the swarm near it splits and comes from two sides | find and kill one body first |
| 4 | Idea: shield bearer. A front plate stops bullets for the bodies behind it | flank it, or use a blast |
| 5 | Idea: quencher. Ignores the player, goes straight for the fire and drains it fast | guard the fire, not only yourself |
| 6 | Idea: herald of a giant. Slow, two vents, each roar calls an extra wave | a long kill under pressure |

## 2. Player side: gun steps, armour steps, the sawtooth

### 2.1 Gun steps (draft)

| Step | Damage | Size | Found in tier | Handling |
|---|---|---|---|---|
| G0 pistol (fact) | 10 | | start | 4 a second, 14 rounds |
| G1 rifle (fact) | 10 | | 1 | 10 a second, 45 rounds, 2.0 s reload |
| G2 | 17 | x1.7 | 2 | unchanged |
| G3 | 29 | x1.7 | 4 | unchanged |
| G4 | 49 | x1.7 | 6 | unchanged |
| G5 | 83 | x1.7 | after the giants | unchanged |

- A gun step is abstract. It is "+70% damage per bullet". The parts system will decide what it is made of.
- x1.7 is the study's "+70% for a new frame". Two tiers of health are x1.69. So a step puts the player back exactly where he was two tiers ago.
- Handling is unchanged on purpose. Rate, magazine and reload each moved the hold rate by 15 points or less. They are for mods and parts, not for the step.
- Small gains between steps (part quality) must stay under about +15% in total. More than that crosses a breakpoint early and flattens the sawtooth.
- The step is a thing the player finds or builds in the even tier. Before he has it he fights that tier one step behind.

### 2.2 Armour and health steps (draft)

| Step | Armour | Health | Found in tier |
|---|---|---|---|
| A0 clothes (fact) | 0 | 100 | start |
| A1 | 60 | 125 | 3 |
| A2 | 150 | 150 | 5 |
| A3 | 300 | 175 | after the giants |

- Damage taken = hit x (1 - armour / (armour + 5 x hit)). This is the study's rule 5.
- Armour 60 at tier 3: a bite of 20 becomes 12.5. A breaker hit of 65 becomes 55. Small hits lose a lot. Heavy hits lose little.
- Gun steps come in even tiers and armour steps in odd tiers. So every tier has one big find, and the two sawtooths are out of phase.

### 2.3 Hits to kill and hits to die at every tier

Counted, not simulated. Gun: one step behind / on step / one step ahead. Armour the same.
"Seconds of open vent" = how long the player must fire into an open vent at average aim (a quarter of the bullets find it).

| Tier | Swarm hp | Gun: behind / on / ahead | Shots to kill a body | Seconds of open vent to kill the breaker | Armour: behind / on / ahead | Bites to die | Breaker hits to die |
|---|---|---|---|---|---|---|---|
| 1 | 40 | G0 / G1 / G2 | 4 / 4 / 3 | 8.1 / 3.2 / 1.9 | A0 / A0 / A1 | 8 / 8 / 17 | 3 / 3 / 4 |
| 2 | 50 | G1 / G2 / G3 | 5 / 3 / 2 | 4.2 / 2.5 / 1.4 | A0 / A0 / A1 | 6 / 6 / 13 | 2 / 2 / 3 |
| 3 | 65 | G1 / G2 / G3 | 7 / 4 / 3 | 5.5 / 3.2 / 1.9 | A0 / A1 / A2 | 5 / 10 / 19 | 2 / 3 / 4 |
| 4 | 80 | G2 / G3 / G4 | 5 / 3 / 2 | 4.2 / 2.4 / 1.4 | A0 / A1 / A2 | 5 / 8 / 15 | 2 / 2 / 3 |
| 5 | 110 | G2 / G3 / G4 | 7 / 4 / 3 | 5.4 / 3.2 / 1.9 | A1 / A2 / A3 | 7 / 11 / 19 | 2 / 3 / 4 |
| 6 | 140 | G3 / G4 / G5 | 5 / 3 / 2 | 4.1 / 2.4 / 1.4 | A1 / A2 / A3 | 5 / 8 / 14 | 2 / 2 / 3 |

Read it like this:

- Tier 2, 4, 6: the player arrives with the old gun (5 shots a body). He finds the step (3 shots). That is the jump.
- Tier 3, 5: the same gun, more health (4 shots). The armour step is his find here.
- A full gun step behind in an odd tier is 7 shots. That is the wall.
- Tier 1 "behind" is the pistol. Same damage, but 4 shots a second, so it is a wall too.
- Bites to die: 8 to 11 on step. 5 to 8 one armour step behind.
- Breaker hits to die: 3 right after an armour step, 2 before. It is 1 only for a player two armour steps behind at tier 6.

### 2.4 The sawtooth in the siege (solo, simulated)

Hold rate, with the shots to kill a body in brackets. Armour on step. 300 runs a cell.

| Tier | G0 pistol | G1 | G2 | G3 | G4 | G5 | expected |
|---|---|---|---|---|---|---|---|
| 1 | 0% (4) | 70% (4) | 100% (3) | 100% (2) | 100% (1) | 100% (1) | G1 |
| 2 | 0% (5) | 14% (5) | 97% (3) | 100% (2) | 100% (2) | 100% (1) | G2 |
| 3 | 0% (7) | 0% (7) | 76% (4) | 100% (3) | 100% (2) | 100% (1) | G2 |
| 4 | 0% (8) | 0% (8) | 24% (5) | 97% (3) | 100% (2) | 100% (1) | G3 |
| 5 | 0% (11) | 0% (11) | 1% (7) | 76% (4) | 100% (3) | 100% (2) | G3 |
| 6 | 0% (14) | 0% (14) | 0% (9) | 24% (5) | 97% (3) | 100% (2) | G4 |

- Read each row left to right: wall, struggle, on step, walk.
- One step of x1.7 is the whole distance from "struggle" to "walk". That is the size the study wanted. It is also the most the cliff allows.
- The study's "two tiers behind is a wall, two ahead is a walk" holds in every row.

Armour, the same way. Hold rate, with (bites to die / breaker hits to die). Gun on step.

| Tier | A0 | A1 | A2 | A3 | expected |
|---|---|---|---|---|---|
| 1 | 70% (8 / 3) | 96% (17 / 4) | 100% (34 / 6) | 100% (67 / 10) | A0 |
| 2 | 97% (6 / 2) | 100% (13 / 3) | 100% (25 / 5) | 100% (47 / 7) | A0 |
| 3 | 52% (5 / 2) | 76% (10 / 3) | 97% (19 / 4) | 100% (35 / 6) | A1 |
| 4 | 85% (5 / 2) | 97% (8 / 2) | 100% (15 / 3) | 100% (26 / 4) | A1 |
| 5 | 38% (4 / 2) | 51% (7 / 2) | 76% (11 / 3) | 96% (19 / 4) | A2 |
| 6 | 29% (3 / 1) | 85% (5 / 2) | 97% (8 / 2) | 100% (14 / 3) | A2 |

- An armour step is worth about 20 to 25 points of hold. A gun step is worth 60 to 80.
- So offence decides whether the siege is held. Armour decides how often a mistake ends it.
- One armour step behind is a handicap, not a wall. That is the right sawtooth to be soft: dying in one hit is not fun.

## 3. Target bands (the spec to tune against)

Each is stated for an average-aim player with the expected kit.

| What | On step (after the find) | Mid (next tier, same step) | Just before the next step | Too easy | Too hard |
|---|---|---|---|---|---|
| Shots to kill a swarm body | 3 | 4 | 5 | 2 or fewer on the expected gun | 6 or more |
| Time of fire per body | 0.3 s | 0.4 s | 0.5 s | under 0.2 s | over 0.6 s |
| Breaker: seconds of open vent | 2.4 | 3.2 | 4.2 | under 1.5 (dies in its first wind-up, never charges) | over 5 (three openings or more) |
| Breaker: time to kill from its first wind-up | 6-7 s | 8-9 s | 10-12 s | under 5 s | over 13 s, or under 60% of breakers killed |
| Bites to die | 10-11 | 8 | 5-6 | over 15 | 4 or fewer |
| Breaker hits to die | 3 | 2-3 | 2 | 4 or more | 1 |
| Share of time reloading | 14-16% | 14-16% | 14-16% | under 10% (no pause to fear) | over 25% |
| Siege hold rate, solo | 90% or more | 60-80% | 15-35% | over 90% while a step behind | under 50% on step; under 5% just before a step |
| Bites landing on a player per minute | under 0.3 | about 1 | 1.5-2.5 | 0 for the whole siege | over 3 |

Rules in words:

1. A body never dies in one shot from the expected gun. One-shot kills belong to the eye and to a gun two steps ahead.
2. A body never needs more than 5 shots from the gun the player can have at that tier.
3. The breaker always lives through its first wind-up and dies by its third opening.
4. No hit kills from full health unless the player is two armour steps behind.
5. Body health sits at least 5% away from a shot breakpoint of the expected gun. Mod drawbacks are slower fire or wider aim, never "less damage".
6. The reload pause is 2 s in every 6.5 s of fire. It is the rhythm. Do not tune difficulty with it.
7. Measure these from bot logs per tier. That is a number report, not a balance verdict.

## 4. Co-op, 1 to 4 players

### 4.1 The draft rule

| Players | Swarm body hp | Swarm count | Most alive | Breakers in the siege | Breaker hp | Boss and giant hp | Enemy damage | Tickets |
|---|---|---|---|---|---|---|---|---|
| 1 | x1 | 240 | 80 | 2 | x1.0 | x1 | x1 | 20 hunt, 5 bite, 1 breaker |
| 2 | x1 | 480 | 160 | 4 | x1.75 | x2 | x1 | per player |
| 3 | x1 | 720 | 200 (cap) | 6 | x2.5 | x3 | x1 | per player |
| 4 | x1 | 960 | 200 (cap) | 8 | x3.25 | x4 | x1 | per player |

- Formulas: count and breakers x players. Breaker hp x (1 + 0.75 x (players - 1)). Boss hp x players. Damage x1.
- Most breakers alive at once = players + 1. One hunts each player.
- 200 is the swarm budget on the laptop (fact). With 4 players that is 50 alive each, not 80.
- Boss and giant hp x players is the study's value. It is not simulated (there is no boss yet).

### 4.2 Formulas tested

On-step players at tiers 1 and 3. 150 runs a cell. Solo hold: tier 1 70%, tier 3 76%.
"Gap" = mean distance of the 2, 3 and 4 player hold rates from the solo hold rate, both tiers.
The full grid (48 rows, with kills, bites, breaker hits and downs each) is in `tools/balance/tiersim/out/tables.md`.

| Count per extra | Breaker hp per extra | Breakers per extra | Tier 1 hold: 2 / 3 / 4 players | Tier 3 hold: 2 / 3 / 4 | Kills each, tier 1 (solo 171) | Breaker hits each (solo 1.18) | Gap |
|---|---|---|---|---|---|---|---|
| +0.6 (study) | +0.75 | 0 | 100% / 100% / 100% | 100% / 100% / 100% | 153 / 144 / 139 | 0.55 / 0.38 / 0.27 | 27 pts |
| +0.6 | +0.75 | +1.0 | 97% / 99% / 97% | 99% / 99% / 99% | 151 / 138 / 128 | 1.10 / 1.18 / 1.18 | 26 pts |
| +1.0 | +0.75 | 0 | 100% / 100% / 100% | 100% / 100% / 100% | 187 / 190 / 191 | 0.54 / 0.36 / 0.25 | 27 pts |
| +0.8 | +0.75 | +1.0 | 95% / 97% / 83% | 96% / 99% / 86% | 165 / 158 / 146 | 1.18 / 1.17 / 1.23 | 20 pts |
| **+1.0 (draft)** | **+0.75** | **+1.0** | **89% / 87% / 67%** | **92% / 96% / 80%** | **179 / 173 / 160** | **1.20 / 1.16 / 1.24** | **13 pts** |
| +1.0 | +1.0 | +0.75 | 79% / 57% / 83% | 83% / 66% / 86% | 173 / 162 / 160 | 1.29 / 1.27 / 1.04 | 10 pts |
| +1.2 | +0.75 | +1.0 | 85% / 74% / 61% | 89% / 79% / 71% | 191 / 184 / 173 | 1.13 / 1.18 / 1.17 | 8 pts |

What it says:

- **The study's +0.6 count is too easy here.** Hold is 97-100% with 2 to 4 players, with almost no bites landing.
- **Count alone hardly matters.** Even +1.0 per extra player holds every siege if the breakers stay at two.
- **Breakers per player is the co-op lever.** With two breakers for the whole team, each player meets one a quarter as often. The team mates also shoot its vent. It stops being a threat.
- The draft rule keeps each player's load close to solo: kills each 179 / 173 / 160 against 171, breaker hits each 1.2 against 1.18.
- It is 15 to 20 points easier than solo for 2 and 3 players. That is the revive. I left it in. Playing with a friend should feel a little safer.
- "+1.0, +1.0, +0.75" scores closer but is not smooth: 3 players get 5 breakers and fare worst. Whole numbers per player are easier to explain.
- "+1.2, +0.75, +1.0" has the smallest gap. It gets steadily harder with each player. Keep it as the "hard" setting.

**Frank limit.** In this simulator two players never shoot the same body by mistake, and they never block each other. Real teams do.
So the true count factor lies between the study's 0.6 and this 1.0. Start the playtest at 1.0 with breakers per player. If teams lose more than solo players, step the count down to 0.8 first. Do not touch body health.

### 4.3 The 200 cap

| Tier | Players | Hold with the 200 cap | Hold without | Most alive with / without |
|---|---|---|---|---|
| 1 | 2 | 88% | 89% | 160 / 160 |
| 1 | 3 | 87% | 88% | 200 / 240 |
| 1 | 4 | 69% | 43% | 200 / 320 |
| 3 | 2 | 90% | 92% | 160 / 160 |
| 3 | 3 | 93% | 93% | 200 / 240 |
| 3 | 4 | 77% | 57% | 200 / 320 |

- With 4 players the cap makes the siege easier. Without it the draft rule is too hard for four.
- So the 4-player numbers depend on a technical limit. If the limit rises, lower the 4-player count factor to about +0.8.

### 4.4 One player down, one player far away

On-step players. 200 runs a row. "Down" = one player is out for good at 60% of the thaw (dead and not revived, or dropped out).
"Far" = one player is 40 m from the fire for the whole siege: his 20 hunters and his breaker follow him, he cannot help at the fire and nobody can revive him.

| Case | Tier 1 hold: 2 / 3 / 4 players | Tier 3 hold: 2 / 3 / 4 |
|---|---|---|
| all at the fire | 88% / 87% / 69% | 90% / 93% / 77% |
| one down, siege stays sized for all | 0% / 0% / 0% | 0% / 0% / 0% |
| one down, the waves to come shrink to the players left | 36% / 61% / 51% | 47% / 73% / 60% |
| one far, counted | 48% / 38% / 22% | 55% / 42% / 29% |
| one far, not counted | 99% / 98% / 91% | 100% / 98% / 95% |

- **A player out for good, siege not resized: always lost.** The cliff again. The others face far more bodies and breakers than their share.
- **If the waves still to come shrink, the siege is winnable again.** It is not back to normal: the bodies and breakers already alive stay. Two players suffer most (the one left is solo, with no revive).
- **A far player who is counted costs the team half its hold rate or more.** The fire gets a full extra player's share and he is not there to shoot it.
- **A far player who is not counted makes it too easy:** the siege is smaller and he still pulls 20 hunters away. That is a small exploit ("one of us runs circles in the snow"). It costs a gun at the fire.
- The fire itself was never the first thing to fall while a player stood by it. "Fire out" was 0% in every row. See section 7.

Rules that follow (draft):

1. Count the players within about 60 m of the fire. Not the players in the world.
2. Re-count at every pulse. The next wave and the next breaker use the new count. Bodies alive stay.
3. A downed player still counts for 20 s. After that he does not. This stops "die on purpose to shrink the wave".
4. A far player's 20 hunters go back to the fire when he is no longer counted. That closes the "runs circles" exploit.
5. Rewards use the lower of the count at the start and at the end, so leaving early cannot be farmed.
6. Revive: 2.5 s, plus 1.5 s for each earlier fall of that player (Path of Exile 2's rule).

## 5. Mixed strength

"Tier-4 player" = G3 gun (29 damage), A1 armour (60 armour, 125 health). "Tier-1 player" = G1 rifle (10 damage), no armour.
The siege is sized for two players wherever two are counted. 300 runs a row.

### 5.1 First, tier 1 alone: what kit holds it

| Kit worth on a crowd | Hold, two breakers (fact) | Hold, one breaker | Hold, no breakers | Kills | Breakers killed (of two) |
|---|---|---|---|---|---|
| x1 (plain rifle) | 0% | 0% | 0% | 70 | 42% |
| x2 | 1% | 42% | 83% | 119 | 47% |
| x3 | 26% | 92% | 99% | 154 | 67% |
| x4 (reference) | 70% | 97% | 100% | 171 | 72% |
| x5 | 90% | | 100% | 182 | 79% |

- A plain rifle never holds today's tier 1. This agrees with `weapon-rifle-sim-results.md`.
- Kit x3 with two breakers holds 26%. The modsim said "falls 2 runs of 3" for its best builds. The two models agree.
- The swarm alone is beaten by a kit worth 2. With the two breakers it takes a kit worth 4.
- A kit worth 4 is more than the best rifle build in the modsim (x3.2). So walls, the launcher or a second weapon must carry the rest.
- **Or the first sieges get one breaker, not two.** Then a kit worth 3 holds 92%, and a kit worth 2 holds 42%. The second breaker is the single biggest step in tier 1.
- The "one breaker" column is a 300-run probe, not part of the saved run.

### 5.2 The cases

| Siege | Case | Hold | Guest: share of kills | Guest: downs | Host: kills | Host: downs | Breaker time to kill, s |
|---|---|---|---|---|---|---|---|
| T1 | tier-1 player alone | 70% | | 0.30 | 171 | | 8.5 |
| T1 | two tier-1 players | 88% | 55% | 0.18 | 161 | 0.18 | 7.7 |
| T1 | tier-4 guest, no scaling | 100% | 75% | 0.00 | 103 | 0.00 | 3.8 |
| T1 | tier-4 guest, lend-down (tier-1 loadout) | 88% | 55% | 0.18 | 161 | 0.18 | 7.7 |
| T1 | tier-4 guest, lend-down gun only (keeps his armour) | 95% | 55% | 0.07 | 161 | 0.17 | 7.7 |
| T1 | tier-4 player alone | 100% | | 0.00 | 221 | | 2.7 |
| T4 | tier-4 player alone | 97% | | 0.03 | 196 | | 6.7 |
| T4 | two tier-4 players | 100% | 56% | 0.00 | 176 | 0.01 | 6.0 |
| T4 | tier-1 guest, counted | 53% | 28% | 0.91 | 229 | 0.58 | 8.7 |
| T4 | tier-1 guest, not counted | 100% | 28% | 0.00 | 146 | 0.00 | 5.1 |
| T4 | tier-1 guest with a lent tier-4 gun, counted | 99% | 56% | 0.10 | 175 | 0.02 | 6.0 |
| T4 | tier-1 player alone | 0% | | 1.00 | 78 | | 11.6 |

- **Tier-4 guest in tier 1:** trivial. Hold 100%. He makes 75% of the kills. A body dies in 2 shots. The breaker dies in 3.8 s.
- **Tier-1 guest in tier 4, counted:** deadly. Hold falls from 97% to 53%. He needs 8 shots a body. He dies to 5 bites or 2 breaker hits. He falls 0.9 times a siege and the host 0.6 times.
- **Tier-1 guest in tier 4, not counted:** a free ride. Hold 100%, and he still makes 28% of the kills.

### 5.3 Options and my pick

| Option | Tier-4 guest in tier 1 | Tier-1 guest in tier 4 | Pro | Con |
|---|---|---|---|---|
| A. No scaling, no help | trivial (100%) | deadly (53%) | simplest, the world is honest | the weak player is bored in one case and a burden in the other |
| B. Scale the world to the players | fair | fair | always playable | removes the meaning of height; two players would see different numbers for one enemy; the study says no |
| C. No scaling + optional lend-down + gun lending + rewards per player | 88% if he chooses it | 99% with a lent gun | the world stays honest; the fix is a physical act between friends | needs a spare gun and a bench rule |

**Recommendation: C.**

1. **The place never scales to gear.** Tier 1 stays tier 1.
2. **Head count does scale the siege** (section 4), for anyone near the fire. A weak guest is a full head. That is why he must be armed.
3. **Lend-down is a choice.** The strong guest may take a tier-matched loadout from the host's bench. Then he earns full tier-1 rewards. If he keeps his own gear, rule 4 applies.
4. **Rewards per player.** Each player's salvage is his own. A player above the place's band gets 25% less per tier, floor 10% (the study's rule 7). A tier-4 player in tier 1 is two tiers outside his band: half salvage. The weak player is never taxed.
5. **Guns can be handed over.** A lent tier-4 gun makes the tier-1 guest useful at once (hold 99%; he still dies in 5 bites). The parts and materials for his own gun stay behind the tier. He gets a look, not a skip.
6. **Lend-down must be the whole loadout.** Gun only, keeping the armour, is 95% hold. That is close to trivial again.

## 6. The simulation

### 6.1 What was run

| Item | Value |
|---|---|
| Model | `tools/balance/tiersim/tiersim.py`. Its own small model. It does not import or change modsim. Aim, eye, vent and dodge numbers are the modsim's "s60". |
| One run | one siege: 180 s thaw plus 10 s to get out, in steps of 0.1 s |
| Bodies | each has one number, the distance to its target (a player or the fire). 20 hunt each player, topped up every second from the bodies nearest the fire. 5 bite at once. |
| Player | shoots the nearest body he can see, reloads, restocks after 315 rounds (4 s), heals after 3 s unhurt. An open vent comes first. |
| Breaker | walks in, winds up 2.4 s (vent open), charges. Half the charges are dodged: then it crashes, 2.5 s with the vent open. A hit knocks the player down for 2.6 s. |
| Lost when | every player is down at once (solo: the first fall), or the fire is out before the thaw ends |
| Command | `python run_tiers.py` in `tools/balance/tiersim/` |
| Size | 438 rows, 109,500 runs, 746 s (12.4 minutes) on this PC. Under the 25 minute limit. |
| Runs per row | ladder 300, gun steps 300, armour 300, kit 300, co-op formulas 150, cap 200, stress 200, mixed 300, sensitivity 300 |
| Error | at 300 runs a hold rate near 50% is good to about plus or minus 6 points. At 150 runs, 8 points. |

### 6.2 The ladder: tier x gun step x players

Co-op uses the draft rule of section 4.1. Hold rates. 300 runs a cell.
The full ladder (72 rows: kills, bites, breaker hits, downs, reload share, rounds, breaker time to kill, most alive) is in `tools/balance/tiersim/out/tables.md`.

| Tier | behind: 1 / 2 / 3 / 4 players | on step: 1 / 2 / 3 / 4 | ahead: 1 / 2 / 3 / 4 |
|---|---|---|---|
| 1 | 0% / 0% / 0% / 0% | 70% / 88% / 87% / 69% | 100% / 100% / 100% / 100% |
| 2 | 14% / 30% / 7% / 1% | 97% / 100% / 100% / 100% | 100% / 100% / 100% / 100% |
| 3 | 0% / 0% / 0% / 0% | 76% / 90% / 93% / 77% | 100% / 100% / 100% / 100% |
| 4 | 24% / 37% / 12% / 4% | 97% / 100% / 100% / 100% | 100% / 100% / 100% / 100% |
| 5 | 1% / 0% / 0% / 0% | 76% / 93% / 96% / 81% | 100% / 100% / 100% / 100% |
| 6 | 24% / 35% / 12% / 3% | 97% / 100% / 100% / 100% | 100% / 100% / 100% / 100% |

Tier 1, on step, in detail:

| Players | Hold | Kills each | Bites on each, per min | Breaker hits each | Downs each | Reloading | Rounds each | Breakers killed | Breaker time to kill, s | Most alive |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 70% | 171 | 0.9 | 1.18 | 0.30 | 16% | 636 | 72% | 8.5 | 79 |
| 2 | 88% | 178 | 0.6 | 1.16 | 0.18 | 14% | 583 | 90% | 7.7 | 160 |
| 3 | 87% | 173 | 0.9 | 1.14 | 0.24 | 14% | 576 | 91% | 7.7 | 200 |
| 4 | 69% | 161 | 1.3 | 1.17 | 0.49 | 14% | 562 | 88% | 7.7 | 200 |

- Solo and co-op saw the same way. The teeth are the gun steps.
- On step in the odd tiers the load per player is close to solo: kills each, bites a minute and breaker hits each.
- In the even tiers, after the find, a team holds every time. Before the find a team of 3 or 4 does worse than a solo player.
- Tiers 1, 3 and 5 give the same numbers on step, and so do 2, 4 and 6. That is by design: the steps put the player back where he was.
- Reloading is 14 to 16% everywhere. It does not move with tier or team size.
- Rounds used: 520 to 640 a player. The 315 carried are gone by about half-way. Everyone restocks once.

### 6.3 Sensitivity

Tier 1 and tier 3, solo, on step. Each number at 0.8 and at 1.2 of its default, unless the label gives two values. Hold at low / base / high. Sorted by the biggest swing.
The base here is 68% at tier 1 (its own 300 seeds). All 27 rows are in `out/tables.md`.

| Number | Tier 1: low / base / high | Swing | Tier 3: low / base / high | Swing |
|---|---|---|---|---|
| swarm speed | 99% / 68% / 25% | 74 pts | 100% / 76% / 36% | 63 pts |
| kit worth on a crowd (x3 / x5) | 26% / 68% / 90% | 64 pts | 42% / 76% / 94% | 52 pts |
| gun damage | 22% / 68% / 75% | 54 pts | 38% / 76% / 82% | 44 pts |
| swarm count | 91% / 68% / 41% | 50 pts | 93% / 76% / 56% | 37 pts |
| breakers in the siege (1 / 3) | 97% / 68% / 50% | 47 pts | 98% / 76% / 62% | 36 pts |
| aim (on target 0.48 / 0.72) | 47% / 68% / 93% | 46 pts | 58% / 76% / 95% | 37 pts |
| swarm health | 70% / 68% / 30% | 40 pts | 76% / 76% / 45% | 31 pts |
| player health | 59% / 68% / 76% | 17 pts | 68% / 76% / 86% | 18 pts |
| gun rate | 57% / 68% / 72% | 15 pts | 70% / 76% / 79% | 9 pts |
| swarm bite | 75% / 68% / 62% | 13 pts | 86% / 76% / 72% | 14 pts |
| breaker health | 79% / 68% / 65% | 14 pts | 84% / 76% / 73% | 10 pts |
| chain reach | 61% / 68% / 72% | 12 pts | 71% / 76% / 83% | 12 pts |

Under 10 points each: knock-down time, share of bites that land, vent share, eye hits, breaker hit, dodge chance, bite tickets, magazine, reload time, most alive, hunt tickets, body shove, health regen, wind-up time, crash time.

**The five that move the outcome most:**

1. **Swarm speed** (74 points for plus or minus 20%).
2. **The kit's worth on a crowd** (64 points between x3 and x5). This is mods, walls and blasts.
3. **Gun damage** (54 points).
4. **Swarm count** (50 points).
5. **The number of breakers** (47 points between 1 and 3).

Notes:

- Speed is first because a slower swarm is shot for longer on the way in. In the game the player also walks at 2.5 m/s, so speed above 2.5 also removes the option to back away. Treat speed as the most dangerous slider to touch.
- Gun damage and swarm health are step-shaped. +20% damage (12) does not change shots to kill (still 4). -20% (8) is a fifth shot. The swing is one-sided.
- Aim is sixth (46 points). A good player and a poor one live in different games. That is skill, and it is fine.
- Bite, breaker hit, health regen, magazine and reload move little. They are safe sliders for feel.
- Hunt and bite tickets move little in this range. They can be set for feel.

## 7. What the simulator cannot judge

| Thing | Why | Effect on the numbers |
|---|---|---|
| Fun | it counts outcomes, not feelings | none of this says the sawtooth feels good |
| Movement | a real player can back away, circle and dive; here it is one number (half the bites land) | real hold rates are probably higher for a player who moves well |
| Walls and the fort | no walls, no gaps, no gnawing time | the fire was never the first to fall here; in the game it may be |
| The kit | mods, launcher, axe and walls are one number, "worth 4 on a crowd" | the whole ladder is anchored on that number; with a kit worth 3, on-step hold at tier 1 is 26% |
| Team waste | two players never shoot the same body, never block each other | co-op is too efficient here; the true count factor is under 1.0 |
| Breaker dodging | a coin flip (half dodged) | the breaker is the main killer at tier 1; its real dodge rate decides tier 1 |
| Aim under stress, cold, darkness, ammo carried up a mountain | not modelled | |
| New enemy roles | not modelled | the tier table is for swarm and breaker only |
| Bosses and giants | none exists | boss hp x players is the study's value, untested |
| Rewards and the economy | not modelled | the 25% per tier cut is the study's value, untested |
| The 200 cap | read as a hard limit | 4-player results depend on it |

## 8. Six questions for the director, with my recommended answer

| # | Question | My answer |
|---|---|---|
| 1 | Enemy health grows about x1.3 a tier (40 to 140 over six tiers), not x1.5? | **Yes.** At x1.5 a tier without a new gun is a wall. At x1.3 it is a struggle, and a new gun is still a clear jump. |
| 2 | One big find per tier: a gun step (x1.7 damage) in tiers 2, 4, 6 and an armour step in tiers 3, 5? | **Yes.** It gives two sawtooths out of phase. Offence decides the siege, armour forgives mistakes. |
| 3 | Is tier 1 meant to be held only with a full kit (worth four rifles on a crowd), about 7 sieges in 10? Or should a rifle with good mods be enough? | **Keep the swarm as decided. Send one breaker, not two, in the first sieges.** The second breaker is what kills the solo player (26% against 92% with a kit worth 3). Make it the first thing the player's own risk dial adds. |
| 4 | Co-op: each player brings a full siege (count and breakers x players, breaker health +75% each, body health and damage never change)? | **Yes as the first playtest value, with count ready to drop to +0.8.** The simulator's teams are too tidy. Body health must stay fixed whatever happens. |
| 5 | Who is counted: only players near the fire, re-counted at every pulse, a fallen player uncounted after 20 s? | **Yes.** Without it one dead or absent friend loses the siege for everyone (0% hold). |
| 6 | Mixed strength: no world scaling, optional lend-down of the whole loadout, guns may be handed to a weak friend, rewards per player with a cut for the over-geared? | **Yes.** It is the only option that keeps "higher = more dangerous" true. |

## 9. Files

| File | What |
|---|---|
| `tools/balance/tiersim/tiers_draft1.json` | the final table: tiers, gun steps, armour steps, tickets, co-op rule, every simulator number. All slider defaults. |
| `tools/balance/tiersim/tiersim.py` | the model: one siege |
| `tools/balance/tiersim/engine.py` | many rows on all cores |
| `tools/balance/tiersim/run_tiers.py` | the one command; `--quick` = a third of the runs (about 4 minutes); `--tables` rebuilds the tables |
| `tools/balance/tiersim/out/results.json`, `out/tables.md` | the saved runs and every full table |

To try a number: change it in `tiers_draft1.json`, then run `python run_tiers.py --quick`.
