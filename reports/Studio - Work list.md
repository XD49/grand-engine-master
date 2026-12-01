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
| 7 | Names the loop shows on screen: UI, enemies, buildings, raid words | GM | Systems | drafted (`reports/Mechanist - Loop names v0.md`) | God name answer to lock | Lexicon update |
| 8 | Build the chosen engine (relic) grey box with the collider fix | Coder | Art (model), GM (truth) | waiting | Engine pick | In build B or C |
| 9 | Placeholder sounds into the build | Coder | Sound | waiting | #4 | In build B |
| 10 | Bot test plans for raids and pacing | Systems | Coder | next | #1 | In `reports/Systems - decision log.md` |
| 11 | Playtest card after every build | Lead | Coder (build notes) | waiting | #3 | A board card |
| 12 | Stage-0 enemy grey boxes: Siphon and Knocker (pivots, sack, lantern; sizes match today's colliders) | Art | Coder (collider sizes), Systems (roles) | **done** (`ArtSource/Creatures/`) | | `ArtSource/Enemies/PH_*` + FBX + renders; not in the game until asked |
| 13 | Swap today's enemy primitives for the Siphon and Knocker grey boxes (`reports/Art - Enemy grey boxes s0.md`) | Coder | Art | waiting | #3 (after Build A) | Build B |
| 14 | Stage-0 building grey boxes for the first side: drill, wall, smelter (same method as #12) | Art | Coder (footprints) | **done** (`ArtSource/Buildings/`: Drill, Big drill, Wall, Smelter) | | `ArtSource/Buildings/PH_*` |
| 16 | Swap today's building primitives for the #14 grey boxes; consider a side-facing smelter glow window (`reports/Art - Building grey boxes s0.md`) | Coder | Art | waiting | #3 (after Build A) | Build B |
| 17 | Stage-0 grey boxes: belt and inserter (same method as #12, #14) | Art | Coder (sizes) | **done** | | `ArtSource/Buildings/` |
| 18 | `Rule:` how we make concept art (director: 3D mock-up renders aren't good enough for lore and art direction). 3–4 methods, the same test scene each way, with a recommendation | Art | GM (lore scene) | now | | A board card with samples |
| 19 | `Rule:` style calibration: how real is our PS2? One subject at 3–4 realism levels, true low-res, sharp pixels, in-game view plus concept frame | Art | | now | | A board card |

## Foundation rules (can come to the board anytime)

| Topic | Owner | Status |
|---|---|---|
| Pixels and vertices per metre | Art | **done** (locked) |
| Palette and readability ("lift the dark colours") | Art | on the board, with mockups |
| Culture look (Ancients' style) | Art | **done** (locked: A + B + C); details wait for #15 |
| #15 Lore whole picture: god, Ancients, the fall, region map, where each culture style lives, with visuals | GM | now (free lane, foundation) |
| Sound loudness, formats, licences | Sound | now (#5) |
| Reward sounds without bells | Sound | on the board |
| Naming style | GM | **done** (locked) |
| Casino words out of the game's text | GM owns the word list (`reports/Mechanist - Loop names v0.md` section 5); Coder applies it | on the board (when to apply) |

## Free lane (only when loop work is done or blocked)

| Department | Items |
|---|---|
| Systems | Tech tree pacing after M1, economy sheet |
| Coder | Tests, groundwork for saving |
| Sound | Music direction (paused until the loop is fun) |
| Art | Giants budget, AI texture tests, enemy and building grey boxes |
| GM | Lore Bible, god lore (after the god name is locked) |
