# Report: night of 2026-11-30 (v7.4.1, then v7.5)

Both builds are **private, unreviewed prereleases**. `main` is still v7.4, the last version we made together.

| Build | Branch | What it is |
|---|---|---|
| graybox-v7.4.1-night | `polish/v7.4.1` | Polish only. Details: `reports/Report - v7.4.1 polish.md` |
| graybox-v7.5-night | `night/v7.5` (built on v7.4.1) | Lab, Engine XP + run tree, Relics |

## v7.5: what's new

### 1. Lab (Factorio-style research automation)
- **What it is:** a new building, unlocked by the research node "Labs" (needs Inserters). It is hand-crafted from 3 gears, 2 copper bars and 2 iron bars.
- **Speed:** every powered lab speeds research up by 50%, up to 10 labs. A second node, "Lab speed I", raises that to 75% per lab.
- **Feeding:** labs hold research parts. Research takes parts **from labs first, then from what you carry**, so an inserter line that feeds a lab automates research. Inserters can also pass parts lab to lab, as in Factorio.
- **Window:** click a lab to open it. It shows the speed, what the next research needs, and its stock. You can put parts in from your carry.
- **Tech tree header:** shows the research speed.

### 2. Engine XP and the run tree (press G)
- **XP and levels:** every smelted bar gives the engine 1 XP. An XP strip under the ENGINE panel shows the level and the XP bar. Each level brings a big pop, a sound, a shake, a fire burst and **1 engine point**.
- **XP curve:** each level needs 35% more XP than the last (25, 34, 46, 62...). That's about level 11 after 2,000 bars.
- **Opening the tree:** press **G**, click the XP strip, or use the button in the engine window. It has 3 branches, 10 nodes, and resets when the run ends.

| Branch | Nodes (in order) |
|---|---|
| **Forge** (more bars) | Deep hopper: +1 queue · Quick crucible: smelting +25% · Banked coals: HOT bonus +30% · **White heat**: 4th fire tier at 8 perfect, +90% bars (needs a relic) |
| **Furnace** (the shift) | Wide throat: perfect zone 1/2 of the window instead of 1/3 · Second wind: one short shift per burn keeps the streak · Ember trap: perfect in the red +1 ember |
| **Heart** (survive the push) | Thick walls: +25 max integrity · Blast baffles: meltdown blast -30% · Cool head: +4 heat of grace |

- **Honest tell:** the gold perfect zone on the shift gauge is drawn from the real rule, so it gets wider when you take Wide throat.

### 3. Cores and Relics (kept between runs)
- **Earning cores:** when a run ends (the engine goes dark, or you wake it again), it leaves **cores = half the engine level reached**. Cores are saved on disk.
- **Relics tab:** the second tab of the G window. Relics last forever:
  - Pilot flame: +1 free point each run (2 cores)
  - Old bearings: +25% XP (3 cores)
  - Maker's mark: bars score +10% (4 cores)
  - White core: unlocks White heat (5 cores)
- **Game-over screen:** now shows the engine level and the cores earned.

### 4. Enemy concepts (design only, no code)
`reports/Design - enemy concepts.md` has three original ideas, none like Factorio's biters:
- **Slagborn:** slag from your risky burns gets up and crawls back to the engine.
- **Cinder moths:** drawn to the engine's light; they drain power.
- **Echoes:** ghosts of the old workers who rewire your factory.

My pick is Slagborn. **You choose.**

## Bot numbers (40 game minutes, same bot, speed x4)

The bot now spends engine points as they come (shift nodes first) and builds 2 labs when "Labs" is researched.

| | v7.4.1 (run A) | v7.4.1 (run B) | v7.5 |
|---|---|---|---|
| Stage 1 cleared | 10.3 min | 10.4 min | 10.3 min |
| Stage 2 cleared | 13.6 | 18.6 | 14.7 |
| Stage 3 cleared | 19.8 | 26.1 | 24.7 |
| Stage 4 cleared | 26.7 | 30.5 | 30.9 |
| Stage 5 cleared | 33.6 | 38.3 | 37.1 |
| Research by 40 min | 19/24 | 18/24 | 19/26 |
| Perfect shifts (of all shifts) | 52 of 165 | n/a | **79 of 152** |
| Meltdowns | 0 | 0 | 0 |
| Engine level | n/a | n/a | **10** (9 nodes taken, 5 cores) |

**What this says:**
- **Speed:** v7.5 isn't faster than v7.4.1 by stage. The two v7.4.1 runs differ by up to 6 minutes, so the bot's own luck is bigger than the tree's effect.
- **What clearly changed:** perfect shifts went up a lot (Wide throat was the bot's first node). The engine reached level 10, close to the planned ~11.
- **Level timing:** levels came at 9, 11, 14, 16, 19, 25, 28, 30 and 32 minutes. That's one every 2–3 minutes early, then slower: the pop rhythm I aimed for.
- **Labs:** they came late (28 min). That's the bot's fixed build order (labs last), not the game. Two labs gave research x2.5.
- **Not tested by the bot:** relics. It plays a single run.

## Feel calls I made for you (keep or undo)
1. **The tree's numbers:** XP 1 per bar, +35% per level, every node's size, and cores = half the level.
2. **Furnace nodes:** they *amplify* good shifts (a wider perfect zone, a forgiven short shift). None auto-perfects. That keeps the pillar "master of the engine".
3. **Lab numbers:** cheap to make, +50% speed each. Labs speed research up just by being powered, even when empty. Parts still have to be paid.
4. **The G key** for the tree.
5. **Relics:** small and few (4 relics, 14 cores in all), so the permanent layer stays light, as the Explore doc suggested.

## Checked / not checked
- **Checked:**
  - In the Editor: XP → levels → points, taking nodes, each node's effect (queue, integrity cap, blast radius, White heat to tier 4 and x1.9), buying relics, Pilot flame's +1 point.
  - Labs: lab speed, labs paying for research, lab-to-lab inserters.
  - Screenshots in `GrandEngine/Screenshots/c_*`, no console errors, the bot run above, and the built exe starting.
- **Not checked:**
  - Hand play by a person.
  - Whether the tree *feels* good.
  - The sounds (I can't listen).
  - Relics carrying over across a real restart in the built game (checked only through the code path).
  - **Note:** cores and relics are saved in the Windows registry (Unity PlayerPrefs) for this game.

**Pillar check:**
- "Hand first, automation later": still hand first. Labs come after Inserters, and the bot builds them mid-run.
- "Master of the engine": the Furnace branch rewards skill and never replaces it. White heat is a reward for 8 perfect shifts in a row.

## Decisions waiting for you
1. Play v7.4.1 and v7.5. Do they feel better than v7.4? Merge one into `main`, or change things first?
2. Which enemy: Slagborn, Cinder moths, Echoes, or a mix?
3. The tree and relic numbers (above).
