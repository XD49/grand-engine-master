# UI-TUBE-1: the cold tube on every part, and the map on M

These are pictures only. Nothing is built, and nothing was seen in motion.

**The job asked for a corner radar. I left it out.** After the job was sent, the director decided: "we can remove the minimap... only open full map when press m" (12-23). So both radar options are the full map on M.

**My pick for the map: 1, the sweep.**

| Page | What it shows |
|---|---|
| `1_every_part.png` | Every part of the screen in the tube look, with the contrast table |
| `2_the_map.png` | Open and close, what he risks, two ways for the map, the map and the pack, what the marks mean, how far it hears |
| `3_four_lights.png` | The whole screen in four lights, and again with the map open |

## Cons first

**The tube look**
- It is made of light, so at night it is one more bright thing.
- The open pack is a lot of black glass on white snow.
- Key numbers and item names are still small: 16 px. The approved item places have no room for more.
- The red rounds number is a little weaker than in the look he picked: 3.8 against 4.2.
- The lines on big marks can flicker when the screen is not 1080 high. Not tested.

**Any map**
- It takes some of the fog away. Walked ground stays on it, so he gets lost less in both ways.
- It covers him and what is in front of him.
- In the dark it is the brightest thing he has.

## 1. The tube look on every part

Nothing in the approved layout has moved. New in this look: the climb line, the pick-up prompt, the open pack and the state list.

**The fix for soft small numbers**
- Text of 34 px and under is drawn whole: no lines through it, no second picture, a dark edge round it.
- Nothing is smaller than 16 px. Countdowns are 22 px. Counts are 20 px or more.
- The font is always the bold one.
- In the dark, small text keeps 95% of its light. Pictures and the big number keep 80%.
- Lines and glow stay on the pictures, the big number and the glass.

**Contrast, before and now.** Before is the look he picked, measured the same way.

| | White day | Blizzard | Fire | Dark night |
|---|---|---|---|---|
| Red rounds | 4.2 → 3.8 | 4.2 → 3.8 | 4.4 → 3.9 | 4.4 → 3.9 |
| Countdown | 4.7 → 5.4 | 4.7 → 5.4 | 8.6 → 11.5 | 6.5 → 10.3 |
| Spare magazines | 10.9 → 13.5 | 10.9 → 13.4 | 10.5 → 13.9 | 8.2 → 12.8 |
| Injectors | 11.6 → 14.0 | 11.6 → 14.0 | 11.3 → 14.6 | 8.5 → 13.0 |
| Item name | 9.5 → 10.8 | 9.5 → 10.8 | 9.4 → 11.9 | 7.1 → 10.5 |
| Item count | 4.7 → 5.7 | 4.7 → 5.7 | 4.7 → 5.9 | 4.2 → 5.6 |
| Key number | 10.5 → 10.3 | 10.5 → 10.3 | 10.4 → 10.8 | 7.8 → 9.6 |

- Method: the average of the whole stroke, lines and all, against what is 2 to 4 px round it. The worst case of each kind is shown.
- This is not the method of UI-LOOK-1, so do not compare with that table.
- My limits are the usual ones: 4.5 for small text, 3 for big. Every number passes.
- The countdown is lowest on snow because its plate is only 24 px high, so its bright rim is close.
- Not measured: the state list, the prompt and the marks on the map.

## 2. What in the world explains it

- **His helmet:** he came down in a plane, so a crew helmet with a small tube by the eye fits from the first minute.
- **The heater pack's own screen:** it has power, but it is on his back and he does not own it at the start.
- **The gun's sight:** he only looks through it when he aims, and the pack and the map are not about the gun.

**My pick: the helmet.** The con: his look is not decided, so Art must keep a helmet or a mask in it. The director said on 12-23 that the player's things need not be realistic, so this is a help and not a must.

## 3. The map on M

Both ways are one round tube in the middle. The item bar and both corners stay free. M opens it near, 80 m round him. The mouse wheel goes out to all the ground he has walked. North is always up.

| | 1, the sweep (my pick) | 2, steady |
|---|---|---|
| How | An arm goes round every 4 s. Marks and ground light up, then fade. | Everything is always lit and always right. |
| He loses | Marks can be 4 s old. He must wait a turn with the map over his eyes. | The fright: he sees every machine at once. Getting lost. |
| He keeps | The fog, and being afraid to look for too long. | One short look is enough. |

**Why 1:** it is what he described on 12-07: it scans, the picture fades, he waits for the next scan. It also makes looking cost something.

**Open and close**
- M opens it. One bright line opens into the picture in 0.2 s.
- M again closes it, the same way back, in 0.1 s.
- Aiming, shooting, running, jumping or a hit closes it at once.

**The game goes on while it is open.** What he risks:
- He can only walk, at half speed.
- He cannot see what comes at him. He only hears it, so the machines must be heard coming.
- The cold goes on, his fire burns down, and his countdowns run.
- In 1 he needs up to 4 s of this for a full turn. In 2 he needs one short look. That is the biggest difference between the two.

**With the pack (Tab)**
- Only one is open at a time, because they need the same place on the screen.
- Tab on the map closes the map and opens the pack. M on the pack does the opposite.
- The con: he cannot look at both at once.
- The other way was a small map beside the pack. I left it out: the free space there is 723 x 354, about half the height of the tube.

**It shows**
- Ground he has walked. In 1, old ground is dim.
- His fire, his sled, his masts, and wrecks he has stood at.
- Metal and warm things in reach, as a plain square or dot until he has stood there.
- Machines, only when a listening part, a turret or a mast hears them.

**It never shows**
- Ground he has not walked. It is black.
- The Watcher, its beam or its peak.
- Names, or what is inside a wreck or a frozen machine.
- How many machines there are, or what kind.
- A line or an arrow to the way home.

**How far it hears** (not tested; 160 m and the blizzard half are my numbers)

| | Reach |
|---|---|
| His eyes in fog | about 45 m |
| The first radar | 80 m |
| A better tube | 160 m |
| Round each mast he built | 300 m |
| In a blizzard | half, with snow on the glass |

80 m, 300 m, the 4 s turn and half speed come from the old EXP-1 brief.

**For Systems, not decided here:** when he gets the radar, what it costs, and if a sweep draws machines. EXP-1 had raiders walk to a sweep within 60 m.

## 4. The rule for the locks

**New, for the screen and the map (director's pick, 12-23)**
- Three glow colours: bluish white for most things, orange for heat, red for danger. Life stays red too.
- Typed numbers and short names are allowed.
- Text of 34 px and under is drawn whole, and never under 16 px.

**Stays from 12-06**
- Black glass in a thin worn iron rim. Rivets on the round one.
- No pixel font.
- No computer look: no windows, no cursor, no start-up text.
- A needle stays a needle.

**Gives way:** "one glow colour" and "no typed text", for the screen and the map only.

## What is real and what is drawn

- The day, fire and dark scenes are game stills. He, his heater and his gun are pasted in.
- The climb picture is him on a plain wall.
- **The blizzard is drawn by me.** There is no game still of one.
- The ground on the map is the real height picture of seed 1 from the crash world, 16 m a step, smoothed. The walked path and every mark are placed by me.
- The font, B612 Bold, is a stand-in. The director has not picked one.

## Locks

Checked against `reports/Studio - Locked.md`. One clash: the scope rule of 12-06, answered in part 4. The corner radar is out by the director's word of 12-23, which is in shared memory and not yet in the locks file.

Made by `tools/ui-mockups/ui_tube_1.py`.
