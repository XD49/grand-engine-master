# UI-NEEDS-1, version 2: what the first clothes still need

For CLOTHES-CRAFT-1, asked for by Coder 4. Drawings only. **A proposal: the row is new on the approved HUD.** Nothing approved moves.

![the row](1_needs_row.png)

## Weak points first

- The game has no such row today. It has a block of text at the bench.
- **The price is not settled.** 3 cloth is what the code takes today (`FrozenDead.cs`). SYS-CLOTHES-CRAFT-1 proposes the coat and 3 cloth, or 6 cloth without a coat. That is not approved.
- **The bench wood is not settled.** The game takes 4 pieces of dead wood today. That is the old rule. The director's wood rules of 18 Dec make the stick the wood for all crafting, so I drew sticks. The number 12 is the code's, not his.
- **The row stands above the item bar.** He did not choose that place for the building price: he has to look down, and it covers the body. Cloth has no ghost to stand by, so I still use it for the cloth.
- The step from the pale coat to the clear coat is small. He may not see it. The number and the line carry the meaning.
- The price plate gets a second meaning by the bench ghost: wood laid, not wood he has. He may mix them up.
- The cloth picture is my stand-in. The snow, the man, the body and the bench ghost are my scene.
- Nothing is tried in the game. I do not know if a new player reads it right.

## My pick: the cloth over the slots, the wood by the ghost

Each count stands where he looks for it, so it does not matter which he does first.

| Moment | What shows, and where |
|---|---|
| He looks at a cloth or a frozen body, or the cloth number changes | The row: pale coat, cloth, 0/3 to 2/3 |
| He has enough cloth | The row: clear coat, 3/3, and a pale bench beside it |
| The bench is a ghost and he looks at it, or lays wood | The plate by the ghost: a stick, 0/12 to 11/12. The row does not show |
| The bench stands and he looks at it | The row: coat, his cloth, and at 3/3 a clear bench |

- The row stays 3 seconds after the last change or look, then fades in half a second.
- It does not show while the pack is open, while he aims, or once the clothes are made.
- The plate by the ghost is the approved one of UI-BUILD-COST-1. **Its first number means something else here:** for a wall, 1/3 is what he has. For the bench, 5/12 is what already lies on it. It shows while he looks at the ghost.
- No words. The hold F sign stays beside the bench and is not drawn here.

## If the answers change

- **The game keeps 4 pieces of dead wood:** the plate by the ghost shows `deadwood.png` and 4 short pieces. Nothing else changes.
- **Systems' price is approved:** the coat becomes a real need. Then it is pale until he has a coat, and without a coat the cloth counts to 6. I would draw that again.

## For Coder 6 (px on 1920 x 1080, anchor centre bottom)

| Part | Left | Top | Size |
|---|---|---|---|
| Below 3/3: coat tile | 838 | 876 | 67 x 67 |
| Below 3/3: cloth plate | 911 | 876 | 171 x 52 |
| At 3/3: coat tile, cloth plate, bench tile | 802, 875, 1052 | 876 | as above |
| The line under the plate | same as the plate | 928 | 171 x 15 |

- Picture in the plate: 42 px, 8 from the left and 3 from the top. In a tile: 51 px, 8 from both. Pale = 62 % strength.
- Number: B612 Bold 32 px, middle at 112 from the plate's left and 25 from its top, white 228 234 240. Always both numbers.
- Line: pieces 7 px high, 56 below the plate's top, 7 in from each side, 3 px between. Full = white, empty = 74 80 88.
- It ends at 943. The message line begins at 952.
- Pictures: `cloth.png`, `coat.png`, `bench.png`, `stick.png` in `reports/ui/ui-frame-1/_items/`.
- Contrast of the number: 9.8 in the row by day, 9.8 by the ghost by day, 10.7 by the ghost at night.

## The other two

- **Everything in the row** (version 1): one place for the whole price. But he looks down for every stick while the ghost is in front of him.
- **The row at the right edge:** the middle stays free. But the pick-up list of UI-DROP-1 wants the same place.

## For the director

1. The cloth row just above the slots: yes (my pick) or no?
2. How many sticks does the bench cost? You already said it costs sticks. My pick is 12, the number in the code and on Systems' page. That is one and a half metres of log. The game still takes 4 pieces of dead wood until this is switched.

Whole screens: [cloth by day](2_cloth_day_1080p.png), [wood by the ghost, day](3_wood_at_the_ghost_day_1080p.png), [night](4_wood_at_the_ghost_night_1080p.png), [ready at night](5_ready_night_1080p.png).
Made by `tools/ui-mockups/ui_needs_1.py`. The snow and the bench come from `ui_drop_1_render.py`.
