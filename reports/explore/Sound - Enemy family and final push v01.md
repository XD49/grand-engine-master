# Sound: the enemy family and the final push v01 — PROPOSED
**Sound Designer, Sun 6 Dec. Nothing here is locked, and nothing new has been rendered or heard yet.** Built on Enemy bible v01, Storyline v07 (§0, §1, final push, ending), Final push v02, Enemy roles v01 and the sheets `enemies/en_v02_sheet_01-04`. Levels use the locked ladder (ignition = 0 dB).

**The feel:** Elden Ring's dread when it's far, Helldivers' panic when it's close. **No voices anywhere.** Everything is iron, steam, fire and cold.

## 0. Six rules
1. **One signature each.** Eyes closed, you know it by its **rhythm and register**, not by its loudness (table below).
2. **Metal only.** The decided hidden breath layer (12-03) stays inside Siphon, Kindler and Knocker: felt, never heard as an animal. No new creature gets one without the director.
3. **Reserved sounds:** a soft tick = the Hands. Three knocks = a charge. A high steam scream = the Whistle. A sky-sized tick = the Witness. Nothing else may use them.
4. **A tell is always heard:** full 3D, never cut by the voice cap, other sounds dip 4 dB (the decided 3D tell rule).
5. **Far means dark:** with distance, cut the highs and add a long cold tail. Far sounds sit under idle (-18 dB).
6. **Going dark is quiet:** while you hide, pull the wind and the factory down 4 dB so you hear what's hunting.

| Servant | Signature (eyes closed) | Register | Heard from (first guess) |
|---|---|---|---|
| Hand | soft even tick | high, tiny | 8 m |
| Siphon | wet pump, loose lantern | low-mid + glass-thin rattle | 30 m |
| Stoker | long scrape, then whoosh | mid, slow | 70 m |
| Kindler | whine that climbs | high-mid, rising | 25 m; tell 40 m |
| Swarf | thousand files | wide hiss | asleep 6 m; risen 90 m |
| Whistle | steam scream, rising | high, piercing | 250 m |
| Knocker | slow knock on stone | low, hard | 300 m |
| Old Knocker | deeper, slower knock with a ring | very low | 500 m |
| Founder | furnace roar and heavy slosh | very low, continuous | 400 m |
| Ladle | chain swing and one slosh | low-mid, swinging | 150 m |
| Tender | one boiler groan, very slow | sub, felt | 800 m |
| Witness | one tick the size of the sky | click + sub tail | everywhere, rare |

## 1. Servant by servant
"Have" = already in the repo and kept. "Record" = our own recording (ours, no licence row) or a CC0 pick, logged first.

### Hand (yours)
- **Far idle:** soft tick, one per second, slightly uneven. At the frost line the first Hand's tick slows while it waits.
- **Tell (it fires from a wall slot):** two quick ratchet clicks, then the shot.
- **Hit:** small dull tin knock. **Death / lamp out:** the tick slows, one gap too long, then nothing. No bang.
- **The first Hand only:** one loose part gives its tick a double click, so you can pick it out.
- **Build:** record a wind-up clock, a socket ratchet, a thin tin box. Layers: tick + tiny hinge creak.

### Siphon (thief) — mostly done
- **Far idle:** wet pump, lantern rattle, light scurry (**have** `siphon_move_loop`).
- **Tell:** a thin hiss of draining steam and the hose uncoiling, ~0.4 s, before `siphon_strike` (**new short head**). Stealing = the suck and gurgle (**have** `siphon_steal`).
- **Hit:** hollow tank dent plus a squirt. **Death:** tank gush, then the lantern glass last (recipe **have**, `siphon_death` in `render_raiders_v2.py`).
- **Swarm of them:** 6 nearest voices only.
- **Build:** logged Freesound set fs-sip-01..07.

### Stoker (thrower)
- **Far idle:** the shovel arm dragging on stone, one long scrape every 3-4 s, a lid clank.
- **Tell (~1.2 s):** scrape rising in pitch, a lid bang, **whoosh**. The coal in flight roars past you; its fire pool crackles for its 3 s.
- **Hit:** shovel-blade clang. **Death:** the firebox door falls open, coals spill and hiss out in the snow.
- **Build:** record a coal shovel on concrete, a stove lid, a rag swung past the mic, gravel dropped in a pan.

### Kindler (hunter) — tell done
- **Far idle:** element hum with cooling-metal pings; two of them answer each other.
- **Tell:** **have** `glowplug_tell_v2` / `_b_v2` (decided: 0.5 s, 3 steps, click). Locking on before that: a slow rising element whine.
- **Cling:** a sizzle on your own coat, centred, with your sound dulled (low-pass) while the COLD timer drains. Breaking free = a sharp tear.
- **Hit:** spine fin cracks, short spark spit. **Death:** the whine falls and pops, then fins tick as they cool.
- **Build:** logged fs-glw-01..04, fs-brt-03.

### Swarf (horde)
- **Asleep:** almost silent: a single curl settling now and then, only underfoot.
- **Rising (the tell, ~1 s):** a dry rattle climbing into the file hiss.
- **Close:** **one sheet sound for the whole mass** (rate and width follow the count), plus at most 4 single bites: file stroke and blue spark snap.
- **Hit / death:** a tin flick; many at once = a spray of washers. **Scatter** (Whistle dies): the hiss pours down and patters out over 3 s.
- **Build:** record metal files on edges, steel shavings and washers poured and stirred, wire brush on sheet, a welding-spark cut (fs-glw-02).

### Whistle (caller, the priority target)
- **Far idle:** planted and silent but for a slow drip of steam and a tripod creak.
- **Tell / call:** a leg stab into ice (0.5 s), then the **6 s rising scream**, horn-coloured. Never ducked. It must point: full 3D, outdoor echo.
- **Hit:** the bell horn rings (it tells you you're hitting it). **Death:** the scream chokes downward, bell clang on the ground, then the Swarf scatter.
- **Build:** record a kettle or air-horn blow stretched down, a pot-lid rim for the bell; layer steam hiss (fs-gen-06).

### Knocker (Charger) — mostly done
- **Far idle:** one knock on stone, then a long gap; two on far stones take turns at dusk. Low-passed, long tail.
- **Tell:** the knocking **stops** (the silence is the warning), a head-down scrape, then the **locked three knocks in 0.6 s** (**have** `knocker_charge_tell_v2`). Systems writes the charge tell as 1 s: Sound proposes 0.4 s scrape + the 0.6 s knocks.
- **Move / hit:** **have** `knocker_step_v2_*`, `knocker_charge_hit`, `knocker_wall_break`. Back plate hit = bright hollow ring; front plate = dead thud (it teaches the weak side).
- **Death:** **have** `knocker_death_v2`.
- **Build:** logged fs-knk-01..12.

### Old Knocker
- **Far idle:** the same knock, 6-8 semitones lower, slower, with the stone bowl ringing after it.
- **Tell:** three knocks over **1.4 s** (new render, not a pitched copy), a bigger scrape before.
- **Hit:** deeper ring with loose patch plates rattling. **Death:** the Knocker fall, longer, plates shedding one by one, one last weak knock.
- **Build:** fs-knk set pitched down + record loose sheet plates on a frame.

### Founder (Titan)
- **Far idle:** lying low: only a slow slosh inside a "slag heap" and ice cracking. Standing: furnace roar and four huge leg joints.
- **Tells:** stand-up = a long metal groan (3 s). Stomp = hydraulic climb ~1 s. **Slag spit 1.5 s** = gargle of molten metal rising to a lid blow. Bellows draw = a huge **inward** rush that drags the wind with it. Claw grab = chains snapping tight.
- **Hit:** shell = dead boom; leg intake = grille crunch and flame cough (a broken leg then drags audibly); belly = ringing bell with a roar.
- **Death:** it sways (long creaks), falls, crucible spills, a minute of hissing and pinging.
- **Build:** **have** the decided `seizer_death_v2` and the missing-beat engine (`render_seizer_places.py`) as the base; add record: a gas burner, thick liquid in a steel pot (pitched down), chain on a beam.

### Ladle (mini-Titan)
- **Far idle:** two heavy steps, a chain creak, one slosh as the crucible swings.
- **Tell (~1.2 s):** the chain ratchets back, the slosh climbs, then the pour.
- **Hit:** crucible = a clear gong with a splash; legs = knee clank. **Death:** crucible drops and tips, long sizzle on ice.
- **Build:** Founder liquid layers one octave up + record a hanging steel bucket and chain. **Its swing is what separates it from the Founder.**

### Tender (can't be fought)
- **Far idle:** one long boiler groan every 15-25 s, breathing with the hill; Siphon rattles trailing it.
- **Tell:** the **5 s ground shake**: sub swells, loose things around you rattle, ice cracks run, your lamp buzzes.
- **If it notices you:** all high sound drains away, your own steps go thin, then it passes.
- **Hit / death:** none. Shots on it make a tiny tick with no echo: that tells you to stop.
- **Under the lake ice:** the groan through water and ice, felt under the train.
- **Build:** record a large steel tank struck and bowed, a freezer-ice crack, pitched far down. Add a rattle at 100-200 Hz so laptop speakers still get it.

### The Witness (the watcher)
- **Far:** the sky tick: one enormous clock-like stroke, a sub tail, then the wind stops for a second. Heard rarely; never loops.
- **At the red line:** ticks come, and **the engine's beat is what they judge**: they drift toward your rhythm.
- **A thrown flyweight (a Fall):** a rising whirl, a whistle-free falling rush, then the strike.
- **Hit / death:** none.
- **Build:** record a big wrench dropped on a steel plate and a metronome, stretched; a weight swung on a rope for the whirl.

## 2. The final push (6 minutes)
**Fight mix, loudest priority first:** attack tells → the bonus tone's last 10 s → Whistles → engine → your gun → Swarf sheet → everything else. Factory bed ducked 8 dB, as today.

| What | How you hear it |
|---|---|
| **The bar** | No music and no counter. The **engine grows**: at each quarter of the bar a new deep layer joins (second pipe, then the ring line humming, then the whole bowl answering). Above the 100% mark the beat is steady and full; under it the beat **drags and thins**. A stroke every 10% lets you hear distance covered |
| **Siphons on the feed** | the face they're robbing starves: its side of the engine coughs, 3D from that face |
| **Bonus timer** | A **low pipe tone from the engine**, only in the last 10 s: starts around 150 Hz, climbs an octave, pulses faster (1 to 4 per second). Heard anywhere, panned toward the engine. It's deliberately low and smooth so it **never sounds like the Whistle**. A new rev answers it with a deep valve slam |
| **Multiplier slipping** | one dull gear drop per step, every 5 s, and the roar shrinks |
| **The red** | the heat sound from the Lab (hiss, ticks, warning knock) on top of the roar. **It follows heat, never the hidden limit**, so it gives nothing away |
| **Strain knock (a face)** | one face starts a heavy off-beat clank from its side; stops 5 s after you drop below step 3 |
| **Stall** | **The big hole.** Engine pitch falls to nothing in 0.3 s, factory dies, **only the enemies are left** (the panic), then the cold cough (**have** `eng_cold_cough`) |
| **Crank restart (8-12 s)** | your crank ratchet, close and dry; each good pull catches one more pulse; the ignition rumble (**have** `eng_ignite_rumble`) when it lives |
| **A face falls** | that face's share drops out of the engine voice: a gap you can locate |
| **First Hand cranks** | **your own crank rhythm and stalls from S1.3, played back** (the game saves the pull times), with its double tick. Quiet, under the roar |
| **4:30 the Ladle** | pit burst, then its swing; gets Titan priority |
| **~5:30 the crank stops** | no cue and no sting. It slows and is gone under the noise. You find out in the silence after the beam |
| **Last minute: the Knockers** | every Knocker you left alive strikes **on your engine's beat**, one blow per engine cycle (about every 1.5 s), from its own direction, far and dark, joining one at a time (max 6 voices). Timed to **arrive** on the beat (no sound-travel delay). None left alive = none heard. These are single blows, so they never read as a charge tell |
| **Overtime** | same bed; the strain knocks and Whistles carry the pressure, nothing new gets louder |
| **Bar full (F4-F5)** | waves freeze: all enemy sound **stops dead**. Only the engine on the red line and the sky tick, 10 s, each tick heavier. **Stop:** the engine eases down into a slow deep beat. **Push past:** 3 s of climb, nothing can stall, then flyweights tearing loose above |

## 3. The World Engine ending
| Beat | Sound |
|---|---|
| **Before E1** | half a second of suction: everything pulls inward |
| **E1 the beam (~15 s)** | the **loudest sound in the game**: sub slam, a tearing pillar of steam, the Smoke ring rolling outward. Then **true silence, 4 s**: no wind, no engine |
| **F6 the lamp (40 s)** | only cooling-iron pings and your coat. The crank is still. **No tick.** |
| **E2 the world answers** | a sub tremor. The first giant piston: a long rise, a pause, one fall. Then more from all sides, falling into one rhythm. N breathes in (huge inrush), E squeezes (rock and iron groan), S turns (a shaft grinding up to speed), W exhales (a long smoke roar) |
| **E3 the ground turns** | gear teeth meshing under your feet, a grind that **circles around you** at the speed of the turn |
| **E4 the pull-back** | the separate sounds merge into **one engine: your own Draft 1 beat, enormous and slow**. The Tender's groan walks into the intake; the Governor's flyweights spin up as a rising whirl |
| **E5 they kneel** | thousands of metal knees touching down in one long wave, near to far; every Knocker gives one last blow; the Hands' ticks stop. As the camera comes down, only your lever creaking under your hand, and a gap where one tick should be |
| **A1 after** | the world engine's stroke stays forever as a low bed (-24 dB), under the wind. Never silent again |
| **Governed vs overrun** | governed: strokes even. Overrun: faster, ragged, with metal screaming at the top |

No triumph music, no choir, no bright chord. If music is wanted at all, that's the director's call.

## 4. The 10 sounds to prototype first
| # | Prototype | Why first |
|---|---|---|
| 1 | Bonus tone (last 10 s) against a fight bed | the whole push depends on hearing it while shooting |
| 2 | Whistle call and death, with the Swarf scatter | priority target; must not be confused with #1 |
| 3 | Swarf: rising rattle, one-sheet mass, bite | the horde, and the performance risk |
| 4 | Stall → silence → crank restart → catch | the harshest moment; mostly built from files we have |
| 5 | The engine bed over the bar: quarters, drag under 100%, face lost | proves the mix can carry progress without UI |
| 6 | Knocker far knocks → stop → scrape → three knocks | the dread-to-panic test in one clip; mostly done |
| 7 | Old Knocker far knock + the last-minute Knockers on the beat | needs a shared beat clock; test early |
| 8 | Founder: far slosh, stand-up groan, slag spit tell | the first Titan moment |
| 9 | The sky tick (and the 10 s red-line window) | cheap, and it's the game's strangest sound |
| 10 | Beam → silence → first piston | sells the ending in 30 seconds |

**After those:** Stoker, Ladle, Tender, Hand, Kindler idle and cling, Siphon tell head. Curfews, Porters and Mutes aren't covered here.

## 5. Open (needs the Lead or others)
- **Headroom:** the locked rule says ignition is the one loud moment, and the ending says the beam is the loudest sound. Proposal: the beam may pass ignition by 3 dB, once; the push bed is mixed ~4 dB lower so it has room.
- **Knocker tell:** Systems 1 s vs the locked 0.6 s clip (split proposed above). Old Knocker 1.4 s needs the same yes.
- **New tell lengths** (Siphon 0.4 s, Stoker 1.2 s, Ladle 1.2 s) and **all hearing ranges** are Sound's first guesses; Systems owns the numbers.
- **Coder:** the engine needs a beat clock others can follow (Knockers, face dropouts), a saved list of S1.3 crank pull times, and a per-face part of the engine voice. Not costed.
- **Records:** about 20 small metal recordings to make or pick (CC0, logged before use).
