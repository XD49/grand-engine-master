# SYS-WRECK-4: the suit is the ticket

Systems, 24 Dec 2026. A proposal. **Counted from the game's own cold rules on the Level Designer's land. Not played. Nothing is built.**

**My answer: the two-step rule works, but not with 1.5 and 2.5, and not alone. Made clothes keep out 2 m/s, the suit keeps out 4 m/s, and the wind above the cliff is 1.5 m/s stronger.**

Picture sheet: `SYS-WRECK-4_sheet.png`. Sums: `two.py`, `gust.py`, `nights.py`, `more.py`, each with its `_out.txt`.

## Weak points first

1. **Clothes alone cannot make the suit the ticket.** The wind at the wreck is only 1.3 to 1.4 m/s on a normal day. Clothes that make 1.5 m/s safe at the crash make the wreck safe too.
2. **So I need one more rule: stronger wind above the cliff.** It is not in the game.
3. **The director dropped a "wind field" on 22 Dec** (WORLD-CW-16, for the first night). Mine is one line at the cliff edge, and it is on day and night. It may still sound like the same idea. The Lead should know that before it goes on a card.
4. **The line cannot be a height.** On seed 2 the low way already climbs to 26 m. By height alone 7 of the 36 walks fail. The game must know where the cliff edge is.
5. **The step is sharp.** At 2 m/s he lives every walk. At 2.25 seed 2 kills him, just short of the wreck. At 2.5 seeds 1 and 2 kill him on the way.
6. **Without the suit he has about one minute above the cliff.** At 90 seconds he is dead on two seeds. If he does not see the pilot from the top, he dies for a thing he could not know.
7. **The small wreck burns a little more wood.** Lit at 20:00 it needs 6 pieces, in the worst wind 7. It holds 8.

## 1. The rule

| | Keeps out a wind up to | Whole bite again at |
|---|---|---|
| Bare, or a dead man's coat | nothing, as today | as today |
| Made clothes | **2 m/s** | 3 m/s |
| Flight suit | **4 m/s** | 5 m/s |

**Above the cliff edge the open wind is 1.5 m/s stronger, on top of the day's wind.** The small growth with height that is in the game stays.

The number is the wind at his body. A wall between him and the wind still counts first.

**Why not 1.5 and 2.5, with the wind as today:**

- In the suit he lives 32 of the 36 walks, not 36. The four deaths are all on seed 2, at 1.7 and 2 m/s.
- Without the suit he still reaches the wreck on a normal day: health 91, 80 and 100.
- 2 m/s at the crash kills him in 15 minutes.

**Why 1.5 stronger above the cliff:** at 1.0 and at 1.25 he still reaches the wreck on seed 3 without the suit. At 2.0 six walks fail in the suit.

## 2. What was asked, and what comes out

| Wanted | Result with my pick |
|---|---|
| Low ground safe by day in made clothes | **Yes.** 20 minutes at the crash, full warmth up to 2 m/s |
| Above the cliff kills without the suit | **Yes, on all 36 walks.** Dead about 3 to 3.5 minutes past the top on a normal day. Hurrying 15% does not save him |
| In the suit he lives all 36 walks | **Yes.** No walk loses any health. Lowest warmth at the wreck is 30 |
| 3 m/s is a day to stay home | **Yes.** On the trip he is dead after about 5 minutes: at the top while he takes the suit on seeds 1 and 3, before the top on seed 2. At the crash he is dead after 6 |

**A normal day in the suit:** he reaches the wreck with 94, 65 and 91 warmth. The way home the next day is warm.

**How far he can go without the suit and turn back, normal day:**

| Past the top | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| 30 seconds | health 100 | health 100 | health 100 |
| 60 seconds | 92 | 48 | 100 |
| 90 seconds | **dead** | **dead** | 18 |

This still needs the nearer wreck on seed 3 from SYS-WRECK-3. The old wreck there leaves a 30% slower man with 34 health in a 2 m/s wind.

## 3. The nights

**The first night does not change.** Bare or in the coat, nothing keeps the wind out. Wreck and fed fire together save him. Either alone kills him.

**Nights at the crash later:**

| | Wreck and fed fire | Wreck alone | Fire alone |
|---|---|---|---|
| Made clothes | lives, warm | dead at 3.4 min | dead at 6.5 min |
| Suit | lives, warm | dead at 4.3 min | dead at 7.3 min |

- **These deaths come at the same minute as today, within 0.1.** The cold air kills him there, not the wind.
- **Nights behind walls still get milder, up to 4.2 degrees.** Weak point 7 of SYS-WRECK-3 stays. In a shelter 70% closed with a small fire, made clothes today end the night with 25 health. With the rule he ends it with 100, and his lowest warmth is 49.
- **I would accept that.** He built the wall, the fire and the clothes.

**Art's small wreck T, in the suit, with a fed fire: he lives on all three seeds.**

| | Average wind | Worst wind | No fire | Fire, no wreck |
|---|---|---|---|---|
| In the suit | lives, warm | lives, warm | dead at 3.4 to 3.7 min | dead at 5.6 to 5.8 min |
| In made clothes | lives, warm | lives, no warmth at the worst hour, health 42 on seed 1 | not counted | not counted |

The stronger wind up there is counted in this table. SYS-FINDS-1 was counted without it. Its answer stands: 8 pieces are enough from 20:00. A fire lit as he arrives burns 1 to 2 pieces more than without the stronger wind.

## 4. How he reads the wind before he leaves

**For the UI Designer:** his own fire's smoke and the snow on the cliff edge tell him: at 1.2 the smoke leans a little and the edge is clean, at 2 the smoke leans over and a thin veil blows off the edge, at 3 the smoke lies flat and a long white flag stands off the edge.

**For Sound:** at 1.2 almost quiet, at 2 a low broken whistle from the cliff, at 3 a steady howl that he hears at the crash.

- **The number is already planned** in the weather piece at the top centre. My pick: the wind number turns amber above 2 and red from 2.5.
- **Real snow hardly drifts at 3 m/s.** The flag on the edge is stronger than nature. It fits because the wind up there is 1.5 stronger, but it is a choice.

## 5. The other way, if stronger wind is a no

**Make the air above the cliff 4 degrees colder, and the suit +12 instead of +9.** Made clothes keep out 2 m/s, the suit 2.5.

- He dies without the suit on a normal day on all seeds. In it he lives all 36 walks, lowest health 78.
- It needs the same line at the cliff edge.
- He cannot see colder air. He can see and hear wind. So I prefer the wind.

## For the director

**Is the wind above the cliff clearly stronger, so that he needs the flight suit there?** My pick: yes. Then the suit is the ticket. Without it, clothes that make home safe also make the wreck reachable without the suit.

The rule "clothes keep out a light wind" is already the Lead's card. With this page its numbers are 2 m/s for made clothes and 4 m/s for the suit.

## What I guessed and did not check

- **Guesses:** 30 seconds to take the suit, and the width of the step, 1 m/s.
- **The stronger wind starts in one step at the top of the climb.** In the game it should grow over the last metres. I did not count that.
- **The Watcher, much later:** the 10, 16 and 11 degrees of SYS-WRECK-3 come out as 10, 16 and 10 with this rule. The camp and the way beyond the wreck count as above the cliff.
- **Not counted:** machines, stamina, a gust, a wrong turn, seeds 4 to 6.
- **Fire and wood** use the burn time from SYS-FINDS-1. The coal card may change it.
