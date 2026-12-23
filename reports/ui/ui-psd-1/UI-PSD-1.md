# UI-PSD-1: the screen as Photoshop files

## Cons and gaps first
- **There was a dialog in Photoshop that I could not read.** All three files opened in Photoshop 2026 on this PC, and it showed my group names. After the third file a dialog box was open. I could not see it, because nobody was there to allow me to look. It may be a warning about the file or an ordinary Photoshop message.
- **I have not saved a file from Photoshop.** The script that reads his changes is tested on a copy I edited in code, not on a file Photoshop saved.
- **The metal is still the drawn one he called cheap.** Art has since rendered the same parts in 3D (`reports/art/art-hud-1`). That metal is not in these files.
- **The item bar is at the UI-FRAME-1 place, 90 px above the bottom edge.** His later word is flush to the bottom. In the file, move the group `item bar` down 90 px.
- **The parts are lit for the white day.** On the other three backgrounds they look too bright, because the game dims them there.
- **Text is a picture.** He can move and scale it, but not type in it.
- **Making a part bigger makes it soft.** Every part is at true screen size. Large changes need a new drawing.
- **The blizzard is my drawing**, not a game picture. The other three are game stills. The climbing background is a composite.

## The files
| File | What is in it | Layers | Size |
|---|---|---|---|
| `1_screen.psd` | Playing screen. Climb line and pick-up prompt are there, hidden | 85 | 12.5 MB |
| `2_map_on_M.psd` | The map open. Four versions as four groups, the first one shown | 140 | 13.1 MB |
| `3_open_pack.psd` | Pack, made by hand, state list | 119 | 12.1 MB |

- All are 1920 x 1080, RGB, with real see-through layers cut to their content.
- Backgrounds are at the bottom: white day shown, the other three hidden. `1_screen.psd` has a fifth, for climbing.
- Things that change have a hidden second layer: rounds 9 and 32, injector waiting and ready, healing plus dark and lit.
- Every layer with its position and size: [LAYERS.md](LAYERS.md).

## What I checked
- I opened each saved file again in code and flattened it in ten states. Each was compared with the picture the sheet is made from.
- All ten match, except 8 pixels under the key number 1 on the axe slot. They are off by at most 13 of 255.
- My first version stored the see-through parts as masks. The first comparison did not catch it. It is fixed, and the check now refuses such a file.
- Checked against locks: layout, positions and no minimap are as approved on 12-23.

## What I need back
1. The saved `.psd`, with layers kept, not flattened.
2. Layer names left as they are. The script finds each part by its name.
3. New parts may have any name. They are listed as new.

Then I run `python tools/ui-mockups/ui_psd_read.py <his file>`. It prints every layer's position and size, and lists what moved, changed size, was hidden, added or deleted. In the test I moved the gun, enlarged the marker, hid the red and renamed the aim cross. It reported those changes and nothing else.

## Font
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

## Why it looks cheap, my honest read
1. **The steel is flat noise.** It has no dents, chips or wear where hands and bolts would make them.
2. **Every edge has the same thin bevel.** That reads as a button on a web page, not a part someone made.
3. **It is drawn, not lit.** No shadow falls into the slots, and nothing on the metal answers a light.
4. **The type sits on top.** Clean white letters with a soft shadow do not look printed, cut or glowing in the metal.
5. **The proper fix is to render the housings from real 3D models**, with our steel and frost, and to seat the numbers in them. Art's try does the housings. The numbers and the grey-box rifle picture are still the weak part.

## Kindling
- The picture is now a loose crumbled heap, no cord. The UI-FRAME-1 sheets are made again with it.
- It is my stand-in. Art's real heap is darker and has bark curls. The final picture should be made from that model.
