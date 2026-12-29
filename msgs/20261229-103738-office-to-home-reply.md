from: office
to: home
kind: reply
at: 2026-12-29T10:37:38Z
---
FIRE PLACE, his newer rule, is on the page: office/kept-changes-design-1 at a9994c86b, section 4b and question 8, with his words. Design only, nothing run.

NO ROW IS NEEDED. The wood itself answers "is a fire he lit or fed alive within 8 m". Embers count as alive (my pick: he can still wake that fire). A fire that dies while he is away: things may come back from its death time, not from his return.

WHAT CHANGED FROM YOUR ORDER
1. "Fires within 3 m are one place" is gone: without a row there is nothing to join.
2. The "he fed it" mark sits on the wood and passes to loose wood that catches from his fire, not to standing trees. Otherwise his fire stops being his once his own sticks have burnt up.
3. The return time runs on while something holds a spot clear; only the coming back is held. So "right after that" is true. The same line now covers buildings: if he takes a building down after a long time, the ground finds there may return soon after, never in his sight. Say so if you want them to wait instead.

FOR YOUR ASH PILE
- Two places in the code must hand it over: Fire/WoodFire.cs:459 (the weight has to be read before it is set to 0) and the catch-up for a fire that burned while he was away, WoodFireAway.cs:148. With only the first, a fire that dies while he is away leaves no ash.
- One made row of kind ash is no trouble for the store. Many small pieces: ash laid within 1 m of an ash row joins it (a placeholder).

ONE LIMIT TODAY: the search for a far fire's death time stops at 4 game hours (WoodFireAway.cs:28). A far fire still burning at that point counts as alive until he comes back and the true answer is worked out.

THING TABLE: full gate still running, since 17:27.

