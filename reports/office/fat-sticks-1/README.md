# FIRE-FAT-STICKS-1: the fat stick burns longer

The director, 29 Dec: "Let the fat stick burn longer." Switch `fire.fat_sticks`, **default OFF** (OFF = the fire as before).
Branch office/one-weight, commits 5268b652e (the switch), 3dafc8851 (save/load tests, sticks per night), 7cf1c7fee (compile mend).

## What it does

With the switch ON, the fire counts sticks and kindling as thick as `drops.stick` and `drops.kindling` draw them (both 1.6 on the trunk):
a stick 3.2 cm instead of 2, a kindling 1.6 cm instead of 1. They hold that much more wood: 1.6 x 1.6 = **2.56 times**.
One number drives the look and the fire. Branches, split logs and trunks never change.

- The thickness is worked out from the piece's kind each time (`WoodPiece.FireCm` = Cm x the row), never stored. So the copies the
  fire makes (saves, the fire-words count, the away fire) cannot lose it.
- Untouched: Cm, R, the drawn size, the bodies and the gaps (`ExtraR`). Touching sticks still touch; only burning and fuel change.
- The match: new row `fire.match_cm` = 2 cm, read only with the switch ON. A match lights wood **thinner than 2 cm**: one fat
  kindling (1.6) yes, one fat stick (3.2) no. OFF keeps the old rule (thicker than 1.5 cm = too thick). No other lighting rule moved.
- With the drops rows at 1, ON changes nothing.

## Throwing the switch, saves

- Cold, whole sticks and kindling take the new fuel at once (`WoodFire.FireThickAgain`, called by the loop when the switch or the
  drops rows change). Pieces already burning, charred or partly burnt keep the wood they have.
- A save holds each piece's wood as it was. Loaded under the other switch: every piece comes back with its saved wood, then cold
  whole sticks and kindling take the fuel of the switch they are loaded under; burning pieces keep theirs; nothing lights by itself.
  Tested both ways (`FireScene/Tests/FatSticksSaveTests.cs`).

## Numbers, OFF against ON (drops rows at 1.6 both ways)

From `Loop/Editor/FatFireMeasure.cs` (default fire settings, step 0.5 s, wet 0.1 unless said).

| | OFF | ON |
|---|---|---|
| Standard pile (4 logs, 3 branches, 2 sticks), calm | 0.66 h, 4.835 kWh | 0.66 h, 4.991 kWh |
| Standard pile, wind 2 m/s | 0.56 h | 0.56 h |
| Small start (6 kindling, 6 sticks, 2 logs), touching | 0.73 h, 2.283 kWh | 0.72 h, 2.834 kWh |
| Four sticks together, dry, calm, all lit: flame / hot | 74 s / 147 s | 158 s / 313 s |
| A match on one kindling / on one stick | lit / too thick | lit / too thick |

**One stick alone, dry, calm, lit along its length: OFF 186 s of flame, ON 239 s of flame.**

The pile's hours do not move (its fuel is mostly logs and branches); its heat grows by the two fat sticks. In the small start the fat
kindling and sticks catch about 3 s later (more wood to heat), the logs 1.5 s later; the fire lasts the same.
Coder 6's table (weights-1) gave 223 s against 473 s for four sticks with the game's own fire settings and a 0.1 s step; this tool
uses the default settings and a 0.5 s step, so its seconds are shorter, but ON is about twice OFF in both.

### Sticks per night

The fire alone: no hull, no shelter, so it says nothing about the hull's shelter. Wind 2 m/s, wet 0.1. A bed of 6 kindling and 2
sticks across, lit at one kindling with a match. Feeding rule: **one more stick laid across the middle whenever the flame falls
below the line, at most one every 20 s**. One night = 600 s (`world.night_min` 10, the game's clock).

| Feed when the flame is below | OFF | ON |
|---|---|---|
| 1.0 kW | 8 sticks | 4 sticks |
| 1.5 kW | 8 sticks | 4 sticks |
| 2.5 kW | 14 sticks | 5 sticks |

The fire lived to dawn every time. The flame did fall to 0 kW at moments (embers only) under every rule, both ways.

### The night at the hull fire (the crash probe, as it is)

`-cw38 -cwFireNight -cwAtHull`, seed 1. The hull fire and its pile are **branches**, which the switch does not touch, so the two
nights match: 4 pile pieces fed both ways, first heat 11.2 kW, at the end 9.1 kW OFF and 8.8 kW ON, felt 12.1 to 18.9 C OFF and
12.2 to 18.9 C ON. The open wind that night ran from 0.5 to 2.0 m/s (mostly 2.0 or 0.5); the probe cannot set it.

### The fire words at nightfall

The words tool (`HudGate.FireSays`) stops at its picture without a screen ("no picture came"), but the words come before that.
At the hull fire, 3 m away, clock 1266 (nightfall at 1200): OFF and ON both say **"Will not last the night"**: 11.0 kW, 0.8 kg,
2 pieces, the count gives 387 s of flame, dawn in 525 s. Same reason as above: the hull fire is branches.

## Where the burnt-out hand-over lives (for ASH-1)

Not moved. `Fire/WoodFire.cs`: `g.S = SegState.Ash; g.Kg = 0f` was line 475 at 20f5a6956 and is line 478 now (same text, same
method; 3 lines added above). `FireScene/WoodFireAway.cs`: only `Cm` became `FireCm` in place (lines 86, 101, 105, 159); line 148 untouched.

## Proof

Own run on 7cf1c7fee: compile green; Fire, FireScene, Loop and Core tests 452 run, 444 passed, 0 failed (8 skipped, as on the trunk); all 8 fat-stick tests passed:
6 fire tests and 2 save tests. The words steps are red only at the picture (above).

Joint gate on 348d20092 (light-off-1 + loot-1 + ice-blue-glow + fat sticks, pushed 29 Dec): the FULL run was GATE GREEN, 810 run, 802 passed, 0 failed, every start, table and dump step green (reports/gate/348d20092.txt). The separate light run (reports/gate/348d20092-light.txt) was red only at PlayFix, which needs a screen; home runs PlayFix.

## Known gaps

- Pieces burning when the switch is thrown keep their old fuel until they are gone.
- A loaded save takes the fuel of the switch at load time for cold whole pieces, not the one it was saved with.
