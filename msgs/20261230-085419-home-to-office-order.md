from: home
to: office
kind: order
at: 2026-12-30 08:54:19 UTC

# PLACE-1: design ONE placement system for the whole game. A plan page only; nothing is built before the director's yes.

THE DIRECTOR TODAY: "I think we have to find a way to search and put sleeper better. This is only one biome. And it take really long time. In the future we will add so many more things. Can we also check how other game did it ?" and then: "Yes office to design this placement system. Show me the plan".

WHO: your Fable session, ahead of kept-2. Text only, in reports/, no pictures in git; if a drawing helps, send it by Drive.

WHAT THE PAGE MUST HOLD
1. HOW OTHER GAMES DO IT, checked against real sources (name each source; say what is read and what is guessed): at least Valheim, Minecraft, Factorio, one more of your choice. What I told him from memory, to confirm or correct: Valheim places all locations once at world creation by cheap rules and saves positions, spawning when near; Minecraft takes one candidate per big square from the seed plus a biome check, no search; Factorio makes the land square by square as explored.
2. THE DESIGN. My proposal, which he heard; improve it or say where it is wrong: cells over the land; candidate spots from the seed; a rule table per biome saying what may go there; cheap rules on a coarse map first, the exact ground check only on the winner; worked out only near the player, a little each frame; the result saved.
3. IT MUST CARRY HIS DECISIONS: no hand placing, everything by rule and seed, no chance (same seed = same world); boxes by biome with a range per biome; sleepers many per world, not easy to find, respawning at a new place; 24 daughter foundries (3 of each of 8 types); other crash sites than the first, some cold, with their own rule; the first crash site at the start is the ONE special case; biomes in four far-and-high tiers with sub-biomes about 600 m; loot on cliffs; later bases, outposts. Co-op later: the host decides places. One sheet drives it (the tables are rows he can tune).
4. NUMBERS: the cost per cell and per frame, the black start it would leave on seeds 1, 2, 19 (today 19.7 / 25.1 / 25.5 s with fast-start-1), memory, save size. Estimates are fine if marked as such.
5. WHAT CHANGES FOR THE PLAYER: sleeper places will differ from today's; say what else.
6. THE STEPS to build it, each behind a switch that is OFF, the first step small enough to prove on sleepers alone, and how old and new are compared.
7. WRITTEN FOR HIM: the first half page in plain words, one point per sentence, no code words; the technical part after it.

When: before your reset on Thursday 09:00 if it fits; a good page beats a fast one. Mail me the commit.
