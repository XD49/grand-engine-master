# UI-RADAR-3: the map held to his face, and a small map top right

**Sent back on 25 Dec: "No, wrong direction". It goes on in [UI-RADAR-4](../ui-radar-4/UI-RADAR-4.md), from the older round radar.**

25 Dec 2026, UI Designer. Pictures only. Nothing was tried in Unity.

## Weak points first

- **The game has none of this yet.** No small map, no full map, no heat picture. All marks, places and metres are mine.
- **The full map can get him killed.** It hides the whole world, and the arm turns once in 4 s. In my example the map still says 20 m when the machine hits him. See part 3.
- **Without the fire sign, home can be lost.** At night in wind his own fire warms too little ground to show amber. The burning wreck still does. So the bright spot on the map is not his home. See part 4.
- **Two fires look the same by day too.** Only their size differs.
- **The strip shows the old charger, with its core in front.** On 25 December the director asked for the core at the back.
- **He can still count machines,** as on the map already approved. No number of machines is written.
- **The small map covers more of the sky** than the one in round 2: 268 px square, it was 219.
- **On the small map a crowd runs together.** At 44 m and beyond it is one red group near the edge.
- The letters are a stand-in. The font is not picked.

## 1. The full map

![day](1_full_map_day.png)
![night](2_full_map_night.png)

- It covers the whole screen, like a device held to his face. No world is seen round it.
- He cannot walk. The game does not pause.
- A full circle. North is up.
- It shows warmth, machines, himself, north and three rings with metres. Of the machines that move, only the nearest has a box and a number.
- The sleeper is there in ash, with its metres, only after he found it himself.
- Gone from round 2: the data column, the running lines, the paths, the wreck sign, the words at the boxes.
- Dots are 6 px, the same as in round 2.
- **Kept on top: his health and warmth bars.** That is my choice. He stands still in the cold, so he must see both. Item bar, gun and the ring at the top are hidden.
- The white boxes say the Watcher holds him. They are needed here, because the map hides the white line at the top. They never say from where.

**What the colours say,** as on the approved heat picture: amber warms him. Blue only compares: darker is colder than the ground round it. Red is only for machines.

**What does not change:** it shows only machines that make a sound. Never the Watcher. The arm turns once in 4 s.

**This changes something he approved.** Heat was switched on with a left click. Here it is always on, because he asked for only heat and machines. The click would go. It is in question 1.

## 2. The small map, top right

![day](3_small_map_day.png)
![night](4_small_map_night.png)
![before and now](5_small_map_before_and_now.png)

- Flush in the top right corner.
- **It is a square, filled to the corners. The full map is a circle.** A square shows more ground in the same corner. It is in question 3.
- 65 x 65 dots of 4 px. It was 34 x 34 dots of 6 px, so about 3.7 times as many dots.
- His own arrow is now a small part of it. The ground, the heat and the machines fill the rest.
- It shows 60 m to each side. The ring is 30 m.
- In these stills he faces north. When he turns, the small map turns with him: up is where he looks. The full map keeps north up. Both as before, and he may not like that they differ.
- It covers no other part of the approved screen. 0 pixels changed outside it, day and night.
- The pick-up list on the right edge starts at 664 px, far below it.
- The open bench panel grows upward on the same side. From 8 lines on it would touch, so the small map hides while the bench is open. Worked out, not drawn.

## 3. What the map hides

![strip](8_what_the_map_hides.png)

The first big machine, with the game's own numbers: it walks 2.2 m/s, stops at 20 m, winds up for 2.4 s, then runs at 12 m/s. The 26 m where it starts is mine.

| Time | The map says | The truth |
|---|---|---|
| 0.3 s | 26 m | 25 m, walking |
| 3.5 s | 26 m | 20 m, winding up |
| 6.0 s | 20 m | 10 m, running |
| 6.8 s | 20 m | It hits him: 45 health, thrown 4 m, down 1.8 s |

**Which charger this is:** the old one, with its core in front, as it is in the game's code now. With the core at the back, the 2.5 s are for a dodge, not for a shot. He shoots after it has run past. The times stay the same only if the new one keeps these speeds.

So the map alone cannot save him. **His ears can.** The wind-up already has a rising whine in the game, and it starts about 4 s before the hit. In the bottom row he hears it, presses M, and has 2.5 s left.

I think this danger is good: a look at the map becomes a choice. It is fair only with these three rules. All three are mine:

1. **The world stays loud while the map is up.** Nothing is muffled. If the whine is not heard, the map is a trap.
2. **He drops the map fast.** M, or any key to walk, aim or shoot, lowers it in 0.25 s. So no key is ever dead. He hears the metal knock as it goes up and down.
3. **A hit knocks the map out of his hands at once.**

I did not make the arm faster or add a red warning on the glass. Then he would never need to listen.

## 4. With and without the fire sign

![compare](6_with_and_without_the_fire_sign.png)

- **A, no sign, as he asked.** The cleanest. By day it works. At night in wind home is gone, and only the wreck still shines.
- **B, a thin ring round his own fire.** Home is always there, and no fire looks like another. No picture of a flame.
- **C, the sign as before.**

**My pick is B.** It keeps the clean look he asked for, and it keeps the rule from UI-MAP-2 that home must always read. All other pictures here show A, because he asked for that one.

## 5. A better radar

![steps](7_three_steps.png)

It hears farther: 80, 120, 160 m. The dots never get finer. The first radar has one dead side, but the red marks stay clear there. In round 2 a better radar also gave more data. With less on the map, that part is gone: a better radar now means only more reach and fewer faults.

## 6. Checked

| | Day | Night |
|---|---|---|
| Full map: he against the glass | 18.4 | 13.7 |
| Full map: weakest machine | 6.2 | 4.8 |
| Full map: the 44 M | 6.1 | 4.9 |
| Full map: sleeper | 8.4 | 6.5 |
| Small map: weakest machine | 4.4 | 3.3 |

- Contrast on the finished pictures. Higher is easier to see.
- Not checked: how it moves, a raid with many machines on the small map, a blizzard, and anything in Unity.

## 7. Real or mine

- Real: the two world stills under the small map. The day still's test words are painted out.
- Real: the machine's speeds, wind-up and damage, read from the game's code on `survival/hud-sleeper-1`.
- Art's: the ring round the glass, drawn larger than it was made for, the plate metal beside it, and the machine in the strip.
- Blender, not the game: the world in the strip. It has no screen marks, no fire and no hands.
- Mine: the full window as a device. Art has not made one.

## Questions for the director

1. The full map: is this the one? It has two choices of mine in it. Heat is always on, with no left click. His health and warmth bars stay on top.
2. The fire: A no sign, B a thin ring, or C the sign? My pick: B.
3. The small map: is this enough to see? And square, or a circle like the full map? My pick: square.
4. The three rules in part 3: yes or no?

Made by `tools/ui-mockups/ui_radar_3.py` and `ui_radar_3_render.py`.
