# ART-SIGN-1: three small finds between the stops above the cliff

**A proposal.** Pictures are Blender, not the game. Grey models, with the steel, bark, cloth and crash-field paint we already have.

Each find has one dark upright thing to see from far, and one small thing at its foot to walk to.

1. **Torn wing:** a wing end stuck in the snow, about 3.7 m high. A kit bag lies at its foot.
2. **Crate under a chute:** a parachute caught on a dead tree, about 5 m high. Its crate lies tipped in the snow, still on the lines.
3. **Dead soldier's camp:** a frozen soldier sits behind the torn windbreak he put up, 2 m high. His fire is black. An open ammo case and a kit bag lie beside him.

![sheet](sheet.jpg)

## Cons first

1. **They do not work at night.** None has a light. If the way to the wreck runs into the dark, they will not lead him.
2. **The camp is the weakest from far.** It is only 44 pixels tall at 40 m on a 1080 screen, and a drift or a small rise can hide it. Put it on open ground.
3. **From the side the wing and the camp shrink to less than half** of what the front shows.
4. **The wing looks like the standing wing of the small wreck, look N.** If the director picks N, a player may take the sign for the wreck.
5. **The soldier is the slumped crewman of the crash field,** with his coat on. The player may expect to take the coat. Systems must decide, or I swap in the body without a coat.
6. **What they hold is not my decision.** A crate, a bag and an ammo case all promise something. If they are empty, he learns to walk past them.
7. **The dead tree needs a reason if no trees grow up there.** I did not check the ground at the Level Designer's places.
8. **The black fire has no snow on it yet,** and the chute's cloth stands still.
9. **No far versions, drawn on flat snow, not tried in Unity.**

## My pick for the order

- **The crate first,** on the way to the wreck. It is the loudest and promises something useful.
- **The soldier last,** nearest the wreck. He says what happens to a man who stops too early.
- **The wing** where a third or fourth sign is needed.

## Measured, day fog

A pixel counts when it is 3 or more grey steps off the same still without the sign, on a 1920 x 1080 screen. "Side" is the sign turned 90 degrees.

| Pixels changed | 40 m, front / side | 80 m | 120 m |
|---|---|---|---|
| Wing | 2,413 / 858 | 591 / 214 | 264 / 100 |
| Crate and chute | 3,434 / 1,524 | 821 / 416 | 369 / 207 |
| Camp | 2,563 / 1,058 | 667 / 253 | 294 / 108 |

- At 40 m the crate is 100 pixels tall, the wing 76, the camp 44.
- At 120 m they are still 21 to 28 grey steps darker than what is behind them, but only 15 to 33 pixels tall.
- I did not measure farther than 120 m, or with a hill behind.

## Files

`ArtSource/Props/SmallSigns/v01/`

| File | Triangles, steel, cloth and tree | Snow |
|---|---|---|
| `fbx/Sign_Wing.fbx` | 117 | 98 |
| `fbx/Sign_Chute.fbx` | 507 | 196 |
| `fbx/Sign_Camp.fbx` | 190 | 98 |

- Each has a `COL_` solid shape. The cloth is not solid.
- The bag, soldier, ammo case and campfire are not in the files. `PLACE_` points show where the existing models go.
- `signs.py` builds, `render_signs.py` draws and counts, `sheet_signs.py` makes the sheet.

## Corrections after the Checker's read (24 December)

- **Con 2:** the camp is the lowest of the three, but from the side the wing changes fewer pixels: 858 against 1,058.
- **Con 3:** the crate also shrinks to less than half when it is seen from the side at 40 m.
- **Con 5:** the coat is decided. The director said on 23 December that a dead man's coat can be worn at once, +3. Open is only whether this soldier has one.
- **The windbreak's cloth is not solid in this file,** so it stops no wind in the game.
- **The order fits seed 3 only.** Signs on the way: one on seed 1, none on seed 2, two on seed 3.
- **The campfire was drawn without fog.** Counted again, the camp has 2,562 / 1,056 pixels at 40 m, 667 / 250 at 80 m and 294 / 106 at 120 m. The table above is off by 3 or less.
- **The wing and the camp are replaced** by [ART-SIGN-2](../art-sign-2/ART-SIGN-2.md).
