# SYS-FINDS-2: the wood and the gun in the small wreck

Systems, 24 Dec 2026, version 5. **Approved by the director today, as the Lead reported it: 10 pieces of wood in the small wreck, then we play it. And a worn light gun there as the prize of the first trip up, if a coder confirms that gun exists in that world.**

This version settles the clash with LD-TRIP-UP-1. It counts the night at the wrecks of the new 8 km land, with the Level Designer's own arrivals. **Counted, not played. Nothing is built.**

![sheet](SYS-FINDS-2_sheet.png)

## The answer

- **The Level Designer is right.** On seed 1, ten pieces burned from his arrival on kill him. I get 04:20, they get 04:21.
- **Keep 10 pieces, but only if the fire tells him.** One or two pieces when he arrives, the rest kept for the night: he lives on seeds 1 to 3.
- **If the line on the fire is not ready when the director plays, put 14 there.** Then burning from his arrival on also saves him on seeds 1 to 3.
- **He must feed the fire piece by piece.** All of it thrown on at once kills him with any plan. That is new, and see weak point 1.

## Weak points first

1. **Every night here is counted with wood fed one piece after another.** My earlier versions did not say so clearly. Wood that lies together burns together. By a rough count, eight pieces thrown on at 20:00 are gone before 01:00, and he is dead before 03:00, on all three seeds. More wood does not cure that.
2. **So he is busy at night.** Eight pieces mean a new one about every 75 seconds. He cannot sleep through.
3. **The line may be missed or not believed.** Then seed 1 kills him in the first wreck he ever reaches.
4. **The light gun is weaker than the rifle he already has.** As it is, it is a poor prize.
5. **The crash world does not allow it today.** The code there switches every other gun back to the rifle. I only read the code.
6. **"Light gun" is not one of the six decided gun types.** I take it to mean the pistol.

## 1. Which ways of burning ten pieces carry him to morning

On the bed, fed piece by piece. Usual wind side / worst wind side. "Lives" with 100 health where no number stands.

| | Seed 1 (81 m, arrives 13:38) | Seed 2 (80 m, 18:14) | Seed 3 (86 m, 16:37) | The 36 seeds with a wreck: dies on |
|---|---|---|---|---|
| **10 from his arrival on** | **dead 04:20 / 02:54** | lives / lives | lives / lives, 97 | **13 / 21** |
| No fire until 20:00, then 10 | lives, 55 / 55 | lives / lives | lives / lives | 10 / 10 |
| No fire until 21:00, then 10 | dead 20:49 / 20:49 | lives / lives | lives, 28 / 28 | 15 / 15 |
| 1 now, 9 at 20:00 | lives / lives | lives / lives | lives / lives | 0 / 1 |
| **2 now, 8 at 20:00** | **lives / lives** | **lives / lives** | **lives / lives** | **0 / 0** |
| 3 now, 7 at 20:00 | lives / lives | lives / lives | lives / lives | 0 / 0 |
| 4 now, 6 at 20:00 | lives / lives, 51 | lives / lives | lives / lives, 97 | 0 / 0 |
| 5 now, 5 at 20:00 | lives, 54 / dead 05:18 | lives / lives | lives / lives, 97 | 0 / 21 |
| 2 now, 8 at 21:00 | lives, 59 / 55 | lives / lives | lives / lives | 2 / 4 |
| 2 now, 8 at 22:00 | dead 21:38 / 21:36 | lives / lives | lives, 39 / 33 | 16 / 16 |

- **Seeds 2 and 3 forgive him,** because he comes late. Seed 1 does not, because he comes at 13:38.
- **The wood he burns before dusk decides it.** Up to four pieces are safe. Five kill him on seed 1 on the worst wind side, six on both.
- **He also needs a small fire by day.** With none, he loses health at dusk on seed 1.
- **The bed must be the clearly best place.** Beside the fire, on the worst wind side, he dies on all 36 seeds, also with two pieces and then eight.

## 2. How the game tells him

**One line when he looks at the fireplace: "Lasts the night" or "Goes out tonight".** It is the rule of the coal page (SYS-COAL-2), made to work for wood.

- **What it counts:** the wood on the fire as it burns now, and then the wood he carries or that lies beside it, fed piece by piece, until 07:00.
- **Why the wood beside it counts too:** a fire fed piece by piece never holds enough for a night. Counted alone, the line would always say "Goes out tonight".
- **It also shows on a cold fireplace,** for a fire lit now. So he can look before he strikes the match.

What he sees on seed 1, usual / worst wind side:

| He has | It turns to "Lasts the night" at |
|---|---|
| 10 pieces | 16:50 / 18:11 |
| 9 pieces | 17:44 / 19:00 |
| 8 pieces | 18:38 / 20:41 |
| 7 pieces | 20:05 / 22:25 |

- **At 13:38 it says "Goes out tonight".** He learns it while he still holds the wood. That is the moment that matters.
- **If he throws on too much at once, it changes to "Goes out tonight" at once.** In the code he can take a burning piece this thin out again (I read that, I did not try it).
- **If he burns one or two pieces and lights the rest when the line turns, he lives on seeds 1 to 3,** on both wind sides. On all 36 seeds he dies once: seed 10, two pieces, worst side.
- **The line speaks about the wood, not about him.** After three pieces it can turn too late: on seed 1, worst side, at 22:25, and he is dead at 21:49. So the shiver and the frost must still tell him when to light.
- **It is stricter than it must be.** If the fire goes out near dawn he can still live. That happened in about half of the "Goes out tonight" nights I counted. I would leave it strict.

**The wreck helps him too: two loose pieces by old ashes, the rest tied under the bed.**

- The loose ones say "now", the tied ones say "later". Whether a player reads it so is a guess.
- **The second match and the second kindling lie in the bundle.** Without them there is no second fire.
- **Untied, it must give single pieces.** If the bundle goes on the fire as one thing, it burns as one.

## 3. Is 10 still right?

If he burns everything from his arrival on:

| Pieces | Seed 1 | Seed 2 | Seed 3 | The 36 seeds: dies on |
|---|---|---|---|---|
| 10 | dead / dead | lives / lives | lives / lives | 13 / 21 |
| 12 | lives / dead 05:02 | lives / lives | lives / lives | 4 / 12 |
| **14** | **lives / lives** | **lives / lives** | **lives / lives** | **0 / 3** |
| 16 | lives / lives | lives / lives | lives / lives | 0 / 0 |

- **My pick: 10, with the line.** Used well, two of the ten are spare: two pieces and then six still save him on seeds 1 to 3, with 41 health in the worst case. A few more would take away the only choice he has to make there.
- **The other choice: 14, without the line.** Safer for a first play. But he then learns nothing about keeping wood.
- **What the director was told changes.** "He lights the fire on arrival" is still right. "And that lasts the night" is not, on 13 of 36 seeds.

## 4. Open, for the Lead: where do the eight lie?

The Lead's order to Art says 2 loose, 4 under the bed and 4 outside. If he finds all ten, nothing changes. **If he misses the four outside, he has 2 and then 4.** At the old, lower places he could still live. Here he mostly cannot:

| The 4 lit at | Seed 1 | Seed 2 | Seed 3 | The 36 seeds: dies on |
|---|---|---|---|---|
| 20:00 | dead / dead | dead / dead | dead / dead | 33 / 36 |
| 21:00 | dead / dead | dead / dead | dead / dead | 33 / 36 |
| 22:00 | dead / dead | lives, 70 / dead | lives, 39 / dead | 16 / 36 |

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
- **Not checked:** whether a player reads the line, "loose" and "tied" as meant. Whether eight pieces fit under Art's bed: a piece is 1.1 m long.
- **Not checked:** how fast a player really shoots the pistol, how often he hits, and how long changing guns takes.
- **The words:** I use "Goes out tonight" as the Lead wrote it. SYS-COAL-2 says "Will not last the night". One of the two must go.

## Questions for the director

1. **Ten pieces and a line on the fire that tells him, or 14 pieces and no line?** My pick: ten and the line.
2. **Should the worn pistol fell a small machine with one shot?** My pick: yes. Other choice: two shots, as in the code. Then it is worse than the rifle in everything but the reload and the spread.

Sums: `trip.py` (every way of burning, on the arrivals in LD-TRIP-UP-1), `line.py` (the line and the heap), `gun.py`, each with its `_out.txt`. `tall.py` holds the old, lower places of version 4. The older ones (`wood2.py`, `more.py`, `all15.py`, `badday.py`) count with the old wind of the cliff edge.
