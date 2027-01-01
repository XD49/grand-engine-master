---
name: weapon-slots-direction
description: 12-19 director direction: siege fight = craftable, combinable weapons with slotted modifiers like Path of Exile's support gems (e.g. slot = fire 3 at once), strange guns not only bullets, player designs their own way to fight; no complicated passive tree
metadata:
  type: project
---

Director, 19 Dec 2026 (after rejecting weight/snow and plain rifles): the fight should be craftable weapons that combine, with different fight mechanics; not only bullets but strange guns. Like Path of Exile "skill within a skill": a grenade launcher with a slot so it fires 3 grenades at once, or a normal gun slotted to fire 3 bullets. PoE's passive tree is too complicated to copy, but he likes that the player designs their own way of fighting: "everything for everyone". Asked the Lead to look at how PoE did it.

How PoE does it (Lead, from knowledge, not a fresh lookup): an active skill gem (the attack) is linked to support gems that change it (more projectiles, pierce, chain, fork, faster, added element, bigger area). Each support has a COST (more mana, less damage per hit), tags decide which supports fit which skills (projectile / area / melee), and the number of links is the power limit. Triggers put a skill inside another delivery (totem fires it for you, cast when hit). PoE2 moved the slots onto the skill itself.

Lead's proposal for us (awaiting his answer):
- FRAME = the weapon (what it throws: bullets, grenades, bolts, something stranger). MOD = a slotted part that changes how (three at once, pierce, bounce to the next, burst on hit, faster).
- Each enemy type's ONE NAMED PART is a mod ([[thaw-siege-design]]): new enemy -> new part -> new builds. Cores raise slot count / open new frames. Scrap makes ammo.
- Every mod has a cost; proposed cost = weapon HEAT (guns run hot, hot gun must cool, the cold air cools it faster), or ammo use.
- Tags keep it sane: a mod says which frames it fits.
- "Skill within a skill" = the same modded gun mounted on a grid gun block/turret, so fort design and weapon design are one system.
- No passive tree.
- Cons told: every mod must work on every frame it fits (testing grows fast), balance is hard, swarm x many projectiles costs frame rate. Start tiny: sprint = one gun, one slot, two mods (three at once, pierce).

**12-19: frames + mods AGREED, enemy part = mod AGREED, no PoE passive tree AGREED.** But director wants a long-term build layer OF OUR OWN: PoE is fun because we become a bit broken, and then enemies can be extremely hard to counter that.
Lead's proposal (awaiting answer): the layer is HEAT ROUTING in the pack ([[pack-is-a-kin-corpse]], [[modular-character-equipment]]). Cores socket into the pack (3 slots growing to ~6); each socketed core is one strong rule about where heat goes between body, weapon and core, each with a drawback. Examples: weapon heat warms the body; cold air speeds the fire rate; an overheated gun vents as a blast; body warmth feeds the gun. Broken builds = closed heat loops. Tension: a core is spent to unlock a machine OR worn for power. Small list (~12 rules), not a tree. Hard enemies by tier with traits that punish one-trick builds (armoured vs many small shots, fast swarm vs slow big shots, heat-eaters that feed on hot guns); the player picks difficulty by picking a bigger Sleeper. Cons told: far beyond next week's sprint (note only), balance, co-op, and the fight is growing into the game's largest pillar.

**12-19: heat routing NOT YET ("go step by step").** Do not raise it again until gun + mods have been played. Director's steps:
- Start with ONLY the gun and the mods, then see.
- Idea: allow 6 mods on a gun that influence each other; that alone can make broken weapons and may REMOVE the need for a passive tree.
- Ammunition: not sure. It could be our difference from PoE (the choice comes from managing/crafting/carrying it, and it fits Factorio-style crafting + logistics), but it may be a pain players do not want (Minecraft's Infinity bow). Try it in play, then decide how we get it.
- Still unsolved, for later: what kind of enemy; what passive layer of our own, if any.
Lead's sprint reading (told to him): one gun, 6 slots, 4 mods chosen to combine (three at once, pierce, bounce, burst on hit), ammo behind an on/off switch so he can feel both in the playground.

**12-19 ~03:30 VERDICT after playing Survival_GunPlay on the laptop (first play): "I love the gun idea. It is fun and enjoyable to see a lot of enemies die at once. It is satisfying with mods. Since the beginning it is also very hard to choose all."** Gun + stacking mods = proven fun, keep and build on it. Lead's reading of the last sentence (unconfirmed): choosing which mods to slot already feels like a real, hard choice with only four. Ammo on/off verdict not given yet.

**12-19 more GunPlay feedback:** the model looks like an automatic rifle but shoots click by click = strange; only 10 rounds; reload + running dry feel painful, he judges that a BALANCE problem (too many bullets per kill: dummies took 4), a pistol as first weapon would fit single shots. Idea is proven fun, "explore it more"; needs a lot of tuning and many cool, different fight mechanics. No automatic gun without a drawback: everything must balance out. He asks: not only guns? other weapon kinds that suit this game and take mods.
Lead's position given (awaiting answer): not only guns. A frame earns its place only if it changes what the body does (range, rhythm, risk); mods are shared across frames by tags. Candidates: pistol (precise, starter), automatic (drawback = heat or ammo hunger), launcher (arc, area, slow reload, can hurt you), the AXE we already have as the melee frame (no ammo, close risk; bounce = chain swing, burst = shock), arc thrower (electricity jumps between metal bodies: the honest answer to what hurts robots), bolt/nail thrower (pins), mounted gun block on the grid. Proposed first three: pistol, launcher, axe. Quick tune proposed: dummies 2 hits (eye 1), 12-15 rounds, model as a pistol.

**12-19: first three frames AGREED: pistol, launcher, axe**, all taking the same four mods.

**12-19: mods need drawbacks NOW.** Director: plain pistol was painful, but once mods stacked it became too easy; copy PoE a bit: spreading one shot into 3 reduces the damage of each. Ordered to Coder 2 with sliders (Lead's start values): spread 3 x 55%; pierce -20% per body; bounce 65% per bounce; burst direct 80% + blast 45%; drawbacks multiply; shown on the text line.

**12-19: mods do NOT fit every attack.** Director: there should be different attack types, e.g. pierce, slash, AOE; a mod need not fit all. Ordered to Coder 2: types projectile / blast / slash; spread = projectile; pierce, bounce, burst = projectile + slash; new type-only mods wide blast (blast) and wide sweep (slash); unfit mods greyed with a reason; frames and mods as data rows.
Corrected by the director the same hour: wide blast + wide sweep = ONE mod, BIGGER AREA (area up, damage down; "one of the best mods in PoE"), fitting anything with an area (blast, slash, and burst's small blast). Mod list = five: spread, pierce, bounce, burst, bigger area. Lesson for the Lead: a mod is one general idea with a type tag, not one mod per weapon.

**12-19 skills vs weapons talk.** Director: what we design is really the SKILL and the gems in it, not the weapon (PoE: mods live in the skill); wants several attack types for a rotation; tags on every attack and mod. Lead offered: A one weapon = one attack, swap weapons; B two attacks per weapon; C attacks from pack devices. Director's lean: like Helldivers, EQUIPMENT: carry weapons and choose which to use, plus e.g. a hand grenade; and since we have the hotbar, players can hold as many weapons as they want.
Lead's position given (awaiting answer): yes, weapons are hotbar items, each weapon item carries its own attack + mod slots (mods travel with the item); grenades = a thrown item that is also an attack with tags. No fixed "two weapons" rule: the limit is hotbar slots shared with tools + carried weight ([[inventory-direction-12-16]], stamina free weight 20 kg), plus a short draw time when switching. Each mod item sits in one attack at a time. Pack devices (C) stay a later idea.

**12-19: director takes back "as many as they want".** Allowing everything is not fun; something must be limited; must be easy to understand and straightforward. Leans to TWO weapon slots (Helldivers), separate from the hotbar; open: how to switch, since number keys 1-0 are the hotbar. Lead's proposal given (awaiting answer): two weapon slots + one grenade slot on the equipment side of the pack; ONE key swaps between the two weapons (X; mouse wheel too), G throws the grenade; number keys stay the hotbar for tools and items; pressing a number draws that tool, pressing X draws the weapon again. Mods work only on weapons in the two slots (and the grenade). A modded axe is a weapon that takes a weapon slot; the plain tool axe stays on the hotbar. Q is taken (put down), E/X/Z/G are free.

**12-19 reference the director liked (Instagram reel, an indie co-op roguelite dev's "one projectile system"):** every projectile = one shared base (mesh, speed, gravity, on-hit) + stacked behaviours: ~10 FLIGHT behaviours (orbit, homing, boomerang, hug the ground) and ~8 ON-HIT behaviours (explode, chain lightning, split, pull); projectiles are pooled data, updated and drawn together. Lead's position told to him: this is the right architecture for the REAL weapon build (not the proof of concept): projectile = a row of numbers + two ordered behaviour lists; same method as our swarm (struct arrays, instanced drawing); it also gives his slot-sequence idea a natural home (on-hit list runs in slot order). Lead read the caption only, not the narration. Not ordered; goes into the real-build plan for his approval.

**Simulator + Draft 1 (12-19 night, NOT approved):** tools/balance/modsim (python run_all.py, ~7 min) + reports/research/weapon-mods-sim-results.md + Lead's proposal reports/research/weapon-system-draft-1.md. Findings: all runaways = one enemy eating many burst blasts per pull; rule "one burst blast per enemy per trigger pull" takes pistol top x8.4 -> ~x4.4 with no number change; Draft 1 = that rule + plain axe hits whole arc + axe 20->30 + bounce 0.65->0.55 (tops pistol 4.0, launcher 3.7, axe 2.4). Swarm 20 hp sits on the 10/20 breakpoints, so drawbacks should be slower fire/aim/area, not small damage cuts. Five mods have no single-target mod; ten candidates modelled (kill blast, heavy, rapid, focus, fork, point blank, long shot, cull, linger, frenzy), unbalanced (kill blast+burst+cull x9.9). Slot sequence: 14x builds, richer, harder; Lead's position: fixed order first, sequence as a later switch. Siege is a threshold: 120 swarm always held by a 4x build, 140 usually lost. Sim cannot judge fun, movement, walls. Eight questions for the director at the end of the draft; awaiting his answers.

**12-19 DECIDED (director's answers to the 8 questions in reports/research/weapon-system-draft-1.md):**
1. One burst blast per enemy per trigger pull: YES.
2. Plain axe hits everything in its arc: YES.
3. Fixed mod order first; player-chosen order later.
4. Siege size: the same as he played on the morning of 12-19 (survival/siege-join 26b4e86d defaults), not the sim's 120/140.
5. First single-target mod: heavy rounds (Lead's pick, he said yes).
6. Kill blast may chain through NEW enemies only: YES.
7. Mods limited by KIND (bullet mods vs explosive mods; e.g. no pierce on the launcher): YES.
8. Launcher hurts the player at close range: YES.
Also wanted (same day): an automatic rifle, non-stop shooting with reload as the only pause, carried ammo on the Helldivers 2 baseline (~300 rifle rounds). Balance numbers stay his, on sliders.

**1 Jan 2027, DECIDED (director, on DAMAGE-MODEL-2 question 1):** the forest gun ladder is APPROVED in this order: step 1 hard magazines (added 8 in place of 4), step 2 first mod tight barrel (25% increased), step 3 better rifle level 2 (base 11-16), step 4 second mod heavy rounds (30% more, 20% slower fire). Sizes are question 2, not yet answered. Page: reports/lead/talk-pages-01-01/damage-model-2.html.
**STANDING BUILD RULE, his words:** "please create every weapon, every mod, every magazine as a systematic item in that class. There will be many mods to come. There will be many weapons to come. There will be many magazines to come. And it will be available in co-ops."
**How to apply:** three item classes (weapon, mod, magazine), each a data row read by one system, never a special case in code; adding a new one = adding a row; damage goes through the one formula (base roll + added) x (1 + increased) x each more x part hit; each item instance has an id and an owner player, lives on the thing (mod in the gun, magazine as an item), so it can be handed over and works in co-op. Lead's reading: rows belong in the one balance spreadsheet later.
