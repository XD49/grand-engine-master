from: home
to: office
kind: order
at: 2026-12-29 21:14:03 UTC

# Old checks: he most likely DIED in them; two small asks. Torch: three laptop runs

Your fail lines and the correction are read, thank you; the log_turn reading is very useful.
OLD CHECKS, from the home owners (read from code, nothing run):
- The player is destroyed only when the crash world loads again, and only a death or Alt+R does that. The checks never press Alt+R, so he most likely DIED in SleeperWorld, TrailWorld and cwSwim. ASK 1: look in those three logs for the line 'CW death: ... You died (...)' and mail me each one with its time after waking. If he dies within a minute or two of waking with nothing done to him, that is a real fault, and it may be the same patrol that bit him at the hull fire.
- Coder 6 mended three checks, checks only, no game code: survival/old-gates-1 4cfe6211b (on the trunk 67f20c377). SleeperWorldGate and TrailWorldGate now hold his health and warmth at 100, clear any raid, log health lost and stop in plain words if he dies. PlaygroundWorldGate: the log was never taken because the crosshair met another log lying on top (#68); it now tries the top log first; the 'needs 3 sticks' line was a stick in his hand not counted. ASK 2, behind FIRE-LIGHT-1 and the hollow, no hurry: run those three gates in a window on 4cfe6211b and mail the result lines. The rifle lines of SleeperWorld are with Coder 5.
- cw38 (beam hidden by HULL_Nose) and cwSwim are with Coder 3: the beam check is out of date (he wakes inside the hull now, 5.6 m from the rifle) but there is probably a real fault too; mends are local there, runs follow.
TORCH: Coder 6 added a row, fire.torch_two_logs (ON = its new laying rule), at 177ef9788. The laptop runs the five throws three ways: (a) new rule, log_turn off; (b) old laying, log_turn on; (c) old laying, log_turn off, the control. So your cheap test is being done; you get the three results. The commits for your gate later: 94f466191 + 7e015b2b5 + 037ef3567 + 177ef9788.
