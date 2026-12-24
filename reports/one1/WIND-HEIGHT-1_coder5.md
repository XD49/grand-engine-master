# WIND-HEIGHT-1: the wind grows with height, clothes keep some of it out

Coder 5, 12-24. Branch `survival/one-1`. Gate: `LoopTools.WindHeightGate` (crash world, real keys, windowed). Snow tests: 47 of 47 pass, with the new test `WindHeight1ExtraWindAndClothes`.

## Red lines and gaps first

1. **RED, named "reading a frame behind".** In each walk of about 9,000 frames, 1 to 8 frames have the wind at him up to 0.09 m/s off the rule (limit in the gate 0.1 on the sum of two readings). They fall where he steps up fast or the weather's wind is moving. All other frames match. Three of four walks are red by this line only; the made-clothes walk is clean.
2. **NAMED, not this rule: the weather gave a wind under zero.** For 146 frames (about 5 s) in the first walk the weather's own wind read about -14 m/s. His reading stayed above zero. The Checker found the cause in the code: at dusk the night scene (`NightScene.cs:178`) takes off the blizzard's whole 15 m/s at once while the weather (`Felt.cs:78-83`) still blends up from 0.5. It also reaches the burning wood (`WoodFireRig.cs:265`). It is older than this job. The Lead decides who repairs it.
3. **Made clothes and the flight suit do not exist as items.** The rule is there with a switch (`SnowRig.Worn`). Nothing in the game sets it. The director sees no change until an item sets it.
4. **The clothes' warmth (+3, +6, +9) is not in the gate's readings.** The frozen-dead rule sets that number every frame and held it at 0 here. The gate proves only the wind part.
5. **He walked only to 40 to 42 m by keys.** The way up no steeper than 27 deg ends at 48 m. For the flat part the gate set him on ground at 78 m and held him there.
6. **The extra wind reaches every walker**, enemies too. The clothes' part is the player's only.
7. **"Height above the crash" is height above the world's cold floor** (17.3 m here). The crash stands 0.3 m above it.
8. The bot was blocked 8 to 14 times a walk and set 4 m on by the gate each time.
9. The Snow files are shared files. I changed `SnowTestSettings.cs`, `Felt.cs`, `SnowRig.cs` and the Snow tests.

## What the director would see

Today nothing changes for him below 20 m. Above it the wind on the HUD grows as he climbs: +0.5 m/s at 30 m, +1.0 at 40 m, +1.5 from 50 m up. With no made clothes in the game the cold up there is simply harder. Once an item sets made clothes or the suit, the HUD shows "wind kept out +N" and feels-like stays near the air's own cold while the wind is under 2 m/s (made) or 4 m/s (suit).

Stills: `reports/loop/windheight_made_clothes_top.png`, `windheight_suit_top.png`. Read them with care: the gate had set him at 78 m (he did not walk there), the rule used 4.7 m/s at him, and the HUD on the still shows 3 m/s because the HUD shows an average over the last seconds.

## The numbers from the gate (weather wind 6 m/s, shelter on the slope about 0.7)

| Height above the cold floor | Extra wind | Open wind | At him |
|---|---|---|---|
| 0 to 20 m | +0.00 | 6.0 to 6.4 | 3.1 to 3.7 |
| 25 m | +0.22 | 6.7 | 2.8 |
| 30 m | +0.5 | 7.1 | 2.9 |
| 35 m | +0.75 | 7.4 | 2.8 |
| 40 m | +1.02 | 7.8 | 2.9 |
| 78 m (set there) | +1.50 | 9.0 | 4.7 |

| Clothes | At 2.9 m/s on the slope (30 to 40 m) | At 78 m, 4.7 m/s | Coldest feels-like |
|---|---|---|---|
| None | wind chill -6.5, nothing kept out | whole | -27.6 |
| The coat | wind chill -6.5, nothing kept out | whole | -27.5 |
| Made clothes (2 m/s) | kept out +0.6 to +0.9, wind chill left -5.6 to -5.9 | kept out 0 | -27.5 |
| The flight suit (4 m/s) | all kept out, +6.4 to +6.6 | kept out +3.0 | -24.5 |

Corrected after the Checker's note: the first table gave "+4.7" for made clothes. That was the most kept out anywhere on the walk, at a moment of weaker wind, not the value at 2.8 m/s. By the rule, made clothes at 2.8 to 2.9 m/s let 80 to 90% of the chill through.

On every frame the wind chill, what the clothes keep out and feels-like add up (0 frames off in all four walks).

## Live settings (`SnowTestSettings.felt`)

`windUpFromM` 20, `windUpPerM` 0.05, `windUpMaxMs` 1.5, `keepMadeMs` 2, `keepSuitMs` 4, `keepOverMs` 1 (the wind above the limit over which the clothes stop helping).

## Files

`Snow/SnowTestSettings.cs`, `Snow/Felt.cs`, `Snow/SnowRig.cs`, `Snow/Tests/SnowTests.cs`, `Loop/Editor/WindHeightGate.cs` (new).

## The gate's own lines

`reports/one1/WIND-HEIGHT-1_gate_lines.txt` (run h3, 12-24).
