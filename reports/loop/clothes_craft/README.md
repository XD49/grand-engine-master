# CLOTHES-CRAFT-1: the first craft is the clothes that make the day free

Branch `coder4/clothes-craft-1`, from survival/sleeper-1. Not merged. Bot runs on seed 1, real keys and mouse.

The runs were made at a645c16d7, when the gate was called cw34. It is cw40 now; Coder 3 has 32 to 39. Only the name and test code of other gates changed after the runs; cw40 is compiled, not run again.

## Weak points first

1. **The first night is not run.** The runs start at 12:00, as the director's sleeper play does by its own start line. (An earlier version of this page called 12:00 a weak point because the game starts at 20:00. That was wrong for his play.) If the first night comes into the play, it must be run again from there.
2. **The easy case may not be the usual one.** The wood is the one dead tree lying 7.5 m from the camp fire. If he burns it, the next tree is 102 m off.
3. **The far tree is tight.** That run ends at 5.9 to 6.3 min with warmth 26 to 31, and it needs the whole tree dragged. Four earlier attempts failed: three froze with other ways of carrying, one stopped at the bench.
4. **The day reads exactly 0.0, with no spare.** Warmth holds and does not come back. Wind, wet or height takes it below 0 (not run).
5. **One seed.** Only seed 1 was run.
6. **The far tree is lost in the fog from the bench.** The pieces of cloth on the way are what lead to it.
7. **The marks are grey boxes** in ochre cloth. Art has not seen them.
8. **Frozen soldiers farther out wear no cloth mark.** Only the dead at the crash do.
9. **The coat is not seen to be used up** when the clothes are made; the number goes from +3 to +6.
10. **Two texts can show at once** until Coder 6's HUD takes over my lines and the old search line.

11. **Without the coat the marks run out.** The price is then 6 cloth, the dead at the crash hold 4, and the soldiers farther out wear no mark. Neither run tried it.

12. **Each run has a fight with a machine during the cloth search.** In run 9 he goes from 88 rounds to 47, in run 10 from 88 to 80.

## The runs

| | Run 9, tree by the camp | Run 10, that tree taken away by the gate |
|---|---|---|
| 3 cloth in the pack | 94 s | 94 s |
| Clothes on | 219 s (3.6 min) | 354 s (5.9 min) |
| Warmth when made | 71 | 31 |
| Feels-like at the bench, before / after | -3.0 / 0.0 | -3.0 / 0.0 |
| Open flat, 43 m from the fire, day | 0.0 | 0.0 |
| The same spot at 23:00 (clock set by the gate) | -12.7 | -12.7 |
| Failed checks | 0 | 0 |

Air -6 by day, wind 1.2 m/s, coat +3, clothes +6.

Runs 7 and 8 were the same two cases on the older base: 217 s with warmth 71, and 376 s with warmth 26, 0 failed.

Runs 1-6 came before: 1, 2 and 3 froze to death, 4 stopped at the cutting, 5 and 6 made the clothes (6 with one failed check: a second tree was marked while the first fell; repaired).

## Why he likely did not find it

As read: the craft was in the build he played (8ca10b18a is in 923aeb373), but the line that says what cloth is for was lost in the crash world. It said only "found: cloth", and the need showed only at a bench already built. That this is why he missed it is a guess.

## What was built

- The dead at the crash who carry cloth wear a strip of it, and it is gone once taken.
- The line at each find says what the cloth is for and how much is there: "warm clothes: 2 / 3".
- With enough cloth, the bench's ghost stands by itself near the wake spot, with cloth on it.
- The dead tree lying near the camp wears the cloth. Beside it: "this dead tree fits the bench: cut it to length with the axe".
- Without enough wood lying near, the nearest dead tree that fits wears it, with cloth on the way, and the line says to drag the whole tree by its end.
- The ghost guides the cut at that tree also when it is farther than the axe's usual reach to a bench.
- `Core/CraftAsk.cs` holds what is needed, what is there and where the next step is, for the HUD.

## For the director (stand-ins and open numbers)

- Price: coat + 3 cloth, or 6 cloth without the coat. From Systems' page; the UI page says not approved.
- Mine, by eye: cloth on the way every 15 m, strips 0.8 m on the dead and 1.4 m on a tree, bench 3 m from the wake spot, lying wood counted within 20 m of the bench.
- The Level Designer's layout with 1 cloth at the crash is still open and is not built.

## At the merge (Coder 3)

`ClothesTeach.OnGUI` needs `if (!OldHud.Tests) return;` once survival/hud-sleeper-1 is in. `OldHud` is only on that branch.

## The older search gate

cw22 (search, pack weight, the coat, three Plays; it needs `-cw19 -cw22`) passes on seed 1 with this code: 32 checks, 0 failed. Its output is `facts22_search_gate_seed1.txt`. The older loop bench gate was not run; its repair is on hold.

## The files

- `run9_lying_tree/` and `run10_far_tree/`: stills and facts. What the gate forced is written on every still.
- The facts file of run 10 also holds run 9; run 10 is the last block.
- Runs 1 to 8 are in the facts files of the commit before (4b51f6b6f).
