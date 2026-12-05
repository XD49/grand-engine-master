# Swarmling behaviour + the swarm master v02 (PROPOSED)
Systems, Sat 5 Dec. Brief: the Lead, approved by the director. It replaces v01's ★ pick, and v01's options A-E stay as the building blocks.
- **The director's words:** "can we research real swarm.. Boid particles.. and other?? ... the swarm master.. who is like controlling these swarmling.. and if we kill the swarm master then the swarmling will flee.. so its a reactive kind of enemy with strategic hive mind behaviour."
- **Visuals (live, one panel per key idea):** `ArtSource/Board/Fight/swarm_master.html`, with 4 real-swarm panels and 4 master panels. The master dying and the swarm reacting is in panels "Kill the master" and "★ Mix". v01's page (`swarm_behaviour.html`) still shows A-E.
- **Mindset:** start hard; the playtest softens. **Marks:** ★ = my pick. "Swarm master" is a working name: the GM names it (engine words, no casino words).
- **All knobs are new** (no `swarm_*` or `master_*` knob exists yet), and they're Coder 2's to wire.
- **v01 recap:** A flow + spacing · B flank · C pulses · D lunge · E emerge.

## 1. Real swarms: what we borrow
| Swarm | What really happens | What Swarmlings borrow | Sim / co-op note |
|---|---|---|---|
| **Boids** (Reynolds 1987) | three local rules: separation, alignment, cohesion. No leader, yet the flock moves as one | = v01 **A**. Separation + a weave on the flow field. Cohesion is free (they share one target) | per-agent steering on the spatial grid; host sim |
| **Starling murmurations** | each bird tracks a **fixed ~6-7 nearest neighbours**, not everyone within a distance, so the flock holds together whatever its density (Ballerini et al. 2008). Turns spread through the flock as waves | **7-neighbour alignment** (the pack turns as one) + a **flinch wave**: shoot one and its neighbours flinch outward in a ripple. It reads as "one creature" | 7 nearest from the same grid; flinch = a short timer per agent |
| **Locust bands** | marching is driven by fear of being bitten **from behind** (Bazazi et al. 2008). Hungry nymphs push the band forward | **Push from behind:** Swarmlings near the master run faster than the front, so the front can't stop or bunch. Later idea: leaderless Swarmlings **feed on the dead** (a lure) | a speed bonus by distance to the master |
| **Army ants** | columns follow their own trails. On a crowded trail they build **living bridges** from their bodies, then take them apart when traffic drops (Reid et al. 2015) | **The stream points home:** the swarm flows out from the master in a visible stream, so you can read where the master is. *Parked (tier 2):* a living ramp over walls | the stream is just A + spawning at the master; the trail decal is optional art |
| **Honeybees** | the sting leaves an **alarm pheromone** (isopentyl acetate) that pulls more defenders to sting the same spot | **The bite mark:** a bite marks you for 3 s and nearby Swarmlings switch to you. In co-op your friend can peel them off. The master also "alarms" when hit (→ *Defend me*) | the mark is per player; host state |
| **Fish schools** | against a predator they split, arc round it and rejoin behind it (**fountain effect**) or burst outward (**flash expansion**); side attacks cause the fountain most (Bartashevich et al. 2024) | **Split:** sprint into the swarm and it parts round you and **closes in behind**. Charging the master through its brood is a trap unless you commit | a lateral push from the player's velocity |
| *Wolves* (pack hunting) | surround and cut off the escape | = v01 **B** (flank slots) | — |

## 2. Games: what works and why
| Game | The mechanic | Why it works | What we take |
|---|---|---|---|
| **Warhammer 40k: Space Marine 2** | synapse creatures (Warriors, Zoanthropes, Hive Tyrants) link the gaunts; kill the link and nearby gaunts **die or collapse** | one priority target turns a hopeless wave into a win, so "go for the big one" is a choice made under pressure | the **link radius** + "kill the master, the swarm breaks". ✗ Instant death is too soft for us: ours frenzy, then flee |
| **40k tabletop** (Tyranids) | out of synapse range (12", later 24"), a unit tests and falls to **Instinctive Behaviour** (lurk / feed / hunt) | the swarm is smart only near its leaders, and you can play the distance | **Unlinked = instinct:** outside the 30 m link, Swarmlings drop the orders and just run at you |
| **StarCraft (Zerg)** | overlords cap how many units the hive can field; queens make more larvae | kill the support and the swarm stops growing | **One master per brood of 40:** a brood with a dead master gets no new Swarmlings this raid |
| **Helldivers 2** | Brood/Alpha Commanders release pheromones that **call a bug breach**, even with their heads blown off | the "kill it before it calls" panic | that's already our **Caller** (§4) |
| **Deep Rock Galactic** | swarms on timers + events, with a loud warning. 1-hp Swarmers come in huge numbers | big numbers of 1-hp bodies feel great with an automatic gun; the warning builds dread | the raid-start sound cue; Swarmlings stay 1 hp, in big numbers |
| **Left 4 Dead** | the AI director cycles **build-up → peak → relax** by player stress (Booth, Valve) | pressure comes in waves, and quiet moments make the peaks hit | the master is a **local director**: it watches you and times the orders (reload → *Rush*) |
| *Halo* (from memory, not checked) | Grunts panic and run when their Elite dies | the fleeing is a reward you can see | the flee |

## 3. The swarm master
### 3.1 Role and where it stays
- **One per brood** of up to `master_brood` 40 Swarmlings. It **leads from the back:** it holds `master_keep_m` 22 m from you, behind its brood, and drifts round you slowly so the brood's angle shifts.
- **The link:** Swarmlings within `master_link_m` 30 m of it are **linked** and obey orders. Unlinked ones fall back to **instinct**: v01 A + D (flow, spacing, lunge), no orders. They're shown darker on the page.
- **Guards:** when it's hit, ~1/3 of the linked brood plus everyone within 10 m circle it at 3.5 m (*Defend me*).

### 3.2 How it commands (reactive; one order at a time)
- **Every order has a tell:** a 0.6 s glow pulse + a call sound. A good player reads the order before it lands.
- **Base cycle:** *Surround* ↔ *Rush*, one every `master_order_s` 5 s.

| Order | Trigger | What the brood does | From v01 |
|---|---|---|---|
| **Surround** | the default | 50% take flank slots 70-160° off and collapse in at 6 m | B |
| **Rush** | **you reload** (any linked player within 25 m), or the cycle | everyone straight in at ×1.15 speed for 3 s | C (now an order, not a pack type) |
| **Defend me** | the master takes damage | guards ring it for 4 s; the master backs off to 27 m at 6 m/s | new (bees) |
| **Split** | you **sprint** toward it within 18 m | the fountain: the brood parts round you and closes behind | new (fish) |
| **Burrow** | every 12 s (raid 2+) | the 6 linked Swarmlings farthest from you dive and come up 10-14 m **behind** you (1 s dirt tell) | E (now an order) |

- **D (lunge)** isn't an order: it's instinct, always on.

### 3.3 What happens on its death
| Option | Feel | Hard? |
|---|---|---|
| a. Flee at once | clean, instant relief | soft |
| b. Leaderless instinct (they stay, no orders) | the brood just gets dumber | hard, but the kill feels weak |
| **c. ★ A 3 s frenzy, then flee** | the kill lands with a **spike** (×1.3 speed, lunge cool-down 0.8 s, red), then they break and run. The danger is right after your big moment. | hard + readable |
| d. Instant death (Space Marine 2) | a big power fantasy | too soft for us |

- **Fleeing:** they run at 8 m/s to the nearest edge and leave, using the same leave rule as the raid end (7c710d7b). **A fleeing Swarmling you shoot counts as a kill** (points, telemetry).
- ★ **Escapees carry over** (hard): each one that gets away adds `swarm_fled_carry` 0.5 of its points to the next raid. So chasing them down is worth it. The playtest can set it to 0.
- The dead master's brood gets **no new Swarmlings** this raid (the StarCraft cap). The raid's other broods carry on.

### 3.4 How you find and reach it
- **Sound ★ (the main cue):** a low drone with a direction, plus a loud call on every order (every ~5 s).
- **Glow:** the order pulse is visible above the swarm. Art: give it a tall crest so it reads at 25 m.
- **The flow points at it** (the army-ant stream): the brood pours out of it.
- **UI marker:** ★ **none** (hard; the world tells you). Option: an off-screen marker after the first order you hear. That's UI's call through the Lead.
- **Reaching it:** it's slower than you (4.5 vs your 6.75 sprint), but *Split* + the guards make a straight charge costly. The way in is round the side, which the armour rewards (below).

### 3.5 Numbers (knobs)
| Knob | Value | Why |
|---|---|---|
| `master_hp` | **40** | ~1 mag side-on. With falloff you have to close in to ~12 m |
| `master_front_mult` | **0.5** (a bony crest) | head-on = 80 shots ≈ 2 mags; flank it, like the Knocker |
| `master_speed` / `master_hurt_speed` | 4.5 / 6 | you can catch it; it backs off when hit |
| `master_keep_m` / `master_hurt_keep_m` | 22 / 27 | at the back, out of easy range (falloff 0.42 at 22 m) |
| `master_link_m` | 30 | most of the brood is linked; stragglers aren't |
| `master_order_s` / `master_tell_s` | 5 / 0.6 | |
| `master_guard_share` / `master_guard_s` / `master_guard_m` | 0.33 / 4 / 3.5 | |
| `master_rush_s` / `master_rush_mult` | 3 / 1.15 | |
| `master_split_m` / `master_split_s` | 18 / 2 | |
| `master_burrow_s` / `master_burrow_n` | 12 / 6 | raid 2+ |
| `master_frenzy_s` / `swarm_frenzy_speed` / `swarm_frenzy_lunge_cd_s` | 3 / 1.3 / 0.8 | |
| `swarm_flee_speed` / `swarm_fled_carry` | 8 / 0.5 | |
| `master_brood` | 40 | one master per 40 Swarmlings |
| `master_points` | 6 | between the Caller (4) and the ranged raider (5)+ |
| `swarm_nn` / `swarm_align_w` / `swarm_flinch_m` / `swarm_flinch_s` | 7 / 0.5 / 2.4 / 0.35 | starlings |
| `swarm_push_mult` | 1.1 near the master | locusts |
| `swarm_mark_s` / `swarm_mark_m` | 3 / 14 | bees |

**Sim/co-op note:** the master is one host-sim raider with plain data (position, hp, order, timers). Orders are a brood state that every Swarmling reads, so nothing per client. The reload trigger reads each player's reload `Cmd` state.

## 4. The Caller overlap
- **Recap:** the Caller (fight §7) plants 12 m outside your walls, calls for 6 s, and gives +25% next raid + 12 Swarmlings now. It arrives from raid 2.

| Option | + | − |
|---|---|---|
| a. The Caller becomes the master | one enemy, ~0.5 day less | mixes two jobs: the Caller is still and at your wall, the master moves at the back. The "drop everything and go out" moment and the "push through the swarm" moment blur |
| b. Two separate enemies | each is clear | no link between them; more to learn |
| **c. ★ The Caller summons, the master commands** | the Caller keeps its job. A finished call brings **a master + 12** instead of 12 loose ones, so failing the Caller costs you more. A brood is always led | ~0.25 day on top |

★ **c.** Knobs: `caller_now_master` 1, `caller_now_swarm` 12 (kept). Masters also come with ordinary broods (one per 40), not only through the Caller.

## 5. The ★ mix, by raid
| | Raid 1 | Raid 2+ |
|---|---|---|
| A flow + spacing (+ starling 7-nn + flinch) | on | on |
| D lunge | on | on |
| **Master** (link, orders Surround / Rush / Defend me, frenzy → flee) | **1 master, leading pack 2 only.** Pack 1 is leaderless, so you feel the difference | one per brood of 40 |
| Split (fish) | off | on |
| Burrow (E as an order) | off | on |
| Bite mark (bees) | off | on (it matters most in co-op) |
| The Caller summons master + 12 | — (no Caller in raid 1) | on |
| Locust push, army-ant trail decal | push on; decal is art later | same |
| Living ramp over walls | parked (tier 2) | parked |

- **Raid 1 numbers** (with the gun spec's 40): pack 1 has 20 leaderless, pack 2 has 20 + a master. Hard: the master's guards and Rush on reload mean you can't just spray from one spot.

**Build days and order:**
1. A + starling alignment + flinch: **0.75 day**. This alone fixes "everyone walks at me", so it's the first Fight Gym try.
2. D lunge: **0.5**.
3. Master body, link, keep-back, death → frenzy → flee, the leave rule: **1.5**.
4. Orders Surround / Rush / Defend me + the reactive triggers: **1.0**.
   - **Raid 1 set: ~3.75 days.**
5. Burrow **0.75**, Split **0.25**, bite mark **0.25**, Caller → master + 12 **0.25**.
   - **Raid 2 set: ~1.5 days. Total ~5.25 days.**

- **Needs, through the Lead:**
  - Sound: the master's drone and order calls, the lunge hiss, the burrow rumble.
  - Art: the master's crest and glow, the guard ring read, the frenzy colour.
  - LD: the grey-box master (~2.5 m).
  - GM: the name.
- **Perf:** the link is one distance check per agent, and the 7-nn + separation run on the shared grid. Check against the 300 @ 60 fps spike target with `swarm_max_alive` 120.

**Bot checks (M1-F):**
- the master is killed in ≥ 50% of the raids it's in; median time to kill is 40-90 s after its first order (< 20 s = too easy);
- raid-1 downs stay 0.5-1;
- the frenzy causes ≥ 1 bite in ≥ 30% of master kills (the spike is real);
- escapees are 20-50% of fleeing Swarmlings;
- bites come from ≥ 3 of 4 quarters.

**Telemetry:**
- `master_order` (type, trigger);
- `master_killed` (time since the first order, distance, guards alive, side or front);
- `swarm_flee` (count, shot, escaped).

**Bot rule:** go for the master when it's ≤ 25 m and not behind ≥ 6 guards; sidestep the lunge tell; don't sprint into a brood.

## Sources
- Reynolds, C. (1987), *Flocks, herds and schools: a distributed behavioral model*, SIGGRAPH. Overview: [Flocking (Wikipedia)](https://en.wikipedia.org/wiki/Flocking)
- Ballerini et al. (2008), *Interaction ruling animal collective behavior depends on topological rather than metric distance*, PNAS 105:1232: [arXiv 0709.1916](https://web3.arxiv.org/abs/0709.1916)
- Bazazi et al. (2008), *Collective motion and cannibalism in locust migratory bands*, Current Biology: [Princeton news](https://www.princeton.edu/news/2008/05/08/whats-bugging-locusts-it-could-be-theyre-hungry-each-other), [National Geographic](https://www.nationalgeographic.com/science/article/march-of-the-locusts-individuals-start-moving-to-avoid-cannibals)
- Reid et al. (2015), *Army ants dynamically adjust living bridges…*, PNAS 112:15113: [Princeton news](https://www.princeton.edu/news/2015/11/30/ants-build-living-bridges-their-bodies-speak-volumes-about-group-intelligence), [NJIT record](https://digitalcommons.njit.edu/fac_pubs/6629)
- Honeybee sting alarm pheromone (isopentyl acetate): [PMC6835895](https://pmc.ncbi.nlm.nih.gov/articles/PMC6835895), [Bristol chemistry note](https://www.chm.bris.ac.uk/motm/ethylacetate/bee.htm)
- Bartashevich et al. (2024), fountain manoeuvres in sardines vs marlin, Communications Biology: [bioRxiv](https://www.biorxiv.org/content/10.1101/2024.03.26.586812.full.pdf), [IGB press release](https://www.igb-berlin.de/en/node/13537)
- Space Marine 2 synapse: [Gameleap](https://www.gameleap.com/articles/warhammer-40k-space-marine-2-how-to-break-synapse), [Wargamer](https://www.wargamer.com/warhammer-40k-space-marine-2/enemies)
- 40k Instinctive Behaviour (older editions): [Bell of Lost Souls](https://www.belloflostsouls.net/?p=152715), [Natfka](https://natfka.blogspot.com/2014/01/tyranids-instinctive-behavior.html?m=0)
- Helldivers 2 commanders: [Alpha Commander](https://helldivers.wiki.gg/Alpha_Commander), [Brood Commander](https://helldivers.wiki.gg/Brood_Commander)
- Deep Rock Galactic swarms: [DRG wiki: Swarm](https://deeprockgalactic.gamepedia.com/Swarm)
- Left 4 Dead director: [Booth, *The AI Systems of Left 4 Dead* (Valve, 2009)](https://cdn.fastly.steamstatic.com/apps/valve/2009/ai_systems_of_l4d_mike_booth.pdf)
- StarCraft and Halo: from general knowledge, not checked against a source.
- **Caveat:** the game sources are wikis and guides, and their numbers can shift with patches. The tabletop rules are from older editions.

## World rules check
- **Co-op:**
  - the master, orders, guards, frenzy and flee are host sim on plain data;
  - the master "targets" the nearest player;
  - the reload trigger is any linked player's reload `Cmd`;
  - the bite mark is per player.
  - Pass.
- **Rule 5 (the freeze):** the master's timers, its order, the frenzy and the flee all freeze with the raiders; a frozen burrow stays underground. Pass.
- **Rule 2 (Strain per player):** n/a.
- **Rule 6:** n/a.
- **Rules 1, 3, 4:** n/a.
- **Player words:** "swarm master", "brood" and the order names are design words, not player text. The GM names what the player hears or sees. No casino words. Pass.
