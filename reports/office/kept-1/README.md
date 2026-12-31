# KEPT-1: ids, the one store, picked items in shadow

Branch `office/kept-1`, from the trunk at 923c1fb4a. Design: `reports/office/kept-changes-1/KEPT-CHANGES-DESIGN.md`
(sections 1-3, 5 step 0 and the shadow of step 1, 6). Switch `kept.store`, OFF. All checks below ran on 28f616cbe.

## What is in it

- `GrandEngine/Assets/_Survival/Kept/` (new, own asmdef): grown ids, made ids, the one store, pairing at load, the
  save section `KTH1`, the switch.
- `Items/` (ours): every grown thing carries its id; with the switch ON a taken thing also gets a row in the store,
  beside today's list, and at every save the two are compared. Today's list still decides everything the player sees.
- Three lines in home's files, with home's yes, and only these:
  - `One/OneSave.cs:87` `KeptSave.WriteTail(w);` before `return pages;`
  - `One/OneSave.cs:100` `KeptSave.ReadTail(rd);` before `return r;` in `ReadWorld`
  - `One/GE.Survival.One.asmdef`: the reference `GE.Survival.Kept`
- `OWNERS.md` line for Kept, entry in `reports/gate/SWITCHES.md`. No row in numbers.csv.

## Proof list (design section 6)

| Proof | Where | Result |
|---|---|---|
| A million made ids from four makers, no clash | test `A_million_made_ids_from_four_makers_never_clash` | green |
| Grown ids equal on two runs and with the order shuffled | test, and `land.txt` seeds 1-8 | green |
| Every grown id unique, seeds 1-8, with count, fullest cell, closest equal pair | `land.txt` | green, 302 to 877 things a seed |
| Every birth place nudged 1 mm: rows pair as before | test, and `land.txt` seeds 1-8 | green, none dropped |
| An equal thing added to a cell with a taken one | test `An_equal_thing_added_to_a_cell_...` | green |
| Split, join, move, become keep section 2's rules | four tests | green |
| Save, load, save gives the same bytes | test, `land.txt`, `scene_seeds_*.txt` | green |
| Switch OFF: the save is today's file to the byte, 0 bytes written | test `Switch_off_the_world_save_is_todays_file_to_the_byte` (frozen host, today's writer copied from the trunk) | green |
| Switch OFF in Play: no store, no id, no byte, no compare | `off.txt` | green |
| Switch ON, seeds 1-8: pick, pages leave and come back, save, load | `scene_seeds_1-4.txt`, `scene_seeds_5-8.txt` | 0 differences at every point, all 8 seeds |
| A `SOW1` file of today's build loads with the switch ON | same files, "after loading today's file" | green, 8 of 8 rows paired |
| A save made with the switch ON loads on today's reader | test `A_save_made_with_the_switch_on_loads_on_todays_reader` | green |
| An old, cut, newer or damaged section never blocks a load | test `An_old_a_cut_or_a_newer_section_never_blocks_a_load`: cut at every byte, newer version, other bytes, wrong length, an id twice, a lying count | green: world loads as today, one log line, the store keeps what the pages gave |

Gate lines: `gate-28f616cbe.txt` (compile, switches list 32 = 32, 62 of 62 Kept and Items tests, the Play checks).

Land figures: the fullest 0.25 m cell on any seed holds 2 equal things; the closest equal pair is two cobbles
1.71 cm apart (seed 7). So the rank among equal things in a cell is needed on real land.

## Weak points

- The Play check takes 8 things a seed near the start. More things, farther out, and several saves in a row are not tried.
- A row read from a page that came in without an items entry and left again is counted "far", not compared.
- Hiding a kind in the item table makes its rows wait for a pair; they are kept, not dropped.
- By-hand things (the wood laid by the game) have no row yet: agreed, not in this piece.
- The wood counter (`Fire/WoodFire.cs`) still stands: it goes with made ids in a later piece.
- `ItemsRig.Taken` is not cleared on a new seed (today's behaviour, seen in passing, not touched).
- The batch check ignores errors from the editor's own search index (`UnityEditor.Search`), which fails once on a new Library.

## Not tested

- The whole trunk gate (other folders' tests and the default Play steps): only compile, the switches list, the Kept
  and Items tests and the Kept checks ran.
- A real save file from the director's PC: the old-file proofs use files written by this build with the switch off,
  and today's writer copied into the test.
- More than one maker in Play (players): made ids are only proven in tests.
- ba5cb764f on this branch does not compile (a comment cut a line); 28f616cbe mends it.
