# Final push arena v01 (Level Designer, 2026-12-06). PROPOSED

This follows Systems' Final push v02 (the director's design): 6 min, 7 waves, a 50/45/38 s bonus timer, and one pull off the lever every 40-60 s.
- Plan + distance table: `reports/explore/level/LD - Final push arena v01.png`
- Script: `tools/level/ld_world_v03_push_arena.py`

## The layout (engine-local, metres; the engine is 47 m; the Gasket wall at row 73)
- **The lever.**
  - **Option A (my pick):** one Turnover pulpit on the engine top, at 3.9 m. Four roof catwalks (22 m) lead to the four face stairs.
  - **Option B:** today's S-face Pulpit.
- **The four faces.** Each face has:
  - its stair slot;
  - 2 intake trays;
  - **2 feed belts** from its port to the trays.
  - The Siphons go for the belt stretch between the port and the trays. Each group of 4 costs −5% of the base (the buses are live).
- **The walls.**
  - The Gasket square has a 25 m port in each face.
  - **Gun slots for the Hands:** 6 per side (24): 2 by each port and 2 per wall stretch.
  - **2 turret pads inside each port**, at (±19, −68) on every face (from Turret pads v01).
  - Whistles plant 10 m outside a port.
  - The Ladle climbs from the SE burst pit and goes for the E face.

## Run distances (sprint 6.75, counted as 6.0 m/s; stairs 3 s down / 4 s up; one 3 s rev)
| Pull (wave) | A: path / trip | B (S Pulpit): path / trip |
|---|---|---|
| Siphons on a feed belt (1, 4) | 46 m / **37 s** | 24 m / 30 s |
| Whistle at the N wall (2, 4, 7) | 79 m / **48 s** | 144 m / **70 s ✗** |
| Whistle at the E wall (2) | 79 m / **48 s** | 90 m / 52 s |
| Knockers breach the W wall (3, 5) | 84 m / **56 s** | 75 m / 53 s |
| Stokers at the S turrets (3, 5) | 86 m / **49 s** | 64 m / 41 s |
| Ladle (the Titan) at the E face (4:30) | 32 m / 51 s | 64 m / 61 s |
| A 2nd face down: crank it yourself | 22 m / **27 s** | 108 m / 56 s |
| Kindlers at the lever (6) | 0 / 18 s | 0 / 18 s |

- **With A, every face is the same distance away, so every pull fits 40-60 s.**
- Short pulls (the feed, the crank) leave bonus time in hand. Long ones (Knockers, the Titan) use it up. That's the choice the push wants.
- **With B, the N side is 144 m round the engine.** That breaks the bonus timer on every N pull.
- The fight times are my guesses (12/18/10/30 s). The Gym measures them.

## Fight Gym "Push drill" (the same distances)
- Put the lever on a 3.9 m platform at the player pad, with 4 stair feet 21 m out.
- Put pull posts at the A path lengths along the pen rays and the north lane:
  - feed 46 m;
  - crank 22 m;
  - Whistle 79 m;
  - Knocker breach 84 m;
  - Stokers 86 m.
- All of these fit the 140 × 300 m Gym. Spawns follow the wave table. Time each round trip against 40-60 s.

## Open (for the director)
1. **The lever on the engine top (A) or on the S Pulpit (B)?** My pick is A. B fails the N side. A needs a walkable engine top over Open Bore v03b (Art/Coder to check).
2. Should one-way drop chutes from the roof corners (out-trips about 10 m shorter) be a tuning knob if the trips run long in the Gym?
