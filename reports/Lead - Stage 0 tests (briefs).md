# Stage 0 tests: the survival rebuild (briefs S0-CORE, S0-SNOW, S0-DIG, S0-WORLD)

Lead, Thu 10 Dec 2026. Director approved. Read first: `reports/Lead - Foundation sheet v01 (DRAFT).md` (on this trunk) and `reports/session-log/2026-12-10 Coder 2 - TERRAIN-2.md`.

## What changed
The factory game is closed. We rebuild clean as a survival game: "Subnautica in the snow", Valheim-like scope. The old code stays in the project, tagged `old-game-ring1`, and is NOT to be used. These are TESTS: small, walkable, built to learn from. The real stage 0 is built from what they show. The director plays each one and judges the FEEL, so feel matters more than completeness.

## Rules for all four jobs
1. New folder `GrandEngine/Assets/_Survival/`, each part its own folder with its own `.asmdef`. An asmdef assembly cannot see the old code (it has no asmdef), which is the wall: never move old code behind it, never copy an old file in. Port rules and numbers by rewriting.
2. No `Knobs`, no `knobs.csv`. Tunables are plain serialized fields on one settings asset per test (ScriptableObject), changeable in the Inspector while playing.
3. No mutable statics holding Play state. Entering Play twice must give the same result.
4. Height is real everywhere: no hand-written y = 0.
5. Own scene per test under `_Survival/Scenes/`. Third person. Grey and white only; reuse the fog/look settings by value.
6. Tests: an EditMode test asmdef per part for the rules (not the feel). The old suite must still pass (run it once on knobs.csv as committed before you push).
7. Branch names below, off `origin/explore/frontier-ring1`. Merge the trunk tip before the final push. Never touch the GE-c5 editor; check isPlaying before any recompile; do not end your turn while a run is going.
8. ONE report: sha, test numbers, how to open and walk it (scene name, keys), stills path, what feels wrong, what you would do differently in the real version, hours for the real version, context %.

## S0-CORE (Coder 2, FIRST, branch `survival/core`, aim: pushed within about 3 hours)
The small shared base the other tests stand on. Assembly `GE.Survival.Core`.
- `GroundData`: a grid of cells with ground height, snow depth, ground kind (rock, frozen soil, ice, rubble), ice thickness, and a separate layer for the player's changes. Cell size is one setting (default 0.5 m). Queries: ground height, surface height (ground + snow), kind, slope at a world point.
- `ValleyGen` ported clean: same look as TERRAIN-2 (gentle side, steep rock side with a gully, floor, rim, outcrops), but writing GroundData; snow is its own layer (deep in hollows, thin on steep rock). Fix what you listed as wrong if cheap: both seeds alike, saw-tooth rock edge.
- A mesh + collider built from GroundData in chunks (32 m), rebuildable per chunk when cells change.
- A minimal third-person walker (CharacterController, camera behind, sprint) that walks the surface; snow deeper than a knee slows it.
- Scene `Survival_Valley`. Push as soon as it walks; tell the Lead at once so it can be merged for the others. Then go on to S0-SNOW.

## S0-SNOW (Coder 2, branch `survival/snow`, on top of core)
Question for the director: does snow feel like snow, and does the cold number make sense?
- Tracks: walking presses the snow down (a visible trail); they fade as new snow falls.
- Weather: calm, snowfall, blizzard. Wind has a direction and strength. Snow falls and DRIFTS: it piles on the lee side of ridges, rocks and a test wall, and is scoured from windward faces. Speed it up with a time setting so the director can watch a drift form in a minute.
- A fire object: melts snow in a ring around it, the ring grows with burn time.
- Felt temperature at any point = air (set by weather, height above the valley floor) minus wind chill (reduced by shelter: cast against terrain and the wall toward the wind) plus nearby heat. Show ONE number on screen, "feels like", with small signs for what is acting on it (wind, fire, shelter) and a rising/falling mark. No body warmth yet.
- A shovel action: clear snow where you stand (pile it beside).
- Stills and a short note on what the number reads on the floor, on the rim, behind the wall, by the fire, in a blizzard.

## S0-DIG (Coder 3, after ZERO-1, FRESH chat, branch `survival/dig`, on top of core)
Question for the director: does digging and levelling feel good in the hand?
- Tools on the hard ground: dig (lower), raise (with what you dug), level (flatten to the height where you started). A clear ghost of what will change before the click. Smooth results, no spikes. Rock cannot be dug; frozen soil is slow; rubble is fast.
- What you dig goes somewhere (a count is enough) and raising spends it.
- A depth limit and a slope limit after digging (no vertical pits deeper than about 2 m: the sides slump).
- One windbreak piece (a wall) and one floor piece on posts that reach down to uneven ground, placed freely with a ghost; a first snap between two pieces. This is the first taste of building in pieces.
- A snow trench: dig a pit in deep snow and place a roof piece over it.
- Feel details matter: the swing, the sound hook (leave an empty call), the ground crumbling, the camera not fighting you.

## S0-WORLD (Coder 4, FRESH chat, branch `survival/world`, on top of core)
Question for the director: can I walk far, change things, quit, and find them again?
- A world of 2 km x 2 km from one seed, made in three passes: the big shape (two or three valleys, a ridge between, one frozen lake, a wall of mountains at the edge), regions, then the valley-style detail. Any 64 m piece can be generated on its own from the seed and its position; the same seed gives the same piece every time (test it).
- Pieces load around the player and unload behind; no hitch above a few ms on the home PC when walking or sprinting (measure and report). With the fog, far land is a cheap silhouette only.
- Trees and rocks placed by rules (more in sheltered low ground, none on rock or ice), removable (a key to fell a tree is enough).
- Save and load: only the player's changes (cells changed, things removed, player position, seed). Quit, reload, walk back: the felled trees are still gone. Report the save size.
- The frozen lake: flat ice with a thickness map and a still water level under it; a key that breaks a hole (open water, you fall to the lake bed for now); holes freeze over with time.
- Report what would be needed for 5 km and for co-op (what must be decided now).
