# UI-PACK-3: how the mouse works in the pack

![The mouse in the pack](1_the_mouse.png)

The order called this UI-PACK-2. That number was already used, for "drop" and the full pack.

## Cons first
- **Nothing on the screen teaches these clicks.** Minecraft does not either. A player who never played it will only find left click.
- **Right click changes its meaning.** Today, with a stack picked up, it takes the stack back. In Minecraft it puts one down.
- Q is next to Tab, so he can drop a thing by mistake. It then lies in front of him.
- The world does not stop while he sorts his pack.

## What we take
"Today" is what our game does now.

| Mouse or key | In Minecraft | Today | We take |
|---|---|---|---|
| **Left** on a stack | Picks it up | The same | Keep |
| **Left**, stack picked up, on a free place | Puts it all down | The same | Keep |
| **Left**, stack picked up, on the same thing | Fills that stack up | The same | Keep |
| **Left**, stack picked up, on another thing | The two change places | The same | Keep |
| **Right** on a stack | Takes half | The same | Keep |
| **Right**, stack picked up, on a place | **Puts one down** | Takes the stack back | **Change** to one down |
| **Shift + left** | **It jumps** to the other side: pack, bar or chest | Nothing | **New** |
| **Double left** | Gathers the same thing from all places into one stack | Picks up and puts down | **New** |
| **1 to 0**, mouse over a thing | It changes places with that place on the bar | Takes the bar thing in his hand | **New**, only with the pack open |
| **Q**, mouse over a thing | Drops one | Puts down what is in his arms | **New**: one falls out. Held: the whole stack |
| **Left** outside, stack picked up | Drops it all | The same | Keep |
| **Right** outside, stack picked up | Drops one | Takes the stack back | **Change** to one |
| Hold **left** and sweep | Spreads the stack evenly | Nothing | **No** |
| Hold **right** and sweep | One on each place | Nothing | **No** |
| **Shift + double left** | All stacks of one kind jump | Nothing | **Later**, with the storage box |

- **Why no sweeping:** Minecraft needs it to lay things out in its crafting square. We have no such square.
- **Taking it back:** he puts it on its dark place, or closes the pack. Then it goes home by itself, as today.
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
- Between 500 and 600 it goes on, and the number turns red. He chose it, so I would not stop him.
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
- "Today" is read in the code (`LoopInventory.cs`, and the clicks listed in UI-PACK-1). I did not play it.
- The storage box is in SYS-CARRY-1. Its screen is not drawn yet.
- Minecraft is read from its wiki, for the PC version with a mouse. **From memory:** that left outside drops all and right outside drops one. The wiki only says that a click outside drops.

Sources: [Minecraft inventory](https://minecraft.wiki/w/Inventory), [Minecraft controls](https://minecraft.wiki/w/Controls).

Whole screens: [Shift + left](2_shift_1080p.png), [one by one](3_one_by_one_1080p.png), [drop one](4_drop_one_1080p.png). Script: `tools/ui-mockups/ui_pack_3.py`.
