# Coder 1: golden numbers (rebuild step 0)
Coder 1, 2026-12-03. These are the factory's numbers before the sim/view split. The split (step 1) merges only when the same checks land inside these numbers.
- **Code:** game scripts as of `add732d`, branch night/engine-draft1-unity. No script changes since the raid-warning commit.
- **Knobs:** knobs.csv as committed, with `world_seed` 2 and `ore_layout` L2 Three Rings. Engine x1.5, layout Z2 trays.
- **Editor:** Unity 6000.6.10f1 on the home PC.

## 1. Factory bench: exact, repeatable
`./tools/bot/run.sh bench` (new, `tools/bot/factory_bench.cs`) builds four fixed test chains on a free patch of the map, at (30, 30) today. It ticks only them, at a fixed dt of 1/60 s for 10 game minutes, all in one frame, with `UnityEngine.Random` seeded at 1234. It runs at full power and with today's start-of-game research (belt x0.5, inserter /0.5, drill x0.5). Two runs gave **identical** results.

| Chain | Golden | Tolerance after the split |
|---|---|---|
| A: 2x2 iron vein → drill → inserter → 12 belts → inserter → smelter → belt → inserter → chest | strikes **149**, bars **163** (16.30/min), first bar at **18.27 s** | bars ±3%, first bar ±0.5 s |
| B: belt line, 16 tiles with 1 corner, fed full, emptied at the end (v2: into a drain belt cleared every tick) | fed **1895**, out **1850** = **3.083 items/s**, first out at **14.40 s**, 45 on the belt at the end | see the belt note below |
| C: full belt → inserter → chest | **325** in the chest (32.5/min) | ±3% |
| D: full belt → splitter → two lines | fed **1895**, left **936**, right **936** | left/right within 1 of each other; total: see the belt note below |

**Bench v2 (rebuild day 1).**
- Lines B and D end in a drain belt that is emptied after every tick. v1 took items off the last tile only at a tick boundary, which slowed a full line in a way the game never does.
- The 60 Hz numbers above are the same in v1 and v2 (only first out moved, 14.42 → 14.40 s), because at 60 Hz the feed is the limit.
- The bench picks its tick from the `sim_hz` knob: 60 if the knob doesn't exist (today's game), 20 on the rebuild branch.

**Belt note (a finding, for Systems and the director).**
- Today a belt takes a new item only on a frame where the gap ahead is already free. So a full belt's spacing rounds up to whole frames, and **belt throughput depends on the frame rate**:
  - about 3.08 items/s at 60 fps at the start tier
  - less at 30 fps
  - more at 144 fps
  - the designed rate is speed 1.1 / gap 0.34 = **3.24 items/s**
- The rebuild carries the leftover step across tiles and into a new item's spot. So a belt carries **exactly 3.24/s at any tick rate**: about 5% more than today at 60 fps.
- My suggestion: keep it (it's the designed number, and it no longer depends on the PC). The alternative, matching 60 fps exactly, is a gap of about 0.357.
- So for the merge check: B and D must reach **3.24/s ±1%** (or the 60 fps number ±2% if Systems picks a 0.357 gap).

**Why tolerances:**
- The new sim ticks at 20 Hz, not 60, so each step is three times longer. Every "the item arrives at pos 1" moment can land up to 0.05 s later.
- Belt drawing moves to gap lists.
- A bigger difference than the tolerance is a bug, not rounding.
- The strike count (149) depends on how the seeded `Random` is used, so it may shift if the drill rolls happen in a different order. **Bars** is the number that counts.

## 2. Tutorial: pass/fail
`./tools/bot/run.sh tutorial`. Golden run `reports/playtest/2026-12-03_13-28_tutorial.txt`:
- steps 1..12 in order, `done=True`
- belt, drill, inserter, lab and wall unlocks all `True`
- no exception

After the split: the same lines, in the same order.

## 3. Bot 20 at seed 2: a range, not one number
`./tools/bot/run.sh bot 20 8`, three runs on today's build:
- `2026-12-03_13-28_bot20`
- `_13-41_bot20`
- `_13-45_bot20`

**The bot is not repeatable even with a fixed seed.** The frame rate, the time scale and `Random` shared with the fight, sound and effects all move it. Shipped goes from 2,670 to 3,910 across three runs of the same build. So the golden numbers are ranges.
- **Fixed in every run (must match exactly):**
  - stage 2, quota 6000
  - research 3
  - engine level 3 (3 nodes, 1 core)
  - built the same 5 things: output inserter + chest, the third/fourth/fifth iron drill to a chest, the third copper drill to a chest
  - place fails 0, teleports 0, integrity 100
  - first raid at **12.0 min**, 1 raid, 1 building destroyed
  - meltdowns 0
- **Ranges (3 runs):**
  - bars forged **133-163**
  - shipped **2,670-3,910**
  - burns **12-13**, ships **8-11**, flameouts **1-4**
  - shifts: short 2-5, clean 21-27, perfect 10-18, over 2-4
  - the raid HELD in 1 of 3 runs, LOST in 2
- **Telemetry (counts per run, min..max):**
  - Fixed in every run:
    - place 24, craft_done 27, batch_add 12, research 3, raid 1, raid_group 6, raid_warning 1, building_destroyed 1, strain 119, resonance 12, luck_bank 12
  - Ranges:
    - mine_strike 238-262, shift 46-52, push 44-46, chest_take 22-32, window_put 29-30
    - charge_found 11-20, surge 4-8
    - gleaner_kill 4-6, gleaner_escape 4-6
  - The same event types must appear (54 types; deep_surge, engine_cold, knocker_charge and milestone may be 0).
  - Full list: `python tools/bot/golden.py <runs>`.
- **Note:** Coder 2's fight commits (873ac3c pry bar, c9aa153 fight feel) landed in main after these runs. They can move raid outcomes and so bars and ships. The rebuild branch was cut before them (6b31ae5), so branch-vs-golden stays fair. Before the merge, the branch takes in main, and PC1 re-takes the bot golden numbers on main at that point.
- **The pass rule after the split:**
  - every "fixed" number matches
  - every range number lands inside the golden range widened by 10% at each end
  - over at least 3 runs

**Range change from `ee8dbe4` on (bot burn guard, Lead-approved 2026-12-03).**
- **New:** bot 20 ships **11-13**, flameouts **0-1**. All other numbers are unchanged.
- **Why:** before `ee8dbe4`, the bot would start a 4th push with only about 3 coal left (9-coal burns). That push burned the last coal as it landed, and the burn flamed out. That's the bot's own mistake, not the game's.
  - Whether 3 coal were left came down to push 3 landing just before or just after the 7.5 s eat tick, so day 11 (a87867a) showed 4-7 flameouts by chance.
  - The guard ships instead. Ships now equal burns (12-13), and the 9-coal and 12-coal burns stop at push 3 and push 4, as in day 10.
- **Checked on 3cf8aba** (ee8dbe4 plus the engine split), runs 18-27, 18-32 and 18-36: ships 12/13/12, flameouts 0/0/0, everything else inside the list.
- **Comparing with PC1's golden set:** it runs the old bot (night), so its ships and flameouts don't compare. Compare on **burns, shipped and bars** instead.
  If a number is outside, run 3 more. If it's still outside, it's a bug.

**Fixed list → ranges, from PC1's golden set (Lead-approved 2026-12-03).**
- **Source:** `reports/playtest/PC1_golden_2026-12-03_summary.md`, night @ `6640284`, min..max over 10× bot 20 and 5× bot 60.
- **Why:** these numbers move with the raid and the rev game, not with the factory, so 3 runs of "fixed" was too few.
  - Meltdowns hang on one hot burn.
  - Integrity follows from meltdowns.
  - Destroyed follows how the raid goes.
  - The quota rises when the 7799 omen is offered and taken.
- **Bot 20 ranges, replacing the fixed values:**
  - meltdowns **0-1**
  - integrity **76-100** (each meltdown costs about 22)
  - quota **6000 or 7799**: 7799 is the omen. PC1's 10 runs never hit it, but 6 of the 42 home runs on 12-03 did.
  - destroyed **0-2**
  - shifts: short **2-7**, clean **15-29**, perfect **8-19**, over **4-8**
  - research **2-3**, so day 10's research 2 (`17-16`) is inside, like PC1's `17-08`
- **Bot 60 ranges:**
  - meltdowns 0-1, integrity 102-125
  - quota 18000, destroyed 1-5, research 6-7
  - shifts: short **6-12** (was 6-10; widened on day 13, see below), clean 40-55, perfect 31-43, over 9-14
  - **Day 13 check of the short-shift lean.** The rebuild's first 3 bot 60s (789d838: `19-27`, `19-39`, `19-51`) gave short 10, 12, 11. The check compared every release in the jsonl `shift` events: 681 from night (5 PC1 runs + `13-50`) against 313 from the rebuild.
    - **Grading is unchanged.** It still runs locally in EngineView on the per-frame needle. Window width, window centre and rev time per gear match night to the third decimal (e.g. gear 1: width 0.090 / 0.090, centre 0.849 / 0.851, rev time 2.58 / 2.58 s). The logged grade agrees with the logged rev and window in both.
    - **The release spread is the same distribution.** The miss from the window centre, in half-widths: night mean +0.05, sd 0.77; rebuild +0.03, sd 0.83. KS p = 0.70. Short rate 7.0% against 10.5%, z = 1.9 (not significant).
    - Per run, night's own sd ranges 0.70-0.83, and PC1 `18-09` has 12 releases below the window, the same as `19-39`. The bot's counts come from landed shifts, so they differ slightly from the telemetry count.
    - So it's noise in the bot's ±0.035 release, not a game change, and the range is widened.
  - **Bars 365-389 against PC1's 374-438 follow the machine, not the extra shorts.** Night's home run `13-50` forged 369, and PC1 `18-09` had the most shorts and the most bars (438).
- **Still fixed in bot 20:**
  - stage 2, engine level 3 (3 nodes, 1 core)
  - the same 5 builds
  - place fails 0, teleports 0
  - first raid at 12.0 min, 1 raid
- **Unchanged:** the `ee8dbe4` change above (ships 11-13, flameouts 0-1).
- **The 10% rule still applies.** Even so, the home runs on 12-03 already land outside PC1's shift ranges now and then:
  - short 1, 8 and 9
  - over 1, 3, 9 and 10
  - perfect 6 and 22

  In 42 runs that is about one shift number outside per 4 runs, before and after the split alike. So for shifts, use "run 3 more" before calling a bug. Better still, widen to the union of PC1's runs and the 42 home runs on 12-03 (`14-10` to `18-36`): short 1-9, clean 15-29, perfect 6-22, over 1-10.

## 4. Bot 60: one run here, the long passes on PC1
`./tools/bot/run.sh bot 60 8`, one run here: `2026-12-03_13-50_bot60`.
- **The numbers:**
  - stage 3, shipped 12,030 / 18,000
  - research 6/26, labs 1
  - engine level 6 (6 nodes, 3 cores)
  - burns 24 (23 ships, 1 flameout, 0 meltdowns)
  - bars forged **369**
  - shifts 7/39/38/9
  - tier 1 Automation at **0:24** (target 0:30)
- **Raids:**
  - 12.0 min: 13 raiders, LOST
  - 26.5 min: 18 raiders, LOST
  - 56.6 min: 19 raiders with a Knocker, from the nest, HELD
  - 2 buildings destroyed in all
- **Known oddities, already there before the split** (so they are part of the golden state, not new bugs):
  - `place fails 1` ("two labs in the power field (some failed)")
  - `teleports 25` (the bot unsticking itself)
  - `integrity 125`
  After the split these should be the same or lower, never higher.
- One run is not a range. PC1's 5 runs (section 5) make the bot 60 range. Until then, the rule is:
  - the same stage
  - research within ±1
  - bars forged within ±15%
  - tier 1 within ±3 min

## 5. What PC1 runs (Playtester)
Same build, same knobs.csv, from the repo root:
1. `./tools/bot/run.sh bench` once. It must give exactly the numbers in section 1. If not, PC1's build differs: stop and report.
2. `./tools/bot/run.sh bot 20 8` × **10**, then `python tools/bot/golden.py reports/playtest/<the 10 .txt files>`. This widens section 3's ranges from 3 runs to 10. Push the logs and the golden.py output.
3. `./tools/bot/run.sh bot 60 8` × **5**, then golden.py the same way. This gives the long golden numbers (stage, research count, raids held/lost, bars).

PC1 then runs the same set again on the `coder1/sim-split` branch at the merge check. The two golden.py outputs side by side are the merge proof.

## How to re-run all of it (home PC, about 25 min)
```
./tools/bot/run.sh bench
./tools/bot/run.sh tutorial
./tools/bot/run.sh bot 20 8      # 3 times
./tools/bot/run.sh bot 60 8
python tools/bot/golden.py reports/playtest/<date>_<time>_bot20.txt ...
```
- Never edit `tools/bot/run.sh` while a check is running. Bash reads the script as it goes, and an edit mid-run made it start a stray extra run today (that log, `13-33_bot20`, is not part of the golden set).
- The 10:48 run from this morning was on an older build and isn't used either.

## Files (for the Lead to commit)
- `tools/bot/factory_bench.cs`: the bench (new)
- `tools/bot/golden.py`: the summary + range tool (new)
- `tools/bot/run.sh`: adds `bench`
- `reports/explore/Coder 1 - Golden numbers.md`: this file
- Logs in `reports/playtest/2026-12-03_13-28_tutorial.*`, `_13-28_bot20.*`, `_13-41_bot20.*`, `_13-45_bot20.*`, plus `_13-50_bot60.*`. `_13-33_bot20.*` is the stray run: commit it or not, but it's not golden.
