# Factorio design study: key decisions, intent, cost, why it works

Researched 2026-12-01. Primary sources are Wube's Friday Facts (FFF, factorio.com/blog/post/fff-N), the official wiki, and interviews. Claims I could not tie to a source found in this session are marked **[unsourced]** (from general knowledge; treat as likely but unverified). Quotes are short; the rest is paraphrase.

Current state of the game (context): base game 1.0 (2020) and 1.1; 2.0 + Space Age expansion (Oct 2024); **2.1 went stable 23 Oct 2026 and Wube calls it the last major update** (FFF-440 "2.1 plan", Klonan, 2026-05-29: no new planets, enemies or research trees; only QoL, small features, polish, modding). https://factorio.com/blog/post/fff-440

---

## 1. Core loop: hand-crafting to automation ("bootstrapping")

**Decision.** The player starts as one character with a pickaxe and a hand-craft queue. Everything early is mined and crafted by hand; each machine you build replaces a piece of your own labour (burner drill replaces hand mining, inserter replaces hand-feeding, assembler replaces hand-crafting). The whole game is a chain of "make the thing that makes the thing".

**Intent (sourced).**
- kovarex: the game is about figuring out how to automate it, and especially "put automation stuff on the map" (Software Engineering Daily, 2024). https://softwareengineeringdaily.com/2024/11/07/factorio-with-michal-kovarik/
- kovarex calls automation near-limitless leverage of human work, most visible with "one human and endless factories"; progression is "very important in my game design philosophy". He keeps a single avatar (not a god view) so that later tools (construction robots, spidertron, remote control) feel *earned*. He frames the game as "the optimistic fantasy, that the human is always in control till the end", and rejected an idea of an AI helper that would automate expansion itself because it makes the player unnecessary. https://www.pushtotalk.gg/p/factorio-claude-code
- FFF-106 "Brain satisfaction tool" (kovarex): models motivation as a draining reserve; early rewards should come easily, later waits can be longer because investment has grown. Early mining is slow, so they added animations/particles to make waiting less tedious; the menu background shows a big factory so the player knows what they are working toward; blueprints and personal logistics exist to cut repetition and make progress feel tangible. https://factorio.com/blog/post/fff-106

**Why hand-crafting stays slow.** It is the baseline that automation is measured against: the felt speed-up only exists if the manual version hurts a bit. But Wube also treats hand work as an onboarding *risk*: FFF-241 (New player experience, V453000/Abregado, 2018) found the old tutorial's manual mining and hand-crafting made the game look like "a Minecraft clone", and it took **30-45 minutes to reach automation**, which they called the game's central purpose; the redesign aimed to get to assemblers and electricity in the first level. https://factorio.com/blog/post/fff-241 Another FFF notes that if the first 15 minutes feel bad, a player will likely quit (snippet seen via search; FFF number not confirmed).

**The achievements encode the design.** "Lazy bastard": launch a rocket hand-crafting **no more than 111 items** (practical minimum ~101). It tells experienced players the whole game *can* be automated from minute one. https://wiki.factorio.com/Achievements

**Cost to player.** Early slog; hand mining iron at ~0.5/s [unsourced] is the first chore. New players can stay in "hand mode" too long.

**Why it works.** Each automation step is an immediately felt relief of a pain the player personally carried. The loop is self-similar at every scale (replace hand-feed with inserter, replace belts with trains, replace building with blueprints+bots), so the same emotional beat repeats for 50+ hours.

---

## 2. Belts, inserters, splitters; ratios; physical logistics; bus vs blocks

**Decision.** Items move as visible physical objects on two-lane belts; inserters move them in/out of machines; splitters divide/merge. Throughput is finite per belt tier (15/30/45 items/s for yellow/red/blue [unsourced, wiki-standard]; Space Age turbo belt **60/s**, FFF-393). Recipes have fixed times, so "how many assemblers per belt" becomes a ratio puzzle.

**Intent.** Twinsen in FFF-225 (Bots versus belts part 2): devs should ensure "the most optimal way of play is also the most fun" one; they wanted belt megabases to stay visible, inspiring examples for new players. They chose to buff belts with **splitter input/output priority and filters** (0.16) rather than make belts redundant. https://cf-www.factorio.com/blog/post/fff-225
- Belt stacking (FFF-393, "Putting things on top of other things"): they long believed higher belt throughput "can't be done" without trivialising logistics; Space Age's planet-locked tech let them lock it deep in the tree. Bulk inserter only swings with a full hand so stacks stay full; stack size up to **4** (chosen as a large buff that doesn't break the graphics); bulk inserter hand 16; quality can multiply throughput ×6.25. Filter inserters were removed (all inserters get 5 filters) to cut entity count. https://direct.factorio.com/blog/post/fff-393

**Cost.** Ratios require maths or external calculators; belts must be re-laid when designs change; spaghetti.

**Why it works.** Visible logistics are their own debugger: a gap on a belt or a backed-up line *is* the diagnosis. The ratio puzzle produces the optimisation drive. Throughput caps force designs to grow structure.

**Emergent layouts (community, not dev-designed).**
- **Main bus**: a wide parallel belt spine carrying the most-used intermediates, with production branching off. Works early/mid when you can plan ahead; breaks down when too thick. https://wiki.factorio.com/Tutorial:Main_bus
- **City blocks**: a grid of rail-ringed blocks, each a self-contained module fed by trains; modular and extensible, more junction overhead. Late game, many players drop the bus for robots (wiki). Forum discussion: https://forums.factorio.com/viewtopic.php?p=223705
- Design note: neither is enforced; they emerge because throughput caps + fixed recipe ratios + infinite map reward standardised modules.

---

## 3. Tech tree and science packs as the progression spine

**Decision.** Research in labs consumes science packs, which are themselves manufactured products of growing complexity (automation/red, logistic/green, military, chemical/blue, production/purple, utility/yellow, space/white in the base game) [colour list unsourced]. Research has a pack count and a per-unit time. After the rocket, **infinite research** (e.g. mining productivity, worker robot speed) with exponentially rising cost [unsourced] gives an endless sink.

**Intent.** FFF-241's redesign goals: give goals through the tech tree, labs and the tech GUI early, and make *every* recipe unlocked through a technology so research drives progression. https://factorio.com/blog/post/fff-241

**Cost.** Each new pack is a new production line; blue science (oil) is the classic wall.

**Why it works.** The science pack is both the *reward currency* and an *exam*: you can only advance by proving you automated the previous tier. Making it a physical item means progression speed is a direct readout of factory throughput ("science per minute" becomes the player's own KPI).

---

## 4. Logistic robots: late arrival and the bots-vs-belts debate

**Decision.** Construction and logistic robots arrive mid/late (logistic system requires utility/yellow science in vanilla [unsourced]). Personal logistics (auto-restock of your inventory) and construction bots change the game from hand placement to remote planning.

**Intent / debate (FFF-224/225, 2018).** kovarex measured a robot lane at **~16.4k items/min vs ~9.6k for a compressed express belt** (≈19.5k with robot speed research): bots "at least 2 times stronger", likely 5x+ in real factories. kovarex compared bots to the Death spell in Baldur's Gate: powerful and satisfying but shouldn't be the only tool; bot-only factories go dull and make trains and expansion feel pointless. Proposed nerfs: remove the robot cargo-size research or multiply charge time. Goal: combining transport types should be strongest. https://cf-www.factorio.com/blog/post/fff-225 (What shipped: splitter buffs shipped in 0.16; I could not confirm a bot nerf actually shipped - **[unsourced]** that cargo research remained.)

**Why late.** kovarex: single-character progression makes robots feel earned (Push to Talk, above). Bots arriving late means the player has already *felt* every chore bots remove.

**Cost.** Bots trivialise layout puzzles; balance worry above.

---

## 5. Biters and pollution as the pressure system

**Decision.** Every machine emits pollution; it spreads as a cloud over chunks and is absorbed by terrain and trees. Spawners that the cloud reaches absorb it and convert it into attack groups. Evolution rises with time, pollution and spawner kills; higher evolution unlocks bigger enemies. Enemies also expand into new nests.

**Mechanics (wiki, flagged as partly outdated for 2.1).** Evolution defaults: time 0.000004/s, pollution 0.0000009 per unit, spawner destroyed 0.002; increases multiplied by (1 − evo)² since 0.13. Medium biters ~20%, big ~50%, behemoth ~90% evolution. Attacks every 1-10 min (random). Expansion every 10-60 min, groups 5-20, 3-5 chunks from existing spawners. Attackers path ignoring player structures unless blocked. Peaceful mode added in 0.7.1. https://wiki.factorio.com/Enemies

**Intent.**
- FFF-283 (0.17): attack frequency must reflect pollution. Spawners used to store unlimited pollution (one held 100k+ when a unit cost 200), so a big and small base got the same attacks. Fix: cap absorption at 3x the cost of the most expensive spawnable unit. https://cf-www.factorio.com/blog/post/fff-283
- FFF-445 "The Biters Bite Back" (Klonan, 2026-08-07, 2.1): "I like the biters and I like fighting them", but small expansions "just annoy the player and create busywork". 2.1 made expansion **fewer, bigger nests** sized to evolution and map setting (max 80; 10-20 early after 2.1.13 retune), nests indistinguishable from map-generated ones, faster nest building (30 s default, 10 s deathworld), and a radar alert when a nest is built in radar range. https://direct.factorio.com/blog/post/fff-445
- Achievement "It stinks and they don't like it": trigger an attack through pollution - teaches the causal link. Several achievements are disabled with peaceful/no enemies.

**Defence toolkit.** Gun turrets (need ammo, hand or inserter fed), laser turrets (electric, no ammo), flamethrower turrets (oil), walls, artillery (late, clears nests at range) [unsourced detail]. FFF-440: their 2.1 deathworld playtest used "Keeping your hands clean" (no attacking nests until artillery).

**Cost.** Ammo refilling, wall repair, destroyed outposts, frustration for builders - hence peaceful/no-enemies options and slider settings.

**Why it works.** Pollution makes enemies a *consequence of growth*, not a timer: the player controls the pressure and can read it on the map (pollution overlay). It also gives the factory a second purpose (produce defence) and the character a reason to exist (clearing nests). The devs' own line: fighting is fun, busywork is not.

---

## 6. Power

**Decision.** Burner phase → steam (offshore pump, boilers, steam engines) → solar + accumulators → nuclear (reactors with neighbour bonus, heat exchangers, turbines). Priority: solar first, steam/turbines meet the rest, accumulators last resort. Insufficient power causes **brownout**: every machine runs proportionally slower, with a power gauge on each entity; no power shows a blinking icon (forum/wiki). https://forums.factorio.com/viewtopic.php?p=248933

**Why it works.** Brownout is a graceful, global failure: the whole factory slows rather than stops, which is visible (inserters crawl, lights dim) and diagnosable in the power stats GUI. It turns power into a second ratio puzzle and a natural expansion trigger. Solar trades space for zero fuel logistics and zero pollution; nuclear trades complexity (and risk) for density. Coal-fired steam is a pollution source, linking power to the biter system. No FFF design-intent source found for brownouts **[unsourced intent]**.

---

## 7. Map and resources

**Decision.** Procedural infinite map. A fixed-size **starting area** always has coal, iron, copper and stone patches and a lake, no cliffs, no oil/uranium. **Patch richness increases with distance from the start**. Patches deplete (except oil, which declines to a minimum yield [unsourced]), forcing expansion to outposts. Settings: per-resource frequency/size/richness, enemy frequency/size/start-area, expansion and evolution toggles, cliffs, water; presets (Rich resources, Rail world, Ribbon world, Death world). https://wiki.factorio.com/Map_generator

**Why it works.** Depletion converts a solved base into a new problem without any scripted event; distance-scaled richness makes the outward push rewarding and makes trains necessary. Map presets let players dial the pressure (deathworld vs railworld).

**Space Age note.** Vulcanus gets basic resources from lava specifically "to avoid copper/iron/stone mining sites" (FFF-417), i.e. the devs cut the outpost chore where it didn't serve the planet's identity. https://direct.factorio.com/blog/post/fff-417

---

## 8. Trains and signals as a skill ceiling

**Decision.** Rails, locomotives, wagons, stations with schedules. Signals split track into blocks; a block holds one train. **Chain signals** (FFF-81, 2015) let a train enter only if it can also leave the next block, which is how intersections avoid deadlock. https://cf-www.factorio.com/blog/post/fff-81 , https://wiki.factorio.com/Tutorial:Train_signals

**2.0 changes.** FFF-389: **interrupts** (conditions checked before leaving a station, e.g. "refuel if low") shareable across train groups, framed as making train control approachable without rewriting schedules. FFF-395: generic interrupts, stop priority; trains to missing/disabled stops now wait instead of repathing onto the mainline "causing chaos". Status icons replace flying text. https://cf-www.factorio.com/blog/post/fff-389 , https://factorio.com/blog/post/fff-395 2.0 also added elevated rails [unsourced detail].

**Why it works.** Signals are a small rule set with a deep failure space (deadlocks), which makes a natural skill ceiling: casual players run one train per track, experts run hundreds. Failure is visible and local (a stuck train), not catastrophic.

---

## 9. Removing repetition: blueprints, ghosts, bots, upgrade planner, undo

**Decision.** Ghost placement (build intent without having the items), blueprints (copy a layout, store in a library, share as strings), construction bots that build ghosts, the deconstruction planner, the upgrade planner (swap tiers in place), undo/redo. Destroyed entities leave ghosts that bots rebuild [unsourced detail].

**Intent.**
- FFF-255 (Construction tools, 2018): native undo deliberately depends on construction robots being available; other ways would feel like cheating. Upgrade planner was a mod brought in-game, working inside blueprints too; blueprint library became a side panel. https://factorio.com/blog/post/fff-255
- FFF-412: redo (Ctrl+Y), undo of wire connections, fixes to blueprint undo. https://factorio.com/blog/post/fff-412
- FFF-191 (Twinsen): quickbar becomes shortcuts; clicking a shortcut for an item you don't have gives a ghost so you can keep planning. https://factorio.com/blog/post/fff-191
- FFF-106: blueprints and personal logistics cut repetition and make progress tangible.

**Why it works.** The tool to remove a chore arrives *after* the chore has been felt (same beat as section 1, one level up). Scale goes up exactly as manual effort per building goes down, which is what lets "the factory must grow" (a community motto; I found no Wube origin for it) stay fun instead of exhausting.

---

## 10. UI / QoL / readability

- **Alt-mode**: overlays recipe icons, inserter directions and contents on everything [unsourced; no FFF found in session]. It makes the visible factory also a readable diagram.
- **Production statistics**: produced/consumed per item, multiple time windows, power graphs. FFF-337 was a style rewrite of this long-standing GUI. https://cf-www.factorio.com/blog/post/fff-337
- **Factoriopedia** (FFF-397): one GUI gathering all game information; Alt+click almost anything opens its page; includes modded content. Motivated by multi-planet play and remote view. https://factorio.com/blog/post/fff-397
- **Connection highlighting and range feedback** (FFF-261, kovarex): new players didn't understand why they couldn't reach far objects, so short flying text was added; highlighting connected entities shows if an inserter is one tile off. kovarex's lesson from a no-dialog tutorial: "nothing is for free"; getting stuck on a missed basic step is very frustrating, and some things are better shown than discovered. https://factorio.com/blog/post/fff-261
- FFF-241 also criticised information scattered across objective window, console and bubbles; goal: unify channels.
- FFF-395: status icons over locomotives instead of transient flying text.

**Why it works.** The game is dense with numbers, but almost every number is one hover or one keypress away and attached to the object it describes. Failure states (no input, output full, no power, no path) are shown as icons in the world.

---

## 11. Pacing numbers

- **Tutorial to first automation**: old tutorial 30-45 min; redesign aimed much sooner (FFF-241).
- **First rocket, average player**: HowLongToBeat main ~42.5 h (secondhand via forum, https://forums.factorio.com/viewtopic.php?p=380812); aggregators ~50 h main / ~90 h extra / ~150 h completionist; first-timers commonly report 50-120 h (one: rocket at 117 h, https://forums.factorio.com/viewtopic.php?p=488012).
- **Achievement targets**: rocket within **8 h** ("There is no spoon"), within **15 h** ("No time for chitchat"), locomotive within **90 min** ("Getting on track like a pro"), Space Age finish within **100 h** / **40 h**. https://wiki.factorio.com/Achievements
- **Speedruns**: Team Steelaxe any% multiplayer WR 1 h 15 m 21 s (FFF-344, 2020, https://factorio.com/blog/post/fff-344); single-player any% ~1 h 19 m on 1.1 (speedrun.com snippet; check live board); default-settings SP runs on 2.0 around 2.5-3 h (snippet).
- **Space Age internal**: first full internal playthrough took **370 h**, judged far too long; after simplifying, a LAN party finished in 4 days (FFF-417). 2.1 deathworld LAN finished all planets in **53 h 15 m** (FFF-440).
- **What slows people down** [mostly unsourced, consensus]: oil processing (blue science), ratio confusion, spaghetti requiring rebuilds, biter pressure on poorly defended outposts, first train network, perfectionism/rebuilding the base.

---

## 12. Space Age

**Planets with different rules** (FFF-417, kovarex 2024-06-28): planets are hand-designed prototypes tied to progression, not random. Guideline after the 370 h test: "The game progression needs to be faster" and "The planet specific gameplay needs to be more distinct." Vulcanus: resources from lava. Fulgora: first version too base-game-like, reworked (scrap recycling). Gleba: harvestable plants cut **12 → 2**. Landing pads: originally many placeable pads, tedious and cheesy → one expandable pad per planet. Planet-specific buildings exportable to other planets made expansion more motivating. Method: bare-bones vertical slices early ("Retroactively, this was a very good idea"); simplify overly complex drafts because shaving off a prototype is easier. https://direct.factorio.com/blog/post/fff-417

**Spoilage** (FFF-414, Gleba): biological items spoil over time (roughly **2 h down to a few minutes**), turning into a "Spoilage" item; freshness is inherited by products; agricultural science spoils and loses research value. Counters: inserters can pick freshest or most spoiled; splitters filter spoilage; burn it, recycle it, or turn into nutrients. Intent: keep spoilage a visible item; reward throughput over stockpiling; exempt some products so it doesn't get excessive; make fast space platforms matter. https://cf-www.factorio.com/blog/post/fff-414 (Players objected that Gleba was about "decay, not growth" - forum.)

**Quality** (FFF-375, kovarex, 2023-09-08) - the random-roll mechanic:
- Purpose: give mid/late game a reason to weigh *vertical* growth (better items) against *horizontal* (more production) without multiplying recipes; complexity is "explicitly opt-in" (hidden until quality modules are researched).
- Odds: quality module 1 adds **+1%** chance; each further tier jump is **10x less likely** (1000 gears → ~9 uncommon + ~1 rare). Higher module tiers/quality raise it; ingredient quality carries over (never lower than inputs). Quality modules can't go in beacons; speed modules carry a quality penalty.
- On randomness: "In big numbers, the quality is basically statistics"; in small numbers kovarex embraces it as a different fun - gambling on armour/equipment crafted in an assembler full of top quality modules.
- **Recycler** returns **25%** of ingredients, set that low "to avoid a net positive recycling loop" (productivity capped at +300%). Legendary items cost about **56x** normal by a straightforward method. Tiers unlock progressively (epic on an early planet, legendary on the last).
- 2.1: quality became an **optional toggle** for Space Age, recycler split into its own mod (news coverage, https://patched.gg/games/factorio/friday-facts-449-21-stable). This is a notable admission that not all players wanted the roll mechanic.
https://factorio.com/blog/post/fff-375

**Other Space Age lessons**: space logistics was refactored from many ejectors to logistic groups (FFF-417); 2.1 added mixed-item rockets and pad unloading (news). Enemies per planet: Gleba pentapods (FFF-424), demolishers on Vulcanus (wiki mentions they roam even in peaceful).

---

## 13. Pain points and how Wube addressed them

| Pain point | Fix over time | Source |
|---|---|---|
| Hand mining / hand crafting slog, game looks like Minecraft | Tutorial redesign to reach assemblers + power in level 1; mining particles/animations to soften waits | FFF-241, FFF-106 |
| Inventory juggling, quickbar rearranging | Quickbar → shortcut bar; ghost from shortcut when you lack items; personal logistics (bots restock you) | FFF-191, FFF-106 |
| Re-laying belts / upgrading tiers | Upgrade planner in base game, works on blueprints; undo/redo | FFF-255, FFF-412 |
| Repetitive building | Blueprints, blueprint library, construction bots, ghosts | FFF-255, FFF-106 |
| Belt throughput ceiling vs bots | Splitter priority/filters (0.16); belt stacking ×4 and turbo belts (Space Age) | FFF-225, FFF-393 |
| Turret ammo resupply | Laser turrets (no ammo), inserter-fed ammo belts, logistic requests; bots repair/rebuild | [unsourced] |
| Wall repair, outposts destroyed | Construction bots auto-repair and rebuild ghosts of destroyed entities; radar alerts | [unsourced]; FFF-445 radar alert for new nests |
| Tiny annoying expansion nests | Fewer, bigger, tech-appropriate expansions (2.1) | FFF-445 |
| Attacks didn't scale with pollution | Spawner absorption cap | FFF-283 |
| Train schedule complexity / refuelling | Interrupts, generic interrupts, train groups, stop priority, no repathing chaos | FFF-389, FFF-395 |
| Train deadlocks | Chain signals (2015); wiki tutorial | FFF-81 |
| Finding information | Factoriopedia, Alt+click | FFF-397 |
| Out-of-reach confusion, misaligned inserters | Flying text, connection highlighting | FFF-261 |
| Space Age: outposts on every planet, landing-pad micromanagement, too many plants | Lava resources, one pad, 12→2 plants, logistic groups | FFF-417 |
| Quality complexity not for everyone | Opt-in until researched; 2.1 makes it a toggle | FFF-375; 2.1 news |

---

## 14. Developer quotes on fun, flow, puzzle drive, failure

- Twinsen: devs should make "the most optimal way of play is also the most fun" (FFF-225).
- Klonan: "I like the biters and I like fighting them" - but expansions that "annoy the player and create busywork" were cut back (FFF-445).
- kovarex: game design lesson from tutorial testing, "nothing is for free" (FFF-261).
- kovarex: waiting for something rare should be filled with something else that is actually fun (FFF-106).
- Twinsen: "Game design is hard!" - a well-built feature can still fail to be fun; he prioritises new players even against veteran resistance (FFF-191).
- kovarex: "The game progression needs to be faster" (FFF-417, after the 370 h test).
- kovarex on randomness: "in big numbers, the quality is basically statistics" (FFF-375).
- kovarex: human stays "in control till the end" (Push to Talk).
- Edge (2022) quotes the common principle that players will optimise the fun out of a game; Factorio's answer is to make the optimal path the fun path (Edge "Automatic for the people", https://pocketmags.com/nl/edge-magazine/april-2022/articles/automatic-for-the-people; paraphrase via search).
- "The factory must grow": community motto; no Wube origin found [unsourced origin].

**Failure states in Factorio are soft.** No game-over in freeplay (unless the character dies and respawns [unsourced detail]); failures appear as slowdowns (brownout, starved machines, backed-up belts), local damage (destroyed outposts, a stuck train) and red icons. This keeps the player in a debug-and-fix flow rather than a restart loop.

---

## Numbers (for a systems designer)

**Throughput and crafting** ([unsourced] = standard wiki values from memory)
- Belts: 15 / 30 / 45 items/s (yellow/red/blue) [unsourced]; turbo 60/s; stacking up to 4 per slot (FFF-393) → 240/s max on turbo; quality multiplies throughput up to ×6.25 (FFF-393).
- Bulk inserter hand 16, stack inserter 12 (FFF-393).
- Bots vs belts test: ~16.4k items/min robots vs ~9.6k express belt; ~19.5k with speed research (FFF-225).
- Assembler crafting speed 0.5 / 0.75 / 1.25 (tiers 1-3) [unsourced]. Iron plate 3.2 s in furnace; stone furnace speed 1, steel furnace 2 [unsourced]. Electric mining drill 0.5 ore/s base [unsourced]. ~48 stone furnaces fill a yellow belt of plates [unsourced].
- Classic ratio: 3 copper cable assemblers : 2 electronic circuit assemblers [unsourced].

**Power** [unsourced]
- 1 offshore pump : 20 boilers : 40 steam engines; boiler 1.8 MW, engine 900 kW.
- Solar panel 60 kW peak (~42 kW average); ~0.84 accumulators per panel for night.
- Nuclear reactor 40 MW base, +100% per adjacent active reactor (2x2 = 480 MW).

**Enemies** (wiki; partially pre-2.1)
- Evolution: time 0.000004/s, pollution 9e-7 per unit, 0.002 per spawner killed; scaled by (1−evo)².
- Medium ~20%, big ~50%, behemoth ~90% evolution.
- Attack waves every 1-10 min; expansion every 10-60 min.
- Spawner pollution cap: 3x most expensive unit cost (FFF-283). 2.1 expansion groups up to 80, early 10-20; nest build time 30 s (10 s deathworld) (FFF-445).

**Space Age**
- Quality: +1% per Q1 module; each higher tier ×0.1 chance; recycler 25% return; legendary ≈56x normal cost; productivity cap +300% (FFF-375).
- Spoilage times: ~2 h down to a few minutes (FFF-414).
- Gleba plants 12 → 2 (FFF-417).

**Time**
- Tutorial to automation: 30-45 min (old; FFF-241).
- Achievements: locomotive ≤90 min; rocket ≤8 h / ≤15 h; ≤111 hand-crafts; SA finish ≤40 h / ≤100 h.
- Average first rocket ~40-50 h (HLTB secondhand), first-timers often 50-120 h.
- Speedrun any%: ~1 h 15 m MP (2020), ~1 h 19 m SP (1.1, snippet).
- Space Age dev playthrough 370 h → LAN finish in 4 days → 2.1 all planets 53 h 15 m (FFF-417, FFF-440).

**Design takeaways (compressed)**
1. Make the player personally carry a chore, then sell them the machine that removes it; repeat at every scale.
2. Progression currency = a manufactured product, so progress speed is a readout of factory quality.
3. Pressure scales with the player's own growth (pollution), not a clock alone; the devs explicitly cut enemy behaviour that created busywork instead of fights.
4. Physical, visible logistics are the debugger; failures are soft (slowdowns, icons) and local.
5. Randomness is allowed only where large numbers make it statistics, with loops capped so it can't be exploited (25% recycler), and it was eventually made optional.
6. Wube's own Space Age lesson: a first build was 370 h and grindy; they cut recipe steps, plant types and outposts until a run fit in days.
