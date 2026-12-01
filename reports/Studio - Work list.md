# Studio: Work list (who is doing what)

Read this before starting any task. One owner per task. If your task isn't here, ask the Lead to add it first.
Never start a task another department owns. If you need its result, ask the Lead.
Statuses: **now** (being worked), **next** (queued), **waiting** (blocked on a decision or another task), **done**.

## Milestone 1: First Playable Loop

| # | Task | Owner | Helpers | Status | Needs first | Output |
|---|---|---|---|---|---|---|
| 1 | The loop on one page: minutes 0–30, build → engine → raid → defend → reward, with a diagram | Systems | GM (names), Coder (what the build does today) | now | | `reports/Systems - Loop v1.md` + a board card with the diagram |
| 2 | Fix the 2 bugs: tier order, stuck walks | Coder | | now | | Commit-ready changes, reported to the Lead |
| 3 | Rough loop end to end: raids matter, the base can be hurt, defence pays off | Coder | Systems (numbers) | waiting | #1 approved, #2 | Build A |
| 4 | Loop sound list: raid alarm, gun, hits, enemy, engine under load, build placement | Sound | Systems (which moments) | now | | `reports/Sound - Loop sound list.md` |
| 5 | Sound rules for the whole game: loudness, formats, licence log (`Rule:` card) | Sound | | now | | A board card |
| 6 | Grey-box colour plan, readable at a glance: player, enemies, buildings, damage, pickups | Art | Systems (what must stand out) | now | | A board card with mockups |
| 7 | Names v2: each name presented with its lore, game function and art idea; new options for the edge name and for "the Runaway". Earlier brief: names the loop shows on screen: UI, enemies, buildings, raid words, call-downs; include edge-zone name options (director: "exhaust" is too common, e.g. "Ancient Exhaust") | GM | Systems | now (god name locked via gm-lore) | | A names card on the board |
| 8 | Build the chosen engine (option 2, Flywheel Throne) grey box with all four code changes | Coder | Art (model), GM (truth) | waiting | #26 | In build B or C |
| 9 | Placeholder sounds into the build | Coder | Sound | waiting | #4 | In build B |
| 10 | Bot test plans for raids and pacing | Systems | Coder | next | #1 | In `reports/Systems - decision log.md` |
| 11 | Playtest card after every build | Lead | Coder (build notes) | waiting | #3 | A board card |
| 12 | Stage-0 enemy grey boxes: Siphon and Knocker (pivots, sack, lantern; sizes match today's colliders) | Art | Coder (collider sizes), Systems (roles) | **done** (`ArtSource/Creatures/`) | | `ArtSource/Enemies/PH_*` + FBX + renders; not in the game until asked |
| 13 | Swap today's enemy primitives for the Siphon and Knocker grey boxes (`reports/Art - Enemy grey boxes s0.md`) | Coder | Art | waiting | #3 (after Build A) | Build B |
| 14 | Stage-0 building grey boxes for the first side: drill, wall, smelter (same method as #12) | Art | Coder (footprints) | **done** (`ArtSource/Buildings/`: Drill, Big drill, Wall, Smelter) | | `ArtSource/Buildings/PH_*` |
| 16 | Swap today's building primitives for the #14 grey boxes; consider a side-facing smelter glow window (`reports/Art - Building grey boxes s0.md`) | Coder | Art | waiting | #3 (after Build A) | Build B |
| 17 | Stage-0 grey boxes: belt and inserter (same method as #12, #14) | Art | Coder (sizes) | **done** | | `ArtSource/Buildings/` |
| 18 | Concept-art method | Art | GM | **done** (locked: mix 1 + 2) | | |
| 19 | Style calibration v3 (director: almost there, too clean; add imperfections, edge wear, decals). Earlier v2: concept frame = level B (locked). Redo the **in-game** frame: research how PS2-era games made textures (photo-sourced, painted over), textures from real photos that paint in detail the model can't show, at low pixel res | Art | | now | | A board card with the in-game test |
| 20 | Wall redesign v2: functions tied to when each wall unlocks; Factorio-weak walls, easy breaches that lead to fights | Systems | Art (shapes), Coder (camera) | now | | A board card with mockups |
| 21 | Download the still-image model + ControlNet (director OK'd), then first look v02 at level B with GM's fixes | Art | GM | now | | A board card |
| 22 | Environment v2: cold world locked. Answer: is phase 0 all deep cold, by hand? Points of interest that make exploring worth it. Earlier brief: environment world-building: what does the world look like region by region? Cold is liked; a desert only if intentional. Biomes, weather, ground, sky | GM | Art (pictures) | now | #21 for paintings | A board card with pictures |
| 23 | Palette v3: a 5th, darker night state; flashlight; enemy lights | Art | Coder (#28) | now | | A board card |
| 24 | Sound rule v2 needs an **audio demo** before approval. Rule: engine loud only at ignition, else behind but never gone (cold is heard at once), never annoying; get the stock-sound licence file from the director's laptop | Sound | Lead (laptop) | now | | Revised rule card |
| 25 | Reward sounds: engine + steel approved; put the new set in the game to try, keep the old bells | Sound | Coder | now | | Bells card with audio |
| 26 | Engine option 2: explore what fills the empty area around the 4 towers (grey-box options) | GM | Art | now | | A board card with mockups |
| 27 | Art direction for the land's change: before (cold, dead) and after (lush, water, engine-driven utopia) | Art | GM | next | #22 | A board card with paintings |
| 28 | Feasibility test: a night swarm where every enemy carries a light (emissive vs real lights), frame rate | Coder | Art | next (after R1c) | | Numbers + a short clip/screenshot |
| 29 | God Engine look and reveal: what it looks like, its size next to the Grand Engine, how the player first sees it. Director's option: a giant shadow beyond the fog/edge; when the fog lifts you see the real thing, but can't go there or do anything yet. GM and Art add their own options | GM | Art (grey boxes, paintings) | now | | A board card with mockups |

## Foundation rules (can come to the board anytime)

| Topic | Owner | Status |
|---|---|---|
| Pixels and vertices per metre | Art | **done** (locked) |
| Palette and readability ("lift the dark colours") | Art | revise: day and night sky (#23) |
| Culture look (Ancients' style) | Art | **done** (locked: A + B + C); details wait for #15 |
| #15 Lore whole picture | GM | **done** (locked v0) |
| Sound loudness, formats, licences | Sound | revise (#24) |
| Reward sounds without bells | Sound | revise: audio mockups (#25) |
| Naming style | GM | **done** (locked) |
| Casino words out of the game's text | GM owns the word list (`reports/Mechanist - Loop names v0.md` section 5); Coder applies it | **locked**: with the big rename pass |

## Free lane (only when loop work is done or blocked)

| Department | Items |
|---|---|
| Systems | Tech tree pacing after M1, economy sheet |
| Coder | Tests, groundwork for saving |
| Sound | Music direction (paused until the loop is fun) |
| Art | Giants budget, AI texture tests, enemy and building grey boxes |
| GM | Lore Bible, god lore (after the god name is locked) |
