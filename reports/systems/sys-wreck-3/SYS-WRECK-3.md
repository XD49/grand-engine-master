# SYS-WRECK-3: room for error on the first trip up

Systems, 24 Dec 2026, version 2, after the Checker's notes. A proposal. **Counted from the game's own cold rules on the Level Designer's land. Not played. Nothing is built.**

**My answer: today a light wind kills him on every seed. Two changes fix it: clothes that keep out a wind up to 2 m/s, and a nearer wreck on seed 3.**

Picture sheet: `SYS-WRECK-3_sheet.png`. Sums: `cold.py`, full output in `cold_out.txt`.

## Weak points first

1. **The plan as it stands is not a design.** At 1.4 m/s of wind he dies on all three seeds, at any speed. Today's day wind is 1.2 m/s.
2. **This is not only a problem of the trip.** On flat ground at the crash, in made clothes, 1.4 m/s kills him in 11 minutes. 2 m/s kills him in 8. That breaks the decided rule "no cold by day on low ground, once clothed". It does not show today, because the day wind never leaves 1.2.
3. **My change has its own edge.** At 2.5 m/s he still arrives, but badly hurt on seed 2 (health 28). At 3 m/s he dies in 6 to 7 minutes. On such a day he must stay low, and the game must show him that before he leaves.
4. **My change makes the suit weaker as a reward.** Without the suit he now reaches the wreck at normal speed, hurt on seeds 1 and 2. At 30% slower he dies there without it. So the suit becomes his room for error, not his ticket.
5. **Seed 2 stays the tight one.** The suit is 9 minutes away. A slow man reaches the wreck 40 seconds after dark.
6. **Too much in the pack is not covered on seed 2.** Over 500 kg he walks 40% slower and dies there.
7. **Nights behind walls get milder too.** Inside the wreck the night's 6 m/s is only 1.46, and today that still bites. In made clothes or the suit the bite goes away, up to 4.5 degrees. The Checker's example: a shelter 70% closed with a small fire (+15). Today he ends the night with no warmth and 12 health. With the change he is warm all night.
8. **The nearer wreck on seed 3 is not agreed with the Level Designer.** From there to 820 m from the Watcher and back is 26 minutes, longer than a day. It works only because the Watcher trip now starts at the cold camp.

## 1. The cold on the marked way, as the game is today

Made clothes +6 to the top, the suit +9 from there. Wind 1.2 m/s, normal speed. The climb is in it.

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Top of the way: minute, warmth | 4.1, 84 | 8.7, 56 | 4.1, 82 |
| Wreck: minute, warmth, health | 11.0, 36, 100 | 14.6, **0, 65** | 16.4, 45, 100 |
| 30% slower | lives, warmth 10 | **dead** | **dead**, after dark |
| Wind 1.4 m/s, normal speed | **dead** at 9.5 | **dead** at 8.4 | **dead** at 10.8 |
| Wreck to the cold camp and back, no fire | lives, warmth 0, health 83 | **dead** | **dead** |
| Home the next day, in the suit | lives, warm | lives, warm | lives, warm |

- **Does the new way answer seed 2?** Only in part. He now lives, but he arrives with no warmth and 65 health.
- **Does it answer the tight seed 1?** For a slow walk, yes. For wind, no.
- **Seed 3 has a new problem.** The wreck is 16 minutes away. A man 30% slower walks into the night.

These numbers count 30 seconds to take the suit. That is a guess.

## 2. Room for error

The test is twelve walks a seed: normal, 15% and 30% slower, in 1.2, 1.4, 1.7 and 2 m/s of wind.

**What load and snow do in the game today:**

- **Load does nothing** until the pack holds 500 kg. Above that he walks at 0.6 of his speed.
- **Things carried in his arms** slow him from 10 kg. At 30 kg he walks at 0.75.
- **Snow slows him most.** 15 cm of loose snow is what the Level Designer's times already hold. 20 cm makes him 6% slower. **35 cm makes him 29% slower.** So "30% slower" means deep snow the whole way.
- **A freezing man walks slower.** Under 60 health he has 0.7 of his speed, under 25 only 0.3. I counted this for the first time. SYS-WRECK-2 did not have it.

**The changes, cheapest first:**

| | Change | What it costs | What it gives |
|---|---|---|---|
| 1 | **Made clothes and the suit keep out a wind up to 2 m/s** | One rule in the felt number | Seeds 1 and 2 live all twelve walks with full health. On seed 3 a man 30% slower comes in at minute 23, with no warmth and 39 health |
| 2 | **Seed 3: the wreck 3.8 minutes past the top, not 11.8** | A new limit in the generator, my proposal: crash to wreck at most about 14 minutes | Seed 3 lives all twelve with full health |
| 3 | Suit +10 instead of +9 | One number | Seed 2 arrives at full warmth, not 72. Not needed |

**With changes 1 and 2 he lives all 36 walks, with full health. The lowest warmth at the wreck is 72.** The lowest on the way is 41, on seed 2 at the top.

How change 1 works:

- **It sits in the clothes, not in the air.** The weather stays real. Bare, or in a dead man's coat, the wind bites as today. So the first night does not change.
- **The limit is 2 m/s on low ground.** Up to 60 m higher the same wind is 2.4, and that is kept out too. From 2.4 to 3.4 the bite comes in, and above it is whole. In the open the night's 6 m/s stays as hard as now. Behind walls the night gets milder (weak point 7). The wreck alone and a fire alone still kill him in made clothes, and both together save him.
- **At -6, a wind of 2 m/s takes 3.5 degrees from bare skin.** The public formula is made for bare skin, so a rule for good clothes does not break it. That the clothes stop all of it is my choice.

**What does not work:**

- **A stronger suit alone.** In 2 m/s a slow man dies in 6 to 7 minutes, before he finds it.
- **Fires on the way.** I counted 90 seconds for each. Even four fires save the slow man in the wind only on seed 1.
- **A soft start of the wind chill in place of the jump.** The public formula has a line for light winds. It takes 2 degrees already at 1.2 m/s, so it kills him on calm days too.
- **If the day wind may never leave 1.2:** then no rule changes, but the suit must be +9, +11 and +12, or +9, +11 and +7 with the nearer wreck. It is cheap. It also means that wind by day can never be a danger we use.

## 3. The Watcher, much later

**The +14 is no longer the right number.** It counted the old way from the old wreck. This is from the cold camp to 300 m from the Watcher and back, in one day:

| Total warmth he must wear | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Today's rules | 13 | 21 | 14 |
| **With clothes that keep out 2 m/s** | **10** | **16** | **11** |
| Above the suit's 9 | 1 | 7 | 2 |
| Minutes of a 20 minute day | 19.4 | 19.0 | 12.5 |

- **Seed 2 is colder because its 300 m point is 213 m up.** The other two are about 112 m up.
- **The day is the harder lock on seeds 1 and 2.** At 30% slower no clothing in this list saves him, because he walks into the night. That needs a nearer camp or a stop on the way.

Things he could earn. **None is decided.**

| Thing | What it gives | What is open |
|---|---|---|
| Warmer layers | Each step +3, my guess | Clothes as the way to unlock height is already the plan. The steps are not set |
| The heat pack on his back | +5, my guess | Where it comes from. What it burns |
| Hot officer's ration at the camp | +4 for 4 minutes | Too short to carry the trip alone |
| A wall and a fed fire at the camp | He can sleep there in made clothes | In the open by a fed fire he needs +12 to +15 to live the night |
| An outer layer against stronger wind | He may go on windier days | Up to what wind |
| A camp nearer the Watcher | Time, not warmth | The Level Designer's map |

**Suit, one warmer layer and the heat pack make 17.** That covers all three seeds, with 1 degree to spare on seed 2.

## For the director

**Do made clothes keep out a light wind, up to 2 m/s?** My pick: yes. Without it, the first windy day kills him at his own crash. The price: nights behind walls get milder too, up to 4.5 degrees.

The flight suit under the mast and "the Watcher comes later" are already on the card "Your first trip above the cliff".

## What I guessed and did not check

- **Guesses:** 30 seconds for the suit, 90 seconds for a fire, +3 for a layer, +5 for the heat pack.
- **The way:** the Level Designer's committed script (f70f5f4ce). Its newer version (cc37b1a1c) gives exactly the same ways. 9.8 m between points, no rocks or trees. The climb is 1.5 minutes.
- **Nobody has walked it in the game.** The measured walk at the crash is 1.6 to 1.85 m/s. The sums use 1.75.
- **How deep the loose snow lies up there** is not measured. The world's setting is about 20 cm on flat ground.
- **Not counted:** machines, stamina, a gust, a wrong turn. Standing lost at the top for 3 minutes is fine on all seeds with the changes.
- **Health coming back** is counted as in the code today, 0.67 a second from 50 warmth. The new food rules may change it. The rows with lost health may then move. The main result does not, because nobody loses health in it.
- **The Level Designer has him at the seed 2 wreck with 1 warmth,** I have 0 and 65 health. I count 30 seconds in the open to take the suit. Both say the same: too thin.
- **Seeds 4 to 6** are not counted.

Scripts: `ways.py` saves the way into `ways.json`. `cold.py` counts. `make_sheet.py` draws. Shared rules: `../cold_rules.py`.
