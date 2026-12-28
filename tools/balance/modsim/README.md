# modsim: the weapon-mod balance simulator

An offline model of the gun-play bench (LoopGun.cs / GunDummy.cs on `origin/survival/loop-g`).
It plays every build against five scenarios and writes the numbers.
It does not touch Unity. It needs Python 3 and numpy only.

## The one command

```
cd tools\balance\modsim
python run_all.py
```

It runs every set, writes the csv files to `reports\research\` and the tables to `out\tables.md`.
Time: about 7 minutes on 10 cores, printed at the end. `python run_all.py --quick` uses a third of the seeds and takes about 3 minutes, with rougher numbers.
`MODSIM_WORKERS=4` limits the cores it takes (default: all but two).
`python run_all.py --only draft1-fixed,draft1-extended,siege` re-runs some sets and reads the others back from `out\`.
`python tables.py` rebuilds the tables alone from the saved runs.

## Files

| file | what |
|---|---|
| `data.json` | every number: frames, the five mods as played, the ten candidate mods, rules, enemies, scenarios, the two skill levels |
| `draft1.json` | DRAFT 1: only the numbers and rules that differ from `data.json` |
| `sim.py` | the model: one run of one build on one scenario |
| `builds.py` | the enumeration: every multiset of 0-6 mods (fixed order), every slot order that matters (sequence mode) |
| `engine.py` | many runs on all cores, sums per build |
| `targets.py` | the Lead's targets as measurements (budget, top-3 overlap, top-10, dead, dominated, siege) |
| `run_all.py` | the one command |
| `tables.py` | every table of the report, from the saved runs |
| `tune.py` | the search (not in the one command): `python tune.py variants` (rule switches), `python tune.py search [start.json]` (coordinate descent, about 25 minutes) |
| `out\` | saved runs (`*.pkl`), `tables.md`, `run_all.log` |

## The automatic rifle and the played siege (DRAFT 2)

```
python run_rifle.py
```

About 15 minutes on 10 cores (`--quick`: about 5). It is not part of `run_all.py`. It writes `out\rifle.pkl` and `out\rifle_tables.md`. `python run_rifle.py --tables` rebuilds the tables alone.

| file | what |
|---|---|
| `draft2.json` | on top of `draft1.json`: the limit by kind (`not_on`: pierce and bounce are not for the launcher), the rifle frame and its grid, the played siege `T1` (numbers read from `origin/survival/siege-join`) and `T1s` (the same without breakers), its two enemies |
| `run_rifle.py` | every rifle candidate x every build, then the best ones again on more seeds; the pistol, launcher and axe under the same rules |

New in `sim.py` (the old scenarios give the same numbers as before): a frame can say `"model": "pistol"` to run the pistol's code; a mod can say `"not_on": [kind]`; scenario kind `thaw`; an enemy can have `armour` and a wind-up round (`wind_s`). The report: `reports\research\weapon-rifle-sim-results.md`.

## To try a number

Change it in `draft1.json` (or `data.json` for a candidate mod), then `python run_all.py --only draft1-fixed,draft1-extended,siege`.
One build by hand:

```
python -c "import sim; D=sim.load_data(); print(sim.run_one(D,'pistol',['bounce','bounce','burst'],'fixed','S2','s60',0))"
```

Arguments: frame, slots (a list, in slot order), mode (`fixed` or `seq`), scenario (`S1`..`S5`, `S5b`, `S5c`), skill (`s60`, `s90`), seed.

## What the model is, in short

- Top-down 2D. The player stands still at the origin. Enemies walk straight at the player.
- Weapon rules are copied from the code: damage, magazine, reload, the ammo pile, shell flight, the launcher's burst seconds, the axe arc.
- Aim: a Gaussian angle error per shot. The two skill levels hit a 0.5 m body at 12 m 60% and 90% of the time. A miss can still hit another body on the line.
- Power = kills per busy second on swarm scenarios, damage per second on the big enemy. "x bare" = power / the bare frame's power on the same scenario.
- Fixed order = the game today. Sequence = mods resolve in slot order (the semantics are in the report and in `sim.py: impact`).

The report (`reports\research\weapon-mods-sim-results.md`) lists every assumption and what the model cannot tell.
