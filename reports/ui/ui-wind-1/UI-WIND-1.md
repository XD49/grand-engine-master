# UI-WIND-1: how he reads the wind before he leaves home

**My pick: the cliff warns him before he goes, his pose tells him on top, and the ring only confirms it.** Loose snow falls over the cliff edge in front of the dark rock. The ring gets no new meter.

![the sheet](1_the_wind.png)

These are mock-ups, not game screens. The cliff and the mast are Art's, rendered in Blender in the game's day fog. The smoke, flame, snow in the air, coat and loose cloth are mine. The numbers come from SYS-WRECK-4 version 2 and SYS-WRECK-5. Both are proposals.

**Version 2, after the Checker's notes:** the wind now grows over the first 40 m past the top, the bad day is a bad morning, and the warning on a normal day is said correctly.

## Cons first

1. **Nothing at home warns him clearly.** From 182 m the rock is only 13 steps of 255 darker than the sky. The snow over the edge changes 95% of the points it touches by 15 steps or less. From 110 m that figure is about 32, and from 60 m about 75. So he must walk about 70 m towards the cliff to be sure.
2. **His fire and the ring look the same on a windy day and on a bad morning.** At home the wind is 2 m/s on both.
3. **On a normal day nothing at home warns him that the top kills in made clothes.** A quiet morning tells him about the weather, not about his clothes. The first warning is on the climb: Systems' howl from above that grows as he climbs.
4. **Snow hardly drifts at 3 m/s in the real world.** The snow on the windy day is stronger than nature.
5. **At night and in thick fog the cliff shows nothing.**
6. **Nobody has explained the blocks to him.** He has to learn them.
7. **All of it needs a day wind that changes.** In the game it is always 1.2 today.
8. **The wall is one short piece standing alone.** How the snow looks on a long cliff line is not tested.

## The numbers changed after your message

| | At home | 40 m past the top | Made clothes hold 2 | Flight suit holds 4 |
|---|---|---|---|---|
| Normal day | 1.2 | about 2.9 | fail | hold |
| Windy day | 2 | about 3.7 | fail | hold |
| Bad morning, over by 10:00 | 2 | about 5 | fail | **fail** |

- **3 m/s on low ground never comes by day.** I drew it because you asked for three strengths.
- **The first three days are always normal.** So he meets a normal cliff top first.
- **The wind grows by 1.7 m/s over the first 40 m past the top,** not in one step at the edge. On a bad morning it grows by 3.
- The wind also grows a little with height. On the pictures the top is 26 m over the crash, so they use 3.0 and 5.2.

## 1. The world, before he leaves

| | Normal day | Windy day | Bad morning |
|---|---|---|---|
| Smoke of his fire | leans about 30 degrees | about 45 | about 45 |
| Cliff edge, seen from home | clean | thin snow falls over it | the top of the dark rock is gone |
| Loose cloth on the mast | hangs | lifts | stands straight out |

- **On the climb Systems has snow blowing off the edge on a normal day too** (SYS-WRECK-5). That fits: a little loose snow that he sees only from close under the edge. I have not drawn it.
- **The snow must fall down in front of the rock.** A flag in the pale sky has almost no contrast.
- The smoke angles are how the game moves smoke today (`FireView.cs`).
- The mast is not decided. The snow works without it.

## 2. The ring: do his clothes hold? (a proposal)

The ring itself stays as decided. I propose new steps for the blocks and one more colour.

| Blocks | Wind | Who holds it |
|---|---|---|
| 1 | up to 1.6 m/s | made clothes, flight suit |
| 2 | up to 2.1 | made clothes, flight suit |
| 3 | up to 4.1 | flight suit |
| 4 | over 4.1 | nobody |

- **Grey: this wind takes nothing from him.** Shelter already shows this way, with the roof sign beside it.
- **White: it bites through.**
- **Red: the wind alone takes 4 degrees or more.** In made clothes, on a day without snowfall, that happens only above the cliff.
- **Why new steps:** with my first steps in UI-TOP-BUILD-1, all three winds show the same one white block.
- **What it costs:** snowfall and a blizzard both show four blocks.
- **Trouble with the snowfall we have:** its wind is 5 m/s. On this ring it is red even in the flight suit, on low ground too.

## 3. The first 40 m past the top

In made clothes on a normal day, in this order:

1. **On the climb:** the howl grows. The ring is still grey.
2. **At the edge:** the first snow comes at him and the hem of his coat starts to move. Still one grey block. After about 9 m it flaps, together with Sound's cloth.
3. **About 25 m on:** three white blocks. The wind bites through.
4. **About 40 m on:** three red blocks. The number is about -7.
5. **After about half a minute:** he pulls his shoulders up, his arms in and his head down. This is the picture.

- By Systems' sums he lives if he turns back by 70 to 90 seconds past the top.
- In the flight suit he stands upright in the same wind, and the blocks stay grey. That is how he shows "my clothes hold".
- **My pose and Systems' bent walk are one sign, drawn differently.** SYS-WRECK-5 lets him lean into the wind with an arm before his face. I tried the lean, and from behind you cannot see it. Raised shoulders and tight arms you can see. **I propose this shape for his bend, at the same moment.** I tested a standing grey body only, not a walk, and not the arm before the face.
- **On the climb the bend is not done.** On two worlds it comes 28 to 30 seconds before the top, while both his hands are on the rock. Systems lets him stop, shake and pull his arms in. My shape would be: shoulders up and head down, hands stay on the rock. I have not drawn or tested it.

## 4. The other way: the wind as a coloured number

I drew it fairly on the sheet. I do not pick it.

- In the flight suit on a normal day it is red, but the suit holds that wind.
- Amber on this ring already means "he gets warmer".
- At home it never passes 2, so it does not warn him before he goes either.
- For it: it is exact and needs no learning. If the director wants a number, its colour should follow his clothes, not the wind.

## If he never looks at the bar

- **Before he leaves he misses nothing.** The ring cannot see the cliff top.
- On top he still has the snow, the coat, the pose and the howl.
- He misses how bad it is. He also misses that the suit has failed on a bad morning, unless he reads the pose.
- How long he has left is on the warmth bar, not on the ring.

## For the director

1. **Ring:** blocks that follow his clothes (my pick), or a coloured wind number?
2. **Normal day:** quiet at home, then a howl and a little loose snow as he climbs (my pick; Systems and Sound count on the howl too)? Or no warning at all on a normal day?

## Files

Stills at 1080p: [home, normal](2_home_normal.png), [home, windy](3_home_windy.png), [home, bad](4_home_bad.png), [top, made clothes](5_top_made_clothes.png), [top, flight suit](6_top_flight_suit.png), [top, bad morning](7_top_bad_day.png). Scripts: `tools/ui-mockups/ui_wind_1.py` and `ui_wind_1_render.py`.
