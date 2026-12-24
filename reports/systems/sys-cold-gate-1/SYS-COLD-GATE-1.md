# SYS-COLD-GATE-1: how far up the cold lets him go

Systems, 24 Dec 2026. For the Level Designer, to place loot. Sheet: `SYS-COLD-GATE-1_sheet.png`. Sums: `sums.py`, `sums_out.txt`.
**Counted from the game's own cold rules (`survival/one-1`, `1e017d397`). Nothing was played or run.** Height is always metres above the crash.

**Short answer**
- **The cold is a real gate, but a soft one.** By day, up and back on a slope of 1 in 4: **45 m in the coat, 70 m in made clothes, 95 m in the suit.**
- **Above about 100 m nothing he can wear is enough.** He needs a fire on the way.
- **At night there is no "up".** Even in the suit he comes back from 40 m at 19:00, and from 10 m at midnight.

## Weak points first

1. **The clothes lie close together.** The suit takes him only 25 m higher than made clothes. A good runner, or a steeper way, closes that gap. On a slope of 1 in 2, made clothes reach 95 m too.
2. **So height alone is the wrong measure.** What counts is the time since his last warm place. A long flat walk high up costs more than a short steep climb.
3. **A fire breaks the gate.** In the open by day a fed fire still feels like +20 at 100 m and +11 at 200 m, in made clothes. Every fire starts his time again. So with enough wood and matches he can go nearly anywhere by day.
4. **There is a hidden step at 34 m.** There the day wind becomes strong enough to count as wind chill. In made clothes his warmth lasts 8.9 minutes at 30 m, and 3.4 at 35 m. He sees no reason for it.
5. **Shelter helps less than it sounds.** A closed niche at 100 m gives made clothes 2.7 minutes, not 1.7. The height itself is what makes it cold.
6. **The suit is a proposal.** Its +9 is mine and not decided. The coat (+3) and made clothes (+6) are decided.

## Height against minutes

From full warmth, no fire, no shelter. **First number: his warmth is empty. Second: he is dead.** Walking or standing makes no difference in the game.

**By day** (wind 1.2 m/s, the only day wind today)

| Height | Coat +3 | Made clothes +6 | Suit +9 |
|---|---|---|---|
| 0 m | 5.3 / 8.9 | no limit | no limit |
| 10 m | 4.5 / 7.4 | 27 / 45 | no limit |
| 20 m | 3.8 / 6.4 | 13 / 22 | no limit |
| 30 m | 3.3 / 5.6 | 8.9 / 15 | no limit |
| **35 m** | 2.1 / 3.5 | **3.4 / 5.7** | **9.6 / 16** |
| 50 m | 1.8 / 3.0 | 2.8 / 4.6 | 5.7 / 9.5 |
| 75 m | 1.5 / 2.5 | 2.1 / 3.5 | 3.4 / 5.6 |
| 100 m | 1.3 / 2.1 | 1.7 / 2.8 | 2.4 / 4.0 |
| 150 m | 1.0 / 1.6 | 1.2 / 2.0 | 1.5 / 2.5 |
| 200 m | 0.8 / 1.3 | 0.9 / 1.5 | 1.1 / 1.9 |
| 300 m | 0.6 / 1.0 | 0.7 / 1.1 | 0.7 / 1.2 |

**By night**

| Height | 19:00, made | 19:00, suit | 21:00, made | 21:00, suit | Midnight, made | Midnight, suit |
|---|---|---|---|---|---|---|
| 0 m | 2.5 / 3.4 | 3.2 / 4.1 | 1.5 / 2.3 | 1.9 / 2.7 | 0.7 / 1.1 | 0.8 / 1.3 |
| 50 m | 1.9 / 2.7 | 2.5 / 3.4 | 1.2 / 1.9 | 1.5 / 2.3 | 0.6 / 1.0 | 0.7 / 1.1 |
| 100 m | 1.5 / 2.2 | 1.9 / 2.6 | 1.0 / 1.6 | 1.2 / 1.9 | 0.5 / 0.8 | 0.6 / 0.9 |
| 200 m | 0.9 / 1.5 | 1.1 / 1.7 | 0.7 / 1.2 | 0.8 / 1.4 | 0.4 / 0.7 | 0.4 / 0.7 |

The coat at night is up to 25% shorter than made clothes. It is in `sums_out.txt`.

## How high he can go and come back, by day

He leaves a warm place at the height of the crash, goes straight up and straight back, with some warmth left. In brackets: he just lives.

| The way | Coat | Made clothes | Suit |
|---|---|---|---|
| Gentle, 1 in 10, firm snow | 25 (35) | 45 (55) | 65 (80) |
| **Slope 1 in 4, firm snow** | **45 (65)** | **70 (90)** | **95 (120)** |
| Slope 1 in 4, deep snow | 30 (45) | 50 (65) | 75 (90) |
| Steep, 1 in 2, firm snow | 70 (95) | 95 (125) | 125 (155) |
| Slope 1 in 4, with one minute up there | 30 | 55 | 80 |

## My pick for placing loot

For a slope of about 1 in 4, with one minute at the top. The height of the last warm place counts as 0 only when it is near the crash.

| Height above the crash | Who can take it | What to put there |
|---|---|---|
| **0 to 30 m** | Anyone in the coat | Common finds. Free by day in made clothes |
| **35 to 55 m** | Made clothes | A reason to make clothes |
| **60 to 80 m** | The suit. In made clothes a fast player still can, with risk | The better finds |
| **Above 100 m** | Nobody without a fire on the way | The best finds, with a sheltered place for a fire on the way up |

- **On a steep way, move each band up.** At 1 in 2 the suit's band is about 75 to 100 m.
- **On a gentle or long way, move it down.** At 1 in 10 it ends at 60 m.
- **Do not put anything that he must have between 55 and 90 m.** There the gate depends on how well he walks.
- **For one certain place, count its own way.** `climb()` in `sums.py` takes speed, slope and clothes. If the Level Designer sends me heights and seconds of a way, I can count it.

## What is a guess

- **The slopes and the straight way.** Real ways bend, and he stops to look.
- **The speeds:** 2.18 m/s is his walk in the game. 1.2 m/s for deep snow is mine. Climbing by hand is not in it.
- **One minute at the top.**
- **Full warmth at the start.**
- **The suit's +9.**
- **The fire in the open:** its warmth in more wind is read from four older logs. It is for standing close to a fed fire.
- **A calm day.** With 2 m/s of wind his warmth at 50 m lasts 2.1 minutes in made clothes and 3.6 in the suit. My proposal that clothes keep out a light wind (SYS-WRECK-4) is not in these numbers, because it is not in the game.

**No question for the director.** For the Lead: should the hidden step at 34 m stay? My pick: leave it until somebody plays up there. It is how the game counts wind, and moving it changes the night too.
