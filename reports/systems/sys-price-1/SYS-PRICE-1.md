# SYS-PRICE-1: the bench's first prices, one table

For the Lead, UI and the coders. It replaces the guesses in `reports/ui/ui-bench-1/UI-BENCH-1.md`.
Picture: `SYS-PRICE-1_sheet.png`. "In the game" means branch `survival/one-1` at `1e017d397`.

**Changed 24 Dec:** the director approved the pickaxe, and that it needs one part that a machine drops (SYS-COAL-2). So it is now 4 metal, 2 sticks and 1 machine part.

## 1. Gaps and cons first

- **The pickaxe now waits for a fight.** A player who avoids every machine never gets stone or coal.
- **The machine part is not an item in the game yet.** Machines drop only scrap, and that counts as cloth today.
- **No price has been felt in play.** Even the decided one is a number to tune.
- **Only two of the four recipes exist in the game:** the clothes and the sledge. The magazine and the pickaxe do not.
- **Powder runs out, not metal.** The crash site holds one powder. So he makes one magazine there, and no more until the next wreck. If that is too tight, the fix is more powder in wrecks, not a lower price.
- **The clothes get dearer than today for a man without a coat.** 6 cloth, not 3. That is three to six bodies.
- **Machine scrap counts as cloth today.** Killed machines drop the same item. The fix is on `survival/raid-fix-1` (`f5e2dfbbb`), not merged. Until then the clothes' price means nothing.
- **A gun made at the bench has no price here.** That it can be made is decided. Its parts are not.

## 2. The table

| At the bench | Price | He gets | What is decided | In the game today | Mine |
|---|---|---|---|---|---|
| **Magazine** | **1 powder + 1 metal** | 45 rounds | The recipe, and that it is the first thing he makes. The numbers are to be tuned | Nothing | - |
| **Warm clothes, with a coat** | **The coat + 3 cloth** | +6 degrees, worn at once | The coat gives +3 as found. The bench makes it +6 | 3 cloth, no coat, +6 | The 3 cloth |
| **Warm clothes, without a coat** | **6 cloth** | The same | Nothing | 3 cloth | All of it |
| **Pickaxe** | **4 metal + 2 sticks + 1 machine part** | Opens stone and coal | The pickaxe, and the 1 part from a machine | Nothing | The 4 and 2. They were UI's guess, and I keep them |
| **Sledge** | **4 logs + 6 reeds** | 800 of load | Not found as decided | The same price | Nothing. Keep it |

**For all of them**

| Rule | Pick | Today, or said before |
|---|---|---|
| **How** | One click, then 3 s. A second click stops it, and nothing is lost | I said hold for 3 s in SYS-WRECK-1. UI's click is better. I drop the hold |
| **What counts** | The pack, and what lies within **5 m** of the bench | The game counts only logs, within 4.5 m. One number for all is simpler |
| **A box at home** | Counts too, once boxes exist | A proposal in SYS-CARRY-1 |
| **Wood laid in the fire** | Never counts | UI's rule. Keep it |
| **Where it goes** | The magazine to his spares, or on the bench if he has 6. Clothes on him. Pickaxe in the pack. Sledge beside the bench | I said the magazine stays on the bench. UI's way is better |

**Before the bench, for completeness:** the bench is 12 sticks, and the axe is 1 stick and 1 stone. Both are in the game. Leave them.

## 3. Why these numbers

**Clothes: one rule, not two recipes.** The price is 6 cloth, and a coat counts as 3 of them.
- The coat gives half the warmth, so it is worth half the price.
- One line on the bench is enough. It shows the coat if he has one, worn or in the pack.
- After a death he has lost both. Then six cloth is a way back that does not need a second coat.
- **Change it in the game only together with the coat.** Until the coat exists, 3 cloth stays.

**Pickaxe: 4 metal.**
- His first day's pack brings home about 8 metal. The pickaxe takes half.
- The other 4 are four magazines, if he has the powder. So he feels the choice but is not stopped.
- At 8 metal it would eat the whole first trip. At 2 he would not notice it.
- It must never need coal, or he cannot get coal.

**Pickaxe: 1 machine part.**
- He must win a fight first. So coal does not come on day two, before wood has asked anything of him.
- **Every machine he can meet early must be able to give it.** How often it drops is not set. My pick: the first machine he kills always drops one.

**Sledge: 4 logs and 6 reeds.** The price is the work. He carries four logs home in his arms, and that is the reason to want a sledge.

**Does the first day pay for all of it?**

| | Needs | First day has |
|---|---|---|
| Metal | 5 (magazine 1, pickaxe 4) | 8 |
| Powder | 1 | 1 |
| Cloth, with the coat | 3 | 4 on the crash site. On the first evening the careful player has 2, the greedy one 1 |
| Sticks | 15 (bench 12, axe 1, pickaxe 2) | 40 |
| Reeds | 6 | 6 |
| Logs | 4 | From the axe, one at a time |

Everything fits, except the machine part. The first day gives none unless he kills a machine. So the pickaxe comes after his first fight, on purpose. **Reeds and powder have nothing to spare,** so the Level Designer should not lower them. These amounts are my own plan and not measured on the land.

## 4. What the coders change

1. **Magazine:** a new recipe.
2. **Pickaxe:** a new recipe, approved. It needs the machine part as an item first, and stone or coal to mine. It is not part of the first sleeper proof.
3. **Clothes:** 6 cloth, a coat counts as 3. With the coat, not before.
4. **Reach:** 5 m for every material (`benchLogReachM` is 4.5, logs only).
5. **Merge the fix that parts cloth from scrap first.**

## 5. Not verified

- **The 8 metal and the 40 sticks** are my own first-day plan (SYS-CARRY-1), not a measured day.
- **3 s for the sledge** may feel too quick for a thing that size. Watch it in play.
- **A pickaxe of 8 weight from 80 of metal** is odd on paper. I leave it: tools in the hand weigh nothing anyway.

## 6. For the director

Nothing. The pickaxe and its machine part are approved. The other numbers are to try.
