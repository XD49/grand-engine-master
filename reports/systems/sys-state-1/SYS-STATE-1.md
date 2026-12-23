# SYS-STATE-1: every state he can be in

Systems, 24 Dec 2026. A proposal. For the director, the UI Designer and the coders.
Picture: `SYS-STATE-1_sheet.png`. Sums: `sums.py`. Signs in the picture are the UI Designer's (UI-TOP-2).

**My answer: eight signs.** Five are about his body. Three explain the feels-like number. Everything else he already sees somewhere else.

**Decided by the director, 24 Dec:** all state signs go to the top of the screen, small. The bottom left keeps only the life and warmth bars. How they sit there is the UI Designer's next page (UI-TOP-3). This page only says which signs exist and what they do.

How to read the "Source" column:
- **Decided**: the director has said it.
- **Code**: it works this way on `survival/one-1` (`1e017d397`). I read it, I did not run it.
- **Mine**: a first number to try.

## 1. Cons first

- **Eight signs are still many to learn.** They have no names on the screen (decided). Only the open pack explains them.
- **Small signs make the clocks hard to read.** Only fed and oiled have one. At that size a shrinking edge may read better than numbers.
- **Cutting "out of breath" needs more of the stamina glass.** The glass is approved for climbing only. It would have to show on the ground too. Question 3 asks for it.
- **The hot meal changes the number, but its sign is not one of the three near the number.** He can wonder where 4 degrees come from. Section 5 has the fix.
- **Oiled does nothing by itself.** It is only a warning. If fire is rarely near, the sign is noise.
- **Too heavy and out of breath together are a trap.** Over 500 no stamina comes back. So he stays out of breath until he drops something.
- **Being on fire is new work.** Today the fire only hurts him while he stands in it.
- **Wet has no clock.** I cannot give an honest time, because it depends on the fire he finds.

## 2. The eight signs

Listed worst first. "On / off" uses two values, so a sign never flickers at the edge.

| | Sign | Good or bad | About | How he gets it | How it ends | Clock |
|---|---|---|---|---|---|---|
| 1 | **Burning** | Bad, hurts | Body | Stands in a flame or on embers. Or he is oiled and touches a flame | Steps out. If oiled: burns out, a dive into snow, or water | No |
| 2 | **Frostbite** | Bad, hurts | Body | Warmth is empty | Warmth is back at 5 of 100 | No |
| 3 | **Oiled** | Bad, warning | Body | Stands in an unlit oil pool for 1 s | Wears off, or it burns away | Yes, 90 s |
| 4 | **Too heavy** | Bad, slows | Body | Pack over 500 | Pack at 500 or less | No |
| 5 | **Fed** (cold or hot) | Good | Body | Eats | Time runs out | Yes, by the food |
| 6 | **Wet** | Bad, colder | Number | Wades or falls in water. On at 10% wet | Dries. Off at 5% | No |
| 7 | **Heated** | Good | Number | A fire gives him 5 degrees or more | Under 4 degrees | No |
| 8 | **Sheltered** | Good | Number | Half of the wind is blocked where he stands | Under 40% blocked | No |

## 3. What each one changes

| Sign | Numbers | Source |
|---|---|---|
| **Burning, standing in a fire** | Up to 10 health a second in a fire of 8 kW or more. Nothing under 3 kW. Embers: 1 a second | Code |
| **Burning, oiled** | 8 health a second for 5 s, so 40 of 100. It goes with him when he runs | Mine |
| **Frostbite** | Health falls at 1.5 times the speed his warmth fell. At -15 that is 2.3 a second, 43 s from full life | Code |
| | No healing. A fire heals only with warmth over half. Food stops healing when warmth is empty | Code for the fire, SYS-FOOD-2 for food |
| | No lasting injury. When warmth is back, it is over | Mine |
| **Oiled** | Nothing, until a flame touches him or a spark lands on him. Then he burns, as above | Mine |
| **Too heavy** | Slow walk, no run, jump or dodge. Climbing costs double. At 600 nothing more goes in | Decided |
| | No stamina comes back | Decided |
| | Walk at 60% | Mine |
| **Fed, cold** | Weaker stamina, and no warmth. It heals at the same speed as hot food, but for half as long. Tin: +1 stamina and 0.4 health a second for 45 s, so 18 health | Decided in kind, numbers mine (SYS-FOOD-2) |
| **Fed, hot** | Warmth, stamina and health. Tin: +4 degrees, +2 stamina and 0.4 health a second for 90 s, so 36 health | The same |
| **Wet** | Up to -15 degrees when soaked. River 0.6 m: -7.5. Hole 0.9 m: -11 | Code |
| **Heated** | Adds degrees: about +8 at a weak fire, +17 at a good one | SYS-FOOD-2 |
| | Stamina comes back twice as fast. It dries him | Code |
| | Heals 0.04 health a second for each degree he feels above 0, at most 1 | Mine (SYS-FOOD-2) |
| | No healing by itself at feels-like 0 or colder | Decided |
| | Only with warmth over half | Code, and SYS-FOOD-2 |
| **Sheltered** | Takes away the wind part of the cold, by the share of wind blocked. No heat of its own | Code |

**All bad things together stop healing.** After any hurt, fire and food wait 5 s (decided). Burning and frostbite count as hurts. The injector still works.

## 4. What happens when two meet

| Together | What happens |
|---|---|
| **Wet + cold** | They add. A night that feels -15 feels -26 when he comes out of a hole. Warmth lasts 37 s instead of 64 |
| **Wet + fire** | From a hole: dry in 28 s at a good fire, 56 s at a weak one, over 8 minutes in the open. From the river: 19 s and 37 s |
| **Wet + shelter** | Shelter does not dry him. He needs heat |
| **Oiled + fire** | He catches fire when he touches the flame. Warming himself 2 m away is safe |
| **Oiled + water** | Water does not wash oil off (mine, question 4) |
| **Burning + water** | Stepping into water puts him out, and he is wet |
| **Burning + snow** | A dive into snow puts him out. It costs 18 stamina. With no stamina, or over 500, he cannot dive and must let it burn out |
| **Fed hot + cold** | +4 degrees, no more. A meal does not save a freezing man |
| **Too heavy + stamina empty** | Nothing comes back until he drops something |
| **Too heavy + thin ice** | He always breaks a pond edge (SYS-ENV-1) |
| **Heated + sheltered** | They add. This is the hull with a fed fire, the night he survives |

**The same rules hold for every body.** Machines get wet, oiled and burnt too. Water stops the small ones (decided). They have no signs.

## 5. Which ones explain the feels-like number

- Wet, heated and sheltered change the number, so they should be the signs nearest to it.
- The hot meal changes it too, but it has a clock, so it stays with the body signs.
- **The fix: the open pack shows the number as a sum.** For example:

| Air | Wind | Fire | Hot meal | Wet | Feels like |
|---|---|---|---|---|---|
| -8 | -6 | +17 | +4 | -11 | **-4** |

- Shelter has no line of its own. It makes the wind line smaller.
- The coat (+3) and made clothes (+6) get a line when worn.

## 6. What is not a sign, and why

One rule: **a thing is told in one place only.**

| Thing | Where he sees it | My call |
|---|---|---|
| **Out of breath** | The stamina glass by his hands. Empty until 30: 8 s standing, 5 s by a fire, 17 s walking | **Cut the sign.** Keep the rule. The glass must then show on the ground too, and look different until 30 is reached |
| **Hot meal** | The fed sign, with steam | **Merge with fed.** He is only ever one of the two |
| **Injector cooling** | Its own clock above the injector | Not a state of his body |
| **Wanted** | The Watcher's light, sound and mark | Not a state of his body. No clock: it depends on hiding |
| **Cold, shivering, freezing** | The amber bar, frost on the body, shaking | No signs. Only empty warmth gets one |
| **Healing waits 5 s** | Nowhere yet | No sign. It would blink all through a fight |
| **Stunned** by a flash, 2 s | The screen and his body | No sign |
| **Knocked down** by a breaker or a stone | His body lies there | No sign |
| **Slippery ice** | His feet slide, and the ice shines | No sign |
| **River current** | It pushes him | No sign |
| **In the crawler** | He sits in it. Heated and sheltered light up as usual | No new state |
| **On an open sled** | The number falls from his own wind | No new state |

**Cut completely. I would not add these later either:**
- Hunger and thirst. "No hunger bar" is decided.
- Tired from no sleep. Sleep is not designed.
- Bleeding, broken leg, poison, illness. Each is a chore with its own cure item.
- Too hot. More heat is always good in this game.
- Cold shock from falling in water. The -11 already does the job.

## 7. For the UI Designer

- At most eight signs at once: five about the body, three about the number.
- The order of danger is the order of the table in section 2. My proposal: bad signs come first, so danger is always in the same place.
- Your oil time was 1:35. Mine is 90 s, so 1:30 at the start.
- Your burning text says "Lie in the snow". The key that does it is the dive.
- "Frostbite" needs no other name if question 2 gets a yes.

## 8. For the coders

| Sign | On | Off | Is it in the code? |
|---|---|---|---|
| Burning | Fire hurt over 0, or on fire | Fire hurt 0, and not on fire | Fire hurt yes. On fire: not found |
| Frostbite | Warmth 0 | Warmth 5 | The drain yes. The sign no |
| Oiled | 1 s in an unlit pool | 90 s, or burnt | Not found |
| Too heavy | Weight over 500 | 500 or less | Yes, in the playground pack only |
| Fed | Meal eaten | Time out | Yes, in the food playground |
| Wet | 0.10 | 0.05 | The amount yes. The sign no |
| Heated | +5 | +4 | The heat yes. +5 is already the line for faster stamina |
| Sheltered | 0.50 | 0.40 | The share yes. The sign no |

- **One list.** Each state gives its name, sign, place, danger order and seconds left. The screen only reads the list.
- **Saved with the game:** how wet, oil time left, meal and its time left.
- **After death:** all states are cleared (mine).
- **Co-op:** each player has their own. Another player's states show only on that body.

**Build order:** fed, heated, sheltered, too heavy, wet and frostbite first. Burning in a fire next. Oiled and being on fire last, with the oil itself.

## 9. Questions for the director

1. **Does fire follow him only when he is oiled?** My answer: yes. A dry man burns only while he stands in the fire, as today. Otherwise every camp fire becomes a danger.
2. **Is frostbite over as soon as he is warm again?** My answer: yes. It already costs health. A lasting injury would punish him twice.
3. **May the "out of breath" sign go?** My answer: yes, if the stamina glass also shows on the ground. You approved it for climbing only. It would show whenever his stamina is not full. If you want it for climbing only, the sign must stay.
4. **Does oil on him wear off after 90 s, and nothing washes it off?** My answer: yes. Then stepping in oil matters for one fight, not for a whole trip.

## 10. Not checked

- I did not open Unity.
- "Not found" means I searched the code on that branch and did not find it.
- The feels-like values -15 and -26 are examples, not measured nights.
- Nobody has tried 8 health a second, 5 s or 90 s.
