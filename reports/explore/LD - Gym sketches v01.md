# Gym sketches v01 (Level Designer, 2026-12-05). All sizes PROPOSED, for the director's yes

Sources: the Lead's playtest plan (the Gym maps section) and Systems Fight specs E3 v01 (raider sizes, speeds and ranges).

Cards (a top-down plan plus third-person eye shots in each):
- `ArtSource/Environment/Gyms/LD - Gym sketch v01 Fight Gym.png`
- `ArtSource/Environment/Gyms/LD - Gym sketch v01 Build Gym B1.png`
- `ArtSource/Environment/Gyms/LD - Gym sketch v01 Build Gym B2.png`

Grey box: `ArtSource/Environment/Gyms/LD_Gyms_s0_v01.blend` (collections GYM_Fight, GYM_B1, GYM_B2; empties `SP_*` / `MK_*` carry the points), renders in `ArtSource/Environment/Gyms/renders/`.
Scripts: `tools/level/ld_gyms_layout.py` (the one source of the numbers), `tools/blender/make_ld_gyms_v01.py`, `tools/level/ld_gyms_plan.py`.
In the blend, the maps sit side by side: Fight at x 0, B1 at x +400, B2 at x +600. The coordinates below are map-local: origin = the player pad, +y = north, metres.

## Fight Gym: 140 × 300 m, one floor for F1-F4
- **F2 raider pen:** a circle of r 40 around the player pad. Floor rings at 5 / 12 / 25 (pistol) / 35 m (ranged raider).
  - **6 spawn gates** at r 45, each 8 m wide × 7 m high (a Knocker at 5 m fits), one per kind:
    - west: Siphon 150°, Glowplug 180°, Knocker 210°
    - east: Caller 30°, Ranged 0°, Swarmling 330°
  - The cover is 4 low blocks (3 × 1 × 1.2 m) at r 9 and 4 pillars (2 × 2 × 4 m) at r 20 to break the ranged raider's sight line.
- **F1 firing range:** dummies on the south ray at 5 / 12 / 25 m.
- **F4 wall stretch:** at y 50: 40 m long, 2.2 m high, with a 4 m gap in the middle.
  - A 1 m firing step behind the wall gives chest-high cover.
  - 2 turret pads (2×2) at (±8, 46.5), range 18.
  - A Caller plant spot at (0, 68): 12+ m out of the wall and 20+ m from both turrets, as the spec asks.
  - A ranged raider stand at (0, 84): 35 m from the step.
- **F3 swarm lane:** north of the wall, 40 × 180 m, between 2.5 m berms, with distance posts every 25 m and a smoke-front block at the end.
  - **The swarm box** is 36 × 26 m at y 200-226: 300 Swarmlings on a ~1.8 m grid.
  - The front of the box is 150 m from the wall, which is **~23 s of run-up** at 6.5 m/s. You see the whole wave coming, and the FPS meter gets a long, steady read.

## For Coder 2: what the Fight Gym logic needs
| Item | Value (map-local, m) |
|---|---|
| Bounds | x −70..70, y −60..240 (invisible wall), floor at y = 0 height |
| Player spawn | `SP_Player` (0, 0) |
| Raider spawns | `SP_<Kind>` at r 48 on each gate's ray; the "chosen distance" = a point on that ray (r 12 / 25 / 35) |
| Swarm spawn | `SP_SwarmBox` (0, 213), fill x −18..18, y 200..226 |
| Wall colliders | `Wall_W` x −20..−2, `Wall_E` x 2..20, y 50..51, h 2.2 (wall tiles, 60 hp each, per spec) |
| Firing step | y 48.5..50, h 1.0 (walkable) |
| Turret spots | `SP_Turret_1/2` (±8, 46.5), 2×2 |
| Test markers | `MK_CallerPlant` (0, 68), `MK_RangedStand` (0, 84), `SP_Dummy_5m/12m/25m` (0, −5/−12/−25) |
| Cover colliders | `Cover_Low_*`, `Cover_Pillar_*` (boxes, see the blend) |
| Flow field area | the pen + the lane (x −20..20 north of the wall); the berms and the wall are blockers |

## Build Gym B1 placement yard: 64 × 64 m (one world zone)
- Flat thawed ground, a 1 m grid (bold every 8 m), a 0.3 m kerb, the start pad at the south edge.
- A 10 × 10 ore patch (19, 43) for drill placement.
- Scale props: a 2×2 placement ghost, 8 belts and a chest.

## Build Gym B2 layout field: 128 × 128 m (2 × 2 zones)
- The start pad is at the centre. There are 4 ore patches of 12 × 12, at ±40 m on the diagonals, to drag belt lines between.
- 1 m grid, bold every 8 m.
- The card has an iso shot (35°, 45° yaw) plus a third-person shot.

## Not covered
- Real fog.
- The Build Gym stations B3-B5. They need no layout beyond a flat floor; I can add them on request.
- No FBX export yet; that can follow the director's yes.
