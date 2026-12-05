# Gun turret (working name): stage-0 grey box + pads v01 (Level Designer, 2026-12-05)

The director approved the turret split (Coder 1 places it, Coder 2 makes it fire). Spec: Systems Fight specs E3 v01 §9: 2x2, needs heat, no power, range 18 m, 10 clips, inserter feed. Pad positions are PROPOSED.

- Pads card (top-down, first): `ArtSource/Buildings/Turret/LD - Turret pads v01.png`
- Model card: `ArtSource/Buildings/Turret/LD - Turret s0 v01 card.png`
- FBX for the Coder: `ArtSource/Buildings/Turret/PH_Turret_s0_v01.fbx`. Blend: `PH_Turret_s0_v01.blend`. Renders: `renders/`. Log: `log.md`
- Scripts: `tools/blender/make_ld_turret_s0.py`, `tools/level/ld_turret_cards.py`

## The model (2 x 2 m, 1.8 m tall, 228 verts / 380 tris)
- The base is a 2x2 footing and plinth with a pedestal and a slew ring. The head is a box with a shield, a barrel jacket, a barrel and a muzzle brake. The barrel axis is at 1.3 m and the muzzle sits 0.85 m past the footprint.
- The **ammo bin and hatch are on the east (+X) side**, in yellow, with a feed lip at inserter height.
- **Copper heat fins on the west side**, so "it needs heat" shows on the model.
- It stands about Master height (1.8 m). It reads clearly at 6 m and is still a turret shape at its 18 m range edge.

## For the Coder (origin = footprint centre on the ground; Blender +Y = the barrel at rest)
| Empty | Position (m) | Use |
|---|---|---|
| `TUR_Pivot` | (0, 0, 1.0) | The yaw pivot. The head, shield, jacket, barrel, brake and sight are its children. |
| `TUR_Muzzle` | (0, 1.85, 1.3) | The muzzle point, a child of the pivot. Its arrow is the shot direction. |
| `TUR_AmmoIn` | (1.0, 0, 0.6) | Where the inserter drops clips into the hatch. |

- The collider can be one 2 x 2 x 1.8 box.
- The FBX uses the same export settings as the engine grey box (−Z forward, Y up). **Check in Unity that the barrel faces forward after import.**
- The model has no pitch pivot, because a yaw-only turret is enough at stage 0.

## Pads (see the pads card)
- **Fight Gym F4:**
  - T1/T2 stay at (±8, 46.5) behind the wall, as in Gym v01.
  - T3/T4 at (±16, 46.5) are optional, for the bot's 3-6 turret test.
  - The Caller plant spot (0, 68) is 22.9 m from T1/T2, which is the range + 4.9, so it stays out of turret reach as the spec asks.
- **Engine, early (heat R 50, the south fan):**
  - E1 (−17, −38), E2 (0, −44) and E3 (17, −38) guard the open face.
  - Engine-local coordinates: origin = engine centre, south = the open face.
- **Engine, at stage 2 (R 80, heat past the Gasket wall):**
  - P1/P2 at (±16, −69), just inside the wall.
  - They cover the port mouth (16.8 m away) and 18 m out from it.
- **Every pad is 2x2 plus 1 free tile on the east for the inserter or the hand feed.**
- Not checked yet: the E pads against the ore rings and the engine stairs/trays. Check this when the engine layout is final.
