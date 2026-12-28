# UI-RADAR-4: back to the round radar, full map only

25 Dec 2026, version 3, UI Designer. Pictures only. Nothing was tried in Unity.

**The small radar is parked.** The director: it starts to crowd the play screen. While he plays, no radar is on the screen. He sees one only when he opens the full map. The small pictures are kept in `_small_radar_parked/`.

> **The look has changed since, 25 Dec:** see [UI-MAP-HEAT-1](../ui-map-heat-1/UI-MAP-HEAT-1.md).
>
> **Locked by the director, 25 Dec: "Yes, build from this".** Circle G, heat 1, upgrades by range. To build it: [BUILD-RADAR-4](BUILD-RADAR-4.md).
>
> **Corrected after that:** his fire at night. The 2.7 m below came from an old fire rule. By the rule the crash world uses, it warms 8 to 9 m in good shelter, and nothing in the open wind. The build page draws it so. The pictures here are the ones he approved.

## Weak points first

- **While he walks, nothing on the screen shows where machines or home are.** He must stop and open the map, or listen.
- **The game has none of this yet.** No full map, no heat picture. All marks, places and metres are mine.
- **I had to guess which circle he means.** Pass 4 goes on from G on the sheet below. It could also be D: that is the last circle he said yes to. If he points at another one, this pass changes.
- **At night in wind his fire is drawn larger than the ground it warms.** It warms 2.7 m across. The map draws 5.8 m, and about 11.6 m on the 160 m radar. So there amber does not mean "this ground warms him", as it does in the approved heat picture. It only says where home is.
- **The burning wreck glows like his own fire,** and it is larger. Without the fire icon nothing tells the two apart.
- **The full map still hides the world.** A charger can hit him while he looks. That was shown in [UI-RADAR-3, part 3](../ui-radar-3/UI-RADAR-3.md), and it is the same here.
- He can still count machines that stand apart. No number of machines is written.

## 1. Which circle?

![which](1_which_circle.png)

Every round full map from before the fan, oldest first.

| | What it was | What he said then |
|---|---|---|
| A | The first tube, clean lines | He asked for an old, worn radar |
| B | Worn, coarse dots, one dead side. It had three better tubes too, not shown here | Approved |
| C | B with warm spots and machine dots | He liked the machine dots, and asked for warmth like a thermal camera |
| **D** | **B as a heat picture** | **Approved, after his answer to F and G. It is the last circle he said yes to** |
| E | The heat picture in fine lines | No answer of its own |
| F | Radar round 1, fine lines, good parts | "I like the glitch or the low resolution looks" |
| **G** | **Radar round 1, the same one, nearly broken** | **The same answer. The only glitchy one in that round** |

The first tube had a second way too, always on without the arm. It looks the same as A, so it is not on the sheet.

F and G were on one sheet. So his words may be about either of them. I read them as G, because G has the glitch and the low resolution.

**G or D?** They were made within minutes of each other, so "latest" does not settle it. He answered F and G first and approved D after that. I started from G because it has the least on it, and he asked for less information. Picture 2 in part 3 shows G with the colours of D.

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
- **His own fire is never smaller than 5 dots.** That is my rule, and it bends the truth, see the weak points. Without it his home would be two or three dots on a windy night.
- **Amber at the rim** is something warm, farther away than the map hears. It shows only the side. It is approved in UI-MAP-3.

## 3. How much heat?

![heat](4_how_much_heat.png)

- **1, only what warms him glows.** The glass stays dark, as in G.
- **2, the cold ground in blue too.** It is closer to the heat picture in D. It covers more of what he liked.

**My pick is 1.** I think the full colour picture is what took the old look away in pass 3. That is my guess. **But 1 replaces something he approved:** the heat picture over the whole ground.

## 4. A better radar

![steps](5_three_steps.png)

It hears farther: 80, 120, 160 m. The dots, the slips and the noise stay at every level. Only the dead side goes away.

**More data with each upgrade is left out.** He asked for that at round 1, and later for less information. I followed the later answer. So a better radar gives range only.

## 5. Checked

Contrast on the finished full map, day / night: he 14.8 / 11.9, his home 11.6 / 12.3, the sleeper 10.5 / 8.4, the weakest machine 6.6 / 6.2. Higher is easier to see.

Not checked: how it moves, a raid with many machines, a blizzard, and anything in Unity.

## 6. Real or mine

- No world is seen here: the map covers the whole screen.
- Art's: the ring, drawn larger than it was made for, and the metal in the dark.
- The heat follows the rule of the approved heat picture, but for his own fire's smallest size.
- The bars are cut from my approved screen look. The font is not picked.

## Questions for the director

1. Which letter on the sheet do you mean?
2. Heat: 1 only warm spots, or 2 the cold ground in blue too? My pick: 1. It replaces the heat picture you approved in D.

Made by `tools/ui-mockups/ui_radar_4.py`.
