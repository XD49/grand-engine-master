# UI-RADAR-2: small dot radar, full-screen map

25 Dec 2026, UI Designer. Pictures only. Nothing was tried in Unity.

## Weak points first

- **The game has none of this yet.** No small radar, no full-screen map, no data text. All marks and numbers are examples of mine.
- **It changes a locked rule.** "No minimap, the full map opens on M only" was locked. The director's words of 25 Dec change it. It also replaces the tube look approved in UI-MAP-2.
- **The full map hides far things.** The dark glass covers 30% of the screen on an early radar and 47% on a late one. A machine that stands far off in the snow is harder to see with your own eyes.
- **It is a lot to read.** That is what he asked for. In a fight nobody reads the right-hand column. Only the big red number and "BEHIND" are made for a fight.
- **The fan looks ahead only,** 60 degrees to each side. Behind and beside him there is one warning, for the nearest machine within 60 m.
- **Near metres are drawn wider than far ones.** Without that, a longer range pushes close machines onto his back. The price: a machine seems to speed up as it comes near.
- **Machines that stand close melt into one lump** on the small radar.
- **On the right, the small radar covers 27 px of the open bench panel.** It must hide while the bench is open.
- **The letters are a stand-in.** The font is not picked.

## 1. Small radar, while he walks

![left](1_small_left_day.png)
![right](2_small_right_day.png)

- It is three item places wide and stands on the bottom edge, joined to the bar.
- It turns with him. Up is where he faces.
- It shows him, home, the nearest machine with its metres, a sleeper, and north.
- **My pick: right.** The left side already has his health and warmth. The right side has the gun, and range belongs with the gun.

![night](3_small_right_night.png)

## 2. Full map, he keeps walking

![day](6_full_day_late.png)
![night](7_full_night_late.png)

- M opens it. The small radar goes away while it is open.
- He walks at half speed under it, as approved before.
- Boxes go round groups, never round a count. No machine has a number.
- The Watcher is never on it. The white boxes say only that he is held.

**What he must still read to stay alive**

| He needs | Where it is | Held? |
|---|---|---|
| Health, warmth, ammo, injector, item bar | Same place, nothing over them | Yes, 0 pixels changed in the day and night pictures |
| Feels-like ring and the wanted line | Same place, nothing over them | Yes, 0 pixels changed |
| Stamina line beside him | Same place, on top of the map | Yes in the day picture. The night still has none |
| Ground at his feet | The glass is thin round his body | Yes |
| Nearest machine ahead | Biggest number, top of the column, and in its box | Yes |
| A machine behind him | "BEHIND 31 M", low on its side | Yes, the nearest one only |
| A far machine, by eye | Behind the glass | **Weak**, see the weak points |

## 3. Three steps, same dots

![full](8_three_steps_full.png)
![small](9_three_steps_small.png)

One dot is 6 px at every step.

| | Early | Middle | Late |
|---|---|---|---|
| Full map reaches | 80 m | 120 m | 160 m |
| Small radar shows | 40 m | 60 m | 80 m |
| Boxes | Nearest only | Every group | Every group, joined by lines |
| Words at a box | Metres | + speed | + seconds until it is here, how loud, which side |
| Right column | None | Nearest two, home | + ground ahead, wind, cold, running lines |
| Other | A dead corner, many faults | Wreck, sleeper is named | Tails show where they came from, ice on the sleeper |

A few picture faults stay for ever, so it never looks new.

## 4. Opening while he walks

![opening](10_opening_while_he_walks.png)

- It grows from his feet in half a second. The words come last.
- The six walking frames are real, from the animation test plane. The map on them is drawn.
- He walks there with the rifle up and at normal speed, not at half speed.

## 5. The sleeper's new colour

- **Ash: machine red with the heat gone out.** Rare drops keep blue.
- It is a hollow block, so shape tells it apart as well as colour.
- When it wakes it becomes a full red mark.
- I tried a rose first. It looked comic.

## Checked

- Contrast of the marks on the full map: 4.0 to 12.4. My floor is 3.
- Bars, item bar, gun and ring compared with the pictures before the map was drawn: 0 pixels changed.
- Not checked: how it reads in motion, in a real raid, or in a blizzard. No blizzard was drawn.

## For the director

1. Small radar: right or left? My pick is right.
2. Is this the full map you meant?
3. Ash for the sleeper: yes or no?

Script: `tools/ui-mockups/ui_radar_2.py`
