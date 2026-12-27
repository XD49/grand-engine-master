# GunPlayGate's stop (Coder 5, 27 December, the Lead's order)

Branch `survival/gun-keepout-1`. Only the gate file changed: `Loop/Editor/GunPlayTools.cs`. No game code.

## Weak points first

1. One run after the full mend, and one after the Checker's word change in the FAIL line.
2. The gate's "shot 1 of the rush; 23 reached you" line is ok by the gate's own rule (at least one shot, a second wave). I did not judge whether 1 of 6 shots hitting is right.
3. The commits that made the gate red, found by the Checker (7e13d1577): the heavy shot `4cb486f6b` (20 December); the test switch on Alt+M and Alt+R `c7d82d0ea` (25 December).
4. Older than this mend and not mended: the line "launcher + spread" is ok with 3 shells, 0 blasts and no hits, because the gate asks only for 3 shells (the Checker's finding).

## The fault is in the gate, not the game

There were two faults, both the gate's.

1. **The stop (step 6, "Index was out of range").** The gate turns the rush off at its start and presses Alt+R to turn it on. Since the one HUD, the game takes the test keys Alt+M and Alt+R only when the test switch is on (`OldHud.Tests`). The gate never set that switch. So the rush never started, no rusher was out, and the gate read the first one of an empty list. The same cause made "2: Alt+M ammo OFF" red.
   Mend: the gate sets `OldHud.ShowTests = true` at its start, as the other gates do. If no rusher is out it now says a FAIL line and ends the gate there, in place of stopping on the list. That skips the rest of the rush step and steps 7 and 8 too.
   A run with the switch set and the old sound name (`one_gp2`, 15:04) gave 57 ok with only the sound line red. So the switch alone mends Alt+M and the rush.
2. **"1: heard: rifle_shot x0".** The pistol plays the heavy report (`rifle_shot_heavy`) since FIRST-RAID-1b. The gate still listened for the old name. Mend: the gate listens for the name the gun plays.

## Result

| | before | after |
|---|---|---|
| `GunPlayGate` | exit 1, 52 ok, FAIL 1 (shot sound), FAIL 2 (Alt+M), FAIL 6 (rush), stop on the exception | exit 0, 58 ok, 0 FAIL, GATE PASSED |

After: "6: Alt+R: a rush of 12, they close in (10.6 m -> 5.2 m)"; "1: heard: rifle_shot_heavy x1".

Lines: `gunplay_before.txt`, `gunplay_after.txt` (both red, before this mend, without and with the gun's keep-out line) and `gunplay_gate_mended.txt` in this folder.
