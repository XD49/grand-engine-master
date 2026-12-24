# UI-WIND-1: how he reads the wind before he leaves home

**My pick: the cliff warns him before he goes, his pose tells him on top, and the ring only confirms it.** Loose snow falls over the cliff edge in front of the dark rock. The ring gets no new meter.

![the sheet](1_the_wind.png)

These are mock-ups, not game screens. The cliff and the mast are Art's, rendered in Blender in the game's day fog. The smoke, flame, snow in the air, coat and loose cloth are mine. The numbers come from SYS-WRECK-4 **version 2**, which is a proposal.

## Cons first

1. **Nothing at home warns him clearly.** From 182 m the rock is only 13 steps of 255 darker than the sky. The snow over the edge changes it by 15 steps at most. From 110 m it is about 32, and from 60 m about 75. So he must walk about 70 m towards the cliff to be sure.
2. **His fire and the ring look the same on a windy day and on a bad day.** At home the wind is 2 m/s on both.
3. **On a normal day nothing you can see warns him.** There is no snow over the edge, and the top still kills him in made clothes. Only the howl can warn him, and I cannot show sound.
4. **Snow hardly drifts at 3 m/s in the real world.** The snow on the windy day is stronger than nature.
5. **At night and in thick fog the cliff shows nothing.**
6. **Nobody has explained the blocks to him.** He has to learn them.
7. **All of it needs a day wind that changes.** In the game it is always 1.2 today.
8. **The wall is one short piece standing alone.** How the snow looks on a long cliff line is not tested.

## The numbers changed after your message

| | At home | On top | Made clothes hold 2 | Flight suit holds 4 |
|---|---|---|---|---|
| Normal day | 1.2 | about 2.8 | fail on top | hold |
| Windy day | 2 | about 3.6 | fail on top | hold |
| Bad day | 2 | about 5 | fail on top | **fail on top** |

- **3 m/s on low ground never comes by day in version 2.** I drew it because you asked for three strengths.
- **On top the wind is 1.6 stronger, not 1.5.** On a bad day it is 3 stronger.
- The wind also grows a little with height. On the pictures the top is 26 m over the crash, so they use 2.9 and 5.1.

## 1. The world, before he leaves

| | Normal day | Windy day | Bad day |
|---|---|---|---|
| Smoke of his fire | leans about 30 degrees | about 45 | about 45 |
| Cliff edge | clean | thin snow falls over it | the top of the dark rock is gone |
| Loose cloth on the mast | hangs | lifts | stands straight out |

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
- **Red: the wind alone takes 4 degrees or more.** In made clothes, by day, that happens only above the cliff.
- **Why new steps:** with my first steps in UI-TOP-BUILD-1, all three winds show the same one white block.
- **What it costs:** snowfall and a blizzard both show four blocks.
- **Trouble with the snowfall we have:** its wind is 5 m/s. On this ring it is red even in the flight suit, on low ground too.

## 3. The moment on top

- **The world:** snow comes at him and his coat flies.
- **He:** shoulders up, arms tight. In the flight suit he stands upright in the same wind. That is how he shows "my clothes hold".
- **The ring:** grey to red, and the number falls from about 0 to about -6.
- I tried a body that leans into the wind. From behind you cannot see it, so I dropped it.
- In made clothes on a normal day he dies after about three minutes. By Systems' sums he lives if he turns back within 60 seconds.

## 4. The other way: the wind as a coloured number

I drew it fairly on the sheet. I do not pick it.

- In the flight suit on a normal day it is red, but the suit holds that wind.
- Amber on this ring already means "he gets warmer".
- At home it never passes 2, so it does not warn him before he goes either.
- For it: it is exact and needs no learning. If the director wants a number, its colour should follow his clothes, not the wind.

## If he never looks at the bar

- **Before he leaves he misses nothing.** The ring cannot see the cliff top.
- On top he still has the snow, the coat, the pose and the howl.
- He misses how bad it is. He also misses that the suit has failed on a bad day, unless he reads the pose.
- How long he has left is on the warmth bar, not on the ring.

## For the director

1. **Ring:** blocks that follow his clothes (my pick), or a coloured wind number?
2. **Normal day:** should the howl be the only warning (my pick), or should a little snow fall over the edge then too?

## Files

Stills at 1080p: [home, normal](2_home_normal.png), [home, windy](3_home_windy.png), [home, bad](4_home_bad.png), [top, made clothes](5_top_made_clothes.png), [top, flight suit](6_top_flight_suit.png), [top, bad day](7_top_bad_day.png). Scripts: `tools/ui-mockups/ui_wind_1.py` and `ui_wind_1_render.py`.
