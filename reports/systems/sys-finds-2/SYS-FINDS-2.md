# SYS-FINDS-2: the wood and the gun in the small wreck

Systems, 24 Dec 2026, version 6. **Approved by the director today, as the Lead reported it: 10 pieces of wood in the small wreck, then we play it. And a worn light gun there as the prize of the first trip up, if a coder confirms that gun exists in that world.**

Version 6 counts again on version 2 of LD-TRIP-UP-1, with its finer ground. The wrecks stand higher now, and all 40 seeds have one. The fire's words are approved too, so one question is gone. **Counted, not played. Nothing is built.**

![sheet](SYS-FINDS-2_sheet.png)

## The answer

- **Ten pieces burned from his arrival on kill him on seeds 1 and 3.** The Level Designer counts the same, to within two minutes.
- **Keep 10 pieces, because the fire will tell him.** Two pieces when he arrives and eight at 20:00: he lives on all 40 seeds.
- **If the fire's words are not built when the director plays, put 14 there.** Then burning from his arrival on also saves him on seeds 1 to 3.
- **He must feed the fire piece by piece.** All of it thrown on at once kills him with any plan. That is new, and see weak point 1.

## Weak points first

1. **Every night here is counted with wood fed one piece after another.** My earlier versions did not say so clearly. Wood that lies together burns together. By a rough count, eight pieces thrown on together at 20:00 are gone before midnight, and he is dead by about 02:00, on all three seeds. More wood does not cure that.
2. **So he is busy at night.** Eight pieces mean a new one about every 75 seconds. He cannot sleep through.
3. **The words may be missed or not believed.** Then seeds 1 and 3 kill him in the first wreck he ever reaches.
4. **There is less room for a mistake than on the old trips.** On seed 3, 105 m up, four pieces before dusk leave him 1 health on the worst wind side.
5. **The light gun is weaker than the rifle he already has.** As it is, it is a poor prize.
6. **The crash world does not allow it today.** The code there switches every other gun back to the rifle. I only read the code.
7. **"Light gun" is not one of the six decided gun types.** I take it to mean the pistol.

## 1. Which ways of burning ten pieces carry him to morning

On the bed, fed piece by piece. Usual wind side / worst wind side. "Lives" with 100 health where no number stands.

| | Seed 1 (81 m, arrives 13:47) | Seed 2 (89 m, 16:42) | Seed 3 (105 m, 14:43) | All 40 seeds: dies on |
|---|---|---|---|---|
| **10 from his arrival on** | **dead 04:32 / 03:04** | lives / lives | **dead 05:55 / 04:01** | **16 / 30** |
| No fire until 20:00, then 10 | lives, 60 / 60 | lives / lives | dead 18:55 / 18:55 | 12 / 12 |
| No fire until 21:00, then 10 | dead 20:53 / 20:53 | lives, 32 / 32 | dead 18:55 / 18:55 | 20 / 20 |
| 1 now, 9 at 20:00 | lives / lives | lives / lives | lives, 55 / 51 | 1 / 1 |
| **2 now, 8 at 20:00** | **lives / lives** | **lives / lives** | **lives / lives, 92** | **0 / 0** |
| 3 now, 7 at 20:00 | lives / lives | lives / lives | lives / lives | 0 / 0 |
| 4 now, 6 at 20:00 | lives / lives, 51 | lives / lives | lives / **lives, 1** | 0 / 1 |
| 5 now, 5 at 20:00 | lives, 54 / dead 05:18 | lives / lives | lives, 9 / dead 05:00 | 0 / 30 |
| 2 now, 8 at 21:00 | lives, 64 / 58 | lives / lives | lives, 18 / 9 | 1 / 3 |
| 2 now, 8 at 22:00 | dead 21:42 / 21:37 | lives, 38 / 32 | dead 21:12 / 21:07 | 20 / 21 |

- **Only seed 2 forgives him,** because he comes late, at 16:42.
- **The wood he burns before dusk decides it.** Up to three pieces are safe. Four are a gamble on the worst wind side. Five kill him there on seeds 1 and 3.
- **He needs a small fire by day.** With none he is dead at 18:55 on seed 3, before the night begins.
- **Eight at 20:00 is the right hour.** At 21:00 seed 3 leaves him 18 health or less. At 22:00 he is dead on seeds 1 and 3.
- **The bed must be the clearly best place.** Beside the fire, on the worst wind side, he dies on all 40 seeds, also with two pieces and then eight.

## 2. How the game tells him

**The fire says it in words: "Lasts the night" or "Will not last the night".** The director approved that. He sees it when he looks at the fire from close by. SYS-COAL-2, section 5, says how it counts.

**The two approved answers are not enough here.** A fire of thin wood never holds a whole night by itself. So it would always say "Will not last the night", also when he does all things right.

**My proposal is the third answer of SYS-COAL-2: "Lasts the night if you feed it".**

- **What it counts:** the wood on the fire as it burns now, and then the wood he carries or that lies beside it, fed piece by piece, until 07:00.
- **It also shows on a cold fireplace,** for a fire lit now. So he can look before he strikes the match.

When it turns from "Will not last the night" to "Lasts the night if you feed it", usual / worst wind side:

| He has | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| 10 pieces | 16:50 / 18:11 | 16:52 / 18:15 | 16:56 / 18:20 |
| 9 pieces | 17:44 / 19:00 | 17:46 / 19:07 | 17:50 / 19:14 |
| 8 pieces | 18:38 / 20:41 | 18:40 / 20:48 | 18:42 / 20:59 |
| 7 pieces | 20:05 / 22:25 | 20:08 / 22:32 | 20:16 / 22:40 |

- **When he arrives it says "Will not last the night".** He learns it while he still holds the wood. That is the moment that matters.
- **If he throws on too much at once, it changes back at once.** In the code he can take a burning piece this thin out again (I read that, I did not try it).
- **If he burns two pieces and lights the rest when the words turn, he lives on seeds 1 to 3.** But on seed 3, worst side, only 11 health are left. On all 40 seeds he dies twice, on seeds 30 and 32, worst side. With one piece first he never dies.
- **The words speak about the wood, not about him.** After three pieces they can turn too late: on seed 1, worst side, at 22:25, and he is dead at 21:52. That happens on 32 of the 40 seeds. So the shiver and the frost must still tell him when to light.
- **They are stricter than they must be.** If the fire goes out near dawn he can still live. That happened in 201 of the 449 nights in which the fire went out. I would leave it strict.

**The wreck helps him too: two loose pieces by old ashes, the rest tied under the bed.**

- The loose ones say "now", the tied ones say "later". Whether a player reads it so is a guess.
- **The second match and the second kindling lie in the bundle.** Without them there is no second fire.
- **Untied, it must give single pieces.** If the bundle goes on the fire as one thing, it burns as one.

## 3. Is 10 still right?

If he burns everything from his arrival on:

| Pieces | Seed 1 | Seed 2 | Seed 3 | All 40 seeds: dies on |
|---|---|---|---|---|
| 10 | dead / dead | lives / lives | dead / dead | 16 / 30 |
| 12 | lives / dead 05:13 | lives / lives | lives / lives, 9 | 4 / 15 |
| **14** | **lives / lives** | **lives / lives** | **lives / lives** | **0 / 3** |
| 16 | lives / lives | lives / lives | lives / lives | 0 / 0 |

- **My pick stays 10, with the words on the fire.** Both are approved, so I do not ask again.
- **One of the ten is spare.** Two pieces and then seven save him on all 40 seeds. With six he dies at 06:58 on seed 3, worst side.
- **14 is only for a play before the words are built.** Then he learns nothing about keeping wood.
- **What the director was told changes.** "He lights the fire on arrival" is still right. "And that lasts the night" is not, on 16 of 40 seeds, and on 30 with the wind on the worst side.

## 4. Open, for the Lead: where do the eight lie?

The Lead's order to Art says 2 loose, 4 under the bed and 4 outside. If he finds all ten, nothing changes. **If he misses the four outside, he has 2 and then 4.** Then he dies on every seed, unless he waits until 22:00 and comes late:

| The 4 lit at | Seed 1 | Seed 2 | Seed 3 | All 40 seeds: dies on |
|---|---|---|---|---|
| 20:00 | dead / dead | dead / dead | dead / dead | 40 / 40 |
| 21:00 | dead / dead | dead / dead | dead / dead | 40 / 40 |
| 22:00 | dead / dead | lives, 38 / dead | dead / dead | 20 / 40 |

- **My pick: all eight inside.** The other choice keeps a small job outside. Then the four must be seen from the door.

## 5. The light gun beside the rifle

**My proposal: the pistol, level 1, worn. One shot fells one of the first raid's small machines.**

What the director decided on 19 Dec: six types, and the pistol is one. Eight levels. Five rarities, and worn is the lowest. He carries two guns. Guns do not wear out.

| | Rifle (code) | Pistol (code) | **Worn pistol (my proposal)** |
|---|---|---|---|
| Damage a shot | 10 | 10 | **20** |
| Shots for one small machine (20 health) | 2 | 2 | **1** |
| Shots a second | 10 | up to 8, about 4 by hand (guess) | the same |
| Magazine | 45 | 14 | 14 |
| Machines a magazine, no miss | 22 | 7 | **14** |
| Reload | 2.0 s | 1.4 s | 1.4 s |
| Damage a second, with reloads | 69 | 29 | **57** |
| Spread | grows while he fires | none | none |
| Hit in the eye | x2 | x2 | x2 |
| Weight (SYS-CARRY-1) | 10 | 4 | 4 |
| Extra lines, mods | | | none, as worn |

- **The rifle stays the main gun.** I counted the whole first raid on the snow with each gun alone and enough magazines. No new waves come after the thaw in this count. At 7 of 10 hits he lives to the end in 46% of the fights with the rifle, 3% with my pistol, and 0% with today's pistol.
- **What the pistol then gives:** a clean single shot with no spread, and something in the hand when the rifle is empty.
- **With it lie 3 magazines, 42 shots.** That is a guess. The pistol needs its own ammo, so later finds must hold some too.
- **One risk:** at 20 damage it beats the rifle shot for shot. A player who never misses may stop using the rifle on small groups. The number is one line to change.
- Against tougher machines later (40 health at tier 1 in the full siege) it needs two shots again.

**What a coder must do.** The pistol exists as a grey box in the gun playground.
- The crash world switches on "rifle only" (`CrashWatchPatrol.cs`, lines 147 and 151). `LoopGun.cs`, lines 417 and 418, then changes any other gun back and blocks the keys.
- So the work is: that rule loosened, a pickup, a key to change between two guns, and pistol magazines. I have not sized that work.
- **Until then a rifle magazine can lie in its place.**

## 6. What is a guess, and what is not checked

- **Guess: the wind.** It grows by my curve, 1.5 m/s more from 50 m up. Approved is only that it grows gradually.
- **Guess: the suit** (+9, and it keeps out 4 m/s).
- **Guess: how long a heap burns.** I took the burning time of one piece from the code. It has not been run in the game. A coder can measure it: eight pieces laid together, and eight fed one by one.
- **Guess: his arrival.** The Level Designer's walking speed, a start at 07:00 with full warmth, in made clothes. A slower man comes later, and then the wood lasts more easily.
- **Not checked:** whether a player reads the words, "loose" and "tied" as meant. Whether eight pieces fit under Art's bed: a piece is 1.1 m long.
- **Not checked:** how fast a player really shoots the pistol, how often he hits, and how long changing guns takes.

## Question for the director

The third answer of the fire is asked in SYS-COAL-2, not here.

1. **Should the worn pistol fell a small machine with one shot?** My pick: yes. Other choice: two shots, as in the code. Then it is worse than the rifle in everything but the reload and the spread.

Sums: `trip.py` (every way of burning, on the arrivals in LD-TRIP-UP-1), `line.py` (the words on the fire, and the heap), `gun.py`, each with its `_out.txt`. `tall.py` holds the old, lower places of version 4. The older ones (`wood2.py`, `more.py`, `all15.py`, `badday.py`) count with the old wind of the cliff edge.
