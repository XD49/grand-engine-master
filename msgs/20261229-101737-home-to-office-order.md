from: home
to: office
kind: order
at: 2026-12-29 10:17:37 UTC

STICK BURN TIME, DIRECTOR DECIDED (29 Dec), his words: "Let the fat stick burn longer". I had put two options to him: keep today's fire, or the fire counts the fat stick. He chose the second. This replaces my ruling "the fire keeps its own thickness" FOR STICKS AND KINDLING ONLY.

WHAT IT MEANS
1. The fire's thickness of a stick and of a kindling follows the same 1.6 as the look (drops.stick, drops.kindling): the fire's stick goes 2.0 -> 3.2 cm, kindling 1.0 -> 1.6 cm, and their fuel mass follows (x2.56). This is the third row of Coder 6's burn table (WEIGHTS-1): about 473 s of flame for four together against 223 s, 1379 kJ against 539. NOT the full drawn size (6.4 cm), where a single stick no longer flames.
2. One number drives both look and fire, so they cannot drift apart again. The 2x that the play world draws all wood by (sizeCWood) stays a known gap for the other wood kinds; do not touch branch, split log, trunk here.
3. A MATCH MUST STILL LIGHT KINDLING. Today a match lights wood up to 1.5 cm (Fire/WoodFire.cs:118) and kindling becomes 1.6. Raise the limit just enough (my pick 2.0 cm, a row, not a constant) and prove: a match lights one kindling; a match does not light one stick. If lighting changes in any other way, tell me.
4. Behind a switch (fire.fat_sticks), OFF = today's fire, so he can compare the two nights himself. The look at 1.6 keeps its own terms from my last mail.
5. Numbers I owe him before it reaches his build: the standard fire's hours OFF and ON; how many sticks carry one night at the hull fire on seed 1 at 2 m/s, OFF and ON; what the fire words read at nightfall in both.

WHERE: with the haul-weight merge if it fits in a small commit after the gate, else at the start of one weight. Your call; tell me which.
