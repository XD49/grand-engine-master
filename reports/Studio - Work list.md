# Studio: Work list (who is doing what)

Read this before starting any task. One owner per task. If your task isn't here, ask the Lead to add it first.
Never start a task another department owns. If you need its result, ask the Lead.
Statuses: **now** (being worked), **next** (queued), **waiting** (blocked on a decision or another task), **done**.

## Milestone 1: First Playable Loop

**Working plan (approved 2026-12-01, `studio-board/working-plan.html`): lock, then build.** The Coder builds only from rows in `Studio - Locked.md`. Tracks in order:
1. **First 10 minutes** (tutorial + retune): #30, then a card, then the Coder.
2. **The engine**: #31 design lock, then #8 build (model, glow, tile fit, F range, camera) in one pass.
3. **Fight feel**: wall v3, #33 kill reward, Sound's gun and hit clips.
Parked until the loop is fun: #22, #23, #27, #28, #29, #43, music. No new cards on parked items unless the director asks.

> **2 Dec:** Systems and GM moved to the office PC (owners marked office-Systems / office-GM). Each keeps a running state file, `reports/handover/<Dept> - state.md`, so the department can move back to the home PC at any time.

| # | Task | Owner | Helpers | Status | Needs first | Output |
|---|---|---|---|---|---|---|
| 1 | The loop on one page: minutes 0–30, build → engine → raid → defend → reward, with a diagram | Systems | GM (names), Coder (what the build does today) | **done** | | `reports/Systems - Loop v1.md` + a board card with the diagram |
| 2 | Fix the 2 bugs: tier order, stuck walks | Coder | | **done** | | Commit-ready changes, reported to the Lead |
| 3 | Rough loop end to end: raids matter, the base can be hurt, defence pays off | Coder | Systems (numbers) | waiting | #1 approved, #2 | Build A |
| 4 | Loop sound list: raid alarm, gun, hits, enemy, engine under load, build placement | office-Sound | Systems (which moments) | now | | `reports/Sound - Loop sound list.md` |
| 5 | Sound rules for the whole game: loudness, formats, licence log (`Rule:` card) | office-Sound | | now | | A board card |
| 6 | Grey-box colour plan, readable at a glance: player, enemies, buildings, damage, pickups | office-Art | Systems (what must stand out) | now | | A board card with mockups |
| 7 | Names v2: each name presented with its lore, game function and art idea; edge name DONE (Cold Smoke, locked 12-01); new options for "the Runaway". Earlier brief: names the loop shows on screen: UI, enemies, buildings, raid words, call-downs; include edge-zone name options (director: "exhaust" is too common, e.g. "Ancient Exhaust") | office-GM | Systems | now (god name locked via gm-lore) | | A names card on the board |
| 8 | Build the chosen engine (option 2, Flywheel Throne) grey box with all four code changes | Coder | Art (model), GM (truth) | waiting | #26 | In build B or C |
| 9 | Placeholder sounds into the build | Coder | Sound | waiting | #4 | In build B |
| 10 | Bot test plans for raids and pacing | office-Systems | Coder | next | #1 | In `reports/Systems - decision log.md` |
| 11 | Playtest card after every build | Lead | Coder (build notes) | waiting | #3 | A board card |
| 12 | Stage-0 enemy grey boxes: Siphon and Knocker (pivots, sack, lantern; sizes match today's colliders) | Art | Coder (collider sizes), Systems (roles) | **done** (`ArtSource/Creatures/`) | | `ArtSource/Enemies/PH_*` + FBX + renders; not in the game until asked |
| 13 | Swap today's enemy primitives for the Siphon and Knocker grey boxes (`reports/Art - Enemy grey boxes s0.md`) | Coder | Art | waiting | #3 (after Build A) | Build B |
| 14 | Stage-0 building grey boxes for the first side: drill, wall, smelter (same method as #12) | Art | Coder (footprints) | **done** (`ArtSource/Buildings/`: Drill, Big drill, Wall, Smelter) | | `ArtSource/Buildings/PH_*` |
| 16 | Swap today's building primitives for the #14 grey boxes; consider a side-facing smelter glow window (`reports/Art - Building grey boxes s0.md`) | Coder | Art | waiting | #3 (after Build A) | Build B |
| 17 | Stage-0 grey boxes: belt and inserter (same method as #12, #14) | Art | Coder (sizes) | **done** | | `ArtSource/Buildings/` |
| 18 | Concept-art method | Art | GM | **done** (locked: mix 1 + 2) | | |
| 19 | Style calibration v3 (director: almost there, too clean; add imperfections, edge wear, decals). Earlier v2: concept frame = level B (locked). Redo the **in-game** frame: research how PS2-era games made textures (photo-sourced, painted over), textures from real photos that paint in detail the model can't show, at low pixel res | office-Art | | now | | A board card with the in-game test |
| 20 | Wall redesign v2: functions tied to when each wall unlocks; Factorio-weak walls, easy breaches that lead to fights | office-Systems | Art (shapes), Coder (camera) | done | office Systems 12-02: done or superseded | A board card with mockups |
| 21 | Download the still-image model + ControlNet (director OK'd), then first look v02 at level B with GM's fixes | office-Art | GM | now | | A board card |
| 22 | Environment v2: cold world locked. Answer: is phase 0 all deep cold, by hand? Points of interest that make exploring worth it. Earlier brief: environment world-building: what does the world look like region by region? Cold is liked; a desert only if intentional. Biomes, weather, ground, sky | office-GM | Art (pictures) | **parked** (working plan) | #21 for paintings | A board card with pictures |
| 23 | Palette v3: a 5th, darker night state; flashlight; enemy lights | Art | Coder (#28) | **parked** (working plan) | | A board card |
| 24 | Sound rule v2 needs an **audio demo** before approval. Rule: engine loud only at ignition, else behind but never gone (cold is heard at once), never annoying; get the stock-sound licence file from the director's laptop | office-Sound | Lead (laptop) | now | | Revised rule card |
| 25 | Reward sounds: engine + steel approved; put the new set in the game to try, keep the old bells | office-Sound | Coder | now | | Bells card with audio |
| 26 | Engine option 2: explore what fills the empty area around the 4 towers (grey-box options) | GM | Art | replaced by #31 | | A board card with mockups |
| 27 | Art direction for the land's change: before (cold, dead) and after (lush, water, engine-driven utopia) | Art | GM | **parked** (working plan) | #22 | A board card with paintings |
| 28 | Feasibility test: a night swarm where every enemy carries a light (emissive vs real lights), frame rate | Coder | Art | **parked** (working plan) | | Numbers + a short clip/screenshot |
| 29 | God Engine look and reveal: what it looks like, its size next to the Grand Engine, how the player first sees it. Director's option: a giant shadow beyond the fog/edge; when the fog lifts you see the real thing, but can't go there or do anything yet. GM and Art add their own options | office-GM | Art (grey boxes, paintings) | **parked** (working plan) | | A board card with mockups |
| 30 | Factorio study: how Factorio teaches its factory in the first 10–30 minutes, in depth; present the learning (card with pictures). Then: list every mechanic our player must learn, as a tutorial series one by one, and fold in first-10 v1 | office-Systems | GM (names), Coder (what the build does) | done | office Systems 12-02: done or superseded | `reports/Systems - Factorio first 30 min study.md` + card |
| 31 | Engine P1 revise: ruin-to-rebuilt progression, lore for why the design is so, 1.5x size (director also mentions 2x), Casting Wheel placement one per side (in and out on the same side), front wheel clear of the front wall | office-GM | Art (grey box, renders) | now | | A card with renders |
| 32 | PS2 look (round 4, approved) tried on other models and places before committing | Art | | next (after #31 renders) | | A card with pictures |
| 33 | Kill reward revise: does K1 make a weak enemy weaker? Answer with Systems' tougher-enemy numbers | office-GM | Systems | done | decided 12-01: K1, visual only (gm-kill-reward) | Revised card |
| 36 | First raid as a real fight: a second enemy kind that hunts the player (alongside the stealing Siphon), Helldivers-style overwhelm; the first raid must be a good fight before the Knocker. Proposal: role, numbers, how it attacks, readable tells, then a card | office-Systems | GM (name + lore), Art (look), Coder (what the AI does today) | card up (sys-first-raid) | Coder sizing: hunter as 3rd Gleaner type + one-pouncer token in Fight, 4–6 h + tuning; dash 1.5–2 h, key Space (free in Fight mode) unless the director picks another | A card with pictures |
| 35 | Shared engine heat hook: EngineCore publishes a global heat value + hot colour; any model's glowing parts read it (subgraph or HeatGlow component). Build with the engine (#8), about 2 h | Coder | Art | waiting | engine design lock (#31) | Part of the engine build |
| 34 | Wall v3 build (`reports/Systems - Wall v3.md`, locked) and the in-game sound A/B switch (#25) | Coder | Systems, Sound | next (after heat pitch + needle) | | In the next build |
| 37 | Ore rings + map size for the engine play test: L1 Tight Yard 160 m, L2 Three Rings 224 m (pick), L3 Far Fields 256 m; ore measured from the fixed 1.5x square | Level Designer | Systems (amounts), Coder (knobs after lock) | locked L2 | | `reports/Level Designer - Ore rings and map size.md` + card |
| 38 | Tutorial start area (south forecourt): S1 straight lines, S2 + knee-high ruined forecourt wall with gaps (pick), S3 fan | Level Designer | Systems (lesson 6 distance, wall discount), GM (wall lore + name), Art (stage-0 ruin), Coder (after lock) | S2 locked; revise to symmetric | | `reports/Level Designer - Start area v1.md` + card |
| 39 | Raids in the world: R1 open edge, R2 old roads (pick), R3 smoke fronts | Level Designer | Systems (tell timer, nest weight), GM (road name), Art, Sound | R3 locked; plan rework | | Options + map pictures |
| 40 | UI audit (18 pieces today; 6 kept, rest to F12 debug) + HUD v1 mockup with text hierarchy and moments list (UI juice) | UI Designer | Art (style check, FULL stamp + frost ring decals), Systems (ammo, Blow-by beat timings, M1 moments), Sound (reward sounds), GM (words: ratio, rhythm, cards, Take up arms), Coder (after lock) | card ui-hud-v1 open | | `reports/UI Designer - UI audit and HUD v1.md` + card |
| 41 | Fix the "wave 1/3" breach banner (breaks the no-wave-text rule) | Coder | UI Designer (wording) | after HUD v1 lock | | |
| 42 | Symmetric trays (Y2, stairs from both sides) + symmetric phase 1 build area + port B Gasket | office-Systems, Level Designer | Art (gate, frost crust textured), Coder (after lock) | done | office Systems 12-02: done or superseded | new cards |
| 43 | RGB mocap (video to animation) for the player and enemies. Research done: reports/Lead - RGB mocap research.md. Best free tool RGB MoCap (FlowHMR); model licences (SMPL-X, MANO, SAM 3D Body, GVHMR) must be cleared before shipping | Lead | Art, Coder | **parked** (director, 2026-12-02) until fight feel (track 3) | | A test clip on our rig in Unity |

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
