# SYS-FOOD-2: the full food system

For the director to decide. Nothing is built or play-tested. **Every food number is my proposal.**
Picture: `SYS-FOOD-2_sheet.png`. Sums: `sys_food2_sim.py`. Code facts are from the crash-site branch (`60e93929f`).

## 1. Where the outline breaks

- **He already heals for free.** Today health comes back by itself at 0.67 a second when he is warm and not losing warmth, so at any good fire. Empty to full takes 150 s. If that stays, health from food means almost nothing.
  **Fix:** the fire heals him only up to half (50). Food does the rest.
- **Healing would never end at a fire.** The meal's time stops there, so its healing would run on for ever.
  **Fix:** a meal gives a fixed amount of health, not health for a time.
- **Cheap cold food could stretch a hot meal.** He eats one tin hot, then keeps it going with cold bars.
  **Fix:** cold food eaten during a hot meal gives only its health. The warmth, stamina and time stay as they were.
- **On a flat day in made clothes, food gives no warmth he needs.** He loses nothing there. Food then matters for climbs, high ground, night and wounds only. I think that is right.
- **Dying is a full heal.** He wakes with 100 health. He also loses all he carries, so I would leave it, but watch for it.

## 2. The rules

1. **One state: fed.** It is hot or cold, and it has a time. No slots, no hunger bar, nothing bad when it ends.
2. **Hot:** heated 20 s at a burning fire and eaten there. It gives warmth, stamina and health.
3. **Cold:** eaten anywhere, even frozen. It gives stamina and health only.
4. **Eating takes 3 s standing still with both hands.** So he cannot eat on a wall or in a fight.
5. **Eating again refills, never adds up.** A hot meal replaces a cold one.
6. **The time runs only while he is away from a fire.**
7. **A tin set down by a fire keeps heating while he is out.** If the fire dies, it freezes again. The pack never tracks heat.
8. **Food heals 0.5 health a second** until its amount is used up. It does not heal while his warmth is empty.

## 3. The foods

| Food | What it is for | Hot | Cold | Where |
|---|---|---|---|---|
| **Tin** | The plain meal at the fire | +4°, +2 stamina/s, 40 health, 90 s | +1 stamina/s, 20 health, 45 s | Wrecks near home. 2 in the first wreck. |
| **Ration bar** | The food for the trail and the wall | +2°, +1.5 stamina/s, 30 health, 90 s | **+1.5 stamina/s, 25 health, 75 s** | Frozen soldiers, 1 in 4 |
| **Officer's ration** | The long trip | +4°, +2 stamina/s, 60 health, **240 s** | +1 stamina/s, 30 health, 120 s | High or far wrecks, where he needs made clothes. 1 in each. |
| **Fish** (only if food can come back) | The food that never runs out | Same as a tin | +0.5 stamina/s, 10 health, 45 s | Under river ice |

## 4. The tests

**A 15 s bare-hand climb** (full bar to empty)

| No food | Fish cold | Tin or officer's cold | Bar, hot or cold | Tin, officer's or fish hot |
|---|---|---|---|---|
| 15 s | 17 s | 18 s | 20 s | 22 s |

**After a fight.** He ends it with 30 health and sits by a fire.

| | Health he reaches | Time |
|---|---|---|
| Today, no food | 100 | 104 s |
| New rule, no food | 50 | 30 s |
| + tin cold / hot | 70 / 90 | 70 / 110 s |
| + bar cold / hot | 75 / 80 | 80 / 90 s |
| + officer's cold / hot | 80 / 100 | 90 / 130 s |

- **Food never saves him inside a fight.** In a 20 s fight it heals 10. One swarm bite takes 14, one patrol bite 8, a breaker 45.
- A hot tin is worth about 5 patrol bites, or 3 swarm bites.

**A 300 m walk on day two** (180 s in snow, starting warm)

| | No food or cold food | Hot tin | Hot officer's ration |
|---|---|---|---|
| Flat, day, made clothes | arrives full | full | full |
| Flat, day, dead man's coat only | shivers at the end | arrives at 72 | arrives full |
| High ground, day, made clothes (feels -6, my guess) | bar empty at 268 m, loses 18 health | arrives at 25 | arrives at 63 |
| Night, 21:00, made clothes | **dies on the way** | bar empty at 224 m, loses 70 health | bar empty at 274 m, loses 14 health |

So food stretches a night walk but does not replace a fire halfway.

**The blizzard, coat on:** 21 s before he shivers, 24 s with a hot tin, 21 s with any cold food.

**The first evening, coat on**

| | Cold tin or none | Hot tin after the pallet trip | Waits 20 s, eats hot before the pallet trip |
|---|---|---|---|
| Careful: health lost to cold / seconds shivering | 0 / 0 | 0 / 0 | 0 / 0 |
| Careful + patrol fight | 0 / 7 | 0 / 0 | 0 / 10 |
| Greedy | 0 / 25 | 0 / 23 | 0 / 14 |
| Greedy + patrol fight | 26 / 45 | 26 / 43 | 0 / 34 |

Bites are not counted. With the new healing rule they now last: a careful player bitten to 40 health sleeps at 50 unless he spends a tin.

**Is it still hard?** Yes. Cold food never warms him, a fall still costs 10 health at 2 m, and wounds stop healing for free. The healing rule makes the game harder than today.

**Is it a chore?** No meal is ever needed. I expect 2 or 3 a day (one day is 20 min): before a climb, before a long trip, after a fight.

## 5. Where food comes from

**A. Found only.** Wrecks and frozen soldiers.
- About 24 to 50 soldiers lie within 600 m of the start, so 6 to 12 bars, plus the 2 tins. At 2 or 3 meals a day that is about 3 to 6 days.
- Good: every meal is a reason to visit a new wreck. Nothing new to build.
- Bad: the land near home runs empty for ever. If he runs out, he is stuck at half health.

**B. Found + fish later.** He breaks river ice with the axe and waits about 40 s by the open water. One fish per hole, and that hole gives no more until the next day.
- Good: a long game never runs dry. Raw fish is poor, so it pulls him back to the fire.
- Bad: waiting is close to a chore. Falling in makes him wet. It needs ice he can break, which I did not find in the code.

**My answer: build A now, add B when found food runs thin.** The world is one long world, so it will.

## 6. Seen and heard

- **Fed hot:** the stamina line beside him turns warm orange. The frost edge pulls back. Thick steaming breath.
- **Fed cold:** the same line in a pale tint. No steam, no change to the frost.
- **Ending:** the tint fades over the last 10 s. No icon, no timer.
- **Healing:** the life bar shows and climbs slowly until the meal's health is used up.
- **Sounds:** frost cracks, then a hiss when hot. A hard crunch for frozen food.
- **Risk:** pale on snow is hard to see. UI should test it on a white ground first.

## 7. Later gear, not specced

- **Flask:** holds one hot drink, so a small hot effect away from a fire.
- **Cooking pot:** joins two foods into one longer meal.

## 8. Questions for the director

1. **Fire heals only to half, food does the rest?** My answer: yes. Without it, food healing is not felt.
2. **Food found only, or fish later too?** My answer: found first, fish later.
3. **These three foods first (tin, ration bar, officer's ration)?** My answer: yes. If he wants fewer, drop the officer's ration until there is a high wreck to put it in.
