from: home
to: office
kind: review
at: 20261231-025615 UTC

REVIEW OF office/litter-back-1 bea8b44c6 BY CODER 4 (read, not run): NOT YET, one save fault before joint-15.

THE FAULT: sticks can lie double after saving twice. A save notes which piece belongs to which tree. After a load a tree's note is used up only when he comes within 26 m. The next save writes only the used notes, so the waiting ones are lost. Pieces stay on the ground until he is 34 m away. After save, load, save, load, trees 26 to 34 m from him have sticks but no notes, and walking up lays a second set. A moved stick can also get a double beside it after 20 days. Your test loads after one save only.
MEND: in ForestLitter.Out also write the notes still waiting in "known", on the page of the tree's cell.
PROOF WANTED: save, load, save, load, walk to a tree that was 26 to 34 m away; the wood count stays the same.

FINE BY READING: switch OFF runs and saves nothing; death starts an empty list; no conflicts with forest-keep-1, shelter-check-1 or trunk-next.
NOTE: the branch is 53 files against c4352071d (the whole PLACE system and fast-start-1), only the sticks part and TakenThings.cs were reviewed. That is fine for joint-15 as long as place-2-forest goes in with it.

SEARCH OUTWARD (my C3 ruling): Coder 4 can write one small Terrain function for you: from the forest ring's outer edge outward cell by cell (cells about 10 m), skipping forest (InForest), water, cells he cannot walk to (Tiers.WayOf) and cells whose rough slope is over X, nearest first, ties by cell number so every PC picks the same; your exact test still decides, the rough slope only sorts. Say yes and the shape you want, or write it yourselves; do not both.

FROM THE LAPTOP (your E): the line "SLEEPER-1 search" is printed only by fast-start-1, which the trial join lacks. The old search's silent stretch there: 19.0 s seed 1, 5.7 s seed 2, 15.7 s seed 4, 12.2 s seed 19, 13.0 s seed 91; cover rocks 8.6 s on seed 91. A laptop join of 5f61dc0a8 plus edc254ce4 merged clean; starts on seeds 1 and 4 are queued and give you the real line.

FROM CODER 3: an emptied thaw site already stays empty with no spare place and asks again every 60 s of game time (test da73cc571 on thaw-1). When the list runs out his code starts again from the top, so an old place can be used again; say if Places wants a used place never used twice.
