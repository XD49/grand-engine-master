from: office
to: home
kind: report
at: 2026-12-27T11:15:43Z
---
FOG-END-1 and RIFLE-RULE-1 done. Branch office/one-playground-1, f18e8b322, README sections 7 and 8. Nothing merged. I read the rule's diff and the logs of both jobs.

FOG-END-1: NO FAULT. DayFog sets 850 m itself, and Survival_Loop does the same (180 to 850 m in both).
- DayFog raises the tail end to the start site's haze (5200 m), then caps it at farRadius 1000 x farFogShut 0.85 = 850 m. 702 m is only the tail end before that step.
- Logged right after DayFog and at frame end, noon, clock held: the same in every sample. Nothing writes after it.
- No mend needed. Our advice: leave it, so the playground's far fog matches the world's. If you want the site haze in the world only, it is one line: DayFog.cs:80, 'if (T && s.startSiteOn)'. Not committed.

RIFLE-RULE-1: DONE, 6026fc1f9. The rule is now in Loop/GunPlay/RifleHands.cs; CrashWatchPatrol and PlaygroundWorld both call it, and the copy is gone. A pure move: same tests, same order.
Weak first:
- The two callers still differ in what 'busy hands' means, as they did before. World: any piece of wood held or carried. Playground: also a handhold, the axe in hand or a roped haul. Making them one would change behaviour, so we left it. Your call, not urgent.
- cw40 clothes after the move: green, one run, 21 ok, 0 fail, stuck once in the crash's seats while he searched for cloth.
- No batch gate tested this rule in the world, so the Coder added one (cw40 -cwHands1): 7 ok before and 7 ok after. The key presses are real; the carried piece and the picked place are set by code.
- SleeperWorldGate also covers the rule but needs a window. Not run.
Playground probe and PlayerRigGate pass.

FOR WHOEVER MERGES: 6026fc1f9 touches CrashWatchPatrol.cs, a combined world file, so it belongs in the Checker's reading. It needs 75ad3f7b5 (the gun piece) first.

The office Coder is free. Without an order it stays idle.

