# CORE-F-1: F belongs to the thing under the crosshair, and one hold does one thing

Branch coder4/core-f-1. Game code last changed at ab4673bca; the gate at f41f62890. Cut from the play commit 395e1f927. It replaces 7a8a9c873.
This round (the Lead's mend order): the sledge, a building frame and the buried box are in the rule, a hold that fills a frame is used up, and the soldier's wrong line is gone (ab4673bca, a commit of its own).

## Limits first

- Seed 1 only. Nobody has played it; the gate runs it with the real F key and the mouse.
- **All runs of the new rule are batch runs, so there are no new stills.** All five stills are from 13485ec27, the older and wider claim. See "Files".
- Two numbers are stand-ins and wait for the director: the crosshair counts as on the core within **30 cm** of its middle (the ball is 28 cm), and as on another thing within **12 cm** of its edge.
- **Two rifle checks of the life gate are red in batch**, 2 and 2c. The game code before the new rule has the same two reds in batch, so the rule is not the cause. Both were green on 0375cb1cf in a window. They have not been run in a window on the new rule. On this round's game code the life gate was run once, on 34f14647c: C3 is ok, 2 and 2c are red again.
- FORCED in the hold gate: noon; he is put at the sleeper; the ice is taken off with no thaw, so no beat and no raid; wood, stones, sticks in his hand, case, box, search place, soldier, rifle and the dropped core are put there by the gate; no patrol; warmth and health held; 30 frames a game second.
- FORCED in the new cases: a sledge (nothing in this world makes one yet), kept from sliding and turned by the gate; a log, a branch and a post put into his hands; the bench ghost, a bundle and the lean-to frame laid there; the buried box moved 407 m to the core.
- **Building frames have no working keys in this world today.** The bag switches them off every frame. The gate switched them on for its case, so the frame mend cannot be met in the play yet.
- With a branch in his hands, the fire lies in the same aim as the bench. Both count, so that case does not show the bench alone. The case with empty hands does.
- The frame has the same fire beside it. So the gate also asks the frame by itself, and it claims the crosshair.
- A thing whose F would only be refused (a full sledge, a slot the piece does not fit) does not keep F from the core.
- **Run on the play branch (27 Dec): PASS, 124 ok, 0 red, one batch run, seed 1.** The code is join 16 (743659fa7) with only the gate changed (884250b4e on coder4/core-f-play16). Output: `holds_play16_884250b4e.txt`.
- That run holds the three cases that were missing here: a new bench he is setting down, a frame he is still setting down, and the buried box **dug in part**. Three scoops took the snow from 43 to 25 cm. Then the gate cleared the rest itself before the box was opened.
- FORCED for these cases: the gate starts the setting down of the bench, switches the frame's keys on, moves the buried box beside the core, heaps the snow on it, and clears what is left of that snow.
- **A small fault on the screen, not mended.** With the crosshair on the core, the line over the bar can still name another use of F. With a new bench in front of him it says "left mouse or F: set the bench here". Beside the box under snow it says "a buried box: hold F to dig it out". The prompt then says "F hold to take the core", and only the core is taken. So that line is wrong at that moment. Mending it is a change of game code, for the Lead to order.
- On my own branch the same gate passed twice: `holds_bbeaac843_a.txt` and `holds_bbeaac843_b.txt`. With the crosshair rule taken out it gives 29 reds, so it can fail: `holds_control_4f1fa0118.txt`. The control is commit 4f1fa0118: the game code without the rule, with the gate file as it was in 3b3b1cce8, before case 4's search was moved.
- Not run: a full pack ("no room in the pack"), then the turn to the core. By reading, that hold counts as used too, as the Lead accepted.
- The life gate's own time limit is 2000 s. I raised it to 3000 s for these runs only; that is not in the branch.

## The rules

- F belongs to the thing under the crosshair: a stick, a stone, the fire for the cold stick in his hand, an ammo case, the ammo box, a search place, a soldier, the buried box, the sledge, a building frame, the bench or a dropped bundle.
- The core has F when the crosshair is on the core. It also has F when nothing else he can take is under the crosshair and the core is within the old 2.8 m and 22 degrees.
- If the crosshair is on both the core and another thing, the core wins.
- A dip keeps F until he lets go or turns to the core. Without this, a stick that caught fire lost F to the core in the middle of the dip.
- A hold that already did something needs a new press. So a used hold never takes the core. A press on a frame counts, also when the frame refuses the piece.
- The rifle within reach still comes first. Prompt order and the 1.2 s hold are unchanged.

## The rule is general now
It lives in one place, `Core/FKey.cs`. A new thing needs two lines, not a new case:
- a test in `CrossHas`: is it under the crosshair, in reach and usable now;
- a call to `Acted` when its F did something.

Still by hand: a new thing that leaves out either line is not covered, and nothing warns about it. An open craft list is not in the rule.

## What he sees

| Moment | The prompt |
|---|---|
| Crosshair on another thing beside the core | that thing's own words, "F take stick, dry" |
| Crosshair on the core | F hold to take the core |
| F still down from a hold that did something else | F let go, then hold to take the core |
| F let go after that | F hold to take the core |

The ammo box, the soldier, the buried box, the sledge and the bench have no F plate of their own; their words come on the line over the bar.

## Results

Hold gate on f41f62890, seed 1, run twice: PASS both times, 106 ok, 0 red.
Same gate on the game code of 7a8a9c873 (control 8d37acc79, never to be merged): 92 ok, 14 red.
- 12 of the 14 are the sledge, the frame and the buried box; 1 is the soldier's words.
- The last (16) is not a fault of the old code: there the gate cannot switch the ammo box fix off, because the switch has another name.

**This round's cases: the crosshair on the thing, the core inside its old 2.8 m and 22 degrees**

| Crosshair on | Core beside the aim | New rule | Old rule (7a8a9c873) |
|---|---|---|---|
| the sledge, tap: the rope | 17 degrees | rope in his hand; core stays | red |
| the sledge, tap: let go | 17 degrees | rope let go; core stays | red |
| the sledge, tap: a log on | 17 degrees | laid on; core stays | red |
| the sledge, tap: a log off | 16 degrees | taken off; core stays | red |
| the bench, tap, empty hands | 20 degrees | says what it needs; core stays | same |
| the bench, tap, a branch in his hands | 19 degrees | branch goes in; core stays | same |
| a dropped bundle, tap | 17 degrees | taken; core stays | same |
| a building frame, hold | 9 degrees | slot filled; core stays | red |
| the buried box, hold | 20 degrees | opened; core stays | red |

- The frame and the box: the same hold is then turned to the core and does not take it. The prompt says to let go first.
- After each one, a new press with the crosshair on the core takes the core and nothing else, in 1.23 s.
- With the rope in his hand, a hold on the core takes the core and the rope stays.
- The bench and the bundle were already in the rule on 7a8a9c873, only not run.

**The first round's cases (run on 7d34b93cc; old rule = the game code before the crosshair rule, 06c16b7a3)**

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

**The soldier's words (18):** F held at him says "searching..." and then what was found. "Nothing under the crosshair" no longer comes in between; with the fix taken off it is back.

**Life gate on 34f14647c:** C3 is ok: the real F, held 1.2 s, takes the core, and the bag says and takes nothing. 2 and 2c are red, as in the limits.

**Red runs on the way, all from how the gate staged it; no game code changed after ab4673bca:**
- ab4673bca, 7 red, and 34f14647c, 3 red: the sledge slid away, the log was too thin, the bundle and the frame did not lie where the case needs them.
- 83e120790, 1 red: the sledge was turned in number only, so front (rope) or back (log off) was a toss-up. Now it is really turned.
- 8f159c49a, 3 red: case 4 looked for his stand every 40 cm and stepped over the place where fire and core are both in the aim. Now every 10 cm. The check is the same.

## Seen, not changed

- The stick in his hand catches fire by itself when he stands close to the fire. The dip case starts with a cold stick.
- A hold on a stick takes every stick in reach, a tap takes one, as before.

## Files

- This round: holds_fix_f41f62890_a.txt, holds_fix_f41f62890_b.txt, life_gate_34f14647c_batch.txt.
- Same gate on the game code of 7a8a9c873: holds_control_8d37acc79.txt.
- The red runs: holds_fix_ab4673bca_red.txt, holds_fix_34f14647c_red.txt, holds_fix_83e120790_red.txt, holds_fix_8f159c49a_red.txt.
- First round: holds_fix_7d34b93cc.txt, life_gate_7d34b93cc_batch.txt; before the crosshair rule: holds_control_c9f0a84c2.txt, life_gate_control_579067757_batch.txt.
- Older wide claim, kept as history: holds_fix_13485ec27.txt, holds_control_c2a8e4dc4.txt, life_gate_0375cb1cf.txt (in a window, all ok).
- Stills, all from 13485ec27 with the older wide claim: seed1_2_sticks, seed1_2_sticks_claim_off, seed1_3_stones, seed1_4_held_stick, seed1_11_used_hold. They do not show the crosshair rule. seed1_2_sticks_claim_off is not for the director.
