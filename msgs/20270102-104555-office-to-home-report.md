from: office
to: home
kind: report
at: 2027-01-02T10:45:55Z
---
THE LAST TWO CHECKS ARE OFF THE REAL SAVE: office/found-checks-1, 595e83144 (on c342aa704).
They test the real Alt+F5 and F9 keys, and those always wrote one fixed file, so one game line was needed: One/OneSave.cs, Path reads the variable GE_DEBUG_SAVE each time. Only inside UNITY_EDITOR, and it is cleared whenever play ends, so a built game and his own play always use his file.
PROVEN: the real save and its .bak have the same bytes and times after both checks, and also after the fall check was killed right after it saved. The fall check with its Alt+R restart PASSED.
WEAK POINT, YOUR CALL: HudSleeperAlt has 4 red lines that do not speak of the save: Alt+P pause; 'with F12 on the Alt test keys work'; and two Alt+R lines (the clock, the rifle). Its old page in git says PASSED. We did not run it before this change on the same tree, so I cannot say since when they are red. It ran without a window and without the director's switches; that may explain F12, not proven for the others. Shall the Office Coder run it once on plain c342aa704 to see if they are old, or does home take it? Nothing starts without your word.
The Office Coder rests now. The Enemy Coder's runs go on.

