# WORLD-CW-14: numbers for the crash-site layout (Coder 3, 12-22)

Measured in the game on seeds 1, 2 and 3. The tables show seed 1; the three seeds agree (see the last section). No game value changed. Raw files: reports/world/crash-watcher/facts14_seed1.txt, _seed2, _seed3.

## Gaps first
1. Running costs nothing. He runs 2.92 m/s against 1.85 m/s walking, did not tire in 22 s, and the cold rule does not read running. One hop distance cannot teach both a walker and a runner.
2. The first 45 minutes are nearly free. The air is -2 at 20:00 and -15 by 20:45. A player who leaves at once loses almost nothing on any hop.
3. In the night wind no open fire keeps him warm. From 00:00 he LOSES 1.2 warmth a second standing 1.3 m from the 36 kW log fire. Fire-to-fire hopping ends at midnight; only a sheltered fire refills him.
4. Today's site teaches neither lesson. Every ship piece is within 12 m of a fire, and the longest hop between fires is 28 m, against 55 to 65 m before shivering.
5. Three of the six fires never die (the log fires). That is against "none lasts the night".
6. A fire makes no sound. There is no crackle; only a hiss when snow or wet wood meets hot wood. A dying fire is read by sight only.
7. Embers glow red for 1.2 game hours after they stop warming him. A red glow is not warmth, and nothing tells him.
8. Not tested: relighting a dead fire by carrying a burning piece to it. The rule below is from the fire code and its tests.

## 1. The warmth budget as distance (from a full bar, on snow)
Warmth a second = 0.104 x the felt temperature. Shivering under 45, freezing (danger) under 25, health drains at 0.

| When | Felt in the open | Loss a second | Shivering starts, one way (walk / run) | Arrives in danger, one way | Warmth 0, one way |
|---|---|---|---|---|---|
| 20:00 | about -2 | 0.2 | 500 m / 800 m | - | - |
| 20:45 to 21:30 | -15 to -16.5 | 1.6 to 1.7 | 60 to 65 m / 94 to 103 m | 81 to 89 m / 128 to 140 m | 108 to 118 m / 171 to 187 m |
| 22:00 to 23:30 | -17 to -19 | 1.8 to 2.0 | 52 to 57 m / 81 to 90 m | 70 to 78 m / 111 to 122 m | 94 to 103 m / 148 to 163 m |
| 00:00 to 05:00 (blizzard, wind 4 to 6 m/s) | -28 to -31.5 | 2.9 to 3.3 | 31 to 35 m / 49 to 55 m | 42 to 48 m / 67 to 75 m | 57 to 64 m / 89 to 100 m |

Out and back to the same fire: half of each distance.
Refill at a fire in the evening: +1.7 to +1.8 a second at 1.3 m (felt +17, the cap). From shivering (45) to full in 31 s; from 0 in 56 s. By 23:00 it is +1.4 a second (40 s).
Refill in the blizzard: none at an open fire (see gap 3).

## 2. Lesson 1: the first hop
- Evening, walking: shivering starts 55 to 65 m out; he arrives in danger at 75 to 89 m; the bar is empty at 99 to 118 m. A first hop of 70 to 75 m makes a walker shiver from about 60 m and arrive with about 35 to 40 warmth.
- Evening, running: shivering at 81 to 103 m. A 70 m hop is done running at about 60 warmth, no shiver.
- Night with wind, walking: shivering at 31 to 35 m, danger at 42 to 48 m, empty at 57 to 64 m.

## 3. Lesson 2: each crash fire unfed, as laid today (he wakes at 20:00; one game hour = 50 s of play)
| Fire | Wood | Start | Flames end | Stops warming him | Last glow |
|---|---|---|---|---|---|
| F2 | 6 pieces, 1.2 cm | 16 kW | 21:52 (1.6 min of play) | about 22:30 | 23:46 |
| F3 | 6 pieces, 1.7 cm | 18 kW | 23:14 (2.7 min) | about 23:45 | 01:02 |
| Hull fire | 2 wreck pieces, 1.8 cm | 9 kW | about 23:15 | 23:30 | 03:32 |
| F4 | 6 pieces, 2.1 cm | 20 kW | 00:26 (3.7 min) | 00:00 (the wind) | 02:43 |
| F1 (he wakes 7.6 m from it) | 4 logs 11 cm + 6 | 45 kW | never | 00:00 (the wind) | never |
| F5, F8 | 2 logs 11 cm + 3 | 21 kW | never | 00:00 (the wind) | never |
F6 and F7 are not laid (the hull night keeps logs 30 m from the hull fire).
Alive at dusk: all six and the hull fire. Flaming at midnight: F1, F4, F5, F8.

What sets the order, no value changed: CrashWatchSettings.bigFires (3 log fires, to the morning) and smallOutHours (22, 23.5, 1, 2.5, 4.5: the hour each thin fire's flames end, in fire-point order). The rig picks the wood's thickness from the hour by the burn rule. The Level Designer numbers the fire points in dying order.
The spread asked for (first out 1.5 to 2 game hours after waking, the last about midnight): bigFires 0 and hours from 21.5 to 24. That is wood of 1.1 to 1.9 cm. Measured: 1.2 cm flames 1.9 h, 1.7 cm 3.2 h, 2.1 cm 4.4 h. Thickness alone sets the life; more pieces make a fire wider and hotter, not longer.
One fed piece (wreck wood, 1.8 cm): adds about 4.6 kW and flames 3.3 to 3.8 game hours (about 3 min of play), on any fire.

## 4. A dying and a dead fire, by today's rules
- Flames stand on the burning wood; their height follows the kW.
- Light: reach 3 m + 2.2 x root kW while it flames (F2: 10 m at 11 kW, 8 m at 7.6 kW). When the flames end it turns ember-red and shrinks: 5.4 m, 4.1 m, 3.1 m, 2.4 m, then none.
- Smoke: faint puffs that follow the flame height; almost none without flames.
- Sound: none.
- Embers warm him for about 40 game minutes after the flames end (+1.0 a second at 10 minutes, +0.1 at 40), then he loses warmth beside them while they still glow for 1.2 game hours.
- Relight: one fresh piece laid on flames or hot embers always catches (30 s at the latest on embers; a gale can stop it). On ash nothing catches: a dead fire stays dead.
- A dead fire: black wood and ash, no light, no smoke.

## 5. Today's CrashSite_v02 against the budget (seed 1)
| Ship piece | Nearest fire | From the wake fire F1 | From the hull fire |
|---|---|---|---|
| Engine stub | 2.8 m (F2) | 9.7 m | 34 m |
| Wing stub | 3.8 m (F2) | 9.6 m | 33 m |
| Hull, middle | 8.1 m (F2) | 9.9 m | 30 m |
| Bench point | 9.1 m (F1) | 9.1 m | 29 m |
| Loot, middle | 10.7 m (F2) | 13.8 m | 26 m |
| Engine nacelle | 2.8 m (F3) | 20 m | 57 m |
| Wing piece | 11.9 m (F4) | 22 m | 38 m |
| Hull, tail | 7.4 m (F5) | 37 m | 71 m |
| Loot, tail | 11.5 m (F5) | 41 m | 75 m |
| Hull, nose | 2.8 m (hull fire) | 41 m | 2.8 m |
| Loot, nose | 6.2 m (hull fire) | 44 m | 6.2 m |
All 48 loose debris pieces are within 18.2 m of a fire.
Fires apart: F1 to F2 10 m, F3 18 m, F4 23 m, F5 32 m, F8 58 m, the hull fire 38 m. F5 to F8 28 m.
Everything except the far log points is inside the evening budget from the wake fire alone; nothing needs a second fire.

## 6. Waking at +18 beside a lit fire
- He wakes 7.6 m from a 45 kW log fire, felt +16.6: +1.7 warmth a second, a full bar in under a minute.
- That fire burns all night. Until midnight the wake spot is as good a base as the hull (+1.0 to +1.7 a second).
- From 00:00 the wake spot loses 0.9 to 2.0 a second; the hull place with an unfed fire loses about the same. Only a fed fire in the hull's shelter holds.
- So the warm start costs no tension by itself. The tension goes because the fire he wakes by never dies and every hop is short.

## 7. The three seeds side by side
| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Walking / running, m/s | 1.85 / 2.92 | 1.61 / 2.98 | 1.67 / 2.61 |
| Evening, shivering starts one way, walking | 52 to 65 m | 42 to 51 m | 47 to 57 m |
| Blizzard felt | -28 to -31.5 | -30.5 to -34 | -28.5 to -32 |
| Blizzard, shivering starts one way, walking | 31 to 35 m | 25 to 28 m | 28 to 31 m |
| Blizzard, bar empty one way, walking / running | 57 to 64 / 89 to 100 m | 46 to 51 / 84 to 94 m | 50 to 56 / 79 to 88 m |
| F2 flames end | 21:52 | 21:59 | 21:58 |
| F3 flames end | 23:14 | 23:14 | 23:03 |
| F4 flames end | 00:26 | 00:37 | 00:21 |
| Hull fire stops glowing | 03:32 | 04:27 | 03:16 |
The speed changes with the slope and the snow he crosses (seed 2 walked downhill in deep snow, seed 3 ran slightly uphill). Use 1.6 to 1.85 m/s walking and 2.6 to 3.0 running.
The site is the same model on every seed: the piece-to-fire distances differ by under 1 m. On seed 2 the far log fire F8 lost its flames at 00:10 in the wind and only glowed after.
For a hop that works on all three seeds, take the short end: evening shivering from about 45 m walking, blizzard from about 25 m.
