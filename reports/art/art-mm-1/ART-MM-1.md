# ART-MM-1: Material Maker trial, Frontier v01 look

**Verdict: use it for large shared surfaces (hull walls, floors, plates). Keep our paint script for props, but make its colours darker, towards these pictures.**

Look at these, in this order:
1. `ART-MM-1b_1_Wall.png`: the plate on a wall beside mood pictures 02 and 04. The strongest result.
2. `ART-MM-1b_2_Locker.png`: target, current look and new look.
3. `ART-MM-1b_3_Ammocase.png`: the same for the ammo case.

The first round (`ART-MM-1_CF_*.png`, forged steel and hull plate) is superseded. The olive military plate was cancelled before it was finished and is not in the repo.

## Cons and gaps
- The props lose what makes them props: the "07", the ammo label, the dark latches. A tile cannot place those.
- The dry ammo case is plain. At night by the fire the current one reads better.
- By day fog, the dry wall and dry props are flat and low in contrast. Our metal looks calmer than the pictures there.
- Very close at 128 px, frost and paint patches on props go soft. The pictures are sharper than our style allows.
- The repeat shows on the frosted wall: the same snowy bar comes back every 1.6 m.
- The thick frames, pipes and cables in the pictures are shapes, not texture. A material alone will not give that look.
- The mood pictures have lamps, smoke and snowfall in them. My renders have only one light and distance fog, so part of the difference is the scene.
- There is no current wall texture to compare with.
- Nothing was tested in Unity.

## What I read in the pictures (measured)
- The metal is dark and nearly grey: the cabinet in picture 03 averages 43, 44, 47 out of 255.
- Plates are big, seams are thin and dark, bolts are small and few.
- Dirt and rust run straight down from bars and bolts.
- Snow lies on ledges and tops. It does not outline things.
- By fire the metal shines broad and dull.

## One graph with sliders: yes
- Sliders: Paint, Rust, Grime, Frost, Snow, Frame. All four looks are the same graph with other slider values.
- Dry and Frosted are the pair you asked for.
- I added Frame: 1 gives plates, post, bars and bolts for walls; 0 gives plain sheet for props. On the locker, the snowy bar looked like a painted white stripe.
- The plate layout is a small piece of our own code inside the graph. The rest is standard nodes.

## Command line: yes
- `python export_frontier.py` exports everything with no clicking, about 13 seconds per graph and size.
- It needs the graphics card and opens a small window for a few seconds.
- I never used the program's own editing window. The sliders are set in the file by script, and I have not tried them by hand.

## The crash
- In the first round the program crashed at random during export, in 1.8 and in 1.7. The workaround is extra nodes that change nothing visible, plus up to 8 tries.
- This round, all 24 exports of this plate worked on the first try. The cause is still not proven.

## Does wear follow the model?
- Flat tile: no.
- With one baked edge picture per prop: yes. I kept it faint this time, and it is hard to see in fog (last pair on the prop sheets).
- Snow on top faces needs a small rule in the game's shader: faces that look up turn white. The graph exports a `_snowtop` picture that makes the snow edge ragged. In these renders Blender does that rule.

## File sizes (4 pictures: colour, metal, roughness, normal)
| | 128 px | 512 px |
|---|---|---|
| Plate, dry | 100 KB | 938 KB |
| Plate, frosted | 109 KB | 1010 KB |
| Sheet, dry | 93 KB | 868 KB |
| Sheet, frosted | 110 KB | 1015 KB |

- Each graph file is 73 KB. The `_snowtop` picture is extra.
- One tile covers 1.6 m, so 128 px gives 80 px per metre, the same as the lockers.

## Time
- About 45 minutes of session time in all, 13:17 to 14:00, both rounds and the cancelled one together.
- Hardest: the crash in round one. In this round, frost and snow: they went through white outlines and camouflage patches first.

## What I would do next
- Make a second plate layout, or decals, to break the repeat on long walls.
- Try the plate on one real wall in Unity before making more.

## Files
- `ArtSource/Materials/MaterialMakerTrial/v2_frontier/`: 4 graphs (`.ptex`), `128/`, `512/`, and the scripts `make_frontier.py`, `export_frontier.py`, `render_frontier.py`, `sheet_frontier.py`.
- `make_frontier.py` overwrites the graphs, so save hand edits under another name.
- Program: Material Maker 1.8, free, MIT, from the project's GitHub releases, in `C:/Users/User/Tools/MaterialMaker/`, outside the repo.
- Renders: Blender 5.1, Eevee with ray tracing.
