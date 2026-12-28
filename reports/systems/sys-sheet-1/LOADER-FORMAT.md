# The file the game reads: numbers.csv

One page for the coder. [numbers.csv](numbers.csv) here is a real one, with today's numbers. Loading it must change nothing.

## The form

- Text in UTF-8, comma between cells, a line for each row. No cell holds a comma or a quote.
- Line 1 is the header: `name,value,unit,lowest,highest`
- Decimal point is `.` and never `,`. Read it with the invariant culture.
- Three kinds of rows, told apart by the name:

| Row | Example | What to do |
|---|---|---|
| The date | `sheet.date,2026-12-25,,,` | Show it in the test panel |
| A number for the game | `swarm.health,20,health,1,500` | Load it |
| A result, name starts with `check.` | `check.hits_small,2,hits,1.98,2.02` | **Do not load it.** Work it out in the game and compare |

- It has 1 date, 101 numbers and 21 results. The order of the rows means nothing.
- A name never changes and is never used again for something else.
- **One name is new since 25 December:** `clothes.cloth_no_coat`, 6. Its home is `scrapsNoCoat` in `Camp/FrozenDead.cs`. A loader that does not know it yet lists it and loads the rest.
- **After each export, copy the file** to `GrandEngine/Assets/StreamingAssets/Balance/numbers.csv`. The game reads that copy.
- **Three names are gone since 25 December:** `patrol.health`, `patrol.bite_every_s` and `check.hits_patrol`. The director decided that a machine on patrol has the raid's health and bite time. `swarm.health` and `swarm.bite_every_s` now count for both. `patrol.bite` stays.
- `value` is the word `MISSING` when a cell in the sheet is empty.
- `value` is the word `WRONG` when the sheet itself says no: outside its limits, a wave that comes before the one above it, or a least that is more than its most. So the loader needs no rule of its own for that.
- `unit` is only for reading.

## Where each number goes

[homes.csv](homes.csv) has `name,sheet,found,used,why,where`. **Write to every row with `used` = yes.** Never write to the others: they are old copies, or are overwritten.

Two names have two rows with yes, one for the raid and one for the patrol:

| Name | Write it to |
|---|---|
| `swarm.health` | `raidHp` and `patrolHp` in `CrashWatchSettings.cs` |
| `swarm.bite_every_s` | `biteEveryS` in `SwarmLife.cs` and `patrolBiteEveryS` in `CrashWatchSettings.cs` |

`world.start_hour` goes to `startHour` in `CrashWatchSettings`, no longer to `DayStartHour`. [START-HOUR.md](START-HOUR.md) says why, and which hours are safe.

Four are not plain settings:

| Name | Why |
|---|---|
| `sleeper.box_magazines` | It is a `const` in `CrashWatchPatrol.cs`. It must become a setting |
| `crash.ammo_cases` | It is a list of five places. Fewer: leave out the last ones. `highest` is 5: there is no place for a sixth |
| `crash.case_magazines` | It is a word in the same list |
| `raid.waveN_at_s`, `raid.waveN_machines` | N is 1 to 9: item N-1 of `atS` and `machines` in `RaidClock.cs` |

## When

- At the start of Play, before the first machine and before the first copy. Some homes copy into others: `CrashWatchPatrol` copies its health and spares into the swarm and the rifle.
- One second into Play, read all numbers back from where the game uses them. List every one that is not the file's. That finds a home that writes over the sheet.
- Read the raid's two bite numbers back once more after the raid has begun. Before that, `SwarmLife` holds the patrol's.
- Do not save into the assets or scenes.

**The trap: `swarm.bite_every_s` and `swarm.bite` can be lost without a sign.** The swarm does not exist at the start of Play. `CrashWatchPatrol` makes it (line 263 on e8fe272f2) and at once remembers the bite and the bite time of `SwarmLife` (line 265). When the raid starts it puts those back (line 227). So a value written into `SwarmLife` after line 265 changes nothing in the raid. Write both between those two lines, or into what it remembers (`biteEveryWas`, `biteHurtWas`).

## Faults

| Fault | What the game does |
|---|---|
| The game has a name that no file has ever had | Keeps its own value, lists it as "not in the sheet" |
| A name that was in the last good file is gone (not the three gone names above) | Refuses the whole file, keeps the last good one, names the number |
| `value` is `MISSING`, `WRONG`, not a number, or outside `lowest` and `highest` | The same: refuses the file and names the row |
| A name twice | The same |
| A name the game does not know | Loads the rest and shows the name |

A refused file changes nothing, not even the good rows.

## The results to work out

Use the game's own functions, not a copy of the sheet's formula. Otherwise this check proves nothing. Print them as `name,value`. The game's result must lie between `lowest` and `highest` of its row.

All on flat ground, height 0, full warmth and health 100, no fire. "Hull" in a name means shelter 1, set by hand. Do not run it in the crash hull itself: the night runs measured 0.97 for a flame there and 0.83 for his body.

| Result | What to run |
|---|---|
| `check.day_air_c`, `check.night_air_c` | The night scene's air at noon, and at the start of the dawn turn, with the cold shift |
| `check.day_felt_c`, `check.night_felt_c` | `Felt.At` with that air, the day's or the night's wind, shelter 0, no clothes |
| `check.night_hull_felt_c` | The same at night, shelter 1, plus the made clothes |
| `check.day_empty_s`, `check.night_empty_s` | 100 / -`Cold.ZeroRate` of the felt cold |
| `check.night_death_s` | The line above + 100 / -`Cold.HealthRate` at warmth 0 |
| `check.log_flame_still_min`, `check.log_flame_hull_min` | One `log` lit whole, in a steady fire, until its flame ends. Wind 0, and the night's wind (6 m/s) with `ShelterAt` = 1. At shelter 1 no wind reaches the wood, so both give 56.8. The fire must be full: with four burning neighbours held alight the coder measured 56.84, with only two 60.96. In the open wind it is a different number: do not use that one |
| `check.warm_edge_10kw_m` | `WoodFire.WarmEdgeM` at 10 kW |
| `check.rounds_start`, `check.rounds_crash` | Rounds in the rifle and pack once he has the rifle, and after all cases |
| `check.hits_small` | Body hits with `SwarmRig.HitAgent` until one is dead. Run it in a raid and on patrol: both must give the same |
| No result, so test it by hand: `swarm.bite_every_s` | Set it to 3 in the file. Bites by one machine must come at least 3 seconds apart, on patrol and in the raid. The number is the least time allowed, not the usual time: at 1.1, one machine alone bit about every 3.3 s. Then put 1.1 back |
| `check.charger_hits_open` | Rounds on the charger's open weak spot until it is dead |
| `check.walk_ms`, `check.run_ms`, `check.swarm_fast_ms` | His walk and run on flat hard ground, and the swarm's top speed |
| `check.raid_total`, `check.raid_last_s` | The sum of the waves, and the time of the last one |
| `check.thaw_25c_s` | Seconds from 0 to 1 in `SwarmSleeper` at a steady 25 °C |

## First step

Load only `swarm.health`. Set it to 30 in the file. The first machine of the raid must take 3 body hits, not 2, and so must a machine on patrol. Then move the other groups over, one at a time.
