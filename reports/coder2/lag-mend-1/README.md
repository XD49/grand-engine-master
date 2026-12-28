# LAG-MEND-1: B (wind check only where it is used) and C (quick look-up), laptop, 28 Dec 2026

Branch survival/lag-mend-1, from survival/sleeper-1 7e0de4f54. Both switches are in WoodFireSettings (Fire/WoodFire.cs) and ON since the Lead's word of 28 Dec: `windNearHeat` (B), `quickLookup` (C). In the scene: the WoodFireRig object, Fire. Off = exactly as before.

## Weak points first
- C has no night of its own on this page: it only acts in the live game, and two live plays never run alike. It asks the same question of a set made from the same list at that moment; a test shows the set holds the same pieces.
- The night for B is burnt on copies of the wood of a real play (about 1,170 pieces after the walk north), side by side. SET BY THE TEST: wind, its turns, a wall, one log every 15 s, snowfall. The copies do not melt snow and do not roll.
- The moment a single piece burns away was not timed. Heat and wood weight were compared once a second and are the same, and the same pieces are left at the end.
- 2 of 187 fire tests fail. Both failed the same way in earlier runs: the crib of seed 1 (log 16 at 3.4 min) and the cost of a burning stand (0.33 ms against 0.2; it passes on some runs).
- Frame times have the profiler off, 4 s each, four times each way, the order turned round. They move by several ms from one reading to the next.
- The frame is still 37 to 40 ms. Most of it is not these two.

## What the wind check does to a piece
It gives each piece the wind at its place. That wind changes how it burns, cools, takes heat, catches and is blown out. It never moves wood; nothing in the game's wood is moved by wind.
Pieces that lose the check: cold in every part, no heat left in them, and nothing burning or glowing inside the reach of the fire's heat. For them the wind was worked out and then not used. A held piece never had the check. The moment something hot comes in reach, the piece is asked for in the same step, so nothing had to be spread over frames.

## Same night, B off and on (600 s, run 2)
| wind | pieces ever hot (the 44 to 67 already burning at the start included), off / on | heat, off / on | wood left, off / on | difference | pieces asked a step | worst step |
|---|---|---|---|---|---|---|
| 2 m/s, steady | 101 / 101 | 36.745 / 36.745 MJ | 123.5006 / 123.5006 kg | none | 1,151 -> 48 | 172 -> 24 ms |
| 6 m/s, six turns, a wall | 93 / 93 | 29.496 / 29.496 MJ | 123.0477 / 123.0477 kg | none | 1,139 -> 34 | 169 -> 21 ms |
| 11 m/s, six turns, a wall | 60 / 60 | 16.464 / 16.464 MJ | 127.1281 / 127.1281 kg | none | 1,136 -> 26 | 165 -> 19 ms |

"None": every piece caught at the same 0.1 s, none went cold in either, heat 0.0000 kW and wood 0.00000 kg apart at every second.
The control (B off, its wind answers asked 1 s later) does differ: up to 2 pieces caught at most 0.4 s apart, up to 7.5 kW for a moment. So the comparison does see a small change.
The exact test (every part of every piece, every step, 2, 6 and 12 m/s) also finds no difference.
The feared shift of the 2 s wind memory did not show in any of the six nights (three in run 1, three in run 2).

## Frame times, ms (run 2, after the walk north; mean / average of the worst frames)
| | off | C | B | C and B |
|---|---|---|---|---|
| hull | 47.0 / 157 | 38.8 / 165 | 45.2 / 68 | **37.1 / 62** |
| F3 | 48.5 / 175 | 41.0 / 177 | 47.1 / 77 | **39.6 / 66** |

C takes about 8 ms off every frame. B takes about 2 ms off the mean and more than half off the worst frames. B also halves the memory made each frame (hull 1,626 -> 868 KB).
Run 1 had a looser reach test for B (220 pieces asked in place of about 85); its nights show no difference either.

## The two further places (the Lead's grant, 28 Dec)
`WoodFireRig.ShowWood` and `WoodDryView.Show` now ask through one helper, `WoodFire.NotThere`, behind the same switch. The test takes 309 pieces away over 200 rounds: the same pieces, in the same order, by set and by list.
In the play build the wood is drawn in one batch, and there both lists are empty: no search was made there before either, so expect no gain in his play. It helps only with that drawing switched off.
All fire tests with both on: 186 of 188 pass; the two that fail are the same old ones.

## Start check of 7e0de4f54
No frame over 204 ms after the picture (308 on 9b6482daa). Black 42.2 s on the first start, 38.2 s after Alt+R; the 20 s safety did not fire. Correction to LAG-1: the 4 s frames were already behind the black on 9b6482daa in this run.

Files: facts/. Tools: LagProbe `-lagRounds 1 -lagMend -lagPair`, StartProbe.
