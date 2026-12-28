# Weapon system, first draft (for the director's approval)

Lead, 2026-12-19. Nothing here is in the game. Nothing is built until the director says yes.

Sources: the proof of concept he played (GUN-PLAY 1-3), three Path of Exile studies, the simulator results (`weapon-mods-sim-results.md`), and the projectile-system reel.

---

## 1. The idea in five lines

1. A **weapon** is a frame. A frame carries one or two **attacks**.
2. An attack has a **type**: projectile, blast, or slash.
3. A frame has up to **six slots**. A slot holds a **mod**.
4. A mod has **tags** (which types it fits), an **upside**, and a **drawback**.
5. The fun is the **combination**: a chain that runs through a crowd on one trigger pull.

## 2. What is decided, and what is only proposed

| Decided by the director | Proposed here (needs his yes) |
|---|---|
| Frames + six mod slots with drawbacks | The rules in section 4 |
| Type tags: projectile, blast, slash | The numbers in section 5 |
| The burst-and-bounce chain stays | The new mods in section 6 |
| The axe always swings, and also cuts wood | Slot sequence as a second step, not the first |
| An ammo box prepared before the siege | The build order in section 8 |
| This was a proof of concept; the real build is planned first | |

## 3. How it is built (the reel's method)

- A projectile is **one row of numbers**: position, direction, speed, damage, hits left, and two lists.
- **List 1, in flight:** straight, gravity, homing, and later orbit or return.
- **List 2, on landing:** burst, bounce, pierce, split, kill blast, and so on.
- One loop moves every row. One draw call paints them. A finished row is reused.
- It is the method the swarm already uses, so 200 enemies and several hundred projectiles fit the frame.
- A new mod is one small behaviour added to a list. It combines with the others without new code per pair.
- The axe is not a projectile. Its swing makes a list of bodies in the arc, and each body is a "landing" that runs the same List 2.
- Every effect is seen and heard: a tracer or shell in flight, a mark and a sound at each landing, a distinct pop for a burst.

**Cons:** free combination is what makes balance hard. Some pairs still need a written rule. The first version costs more than patching the proof of concept.

## 4. The rules (few, and on purpose)

1. **A chain may only move to a new enemy.** One enemy is landed on once per trigger pull.
2. **One enemy takes at most one burst blast per trigger pull.** The chain still pops at every landing. Overlapping blasts on the same body count once.
3. **A blast is not a landing.** It never starts another burst or bounce. This is the only true runaway.
4. **Fixed order first:** spread at the muzzle, pierce along the line, landing, burst, bounce, burst again.
5. **A hard cap on effects per pull, and a short ripple delay between landings.** They are for frame rate and for reading the chain, not for balance.
6. **Chain builds are weak against one big enemy, on purpose.** The wall breaker and the colossal enemy need a different weapon.
7. **The plain axe hits every body in its arc.** Without this the axe has no sane budget.

Rule 2 is the important one. The simulator found that all three runaways were the same fault: one enemy eating many blasts from one pull. That one rule brought the strongest pistol build from 8.4 times a bare pistol to about 4.4, with no number changed.

**Frank note:** he likes "broken". Rules 1-3 keep the chain he played (it runs through new enemies). They remove only the stacking on one body. If he wants it wilder, loosen rule 2 last.

## 5. DRAFT 1 numbers (from the simulator)

| What | Today | Draft 1 |
|---|---|---|
| Spread | 3 shots at 55% each | unchanged |
| Pierce | +1 body, 20% less per body | unchanged |
| Bounce | 65% carried per jump | **55%** |
| Burst | hit 80%, blast 45% of the hit in 1.5 m | unchanged |
| Bigger area | area x1.5, area damage x0.7 | unchanged |
| Axe damage | 20 | **30** |

Result at an average aim (60% on target):

| Frame | Strongest six-mod build, today | Draft 1 |
|---|---|---|
| Pistol | x8.4 | x4.0 |
| Launcher | x5.9 | x3.7 |
| Axe | x24.8 | x2.4 |

What Draft 1 does **not** fix:

- Most launcher builds barely beat a bare launcher.
- Most axe builds are worse than a bare axe. The simulated player stands still, which is unfair to an axe, so this is not a verdict.
- The five mods contain **nothing for one big enemy**.
- The swarm's 20 health sits exactly on the pistol's 10 and the axe's 20. Any small damage cut costs a whole extra hit. Drawbacks should be slower fire, wider aim or less area, not "10% less damage".

## 6. More mods (candidates, not balanced)

| Mod | Fits | Upside | Drawback |
|---|---|---|---|
| Kill blast | all | a killed enemy pops, from its own life | slower fire |
| Heavy rounds | projectile, blast | double damage | much slower fire |
| Rapid fire | all | faster fire | wilder aim |
| Focus | blast, slash | smaller, harder blast | less area |
| Fork | projectile | two more shots fork off after the first hit | slower fire |
| Point blank | projectile | double damage close | half damage far |
| Long shot | projectile | more damage far | less close |
| Cull | all | finishes enemies at low life | slower fire |
| Linger | blast | the blast leaves a burning patch | weaker blast |
| Frenzy | all | each kill speeds fire for a few seconds | slower at rest |

- They give the missing role: a slow heavy pistol kills the big enemy in 10 s instead of 31 s and is poor against swarms.
- They also break the budget at once: kill blast + burst + cull in a clump is a chain reaction (x9.9).
- With fifteen mods, a ceiling of 3-4 times needs **a limit per kind of mod**, or small numbers on every mod.
- From the loops study, for later: frost rounds then shatter, and the two-element loop the director remembers, costing three or four slots to close.

## 7. The builds a player can find (Draft 1)

| Name | Frame | Mods | Strong | Weak |
|---|---|---|---|---|
| Ricochet | pistol | pierce 2, bounce 3, burst | a clump: x4.0 | big enemy |
| Scatter chain | pistol | spread, bounce 4, burst | a line, forgiving aim | a ring around you |
| Gate holder | pistol | spread, pierce 3, bounce 2 | a long siege, no blast near you | 140 or more swarm |
| Scattergun | pistol | spread | the big enemy | swarms |
| Carpet | launcher | spread, bounce 2, area 3 | a ring: x3.7 | big enemy, clumps |
| Skip shell | launcher | spread, bounce 3 | all-round, about x2 | nothing excellent |
| Bunker buster | launcher | spread, pierce, bounce | big enemy | its own blasts put you down |
| Reaper | axe | area 5 | a line: x3.1 | big enemy |
| Cleaver | axe | pierce 3, burst | a line | overrun in clumps |
| Big-game pistol (new mods) | pistol | spread, heavy, rapid, long shot, cull | big enemy: x3.3 | swarms |
| Doorman (new mods) | pistol | bounce 2, burst, point blank | a siege at close range | big enemy |
| Fire carpet (new mods) | launcher | spread, bounce 2, area 2, kill blast | a ring: x4.5 | big enemy |

No build is good at both a swarm and one big enemy. That part of the design holds.

## 8. Slot sequence (his idea)

- Modelled: each landing reads the next slot, in slot order.
- **Richer:** the same mods in a different order are a different build. A spread late in the chain splits the shot after it has found the crowd.
- **Harder:** 14 times as many builds. Order changes power by half or more in most sets. One launcher order made over a thousand effects from one shell.
- **Harder to explain:** a slot with no target ends the chain, and the player will not see why.
- **Lead's position:** build fixed order first on the new system. The on-landing list already runs in an order, so trying slot sequence later is a switch, not a rewrite. If tried: one mid-chain split per shot.

## 9. What the simulator cannot tell

- Whether a build is fun.
- Aiming under pressure, moving, walls, cold, carried ammunition.
- How the wall breaker and the colossal enemy really behave.
- So Draft 1 is a baseline with the outliers removed. The tuning stays the director's, by playing.

## 10. Proposed build order (after his yes; not started)

1. The projectile table and the two behaviour lists, with the five mods and rules 1-5, in a playground. Same keys as today.
2. The axe on the same landing list.
3. Draft 1 numbers behind the playground's sliders.
4. Kill blast and one single-target mod (heavy rounds), to test the two missing roles.
5. Slot sequence as a switch in the playground.

## 11. Questions for the director

1. Rule 2: one burst blast per enemy per pull. Yes?
2. The plain axe hits everything in its arc. Yes?
3. Fixed order first, slot sequence as a later switch. Yes?
4. First siege size: 120 swarm (a good build always holds) or 140 (it usually loses without walls)?
5. Which single-target mod first: heavy rounds, long shot, point blank or cull?
6. May a kill blast's kill cause another kill blast?
7. With many mods: a limit per kind, or small numbers on every mod?
8. Should the launcher hurt its user as much as it does?
