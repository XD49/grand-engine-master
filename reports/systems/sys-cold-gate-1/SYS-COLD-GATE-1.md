# SYS-COLD-GATE-1: how far up the cold lets him go

Systems, 24 Dec 2026, **version 2**. For the Level Designer, to place loot. Sheet: `SYS-COLD-GATE-1_sheet.png`.
**Counted, not played. The new wind and clothes rules are not in the game yet.** Height is always metres above the crash.

**New in version 2.** The director approved two rules on 24 Dec:
1. Made clothes keep out a wind up to 2 m/s, the flight suit up to 4 m/s.
2. The wind grows with height, gradually as he climbs. The step at the cliff edge is gone.

**My curve: up to 20 m the wind is as today. From there it gets 0.05 m/s stronger with every metre, until it is 1.5 m/s stronger at 50 m. Higher up that extra stays the same.**

**What it gives,** on a slope of 1 in 4, up, one minute there and back, on a calm day: **coat 25 m, made clothes 50 m, suit 125 m.** Without the two rules it was 30, 55 and 80. So the suit is now the ticket.

## Weak points first

1. **The old wrecks stand too low for this curve.** On seed 3 the wreck is at 29 m. There the wind is only 0.5 m/s stronger, and made clothes are enough. **The place that needs the suit must stand at 80 to 110 m.** The old ones stand at 29 to 51.
2. **The suit itself must lie at 45 m or lower.** Higher up he cannot fetch it in made clothes and come home.
3. **On a steep way made clothes go higher.** At 1 in 2 a man who hurries 15% still comes back from 90 m, nearly dead. There the suit's place must be at 100 m or more.
4. **On one of 36 old walks he dies.** That is seed 2, 30% slower, on a windy day. The old way there is long.
5. **A fire breaks the gate.** By day, in made clothes, a fed fire in the open still feels like +13 at 100 m. Every fire starts his time again. The gate holds for a trip without a fire.
6. **Low ground is not fully warm.** At 20 m he feels -1.2 in made clothes on a calm day. His warmth lasts 13 minutes there. At the crash it lasts until dark, also on a windy day of 2 m/s.
7. **On a windy day the made clothes give up early.** At 30 m they last 3.1 minutes, not 8.9.

## The curve

| Height | Extra wind | Wind there, calm day | Wind there, windy day (2 m/s) |
|---|---|---|---|
| 0 to 20 m | 0 | 1.2 to 1.3 | 2.0 to 2.1 |
| 30 m | 0.5 | 1.8 | 2.7 |
| 40 m | 1.0 | 2.4 | 3.3 |
| **50 m** | **1.5** | 2.9 | 3.8 |
| 100 m | 1.5 | 3.1 | 4.2 |
| 200 m | 1.5 | 3.5 | 4.8 |

The small growth that is in the game today, 3.3% for every 10 m, stays under it.

**Why this shape**
- **Why start at 20 m:** if it starts at 0 to 10 m, the low ways get cold. Then 1 to 4 of the 36 old walks fail even with a gentle curve.
- **Why stop at +1.5:** then the wind stays under the suit's 4 m/s on a calm day. If it grows on to +2.4, the suit falls from 110 m to 75 m on a windy day, and made clothes do not change.
- **Why 0.05:** at 0.03 made clothes get to 60 m. At 0.1 they get to 45, but the wind changes fully within 15 m of height, and that is nearly the old step again.

**Where the old +1.5 is reached on seeds 1 to 3: at 50 m above the crash, on all three.** The curve knows only height. What that means at the old places:

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Top of the old climb | 26 m, +0.3 | 36 m, +0.8 | 24 m, +0.2 |
| The old wreck | 51 m, **+1.5** | 38 m, +0.9 | 29 m, +0.5 |
| Without the suit he reaches the old wreck | never | never | **on 9 of 12 walks** |

## Height against minutes

From full warmth, no fire, no shelter. **First number: his warmth is empty. Second: he is dead.** Walking or standing makes no difference in the game.

**By day, calm (1.2 m/s)**

| Height | Coat +3 | Made clothes +6 | Suit +9 |
|---|---|---|---|
| 0 m | 5.3 / 8.9 | until dark | until dark |
| 20 m | 3.8 / 6.4 | 13 / 21 | until dark |
| 30 m | 1.9 / 3.2 | 8.9 / 15 | until dark |
| 40 m | 1.6 / 2.8 | 4.0 / 6.7 | until dark |
| **50 m** | 1.4 / 2.4 | **2.1 / 3.5** | **until dark** |
| 75 m | 1.2 / 2.0 | 1.6 / 2.7 | 11 / 18 |
| 100 m | 1.1 / 1.8 | 1.3 / 2.2 | 5.3 / 8.9 |
| 125 m | 0.9 / 1.6 | 1.1 / 1.9 | 3.6 / 6.0 |
| 150 m | 0.8 / 1.4 | 1.0 / 1.7 | 2.7 / 4.5 |
| 200 m | 0.7 / 1.2 | 0.8 / 1.4 | 1.8 / 3.0 |

**By night, from the hour named**

| Height | 19:00, made | 19:00, suit | 21:00, made | 21:00, suit | Midnight, made | Midnight, suit |
|---|---|---|---|---|---|---|
| 0 m | 2.5 / 3.4 | 3.2 / 4.3 | 1.5 / 2.3 | 1.9 / 2.8 | 0.7 / 1.1 | 0.8 / 1.3 |
| 50 m | 1.7 / 2.5 | 2.5 / 3.4 | 1.1 / 1.8 | 1.5 / 2.3 | 0.6 / 0.9 | 0.6 / 1.0 |
| 100 m | 1.3 / 1.9 | 2.0 / 2.7 | 0.9 / 1.5 | 1.2 / 1.9 | 0.5 / 0.8 | 0.5 / 0.9 |

**At night there is no "up".** With one minute there, as in the day numbers, he comes back in the suit from 25 m at 19:00, 10 m at 21:00 and from nowhere at midnight. If he turns at once: 40, 25 and 10 m.

## How high he can go and come back, by day

One minute there, some warmth left. In brackets: the same on a windy day.

| The way | Coat | Made clothes | Suit |
|---|---|---|---|
| Gentle, 1 in 10 | 20 (5) | 40 (30) | 100 (95) |
| **Slope 1 in 4** | **25 (15)** | **50 (40)** | **125 (110)** |
| Steep, 1 in 2 | 35 (25) | 60 (45) | 145 (125) |

If he spends health too, made clothes just live to 65 m and the suit to 150 m, at 1 in 4 on a calm day.

**If the last part is a cliff he climbs by hand:** it changes little. I counted 10 to 30 m of wall at the end of the 1 in 4 way, up and down.

| He climbs at | Made clothes | Suit |
|---|---|---|
| 0.25 m/s | 45 m | 105 to 115 m |
| 0.5 m/s | 50 m | 125 m |
| 1 m/s | 55 to 60 m | 130 to 135 m |

- **The three speeds are guesses.** I did not find his climbing speed written down in the game's settings.
- Not counted: rests on a shelf, stamina, and a wall that keeps the wind off him.
- **For a slow climber the bands below move down by 5 to 20 m.** So loot on a cliff is safest at 80 to 100 m.

## My pick for placing loot

For a slope of about 1 in 4, from his last warm place near the crash.

| Height above the crash | Who can take it | What to put there |
|---|---|---|
| **0 to 20 m** | Anyone | Common finds |
| **25 to 45 m** | Made clothes | A reason to make clothes. **The suit itself** |
| 50 to 75 m | The suit. Made clothes with luck and lost health | Nothing he must have. A good place for a bold player's bonus |
| **80 to 110 m** | **The suit only** | The better finds |
| **Above 125 m** | Nobody without a fire on the way | The best finds. He must build his own fire on the way. The land places nothing for it |

- **On a steep way the suit's band starts at 100 m.** On a gentle one it ends at 100 m.
- **A cliff may stand anywhere.** Nothing here needs to know where an edge is.
- **For one certain place, count its own way.** `way()` in `curve2.py` takes height, slope, speed and clothes.

## What is a guess

- **All of the curve:** 20 m, 0.05 and 1.5. The two clothes rules are decided, the curve is mine.
- **Half bites:** the wind's chill comes in over 1 m/s above what the clothes keep out. So made clothes feel it whole at 3 m/s.
- **The slopes, the straight way, one minute at the top, full warmth at the start.**
- **His speed:** 2.18 m/s, his walk on firm ground. Deep snow is slower, and then every height is lower.
- **The suit's +9** is from SYS-WRECK-2 and not decided.
- **The windy day of 2 m/s.** In the game the day wind is always 1.2.
- **How fast he climbs by hand.**
- **Not counted:** the bad mornings of SYS-WRECK-4, and the way on the Level Designer's new land.

**For the game as it is today,** without the two rules, the minutes are in `sums_out.txt`. The new sums are in `curve.py`, `curve2.py`, `curve3.py` and `hands.py`, each with its `_out.txt`.

**For the Lead:** SYS-WRECK-4, SYS-WRECK-5 and LD-ABOVE-2 count with the wind of the cliff edge. With this curve that rule is replaced. I have not rewritten them, as you asked.

**One question for the director:** may the place that needs the suit stand 80 to 110 m above the crash, with a wind that grows up to 50 m and then stays the same? My pick: yes. If it grew on and on, the suit would fail too, at about 75 m on a windy day. The other choice is a curve twice as steep or more, with the place at 70 m. It saves only 10 m of height, and the wind changes almost at once again, as at the old edge.
