# UI-GUN-2: lines for the taller gun block

**CLOSED, 24 December. Both were rejected.** His words: "I like 'today approved' the most. So no to A and B."
The gun block and the separate injector stay as in v4. Do not build anything on this page.

A try. Not picked, so the main `positions.json` is not changed and nobody builds it yet.
From his sketch of 23 December, and his word of 24 December that it can be shorter across.

## Cons
- **A covers 14 % more of the screen than today.** It is narrower but taller.
- **B shows the gun at less than half size.** With six kinds of gun they will be hard to tell apart.
- **The countdown covers the top of the injector** while it counts.
- **Without a gun, the injector stands alone** above an empty corner.
- **The right corner is no longer a mirror** of the left one.
- **The metal in my pictures is a stand-in**, made from Art's injector tile. It is not seen in the game.

## The two widths
| | A, my pick | B, the narrowest |
|---|---|---|
| Width | 219 px, the same as three states | 144 px |
| Against today, 294 px | 75 px less | 150 px less |
| Against his sketch, about 380 px | 160 px less | 235 px less |
| Screen covered, against today with injector and clock | 14 % more | 25 % less |
| Gun picture | 118 px, as today | 51 px |
| Spare magazines | own place, left of the rounds | under the gun |

- **Why A:** it keeps everything he approved at the same size, and still ends 75 px sooner than today.
- **Why not narrower than B:** the rounds glass is 132 px, plus 6 px of frame on each side.

## Art's own narrow version
- Art draws B another way: the injector lies in a flat strip on top, and the gun keeps its full size below it.
- **That is better than my B.** Its con: the injector jumps to the corner when he puts the gun away.

## Lines, the same in both (1920 x 1080)
| Thing | Left | Top | Width | Height |
|---|---|---|---|---|
| Block A | 1701 | 930 | 219 | 150 |
| Block B | 1776 | 930 | 144 | 150 |
| Injector well | 1857 | 936 | 57 | 57 |
| Rounds glass | 1782 | 1011 | 132 | 63 |
| Countdown glass | 1857 | 936 | 57 | 24 |
| A: gun well | 1707 | 936 | 132 | 57 |
| A: spare magazines well | 1707 | 1011 | 57 | 63 |
| B: gun and spare well | 1782 | 936 | 57 | 57 |

- **Top is 930**, the top of the state row. The bar between the two rows is 993 to 1011. The line 1005 of the item bar runs through it.
- **Injector count:** right end 1908, middle 980, size 20. The same size and place as today.
- **Rounds:** right end 1902, middle 1042.5, size 60. The same as today. Three figures fit.
- **Countdown:** inside the injector's well, middle 1885.5 / 948, size 20. The glass is there only while it counts.
- **No gun:** the block goes, and only the injector's own tile stays, 1851 / 930 / 69 x 69. The injector, its count and its countdown do not move.

All of it is in `positions_gun.json`.

## Checked
- Lowest contrast in four lights: red rounds 3.7 (floor 3 for a number this big, today's is 3.1), white rounds 6.6, spare 9.0, injector count 10.8, countdown 11.1.
- **Against the locks:** the gun stays far right. The injector stays above the rounds. No needle dial. Red only for danger.
- **Changed from what he approved,** all from his sketch or needed by it: the block's shape, the countdown inside the injector, the gun above its rounds.

## Pictures
- `1_gun_block_two_widths.png`: today, A, B, no gun, ready, dark, the lines
- `true_size_A.png`, `true_size_B.png`: the whole screen

Made by `tools/ui-mockups/ui_gun_2.py`.
