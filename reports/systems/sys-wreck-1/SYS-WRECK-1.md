# SYS-WRECK-1: what the wreck finds do (proposal)

**Answered by the director on 12-23** (section 5). Food changed after that: hot at a fire, or cold anywhere with less effect (`../sys-food-2/SYS-FOOD-2.md`). Nothing is built. **Every number marked (P) is my proposal.**
Picture: `SYS-WRECK-1_sheet.png`. The sums: `sys_wreck1_sim.py` and `sys_wreck1_replay.py`. The rows with food: `../sys-food-1/sys_food1_sim.py`.

**Short version:** keep seven (coat, tins, matches, flare, blanket, ammo case, ammo craft). Cut three (gloves, scarf, goggles).

## 1. Gaps and cons first

- **The coat takes the cold damage out of the greedy evening.** On the same route he loses 0 health instead of 18. Even a coat of +2 does this. He still shivers for 25 s and gets back with 9 s of warmth left.
- **The greedy player loses more than the README says.** It says about 6 health, at 1 health a second. The game's own setting drains 1.5 times the warmth loss, so the same route costs about 18.
- **The patrol is the real danger to a greedy player.** If a 20 s fight lands in his long outing, the cold alone takes about 76 health. Bites come on top. I did not count bites.
- **Nobody reaches the loose bags.** In both planned evenings the player opens none of the six kit bags. Finds put there would be missed. I put them on the bodies he already searches (section 3).
- **Taking a coat ready-made goes against an earlier decision.** You wanted the first clothes MADE, not just taken. See question 1.
- **Matches do not light wreck wood.** A match lights wood up to 1.5 cm. Wreck wood is 1.8 cm. He must first cut a stick and shave it into kindling.
- **The blanket does little tonight.** The nose already blocks 86-100% of the wind. Its value is camps from day two.
- **Ammo barely tempts tonight.** The patrol needs about 8 body hits. He wakes with 90 rounds.
- **A careful player does not need a tin in the calm evening.** It only makes his trips safer.
- **Nothing at the crash can be searched yet.** The crash has markers only. The search exists on the frozen soldiers.
- **What I did not measure:** all seconds are sums from the game's rates, not a play. The blanket and the flare have no measured numbers.

## 2. The items

"Seconds in the open" means from a full bar to the first shiver (100 to 45).
With nothing on, that is **33 s at 21:00, 29 s at 23:00 and 18 s in the blizzard**.

### Job and number

| Item | What it does | Number (P) | More seconds at 21:00 / 23:00 / blizzard | Day two and later |
|---|---|---|---|---|
| **Coat** KEEP | Worn at once, it makes every place feel a little warmer. | +3 degrees. Only one is worn. Other bodies give cloth. | **+8 / +6 / +2** | Coat + 3 cloth at the bench = full clothes, +6. Lost on death, like clothes now. |
| **Tin of food** KEEP | Heated and eaten at a fire, it keeps him warm and strong for the next trip. | Frozen when found. 20 s at a fire, then +4 degrees and +2 stamina a second for 90 s from the moment he eats. 2 tins, never stacked. | **+11 / +8 / +3**, once each | Eat at the foot of a wall: a bare-hand climb lasts 22 s, not 15. More tins in other wrecks. |
| **Matches** KEEP | Start a fire where none burns. | 2 matches. Each needs kindling. | 0 by themselves. A new fire is a new place to refill. | Camp anywhere. |
| **Flare** KEEP | Lit and thrown, its light and heat pull the machines to it. | Burns 40 s. Pulls machines that are more than 25 m from him. 1 flare. | 0 | Break off a fight, or cross open ground. |
| **Blanket** KEEP | Hung up, it stops the wind for whatever is behind it. | Blocks the wind on one side, 2 m wide. | 0 / 0 / about **+11**, only behind it (target, not measured) | A camp anywhere. It moves with him. |
| **Ammo case** KEEP | Gives rifle rounds. | 1 magazine (45) + 1 powder tin. | 0 | Ammo and powder in every wreck. |
| **First craft: ammo** KEEP | At the bench, powder and metal become a magazine. | 1 powder + 1 metal = 45 rounds, one click, then 3 s (`../sys-price-1/SYS-PRICE-1.md`). The empty case is the metal. | 0. The bench costs 4 wood, so it competes with the fire. | The steady ammo source: powder from wrecks, metal from wrecks. |
| **Scarf** CUT | A second, smaller coat. | - | at +1 degree: +2 / +2 / +1 | None. Show it as part of the coat. |
| **Gloves** CUT | Steadier aim when cold. | - | 0 | Hold for the climbing gear. |
| **Goggles** CUT | See farther in the blizzard. | - | 0 | Hold for storms and height. |

**Why I cut these three**
- **Scarf:** it is a number he cannot tell apart from the coat.
- **Gloves:** cold only shakes his aim by 0.45 degrees. He may never notice it stop.
- **Goggles:** they do nothing before the blizzard, and in the blizzard he should be inside.

**Together:** coat + a meal gives 60 s at 21:00 (+26), 47 s at 23:00 (+18) and 24 s in the blizzard (+6). It lasts for one trip per tin.

### Seen, heard, and what it needs

| Item | When he gets it | When it works | In the game already? | From code | From art |
|---|---|---|---|---|---|
| **Coat** | Snow brushed off, cloth rustle. The body is left in its shirt. | He wears it. The screen shows "clothes +3°". Frost creeps in later. | Part. `FrozenDead.cs`: search 1.5 s, clothes `clothesC` 6. Shown by `SnowRig.cs`. | A +3 step before the +6. Search on the crash bodies. | Coat on the player. Body without a coat. |
| **Tin** | A frozen clink. | At the fire the frost melts, then it steams and hisses. Eating: thick breath, frost edge pulls back. The stamina line turns warm orange while it lasts. | New. No food in the game. | Set a tin at a fire, heat it, eat it there. One timed state: degrees and stamina. | Tin: frozen, hot, open. Steam. |
| **Matches** | A box rattle. | Strike, flame in the hand. If the wood is too thick, it burns out with the refusal sound. | Yes. `LoopInventory.cs`, `WoodFire.cs` `tinderCm` 1.5. | Put them in the search. | Matchbox. |
| **Flare** | A tube knock. | Loud hiss, red light on the snow and fog. Machines turn their heads, then walk to it. | New. The patrol already walks to the strongest fire (`CrashWatchPatrol.cs`, not committed yet). | A thrown light and heat source that this rule counts. | Flare, red light, smoke. |
| **Blanket** | A heavy cloth pull. | It flaps in the wind. Behind it the wind sound drops and snow stops passing. | Part. Windbreaks exist (`ExtraWalls` in `SnowRig.cs`). | Hang and take down. Count it as a windbreak. | Blanket, folded and hung, moving. |
| **Ammo case** | Lid clank, rounds rattle. "took 1 rifle magazine". | He reloads. | Being built (CW-17), `ammoMagsEach` 1, not committed yet. | Add the powder tin. | Grey boxes exist (ART-CRASH-1). |
| **Ammo craft** | Powder pours, a press clicks. | The magazine lies on the bench until he takes it. | Part. The bench exists, `benchPieces` 4. No ammo recipe. | One recipe. | Powder tin. Magazine on the bench. |

**The rule behind them:** the machines never check "is this a flare". They go to the strongest light and heat. A burning crate thrown the same way should work too, only weaker.

## 3. Where the finds lie

No position moves. Only the contents change.

| Place | Contents (P) | Careful gets it | Greedy gets it |
|---|---|---|---|
| Seat row body, by the first fire | Coat | yes | yes |
| Hold, crewman 1 | Tin | yes | yes |
| Hold, crewman 2 | 2 matches, 1 cloth | yes | yes |
| Hold, ammo case | 1 magazine, 1 powder tin | yes | yes |
| Nose, radio operator | Flare | yes | **no** |
| Nose, pilot | Tin, 1 cloth | yes | **no** |
| Galley locker | Blanket | no, day two | no, day two |
| Two outer bodies | 1 cloth each | no, day two | no, day two |

The six loose kit bags come out for now. The bag model can come back for day two.
The careful player ends with better tools. The greedy player ends with more wood.

## 4. The two evenings, in seconds

I walked the Level Designer's two routes again, step for step, with my items in his hands.
With no items my version gives the README's wood and finds, and the same 6-7 health at its rate. The health below uses the game's rate.

| | Careful, README | Careful, my items | Greedy, README | Greedy, my items |
|---|---|---|---|---|
| Wood / finds | 4 / 6 | 4 / 6 | 12 / 4 | 12 / 4 |
| Seconds in the open | 107 | 107 | 138 | 138 |
| Seconds shivering | 0 | 0 | 42 | 23 |
| Health lost to cold | 0 | 0 | 18 (README: 6) | **0** |
| Tightest return | 5 s before the shiver | 11 s before the shiver | bar empty | 9 s before empty |
| With a 20 s patrol fight: shivering | 15 | 0 | 62 | 43 |
| With a 20 s patrol fight: health lost to cold | 0 | 0 | 76 | **26** |

**Careful evening**
1. **20:00, 7 s out:** he takes the coat from the seat row.
2. **20:09, 25 s out:** the hold crewmen give a tin, matches and a cloth. He comes back warm and sets the frozen tin by the fire.
3. **20:39, 25 s out:** he takes 3 wood from the spilled pallet. He is back at 73, was 62.
4. **By the fire:** the tin is hot when he comes back. He eats it.
5. **21:24, 26 s out:** he takes 1 wood and the ammo case. He is back at 76, was 55.
6. **22:10, 24 s out:** the nose gives the flare and the second tin. He is back at 62, was 54.
7. **23:01:** he is warm and done, 40 clock minutes earlier. That is about 33 s of play, enough for one more short outing. If he plans for the coat from the start, he gets 5 wood and 7 finds.

He enters the blizzard with 1 tin, the flare and the matches. The bench would cost all 4 of his wood, and the fire needs about 3. So he does not craft tonight.

**Greedy evening**
1. **20:00 and 20:09:** the same two outings as the careful player.
2. **20:39, 69 s out:** he takes 9 wood in one trip. He shivers for 23 s and is back at 14. Before, he came back empty with 18 health gone.
3. **By the fire, 42 s:** he heats the tin while he warms up, and eats it.
4. **22:52, 37 s out:** he takes 3 wood and the ammo case. He is back at 57, was 30.
5. **00:01:** he is warm and done. He has 12 wood, so he can pay for the bench and make one magazine in the blizzard.

He has no flare and no second tin. If he uses the coat to stay out even longer, he is back to losing health. If he waits 20 s and eats before the big trip, the patrol costs him 0 health instead of 26.

**Is the night still a night?** In the blizzard the coat gives only +2 s, so the hull and the fire still decide it. The calm evening does get softer.

## 5. The director's answers (12-23)

1. **Wear a dead man's coat at once:** yes, at +3. The bench makes it +6.
2. **The coat may remove the greedy player's cold damage:** yes.
3. **Food:** no hunger bar. Hot at a fire: warmth, stamina and health. Cold anywhere: stamina and health, weaker. See SYS-FOOD-2.
4. **A flare pulls the machines away from him:** yes.
5. **Cut gloves, scarf and goggles:** yes.

## 6. Found on the way, not fixed

- **Machine scrap turns into cloth.** Killed machines drop an item with the same id, `"scrap"`, as the soldiers' cloth (`SwarmLife.cs:525`, `FrozenDead.cs:105`). Kills could make clothes.
