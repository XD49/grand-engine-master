# SYS-FOOD-2: food and healing (version 3)

Systems, 24 Dec 2026. Version 3 closes SYS-FOOD-1, the open food question. Version 2 is in git at `1f20c870f`.
Picture: `SYS-FOOD-2_sheet.png`. Sums: `sys_food2_sim.py`.

**Decided, 23 Dec:**
- Fire and food healing wait 5 s after any hurt. The injector does not.
- He carries 2 injectors, 15 s apart. One gives 50 health in 2.5 s.
- No natural healing at 0 or colder.
- Hot food gives warmth, stamina and health. Cold food gives stamina and health only, and less.
- The meal's time counts from when he eats. No hunger bar.

**Everything else here is a proposal.** Food is partly built on Coder 4's branch, with version 2's numbers. His last step is compiled only, not checked.

**New in version 3:**
- **Cold food gives half of everything, and no warmth.** One rule replaces six numbers. In version 2 the cold ration bar was as good as the hot one.
- The injector's sums against the swarm were wrong. They are corrected.
- Three details he was never asked about are now questions.

## 1. Cons first

- **The raid happens at a fire.** The core only thaws beside a real fire, so "warmth heals better" heals him all through the raid. In the 120 s thaw a good fire can give 96 health in a coat, 82 without, about two injectors for free.
  **Fix, decided:** after any hurt, healing from fire and food waits 5 s. Only the injector works at once.
- **Slow, single bites stop mattering.** Even with that wait, one bite every 23 s heals away at a good fire in a coat, or every 26 s without one. The danger must come from groups.
- **Two injectors double what he can take.** Without healing the 8th bite kills him; with two injectors, the 15th. If raids become too easy, change the count first.
- **At a fire, food healing is small.** From 30 health he is full in 87 s, or 51 s with a hot tin. Food healing matters away from the fire.
- **Away from a fire he heals slower than today.** Today he heals at 0.67 a second as soon as he is not losing warmth. With this rule a flat day in made clothes gives 0.
- **I have no count of real bites in a raid.** The bot took 0, and his own plays were not logged. So I use limits here, not averages.
- **Coder 4 must change the cold numbers.** They were built from version 2.
- **The ration bar loses its own trick.** It is now a tin with half the warmth. That is simpler, and also duller.
- **It is now three ways to heal.** That is only clear if each has one job: injector = in the fight, fire = after the fight, food = on the road.

## 2. Healing: three sources

| | Job | How fast | Limit |
|---|---|---|---|
| **Injector** | In the fight | 50 health in 2.5 s | Carries 2 |
| **Warmth** | After the fight | The warmer he feels, the faster | None when he feels 0 or colder |
| **Food** | On the road | 0.4 health a second while fed | One meal at a time |

### Injector

1. **Carry 2 (decided).** A bigger pouch can come later as gear.
2. **1 s to use.** He can walk. He cannot fire, run or climb during that second.
3. **Then it works by itself for 2.5 s.** He can fire, run and dodge.
4. **15 s before the next one.**
5. **A breaker's knock-down stops the 1 s use.** The injector is not lost.
6. **Health only.** No warmth, no stamina: those belong to fire and food.

**Where it comes from**
- **Found first:** 1 in the first wreck, then on about 1 in 8 frozen soldiers. The code lays 24 to 50 soldiers within 600 m of the start, so that is 3 to 6.
- **Made later:** the empty one stays in the pack. At the bench, 1 empty + 1 fluid from a dead breaker = 1 full. So a raid can pay back about one injector, never a pile. **He was not asked yet: question 1.**

**Against machines**

| | |
|---|---|
| **First night, a patrol** (a bite takes 8) | One injector undoes 6 bites |
| **First raid** (a bite takes 14, a breaker 45) | One injector undoes 3.6 bites, or 1 breaker hit. Two undo 7 bites |
| **One machine on him** | Bites once in about 2.1 s, so 7 health a second. He has 15 s to wait for the next injector, and loses about 100 in that time. **One injector does not win him that fight.** He must shoot or leave |
| **Three machines on him** | About 20 a second. Dead in 5 s from full health |
| **Three biting, more waiting behind** | Up to 42 a second. Dead in 2.4 s. An injector buys about 1 s |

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
- It waits 5 s after any hurt (decided).
- It starts only when his warmth is at least half, as today. A frozen man warms up first, then heals.

It also rewards a bigger fire, a coat and shelter without any new rule.

## 3. Food

1. **One state: fed, hot or cold.** No slots, no hunger bar, nothing bad when it ends.
2. **Hot:** heated 20 s at a burning fire and eaten there. Warmth, stamina and health.
3. **Cold:** eaten anywhere, even frozen. **Half the stamina, half the health, no warmth.** It lasts as long as hot.
4. **The time counts from the moment he eats.**
5. **A new meal starts the time again. It never adds up.** Hot replaces cold. He cannot eat cold food while a hot meal lasts, so cheap food cannot stretch a hot one.
6. **Eating takes 3 s standing still with both hands.** Not on a wall, not in a fight. Question 2.
7. **Hot food heals 0.4 a second, cold 0.2.** It waits 5 s after a hurt, and stops while his warmth is empty.
8. **A tin set down by the fire heats by itself.** He need not stand and watch. If the flames die first, it stays cold. Embers and a coal bed do not heat it.

| Food | For | Hot | Cold | Where |
|---|---|---|---|---|
| **Tin** | The plain meal | +4°, +2 stamina/s, 90 s (36 health) | +1 stamina/s, 90 s (18 health) | Wrecks near home. 2 in the first. |
| **Ration bar** | The spare in the pack | +2°, +2 stamina/s, 90 s (36 health) | +1 stamina/s, 90 s (18 health) | 1 in 4 frozen soldiers |
| **Officer's ration** | The long trip | +4°, +2 stamina/s, 240 s (96 health) | +1 stamina/s, 240 s (48 health) | High or far wrecks, 1 in each |

**What the new time rule changes**
- **He should eat last, just before he leaves.** A tin eaten 40 s too early gives only 50 s on the road.
- **On the 300 m high walk** (feels -6, my guess) he then arrives at 9 warmth instead of 25.
- **The two first evenings do not change.** Those trips are 25 to 90 s, and most of the meal covers them even if he eats 18 s early.
- **It is simpler.** Healing can now be a plain rate, because the time always ends.

**The tests**

| | No food | Any cold meal | Hot tin | Hot officer's |
|---|---|---|---|---|
| Climbing a steep wall with gear, full bar to empty | 15 s | 18 s | 22 s | 22 s |
| In the open at 21:00, coat on: he shivers after | 41 s | 41 s | 60 s | 60 s |
| In the open in the blizzard, coat on: he shivers after | 21 s | 21 s | 24 s | 24 s |
| 30 health, flat day, no fire: ends at | 30 | 48 (officer's 78) | 80 | 100 |
| 300 m at night, feels -10 (my guess): warmth gone at | 163 m | 163 m | 223 m | 272 m |

First evening, coat on, health lost to cold: careful 0, greedy 0, greedy with a patrol fight 26. If he waits 20 s and eats hot before the big trip: 0.

**Still hard?** Yes. Food never beats a night walk, a blizzard or a fall. **A chore?** No meal is ever needed.

## 4. Where food comes from: a ladder

| Step | What | When it unlocks | The catch |
|---|---|---|---|
| **1. Found** | Tins, ration bars, officer's rations | From the start, by reach: near, then high and far | It runs out |
| **2a. Picked** | Frozen berries at the edge of living forest. A handful is a small cold meal: half a tin's time (a guess) | Day two, no tool. Question 3 | Always cold. A bush is full again after 3 days (a guess) |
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

## 6. Not verified

- Nothing was played. The numbers are sums from the game's own rules.
- The bite times are read from the code, not timed in a fight. I have no count of real bites in a raid.
- The berry numbers are guesses. No sum stands behind them.
- Whether 3 s of eating and 20 s of heating feel right.

## 7. Questions for the director

1. **May he refill an empty injector at the bench, with fluid from a dead breaker?** My pick: yes. Then a won raid pays back one injector. The other way is found only: harder, and one day they run out.
2. **Try 20 s to heat a meal and 3 s to eat it, standing still?** My pick: yes, to try. He sets the tin by the fire and does other work meanwhile. The 3 s keeps him from eating in a fight.
3. **Are frozen berries the first food that comes back?** My pick: yes, from day two. They are weak and always cold, so tins stay worth finding. Fishing and the grow house come later.
