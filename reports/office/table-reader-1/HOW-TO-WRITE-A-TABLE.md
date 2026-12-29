# How to write a table

TABLE-READER-1 (home's order, mail 20261229-061812). For anyone listing things, recipes, loot or enemies as data.
The reader is `Core/TableReader.cs`, beside the balance sheet's reader (`Core/SheetRows.cs`), not inside it.

## One file per table

- Each table is one csv file in `GrandEngine/Assets/StreamingAssets/Tables/`, named after the table: `things.csv`, `recipes.csv`.
- **The first line names the columns.** The first column is always `id`.
- **Each line after it is one row**: one thing, one recipe. A new row needs **no code line**: add the line, save, press Play.
- Every scene loads the tables as Play starts: the crash world and every playground.

## What a cell can hold

Each column has a kind and its limits, written once in code by the area that owns the table (its `<Area>Tables.cs`). The file must fit them.

| Kind | Write it like | Rules |
|---|---|---|
| id | `cobble` | small letters, digits and `_`; no two rows with the same id |
| text | `Hammer stone` or `"Dark, wet stone"` | put a cell in double quotes if it has a comma; `""` inside quotes is one `"` |
| number | `2.5` | a **point** for decimals, never a comma, whatever the Windows region says; between the column's lowest and highest |
| whole number | `50` | no decimals; between the column's lowest and highest |
| list | `stone;tool;heavy` | items split by `;`; at most the column's longest list; may be empty |
| pairs | `stick:4;cloth:1` | id, `:`, amount; pairs split by `;`. Each amount within the column's limits (whole numbers unless the column says otherwise); no id twice in one cell; every id needs its amount. **The ids are not checked** against another table (things.csv) yet |

An empty cell is allowed only where the column says so (then it takes the column's default).

## One example

The test table `example.csv`, which nothing in the game reads yet:

```
id,name,kg,stack,tags,parts
cobble,Cobble,2,50,stone;tool,
test_twig,"Twig, test",0.4,20,wood,
test_bundle,Test bundle,1,5,,test_twig:4;cobble:1
```

The ids are made up for the test (`test_twig` is no real thing; sticks in real recipes are counted, with no weight).

Its columns, in code: `id`; `name` text up to 40 letters; `kg` number 0 to 500; `stack` whole number 1 to 999; `tags` list of at most 8, may be empty; `parts` pairs of at most 6, each amount a whole number 1 to 99, may be empty.

## When a row is wrong

- **One bad row refuses the whole file.** The game then uses the last good copy of that table on this PC (kept each time the file loads clean), as the balance sheet does. With no good copy yet, the table is empty and the game says so.
- The Console names the **file, the line and the column**, for example:
  `TABLE example.csv refused: line 3 (id test_twig), column kg: "0,4" is not a number (use a point: 0.4)`
- Refused for: a bad number, a number over or under its limits, a doubled id, a missing column, a column the table does not have, an empty file, a line with too many or too few cells; in a pairs cell, an id twice, an id with no amount, an amount outside its limits.
- A file saved by Notepad "with BOM", and Windows line ends, are fine.

## Adding a new table

The area that owns it adds one class with its columns and one assembly line, as for sheet rows:

```csharp
[assembly: GE.Survival.Core.TablesFrom(typeof(GE.Survival.Items.ItemsTables))]
static class ItemsTables
{
    static void Tables() => GE.Survival.Core.TableReader.Define(new GE.Survival.Core.TableSpec("things")
        .Text("name", maxLen: 40).Number("kg", 0f, 500f).Whole("stack", 1, 999).List("tags", maxItems: 8, mayBeEmpty: true)
        .Pairs("parts", 1f, 99f, maxItems: 6));
}
```

Code reads it with `TableReader.Get("things")`: its rows by id, each cell by column name (`row.Pairs("parts")` gives the id and amount pairs in file order).
