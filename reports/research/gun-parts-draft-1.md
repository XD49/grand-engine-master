# Gun parts, draft 1: build your own gun, on paper and in the simulator

Date: 2026-12-19. Paper and offline simulator only. No game code.

## Short version

- The parts system works on paper. Five slots, few choices each, and all eleven named guns fall out of it.
- Plain named guns sit inside +-25% on kill rate under pressure and +-22% on how long they last in the siege.
- No plain gun holds the new siege at 60% aim. A rifle with one element and three mods holds it 12 runs of 12.
- Heat build-up works and replaces the chance burst. It is the strongest single part (x1.25 to x1.86). After tuning there is no runaway over x4.
- One near-runaway is left: sniper + heat + spread + bounce, x3.76 in clumps.
- Cold and oil are weak as a first pick. Cold earns its place only as a survival tool. Oil alone is a dead part on solid rounds.
- Explosive and timed rounds on plain bullets are over budget (about x2 as a layer-1 part). My position: keep them on lob and sky only.
- Homing: the slow seeker round is the only drawback that works. It helps weak aim a little (x1.05) and loses to good aim (x0.92).

## Files

| file | what |
|---|---|
| `tools/balance/modsim/parts.json` | every part number, the named guns, enemies, scenarios |
| `tools/balance/modsim/parts_sim.py` | new time-step simulator for parts guns (0.1 s steps) |
| `tools/balance/modsim/run_parts.py` | runs all stages, writes the tables (`--quick` for a short run) |
| `tools/balance/modsim/out/parts_tables.md` | full result tables (434 lines), made by the run |

`sim.py`, `data.json`, the drafts and `run_rifle.py` were not edited. The old scenarios give identical numbers because nothing they use was touched.

Runs per row: 12 for full rows, 3 for screen rows. One full run takes 3.5 minutes. Total simulator time for this work was about 13 minutes.

## How the test works, and what I assumed

| item | value | source |
|---|---|---|
| swarm body | 40 hp, bite 14 every 1.1 s | brief |
| swarm speed | 2.25 to 2.75 m/s | assumed (player walk 2.5) |
| most alive | 80; 20 hunt the player, 5 may bite at once | brief |
| the rest | walk to the wall ring at 6.5 m and gnaw at bite rate | assumed |
| eye hit | kills outright; 4% of hits at 60% aim, 10% at 90% | old sim |
| breaker | 100 hp, shell takes 8%, full damage at the vent in wind-up and 2.5 s after a crash | brief |
| breaker charges | player dodges 60%; each dodge is a crash window | brief |
| breaker timing | walk 2.2 m/s, wind-up 2.4 s at 20 m, charge 12 m/s, hit 45 | assumed |
| siege T2 | 237 swarm in 14 growing waves over 180 s, breakers at 95 s and 140 s | brief, wave shape assumed |
| player | stands still at the camp centre, 100 hp | assumed |
| ammo box | 6 s trip, full refill, no limit on trips | assumed |
| wall limit | 6000 wall harm = the siege is lost | assumed |
| blast guns | player never fires where the blast would reach him | assumed |

Four tests:

| test | what | used for |
|---|---|---|
| T2 | the new siege | held or not, first fall, rounds used |
| K1 | 80 alive at all times for 90 s | kill rate (the siege itself is capped by how fast enemies arrive) |
| C1 | clumps of 12 every 8 s | crowd and chain strength |
| B1 | one breaker alone | time to kill a breaker |

"Held" means the player never went down and wall harm stayed under 6000. "x plain" is the larger of the K1 and C1 ratio against the same gun with no element and no mods.

## 1. The parts table

Structure: Shape x Action x Round + Guidance + one Element, then 3 mod slots. That is 384 layer-1 guns.

I changed the suggested structure in three places.

- Fuse delay moved from the action to the round. A timed round is a kind of round, and it must work on any action.
- The action got a fourth step, belt. Without it rifle and machine gun are the same gun.
- "Single heavy" became bolt. Semi is the base.

Every part is a multiplier on the base pistol: 40 damage, 3.2 rounds/s, 12 in the magazine, 1.5 s reload, 120 carried. One base round kills one swarm body.

### Shape

| part | gives | costs | why it is a trade |
|---|---|---|---|
| bullet | base, one straight round | nothing | the reference |
| pellets | 8 pellets at 25% each (x2 damage per pull up close) | 3.5 degree cone, full damage only to 7 m, 15% at 20 m, 65% rate, half magazine, half carried | best gun at the wall, useless past 11 m |
| lob | one arcing shell, x3 damage, flies over walls | 45% rate, 34% magazine, 20% carried, 20 m/s flight, no eye or vent, cannot fire inside 4 m | huge hit, very few shots, helpless up close |
| sky | 6 full rounds rain on a 6 m zone, x1.35 range | lands 2.2 s later, 75% of pieces can hit, 24% rate, 20% carried, cannot fire inside 7 m | best opener at range, blind to anything fast or near |

### Action

| part | gives | costs | why it is a trade |
|---|---|---|---|
| semi | base | nothing | the reference |
| bolt | x3 damage, x2 range, tighter aim, eye x3, vent x1.8, passes through 2 bodies free | 36% rate, 42% magazine, 32% carried, slow turn | one perfect shot, long gaps |
| auto | x3.1 rate, x3.75 magazine, x2.5 carried | half damage (two hits per body), 25% wider aim, eye x0.75 | steady stream, eats ammo |
| belt | x4.2 rate, x10 magazine, x4 carried | half damage, 60% wider aim, 5.1 s reload, 0.6 s spin-up, slow turn, eye x0.5 | never stops until it stops for 5 s |

### Round

| part | gives | costs | why it is a trade |
|---|---|---|---|
| solid | base | nothing | the reference |
| explosive | blast: 50% of the round's damage to every other body in 1.6 m (radius grows with round size) | direct hit only 50%, 65% rate, half magazine, half carried, no eye or vent, hurts the player at 60% | crowd for single target |
| timed | sticks, 2.5 s later a blast of 100% in a 30% wider radius | direct hit 25%, same costs, kills come 2.5 s late | more damage, you wait for it |

### Guidance (homing, see section 6)

| part | gives | costs |
|---|---|---|
| none | eye and vent hits | you must aim |
| slow seeker (my pick) | never misses a body | no eye or vent, round flies 12 m/s, 60% range, lost if the target dies and nothing is within 8 m |
| lock | never misses a body | no eye or vent, 0.3 s lock on every new target |

### Element (one per gun)

| part | gives | costs | why it is a trade |
|---|---|---|---|
| heat | adds 1.7% heat per point of the round's full damage; at 100% the body bursts | the round does only 60% damage | weaker on a lone target, stronger in a crowd |
| cold | 2.5% cold per point, half of it splashes 2 m; slows up to 50%; at 100% brittle for 4 s (takes x1.5) | 25% smaller magazine; cancels heat one for one | buys time, not kills |
| oil | soaks the body hit and all within 2 m for 8 s | 25% smaller magazine, does nothing by itself | a setup part: needs a heat source |

### Mods (layer 2, three slots, fixed order)

| mod | rule | fits |
|---|---|---|
| spread | 3 shots at 55% each | all |
| pierce | passes on, minus 20% per body | solid rounds on bullet and pellets |
| bounce | jumps to a body within 10 m at 55% | solid rounds on bullet and pellets |
| area | every blast of the gun 50% wider, 30% weaker | guns that make a blast (explosive, timed, heat) |

## 2. The named guns as combinations

| gun | parts | damage | pieces | rounds/s | magazine | reload s | carried | opens fire at m | blast m | paper damage/s |
|---|---|---|---|---|---|---|---|---|---|---|
| pistol | bullet / semi / solid | 40 | 1 | 3.2 | 12 | 1.5 | 120 | 22 | - | 91 |
| rifle | bullet / auto / solid | 20 | 1 | 9.9 | 45 | 2.0 | 315 | 18 | - | 138 |
| machine gun | bullet / belt / solid | 20 | 1 | 13.4 | 120 | 5.1 | 480 | 14 | - | 171 |
| sniper | bullet / bolt / solid | 120 | 1 | 1.15 | 5 | 2.4 | 40 | 45 | - | 89 |
| shotgun | pellets / semi / solid | 10 | 8 | 2.1 | 6 | 2.2 | 60 | 11 | - | 93 |
| auto shotgun | pellets / auto / solid | 5 | 8 | 6.5 | 22 | 3.0 | 154 | 11 | - | 137 |
| launcher | lob / semi / explosive | 120 | 1 | 0.94 | 2 | 2.4 | 12 | 13 | 2.3 | 26 direct |
| time bomb | lob / semi / timed | 120 | 1 | 0.94 | 2 | 2.4 | 12 | 15 | 3.0 | 13 direct |
| sky rain | sky / semi / solid | 40 | 6 | 0.77 | 4 | 2.4 | 24 | 61 | - | 126 |
| homing rifle | bullet / auto / solid / slow seeker | 20 | 1 | 9.9 | 45 | 2.0 | 315 | 27 | - | 138 |
| homing missile | lob / bolt / explosive / lock | 360 | 1 | 0.34 | 1 | 3.8 | 4 | 81 | 3.3 | 26 direct |

The rifle comes out at the recommended numbers from the rifle study: 20 damage here against 10 there, but with the 40 hp body. Rate 10, magazine 45, reload 2.0 s, 315 carried all match.

"Opens fire at" is where one shot has a 35% chance to hit at 60% aim.

## 3. Results per named gun

### Plain guns, 60% aim, 12 runs per row

| gun | K1 kills/s | C1 clump kills/s | siege kills/s | reload share % | at the box % | siege held % | first fall s | wall harm | rounds used | x carried | breakers killed of 2 | breaker alone s |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| pistol | 1.95 | 1.49 | 1.11 | 15 | 7 | 0 | 158 | 10177 | 241 | 2.0 | 2.0 | 11 |
| rifle | 2.72 | 1.56 | 1.36 | 12 | 3 | 0 | 163 | 2181 | 576 | 1.8 | 2.0 | 7 |
| machine gun | 3.09 | 1.41 | 1.32 | 9 | 3 | 0 | 150 | 3896 | 588 | 1.2 | 2.0 | 8 |
| sniper | 2.09 | 1.53 | 1.26 | 29 | 8 | 0 | 153 | 10832 | 110 | 2.7 | 2.0 | 6 |
| shotgun | 1.86 | 1.34 | 0.92 | 21 | 6 | 0 | 127 | 13730 | 123 | 2.1 | 1.8 | 19 |
| auto shotgun | 2.55 | 1.41 | 1.26 | 17 | 5 | 0 | 140 | 3314 | 306 | 2.0 | 2.0 | 18 |
| launcher | 3.10 | 1.22 | 1.20 | 19 | 8 | 0 | 147 | 3970 | 34 | 2.9 | 0.0 | 72 |
| time bomb | 2.78 | 1.43 | 1.12 | 25 | 11 | 0 | 116 | 7742 | 48 | 4.0 | 0.0 | 116 (half the runs fail) |
| sky rain | 2.33 | 1.98 | 1.49 | 24 | 13 | 0 | 171 | 7919 | 75 | 3.1 | 0.0 | 22 |
| homing rifle | 2.86 | 2.39 | 1.41 | 13 | 7 | 0 | 172 | 4066 | 674 | 2.1 | 0.2 | 10 |
| homing missile | 2.55 | 4.97 | 1.56 | 60 | 27 | 0 | 180 | 8666 | 27 | 6.8 | 0.0 | 27 |

Spread:

| measure | lowest | highest | spread |
|---|---|---|---|
| K1 kills/s | 1.86 shotgun | 3.10 launcher | +-25% |
| siege first fall | 116 s time bomb | 180 s homing missile | +-22% |
| siege kills/s | 0.92 shotgun | 1.56 homing missile | +-26% |

Ranking on the siege (first fall): homing missile 180, homing rifle 172, sky rain 171, rifle 163, pistol 158, sniper 153, machine gun 150, launcher 147, auto shotgun 140, shotgun 127, time bomb 116.

Best plain gun: the rifle. It is the only one with low wall harm (2181), both breakers dead, and nothing left alive.
Worst plain gun: the shotgun on the siege (falls at 127 s, 63 swarm left). The time bomb falls first but kills more.

No plain gun holds the siege at 60% aim. At 90% aim none holds either; the rifle and machine gun last to 189 s.
This is right for a hard game only if builds are expected. Every gun uses 1.2 to 6.8 times its carried ammo, so the ammo box is mandatory.

### Best use and weakness

| gun | best use | weakness |
|---|---|---|
| pistol | cheap on ammo (241 rounds), kills breakers | lets the wall die (10177 harm) |
| rifle | all-round, protects the wall | 576 rounds, 1.8 boxes |
| machine gun | highest steady kill rate, 9% reload | 5.1 s reload gets the player killed (falls at 150 s) |
| sniper | fastest breaker kill (6 s), 110 rounds | 29% of the time reloading, wall dies |
| shotgun | cheapest per kill up close | reach 11 m, weakest in the siege, breaker 19 s |
| auto shotgun | holds the wall like a rifle | reach 11 m, breaker 18 s |
| launcher | top kill rate under pressure | cannot kill a breaker (0 of 2), helpless at contact |
| time bomb | big blast for the patient | kills arrive 2.5 s late, first to fall |
| sky rain | best clump opener among solid guns | 13% of the siege at the box, breakers ignored |
| homing rifle | no aim needed | breakers walk through it (0.2 of 2), 674 rounds |
| homing missile | deletes clumps (4.97 kills/s) | 60% of the time reloading, 4 carried |

### Best builds (one element or none, three mods), 60% aim

| gun | best siege build | K1 kills/s | x plain | siege held % | first fall s | wall harm | rounds used | breaker alone s |
|---|---|---|---|---|---|---|---|---|
| pistol | heat spread pierce bounce | 4.46 | 2.29 | 17 | 194 | 413 | 149 | 13 |
| rifle | cold spread pierce bounce | 4.90 | 1.80 | 100 | 215 | 100 | 272 | 6 |
| rifle | heat pierce bounce2 | 5.01 | 1.84 | 100 | 215 | 275 | 293 | 10 |
| machine gun | heat spread pierce bounce | 4.62 | 1.50 | 17 | 181 | 305 | 268 | 10 |
| sniper | cold spread bounce | 4.28 | 2.91 | 33 | 200 | 258 | 80 | 5 |
| sniper | heat spread bounce2 | 4.43 | 3.76 | 25 | 201 | 283 | 77 | 8 |
| shotgun | spread pierce bounce | 3.72 | 2.00 | 0 | 182 | 1124 | 81 | 18 |
| auto shotgun | cold spread pierce bounce | 4.04 | 1.58 | 75 | 210 | 652 | 148 | 18 |
| launcher | area | 3.41 | 1.12 | 0 | 163 | 2812 | 32 | 88 |
| time bomb | area3 | 4.43 | 1.67 | 0 | 171 | 2799 | 51 | 88 |
| sky rain | spread | 3.26 | 1.40 | 0 | 179 | 2874 | 73 | 11 |
| homing rifle | cold spread pierce bounce | 4.71 | 1.65 | 100 | 215 | 1189 | 515 | 9 |
| homing missile | area3 | 4.16 | 1.63 | 0 | 183 | 3657 | 24 | 27 |

Only the automatic bullet and pellet guns hold the siege when built. The rifle is the clear best base.
Launcher, time bomb, sky rain and missile never hold. They cannot stop breakers and have too few useful mods.

## 4. Runaways and dead parts

### Runaways (over x4 of the gun's own plain version)

After tuning: none in 1377 builds.

| gun | builds screened | over x4 | over x3 | strongest | its x |
|---|---|---|---|---|---|
| pistol | 165 | 0 | 0 | heat pierce2 bounce | 2.28 |
| rifle | 165 | 0 | 0 | heat pierce2 bounce | 1.87 |
| machine gun | 165 | 0 | 0 | heat spread pierce bounce | 1.51 |
| sniper | 165 | 0 | 5 | heat spread bounce2 | 3.62 |
| shotgun | 165 | 0 | 0 | cold+heat spread pierce bounce | 2.07 |
| auto shotgun | 165 | 0 | 0 | spread pierce bounce | 1.56 |
| launcher | 60 | 0 | 0 | cold area3 | 1.36 |
| time bomb | 60 | 0 | 0 | oil area3 | 1.64 |
| sky rain | 42 | 0 | 0 | cold spread2 | 1.50 |
| homing rifle | 165 | 0 | 0 | heat pierce2 bounce | 1.75 |
| homing missile | 60 | 0 | 0 | oil+heat area3 | 1.59 |

Before tuning there was one runaway: sniper + heat + spread, x4.5 in clumps (6.9 kills/s).
Cause: a sniper round carries over 100% heat, so every body it passes through bursts, and it passes through three.
Fix applied: burst damage 24 down to 18. The same build is now x3.76.
Fix tested and rejected: removing the bolt's free pierce. The plain sniper collapses (0.78 kills/s).
The sniper heat build is still the one to watch. Its ratio is high partly because the plain sniper is weak in crowds.

### Over-budget layer-1 parts

| part | finding | proposed fix |
|---|---|---|
| explosive or timed round on a bullet | 3.6 to 4.2 kills/s with no mods, about x2 the pistol; bolt + explosive does 8 kills/s on clumps | allow explosive and timed only on lob and sky |
| the same on bullets, second option | - | keep them but a small round makes a tiny blast (30% in 1.2 m) |
| heat on a bullet | x1.36 to x1.86 alone, in 51 of 164 top-build places | fine for now; if it stays the default pick, drop the round to 50% damage |

I trimmed the explosive round once already (blast 80% to 50%, radius 2.2 to 1.6 m, rate 75% to 65%). It was not enough.
The layer-1 table agrees: explosive is in 21 of the top 40 guns, solid in 5.

### Dead parts and dead combinations

| part or combination | number | proposed fix |
|---|---|---|
| oil alone on any solid gun | x0.85 to x0.94 | expected; say so in the part text, or let oil slow bodies 15% |
| oil then heat by turns | x1.35 on the rifle, heat alone is x1.64 | oil must come from the world or a second player, not from the same gun |
| cold alone, kill rate | x0.90 to x1.06 | accept; cold is a survival part (see section 5) |
| heat on the launcher | x0.75 | block heat on explosive rounds, or give them full damage with heat |
| heat on sky rain | x0.95 | same |
| any element on time bomb or missile | x1.00 | elements do nothing there; see question 4 |
| spread on the launcher | x0.77 | block it |
| pellets + explosive | 1.09 kills/s, falls at 51 s | block it |
| lob + solid | 0.19 to 0.55 kills/s | block it; a lob shell needs a blast |
| sky + bolt + solid | 0.97 kills/s | weak but harmless |
| homing with 30% less damage | x0.57 on the pistol | drop this option |
| pellets as a shape | mean 2.09 over 96 guns, never in the top 40 | pellets need a second strength, for example stagger |
| mods on launcher, time bomb, missile | only area fits and matters | they need one more mod of their own |

### Mods one at a time (x plain on K1)

| gun | spread | pierce | bounce | area |
|---|---|---|---|---|
| pistol | 1.39 | 1.16 | 1.35 | - |
| rifle | 1.31 | 1.32 | 1.35 | - |
| machine gun | 1.16 | 1.16 | 1.17 | - |
| sniper | 1.73 | 1.25 | 1.77 | - |
| shotgun | 1.41 | 1.41 | 1.36 | - |
| auto shotgun | 1.37 | 1.31 | 1.28 | - |
| launcher | 0.77 | - | - | 1.16 |
| time bomb | 1.08 | - | - | 1.06 |
| sky rain | 1.43 | - | - | - |

The three mods are even on bullet guns. The best build on almost every bullet gun is "one of each", which is a good sign for variety and a bad sign for choice.

## 5. Heat, cold and oil

### Heat rules that work

| rule | number |
|---|---|
| heat per point of the round's full damage | 1.7% (pistol 68%, rifle 34%, pellet 17%, sniper 204%) |
| heat round's own damage | 60% |
| burst | 18 damage to every body in 2.0 m, the burst body included |
| burst hands on | 35% heat to each body in the blast |
| chain | new bodies only, a body bursts once in its life, one burst blast per body per trigger pull |
| heat fades | holds 3 s after the last hit, then 20% per second |
| a round that kills | still leaves its heat, so the body can burst as it dies |

A round with 100% or more heat makes every hit burst. That is the sniper, the lob shell and the missile.

### Heat alone on each gun

| gun | K1 x plain | C1 x plain | siege first fall s (plain) |
|---|---|---|---|
| pistol | 1.86 | 1.71 | 160 (160) |
| rifle | 1.64 | 1.32 | 195 (171) |
| machine gun | 1.36 | 1.16 | 178 (144) |
| sniper | 1.65 | 2.42 | 178 (167) |
| shotgun | 1.63 | 1.06 | 140 (119) |
| auto shotgun | 1.25 | 1.05 | 153 (130) |
| launcher | 0.75 | 0.63 | 95 (140) |
| sky rain | 0.95 | 0.91 | 152 (168) |
| homing rifle | 1.59 | 1.37 | 195 (180) |

Heat costs breaker time: rifle 7 s to 14 s, sniper 6 s to 8 s. That is the trade and it shows.

### Chain length (share of trigger pulls that burst anything)

| gun | hands on % | bursts per 100 rounds | chain 1 | 2 | 3 | 4-5 | 6-11 | 12+ | mean |
|---|---|---|---|---|---|---|---|---|---|
| pistol | 20 | 14 | 100 | 0 | 0 | 0 | 0 | 0 | 1.0 |
| pistol | 35 | 155 | 57 | 13 | 8 | 8 | 11 | 2 | 2.5 |
| pistol | 60 | 103 | 30 | 17 | 10 | 12 | 22 | 8 | 4.4 |
| rifle | 20 | 6 | 100 | 0 | 0 | 0 | 0 | 0 | 1.0 |
| rifle | 35 | 78 | 50 | 23 | 9 | 9 | 8 | 1 | 2.3 |
| rifle | 60 | 60 | 40 | 15 | 10 | 10 | 22 | 2 | 3.5 |
| sniper | 35 | 311 | 18 | 15 | 41 | 10 | 14 | 2 | 3.5 |
| shotgun | 35 | 112 | 40 | 35 | 14 | 6 | 4 | 1 | 2.2 |
| launcher | 35 | 364 | 4 | 5 | 3 | 10 | 48 | 30 | 8.4 |

At 35% hand-on, half the chains are one burst and about one in ten runs past six. That reads as "usually a pop, sometimes a show".
At 60% chains are longer but the gun gets weaker (rifle x1.40 against x1.61). Bodies burst early for 18 damage and waste their one burst.
At 20% there are no chains at all.

### Heat has a cliff

| rifle, heat per round | K1 x plain | siege first fall s |
|---|---|---|
| 20% | 0.54 | 121 |
| 34% (draft) | 1.61 | 183 |
| 68% | 1.82 | 215 |

Below the point where a body bursts before it dies, heat is a pure loss. Above it, heat is a strong gain. There is little middle ground.
The rule that fixes the low side is "a round that kills still leaves its heat". Keep that rule.

### Does heat make a runaway?

No, after burst damage went to 18. Strongest heat builds: sniper x3.76, pistol x2.29, rifle x1.85.
Heat is still the most picked element: in 51 of 164 top-build places, against cold 35 and oil 14.

### Cold

Cold does not raise kill rate (x0.90 to x1.06). It buys time.

| gun, build "spread pierce bounce" | element | siege held % | wall harm |
|---|---|---|---|
| rifle | cold | 100 | 100 |
| rifle | heat (pierce bounce2) | 100 | 275 |
| auto shotgun | cold | 75 | 652 |
| auto shotgun | heat | 0 | 1001 |
| homing rifle | cold | 100 | 1189 |

Cold builds give the lowest wall harm in the table and do not slow the breaker kill (6 s, heat is 10 s).
So cold is the defender's element and heat is the killer's element. That is a real choice.
Cold and heat cancel one for one, so one gun cannot stack both. By turns they score between the two.

### Oil

Oil on a solid gun is a dead part: x0.85 to x0.94.
Oil plus an explosive round works without any second rule: auto + explosive + oil does 4.34 kills/s against 3.65 without oil (x1.2). The blast lights the soaked bodies.
Oil then heat from the same gun is worse than heat alone, because half the magazines do no heat.
My position: oil should not be a gun part in the first version. It should be a world thing (barrels, pools, leaking machines) that heat guns and blasts set off.

### One copy of each rule

Heat, cold and oil all act on one number per body (heat level, minus cold) and one flag (soaked). There is no second burn or freeze system.

## 6. Homing

All options: the round flies to the body's middle, so it never hits the eye or the vent.

### K1 kill rate against the same gun without homing

| gun | free (control) 60% / 90% | 30% less damage | 40% fewer rounds | 0.3 s lock | slow seeker 60% / 90% |
|---|---|---|---|---|---|
| pistol | 1.12 / 1.02 | 0.57 | 0.91 | 0.95 | 1.05 / 0.96 |
| rifle | 1.13 / 1.02 | 0.78 | 0.92 | 0.85 | 1.05 / 0.92 |
| machine gun | 1.14 / 1.11 | 0.82 | 0.94 | 0.85 | 1.03 / 0.97 |
| sniper | 1.03 / 1.02 | 1.03 | 0.85 | 0.91 | 1.02 / 1.01 |
| shotgun | 1.05 / 0.98 | 0.72 | 0.85 | 0.90 | 1.05 / 0.99 |
| auto shotgun | 1.04 / 0.91 | 0.73 | 0.82 | 0.81 | 1.04 / 0.92 |
| launcher | 1.11 / 1.09 | 1.09 | 1.07 | 1.08 | 1.09 / 1.06 |
| time bomb | 1.09 / 1.13 | 1.09 | 1.07 | 1.12 | 1.05 / 1.10 |
| sky rain | 1.33 / 1.32 | 0.60 | 1.10 | 1.15 | 1.31 / 1.30 |

### Is aim still worth it? 60% aim with homing against 90% aim without (K1)

| gun | free | slow seeker | lock |
|---|---|---|---|
| pistol | 1.00 | 0.94 | 0.84 |
| rifle | 0.98 | 0.91 | 0.73 |
| machine gun | 1.01 | 0.92 | 0.76 |
| auto shotgun | 0.87 | 0.87 | 0.68 |

### Verdict

- Free homing makes a 60% player equal to a 90% player. Aim becomes pointless. Reject.
- 30% less damage breaks the one-shot kill and halves the gun. Reject.
- 40% fewer rounds is a flat loss at both skills. Nobody takes it. Reject.
- 0.3 s lock is a loss at both skills on bullet guns (x0.85 and x0.75). Too costly on fast guns.
- Slow seeker round is the one that works. It gives x1.05 to weak aim and x0.92 to good aim, and good aim stays 6 to 13% ahead.

The slow seeker also has a second, real cost that the kill rate hides. The homing rifle kills 0.2 of 2 breakers in the siege, where the plain rifle kills 2.0. It also uses 674 rounds against 576.

On lob and sky guns every homing option is a gain (x1.05 to x1.33). Those shells already miss a lot, so a seeker is pure profit.
There the cost must be bigger. I used a 0.3 s lock for the missile and it still gains.
Two more problems on shells:

- A homing time bomb kills a breaker in 17 s against 116 s. It sticks every time. That needs a rule (a stuck bomb on the shell counts as a shell hit).
- Homing sky rain gains x1.3. Proposed: rain cannot take guidance at all.

My position: one homing part, the slow seeker, on bullet and pellet guns. On lob it becomes the missile with a longer lock (try 0.8 s). Not on sky.

## 7. What the simulator cannot judge

- Fun and feel. It cannot tell whether a chain burst or a 2.5 s fuse feels good.
- Player movement. The player stands still. Kiting, retreating and dodging the swarm are not in it. Slow guns and blast guns will play better than they score.
- Hurting yourself. I assumed the player never fires a blast too close. Real players will.
- Aim skill in practice. Skill is a fixed spread. Sniper and sky rain depend on real aim far more than this shows.
- The breaker. The shell takes 8%, and an automatic does 200 damage/s, so shell hits alone kill a breaker in 7 to 9 s. The vent barely matters for automatics. That is a breaker design issue, not a gun issue.
- Line of sight, walls and height. Lob and sky fly over cover; that value is not counted.
- Co-op. Oil from one player and heat from another is not tested beyond "by turns".
- The wall limit of 6000 and the box trip of 6 s are my guesses. "Held" moves if they move.
- Ammo cost. Every round costs the same here. A lob shell and a rifle round will not cost the same to craft.

### The five questions the director most needs to answer

1. Should no plain gun hold the siege? Today a plain gun always falls and a built rifle always holds. Is a build mandatory by this siege, or should a good plain gun scrape through?
2. Explosive rounds on bullets: remove (lob and sky only), or keep with a tiny blast? They are about x2 as they stand.
3. Is oil a gun part or a world thing? The sim says it is dead on a gun and good as a setup for blasts.
4. Homing: is "a little help for weak aim, a loss for good aim, bad against breakers" the right place? Or do you want homing as a strong pick with a harsher cost?
5. May the breaker die to shell hits from an automatic in 8 s? If the vent should matter, the shell must take less (try 3%) or have its own plate that breaks first.

## 8. Smallest first slice

Four parts on top of the base pistol.

| part | slot | what it proves |
|---|---|---|
| auto | action | pistol becomes rifle: layer 1 changes what the gun is |
| pellets | shape | shotgun and, with auto, the auto shotgun: two slots multiply |
| heat | element | heat build-up, the burst and the chain |
| pierce | mod | layer 2 sits on top of any of them |

That gives 4 guns (pistol, rifle, shotgun, auto shotgun), each with or without heat, each with or without pierce: 16 guns from 4 parts.
All of them use the same straight-line hit code. No arc, no fuse, no guidance, no blast from the round.
The only new system is heat on bodies.
If three parts is the limit, drop pierce.

Why not the launcher first: it needs arcs, blasts and self-harm rules, and it is the least settled gun in this draft.
Why not homing first: its cost depends on round speed, which needs flying rounds.

## Changes made during the work

| change | from | to | why |
|---|---|---|---|
| base damage | 24 | 40 | one round kills one body; spread across guns fell from x8 to +-25% |
| auto and belt damage | - | half | two hits per body |
| bolt | - | x3 damage and 2 free pierces | the sniper was dead in crowds |
| explosive blast | 80% in 2.2 m | 50% in 1.6 m | over budget on bullets |
| heat per point | 2.5% | 1.7% | heat was x2.4 alone |
| burst | 30 damage in 2.5 m, 40% handed on | 18 in 2.0 m, 35% | sniper heat runaway at x4.5 |
| cold and oil cost | less damage | 25% smaller magazine, 2 m splash | both were a pure loss |
| heat and cold fading | steady fade | hold 3 s, then fade | slow guns could never fill a body |
