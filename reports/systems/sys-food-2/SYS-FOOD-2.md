# SYS-FOOD-2: food and healing (version 2)

Version 2 follows the director's answers of 12-23. Version 1 is in git at `dfd65e29c`.
Nothing is built or play-tested. **Every new number is my proposal.**
Picture: `SYS-FOOD-2_sheet.png`. Sums: `sys_food2_sim.py`. Code facts are from the crash-site branch (`60e93929f`).

## 1. Cons first

- **The raid happens at a fire.** The core only thaws beside a real fire, so "warmth heals better" heals him all through the raid. In the 120 s thaw the fire alone can give 96 health, about two injectors for free.
  **Fix:** after any hurt, healing from fire and food waits 5 s. Only the injector works at once.
- **Slow, single bites stop mattering.** Even with that wait, one bite every 23 s heals away at a good fire. The danger must come from groups.
- **Two injectors double what he can take.** Without healing the 8th bite kills him; with two injectors, the 15th. If raids become too easy, change the count first.
- **At a fire, food healing is small.** From 30 health he is full in 87 s, or 51 s with a hot tin. Food healing matters away from the fire.
- **Away from a fire he heals slower than today.** Today he heals at 0.67 a second as soon as he is not losing warmth. With this rule a flat day in made clothes gives 0.
- **I have no count of real bites in a raid.** The bot took 0, and his own plays were not logged. So I use limits here, not averages.
- **It is now three ways to heal.** That is only clear if each has one job: injector = in the fight, fire = after the fight, food = on the road.

## 2. Healing: three sources

| | Job | How fast | Limit |
|---|---|---|---|
| **Injector** | In the fight | 50 health in 2.5 s | Carries 2 |
| **Warmth** | After the fight | The warmer he feels, the faster | None when he feels 0 or colder |
| **Food** | On the road | 0.4 health a second while fed | One meal at a time |

### Injector

1. **Carry 2.** A bigger pouch can come later as gear.
2. **1 s to use.** He can walk. He cannot fire, run or climb during that second.
3. **Then it works by itself for 2.5 s.** He can fire, run and dodge.
4. **15 s before the next one.**
5. **A breaker's knock-down stops the 1 s use.** The injector is not lost.
6. **Health only.** No warmth, no stamina: those belong to fire and food.

**Where it comes from**
- **Found first:** 1 in the first wreck, then on about 1 in 8 frozen soldiers. That is 3 to 6 within 600 m of the start.
- **Made later:** the empty one stays in the pack. At the bench, 1 empty + 1 fluid from a dead breaker = 1 full. So a raid can pay back about one injector, never a pile.

**Against the first raid** (a bite takes 14, a breaker 45, at most 3 machines bite at once)

| | |
|---|---|
| One injector undoes | 3.6 bites, or 1 breaker hit |
| Two injectors undo, in one raid | 7 bites |
| One machine biting him | takes 14 a second, the injector gives 20: he wins |
| Three machines biting him | take 42 a second: he dies in 2.4 s from full health |
| An injector used while three bite | buys 1.2 s, less than the time to use it and the wait after |

So it rewards getting out first and then healing. It does not let him stand in the swarm.

### Warmth: one rule

**Health a second = 0.04 x the degrees he feels above 0, at most 1.**

| He feels | Example | Health a second | From 30 to full |
|---|---|---|---|
| 0 or colder | Night, storm, or a flat day in made clothes | 0 | never |
| +8 | Weak fire | 0.32 | 219 s |
| +17 | Good fire, no coat | 0.68 (today 0.67) | 103 s |
| +20 | Good fire and coat | 0.8 | 87 s |

**Does the one rule hold? Yes, with two guards:**
- It waits 5 s after any hurt.
- It starts only when his warmth is at least half, as today. A frozen man warms up first, then heals.

It also rewards a bigger fire, a coat and shelter without any new rule.

## 3. Food

1. **One state: fed, hot or cold.** No slots, no hunger bar, nothing bad when it ends.
2. **Hot:** heated 20 s at a burning fire and eaten there. Warmth, stamina and health.
3. **Cold:** eaten anywhere, even frozen. Stamina and health only, and less.
4. **The time counts from the moment he eats.**
5. **A new meal starts the time again. It never adds up.** Hot replaces cold. He cannot eat cold food while a hot meal lasts, so cheap food cannot stretch a hot one.
6. **Eating takes 3 s standing still with both hands.** Not on a wall, not in a fight.
7. **Food heals 0.4 a second while fed.** It waits 5 s after a hurt, and stops while his warmth is empty.
8. Still a proposal: a tin set down by a fire keeps heating while he is away. If the fire dies, it freezes again.

| Food | For | Hot | Cold | Where |
|---|---|---|---|---|
| **Tin** | The plain meal | +4°, +2 stamina/s, 90 s (36 health) | +1 stamina/s, 45 s (18 health) | Wrecks near home. 2 in the first. |
| **Ration bar** | The trail and the wall | +2°, +1.5 stamina/s, 90 s (36 health) | +1.5 stamina/s, 75 s (30 health) | 1 in 4 frozen soldiers |
| **Officer's ration** | The long trip | +4°, +2 stamina/s, 240 s (96 health) | +1 stamina/s, 120 s (48 health) | High or far wrecks, 1 in each |

**What the new time rule changes**
- **He should eat last, just before he leaves.** A tin eaten 40 s too early gives only 50 s on the road.
- **On the 300 m high walk** (feels -6, my guess) he then arrives at 9 warmth instead of 25.
- **The two first evenings do not change.** Those trips are 25 to 90 s, and most of the meal covers them even if he eats 18 s early.
- **It is simpler.** Healing can now be a plain rate, because the time always ends.

**The tests**

| | No food | Cold tin | Cold bar | Hot tin | Hot officer's |
|---|---|---|---|---|---|
| Bare-hand climb, full bar to empty | 15 s | 18 s | 20 s | 22 s | 22 s |
| In the open at 21:00, coat on | 41 s | 41 s | 41 s | 60 s | 60 s |
| In the open in the blizzard, coat on | 21 s | 21 s | 21 s | 24 s | 24 s |
| 30 health, flat day, no fire: ends at | 30 | 48 | 60 | 80 | 100 |
| 300 m at night in made clothes: warmth gone at | 163 m | 163 m | 163 m | 223 m | 272 m |

First evening, coat on, health lost to cold: careful 0, greedy 0, greedy with a patrol fight 26. If he waits 20 s and eats hot before the big trip: 0.

**Still hard?** Yes. Food never beats a night walk, a blizzard or a fall. **A chore?** No meal is ever needed.

## 4. Where food comes from: a ladder

| Step | What | When it unlocks | The catch |
|---|---|---|---|
| **1. Found** | Tins, ration bars, officer's rations | From the start, by reach: near, then high and far | It runs out |
| **2a. Picked** | Frozen berries at the edge of living forest | Day two, no tool | Weak food, comes back slowly |
| **2b. Fished** | Fish under river ice | An axe, and ice he can break | Cold, wet, waiting. Raw fish is poor: cook it. |
| **3. Farmed** | A heated grow house | Factory stage: spare heat, power and glass | Takes fuel from other things, and its heat draws machines |

- Steps 2 and 3 are outlines only.
- Each step costs something different: walking, then time in the cold, then factory heat.
- I did not find breakable ice in the code, so picking should come before fishing.

## 5. What the player must be able to know

For the UI Designer; no display is proposed here.
- **Fed or not.**
- **Hot or cold.**
- **About to end:** about 10 s before, so he does not start a climb on it.
- **Is he healing now, or waiting after a hurt?**
- **Injectors:** how many are left, one is working, and when the next is allowed.

## 6. Questions for the director

1. **After a hurt, fire and food healing wait 5 s?** My answer: yes. Without it, the thaw fire heals him through the raid.
2. **Carry 2 injectors, 15 s apart?** My answer: yes. Start hard, then raise it if raids feel unfair.
3. **No healing at all when he feels 0 or colder, except food and injector?** My answer: yes. It makes the fire the place to recover.
