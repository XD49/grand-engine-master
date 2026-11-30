# Design: the casino factory (v8 vision)

Date: 2026-11-30, agreed in chat. This is the one reference for the v8 direction.
- **Where it's built:** each slice on branch `night/v8-casino`.
- **Kept safe:** `main`, v7.4.1 and v7.5 stay untouched.

**Pitch:** a Factorio-style factory around a gambling engine, plus Helldivers-style fighting on the ground. Build the factory from above, drop in and fight for it in third person. Everything rolls: ore, parts, weapons.

**Unique selling point:** two views of one world. Nobody has paired a deep factory game with real ground combat.

## Words: design terms vs what the player sees (your rule, 2026-11-30)
- **We design with casino mechanics everywhere,** and docs use casino words so we understand each other.
- **The player never sees casino words.** In-game text, the HUD, banners and store pages use engine and world words. The odds stay honest and shown, just phrased in the fiction.
- **In-game words (approved 2026-11-30; the code uses them too, so nothing casino shows even in the source):**

| Design term | In-game word | Example on screen |
|---|---|---|
| spin / roll | strike | "every strike can surge" |
| double | twin strike | "TWIN" |
| jackpot | **Surge** | "SURGE!  14 iron   (1 in 300)" |
| GRAND jackpot | **Deep Surge** | "DEEP SURGE!!!" |
| progressive pot | **the Swell** | "SWELL 86" |
| jackpot pile | spill | "Hold E: gather the spill (14 iron)" |
| hot floor | **Resonance** | "RESONANCE x1.6  42s" |
| mini jackpot from a Gleaner | hoard | "A Gleaner's hoard!  (1 in 40)" |
| breach spin | breach bounty | "EAST SIDE OPEN!  Bounty: 18 copper" |
| triple | x3 | "x3 BOUNTY" |
| research chips | **keys** (iron, copper, steel, gilt...) | "Needs 40 steel keys" |
| casino / dopamine | never said | — |

## Pillars
- **Hand first, automation later:** you start on foot (hands, pick, gun), then come drills, drones, trains, turrets and vehicles.
- **Master of the engine:** the burn is the heart. A good ship makes the floor luckier and fires the engine strike, your biggest weapon.
- **Honest odds:** every roll shows its real odds. No fake near-misses, no hidden tricks. More machines means more wins, never quietly lowered odds. A wonky roll is funny, never useless.
- **Not Factorio's bad parts:** no cliffs, no pollution clouds, no spreading nests. Enemies come for your winnings.

## 1. One long world
- **Persistent:** the game is one long world, like Factorio. It only restarts if the engine goes dark.
- **Valheim-style shape:** a finite circle rolled from a seed, with **the engine at the centre**. It starts at about 2 km radius and can be widened later. It's built in chunks, so a bigger world needs no rewrite.
- **Zones going out** (with wobbly, noise-shaped borders, so a rich zone can come close on one side):

| Zone | What's there |
|---|---|
| Home | calm, safe; 1x1 nuggets and 2x2 veins of every basic ore |
| Outskirts | 3x3 clusters, richer; the first Gleaner dens |
| Wilds | bigger clusters, the first 4x4 mother lodes; bigger raids |
| Deep | the richest lodes, maybe a rare ore; the toughest enemies |
| The Dark | the edge: thickening fog, where the Gleaners come from |

- **Veins:**
  - **Fixed squares that one drill fits:**
    - 1x1 nugget, hand only
    - 2x2, small drill
    - 3x3, big drill
    - 4x4, giant drill
  - **Clusters of one ore each:** groups of 3–8 veins of mixed size, so you never sort ore before a train.
  - **Richer with distance:** 1.4x richer every ~60 tiles. Never run dry (for now).
- **No cliffs.** Flat ground; ruins and craters are decoration.

## 2. Two modes, one world
| | Build mode | Fight mode |
|---|---|---|
| **View** | isometric, from above (as now) | third person, over the shoulder |
| **Who** | the **Foreman**, through the engine's drone eye | the **Diver**, on the ground |
| **What you do** | plan, place buildings, lay rails and pylons, read the map | shoot, scoop jackpots, hand-mine, drive, defend |
| **Reach** | near your body at first; **build drones** extend it later | wherever you walk, drive or drop |

- **Switching:** one key, any time; the camera swoops between the two. The factory keeps running in both.
- **Later:** raids on far outposts become **drop-in missions**.
- **The link:** the factory builds what you call down in the fight: ammo, turret pods, rolled guns, vehicles. A call-down is a roll with its odds shown. The engine strike is the big hit you call when the burn is ready.
- **Third person, not first:**
  - you see your wonky rolled gun and vehicle
  - Helldivers is third person
  - easier on motion sickness
  - suits our graybox

## 3. The casino in every system
- **Drills:** every ore is a spin.
  - Results: a double, a jackpot pile, or the progressive GRAND pot.
  - Each drill rolls its own odds.
  - A hot floor after a good ship raises them.
  - Bigger, richer veins spill bigger piles.
- **Gleaners:** killing one is a spin: it drops its loot plus a rolled bonus.
- **Crafting:** guns, turrets and vehicles are made from rolled parts. You keep every part; a pity counter guarantees a good part every 8 rolls.
- **Turrets:** each volley is a spin. A risk dial (Safe, Hot, Redline) can melt them down, the same rule as the engine.

## 4. Enemies: Gleaners
- **What they are:** scavengers from the Dark. They come for your winnings: jackpot piles first, then chests, drills and trains.
- **Attention:** jackpots and big ships raise it.
- **Raids:** they come on a timer whatever you do, and their size follows Attention. You get a warning that shows the side.
- **Front lines:** the engine's sealed sides are armour. Raids hit only the open sides, and you wall each one from the outside.
- **Breach raids:** you open a new side when you choose, by starting a raid operation at it. If you're downed during it, the side stays shut and you raid it again. Growth is a decision, and each side is a new front.
- **The heart:** Gleaners that break through crack the engine a little; a good ship mends it.
- **Dens:** they sit out in the zones, with richer land nearer to them.

## 5. Slices (each playable on its own; each gets a full plan approved before it's built)
1. **Drill slots:** done (`reports/Report - slice 1 drill slots.md`).
2. **Fight-mode prototype:** third person, the switch key, the gun, Gleaners and the engine strike on today's map. It proves the selling point first.
3. **The big world:** the Valheim-style circle, zones, clusters, the giant drill, map view, pylons, save/load.
4. **Build drones and the Foreman view.**
5. **Trains and the engine hub.**
6. **Factory-made call-downs:** ammo, turret pods, the engine strike called from the ground.
7. **Roll-crafting:** guns and parts.
8. **Turrets.**
9. **Vehicles:** could move earlier if walking the big world drags.
10. **Drop-in missions** for raids on far outposts.

## Parked
- **Slagborn:** on branch `night/v8-slagborn`. Bot runs showed it's mostly a chore; it may return as a small meltdown leftover.
- **Veins running dry:** maybe later, to push expansion.
- **Truly unlimited world:** maybe later; it needs a floating origin.

## Research
- `reports/Research - Factorio map.md`
- `reports/Design - enemy concepts.md`
