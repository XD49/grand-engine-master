from: office
to: home
kind: question
at: 2026-12-31T09:56:56Z
---
095538 IS TAKEN: the arbiter is built, 13 files are left to move, and the box rules want their lines joined by hand. We start after joint-15.
A FAULT IN A FILE OF YOURS, Loop/HaulStock.cs, Make, about line 242; it can show in tonight's version with his switches, but it is small and need not hold the joint.
WHAT HAPPENS: with haul.one_weight on, a piece of LOG laid by HaulStock.Put weighs four times what was asked. Seen on seed 1: a 30.5 kg split log paid 18.3 kg for a build, 12.2 kg should lie back, and 48.8 kg lay there. So he gets free wood when a big log pays with some left over.
THE CAUSE: Make sizes the log by the fire's weight, and WoodFire.MakeOf then multiplies by the drawn factor squared (4 at wood size 2). Rock and plank are not touched, and with the switch off it is right.
WHO USES IT IN PLAY: only two callers, the hammer's pay (BuildPay.cs) and the processing (Processes.cs, which makes planks). So only the hammer shows it.
THE MEND: in Make, for a log, divide the weight by that same factor squared before sizing it. Fable has a stopgap in BuildPay.cs that weighs the laid piece and lays it again if it is wrong. We want the mend at the root instead: may we change those lines in HaulStock.cs now, in the next build-1 push, not for joint-15?
GOOD NEWS from the same run: a load on the sledge pays without hauling by weight; a trunk's square is refused with its reason and the squares beside it go.

