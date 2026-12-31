# One recipe list: a row and its behaviour (FOREST-ROWS-1, page for home's yes)

Office Coder, 31 Dec. Not built yet: this page asks for home's agreement first. Read for it: trunk f06ea541b (recipes.csv, MakeBook, WindowMake), survival/heater-1 03c21ab52 (Core/BenchMakes.cs, CraftSlice's nine rows) and survival/wreck-finds-1 682feca0d (no recipe change; merges clean with heater-1).

## The rule

**A recipe is one row of `Tables/recipes.csv`.** The row holds what it costs, where it is made and what it is called: `id, name, gives, gives_n, parts, station, tab, make_s, make_s_window, maker, shown`, plus two new optional text columns, `about` (the line he reads) and `said` (what is said when it is made). **Its behaviour stays in code, in `Core/BenchMakes.cs`, with home's coders.** A `BenchMakes.Row` keeps only `Id`, `Shown` (its switch), `Done`, `Blocked` and `Made`. The row's `maker` cell names that `Id`. That is the join. Nothing is joined by a name or by an order.

## What changes in which file

| File | Owner | Change |
|---|---|---|
| `Tables/recipes.csv` | office | `about`, `said` and `when` columns. Rows for snowshoes, shovel, plate and heater, each with `maker` = its own id. Every stand-in value is marked "home's stand-in, his to tune" in a source note. |
| `Balance/numbers.csv` | office | `shoes.cost_*`, `shovel.cost_*`, `plate.cost_metal` and `heater.cost_*` go in the same change. |
| `Core/BenchMakes.cs` | home, about 15 lines by me | `Row` loses `Name`, `Gives`, `Said` and `Parts`. New: `Of(maker)` returns a behaviour or null, and `Listed(station, into)` returns the rows that may be shown. |
| `Loop/ShovelTool.cs`, `Heater.cs`, `Rig/Snowshoes/Snowshoes.cs` | home | Each `BenchMakes.Add` drops its name, parts and words (moved once, as agreed). Its cost class reads nothing any more. |
| `CrashWatch/CraftSlice.cs` | Coder 3, 3 to 5 lines | `Further(n)` takes the name, the `about` line and the parts from the joined row. Taking stays as it is: by the bench, then a box, then the pack. |
| `Hud/World/WindowMake.cs` | office | Any maker not in its own case list asks `BenchMakes.Of(maker)`. `HeldBack` = "made already" if `Done()`, else `Blocked()`. `Give` = `Made()`. |
| `Inventory/Make/MakeBook.cs` | office | A row is listed only if its maker is known (see below). |

## Adding a recipe

One row. If the thing needs code to happen when it is made (worn, laid, filled), add one behaviour too, as in this example:

```
recipes.csv: shovel,Shovel,shovel,1,stick:2;plate:1,bench,tools,0,3,shovel,1,digs snow and throws it where you look,made a shovel
code:        BenchMakes.Add(new BenchMakes.Row { Id = "shovel", Shown = () => SwitchOn, Done = () => inv.Inv.CountOf("shovel") > 0,
                 Blocked = () => inv.Inv.HasRoom("shovel") ? "" : "no room in the pack", Made = () => inv.Inv.Add("shovel", "shovel") });
```

If the thing only goes into the pack, there is no code at all: `maker` = `pack`, a built-in behaviour that adds `gives` x `gives_n` to the pack, or "no room in the pack".

## The two loose ends

- **A row with no behaviour** is in the table but shown nowhere: not in the window, not on the bench. So no dead recipe reaches him. The Unity log names it once at Play start ("recipes.csv: binoculars has no maker yet, not shown").
- **A behaviour with no row** is never shown either. It has no cost, so it can never be free. The log names it once ("BenchMakes: shovel has no recipes.csv row").

## Both lists read the same rows

`BenchMakes.Listed(station)` is the only question: a row with `shown` = 1, at that station, whose maker is known and whose `Shown()` is true right now.

- The old bench list (`craft.slice`) asks it for `bench`.
- The pack window (`play.one_window`) asks it through MakeBook for every station.

Both take the parts in the same order (bench, box, pack: REACH-BOX-1 for the window) and call the same `Made`. The three rows built into the bench today (clothes, ammo, head light) keep their code with the switch off.

## The forest draft's own costs

One switch, `forest.rows`, OFF, and one new optional column, `when`. A row with `when` = a switch name is used only with that switch on; `!name` means only with it off. So today's clothes row stays (scrap 3 + metal 2, `when` = `!forest.rows`), and the decided one, coat + 4 cloth with no metal, stands beside it (`when` = `forest.rows`). The same column replaces Fable's small `ShownWith` map in MakeBook.cs: the hammer row gets `when` = `grid.frame`, and the map goes. Recipes keep only things that fit the pack: **there is no cost by weight in recipes.csv.**

The hauler is the existing sledge (LoopHaul), now made from a row of its own: sticks + cloth + wreck metal, a stand-in, mine. It costs no planks, because planks need hauled logs.

## Plate: a processing rule, not a recipe

Plate is made at a fire with the hammer in hand (the hammer's thing id, no hammer row added): wreck metal in, heat and time, plate out. It is one row of a processing sheet (kg in, time, kg out), ready for a machine later. Sawing logs into planks at the sawing place is a row of the same sheet. Coder 5's plate row on heater-1 moves to this rule in the same change as the home-file part below. The shovel's cost stays stick + plate.

## Not in recipes.csv

The storage box, the stone hearth, the sawing place (logs + metal, stand-in) and the bench are hammer pieces. Their cost lives in `pieces.csv`, paid from what lies near by Fable's one rule ("paying from near"). No bench row and no weight part is added here. The hammer's own recipe row stays. Left out of the first draft: binoculars, flashbang, bench level 2, hot food, and uses for the flare and the blanket.

## Two parts (home's yes, 31 Dec)

1. **Now, office files only.** The `about`, `said` and `when` columns, the join, both lists reading it, and the rules-based thing test. It works with today's BenchMakes: a row whose maker is a BenchMakes id takes its name and parts from the row if it has one, else from today's code.
2. **One day after heater-1 is in the trunk.** Home's files: BenchMakes.Row, ShovelTool, Heater, Snowshoes and CraftSlice.Further. I name the commit to build on; Coder 5 and Coder 3 write their own lines. The four cost rows leave numbers.csv in that change.

## Done in part 1 (office files, 31 Dec)

- `recipes.csv`: the `when`, `about` and `said` columns; the forest clothes row beside today's (`forest.rows`, OFF). The hammer row is now
  `maker` = `pack`, `shown` = 1, `when` = `grid.frame`: BUILD-1's `ShownWith` map in MakeBook.cs is gone, the column does its work, and the
  window makes the hammer into the pack with the frame on (B's stand-in stays as it is).
- A row whose maker the game does not know is listed nowhere; the log names it once ("recipes.csv: X has no maker now, not shown").
- The empty tin: its things.csv row is FOREST-ITEMS-B's (Coder 6, the same row), so the office adds no second one; the office adds
  its ItemTable row (FOREST-ITEMS-B item 5), so it can lie at his feet when the pack is full. The materials test keeps today's rows
  first and lets a new one (FOREST-ITEMS-B's embers) come after.
- Tests by rule, not by list: every id a recipe gives or takes is a row of things.csv (the bench is a build, not a thing); the carry rows,
  today's ids and the real weights are checked so that a new thing (as the hammer) never turns a gate red.

## Job 3b: the processing sheet (sawing place and plate)

`Tables/processes.csv`, one row a process: `at` (station), `hold` (the thing in his hand, empty: none), `in`, `by` (kg or n),
`in_amount`, `seconds`, `out`, `out_amount`. Kg in, time, kg out, ready for a machine later. Switch `make.processes`, OFF.

- **planks:** at a sawing place, hauled logs lying within `process.reach_m` of it are sawn into planks laid beside it. A log is taken
  whole (HaulStock.TakeKg, the crafting contract), so the planks are its kg times out/in. This gives the first planks (the storage box's).
- **plate:** at a burning fire with the hammer in hand, wreck metal from the pack becomes a plate in the pack (3 metal as heater-1's
  `plate.cost_metal` today; Coder 5's bench row moves here in the home-file part).
- He aims at the station (within `process.work_m`) and holds F, under FKey's one rule. The time fills while he holds and waits when he
  lets go; the line over the bar says what is short ("needs 20 kg of log within reach (has 12)").
- A sawing place is any piece the build mode says is placed with id `sawing_place` (BuildExtras.Placed / Gone). Its pieces.csv row
  (40 kg logs + 10 kg metal) and its placing come with Fable's hammer rows; until then nothing places one, so the rule waits for it.
- Code: `Loop/Processes.cs` (new). Stand-ins all: the numbers in the sheet, the two reaches, the aim.

## Job 3a: the hauler (office/hauler-row-1, 31 Dec)

The hauler is the haul's one sledge: the same `LoopHaul.Sledge` he ropes, loads with logs and pulls today, read by `haul.sledge_*` and the weight rules. It is not a second hauling system.
- **The row:** `recipes.csv` `hauler`, at the bench, made in the window.
  - Parts: 6 sticks, 2 cloth (scrap) and 1 wreck metal. These are office stand-ins, for the director to tune.
  - It needs no planks, because planks need hauled logs.
  - `when` = `forest.rows`, so with the switch OFF nothing changes.
- **The maker:** `loop_sledge`, in `WindowMake`.
  - It calls `LoopHaul.MakeSledge` 1.8 m to his right, turned as he faces, with the old bench's sound.
  - It marks the old LOOP-F bench's sledge as made.
  - It is held back with "made already" while a sledge stands, and "not in this world" where there is no haul.
- **Today's way still works:** the old bench's own sledge (logs + reeds, `LoopCraft`) is unchanged.
- **Tests:** `MakeBookTests.TheHaulerIsTheSledgeMadeFromItsRowWithTheForestRows`. The thing test exempts the hauler's `gives`, as it exempts the bench's, because both are builds in the world, not pack things.
