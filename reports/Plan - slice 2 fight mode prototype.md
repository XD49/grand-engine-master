# Plan: slice 2, fight-mode prototype

Status: **waiting for your approval**. Nothing in this slice is built yet.
- **Part of:** `reports/Design - casino factory.md` (section 2, "Two modes, one world").
- **Replaces:** the old gun plan (`Plan - slice 3 gun horde strike.md`), which is folded in here.
- **Branch:** `night/v8-casino`.

## The question this slice answers
**Is "Factorio + Helldivers" fun?** Can you build the factory from above, then press one key, drop to the ground in third person, and fight for your winnings, with both halves feeling good?
- **Where:** it runs on **today's small map** so we learn this fast, before building the big world.
- **Who judges:** only your hands can answer it, so this slice ends with a build for you to play.

## Pillars check
- **Hand first:** on the ground it's just you and a starter gun. No turrets, no drones.
- **Master of the engine:** the engine strike is still your biggest weapon, and it looks huge from the ground.
- **Honest odds:** Gleaner drops are rolls with their odds shown. Raids are announced with their side and size.

## Design

### 1. The switch (H)
- **One key, any time:** press **H** to swap views. H is free today; we can change it.
- **Build to Fight:** the camera swoops down from the isometric view to over the Diver's shoulder in about 0.6 s.
- **Fight to Build:** it swoops back up.
- **The factory keeps running** in both modes.
- **In Fight mode:** building is off, and number keys and B do nothing. E still works (mine, scoop, take from drills and chests).
- **In Build mode:** you can't shoot. Raid warnings show in both modes.

### 2. The third-person camera and controls
- **Camera:** over the right shoulder.
  - The mouse turns the view.
  - WASD moves relative to the camera.
  - It pulls in instead of clipping into buildings.
- **Aim:** a crosshair in the middle. Hold right-click to aim closer (zoom in, slower turning).
- **Run:** hold Shift to run (new) at about 1.5x speed.

### 3. The gun (starter)
- **Firing:** hold left-click. 5 shots/s, 1 damage, 35 m range, no ammo yet.
- **Feel:** tracer, muzzle flash, a hit flash plus a "tick" sound on a hit, small recoil kick, shell casings.
- **Later:** ammo and rolled parts (slice 7).

### 4. Gleaners
- **Look:** small, fast scavengers with a lantern glow. They come from the dark edge of the map.
- **Targets, in order:**
  1. jackpot piles
  2. chests
  3. drill buffers
- **The theft:** a Gleaner grabs up to 6 ore and runs home. If it escapes, the ore is gone.
- **Health:** 3 hits. A loaded one is slower, so you can chase it.
- **Killing one is a spin:**

| Drop roll | Odds (to start) |
|---|---|
| its stolen ore only | the rest |
| +2 ore | 1 in 4 |
| a mini jackpot (6 ore pile) | 1 in 40 |

- **They fight (your call):** Gleaners bite you and smash buildings in their way. They're a real threat, not just thieves.
- **Two kinds:**
  - **Gleaner** (small, fast): steals, and bites you if you're close (5 damage).
  - **Brute** (big, slow; joins raids from about minute 10): goes straight for loot and **smashes whatever blocks its path**, such as walls, belts, drills or chests. 12 hits to kill. Its drop roll is better.

### 4b. You can be hurt
- **Health:** the Diver has 100 health and slowly heals out of combat.
- **Downed:** at 0 you drop. Everything you carry spills as a pile where you fell, and Gleaners love that pile.
- **Back in:** after 8 s you **drop back in by pod** at the engine (a Helldivers-style reinforcement), then run back for your stuff.

### 4c. Your base can be wrecked
- **Wrecked buildings** stop working and show smoke. This uses the same "wrecked" state as meltdown damage.
- **Repair:** hold E on a wrecked building. It costs half its recipe in ore.
- **The engine is the heart (your call, 2026-11-30):** Gleaners that break through go for the engine's winnings (the bar tray and the hopper).
  - **Every bite cracks it** by about 1% integrity, shown in red on the HUD. It's the same crack a meltdown causes.
  - **A good ship mends it,** as it does now.
  - **Losing the world takes many failed defences in a row,** never one unlucky raid. Below 30% integrity the HUD warns you.

### 4d. Walls
- **Wall:** a new 1x1 building, cheap (2 iron bars). Available from the start, so you can build them by hand.
- **Strength:** about 3 times a normal building's health. They hold Gleaners back, and Brutes have to chew through them.
- **The design job:** wall in your piles, chests and drills, and leave gaps you defend with your gun. Later, turrets (slice 8) sit on the walls.
- **Placing them:** in Build mode, from the build bar, like any building.

### 5. Attention and raids
- **The meter:** Attention from 0 to 100.
  - A jackpot: +12
  - A GRAND jackpot: +35
  - A ship: +3 per multiplier step
  - It cools by 1 every 10 s.
- **Raids:**
  - When: every 3 minutes from about minute 6, whatever you do.
  - Size: 2 Gleaners at 0 Attention, up to about 12 at 100.
- **Warning:** 20 s ahead: "RAID in 20s: 7 Gleaners at the south side". An arrow shows the side at the screen edge.
- **Where they hit:** only at **open sides** (see 5b). With more than one open, a raid picks one, leaning toward the side with the most loot lying around.

### 5b. Front lines and breach raids (your call, 2026-11-30)
- **The sealed sides are armour:** the engine's closed walls stop Gleaners, so raids never come from there.
- **Each open side is a front line:** you wall it from the outside, with a wall line across the edge of that side's field and your drills and piles inside. Gaps are where you fight.
- **Opening a side is a raid operation you choose to start:**
  1. **Earn it:** clearing a stage no longer opens the next side by itself. It gives you a **breach charge**, shown on the engine.
  2. **Pick your moment:** when you're ready (walls built, carry banked), hold E on that side's seal, or press "Breach" in the engine window.
  3. **The warning:** "BREACH in 20s: the east side". This is your time to get in place.
  4. **The seal cracks open** and a **breach raid** comes straight at it: 3 waves over about 90 s, about 1.5 times a normal raid, with a Brute in it from stage 2. The new side's power isn't live yet.
  5. **Win: survive all 3 waves.** The side opens for good, its field and power reach go live, and a **breach spin** pays a bonus pile on the new side. Its odds and size show on the banner, and the more of the waves you killed, the better the roll.
- **You can fail (your call, 2026-11-30):** if the Diver is **downed during the breach**, the operation fails.
  - The seal slams shut and the side stays closed. The waves still on the field fight on as a normal raid.
  - You keep the breach charge, so you can **raid that side again** after a 2-minute cooldown.
  - What you lost stays lost: the ore you carried spills where you fell, as normal.
  - The banner says why it failed and when you can try again.
- **Why it's good:** growth becomes a decision. Open early for more power and room, or wait and build walls first. Each new side is a new front to hold for the rest of the world.
- **Normal timed raids stay paused** during a breach and for 60 s after, so the two never stack.
- **The first side** (south) is open from the start, as now. Its first raid comes at about minute 6.

### 6. The engine strike
- **When:** every ship fires a shockwave ring out from the engine.
- **Reach:** 12 m, plus 6 m per multiplier step and per fire tier, capped at about 45 m.
- **Effect:** it kills Gleaners inside the reach and they drop their loot.
- **From the ground:** a wall of light rolls past you, with a big kick and sound. This is the moment that should feel like an orbital strike.
- **The choice:** ship now to save a pile, or hold the burn for a bigger ring?

### 7. HUD
- **Fight mode:** crosshair, hit marker, carry count, Attention bar with the raid timer, raid arrow, engine burn state (so you know when the strike is coming).
- **Build mode:** as today, plus the Attention bar.

## How I'll test it
- **The bot** keeps playing in Build mode. It shoots Gleaners near it with a simple auto-aim and chases thieves. 3 runs of 40 minutes check that:
  - nothing breaks
  - raids happen and the strike stops some
  - ore lost stays under ~15% of ore mined
  - buildings wrecked per raid: a few, never the whole floor
  - how often the bot gets downed
  - engine integrity never drops below ~50% from raids alone
  - every breach runs: the bot starts one as soon as it has a charge and no raid is due within 60 s, and retries after a failure
  - how many breaches fail, and how much a failure delays the stage pace
  - stage pace stays within ~15% of slice 1
- **I check by hand in the Editor:** the switch, the camera near buildings, hits, the strike from the ground. Screenshots go to `Screenshots/f_*`.
- **You:** I make a Windows build (graybox-v8.0-fight, private prerelease) so you can play it. **The real test is your hands.** Aim feel, the camera and the switch all need your notes.

## Not in this slice
- No big map, no drones, no call-downs (they come in later slices).
- No pathfinding around walls: Gleaners walk straight and attack what's in the way, like Factorio's biters. Smarter paths can come later.
- No ammo or rolled guns.
- No turrets or vehicles.
- No new art: graybox, as now.

## Risks and what I'd do
- **Aiming feels floaty:** I'll tune by numbers and screenshots, but feel needs you. Expect a round of your notes.
- **The camera clips in a dense factory:** it pulls in close. If it's still bad, the factory may need walkways, which is a design question for later.
- **Graybox looks bare up close:** expected. It answers "is it fun?", not "is it pretty?".
- **Raids feel like a chore or a punishment** (the Slagborn lesson: a jammed factory felt frustrating). The difference here is that you can fight back, and walls let you prepare. If repairs still feel like a tax:
  - make repairs cheaper
  - make raids rarer but bigger, with better drops
- **Breaches get put off forever** (a player never opens a side because it's scary): the breach spin and the power gain have to be worth it. If bot or your play shows waiting, I'll grow the breach spin, not force the breach.
- **Engine cracks feel unfair:** if a world feels close to ending from raids, I'll lower the crack per bite or raise the ship mend.
- **Losing everything on a downed Diver feels harsh:** the spilled pile stays until you or a Gleaner takes it, so you can win it back.

## Decisions for you
1. **Approve:** approve this slice, or change it.
2. **Gleaners hurt you and wreck the base:** decided by you on 2026-11-30. Walls are in.
3. **Raids at the open sides, engine crackable, sides opened by breach raids you can fail and retry:** decided by you on 2026-11-30 (sections 4c and 5b).
4. **Switch key:** H (my pick), or another key you like?
