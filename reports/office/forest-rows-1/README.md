# One recipe list: a row and its behaviour (FOREST-ROWS-1, page for home's yes)

Office Coder, 31 Dec. Not built yet: this page asks for home's agreement first. Read for it: trunk f06ea541b (recipes.csv, MakeBook, WindowMake), survival/heater-1 03c21ab52 (Core/BenchMakes.cs, CraftSlice's nine rows) and survival/wreck-finds-1 682feca0d (no recipe change; merges clean with heater-1).

## The rule

**A recipe is one row of `Tables/recipes.csv`.** The row holds what it costs, where it is made and what it is called: `id, name, gives, gives_n, parts, station, tab, make_s, make_s_window, maker, shown`, plus two new optional text columns, `about` (the line he reads) and `said` (what is said when it is made). **Its behaviour stays in code, in `Core/BenchMakes.cs`, with home's coders.** A `BenchMakes.Row` keeps only `Id`, `Shown` (its switch), `Done`, `Blocked` and `Made`. The row's `maker` cell names that `Id`. That is the join. Nothing is joined by a name or by an order.

## What changes in which file

| File | Owner | Change |
|---|---|---|
| `Tables/recipes.csv` | office | `about` and `said` columns. Rows for snowshoes, shovel, plate and heater, each with `maker` = its own id. Every stand-in value is marked "home's stand-in, his to tune" in a source note. |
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

One switch, `forest.rows`, OFF, and one new optional column, `when`: a row with `when` = `forest.rows` is used only with the switch on, and one with `!forest.rows` only with it off. So today's clothes row stays (scrap 3 + metal 2), and the decided one, coat + 4 cloth with no metal, stands beside it. The same goes for the bench: today 6 wreck metal, decided logs + metal by weight. A cost by weight is a new kind of part, `log:40kg`: kilograms lying in the station's reach, counted and taken by Reach.

## Not in recipes.csv

The storage box, the stone hearth, the sawing place and the bench are hammer pieces. They get rows in `pieces.csv` (Fable). The `bench` row leaves recipes.csv in the change that lands the hammer. The hammer's own recipe row stays; Fable adds its things.csv row. Left out of the first draft: binoculars, flashbang, bench level 2, hot food, and uses for the flare and the blanket.

## Days

1 to 1.5 days after the yes: the columns, the join, the four rows moved, the rules-based thing test, both lists. The moving lines in home's three files are theirs, one change at the agreed time.
