# World Book 08: Sound

**Lead:** Sound (office). **Cross-check:** GM, Systems. Draft, 2026-12-02.
This chapter covers how everything in the book sounds: the loudness rule, the engine's voice, every machine, place and creature, the Master, the call-downs and the screen sounds. The other chapters keep a short Sound part that points here.
**Tags:** **Locked** = quoted from `reports/Studio - Locked.md` (row id and date). **PROPOSED** = new, not yet approved. **DRAFT** = another department's draft that this chapter leans on. **GAP** = missing or contradictory, listed in section 12 for chapter 11.
The director hears sounds rather than reading about them: sketches go on the listening page (https://claude.ai/artifact/5YSVxXiicYh5otRZvScrGD), and every PROPOSED line here is waiting for a listen.

---

## 1. The rules (Locked)
- **The engine is loud only during the ignition.** Otherwise it sits behind everything, **never gone**, so you hear at once when it goes cold, and it is never annoying (snd-rule-audio, 12-01).
- **The loudness ladder** (snd-rule-audio, 12-01), in dB against the ignition:

| Layer | Level | Note |
|---|---|---|
| Ignition | **0** | The one loud engine moment |
| Power Strokes | up to **+2** | The only thing louder than the ignition |
| Gun and enemies | about **-8** | The fight sits on top |
| Running engine | about **-14** | The bed |
| UI | about **-14** | Steel clicks, never chimes |
| Idle engine | about **-18** | |
| Factory | about **-18** | **8 dB lower in a fight** |

- **Rewards are engine and steel sounds only**, tried in the game first; the old bells are kept for now (snd-bells, 12-01). There are **no casino sounds anywhere**: no coins, chime runs, jingles, cheers or slot-machine rolls. The same applies to words (Lexicon rule).
- **The engine's voice is Draft 1** (director, 11-30). Heat pitch and the start rumble are approved (Playtest 1 fixes batch 2, 12-01).
- **Raids must not feel like waves.** The warning is a sound in the world (sys-first-raid, 12-01; ld-raid-routes R3, 12-02).
- **Music is parked** until the loop is fun (working plan, 12-01).
- **Licences:** CC0 preferred; nothing NonCommercial or NoDerivatives; every outside file is logged in `reports/Sound - license log.md` before use (snd-rule-audio). Synth sketches made in `tools/sound/` need no licence.

### How to use the ladder (PROPOSED)
- **Ducking:** in a fight the factory drops 8 dB (locked) and the running engine drops 3 dB. The Glowplug tell, the Knocker charge tell, the raid warning and the engine going cold are **never ducked**.
- **Attack tells carry the warning alone** (the director turned down the HUD flare; tells live on the creature and in its sound). PROPOSED mix rule: while a tell plays, the gun and all other enemy sounds dip 4 dB (10 ms down, 150 ms back). The Glowplug tell stays at -6 dB, and its 3-9 kHz sizzle clears a busy raid by about 8 dB without the dip. The Knocker tell plays at -4 dB, because its low knock only ties with the gunfire and the Blow-by roar at -6; with the dip it clears the bed by about 6 dB. Checked by a band-energy mix test (gun at 10 shots/s, a swarm of 8, the Blow-by roar), not by ear.
- **Tells say "now" and "from where"** (UI's Helldivers study, office/ui 215d93c: the HUD marker only says where, never when). PROPOSED rule for the Glowplug hiss and the Knocker's 3 knocks:
  1. **Fully 3D on the attacker**: Unity AudioSource `spatialBlend` 1, `spread` 0, `dopplerLevel` 0, `priority` 0 (highest). Mono files only.
  2. **The listener sits on the Master, turned with the camera's yaw**, so left and right in the ears match left and right on screen. Not on the camera itself (the camera is high and behind, so every attacker would sound far and in front).
  3. **No fade inside fight range**: custom rolloff, full volume to 15 m (fights are 5-15 m), then down to -12 dB at 40 m. A Glowplug pounces from 10 m and a Knocker charges from about 18 m (3 s at 6 m/s), so both are always heard at full strength.
  4. **Audible from behind**: never culled by the camera view or occlusion; an attacker behind the Master keeps its full level but gets a gentle low-pass (about 6 kHz) so "behind" sounds different from "in front".
  5. With rule 1 above (the 4 dB dip of the gun and other enemies), the tell is the clearest sound in the mix for its 0.5-0.6 s.
- **Voice caps:** at most 8 enemy hits, 3 Glowplug loops, 6 Siphon loops, 2 Knockers and 12 factory loops at once. Each cap keeps the nearest ones and drops the rest quietly.
- **Never the same sound twice in a row:** every one-shot has 3 or more variants and ±3% random pitch.
- **Distance:** everything outside the warm ground loses its top end with distance faster than inside, because the cold air makes the world sound dead.

---

## 2. The engine's voice
The Grand Engine is the world's only warm sound (chapter 1). Everything else is measured against it.

### 2.1 What we have (Locked + built)
- **Draft 1** (game: `EngineVoice.cs`, `DraftOne`): Lab preset "6 in a row" scaled to a 30 m engine, with a heavy flywheel (Weight 0.8), 8 gears, muffled exhaust (Pipe 2.2, Muffle 750), a big room tail (Space 0.75), and its treble cut (EQ -6). Its sound: a huge, slow, lumpy old engine heard from the court.
- **Ignition** is the 0 dB moment. A start rumble rises under it (approved 12-01).
- **Heat pitch:** the engine climbs in pitch as it heats (approved 12-01).

### 2.2 Engine states (PROPOSED unless marked)
| State | What you hear | Level |
|---|---|---|
| **Ruin / dead** (before the first fire) | No engine. Wind through the cylinders and the cracked flywheel; a slow iron creak as the cold works the metal | Wind bed |
| **Cranking** | A slow, heavy ratchet and a groan as the flywheel turns, with a cough on each failed catch | -10 |
| **Ignition** | The start rumble, then the first fires catching in the 1-3-4-2 order and building into a roar. The ignition fountain is sparks only (sys-bar-landing): a hiss and crackle on top | **0** (Locked) |
| **Idle** | Draft 1 at idle: slow, lumpy, low | -18 (Locked) |
| **Running / revving** | Draft 1 under the gas; the shift lamps on the Lectern click with each gear | -14 (Locked) |
| **Shift** (the skill moment) | The gear drop. A good shift lands with a clean iron clunk, a perfect one with a heavier clunk and a short bark from the exhaust; a missed one grinds. **Reward set A or B: the director is still picking (listening page, Part 1)** | Reward sounds per the A/B pick |
| **Heat layer** (Lab v36, not in the game yet) | Hot: the idle lifts, iron ticks, steam weeps. Red (0.75+): tin rattles and a warning knock. Past the limit: the knock doubles and pulses miss | Under the engine, never above -10 |
| **Ship** | Bars drop onto the P2 shelf; the steam blows off as the heat drops | -8 |
| **Going cold** | Within 0.3 s the engine and the factory sag and stop; a cough; cooling ticks; **then the wind comes in**. Nothing else in the game sounds like this | Never ducked |
| **Burn view (F, at the Pulpit)** | The mix moves inside the engine: the firing chambers close up, with the exhaust far behind | Same levels, closer |

### 2.3 The firing order and the arms (PROPOSED)
- **1-3-4-2 is the world's rhythm.** It is the engine's pulse, the prayer (culture style C, firing-order script) and the Lectern's firing row. When the engine fires, its pulses follow 1-3-4-2, and the Lectern lamps blink in the same order.
- **Waking a side** (each face opened, south first): that face's 4 cylinders join the voice, and the engine gets fuller. One face sounds thin and lopsided; four faces sound whole. Players hear their progress.
- **GAP 1:** one engine voice (Draft 1, "6 in a row") or one per arm (four faces x four cylinders = 16 fires)? The engine brief asks the director. Until then, Draft 1 is the whole engine, and waking a side only adds weight.

### 2.4 Noise: shipping is heard by the world (PROPOSED, ties to Locked)
- Raids are driven by shipping (director, 12-01), and the Lexicon's Noise lore says "every ship roars out across the desert, and the Siphons follow the sound". So **the ship blow-off is the loudest non-ignition engine event, with a long tail that rolls out over the desert** (a far echo off the Gasket wall and the ruins). The player hears their own Noise go out.
- The Noise meter on screen (UI's part) can stay quiet: the sound of the world answering a ship comes later as the raid warning (section 5.5).

---

## 3. Machines (PROPOSED)
All machines belong to the warm family: iron, brass, steam and oil, old and heavy, never smooth or modern. They sit at the factory level (-18) and drop 8 more in a fight.

| Machine | Sound | Loop / one-shot | Note |
|---|---|---|---|
| **Intake trays (hoppers, Locked 12-02)** | Ore pours with a dry gravel rush down the 45° slopes into the throat, then a hollow drop down the shaft. Coal gives a softer, dustier hiss | One-shot per feed, 3 variants | The throat gives a short dark echo (shaft -2.4 m) |
| **Casting Wheel (Locked M1)** | A slow ratchet, turn by turn; molten metal hisses into the moulds; a heavy iron *clack* as each mould turns over | Loop while running | One per side. A full turn ends in a small bell-less clank |
| **Bar drop onto the P2 shelf (Locked)** | Bars slide out of the factory-side mouth and land on brass: a bright metal *clink-clunk*, heavier as the pile grows | One-shot per bar, bars drop one per forge tick, about 1-3/s (Systems); a safety cap of 6 per second that will rarely trigger | **This is the payout sound.** Steel and brass only, never coins. The pile grows deeper in pitch so you hear how full it is |
| **Picking up bars** | A short scrape and a clatter into the pack | One-shot | |
| **The Pulpit and the Lectern lever box (Locked)** | Stone steps underfoot (two stairs inward); the lever: a long iron throw with a latch; the 7 shift lamps tick as they light; the rev dial needle buzzes in the red zone | One-shots | The lever pull is the "go" before the ignition: it must feel heavy |
| **Inspection Port (Locked)** | Through the bronze grate the Casting Wheel and the cylinder fires are heard closer: an open, warm roar coming up | Positional | A small listening window into the god |
| **Flywheel (Locked: Flywheel Throne)** | A deep, slow whoosh on each turn, felt more than heard; it spins down slowly when the engine goes cold | Loop, follows the RPM | The longest tail of any machine: the last thing to stop |
| **Drills** | A rhythmic grinding bite into frozen ground, with ice crunch in cold ore and a duller thud in thawed ore | Loop | Drills in thawed veins sound warmer (frost look: veins thaw with their ground) |
| **Belts** | A soft rubber-and-roller rumble, items ticking across the joins | Loop, one per 8 m of belt heard | Quiet: the factory must never mask the engine |
| **Inserters** | A small piston hiss and a grab *clack* | One-shot | Many at once blur into a soft ticking: good, that is "the factory is alive" |
| **Labs / capacity** | A low steam hum, valves ticking | Loop | |
| **Building / placing** | A heavy iron set-down, bolts ratchet in (2-3 quick turns) | One-shot | Remove = the bolts back out plus a lift |
| **Hold Alt labels (UI, Locked)** | No sound (a held key; silence keeps it fast) | | |

---

## 4. Places (PROPOSED)
The rule: **near the engine it is warm and thick; far away it is wind and dry cold, with no life anywhere outside the warm ground** (GM world bed, chapter 1).

| Place | The sound of it |
|---|---|
| **Home: the court** (147 m, symmetric; Locked ld-gasket-far) | The engine bed, the factory and dust underfoot. Every face sounds the same until it is opened (the court is symmetric). Wind is softened |
| **The warm ground / build area** (heat = build area, Locked 12-02) | Inside, no frost sounds. **At the frost line** the engine falls away over about 10 m, the wind rises and footsteps change from dust to frozen crunch. The first fire rolls the thaw out in about 5 s, and an opened face moves its front at 2 m/s (art-frozen-ground): a wave of ice cracking and dripping goes out with it |
| **The ore rings** (ring 0 at 14.5-16.5 m, ring 1 32-38 m, ring 2 56-66 m) | Frozen ore pings when struck and creaks in the cold; thawed ore sounds dull. Ring 2 lies outside the wall, so it is wind country |
| **The Gasket wall and the 25 m port** (Locked) | The wall cuts the wind: walking through the port, the wind rises on the outside and falls on the inside within a few steps. The port gives a short slap-back echo of the engine. A Blow-by front hitting the wall gives a long hollow roar along it |
| **The desert outside** | Wind over stone and frozen sand, hoarfrost creak, ice ticks, the Master's breath. Long empty pauses. No birds, insects or any life (GM, chapter 1) |
| **Ruins of the Ancients** (culture styles: bore temples, gear liturgy, firing-order script; Locked art-culture) | **Bore temples:** a big round space with a long tail; the wind plays the bore like an organ pipe, one held note per temple. **Gear liturgy:** frozen gear trains click now and then as the cold works them. **Firing-order script walls:** short echoes; mechanisms left by the Ancients answer in 1-3-4-2 |
| **The nest (burrow)** (Locked sys-nest) | See chapter 5 Sound: a hot, wet, crowded hole in the cold, full of scraping and the slurp of stolen fuel. **Cleared:** silence, then a slow warm crackle (the Warm Crater, a new fuel later) |
| **The Cold Smoke** (Locked edge) | From Home, a far, low, endless roar from the edge, felt more than heard: the God Engines' last breath. Inside, sound goes thick and close, high frequencies fade, and things you can't see yet are heard first |
| **The God Engine's shadow in the smoke** (Locked R1) | A sound below hearing: a slow pressure swell, as if something huge breathed once. Rare |
| **The God Engine under Home** (Locked R2, more to come) | Never heard running before the Awakening (DRAFT). At most a rare groan from deep under the court; never during a fight |
| **Night** (5th sky state, Locked) | Colder and darker: the wind rises, frost creaks more, and the engine sounds closer because everything else is quieter. Siphon lanterns rattle in the dark (section 5.1) |

---

## 5. Creatures and raiders (PROPOSED)
**Raider sound redo: DECIDED (director, listening round 2: "New is right, keep it"; "the enemy sound effects are a lot better").** Real recordings (Freesound CC0 and Sonniss GDC 2017, logged), layered and pitched down, with the hidden breath layer; realistic, heavy, dangerous, never comic. Tell timings unchanged. Tool: `tools/sound/render_raiders_v2.py`; game tells: `ArtSource/Sound/RaiderSet/*_v2.wav`. The descriptions below still hold as the design; the sounds are now the v2 set.
**The faults.** Every raider is an engine fault made into a creature (Lexicon R3). It sounds mechanical and wrong, never animal: no growls, roars or cries. **One exception (DECIDED, director 12-03; GM ch 5): a hidden breath layer, pitched down and inside the metal, felt but never heard as an animal. No open roar ever.** Sound must tell every enemy apart by ear in a mixed raid.

| | **Siphon** | **Glowplug** | **Knocker** |
|---|---|---|---|
| **Fault** | Siphoning fuel | Hot-start plug firing | Engine knock |
| **Family sound** | Wet, gurgling, hose suck | Dry, hot, electric | Heavy, slow, metal-on-metal pounding |
| **Heard first as** | The lantern rattle and squeak of a swarm | A dry valve shriek from one side | A **knock-knock-knock** before you see it |
| **Fight numbers (Locked sys-fight-numbers-v1)** | hp 3, hit 25, attacks within 8 m (strike, back off, return) | hp 6, pounce 25 from 10 m | hp 12, hit 35, charge 30 at 6 m/s |

### 5.1 Siphon
- **Moving:** a quick four-legged scrap patter. The lantern on its stalk rattles and squeaks on its hook. In a swarm the lanterns make a moving string of small metal sounds, which is how you find them at night (Siphon lanterns, Locked art-palette).
- **Stealing:** the hose snout pushed into a belt or tank: a wet suck and gurgle. **This is its key sound: if you hear the gurgle, something is being stolen.** It must cut through the fight and sit at -8.
- **Attack** (strike, back off, return): a hose whip and a hiss. On hitting you: a wet slap.
- **Hit / death:** a wet splat and a tank bursting with a gush of stolen fuel (K1, different from the Glowplug's dry crack).
- **Running away with loot:** the patter speeds up and the gurgle sloshes. You hear it getting away.

### 5.2 Glowplug
- Full entry in **05a - Glowplug - Sound.md**: tappet-chatter circling at 5.5 m, the flank-dash whoosh, the **0.5 s tell** (a rising whine and a sizzle in 3 steps with the heat collar, then the click: dodge on it; never ducked; two tells 0.35 s apart both read), the pounce crack, the 1.5 s stuck sputter, and death (a shorting crack, a fizz and a spark streak that is not a heal). Clips are on the listening page, Part 3.

### 5.3 Knocker
- **Heard before seen** (Lexicon lore): an engine knock, a heavy irregular *KNOCK... KNOCK-KNOCK* of loose pistons inside it, carried far. As it closes, the knock gets faster, and the ground thuds with each step.
- **Charge** (30 damage at 6 m/s): the knock turns into a fast hammering run, with a rising scrape of its stolen pistons. **The charge wind-up is its tell**: three hard knocks on the spot, then it goes. That gives the player one beat to step aside, like the Glowplug's click.
- **Hit** (35): a heavy iron impact, the screen-shake sound. **Being hit by it:** a big thud with a short ringing in the ears (the mix muffles for 0.4 s).
- **Bullet hits:** dull clanks on thick iron (12 hp: it takes many). At half health the knock goes ragged, so you hear it failing.
- **Death:** the pistons seize: a last huge knock, then metal grinding to a stop and a hiss.
- **First appears** after the first raid (director, 12-01: "the first raid alone must be a good fight before the Knocker appears"), so its first knock should be a new, scary sound the player has never heard.

### 5.4 The Blow-by (raid fronts, Locked R3 + art-blowby-look A)
- **One dense dark rolling bank.** The far Cold Smoke roar grows on one side and turns into a rolling, tumbling rumble as it comes, with Siphon lanterns rattling and Glowplug shrieks inside it.
- **Heard in surround:** the side it comes from must be clear by ear. It shifts each surge, so the sound moves too.

### 5.5 The raid warning (PROPOSED, GM + Sound; Systems to confirm)
1. **The wind drops to near silence for 2-3 s** on the raid side. In a world where the wind never stops, the hush is the warning.
2. **Dust and loose frost lift:** a gust, a hiss of grit and a dry crackle of frost.
3. **Siphon lanterns appear in the fog** (GM): a faint rattle and squeak of swinging lanterns comes out of the hush.
4. **The Blow-by roar** grows under it all, then the shrieks.
No horn, siren or countdown (raids must not feel like waves, Locked). "Birds rising" is out: the world is dead (GM gap, chapter 1).

### 5.6 The nest (burrow; Locked sys-nest)
- **From outside:** a low wet churning from a hole in the ground, warm steam hissing out, and Siphon gurgles echoing up. It is the only place outside the warm ground that sounds *alive*, and that is what makes it wrong.
- **Inside the fight:** crowded and close; the tough nest fight is where you first learn the **airstrike** (section 7).
- **Cleared:** the churning stops, the steam thins, and then the Warm Crater begins: a slow, warm crackle like coals settling. You will come back here for a new fuel later.

---

### 5.7 Size to sound (PROPOSED, for the director's size pick B, 2026-12-02)
Sizes from Systems' ladder v0, option B: Siphon 1.3 m, Glowplug ~3 m long (1.5 m at the shoulder), Knocker ~5 m tall (was ~1.9), the Seizer 8-10 m (GM 05b). **Bigger must sound bigger: lower, heavier, slower and heard from farther.**

| Rule | How | Why |
|---|---|---|
| **1. Lower** | Body pitch drops about **6 semitones each time the size doubles** (pitch × size^-0.5). Glowplug 2 → 3 m: -3.5 st; Knocker 1.9 → 5 m: -8 st; Seizer vs Knocker: -5 st more | Full physical scaling (pitch × 1/size) would put the Knocker at 45 Hz and the Seizer below hearing on a laptop or phone. Half-scaling still reads as "much bigger" |
| **2. Heavier** | More sub thump (40-60 Hz) and longer decays (× size^0.5), plus a debris tail (grit, scrap settling) on every heavy footfall. The Seizer's steps also shake the camera | Weight is heard in the low end and in what the ground does after the hit |
| **3. Slower** | Step interval grows with √size (a longer leg swings slower). The Knocker walks at about 1 step per 0.9 s (was 0.6) | A big thing that steps fast sounds small and fast, not big |
| **4. Heard from farther** | Hearing radius: Siphon 20 m, Glowplug 30 m, Knocker 60 m, Seizer 120 m+. Far away only the low end arrives (the high band rolls off first) | Size is the tell before the silhouette; Systems' rule 4 "size is the tell", made audible |
| **5. Keep a bright edge** | Every heavy sound keeps a 1.5-3 kHz attack (the Knocker's iron "tak") at the same strength after the re-pitch | Lowering the body loses it under the gun and the roar (the mask test); the edge is what cuts through and tells you where it is |
| **6. Tells keep their timing and band** | Size never changes a tell's length (Knocker 0.6 s, Glowplug 0.5 s). The Glowplug's whine and sizzle stay where they are (only its body sounds go 3.5 st lower) | The tell is a game number and the only warning; its band already clears a busy raid by about 8 dB |
| **7. Counts fall, levels rise** | Siphon -8 dB each (the swarm adds up), Glowplug -8, Knocker steps -6, Seizer slams up to -4. All stay under the 0 dB ignition | Matches "counts fall as size rises": one giant is an event, as loud as the swarm |
| **8. Armour you can hear** | Bullets on armour give a thin, high ricochet ping (little damage); bullets on a soft or weak spot give a dull, deep thud | The player hears where to shoot. Knocker front plate (gun ×0.25) pings, its side and back thud; the Seizer pings everywhere except the firebox door |

### 5.8 Knocker re-pitch plan (for size B; no new clips until the Lead asks)
| Part | Now (1.9 m) | Size B (5 m) |
|---|---|---|
| Knock body | Thump 48 Hz; iron modes 118 / 267 / 431 / 689 Hz; decay up to 0.18 s | **-8 semitones**: modes about 73 / 166 / 267 / 427 Hz; thump kept at 40 Hz or above, with more harmonics so small speakers still hear it; decay × 1.6 but **capped at 0.25 s**, so the three tell knocks stay separate |
| The "tak" | 2.2 kHz click | Same band, about 2 dB stronger, to make up for the lower body |
| **Charge tell** | 3 knocks at 0, 0.2, 0.4 s; file exactly 0.6 s | **Timing unchanged** (C4 locked). Same three knocks, each harder than the last, at the new pitch |
| Walking | 1 step per 0.55-0.62 s, uneven | 1 step per about 0.9 s, still uneven; a debris tail on each step; heard from 60 m |
| The charge (6 m/s) | Knock speeds up to 0.09 s apart | Speeds up to about 0.15 s apart (longer stride); a hammering run with the ground shaking |
| Hit, wall break, death | As in 5.3 | -8 st, longer tails, more debris; the wall break gains a deep wall-collapse rumble (it now looks over the wall) |
| Bullet hits | Heavy clanks | Front: ricochet pings; side and back: deep thuds (rule 8) |
| Check | Mask test at -4 dB with the 4 dB dip: +4.2 dB clear | **Re-run the same mask test after the re-pitch** (`scratchpad/mask_test.py`); it must still be clear by at least 4 dB, or the tak goes up |
**Done for the game files (2026-12-02):** `knocker_charge_tell.wav` (5 m; the 1.9 m one kept as `_1p9m`) and new `knocker_step_01..03.wav`, via `KNOCKER_PITCH_B` in `render_raiders.js`. Mask test: the 5 m tell clears a busy raid by +7.1 dB with the dip (was +6.2). Footsteps at -6 dB are masked by non-stop gunfire (-6 dB under the bed even with the dip): fine, because they are not a warning; they carry the approach when the gun is quiet. The listening-page clips knocker_1-4 are still the 1.9 m voice.

### 5.9 The Seizer: first sound brief (PROPOSED; GM 05b, Systems ladder B)
**Core idea: the Seizer is the nest's stolen engine, so its voice is the nest sound, "a stolen engine missing beats".** A dead Ancient engine block on scrap legs, fed stolen fire, trying to run and never finding its rhythm.
- **Heard before seen (rule 4):** from 120 m+ the missing-beat engine arrives as a low, uneven throb, felt more than heard (fundamental about 35-45 Hz, harmonics at 80-200 Hz). Closer, its valve clatter and loose scrap come in. Near, the **firebox roar** (a forced-draught fire, a little out of tune with itself, because the fire burns wrong: the violet flame) and the Siphons' lantern rattles as they climb it to feed it.
- **Never confused with your engine:** a rough, missing rhythm, never the clean 1-3-4-2 and never Draft 1's pitch.
- **Steps:** about one every 1.5-2 s: a huge iron-on-ground slam with a sub-bass thump, scrap legs creaking, and debris raining after. Camera shake. Up to -4 dB.
- **Attack tell (big moves, readable; Systems' rule 5):** the engine **revs and for one moment nearly finds 1-3-4-2** (the missing beats fill in for about 1 s), then the blow. The tell is placed at its feet and chest, not its head, because the camera cuts off its top (Systems' camera note). Its length will be a knob; the sound follows it.
- **Seize:** the hooked arms clamp with a deep metal clang; then the grabbed machine's own sound grinds, slows and stops. **The player hears their machine die.** When it is freed, the machine catches and runs again (a small engine-and-steel relief, not a reward).
- **The weak spot, the firebox door:** hits there give a bright, hollow clang and a whoomph of flame; elsewhere, armour pings (×0.1). Feeding Siphons give a wet hose gurgle into the firebox. Killing them makes the engine **miss more beats**; going cold, it slows, sputters and sags.
- **Death:** one last try to fire, a cough, a long iron groan as it collapses, then the engine stops. Silence, then the slow warm crackle of the Warm Crater (the same moment as the nest cleared, 5.6).
- **Gaps:** the violet firebox needs a colour card (Art); its Ancient metal ring depends on who the Siphons are (D4); the tell length is a Systems knob; whether the herald Knocker escorts it (Systems).

## 6. The Master (the player) (PROPOSED)
| Action | Sound | Note |
|---|---|---|
| **Footsteps** | Dust in the warm ground, frozen crunch outside, stone on the stairs and in ruins, brass grate on the Pulpit deck, metal on machines | The ground tells you where the heat ends |
| **Breath** | Short puffs in the cold, more the further out; none in the warm ground | Tied to the frost, not to stamina |
| **Sprint / dash** | Heavier steps, a sharp breath, a cloth snap on the dash | The dash dodges a Glowplug pounce: it should feel quick |
| **Gun** (Locked: 10 shots/s, 30-round magazine, 1.8 s reload, falloff 12-25 m) | A dry, punchy rattle with an iron action: an engine-built gun, not modern. **3 variants rotate each shot** so 10/s never sounds like a machine-gun loop. The last 5 rounds add a thinner click so you hear the magazine running out | -8. Tail shorter than 0.1 s, so 10/s stays clear |
| **Reload** (1.8 s) | Magazine out, in, a heavy bolt slam right at 1.8 s | The slam = ready |
| **Empty** | A dry click | |
| **Hurt** | A grunt and a thud; 3-4 hits down you, so each one must sting | The mix muffles a little at low health; the engine stays audible |
| **Regen** | Breath steadies; no sound "reward" | |
| **Down / death** | All sound falls away to the engine and the wind | The engine is the last thing you hear |
| **Flashlight** (night, Locked) | A switch click, a faint filament hum up close | |
| **"To arms" (H, fight mode)** | A steel rack sound: the gun comes up. The factory ducks 8 dB (Locked) | |

---

## 7. Call-downs (PROPOSED)
- **Power Stroke** (Locked name; up to **+2 dB**, the only thing louder than the ignition): it is the engine itself striking. **The god fires one cylinder at the target**: a deep pressure intake (0.5 s), then a single colossal combustion bang with the 1-3-4-2 echo rolling away, and a rain of debris. Charged by shipping (1 per 10 ships, 2 stored), fired with Q gas + E shift like the burn (Lexicon). Firing it sounds like a shift: the same gesture gives the same family of sound.
- **Airstrike** (learned at the nest), **turret drop**, **supply drop** (Systems roster, DRAFT): each comes down out of the smoke. The incoming sound is a scream of something falling through cold air, with a different landing for each: a blast, an iron crate slam with a turret spinning up, a crate slam and a latch. Each is about -4, below a Power Stroke.
- **The second call-down arrives late in tier 2** (Locked sys-calldowns). It needs its own landing sound when Systems name it.

---

## 8. Screen sounds (PROPOSED; UI owns the words and icons, chapter 9)
- Steel clicks, latches and soft brass taps, at -14. **Never chimes, coins or rising arpeggios.**
- Confirm = a latch closing. Back = a latch opening. Error = a dull dead knock. Unlock = a bolt drawn back, plus a short steam hiss.
- The HUD rev dial is silent: the engine already tells you.

---

## 9. Rewards (Locked rule, pick pending)
Engine and steel only (snd-bells). The good / perfect / missed shift sounds: set A (recorded stock) vs set B (ours). **The director is still picking on the listening page, Part 1.** The licence for set A is unknown (it needs proof or must be replaced, licence log).

## 10. Music (parked, Locked)
Parked. When it opens, the recommendation is **"the god is the instrument"**: a drone and percussion made from engine, iron and stone, tuned to the engine's note and the 1-3-4-2 pulse, so the score never fights the engine (`Sound - direction options.md`). Not picked.

## 11. How we make the sounds
- **Engine:** the Mechanic Lab synth (`studio-board/studio.html`), ported to the game as `EngineVoice.cs`. Offline renders use `tools/sound/render_heat.js`.
- **Creature sounds:** the v1 sketches were synth only (`render_glowplug.js`, `render_raiders.js`). The DECIDED v2 set layers logged recordings (Freesound CC0, Sonniss GDC 2017) via `render_raiders_v2.py`; every source has a row in the licence log.
- **Loudness check:** `tools/sound/match_ab.py` (gated RMS -20 dBFS, peaks capped at -1 dBFS for A/B), plus the game's logged mix offsets (`reports/Sound - loudness offsets.md`).

## 12. Gaps for chapter 11
1. **One engine voice or one per arm** (16 fires, 1-3-4-2)? The engine brief asks this; Draft 1 is "6 in a row".
2. **How fast frost comes back after the engine goes cold** (a minute in World environment v0; not in the locked rule). The sound of the returning ice needs the number.
3. **Ruin stages:** does the player hear the dead engine and the cranking in the first minutes? (Engine brief.)
4. ~~Knocker charge tell~~ **Closed (C4 locked):** `fight_knocker_charge_tell_s` = 0.6, three knocks, with an event for the UI flare. Game file: `ArtSource/Sound/RaiderSet/knocker_charge_tell.wav`.
5. **Siphon lanterns:** Art's swarm-of-lights test (art-palette) decides whether every Siphon carries one. If not all do, the rattle goes on the ones that do.
6. **Bar drop rate (settled):** 14.3/s is the shelf's pick-up capacity, not the drop rate. Bars drop one per forge tick, about 1-3/s (base 1/s, +15% per gear step, plus fire tier and research), so one landing sound per bar. The 6/s cap stays as a safety cap only (agreed, low priority).
7. **The airstrike, turret and supply drop** names and roster are Systems DRAFT; their sounds wait for the names.
8. **Reward set A licence:** unknown (licence log). It needs proof from the director's laptop, or set A goes.
