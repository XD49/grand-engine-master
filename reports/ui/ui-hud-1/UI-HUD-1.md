# UI-HUD-1: gun, ammo and injectors, bottom right

Director, 12-23: only the heater stays on his body, and the right side shows the gun, the ammo and the injectors. This replaces the ammo lines on the magazines (2A) and the injector tubes on his arm. His second change the same day: the gun at the far right, the injector on top of it, and its countdown above that. Corrected on 12-23 after the check in `reports/qa/ui-hud-1/CHECK.md`.

**Built so far:** the injector square, in the playground on Coder 6's branch (`bf2bfdd03`, FOOD-1), off by default. **Not built:** the gun plate, the 1 s of use, the knocked-down red, the grey on a wall, and the healing plus. Checked against locks: only the old Engine HUD rows are near this, and none covers it.

## Cons

- The corner is taller: 180 px, and 208 while he waits. Side by side it was 104.
- With the gun away, the injector square stands alone over an empty corner.
- The corner is far from the aim point. In a fight he can miss the red number.
- The gun block is on screen all the time he holds a gun.
- The spare count is whole magazines. A reload throws away the rounds left in the old one, and nothing shows that.
- Four plain numbers stand near each other: rounds, spares, injectors, seconds.
- With everything on, six things stand along the bottom of the screen.
- The healing plus is small. In a fight he can miss it.
- His second gun is not shown. He sees it only on his body.
- It looks like most shooters. That is the choice for now.

## The injector wait: I agree with the move

- How many he has, and when he can use one, are one question. They belong in one square.
- The left row is then only about his state: fed, heated, sheltered.
- The con: when he is hurt, his life is bottom left and the cure is bottom right.

## Pictures

- [1_gun_block.png](1_gun_block.png): true size in four lights, every state, six guns, sizes and heights
- [2_whole_screen.png](2_whole_screen.png): everything on, the distance to the aim point, only the gun, and the rifle away

## Place and size

All sizes are px at 1920 x 1080, and scale with the screen height. Measure from the right and bottom edges, so a wide screen works.

| Part | Value |
|---|---|
| Gun plate | left 1568, top 936, 312 x 104, corner radius 4 |
| Injector square | left 1816, top 860, 64 x 64, corner radius 4. Its right side is level with the plate's, 12 above it |
| Gap to the screen | 40 right and 40 bottom |
| Gun picture | 150 x 45, at 14, 11 inside the plate |
| Big number, rounds in the gun | 64 px, right side 16 from the plate's edge, middle 50 down |
| Magazine or round glyph | 28 x 30, at 16, 62 inside the plate |
| Spare number | 30 px, 52 from the plate's left, middle 78 down |
| Reload bar | 118 x 6, at 178, 88 inside the plate |
| Injector count | 24 px, right side 7 from the square's edge, middle 47 down |
| Injector wait | 22 px, centred above the square, middle at y 843, written `0:09` |
| **Whole stack** | **208 high with the wait, 180 without.** Top at y 832 or 860 |

The numbers are right-aligned, so three digits (a machine gun) fit without moving anything.

**Does it climb into the play area? No.**

- With the wait showing, its top is at 77 % of the screen height. It stays in the lowest quarter.
- From the aim point it starts 608 to the right and 292 down.
- It is 80 higher than the state row on the left, which starts at 912.
- Only the small square and its number are that high. The wide plate is as low as before.
- Checked on stills at 16:9. Not checked in play, or against an enemy coming in from the right.

## Colours

| Part | Value |
|---|---|
| Plate | 14, 16, 19 at 86 %, edge 1 px 96, 104, 114 at 80 % |
| Gun and glyphs | 190, 208, 224 |
| Numbers | 228, 234, 240 |
| Low, empty, no spares | 226, 70, 56 |
| Reloading, waiting, none | 112, 120, 130 |
| Text outline | 2 px, near black, 85 %, slightly soft |
| Dark night | all but the red at 80 % brightness |

Orange is not used here. Keeping it for heat is my proposal; the director has not answered it. Type: B612 Bold, as a stand-in.

## When it shows

| Moment | Gun plate | Injector square |
|---|---|---|
| A gun in his hands, aiming or not | yes | yes |
| Axe or a tool in hand | no | only if hurt or waiting |
| Climbing, gun on his back | no | only if hurt or waiting |
| Unhurt, nothing in hand | no | no |
| Inventory open | as before it opened | as before it opened |

- "Hurt" means the life bar is showing.
- The gun plate comes at once when he takes a gun, and fades in 0.3 s when he puts it away.
- Aiming changes nothing. A block that comes only while aiming would hide the count when he decides whether to fight.
- The injector square keeps its place when the gun plate is gone, so it never jumps when he takes the gun.
- The climb stamina line stays as built, beside him. It never meets the gun plate.

## Ammo states

| State | What shows |
|---|---|
| Normal | white number |
| Low | red number, no blink. The dry tick in the sound stays |
| Empty | red 0 |
| Reloading | the old number goes grey, and the bar fills over the gun's reload time (2.0 s for the rifle) |
| Reloaded | the new number, white. The spare count drops by one at this moment |
| No spares | the small glyph and its 0 are red. The big number keeps its own colour |
| Ammo test off ("endless") | hide the spare line |

**Low, for each gun:** one number per gun, in its settings.

| Gun | In the gun | Low at | Spares count |
|---|---|---|---|
| Rifle | 45, built | 10, built | magazines |
| Pistol | 14, built | 3, my start | magazines |
| Launcher | 1, built | never, only empty | shells |
| Shotgun, sniper, machine gun | not decided | about a fifth, my start | shells for the shotgun, magazines for the others |

The shotgun, sniper and machine gun numbers in the picture are examples.

## Injector states

| State | What shows |
|---|---|
| Ready | pale tube, and the count, 1 or 2 |
| 1. He uses one, 1 s | the square fills from the bottom. The count does not change yet |
| 2. It works, 2.5 s | the square drains. The count drops by one and the wait starts at 0:15 |
| Knocked down during the 1 s | the fill stops and turns red for 0.4 s, then goes. The count is the same and there is no wait, so he can try again at once |
| On a wall | grey tube, no seconds: he cannot use one there |
| 3. Waiting | grey tube, count, and the seconds above it |
| None left | grey tube, grey 0, no seconds |

- He carries 2 at most, so the count is 1 or 0 during a wait, unless he picks one up.
- A normal hurt does not stop the 1 s. Only a knock-down does, or a climb or dive.
- Fill and drain are the same pale colour. The direction and the count tell them apart.
- The 0.4 s is my start.

None left is grey, not red: it is not a danger until he is hurt, and then the life bar is already red.

## Healing, or waiting after a hurt

SYS-FOOD-2 asks for this, and the first version did not show it. It is a small plus beside the life bar.

| State | The plus |
|---|---|
| Fire or food heals him now | white |
| Just hurt, and fire or food would heal him: 5 s | only its outline, grey |
| Nothing would heal him here | no plus |

- 24 x 24, left 410, top 1016, level with the life bar. `glyph_heal.png`.
- It shows only while the life bar shows.
- No number: 5 s is short, and there are four numbers already.
- It does not say how fast he heals.
- The injector has its own square, so it does not light the plus.
- **For the coder:** white when `WarmHeal + FoodHeal` is above 0. Outline when `HurtWait` is above 0 and either would heal him without it.

## On his body

- **Stays:** the heater ring, for warmth.
- **Gone:** lines on the magazines, a round line on the rifle, injector tubes, the meal line.

## For the coder

- This replaces `RifleCounter` in `LoopGun.cs`: the words RELOADING and EMPTY, the `45 / 45`, "3 spare magazines", and the orange for the last rounds.
- `Mag`, `rifleLowAt`, `RifleMags`, `Mags`, `Shells`, `Reloading` and `ReloadS` already hold what the gun plate needs.
- The injector square is built in `Food/FoodHud.cs`. `InjectShare` already holds the 1 s. `BrokenOff` says when it stopped, but it also fires for eating, so check which one it was.
- The other temporary line at the bottom right (the pack's own) must move or go. It sits under this block.

## What is real and what is drawn

- **Real:** the places and his body are game stills. The rifle, pistol and launcher ammo numbers are from the code.
- **Put together by me:** his body and Art's heater pack in the scenes, and the rifle at the side of the pack in the climb.
- **Drawn by me:** every glyph, plate and number. The life bar and the stamina line are my copies of the built ones.
- **The gun shapes are mine.** They must be redrawn when the real guns exist.
- **The item bar is the built one:** 10 places in the middle, copied from `LoopInventory.cs`.
- **Not tested:** nothing was seen in motion. Whether the red is noticed in a fight needs a play.

## Files

- White on clear, 600 x 180: `gun_rifle.png`, `gun_pistol.png`, `gun_shotgun.png`, `gun_sniper.png`, `gun_machine_gun.png`, `gun_launcher.png`
- White on clear, 112 x 120: `ammo_magazine.png`, `ammo_round.png`
- White on clear, 256 x 256, covers the whole square: `glyph_injector.png`
- White on clear, 96 x 96: `glyph_heal.png`
- Script: `tools/ui-mockups/ui_hud_1.py`
