# CORE-F-1: F belongs to the thing under the crosshair, and one hold does one thing

Branch coder4/core-f-1. Game code last changed at cff45a55a; the gate at 7d34b93cc. Cut from the play commit 395e1f927.
cff45a55a is the ammo box words fix (BOX-WORD-1), a commit of its own on top.

## Limits first

- Seed 1 only. Nobody has played it; the gate runs it with the real F key and the mouse.
- **The runs of the new rule are batch runs, so there are no new stills.** All five stills are from 13485ec27, the older and wider claim. See "Files".
- Two numbers are stand-ins and wait for the director: the crosshair counts as on the core within **30 cm** of its middle (the ball is 28 cm), and as on another thing within **12 cm** of its edge.
- **Two rifle checks of the life gate are red in batch**, 2 and 2c. The game code before the new rule has the same two reds in batch, so the rule is not the cause. Both were green on 0375cb1cf in a window. They have not been run in a window on the new rule.
- FORCED in the hold gate: noon; he is put at the sleeper; the ice is taken off with no thaw, so no beat and no raid; wood, stones, sticks in his hand, case, box, search place, soldier, rifle and the dropped core are put there by the gate; no patrol; warmth and health held; 30 frames a game second.
- **The sledge is not in the rule** (the Checker, by reading; not run). F ropes it, lets the rope go and moves logs (Loop/LoopHaul.cs TapF). With the crosshair on the sledge and the core in the old aim, the core still has F.
- **A building frame is not in the rule** (the Checker, by reading; not run). F fills it at once (FireScene/Structures/BuildRig.cs) without asking the core, and that hold is not marked as used. So the same hold can go on and take the core.
- Not run: the bench and a dropped bundle under the crosshair. By reading they get F like the rest.
- Not run: a full pack ("no room in the pack"), then the turn to the core. By reading, that hold counts as used too, as the Lead accepted.
- Not run on the newest play branch. A trial merge with 6b1f8b485 clashes only in Editor/CwProbe.cs. CrashWatchPatrol.cs is changed on both sides and merges by itself. Please run -cwCoreF once in batch on the merged commit.
- The life gate's own time limit is 2000 s. I raised it to 3000 s for these runs only; that is not in the branch.

## The rules

- F belongs to the thing under the crosshair: a stick, a stone, the fire for the cold stick in his hand, an ammo case, the ammo box, a search place, a soldier, the bench or a dropped bundle.
- The core has F when the crosshair is on the core. It also has F when nothing else he can take is under the crosshair and the core is within the old 2.8 m and 22 degrees.
- If the crosshair is on both the core and another thing, the core wins.
- A dip keeps F until he lets go or turns to the core. Without this, a stick that caught fire lost F to the core in the middle of the dip.
- A hold that already did something needs a new press. So a used hold never takes the core.
- The rifle within reach still comes first. Prompt order and the 1.2 s hold are unchanged.

## What he sees

| Moment | The prompt |
|---|---|
| Crosshair on another thing beside the core | that thing's own words, "F take stick, dry" |
| Crosshair on the core | F hold to take the core |
| F still down from a hold that did something else | F let go, then hold to take the core |
| F let go after that | F hold to take the core |

The ammo box and the soldier have no prompt plate of their own; their words come on the line over the bar.

## Results

Hold gate on 7d34b93cc: PASS, 82 ok, 0 red.
Same gate on the game code before the new rule (control c9f0a84c2, never to be merged): 56 ok, 26 red.

**New cases: the crosshair on the thing, the core inside its old 2.8 m and 22 degrees**

| Crosshair on | Core beside the aim | New rule | Old rule |
|---|---|---|---|
| a stick, hold | 12 degrees | picked up; core stays | red |
| a stick, tap | not measured | picked up | red |
| a stone | 17 degrees | picked up; core stays | red |
| the fire, cold stick in his hand | 13 degrees | dipped; core stays | red |
| an ammo case | 13 degrees | taken; core stays | red |
| the ammo box | 9 degrees | gives magazines; core stays | red |
| a search place | 9 degrees | searched; core stays | red |
| a frozen soldier | 8 degrees | searched; core stays | red |
| a stick beside a dropped core | 12 degrees | picked up; core stays | red |

- In every row but the tap, the same hold is then turned to the core. It does not take it, and the prompt says to let go first.
- Then a new press with the crosshair on the core takes the core and nothing else, in 1.23 s.
- With the crosshair on a dropped core and a stick beside it, one hold takes the core and leaves the stick.

**The older cases, still green under the new rule**

| Hold | Result |
|---|---|
| 1 only the core there | core after 1.23 s, no wrong line |
| 2 sticks, 3 stones close by, crosshair on the core | only the core |
| 4 cold stick in his hand beside the fire, crosshair on the core | only the core, not dipped |
| 5, 10, 11, 13 wood, case, box, rifle, search or soldier first, then the turn | no core; a new press takes it |
| 6 a case beside him, 7 a search place, 8 a soldier in the same aim | only the core |
| 9 the rifle in reach | the rifle first; a new press takes the core |
| 12 the core comes into the aim in the middle of a search | the search ends at once and the core is taken |

Holds 1 to 4 and 6 to 8 were run with the claim off as well; each time the old fault came back.

**The ammo box words (16):** F held at the box now starts with "from the box: a rifle magazine". With the fix taken off, "nothing under the crosshair" comes back first.

**Life gate on 7d34b93cc:** C3 is ok: the real F, held 1.2 s, takes the core, and the bag says and takes nothing. 2 and 2c are red, as in the limits.

## Seen, not changed

- **The soldier has the same wrong words the box had.** In the middle of his search the line says "nothing under the crosshair" once. The search still ends right. Not in this order; it needs a yes.
- The stick in his hand catches fire by itself when he stands close to the fire. The dip case starts with a cold stick.
- A hold on a stick takes every stick in reach, a tap takes one, as before.

## Files

- New rule: holds_fix_7d34b93cc.txt, life_gate_7d34b93cc_batch.txt.
- Before the new rule, same gate: holds_control_c9f0a84c2.txt, life_gate_control_579067757_batch.txt.
- Older wide claim, kept as history: holds_fix_13485ec27.txt, holds_control_c2a8e4dc4.txt, life_gate_0375cb1cf.txt (in a window, all ok).
- Stills, all from 13485ec27 with the older wide claim: seed1_2_sticks, seed1_2_sticks_claim_off, seed1_3_stones, seed1_4_held_stick, seed1_11_used_hold. They do not show the crosshair rule. seed1_2_sticks_claim_off is not for the director.
