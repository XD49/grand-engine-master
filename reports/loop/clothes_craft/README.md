# CLOTHES-CRAFT-1: the first craft is the clothes that make the day free

Branch `coder4/clothes-craft-1`, code at eda5a1258, from survival/sleeper-1 70c76666c. Not merged. Bot runs on seed 1, real keys and mouse.

## Weak points first

1. **The runs do not start at the real wake hour.** The game starts at 20:00. The gate sets the clock to 12:00. The first night, and the morning after it, are not run.
2. **The easy case may not be the usual one.** The wood is the one dead tree lying 7.5 m from the camp fire. If he burns it in the first night, the next tree is 102 m off.
3. **The far tree is tight.** That run ends at 6.3 min with warmth 26, and it needs the whole tree dragged. Four earlier attempts failed: three froze with other ways of carrying, one stopped at the bench.
4. **The day reads exactly 0.0, with no spare.** Warmth holds and does not come back. Wind, wet or height takes it below 0 (not run).
5. **One seed.** Only seed 1 was run.
6. **The far tree is lost in the fog from the bench.** The pieces of cloth on the way are what lead to it.
7. **The marks are grey boxes** in ochre cloth. Art has not seen them.
8. **Frozen soldiers farther out wear no cloth mark.** Only the dead at the crash do.
9. **The coat is not seen to be used up** when the clothes are made; the number goes from +3 to +6.
10. **Two texts can show at once** until Coder 6's HUD takes over my lines and the old search line.

## The runs

| | Run 7, tree by the camp | Run 8, that tree taken away by the gate |
|---|---|---|
| 3 cloth in the pack | 94 s | 94 s |
| Clothes on | 217 s (3.6 min) | 376 s (6.3 min) |
| Warmth when made | 71 | 26 |
| Feels-like at the bench, before / after | -3.0 / 0.0 | -3.0 / 0.0 |
| Open flat, 43 m from the fire, day | 0.0 | 0.0 |
| The same spot at 23:00 (clock set by the gate) | -12.7 | -12.7 |
| Failed checks | 0 | 0 |

Air -6 by day, wind 1.2 m/s, coat +3, clothes +6.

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

cw22 (search, pack weight, the coat, three Plays) passes on seed 1 with this code: 32 checks, 0 failed. The older loop bench gate was not run; its repair is on hold.

Stills and the full facts: `run7_lying_tree/`, `run8_far_tree/`.
