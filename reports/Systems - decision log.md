# Systems: decision log

Owner: Systems Designer. Started 2026-12-01.

Every mechanic or balance decision goes here with its reasoning, the Factorio or Helldivers 2 reference it draws on, and the options we turned down, so nothing is decided on a whim.

## How to use it
- **One entry per decision.** IDs never change and are never reused (SD-001, SD-002, ...).
- **Status:**
  - **Proposed:** written by a role, not yet approved.
  - **Approved:** the director said yes (through the Lead). Write the date and the director's words.
  - **Rejected:** the director said no. Keep the entry and the reason.
  - **Superseded by SD-xxx:** replaced later. Keep the entry.
- **References** point to `Systems - Factorio and Helldivers design study.md` (F1–F22, H1–H20) and to other reports.
- **Numbers are first guesses** until a sim or a playtest backs them. Say which.
- New entries go at the bottom.

## Entry format
```
### SD-000 Title
- Status: Proposed | Approved (date, director's words) | Rejected (date, reason) | Superseded by SD-xxx
- Area: factory | engine | fight | economy | pacing | world
- Decision: what we do, in one or two sentences.
- Why: the reasoning.
- Reference: the Factorio / Helldivers 2 decision it draws on (copy / change / drop).
- Turned down: the other options and why not.
- Numbers: values and where they come from (guess, sim, playtest).
- Check: how we will know it works (bot metric, playtest question).
```

---

## Entries

### SD-001 Balance rule: buff the alternatives, tune threat through behaviour
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-economy, approved as a group)
- Area: fight, economy
- Decision: When one tool or build dominates, raise the alternatives first. Make enemies harder through behaviour (tells, limited visible ammo, flinching, slower turns), not by weakening the player's favourite tool. A tool must "do what it says on the box".
- Why: The fun of a power fantasy is the tool working. Arrowhead lost a large share of players in 2024 by nerfing favourites, then won them back with this rule.
- Reference: H19, copy.
- Turned down: Nerf the top tool (breaks trust). A strict "only ever buff" rule (Arrowhead's balance lead called it a bad idea; power creep has no ceiling). Nerfs stay allowed for real exploits.
- Numbers: none.
- Check: playtests ask "which tool felt useless?" and "which one felt nerfed?"

### SD-002 Automation removes chores, never the skill moment
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-factory, approved as a group)
- Area: engine, factory
- Decision: Every chore can be automated. The engine's rev, shift and push-or-ship decision is never automated. Engine upgrades amplify good shifts ("a perfect gives more"), never replace them ("auto-perfect").
- Why: The burn is the heart of the game ("master of the engine"). Sim v1 shows no simple rule plays it well, so it stays a decision every time rather than becoming a chore.
- Reference: F1, change. The Furnace pillar check in `Explore - engine tree and waves.md`.
- Turned down: An auto-shifter late in the game (it would turn the heart into a chore). A fully manual factory (that is the chore Factorio itself automates).
- Numbers: none.
- Check: late-game playtests still score the burn as fun, not as upkeep.

### SD-003 First automation under 8 minutes
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-factory, approved as a group)
- Area: pacing
- Decision: A new player has a drill feeding a belt into the engine within 8 minutes of starting a world.
- Why: Wube found 30–45 min to automation was far too long and made the game look like a Minecraft clone. Our factory is 4x shorter, and automation is the promise.
- Reference: F1, FFF-241, change.
- Turned down: Starting with automation already built (loses the felt relief).
- Numbers: 8 min is a guess. The crude start (v7.4) probably gets there already. Measure it.
- Check: the bot pace line gets a "first automation at mm:ss" field; human playtests time it.

### SD-004 Copy tools early, drones in two steps
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-factory, approved as a group)
- Area: factory
- Decision: Ghost placement, copy-paste and undo from minute one. Blueprints at tier 1. Upgrade planner with tier 2 belts. Build drones (they place ghosts) at tier 2. Logistic drones (they move items) at tier 4, with a throughput below the top belt.
- Why: Repeating builds is a chore with no decision in it. Factorio gates these tools for a 40-hour game; ours is 4x shorter. Logistic drones stay weaker than belts so the belt puzzle keeps mattering.
- Reference: F5, F10 (FFF-225, FFF-255), change.
- Turned down: Factorio's gating (undo only with robots): too slow for us. Logistic drones early: they would remove the belt puzzle, which is part of the fun.
- Numbers: drone throughput about 0.7x the top belt (guess).
- Check: bot logs how many buildings were placed by hand against by copy and drones per tier.

### SD-005 No pollution, no nest expansion; capped Attention drives raids
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-economy, approved as a group)
- Area: fight, pacing
- Decision: Raids are driven by Attention (your winnings) and Dark pressure, not pollution. Nests never spread. Attention has a cap, and the raid size it can buy has a ceiling per tier.
- Why: Keep Factorio's good part (pressure follows your growth, and you can read it) and drop what Wube itself called busywork (FFF-445). The cap is Factorio's FFF-283 lesson: pressure must follow size without snowballing.
- Reference: F13, F14, F15, change and drop.
- Turned down: Pure timer raids (no link to how you play). Factorio-style expansion (busywork).
- Numbers: Attention cap 100 (in v8.1); ceiling per tier to be set in the raid budget table (SD-008).
- Check: bot runs: raid size against Attention against defence; no run where raids outgrow the tier's defence.

### SD-006 Weak gun, strong factory-made tools
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-fight, approved as a group)
- Area: fight, factory
- Decision: The Diver's own gun handles chaff (Gleaners) and has unlimited basic ammo. Anything big (Brutes, plated and heavy enemies, big packs) needs what the factory makes: strikes, call-downs, piercing rounds, turrets.
- Why: This is the main bridge from factory to fight. A strong gun would make the factory irrelevant in a fight.
- Reference: H3, copy.
- Turned down: Gun upgrades as the main fight progression (breaks the link). Limited basic ammo (an ammo chore).
- Numbers: gun as in slice 2 (5 shots/s, 1 damage). A Brute should take about 8–12 s of gun fire alone and about 1 strike (guess).
- Check: playtests ask "did you need the factory to win that fight?"

### SD-007 Three armour levels, never immune
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-fight, approved as a group)
- Area: fight
- Decision: Enemies have no armour, plates or heavy armour. Weapons have a pierce level. Pierce above armour = 100% damage, equal = 65%, lower = 25%. Weak spots on heavies take full damage.
- Why: The right tool must matter, so piercing rounds and call-downs are worth making. A single-player game must not lock out a player with the wrong kit, so damage never drops to 0.
- Reference: H4, change. 65% is Arrowhead's tuned value (raised from 50%).
- Turned down: HD2's 0 below (too harsh for solo). A full 0–10 scale (too much to read in a half-factory game).
- Numbers: 100 / 65 / 25 (65 from HD2; 25 a guess).
- Check: fight bot: time to kill a plated Gleaner with the gun only against piercing rounds.

### SD-008 Raid director: budget, spacing, tells, callers
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-fight, approved as a group)
- Area: fight, pacing
- Decision: Each raid has a points budget from Attention and Dark pressure. Gleaner 1 point, Brute 6, heavies more; at most one heavy at a time, spaced. Raids spend near the loot they want. Before a raid lands, a 5–8 s physical tell (lights on the horizon, a rumble). A Lantern-bearer can raise its lantern to call an extra wave; killing it during the raise stops the wave.
- Why: Pressure you can read and partly stop makes failure feel like your own, which is HD2's "trainwreck in slow motion". It keeps the director's "no countdown" while still giving an "oh no" beat.
- Reference: H6, H7, copy.
- Turned down: A countdown timer (the director removed it in v8.1). Instant surprise with no tell (feels unfair; HD2 always telegraphs).
- Numbers: all guesses until the raid sim. Budget about 2 points at Attention 0, rising to about 24 at 100, scaled by tier.
- Check: playtest "surprise raids: exciting or annoying?" stays at 4+; the bot logs heavies per raid.

### SD-009 Home goods safe, carried goods at risk
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-economy, approved as a group)
- Area: economy
- Decision: Bars, keys and anything in a chest or the engine are safe from death. What the Diver carries (ore, shards, loot) spills as a pile on going down, and must be picked up before Gleaners take it.
- Why: HD2's split: there is always something to lose, never everything. The spill turns death into a short rescue mission, and Gleaners hunting piles is already our enemy rule.
- Reference: H11, H12, copy.
- Turned down: Losing everything on death (too punishing in a one-long-world game). No risk at all (no tension).
- Numbers: none.
- Check: playtest "losing my carry felt fair?"

### SD-010 Measure the build / fight split
- Status: Approved (2026-12-01, director on the Approval Board, card sys-split: "rising, factory first")
- Area: pacing
- Decision: The bot pace line logs the share of time in Fight mode per tier. Target about 75/25 at tier 0, about 55/45 at tiers 1–3, about 45/55 at tiers 4–6, about 50/50 over a world. Most fight time should be fights the player chose (breaches, nests, missions), not home raids.
- Why: The director's frame is half and half. Without a number we cannot tune it.
- Reference: design frame; H8 (chosen missions) and F13 (forced attacks).
- Turned down: 50/50 from minute one (the factory needs teaching first; open question 3 in the study).
- Numbers: the targets above are guesses.
- Check: the pace line shows them per tier.

### SD-011 Veins never run dry (for now)
- Status: Approved (2026-12-01, director on the Approval Board, card sys-veins: "veins never run out (as now)"; relayed by the Lead)
- Area: world
- Decision: Veins do not deplete. Expansion is pulled by richness growing with distance, ores that only exist further out, and nests guarding rich land.
- Why: Depletion is Factorio's expansion engine, but it also means rebuilding mines, which is a chore. Wube cut outposts on Vulcanus for the same reason (FFF-417).
- Reference: F19, drop; F18, copy.
- Turned down: Factorio depletion (chore). "A vein runs cold" as a casino twist (kept as an option for the director).
- Numbers: richness 1.4x per ~60 tiles (world plan).
- Check: bot and playtests: do players leave the home zone by tier 2? If not, revisit.

### SD-012 Roll rules
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-economy, approved as a group)
- Area: economy
- Decision: (1) Rolls on drills and kills are frequent and small, so they read as fair statistics. (2) Rolls on gear are rare and big, so they read as a gamble. (3) No reroll, scrap or recycle loop may pay back more than it costs. (4) A roll must not create a chore (sorting, carrying back, new recipes); if it does, cut it.
- Why: Factorio's quality system is the closest precedent for our casino layer: it works as statistics at scale, its loop is capped (25% recycler), and it still became optional because it added complexity.
- Reference: F20, copy the lessons. The Slagborn result (mostly a chore).
- Turned down: Rolls everywhere at the same size (no rhythm). Hidden odds (against the honest-odds pillar).
- Numbers: scrap return at most 25% (from Factorio) until a sim says otherwise.
- Check: balance sim on every reroll loop: expected value per cycle must be below 1.

### SD-013 Clean ratios and a live needs / gets readout
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-factory, approved as a group)
- Area: factory
- Decision: Recipe times and belt speeds give small whole-number ratios (1:1, 1:2, 2:3). Every machine shows "needs X/s, gets Y/s" on hover.
- Why: The ratio puzzle is fun; the calculator in a second window is a chore.
- Reference: F8, F12, change.
- Turned down: Factorio's free ratios (maths homework). No ratios at all (loses the bottleneck hunt).
- Numbers: set in the tech and recipe table.
- Check: playtests: did anyone reach for a calculator?

### SD-014 Soft failures, one hard failure
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-factory, approved as a group)
- Area: engine, factory
- Decision: Everything fails softly and visibly: a cold engine runs the factory at half speed, wrecked buildings mend, starved machines show an icon. The meltdown is the one hard failure, and it is local (you lose the chamber).
- Why: Factorio's brownout keeps the player fixing problems, not restarting. A single hard failure makes the push-or-ship risk mean something.
- Reference: F17, copy; H5 (failure as content).
- Turned down: Hard stops (a factory that dies). No hard failure at all (no tension in the burn).
- Numbers: meltdown about 18–20% of burns under optimal play (sim v1).
- Check: playtest "the cold engine: fair?"

### SD-015 Field turrets need no ammo
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-fight, approved as a group)
- Area: fight, factory
- Decision: Turrets inside the engine's power field run on power and need no ammo. Special ammo (piercing rounds and others) is a factory product the Diver and call-downs use by choice.
- Why: Turret top-ups are a classic Factorio chore with no decision in it. The power field ties defence to the engine.
- Reference: F16, change.
- Turned down: Ammo-fed turrets (chore). Turrets anywhere (no reason to grow the field).
- Numbers: none yet.
- Check: playtest: any trip made only to refill something counts as a chore.

### SD-016 Strike charges instead of cooldowns; no shooting while revving
- Status: Approved (2026-12-01, director on the Approval Board, card sys-rules-fight, approved as a group)
- Area: fight, engine
- Decision: Ships store strike charges (up to 3, in v8.1). Factory-made call-downs are stored as items. A short cooldown floor of about 15 s between strikes stops a full stock being dumped at once. The Diver cannot shoot while revving.
- Why: HD2 paces fights with cooldowns. Ours paces them with production, which ties the fight to the factory. The friction of revving under fire is HD2's stratagem-code lesson.
- Reference: H1, H2, change.
- Turned down: Pure cooldowns (cuts the factory link). No floor (stock-dump trivialises big raids).
- Numbers: 15 s floor (guess).
- Check: fight bot: strikes per raid; playtest "did the strike feel earned?"

### SD-017 Every call-down is revved
- Status: Approved (2026-12-01, director on the Approval Board, card sys-revshift: "every call-down is revved"; the director added "might need to play test to confirm")
- Area: fight, engine
- Decision: Every call-down (the engine strike now; Service Crates and turret pods later) is called with rev and shift, and the shift grade sets how well it lands (short, clean, perfect, over-rev).
- Why: Rev and shift is the game's spine; using it for every call makes it the one fight skill, like Helldivers' stratagem codes.
- Reference: H1, change.
- Turned down: engine strike only, with number keys for the other call-downs (Systems had recommended this, to keep quick calls in a crisis).
- Numbers: in Milestone 1 the only call-down is the engine strike; it moves onto the burn's Q gas + E shift (`Systems - Loop v1.md`).
- Check: the playtest asks "did revving every call feel good, or slow in a crisis?" Revisit when the second call-down arrives.

### SD-018 The first side: factory loop with interrupts, plus the nest
- Status: Approved (2026-12-01, director on the Approval Board, card sys-loop v3, choice "burrow", now called the nest)
- Area: loop, scope
- Decision: The factory loop never stops; raids interrupt it; the nest is a fight the player chooses. Milestone 1 is the whole first side (tier 0 + 1, about 2:15 h of play), ending at the east breach. Tier gates by research, not stages.
- Why: The director's notes on v1 and v2: a long game, the factory as the core, one side for M1.
- Reference: `Systems - Loop v3.md`.
- Turned down: raids only in M1 (no nest).
- Numbers: in Loop v3; raid numbers now in SD-019.
- Check: R1a, R1b, R10.

### SD-019 Raids come from engine shipping, held by a tension director
- Status: Approved (2026-12-01; shape picked on card sys-pressure: B, surges and rests, each surge a bit stronger; retune 3)
- Area: fight, pacing
- Decision: Noise fills only from engine ships (about 10 per ship, +2/min floor); a raid comes at 100. Raid size = 6 + 1.2 × √Haul. Drill-surge Noise is removed. A hidden Strain meter is kept in a band (35–65) by a director with build-up (faster Noise, stray Siphons), peak (held waves) and relax (60 s quiet) moods.
- Why: The director: "triggered by our engine shipping and not through the building progression ... a little bit overwhelmed all the time, but not too much and not too little."
- Reference: `Systems - Tension director.md`; Left 4 Dead's director (build-up, peak, relax).
- Turned down: raid size from play minutes or tier (slow builders would face big raids for nothing).
- Numbers: all in the knobs table of the Tension director page (guesses).
- Check: R11, R12, R13.

### SD-020 The nest's twist: the Warm Crater; crater fuel later
- Status: Approved (2026-12-01: the twist on card sys-nest; late tier 2 on card sys-calldowns, A)
- Area: fight, factory, resources
- Decision: A killed nest leaves a warm crater (the god's burst cylinder). Later, a Crater Bore there makes a fuel that outclasses coal (4× burn time, +25% ship power). One Crater Bore per crater. Proposed unlock: late tier 2. Ties to Noise: bigger ships grow Haul, the switch spikes Noise, and each tap adds +1 Noise/min to the floor.
- Why: The director: "the [nest] become our new resource as well, and maybe that is like a new fuel for us instead of coal ... we can go back to our old nest that we killed."
- Reference: `Systems - Call-downs and crater fuel.md`; Factorio's push to expand for resources (F19).
- Turned down: the Hoard, the Mock Engine, Feeds on Noise, the Alarm (card options).
- Numbers: guesses in the page.
- Check: R16.

### SD-021 The strike arc: the Power Stroke unlocks at the first nest, precious to constant
- Status: Draft (2026-12-01, from the director's notes on sys-nest). Amends SD-016's numbers; SD-017 (every call-down is revved) holds.
- Area: fight
- Decision: The airstrike is the Power Stroke. It unlocks when the first nest is spotted (about 0:50), not at minute 1. Ships fill a stroke charge: 1 per 10 ships and 2 held in tier 1, rising to 1 per ship and 8 held in tier 6. The herald Knocker moves from the 0:27 raid to guarding the first nest. Other call-downs (supply, turret, wall, Firing Order, Long Stroke, the Waking Stroke) are factory-made shells from tier 2.
- Why: The director: the nest is "the first time we learn to use airstrikes ... a very rare, very ultimate weapon, and at the end you feel like you have to use it all the time."
- Reference: Helldivers stratagems (H1, H2); `Systems - Call-downs and crater fuel.md`.
- Turned down: a separate airstrike beside the Power Stroke (two near-identical strikes).
- Numbers: the arc table in the page.
- Check: R14, R15.

### SD-022 The wall in third person
- Status: Draft (2026-12-01, card sys-wall; task #20 from the director's note on art-colours)
- Area: fight, building
- Decision (proposed): low walls you shoot over (Siphons climb slowly), gates that open for the Driver, and a camera fade for any wall between camera and Driver. Ramparts later; grates as the runner-up.
- Why: Today's 1.5 m wall is taller than the gun (1.35 m) and hides 0.9 m Siphons, and the shoulder camera snaps in on walls.
- Reference: `Systems - Wall redesign.md`.
- Numbers: wall 0.9 m, climb 1.5 s, gate hp 15, fade alpha 0.25 (guesses).
- Check: playtest "could you always see and shoot what was attacking you?"

## Bot test plans: raids and pacing (work list #10, draft)
Systems, 2026-12-01. These are the bot runs that check the numbers in `Systems - Loop v1.md` before a person plays. The Coder runs them; Systems reads the logs and moves the numbers. Names follow the GM's draft words (Knocker, Noise, Power Stroke).

### What the bot needs first (Build A item 5)
Today the bot (`BotPlayer`) aims perfectly from Build mode, defends only when a raider is within 22 m, and calls a strike only on a pack of 3 or more. So it never tests third person, and fights look too safe.
1. **Fight in Fight mode:** switch with H, walk and aim through the real third-person controls, and give aim a human error (like `shiftSd` for shifts). Proposal: aim error sd 1.5° and a 0.25 s reaction delay.
2. **Use the Power Stroke on Knockers:** fire on any Knocker, or a pack of 3 or more, with the Q/E grade spread it already uses for burns.
3. **Three play styles**, picked with a `style` argument on `BotPlayer.Run`:
   - **defender**: drops everything when the tell starts.
   - **builder**: finishes the current build step first, then defends.
   - **ignorer**: never defends. This one measures what a raid costs.
4. **New log lines** (Telemetry plus the bot log):
   - A `RAID n` line when each raid ends: time, side, Noise, points, Siphons, Knockers, waves, seconds, kills, ore stolen, ore saved, bounty, buildings wrecked, engine bites, Power Strokes called and their grades, and Driver downs.
   - A `SPLIT` line at the end: seconds in Fight mode against Build mode.
   - A `GAP` line: the longest stretch with nothing to do (no build, burn or fight).

### Runs
Each run is `BotPlayer.Run(8, minutes)` on a new world, with 5 seeds per run unless the table says otherwise. Bands are first guesses; outside a band means "look", not "fail".

| Run | Setup | What it checks | Pass band |
|---|---|---|---|
| **R1 Baseline** | defender, 30 min | the loop page timeline | first ship by 1:30; drill to belt to engine by 8:00 (SD-003); raid 1 at 5:00–7:00; 6 ±1 raids; stage 1 by 15–20 min; no breach and only one Knocker in 30 min; fight share 15–30% |
| **R2 Ignore** | ignorer, 30 min, same seeds as R1 | raids matter | each raid costs **60–90 s of factory output** (ore stolen, plus downtime from wrecked buildings, against R1); integrity stays above 0 by minute 30 (a soft failure, SD-014) |
| **R3 Late defender** | builder, 30 min | the cost of finishing a build first | output sits between R1 and R2; no raid takes more than 3 buildings |
| **R4 Hold pays** | defender, 30 min | the reward beat | a held raid pays **25–40 s of output** (drops plus bounty); one bounty in 10 triples, so look for 2–6 triples over 50 raids (10 seeds) |
| **R5 Knocker check** | defender, 30 min | the Knocker and the Power Stroke | in tier 0 only the one herald Knocker (about 27:00); after tier 2 never 2 at once; a perfect Power Stroke kills a Knocker in one hit; 1+ Power Stroke per raid with a Knocker; the 15 s floor never broken |
| **R6 Raid size curve** | defender, 60 min | points grow, raids stay readable | points per raid follow (6 + 3n) × (1 + Noise/100) within ±1; a raid lasts 45–90 s; at most 40 raiders alive at once |
| **R7 Noise** | defender, 30 min, twice: always ship at x2 vs push to x4+ | big ships draw bigger, sooner raids | the greedy run sees 15–30% more raid points and shorter gaps; gaps stay 2–4 min |
| **R8 Pacing** | defender, 40 min (the Coder's #2 re-run) | research and tiers after the bug fix | research 15+ of 26 by 40 min; no stuck-walk teleports; PACE line read against tiers.csv |
| **R9 Knob sweep** | defender, 30 min, `threat` knob 0.7 / 1.0 / 1.4 | how much one knob moves the fight | fight share and ore lost change smoothly; pick the knob value that keeps R1 in band |

### How to read them
- **Output** = bars shipped per minute, averaged over the 2 minutes before and after a raid. R1 minus R2 per raid is the "cost of ignoring"; the bounty plus drops over that is the "pay for holding".
- **Fight share** = Fight-mode seconds ÷ total. The locked split is factory first, about 75/25 at tier 0.
- **The dead minute:** if any `GAP` is over 90 s in R1, the loop page has a hole; Systems fixes it with the next build step or a sooner raid.

### Order
R8 first (the Coder's 40-minute baseline). Then, once Build A lands: R1, R2, R4, R5. Then R3, R6, R7, R9. Systems writes a short result table into this log after each batch and moves the numbers on the loop page.

### Tier check
`tiers.csv` puts tier 1 "Automation" at a 30-minute factory-time target. That matches Loop v2: the first 30 minutes of play are tier 0, and tier 1 opens just after. R8 reports the real time. **Loop v3 changes to apply when it resumes:** R1 becomes two runs, R1a (the first 30 minutes, playtest window 1) and R1b (the whole first side to the east breach, about 2:20 h: tier 1 by 0:40 ±10 min, tier 1 complete by 2:00–2:20, breach won). R5 follows the v3 Knocker schedule (a herald at 0:27, then from 1:00). R6 runs the new size formula (6 + 1.2 × √Haul, SD-019) over the whole side. The nest was picked (SD-018), so add R10: the bot clears nests when idle; check that Noise falls and the next raid comes later. **New for SD-019:** R11 slow builder, R12 fast builder, R11 vs R12 on the same seeds, and R13 never ships (setups and pass bands in `Systems - Tension director.md`, section 6). **Build A first pass (2026-12-01):** raids overshoot (15 in 40 min, 10 downs) and tier 1 completes at 33 min. Fixes in `Systems - Build A retune 1.md`. **Build A complete (2026-12-01):** 6 raids in 40 min, 3 downs, Strain in band 7%. Retune 2 and the R1b plan (run now, 2 seeds) are in `Systems - Build A retune 2.md`; the Strain pass bands are revised there. **For SD-020 and SD-021:** R14 first nest, R15 strike arc, R16 crater switch (in `Systems - Call-downs and crater fuel.md`, section 5). The plan is no longer paused.
