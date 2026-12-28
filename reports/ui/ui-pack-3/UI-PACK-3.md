# UI-PACK-3: how the mouse works in the pack

![The mouse in the pack](1_the_mouse.png)

The order called this UI-PACK-2. That number was already used, for "drop" and the full pack.

**Corrected after the Checker's notes:** my column "Today" was wrong for the game he plays.

## Cons first
- **Not in the game he plays:** every right click, Shift + left, double left, 1 to 0 over a thing, Q over a thing, and dropping with a click outside. Nor is the pack panel in the pictures.
- **Nothing on the screen teaches these clicks.** Minecraft does not either. A player who never played it will only find left click.
- **Right click changes its meaning** against Coder 6's new screen. There it takes the picked-up stack back. In Minecraft it puts one down.
- Q is next to Tab, so he can drop a thing by mistake. It then lies in front of him.
- The world does not stop while he sorts his pack.

## What we take
- **"Played now"** is the game he plays, branch `survival/sleeper-1` (`LoopInventory.cs`). There the pack reads only the left button.
- **"New screen"** is Coder 6's branch, `claude/coder6-freeclimb-0f9443` (`WorldHud.cs`). It is not in the game he plays.

| Mouse or key | In Minecraft | Played now | We take |
|---|---|---|---|
| **Left** on a stack | Picks it up | The same | Keep |
| **Left**, stack picked up, on a free place | Puts it all down | The same | Keep |
| **Left**, stack picked up, on the same thing | Fills that stack up | The same | Keep |
| **Left**, stack picked up, on another thing | The two change places | The same | Keep |
| **Right** on a stack | Takes half | Nothing. New screen: the same | Take it over from the new screen |
| **Right**, stack picked up, on a place | **Puts one down** | Nothing. New screen: takes the stack back | **New**: one down |
| **Shift + left** | **It jumps** to the other side: pack, bar or chest | Nothing | **New** |
| **Double left** | Gathers the same thing from all places into one stack | Picks up and puts down | **New** |
| **1 to 0**, mouse over a thing | It changes places with that place on the bar | Takes the bar thing in his hand | **New**, only with the pack open |
| **Q**, mouse over a thing | Drops one | Puts down what is in his arms | **New**: one falls out. Held: the whole stack |
| **Left** outside, stack picked up | Drops it all | Nothing. New screen: the same | Take it over from the new screen |
| **Right** outside, stack picked up | Drops one | Nothing. New screen: takes the stack back | **New**: drops one |
| Hold **left** and sweep | Spreads the stack evenly | Nothing | **No** |
| Hold **right** and sweep | One on each place | Nothing | **No** |
| **Shift + double left** | All stacks of one kind jump | Nothing | **Later**, with the storage box |

- **Why no sweeping:** Minecraft needs it to lay things out in its crafting square. We have no such square.
- **Taking it back:** he puts it on its dark place, or closes the pack. Then it goes home by itself, as on the new screen.
- **Q over nothing** does what it does today: it puts down what is in his arms.
- **Q with a stack on the mouse** does nothing. A click outside drops that stack.
- **Q held** is ours. Minecraft uses Ctrl + Q for the whole stack. In our world, Q already means "a press puts one down, held puts all down".

## Clashes with our own rules

**"By hand" (axe and bench, on top of the pack)**
- It looks like places, but it is two things he can make. A click there makes the thing.
- **With a stack picked up, a click there must do nothing.** Otherwise he makes an axe when he misses a place.
- Nothing jumps there with Shift. In Minecraft that spot is a crafting square he puts things into. Players may try that here.

**What he holds in his hand**
- The bar place he chose is in his hand. If he moves that thing away, his hand must show the new one.
- Sticks go to the hand one at a time, so the bar counts one less. A double click must not take the stick out of his hand.
- With the pack open, 1 to 0 move things. They must not change the weapon at the same time. The clash of these keys in the gun scenes is still open.

**Weight**
- Minecraft has no weight. So it never says no to a quick move, only "no place".
- **What hangs on the mouse still weighs.** Picking up a stack does not make him lighter. Dropping it does.
- **Shift + left from a box stops at 600.** As many go over as fit, and the rest stays in the box. With none: the refused sound.
- **It may go past 500. Hold F does not** (SYS-CARRY-1), so that he goes over only by choice. Hold F sweeps up all that is near. Shift + left is one stack that he points at, so I count it as his choice. The number turns red.
- **Not built yet:** the stop at 600 and the slow walk over 500.
- Q is the quick way back under 500. One metal is 20.

**Drop**
- In Minecraft a dropped stack is one small thing, and he picks it up when he walks over it.
- With us it lies there until he takes it with F. 50 dropped sticks are 50 real sticks on the snow. The rest lies as one bundle.
- I would keep that. It fits our world, and a stick on the snow can burn.

**Coal** has a limit of 5 lumps in the pack. Shift + left must stop there too.

## Question for the director
**Do we take the table as it stands?** My pick: yes. If it is too much at once, the first three to build are Shift + left, right click for one, and Q.

## What is real
- The world is one real game still, with the old grey body. The panel and the bar are the approved ones, drawn on top.
- The white key labels are only for this page. They are not on his screen.
- What lies in the pack is made up. The weights are from SYS-CARRY-1.
- "Played now" and "new screen" are read in the code of the two branches. I did not play them.
- **SYS-CARRY-1 has a key that puts away everything the box already holds.** It stays. Shift + double left would be the same for one kind only, so it can wait.
- The storage box is in SYS-CARRY-1. Its screen is not drawn yet.
- Minecraft is read from its wiki, for the PC version with a mouse. **From memory:** that left outside drops all and right outside drops one. The wiki only says that a click outside drops.

Sources: [Minecraft inventory](https://minecraft.wiki/w/Inventory), [Minecraft controls](https://minecraft.wiki/w/Controls).

Whole screens: [Shift + left](2_shift_1080p.png), [one by one](3_one_by_one_1080p.png), [drop one](4_drop_one_1080p.png). Script: `tools/ui-mockups/ui_pack_3.py`.
