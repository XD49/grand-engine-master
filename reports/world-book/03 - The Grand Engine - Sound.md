# World Book 03: The Grand Engine, Sound part
Sound (office), 2026-12-02. Follows GM's chapter 3 (office/gm f60819d) and its "GM hooks for Sound". Full sound reference: `08 - Sound.md` sections 2-3.
**Locked** = quoted from `reports/Studio - Locked.md`. **PROPOSED** = new. **DRAFT** = GM's draft lore.

## Locked
- **The engine is loud only during the ignition**; otherwise it sits behind everything, **never gone**, so you hear at once when it goes cold, and it is never annoying. Ignition 0 dB, running about -14, idle about -18, factory about -18 (8 dB lower in a fight), Power Strokes up to +2 (snd-rule-audio, 12-01).
- **Rewards are engine and steel sounds** (snd-bells, 12-01).
- **The engine voice is Draft 1** (director, 11-30); heat pitch and start rumble approved (12-01).
- Parts and positions: hopper trays (12-02), the P2 brass shelf with bars dropping from the face (sys-plates-out, sys-bar-landing), Casting Wheel one per face (M1), stairs from both sides, the Pulpit deck, the Lectern lever box (art-leverbox-v01), the Inspection Port (v01), 4 cylinders per face (gm-cylinder-camera-v0), REV view with x-ray (same row).
- **No player movement during a rev**; bars are never taken from the engine by hand (rev-playtest-1, 12-02).

## Each part has a voice (GM hook; sounds PROPOSED)
Ancient parts (stone, brass, bronze) sound **old, heavy and warm**. What the Master adds (bolted steel, welds) sounds **lighter, tinnier and newer**, so the ear knows the god from the Master's work, the same rule Art uses for the look.

| Part | Sound | When | Level |
|---|---|---|---|
| **Hopper trays** (lore: the Intake Basins) | Ore pours as a dry gravel rush down the 45° stone slopes; then **a dull drop into the throat** and a hollow fall down the 2.4 m shaft. Coal gives a softer, dustier hiss. The fuel hopper and the ore hopper must sound different, so you can hear which one you fed | Each feed; 3 variants | Factory |
| **Bar openings** (3 per face) | A short stone-lined slide, then the bar leaves the opening | Each bar | Factory |
| **The bar shelf** (lore: the Offering Table) | **Bars land in a pile, brass on brass**: a bright *clink-clunk* that gets deeper and duller as the pile grows, so you can hear how full the shelf is without looking. Never coins. **Siphons steal from the shelf too**: their wet hose suck right at the shelf is the alarm | Bars come out **one per forge tick** (GM ch3), so each landing is its own sound; about 1-3 bars/s (Systems), so one sound per bar; a 6/s safety cap that will rarely trigger | Payout, about -8 |
| **Picking up bars** (by hand at the shelf) | A scrape of brass and a clatter into the pack | One-shot | |
| **Casting Wheel** | **The pour hiss** as molten metal fills a mould, then **the mould clack** as the bronze wheel turns it over; the hub's tick ring ratchets each step. Heard best through the Inspection Port and in the REV view | Loop while casting | Factory |
| **Stairs** | **Stone** footsteps, a step higher in pitch at each of the four bands (the climb counts up the four strokes) | Each step | Driver |
| **The Pulpit deck** | Stone underfoot; over the Inspection Port's bronze grate the steps turn hollow and metallic | | Driver |
| **The Inspection Port** | Standing on it, the Casting Wheel and the cylinder fires rise through the grate: a warm, open roar under your feet | Positional | |
| **The Lectern** | **The lever ratchets through the brass quadrant** (one click per notch), then a heavy throw and a latch when you ship. The 7 shift lamps tick as they light, in firing order. The rev needle buzzes in the red zone | One-shots | UI-near, about -14 |
| **The flywheel** | A deep, slow whoosh on each turn, felt more than heard; the 16-tick rim gives a faint ticking at speed. The last thing to stop on a stall | Loop, follows the revs | Bed |
| **The cylinders** | In the REV view's x-ray, each fire is a distinct punch in 1-3-4-2. One face sounds thin; with all four faces awake the voice is whole | With the engine | Engine |
| **The beam** (fires on ship) The beam fires **about 1.6 s after the throw** (GM ch3). That 1.6 s is filled by a rising pressure whine (the camera glides to B2 under it), then a deep roaring column of sound going up: the loudest thing after the ignition. **Not the Power Stroke:** two beams (GM ch11 A9, PROPOSED); the Power Stroke is a short hard bang thrown down at the enemy. Its long tail rolls out over the desert: **that is the Noise the Siphons follow** | On ship | About -4, never above the 0 dB ignition |
| **The corner towers** (DRAFT, each a side's great exhaust) | A lit, awake tower breathes: a low exhaust chuff in that side's turn of the 1-3-4-2 rhythm. Broken towers whistle in the wind | Loop when awake | Bed |
| **The crown, the Governor** (DRAFT) | If it spins with the revs: a brass whirr of the flyball arms that rises with the revs and steadies when the engine is balanced. **It is the sound of balance.** At the redline it wobbles and rattles | Loop when on | Bed |

## From ruin to whole (GM's DRAFT stages; sounds PROPOSED)
| Stage | Sound |
|---|---|
| **0. Ruin** | Wind through cracked cylinders and broken towers, a slow iron creak, frost ticking. No engine |
| **1. First fire** (~0:02) | The crank, the cough, **the ignition (0 dB)**, the first fires catching in 1-3-4-2; then the south quarter's **rebuild moment** |
| **The rebuild moment** (GM hook) | **Stones grind and lift into place** (heavy stone on stone, short, about 1.5 s), the tower lights with a deep exhaust breath, **then that arm joins the engine's rhythm**: its four fires are added to the voice, and you hear the engine get fuller. A short reward moment, never a slow change |
| **2-3. More sides** | Each side opened by a breach raid (the faces clock, not heat; GM ch3 gap 4). The same moment for each side; each arm added makes the voice fuller and more even |
| **4. Whole** | The last arm joins, then **the crown goes back on**: a heavy brass seat, the flyball whirr spins up, and the whole engine settles into a smooth, balanced voice for the first time. The biggest reward moment in the game, still engine and steel only |

## The rite, by ear (GM's rites; sounds PROPOSED)
- **Feeding:** the hopper drops. **Climbing:** stone steps rising in pitch. **Revving:** the REV view moves the mix inside the engine, close to the fires. **Shifting:** the gear drop; good, perfect and missed shifts use the reward set the director picks (A/B, on hold). **Shipping:** the Lectern latch, 1.6 s of rising whine, the beam, then the bars landing one per forge tick.
- **Stopping in time / meltdown** (25 s blackout, Systems): the engine over-revs, the governor rattles, **one huge knock** (the small echo of the Great Burnout, same sound family as ch2's Burnout knock), then a 25 s silence of engine and factory, where only the wind and cooling ticks are heard. It must feel like the world going cold, because it is.
- **Mending** (open, GM gap 5): if the mend is J4, the hot plug, it sounds like a Glowplug's tell in reverse: a rising whine and a sizzle **that lands on a catch instead of a pounce**. That ties the mend to the enemy the player has learned to fear.

## Gaps for chapter 11
1. **Cylinder count (ch1 GAP 5):** the lore has 4 arms × 4 cylinders firing 1-3-4-2; the locked Draft 1 is "6 in a row". PROPOSED reading: Draft 1 stays the whole engine's voice, and each arm that wakes adds weight to it, without a separate voice per arm. That needs the director's yes (the engine brief asks it too).
2. **Flywheel 16 ticks** (GM gap 7): fine for sound. The tick sound counts all 16 fires of the whole engine.
3. **Two clocks** (GM gap 4, settled by GM): rebuild moments follow the faces (breach raids); the heat layer and the frost sounds follow the shipping stages. Sound keeps them apart.
4. **The Governor crown in play** (GM gap 6): the whirr only exists if it spins.
5. **The mend** (GM gap 5): its sound waits for the design.
