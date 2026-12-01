# Systems: Factorio and Helldivers 2 design study

Systems Designer, 2026-12-01. Phase 1 research. **Everything here is a proposal.** Nothing changes the game until the director approves it through the Lead.

- **Source notes (with links for every claim):** `Systems - research notes Factorio.md` and `Systems - research notes Helldivers 2.md`. Most Factorio claims come from Wube's Friday Facts (FFF). Most Helldivers 2 (HD2) claims come from Arrowhead interviews, patch notes and the community wiki. The notes mark claims that rest on headlines only or have no source.
- **Words:** this doc uses casino terms for design, as agreed. Player text goes through the Lexicon.
- **Verdicts:** **Copy** (take it as is), **Change** (take the idea and reshape it), **Drop** (leave it out).
- **Decisions this study points to** are logged as proposals in `Systems - decision log.md` (SD-001 to SD-016).

---

## 0. The frame in numbers

| | Factorio | Helldivers 2 | Grand Engine Master (target) |
|---|---|---|---|
| Main goal | rocket launch | none (endless war) | the Awakening (Vigil + burn) |
| Time to the main goal, first player | about 40–50 h (often 50–120 h) | n/a | **16–24 h**: 8–12 h of factory + 8–12 h of fight, interleaved |
| Skilled / speedrun | 8 h achievement; about 1 h 15 m any% | n/a | 3–4 h skilled; about 1.5 h speedrun |
| Time to first automation | 30–45 min in the old tutorial, which Wube called too long (FFF-241) | n/a | **under 8 min** (SD-003) |
| A unit of fighting | a biter attack (seconds to minutes) | a mission (15–40 min), an operation (1–3 missions) | a home raid (1–2 min), a breach (2–4 min), a nest (5–10 min), later a mission (15–20 min) |

**What "4 times shorter" really means.** We are not making Factorio at 4x speed. We keep Factorio's *beats* (feel a chore, then build the machine that removes it; hit a wall; make a logistics leap; take a final exam) and cut the *distance between beats*. Each beat stays, and the walking, waiting and sorting between beats is what we cut. Wube did the same to Space Age: their first internal playthrough took 370 h, and they cut recipe steps, plant types (12 to 2) and outposts until it fit in days (FFF-417). Our tier plan already has about 60 techs against Factorio's 100+. That is the right direction.

**What "half the time is shooting" means.** The fight half is not a minigame between builds. It is where the factory's products get used, and where most of the risk and the biggest rolls live. Section 4 shows how the two halves pay each other.

---

## 1. Factorio: key decisions

Each row: what Factorio does, what it is for, what it costs the player, why it works, and our verdict.

### 1.1 The core loop and progression

| # | Decision | What it is for | What it costs | Why it works | Verdict for us |
|---|---|---|---|---|---|
| F1 | **Hand labour first, then build the machine that replaces it** (hand mine → burner drill; hand feed → inserter; hand build → blueprints + robots). | Each machine is a felt relief from a pain you carried yourself. kovarex keeps one human on the ground so later tools feel earned. | An early slog. Wube found the old opening looked like "a Minecraft clone" and took 30–45 min to reach automation (FFF-241). | The same beat repeats at every scale for 50 hours. | **Change.** Keep the beat, shorten the hand stage to minutes (SD-003). One exception on purpose: **the engine's rev and shift is never automated**. Automation removes chores, never the skill moment (SD-002). The hand crank → kick start → electric starter path is F1 applied to the engine itself. |
| F2 | **Research is paid in manufactured science packs**, one new pack per tier, late techs needing several. | The pack is both the reward currency and an exam: you only advance by proving you automated the last tier. Research speed becomes a readout of your factory. | Each pack is a new production line; blue science (oil) is the famous wall. | Progress is a number the player makes themselves ("science per minute"). | **Copy** (it is already our **keys**). **Change** the cost: fewer steps per key (2–3 intermediates, not 4–5) and one key per tier, no optional colours. |
| F3 | **One mid-game new mechanic** (oil: fluids, pipes, refineries) to break the routine. | Stops the mid-game becoming "more of the same". | The biggest wall for new players. | New rules, not just new ore. | **Copy** (Quickgold, decided). **Change:** teach it in one step. Pipes snap like belts, show flow on hover, and no fluid mixing puzzles. The point is a new shape of build, not a plumbing test. |
| F4 | **Logistics leaps:** belts → trains → robots, each making the old base feel slow. | Rebuilding becomes a choice the player wants. | Rebuilds take hours. | Each leap is a power fantasy. | **Copy** the leaps (rails at tier 2, logistic drones at tier 4). **Change:** a leap must save time on its first use, and the old build must keep working while you replace it. |
| F5 | **Logistic robots arrive late.** In FFF-225 Wube measured robots at 2x or more the throughput of the best belt and worried that bot-only factories are dull. | The player has felt every chore the bots remove. | Late bots can make belts and layout puzzles pointless. | Twinsen's rule: the best way to play should also be the most fun way. | **Change.** Build drones (they place ghosts) come early at tier 2, because building is a chore we want gone fast. Logistic drones (they move items) come at tier 4 and carry less than a top belt, so belts stay the backbone of the puzzle (SD-004). |
| F6 | **Infinite research** after the rocket. | An endless sink and free-play goal. | none | "Number goes up" never ends. | **Copy** for free play after the Awakening (already planned). |
| F7 | **Achievements that encode the design** ("Lazy bastard": at most 111 hand crafts; "There is no spoon": rocket within 8 h). | They show experts another way to play the same game. | none | Cheap replay value. | **Copy** as in-world **records** (biggest ship, fastest Vigil, fewest hand crafts). |

### 1.2 Logistics and building

| # | Decision | What it is for | What it costs | Why it works | Verdict for us |
|---|---|---|---|---|---|
| F8 | **Visible physical belts, fixed recipe times, and throughput caps per belt tier.** | The belt is the debugger: a gap or a backed-up line *is* the diagnosis. The caps create the ratio puzzle. | Maths, external calculators, re-laying belts, spaghetti. | This is the optimising joy itself. | **Copy** the visible belts and the caps. **Change** the maths: clean ratios (1:1, 1:2, 2:3) and an in-game ratio readout on every machine ("needs 2.0/s, gets 1.4/s"), so nobody needs a calculator (SD-013). |
| F9 | **Main bus and city blocks emerge** from the caps and ratios; the game never enforces a layout. | Freedom to invent. | Late-game layouts get huge. | Players invent the structure and feel clever. | **Copy** the freedom. The engine's pipe mouths are the natural hub, so our bus starts at the relic. |
| F10 | **Blueprints, ghosts, copy-paste, the upgrade planner, undo.** Wube made undo depend on construction robots, because without them it "felt like cheating" (FFF-255). | Removes repetition after you have felt it, so the factory can grow without exhausting you. | Locked behind mid-game tech. | Scale grows exactly as effort per building falls. | **Change: give them early.** Ghosts, copy-paste and undo from minute one; blueprints at tier 1; the upgrade planner with tier 2 belts. We are an arcade factory with a 4x shorter run; nobody should hand-place the same assembler row twice (SD-004). |
| F11 | **Trains, with signals as a skill ceiling** (chain signals stop deadlocks). | A deep rule set with a visible, local failure (a stuck train). | Deadlocks, schedule fiddling (2.0 added interrupts to ease it). | Casual players run one train; experts run hundreds. | **Change.** Point-to-point lines into the engine hub, no signals at first. Signals could come later as an optional skill ceiling, never as a requirement for the Awakening. |
| F12 | **Information-rich UI:** alt-mode, production statistics, in-world status icons (no power, no input, output full), Factoriopedia. | A game dense with numbers stays readable: every number is one hover away and sits on the object it describes. | Screen clutter for some. | Problems are found in seconds, not minutes. | **Copy**, plus our own layer: every roll shows its honest odds on hover, and a throughput readout per machine (SD-013). |

### 1.3 Pressure, power, map

| # | Decision | What it is for | What it costs | Why it works | Verdict for us |
|---|---|---|---|---|---|
| F13 | **Pollution draws attacks.** Machines emit a cloud; nests that soak it up send waves. FFF-283 capped how much a nest can store so a big base draws more than a small one. | Enemies are a consequence of your growth, not a timer, and you can read the pressure on the map. | Builders who hate fighting turn on peaceful mode. | You control the pressure. | **Change.** Our pollution is **Attention**: your winnings draw Gleaners. Keep both Factorio lessons: the pressure follows your size, and it is capped so it never snowballs past what defence can answer (SD-005). Drop the smoke cloud. |
| F14 | **Evolution factor** (time, pollution, nest kills) unlocks bigger enemies at thresholds. | The threat curve grows with you. | A slow player gets punished by the clock. | Defence tech lands just before each new enemy size. | **Change** (our **Dark pressure**): drive it mostly by tier and Attention and only a little by wall-clock, so slow builders are not punished. Keep "defence lands one tier first". |
| F15 | **Nest expansion:** biters build new nests in your land. In 2.1 (FFF-445) Wube cut it to fewer, bigger expansions because small ones "annoy the player and create busywork", while saying they like fighting biters. | Keeps the map alive. | Busywork; outposts cut off. | Only when it makes fights, not chores. | **Drop.** Nests stay put and raids come to you. This is Wube's own lesson (SD-005). |
| F16 | **Turret ammo, wall repair, destroyed outposts.** | Defence costs the factory something. | Classic chores: ammo top-ups, repair walks. | Bots fix it late in the game. | **Change.** Field turrets need no ammo (the engine's power field feeds them); walls mend as you walk past (already in) and build drones rebuild ghosts. Special ammo is a factory product for the Diver and for call-downs, where using it is a choice, not upkeep (SD-015). |
| F17 | **Power is its own build** (steam ratios, solar, nuclear), and a shortage causes a **brownout**: everything slows, nothing stops. | A second ratio puzzle; a soft, visible failure. | One more chore chain. | The failure tells you what is wrong without wrecking anything. | **Change.** The engine *is* the power plant, so there is no steam chain. **Copy** the brownout as our **cold engine** (half speed, never broken). |
| F18 | **Safe start, richness grows with distance.** | A fair start; the prize is far away. | Walking. | Going out is the main risk for the main reward. | **Copy** (already in the world plan: 1.4x per ~60 tiles, zones). |
| F19 | **Ore patches run dry,** which forces outposts. | Turns a solved base into a new problem with no script. | Rebuilding mines again and again. | It is Factorio's expansion engine. | **Drop for now.** Veins never run dry. Expansion is pulled instead by richer far veins, ores that only exist out there, and nests guarding rich land. Revisit if bots show players never leave home (SD-011). |

### 1.4 Rolls, spoilage, and how Wube cuts

| # | Decision | What it is for | What it costs | Why it works | Verdict for us |
|---|---|---|---|---|---|
| F20 | **Quality** (Space Age), Factorio's random roll: +1% per module, each tier 10x rarer, the recycler returns 25% "to avoid a net positive recycling loop" (FFF-375). In 2.1 it became an optional toggle. | Lets players choose to grow vertically (better items) as well as horizontally (more machines). kovarex: in big numbers it is statistics; in small numbers it is a gamble on gear. | Complexity; enough players disliked it that Wube made it optional. | Honest odds, with loops capped so they cannot be farmed. | **Copy the lessons, not the system.** It is the closest precedent for our casino layer. (1) Rolls on **drills** are statistics at scale, so they feel fair; rolls on **gear** are a gamble, so they feel exciting. (2) No reroll or scrap loop may ever pay back more than it costs. (3) A roll must never add recipes or sorting; if a roll creates a chore, we cut the roll (SD-012). |
| F21 | **Spoilage** (Gleba): items rot over time. | Rewards throughput over stockpiling. | Players called Gleba "decay, not growth". | Only for players who like it. | **Drop.** It is a chore by design. The hot bonus on chained batches already rewards flow. |
| F22 | **Cut until it fits** (370 h → days); vertical slices early; map-setting knobs. | Process, not a mechanic. | none | It works. | **Copy.** Our tech table, global knobs and bot pace line are already this tool. |

---

## 2. Helldivers 2: key decisions

### 2.1 Philosophy (applies to everything)
- **"Trainwreck in slow motion"** (an Arrowhead designer): fights escalate, but slowly enough to recover. Enemy counts are balanced against their speed, and attacks knock you around instead of killing outright, so you get an "oh no" beat first.
- **"The tingle":** moments where you lean in because you expect things to go badly.
- **Fragile humans with overpowered tools against physically stronger foes.** Primary guns are weak on purpose, so you lean on stratagems.
- **One consistent rule set** ("believability"). Friendly fire follows from it.
- **The 2024 balance lesson:** nerfing favourite weapons broke trust ("every time someone finds something fun, the fun is removed"). The 60-day plan moved threat into enemy *behaviour* and buffed the alternatives instead.

### 2.2 Decisions

| # | Decision | What it is for | What it costs | Why it works | Verdict for us |
|---|---|---|---|---|---|
| H1 | **Stratagem codes:** type a 3–8 arrow sequence, throw a beacon, wait for the call-in. You cannot shoot while typing. | Deliberate friction: a skill performed under pressure. | You are exposed; you misinput under stress. | Typing is a small rhythm game; codes become muscle memory. | **Change.** Our input is **rev and shift**, the same skill as shipping the engine (already in). It does the same job and is ours, not a copy. Rule: the Diver cannot shoot while revving. |
| H2 | **Call-in delay, a thrown marker, cooldowns, limited uses.** | Predict where enemies will be; pace the mission ("fire everything, survive the gap"). | Misthrows, a Charger running off with your beacon. | The gap between decision and result is where the stories happen. | **Copy** the delay and the marker (already: lands after 2 s). **Change** cooldowns into **charges made by the factory**: ships store strikes (up to 3), and the factory builds call-down pods. Keep a short cooldown floor (about 15 s) so a full stock cannot be dumped in one second. |
| H3 | **Weak primary gun, strong stratagems.** | Forces you onto the big tools. | Players complain the guns are weak. | Every stratagem matters. | **Copy. This is the main bridge between the halves.** The Diver's gun handles chaff. Anything big needs what the factory makes: strikes, call-downs, piercing rounds, turrets (SD-006). |
| H4 | **Armour against penetration:** above = full damage, equal = 65% (raised from 50% because it was "overly punishing"), below = no damage. Heavies need a specific tool. | Loadouts become role choices. | Wrong loadout = helpless. | You need the right tool, so tools matter. | **Change: three armour levels** (none, plated, heavy). Equal = 65% (Arrowhead's tuned value), lower = 25%, never 0 (a single-player game must not lock out a player who brought the wrong kit). Piercing comes from the factory (SD-007). |
| H5 | **Friendly fire always on; ragdoll.** | Consistent rules; slapstick comedy; spatial discipline in co-op. | Undeserved deaths; ragdoll stunlock (fixed in 2024). | Failure is the content. | **Change.** We are single-player for now. Our version of spectacular failure is the **over-rev strike** (lands late and off target, already in) and the **meltdown**. Strikes may knock the Diver down but never wreck the player's own buildings: a rebuild chore is the wrong kind of failure for us. Take the ragdoll lesson: lose control briefly, never in chains. |
| H6 | **Telegraphed, interruptible escalation:** only enemies that have spotted you call reinforcements, the call has a visible cue (orange mist, a flare), and killing the caller stops it. | Spikes you can see coming and might stop, so failure feels like your own fault. | Missed callers cascade. | Skill decides how bad it gets. | **Copy.** A **Lantern-bearer** Gleaner raises its lantern to call more; kill it during the raise and the extra wave never comes. Raids keep a short, physical tell (lights on the horizon, a rumble, 5–8 s) instead of a countdown, which fits "surprise raids" and still gives the "oh no" beat (SD-008). |
| H7 | **Spawn director:** a finite enemy budget placed by distance to players; heavies spread out in time after "too many heavies" complaints; patrols scale with player count. | Pressure where the player is, without unfair spikes. | Earlier versions spiked heavies. | Steady pressure you can read. | **Copy.** A raid is a **points budget** set by Attention and Dark pressure. Heavies cost many points and come at most one at a time, spaced. Raids spend the budget near the loot they want (SD-008). |
| H8 | **Mission = drop, objectives, extraction under rising pressure,** with a timer. | A natural three-act climax without scripting. | Long missions; a wipe at the end costs samples. | Every mission has a peak. | **Copy for missions later** (already in the fight plan). **Change for home:** home raids are short spikes (1–2 min); a breach is the home version of an extraction (hold the side). "Cash out or push on" is our extraction choice. |
| H9 | **Stealth or loud** as a moment-to-moment risk dial. | Another path for solo players. | Complexity. | Fighting is optional at each moment. | **Drop for home raids** (the base is loud by nature). Park for nest missions later. |
| H10 | **Difficulty 1–10 picked by the player; better currencies gated by difficulty** (rare samples from 4, super from 6). | Players climb on purpose. | The top end became a min-max race (Pilestedt agreed). | Steep rewards pull you upward. | **Change:** difficulty is distance (Home → the Dark), already planned. **Copy** the gating: rare shards only from the Wilds out. |
| H11 | **Currency at risk vs currency safe.** Samples drop on death and only count if extracted; medals and credits are safe on pickup. Low caps push spending. | Risk on the upgrade currency gives tension; safe currencies avoid rage. | Lost samples in water hurt. | You always have something to lose, never everything. | **Copy.** What the factory makes at home (bars, keys) is always safe. What the Diver carries in a fight (ore, shards, loot) spills on going down and must be picked up. Gleaners go for spills, which creates instant rescue missions (SD-009). |
| H12 | **Reinforcement budget** (5 lives per player, then 1 per 2 min); your gear stays on your body. | Death is cheap, running out is expensive. | Long walks back. | Your corpse becomes an objective. | **Change.** Home: free respawn at the engine after 8 s (already). Missions later: a drop-pod budget. The spill pile is our "run back to your body". |
| H13 | **Mostly horizontal progression:** new verbs (stratagems), modest % upgrades (ship modules). | A new player with a good tool still helps. | A late sample grind with nothing to buy. | Unlocks change how you play, not just numbers. | **Copy.** One new fight verb per tier (already planned). Engine-bay upgrades stay modest (+10–25%). Every currency needs a sink at every stage of the game. |
| H14 | **Galactic War and a human Game Master:** one shared war; every mission is a vote; losses become legend. | Gives each 20-minute mission a reason. | One mission's impact is invisible. | A story the community writes. | **Change.** We have one long world, not a shared one. The **Dark's front** is a visible line on the map that your fights push back and that creeps forward on its own very slowly. It only raises raid size and nest strength; it never builds anything in your land (F15). A scripted "Dark director" can throw events later. **Park** until missions exist. |
| H15 | **Heavy, clunky handling:** weight, slow reloads, stamina, diving. | Fragility; being outnumbered feels real. | Feels sluggish next to other shooters. | Supports "trainwreck in slow motion". | **Change.** Lighter and more arcade than HD2: our players are half factory players. The weight goes into the **call-downs** (heavy, slow, devastating), not into the Diver's walk. |
| H16 | **Watering holes:** devices that pull a split squad back together (resupply, dropped samples, respawn placement). | Third person splits players up. | none | Shared points of interest. | **Change.** Single-player: the **engine** is the watering hole. You respawn there, strikes come from it, and supply is there, so fights keep pulling you back to the heart of the base. |
| H17 | **No timed content** ("Warbonds never expire"). | No fear of missing out. | none | No dread on login. | **Copy** in spirit: nothing in the world is missable or timed. |
| H18 | **Satire turns failure into a joke** ("Managed Democracy" propaganda). | Failure becomes funny instead of bitter. | none | The game is in on the joke. | **Change** (for the High Mechanist): the Engine cult's rites reframe death and meltdown ("the Engine tasted your offering"). |
| H19 | **Balance: buff the alternatives, tune threat through behaviour** (limited, visible enemy rockets; flinching; slower Charger turns), "fun over balance for its own sake". | Learned the hard way (the 2024 player drop). | none | Players trust that a gun "does what it says on the box". | **Copy as our balance rule** (SD-001). |
| H20 | **Pre-production:** HD2 took about 8 years instead of 3 because Arrowhead skipped pre-production. | Process. | none | none | **Copy:** small playable slices first, as we do. |

---

## 3. The chore audit

A **chore** is a task the player must repeat that has no decision in it. Factorio's own answer to chores is "feel it, then automate it". Ours is: **cut the chores that have no decision; automate early the ones that do; keep the decisions.**

| Factorio chore | Why Factorio has it | Our answer | Status |
|---|---|---|---|
| Hand mining for a long time | Baseline for automation | Hand mining is only the first minutes. Crude belts, inserters and drills from minute one (v7.4). First automation under 8 min. | in, tune |
| Hand crafting queues | Baseline | Auto-craft of missing intermediates (in). Hand crafting ends at tier 1. | in |
| Feeding furnaces and burners with fuel | Fuel logistics | The engine is the one smelter and power plant. Only the engine eats coal, through inserters. No per-machine fuel. | in |
| Inventory sorting and juggling | Physical inventory | No carry limit (in). Hold E to dump into a chest; filters on chests. | in |
| Long walks | Big map, one body | Short walks home: build reach from the drone eye (planned), vehicles (slice 9), point-to-point trains. A "recall to engine" when not in a fight. | proposal |
| Laying the same build again | No copy tools early | Ghosts, copy-paste and undo from minute one; blueprints at tier 1; build drones at tier 2 (SD-004). | proposal |
| Re-laying belts to upgrade tiers | No in-place upgrade | Upgrade planner arrives with tier 2 belts; place a faster belt over a slower one in place. | proposal |
| Ratio maths and calculators | Fixed recipe times | Clean ratios and a live "needs / gets" readout per machine (SD-013). The puzzle stays; the spreadsheet goes. | proposal |
| Finding why something stopped | Dense factory | In-world status icons and hover odds (F12). | partly in |
| Waiting on research | Labs take time | Research queue (in), short early times (15–45 s), and the next buy comes soon (v7.4). The fight half fills the wait, which is kovarex's own rule: fill a wait with something fun (FFF-106). | in |
| Turret ammo top-ups | Ammo is a resource | Field turrets run on the engine's power; no ammo (SD-015). | proposal |
| Wall repair and rebuilding after attacks | Damage persists | Walls mend as you walk past (in), drones rebuild ghosts later. Raids steal; they rarely wreck. | in |
| Patch depletion and new outposts | Push expansion | Veins never run dry for now; expansion is pulled by richness and rare ores (SD-011). | in |
| Clearing nests that expanded | Keeps the map alive | No expansion. Nests are fixed targets you choose to hit (SD-005). | in (design) |
| Pollution management | Pressure system | No pollution. Attention, which you control by how hard you push (SD-005). | in |
| Power ratio builds | Second puzzle | The engine is the power plant. | in |
| Train signals and deadlocks | Skill ceiling | No signals at first; point-to-point lines. | proposal |
| Fluid plumbing puzzles | Oil wall | Quickgold pipes snap like belts, no mixing (F3). | proposal |
| Spoilage | Gleba theme | None. | dropped |

**What we keep on purpose, because it is the fun:**
1. **The bottleneck hunt:** belts have caps, machines have rates, and the player finds and fixes the slowest link.
2. **Layout:** where to put each block, how the bus runs, where the outposts go.
3. **Expansion choices:** which vein, how far, how dangerous.
4. **The engine:** rev, shift, push or ship. This is the one hands-on task that never gets automated, because it is a decision every time (the sim shows no simple rule plays it well).

**What makes ours more arcade than Factorio:**
- Every few seconds something pays: smelted bars fly out of the engine, milestones double scores, drills roll surges.
- The heartbeat of the engine gives the calm half a rhythm, like a slot reel you keep an eye on while you build.
- Raids break up long building stretches before they get dull.
- Big visible numbers (v7.4), with honest odds.

**One risk to watch:** a chore can hide inside a new casino system. Every roll that creates something to pick up, sort or carry back adds work. The v8 Slagborn test already showed this ("mostly a chore"). **Test for every new system: does it add a decision, or only a task?**

---

## 4. Half and half: how the build half and the fight half feed each other

### 4.1 The two flows

**Factory → Fight: the factory is your armoury.**
1. **Engine strikes** are stored by ships (up to 3). A better ship stores a stronger strike. *(in)*
2. **Call-downs** (supply drop, turret pod, later more) are built by the factory and called in the fight (H2, H3).
3. **Piercing rounds** and other special ammo are factory products; plated and heavy Gleaners need them (H4).
4. **Turrets and walls** hold a front while you are elsewhere.
5. **Gear and vehicles** come from roll-crafting (EQ, VEH, designed by the director later).
6. **The power field** decides where turrets work, so growing the field grows your defence.

**Fight → Factory: the fight protects and pays the factory.**
1. **Protect the winnings.** Gleaners steal piles, chests and the bar tray. Every kill is a roll that pays ore. *(in)*
2. **Open new sides.** A breach opens a side of the relic, with richer veins behind it. *(in)*
3. **Clear nests** to reach rich land and rare ores the factory needs for the next tier.
4. **Shards** from fights pay for engine-bay upgrades, which make the factory and the burn better.
5. **Lower the pressure.** Winning fights pushes the Dark back (H14, later).

**The engine sits in the middle of both.** Ships pay the factory (bars) and arm the fight (strikes). Big ships raise Attention, which brings raids. The same rev-and-shift skill drives the burn and the strike. That is the game's spine: **one skill, two payoffs, one risk.**

### 4.2 Keeping the time split near half

The director's target is half and half. Factorio's attacks are short interruptions; HD2 is fighting all the time. We need something in between.

| Phase | Build / fight (proposal) | Why |
|---|---|---|
| Tier 0 (first 30 min) | about 75 / 25 | Learn the factory first. Raids are small and teach the strike. |
| Tiers 1–3 | about 55 / 45 | Breaches and the first nests. |
| Tiers 4–6 | about 45 / 55 | Missions and nests in the Deep, then the Dark Tide. |
| **Whole world** | **about 50 / 50** | the director's frame |

**How to measure it:** the bot pace line logs the share of time in Fight mode per tier (SD-010). Raid gaps and nest rewards are the knobs.

**How to keep it from feeling like an interruption** (Factorio's peaceful-mode players warn us):
- The factory keeps running in Fight mode, so a fight never costs production.
- A raid gives a 5–8 s physical tell before the swoop (H6), and never cancels an action in progress.
- Raids are short (1–2 min). Long fights are always ones the player chose to start (breaches, nests, missions).
- **Most fight time should be chosen, not forced.** In the plan's 8–12 hours of fighting, home raids are only 1.5–2 hours. The rest is breaches, nests and missions the player picks. That is how we keep half the time on fighting without making builders feel attacked.

### 4.3 Dopamine pacing across the halves (design view)
- **Build half:** small, steady wins (bars flying out, milestone doubles, drill surges), with a big, chosen risk every few minutes (push or ship).
- **Fight half:** a spike of tension (the tell), an "oh no" peak, a big release (the strike lands), and loot rolls on every kill.
- **The bridge:** a big ship is a jackpot in the build half that also loads the biggest strike, and draws the next raid. The win is also the cause of the next fight, the way a pile of chips draws attention at a table.

---

## 5. What this study points to (summary of SD-001 to SD-016)

| ID | Proposal | From |
|---|---|---|
| SD-001 | Balance rule: buff the alternatives and tune threat through enemy behaviour; never nerf the fun thing first. | H19 |
| SD-002 | Automation removes chores, never the skill moment (the engine's rev and shift stays manual). | F1 |
| SD-003 | First automation under 8 minutes for a new player. | F1, FFF-241 |
| SD-004 | Copy tools early: ghosts, copy-paste and undo from minute one, blueprints at tier 1, build drones at tier 2; logistic drones at tier 4, carrying less than a top belt. | F5, F10 |
| SD-005 | No pollution, no nest expansion. Attention drives raids and is capped. | F13, F15 |
| SD-006 | Weak gun, strong factory-made tools. | H3 |
| SD-007 | Three armour levels; equal = 65%, lower = 25%, never 0. | H4 |
| SD-008 | Raid director: a points budget, spaced heavies, a short physical tell, interruptible Lantern-bearers. | H6, H7 |
| SD-009 | Home goods are safe; what the Diver carries spills. | H11 |
| SD-010 | Measure the build/fight split per tier with the bot; target 50/50 over a world. | frame |
| SD-011 | Veins never run dry (for now); expansion is pulled by richness and rare ores. | F19 |
| SD-012 | Roll rules: statistics at scale, a gamble in small numbers, no net-positive loops, no roll that adds a chore. | F20 |
| SD-013 | Clean ratios plus a live "needs / gets" readout. | F8, F12 |
| SD-014 | Soft failures everywhere; meltdown is the one hard, local failure. | F17 |
| SD-015 | Field turrets need no ammo; special ammo is a factory product used by choice. | F16 |
| SD-016 | Strike charges replace cooldowns, with a short cooldown floor; the Diver cannot shoot while revving. | H1, H2 |

## 6. Open questions for the director (through the Lead)
1. ~~**Depletion:** keep "veins never run dry" (SD-011), or bring back a slow "vein runs cold"?~~ **Decided 2026-12-01: veins never run out** (SD-011 approved).
2. **Call-down input:** should every call-down use rev and shift (one skill for everything), or only the engine strike, with other call-downs on a simple key? (Recommendation: rev and shift for the strike only, so it stays special.)
3. **The build/fight curve:** is 75/25 early, rising to 45/55 late, the right shape, or should it be 50/50 from the start?
