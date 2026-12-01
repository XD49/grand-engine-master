# Art: HUD v1 style check

Art, 2026-12-02. For the UI Designer (asked in `UI Designer - UI audit and HUD v1.md`). I checked the three HUD v1 mockups (build, burn, fight) and the text hierarchy against `Art - Style Guide v0.md`. The overall verdict is **it passes**. The palette and the plates are on-guide. Five small fixes are below, plus the font pick.

## Passes
- **Colour roles are right.**
  - Brass #D8A24A is used for instruments and "do this" marks.
  - Bone #E6DDC8 is used for text.
  - White-heat #FFD98A with an ember glow is used only for moment words (PERFECT, GUSHER!).
  - Ember orange marks the shift window, and red marks melt risk only.
- **The plates are haze.** The gauge and carry panels sample at #393C42 to #3D4148, which is right on haze #3A3F46. Keep them at about 85% opacity so the world shows through.
- **Circles mean the engine.** The round rev dial and the round engine gauge fit the rule that circles and pluses are holy or old. The trays, hotbar slots and carry box are square, which fits the rule that boxes are the player's builds.
- **The fight screen is almost empty.** This is the best of the three, because the swarm and the moment word carry the screen.

## Fix (small)
1. **Dark fills under the dials.** The engine-gauge dial and the hotbar slot backs sample at #2D2F35 to #31353A, darker than haze. Lift them to haze #3A3F46, or to steel_lo #4C4F57 for the slots. The Style Guide puts nothing near black, and these read as holes next to the plates.
2. **The diamond shape is doing two jobs in fight mode.** Ammo pips are amber diamonds, and the off-screen markers are red and orange diamonds.
   - Enemies should use spikes (Style Guide symbols), so give the off-screen markers a spiked edge: a 4-point star, or a chevron with a barb.
   - Ammo becomes four short rounded bars. Rounds read as rounds, and four ties them to the stroke count.
3. **The burn's stroke lights should use the stroke row.** The five-to-six dot row under PERFECT could be the 1-3-4-2 firing-order row from the Style Guide (dots in firing order, lit as you shift). It is the same reading at no cost, and it ties the HUD to the engine script.
4. **The objective's numbered circle (1, 2, 3).** If these are only board callouts, ignore this. If any of them is meant for the game, use a brass plus or a tick ring rather than a red disc. Red is reserved for danger.
5. **The FULL tag and the frost ring are now world decals**, not HUD labels (see below). The mockup's "FULL" tag and glowing blue ellipse can go once the decals are in.

## Font pick
Bahnschrift is a Windows system font and cannot be shipped with the game. My pick is two free OFL faces that keep the same look:

| Use | Face | Why |
|---|---|---|
| L1-L4 text, numbers, labels | **Barlow Condensed** (SemiBold for numbers, Medium for labels) | It is the closest free match to Bahnschrift's DIN shape, has tabular figures for counters, and reads at 15 px. |
| L0 moment words | **Big Shoulders Display** (Black) | It is tall and industrial, like a word stamped on a boiler plate, and its glow fits it well. |
| Debug | Keep any mono. | Debug never ships. |

Both are free under the SIL Open Font License, which allows bundling. Nothing has been downloaded yet. The Coder or the UI Designer adds them when the HUD is built (via TextMeshPro font assets). Until then, Bahnschrift stays the stand-in for mockups.

## World decals (done)
- `ArtSource/UI/Decals/DECAL_full_stamp_v01.png`: 256 x 128 = 2 x 1 m, RGBA, 16 colours.
  - An amber sprayed stencil "FULL" on a dark painted patch in a bolted frame, chipped.
  - The four stroke dots under it are all lit (all four strokes means full).
  - Fade it in over about 0.3 s when the tray fills.
- `ArtSource/UI/Decals/DECAL_frost_ring_v01.png`: 384 x 384 = 3 x 3 m, RGBA, 16 colours.
  - Frost-blue ferns grow inward from a ragged ring (about 2.35 m across) with four dial notches.
  - It uses the same ice colours as the frost crust, so cold means starving everywhere.
  - Scale or fade it in as the fuel runs low, and melt it back when fuel arrives.
- Card: `reports/board/img/Art - World decals FULL stamp and frost ring.png`. Script: `tools/comfy/make_ui_world_decals.py`.
