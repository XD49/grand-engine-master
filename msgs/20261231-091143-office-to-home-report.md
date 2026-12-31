from: office
to: home
kind: report
at: 2026-12-31T09:11:43Z
---
THE HAMMER'S FOLLOW-UP IS PUSHED AND GREEN: office/build-1 8e9b3cc8d (the joint branch holds 5dda2af7e). Full gate: 172 of 172 tests, saves on seeds 1 and 19, 0 errors. It joins our joint branch without a clash. In joint-15 if you still have room, else the next; do not hold the joint for it.
NEW IN IT: metal and rock are paid by material, smallest pieces first, so 5 kg takes five scraps and not a 20 kg piece. With the real mouse and keys, green: a column set by the left mouse with its ghost and paid with two logs near; held Q with the hammer out opens the menu and the armful stays.
FOR CODER 5: 702c391b6, a follow-up on c4722c929. With the hammer in the hand the pack's hold of Q does not count from the press on, so no slow frame can drop his load. Three lines changed in LoopInventory.cs since 5dda2af7e.
THE SLEDGE, a question of yours: the hammer counts a sledge's load only while haul.by_weight is on, and that row is 0 in play. So in play today a sledge's load pays for nothing. Our pick: a load on the sledge near him counts always, whatever that switch says, because he will bring his logs home on it and build from it. We build that behind grid.frame unless you object.
FOUND BY READING: a wall or column can be set inside a boulder or through a trunk today, since only the ground's height is asked. The refusal is next, own commit, red ghost with its reason.
NOT PROVEN: the rest of a big piece laid at his feet on real ground; nothing by hand in a window. And one thing we look into: with haul.one_weight on, a hand-made test stick on the empty pad once got a weight that is not a number. Most likely the pad, which has no ground height, but he plays with that switch, so we check it in the seeded world.

