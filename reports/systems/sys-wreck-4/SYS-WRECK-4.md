# SYS-WRECK-4: the suit is the ticket

Systems, 24 Dec 2026, version 3, after the Checker's second notes. A proposal. **Counted from the game's own cold rules on the Level Designer's land. Not played. Nothing is built.**

**My answer: the two-step rule works, but not with 1.5 and 2.5, and not alone. Made clothes keep out 2 m/s, the suit keeps out 4 m/s, and the wind above the cliff is 1.6 m/s stronger.**

**Changed in version 3:** the low ground is fully warm at the crash only, not on the whole low way. New rules for when the wind may change and how long a bad day lasts. The wood is now 10 pieces, see SYS-FINDS-2. The wind that grows is in SYS-WRECK-5.

**Changed in version 2:** the extra wind is now one flat number, 1.6. Version 1 said 1.5 but the walks used 1.65 to 1.75. The low ground now never passes 2 m/s by day, because of a decision I had not named.

Picture sheet: `SYS-WRECK-4_sheet.png`. Sums: `two.py`, `flat.py`, `nights.py`, `more.py`, each with its `_out.txt`.

## Weak points first

1. **Clothes alone cannot make the suit the ticket.** The wind at the wreck is only 1.3 to 1.4 m/s on a normal day. Clothes that make 1.5 m/s safe at the crash make the wreck safe too.
2. **So I need two rules that are not in the game.** Stronger wind above the cliff, and a day wind that changes. Today the day wind never leaves 1.2 m/s.
3. **The director dropped a "wind field" on 22 Dec** (WORLD-CW-16, for the first night). Mine is one line at the cliff edge, and it is on day and night. It may still sound like the same idea. The Lead should know that before it goes on a card. The Checker found no decision against it, and one wish for it: on 13 Dec the director wanted the wind set for each area.
4. **The line cannot be a height.** On seed 2 the low way already climbs to 26 m. By height alone 7 of the 36 walks fail. The game must know where the cliff edge is.
5. **The step is sharp.** At 2 m/s he lives every walk. At 2.25 he reaches the seed 2 wreck with 37 health. At 2.5 he dies on seeds 1 and 2.
6. **Without the suit he has about one minute above the cliff.** If he turns back after 90 seconds he is dead on two seeds. If he does not see the pilot from the top, he dies for a thing he could not know.
7. **The small wreck burns a little more wood.** Lit at 20:00 it needs 6 pieces, in the worst wind 7. It should hold 10, see SYS-FINDS-2. A fire lit on arrival needs far more, see section 3.
8. **The Lead asked for 3 m/s as a day to stay home. At the crash that breaks a decision:** "No cold by day on low ground (once clothed)". In made clothes 3 m/s kills him there in 6 minutes. My way out is in section 2.

## 1. The rule

| | Keeps out a wind up to | Whole bite again at |
|---|---|---|
| Bare, or a dead man's coat | nothing, as today | as today |
| Made clothes | **2 m/s** | 3 m/s |
| Flight suit | **4 m/s** | 5 m/s |

**Above the cliff edge the open wind is 1.6 m/s stronger.** It is one flat number, added after the small growth with height that is in the game.

The number is the wind at his body. A wall between him and the wind still counts first.

**Why not 1.5 and 2.5, with the wind as today:**

- In the suit he lives 32 of the 36 walks, not 36. The four deaths are all on seed 2, at 1.7 and 2 m/s.
- Without the suit he still reaches the wreck on a normal day: health 91, 80 and 100.
- 2 m/s at the crash kills him in 15 minutes.

**Why 1.6:** at 1.5 a man who hurries 15% still reaches the seed 3 wreck without the suit. At 2.0 one walk fails in the suit. From 1.6 to 1.8 everything holds.

## 2. What was asked, and what comes out

| Wanted | Result with my pick |
|---|---|
| Low ground safe by day in made clothes | **Yes.** 20 minutes at the crash, full warmth up to 2 m/s |
| Above the cliff kills without the suit | **Yes, on all 36 walks.** Dead about 3 to 3.5 minutes past the top on a normal day. Hurrying 15% does not save him |
| In the suit he lives all 36 walks | **Yes.** No walk loses any health. Lowest warmth at the wreck is 30 |
| A day to stay home | **Yes, but not as 3 m/s everywhere.** See below |

**A normal day in the suit:** he reaches the wreck with 95, 67 and 91 warmth. The way home the next day is warm.

**How far he can go without the suit and turn back, normal day:**

| Past the top | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| 30 seconds | health 100 | health 100 | health 100 |
| 60 seconds | 98 | 58 | 100 |
| 90 seconds | **dead** | **dead** | 34 |

This still needs the nearer wreck on seed 3 from SYS-WRECK-3. The old wreck there leaves a 30% slower man with 39 health in a 2 m/s wind.

**The day to stay home.** 3 m/s everywhere kills him in made clothes at his own crash. So I would do this:

| | At the crash | Above the cliff, extra | In the suit |
|---|---|---|---|
| Normal day | 1.2 m/s | 1.6 | lives |
| Windy day | 2 | 1.6 | lives |
| **Bad day** | **2** | **3** | **dead 2.6 to 3.7 minutes past the top** |

- **At the crash the wind never passes 2 m/s by day.** In made clothes he stays fully warm there.
- **On the low way it is not fully warm at 2 m/s.** It feels like -0.8 at 10 m and -2.2 at 26 m. Walking he lives with full health. If he stands still in the open he dies after about 16 minutes at 20 m and 12 minutes at 26 m (the Checker's count). The decision does not say if those heights are "low ground". I read it as the crash and the flat land around it.
- **Before he has made clothes a windy day is much harder.** In the coat he dies in the open after 4.2 minutes instead of 8.9, bare after 2.8 instead of 4.5. **So the first three days stay at 1.2 m/s, always.** Three is my guess. It must be longer than a normal player needs to make his clothes.
- **A bad day is a bad morning.** It starts at dawn and is over by 10:00. That is 5 real minutes. Never two mornings in a row.
- **Why 10:00:** the way home from the seed 2 wreck takes 14 minutes. If he leaves by 10:30 he is home at 19:00. If the wind held all day, he would need a second night there, and his wood is burnt. The Checker counted that night: dead in under 4 minutes.
- **A player 30% slower does not make it home by dark on seed 2,** even if he leaves at 07:00.
- **Waiting in the wreck is safe.** Three hours without fire in the suit cost him almost nothing.
- **If he goes up on a bad morning in the suit,** he can turn back 30 seconds past the top on every seed. After 60 seconds he is dead on seed 2, after 90 on all three (one step at the top).
- **On a bad day he is safe at home and cannot go up.** If it blows up while he sleeps in the wreck, he must wait. The way home would kill him on seeds 1 and 2.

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
| In the suit | lives, warm | lives, lowest warmth 89 | dead at 3.4 to 3.7 min | dead at 5.5 to 5.8 min |
| In made clothes | lives, warm | **dead** beside the fire, at 7 to 8 min | not counted | not counted |

The stronger wind up there is counted in this table. SYS-FINDS-1 was counted without it. Lit at 20:00, 8 pieces are still enough.

- **"Worst wind" is Art's worst number beside the fire,** 57%. On the bed it is 71%, and warmer.
- **A fire that burns from his arrival to the end of the storm eats 10 to 14 pieces,** in the worst wind 11 to 16. So 8 are not enough for that, least of all with the nearer wreck on seed 3.
- **The answer is two fires:** 2 pieces when he arrives, 6 at dark. With Art's new 1.3 m door that is too tight: beside the fire in the worst wind he dies on seed 1. **SYS-FINDS-2 makes it 2 and 8.**
- **T has a wider door now,** 1.3 m. The table above is the old door. The new numbers are in SYS-FINDS-2.

## 4. How he reads the wind before he leaves

**What he sees, for the UI Designer:** on a normal day his smoke leans a little and the cliff edge is clean, on a windy day the smoke leans over and a thin veil blows off the edge, on a bad day a long white flag stands off the edge.

**What he hears, for Sound:** almost quiet on a normal day, a low broken whistle on a windy day, a steady howl from the cliff on a bad day.

- **All of this needs a day wind that changes.** In the game today it is always 1.2 m/s.
- **His own smoke does not tell him about a bad day.** The wind at home is 2 on both. He must look at the edge, or hear it.
- **If the Lead keeps 3 m/s everywhere,** the smoke at home lies flat on that day.
- **The wind number** is already planned in the weather piece at the top centre. It shows the wind where he stands. So it does not warn him before he leaves.
- **Real snow hardly drifts at 3 m/s.** The flag on the edge is stronger than nature. On a bad day the wind up there is over 5 m/s, where loose snow really starts to drift.

## 5. The other way, if stronger wind is a no

**Make the air above the cliff 4 degrees colder, and the suit +12 instead of +9.** Made clothes keep out 2 m/s, the suit 2.5.

- He dies without the suit on a normal day on all seeds. In it he lives all 36 walks, lowest health 78.
- A bad day would then need air that is colder still.
- It needs the same line at the cliff edge.
- He cannot see colder air. He can see and hear wind. So I prefer the wind.

## For the director

**Is the wind above the cliff clearly stronger, so that he needs the flight suit there?** My pick: yes. Then the suit is the ticket. Without it, clothes that make home safe also make the wreck reachable without the suit.

**Does the day wind change, with bad days only above the cliff?** My pick: yes. At the crash it stays at 2 m/s or less, so your rule "no cold by day on low ground" holds there. The first three days stay calm, and a bad day is over by 10:00. The other choice is 3 m/s everywhere. Then he freezes at his own crash on such a day.

The rule "clothes keep out a light wind" is already the Lead's card. With this page its numbers become 2 m/s for made clothes and 4 m/s for the suit.

## What I guessed and did not check

- **Guesses:** 30 seconds to take the suit, and the width of the step, 1 m/s.
- **The stronger wind starts in one step at the top of the climb.** SYS-WRECK-5 counts a wind that grows. My pick there is 1.7 m/s over the first 40 m past the top.
- **The Watcher, much later:** the 10, 16 and 11 degrees of SYS-WRECK-3 come out as 10, 16 and 10 with this rule. The camp and the way beyond the wreck count as above the cliff.
- **Not counted:** machines, stamina, a gust, a wrong turn, seeds 4 to 6.
- **Fire and wood** use the burn time from SYS-FINDS-1. The coal card may change it.
