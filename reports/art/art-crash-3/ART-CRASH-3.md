# ART-CRASH-3: dirt pass on the crash props

Sheet: `ART-CRASH-3_sheet.png`. Textures: `ArtSource/Props/CrashField/v04_dirt/tex/`.

## Gaps and cons first

- Not seen in Unity. All pictures are Blender.
- The props are a little darker than before. By a fire at night they have less contrast, the ammo case most.
- In cold blue daylight the brown is weak. It shows best near a fire and up close.
- On the clothes the dirt is milder than on the metal. The two crewmen still look like mannequins.
- The slumped crewman without his coat still has 61 px per metre, just under the 64 budget.
- The dirt is painted in the picture. A fallen locker and a standing one have their own, but every standing locker is dirty in the same places.
- The textured crash props have no recorded yes from the director. Only the grey ones have.

## What changed

- Dried brown mud is thrown up from the ground, with single splashes above it.
- Dirt is packed into corners, seams and under rims.
- Dark grease sits round the locker's handle and the ammo case's handle.
- Soft soot clouds lie over everything, from the crash.
- The coats, trousers and kit bag have worn-in stains.
- The number "07", the ammo label and the name tag stay readable.
- Snow still lies on top of the dirt.

## What did not change

- Models, UVs, sizes and file names. The metal paint is the dark steel from `v03_frontier`.

## For the coder

- There are 24 pictures, three for each of the eight texture sets. Use them in place of the ones in `v02_stage1/tex` and `v03_frontier/tex`, by name.
- The open and closed versions share one set, as before.

Rebuild: `paint_dirt.py`, `render_dirt.py`, `sheet_dirt.py`.
