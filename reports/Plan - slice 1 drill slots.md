# Plan: slice 1, drills as slot machines

Status: **approved 2026-11-30 with changes**: two jackpot sizes, fast pickup with E, and (later the same day) option A+C+D: every drill keeps its own real odds, the GRAND is a progressive pot, and piles grow with the stage.
Part of: `reports/Design - casino factory.md`

**Branch:** `night/v8-casino`, made from v7.5. `main`, v7.4.1 and v7.5 stay untouched.

## The goal (the feeling)
Walking through the drill field should feel like a casino floor. Every drill keeps rolling and clinking, and now and then one hits a jackpot that you hear and see from across the map. It's a small reward, again and again, and a big one sometimes.

## Design

### 1. Every ore is a spin
- **Where:** every time a drill puts out an ore, and every time you hand-mine one, it rolls.
- **Rolls on a hand pick:** doubles and jackpots, so the first minutes feel it too.

| Result | Odds (to start) | What happens |
|---|---|---|
| 1 ore | the rest | an ore cube pops over the drill + a small klink |
| Double | 1 in 12 | 2 ore, two pops (one gold) + a bright two-note klink |
| Jackpot | fixed odds per spin for every drill, tuned so a few drills give about one every 2–4 minutes; more drills means more jackpots | a pile of 8–15 ore at stage 1, +40% per stage |
| **GRAND JACKPOT** | a progressive pot: every spin on the floor adds to it, and any spin can win it at fixed odds (about one every 15–20 minutes with a few drills) | pays the whole pot (starts at 25 ore, often 50+), a bigger column, a longer fanfare, a big kick |
| Charge | 1 in 150 (unchanged) | purple orb, as now |

### 2. The sound of the floor
- **Each drill's own note:** every drill clinks on its own note from a 5-note (pentatonic) scale, so many drills together sound musical, not noisy.
- **No sound spam:** at most a few klinks play at once.

### 3. The jackpot
- **Light:** a column of light (14 m tall) in the ore's colour mixed with gold, with a bright point light.
- **Coins and a kick:** coins burst out and a camera kick lands with it.
- **Sound:** a 2-second coin-shower arpeggio, over the stage chime.
- **Banner:** "JACKPOT! a copper drill spilled 18 ore (hold E to scoop it)".
- **The pile:** a heap of ore cubes on the first free tile next to the drill, with a count over it.

### 4. Hand first: scoop it
- **Too big for automation:** the pile won't fit in the drill's buffer, and inserters can't take from it. You run over and **hold E** to scoop it fast (about 30 ore in 1 s), with rising klinks.
- **Fast pickup everywhere (your change):** holding E also empties drills, belts and chests and takes bars from the engine tray about 3 times faster than before.
- **It waits:** a pile stays until you take it. In slice 2, Gleaners will come for it.

### 5. Hot floor: the engine makes the floor luckier ("master of the engine")
- **What starts it:** a ship heats the floor for 60 s.
- **How lucky it gets:** jackpot odds × (1 + 0.5 per multiplier step above x1 + 0.5 per fire tier), capped at ×4. For example, a x2.5 ship at fire tier 2 gives about 1 in 90 instead of 1 in 250.
- **Bigger piles too:** jackpot piles are a little bigger while it's hot.

### 6. Honest odds
- **Drill window:** clicking a drill shows "Every ore is a spin. Double 1 in 12, JACKPOT (10–25 ore) 1 in 250", plus the hot floor if it's on.
- **HUD strip:** a new strip under the XP strip shows "HOT FLOOR 42s, jackpot 1 in 90, hits 3, 1 pile to scoop", with a bar that runs down.
- **No fakes:** no fake near-misses. A jackpot is a real roll at the odds shown.

### 7. Why more drills mean more jackpots (option A+C+D)
- **No rigging:** each drill keeps its own odds. Lowering them as you build would feel like the house cheating.
- **The GRAND pot:** the HUD shows the pot growing. More drills fill it faster and reach it sooner.
- **Piles keep their value:** pile sizes grow with the stage, so a late jackpot still matters.
- **The flood balances itself:** every pile is scooped by hand, and in slice 2 every jackpot draws attention from the Gleaners.

## How I'll test it
- **The bot** scoops piles when it sees them. I'll run 3 bot runs of 40 minutes and count:
  - spins, doubles and jackpots per run
  - piles left unscooped
  - whether stages still clear at about the same pace as v7.5
- **The targets:**
  - A jackpot about every 2–4 minutes once a few drills are running, more often on a hot floor.
  - No more than 1 jackpot every 30 s, even with many drills, or it stops feeling special.
  - Stage pace no more than ~15% faster than v7.5. Extra ore helps, but it shouldn't break the economy.
- **Screenshots:** a jackpot column, a pile, the drill window and the HUD strip.

## Not in this slice
- **No enemies:** nothing comes for the piles yet (that's slice 2).
- **No roll-crafting:** that's slice 3.
- **No real audio:** the sounds are made in code, like the rest of the graybox.

## Risks and what I'd do
- **Too much ore:** if stages clear much faster, lower the jackpot odds or the pile size.
- **Klinks get tiring:** if many drills are too loud, lower the klink volume or make only doubles audible. You'll need to listen; I can't hear it.
- **Jackpots too rare early:** the first drills come at about 4 minutes, and hand picks roll from minute 0, so a first jackpot by about minute 6–8 is likely but not certain.

## Decision for you
Approve this slice, or change the numbers or the feel.
