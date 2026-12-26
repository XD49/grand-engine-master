# Can he walk OUT of the hold on the lake's west bank? (seed 1)

**Game build: survival/sleeper-1 @ 3c907c0f7.** Test: `Stop72.cs` on office/retest-5 (d3502b8c3, then b7b80ef59 / 11c7072fe for the Space fix, then 55a45d436 for the east turn).

## The hold

On the west line (8 m west of the channel line), walking in with W, he is held at **(15.75, 46.80)** every time.
- Water 1.52 m.
- MoveBody refuses: slope ahead 31°.
- Move.y 1, focus GameView.

The nearest dry ground is **1.0 m straight ahead**, up the bank he is held on. Neither side is nearer.

## Results

| Way | Valid tries | Result |
|---|---|---|
| 1. S 1 s, the mouse 180°, W (back the way he came) | 3 of 3 | 10 m away from the hold in **14.4 s** (the S second and the turn second included), **but still in the water**: 2.51 m deep at (16.65, 56.77), on the bed of the open strip. Not out by this test's 10 m rule. See the lake page for a walk that ends on dry ground. |
| 2a. The mouse 90° west, W | 3 of 3 (+1 not valid) | **Refused again on a steeper slope (46°).** 0.0 m in 30 s; MoveBody still refuses. Not "held for good": the other ways get him out from the same place. |
| 2b. The mouse 90° east (toward the ice), W | 3 of 3 (+1 not valid) | **Not out.** He walks 10.9 m east along the lake bottom into deeper water (3.9 m). He is then refused again at (26.65, 45.89) facing a 22° rise (fall 34°), not on ice. He is still under water at 30 s. |
| 3. Space tapped every 0.5 s with W held, up to 15 s | 3 of 3 | **Out.** Up the bank and out of the water: 3 m on toward home in **2.9 s** (6 taps), at about (15.0, 43.8). |

- "Not valid" means Move went to 0 while the test held W (the lost key on a focus change). Two tries were lost this way, one in 2a and one in 2b. Each was run again.
- My first Space run (run1, tries 8–10, `run1_back_west/out8–10`) pressed nothing. The test called `GateInput.Down`, which only reads a key. That was my mistake. Those three tries show "not up" and **do not count**. `run2_space/` is the fixed run.

So turning 90° to the west is refused again on a steeper slope. From the same hold, Space gets him up the bank and onto dry ground. S and walking back takes him away from the bank but along the bed of the open water, still in 2.5 m at 10 m.

**Later (the lake run, Lake73; times by game clock):** from the deepest open water at (27.0, 52.0), walking west with W ends on dry ground at (14.4, 51.0) in 27.8 s. The bank refused him at (15.3, 51.7) and 6 Space taps took him up. The "back" way (also west there) reached the same bank but ran out of time (31.1 s).

## Harm under water (from the code)

There is no breath and no drowning at 3c907c0f7.
- Water only slows him, down to ×0.35 (Walker, `wadeFactor`).
- Water makes him wet. Water 1.2 m deep or more soaks him fully (`wetFullDepth` 1.2).
- Fully wet feels 15 °C colder (`wetChillC` 15, SnowRig.cs:302). That is the only harm, and it comes through warmth.
- Nothing touches health directly. In this test warmth and health were held (FORCED), so the chill was not measured (warmth is closed).
- Measured later in the lake run, not held, at night (times by game clock): under 4.52 m his warmth goes 100 → 0 in about 28 s, and then health falls about 20 every 3.2 s (36.5 at 37.8 s; dead at about 44 s, worked out). On dry snow beside it in the same night, warmth is 22.7 at 39.7 s and health stays at 100. See `../lake/`.

## How it looks under water

`under_water_player_view.png` is the player's own camera, 3 s into the walk in on the channel line at (23.27, 47.66).
- The water there is 2.71 m deep.
- The camera stands at y 12.61; the drawn water's top is at y 13.04. **So the camera is 0.43 m under the water's surface.**
- On screen there is no sign of water at all: no tint, no surface, no fog. It looks like walking on dry grey ground down a gully.
- He has health 100, warmth 90, wet 1.00 (held, FORCED).

## FORCED

- The rifle is in his hands from the start.
- Warmth is held at 70 or more and health at 85 or more, every frame.
- The clock is set to midday.
- He is placed 12 m north of the stop on the west line at each try.
- No core.
- Frames are stepped at a fixed 1/60 s.

All the moving is real keys and mouse through GateInput.

## Files

- `run1_back_west/`: tries 1–3 are way 1 and tries 4–7 are way 2a. Tries 8–10 are the broken Space run (not counted).
- `run2_space/`: way 3, tries 1–3.
- `run3_east/`: way 2b, tries 1–4. Try 1 is not valid.
- `runlines/`: the test's own lines from each run.

Each frame CSV logs Move, focus, MoveBody's refusal, slope, water and heldShare every frame. The keyW–keySpace columns read the real keyboard and are always 0; use `walkerMoveY` instead.
