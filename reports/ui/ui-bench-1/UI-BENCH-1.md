# UI-BENCH-1: making things at the bench

![Making things at the bench](1_the_bench.png)

## Cons first
- The pack, the states and the bench are open together. That covers about a third of the screen.
- The world does not stop. He does not see a raid that comes from the right.
- The list has four rows. With a fifth recipe it must scroll.
- Eight things have no picture yet: magazine, powder tin, metal, cloth, reeds, log, pickaxe, sledge. I drew flat white stand-ins.
- One click feels less like work than holding a key.

## How it works
1. He looks at the bench and clicks it. F also works, as today.
2. The pack he knows opens (UI-PSD-1 v5, not changed). The bench opens on the right, flush to the edge.
3. Top: what he can make. Grey = not yet, so he sees what to look for.
4. Below it: what the chosen thing needs. Enough: only the price. Not enough: `1/4` and a white line.
5. Last: the button. One click, and it fills in 3 s. A second click stops it, and nothing is lost.
6. If he walks away from the bench, it closes.
7. While the sign "make" is up, the click belongs to the bench, so he does not swing the axe. With the gun up to his eye, the click still fires. This rule is my proposal.

## Materials from near by
- The pack, the ground within 5 m, and a box at home count together. The box is a proposal in SYS-CARRY-1.
- The pieces that count get a thin pale line in the world, also under snow. He decided the highlight on 11 December.
- Wood in the places of the fire never counts, and gets no line.

## Every click gets an answer
| Click | He sees | He hears |
|---|---|---|
| Make | The button fills | Work on the bench |
| Done, a magazine | The spare count goes from 3 to 4. Powder and metal go down | A press clicks |
| Done, a magazine, but he has 6 spare | It lies on the bench | The same |
| Done, warm clothes | He wears them at once, as in the game today | Cloth |
| Done, a sledge | It stands beside the bench, as in the game today | Wood set down |
| Done, a pickaxe | It lands in the pack, and its place lights up for 1 s. Pack full: it lies on the bench | The thing itself |
| Not enough | Nothing moves | The dull refused sound, already in the game |

**The coat for the clothes:** the one he wears counts, and so does one in the pack. This is my proposal. In the pictures it is in the pack.

## My pick
**The list on the right.** New players know it from Valheim, and every thing has a name.

The other way puts all of it in the pack, one row higher. It shows more of the world and needs less mouse. But only the chosen thing has a name, and ten recipes is the most. [Picture](5_other_way_1080p.png)

## Decided, or not
- Decided: he clicks the bench, tools are apart from building, things near by count.
- Decided: ammo is the first thing he makes, and the bench turns a coat into warm clothes.
- Not decided, numbers from Systems to tune in play: 1 powder and 1 metal for 45 rounds, and 3 cloth for the clothes. In the game today the clothes cost 3 cloth and no coat.
- **Two changes against SYS-WRECK-1:** it says hold for 3 s, and I drew one click. It lets the magazine lie on the bench, and I send it to the gun.
- The 3 s are its number for the magazine only. I use them for all four things.
- In the game today: the sledge costs 4 logs and 6 reeds, and the bench shows a plain text box.
- Not decided: the pickaxe. It is a proposal from Systems. Its price, 4 metal and 2 sticks, is my guess.

## What is real
- **Corrected 24 December** after the Checker's notes: where each thing lands, what is decided, and the weight in the pack.
- The world is one real game still. I mirrored it, cut it, and blew it up 1.6 times. The bench and the body are grey test shapes. The log is in the still.
- The bench panel is put together from Art's own metal of the pack and the state list. Art should make a proper one.
- The night is the day still, darkened by hand.
- Contrast: names 9.0 to 9.9, prices 9.9 to 10.6, grey names 4.1 to 4.5.

Whole screens: [he has all of it](2_bench_1080p.png), [something is missing](3_missing_1080p.png), [night](4_night_1080p.png). Script: `tools/ui-mockups/ui_bench_1.py`.
