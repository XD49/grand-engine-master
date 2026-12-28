# Weapon mods: simulator results and DRAFT 1 numbers

Date: 2026-12-19. Status: DRAFT for the director. Nothing here is in the game.

Code and data: `tools\balance\modsim\` (README there). One command re-runs everything: `python run_all.py` (about 7 minutes).
Full tables: `tools\balance\modsim\out\tables.md`. Full enumerations: the four csv files beside this report.

| csv | what | rows |
|---|---|---|
| `weapon-mods-sim-asplayed-fixed.csv` | today's five mods, today's numbers, today's fixed order | 1,008 builds x 2 skills, 12 seeds |
| `weapon-mods-sim-asplayed-seq.csv` | the same in slot-sequence mode, every order that matters | 14,077 builds; 2 seeds each, the best 766 on 10 seeds and both skills |
| `weapon-mods-sim-draft1-fixed.csv` | the five mods with DRAFT 1 | 1,008 builds x 2 skills, 12 seeds |
| `weapon-mods-sim-draft1-extended.csv` | DRAFT 1 + ten candidate mods | 32,352 builds; 1 seed each, the best 2,252 on 9 seeds and both skills |

The column `runs` says how many seeds a row stands on. Rows on 1-2 seeds are a screen, not a verdict.

Words used below. **Power** = kills per second while enemies are on the field; on the big enemy, damage per second. **x bare** = power / the bare frame's power on the same scenario. **Bites** = enemies that reached the player. **Down** = share of runs where the player's 100 hp ran out.

---

## 1. Assumptions

Read these first. Every result depends on them.

**Copied from the code (LoopGun.cs, GunDummy.cs on `origin/survival/loop-g`).**
- Pistol: 10 damage, weak point x2, magazine 14, reload 1.4 s, range 90 m.
- Launcher: blast 30 in 3 m, reload 2.6 s, shell speed 24 m/s, self-damage from your own blast.
- Axe: 20 damage, reach 2.6 m, arc 70 degrees, swing 1.5 s, hit at 70% of the swing. Bare, it hits only the nearest body in the arc.
- The five mods and their numbers, the fixed resolve order, the hit list per pellet, the launcher's three "seconds" per burst copy.
- Swarm: 20 hp, 3.24-3.6 m/s, bites 8 at 1 m and is then gone. Player: 100 hp, regen 10/s after 3 s.
- Ammo: 6 magazines, 8 shells, and the pile gives one more every 5 s.

**Assumed by me.**
- The world is flat 2D. The player stands still at the pile. Enemies walk straight in. No walls, no cover, no cold.
- Fire cadence: one pistol shot per 0.25 s plus aim time. The code only has a 0.12 s floor.
- Aim: a Gaussian angle error per shot. "60%" and "90%" = the chance to hit one 0.5 m body at 12 m. A miss can hit another body on the line. Turning costs time (0.2 s per radian at 60%, 0.1 at 90%).
- Target choice: nearest, with a cost for turning. The launcher aims at the densest group near the front. Big enemies get priority inside 12 m.
- Launcher shells land with a side error and a larger depth error (ground aiming).
- The axe swing is timed to meet the first enemy, with a timing error.
- The charging breaker (300 hp) and the big enemy (1000 hp, 1.2 m/s) are not in the game. Their size, speed and bite are placeholders.
- Scenario S2 uses the game's own rush clump: 12 bodies inside about 1.6 m. It is very dense. Every area effect looks its best there.

**Scenarios.** S1 ring of 40 from 30 m. S2 clumps of 12 every 6 s for 60 s. S3 line of 20 abreast. S4 one 1000 hp enemy. S5 siege: 120 swarm over 60 s from three sides plus the breaker.

---

## 2. As played (today's numbers, fixed order)

### Bare frames, 60% skill

| frame | S1 power | S2 | S3 | S4 dps | S5 | note |
|---|---|---|---|---|---|---|
| pistol | 0.86 | 1.35 | 1.06 | 32.3 | 0.83 | overrun on every swarm scenario (12-65 bites) |
| launcher | 1.05 | 3.61 | 3.08 | 7.6 | 0.64 | already holds S2 and S3 with no mods; 135 s to kill the big enemy |
| axe | 0.11 | 0.16 | 0.13 | 13.6 | 0.27 | one kill per swing; overrun everywhere |

### Runaways

| frame | builds over x4 | worst | why |
|---|---|---|---|
| pistol | 133 of 336 | spread+pierce+bounce2+burst+area: **x8.4** on S2, 3.6 kills per shot, up to 39 effects per pull | Every landing pops a burst. Bursts from one pull overlap on the same bodies. |
| launcher | 47 of 462 | spread+bounce+burst3: **x5.9** on the big enemy (S4) | Three shells, each with nine seconds, all re-hit the one big body. This is a clear-type build topping the single-target chart. |
| axe | 85 of 210 | pierce+burst+area4: **x24.8** on S3 | The sweep hits N bodies. Each pops a burst on all the others. Damage grows with N squared. |

All three runaways are the same thing: **one enemy takes many burst blasts from one trigger pull.** That is the director's "same enemy hit twice by one shot's chain", arriving through the burst's blast instead of through the direct hit.

### Dead and near-dead

No mod is dead in every build. These are dead as played:

| what | number | why |
|---|---|---|
| Axe + bigger area alone | 0 kills | 20 x 0.7 = 14 damage. Swarm has 20 hp. The swing no longer kills. |
| Axe + burst alone | 0 kills | 20 x 0.8 = 16. Same breakpoint. |
| Axe + pierce alone, axe + bounce alone | x1.00 | The carried hit (16 or 13) does not kill either. |
| Spread, 3 or more copies | x0.9 falling to x0.0 at 6 | 0.55 per copy. Three copies = 1.7 damage per pellet. |
| Launcher + area, 4 or more copies | falls to x0.0 at 6 | 0.7 per copy drops the blast under 20. Radius 34 m at 6 copies also hurts the player. |
| Any mod on the axe against the big enemy | x1.00 at best | Nothing in the list adds single-target damage. |
| Burst on the pistol against the big enemy | x0.79 | The hit pays 0.8 and the blast skips the body it landed on. |

**Breakpoints rule this system.** Swarm hp 20 sits exactly on pistol 10 and axe 20. Any damage cut costs a whole extra hit. Any small damage gain buys nothing.

### A quirk in the code

With bigger area on the axe, the sweep skips any body a bounce or pierce already reached this swing. That body takes the weaker carried hit instead of the full swing. So bounce and pierce can steal kills from the sweep. The simulator copies this. It looks unintended.

### Skill and ammo

- Skill moves the bare pistol by 10-35%. It moves the top builds less. Chain builds need less aim. The same families of builds lead at both levels, though the exact top build often differs.
- Pistol ammo never runs out in any scenario. The pile refills faster than any build spends. Only the launcher runs dry, about 6 s in the siege. So "ammo matters" cannot be tested on this bench. Kills per shot is in the csv for when ammo is scarce.
- The best as-played pistol build passes the siege with 0.7 bites and never goes down, at 60% skill.

---

## 3. Fixed order against slot sequence

### The sequence rules I modelled

The idea is not specified, so I defined it. Change these and the results change.

1. Ordered mods: spread, pierce, bounce, burst. Bigger area works the same in any slot.
2. At the muzzle: leading spreads fan the shot. Leading bursts are live from the first hit.
3. At each impact the body takes the hit, plus the burst blast if a burst is live. Then the projectile reads its next slot.
4. Burst read mid-chain: live from here on, and it pops at this landing.
5. Pierce: on, straight, to the next body not yet hit. Bounce: to the nearest body not yet hit within 10 m.
6. Spread read mid-chain: the projectile splits to the three nearest bodies not yet hit, at x0.55 each. Each carries the remaining slots.
7. A move with no target ends the projectile. Slots left over are wasted.
8. Launcher: the detonation is the impact. Axe: each body the swing hits is an impact.

So in sequence mode chain length adds up (six slots = about seven landings). In fixed mode it multiplies (every pierced body starts its own bounce chain).

### What changes

| | fixed order | slot sequence |
|---|---|---|
| builds to balance (five mods) | 1,008 | 14,077 |
| pistol top | x8.4 (S2) | x9.6 (S2): burst>burst>pierce>spread>spread>area |
| pistol on the ring (S1) | x2.4 | **x4.5**: burst>bounce>spread>spread>spread>area |
| launcher top on swarm | x3.9 (S1) | **x5.5** (S1): spread>bounce>spread>spread>spread>spread, over 1,000 effects in one shot |
| launcher on the big enemy | x5.9 | x5.9 (same build, burst first) |
| axe | x24.8 | x25.4 |
| same mods, best order / worst order, median | 1.0 by definition | pistol 1.6, launcher 2.3, axe 1.3 |
| sets of mods where order changes power by 1.5x or more | none | pistol 62%, launcher 75%, axe 40% |

- **Richer: sequence.** One set of mods is several builds. "Burst first" and "split late" are real choices. A spread late in the chain is a new thing: the shot splits after it has found the crowd.
- **Harder to balance: sequence, clearly.** Fourteen times the builds. The top is higher on every swarm scenario. Mid-chain spread multiplies everything after it, and the worst case is over a thousand effects from one shell.
- **Harder to explain: sequence.** A wasted slot (no target for a pierce) kills the rest of the chain. Players will hit this and not see why.
- The burst runaway is the same in both modes. Sequence does not fix it.
- My view: sequence is the more interesting system, and it is a second balance job on top of the first. Lock fixed order first. If sequence is tried, cap mid-chain spread (for example one split per shot) before anything else.

---

## 4. DRAFT 1 numbers

The search (coordinate descent over nine numbers, `tune.py`) found that **no number change fixes the runaways as cheaply as one rule.** With the rule in, today's numbers are already close to budget.

### Old to new

| what | old | new | why |
|---|---|---|---|
| RULE: burst once per shot | off | **on** | One enemy takes at most one burst blast from one trigger pull. This alone takes the pistol top from x8.4 to about x4.4 and removes the launcher's big-enemy runaway. |
| RULE: the plain axe sweeps | nearest body only | **every body in its 70 degree arc** | The bare axe kills one body per 1.5 s. Any ratio against that is meaningless (x25). With the sweep in the frame, mods add 2-3x like on the other frames. |
| Axe damage | 20 | **30** | Headroom over the 20 hp breakpoint. One area copy (x0.7 = 21) or one burst (x0.8 = 24) still kills in one swing. |
| Bounce: damage carried | 0.65 | **0.55** | Bounce is the strongest multiplier on pistol and launcher. This takes the last 5-10% off both tops. |
| Burst blast share, burst hit share, pierce cost, spread damage, area size and damage | 0.45, 0.80, 0.20, 0.55, x1.5, x0.7 | unchanged | The search moved none of them for a gain worth the change. |

Next lever if the pistol top should be lower: burst blast share 0.45 to 0.35 takes it from x4.0 to x3.7. It also makes burst weak on the launcher, so I left it.

### Targets, before and after (60% skill, 12 seeds)

| target | as played | DRAFT 1 |
|---|---|---|
| Six-mod top about 3-4x bare | pistol 8.4, launcher 5.9, axe 24.8 | pistol **4.0**, launcher **3.7**, axe **2.4** (3.1 with five mods) |
| Builds over x4 | 133 / 47 / 85 | 3 / 0 / 0 (the three are x4.0) |
| No build top-3 on a swarm scenario and on the big enemy | none (but a clear build led the big-enemy chart) | none |
| Every mod in a top-10 somewhere | yes | yes |
| No mod strictly dominated | none | none |
| Best swarm build fails the siege sometimes | **no**: never down at 120 swarm | **no** at 120. **Yes** at 140: down in 75-92% of runs. Always at 180. |
| Ammo matters | cannot be tested: the pile outpaces every build | same |

The siege is a threshold, not a slope. At 120 swarm in 60 s the best pistol build keeps up and takes 3 bites. At 140 it falls behind and goes down most runs. To make the target true, the siege needs about 130-140 swarm, or the build budget must drop under 3x. This is a scenario number, not a mod number.

### Spread of build power (best x bare of each build)

| set | frame | under 1 | 1-2 | 2-3 | 3-4 | 4-6 | 6-10 | over 10 | median | top |
|---|---|---|---|---|---|---|---|---|---|---|
| as played | pistol | 13 | 46 | 84 | 60 | 102 | 31 | 0 | 3.46 | 8.35 |
| DRAFT 1 | pistol | 20 | 95 | 117 | 101 | 3 | 0 | 0 | 2.40 | 4.03 |
| as played | launcher | 31 | 207 | 120 | 57 | 47 | 0 | 0 | 1.97 | 5.88 |
| DRAFT 1 | launcher | 87 | 305 | 64 | 6 | 0 | 0 | 0 | 1.31 | 3.74 |
| as played | axe | 82 | 33 | 7 | 1 | 8 | 5 | 74 | 1.06 | 24.84 |
| DRAFT 1 | axe | 127 | 73 | 9 | 1 | 0 | 0 | 0 | 0.73 | 3.14 |

### What DRAFT 1 does not fix. Be aware.

- **Launcher: most builds barely beat bare** (median x1.3). The bare launcher is already a swarm weapon. Only spread + bounce + area builds reach 3x, and only on the ring.
- **Axe: most builds are worse than bare** (median x0.7). Bounce alone is x0.6-0.8 because of the sweep quirk above. Area is the only strong axe mod. The axe still gets overrun on every scenario except the line. A standing player is unfair to a melee weapon, so do not read the axe numbers as a verdict.
- **Nothing in the five mods is a single-target mod.** On the big enemy the pistol's best is one spread (x1.5, all pellets land on the big body). The axe has nothing. The launcher's best (spread+pierce+bounce, x2.5) kills the player with its own blasts in every run.
- **No build holds the ring.** The best takes 6 bites (launcher) or 27 (pistol). Turning time decides S1, not the mods.
- Stacking spread past two copies and area past three is still a trap.

---

## 5. Extended mod list (ten candidates)

These are the candidates the three studies rank highest that I could model. Numbers are first guesses plus one tuning pass. **This list is not balanced.** See the runaways under the table.

Drawbacks avoid small damage cuts on purpose. With 20 hp swarm and a 10 damage pistol, a 10% cut costs a whole extra bullet.
The launcher counts as projectile and blast, so it takes the projectile mods too. The last column is one mod alone on one seed: a rough guide only.

| mod | fits | upside | drawback | draft numbers | alone, best x bare (pistol / launcher / axe) |
|---|---|---|---|---|---|
| Kill blast | all | an enemy that dies bursts for part of its life | slower fire | 10% of the victim's max life in 2 m; fire interval x1.15 | 1.3 S2 / 1.1 / 1.1 |
| Heavy rounds | projectile, blast | double damage | much slower fire | damage x2.0; interval x1.75 | 1.5 S5 / 1.7 S4 / - |
| Rapid fire | all | faster fire | wilder aim | interval x0.8; aim error x1.5 | 1.4 S3 / 3.0 S1 (1 seed) / 1.3 S4 |
| Focus | blast, slash; or with a burst or kill blast | smaller, harder blast | less area | area x0.75; area damage x1.35 | - / 1.5 S4 / 1.4 S4 |
| Fork | projectile | after the first hit, two more shots fork off | slower fire | 2 forks at 30 degrees, 10 m, x0.6 damage; interval x1.15 | 1.4 S2 / 2.5 S4 / - |
| Point blank | projectile | double damage close | half damage far | x2.0 inside 5 m, falling to x0.5 at 15 m | 1.7 S5 / 2.2 S4 / - |
| Long shot | projectile | more damage far | less damage close | x1.6 beyond 18 m, falling to x0.6 inside 6 m | 0.9 (dead alone) / 1.2 S2 / - |
| Cull | all | finishes enemies at low life | slower fire | kills at 15% life or less; interval x1.1 | 1.1 S4 / 1.2 S4 / 1.1 |
| Linger patch | blast; or with a burst or kill blast | the blast leaves a burning patch | weaker blast | 3 s, 25% of blast damage per second, blast x0.75, 6 patches at most | - / 1.5 S4 / - |
| Frenzy | all | each kill speeds fire for 4 s | slower at rest | +5% per kill, 10 kills at most; base interval x1.15 | 1.1 / 1.2 S2 / 1.1 S5 |

Enumeration: every build of 0-6 mods, fixed order, DRAFT 1 rules. **Capped:** each of the five current mods at 2 copies, each candidate at 1 copy. 32,352 builds. Uncapped it is in the millions. Not tested: strict dominance (the refined set is too thin for the swap test), and sequence mode.

### What the extended list does

| frame | builds over x4 (of the refined set) | top | the runaway |
|---|---|---|---|
| pistol | 294 of 772 | **x9.9** on S2: pierce+bounce+burst+kill blast+long shot+cull | Kill blast + burst + cull in a dense clump is a chain reaction. Two shots wipe twelve bodies. |
| launcher | 226 of 866 | **x7.9** on the big enemy: spread+heavy+rapid+focus+point blank+linger | Five single-target multipliers stack. The big enemy stands inside 5 m, so point blank is a flat x2. |
| axe | 0 of 614 | x3.9 on S3: pierce2+burst+area+kill blast+cull | Inside the budget. |

- **Every candidate is in a top-10 on some scenario on some frame** (among the refined builds). Weakest: long shot on the pistol (dead alone, only works with heavy or against the big enemy), frenzy (never adds more than x1.7), focus on the pistol (x1.3).
- **The new mods give the single-target role the five lack.** Pistol spread+heavy+rapid+long shot+cull: x3.3 on the big enemy, 10 s to kill it instead of 31 s, and only x1.2-2.1 on swarms. That is the wanted shape.
- **The budget breaks as soon as there are enough multipliers of one kind.** Six different "more damage to one target" mods multiply to x8. Six different "more area" mods do the same in a clump. This is the Path of Exile lesson from the method study. A cap of 3-4x needs either fewer slots, or fewer mods of one kind per build, or smaller numbers on every mod (about x1.25 each).
- Levers for the next pass: kill blast must not chain from a kill that a kill blast made (or 5% life). Point blank x1.5, or not on blast frames. Linger must not stack patches from one shot on one body.

---

## 6. Named builds

Numbers: x bare at 60% skill. DRAFT 1 rules and numbers. E = uses candidate mods.

| # | name | frame | mods | how it plays | strong | weak |
|---|---|---|---|---|---|---|
| 1 | Ricochet | pistol | pierce2 + bounce3 + burst | One round threads the clump, hops three times, pops at each stop. 1.5 kills per shot. | S2 x4.0, S3 x2.9 | big enemy x0.8; ring x1.5, 28 bites |
| 2 | Scatter chain | pistol | spread + bounce4 + burst | Three pellets, each hopping four times. Forgives bad aim. | S3 x3.0, S2 x3.5, siege x2.1 | ring x1.5; big enemy x1.2 |
| 3 | Gate holder | pistol | spread + pierce3 + bounce2 | No burst, no blast near you. Steady, cheap, 0.7 kills per shot for a whole siege. | siege: 3 bites, never down at 120 | down 83% at 140 swarm; ring x1.3 |
| 4 | Scattergun | pistol | spread | Three pellets, all on one big body. The only five-mod answer to a big enemy. | big enemy x1.5 (21 s kill) | ring x0.8; a second spread makes it worse |
| 5 | Carpet | launcher | spread + bounce2 + area3 | Three wide shells that skip on. 11 kills per shell. | ring x3.7, 6 bites: the best ring build | S2 x1.0; big enemy x0.5; siege 58 bites |
| 6 | Skip shell | launcher | spread + bounce3 | Normal-size blasts that skip three times. The all-round launcher. | big enemy x2.2, siege x2.1, S2 x1.7 | nothing over x2.2; siege still 31 bites |
| 7 | Bunker buster | launcher | spread + pierce + bounce | Shells that go off twice on a big body. | big enemy x2.5 (54 s kill) | you go down from your own blasts every run |
| 8 | Reaper | axe | area5 | A 20 m, 300 degree sweep for 5 damage. Four swings to kill, but it hits everything. | S3 x3.1, 1 bite; ring x2.5 | big enemy x0.2; siege x0.8 |
| 9 | Wide cleaver | axe | area3 | 8.8 m sweep at 10 damage. | ring x2.9 | big enemy x0.3; overrun on S2 (44 bites) |
| 10 | Cleaver | axe | pierce3 + burst | Each swept body is cut through to the ones behind, with a pop. 14 kills per swing on the line. | S3 x2.0, S2 x1.8 | still overrun: 38 bites on S2, 74 in the siege |
| 11 | Powder keg (E) | pistol | pierce + bounce + burst + kill blast + long shot + cull | One or two rounds into a clump and the clump finishes itself. 5 kills per shot. | S2 **x9.9**: a runaway | big enemy x0.65; ring x1.2; siege 35 bites |
| 12 | Big-game pistol (E) | pistol | spread + heavy + rapid + long shot + cull | Slow, heavy shots from far away. The big enemy dies in 10 s. | big enemy x3.3 | ring x1.2; swarms x1.6-2.1 |
| 13 | Doorman (E) | pistol | bounce2 + burst + point blank | Let them come to 5 m, then every round kills and hops. | siege: 1 bite; S3 x3.1; ring x2.2 | big enemy x1.1; down 83% at 140 swarm |
| 14 | Siege mortar (E) | launcher | spread + heavy + rapid + focus + point blank + linger | Tight, heavy shells dropped at your own feet on a big body. | big enemy **x7.9**: a runaway (22 s kill) | S2 x0.7, S3 x0.6; down in 67% of runs from its own blasts |
| 15 | Fire carpet (E) | launcher | spread + bounce2 + area2 + kill blast | Carpet, plus every kill bursts. | ring x4.5, 1 bite | big enemy x0.8; siege 33 bites |

Distinct roles found: clump clear (1, 11), forgiving clear (2), siege holding (3, 13), big-enemy killing (4, 7, 12, 14), ring clear (5, 15), all-round (6), melee crowd (8, 9, 10). No build is good at both a swarm and the big enemy. That part of the design works.

---

## 7. What the simulator cannot tell

- **Feel.** Whether a chain reads, sounds or looks good. Whether 39 effects from one pull is a thrill or a mess. Nothing here measures fun.
- **Aiming under pressure.** The aim error is the same calm number at 30 m and at 2 m with ten bodies on you. Real players get worse, and differently per weapon.
- **Movement.** The player never moves. Backing off, circling, kiting and dodging are the whole game for the axe and half of it for the launcher (minimum safe range). The axe results are the least trustworthy here.
- **Walls, terrain, line of sight.** None. The siege "without walls" is the only siege I can run.
- **Cold, stamina, weight, carried ammo.** None. Ammo never binds because the player stands on the pile.
- **The breaker and the big enemy.** They are guesses. A big enemy that charges, or one with a weak point, changes the single-target chart.
- **Enemy behaviour.** Swarm walk straight in. No flanking, no spreading out when shot at. Spread-out enemies would cut every clear build hard. S2's clump is as dense as it gets.
- **Target choice.** The model player picks sensible targets instantly. It never panics and never tunnels.
- **The axe timing model is weak.** The bare DRAFT 1 axe scores worse at 90% skill than at 60% on three scenarios. That is an artefact of swing timing, not a finding.
- **Sequence mode is my definition.** A different rule for mid-chain spread or for wasted slots gives different winners.
- **Noise.** 12 seeds. Differences under about 5% between builds are not real. The staged sets (sequence, extended) rank the long tail on 1-2 seeds.
- **Kills per shot is measured but never limits anything** on this bench.

Honestly not modelled at all: status effects (slow, burn, freeze), knockback and stagger, damage over time other than the linger patch, anything that depends on enemy reactions, and co-op.

---

## 8. Open questions for the director

1. **Burst once per shot.** One enemy takes one burst blast per trigger pull. This is the main fix. Is that the rule you meant by "not hit twice by one shot's chain"?
2. **The plain axe sweeps its whole arc.** Yes or no? If no, the axe cannot have a sane budget, because the bare swing kills one body.
3. **Axe damage 20 to 30**, or swarm hp off the round number (18 or 22)? Either moves the breakpoint. Today every small cut on the axe is a dead mod.
4. **Sweep first, then chains?** Today a bounce or pierce can steal a body from the sweep and hit it weaker. Bug or intended?
5. **Siege size.** 120 swarm is always held by a 4x build. 140 is usually lost. Which do you want the first siege to be?
6. **Fixed order or slot sequence?** Sequence is richer and about twice the balance work. If sequence: one mid-chain split per shot, or free?
7. **Single-target mods.** The five have none. Which of heavy, long shot, point blank, cull, focus should come first?
8. **Kill blast.** It is the most fun-looking candidate and the worst runaway. May a kill blast's kill cause another kill blast?
9. **Should the launcher hurt its user this much?** Every strong launcher build against the big enemy puts the player down with its own blasts.
10. **The budget with more mods.** With fifteen mods, 3-4x holds only with a limit per kind (for example two "area" mods and two "single-target" mods per weapon) or with about x1.25 per mod. Which way?
