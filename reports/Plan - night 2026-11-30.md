# Plan: tonight, autonomous (2026-11-30 → morning)

**Safe point:** graybox-v7.4 on `main` is the last version we made together. It stays as it is. Everything tonight goes on a new branch, `night/v7.5`, and a separate prerelease named **graybox-v7.5-night (unreviewed)**. Nothing gets merged into `main` until you say so. If you don't like it, we just throw the branch away.

**Rules for tonight:** no money spent, nothing public (the repo and its releases are private), no pillar or feel decisions made for you. Where I need a decision, I build it as an easy-to-change default and list it in the morning report.

## What I'll build

### 1. The Lab (Factorio's idea, adapted)
How Factorio does it: labs are buildings that research by consuming science packs. Inserters feed the packs in, more labs research faster, labs can pass packs to each other, and you hand-craft packs early, then automate them with assemblers.

Ours:
- **Lab**: a new 3×3 building. A cheap research node "Labs" unlocks it in column 1.
- **Research becomes units.** Each node needs N small units (the column's part bundle, e.g. 1 gear + 1 iron bar). A lab with the parts in stock runs one unit at a time.
  - **More labs = faster.**
  - **Lab research is optional:** paying from what you carry still works ("hand first, automation later").
- **Feeding:** belts and inserters feed a lab, or you put parts in by hand. An inserter can also pass parts from lab to lab, like Factorio.
- **The lab window** shows its stock, what the active research needs, and its speed.
- **Research "Lab speed I"**: labs research 50% faster.

### 2. The Engine tree (shape 3, your pick)
- **Engine XP:** every smelted bar gives XP. A level bar sits under the ENGINE panel, and each level gives a big pop and **1 engine point**.
- **The run tree** (points, resets each run). Opened with **G** or the button on the engine window.
  - **Forge:** +1 batch queue, smelting +25%, hot bonus cap +30%, a 4th fire tier "White heat" at 8 perfect shifts.
  - **Furnace:** a wider perfect window, the streak survives one short shift, perfect shifts in the red give double embers.
  - **Heart:** +integrity, smaller meltdown blast, the limit hides further past the grace.
- **Engine Cores:** permanent, saved on disk across runs. You get them when a run ends (from the engine level you reached).
- **The Relic tree:** small and permanent, bought with Cores. Start with +1 point, start warm, +10% bar score, and unlock the White heat node.
- **Pillar check:** Furnace nodes amplify good shifts; nothing auto-shifts for you.

### 3. The enemy: design only, no code
Three original enemy ideas, none like Factorio's biters. Each uses something only our game has: slag, heat and light, and the engine's own history. You pick one in the morning, and I build that one next.

### 4. Testing
- I'll test each feature in the Editor with screenshots.
- The bot will learn to build a lab, feed it, and spend engine points. Then a 40-minute bot run, with a report against v7.4.

### 5. Morning
- An unreviewed prerelease **graybox-v7.5-night** for you to play.
- `reports/Report - night 2026-11-30.md`: what got done, what didn't, the bot numbers, and the decisions waiting for you.
- A short summary in chat.

## What I will NOT do tonight
- Merge into `main` or change the v7.4 release.
- Code the enemies; that waits for your pick.
- Spend money, post anything public, or change art direction.
