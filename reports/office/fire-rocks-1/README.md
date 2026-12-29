# FIRE-ROCKS-1: cobbles round a campfire

Home's ORDER 8 (mail 20261228-191343, changed in 192943, 194049 and 210043; the rock settled on 29 Dec: it is the cobble). Office Coder, branch `office/fire-rocks-2`.
Switch `fire.rocks`, **off** by default. With it off nothing below happens, and no wood, fire or cold number moves.

## What he does

1. He takes a cobble with **F** into the pack and sets one down with **Q**, as today (`LoopInventory.PutStone`). No new keys.
2. He puts a few round the fire. Each cobble within reach of a burning piece makes that piece burn longer. He sees the fire last longer; there is no new readout.

## The rock

- **The rock is the cobble**, the item `cobble` already on the trunk (`Items/ItemTable.cs`, 2 kg, stack 50, its own look). No second rock item, no new art. (A first build used Coder 6's "rock" piece from haul-weight-1; it was dropped and never pushed.)
- **It is solid to wood.** The wood has its own physics (FIRE2-REST, `WoodBodies`). With the switch on, each cobble lying near him is given a still box of its size there, so a log that rolls or creeps into it stops against it.

## Where cobbles come from

- Today cobbles lie only on river gravel and a few at camp. Cobbles all over the dead forest are **not built**.
- **A stand-in:** with the switch on, `fire.rocks_at_start` loose cobbles are laid near where he starts (`ItemsRig.SetByHand`). If the world then moves him to its start within the first minute, they are laid there once instead, unless one was already taken.

## How the cobbles are counted

- For each burning piece, count the cobbles within `fire.rock_reach_m` (1.5 m, flat) of that piece's middle, up to `fire.rocks_most` (8).
- That piece burns away `1 + fire.rock_lasts_each × count` times slower (+5 % burn time per cobble). Only the burning away slows, the same part `fire.wood_lasts_x` slows; heat, catching, drying and spread are unchanged.
- 0 cobbles: as today. 8: +40 %. A 9th adds nothing. A cobble at 1.49 m counts; one at 1.51 m does not.
- While the page is away (FIRE-AWAY-1), each piece keeps the count it last had.

## The new rows

In the fire area's own rows file (`FireScene/FireSceneSheetRows.cs`), added the new way, and added to `numbers.csv`:
`fire.rock_lasts_each`, `fire.rock_reach_m`, `fire.rocks_most`, `fire.rocks_at_start`.

## Checks

| Check | Proves |
|---|---|
| sheet dump, switch off, before and after | every existing row reads the same (the SHEET-READER-1 compare) |
| plain start and seed-1 start, switch off | today's play |
| ON: a log going down a slope, at 25 and 35 degrees | stops against a cobble 45 cm below; without it the log goes on past (the log starts to roll between 20 and 22.5 degrees, swept 29 Dec) |
| ON: the same log at 20 degrees | does not roll: it stays put alone and with the cobble, so the cobble changes nothing there |
| ON: the count | 0, 1, 8 and 9 cobbles; 1.49 m counts, 1.51 m does not |
| ON: a burning piece with cobbles | burns longer by the count's share, within 1 %: that 1 % covers float rounding only (one 0.1 s step burns about 0.08 g off a log of about 2 kg, so the kilos before minus after keep 3 to 4 digits); switch off: the same to the last bit |
| `fire.log_turn` | stays off in every check |
