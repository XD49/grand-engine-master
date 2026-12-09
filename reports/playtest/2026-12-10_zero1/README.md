# ZERO-1 fire-only runs (Coder 3, Thu 10 Dec 2026)

Knob: `ring1_fire_only 1` (one line; ships 0). The bot: `BuildThuCheck` with `BTHU_ZERO=1` (Editor/BuildThuCheck.Zero1.cs).

| run | what changed | result |
|---|---|---|
| zrun1 | first run | trips measured; audit found the raid **Sump** cylinder at 96 m and the far shapes past the fog (84-112 m) |
| zrun3 | Sump hidden, shapes at 62 m, trips on bearings clear of the shapes, bot arrival fixed | **main run**: 8.4 game min, 0 downs, 0 errors, all stills |
| zrun5 | shapes at 55 m, bot tries to aim the camera at the wreck / far lamp | the bot cannot turn the third-person camera: the shapes are **not in any still** |

## Measured trips (zrun3; a full meter, straight out, turn when the meter left = the walk back + 5 s)

| weather | a full meter lasts | out | farthest | round trip | meter left at the fire |
|---|---|---|---|---|---|
| white day | 75 s | 35 s | 96 m | 70 s | 7 s |
| blizzard | 38 s | 16 s | 42 m | 31 s | 16 s |
| night | 46 s | 21 s | 57 m | 50 s | 0 s |

Knobs (only under fire-only): `ring1_zero_drain_k` 1.2 (replaces `ring1_warm_drain_k` 1.5, so day = 90/1.2 = 75 s), `ring1_zero_night_cold` 1.6 (night had no cold of its own; 1 = as day). The blizzard is the existing x2. Walking is 4.5 m/s, so a 50-60 s first trip by day is safe with ~15 s to spare; gathering on the way eats into that.

## Stills (zrun3)
z01 wake, z02 fire full, z03 day, z04 day farthest point looking back (the fire is NOT visible at 96 m: fog sight is 85 m), z05 fire half, z06 fire embers, z07 blizzard, z08 blizzard looking back, z09 night, z10 night looking back.

## Still visible that should not be
- The orange aim frame ("Mine mark") around the fire: it is the E-target frame, kept (it is the feed prompt's marker).
- World rocks and the ancient crater discs at 100-117 m: plain world dressing, kept.
- The far shapes (wreck, mast, tower, night lamp) are built but **not verified visible** from the fire.
