# ART-MM-1: Material Maker trial

**Verdict: yes for large flat shared surfaces (hull walls, floors, plates). No for props.** Keep our paint script for props.

Sheets: `ART-MM-1_CF_Locker_Standing.png` (hull plate), `ART-MM-1_CF_AmmoCase_Closed.png` (forged steel).

## Cons and gaps
- On both props the current look is better.
- The tile does not know the model. On the locker a seam and rivets cut across the door, the louvres are harder to read and the "07" is gone.
- The ammo case loses its label, pale rim and dark latches. At 15 m by fire it is a darker, plainer box.
- At 128 px very close, frost and wear turn into soft pale spots. That breaks the "no blurry pale patches" rule on small props.
- The forged steel is the weaker material. On a flat wall it looks closer to rock than to steel.
- The repeat shows: on the wall the same rust patch comes back every 1.6 m.
- The program crashes at random during export, with no message. Details below.
- There was no approved hull wall texture to put beside the wall picture, so that picture has no "now" side.
- Nothing was tested in Unity.

## Can sessions use it?
- Yes. Export works from the command line with no clicking. One graph at one size takes about 6 seconds.
- It does not work fully hidden. It needs the graphics card and opens a small window for a few seconds.
- A graph is a plain text file (JSON), so a session can write and change one without the window.
- I never used the program's own editing window, so I cannot say how pleasant it is by hand.

## The crash
- Version 1.8 crashed on most of my first exports, and 1.7 did the same. The program's own example graphs also crashed at times.
- It happens while the first shader is being built. Graphs that build slowly crash far less. That is my best reading from tests, not a proven cause.
- Workaround: the steel and edge graphs carry extra nodes that change nothing visible, and the export script tries again up to 8 times.
- Last count: steel 12 of 12 exports worked, hull plate 10 of 12. After that every export in the script worked first time.

## Does wear follow the model?
- Flat tile: no. Wear sits only where the tile puts it (hammer ridges, seams, rivets).
- The program can bake edges from a model, but only with the model loaded in its window, not from the command line.
- Way round it, tested: we bake a picture of the model's edges, and a small graph breaks it into chips. That works (last pair on each sheet), but it needs one extra picture per prop. The ammo case result is still heavier than I would ship.

## What it cannot do for us
- Labels, numbers, latches or snow placed on a certain part of a prop, unless we feed it pictures of where they go.
- A 128 px export takes one sample per pixel and does not average, so fine detail gets grainy. Shrinking the 512 px export should be smoother; I did not test that.

## Time
- About 30 minutes of session time in total, 13:17 to 13:47. Close to half went on the crash.
- Hardest: the crash, and making the steel read as hammered metal. It went through confetti, cracked mud and leather first.

## File sizes
| | 128 px, 4 pictures | 512 px, 4 pictures | graph |
|---|---|---|---|
| Forged steel | 117 KB | 1318 KB | 35 KB |
| Hull plate | 101 KB | 1206 KB | 30 KB |

- For comparison, our own ammo case set is 40 KB and the locker set is 136 KB, but each of those serves one prop. A tile serves every wall.
- One tile covers 1.6 m, so 128 px gives 80 px per metre, the same as the lockers.

## What I would do with it
- Use it for a small shared set: hull plate, floor plate, bare wall.
- Break the repeat with a second plate version or decals before it goes on a long wall.
- Leave props on the paint script.

## Files and source
- Material Maker 1.8, Windows build, from the project's GitHub releases (RodZill4/material-maker). Free, MIT. The checksum matched. It is in `C:/Users/User/Tools/MaterialMaker/` (201 MB). I also fetched 1.7 to test the crash and removed it again.
- `ArtSource/Materials/MaterialMakerTrial/`: graphs (`.ptex`), `128/`, `512/`, `edges/`, and the scripts `make_graphs.py`, `export_graphs.py`, `bake_edges.py`, `render_mm.py`, `sheet_mm.py`.
- `make_graphs.py` overwrites the graphs, so save hand edits under another name.
- Renders: Blender 5.1, Eevee with ray tracing, same camera and light as the stage 1 renders.
