# CORE-F-1: one hold of F at the core does one thing

Branch coder4/core-f-1. Game code last changed at 0375cb1cf; the gate at 13485ec27. Cut from the play commit 395e1f927.

## Limits first

- Seed 1 only. Nobody has played it; it is run by the gate, with the real F key and the mouse.
- FORCED in the hold gate: noon; he is put at the sleeper; the ice is taken off with no thaw, so no beat and no raid; wood, stones, case, box, search place, soldier and rifle are put there by the gate; no patrol; warmth and health held; 30 frames a game second.
- Not run: a full pack ("no room in the pack"), then the turn to the core. By reading, that hold counts as used too, as the Lead accepted.
- Not run: a core he has dropped. By reading, it has the same claim on F.
- Not run on the newest play branch. A trial merge with 6b1f8b485 clashes only in Editor/CwProbe.cs. Coder 3's next mend also touches CrashWatchPatrol.cs, so please run -cwCoreF once on the merged commit.
- The life gate's own time limit is 2000 s. I raised it to 3000 s for this run only; that is not in the branch.

## What he sees

| Moment | The prompt at the core |
|---|---|
| The core in his aim and in reach | F hold to take the core |
| F still down from a hold that did something else | F let go, then hold to take the core |
| F let go after that | F hold to take the core |

It is the same plate with other words. See seed1_11_used_hold.png.

## The rules

- While he aims at the core within reach, the core owns F. The bag, wood, stones, the held stick, the ammo case, the ammo box, search places and the frozen soldier give way.
- "Aims at the core" is wide: within 2.8 m, and within 22 degrees to each side. Up and down do not count. So beside a freed core he cannot pick up or dip while he faces it, even with the crosshair on the thing on the ground. He has to turn away. The width is old; that it shuts the rest out is new.
- The rifle within reach still comes first. Prompt order and the 1.2 s hold are unchanged.
- A hold that already took something, or was answered with "no room in the pack" or with a search that found nothing, needs a new press (the Lead, 27 Dec).
- A bag hold that found nothing still goes on to the core, as before.

## Results

Hold gate on the fix: PASS, 45 checks green.
The same gate on the game code before the last mend (control, c2a8e4dc4, never to be merged): 18 red.
Holds 1 to 4 and 6 to 8 were also run with the claim switched off; each time the old fault came back.
"Claim off" switches off only the claim. The new-press rule and its prompt stay on, so the still seed1_2_sticks_claim_off shows the new prompt, and its own words "the game before the mend" are not exact. Not for the director.

| Hold | On the fix | Without it |
|---|---|---|
| 1 nothing else under the aim | core after 1.23 s, no wrong line | "nothing under the crosshair" (claim off) |
| 2 sticks under the aim | only the core; 3 sticks stay | takes the sticks, not the core (claim off) |
| 3 stones under the aim | only the core; the stones stay | takes 3 stones, not the core (claim off) |
| 4 a cold stick in his hand, the burning fire in the aim | only the core; not dipped | dips the stick, no core (claim off) |
| 5 wood first, then the turn | no core; a new press takes it | the core was safe here already; the prompt looked ready and dead (control) |
| 6 a case in reach | only the core | empties the case (claim off) |
| 7 a search place, 8 a soldier in the aim | only the core | searches it in the same hold and takes the core too (claim off) |
| 9 the rifle in reach | the rifle first; a new press takes the core | the prompt looked ready and dead (control) |
| 10 a case, 11 the ammo box first, then the turn | no core; a new press takes it | the same hold took the core too (control) |
| 12 the core comes into the aim in the middle of a search | the search ends at once | the search went on for 50 more looks of the gate (control) |
| 13 rifle, search, soldier first, then the turn | no core; a new press takes it | the same hold took the core too (control) |

Life gate on 0375cb1cf: all ok. C3 reads the drawn prompt "F hold to take the core", holds the real F for 1.2 s, and the bag says nothing and takes nothing. An earlier run, on a6d778e36, had one red (2c: a shot at a far machine met a dead tree); the two runs after it did not.

## Seen, not changed

- The stick in his hand catches fire by itself when he stands this close to the fire. It was cold when the hold began, and it was not dipped.
- With a frozen soldier in the same aim as the core, the line over the bar still says "a frozen soldier: hold F to search" beside the core's prompt.
- In hold 13, away from the core, one hold on the soldier also got "the split log is burning: no fire in the pack". The bag and the soldier both answered. That is outside this order.

## Files

holds_fix_13485ec27.txt, holds_control_c2a8e4dc4.txt, life_gate_0375cb1cf.txt; stills seed1_2_sticks, seed1_2_sticks_claim_off, seed1_3_stones, seed1_4_held_stick, seed1_11_used_hold.
