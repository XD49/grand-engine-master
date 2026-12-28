# Automatic rifle: simulator results

Lead request, 12-19. Offline simulator only (`tools/balance/modsim/`). No game code was changed.
All numbers are for a player who stands still and aims at 60% skill, unless a line says otherwise.

## 1. Short answer

- **Start the rifle at 10 damage, 10 shots a second, 45-round magazine, 2.0 s reload, 315 rounds carried (7 magazines).** This is the Helldivers 2 baseline shape.
- Plain, it holds the old 120-swarm siege every run. Plain, it does **not** hold the siege the director played. It falls at about 86% of the thaw.
- With its best mod builds it holds the played swarm every run. With the breakers added it still falls in 2 runs of 3. That is the tense part.
- It fires 4.5 s, then reloads 2.0 s. In the played siege it spends 23% of the fight reloading plain, 18% with its best builds.
- Its strongest build is x3.2 of plain. That is under the pistol's x4.0. No runaway.
- **No weapon holds the played siege plain.** Not the pistol, the launcher, the axe or any of the 36 rifles. The last 25 seconds send 182 swarm, about 7 a second. The best plain rifle kills under 3 a second.
- One rifle in the grid has a runaway build: 14 damage, 12 a second, 30 rounds, 2.5 s reload reaches x5.05.
- Rounds: 300 carried is not enough for the played siege. The plain rifle needs about 820. The best builds need about 520.

Three warnings, in order of weight:

1. The rifle outclasses the pistol everywhere. Plain rifle = about 1.7 to 2.4 times the plain pistol. With mods it kills 9.2 a second on clumps; the best pistol build kills 5.5.
2. In the siege scene today a swarm body dies from **two body hits of any damage** (`SwarmRig.hits = 2`). Damage 7, 10 and 14 would feel the same there. The breakpoints below only exist once swarm health and gun damage are wired together.
3. The breaker result rests on two guesses of mine (half the charges miss a player who cannot step aside; a quarter of bullets on its body find the vent). Read the "with breakers" columns as a rough guide.

## 2. What was run

| item | value |
|---|---|
| Rules | Draft 1: one burst blast per enemy per pull, plain axe hits its whole arc, axe damage 30, bounce 0.55, fixed mod order |
| New rule | Limit by kind: pierce and bounce are bullet mods, not allowed on the launcher. The sim did not have it. It is now in `draft2.json` (`not_on`). |
| Rifle | Runs the pistol's code: one bullet a shot, the same five mods, six slots. Automatic fire aims 25% wider than a pistol shot (my guess). |
| Grid | damage 7 / 10 / 14, rate 8 / 10 / 12 a second, magazine 30 / 45, reload 2.0 / 2.5 s = 36 rifles |
| Carried | 300 rounds for a 30 magazine (10 magazines), 315 for a 45 magazine (7 magazines) |
| Ammo in the run | Never runs out (an ammo box at hand, as in the played scene). The sim only notes the second the carried rounds are gone. |
| Builds | Every build of 0 to 6 mods on every rifle (12,096), 2 runs each. Then per rifle the plain gun, the 8 best siege builds and the 8 strongest builds again: 12 runs at 60% skill, 10 at 90%. |
| Scenarios | The five old ones (S1 ring, S2 clumps, S3 line, S4 big enemy, S5 the 120 siege), plus the played siege with breakers (T1) and without (T1s) |
| Command | `python run_rifle.py` (about 15 minutes). Tables: `tools/balance/modsim/out/rifle_tables.md`. |

## 3. The played siege: the numbers found

Branch `origin/survival/siege-join`, commit `26b4e86d` (12-19).
`SiegeRules.cs` holds no numbers. They are the defaults in `Swarm/SwarmSleeper.cs`, `Swarm/SwarmBreaker.cs`, `Swarm/SwarmRig.cs` and `Swarm/SwarmLife.cs`.
The scene file `Loop/Siege/Scenes/Survival_SiegePlay.unity` stores the same values for both sleepers.
If the director moved the Alt+T sliders while playing, his siege was different from this.

| what | value | where |
|---|---|---|
| Thaw length | 180 s at full warmth | SwarmSleeper `thawS` |
| Pulses start | at 8% thaw | `pulseFrom` 0.08 |
| Time between pulses | 22 s at the start, 3.5 s at the end | `firstEveryS`, `lastEveryS`, `pulsePow` 1.5 |
| Wave size | 4 at the start, 40 at the end | `wave` (4, 40), `wavePow` 1.5 |
| Groups | at most 12 in a group, from up to 4 sides, clumps and lines by turns | `groupMax`, `sidesMax` |
| Most alive | 200 | `maxAlive` |
| Most spawned | 600 | `totalMax` |
| Spawn distance | 40 to 55 m from the sleeper | `spawnM` |
| Breakers | from 50% thaw, one every 4 pulses, at most 2 alive | `breakerFrom`, `breakerEvery`, `breakersMax` |
| Breaker health | 100 | SwarmBreaker `hp` |
| Breaker armour | the shell takes 8% of any hit; the vent takes all, and is open only in the wind-up | `armourX` 0.08 |
| Breaker round | walks 2.2 m/s, winds up 2.4 s at 20 m, charges at 12 m/s, hit = 45, rests 2.2 s | `walkMs`, `windS`, `chargeFromM`, `chargeMs`, `hurt`, `recoverS` |
| Swarm speed | 4.2 to 5.4 m/s, one speed per group | SwarmRig `speedMs` |
| Swarm health | 2 body hits, an eye hit always kills | SwarmRig `hits` |
| Swarm bite | 7 every 1.1 s, it stays and keeps biting | SwarmLife `biteHurt`, `biteEveryS` |

How the sim plays it. The swarm has 20 health, as the Lead set. The fire is at full warmth the whole time. The waves stop at thaw 100% (the core is taken). The run goes on to 210 s.

| pulse | at s | thaw % | swarm in the wave | breaker | swarm so far |
|---|---|---|---|---|---|
| 1 | 14 | 8 | 4 |  | 4 |
| 2 | 36 | 20 | 6 |  | 10 |
| 3 | 58 | 32 | 9 |  | 19 |
| 4 | 77 | 43 | 12 |  | 31 |
| 5 | 95 | 53 | 16 |  | 47 |
| 6 | 110 | 61 | 20 |  | 67 |
| 7 | 124 | 69 | 23 |  | 90 |
| 8 | 136 | 76 | 27 | yes | 117 |
| 9 | 147 | 81 | 30 |  | 147 |
| 10 | 155 | 86 | 32 |  | 179 |
| 11 | 163 | 90 | 35 |  | 214 |
| 12 | 169 | 94 | 37 | yes | 251 |
| 13 | 174 | 97 | 38 |  | 289 |
| 14 | 179 | 99 | 40 |  | 329 |

14 pulses, 329 swarm, 2 breakers. 600 is never reached. The recommended plain rifle sees at most 141 alive at once, so the 200 cap does not bite either.
Half of all the swarm comes in the last 25 seconds. The last five waves are 4 to 8 seconds apart and 32 to 40 strong.

"Held" below = the player never went down in any run. "First fall" = the mean second of the first fall, and the thaw % at that second. A run with no fall counts as 210 s, so a mean past 180 s means some runs were held.

## 4. Breakpoints (swarm 20 health)

| damage | body hits to kill | hits to kill with a burst slotted (x0.8) | hits to kill after a pierce (x0.8) | hits to kill after a bounce (x0.55) | with one eye hit (x2) |
|---|---|---|---|---|---|
| 7 | 3 | 4 | 4 | 6 | 2 |
| 10 | 2 | 3 | 3 | 4 | 1 |
| 14 | 2 | 2 | 2 | 3 | 1 |

- 10 and 14 both kill in 2 shots plain. Plain, 14 buys nothing against the swarm. The sim shows it: their plain numbers match.
- 10 sits exactly on the line. Any mod that cuts the hit pushes it to 3 shots. A single burst mod makes the 10-damage rifle **weaker** on a spread-out ring (x0.82 of plain).
- 14 keeps the 2-shot kill through one burst or one pierce. So mods pay more on 14. That is why the 14 rifles have the strongest builds.
- 7 needs 3 rounds a body where the others need 2. It never holds.

## 5. Plain rifles

Reload share (trigger held) = reload / (magazine time + reload). Reload share (siege) = measured in the played siege.

| dmg | rate | mag | reload s | shots to kill | reload share, trigger held % | reload share, siege % | kills/s clumps (S2) | kills/s 120 siege (S5) | 120 siege: fell % of runs | kills/s played siege | played siege, swarm alone: first fall | with breakers: first fall | rounds used | carried | carried gone at s (thaw %) | 90% skill, swarm alone: first fall |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 7 | 8 | 30 | 2.0 | 3 | 35 | 31 | 1.61 | 1.05 | 100 | 1.28 | 119 s (66%) | 120 s (67%) | 732 | 300 | 124 (69%) | 129 s (72%) |
| 7 | 8 | 30 | 2.5 | 3 | 40 | 35 | 1.38 | 0.98 | 100 | 1.20 | 117 s (65%) | 116 s (65%) | 689 | 300 | 126 (70%) | 125 s (69%) |
| 7 | 8 | 45 | 2.0 | 3 | 26 | 21 | 1.79 | 1.24 | 100 | 1.41 | 121 s (67%) | 123 s (69%) | 812 | 315 | 122 (68%) | 134 s (74%) |
| 7 | 8 | 45 | 2.5 | 3 | 31 | 25 | 1.70 | 1.13 | 100 | 1.34 | 117 s (65%) | 121 s (67%) | 767 | 315 | 125 (69%) | 136 s (75%) |
| 7 | 10 | 30 | 2.0 | 3 | 40 | 35 | 1.85 | 1.26 | 100 | 1.43 | 120 s (67%) | 127 s (71%) | 819 | 300 | 118 (66%) | 136 s (75%) |
| 7 | 10 | 30 | 2.5 | 3 | 45 | 40 | 1.66 | 1.13 | 100 | 1.30 | 121 s (67%) | 122 s (68%) | 768 | 300 | 121 (67%) | 133 s (74%) |
| 7 | 10 | 45 | 2.0 | 3 | 31 | 24 | 2.18 | 1.43 | 100 | 1.64 | 134 s (75%) | 138 s (77%) | 911 | 315 | 118 (66%) | 150 s (83%) |
| 7 | 10 | 45 | 2.5 | 3 | 36 | 29 | 2.01 | 1.29 | 100 | 1.57 | 130 s (72%) | 134 s (75%) | 861 | 315 | 121 (67%) | 150 s (83%) |
| 7 | 12 | 30 | 2.0 | 3 | 44 | 39 | 2.03 | 1.37 | 100 | 1.56 | 128 s (71%) | 133 s (74%) | 891 | 300 | 115 (64%) | 149 s (83%) |
| 7 | 12 | 30 | 2.5 | 3 | 50 | 44 | 1.83 | 1.21 | 100 | 1.45 | 121 s (67%) | 127 s (71%) | 813 | 300 | 119 (66%) | 140 s (78%) |
| 7 | 12 | 45 | 2.0 | 3 | 35 | 28 | 2.42 | 1.57 | 75 | 1.83 | 145 s (80%) | 145 s (81%) | 986 | 315 | 116 (64%) | 159 s (89%) |
| 7 | 12 | 45 | 2.5 | 3 | 40 | 33 | 2.43 | 1.43 | 100 | 1.74 | 138 s (77%) | 143 s (79%) | 926 | 315 | 118 (65%) | 155 s (86%) |
| 10 | 8 | 30 | 2.0 | 2 | 35 | 29 | 2.35 | 1.56 | 92 | 1.83 | 143 s (79%) | 143 s (79%) | 664 | 300 | 136 (76%) | 157 s (87%) |
| 10 | 8 | 30 | 2.5 | 2 | 40 | 33 | 2.34 | 1.41 | 100 | 1.69 | 139 s (77%) | 141 s (78%) | 635 | 300 | 136 (76%) | 153 s (85%) |
| 10 | 8 | 45 | 2.0 | 2 | 26 | 20 | 2.75 | 1.65 | 33 | 1.97 | 142 s (79%) | 149 s (83%) | 723 | 315 | 136 (75%) | 161 s (89%) |
| 10 | 8 | 45 | 2.5 | 2 | 31 | 23 | 2.42 | 1.55 | 75 | 1.89 | 133 s (74%) | 137 s (76%) | 696 | 315 | 136 (76%) | 161 s (89%) |
| 10 | 10 | 30 | 2.0 | 2 | 40 | 33 | 2.55 | 1.67 | 17 | 2.00 | 150 s (83%) | 151 s (84%) | 732 | 300 | 131 (73%) | 163 s (91%) |
| 10 | 10 | 30 | 2.5 | 2 | 45 | 39 | 2.38 | 1.55 | 83 | 1.87 | 142 s (79%) | 144 s (80%) | 697 | 300 | 133 (74%) | 160 s (89%) |
| **10** | **10** | **45** | **2.0** | 2 | 31 | 23 | 3.30 | 1.74 | 0 | 2.30 | 158 s (88%) | 155 s (86%) | 818 | 315 | 131 (73%) | 172 s (95%) |
| 10 | 10 | 45 | 2.5 | 2 | 36 | 28 | 3.30 | 1.69 | 0 | 2.13 | 156 s (87%) | 151 s (84%) | 784 | 315 | 130 (72%) | 165 s (92%) |
| 10 | 12 | 30 | 2.0 | 2 | 44 | 37 | 2.64 | 1.71 | 17 | 2.20 | 152 s (84%) | 153 s (85%) | 799 | 300 | 128 (71%) | 169 s (94%) |
| 10 | 12 | 30 | 2.5 | 2 | 50 | 42 | 2.39 | 1.63 | 50 | 2.03 | 148 s (82%) | 148 s (82%) | 733 | 300 | 131 (73%) | 164 s (91%) |
| 10 | 12 | 45 | 2.0 | 2 | 35 | 27 | 3.83 | 1.80 | 0 | 2.60 | 164 s (91%) | 157 s (87%) | 894 | 315 | 128 (71%) | 175 s (97%) |
| 10 | 12 | 45 | 2.5 | 2 | 40 | 31 | 3.78 | 1.77 | 0 | 2.42 | 161 s (90%) | 157 s (87%) | 848 | 315 | 128 (71%) | 173 s (96%) |
| 14 | 8 | 30 | 2.0 | 2 | 35 | 28 | 2.33 | 1.60 | 17 | 1.85 | 140 s (78%) | 149 s (83%) | 669 | 300 | 135 (75%) | 155 s (86%) |
| 14 | 8 | 30 | 2.5 | 2 | 40 | 33 | 2.34 | 1.45 | 67 | 1.74 | 140 s (78%) | 138 s (77%) | 632 | 300 | 137 (76%) | 152 s (85%) |
| 14 | 8 | 45 | 2.0 | 2 | 26 | 20 | 2.86 | 1.69 | 0 | 2.05 | 142 s (79%) | 144 s (80%) | 728 | 315 | 135 (75%) | 165 s (92%) |
| 14 | 8 | 45 | 2.5 | 2 | 31 | 24 | 2.42 | 1.62 | 8 | 1.98 | 140 s (78%) | 140 s (78%) | 702 | 315 | 136 (76%) | 156 s (87%) |
| 14 | 10 | 30 | 2.0 | 2 | 40 | 34 | 2.52 | 1.70 | 0 | 2.09 | 149 s (83%) | 151 s (84%) | 741 | 300 | 131 (73%) | 166 s (92%) |
| 14 | 10 | 30 | 2.5 | 2 | 45 | 38 | 2.41 | 1.59 | 33 | 1.95 | 143 s (79%) | 146 s (81%) | 697 | 300 | 133 (74%) | 162 s (90%) |
| 14 | 10 | 45 | 2.0 | 2 | 31 | 23 | 3.34 | 1.79 | 0 | 2.41 | 158 s (88%) | 154 s (86%) | 816 | 315 | 132 (73%) | 169 s (94%) |
| 14 | 10 | 45 | 2.5 | 2 | 36 | 28 | 3.26 | 1.73 | 0 | 2.27 | 149 s (83%) | 151 s (84%) | 780 | 315 | 132 (73%) | 165 s (92%) |
| 14 | 12 | 30 | 2.0 | 2 | 44 | 37 | 2.59 | 1.76 | 0 | 2.30 | 153 s (85%) | 153 s (85%) | 806 | 300 | 128 (71%) | 169 s (94%) |
| 14 | 12 | 30 | 2.5 | 2 | 50 | 42 | 2.42 | 1.68 | 0 | 2.09 | 144 s (80%) | 150 s (83%) | 739 | 300 | 130 (72%) | 165 s (92%) |
| 14 | 12 | 45 | 2.0 | 2 | 35 | 27 | 3.78 | 1.84 | 0 | 2.68 | 164 s (91%) | 157 s (87%) | 881 | 315 | 129 (72%) | 175 s (97%) |
| 14 | 12 | 45 | 2.5 | 2 | 40 | 32 | 3.76 | 1.80 | 0 | 2.48 | 161 s (89%) | 157 s (87%) | 837 | 315 | 129 (72%) | 172 s (96%) |

Every plain rifle falls in every run of the played siege, at both skill levels. The table shows how late.

What the grid says:

- **Magazine 45 against 30** is the biggest lever. It cuts the reload share by about 10 points and adds 10 to 30% kills a second.
- **Reload 2.5 against 2.0** costs about 5 points of reload share and brings the fall 0 to 12 seconds earlier.
- **Rate** adds kills but also reloads. At 12 a second a 30 magazine is empty in 2.5 s: 37 to 44% of the fight is reloading. That is not "shooting almost non-stop".
- **Damage 7** falls at 65 to 81% of the thaw and uses 690 to 990 rounds. Damage 10 and 14 fall at 76 to 87% and use 630 to 890.
- The 30-magazine rifles reload a third or more of the time. Only 45 at 8 or 10 a second gets near a quarter or less.

## 6. Each rifle with its best 3 builds on the played siege

Best = falls in the fewest runs over both sieges, then falls latest. x plain = kills a second / the same rifle plain. Best x = the build's highest x plain on the five old scenarios (the measure behind "pistol x4.0").
Sp = spread, Pi = pierce, Bo = bounce, Bu = burst, Ar = bigger area. The number is the copies.

| rifle dmg/rate/mag/reload | build | kills/s, played siege | x plain | reload share % | swarm alone | with breakers | breakers killed | rounds used | of carried | carried gone at s | kills per round | best x (where) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 7/8/30/2.0 | plain | 1.28 | 1.00 | 31 | 119 s (66%), 100% of runs | 120 s (67%), 100% of runs | 0.9 of 2 | 732 | x2.4 | 124 | 0.25 | - |
| 7/8/30/2.0 | Pi2 Bo3 Bu | 3.24 | 2.54 | 25 | 184 s (100%), 100% of runs | 158 s (88%), 100% of runs | 1.6 of 2 | 499 | x1.7 | 162 | 0.66 | x3.89 (S2) |
| 7/8/30/2.0 | Sp Pi2 Bo Bu | 3.15 | 2.47 | 26 | 183 s (100%), 100% of runs | 158 s (88%), 100% of runs | 1.6 of 2 | 513 | x1.7 | 160 | 0.64 | x3.83 (S2) |
| 7/8/30/2.0 | Sp Pi2 Bo2 Bu | 3.28 | 2.57 | 25 | 183 s (100%), 100% of runs | 157 s (87%), 100% of runs | 1.7 of 2 | 495 | x1.7 | 162 | 0.67 | x4.06 (S2) |
| 7/8/30/2.5 | plain | 1.20 | 1.00 | 35 | 117 s (65%), 100% of runs | 116 s (65%), 100% of runs | 0.8 of 2 | 689 | x2.3 | 126 | 0.25 | - |
| 7/8/30/2.5 | Sp Pi3 Bo Bu | 3.13 | 2.61 | 29 | 183 s (100%), 100% of runs | 158 s (88%), 100% of runs | 1.8 of 2 | 485 | x1.6 | 162 | 0.68 | x4.60 (S2) |
| 7/8/30/2.5 | Pi3 Bo2 Bu | 3.07 | 2.57 | 30 | 183 s (100%), 100% of runs | 158 s (88%), 100% of runs | 1.7 of 2 | 493 | x1.6 | 163 | 0.67 | x4.53 (S2) |
| 7/8/30/2.5 | Pi2 Bo3 Bu | 3.10 | 2.59 | 30 | 184 s (100%), 100% of runs | 158 s (88%), 100% of runs | 1.3 of 2 | 492 | x1.6 | 164 | 0.67 | x4.54 (S2) |
| 7/8/45/2.0 | plain | 1.41 | 1.00 | 21 | 121 s (67%), 100% of runs | 123 s (69%), 100% of runs | 1.2 of 2 | 812 | x2.6 | 122 | 0.24 | - |
| 7/8/45/2.0 | Sp Pi2 Bo2 Bu | 3.46 | 2.45 | 15 | 190 s (100%), 83% of runs | 160 s (89%), 100% of runs | 2.0 of 2 | 529 | x1.7 | 161 | 0.63 | x3.69 (S2) |
| 7/8/45/2.0 | Sp Pi3 Bo Bu | 3.42 | 2.42 | 15 | 190 s (100%), 83% of runs | 160 s (89%), 100% of runs | 2.0 of 2 | 539 | x1.7 | 159 | 0.61 | x3.60 (S2) |
| 7/8/45/2.0 | Sp Pi Bo3 Bu | 3.42 | 2.42 | 15 | 187 s (100%), 92% of runs | 159 s (88%), 100% of runs | 2.0 of 2 | 538 | x1.7 | 160 | 0.62 | x3.65 (S2) |
| 7/8/45/2.5 | plain | 1.34 | 1.00 | 25 | 117 s (65%), 100% of runs | 121 s (67%), 100% of runs | 1.0 of 2 | 767 | x2.4 | 125 | 0.24 | - |
| 7/8/45/2.5 | Pi3 Bo2 Bu | 3.37 | 2.52 | 19 | 184 s (100%), 92% of runs | 157 s (87%), 100% of runs | 1.7 of 2 | 521 | x1.7 | 163 | 0.63 | x3.67 (S2) |
| 7/8/45/2.5 | Sp Pi2 Bo2 Bu | 3.46 | 2.59 | 18 | 185 s (100%), 100% of runs | 159 s (88%), 100% of runs | 1.9 of 2 | 510 | x1.6 | 163 | 0.65 | x3.78 (S2) |
| 7/8/45/2.5 | Sp Pi3 Bo Bu | 3.39 | 2.54 | 18 | 184 s (100%), 100% of runs | 159 s (88%), 100% of runs | 1.9 of 2 | 526 | x1.7 | 160 | 0.63 | x3.73 (S2) |
| 7/10/30/2.0 | plain | 1.43 | 1.00 | 35 | 120 s (67%), 100% of runs | 127 s (71%), 100% of runs | 1.3 of 2 | 819 | x2.7 | 118 | 0.24 | - |
| 7/10/30/2.0 | Sp Pi3 Bo Bu | 3.44 | 2.41 | 29 | 190 s (100%), 83% of runs | 160 s (89%), 100% of runs | 1.9 of 2 | 535 | x1.8 | 156 | 0.62 | x4.01 (S2) |
| 7/10/30/2.0 | Pi4 Bo Bu | 3.37 | 2.36 | 29 | 188 s (100%), 92% of runs | 161 s (89%), 100% of runs | 1.9 of 2 | 552 | x1.8 | 154 | 0.60 | x3.74 (S2) |
| 7/10/30/2.0 | Sp Pi Bo3 Bu | 3.41 | 2.39 | 29 | 189 s (100%), 92% of runs | 160 s (89%), 100% of runs | 1.9 of 2 | 540 | x1.8 | 156 | 0.61 | x3.95 (S2) |
| 7/10/30/2.5 | plain | 1.30 | 1.00 | 40 | 121 s (67%), 100% of runs | 122 s (68%), 100% of runs | 1.2 of 2 | 768 | x2.6 | 121 | 0.24 | - |
| 7/10/30/2.5 | Pi2 Bo3 Bu | 3.29 | 2.52 | 35 | 185 s (100%), 92% of runs | 159 s (88%), 100% of runs | 1.6 of 2 | 519 | x1.7 | 160 | 0.64 | x4.52 (S2) |
| 7/10/30/2.5 | Pi3 Bo2 Bu | 3.35 | 2.56 | 34 | 185 s (100%), 100% of runs | 160 s (89%), 100% of runs | 1.6 of 2 | 518 | x1.7 | 161 | 0.64 | x4.43 (S2) |
| 7/10/30/2.5 | Sp Pi2 Bo2 Bu | 3.43 | 2.63 | 34 | 184 s (100%), 100% of runs | 160 s (89%), 100% of runs | 1.7 of 2 | 505 | x1.7 | 160 | 0.66 | x4.58 (S2) |
| 7/10/45/2.0 | plain | 1.64 | 1.00 | 24 | 134 s (75%), 100% of runs | 138 s (77%), 100% of runs | 1.4 of 2 | 911 | x2.9 | 118 | 0.24 | - |
| 7/10/45/2.0 | Pi3 Bo Bu | 3.47 | 2.12 | 20 | 201 s (100%), 42% of runs | 162 s (90%), 100% of runs | 1.8 of 2 | 617 | x2.0 | 153 | 0.54 | x3.12 (S2) |
| 7/10/45/2.0 | Pi2 Bo3 Bu | 3.57 | 2.19 | 19 | 201 s (100%), 42% of runs | 161 s (89%), 100% of runs | 2.0 of 2 | 599 | x1.9 | 156 | 0.55 | x3.30 (S2) |
| 7/10/45/2.0 | Sp Pi2 Bo2 Bu | 3.62 | 2.21 | 19 | 201 s (100%), 42% of runs | 160 s (89%), 100% of runs | 1.9 of 2 | 586 | x1.9 | 156 | 0.57 | x3.51 (S2) |
| 7/10/45/2.5 | plain | 1.57 | 1.00 | 29 | 130 s (72%), 100% of runs | 134 s (75%), 100% of runs | 1.3 of 2 | 861 | x2.7 | 121 | 0.24 | - |
| 7/10/45/2.5 | Sp Pi3 Bo Bu | 3.62 | 2.31 | 22 | 192 s (100%), 75% of runs | 161 s (89%), 100% of runs | 2.0 of 2 | 566 | x1.8 | 156 | 0.58 | x3.73 (S2) |
| 7/10/45/2.5 | Sp Pi2 Bo2 Bu | 3.66 | 2.34 | 22 | 192 s (100%), 83% of runs | 164 s (91%), 100% of runs | 2.0 of 2 | 558 | x1.8 | 158 | 0.59 | x4.09 (S3) |
| 7/10/45/2.5 | Pi3 Bo2 Bu | 3.53 | 2.25 | 23 | 192 s (100%), 83% of runs | 163 s (91%), 100% of runs | 1.9 of 2 | 576 | x1.8 | 156 | 0.57 | x3.53 (S2) |
| 7/12/30/2.0 | plain | 1.56 | 1.00 | 39 | 128 s (71%), 100% of runs | 133 s (74%), 100% of runs | 1.5 of 2 | 891 | x3.0 | 115 | 0.24 | - |
| 7/12/30/2.0 | Sp Pi2 Bo2 Bu | 3.63 | 2.32 | 33 | 201 s (100%), 42% of runs | 158 s (88%), 100% of runs | 2.0 of 2 | 562 | x1.9 | 153 | 0.59 | x4.10 (S2) |
| 7/12/30/2.0 | Sp Pi2 Bo Bu | 3.55 | 2.28 | 33 | 201 s (100%), 42% of runs | 158 s (88%), 100% of runs | 2.0 of 2 | 579 | x1.9 | 151 | 0.57 | x4.02 (S2) |
| 7/12/30/2.0 | Pi3 Bo2 Bu | 3.52 | 2.25 | 33 | 199 s (100%), 50% of runs | 158 s (88%), 100% of runs | 1.9 of 2 | 589 | x2.0 | 153 | 0.56 | x3.99 (S2) |
| 7/12/30/2.5 | plain | 1.45 | 1.00 | 44 | 121 s (67%), 100% of runs | 127 s (71%), 100% of runs | 1.2 of 2 | 813 | x2.7 | 119 | 0.24 | - |
| 7/12/30/2.5 | Pi2 Bo3 Bu | 3.52 | 2.43 | 37 | 193 s (100%), 75% of runs | 160 s (89%), 100% of runs | 1.9 of 2 | 536 | x1.8 | 158 | 0.62 | x4.58 (S2) |
| 7/12/30/2.5 | Pi3 Bo2 Bu | 3.46 | 2.38 | 38 | 191 s (100%), 83% of runs | 160 s (89%), 100% of runs | 1.6 of 2 | 547 | x1.8 | 156 | 0.60 | x4.36 (S2) |
| 7/12/30/2.5 | Sp Pi3 Bo Bu | 3.43 | 2.37 | 37 | 189 s (100%), 83% of runs | 160 s (89%), 100% of runs | 1.8 of 2 | 547 | x1.8 | 154 | 0.60 | x4.50 (S2) |
| 7/12/45/2.0 | plain | 1.83 | 1.00 | 28 | 145 s (80%), 100% of runs | 145 s (81%), 100% of runs | 1.2 of 2 | 986 | x3.1 | 116 | 0.24 | - |
| 7/12/45/2.0 | Sp Pi2 Bo2 Bu | 3.82 | 2.09 | 22 | 208 s (100%), 8% of runs | 163 s (90%), 100% of runs | 2.0 of 2 | 632 | x2.0 | 152 | 0.52 | x3.51 (S2) |
| 7/12/45/2.0 | Sp Pi Bo3 Bu | 3.88 | 2.12 | 22 | 208 s (100%), 8% of runs | 160 s (89%), 100% of runs | 2.0 of 2 | 620 | x2.0 | 154 | 0.53 | x3.55 (S2) |
| 7/12/45/2.0 | Sp Pi3 Bo Bu | 3.69 | 2.01 | 23 | 208 s (100%), 8% of runs | 157 s (87%), 100% of runs | 2.0 of 2 | 648 | x2.1 | 150 | 0.51 | x3.45 (S2) |
| 7/12/45/2.5 | plain | 1.74 | 1.00 | 33 | 138 s (77%), 100% of runs | 143 s (79%), 100% of runs | 1.2 of 2 | 926 | x2.9 | 118 | 0.24 | - |
| 7/12/45/2.5 | Pi3 Bo2 Bu | 3.66 | 2.11 | 27 | 203 s (100%), 33% of runs | 159 s (88%), 100% of runs | 1.8 of 2 | 615 | x2.0 | 152 | 0.54 | x3.46 (S3) |
| 7/12/45/2.5 | Pi2 Bo2 Bu | 3.65 | 2.10 | 27 | 201 s (100%), 42% of runs | 159 s (88%), 100% of runs | 1.8 of 2 | 615 | x2.0 | 152 | 0.54 | x3.46 (S3) |
| 7/12/45/2.5 | Sp Pi2 Bo2 Bu | 3.84 | 2.21 | 26 | 201 s (100%), 42% of runs | 159 s (88%), 100% of runs | 1.8 of 2 | 587 | x1.9 | 155 | 0.56 | x3.77 (S3) |
| 10/8/30/2.0 | plain | 1.83 | 1.00 | 29 | 143 s (79%), 100% of runs | 143 s (79%), 100% of runs | 1.4 of 2 | 664 | x2.2 | 136 | 0.35 | - |
| 10/8/30/2.0 | Pi2 Bo3 Bu | 3.64 | 1.99 | 24 | 206 s (100%), 17% of runs | 158 s (88%), 100% of runs | 1.9 of 2 | 445 | x1.5 | 171 | 0.74 | x3.42 (S2) |
| 10/8/30/2.0 | Sp Pi2 Bo2 Bu | 3.62 | 1.98 | 23 | 203 s (100%), 33% of runs | 160 s (89%), 100% of runs | 2.0 of 2 | 449 | x1.5 | 168 | 0.74 | x3.31 (S2) |
| 10/8/30/2.0 | Pi3 Bo2 Bu | 3.58 | 1.96 | 24 | 199 s (100%), 50% of runs | 160 s (89%), 100% of runs | 1.9 of 2 | 451 | x1.5 | 170 | 0.73 | x3.37 (S2) |
| 10/8/30/2.5 | plain | 1.69 | 1.00 | 33 | 139 s (77%), 100% of runs | 141 s (78%), 100% of runs | 1.4 of 2 | 635 | x2.1 | 136 | 0.35 | - |
| 10/8/30/2.5 | Sp Pi2 Bo2 Bu | 3.71 | 2.20 | 27 | 197 s (100%), 58% of runs | 158 s (88%), 100% of runs | 2.0 of 2 | 411 | x1.4 | 173 | 0.81 | x3.38 (S2) |
| 10/8/30/2.5 | Sp Pi3 Bo Bu | 3.67 | 2.17 | 27 | 197 s (100%), 58% of runs | 158 s (88%), 100% of runs | 1.9 of 2 | 415 | x1.4 | 172 | 0.80 | x3.28 (S2) |
| 10/8/30/2.5 | Pi3 Bo2 Bu | 3.60 | 2.13 | 26 | 194 s (100%), 67% of runs | 158 s (88%), 100% of runs | 1.9 of 2 | 430 | x1.4 | 170 | 0.77 | x3.36 (S2) |
| 10/8/45/2.0 | plain | 1.97 | 1.00 | 20 | 142 s (79%), 100% of runs | 149 s (83%), 100% of runs | 1.6 of 2 | 723 | x2.3 | 136 | 0.34 | - |
| 10/8/45/2.0 | Sp Pi3 Bo Bu | 3.87 | 1.97 | 15 | held | 170 s (95%), 100% of runs | 2.0 of 2 | 464 | x1.5 | 168 | 0.71 | x2.89 (S2) |
| 10/8/45/2.0 | Pi3 Bo2 Bu | 3.75 | 1.90 | 15 | held | 168 s (93%), 100% of runs | 2.0 of 2 | 480 | x1.5 | 168 | 0.69 | x2.85 (S2) |
| 10/8/45/2.0 | Sp Pi2 Bo Bu | 3.87 | 1.97 | 15 | 208 s (100%), 8% of runs | 168 s (93%), 100% of runs | 2.0 of 2 | 461 | x1.5 | 168 | 0.72 | x2.87 (S2) |
| 10/8/45/2.5 | plain | 1.89 | 1.00 | 23 | 133 s (74%), 100% of runs | 137 s (76%), 100% of runs | 1.7 of 2 | 696 | x2.2 | 136 | 0.35 | - |
| 10/8/45/2.5 | Pi3 Bo2 Bu | 3.78 | 2.00 | 18 | 208 s (100%), 8% of runs | 167 s (93%), 92% of runs | 2.0 of 2 | 459 | x1.5 | 170 | 0.72 | x3.25 (S2) |
| 10/8/45/2.5 | Sp Pi2 Bo2 Bu | 3.94 | 2.08 | 18 | 207 s (100%), 17% of runs | 166 s (92%), 100% of runs | 2.0 of 2 | 435 | x1.4 | 173 | 0.76 | x3.38 (S2) |
| 10/8/45/2.5 | Sp Pi Bo3 Bu | 3.90 | 2.06 | 18 | 204 s (100%), 25% of runs | 162 s (90%), 100% of runs | 2.0 of 2 | 441 | x1.4 | 173 | 0.75 | x3.35 (S2) |
| 10/10/30/2.0 | plain | 2.00 | 1.00 | 33 | 150 s (83%), 100% of runs | 151 s (84%), 100% of runs | 1.5 of 2 | 732 | x2.4 | 131 | 0.34 | - |
| 10/10/30/2.0 | Sp Pi2 Bo2 Bu | 4.04 | 2.02 | 26 | held | 166 s (92%), 100% of runs | 2.0 of 2 | 458 | x1.5 | 166 | 0.72 | x3.61 (S2) |
| 10/10/30/2.0 | Sp Pi3 Bo Bu | 3.94 | 1.97 | 27 | 208 s (100%), 8% of runs | 170 s (94%), 100% of runs | 2.0 of 2 | 466 | x1.6 | 163 | 0.71 | x3.55 (S2) |
| 10/10/30/2.0 | Sp Pi Bo3 Bu | 4.03 | 2.02 | 27 | 207 s (100%), 17% of runs | 169 s (94%), 92% of runs | 2.0 of 2 | 460 | x1.5 | 166 | 0.72 | x3.68 (S2) |
| 10/10/30/2.5 | plain | 1.87 | 1.00 | 39 | 142 s (79%), 100% of runs | 144 s (80%), 100% of runs | 1.7 of 2 | 697 | x2.3 | 133 | 0.34 | - |
| 10/10/30/2.5 | Sp Pi2 Bo2 Bu | 3.91 | 2.09 | 31 | 201 s (100%), 42% of runs | 168 s (94%), 100% of runs | 2.0 of 2 | 440 | x1.5 | 168 | 0.75 | x3.74 (S2) |
| 10/10/30/2.5 | Sp Pi3 Bo Bu | 3.84 | 2.05 | 31 | 200 s (100%), 50% of runs | 172 s (96%), 100% of runs | 2.0 of 2 | 448 | x1.5 | 166 | 0.74 | x3.80 (S2) |
| 10/10/30/2.5 | Sp Pi2 Bo Bu | 3.82 | 2.04 | 32 | 198 s (100%), 58% of runs | 168 s (93%), 100% of runs | 2.0 of 2 | 449 | x1.5 | 166 | 0.74 | x3.82 (S2) |
| **10/10/45/2.0** | plain | 2.30 | 1.00 | 23 | 158 s (88%), 100% of runs | 155 s (86%), 100% of runs | 1.8 of 2 | 818 | x2.6 | 131 | 0.34 | - |
| **10/10/45/2.0** | Sp Pi2 Bo Bu | 4.01 | 1.74 | 18 | held | 184 s (100%), 67% of runs | 2.0 of 2 | 528 | x1.7 | 161 | 0.63 | x2.66 (S2) |
| **10/10/45/2.0** | Sp Pi3 Bo Bu | 4.11 | 1.78 | 18 | held | 181 s (100%), 67% of runs | 2.0 of 2 | 513 | x1.6 | 162 | 0.65 | x2.71 (S2) |
| **10/10/45/2.0** | Sp Pi2 Bo2 Bu | 4.10 | 1.78 | 18 | held | 182 s (100%), 75% of runs | 2.0 of 2 | 512 | x1.6 | 163 | 0.65 | x3.10 (S3) |
| 10/10/45/2.5 | plain | 2.13 | 1.00 | 28 | 156 s (87%), 100% of runs | 151 s (84%), 100% of runs | 1.8 of 2 | 784 | x2.5 | 130 | 0.34 | - |
| 10/10/45/2.5 | Pi3 Bo2 Bu | 3.97 | 1.86 | 22 | 205 s (100%), 25% of runs | 187 s (100%), 67% of runs | 2.0 of 2 | 508 | x1.6 | 163 | 0.65 | x2.92 (S3) |
| 10/10/45/2.5 | Sp Pi2 Bo2 Bu | 4.06 | 1.90 | 22 | 208 s (100%), 8% of runs | 178 s (99%), 83% of runs | 2.0 of 2 | 487 | x1.5 | 165 | 0.68 | x3.20 (S3) |
| 10/10/45/2.5 | Pi2 Bo3 Bu | 3.97 | 1.86 | 22 | 208 s (100%), 8% of runs | 180 s (100%), 100% of runs | 2.0 of 2 | 505 | x1.6 | 163 | 0.66 | x3.06 (S3) |
| 10/12/30/2.0 | plain | 2.20 | 1.00 | 37 | 152 s (84%), 100% of runs | 153 s (85%), 100% of runs | 1.8 of 2 | 799 | x2.7 | 128 | 0.34 | - |
| 10/12/30/2.0 | Pi3 Bo2 Bu | 3.99 | 1.81 | 31 | held | 173 s (96%), 83% of runs | 2.0 of 2 | 512 | x1.7 | 159 | 0.65 | x3.75 (S2) |
| 10/12/30/2.0 | Pi2 Bo2 Bu | 3.95 | 1.79 | 32 | held | 170 s (95%), 83% of runs | 2.0 of 2 | 515 | x1.7 | 159 | 0.64 | x3.75 (S2) |
| 10/12/30/2.0 | Sp Pi2 Bo2 Bu | 4.11 | 1.87 | 31 | held | 166 s (92%), 92% of runs | 2.0 of 2 | 493 | x1.6 | 161 | 0.67 | x3.93 (S2) |
| 10/12/30/2.5 | plain | 2.03 | 1.00 | 42 | 148 s (82%), 100% of runs | 148 s (82%), 100% of runs | 1.7 of 2 | 733 | x2.4 | 131 | 0.35 | - |
| 10/12/30/2.5 | Sp Pi3 Bo Bu | 4.01 | 1.97 | 35 | 208 s (100%), 8% of runs | 171 s (95%), 92% of runs | 2.0 of 2 | 474 | x1.6 | 162 | 0.70 | x4.26 (S2) |
| 10/12/30/2.5 | Sp Pi2 Bo2 Bu | 4.08 | 2.01 | 35 | 208 s (100%), 8% of runs | 163 s (91%), 100% of runs | 2.0 of 2 | 466 | x1.6 | 164 | 0.71 | x4.30 (S2) |
| 10/12/30/2.5 | Sp Pi2 Bo Bu | 3.98 | 1.96 | 35 | 205 s (100%), 25% of runs | 169 s (94%), 92% of runs | 2.0 of 2 | 477 | x1.6 | 162 | 0.69 | x4.21 (S2) |
| 10/12/45/2.0 | plain | 2.60 | 1.00 | 27 | 164 s (91%), 100% of runs | 157 s (87%), 100% of runs | 1.7 of 2 | 894 | x2.8 | 128 | 0.34 | - |
| 10/12/45/2.0 | Pi3 Bo2 Bu | 4.19 | 1.61 | 20 | held | 185 s (100%), 67% of runs | 2.0 of 2 | 568 | x1.8 | 157 | 0.58 | x2.61 (S2) |
| 10/12/45/2.0 | Sp Pi Bo3 Bu | 4.33 | 1.66 | 21 | held | 184 s (100%), 67% of runs | 2.0 of 2 | 545 | x1.7 | 159 | 0.61 | x2.78 (S3) |
| 10/12/45/2.0 | Pi2 Bo2 Bu | 4.19 | 1.61 | 21 | held | 181 s (100%), 75% of runs | 2.0 of 2 | 569 | x1.8 | 157 | 0.58 | x2.61 (S2) |
| 10/12/45/2.5 | plain | 2.42 | 1.00 | 31 | 161 s (90%), 100% of runs | 157 s (87%), 100% of runs | 1.4 of 2 | 848 | x2.7 | 128 | 0.34 | - |
| 10/12/45/2.5 | Sp Pi2 Bo2 Bu | 4.29 | 1.77 | 23 | held | 179 s (100%), 67% of runs | 2.0 of 2 | 525 | x1.7 | 161 | 0.63 | x3.15 (S3) |
| 10/12/45/2.5 | Sp Pi3 Bo Bu | 4.19 | 1.73 | 24 | held | 176 s (98%), 83% of runs | 2.0 of 2 | 537 | x1.7 | 159 | 0.62 | x2.95 (S3) |
| 10/12/45/2.5 | Sp Pi Bo3 Bu | 4.27 | 1.76 | 24 | held | 170 s (94%), 83% of runs | 2.0 of 2 | 525 | x1.7 | 161 | 0.63 | x3.14 (S3) |
| 14/8/30/2.0 | plain | 1.85 | 1.00 | 28 | 140 s (78%), 100% of runs | 149 s (83%), 100% of runs | 1.8 of 2 | 669 | x2.2 | 135 | 0.36 | - |
| 14/8/30/2.0 | Sp Pi3 Bo Bu | 4.03 | 2.17 | 22 | held | 178 s (99%), 75% of runs | 2.0 of 2 | 397 | x1.3 | 175 | 0.83 | x4.04 (S2) |
| 14/8/30/2.0 | Sp Pi2 Bo2 Bu | 4.15 | 2.24 | 22 | held | 178 s (99%), 75% of runs | 2.0 of 2 | 387 | x1.3 | 177 | 0.86 | x4.23 (S2) |
| 14/8/30/2.0 | Sp Pi Bo3 Bu | 4.15 | 2.24 | 22 | held | 176 s (98%), 83% of runs | 2.0 of 2 | 385 | x1.3 | 177 | 0.86 | x4.19 (S2) |
| 14/8/30/2.5 | plain | 1.74 | 1.00 | 33 | 140 s (78%), 100% of runs | 138 s (77%), 100% of runs | 1.4 of 2 | 632 | x2.1 | 137 | 0.36 | - |
| 14/8/30/2.5 | Sp Pi Bo3 Bu | 4.30 | 2.46 | 23 | held | 170 s (94%), 83% of runs | 2.0 of 2 | 354 | x1.2 | 182 | 0.93 | x4.37 (S3) |
| 14/8/30/2.5 | Sp Pi2 Bo Bu | 4.15 | 2.38 | 25 | held | 171 s (95%), 92% of runs | 2.0 of 2 | 369 | x1.2 | 179 | 0.90 | x4.13 (S2) |
| 14/8/30/2.5 | Sp Pi3 Bo Bu | 4.16 | 2.39 | 24 | held | 170 s (94%), 100% of runs | 2.0 of 2 | 365 | x1.2 | 180 | 0.91 | x4.07 (S2) |
| 14/8/45/2.0 | plain | 2.05 | 1.00 | 20 | 142 s (79%), 100% of runs | 144 s (80%), 100% of runs | 1.9 of 2 | 728 | x2.3 | 135 | 0.35 | - |
| 14/8/45/2.0 | Sp Pi3 Bo Bu | 4.25 | 2.08 | 15 | held | 197 s (100%), 50% of runs | 2.0 of 2 | 413 | x1.3 | 174 | 0.80 | x3.27 (S2) |
| 14/8/45/2.0 | Sp Pi2 Bo2 Bu | 4.30 | 2.10 | 14 | held | 190 s (100%), 58% of runs | 2.0 of 2 | 406 | x1.3 | 175 | 0.82 | x3.41 (S2) |
| 14/8/45/2.0 | Pi2 Bo2 Bu | 4.27 | 2.09 | 14 | held | 190 s (100%), 58% of runs | 2.0 of 2 | 414 | x1.3 | 174 | 0.80 | x3.28 (S2) |
| 14/8/45/2.5 | plain | 1.98 | 1.00 | 24 | 140 s (78%), 100% of runs | 140 s (78%), 100% of runs | 1.9 of 2 | 702 | x2.2 | 136 | 0.36 | - |
| 14/8/45/2.5 | Sp Pi2 Bo Bu | 4.19 | 2.12 | 17 | held | 187 s (100%), 58% of runs | 2.0 of 2 | 402 | x1.3 | 176 | 0.82 | x4.09 (S2) |
| 14/8/45/2.5 | Sp Pi3 Bo Bu | 4.21 | 2.13 | 17 | held | 182 s (100%), 67% of runs | 2.0 of 2 | 401 | x1.3 | 176 | 0.82 | x4.10 (S2) |
| 14/8/45/2.5 | Sp Pi Bo3 Bu | 4.35 | 2.20 | 18 | held | 179 s (100%), 67% of runs | 2.0 of 2 | 382 | x1.2 | 180 | 0.87 | x3.95 (S2) |
| 14/10/30/2.0 | plain | 2.09 | 1.00 | 34 | 149 s (83%), 100% of runs | 151 s (84%), 100% of runs | 1.9 of 2 | 741 | x2.5 | 131 | 0.36 | - |
| 14/10/30/2.0 | Sp Pi2 Bo2 Bu | 4.54 | 2.17 | 24 | held | 192 s (100%), 58% of runs | 2.0 of 2 | 403 | x1.3 | 173 | 0.82 | x4.48 (S2) |
| 14/10/30/2.0 | Sp Pi3 Bo Bu | 4.43 | 2.12 | 25 | held | 189 s (100%), 67% of runs | 2.0 of 2 | 412 | x1.4 | 171 | 0.80 | x4.20 (S2) |
| 14/10/30/2.0 | Sp Pi Bo2 Bu | 4.46 | 2.14 | 24 | held | 188 s (100%), 67% of runs | 2.0 of 2 | 412 | x1.4 | 171 | 0.80 | x4.54 (S2) |
| 14/10/30/2.5 | plain | 1.95 | 1.00 | 38 | 143 s (79%), 100% of runs | 146 s (81%), 100% of runs | 1.5 of 2 | 697 | x2.3 | 133 | 0.36 | - |
| 14/10/30/2.5 | Sp Pi2 Bo2 Bu | 4.27 | 2.19 | 29 | held | 181 s (100%), 83% of runs | 2.0 of 2 | 401 | x1.3 | 173 | 0.83 | x4.72 (S2) |
| 14/10/30/2.5 | Sp Pi Bo3 Bu | 4.39 | 2.25 | 29 | held | 180 s (100%), 92% of runs | 2.0 of 2 | 389 | x1.3 | 176 | 0.85 | x4.57 (S2) |
| 14/10/30/2.5 | Sp Pi Bo2 Bu | 4.32 | 2.21 | 29 | held | 180 s (100%), 92% of runs | 2.0 of 2 | 399 | x1.3 | 173 | 0.83 | x4.55 (S2) |
| 14/10/45/2.0 | plain | 2.41 | 1.00 | 23 | 158 s (88%), 100% of runs | 154 s (86%), 100% of runs | 1.8 of 2 | 816 | x2.6 | 132 | 0.35 | - |
| 14/10/45/2.0 | Sp Pi Bo3 Bu | 4.70 | 1.95 | 16 | held | 200 s (100%), 33% of runs | 2.0 of 2 | 439 | x1.4 | 171 | 0.75 | x3.50 (S3) |
| 14/10/45/2.0 | Pi2 Bo Bu | 4.44 | 1.85 | 16 | held | 198 s (100%), 33% of runs | 2.0 of 2 | 463 | x1.5 | 167 | 0.71 | x3.04 (S2) |
| 14/10/45/2.0 | Sp Pi Bo Bu | 4.51 | 1.87 | 15 | held | 196 s (100%), 42% of runs | 2.0 of 2 | 452 | x1.4 | 170 | 0.73 | x3.20 (S3) |
| 14/10/45/2.5 | plain | 2.27 | 1.00 | 28 | 149 s (83%), 100% of runs | 151 s (84%), 100% of runs | 1.9 of 2 | 780 | x2.5 | 132 | 0.35 | - |
| 14/10/45/2.5 | Pi Bo4 Bu | 4.50 | 1.98 | 20 | held | 201 s (100%), 42% of runs | 2.0 of 2 | 429 | x1.4 | 172 | 0.77 | x3.48 (S3) |
| 14/10/45/2.5 | Pi3 Bo2 Bu | 4.44 | 1.95 | 20 | held | 201 s (100%), 42% of runs | 2.0 of 2 | 444 | x1.4 | 170 | 0.75 | x3.38 (S3) |
| 14/10/45/2.5 | Pi2 Bo2 Bu | 4.43 | 1.95 | 20 | held | 201 s (100%), 42% of runs | 2.0 of 2 | 442 | x1.4 | 170 | 0.75 | x3.38 (S3) |
| 14/12/30/2.0 | plain | 2.30 | 1.00 | 37 | 153 s (85%), 100% of runs | 153 s (85%), 100% of runs | 2.0 of 2 | 806 | x2.7 | 128 | 0.35 | - |
| 14/12/30/2.0 | Sp Pi2 Bo2 Bu | 4.54 | 1.98 | 28 | held | 202 s (100%), 25% of runs | 2.0 of 2 | 444 | x1.5 | 167 | 0.75 | x4.79 (S2) |
| 14/12/30/2.0 | Sp Pi3 Bo Bu | 4.57 | 1.99 | 28 | held | 202 s (100%), 25% of runs | 2.0 of 2 | 443 | x1.5 | 166 | 0.75 | x4.53 (S2) |
| 14/12/30/2.0 | Pi2 Bo3 Bu | 4.65 | 2.02 | 28 | held | 202 s (100%), 25% of runs | 2.0 of 2 | 433 | x1.4 | 169 | 0.76 | x4.53 (S2) |
| 14/12/30/2.5 | plain | 2.09 | 1.00 | 42 | 144 s (80%), 100% of runs | 150 s (83%), 100% of runs | 1.8 of 2 | 739 | x2.5 | 130 | 0.35 | - |
| 14/12/30/2.5 | Sp Pi2 Bo2 Bu | 4.59 | 2.20 | 31 | held | 187 s (100%), 75% of runs | 2.0 of 2 | 413 | x1.4 | 171 | 0.80 | x5.05 (S2) **RUNAWAY** |
| 14/12/30/2.5 | Sp Pi Bo2 Bu | 4.53 | 2.17 | 32 | held | 185 s (100%), 75% of runs | 2.0 of 2 | 416 | x1.4 | 170 | 0.80 | x4.98 (S2) |
| 14/12/30/2.5 | Sp Pi Bo3 Bu | 4.58 | 2.19 | 32 | held | 180 s (100%), 75% of runs | 2.0 of 2 | 410 | x1.4 | 171 | 0.81 | x5.05 (S2) **RUNAWAY** |
| 14/12/45/2.0 | plain | 2.68 | 1.00 | 27 | 164 s (91%), 100% of runs | 157 s (87%), 100% of runs | 1.8 of 2 | 881 | x2.8 | 129 | 0.35 | - |
| 14/12/45/2.0 | Sp Pi2 Bo2 | 4.60 | 1.72 | 18 | held | 199 s (100%), 25% of runs | 2.0 of 2 | 522 | x1.7 | 158 | 0.63 | x2.60 (S2) |
| 14/12/45/2.0 | Sp Pi2 Bo3 | 4.65 | 1.74 | 18 | held | 198 s (100%), 33% of runs | 2.0 of 2 | 518 | x1.6 | 159 | 0.64 | x2.72 (S2) |
| 14/12/45/2.0 | Sp Pi3 Bo2 | 4.61 | 1.72 | 18 | held | 197 s (100%), 33% of runs | 2.0 of 2 | 525 | x1.7 | 158 | 0.63 | x2.60 (S2) |
| 14/12/45/2.5 | plain | 2.48 | 1.00 | 32 | 161 s (89%), 100% of runs | 157 s (87%), 100% of runs | 1.8 of 2 | 837 | x2.7 | 129 | 0.35 | - |
| 14/12/45/2.5 | Sp Pi3 Bo Bu | 4.81 | 1.94 | 20 | held | 200 s (100%), 25% of runs | 2.0 of 2 | 461 | x1.5 | 168 | 0.72 | x3.29 (S3) |
| 14/12/45/2.5 | Sp Pi2 Bo2 Bu | 4.87 | 1.97 | 20 | held | 196 s (100%), 42% of runs | 2.0 of 2 | 453 | x1.4 | 169 | 0.73 | x3.49 (S3) |
| 14/12/45/2.5 | Sp Pi Bo2 Bu | 4.87 | 1.97 | 20 | held | 192 s (100%), 50% of runs | 2.0 of 2 | 452 | x1.4 | 169 | 0.73 | x3.49 (S3) |

What the builds say:

- The winning shape is the same on every rifle: **pierce + bounce + burst, often with one spread.** It is the pistol's winning shape too.
- Mods roughly double the kills a second in the played siege (x1.6 to x2.6) and cut the rounds used by a third or more.
- **Damage 7** rifles: only the fastest one with the big magazine nearly holds the swarm (falls in 8% of runs). None holds with breakers.
- **Damage 10** rifles with 45 rounds: hold the swarm alone in all or most runs (0 to 25% falls); with breakers they fall in 67 to 100% of runs. Tense.
- **Damage 14** rifles: hold the swarm alone on every rifle; with breakers they fall in 25 to 83% of runs, the fast ones in only 25 to 33%. Comfortable.
- Single mods do little on the recommended rifle: spread, pierce or bounce alone give x1.15 to x1.25 in the siege. Burst alone gives x1.45. The power comes from four or more mods together. (These single-mod figures stand on 2 runs each.)

## 7. Strongest builds and runaways (x plain on the old scenarios)

| rifle dmg/rate/mag/reload | strongest build | best x (where) | second | x | third | x | builds over x5 |
|---|---|---|---|---|---|---|---|
| 7/8/30/2.0 | Sp Pi Bo2 Bu | x4.09 (S2) | Pi Bo3 Bu Ar | x4.07 | Sp Pi2 Bo2 Bu | x4.06 | 0 |
| 7/8/30/2.5 | Pi2 Bo2 Bu Ar | x4.72 (S2) | Sp Pi2 Bo2 Bu | x4.70 | Sp Pi Bo3 Bu | x4.67 | 0 |
| 7/8/45/2.0 | Sp Pi2 Bo2 Bu | x3.69 (S2) | Sp Pi Bo3 Bu | x3.65 | Sp Pi2 Bo Bu | x3.63 | 0 |
| 7/8/45/2.5 | Pi Bo3 Bu | x3.87 (S2) | Pi Bo2 Bu | x3.83 | Sp Pi Bo3 Bu | x3.83 | 0 |
| 7/10/30/2.0 | Pi2 Bo3 Bu | x4.06 (S2) | Sp Pi2 Bo2 Bu | x4.06 | Sp Pi Bo2 Bu Ar | x4.05 | 0 |
| 7/10/30/2.5 | Sp Pi2 Bo2 Bu | x4.58 (S2) | Pi2 Bo3 Bu | x4.52 | Pi Bo4 Bu | x4.49 | 0 |
| 7/10/45/2.0 | Sp Pi Bo3 Bu | x3.52 (S3) | Sp Pi2 Bo2 Bu | x3.51 | Pi2 Bo2 Bu Ar | x3.43 | 0 |
| 7/10/45/2.5 | Sp Bo4 Bu | x4.25 (S3) | Sp Pi Bo3 Bu | x4.24 | Sp Bo3 Bu | x4.24 | 0 |
| 7/12/30/2.0 | Pi Bo3 Bu Ar | x4.16 (S2) | Pi Bo2 Bu Ar | x4.14 | Pi Bo4 Bu | x4.14 | 0 |
| 7/12/30/2.5 | Sp Pi Bo2 Bu | x4.66 (S2) | Pi Bo3 Bu Ar | x4.64 | Sp Pi Bo3 Bu | x4.62 | 0 |
| 7/12/45/2.0 | Sp Pi Bo3 Bu | x3.55 (S2) | Sp Pi2 Bo2 Bu | x3.51 | Pi Bo4 Bu | x3.49 | 0 |
| 7/12/45/2.5 | Sp Bo4 Bu | x3.98 (S3) | Sp Pi Bo3 Bu | x3.86 | Sp Bo3 Bu | x3.86 | 0 |
| 10/8/30/2.0 | Sp Pi Bo3 Bu | x3.51 (S2) | Pi2 Bo3 Bu | x3.42 | Pi Bo3 Bu | x3.39 | 0 |
| 10/8/30/2.5 | Pi Bo3 Bu Ar | x3.53 (S2) | Pi2 Bo3 Bu | x3.50 | Pi Bo3 Bu2 | x3.40 | 0 |
| 10/8/45/2.0 | Sp Pi2 Bo2 Bu | x3.08 (S2) | Sp Pi Bo2 Bu Ar | x2.89 | Sp Pi3 Bo Bu | x2.89 | 0 |
| 10/8/45/2.5 | Sp Pi2 Bo2 Bu | x3.38 (S2) | Pi2 Bo2 Bu Ar | x3.37 | Sp Pi Bo3 Bu | x3.35 | 0 |
| 10/10/30/2.0 | Sp Pi Bo3 Bu | x3.68 (S2) | Pi Bo4 Bu | x3.61 | Sp Pi2 Bo2 Bu | x3.61 | 0 |
| 10/10/30/2.5 | Sp Pi Bo3 Bu | x3.96 (S2) | Pi Bo3 Bu Ar | x3.87 | Pi2 Bo2 Bu Ar | x3.86 | 0 |
| **10/10/45/2.0** | Sp Bo4 Bu | x3.20 (S3) | Sp Bo2 Bu | x3.10 | Sp Pi2 Bo2 Bu | x3.10 | 0 |
| 10/10/45/2.5 | Sp Bo4 Bu | x3.48 (S3) | Sp Bo3 Bu Ar | x3.36 | Sp Bo3 Bu | x3.35 | 0 |
| 10/12/30/2.0 | Sp Pi2 Bo2 Bu | x3.93 (S2) | Sp Pi Bo3 Bu | x3.87 | Sp Pi2 Bo Bu | x3.77 | 0 |
| 10/12/30/2.5 | Pi Bo3 Bu2 | x4.37 (S2) | Pi Bo3 Bu Ar | x4.33 | Sp Pi2 Bo2 Bu | x4.30 | 0 |
| 10/12/45/2.0 | Sp Pi Bo3 Bu | x2.78 (S3) | Sp Pi2 Bo2 Bu | x2.71 | Pi2 Bo2 Bu | x2.61 | 0 |
| 10/12/45/2.5 | Sp Bo4 Bu | x3.32 (S3) | Sp Bo3 Bu Ar | x3.18 | Sp Pi2 Bo2 Bu | x3.15 | 0 |
| 14/8/30/2.0 | Pi2 Bo2 Bu Ar | x4.27 (S2) | Sp Pi2 Bo2 Bu | x4.23 | Pi Bo2 Bu Ar | x4.20 | 0 |
| 14/8/30/2.5 | Sp Bo3 Bu | x4.37 (S3) | Sp Pi Bo3 Bu | x4.37 | Sp Bo4 Bu | x4.30 | 0 |
| 14/8/45/2.0 | Pi Bo3 Bu Ar | x3.56 (S2) | Pi2 Bo2 Bu Ar | x3.49 | Sp Pi Bo3 Bu | x3.47 | 0 |
| 14/8/45/2.5 | Sp Pi2 Bo2 Bu | x4.14 (S2) | Sp Pi Bo2 Bu | x4.11 | Sp Pi3 Bo Bu | x4.10 | 0 |
| 14/10/30/2.0 | Sp Pi Bo2 Bu | x4.54 (S2) | Sp Pi2 Bo2 Bu | x4.48 | Pi Bo3 Bu2 | x4.47 | 0 |
| 14/10/30/2.5 | Sp Pi2 Bo2 Bu | x4.72 (S2) | Sp Pi Bo2 Bu Ar | x4.63 | Sp Pi Bo3 Bu | x4.57 | 0 |
| 14/10/45/2.0 | Sp Bo4 Bu | x3.74 (S3) | Sp Pi Bo3 Bu | x3.50 | Sp Bo3 Bu | x3.50 | 0 |
| 14/10/45/2.5 | Sp Bo4 Bu | x4.18 (S3) | Sp Pi Bo3 Bu | x4.04 | Sp Pi2 Bo2 Bu | x3.87 | 0 |
| 14/12/30/2.0 | Sp Pi2 Bo2 Bu | x4.79 (S2) | Sp Pi Bo3 Bu | x4.72 | Pi2 Bo2 Bu Ar | x4.69 | 0 |
| 14/12/30/2.5 | Sp Pi Bo3 Bu | x5.05 (S2) | Sp Pi2 Bo2 Bu | x5.05 | Sp Pi Bo2 Bu | x4.98 | **2** |
| 14/12/45/2.0 | Sp Bo4 Bu | x3.33 (S3) | Sp Pi Bo3 Bu | x3.22 | Sp Bo3 Bu | x3.21 | 0 |
| 14/12/45/2.5 | Sp Bo4 Bu | x3.76 (S3) | Sp Bo2 Bu Ar | x3.53 | Sp Pi Bo2 Bu Ar | x3.53 | 0 |

- **Runaway (over x5): one rifle, two builds.** 14 damage / 12 a second / 30 rounds / 2.5 s reload with spread + pierce + bounce + burst reaches x5.05 on clumps. It is just over the line.
- Close to the line (x4.3 to x4.8): the other 14-damage rifles with a 30 magazine, and the 7-damage rifles with a 30 magazine and a 2.5 s reload.
- Why those: x plain is a ratio. A small magazine and a slow reload make the plain gun weak, and a chain build needs few shots, so it dodges the reload. The weaker the plain rifle, the bigger its x.
- All 45-magazine, 2.0 s rifles stay between x2.8 and x3.7.

Against the other frames, same rules, same measure:

| frame | strongest build | best x (where) | note |
|---|---|---|---|
| pistol | Pi2 Bo3 Bu | x4.03 (S2) | matches the Draft 1 figure (about x4.0) |
| launcher | Sp Ar2 | x1.98 (S1) | Draft 1 said x3.7, but that build used bounce. With the limit by kind the launcher tops out near x2.0. |
| axe | Ar5 | x3.14 (S3) | a five-mod build. Draft 1's x2.4 is the best six-mod build. |
| recommended rifle | Sp Bo4 Bu | x3.20 (S3) | under the pistol |
| all 36 rifles | | x2.78 to x5.05 | |

The x hides the real gap. In kills a second the rifle is far ahead, because its plain gun is already strong:

| weapon | clumps (S2) | line (S3) | 120 siege (S5) | played siege, swarm alone | played siege, with breakers | big enemy, damage/s (S4) |
|---|---|---|---|---|---|---|
| pistol, plain | 1.35 | 1.06 | 0.83 | 1.33 | 1.13 | 32 |
| pistol, strongest build (Pi2 Bo3 Bu) | 5.45 | 3.04 | 1.64 | 3.67 | 3.01 | 26 |
| recommended rifle, plain | 3.30 | 2.01 | 1.74 | 2.60 | 2.30 | 73 |
| recommended rifle, Sp Pi2 Bo2 Bu | 9.17 | 6.24 | 2.00 | 5.25 | 4.10 | 77 |
| launcher, plain | 3.61 | 3.08 | 0.64 | 2.91 | 2.41 | 8 |
| launcher, Sp Ar2 | 5.62 | 3.74 | 1.03 | 3.25 | 2.64 | 6 |
| axe, plain | 0.74 | 0.92 | 0.52 | 2.43 | 2.20 | 20 |

How the other frames do in the played siege (60% skill):

| weapon | swarm alone | with breakers | breakers killed |
|---|---|---|---|
| pistol, plain | 116 s (64%), 100% of runs | 115 s (64%), 100% of runs | 0.7 of 2 |
| pistol, strongest build (Pi2 Bo3 Bu) | 176 s (98%), 100% of runs | 158 s (88%), 100% of runs | 1.2 of 2 |
| recommended rifle, plain | 158 s (88%), 100% of runs | 155 s (86%), 100% of runs | 1.8 of 2 |
| recommended rifle, Sp Pi2 Bo2 Bu | held | 182 s (100%), 75% of runs | 2.0 of 2 |
| launcher, plain | 146 s (81%), 100% of runs | 140 s (78%), 100% of runs | 0.0 of 2 |
| launcher, Sp Ar2 | 160 s (89%), 100% of runs | 155 s (86%), 100% of runs | 0.0 of 2 |
| axe, plain | 110 s (61%), 100% of runs | 108 s (60%), 100% of runs | 0.0 of 2 |
| pistol, its best siege build (Pi3 Bo2 Bu) | 177 s (99%), 100% of runs | 158 s (88%), 100% of runs | 1.4 of 2 |

- No pistol, launcher or axe build holds the played siege, even the swarm alone.
- **The launcher and the axe never kill a breaker.** In the code only a bullet on the open vent does full damage. A blast or a blade does 8%. That is 42 shells or 42 swings.

## 8. Recommendation

**10 damage, 10 shots a second, 45 rounds, 2.0 s reload, 315 carried.**

| measure | plain | best builds |
|---|---|---|
| Kills a second, played siege | 2.30 | 4.0 to 4.1 |
| Kills a second, clumps | 3.30 | 8.8 to 9.2 |
| Time reloading, played siege | 23% | 18% |
| Old 120 siege | held, every run | held, every run |
| Played siege, swarm alone | falls at 158 s (88% thaw) | held, every run |
| Played siege, with breakers | falls at 155 s (86% thaw) | falls in 67 to 75% of runs, at about 170 s (95% thaw) |
| With breakers, at 90% skill | falls at 159 s (88% thaw) | falls in 20% of runs (Sp Pi2 Bo2 Bu) |
| Rounds used, played siege | 818 = 2.6 times the carried 315 | about 520 = 1.6 times |
| Carried rounds gone at | 131 s (73% thaw) | about 162 s (90% thaw) |
| Strongest build | | x3.2 of plain |

Reasons:

1. **It fits "shooting almost non-stop".** 4.5 s of fire, 2.0 s of reload. Only the 8-a-second rifles reload less, and they kill less.
2. **Holdable but tense.** Plain it holds the easy siege and loses the played one late. Modded it holds the swarm and is still in danger from the breakers. The 14-damage rifles make the modded fight comfortable. The 7-damage rifles never hold.
3. **Clean breakpoint.** 2 shots a body, 1 on the eye.
4. **No runaway, and room for mods.** Its top build is x3.2. The pistol's is x4.0.
5. **One lever each way.** Too easy: reload 2.5 s, or rate 8. Too hard: damage 14, or rate 12.

Its weaknesses:

1. **Plain, it loses the played siege.** If the first rifle comes without mods, the siege has to be smaller at the end, or walls and movement have to carry the last 30 seconds.
2. **The breakpoint is fragile.** One damage-cutting mod turns 2 shots into 3. A lone burst is a downgrade on a spread-out enemy. Players will feel the first mod as weak. Damage 11 or 12 would not fix it (x0.8 of 12 is 9.6); damage 13 would.
3. **Ammo.** 315 rounds last to 73% of the thaw. The fight needs an ammo box, a smaller siege, or more carried.
4. **It makes the pistol pointless.** About twice the pistol plain, 2.3 times on the big enemy, and 1.4 to 1.7 times the best pistol build once modded. The pistol needs its own job (eye damage, a free hand, no ammo worry), or the rifle must come later.
5. **Breakers.** It kills both in most runs, but they still put the player down. This part rests on my guesses.

## 9. What the simulator cannot tell

- **Fun.** Whether holding the trigger for 4.5 s feels good, whether the reload pause feels like a breath or a punishment.
- **Movement.** The player stands still. No stepping back, no kiting, no stepping aside from a breaker's charge. A real player lasts longer.
- **Walls, terrain, the rock face.** None. Enemies come from all round over flat ground. In the scene sleeper A has a rock face behind it and there are fences.
- **Aim.** One error number per shot. No recoil climb, no spray pattern, no tracking, no panic. "Automatic fire is 25% wider" is a guess.
- **The eye.** A fixed 4% of hits land on the eye at 60% skill. A real player may aim for it.
- **Tending the fire.** The fire is always at full warmth. In the scene the player also feeds it, so he shoots less.
- **The swarm's other habits.** Dragging wood off the fire, gnawing walls, the knock-back from a hit, the fan-out.
- **Ammo runs.** Ammo never runs out here. The walk to the box is not in the fight.
- **Death.** In the game a fall = wake at the start. Here the player stands up on the spot, so only the first fall means anything.
- **The breaker.** Dodge 50% and vent 25% are guesses. Change them in `draft2.json` and the "with breakers" columns move.
- **Balance of feel between guns.** The sim says the rifle is stronger. It cannot say whether the pistol is still nicer to use.
- **Noise.** 12 runs a row. Read a "25%" or "33%" as "sometimes", not as a fine number.

## 10. Files

| file | what |
|---|---|
| `tools/balance/modsim/draft2.json` | new: the limit by kind, the rifle and its grid, the played siege and its two enemies |
| `tools/balance/modsim/run_rifle.py` | new: the rifle run and its tables |
| `tools/balance/modsim/sim.py` | changed: frames can reuse the pistol's code, `not_on`, the thaw siege, armour and the breaker's round. The five old scenarios give the same numbers as before (checked). |
| `tools/balance/modsim/README.md` | changed: a section on the rifle run |
| `tools/balance/modsim/out/rifle_tables.md` | every table, with more columns |
| `data.json`, `draft1.json` | untouched |

