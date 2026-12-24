# SYS-FINDS-1: what the finds above the cliff hold, and the night in the small wreck

Version 2, after the Checker's notes. A proposal, for the director through the Lead. **Nothing is decided and nothing is built. All numbers are counted outside the game.**
Picture: `SYS-FINDS-1_sheet.png`. Sums: `night.py`, `wood.py`.

**My answer**
1. **Look T passes the first-night rule.** Wreck and a fed fire: he lives on all three seeds, also in the worst wind direction. Either one alone: he dies.
2. **The night takes 6 pieces of wood** if he lights the fire at dark. Kept burning from his arrival it takes 8 to 13. Two fires are the way. **The numbers for wood on this page are for the old door and today's wind. SYS-FINDS-2 replaces them: 10 pieces, 2 on arrival and 8 at dark.**
3. **8 pieces lie at the wreck:** 4 inside, 4 just outside. He does not have to bring any. 4 from the crash are his room for error.
4. **The wreck must also hold matches and kindling.** Without a fire he is dead before midnight.
5. **The soldier's coat stays on him.**

## 1. The weak points

1. **If he lights the fire on arrival, and keeps it burning, 8 pieces are too few.** He needs up to 12 on seed 1 and 10 on seed 2. With the nearer wreck on seed 3 he needs up to 13 there, so even 4 more from home are too few. His warmth is low when he arrives, so most players will light it at once.
2. **The roof hole of T is right over the fire.** Snow can fall in. The game's logs speak against the danger: a fire under open sky in the blizzard has no snow on it (the Checker, `facts10open_seed1.txt`). Not proved: a heap that falls in, or snow on embers. The safe fix is a hole about 1 m beside the fire.
3. **The snow in T's door is a separate model.** Digging by hand (hold Z) is only in the camp test script, not in the crash world. It must be moved there. It works on the game's own snow, so the door needs real snow, or its own "hold to dig".
4. **Seed 2 has no small find before the wreck.** He gets one magazine and one tin less, and walks 5.4 minutes past nothing.
5. **He arrives hurt on seed 2:** no warmth and 65 health, with today's cold. Each 30 seconds at the door cost 9 more health.
6. **Without the gun, the wreck gives nothing new.** Powder, metal, wood and food are more of what he knows. The gun is my own wish. **The crash world allows the rifle only** (`CrashWatchPatrol.cs`). A second gun must be allowed there first. The pistol is in the gun playground.
7. **This makes the first trip kinder** than SYS-WRECK-2, where he had to bring 4 pieces.
8. **A find that holds little teaches him to walk past.** The wing holds one powder. It is the weakest.

## 2. What each find holds

| Find | Holds | Why there |
|---|---|---|
| **The pilot,** at the top of the hand way | **The flight suit, +9,** worn at once. Nothing else | One body, one thing. He should look at the suit |
| **The wreck T, inside** | **4 pieces of wood, 2 matches, a handful of kindling** (replaced by SYS-FINDS-2: all 10 pieces inside) | The fire he needs, laid ready but never lit |
| | **1 injector** | A first-aid tin at the bunk. He carries 2 at most |
| | **1 officer's ration** | Hot: +4 for 4 minutes |
| | **1 worn pistol,** one magazine in it | Beside a dead crewman on the floor, seen from the door |
| | **2 powder, 40 metal** | Two magazines at the bench. He can carry about 17 metal, so there is a reason to come back |
| **The wreck T, outside** | (replaced by SYS-FINDS-2) **4 pieces of wood** at the broken end, 5 m from the door | He can fetch them before dark, or in the storm |
| **Crate under a chute** | **1 rifle magazine, 1 tin** | A supply drop for this mission |
| **Dead soldier's camp** | **1 rifle magazine** in the open case, **2 matches** in the bag, **1 cloth** from the body | He had matches left, but no wood. Therefore he froze. The player reads: bring wood |
| **Torn wing** | **1 powder** in the kit bag | Off the same plane |

- **The coat:** searching the soldier gives one cloth, as from the other bodies in SYS-WRECK-1. His coat is frozen to him. So Art can keep the body as it is, and needs no second model.
- **"Parts" in the finds means metal only.** It is decided that machine parts drop from machines.
- **Nothing he needs to live lies in a small find.** They are too few and too uneven between the seeds.
- **Nothing he needs lies in the camp and wing after the wreck.** On this trip he turns back before them.

**Which find goes where**

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Before the wreck, today | Crate | **None** | Crate, then the soldier |
| After the wreck, on the later trip | Soldier, wing | Crate, soldier | Wing, and one more wing |

- **I ask the Level Designer, through the Lead, for one find on seed 2 half way to the wreck.** That also cuts the 5.4 minutes in two. A short stop costs him little: about 0.2 warmth or 0.3 health a second.
- If SYS-WRECK-3's nearer wreck on seed 3 is taken, that way is only 4 minutes. Then one find is enough there. **He then has about 11 minutes of daylight at the wreck, not 4.** See the wood in section 4.

## 3. The night in T

Art measured the walls with the game's own wind rule. I put those numbers into the game's cold and fire rules. He wears the suit and starts with full warmth.

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| **T, fed fire, average wind direction** | Warm | Warm | Warm |
| **T, fed fire, worst direction** | Warmth 93 | Warm | Warm |
| **T, fed fire, worst spot beside the fire** | Warmth 29 | Warmth 66 | Warmth 92 |
| T, no fire | Dead after 3.4 min | 3.6 | 3.8 |
| Fed fire, no wreck | Dead after 5.9 min | 6.2 | 6.4 |
| N open, fed fire, worst direction | Dead after 6.7 min | 7.2 | 7.6 |
| N with the blanket, worst direction | Warmth 0, health 43 | Warmth 4 | Warmth 35 |

- **So T, not N.** T passes with every wind direction, on the bed (71% at worst) and beside the fire (57% at worst). N passes only with the blanket, and barely on seed 1.
- **T does not need the blanket.** Its walls also hide his fire from a scout.
- **In the clothes alone (+6) T still saves him,** with 21 warmth left at worst on the bed. Beside the fire in the worst wind he falls to 21 health on seed 1.
- **From his real arrival** he lives too, without a fire until 20:00: lowest warmth 24, 0 and 45. On seed 2 he loses no more health than he arrived without. Inside the wreck by day the suit almost holds his warmth.
- **He must light it by about 20:30.** At 21:00 he is hurt on seeds 1 and 2. At 22:00 he is dead there.

## 4. The wood

Pieces he needs to end the night alive with at least 60 health. On seed 2 he arrives with 65. A piece is one wreck piece as at the crash, 5 weight.

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| **Lit at 20:00,** average / worst direction | 5 / **6** | 5 / **6** | 5 / **6** |
| **Lit on arrival,** average / worst | 11 / **12** | 9 / **10** | 8 / **8** |
| **The same, nearer wreck on seed 3** | | | 12 / **13** |

- **At the crash it was 7 pieces:** 2 burning at the start and 5 fetched. My count is set on that night's log. One was left at the end.
- **A cold man does not need the long fire.** Two pieces fill his warmth in under 30 seconds. Then he can let it go out, and light a second one at dark. That is why there are 2 matches: 2 pieces and then 6 make 8. **With Art's new 1.3 m door and the cliff wind, 6 at dark are too few beside the fire. See SYS-FINDS-2: 2 and then 8.**
- **With that cliff wind** a fire kept from his arrival needs 13 to 14 on seed 3.
- **The 4 outside are the work.** A trip of 8 seconds costs 2 to 3 warmth at 20:00 and about 20 in the storm. Even five trips in the storm do not kill him. In the worst wind on seed 1 that leaves 10 warmth.
- **What he carries up:** none to live. I would have him find out that 4 more, 20 of his 500, make the night easy. A piece is 1.1 m long and goes one at a time. Two swings of the axe make sticks that fit in the pack.

## 5. The door

- **Digging by hand is in the camp test script** (`Camp/Expedition.cs`), not in the crash world: 7 cm deep and 1.2 m wide every 0.35 seconds. A snowed-in door is then roughly 5 to 20 seconds. That is my estimate, not a test.
- **He has the time.** At the door, without a fire, he lives 5.7 minutes on seed 1 and 3.7 on seed 2. On seed 3 he does not freeze by day.

## 6. The way home

- **Warm on all three seeds** the next day in the suit: 10.5, 14.1 and 15.9 minutes, in today's wind of 1.2 m/s.
- **At 1.4 m/s he dies on the way up, as SYS-WRECK-3 says.** No find here changes that.
- **For a fight on the way** he has the injector, the gun, and one or two magazines from the finds on seeds 1 and 3. On seed 2 only what he brought and the gun.
- **Guard:** one sleeping scout at most, outside. A flame wakes a sleeper within 2.5 m of a spot in front of it, plus the size of the fire. So it must lie clearly farther from the door than that.

## 7. What this changes in SYS-WRECK-2

| SYS-WRECK-2, version 5 | Now | Why |
|---|---|---|
| 2 pieces of wood in the wreck, he brings 4 | 8 at the wreck | On his first trip he cannot know that he will sleep there |
| No matches in the wreck | 2 matches, kindling | The same |
| No injector | 1 | The Lead asked for it. Seed 2 arrives hurt |
| No gun | 1 worn pistol | Something new |
| No coat, cloth or suit in the wreck | Unchanged | |

## 8. Not verified

- **Nobody has played this night.** The wind shares are Art's, on flat snow in Blender. T's door will be made wider, so they must be measured again.
- **I use the worst direction for the bed and the fire at the same time.** That may be too hard.
- **I count the fire as fed in time.** At the crash he feeds it at 5.5 kW.
- **After the last flame I give embers half heat for 33 seconds.** That is a guess.
- **The 5 m to the outer wood and the 8 seconds a trip** are taken from the crash.
- **Snow through the roof hole** is not in any number.

## 9. Questions for the director

1. **Does enough wood for the night lie at the wreck, if he makes two short fires?** My pick: yes. The other choice is SYS-WRECK-2's: he must bring 4, and the first trip may kill him without a warning.
2. **A worn pistol in the wreck?** My pick: yes. It must first be allowed in the crash world. Without it the wreck needs another new thing.
