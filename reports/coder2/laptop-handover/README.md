# Laptop hand-over, 29 Dec 2026 (Coder 2 stops here)

## Weak points first
1. **Nobody has played sleeping wood (A) or the kept land.** They were on his play folder as one trial build for some hours. The folder is back on `survival/sleeper-1`, so both are off his laptop again.
2. **The trial merge had only one start and one Alt+R.** The fire tests and frame times were run on A alone, not on the merge. Neither branch has 3ef998a2c.
3. **Whether A shortens the longest frames is not settled** (72 and 77 ms in one round, 69 and 57 in the next; without it 71 and 80, then 98 and 93).
4. **The fire words (time left) are not trusted yet.** The table of four-log fires was never made. No words may go to the play branch before it.
5. **Left on the laptop, not pushed:** see the end.

## Finished, waiting for a merge or his verdict
| Branch | Commit | What | Next step |
|---|---|---|---|
| survival/trial-a-land | 88a87d895 | the two below, merged on b69caeab6 | take sleeper-1 in, fire tests once, he plays it |
| survival/lag-mend-a | d3d056b78 | sleeping cold wood; `WoodFireSettings.coldWoodSleeps` | his verdict |
| survival/land-keep-1 | 0dc06a4d0 | Alt+R 42 s to 25 s; `TerrainSettings.keepLandOnRestart` | his verdict; a death was not run |
| survival/map-1 | 50a5da7dc | full map | stays unmerged by order |
| survival/raidlight-1 | d8aa806d0 | raid light | stays unmerged by order |
| survival/wind-rays-1 | 1320ece27 | wind rays, switch OFF | first step after a load up to 20 ms; a 20.8 ms fire step unexplained |

Merged long ago, only a last page or probe left on them: lag-1 f7244bb2a, lag-mend-1 071cb3453.

## Half done
| Branch | Commit | Done | Open |
|---|---|---|---|
| survival/fire-words-1 | 0416a8b41 | words, counts, tests | calm four-log round (`tools/four1.sh`, part 3), then the pair table (`tools/pair.py`); share 0.87, margins 15 % and 10 %, hold 12 s are stand-ins, not built; the 26.6 min burn (count 14.1) and the 47 cm fire (said 7.0, real 5.2) |
| survival/roof-1 | 6eb9fa995 | a roof is a world rule; the ground under it stays free of snow | the long-jump mend and its test are compiled, NOT run (`tools/ground3.sh`); stored wood's own cost |
| survival/crib-1 | dad29be84 | rest rule for stacked logs | branches 28 and 30 seesaw; cost walk before a merge |
| survival/log-side-1 | 670f0bc33 | why logs creep; 260 of 260 tests | the 33.75 degree fire is red and known |
| survival/pit-drop-1 | 5dfacad17 | tree falling into a pit fire | bearing -110: hot, not lit, 1 of 3 |
| survival/wip-floor-1b | 78d707a55 | FLOOR-1b, 20 Dec, UNTESTED, parked | old base; read before use |
| survival/wip-loop-f | 412cdbb57 | LOOP-F with a first LoopHaul.cs, 17 Dec, parked | old base; likely overtaken |
| survival/swarm5-try | 7429d4cb6 | a trial merge, 19 Dec | nothing; kept only so it is not lost |

## Never started
- The pair of rules for the fire words (slope over 10 degrees + share + margin).
- The wood pile pop (one pile in five) and tips of 10 to 12 cm.
- A save with a burning fire in it; four logs behind walls; a fire-status gate with three states.

## Closed or left out, pushed for the record
build-1 309d97791, fire-load-1 cbca696c2, watch-beam-1 7e739e605, raidframe-1 b1aa6786e, roof-mouth-1 af378db69 (runs only), waya-1 9734d79dd (do not merge), snow-edge-2 7f096af31. Hauling, holding, items, gun and building code is all in sleeper-1; I had no open work there. Hauling, holding and items go to Coder 6.

## In this folder
- `facts/four_logs_in_wind_0416a8b41.txt`: 12 four-log fires in wind: 11 in flames after 40 min, one never caught. On no page yet.
- `facts/ground_round2.txt`, `facts/four_logs_first_round.txt`, `facts/trial_one_alt_r.txt`: raw output.
- `tools/`: my run scripts, as they are. They hold this laptop's paths (`SCRATCH` stands for the scratch folder): change those first. Start with `landrun.sh` (restart proof), `lagrun.sh` (frames), `fwt_plain.sh` (fire tests, about 25 min), `aguard9.sh` (waits for an idle laptop).

## Still only on the laptop
- His play logs, `GE-play/reports/playlog/`: his, not pushed by the standing rule.
- 591 raw gate pictures and text files, 165 MB, in `GE-coder2-loopc/reports` (climb2, watchbeam and others): on the never-stage list. No code among them.
- Eight old stashes of his settings and Unity's own changes (6 to 16 Dec), and `UserSettings/PlaygroundTune.txt`, his own tuning.
- Untracked playtest files in `GrandEngine`, `GE-coder2`, `GE-coder2-t2`, `GE-oneworld`, one changed scene in `GE-coder2-swarm`, one local knob in `GE-coder2`: not mine to push; not opened.
