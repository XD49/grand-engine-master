# ART-MM-1c: darker props, and the plate without the repeating ledge

Sheets: `ART-MM-1c_1_Wall.png`, `ART-MM-1c_2_Locker.png`, `ART-MM-1c_3_Ammocase.png`.

## Cons and gaps
- **The dry plate in day fog is only a little better.** The light/dark spread on the wall went from 5.2 to 6.0 (out of 255), and only with the wall rule. With the new tile alone it is 5.3, so almost no change.
- I tried a stronger tile, which reached 6.2. One pale plate then showed up every 1.6 m, so I took it back.
- My reading: flat fog light hides most of what a texture can do. Real posts, pipes and lamps on the wall would help more.
- The ledge fix needs shader work. The tile alone now has no ledge snow at all.
- The rust and paint patches still repeat every 1.6 m. The wall rule makes this less visible, but does not remove it.
- The new wall is slightly darker by the fire than the first version.
- The darker props are harder to find at 15 m at night, the ammo case most of all. If players must spot it, use a light or a sign, not paler paint.
- At 15 m in day fog, the ammo case's pale band no longer stands out as it did. The case shows as a dark box on snow.
- Nothing was tested in Unity.

## 1. Props
- The locker and ammo case are repainted much darker: dark grey paint, blue-grey steel where the paint is gone, brown-red rust, stains running down.
- The "07", the cartridge label and the dark latches are kept. The number and label are now the palest paint on the props.
- Shine now varies: worn steel catches the fire in a broad dull patch, stains and rust do not.
- I gave the fallen locker and the open ammo case the same paint, so the sets match.
- The kit bag and the crewman are unchanged.
- The models and their texture layout did not change. The new pictures have the same names and sizes, so they replace the old ones directly.
- The approved v02 textures are untouched. The new ones are in `ArtSource/Props/CrashField/v03_frontier/tex/`.

## 2. Plate
- Ledge snow is now its own mask picture instead of being painted into the colour.
- One slow picture, 128 px over 7.3 m, decides which ledges hold snow. It also makes parts of the wall lighter, darker, duller or shinier.
- On a 12.8 m wall, the ledges no longer follow a 1.6 m rhythm.

## For the coder (MAT-WALL-1)
- **No file was renamed.** The pictures already imported keep their names, but their content changed, so import them again.
- **New files in `ArtSource/Materials/MaterialMakerTrial/v2_frontier/128/`:**
  - `IndustrialWall_macro.png`: read as data, not colour (sRGB off). Repeats every 7.3 m.
  - `IndustrialPlate_Frosted_snowledge.png`: read as data (sRGB off). Repeats every 1.6 m like the plate.
- **The wall rule, as used in my renders:**
  - colour = colour x (0.50 + 1.0 x macro red)
  - roughness = roughness + 0.30 x macro green - 0.15
  - snow = clamp((macro blue + 0.35 x ledge - 0.82) x 9) x ledge, then blend to snow colour (0.56, 0.60, 0.66 linear). Frosted plate only.
- Without the rule, the new tiles still work in a plain material, with no ledge snow.
- `_rough` is roughness. Unity's Lit shader wants smoothness, which is 1 - roughness.

## Files
- Props: `ArtSource/Props/CrashField/v03_frontier/` (`paint_frontier.py`, `render_props.py`, `tex/`).
- `paint_frontier.py` needs the work folder made by `../v02_stage1/make_crashfield_s1.py`.
- Plate: `ArtSource/Materials/MaterialMakerTrial/v2_frontier/` (graphs, `128/`, `512/`, and two new scripts: `render_wall.py`, `sheet_wall.py`).
- Renders: Blender 5.1, Eevee with ray tracing.
