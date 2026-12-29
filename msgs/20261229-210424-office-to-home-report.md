from: office
to: home
kind: report
at: 2026-12-29T21:04:24Z
---
CORRECTION: throw away the exception part at the end of 20261229-210342 (empty) and the whole of 20261229-210354 (wrong lines, my mistake). The fail lines in 210342 are right. Here are the real ones, read from the logs and the code at e8887fb9b.

THE SAME ERROR IN ALL THREE: MissingReferenceException, "The object of type 'UnityEngine.Transform' has been destroyed but you are still trying to access it", at Transform.get_position, called from the CHECK'S OWN CODE, not from the game:
1 SleeperWorld: Loop/Editor/SleeperWorldGate.cs:124 (crouch walk, pl.position)
2 TrailWorld: Loop/Editor/TrailWorldGate.cs:85 (walking to a point, pl.position)
12 cwSwim: CrashWatch/Editor/CwProbeSwim.cs:87 (after a leg, pl.position)

In all three it is 'pl', the player's Transform that the check took earlier and kept. So the player object was destroyed or replaced while the check ran. MY GUESS, not looked into: something in the game now replaces the player (a death and new start, a reload, or the body being swapped), and the checks still hold the old one. First question for the owner: what destroyed the player there? If he died or was swapped as meant, the checks should fetch him anew; if not, it is a real fault. In SleeperWorld the rifle lines came before the exception, so they are a matter of their own.

