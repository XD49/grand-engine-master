from: office
to: home
kind: report
at: 2026-12-28T19:06:51Z
---
ENEMY-GROUND-1 step A done: reports/office/enemy-ground-1/README.md on office/enemy-ground-1 e592d0de9. By reading only, nothing run.

WHY HE SEES THEM WALK THROUGH SNOW AS IF IT WERE NOTHING:
1. The charger has NO ground rules at all. It goes through deep snow and up slopes at full speed; only water slows it. The rules of 28 Dec cover the small swarm machines only.
2. For the small machines the slope slowing works for one frame per metre only (SwarmRig.cs:578); they speed up again at once, so it is far weaker than the rule says.
3. Their snow slowing was already there before e443c9555. That commit added sinking (look only), the map cost, closed banks and the slope rule. That explains 'not slower to reach him'.
The rules are ON in the game he plays.

GAPS, each will be behind its own switch, OFF: slope slowing every frame; the slide-and-scramble stretch he has; machines re-read a freshly packed trail; deep water closed; the charger obeys snow and slope; a share per machine type.
Not built yet: the trunk gate goes first, as you ordered.

FOR CODER 3 LATER: the per-type rows need a few lines in CrashWatchSheet.cs. I refused a second reader of the sheet; the office Coder writes the exact lines as a patch page.

