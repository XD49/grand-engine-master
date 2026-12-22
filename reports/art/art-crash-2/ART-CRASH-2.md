# ART-CRASH-2: crash field props, stage 1

Sheet: `reports/art/art-crash-2/ART-CRASH-2_sheet.png`
Files: `ArtSource/Props/CrashField/v02_stage1/` (blend, 11 FBX, 24 textures in `tex/`, scripts, `stats.json`)

## Cons and gaps first

- The closed locker on its back is still the weakest read. From a low angle at night it can pass for a long chest.
- Its number "07" and its snow only show from above or by day. At 15 m at night only the louvres and handle help.
- At night most stage 1 props are a little darker than the grey ones. They separate by contrast between parts, not by being brighter.
- The three cartridges on the ammo lid are blurry close up. 128 px does not hold them sharper.
- The crewmen have no real face, only eye sockets, a mouth shadow and frost. Up close they look like mannequins.
- The slumped crewman without coat has 61 px per metre, just under the 64 budget.
- I used 256 px, not 128, for the lockers and the two bodies with coats. At 128 the coat body fell to about 50 and the lockers to 40 px per metre.
- The doors and lids are joined to their props, so nothing opens by animation. Swap the open and closed models, or ask me to split them.
- The closed ammo case and closed lockers have no inside. The undersides of some props are open too, so do not turn them over.
- The hull behind the slumped crewman is a plain dark wall I made for the test, not our hull model.
- I have not seen any of this in Unity.

## The four faults from last time

- **Ammo case weak at 15 m:** improved. A worn pale painted band runs round the rim, and the latches and handle are dark against it.
- **Kit bag read as a sleeping bag:** improved. It has a flat base, a side pocket with a name tag, a wide pale strap and a tied neck. The two roll straps are gone.
- **Locker on its back read as a chest:** partly fixed. It has louvres at both ends, a handle, "07", a dark foot end, and its head end is propped on the bent rail. The ajar one works better than the closed one.
- **Slumped crewman lost against the hull:** fixed against my test wall. The coat is lighter, the collar is pale fleece, and the belt and boots are dark.

## Numbers

| Model | Tris | Texture px | Px per metre | Size m (x, y, z) |
|---|---|---|---|---|
| CF_KitBag | 282 | 128 | 83 | 0.86 x 0.57 x 0.44 |
| CF_AmmoCase_Open | 292 | 128 | 75 | 0.50 x 0.47 x 0.52 |
| CF_AmmoCase_Closed | 172 | 128 | 75 | 0.50 x 0.36 x 0.26 |
| CF_Locker_Standing | 232 | 256 | 80 | 0.90 x 0.88 x 1.80 |
| CF_Locker_Standing_Closed | 198 | 256 | 80 | 0.90 x 0.67 x 1.80 |
| CF_Locker_Down | 232 | 256 | 80 | 0.90 x 1.82 x 0.83 |
| CF_Locker_Down_Closed | 198 | 256 | 80 | 0.90 x 1.82 x 0.60 |
| CF_Crewman_Slumped | 915 | 256 | 104 | 1.02 x 1.34 x 0.91 |
| CF_Crewman_Slumped_NoCoat | 696 | 128 | 61 | 0.91 x 1.29 x 0.91 |
| CF_Crewman_Side | 902 | 256 | 111 | 1.76 x 0.75 x 0.51 |
| CF_Crewman_Side_NoCoat | 695 | 128 | 66 | 1.76 x 0.69 x 0.46 |

- Px per metre is an average. Insides have about half the detail of the outsides.
- Open and closed versions share one texture set. Each crewman body has its own.
- Changed sizes: the locker on its back is now tilted, so it is not the same height as the grey one. The other overall sizes stay close to the approved ones.

## For the Coder

- Origin is at the ground, scale 1, front faces -Y in Blender. Positions below are Blender metres (Z up).
- The two fallen lockers go down to z = -0.06 on purpose. The foot edge and the rail tip sit in the snow.
- With coat and without coat share the same pose and origin. Swap the model when the coat is taken.
- Textures: `_A` colour, `_N` normal (OpenGL), `_MS` metallic in RGB and smoothness in alpha. Bilinear filter. `_N` and `_MS` are not sRGB.
- The hinges are also named empties in the blend. They are not in the FBX.

| Hinge | Position | Movement |
|---|---|---|
| Ammo case `lid_hinge` | (0, 0.155, 0.187) | about X, open = -104 degrees |
| Locker standing `door_hinge_bottom` | (0.238, -0.225, 0) | ajar = 30 degrees |
| Locker standing `door_hinge_top` | (0.238, -0.225, 1.80) | same axis |
| Locker down `door_hinge_bottom` | (0.23, -0.913, 0.426) | ajar = 36 degrees |
| Locker down `door_hinge_top` | (0.227, 0.885, 0.526) | same axis |

## Checks

- All 11 FBX were imported back into Blender. Triangles, sizes, UVs and origins match.
- Renders are Eevee with ray tracing. Cycles was used only to bake contact shade into the textures.
- Night test: 15 m away, camera 2 m up, one fire 3.5 m to the left, cut from a 1920 x 1080 frame.

## Sources

- ambientCG, CC0, free: Fabric030, Fabric034, Fabric061 (new), Metal038, Metal041B, Metal046B (already in the repo).
- No Tripo and no paid generation.
