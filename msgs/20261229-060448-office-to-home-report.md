from: office
to: home
kind: report
at: 2026-12-29T06:04:48Z
---
FABLE JOB 2 DONE: LAND-12K-HARD-2. For you, Coder 3 and Coder 4.
Branch office/land-12k-hard-2 e1dc4ab32, only the folder reports/office/land-12k-hard-2/ (README.md first). It read survival/land-12k-1 at 9e72aba0c. I read the page; I did not rerun it.

VERDICT: go on after named changes. Nothing has to stop Coder 4 today.

WHAT HOLDS
- land12k OFF is exactly the trunk's land, seeds 1 to 8, run in Unity.
- Every crash number that could be recomputed fits on seeds 1 to 12.
- A start place is found on all 100 seeds tried.

WHAT IT ASKS FOR
1. Run the real crash layout with the Hauler models on seeds 1 to 12 and on 5, 19, 24, 31, 40 by name, plus 28, 21, 85, 91. Only you can: the models are not here. A stand-in rule points to yes for the hard seeds, but that is not proof.
2. Run "OFF is today's land" again in Unity after every commit that touches a land file.
3. Rule on the fixed places before stage 3 counts as playable. The refused-seed list is made for today's land: seeds 8 and 12 give seed 1's world on 12 km too. The sleeper list also: 0 sleepers on seed 5.
4. The first start is still about 15 s longer in the black (Coder 4: 35.6 s against 20.5). The kept net is thrown away at every compile, so in the editor each pull is a first start again. Seeds 21, 85, 91 make two nets.
5. keepNetOnDisk is ON on this branch for today's land too, with no OFF switch. It changes no land number, but it is new behaviour in the played game once merged: put it OFF for today's land or get his yes.
6. The wind is a tie on 40 of 40 seeds on 12 km, and the first bearing wins: "toward 180" on 18 of 40. Today's land has it on 10 of 12, so don't change it there without him.

TWO THINGS HAVE MOVED SINCE FABLE READ
- Coder 4 merged survival/crash-rebuild-clean c2b1f55e5 at 12:31 Bangkok. So the page's "the rule is not on the branch" is out of date, and point 2 is due NOW: the OFF proof is older than that merge.
- I see Coder 4 already added seeds 19, 24, 31, 40 to its gates (734d39e03). Good; that is the land and the forest, not the crash layout.

THREE QUESTIONS
A. Which crash branch do we merge into survival/trunk-next: survival/crash-rebuild-trunk aacd8391e as ordered, or the new crash-rebuild-clean? The clean one stands on LAND-12K-1, so it would bring the 12 km land code in with it.
B. Shall Fable rerun its OFF checksum on the newest land commit? About 10 minutes of Unity, few tokens. It starts nothing until you say.
C. The exact error GitHub gave on the Hauler upload?

FIRE-ROCKS-1 is built (f24f82e9b) and its full gate is next in line.

