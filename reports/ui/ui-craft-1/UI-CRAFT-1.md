# UI-CRAFT-1: crafting, gear, a found coat, loot on a heap

UI Designer, 26 Dec 2026. **Version 4.** The director approved version 2 on 26 December. New since then: green and red as he asked (v3), and what is in reach of the bench (v4). He has not seen the new pictures yet. **Version 2 came after the Checker's notes** (`reports/qa/ui-craft-1/CHECK.md`): the wind rule, the weight, the heat pack and the labels are corrected. Pictures only. Nothing was run in Unity, and nothing here asks for code before he has played the combined world.

## APPROVED by the director, 26 Dec (his answers came through the Lead)

- **Gear: layout A**, the list on the left. Layout B is dropped.
- **Found coat: enough to choose by**, with his note: "Can we add green number for better stats and red for worst stats when comparing ?" Drawn in pictures 8 to 10. **Picture 8 replaces picture 6.**
- **Heap:** only gear has a name.
- **Bench:** the first number of *has / needs* counts his pack, the ground and chests within 5 m of the bench together. Drawn in picture 11.
- Still pictures only: no code before he has played the combined world.

### What is in reach of the bench (version 4, new)

![In reach](11_bench_in_reach_1080p.png)

**Weak points first**
1. **The game has no chest, and none is ordered.** The box in the picture is an old stand-in of Art's. The build has no bench panel either, and counts only logs, within 4.5 m.
2. **"Chest 3" does not say which chest.** With five chests he must look for himself. For crafting he never needs to know.
3. **It is one more line of small text on the card.** So it shows only when he needs it.
4. **It adds a line to a card he has approved.** The number is his decision. The small line is the Lead's pick and mine, so he should see it once.

**One number, and where it lies only when he points.** That is the Lead's pick and mine.
- He points at the picture on the bench and the card opens, as approved. It says *Cloth 5 / 3*.
- Under the name stands one small line: *Pack 1, ground 1, chest 3*.
- In such a row the number stands up beside the name, as on the panel *Worn*. So the two never touch: tried with 1197 / 20 and *Pack 99, ground 99, chest 999*.
- A place with nothing in it is left out.
- **A crate counts as a chest and the line says "chest" for it too.** Two words for the same thing would only make him wonder. My pick.
- **A coat or gun with good modifiers counts only when it is in his pack.** The bench never takes one by itself (Systems' pick in CRAFT-1). So one that lies in a chest is not in the number and not in the line. Else the picture would be bright and the click would fail.
- **If all of it is on him, there is no line.** Then the card is the approved one, unchanged.
- "Pack" means the pack and the item bar together.
- He does not have to point at the row itself. He could not: the card closes when the mouse leaves the picture.
- What he lacks looks as before: grey, with the white line. The small line then goes grey too. Tried, not in a picture here.

**What it uses first:** pack, then ground, then chest. That is Systems' pick in CRAFT-1, and the line has the same order. In the picture his one cloth goes first, then the one on the ground, then one from the chest.

CRAFT-1 also says the screen shows "in the chest" beside the number. This page draws the screen, so its wording counts: *chest 3*, under the name. Systems' page should follow.

**Left out, and why**
- A split on the bench list itself: bright or grey is enough there.
- A light on the chest in the world: it would be a new sign, and he does not have to go there.
- "Within 5 m" as a text: the number says what counts now.

The panel *Worn* is in this picture because gear A stands there at the bench too. Pictures 1 and 3 stay right for everything else.

Made by `tools/ui-mockups/ui_reach_1.py`.

### Green and red (version 3)

**Weak points first**
1. **Found clothes with their own lines are not in the build.** The second coat, "Dead gunner's coat", and all its numbers are my examples too.
2. **To many colour-blind players green and red are both a kind of yellow** (picture 10). For them the colour does little, so the mark has to do the work. It may never be left out.
3. **The red is a light red.** A deeper red sank into the steel for eyes weak in red. Even now it is the faintest number on the panel: contrast 4.3 against the steel for most eyes, about 3.5 for them.
4. **An orange-red coat has an orange-red name over red numbers.** They are near each other. The mark keeps them apart: only numbers have one.
5. **For eyes weak in red, the approved orange-red of the grade is dim on steel** (contrast 2.5). That is the grade colour of UI-DROP-1, so I did not touch it. The four small cuts under the name still show the grade.
6. **The eyes are computed**, at full strength. No colour-blind person has looked at it.

**The rule**

| This one is | Number | Mark |
|---|---|---|
| Better | Green (130, 235, 110) | Point up |
| Worse | Light red (255, 128, 122) | Point down |
| The same | White | None |

- Only the number under *This* has colour. His own stays white.
- **The mark means better or worse, not more or less.** So each line should be worded so that more is better. "Stamina back 10 % faster" is good; "tired for 3 s" is not. This is for whoever writes the lines.
- **Red here is an exception he asked for.** It opens red for nothing else. The reds that were there stay: danger, the life bar, and the pack's weight when he carries too much. That weight stands on this same screen. What he lacks at the bench stays grey with a white line.
- Green is on this screen only in the comparison. In the world the building ghost is green when a piece fits: the same meaning, good.

**In the thin-line look of the map** (picture 9): it holds, and reads better than on steel: green 13.6, red 8.3. It is a test of the colours only. The steel panel stays the approved one.

| Picture | |
|---|---|
| `8_compare_green_red_1080p.png` | The approved panel with the colours |
| `9_compare_black_look_1080p.png` | The same in the thin-line look, with an orange-red coat |
| `10_compare_other_eyes.png` | Three panels, seen by four kinds of eyes |

Made by `tools/ui-mockups/ui_compare_1.py`.

---

*Below is version 2, as the director saw it. Where it differs, the block above counts.*

## Weak points first

1. **Almost nothing shown here is in the build.** The build makes warm clothes with one press of F. It has no bench panel, no list of worn things, no clothes with their own lines and no core lining. Its clothes only add degrees: that made clothes stop wind up to 2 m/s is decided, not built. About one dead machine in five leaves a small grey scrap, with no name and no light, and all bodies are gone after 8 s.
2. **The list at the bench is an example.** The ten things come from Systems' SYS-GEAR-1, which is not approved. The prices shown are the warm clothes (coat and 3 cloth, agreed) and the pickaxe (4 metal, 2 sticks, 1 machine part, marked approved in SYS-GEAR-1). The bench price, 4 thin dead wood, follows the build. SYS-GEAR-1 says 12 sticks: that is still open with the Lead.
3. **Every number on the found coat is mine.** That includes its two lines and their names. It also stops no wind, and that is my guess: the decided rule names only the made clothes (2 m/s) and the flight suit (4 m/s). Finds with modifiers are decided, but no numbers exist.
4. **Gear A makes the left edge tall.** With three signs below it, it fills the left edge from the middle of the screen down. A fourth worn row would still fit; much more would not.
5. **Pictures 1 and 2 do not show the Worn panel.** Picture 3 does. If gear A is picked, the panel stands on the left at the bench too.
6. **The heap is a guess at the look.** I rendered it with the build's own shape for a dead machine: a box with four legs up. The big one is the same box made larger. The real big one is not designed.
7. **The blue light reads well here because the day is clear.** I did not draw this heap in fog or at night. UI-DROP-1 has those two.
8. **The rifle in the crash has a teal light and a teal name in the build today.** In picture 7 teal means ammo and scrap, and gear has the colour of its grade, as UI-DROP-1. If picture 7 is right, the crash rifle must change to white or its grade's colour.
9. **The three signs on the left are examples.** The still has a fire, but no roof and no hot meal. The build shows no signs there while the pack is open. The pack, the item bar and the weight are examples too.

**Real:** the world, the fire, the top dial, the bars and the gun block, from a still of the combined world (`survival/sleeper-1`, 1920 x 1080). The darkening with the pack open is measured from the build (0.70).
**Laid in by me:** the bench, the grey body with its heat pack (an old test model of Art's), the heap, the drops and their light.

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
- A row for the heater: it is never taken off, so it is on the body in B and nowhere in A.
- Armour: no such number is decided.

## 3. A found coat against his own (`6_found_coat_1080p.png`)

**One glance:** is it better than mine? The two columns stand side by side, *on you* and *this*. A white mark up is better, a grey mark down is worse.
- The colour is only in the name and the coat's own lines. The small cuts under the name say the same without colour.
- At the same time his own row lights up on the left.
- A click puts it on at once, and the old one goes into its place in the pack. Reasoned, not drawn, and not decided.

**Left out, and why:** green and red for better and worse (red is danger, and some eyes cannot tell them apart), one total score (warmer against windproof is his choice to make), weight (worn clothes weigh nothing, so it must not look like a cost), and how good each line could have been (no numbers yet).

## 4. Loot on a heap (`7_loot_heap_1080p.png`)

**One glance:** where in the heap is something worth a hand. Only gear has a name, in its colour. Ammo and scrap have a small teal light and a small picture, and he walks over them.
- F stands only on the nearest one.
- Things lie in front of the heap, not inside it. If they fall between the bodies, the names stay but the light is hidden. Whoever builds it must push them out.

**Left out, and why:** a name on every body (thirteen names is a wall of words), a mark on searched bodies (searching a body is not designed), and a warning that it is gone by night (I would ask that only after he has lost loot once).

## For the director

1. **Bench:** A is already locked and is my pick. B, with names, is only there because two layouts were asked for. The Lead may leave this question out.
2. **Gear:** A list on the left (my pick), or B page with a body?
3. **Found coat:** is this enough to choose by?
4. **Heap:** do names only on gear feel right?

Made by `tools/ui-mockups/ui_craft_1.py` and `ui_craft_1_render.py`.
