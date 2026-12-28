# UI-PACK-2: drop, and a full pack

![Drop, and a full pack](1_drop_and_full.png)

**Corrected 24 December** after the Checker's notes: only wood goes into his arms, and the sound must stay.

## Cons first
- The title is far from his mouse. So I added a small arrow on the stack itself.
- The full sign is one more sign to learn, beside the eight states.
- He sees it only when he looks at a thing. Before that, nothing tells him.

## 1. Drop
- With a stack picked up and the mouse outside the pack, the word "pack" turns into `drop 50 sticks`.
- **New from me:** an arrow down on the stack, at his mouse.
- Back over the pack, the title says "pack" again and the arrow goes.
- Over the pack, the bar and the state list on the left, a click never drops. That is in the code today.
- In the game today the title says "stick x50: a place, or outside = drop", all the time.

## 2. Full, without a word
Full means all 40 places are taken, 10 on the bar and 30 in the pack, and the thing fits on no stack.

| | What he sees | Con |
|---|---|---|
| **A, my pick** | A sign beside "take": a pack with things that stick out | One more sign |
| B | The ten places of the bar light up after he presses | He learns it too late, and it looks like a choice |
| C | The sign stands by the ring all the time | A full pack is normal on the way home, so it would stand there for hours |

**With A:**
- **Wood he can carry:** "take" is white. F still works, and the stick goes into his arms, as in the code today.
- **Everything else (stone, reed, tin):** "take" is grey, and it stays on the ground. The code refuses it today too.
- One rule: grey always means that F takes nothing.
- At 600 the plate has the "too heavy" sign, and "F take" is grey. The key gives the dull refused sound.
- Arms full too: grey, with the full pack.
- With the pack open no sign is needed. There is no dark place left.
- The text "the inventory is full" can go.
- **For the coder: keep the refused sound.** Today that text starts it (`LoopInventory.cs:424`), so without the text the sound would go too.

## Decided, or not
- Decided: 40 places, 500 is the limit, 600 is the stop. In the world the stop is not built yet.
- Not decided: everything new here. The arrow, the title, the sign and the grey plate are my proposals.
- The "too heavy" sign on the plate is my pick A from [UI-SIGNS-2](../ui-signs-2/UI-SIGNS-2.md), also not decided.

## What is real
- The world is one real game still. For the full pack I cut it and blew it up 2.1 times. The night is darkened by hand.
- The panel, the bar and the key plate are the approved ones, drawn on top.
- What lies in the full pack is made up. It weighs 470 by the numbers of SYS-CARRY-1.
- Contrast: title 9.5 by day and 10.4 at night, arrow 11.5 and 12.3, sign 12.3 and 11.2.

Whole screens: [drop](2_drop_1080p.png), [full](3_full_1080p.png). Script: `tools/ui-mockups/ui_pack_2.py`.
