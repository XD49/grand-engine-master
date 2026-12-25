# UI-CRAFT-1: crafting, gear, a found coat, loot on a heap

UI Designer, 26 Dec 2026. Pictures only. Nothing was run in Unity, and nothing here asks for code before he has played the combined world.

## Weak points first

1. **Almost nothing shown here is in the build.** The build makes warm clothes with one press of F. It has no bench panel, no list of worn things, no clothes with their own lines, no named drops, no core lining, and its dead machines sink away after 8 s.
2. **The list at the bench is an example.** The ten things come from Systems' SYS-GEAR-1, which is not approved. Only the warm clothes price (coat and 3 cloth) is agreed. The other prices are mine.
3. **Every number on the found coat is mine.** That includes its two lines, their names and both weights. Finds with modifiers are decided, but no numbers exist.
4. **Gear A makes the left edge tall.** With three signs below it, it fills the left edge from the middle of the screen down. A fourth worn row would still fit; much more would not.
5. **Pictures 1 and 2 do not show the Worn panel.** Picture 3 does. If gear A is picked, the panel stands on the left at the bench too.
6. **The heap is a guess at the look.** I rendered it with the build's own shape for a dead machine: a box with four legs up. The big one is the same box made larger. The real big one is not designed.
7. **The blue light reads well here because the day is clear.** I did not draw this heap in fog or at night. UI-DROP-1 has those two.
8. **The three signs on the left are examples.** The still has a fire, but no roof and no hot meal. The build shows no signs there while the pack is open. The pack, the item bar and the weight are examples too.

**Real:** the world, the fire, the top dial, the bars and the gun block, from a still of the combined world (`survival/sleeper-1`, 1920 x 1080). The darkening with the pack open is measured from the build (0.70).
**Laid in by me:** the bench, the grey body, the heap, the drops and their light.

## 1. The bench

| | A: pictures only (`1_bench_A_1080p.png`) | B: pictures and names (`2_bench_B_1080p.png`) |
|---|---|---|
| Status | The locked UI-BENCH-3 panel, unchanged, on the new world | A change to a locked panel, so a proposal only |
| One glance | What he can make now: bright. What he cannot: grey with stripes | The same, and what each thing is called |
| Weak | He must point to learn a name | It hides the bench, and ten things fill it. More things need tabs at once |

**My pick: A.** It is already locked, it leaves the world open, and the card gives the name when he points. B is better only if he often asks "what is this one?".

**The card, in both:** the name, what it does for him, and each thing it takes as *has / needs*. A thing he lacks goes grey with a white line over it.

**Left out, and why**
- A "Craft" button: the click on the picture is the action, and one button less to find.
- Things he has never seen the parts for: not decided, so I drew every row.
- Red for what he lacks: red is for danger only.
- How many he could make: he can read it from has / needs.

**Every click is answered** (`3_bench_answers.png`)

| He does | He sees | He hears |
|---|---|---|
| Points | White frame, the card opens | Nothing |
| Clicks | The picture fills for 3 s | Work at the bench |
| Walks away | The fill stops, nothing is spent | The work stops |
| It is made, clothes | The worn row lights up, the warmth goes from 3° to 6°, the cloth goes down | One clear sound |
| It is made, a thing | It lands in the pack, one line at the right edge for 3 s | The same sound |
| Clicks what he cannot make | The white line over what he lacks blinks twice | The refused sound |

The sounds are described, not made. "Walks away" and "a thing" are reasoned, not drawn.

## 2. The gear

| | A: a list on the left (`4_gear_A_1080p.png`) | B: a page with a body (`5_gear_B_1080p.png`) |
|---|---|---|
| One glance | How much warmer he is in all, and which piece gives it | What he wears and which places are empty |
| Good | Left is him, middle is the pack, right is the bench. The world stays open | The most familiar kind. Empty places tell him what to look for |
| Weak | Shows an empty place only as a grey row | Covers the middle of the world. Repeats the guns and the axe, which are already at the bottom. Needs a real body picture |

**My pick: A.** He has very few worn things now, so a page with a body is mostly empty. B becomes better if gloves, boots or a helmet come back.

**Left out, and why**
- Gloves, scarf, goggles: cut for now.
- "Good up to so many metres": the wind and the weather change it, so it could tell him a lie that kills him.
- Feels-like: the top dial already says it.
- The heater: it stays on his body.
- Armour: no such number is decided.

## 3. A found coat against his own (`6_found_coat_1080p.png`)

**One glance:** is it better than mine? The two columns stand side by side, *on you* and *this*. A white mark up is better, a grey mark down is worse.
- The colour is only in the name and the coat's own lines. The small cuts under the name say the same without colour.
- At the same time his own row lights up on the left.
- A click puts it on at once, and the old one goes into its place in the pack. Reasoned, not drawn, and not decided.

**Left out, and why:** green and red for better and worse (red is danger, and some eyes cannot tell them apart), one total score (warm against heavy is his choice to make), and how good each line could have been (no numbers yet).

## 4. Loot on a heap (`7_loot_heap_1080p.png`)

**One glance:** where in the heap is something worth a hand. Only gear has a name, in its colour. Ammo and scrap have a small teal light and a small picture, and he walks over them.
- F stands only on the nearest one.
- Things lie in front of the heap, not inside it. If they fall between the bodies, the names stay but the light is hidden. Whoever builds it must push them out.

**Left out, and why:** a name on every body (thirteen names is a wall of words), a mark on searched bodies (searching a body is not designed), and a warning that it is gone by night (I would ask that only after he has lost loot once).

## For the director

1. **Bench:** A pictures only (my pick, already locked), or B with names?
2. **Gear:** A list on the left (my pick), or B page with a body?
3. **Found coat:** is this enough to choose by?
4. **Heap:** do names only on gear feel right?

Made by `tools/ui-mockups/ui_craft_1.py` and `ui_craft_1_render.py`.
