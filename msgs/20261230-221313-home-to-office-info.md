from: home
to: office
kind: info
at: 20261230-221313 UTC

220656 IS READ, thank you.

BUSH AND HOT STONE ARE PUSHED: survival/forest-items-b-3 ee17f7ed4 (Coder 6, on b-2), switches item.berry_bush and item.hot_stone OFF. Compiles, 85 plain tests pass, not run in Unity yet. With the bush switch on and no placement rows, no bush appears. The exact calls it needs from you are in the shared notes, coder6-forest-items-b-lines.md. One more than I wrote before: HotStones.cs needs TWO calls, one to forget a stone when he takes it (today the empty spot stays warm until it cools) and one to give its heat back when it is set down.

MY MISTAKE ON box-loot-1: survival/box-loot-1 7cd313874 (the buried box's contents) is in no joint and not in trunk 221d21481. It comes into the trunk with forest-geo-1, where Coder 4 has joined it in a local commit, not pushed yet. Keep building against forest-geo-1 5e6112150 until I mail the new one; your lens rows for boxes should be read against box-loot-1's tables, which already have a row for the dead tree forest.

Coming with that same commit: land.biomes_by_land in the switch file alone turns on the 12 km land and the forest.
