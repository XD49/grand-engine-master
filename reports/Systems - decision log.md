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
- Decision: Raids are driven by Attention (your winnings) and Dark pressure, not pollution. Dens never spread. Attention has a cap, and the raid size it can buy has a ceiling per tier.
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
- Decision: The bot pace line logs the share of time in Fight mode per tier. Target about 75/25 at tier 0, about 55/45 at tiers 1–3, about 45/55 at tiers 4–6, about 50/50 over a world. Most fight time should be fights the player chose (breaches, dens, missions), not home raids.
- Why: The director's frame is half and half. Without a number we cannot tune it.
- Reference: design frame; H8 (chosen missions) and F13 (forced attacks).
- Turned down: 50/50 from minute one (the factory needs teaching first; open question 3 in the study).
- Numbers: the targets above are guesses.
- Check: the pace line shows them per tier.

### SD-011 Veins never run dry (for now)
- Status: Approved (2026-12-01, director on the Approval Board, card sys-veins: "veins never run out (as now)"; relayed by the Lead)
- Area: world
- Decision: Veins do not deplete. Expansion is pulled by richness growing with distance, ores that only exist further out, and dens guarding rich land.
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
- Decision: Every call-down (the engine strike now; supply drops and turret pods later) is called with rev and shift, and the shift grade sets how well it lands (short, clean, perfect, over-rev).
- Why: Rev and shift is the game's spine; using it for every call makes it the one fight skill, like Helldivers' stratagem codes.
- Reference: H1, change.
- Turned down: engine strike only, with number keys for the other call-downs (Systems had recommended this, to keep quick calls in a crisis).
- Numbers: in Milestone 1 the only call-down is the engine strike; it moves onto the burn's Q gas + E shift (`Systems - Loop v1.md`).
- Check: the playtest asks "did revving every call feel good, or slow in a crisis?" Revisit when the second call-down arrives.
