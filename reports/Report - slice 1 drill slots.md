# Report: slice 1, drills as slot machines

Date: 2026-11-30. Branch `night/v8-casino` (from v7.5). `main`, v7.4.1 and v7.5 are untouched.
Plan: `reports/Plan - slice 1 drill slots.md`.

## What's in
- **Every ore is a spin:** each drill output and each hand pick rolls.
  - The rolls: 1 ore, a double (1 in 12), a jackpot (1 in 300), or a GRAND (1 in 4,000).
  - Each drill clinks on its own note from a 5-note scale, so many drills together stay musical.
- **Real odds (option A):** every drill keeps its own odds, so more drills means more jackpots. Nothing is quietly lowered.
- **The GRAND pot (option C):** every spin adds to a shared pot shown on the HUD (POT 25 → …). A GRAND pays out the whole pot, with a column 2.6 times bigger, 60 coins, a longer fanfare and a big kick. Then the pot resets to 25.
- **Richer veins pay more (option D, your idea):**

| Vein ring | Jackpot pile | Pot fill rate |
|---|---|---|
| starter | 8–15 ore | x1 |
| big ("rich vein") | 11–21 ore | x1.4 |
| far ("deep vein", powered at later stages) | 16–29 ore | x1.96 |

  The big world map (slice 2) will replace the rings with one smooth "richer with distance" rule.
- **Hot floor:** a good ship raises the jackpot and GRAND odds for 60 s, up to 4 times. This is the "master of the engine" link.
- **Hand first:** piles are too big for automation, so you scoop them by hand. Holding E now picks up about 3 times faster everywhere, as you asked.
- **Honest odds:** the drill window shows the pile size for that vein, the jackpot odds, the pot size and its odds. The HUD strip reads "Jackpot 1 in 300 · hits · POT · scoop".

## Bot numbers (3 runs of 40 game minutes at speed x4, before options C and D)

| | Run 1 | Run 2 | Run 3 | v7.5 (one earlier run) |
|---|---|---|---|---|
| Spins | 838 | 2,712 | 3,711 | — |
| Jackpots | 9 | 15 | 27 | — |
| GRAND | 0 | 0 | 2 | — |
| One jackpot every | 4.4 min | 2.7 min | 1.5 min | — |
| Stage 1 cleared | 19.7 min | 15.5 | 13.1 | 10.3 |
| Stage 3 cleared | — | 26.2 | 22.6 | 24.7 |
| Stage 5 cleared | — | — | 35.4 | 37.1 |

- **Jackpot rate:** a few drills give about one jackpot every 2–4 minutes. A big floor gets more, as option A intends.
- **GRAND:** rare, as intended: 2 in the biggest run.
- **Stage pace:**
  - Overall, no faster than v7.5 (run 3 reached stage 5 at 35.4 vs 37.1 minutes), so the extra ore didn't break the economy.
  - **Not explained yet:** stage 1 came later in all 3 runs (13–20 min vs 10.3). Run 1 barely built: its bot kept hand-mining. It may be bot luck (two v7.4.1 runs earlier differed by up to 6 minutes), or the pile trips may be pulling the bot away early. Worth a look before we compare slices.
- **Not bot-tested:** options C and D (pot and vein rings) were checked by hand in the Editor:
  - a deep-vein GRAND paid 56 ore and reset the pot to 25
  - a deep-vein pile came out at 16
  - no console errors

## Screenshots
`GrandEngine/Screenshots/e_jackpots.png` (a GRAND and a regular jackpot) and `e_pot2.png` (pot on the HUD). These stay local and aren't committed, as before.

## What's next
Slice 2 is the big world map. Its plan is in `reports/Plan - slice 2 big world map.md`, waiting for your approval.
