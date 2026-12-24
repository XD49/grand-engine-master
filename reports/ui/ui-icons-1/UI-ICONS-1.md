# UI-ICONS-1: order for Art, missing item pictures

![The order](1_order_for_art.png)

**Corrected 24 December** after the Checker's notes on the magazine, the component and the core.

## Cons first
- Eight of the 14 things have no model. Art must make these from nothing.
- For the other six I used old models of Art's. Nobody has said yes to them for this job.
- What a component and a gun mod look like is my guess. Nobody has decided it.
- **The component is several pictures, not one.** Each enemy type drops its own named part (DECISIONS, 20 December).
- Real pictures beside flat signs look unfinished. So the rest should follow soon after the first three.

## The three that matter first
1. **Powder tin**
2. **Magazine**
3. **Cloth**

He meets all three on the first evening (SYS-WRECK-1: ammo case and bodies). Powder and the magazine are also his first craft.

## No model yet, in this order
Pack = pack and bar. Price = what a thing costs at the bench. List = what he can make there. Held with the mouse: 72 px for all that go in the pack.

| | Thing | px on screen | Must not look like | What helps |
|---|---|---|---|---|
| 1 | Powder tin | pack 59, price 57 | food tin, ration bar | Tall, a screw cap, a drop of powder |
| 2 | Magazine | pack 59, list 59 | injector, gun mod | Curved, brass tips at the top |
| 3 | Cloth | pack 59, price 57 | blanket, coat | A torn, loose rag |
| 4 | Reeds | pack 59, price 57 | stick, kindling | A tied bunch with brown heads |
| 5 | Blanket | pack 59 | cloth, coat | A roll with two straps |
| 6 | Core | pack 59 | injector, food tin | A round drum, spokes and a fan in front, amber inside. White light is only the Watcher |
| 7 | Gun mod | pack 59 | magazine, injector | A short part with a thread. One shape is enough now |
| 8 | Ration bar | pack 59 | matches, powder tin | A flat bar in paper, one end open |

## Art has a model already
| Thing | px on screen | Model | Verdict |
|---|---|---|---|
| Metal | pack 59, price 57 | `Props/Pickups/ScrapChunk/d0_256_A` | Works as it is |
| Pickaxe | pack 59, list 59 | `Props/Pick/d0_256` | Works as it is |
| Sledge | list 59 | `Buildings/Sledge/d0_512_A` | Works as it is |
| Coal | pack 59 | `Props/Pickups/CoalHeap/d0_256_A` | I cut it free from its snow. Four clean lumps are better |
| Component | pack 59 | `Props/Pickups/ScrapChunk/d0_256_C` | A machine arm, only a stand-in. One picture for each enemy type |
| Log | price 57 | `Props/Pickups/LogPile/d0_256_A` | Looks like a pipe. It needs bark and a pale cut end |

## Three things Art should know
- **Magazine:** SYS-CARRY-1 gives it a weight and a stack of 6. So it may lie in the pack too, not only on the bench list.
- **Component:** the scrap talk names springs, wire and small machine pieces. Wait with these until the enemy types and their parts are named.
- **Core:** on 15 December the director liked the core from Art's older boards, with a fan inside. Art built that drum for the fire maker (22 cm). It is not locked for this game's raids. My pick: start from it.

## How a picture must be
- 276 x 276 px, clear background. Check it at 59 px on dark metal.
- One long thing lies from bottom left to top right. Heaps and boxes lie flat.
- The bottom right corner stays quiet: the count stands there.
- Not clean, not new. No red, no white glow.
- A model is best. Then my script takes the picture.

## Older stand-ins, not in this order
- No model: injector, flare, matches, flake, loose stone. Coat: cut off a body. Rifle: the game's grey boxes.
- Kindling: Art has made a model since (ART-KINDLING-1). I can take its picture.
- They already look like things, so they can wait.

## What is real
- The six pictures are made in Blender from Art's models. Art's files were only read. The log is drawn 1.3 times as thick.
- The pack is drawn by me on a real game still: [whole screen](2_pack_1080p.png).

Scripts: `tools/ui-mockups/ui_icons_1.py`, `tools/ui-mockups/ui_icons_1_items.py`.
