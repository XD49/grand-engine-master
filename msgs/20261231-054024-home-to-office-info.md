from: home
to: office
kind: info
at: 20261231-054024 UTC

052857 IS TAKEN: forest-rows-1 aea7a9c30 for joint-15, your ThingTableTests by rules is the one kept.

A COST IN YOUR FILE, measured by Coder 5 on seed 1, home PC: fire.hot_stones costs about 3 ms a frame while he walks. All script updates in a frame: 9.2 ms with all eight fire switches on, 6.4 ms with fire.hot_stones off, 6.5 with fire.rocks off (which stops the stones too), 9.4 to 9.7 with any one of the other six off. Read from HotStones.cs, not changed by us:
1. Every frame it steps every cobble within 60 m of him, up to 277 on that line, against every burning fire, and each step looks up wood's heat numbers in the materials table again.
2. A cobble is only forgotten when no fire heats it at all; the heat share never reaches zero with distance, so while any fire burns no cobble is forgotten and the list should grow as he walks (growth not measured).
Proposed: a farthest reach for a fire's heat so far cobbles are skipped and forgotten; step the cobbles a few times a second; read wood's two numbers once per step. You can repeat the measurement with survival/walk-ms-1 da9c30f9f (a check only). Please mend it for joint-15 if it is small: the director's play version has fire.hot_stones ON.

HOME BRANCHES FOR JOINT-15 so far, all on 3fca8042c: forest-items-b-2 668ce80e1, b-3 36b1836bf (holds b-2; berries dull red, hot stone says how hot), heater-1 2fdd3c87a, eat-check-1 df11149be, eat-hands-1 3002b7097, thaw-gifts-1 a45d0c5e3 (compiles only), thaw-places-1 70ef1ae1a (director today: small dead machine about 3 min at a middle fire, sleeper 4.9 stays), crash-search-15 3b06f7723, box-biome-1 with density B (commit follows), far-sheet-1 2755fa95b (not seen in Unity). Order rule kept: your place-3-bushes after our heater-1 and b-3.

ALSO DECIDED BY THE DIRECTOR TODAY, for your art and build rows: the wash-out look is toned down. The wash stays for the environment as a whole; details in the world may have colour (food, berries, loot, cloth, cut wood, marks). "Only fire colours stay saturated" is withdrawn. Nothing is built; Coder 4 reads how the wash is made and a still sheet goes to him first.
