# Coder 5: parked 31 Dec

No Unity is open and no run is waiting.

## Pushed

| Branch | Tip | What |
|---|---|---|
| `survival/look-at-join-1` | the commit of this note, on 097077ac4 | LOOK-AT-1 with the arbiter for F. Not in joint-15. Switch `look.aim_outline` OFF |
| `survival/heater-1` | 2fdd3c87a | in look-at-join-1 |
| `survival/heater-2` | 46b741974 | its last commit (the red strip in the last minute) is not in look-at-join-1 |
| `survival/craft-seed2-1` | 3e2205938 | craft check, seed 2 |

## Only on the home PC, not pushed

| Branch | Tip | What |
|---|---|---|
| `survival/aim-line-1` | d104d2b32 (origin has cb3c14930) | the axe after a swing and on his back. Two WIP commits; one red: on the way to his back the head moves 33 cm in a frame, the limit is 30. The joint keeps 58d9c6dc6 |
| `survival/lamp-wall-1` | 222d89177 (not on origin) | the lamp on a wall. WIP |
| `survival/craft-weight-1` | 4d8657b52 (origin has 58047a726) | merges only |

## Unfinished in LOOK-AT-1

1. Two open faults, both of Coder 3's parts: search place + ammo case (held), metal + ammo case (tapped). See [README.md](README.md).
2. Thirteen files wait to join the arbiter. The lines are in [MOVES.md](MOVES.md): Coder 3 first, the sleeper's core last.
3. No outline yet: the sleeper's core, mending with the hammer, the fire for a stick in his hand.
4. The look is the director's to pick: `look.aim_look` 1 pale warm, 2 pale cold, 3 yellow. The sheet is on the home PC: `reports/anim/look-at-1/look_sheet_join.png`.
5. Checked on seed 1 only. The merge with office/build-1 8e9b3cc8d has no clash; it was not compiled or run.

## Waits for a word

- One recipe list: home's lines in `BenchMakes`, `ShovelTool`, `Heater`, `Snowshoes`, once heater-1 is in the trunk.
- The storage box in `IBuildExtraAt`, once build-extras-1 is in the trunk. Its contents are not saved yet.
