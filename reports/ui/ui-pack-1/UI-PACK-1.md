# UI-PACK-1: using the pack

![Using the pack](1_the_pack.png)

**The order said 10 slots. I drew 10 on the bar and 30 in the pack.** The director decided 40 places on 23 December. The panel is the one from UI-PSD-1 v5, and I changed nothing in it.

**One thing has no recorded yes:** the approved picture had 20 places, with "by hand" on the right. With 30 places I put "by hand" on top. The Checker found no decision for that.

## Cons first
- With the pack open he cannot see his own feet, and the world does not stop.
- Most places show a picture and no name. He must point at a thing to read it.
- With a stack picked up, a click outside throws it on the ground. A wrong click does that too.
- Ten things have no picture yet: metal, cloth, powder, reeds, components, blanket, core, gun mod, ration, coal. I drew flat white stand-ins.

## The clicks
Tab opens and closes the pack. **Corrected 24 December:** the left clicks on places are in the game he plays (`survival/sleeper-1`). Right click and the drop outside are only on Coder 6's branch (`claude/coder6-freeclimb-0f9443`), which is not in that game.

| Click | What happens |
|---|---|
| Left, on a stack | He picks it up. Its old place goes dark |
| Left, on an empty place | He puts it down |
| Left, on the same thing | The stack fills up to its limit, 50 for sticks |
| Left, on another thing | The two change places |
| Left, half a stack on another thing | Refused. In the world he gets no answer today |
| Left, on the metal of the panel | Nothing |
| Right, on a stack | He takes half |
| Right, with a stack picked up | It goes back to its place |
| Left, outside, with a stack picked up | It lands on the ground by him |
| Closing the pack | Nothing is lost. What he picked up is back in its place |

**The keys 1 to 0** take the thing on the bar in his hand. With sticks it is one stick in the hand.

**A clash:** in the gun, siege, swarm and grid scenes the number keys choose the weapon, and the bar gets none (`LoopGun.cs`). The same key cannot do both. The Checker has put this question to the Lead.

## New from me
- **The stack follows the mouse** while he moves it.
- **The title while he moves a stack.** Today it says "stick x50: a place, or outside = drop". I would drop that line. With the mouse outside the pack it says `drop 50 sticks`, so a wrong click is less likely. I did not draw this.
- **A refused sound in the pack.** The pack code has none today.
1. **A name line.** He points at a thing, and the word "pack" turns into `metal, 6 x 20 = 120`. It needs no new box. He then sees why metal is the heavy one.
2. **A dark old place while he moves a stack.** So he sees where it came from.
3. **What he wears, as one column on the left:** body, face, back, feet. The list is agreed since 16 December, the look is not.

## Too heavy
- Over 500 the number turns red. He walks slowly, with no run, no jump and no dodge. His stamina does not come back. This is decided.
- At 600 nothing more goes in. This is decided too.
- **Not built in the world.** The slow walk and the stop at 600 work only in the playground. In the world only the red number and the sign work.
- With the pack closed, the weight sign by the ring says it. Which states get a sign is still open on the board.

## Full
- 30 of 30: a thing he already has still goes on its stack. A new small thing goes into his arms, as in the code today.
- Gun mods fill the pack before the weight does, because each takes its own place.
- I drew no word for "full".

## My picks
- **Name line: yes.** It is small and it answers "why so heavy".
- **The column for clothes: not yet.** Today only the coat can be worn. Three places would stay empty. It should come with the second thing he can wear.

## What is real
- **Corrected 24 December** after the Checker's notes.
- Half weights are rounded up: 336.5 shows as 337.
- The world is one real game still, not cut. The old grey body is in it. "Today in the game" is a real screen, with nothing drawn on it.
- The panel, the bar and the signs lie on top. The mouse arrow is drawn.
- The warmth and the states are example numbers.
- The weights come from SYS-CARRY-1 and are not play-tested. The weight of a flake is my guess.
- The night is the day still, darkened by hand.
- Contrast: weight 15.2, red weight 7.7, name line 9.4. The empty signs for clothes are faint on purpose, 2.3.

Whole screens: [the pack](2_pack_1080p.png), [moving](3_moving_1080p.png), [full](4_full_1080p.png), [what he wears](5_worn_1080p.png), [too heavy at night](6_night_1080p.png). Script: `tools/ui-mockups/ui_pack_1.py`.
