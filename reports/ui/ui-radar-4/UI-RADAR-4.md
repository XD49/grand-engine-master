# UI-RADAR-4: back to the round radar

25 Dec 2026, UI Designer. Pictures only. Nothing was tried in Unity.

## Weak points first

- **The game has none of this yet.** No radar, no full map, no heat picture. All marks, places and metres are mine.
- **I had to guess which circle he means.** Pass 4 goes on from G on the sheet below. If he points at another one, this pass changes.
- **The burning wreck glows like his own fire,** and it is larger. Without the fire icon nothing tells the two apart.
- **The full map still hides the world.** A charger can hit him while he looks. That was shown in [UI-RADAR-3, part 3](../ui-radar-3/UI-RADAR-3.md), and it is the same here.
- **The small radar is bigger than before:** 300 px square, it was 219. Big dots and more of them need the room.
- **A crowd at the edge of the small radar is one red cloud.**
- He can still count machines that stand apart. No number of machines is written.

## 1. Which circle?

![which](1_which_circle.png)

Every round radar from before the fan, oldest first.

| | What it was | What he said then |
|---|---|---|
| A | The first tube, clean lines | He asked for an old, worn radar |
| B | Worn, coarse dots, one dead side | Approved |
| C | B with warm spots and machine dots | He liked the machine dots, and asked for warmth like a thermal camera |
| D | B as a heat picture | Approved |
| E | The heat picture in fine lines | No answer of its own |
| F | Radar round 1, fine lines, good parts | "I like the glitch or the low resolution looks" |
| **G** | **Radar round 1, the same one, nearly broken** | **The same answer. It is the newest full one, and the only glitchy one in that round** |
| H | Radar round 1, small | He asked for it in the toolbar |
| I | Radar round 2, small, sent together with the fan | He asked for more resolution, top right |

F and G were on one sheet. So his words may be about either of them. I read them as G, because G has the glitch and the low resolution.

## 2. The full map, from G

![day](2_full_map_day.png)
![night](3_full_map_night.png)

**Kept from G:** the dark glass, the broken lines of dots, the slips, the noisy band, the dead side, the ring, the height lines, the arm, the round red dots, the box with metres, the letters.

**Changed:**

| What | Why |
|---|---|
| It fills the screen. The dots grow with it, 5 to 7 px, so it is as coarse as G | His answer: a full window |
| The fire icon is gone. His fire is a warm spot | His answer: only heat and enemies |
| Things that warm him glow amber | His answer |
| The sleeper is ash, not blue | Approved |
| A machine the arm just passed stays red. In G it turned almost white | White is only for the Watcher |

- Beside the ring it is dark now. The bright metal plate of pass 3 is gone.
- He cannot walk, and the game does not pause.
- His health and warmth bars stay. That is my choice.
- The white boxes at night say the Watcher holds him. They were in G too.
- **His own fire is never smaller than 5 dots.** In wind at night it really warms less than that. Without this he would lose his home on the map. That is my rule.

## 3. How much heat?

![heat](6_how_much_heat.png)

- **1, only what warms him glows.** The glass stays dark, as in G.
- **2, the cold ground in blue too.** It is closer to the heat picture in D. It covers more of what he liked.

**My pick is 1.** I think the full colour picture is what took the old look away in pass 3. That is my guess.

## 4. The small radar

![day](4_small_radar_day.png)
![night](5_small_radar_night.png)

- It goes on from H and I: a circle of big dots on dark glass. Bright means a bigger dot.
- Top right, flush in the corner.
- 48 x 48 dots. I had 34 x 34. The dots are 6 px, the same as in both.
- Warm spots, machines, a sleeper he has found, himself, north. No fire icon.
- It reaches 60 m and turns with him: up is where he looks. The full map keeps north up.
- 0 pixels changed outside it, day and night.
- The open bench panel would touch it from 8 lines on. Then the small radar hides. Worked out, not drawn.

## 5. A better radar

![steps](7_three_steps.png)

It hears farther: 80, 120, 160 m. The dots, the slips and the noise stay at every level. Only the dead side goes away.

## 6. Checked

Contrast on the finished full map, day / night: he 14.8 / 11.9, his home 11.6 / 12.3, the sleeper 10.5 / 8.4, the weakest machine 6.6 / 6.2. Higher is easier to see. The small radar was judged by eye only.

Not checked: how it moves, a raid with many machines, a blizzard, and anything in Unity.

## 7. Real or mine

- Real: the two world stills under the small radar. The day still's test words are painted out.
- Art's: the ring, drawn larger than it was made for, and the metal in the dark.
- The heat follows the rule of the approved heat picture, but for his own fire's smallest size.
- The small radar is a mock-up in a stand-in frame. The font is not picked.

## Questions for the director

1. Which letter on the sheet do you mean, for the full map and for the small radar?
2. Heat: 1 only warm spots, or 2 the cold ground in blue too? My pick: 1.
3. The small radar: is this size right, or smaller?

Made by `tools/ui-mockups/ui_radar_4.py`.
