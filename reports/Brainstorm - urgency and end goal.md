# Brainstorm — urgency (7) and end goal (8)

29 Nov 2026. Goal: what makes Grand Engine *not Factorio*. Factorio's pressure is biters drawn by pollution, and its goal is a rocket. Ours should grow out of what only we have:
- luck-rolled ore
- one giant cash-out engine with a hidden ceiling
- the relic of a dead civilisation

The recommendations already on the board are kept: **quota now + heat-drawn threats later**, and **restore and fire the relic**.

## 7. Urgency: what stops you from just standing and overdriving?

| Idea | How it works | Why it's ours | Cost |
|---|---|---|---|
| **Rising quota (antes)** | Ship X credits per shift; X grows; miss it and the engine goes dormant (run over). | Roguelite spine, Balatro-proven. | Low |
| **Heat draws threats** | Every burn sends heat and noise across the map; creatures or scavengers come to it. Pushing harder draws more. | Our risk dial (overdrive) feeds the threat, unlike Factorio's passive pollution. | High (combat, AI, turrets) |
| **Omens (shift modifiers)** | Each shift the relic shows an omen: "Cold shift: ceiling −15", "Copper drought", "Belts run at half speed", "Aurite surge". The quota shift ends on a *boss omen*. | Balatro boss blinds applied to a factory: every shift plays differently, and it's cheap content. | Low–medium |
| **Engine hunger / streak** | The relic wants to be burned. Shipping again within a window builds a Streak multiplier; idling lets it cool and the streak breaks. | Urgency from the engine itself, no enemies. Chasing combos is pure dopamine. | Low |
| **Tides of the ceiling** | The ceiling breathes on a planetary cycle. At high tide you can push further, so you rush to have the factory full when the tide peaks. | Timing pressure built into the hidden-ceiling mechanic. | Low |
| **Shifting veins (gold rush)** | Deposits run dry. Rich luck veins surface somewhere on the map for a limited time, so you expand or reroute fast. | Luck on the *map*, not only in the ore roll. Forces spaghetti rework. | Medium |
| **Restoration wakes guardians** | Each tier of the relic you restore wakes the old civilisation's defenders, so progress itself brings danger. | Ties urgency to the end goal and lore. | High |
| **Slag creep** | Meltdowns and overdrive leave slag on the land, which spreads and blocks tiles until cleared. | Your own greed pollutes the map. | Medium |
| **Buyer contracts** | Buyers want specific ore mixes by a deadline for a bonus. | Drives the sorting and variety puzzle. | Low–medium |

**Strong combination:** quota shifts (spine), plus omens with a boss omen at the end of each shift (variety), plus a streak (moment-to-moment pull). Threats come later as a mid-game layer on far outposts and train lines.

## 8. End goal: why do this for 1,000 hours?

| Idea | Run goal | Whole-game goal | Why it's ours |
|---|---|---|---|
| **Restore and fire the relic** (board pick) | Survive the quotas to the Grand Ignition: one final all-in burn with a huge hidden ceiling. | Each run restores rings and sockets; full restoration fires it and reveals its purpose. Ascension afterwards. | The engine is the hero, not a rocket. |
| **The old civilisation's mistake** | Same as above. | Lore you dig up shows they died *pushing past the ceiling*. The true ending is shipping at the edge on the last ignition, and the greed ending repeats their fall. | Our mechanic *is* the story. A memorable twist. |
| **Relight the dead continent** | Each run lights one region. | A world map of dark relic engines linked by trains; the goal is to relight them all. Visible map progress, like Civ. | Gives the outposts and trains a reason. |
| **Wake the colossus** | Same as above. | The engine is the heart of a sleeping giant; the last ignition makes it rise, and the factory rides on its back (new mode). | A spectacle finish no factory game has. |
| **Escape / launch** | — | Ship enough to build a way off-world. | Too close to Factorio's rocket. |
| **Endless ladder** | Antes forever, high score. | No finish. | Fine as a post-game mode only. |
| **Weekly seed** | Same seed for everyone; best ship wins. | Community long tail (premium-friendly, no paid randomness). | Add-on, not a goal. |

**Strong combination:** restore and fire the relic as the structure, the old civilisation's mistake as the story, and relighting the dead continent as the map layer for outposts and trains.

## Stakes and the blast (29 Nov, creative director's idea)

The idea: as you play, you can add more multiplier, but the more you stake, the bigger the explosion if it melts. A big blast wrecks belts near the engine and can kill the engineer, who reincarnates and walks back. This also lets the player imagine what the old civilisation staked to blow out the world.

### How you add multiplier (the stake)

| Option | How | Notes |
|---|---|---|
| **Catalyst sockets** (recommended) | The relic has 6 sockets. Insert catalysts before ignition; each adds about ×1.5 payout and blast radius. Catalysts are made from processed rare ore. | Ties the processing chain to risk. The art list already has Module sockets. |
| Stake dial | A lever, tiers I–V, set before ignition. | Simplest and most explicit, but less physical. |
| Streak as stake | A long streak makes the engine run hotter: more multiplier, bigger blast. | Free from systems we already have; it raises the stakes on its own. |
| Omen stakes | Omens offer deals, e.g. "Blood moon: rewards ×2, blast ×2". | Accept or refuse each shift; a natural roguelite choice. |

### How the blast scales

- **Legible consequence, hidden ceiling.** When you stake, the blast radius is drawn on the ground as a ring. You always know what you're risking, never when it goes.
- **Tiers by radius:**
  1. Small: meltdown as now (salvage minus repair).
  2. Medium: machines and belts inside the ring become **wrecks**.
  3. Large: the engineer inside the ring dies, reincarnates at a rebirth pod and walks back.
  4. Huge: a crater. Ground turns to slag, a deposit can be buried, and a new rich vein can be blasted open (an upside).
- **Wrecks keep their ghost.** Destroyed belts stay as blueprint ghosts, so rebuilding is a repair walk (hold E, pay part of the cost), not a redesign. This avoids the chore problem from the spill mechanic.
- **Layout becomes a risk decision.** Build close to the engine for short belts, or far for safety. Blast walls and shield modules are tech. Like a reactor exclusion zone, the shape of your factory shows your appetite for risk.
- **The cost is time.** Death and repairs eat into the shift, so the quota is what makes a big blast hurt. Stake → reward → blast → lost time → quota pressure closes the loop.

### Lore hooks

- The map is scarred with ancient craters far bigger than anything you can make. You see the old civilisation's stake written on the land.
- Reincarnation: the engineer is an echo printed by the relic. Twist option: you are one of the old civilisation, reliving it.
- The final Grand Ignition's blast radius is the whole continent, which is exactly what happened last time.

### For sim v2

Model stake (×1.5 per catalyst) against blast cost (repair credits plus lost shift time against the quota), and check that a mid stake is the usual best choice, not always zero or always maximum.
