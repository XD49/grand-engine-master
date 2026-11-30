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

- **Near you:** a Gleaner that reaches you snatches 1 ore from your carry and shoves you. It can't kill you in this prototype (see decisions).

### 5. Attention and raids
- **The meter:** Attention from 0 to 100.
  - A jackpot: +12
  - A GRAND jackpot: +35
  - A ship: +3 per multiplier step
  - It cools by 1 every 10 s.
- **Raids:**
  - When: every 3 minutes from about minute 6, whatever you do.
  - Size: 2 Gleaners at 0 Attention, up to about 12 at 100.
- **Warning:** 20 s ahead: "RAID in 20s: 7 Gleaners from the south-west". An arrow shows the side at the screen edge.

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
  - stage pace stays within ~15% of slice 1
- **I check by hand in the Editor:** the switch, the camera near buildings, hits, the strike from the ground. Screenshots go to `Screenshots/f_*`.
- **You:** I make a Windows build (graybox-v8.0-fight, private prerelease) so you can play it. **The real test is your hands.** Aim feel, the camera and the switch all need your notes.

## Not in this slice
- No big map, no drones, no call-downs (they come in later slices).
- No player health or death.
- No ammo or rolled guns.
- No turrets or vehicles.
- No new art: graybox, as now.

## Risks and what I'd do
- **Aiming feels floaty:** I'll tune by numbers and screenshots, but feel needs you. Expect a round of your notes.
- **The camera clips in a dense factory:** it pulls in close. If it's still bad, the factory may need walkways, which is a design question for later.
- **Graybox looks bare up close:** expected. It answers "is it fun?", not "is it pretty?".
- **Raids feel like a chore** (like the Slagborn): make them rarer but bigger, with better drops.

## Decisions for you
1. **Approve:** approve this slice, or change it.
2. **Can Gleaners hurt you?** In this prototype they only snatch and shove (my pick, to keep it simple). Or add health and a "downed" state now, for more Helldivers danger?
3. **Switch key:** H (my pick), or another key you like?
