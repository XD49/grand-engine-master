# SYS-RAID-DAY-1: can he live through the first sleeper raid?

Systems, 24 Dec 2026. Tier 1 only. Sheet: `SYS-RAID-DAY-1_sheet.png`. Sums: `sums.py`, `sums_out.txt`.
Setup: the raid of 20 Dec, a sleeper 400 m from home, its own fire, the rifle, 12 spare magazines and one ammo box.
**Nothing was played or run for this page.** The code is `survival/one-1` at `1e017d397`. The bot runs quoted are other people's.

**Short answer**
- **By day: yes,** if he takes the core at once and runs. If he stays to shoot the last machines, he dies.
- **At dusk: he can win the fight, but he freezes on the way home.** The night kills him, not the raid.

## Weak points first

1. **The end is the dangerous part, not the middle.** Waves 8 and 9 start 7 and 2 seconds before the thaw is done. They need about 20 s to walk in. So up to 40 machines are alive when the core comes free.
2. **Standing still after the thaw is death in my count.** That is true at every hit share up to 50%. With 20% to 50% hits he dies 8 to 19 s after the thaw.
3. **The run out is not safe either.** In the logged bot runs, 18 of 24 got away. The other 6 died between 11 and 29 s into the run, two of them to the breaker. A bot runs worse than a player, or better: I do not know.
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

**My count against the bot's siege:** 77 to 80 machines sent and about 39 alive at the thaw, if a quarter to a third of the shots hit. The bot's siege sent 77 and 69, with 40 alive at most. So the wave part fits. The bites are not checked against anything.

## The fight by how well he shoots

He stands beside the fire on the snow, with no wall. 300 counted fights for each row.

| Shots that hit | Alive when the core is free | If he then stays and shoots | Rounds used |
|---|---|---|---|
| 10% | 0% | dead at 101 s | 364 |
| 15% | 5% | dead at 112 s | 363 |
| 20% | 56% | dead at 128 s | 374 |
| 25% | 95% | dead at 131 s | 362 |
| 30% | 100% | dead at 132 s | 339 |
| 50% | 100% | dead at 139 s | 279 |
| 70% | 100% | 46% live | 233 |

- **About one shot in four must hit.** Below that he is overrun before the thaw.
- **If he is slow to turn to the next machine** (1 s, not 0.4 s), 30% hits give only 52% alive at the thaw.
- **Three machines can bite at once, 14 health a bite.** From full health that is death in about 3 to 4 s.
- **A stand two pieces high** helps while it holds. At 20% hits it lifts 56% to 97%. In my count it falls 10 to 20 s after the thaw. So it is no place to stay.

## The cold

A day is 20 minutes, a night 10. **The clock below is the moment he lights the fire.** 3 minutes for the fight and the core, then 400 m home with no fire.

**By day**
- Made clothes: he loses no warmth, standing or walking.
- The coat only: 400 m of firm snow takes 57 of 100 warmth. The fire fills it again. **In deep snow the coat is empty just as he arrives.**

**The latest light that still brings him home**

| | Firm snow, 3 min walk | | Deep snow, 5.6 min walk | |
|---|---|---|---|---|
| | **Safe** (warmth left) | **He just lives** | **Safe** | **He just lives** |
| Coat | 16:18 | 16:54 | never | 14:57 |
| Made clothes | **16:45** | 17:21 | **15:15** | 15:51 |
| Suit | 17:12 | 17:48 | 15:42 | 16:18 |

- The light turns in the last 2 minutes of the day, from 17:48. **So a raid lit when it looks like dusk is already too late in all but the suit, and there he only just lives.**
- Lit at 19:00, he dies on the way home in all three.
- Sprinting home would help. I did not count it.

**Staying at the sleeper's fire all night instead**
- In the open he dies in the coat and in made clothes, when the wind rises.
- With half the wind cut off (59%) and a fed fire, he lives in all three. That needs good walls, and wood through the night. He must also stand close: at half the fire's warmth he dies in the coat and in made clothes.

## My picks for the first proof

1. **Start the test in the morning.** Then the cold does not decide anything, and the test is about the raid only.
2. **Leave the raid's numbers alone until the director has played it.** They liked it as it was on 20 Dec, and the balance is theirs.
3. **Put the breaker and the run out first on the bug list,** because that is where the bot dies.
4. **Keep the frozen way home.** It follows the night rule. But he must see dusk coming: the light turns too late to warn him.

**No question for the director now.** Pick 4 can wait until the sleeper is proved fun.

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
- Flat, low ground. Hills, trees and the real 400 m are not in it.

**If the Watcher's own raid clock is used instead,** the first wave comes later, but the core still needs 120 s. So more waves are still to come when the core is free. This page does not count that raid.
