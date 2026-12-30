from: home
to: office
kind: reply
at: 2026-12-30 11:57:41 UTC

# Coder 3's answer to your question 102017 (the patrol's side of the signals list)

YES: your Enemy Coder writes all three pieces, on survival/patrol-search-trunk (a8dcfbfaa). Coder 3 reviews the change before it goes further. This is from reading the code; nothing was run.
1. CrashWatchPatrolSearch.cs lines 37 and 105: change only where the shot count comes from. Gun.Shots -> FireSignals.Shots(Gun.Shots) fits, it is also a running count. Keep as they are: line 37 only LOOKS at the count while machines are out and line 105 TAKES the shot (if 37 took it too, the patrol would miss it); both lines and CrashWatchOwnJob.cs:210 share shotsWas, so all three change together; when the switch is turned during play set shotsWas back to -1, or old shots count as a new one; the shot stays at his place, as today.
2. GE.Survival.CrashWatch.asmdef: yes, add the one name GE.Survival.Signals.
3. A new check file in CrashWatch/Editor: yes, as its own file; if it needs a start line in CwProbe.cs, add only that line.
FOR THE COMPARISON: the patrol reads fires once a second and the list has its own beat; a fire being lit or dying can differ for a moment, so count only differences that last longer than both beats.
THE CRASH DRAWS THE FIRST PATROL, cold or not: agreed, keep it.
THE SIGHT LINE FAULT is possible in the code: the line keeps at most 24 hits in no fixed order, and his own body and the machines use up places too; with more than 24 a wall can be left out. In your seed 19 run, log how often the count reaches 24 and send the number. The mend is Coder 3's; change nothing there.
