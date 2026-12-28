# ART-MAST-2: make the mast call by day

**Proposals. The director picks.** Everything here builds on look B of ART-MAST-1, and that mast is not changed. All pictures are Blender, not the game.

- **Tall:** the same mast on a new, wider lattice stage. 16 m instead of 10 m.
- **Cloth:** the 10 m mast with a dark, torn tarpaulin on a stay cable, about 6 m wide.
- **Tall + cloth:** both together. The Lead did not ask for this one. I added it because each alone was still small.
- **Trail:** dark bent wreck plates on the snow, one about every 30 m, from the crash side to the hand way.

![looks](looks.jpg)

**Corrected 24 Dec, after the Checker's test:**

- **The far files fail at 210 m when seen from the sides.** I had measured one side. By the Checker's test tall + cloth holds from 260 m, today's mast from 320 m, and the tall mast at 400 m but not at 320 m. My own later ring gives 270 m for tall + cloth. ART-MAST-3 has a better far file.
- **"Five times as much" is summed darkness.** Counted in changed pixels it is 3.8 times (445 against 118).
- **The lamp still shows today's mast,** not tall + cloth.

## Cons first

1. **No way makes the mast shout.** Even tall + cloth is 38 pixels tall on a 1080 screen at 300 m, and about 21 grey steps darker than the sky. He will see it if he looks along the cliff's top. It will not pull his eye from the side of the screen.
2. **At 400 m tall + cloth is 29 pixels tall and 16 steps darker.** That is a little more than today's mast at 300 m.
3. **The trail does not reach far.** In the 300 m still I count five plates out of ten, and the last two are barely there. The fog and the flat view hide the rest. It works as "next piece, next piece" while he walks, not as a sign from the crash.
4. **The trail does nothing for the mast itself.** The mast is the same small tick in those stills.
5. **He may search every plate for loot.** The trail can also mix with the crash field. This is the Level Designer's warning too.
6. **The cloth can look like a sail or half a tent.** That may be good, because it looks like somebody hung it. It is still a new story detail for the director to accept.
7. **The cloth stands still.** A hanging cloth that never moves will look wrong up close in wind. The Coder would need to sway it.
8. **The cloth was drawn side-on to the crash, its best view.** Turned by up to 45 degrees it keeps 399 to 445 pixels at 300 m. From its end it keeps 239. The Level Designer has to turn the mast.
9. **Bare dark rock behind the mast would still hide it.** I drew a snow hill behind it, and there it stays readable. I did not draw rock.
10. **The new stay cables, the cloth and the trail plates have no solid shape yet.** I did not test climbing or standing on the mast.
11. **Not tried in Unity.**

## My pick

Tall + cloth. It changes 3.8 times as many pixels as today's mast, at both distances. Darkness added up, it is about five times. The tall mast alone and the cloth alone each give about twice.

I would leave the trail out for now. If the walk to the cliff feels empty in play, add three or four plates then.

## Measured

Each still is compared with the same still without a mast. A pixel counts when it is 3 or more grey steps off, out of 255. Script: `ArtSource/Props/CrashMast/v02/count_mast.py`.

| | Today | Tall | Cloth | Tall + cloth |
|---|---|---|---|---|
| Height × width, 300 m, pixels | 24 × 12 | 38 × 19 | 24 × 24 | 38 × 34 |
| Pixels changed, 300 m | 118 | 230 | 211 | 445 |
| Average darker, 300 m | 16 | 17 | 19 | 21 |
| Height × width, 400 m, pixels | 18 × 9 | 29 × 14 | 18 × 18 | 29 × 22 |
| Pixels changed, 400 m | 68 | 134 | 127 | 260 |
| Average darker, 400 m | 12 | 13 | 14 | 16 |
| Pixels changed, snow hill behind, 346 m | 94 | 188 | 173 | 361 |
| Triangles, near (snow foot 96 more) | 772 | 1,066 | 954 | 1,248 |
| Triangles, far | 156 | 272 | 232 | 348 |

Whole screens, today beside tall + cloth:

![whole](whole.jpg)

The trail:

![trail](trail.jpg)

## The far version

All four have one. The table is from one side only. See the correction at the top for the swap distances.

| Worst patch, grey steps (limit 3) | Today | Tall | Cloth | Tall + cloth |
|---|---|---|---|---|
| 210 m | 2.6 | 2.8 | 1.0 | 2.2 |
| 150 m | 3.7 | 6.2 | 1.5 | 2.8 |

- I measured one viewing side only, with the cliff's foot 25 m above the crash.
- The far file has no snow foot. Keep the near one's snow foot, or let the cliff's edge hide it.

![far](far.jpg)

## The lamp, and the old far light on a pole

The old light is a thin pole with a box. It stands 150 to 250 m out, shows only at night, and blinks slowly in a warm colour like a fire.

My proposal for the mast's lamp:

- **One light, not two.** The old pole goes and the mast takes over its job. Two warm slow blinks would tell him two places are "it".
- **It keeps the slow blink.** The Level Designer's rule is: a slow blink means people were here.
- **Its colour is a dull amber, more yellow than a fire.** It should not be read as a fire, and not as the Watcher's white.
- **It is on by day too, but weak.** The still below shows a glow of about 3 m. Even that small, it is the only coloured thing in the picture.
- **A blizzard hides it.** The old light ignores the weather.
- **If the old pole must stay,** keep it night-only and low, and make it steady and broken-looking, so only the mast blinks.

The glow in the still is my guess. It uses the warm colour of ART-MAST-1, not the new amber.

![lamp](lamp.jpg)

## Files

`ArtSource/Props/CrashMast/v02/`

- `fbx/Crash_Mast_B_T`, `_C` and `_TC`: steel, snow foot, `COL_` solid shape and `LIGHT_` point. Each has a `_Far` file, and so does today's `Crash_Mast_B`.
- `fbx/Crash_Trail_Plate_1` to `_3`: 92 to 116 triangles each.
- `tex/Tarp_Dark_128.png`: 128 pixels for 2 m, made from a free fabric photo already in the project.
- `mast2.py` builds, `render_mast2.py` draws, `count_mast.py` counts, `sheet_mast2.py` makes the sheets, `tarp.py` makes the cloth picture.
