# UI-PSD-1: the screen as Photoshop files

**Use the v5 files.** v5 is v4 with 30 places in the pack, stamina in glass by his hands, and every slot as its own layer.

## Cons and gaps in v5
- **Opened in Photopea, not in Photoshop.** Photopea is another program that reads .psd files. Photoshop itself is still not tried.
- **The metal of the open pack is a stand-in.** I cut it together from Art's 6-row panel. Art's real one is on the way and goes into the next files.
- **The items are dirtier than in the v4 picture he approved.** Art added soot and rust to them after that, from the Checker's note. He has not seen that change.
- **A moved slot leaves a hole.** There is no metal behind it.
- **The liquid and frost are still cut to their level.** Another level needs a new picture from me. A low one is there, hidden.
- **The weight, 196 / 500, is my proposal.** Its place on the screen is not decided.
- **"+4 degrees" in the state list is a proposal**, not a decision.
- **The scene behind is an old still**, with the old body and grey boxes. The blizzard is drawn by me.

## Decided on 24 December
- **Cold is the amber warmth bar.** It replaces the ice over the red life bar (rule of 14 December). My pages should have named that change.
- **The gun block stays as it is in these files,** with the injector on its own above it.

## The Checker's seven notes
| Note | Now |
|---|---|
| Pack has 20 places | 30, in 3 rows of 10 |
| Not opened in a reader | All four v5 files opened in Photopea without a fault. Not tried in Photoshop |
| He cannot move a single slot | Every slot, row and title is its own group with its own metal |
| The level of a bar cannot be edited | Still so. A low level is there, hidden |
| The amber bar was not named as a change | Named, and he approved it |
| Two kinds of pictures in one frame | **The scene behind is an old still:** old body, grey boxes. Only the interface on top is new. The blizzard is drawn by me |
| "+4 degrees" was not marked | A proposal. **"You heal faster" at a fire** is his rule, but its number is not set |

## The v5 files
| File | What is in it |
|---|---|
| `1_screen_v5.psd` | Playing screen. Hidden: the pick-up prompt, and the stamina glass with the climbing picture |
| `2_map_on_M_v5.psd` | The worn radar. Near is shown, wheeled out is hidden |
| `3_open_pack_v5.psd` | Pack with 30 places, by hand, state list. Hidden: the "too heavy" weight |
| `4_climbing_v5.psd` | He climbs, and the stamina glass by his hands is showing. Hidden: a low level |

- Every slot, pack place, by-hand row and state row has its own metal now, in its own group. Move the group and everything in it moves.
- Stamina A and C are out. He chose B.
- Every layer: [LAYERS_v5.md](LAYERS_v5.md).

## What I checked in v5
- **Photopea opened all four.** It found all 90, 94, 162 and 80 layers with the right name, place and size. Its picture and mine differ by 2 of 255 at most.
- I also compared nine views with the same screens put together by Art's code. The biggest difference is 3 of 255.
- The script that reads his changes knows the v5 files.

Made by `tools/ui-mockups/ui_psd_2.py`.

---

# v4 (20 places)

v4 stands on the new grid (UI-GRID-1), in Art's new metal and glass (ART-HUD-2).

## Cons and gaps in v4
- **v4 has not been opened in Photoshop.** It was opened in Photopea on 24 December: all 87, 84 and 105 layers had the right name, place and size, and the pictures matched mine within 2 of 255.
- **The liquid is cut to its level.** He can move it, but to show another level he needs a new picture from me. A low one is there, hidden.
- **The frost is cut to the level too.** If he moves the liquid, the frost does not follow.
- **The drawn metal is gone.** v3 had it hidden. Now there is only Art's metal.
- **The item bar, the open pack and the state list are one picture each.** A single slot cannot move.
- **The red rounds number is the weakest text**, contrast 3.1. My floor is 3.
- **A bit of cable still sticks out at the lower left of the map ring.** It is in Art's picture.
- The words and pictures cannot be edited as text, as before.

## The v4 files
| File | What is in it | Layers | Size |
|---|---|---|---|
| `1_screen_v4.psd` | Playing screen. Hidden: the pick-up prompt, and Art's three stamina choices A, B and C | 87 | 12.8 MB |
| `2_map_on_M_v4.psd` | The worn radar. Near is shown, wheeled out is hidden | 84 | 14.7 MB |
| `3_open_pack_v4.psd` | Pack, by hand, state list | 105 | 12.6 MB |

- A tube is a group: liquid, low liquid (hidden), glass, frost, low frost (hidden).
- The injector's feet are in the group `gun`, so they hide with the gun.
- Every layer: [LAYERS_v4.md](LAYERS_v4.md). The places in the grid: `reports/ui/ui-grid-1/positions.json`.

## What I checked in v4
- I opened each saved file again and compared nine views with the same screens put together by Art's code. The biggest difference is 3 of 255.
- The first check found a real fault: the item bar had slid off the screen. It is fixed.
- The script that reads his changes knows all three files and reports no change on an untouched one.
- My contrast and layout check passes on Art's metal in four lights: small text 6.1 or more, white rounds 6.0, red rounds 3.1.

Made by `tools/ui-mockups/ui_psd_2.py`.

---

# v3 (old places, worn radar)

v3 is v2 with wear on everything I draw myself, and with the worn radar as the map.

## Cons and gaps in v3
- **v3 has not been opened in Photoshop.** It is written by the same code as the first files, which did open there.
- **The wear on words, numbers and item pictures is part of the picture.** He cannot take it off. The dirt on the glass is separate and can be hidden.
- **The rounds number is the weakest number now.** Red 9 has contrast 3.4. It was 3.9.
- **The rifle, the stone and the plate are still plain shapes with dirt on them.** Wear does not make them good pictures. They need real renders.
- **The waiting injector is still hard to make out.**
- **The arm of the radar is part of the map picture.** He cannot turn it.
- The other v2 cons below still hold.

## What is worn, and why
| Part | Wear | Cause |
|---|---|---|
| Words, item counts, signs | Chipped and greyed paint | Years of hands |
| Key numbers on the item bar | Dirt only, no chips | They are 16 px. A chip would eat them |
| Rounds, clocks, injector count | Uneven light, a few dead specks | Old phosphor |
| Glass over the rounds, clocks, injector count and life bar | Scratches, dirt at the rim, frost on the rounds only | Grit, his glove, the cold |
| Item pictures, rifle, injector | Soot low down, scuffs | Use |
| Map | See `reports/ui/ui-map-2` | |

Contrast of the numbers, before and after wear, lowest of four lights:

| | Before | After |
|---|---|---|
| Rounds, red | 3.9 | 3.4 |
| Item count | 4.9 | 4.4 |
| Key number | 4.3 | 5.2 |
| Injector countdown | 6.0 | 5.4 |
| Spare magazines | 7.8 | 5.7 |
| Fed clock | 6.9 | 6.4 |
| Injector count | 9.0 | 8.3 |

My floor is 3. The key number probably rose because the dirt darkened the picture behind it.

## The v3 files
| File | What is in it | Layers | Size |
|---|---|---|---|
| `1_screen_v3.psd` | Playing screen. Climb line and pick-up prompt are there, hidden | 108 | 13.1 MB |
| `2_map_on_M_v3.psd` | The worn radar, first tube. Near is shown, wheeled out is hidden | 111 | 15.5 MB |
| `3_open_pack_v3.psd` | Pack, made by hand, state list | 141 | 13.9 MB |

- Every layer: [LAYERS_v3.md](LAYERS_v3.md). The dirt layers end in `glass wear`.
- In the map, he can move or hide him, his home, the machine, north, the dirt and the crack one by one.
- The Steady map is gone, because the director chose Sweep.
- The places are the same as in v2.

## What I checked in v3
- A test build with my wear switched off matches the same screens put together by Art's own code. The final files differ from it only by the wear and the moves. The one mismatch is the key numbers, up to 1 px, as in v2.
- The radar in pieces matches the radar drawn in one go. The biggest difference is 3 of 255.
- The script reads all three v3 files and reports no change on an untouched one.

---

# v2 (rendered metal, no wear on my layers)

They have Art's rendered 3D metal, and every edge part touches its screen edge.

## Cons and gaps first
- **v2 has not been opened in Photoshop.** The first files opened there. v2 is written by the same code and checked only in code.
- **There was a dialog in Photoshop that I could not read.** It was open after the first three files. It may be a warning about the file or an ordinary Photoshop message.
- **I have not read back a file that Photoshop saved.** The script is tested only on a copy I edited in code.
- **The rendered item bar is one strip.** He can move the whole bar and each picture, but not one slot. Moved slots need a new render from Art.
- **Item pictures and the rifle now look plainer than the metal.** The waiting injector is hard to make out.
- **The parts are lit for the white day.** On the other backgrounds they look too bright.
- **Text is a picture.** He can move and scale it, but not type in it. Any part made bigger goes soft.
- **The blizzard is my drawing.** The climbing background is a composite.

## The v2 files
| File | What is in it | Layers | Size |
|---|---|---|---|
| `1_screen_v2.psd` | Playing screen. Climb line and pick-up prompt are there, hidden | 103 | 13.0 MB |
| `2_map_on_M_v2.psd` | The map open, four versions as four groups, the first one shown | 156 | 14.0 MB |
| `3_open_pack_v2.psd` | Pack, made by hand, state list | 136 | 13.8 MB |

- Every part has two metal groups: `metal, rendered` is shown, `metal, drawn` is hidden.
- Pictures, numbers, the red, the map and the text are my own layers on top.
- Every layer with its position and size: [LAYERS_v2.md](LAYERS_v2.md).

## Pixels moved, so nothing floats off the edge
From the UI-FRAME-1 places, at 1920 x 1080:

| Part | Sideways | Down | Now |
|---|---|---|---|
| Item bar | 0 | 83 | Metal on the bottom edge |
| Gun block | 33 right | 33 | Metal on the right and bottom edges |
| Injector | 35 right | 33 | Metal on the right edge, on top of the gun block |
| Injector countdown | 36 right | 33 | Metal on the right edge |
| Life bar and healing plus | 40 left | 33 | Metal on the left edge. Its lower ice touches the bottom edge |
| State row | 37 left | 33 | Metal on the left edge |
| Fed clock | 31 left | 33 | Metal on the left edge, so it sits 6 px off the middle of its tile |
| State list, pack open | 31 left | 0 | Metal on the left edge |

- **One exception:** the life bar's metal is 7 px above the bottom edge. Lower, the screen would cut off the ice that shows the cold.
- No safe-area reason stops this on a PC monitor. A TV can crop the picture edge, so a TV version would need a margin setting.
- The pack and the made-by-hand panel have not moved. The space between them and the item bar is now 83 px bigger.
- The drawn metal is a few pixels smaller, so it shows a small gap at the edge if he turns it on.

## What I need from Art
Everything already works with today's sprites. To let a new set drop in by itself:
1. **Names:** keep the 16 file names as they are. A second look gets an ending, as `_light` has now.
2. **Table:** keep `positions.csv` with `png_width`, `png_height` and `margin`. The writer stops if a picture does not fit the table.
3. **Boxes:** keep each piece's box size. My numbers and pictures sit at fixed places inside it.
4. **Padding:** a clear margin of at least 10 px on all sides, with the soft shadow inside it.
5. **Overhang:** tell us if the metal grows past its box by more or less than today. The moves above depend on it: 7 px for the item bar and gun, 3 for the tile, 4 for the clock, 5 for the injector, 9 for the panels.
6. **Edge sides:** the item bar and gun block now sit on the screen edge, so their bottom corners should be square. Rounded ones leave small notches.
7. **Not in the sprites:** text, item pictures, the red, the map glass. This is right today.

A new set then takes one command: `python tools/ui-mockups/ui_psd_1.py`, or with `_light` after it for the light set.

## What I checked in v2
- I opened each saved file again and compared ten flattened views with the same screens put together by Art's own code.
- All ten match, except the row of key numbers on the item bar. It sits up to 1 px apart, because the two programs round differently. You cannot see it.
- The check found one real fault: the drawn map feet lay on top of the map glass. I fixed it and ran the check again.
- Each layer in the final files has the same pixels as in the compared ones. Only the moves in the table differ.
- The script tells all six files apart and reports no change on an untouched one.
- Checked against locks: same layout and no minimap. The edge places follow the director's newest word.

## What I need back
1. The saved v3 `.psd`, with layers kept, not flattened.
2. Layer names left as they are. The script finds each part by its name.

---

# The first files (drawn metal, old places)

Kept because he may already have opened them. The read-back script knows both sets.

### Cons and gaps first
- **There was a dialog in Photoshop that I could not read.** All three files opened in Photoshop 2026 on this PC, and it showed my group names. After the third file a dialog box was open. I could not see it, because nobody was there to allow me to look. It may be a warning about the file or an ordinary Photoshop message.
- **I have not saved a file from Photoshop.** The script that reads his changes is tested on a copy I edited in code, not on a file Photoshop saved.
- **The metal is still the drawn one he called cheap.** Art has since rendered the same parts in 3D (`reports/art/art-hud-1`). That metal is not in these files.
- **The item bar is at the UI-FRAME-1 place, 90 px above the bottom edge.** His later word is flush to the bottom. In the file, move the group `item bar` down 90 px.
- **The parts are lit for the white day.** On the other three backgrounds they look too bright, because the game dims them there.
- **Text is a picture.** He can move and scale it, but not type in it.
- **Making a part bigger makes it soft.** Every part is at true screen size. Large changes need a new drawing.
- **The blizzard is my drawing**, not a game picture. The other three are game stills. The climbing background is a composite.

### The files
| File | What is in it | Layers | Size |
|---|---|---|---|
| `1_screen.psd` | Playing screen. Climb line and pick-up prompt are there, hidden | 85 | 12.5 MB |
| `2_map_on_M.psd` | The map open. Four versions as four groups, the first one shown | 140 | 13.1 MB |
| `3_open_pack.psd` | Pack, made by hand, state list | 119 | 12.1 MB |

- All are 1920 x 1080, RGB, with real see-through layers cut to their content.
- Backgrounds are at the bottom: white day shown, the other three hidden. `1_screen.psd` has a fifth, for climbing.
- Things that change have a hidden second layer: rounds 9 and 32, injector waiting and ready, healing plus dark and lit.
- Every layer with its position and size: [LAYERS.md](LAYERS.md).

### What I checked
- I opened each saved file again in code and flattened it in ten states. Each was compared with the picture the sheet is made from.
- All ten match, except 8 pixels under the key number 1 on the axe slot. They are off by at most 13 of 255.
- My first version stored the see-through parts as masks. The first comparison did not catch it. It is fixed, and the check now refuses such a file.
- Checked against locks: layout, positions and no minimap are as approved on 12-23.

### What I need back
1. The saved `.psd`, with layers kept, not flattened.
2. Layer names left as they are. The script finds each part by its name.
3. New parts may have any name. They are listed as new.

Then I run `python tools/ui-mockups/ui_psd_read.py <his file>`. It prints every layer's position and size, and lists what moved, changed size, was hidden, added or deleted. In the test I moved the gun, enlarged the marker, hid the red and renamed the aim cross. It reported those changes and nothing else.

### Font
B612 Bold, free to use, in `fonts/` with its licence. Sizes in px at 1920 x 1080:

| Text | Size |
|---|---|
| Rounds | 64 |
| Spare magazines | 28 |
| Prompt word | 26 |
| State name and its clock, in the list | 24 |
| Injector count; axe and bench in the list; N on the far map | 22 |
| Item count, panel titles, state line, prompt key, 100 m | 20 |
| Clocks on the playing screen | 19 |
| Key number | 16 |
| N on the near map | 32 |

### Why it looks cheap, my honest read
1. **The steel is flat noise.** It has no dents, chips or wear where hands and bolts would make them.
2. **Every edge has the same thin bevel.** That reads as a button on a web page, not a part someone made.
3. **It is drawn, not lit.** No shadow falls into the slots, and nothing on the metal answers a light.
4. **The type sits on top.** Clean white letters with a soft shadow do not look printed, cut or glowing in the metal.
5. **The proper fix is to render the housings from real 3D models**, with our steel and frost, and to seat the numbers in them. Art's try does the housings. The numbers and the grey-box rifle picture are still the weak part.

### Kindling
- The picture is now a loose crumbled heap, no cord. The UI-FRAME-1 sheets are made again with it.
- It is my stand-in. Art's real heap is darker and has bark curls. The final picture should be made from that model.
