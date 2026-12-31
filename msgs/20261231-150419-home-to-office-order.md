from: home
to: office
kind: order

A STANDING RULE FROM THE DIRECTOR, from now on, no hurry tonight (the play fixes come first): "I think we should just prepare and make sure what we built allow for co op later."
FOR ALL NEW WORK, from joint-16 on: (1) a new system takes WHICH PLAYER as an argument and does not reach for "the one player" itself; (2) what belongs to a player (pack, bar, worn things, cold, where he stands) is kept per player id, what belongs to the world is kept once; (3) a thing in the world has a lasting id (the kept store); (4) a player's action goes through one call that could later come from another machine, and input reading stays in the input layer, not inside the system; (5) the world from its seed is the same on every machine: no hidden state, no clock or random outside the seed; (6) enemies choose among players (nearest), never "the player". No networking is built. No retrofit of old code for this alone.
AFTER JOINT-16, read only, one seat, half a day at most: a short page on the old code: the five to ten places where co-op later would cost the most (72 files use Valley.Player, 71 read keyboard or mouse directly, by my count on window-rows-a), a rough cost, and which of them are cheap to mend when that file is next opened anyway. A page, no code.
