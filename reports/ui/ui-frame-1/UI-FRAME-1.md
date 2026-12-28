# UI-FRAME-1: metal brackets, glass for the numbers

**A try, not decided.** These are pictures only. Nothing is built, and nothing was seen in motion.

**Fixed after the check (`reports/qa/ui-frame-1/CHECK.md`):**
- The log is out of the item bar. A log is hauled, never carried in the pack. Slot 5 is now a cobble.
- Matches, stick and kindling now have three different shapes: a box, one stick, a loose crumbled heap. Sheet 2 shows them side by side at true size.
- Every stand-in picture has an orange corner on every sheet. The corner is a note, not part of the screen.

| Page | What it shows |
|---|---|
| `1_every_part.png` | The approved bar it copies, then every part in metal, with the contrast table |
| `2_item_pictures.png` | Every item picture, big and true size, and what is missing a model |
| `3_the_map.png` | The map on M in a metal frame, both ways |
| `4_four_lights.png` | The whole screen in four lights, with the contrast table |

## Cons first

- It is heavier. The item bar is now one strip of steel, 762 px wide.
- Grey steel on a grey world can look dull.
- The names are gone from the slots. The picture must do the job alone.
- Stick, axe and rifle are long and thin, so they are small in a square.
- Matches show as a box, so one match and a full box look the same. Only the number tells.
- White numbers on metal are weaker than on black glass. They pass, but the key number fell from 10.3 to 5.3 on snow. The limit is 4.5.
- At night the metal is a quarter darker, the life bar too. The approved bar was never dimmed.
- The injector is hard to read while it waits: it is dim, and its count covers part of it.
- Each new item needs a model before it can have a picture.

## 1. The bar it copies

**File: `ArtSource/Board/Cold/life_bar_v05/life_bar_v05.png`.** He approved it on 14 December: "I like this life bar version already".

- The life bar here is built from that version's own picture files, in its `textures/` folder. It is not my UI-TUBE-1 redraw.
- It is shown at the size the game uses now, which is smaller than on the approved sheet.
- The other parts are new drawings with its steel colour, light edge, dark edge and rivets.
- Ice is only on the life bar. There it means cold. On other parts it would mean nothing.

The approved layout has not moved. The brackets are drawn round the same places.

## 2. What gets glass

My rule: glass only for a number that changes while he fights or waits.

| Glass | Metal |
|---|---|
| Rounds | Climb stamina line |
| Injectors left | Spare magazines |
| Injector countdown | Item counts and key numbers |
| Fed countdown | State pictures |
| The map on M | The pack, the state list, the pick-up prompt |

- The climb line stays metal because it is a bar, like his life.
- If he wants even less glass, the fed countdown is the first I would turn to metal.

## 3. Item pictures

| Item | Where the picture comes from |
|---|---|
| Axe, stick, food tin, bench | Our real models |
| Rifle | The grey boxes the game shows now |
| Kindling | My stand-in, a loose heap. Art's model is in ArtSource/Props/Kindling |
| Coat | Cut off one of our body models. There is no coat model of its own |
| Injector, flare, matches, flake, cobble | **No model. My stand-ins** |

**How they would be made**
- One small scene with a fixed camera, a fixed light and a clear back.
- Each model goes in, and a 276 px picture comes out. That is 4 times the slot, for big screens.
- One long thing lies from bottom left to top right. Heaps and boxes lie flat.
- Then 40% of the colour is taken out, dark things are made brighter, and very pale things a little darker.
- When a model changes, the same script makes the new picture: `tools/ui-mockups/ui_frame_1_items.py`.

**What I changed on the real models, for the picture only**
- The axe handle is 1.6 times thicker and its head 1.5 times bigger.
- The stick is 2.6 times thicker.
- Without this they nearly vanish at true size.

**The slot**
- Empty: darker, with only its key number.
- A stack: the count at the bottom right. One thing shows no count.
- In his hand: a bright frame.
- Wears out: a white line at the bottom.
- My call, not drawn: the name shows over the bar for 2 s when he picks a thing.

## 4. The map on M

It is still a tube. Only the frame is new: a steel ring on four riveted feet.

1. **The sweep, my pick.** An arm turns, and marks fade behind it. He keeps the fright.
2. **Steady.** Everything is lit at once. One short look is enough.

He has not picked, so both are drawn.

## 5. Contrast

Before is the full glass look of UI-TUBE-1. Both are measured the same way.

| | White day | Blizzard | Fire | Dark night | Needs |
|---|---|---|---|---|---|
| Red rounds | 3.8 → 4.1 | 3.8 → 4.1 | 3.9 → 4.1 | 3.9 → 4.1 | 3 |
| Countdown | 5.4 → 10.2 | 5.4 → 10.2 | 11.5 → 11.4 | 10.3 → 10.7 | 4.5 |
| Injectors | 14.0 → 14.8 | 14.0 → 14.8 | 14.6 → 14.8 | 13.0 → 13.3 | 4.5 |
| Spare magazines | 13.5 → 8.9 | 13.4 → 8.9 | 13.9 → 10.1 | 12.8 → 9.8 | 4.5 |
| Item count | 5.7 → 5.3 | 5.7 → 5.3 | 5.9 → 6.6 | 5.6 → 6.8 | 4.5 |
| Key number | 10.3 → 5.3 | 10.3 → 5.3 | 10.8 → 6.5 | 9.6 → 6.7 | 4.5 |
| Weakest picture | 4.7 | 4.7 | 4.0 | 3.4 | 3 |

- Everything measured passes. The orange corners were off while I measured.
- My first try failed on item count, key number and pictures. I darkened the slots, put a wider dark edge round the numbers and brightened the pictures.
- The picture row is kind to itself: it measures the brightest third of the picture, not all of it. So it does not prove that a picture is recognised.
- Not measured: the injector picture while it waits, which is dim on purpose, the state list, the prompt and the marks on the map.

## What is real and what is drawn

- White day, fire and dark night are game pictures with my HUD laid on top.
- The blizzard is drawn by me.
- Not tested: motion, other screen sizes, and whether a new player knows each item without its name.

Checked against `reports/Studio - Locked.md`. Its HUD lines are from the older Engine game, up to 6 December. The later HUD decisions, of 23 December, are not in it yet. This try follows those.
