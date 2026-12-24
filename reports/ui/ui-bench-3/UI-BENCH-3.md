# UI-BENCH-3: the bench as pictures in tabs, with a card

![The bench as pictures in tabs](1_grid_and_card.png)

The order called this UI-BENCH-2. That number was already used, for the bench with 10 and 20 rows. This page replaces that one, not UI-BENCH-1.

**All of UI-BENCH-1 stays, but for the button:** the click belongs to the bench, the worn coat counts, wood and metal near by count, and walking away closes it.

## Cons first
- **Not in the game today:** this whole panel. The game's bench shows a plain text box.
- **A picture has no name.** He must point at it to read it. The old list had a name on every row.
- **Versions of one gun look almost the same** at 57 px. In the gun tab, "rifle 2" and "rifle 3" are hard to tell apart.
- More than half of a late tab is grey with a hatch. That is a busy picture.
- Dark things get lost on dark metal. I made the pictures lighter by hand. Art has to do that for real.
- The card covers a part of the world while he points.
- Making ten of one thing is ten clicks and 30 s.

## What the three games do

The two middle columns are my own judgement. The linked pages only describe the menus.

| | At 10 things | At 200 things | What I took |
|---|---|---|---|
| **Minecraft** | Good: the book shows what he can make with one switch, "craftable only" | Bad: a page holds 20, so it is about 10 pages. He types a name to find a thing | Hiding what he has never met (see "Not decided") |
| **Factorio** | Bad: tabs with two things in them | Good: one grid, few tabs, every thing always in the same place. A picture he cannot make is grey. Pointing shows the price, and what he lacks is red | The grid, the tabs, the card, the fixed places |
| **Subnautica** | Good: big signs, a few kinds | Bad: kind, then kind, then thing. Each try is three steps. Players called it cluttered in 2017 | A thing he lacks shows its price too. Not the tree |

- All three make a thing with a click on it. Factorio also lines up more clicks, and its right click makes five.
- Players of Subnautica asked for a mark on each kind that shows if something in it can be made. Our white dot does that.

## How ours works
1. He clicks the bench. The pack opens as today, and the bench beside it.
2. **Up to 18 things: one page, no tabs.** That is my own rule. The order asked for tabs, so the first play would show none. Tabs from the start are just as easy.
3. **From 19: six tabs.** Gun, body, tools, camp, parts, machines. The panel then keeps one size.
4. **A thing never changes its place.** So his hand learns it. New things come at the end of their tab.
5. **He points: the card comes.** Name, what it does, and one row for each thing it takes: what he has / what it takes.
6. **Not enough:** the picture is grey with a hatch, as on the build ghost. In the card a white line stands over what he lacks.
7. **One click on the picture makes it, in 3 s.** Only the magazine's 3 s are from Systems. The others are my guess. The picture itself fills. A second click stops it, and nothing is lost.
8. A white dot on a tab: something in there can be made now.

**New against UI-BENCH-1:** the wide "make" button is gone. He clicks the thing itself.

## The two layouts

| | 1. At the right edge, **my pick** | 2. Above the pack |
|---|---|---|
| Places in a tab | 5 rows of 6 = 30 | 3 rows of 10 = 30 |
| For it | The place he said yes to. His body and the left of the world stay free. The card covers the right end of the bench | The same ten columns as the pack and the bar. The mouse moves less |
| Against it | The mouse travels from the pack to the edge | It covers the bench and the middle, where a machine would come from |
| 10 things | [picture](2_right_10_1080p.png) | [picture](4_middle_10_1080p.png) |
| 153 things | [picture](3_right_late_1080p.png), [at night](6_right_late_night_1080p.png) | [picture](5_middle_late_1080p.png) |

**When it is too small:** 6 tabs of 30 hold 180. After that a tab scrolls.

## Questions for the director
1. **Which layout?** My pick: 1, at the right edge.
2. **A click on the picture makes it, with no button?** My pick: yes. If no, the button comes back as one more row under the grid.

## Not decided, and not asked now
- **Things he has not met yet.** I would not show them at all, as Minecraft does with its recipes. All 153 here are met.
- **Search by name.** Both Minecraft and Factorio have it. I would wait until a real tab feels too full.
- **Many of one thing.** An idea: shift and click goes on until he stops it or runs out. Not drawn.
- **How versions of one gun are told apart.** It needs a talk with Art when the gun levels are real.

## What is real
- The world is the same real game still as in UI-BENCH-1: mirrored, cut, blown up 1.6 times. The night is darkened by hand.
- The metal is Art's own pack panel and state list, cut and put together again.
- **143 of the 153 things are my examples to fill the grid.** They are not proposals for the game. Nor are the old factory machines among them.
- 17 pictures are Art's own models. Some of these are from the old factory game. The others are my stand-ins, made in Blender.
- Which things are grey is made up. The prices of the magazine and the pickaxe are from SYS-PRICE-1. The other two cards are made up.
- Contrast of the names on the card: 9.2 by day, 10.2 at night.
- **The research:** I read the pages below, and did not play the games for it. From memory: a Minecraft page holds 20, and how the red of a missing recipe looks. The Subnautica wiki could not be opened. What I say of it comes from a guide and a forum.

Sources: [Minecraft recipe book](https://minecraft.wiki/w/Recipe_book), [Factorio crafting](https://wiki.factorio.com/Crafting), [Factorio controls](https://wiki.factorio.com/Controls), [Subnautica guide](https://www.gamepressure.com/subnautica/items-how-to-craft/zda921), [Subnautica forum, 2017](https://forums.unknownworlds.com/discussion/147163/fabricator-categories-ease-of-use).

Scripts: `tools/ui-mockups/ui_bench_3.py`, `tools/ui-mockups/ui_bench_3_items.py`.
