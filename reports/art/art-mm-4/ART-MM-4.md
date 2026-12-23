# ART-MM-4: pixel density and wall edges

**DECIDED by the director, 12-23: "I choose 64 pixel/m."** Wall textures are 64 px per metre in wood, stone and steel, with sticks, blocks and plates fitted to the 1 m grid (the `Grid` textures).

**Open question for the director, NOT decided:** should 64 also be the rule for other buildings and props, or stay a wall rule? The 12-01 lock says 64 at stage 1 and 128 at stage 2 for everything, so his answer also settles whether that 128 still stands.

**The trim pieces are neither approved nor rejected.** A coder trial on a real wall in Unity comes next.

All pictures are Blender, not Unity. Day light is matched by eye and number to the coder's stills (steel wall 79 of 255, snow 176).

## Cons and gaps first

1. Nothing here has run in the game yet.
2. At 3 m, 64 is slightly softer than 80. Thin scratches, small chips and wood grain lose a little. Sheets 7 to 9 show it.
3. Sheet 4 changes two things at once: today's wall is 80 px per metre, the new one is 64. Sheets 7 to 9 separate the two.
4. The new texture alone helps the edges little. Most of the gain comes from the trim models.
5. Trim makes the walls busier. A long base wall will show its grid more than today.
6. The stone seam piece is too busy at every 1 m joint. At 4 m it is quiet. A long wall with none also looks fine, so it is optional (sheet 10).
7. I rendered the rope only up to about 3 m. Farther out I expect its twist to fade into a paler band; that is not checked.
8. Trim for broken and leaning walls is not made. For now, hide the trim on those stages.
9. T and cross joints use the same post pieces, but I rendered only straight walls, ends and L corners.
10. The character is about 605 px per metre. Any of these walls is far coarser than the character. This is an existing gap, not solved here.

## Changed in the second round

- **64 beside 80:** three new sheets, `ART-MM-4_7_Pick_64_Steel.png`, `_8_Pick_64_Wood.png`, `_9_Pick_64_Stone.png`. The pick is named on each.
- **Rope:** now two fat turns with a slanted twist, paler than the bark, and modelled as two rolls. It reads as rope by day at 3 m.
- **Rail:** the small lashings along the wood rail are gone. They looked like square blocks, and the post rope already holds the rail.
- **Cap stones:** they now touch, so no slit of sky shows between them.
- **Long stone wall:** `ART-MM-4_10_Rope_And_Long_Stone_Wall.png`, 12 m, with the seam piece every 4 m, with none, and at every joint.

## Part A: pixel density

Sheets: `ART-MM-4_1_Density_Steel.png`, `_2_Density_Wood.png`, `_3_Density_Stone.png`. The detail was authored again for each size: fewer and fatter bolts at 40, small rivets and fine grain at 160.

How many screen pixels one metre of wall gets (1080p, the game's 70 degree view):

| Distance | Screen px per metre | 40 | 64 (pick) | 80 (today) | 160 |
|---|---|---|---|---|---|
| 3 m | 257 | blurred 6x | 4x | 3x | 1.6x |
| 10 m | 77 | 2x | 1.2x | one to one | wasted |
| 25 m | 31 | about one to one | wasted | wasted | wasted |

- **40:** too low near the camera. Bolts become blobs and stone joints smear at 3 m. It holds up well at 10 m.
- **80:** clear at 3 m and still soft like PS2.
- **160:** sharp, but the small rivets look more modern than PS2. It costs four times the texture memory of 80. At 10 m and beyond I cannot see the gain.
- **Smooth or hard pixels:** hard squares (point sampling) look like PS1, worst at 40. Keep smooth (bilinear), as the game does now.

**His question, "is it too high?"** A little, yes. It can go down slightly, but not to 40.

**How to read sheets 7 to 9.** Left is today's 80. The middle is 64 with today's layout, drawn again for that size, so only the density changes. The right is the pick: 64 with the plates, sticks or blocks fitted to the 1 m grid. No trim is on these walls.

**My pick, now decided: 64 px per metre, for all three tiers.** It is 128 px for 2 m. That fits the 1 m build grid exactly, which 1.6 m never can. The texture stays 128 px and covers 1.56 times more wall. It matches stage 1 of the density lock of 12-01 (`reports/Studio - Locked.md`: 64, then 128 at stage 2). An earlier version of this report wrongly said that number was never confirmed.

## Part B: wall edges

Sheets: `ART-MM-4_4_Edges_Before_After.png`, `_5_Ends_Corners_Snow_Heights.png`, `_6_Textures.png`.

**Why it looks cut off today.** The texture repeats every 1.6 m and the wall is built every 1 m. The cut lands anywhere, often in the middle of a plate or block. The wall also has no edge piece.

**In the texture.** Two rules, now built into the new wall textures:
- A joint falls on every whole metre, both across and up.
- The top 0.15 m of each metre is a finished strip: a bolted strip in steel, a low course in stone, stick ends in wood.
- Limit: the top level of a wall is 0.875 m high, so the bare texture is cut inside that strip. The cap covers the cut.

**Triangles per piece**

| Piece | Steel | Wood | Stone |
|---|---|---|---|
| Cap, 0.5 m | 20 | 32 | 12 (CapA or CapB) |
| Belt at each 1 m level, 0.5 m | 12 | 32 | 20 |
| Base, 0.5 m | 8 | 12 | 16 |
| SeamV, upright cover over a panel joint | 12 | 8 | 60 |
| Corner, dresses a post, 1 m high | 32 | 80 (rope) | 48 (quoins) |
| PostCap | 26 | 28 | 26 |
| PostBase | 16 | 20 | 16 |
| Extra | - | Post 20, Brace 12 | - |

Snow, shared by the tiers: Snow_Cap 28, Snow_CapEnd 14, Snow_CapEndRound 14, Snow_Post 26.

The whole 5 m by 2 m wall in the pictures adds 660 triangles in steel, 1320 in wood, 876 in stone, without snow. One plain straight metre, 2 m high, adds 80, 152 and 96.

**Snow.** Caps, belts and bases are ledges for the shader's snow. The snow pieces hang about 3 cm over the cap, so snow on top is visible from the ground.

## For the coder

Models, in `ArtSource/Materials/MaterialMakerTrial/v4_density_trim/models/`: `WallTrim_Steel.fbx`, `WallTrim_Wood.fbx`, `WallTrim_Stone.fbx`, `WallTrim_Snow.fbx`. I read them back after export: names, sizes and triangles are right, and every piece has its UV layer. How they sit and map in Unity is not checked.

Textures, in `.../v4_density_trim/tex/`, each as `_Dry` and `_Frosted`, 128 px for 2 m:
- Walls: `PlateGrid`, `WoodGrid`, `StoneGrid`.
- Posts: `PostGrid`, `BarkGrid`, `ColumnGrid`.
- Trim: `TrimSteel`, `TrimWood`, `TrimStone`.

Placement:
- Each piece's origin is the middle of the cell's foot, like the wall piece. Place it at the cell and level, with no offset.
- Cap, Belt, Base and snow strips cover one arm, from the cell middle to the cell edge. Turn them with the arm. A straight cell uses two.
- Cap goes on the top level. Belt goes on every level that has a wall above it. Base goes on the lowest level.
- SeamV sits on the cell edge at +0.5 m. For stone use it every 4 m at most. It is made for both faces of the wall.
- Corner goes on every level of a post. PostCap goes on its top level. PostBase goes on its lowest level.
- Wood_Post is round and replaces the square wood post.
- Wood_Brace sits in the middle of a cell. Turn it half round to flip the slope.
- Beside a post use Snow_CapEnd, or Snow_CapEndRound for wood. Snow_Post sits on the post cap: +1.08 m for steel, +1.12 m for stone. Wood posts have none.

Materials and collision:
- The trim has its own UVs. Do not use the world-metre projection on it.
- Wood_Post, Wood_PostCap and Wood_PostBase use the bark texture. In the file Wood_Post and others may list two material slots: Trim_Wood, then Post_Wood.
- The wall textures repeat every 2 m, so set the wall shader to 2 m instead of 1.6 m and line it up with the build grid.
- The cap fills the top 0.125 m. If the player can stand on walls, raise that collider from 0.875 m to 1.0 m.
- Bases go 8 cm into the ground, to hide small gaps on uneven snow.

Rebuild: `make_density.py`, `make_grid.py`, `export4.py` (textures), `trim.py` (models), `render_density.py`, `render_trim.py`, `render_64.py`, `sheet_trim.py` (pictures).

The `_64` textures (102 px for 1.6 m) are only for the comparison. Do not import them; use the `Grid` ones.
