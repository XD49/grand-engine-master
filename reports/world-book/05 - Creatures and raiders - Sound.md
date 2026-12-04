# World Book 05: Creatures and raiders, Sound part
Sound (office), 2026-12-02. Follows GM's chapter 5 (office/gm b0c6ab4) and its Sound hooks. The Glowplug has its own entry: `05a - Glowplug - Sound.md`. Full detail: `08 - Sound.md` section 5. Synth sketches: listening page, Part 3 (Glowplug) and Part 4 (Siphon, Knocker, raid warning).
**Locked** = quoted from `reports/Studio - Locked.md`. **PROPOSED** = new. **DRAFT** = GM's draft lore.

## Locked
- Names: **Siphon, Glowplug, Knocker** (gm-names-v2-1, gm-hunter-name). They arrive inside **the Blow-by**, one dense dark rolling bank (art-blowby-look).
- **Raids come from shipping** (the Noise), in surges and rests, each a little stronger; a raid feels **overwhelming** (director, 12-01; sys-pressure).
- **Fight numbers** (sys-fight-numbers-v1): Siphon hp 3, hit 25 within 8 m (strike, back off, return); Glowplug hp 6, pounce 25 from 10 m; Knocker hp 12, hit 35, charge 30 at 6 m/s; 3-4 hits down you; fights at 5-15 m.
- All enemies break walls (sys-wall-v2). The nest is a chosen tier 1 fight, where the airstrike is learned; cleared, it becomes the Warm Crater (sys-nest).
- Kill reward K1 is visual only (gm-kill-reward). Deep night: flashlight plus enemy lanterns (art-palette).
- **Engine and steel sounds only**; no animal roars, nothing cute (snd-bells; GM ch5 family rule).

## The family rule, by ear (PROPOSED)
GM's rule is "each name is an engine word for what it does to you". Sound follows it: **each raider sounds like the engine fault it is named for**, and each is told apart by ear in the dark:
| | Siphon | Glowplug | Knocker |
|---|---|---|---|
| Fault | Fuel being sucked out | A plug heating | Engine knock |
| Texture | **Wet** (suck, gurgle, slosh) | **Dry and hot** (whine, sizzle, crack) | **Heavy** (deep metal knock) |
| Pitch | Middle | High | Low |
| Heard from | Near (a few metres) | Mid (its shriek at 10-15 m) | **Far, before seen** |
Their parts are stolen scrap (hoses, pistons, lantern glass, sacks), so all three rattle with loose scrap: never Ancient stone or brass, never the Master's bolted steel.

## The Siphon (GM hooks: wet suck, lantern rattle, scrap scurry; PROPOSED)
The tall hunch with a lantern on a stalk, a hose snout and a sack (GM ch5 GAP 1 proposal; Sound follows it).
| Moment | Sound | Level |
|---|---|---|
| Moving | A quick scrap scurry; **the lantern rattles and squeaks on its stalk** with every step. In a swarm the squeaks blur into a shimmering rattle | Enemy, about -8; each voice quiet, the swarm adds up |
| **Stealing** (belts, chests, the engine, **the shelf**) | **The key sound: a wet suck through the hose, then a gurgle.** If you hear it, something is being taken. At the bar shelf it doubles as the alarm | Cuts through the factory bed |
| Running with loot | Faster scurry, the sack sloshing and clinking | |
| Strike (hit 25 within 8 m) | A hose whip and a hiss of spray; backing off is a short scrape | |
| Hit by a bullet | A dull tin plink and a spurt | |
| Death | A wet splat and a tank gush, the lantern glass breaking last (K1: visual reward, no "reward" sound) | |

## The Glowplug
See 05a: tappet chatter while circling at 5.5 m, the 14 m/s dash whoosh, the 0.5 s tell climbing in 3 steps then the click (never ducked; two tells 0.35 s apart), the pounce crack, the 1.5 s stuck sputter, and death (crack, fizz, spark streak; no heal, no repair sound). Clips: listening page, Part 3.

## The Knocker (GM hooks: every step a knock; the charge = the knock speeding up; PROPOSED)
The block with one piston arm and a danger-red slit.
| Moment | Sound |
|---|---|
| **Walking** | **Every step is a deep knock**, low, metallic and slightly uneven, like a big engine with a bad bearing. It carries farther than any other enemy sound, so **you hear a Knocker off-screen first**. Its first knock in the game is a sound the player has never heard |
| **Wind-up** (before a normal hit, in the build) | A rising pneumatic hiss over the 0.45 s wind-up, then the hit |
| **The charge tell** (**Locked C4**: `fight_knocker_charge_tell_s` = 0.6) | Three hard knocks on the spot over 0.6 s, each harder than the last, and a hard iron tak on each knock. **It is the only warning** (no HUD flare, director). Game file: `ArtSource/Sound/RaiderSet/knocker_charge_tell.wav` (-4 dB, never ducked; the gun and other enemies dip 4 dB while it plays) |
| **The charge** (30 at 6 m/s) | **The knock speeds up like an engine about to fail**: the step rhythm doubles, then trebles, into a hammering run |
| Hit (35) | A huge iron impact with a short ringing; the camera shake carries the rest |
| Breaking a wall | The piston arm rams: a pneumatic punch, then the Master's steel bending and snapping |
| Hit by a bullet | Heavy clanks off plate; hits on the slit sound different (a crack) |
| Half health | The knock goes ragged and misses beats |
| Death | One last knock, then the pistons seize and grind to a stop, and a long hiss |

## The nest (GM's PROPOSED hook: a stolen engine missing beats)
- **From outside:** the nest has its own small engine, **stolen and badly tuned, missing beats**: an uneven *put-put...put---put-put* that never finds 1-3-4-2. It is the opposite of the player's clean engine, and the only engine sound outside the ring. Around it: low wet churning, steam hissing, gurgles echoing up, many lantern rattles.
- **Inside the fight:** the missing-beat engine sits under everything; each time the nest is hurt, it misses more beats.
- **Cleared:** the stolen engine coughs, misses, and stops. Silence, then the slow warm crackle of ground that holds the heat: the Warm Crater. The silence is the reward.

## The Blow-by and the raid tell (PROPOSED, ch1 GAP 7; agreed with GM)
1. **The wind hushes** on that side for 2-3 s (the far side keeps blowing, so the hush has a direction).
2. A gust lifts dust and loose frost (a dry hiss).
3. **Siphon lanterns show and rattle in the fog**.
4. **The Blow-by roar**: a dark rolling bank, low and wide, with scrap rattles and shrieks inside it.
No horn, no countdown and no birds. On screen this matches UI's "H  To arms" (near). A raid ends with "Quiet again", where sound is the wind coming back and the engine alone. The factory ducks 8 dB for the fight (Locked).

## Not in the game yet
The Governors, the Faults (Misfire, Seizure, Backfire, Sludge) and the Backdraught are DRAFT. If they come, each Fault sounds like its failure (a misfire's skip, a seizure's grind, a backfire's bang), on the same family rule.

## Gaps for chapter 11
1. ~~The Knocker's charge tell~~ **Closed (C4 locked):** 0.6 s, three knocks; the game file is made. If the size card makes the Knocker bigger, the knock may go lower later.
2. **Siphon lanterns on every Siphon** waits on Art's light test (08 gap 5).
3. **Who the Siphons are** (GM GAP 3): if they come from the Ancients, a faint brass trace in their rattle; if not, pure scrap.
4. **The nest's name** (GM GAP 4) has no sound effect; the missing-beat engine works with any name.
