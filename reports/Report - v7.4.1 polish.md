# Report: v7.4.1 polish (night of 2026-11-30)

**Build:** graybox-v7.4.1-night, a private and unreviewed prerelease. **Branch:** `polish/v7.4.1`, made from v7.4. `main` is unchanged.
**Scope:** polish only. No new mechanics, buildings or art direction.

## What changed

### 1. The early game isn't hands-only any more
- Crude belts, inserters, drills and chests are still unlocked from the start, and still not given to you. They are now hand-crafted from **raw ore**, so you no longer need bars and gears first:

  | Building | v7.4 recipe | v7.4.1 recipe | v7.4 in raw ore |
  |---|---|---|---|
  | Belts ×10 | 2 iron bar + 1 gear | 4 iron ore | 8 iron + 2 copper |
  | Inserter | 1 gear + 1 copper bar | 2 iron + 2 copper ore | 4 iron + 4 copper |
  | Drill | 3 gears + 2 iron bars | 6 iron + 3 copper ore | 16 iron + 6 copper |
  | Chest | 4 iron bars | 4 iron ore | 8 iron |

- Research still makes them good: the "Better belts / inserters / drills" nodes bring them up to full speed.

### 2. Readability
- **Engine panel (top right):** lines no longer overlap. It also used to say "Cold. Load coal + ore" while the engine was burning; now it says "Burning: shift in the window, HOLD F to ship."
- **Burn panel:**
  - The multiplier shows two decimals (x1.25), matching the shift flash. It used to show x1.3.
  - The "Forges if shipped now" box reads "20 ore +210 score".
  - The coal box shows "dry in 9s", or "empty: feed coal" when the chamber is empty.
- **Card hint:** "Click a card to feed it" used to appear twice; it now appears once.
- **Tech tree:** costs used to be cut off. They now wrap onto two lines with short names (Fe bar, Cu bar, Au cut).
- **Inventory and crafting:** the help text was shortened so it fits its panel.
- **Score floaters:** the "+score" numbers now rise beside the stage panel instead of covering the Omen line.

### 3. Feel (game juice)
- **New placeholder sounds.** They are generated in code, like the engine hum. There are no sound files, so all of them can be replaced with real audio later.
  - Shifts: perfect is a bright two-note chime that climbs in pitch as the streak grows; clean is a firm thunk; short is a dull thud; over-rev is a harsh buzz.
  - Each smelted bar makes a clink, and fast runs of bars climb in pitch.
  - Also: an ignite whoosh, a ship gong, a meltdown boom, a milestone arpeggio, a stage-wake fanfare, a research chime, a building-place thunk, a craft tick and a pick sound for mining.
- **Per-result shift feedback:**
  - Perfect: a bigger shake plus a gold fire burst that grows with the streak.
  - Clean: the same shake as before.
  - Short: a small shake.
  - Over-rev: a hard shake plus a red fire burst.
- **Milestones** now shake the screen.

### 4. Pacing
- **Bar milestones** moved from 50/200/500/1500/4000 to **100/300/800/2000/5000**. With the faster start, stage 2 was clearing in 3 minutes.
- **Bot change:** the bot no longer burns coal with no ore, which scores nothing. This only changes the test bot.

## Bot numbers (40 game minutes, same bot, speed ×4)

| | v7.4 | v7.4.1 |
|---|---|---|
| First building | 8.9 min | 4.4 min |
| First drill | 19.0 min | 6.7 min |
| First score | 17.6 min | under 10 min |
| Stage 1 cleared | 30.5 min | 10.4 min |
| Stage 2 cleared | 34.2 min (+3.7) | 18.6 min (+8.2) |
| Stage 3 cleared | 37.5 min (+3.3) | 26.1 min (+7.5) |
| Stage 4 cleared | — | 30.5 min (+4.4) |
| Stage 5 cleared | — | 38.3 min (+7.8) |
| Research by 40 min | 16 at 36 min (end not logged) | 18 |
| Meltdowns | 1 | 0 |

A middle run, with the faster start but the old milestones, cleared stage 2 just 3.3 minutes after stage 1. That's why the milestones moved.

## Checked / not checked
- **Checked:** Editor screenshots before and after (`GrandEngine/Screenshots/a_*` = v7.4, `b_*` = v7.4.1); no console errors; two 40-minute bot runs; the built game starts with no errors.
- **Not checked:** what the sounds actually sound like. I can't listen, so I only checked that they play without errors. Hand play by a person isn't checked either.

## Feel calls I made for you (keep or undo)
1. The sound design, all placeholders: chime, thunk, thud, buzz, clink, gong.
2. The crude recipe amounts, which are cheap on purpose.
3. Milestones at 100/300/800/2000/5000.
4. Over-rev now shakes harder than a perfect shift. It's meant to feel bad, not rewarding.

**Pillar check:** "hand first, automation later" still holds. You still mine and craft by hand first, but automation starts after about 4 minutes instead of 19.

## Next
As approved, v7.5 (Lab, Engine tree, enemy concepts) is being built again from scratch **on top of v7.4.1**, following `reports/Plan - night 2026-11-30.md`. It will be a separate unreviewed prerelease.
