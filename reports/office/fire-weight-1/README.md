# FIRE-WEIGHT-1: the fire burns the drawn weight (office Coder, 30 Dec)

Director: "Fire uses the drawn weight. I will fine tune the size later." Nothing tuned.

## The switch and the one weight
- Switch: `haul.one_weight` itself (off). The pack is switched there already; one switch means pack and fire can never disagree.
- ON: `WoodFire.FireKOf` counts a wood piece as thick as it is drawn: the land's wood size (2) x its own look (sticks and kindling 1.6). Pack (`ArmfulSettings.DrawnK` = 1), arms, fire and bodies (`WoodBodies`) read the one weight. Planks and stones as before.
- OFF: today's fire to the bit: WoodHeatSameTests hashes a05d9652 and e36c4469 unchanged. Gate b16f203c4: GREEN, 405 run, 0 failed.
- Tool: `Loop/Editor/FireWeightMeasure.Run -fwOut FILE` (the play world's numbers.csv, drops and land size).

## Numbers, OFF against ON (wind 2 m/s, wet 0.1)
| | OFF | ON |
|---|---|---|
| stick, weight | 0.11 kg | 1.13 kg |
| split log, weight | 2.1 kg | 8.6 kg |
| trunk, weight | 39 kg | 157 kg |
| small start (6 kindling, 6 sticks, a match): all kindling flaming | 7 s | 23 s |
| small start: the flame lasts | 3.4 min | 21 min |
| trunk laid on that start: first flame / all along | 18 s / 64 s | 28 s / 60 s |
| trunk on that start: flames until / glows until | 6.4 / 11.6 min | 40.8 / 43.8 min |
| crash fire's first night (2 hull pieces): wood | 0.83 kg | 3.3 kg |
| crash fire: flames for | 68 % of the night | the whole night |
| a night fed by hand: sticks needed | 2 to 4 | 0 |
| hand torch (a found stick): time in the hand | 4.9 min | 50 min |
| hand torch: blown out at | 11.1 m/s | 11.1 m/s |
| what a match lights | kindling yes, stick and split log too thick | the same |
| the fire's words: the copy goes out with the fire | yes (time) | yes, to the bit |

Warmth felt, C, at 1 m / 2 m:
- small start: OFF 30 s 69.9/69.3, 3 min 64.7/62.7, 5 min 20.6/18.3, 10 min 0/0. ON 3 min 70.0/69.6, 10 min 69.9/69.2, 20 min 68.7/67.3, 30 min 38.2/35.4.
- crash fire: OFF 1 min 67.4/65.7, 5 min 58.4/55.9, 7 min 34.7/31.9, 11 min 9.3/7.7. ON 1 min 69.4/68.2, 7 min 68.5/66.9, 15 min 64.2/62.1.
- No setting names his usual distance from a fire, so both are given.

## Findings (reported, not mended)
1. ON, a lone stick, fully lit, loses its flame at once and only glows (67 min); OFF it flames 8 min.
   WHY: `Fire/WoodFire.cs:478`. A burning segment turns to embers when its own heat back (`selfShare` 0.2 x its flame) plus its neighbours' heat is under the keep need `KeepNeed(FireCm)` = `keepKw` x cm^1.5 (capped at 9 cm) x (1 + `windKeep` x wind).
   For a lone segment, its own heat back against the need, calm / at 2 m/s:
   - stick OFF: self 0.30 kW against need 0.11 / 0.15: keeps its flame.
   - stick ON: self 0.48 kW against need 0.65 / 0.84: loses it.
   - kindling ON: self 0.26 kW against need 0.23 / 0.30: keeps it in calm air only.
   The need grows as cm^1.5 while the heat back grows slower, because a thicker piece burns slower (life cm^1.6).
   The torch is another rule. In the hand it burns a fixed 0.375 g a second of its own weight (`Loop/LoopTorch.cs:346`) and never goes through the keep check, so the heavier stick simply lasts longer.
   From how many pieces the flame holds (touching as drawn, all lit; calm / 2 m/s):
   - sticks OFF: 1 already holds: 9.3 / 7.8 min. 2 or more burn faster together: 3.7 / 3.5 min.
   - sticks ON: 1 does not hold (0 s). From 2 it holds: 24.3 / 22.0 min.
   - kindling ON: 1 holds 3.9 min in calm air only (0 s in wind). From 2: 7.9 / 7.4 min.
2. The fire's words: with OFF the count's copy of the wood goes out at the same moment as the fire, but its last bits differ from the fire's own. That is today's code (WoodFireLast), not this change. No mend.
3. Burn time follows the weight (heat per kg the same): a small start lasts about 6x longer, the torch 10x.
4. With ON, cold whole wood is weighed again at each fire step (`FireThickAgain`, for the switch moving); burning wood keeps what it has. Since 31 Dec a piece is also made with its drawn wood (`MakeOf`), so one cut by the axe, broken in the hand or put straight into the pack never reads the thin weight (OneWeightTests state that law).
5. The one-hand check (LoopInventory, `oneHandMaxKg` 1.5) keeps the old count (`ArmfulSettings.FireKg`, by kind), as OneWeightTests ask: a snow-soaked stick stays a one-hand piece. Everything else reads the drawn weight.
