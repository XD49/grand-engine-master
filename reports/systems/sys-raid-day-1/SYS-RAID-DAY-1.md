# SYS-RAID-DAY-1: can he live through the first sleeper raid?

Systems, 24 Dec 2026. Tier 1 only. Sheet: `SYS-RAID-DAY-1_sheet.png`. Sums: `sums.py`, `dusk_night.py`, with their `_out.txt`.
Setup: the raid of 20 Dec, a sleeper 400 m from home, its own fire, the rifle, 12 spare magazines and one ammo box.
**Nothing was played or run for this page.** The code is `survival/one-1` at `1e017d397`. The bot runs quoted are other people's.

**Approved on 24 Dec, all three:** he takes the core and runs, and that is the right end. The ammo stays as it is for the first play. The first play is by day, and dusk is left hard.

**Version 2, after an earlier answer of the director:** day and dusk must be survivable. Night is not forbidden, but very hard.

**Short answer**
- **By day: yes,** if he takes the core at once and runs. If he stays to shoot the last machines, he dies.
- **At dusk: yes, but not with home 400 m away.** The fight can be won beside the fire. Then the walk home kills him. He needs a warm place within about 200 m.
- **At night: very hard, with no extra rule.** After 22:00 no sleeper is near enough to go out for and come back safely.

## Weak points first

**The new one: the sleeper stands 400 m from the crash (approved), and at dusk he can walk only 300 m in made clothes.** So today a dusk raid is won and then lost on the way home.

1. **The end is the dangerous part, not the middle.** Waves 8 and 9 start 7 and 2 seconds before the thaw is done. They need about 20 s to walk in. So up to 40 machines are alive when the core comes free.
2. **Standing still after the thaw is death in my count.** That is true at every hit share up to 50%. With 20% to 50% hits he dies 8 to 19 s after the thaw.
3. **The run out is not safe either.** The newest bot, which sees machines and banks, got away in 9 of 10 runs. The breaker killed it once. Older bots did worse: 6 of 10, and 3 of 4 for one that ran blind. The raider coder says those early deaths were the bot's fault, not the game's (`RAID-FAULTS.md`). No player has tried it at 400 m.
4. **A wall one piece high does not stop them.** They climb anything up to 1.5 m in 1 s. A piece is 1 m high.
5. **A wall two pieces high costs a lot.** Three sides of 5 m are 30 pieces, so 90 sticks. That is about two big trees.
6. **He cannot shoot over a two-high wall from the ground.** He needs a floor or a gap.
7. **The setup exists in one test scene only.** The rifle, the magazines and the easier raid start by the name of that scene. In the crash world somebody must switch them on.
8. **Ammo gives no tension.** He needs at most about 440 rounds in my count. He carries 585. The box holds 450 more.

## The fight, second by second

| After the fire is lit well | What happens |
|---|---|
| 10 s | First beat, 2 machines |
| 10 to 118 s | 9 waves: 2, 3, 5, 8, 10, 12, 13, 15, 16. At most 40 alive, so late waves are cut |
| 113 s | The breaker is sent, one only, with wave 8. So it reaches him during the run out |
| **120 s** | **The core is free. The blast kills everything within 8 m and throws the rest within 16 m** |
| 120 to 130 s | No beat and no new wave. **This is his time to take the core (1.2 s) and go** |
| about 45 s later | He is 150 m away and free, if he ran |

**Once he carries the core, no new machine comes.** The living ones within 120 m are called to him.

**My count against the bot's siege:** 77 to 80 machines sent and about 39 alive at the thaw, if a quarter to a third of the shots hit. The bot's siege sent 77 (`reports/loop/swarm-faults/gates.txt`) and 69 (`reports/loop/watch-raid-clock/gates.txt`, both on `survival/env-1`), with 40 alive at most. So the wave part fits. The bites are not checked against anything.

## The fight by how well he shoots

He stands beside the fire on the snow, with no wall. 300 counted fights for each row.

| Shots that hit | Alive when the core is free | If he takes the core, then stays and shoots | Rounds used |
|---|---|---|---|
| 10% | 0% | dead at 101 s | 364 |
| 15% | 5% | dead at 112 s | 363 |
| 20% | 56% | dead at 128 s | 374 |
| 25% | 95% | dead at 131 s | 362 |
| 30% | 100% | dead at 132 s | 339 |
| 50% | 100% | dead at 139 s | 279 |
| 70% | 100% | 46% live | 233 |

- **If he leaves the core in the ice, it is worse.** The fire still burns, so 10 s after the thaw new waves of 16 come every 3.5 s, up to 40 alive. Then nobody lives, not even at 70% hits, on the snow or on the stand (the Checker's count).
- **About one shot in four must hit.** Below that he is overrun before the thaw.
- **If he is slow to turn to the next machine** (1 s, not 0.4 s), 30% hits give only 52% alive at the thaw.
- **Three machines can bite at once, 14 health a bite.** From full health that is death in about 3 to 4 s.
- **A stand two pieces high** helps while it holds. At 20% hits it lifts 56% to 97%. In my count it falls 10 to 20 s after the thaw. So it is no place to stay.

## Dusk: what makes it survivable

**The clock is the moment he lights the sleeper's fire.** Then 2.6 minutes for the fight and the core, 45 s for the first 150 m, and a walk on firm snow with no fire.

**How far away may his next warm place be, in metres?** Safe means he arrives with warmth left.

| Lit at | Coat | Made clothes | Suit | |
|---|---|---|---|---|
| 15:24 | 625 | 800 | 900 | day |
| 16:36 | 425 | 550 | 650 | day |
| **17:48, the light begins to turn** | 250 | **300** | 375 | dusk |
| **19:00, night begins** | 175 | **200** | 225 | dusk |
| 21:00 | 75 | 100 | 125 | night |
| 22:00 | none | none | 25 | night |

In deep snow the two dusk rows are 200, 225, 275 and 150, 175, 200.

**Two ways to fix dusk**

| | What he does | Cons |
|---|---|---|
| **A. A camp of his own** (my pick) | Before the raid he builds a small hut 150 to 200 m from the sleeper, on the way home, and lights its fire. After the raid he runs there and stays the night | He must think of it. A player who does not will die once. It costs walls and about 6 logs |
| **B. The sleeper stands nearer** | Nothing | The approved 400 m must become 200 m. Then 150 m of escape ends almost at his door, and the raid is near the crash |

**A changes no number in the game.** It also gives his walls a use.
- Not nearer than 150 m: inside that the machines still follow him.
- **How far at most: the table above.** At 17:48 there is room in every row, 200 m or more. At 19:00 the room is small: up to 175 m in the coat and 200 m in made clothes, and in deep snow up to 175 m in made clothes. **In the coat, in deep snow, at 19:00 there is no room at all:** 150 is both the nearest and the farthest.
- Two logs burn about 7 minutes in still air. From the camp and back he is gone 4.5 to 5.3 minutes: the walk there, the fight and the run home. So the camp fire is still alive, but with only about 2 minutes left, and less in wind. If he is slow it is out.
- Walls that stop 42% of the wind are enough for the night, in the coat too, if he sits close to a fed fire. The coat is then down to 17 warmth.
- **He cannot stay at the sleeper's own fire.** The machines that lose him go back there.

**The latest he can light it and still walk the whole 400 m home**

| | Firm snow: safe | He just lives | Deep snow: safe | He just lives |
|---|---|---|---|---|
| Coat | 16:45 | 17:21 | 15:33 | 16:09 |
| Made clothes | 17:12 | 17:48 | 16:18 | 16:54 |
| Suit | 17:39 | 18:24 | 16:45 | 17:21 |

## Night: how much harder

Now he leaves a warm home, walks out, fights and walks back, all in the dark. **The farthest sleeper he can go for and come home safe, on firm snow:**

| He leaves at | Coat | Made clothes | Suit |
|---|---|---|---|
| By day | no limit by the cold on firm snow until the afternoon | no limit | no limit |
| 17:48 | 175 m | 225 m | 250 m |
| 19:00 | 125 m | 150 m | 150 m |
| 21:00 | 25 m | 50 m | 50 m |
| 22:00 and later | none | none | none |

- **For a sleeper 400 m out he dies on the way there.** Leaving at 21:00 in made clothes: dead after 2.3 minutes. At midnight: 1.1.
- **The sleeper's fire is no shelter after 23:00.** The wind takes its heat. In made clothes, close to it, he feels 31 at dusk, 21 at 21:00 and 0 at midnight. A little farther away he loses warmth while he fights.
- **The dark makes the fight itself harder.** How far he sees a machine at night is a guess:

| He starts to shoot at | Alive when the core is free, 25% hits | 30% hits | 40% hits |
|---|---|---|---|
| 35 m (day) | 95% | 100% | 100% |
| 25 m | 65% | 94% | 100% |
| 15 m | 11% | 45% | 93% |
| 10 m | 0% | 7% | 50% |

**So night needs no rule that forbids it, and no new number.** With a warm camp close by he can still try in the first hours. After 22:00 the cold says no.

## My picks for the first proof

1. **Start the test in the morning.** Then it is about the raid only.
2. **Leave the raid's numbers alone until the director has played it.** They liked it as it was on 20 Dec.
3. **Look at the run out first when it is played,** and at the breaker in it. The first 10 to 20 s are the most dangerous part.
4. **For dusk: his own camp (A).** Nothing to build for the proof, if the walls are in.

**No question is open.** Dusk stays hard. His own camp (A) is then the player's own answer, and nothing is built for it.

## What is a guess

- The share of his shots that hit. That is why the table has seven rows.
- 0.4 s to turn to the next machine, and that he starts to shoot at 35 m.
- 0.3 s for a machine to step in after the last bite.
- He stands still. A player who backs off and runs does better.
- The breaker is not in the count. It hits for 45 health.
- Nobody pulls the fire apart in my count. In the game up to 4 machines at a time drag wood 4.5 m away. If the flame dies, the thaw and the waves stop until he lights it again. The bot had to feed it 2 or 3 logs.
- Health comes back as if he is warm.
- The stand falls when three pieces are broken.
- He stands where half of the fire's warmth reaches him during the fight.
- **The suit's +9.** It is my proposal from SYS-WRECK-2, not decided.
- 0.5 minutes for the fire to catch.
- His health after the bites is not carried into the cold. So "just lives" is too kind.
- Flat, low ground. Hills, trees and the real 400 m are not in it.

**If the Watcher's own raid clock is used instead,** the first wave comes later, but the core still needs 120 s. So more waves are still to come when the core is free. This page does not count that raid.
