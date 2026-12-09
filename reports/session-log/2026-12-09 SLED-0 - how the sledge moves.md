# SLED-0: how the sledge moves today (measured, no design)

Coder 4, 2026-12-09. Branch `coder4/sled-0`. Sources:
- **The code:** Sledge.cs, plus the Engineer.Move pulling branch.
- **A batch Play-mode run in Graybox:** `Editor/SledgeMeasure.cs`, run with `-executeMethod GrandEngine.SledgeMeasure.Run`. It drives In.FakeMove / In.FakeHeld and logs `SLED0` lines. It logged 0 errors.
- **Knobs as shipped:** pace_v2 1, sledge mult 0.5, tow 2.2 m, reach 3 m, unhook 1 s, cap 60.

## Speed (measured, m/s)

| What | m/s | Note |
|---|---|---|
| Walk | 2.70 | |
| Run (Shift) | 4.50 | Stamina 100 → 64 in 3 s |
| Pulling, empty | 2.25 | Shift does nothing |
| Pulling, full (60 ore) | 2.25 | Load does not change speed |
| Free again after unhook, Shift | 4.50 | |

- Pulling is `4.5 x 0.5`. It ignores pace_v2, so it is only **17% slower than the walk** (2.25 vs 2.70). Under the old pace (walk 4.5) it was half.
- **Stamina freezes while pulling.** It neither drains nor comes back: it stayed at 64 through 18 s of pulling.
- **Aiming or shooting while pulling** (code): still 2.25, so it is not slowed to the 3 m/s aim-walk cap. Shooting is allowed. Dodge is blocked.

## Turning (measured)

- The sledge is a point on a 2.2 m rope: no mass, no inertia, no turning circle. When you are more than 2.2 m away it jumps straight to 2.2 m behind you, on the line to where it was.
- **U-turn:** you walk straight back over it (gap 0.01 m). It does not swing round. Once you pass it, it trails behind again.
- **90-degree turn:** it cuts the corner. It swings 2.2 m sideways and the gap stays at 2.20–2.41 m.
- There is no speed loss when turning.

## Hitch / unhitch (measured + code)

1. **Set down:** press L with a sledge item in the pockets. It appears 2.2 m behind you, already hooked. (Measured: 2.20 m.)
2. **Hook:** press L within 3 m of a free sledge.
3. **Unhook:** hold L for 1 s. (Measured: off within the 1.4 s hold; 1 sledge left standing.)
4. **Drop it:**
   - A fall or death drops it where it stands.
   - Being knocked down does not: it stays hooked and you just can't move.
5. **Fill:** stand within 3 m of it. 1 ore moves from the sack every 2 s, up to 60.
6. **Empty:** leave it within 4 m of the hopper for 5 s. It tips through Hopper.Pour; what does not fit stays on it.

## What blocks it

- **Nothing blocks it.** It has no collider and is not on the grid.
- It passes through buildings, walls, rocks and the hopper. Only the player's CharacterController collides.
- Measured: 0 frames on a built tile, but the test ground was open, so that number only shows nothing got in the way.
- **Height:** the sledge's y is forced to 0 every step, measured as 0.00 throughout.
  - On flat Graybox ground this is fine.
  - On terr-1 slopes it would float above dips and sink into rises.
  - terr-1 is not on the trunk, so slopes were **not measured**. This conclusion comes from the code only.

## Raids (code only, not measured)

- Raiders do not see the sledge: it is not a Building, so it is never a target, and it gives no heat.
- They go for you, though. Pulling at 2.25 m/s against raiders closing at 5.25 m/s, with no run and no dodge, you cannot get away while hooked.
- Your options:
  - unhook (hold L 1 s), then run at 4.5;
  - or shoot at 2.25.
- A raid cannot destroy or steal the load. If you die, the sledge stays where you fell, with its load.

## Not checked

- **Ground:** the measured stretches were outside the map, and the player was falling the whole time, so y is meaningless there. Horizontal speeds are unaffected and match the code to 0.01.
- A first run near the base was blocked by base walls; that run's numbers are discarded.
- No real raid was run.
- No slopes (terr-1).
- No co-op (two pullers).
- No look at the view: the tow line and how the sledge visually snaps.
