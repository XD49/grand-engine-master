# ART-CLIFF-REAL-1: a cliff that breaks like rock

Blender, not the game. The new crag is 29 m wide and stands 14.4 m high.

![old wall and new crag](sheet.jpg)

## What is weak

- It has not been in Unity, and nobody has climbed it. The ledges come from a test on the model, not from the game's climbing code.
- **The same kind of test was wrong last time.** It said both ways up ART-CLIFF-1c reach the top. In the game Coder 6's bot reached the notch in 1 of 22 tries on way A and 4 of 20 on way B (CLIFF-PG-1, `fe9a8e6b8`). Part of that was the walk code.
- **The test does not look at how steep the face is.** The game climbs ledges only on faces of 75 degrees or more, and bare hands climb slopes up to 60. On four of the eight steps to the find, part of the face lies between the two.
- It is about 0.4 m taller than the 14 m you asked for, at one corner of the top.
- If the test is right, it is easy: 41 of its 51 ledges can be reached with bare hands from the front, and so can the top.
- The rock has no texture layout of its own. Unity needs a material that lays the rock picture on from three sides; without one it will look wrong.
- The dark corners and layer bands in the pictures are made in the picture script. They are not in the exported files yet.
- The rock is darker than the old wall. I set it by eye.
- The snow slope and the snow cones are mine, made for the pictures. In the game the ground has to do that, or the lumps will look set down on the snow.
- In flat light the cones hardly show, so the right-hand buttress can look as if it hangs over the snow.
- A few big blocks still have a broad, nearly flat side a couple of metres across.
- At 100 m in day fog only the outline is left. The old wall is much bigger, so the two are not the same size in the pictures. The front pictures are taken from 46 m (old) and 27 m (new).

## What makes a real cliff not look like a wall

![reference board](board.jpg)

1. It is a lump standing out of a hill, not a sheet standing on flat ground.
2. Its ends sink into the snow slope. They do not stop at an edge.
3. It is split into buttresses, and each one faces its own way.
4. Snowy gullies run between the buttresses, and a snow cone lies under each gully.
5. The top is uneven, because every buttress has its own height.
6. As a whole it leans back, but single blocks hang over.
7. Long cracks and tilted layers cut it into blocks.
8. A ledge is the place where blocks fell off. It follows a layer, then runs out at a crack.
9. The same layer can carry a ledge on the next buttress too, so ledges line up loosely and never like rungs.
10. Snow lies on every shelf, steep rock stays bare, and the fallen blocks lie at the foot.

Points 1 to 10 are my reading of the photographs. The pages I also used: [buttresses, gullies and cones](https://brian-mountainman.blogspot.com.au/2015/12/cliff-faces-and-talus-cones.html), [USGS Professional Paper 160](https://www.nps.gov/parkhistory/online_books/geology/publications/pp/160/sec4b.htm), [rocky shore shapes](http://www.marinespecies.org/introduced/wiki/Rocky_shore_morphology).

## How this one is made

- One set of tilted layers runs through the whole crag. Cracks cut it into blocks, and blocks are taken away.
- There are six buttresses and two gullies. The plan is not a straight line and the top is not level.
- No ledge was placed by hand. I tuned how the rock breaks, then tested which ledges came out.

## Climbing with bare hands

- Orange in the sheet is a ledge he can reach without walking round the back. The test uses 2.9 m reach, a floor flatter than 40 degrees and 1.2 m of free room.
- Blue is my pick for the find. It is 8.3 m up and 0.8 square metres, so there is room for one crate and little else. The ledge is 0.2 to 1.0 m deep, 0.5 m on average.
- The way there has eight steps up. The largest is 2.3 m.

## Cost, and making more

| | Triangles |
|---|---|
| New crag, rock | 5,559 |
| New crag, snow on it | 2,999 |
| **New crag, all** | **8,558** |
| Old wall, 56 m wide and 24 m high | 35,046 |

- Per square metre of front that is 26 triangles for the old wall and 20 for the new crag. So the saving comes mostly from its size.
- Yes, it can come from a few pieces. The crag is also cut into four loose lumps of 1,149 to 4,300 triangles with their snow.
- The last picture is a second cliff from three of those lumps, one of them used twice. I do not see the repeat there, but that is one try.
- The lumps are turned by up to 48 degrees there. Two are also enlarged, 1.1 and 1.15 times, and one is sunk 3.2 m. They must back into a rising slope, because their backs are open below the snow.
- For many cliffs I would make eight to ten lumps. The script makes a new one from a new seed in about a minute, but each needs a look.
- The collision can be the rock mesh itself. I have not tested what that costs.

## Files

`ArtSource/Props/CliffReal/v01/`: `fbx/Crag_A.fbx` (whole), `fbx/Crag_P1..P4.fbx` (lumps), `crag.py` (builds it), `climb.py` (ledge test), `render_crag.py`, `export.py`.

## Photographs on the board

All from Wikimedia Commons, cropped and with a caption added. The board as a whole is for reference only and is not part of the game.

| No. | Photograph | By | Licence |
|---|---|---|---|
| 1 | [Aladdin's Buttress Coire an t-Sneachda - geograph.org.uk - 680990](https://commons.wikimedia.org/wiki/File:Aladdin%27s_Buttress_Coire_an_t-Sneachda_-_geograph.org.uk_-_680990.jpg) | John Fielding | CC BY-SA 2.0 |
| 2 | [Coire an t-Sneachda - geograph.org.uk - 671569](https://commons.wikimedia.org/wiki/File:Coire_an_t-Sneachda_-_geograph.org.uk_-_671569.jpg) | John Fielding | CC BY-SA 2.0 |
| 3 | [Coire Ardair - geograph.org.uk - 1572270](https://commons.wikimedia.org/wiki/File:Coire_Ardair_-_geograph.org.uk_-_1572270.jpg) | K  A | CC BY-SA 2.0 |
| 4 | [Crags of Stob Coire nan Lochan - geograph.org.uk - 397501](https://commons.wikimedia.org/wiki/File:Crags_of_Stob_Coire_nan_Lochan_-_geograph.org.uk_-_397501.jpg) | Scott Blair | CC BY-SA 2.0 |
| 5 | [Shelterstone Crag - geograph.org.uk - 1717649](https://commons.wikimedia.org/wiki/File:Shelterstone_Crag_-_geograph.org.uk_-_1717649.jpg) | Jim Barton | CC BY-SA 2.0 |
| 6 | [Crags and Cornices - geograph.org.uk - 1582507](https://commons.wikimedia.org/wiki/File:Crags_and_Cornices_-_geograph.org.uk_-_1582507.jpg) | K  A | CC BY-SA 2.0 |
| 7 | [Gully by West Buttress, Lochnagar - geograph.org.uk - 8243366](https://commons.wikimedia.org/wiki/File:Gully_by_West_Buttress,_Lochnagar_-_geograph.org.uk_-_8243366.jpg) | Colin Park | CC BY-SA 2.0 |
| 8 | [A Colony of Brünnich's guillemot (Uria lomvia) at Alkefjellet, Svalbard](https://commons.wikimedia.org/wiki/File:A_Colony_of_Br%C3%BCnnich%27s_guillemot_(Uria_lomvia)_at_Alkefjellet,_Svalbard.jpg) | Andreas Weith | CC BY-SA 4.0 |
| 9 | [Bünsow Land IMG 4413 Tempelet closeup](https://commons.wikimedia.org/wiki/File:B%C3%BCnsow_Land_IMG_4413_Tempelet_closeup.JPG) | Bjoertvedt | CC BY-SA 3.0 |

The rock picture is [Rock051](https://ambientcg.com/view?id=Rock051) from ambientCG (CC0).
