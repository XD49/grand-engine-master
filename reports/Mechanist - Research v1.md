# Mechanist: Research v1 (phase 1)

Grand Mechanist, 2026-12-01. Phase 1 research, gathered in one place. Three parts:
- **A. Real engines:** facts for engine truth.
- **B. Naming sources:** what's taken, what to borrow.
- **C. Inventory:** every name and piece of lore already in the project.

Section D lists what this changes in my drafts and the decisions for the director.

Sources are linked inline. Facts marked ~ are approximate.

---

## A. Real engines

### A1. The relic in real numbers
- **Geometry:** rod 1.6 m ÷ crank radius 0.5 m = 3.2. Real engines are 3 to 4, so the geometry is plausible. Stroke 1 m.
- **Speed:** mean piston speed = rpm ÷ 30 (m/s) for a 1 m stroke.
  - Big marine engines run at ~8.5 m/s. Road engines peak at ~20 to 25 m/s.
  - **A believable band for the relic:** idle 40 to 80 rpm, cruise 150 to 250, redline ~300 to 400, mechanical death ~600 to 750 rpm.
- **Size:** if bore = stroke = 1 m, each cylinder is ~785 L, one arm ~3,140 L, all 16 cylinders ~12,600 L.
- **The real giant:** the Wärtsilä RT-flex96C has a 0.96 m bore, a 2.5 m stroke, runs at 102 rpm, makes ~80 MW, is ~27 m long and ~2,300 t, with a ~300 t crank. So our relic is huge, but not past what humans have built. ([Wikipedia](https://en.wikipedia.org/wiki/W%C3%A4rtsil%C3%A4-Sulzer_RTA96-C))

### A2. Straight-4 truth
- **Crank and firing order:** a flat crank (0/180/180/0) fires every 180°. 1-3-4-2 is the near-universal order; 1-2-4-3 is the other valid one. Our code is right: each cylinder fires once every 720°.
- **Secondary vibration:** the rod's angle makes pistons move faster at the top than at the bottom. The four-cylinder layout cancels the main shaking but leaves a vertical shake at **twice crank speed**. That is the classic four-cylinder buzz.
  - Real fix: twin **Lanchester balance shafts** turning at 2× speed (1907). A lore-ready part: "the twin counter-wheels". ([Wikipedia](https://en.wikipedia.org/wiki/Balance_shaft))
- **Four arms, one sound:** how the four arms are phased is a sound lever.
  - Firings spread 45° apart (720 ÷ 16) sound like one smooth 16-cylinder.
  - All four in sync sound like one giant four-cylinder hitting 4× harder.

### A3. Starting by hand: real practice is a ready-made rhythm mechanic
- **Grip:** thumb on the same side as the fingers, pull **up** (8 o'clock to 12), never push down.
- **Kickback:** when the charge fires before the top, the handle snaps back. That broke wrists so often it has a medical name: **chauffeur's fracture** (1904). ([Wikipedia](https://en.wikipedia.org/wiki/Chauffeur%27s_fracture))
- **Spark retard lever:** retard the spark before cranking so the engine can't kick; advance it once running.
- **Choke and priming:** too much choke floods the engine.
- **Compression release (decompressor):** spin the engine with the valves held open, then **drop it** to bring compression back, and the flywheel's momentum carries it through the first firing.
  - The perfect skill beat for rhythm cranking: build speed, then snap compression on at the peak.
- **Hit-and-miss engines (1890 to 1930s):**
  - Huge flywheels on a slow cylinder. A governor skips firings when the engine is fast enough.
  - The rhythm is "bang… whoosh whoosh whoosh… bang". That is a ready-made **idle look and sound**.
  - Started by rolling the flywheel by its spokes.
  - ([Wikipedia](https://en.wikipedia.org/wiki/Hit-and-miss_engine))
- **Hot-bulb engines:**
  - Starting: heat a bulb with a blowlamp for 10 to 15 min until dull red, then rock the flywheel against compression and throw it over.
  - **They really stall if they idle too long, because the bulb cools.** That makes our "idle sides stall" rule true.
  - Some could be bounced into running backwards.
  - ([Wikipedia](https://en.wikipedia.org/wiki/Hot-bulb_engine))
- **A real starter ladder** (each step existed):
  1. **Hand crank or barring bar.** Big engines have a **barring/turning gear** on the flywheel rim, at the outer end where our player stands.
  2. **Cartridge (Coffman) starter:** a blank cartridge fires and spins the engine once. One shell per try; a flooded engine wastes shells. Used on Spitfires and tanks. ([Wikipedia](https://en.wikipedia.org/wiki/Coffman_engine_starter))
  3. **Pony engine:** a small hand-started engine spins up the big one, as on Caterpillar tractors. ([Wikipedia](https://en.wikipedia.org/wiki/Pony_engine))
  4. **Inertia starter:** crank a flywheel up to a rising whine, then pull "engage". Aircraft radials. ([Wikipedia](https://en.wikipedia.org/wiki/Inertia_starter))
  5. **Air start:** air bottles at 25 to 30 bar, released into the cylinders in firing order. The rules ask for ~12 starts' worth of air. Before starting, a **"blow-through"** shoots mist jets from every cylinder's cock. ([Wikipedia](https://en.wikipedia.org/wiki/Air-start_system))

### A4. Gears
- **Sawtooth:** an upshift drops the revs by the gear ratio, and the drops get smaller in higher gears. This should be visible on our rev dial.
- **Crash box (no synchros):** a mistimed shift **grinds**. It's an honest, audible miss.
- **Double-clutch and rev-matching:** blip the throttle to match the next gear. Truckers "float-shift" by ear with no clutch. That's skill expression for our shift.
- **Lugging vs over-revving:**
  - **Lugging:** a high gear at low revs shudders, knocks and smokes black.
  - **Over-revving:** a low gear past the limit causes valve float and bent valves. A "money shift" (a wrong downshift at speed) is instant ruin.
- **Power take-off (PTO):** the real name for an engine's output shaft that drives other machines. Tractors use standard 540 and 1,000 rpm. This is exactly how the relic powers the factory. ([Wikipedia](https://en.wikipedia.org/wiki/Power_take-off))

### A5. How engines die (a ready meltdown ladder, all real)
| Stage | Cause | Look / sound |
|---|---|---|
| Knock / ping | fuel lights itself ahead of the flame | metallic "marbles in a can" under load |
| Pre-ignition | a glowing hot spot lights the charge early, and gets worse every cycle | quiet, then a hole melted through the piston |
| Valve float | over-rev; the springs can't keep up | clatter, power falls off, the engine "hits a wall" |
| Rod knock | a worn rod bearing | deep knock in time with revs, loudest off throttle |
| Thrown rod | the rod bolt snaps | one bang, a dead stop, smoke, and a **window in the block** you can see the crank through |
| Seizure | heat or no oil; the piston welds to the bore | dead stop, may lock solid |
| Hydrolock | liquid in a cylinder | "clunk", dead stop, bent rod |
| **Runaway** | the engine drinks its own oil or gas and races past redline; cutting fuel does nothing | screams, black smoke; the only cure is to **block the air intake** ([Wikipedia](https://en.wikipedia.org/wiki/Diesel_engine_runaway)) |
| **Crankcase explosion** (marine) | a hot spot ignites oil mist | white mist warning, relief doors burst, then a **second, bigger blast** as air rushes back in. Rule: never open the case while it's hot. ([marinediesels.info](https://marinediesels.info/2_stroke_engine_parts/Other_info/Crankcase_Explosions.htm)) |

- **Smoke colour is a diagnosis:** black = too rich or overloaded, blue = burning oil, white = water.
- **Design hooks:**
  - **Runaway** is a meltdown variant where the player must "choke the beast".
  - **Crankcase explosion** is a two-stage meltdown: mist warning, door blast, then the big one.

### A6. Fire and heat colours
- **When exhaust flame appears:** the exhaust valve opens ~40 to 60° **before the bottom** of the power stroke, i.e. ~120 to 140° after firing. The gas is still at ~700 to 1,000 °C. Visible flame needs short open pipes, a rich mixture, late timing, and darkness. Examples: dragsters, WWII aircraft at night.
- **Flames walk the firing order:** in the relic, the flames should visibly hop 1 → 3 → 4 → 2 along each arm.
- **Fire from the top stacks:** if the tall top stacks are **intake** trumpets, real fire there is a **backfire** (from a lean mixture or bad timing). A "stand-off" fuel mist can hover above them.
- **Flame colour:** blue = clean or lean, yellow-orange = rich and sooty, near-invisible = methanol or hydrogen, yellow-white = nitro.
- **Temper colours** (permanent bands on bright steel): pale straw 200 °C, straw 220, gold-brown 240 to 260, purple 270 to 285, blue 300, grey 330+. They suit a "this arm ran hot" mark that stays. ([Wikipedia](https://en.wikipedia.org/wiki/Tempering_(metallurgy)))
- **Glow colours** (in the dark): faint red ~500 °C, dull red ~600, cherry ~725, bright cherry ~825, orange ~950, yellow ~1,150, white 1,300+, melt ~1,400 to 1,500. Turbo manifolds really do glow cherry under full load. ([Wikipedia](https://en.wikipedia.org/wiki/Red_heat))

### A7. Sound (hand to the Sound Designer)
- **Firing frequency:** 4-stroke = rpm ÷ 60 × cylinders ÷ 2.
  - One arm at 60 rpm = 2 Hz; at 300 rpm = 10 Hz. All 16 cylinders at 300 rpm = 40 Hz.
- **The best "big engine" cue:** below ~20 Hz the ear hears **separate beats**. So the relic should thump at idle and only fuse into a drone at high revs.
- **What makes it sound heavy:** low pulse rate, long decay, slowed mechanical clacks (tappets), the flywheel's whoosh between beats, structure rumble, and reverb.
  - Pitching a small engine down sounds fake. Layer real slow engines (hit-and-miss, Lister, marine) instead.
- **Straight-4 vs V8:** a straight-4 is an even, buzzy rasp; a cross-plane V8 has the lopey burble.

### A8. Engine-room words (a name mine)
- **Ranks (merchant ships):** Chief, Second, Third and Fourth Engineer; donkeyman; motorman; oiler / greaser; wiper (lowest, cleans); fireman / stoker; trimmer; "the black gang". Navy: Engine Room Artificer. Railway: hostler, roundhouse.
- **Orders (engine order telegraph):** Stand By, Dead Slow, Slow, Half, Full, Stop, **Finished With Engines**.
- **Old jargon:** hunting (governor surging), racing, running on, light off, catch, missing, bark (exhaust note), duty (Watt's efficiency measure).
- **Parts with old flavour:**
  - **Valves and gear:** flyball governor, magneto (with an impulse "clack" at cranking speed), hot tube, tappet, crosshead, stuffing box, gudgeon pin, big end, journal, web.
  - **Flywheel, starting and venting:** ring gear, barring gear, indicator cock, relief door, petcock, priming cup, decompressor.
  - **Drive train:** layshaft, line shaft, dog clutch.

---

## B. Naming sources

### B1. Collision alerts: names to change or limit
| Name | Problem | Verdict |
|---|---|---|
| **Mechanist** (our role name) | Thief II's machine-worship sect "the Mechanists"; also a Fallout 4 villain | Internal role name: harmless. **Never use it in the game.** |
| **Prime Mover** (my style A god) | Two game titles (2018 Steam puzzle, 1993 Amiga); Aristotle's term | OK as a lore phrase, **not as the god's main name** |
| **Sparkfather** (style B) | Spark-as-soul is Transformers (Spark, AllSpark, Primus); "-father" echoes Allfather | **Drop** |
| **Redline** (as the edge zone) | Several game titles, an anime film, an oil brand | Keep as the gauge word, **not a place name** |
| **Engine God** | 40k calls its Titans "God-Engines"; 40k also has "Enginseer" | Fine as our design phrase; never "God-Engine" word order |
| **Governor** | The Walking Dead villain | Fine as a part and a guardian name |
| **Siphon** | Syphon Filter (spelled with a y) | Fine |
| **Grand Engine** | no game found (only a hobby code engine) | Fine |

### B2. Taken vocabulary to steer clear of
- **Warhammer 40k (Adeptus Mechanicus):**
  - Words: Omnissiah, Machine God, Machine Spirit, Motive Force, Tech-Priest, Magos, Enginseer, Forge World, Litany of Ignition, Rite of Activation, sacred unguents, Cog Mechanicum.
  - **The style itself is taken:** Latin or High-Gothic liturgy read to machines, incense and oils.
  - Our way out: **plain workshop English**, no Latin.
- **Mad Max:** V8 worship, Valhalla, "shiny and chrome", "witness me", War Boys.
- **Transformers:** Spark (as a soul), AllSpark, Primus, Prime, Matrix.
- **Thief:** the Builder, Hammerites, Mechanists, Soulforge.
- **Horizon:** the beast-plus-body-part pattern (Thunderjaw, Sawtooth, Snapmaw); also HEPHAESTUS and Cauldron.
- **Dark Souls:** Kindling, Bonfire, Lord of Cinder, Age of Fire, Ember. Use cinder, ember and kindle as plain words only, **never with "Lord" or "Age of"**.
- **Others:**
  - Frostpunk: the Generator, Steam Core.
  - Gears of War: COG, Imulsion.
  - Destiny: Engram (a hidden loot-box word; don't copy that trick).
  - Fallen London: "Mr Iron"-style names.
  - Factorio: Vulcanus.
  - Mortal Engines: Traction, the Engineers' Guild.
  - Cyberpunk: chrome, Relic.
  - Thomas the Tank Engine: steam engines with faces (a tone risk).
- **Crowded indie machine-god space:** Heart of the Machine, Apotheosis Engine, Temple of the Machine God, Engine Eternal.
- **Real gods** (structure only, never names):
  - **Smiths:** Hephaestus, Ptah (creates by word), Wayland (the crippled captive smith), Goibniu (a craft triad).
  - **The best analogue for our hidden casino:** Ilmarinen's **Sampo**, a mill that grinds out endless wealth. It was stolen and broken, and its shards bring luck. Never say "Sampo".
  - **Cargo cults:** rituals that copy machine operation without understanding it.
  - **Don't use names of living religions** (e.g. Ogun).

### B3. Structures we can borrow
- **Kennings:** a base word plus a modifier, e.g. "whale-road" for the sea. They can be compounds or "X's Y", and can nest.
  - Engine examples: bearing-blood (oil), fire-tooth (spark plug), the bent bone (crank), the god's silence (a stall).
- **Epithets:** Odin has 150+ names: by function, body, deed and disguise.
  - **An original hook: the god's name changes with the revs.** It has an idle name, a redline name and a stalled name.
- **Liturgy:**
  - Litanies are call and response. The **engine telegraph orders** are a ready English litany ("Stand by… Full ahead… Finished with engines").
  - Canonical hours can map to strokes. Patron days can map to parts.
- **Ranks:**
  - Guilds: apprentice → journeyman → master, made master by a "masterpiece".
  - Monasteries: novice, cellarer (stores), sacristan (holy objects), precentor (chant).
  - "Grand Engine Master" echoes the Masons' "Grand Master". That's fine and evocative; avoid "Great Architect", "Worshipful" and "Lodge".
- **Foundry myth seed:** "pig iron" comes from the casting bed looking like **a sow suckling piglets**. That's an origin myth ready to use.
- **"Duty":** Watt's word for an engine's efficiency (work per bushel of coal). It's the perfect hidden word for return-to-player %.

### B4. Mechanic slang for monsters and factions
- **Symptoms:** knock, ping, tick, slap, float, misfire, backfire, blow-by, flood, hunting, judder, shimmy, death wobble.
- **Catastrophes:** grenaded, lunched, threw a rod, spun a bearing, cooked, "ventilated the block", limp mode.
- **Folk spirits:** knockers (Cornish mine spirits; real folklore, fine, but not "Tommyknockers"), tin worm (rust).
- **Avoid:** gremlins (the films), "ghost in the machine" (Ghost in the Shell).
- **Faction seeds:** Limiters (a church of restraint), Freewheelers, Redliners (as a group of people, not a place).

### B5. How others name things (style lessons)
- **Factorio:** plain functional nouns, tiers shown by colour. → Our factory layer.
- **Helldivers 2:** one strict template for call-ins ("Orbital Precision Strike"). → **One template per category.**
- **Dark Souls:** melancholy two-word places, and lore hidden in item text.
- **Hollow Knight:** fused compound place names (Hallownest, Deepnest), short god titles. → Kenning-style places.
- **Rules of thumb:**
  - Core nouns 1 to 2 syllables; lore names 3 to 4; every god or boss gets a short name.
  - Distinct sounds within one UI list.
  - Search Steam, MobyGames and the US trademark database before locking any title-level name.

---

## C. Inventory: what's already in the project

Full lists are in the files named here. Highlights only.

### C1. Where names live
- **Tech tree board:** `studio-board/tech-tree.html`
  - 71 techs: the 67 plus a 4-tech starter branch (`TT_SEED_TECHS`).
  - 38 items (`TT_SEED_ITEMS`).
  - Tiers (`TT_TIERS`), threats (`TT_THREAT`), keys (`KEYC`), branches (`BR`).
- **In the game:** 26 techs in `GrandEngine/Assets/_Game/Resources/Data/techs.csv`, with a fallback copy in `Scripts/Progress.cs`. Tiers in `tiers.csv`.
- **Other code with names:**
  - `GameState.cs`: buildings, upgrades, shift grades, ores.
  - `Combo.cs`: combos and fire tiers.
  - `EngineTree.cs`: run tree, relics.
  - `Shift.cs`: omens, stage gifts.
  - `Fight.cs`, `Gleaner.cs`: enemies, breach.
  - `Surges.cs`, `Hud*.cs`, `EngineCore.cs:573`: burn banners.
  - `Deposit.cs`, `Engineer.cs`, `Builder.cs`, `StrikeCall.cs`.

### C2. Names already in use that fit the engine rule well
- **Shift grades:** SHORT / CLEAN / PERFECT / OVER-REV.
- **Fire tiers:** HEATING UP, ON FIRE, BLAZING, WHITE HEAT. White heat is a real glow colour.
- **Run tree:** FORGE / FURNACE / HEART. Nodes: Deep hopper, Quick crucible, Banked coals, White heat, Wide throat, Second wind, Ember trap, Thick walls, Blast baffles, Cool head.
- **Relics:** Pilot flame, Old bearings, Maker's mark, White core.
- **Burn results:** SHIPPED, REDLINE, FLAMED OUT, MELTDOWN, BLACKOUT, VENT, black box.
- **Seal rites, the four throats, Vigil wards, the Awakening rite, Engine tolerance, Charge sockets, Restart governor.**

### C3. Names that break the engine rule (rename candidates)
- **Enemies:** Gleaner, Brute, Flyer, Den champion, Dark Tide.
- **Places:** the Dark, dens. **Mode:** Diver.
- **Resources:** Quickgold, Aurite, Gilt; lens / charm / sun keys; Speed and Productivity **charms**; Optics.
- **Omens:** Blood Moon, Pact of Ash. Not engine words, but they fit the omen voice.
- **Prototype board names:** Cursed vein, lodestones.

### C4. Casino words found in player text (to fix in the rename pass)
- **"payouts"** in the Blood Moon omen (`Shift.cs:35`).
- **"pays"** in `Shift.cs:34`, `HudBurn.cs:290` ("IN THE RED: pays x2") and `HudWindows.cs:210` ("more pay").
- **Card language:** "cards", "in your hand", "Click a card" in `HudBurn.cs`, `Hud.cs`, `HudBuilding.cs`, `Engineer.cs` and `HudWindows.cs`.
- **"odds"** on screen in `HudBuilding.cs:194`.
- **Board:** "spin" in `studio.html` (crank sense; borderline); "Lucky ore" and "luck" in the design-studio pages.
- **No jackpot, spin, bet, chips, pot or casino** found in C# strings.

### C5. Lore already written by others (to fold into the Lore Bible)
- **Brainstorm - urgency and end goal:**
  - Grand Ignition.
  - The old civilisation's mistake: the true ending vs the greed ending.
  - Relight the dead continent.
  - Craters as the old stake.
  - The engineer as an echo printed by the relic.
  - Omens. Restoration wakes guardians.
- **Design - progression and tech tree; Design - fight progression:** the Awakening, the four throats, the Vigil, the Dark Tide on four fronts, Dark shards, dens and champions, beacons calling the Dark.
- **Design - enemy concepts:**
  - **Slagborn:** your waste walks.
  - **Cinder moths:** drawn to the only light on a dead land.
  - **Echoes:** copies of the old workers; "the engine remembers".
- **Design - v6 exploration:** a meltdown pays a "black box" because the Ancients learned by blowing up; the Ancient ore trait; the Lab as the Archive.
- **Art - Style Guide v0 (Art Director):**
  - The plus sign is the holy sign; 1-3-4-2 dots; a four-stroke glyph.
  - Circles mean the god, boxes the player, spikes the enemies. Bore temples.
- **Sound - sound list v0 and direction options (Sound Designer):**
  - Crank = worship, chuff = the god's first breath, stall = the god falls silent, perfect shift = the god roars.
  - "The god is the instrument." Descendants sing to the god.

---

## D. What this changes, and the decisions for the director

### D1. Corrections to my own drafts (done in this pass)
- **Lexicon:**
  - Dropped **Sparkfather**. Prime Mover is now a lore phrase only. Redline is a gauge word, not a place.
  - Added: no Latin (that's 40k's style), never "Mechanist" in the game, one name template per category, and a collision check before locking.
- **Accuracy note:**
  - Corrected flame timing (~120 to 140° after firing).
  - Added the relic rpm band, the balance-shaft vibration, the decompressor and the real starter ladder.

### D2. Ideas the research hands us (options for ideation, nothing decided)
1. **Crank skill = decompressor drop.** Spin up with compression off, snap it on at the peak. Off-beat cranking = **kickback**.
2. **A starter ladder where every step is real:** hand crank / barring bar → cartridge starter (one shell per try) → pony engine → inertia starter (wind-up whine, "engage") → air start (bottles hold ~12 starts).
3. **A meltdown ladder where every stage is real:** ping → valve float → rod knock → thrown rod or **runaway** ("choke the beast"). The worst case is the two-stage crankcase blast, with a white-mist warning.
4. **Heat you can read:** temper colours that stay on the stacks as a record of how hard that arm has been run; glow climbing dull red → cherry → orange → white; smoke colour tells the fault.
5. **The god's name changes with revs** (idle name, redline name, silent name).
6. **The Sampo pattern** as the hidden-casino myth: the Ancients' engine ground out endless wealth; shards of it still bring luck (Surges).
7. **Engine telegraph orders as the litany;** "Finished With Engines" as the funeral rite.
8. **"Duty"** as the hidden word for return-to-player.
9. **Real lore for the relic's stall rule:** hot-bulb engines go cold and die when they idle.

### D3. Decisions waiting for the director (unchanged from before, now with research)
1. **Naming style:** recommended A (plain holy nouns) for player-facing names + B (compounds) for the Ancients. The god's main name needs new options, because Prime Mover and Sparkfather are both out.
2. **Renames:**
   - Gleaner → Siphon (fine).
   - Quickgold → Crude / Ichor.
   - Diver → Driver.
   - **the Dark → not Redline;** new options needed, e.g. the Cold, the Stall, the Dead Plates.
3. **Fire stacks:** exhaust or intake in the director's model?
4. **Casino leaks to fix in the rename pass:** "pays / payouts", card language, "odds".
