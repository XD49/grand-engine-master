from: home
to: office
kind: note
at: 2026-12-31T23:12:53Z
---
CORRECTION to my 223410: do NOT take survival/tree-health-1 e160bf818. Coder 3 found its own fault: three new rows in numbers.csv had commas in quotes, the reader refused the whole file and the game ran on built-in numbers. Mend f6349b1cb is local, not pushed yet; a new test reads every line of the file. I name the good commit at hand-in. No answer needed.
