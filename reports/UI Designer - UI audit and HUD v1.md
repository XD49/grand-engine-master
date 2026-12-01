# UI Designer: UI audit and HUD v1

UI Designer, 2026-12-02. Status: **draft for a board card** (nothing here is locked). Read only: `Hud.cs`, `HudBurn.cs`, `HudFight.cs`, `HudBuilding.cs`, `HudSurges.cs`, `HudTree.cs`, `HudWindows.cs`, `Tutorial.cs`, `Layout.cs`, and every `Flash?.Invoke` call. Playtest 1 notes: `Playtest 1 - director 2026-12-01.md`.

**Pictures** (`reports/board/img/`):
| File | What it shows |
|---|---|
| `UI Designer - UI audit today.png` | Today's idle screen with all 18 pieces numbered and colour-coded keep / move / debug / drop |
| `UI Designer - HUD v1 build mode.png` | Build mode (iso): four corners, centre clear, the trays in the world |
| `UI Designer - HUD v1 burn at the Pulpit.png` | The burn at the Stroke Pulpit: one rev instrument at the bottom |
| `UI Designer - HUD v1 fight mode.png` | Fight mode (third person): almost empty |
| `UI Designer - Blow-by warning beats.png` | The raid warning in three beats, no text |
| `UI Designer - Text hierarchy v1.png` | Levels 0–4 + debug: size, weight, colour, how long it stays |
| `UI Designer - Moments list v1.png` | 19 moments, S / M / L / XL, what the screen does, shake and flash |
| `UI Designer - HUD v1 layout options.png` | The card's three options for where the build HUD lives |

Mockup sources (re-render any picture): `tools/ui-mockups/*.py` (Python + headless Edge; `python build.py` etc. from that folder).

---

## 1. The audit: every element on screen today

**Headline:** one idle screen shows 18 pieces, nearly all always on, with dozens of numbers. Five places in the middle of the screen can show text at the same time (hint, flash, pop, hand prompt, tutorial hint). The director's "too much information" is right: a new player can't find the one line that matters.

Verdict key: **keep** = stays, reworked into HUD v1 · **move** = to a window, the world, or another spot · **debug** = behind the F12 toggle · **drop** = gone.

### 1a. Build mode (iso), always on
| # | Element (file) | Shows | When | Problem | Verdict |
|---|---|---|---|---|---|
| 1 | Top-left panel title (`Hud.cs:100–102`) | ENGINE STAGE n + Integrity bar "(meltdowns, bites crack it)" | always | an explanation inside the HUD; integrity matters only in a fight | **move**: stage → engine cluster; integrity → fight mini-gauge; number → debug |
| 2 | Stage goal (`Hud.cs:107–108`) | "Wake the next stage: smelt 2,000 score 0" + bar | always | mixes "smelt" and "score"; two words for one number | **keep**: "Wake the next stage 1,240 / 2,000 bars" in the engine cluster |
| 3 | Omen line (`Hud.cs:110`) | omen name + text | always | a sentence that never changes the player's next move | **debug** (show as an M moment when an omen lands) |
| 4 | Status line (`Hud.cs:118`) | Power x, field m, Embers, Charges, Carry, BLACKOUT | always | 5 things in one line; "field 23m" is a dev number | **move**: carry keeps; power only when <100% or blackout; embers → inventory; field → debug |
| 4b | Research line (`Hud.cs:119–120`) | researching x %, s left, queue | while researching | fine, but in the busiest panel | **keep** as a level 3 line under the objective |
| 4c | Combo arm + racks (`Hud.cs:113–115`) | arm status, "cards ready" | Combos on | "cards" reads as a card game | **move** to the engine window; word to the GM |
| 5 | Objective line (`Tutorial.cs:304–313`) | one step + counter | tutorial | good, but it sits *under* a busy panel, and wraps to 2 lines | **keep**: top-left, first thing read (level 1) |
| 6 | Engine panel title (`Hud.cs:126–127`) | coal n/12, ore n/24 + fill bar | always | fine data, hidden as text; the trays will show it in the world | **keep** as the three tray rows |
| 7 | Factory line + hopper line (`Hud.cs:128,130`) | value/min (best), yield x, variety x | always | balance numbers, not decisions | **debug** |
| 7b | Charges socketed (`Hud.cs:129`) | sockets, x mult, blast m | if charges | dev detail | **move** to the engine window |
| 8 | Bar tray (`Hud.cs:131`) | n/40, "FULL: no ore goes in" | always | the most important warning is in small grey text | **keep**: tray row turns amber + a FULL stamp on the tray in the world |
| 9 | Milestones (`Hud.cs:132`) | Fe x1 0/100, Cu..., Au... | always | a table nobody reads mid-play | **debug**; the milestone itself is an L moment |
| 10 | Queue text (`Hud.cs:133`) | "Cold. Load coal + ore, ignite and ship..." | always | a 2-line instruction; and it never says **how long until the engine is cold**, which is what Playtest 1 missed most (notes A1–A2: "10 seconds?") | **drop**; replaced by the engine gauge "0:42 until cold" |
| 11 | XP strip (`HudTree.cs:31`) | Engine lv, XP, points, G | always | a second progress bar next to the stage bar | **move** to the engine tree (G); level-up stays an L moment |
| 12 | Floor strip (`HudSurges.cs:14`) | "Surge 1 in 300 hits 0 SWELL 25 spills" | always | odds on screen read like a slot meter; the hidden-casino rule says keep these off the HUD | **debug**; honest odds stay in the drill window (level 4) |
| 13 | Fight strip (`HudFight.cs:21–30`) | Noise n, raid state, Power Stroke, sides open, pry bars | always | the raid meter as a number turns raids into a timer | **move**: Noise = faint outer ring on the engine gauge, no number; sides / pry bar → objective line and tech |
| 14 | Layout test tag (`Layout.cs:370`) | "Layout test: ... (F11 ore)" | always | a dev tag in the middle of the screen | **debug** |
| 15 | Quickbar + help line (`HudWindows.cs:278–302`) | 10 slots, text names, a help sentence | not in burn or fight | slots show words, not icons; the help line repeats the controls line | **keep** bar with icons; **drop** help line |
| 16 | Hand prompt `en.Hint` (`Hud.cs:149`, `Engineer.cs:307–325`) | "Hold E: ..." | near something | good idea; some are 2 sentences long | **keep** as the one prompt (level 2b), max 8 words |
| 17 | Controls line (`Hud.cs:151–156`) | every key for the mode | always | 10 keys always on; still lists SPACE in a burn (Playtest 1 B5) | **drop**; key caps live in prompts; a full list on F1 |
| 18 | Pile labels (`HudSurges.cs:19`) | count over each spill | while a spill exists | fine | **keep** (world, small) |

### 1b. Build mode, sometimes
| Element | Shows | Verdict |
|---|---|---|
| Build line (`Hud.cs:146`) "BUILD: Belt facing N  status" | the item in hand, facing | **move**: a small label at the ghost (count + R rotate) |
| Ruin hover hint (`Hud.cs:145`) | ruin text | **keep** as the prompt slot |
| Mining bar, ship-hold bar (`Hud.cs:148,150`) | progress | **keep**, drawn as a ring at the prompt |
| Hover tips: splitter, forge, assembler (`Hud.cs:159–173`) | info at the cursor | **keep** as level 4 tooltips, after 0.35 s |
| Pop (`Hud.cs:175–183`): milestone, combo, STREAK BROKEN | big word + sub line | **keep** as moments (see list) |
| Flash (`Hud.cs:185–190`): ~30 messages | 44 px centre text | **split**: short rewards → level 0 moments; teaching sentences ("BELTS CAN'T FEED MACHINES: PUT AN INSERTER BETWEEN", "THE ENGINE LEARNS THE POWER STROKE: in Fight mode hold Q...") → hints; dev notices → debug |
| Black box (`Hud.cs:227–268`) | heat graph, formula, pushes, embers | **move**: a 3-line ship card (bars, ratio, best push) for 2 s; the graph → debug or an "engine log" window |
| Modals: Omen offer, THE ENGINE WAKES, THE ENGINE GOES DARK (`Hud.cs:197–222`) | choices | **keep**; restyle later (menus job) |
| Craft queue (`HudWindows.cs:261`) | queue | **keep**, small, under the hotbar's right end |
| Windows: TAB inventory + crafting, T tech, recipe book, building windows, G engine tree, F9 note | panels | **keep**; restyle later (menus job). The drill window keeps the honest odds |

### 1c. The burn (engine running, `HudBurn.cs`)
| Element | Verdict |
|---|---|
| Panel at the top centre, 720 px wide: 4 readouts (Multiplier, Forges if shipped now, streak, Coal left) | **move** to a bottom instrument; keep 2 numbers big (ratio, bars if shipped) |
| Shift log tags | **keep** under the ratio |
| Heat dial + "IN THE RED: pays x2. How far can it go?" | **keep** as the rev dial (the same dial as on the Pulpit); the sentence → a one-time hint |
| Rev gauge track | **merge** into the dial: orange window, gold core, red zone |
| Fuel line (combo gems), arm status | **move** to a slim feed row only when Combos are on |
| Hand of cards (up to 10) | **move**: a feed row of max 6 slots; word "cards" to the GM |
| Combo codex | **move** to the engine window |
| Fire tier edge glow and particles | **keep** (it works) |
| Controls inside the panel | **keep** only for the first 3 burns |

### 1d. Fight mode (`HudFight.cs`)
| Element | Problem | Verdict |
|---|---|---|
| Breach banner "BREACH wave 1/3, 12 left, stay up!" | **breaks the locked "no wave text" rule** | **change**: objective line "Hold the east seal" + a 3-notch seal bar, no "wave" |
| Edge arrow BREACH / BREAK-IN (text in a box) | words where a symbol works | **keep** as a symbol at the edge |
| "!" + loot count over every raider | every enemy carries text; noisy in a swarm | **change**: marker only over thieves (amber diamond + count) |
| Off-screen Glowplug squares | good (Helldivers) | **keep** (diamonds, orange when pouncing) |
| Crosshair + hit marker | good | **keep**; add a kill X |
| Power Stroke gauge with a sentence | sentence every time | **keep** gauge; text first 3 times only |
| "HEALTH 82 carry 18" + bar | a number you don't act on | **keep** bar in segments, no number |
| Hurt flash, low-health red edge | good | **keep** |
| Controls line in fight | 8 keys | **drop** |
| **Missing:** ammo, dash cooldown, Blow-by warning, engine-under-attack | | **add** (ammo only if Systems adds it) |

### 1e. Debug and test tools
Layout test tag, `SoundSet` and `RelicPreview` OnGUI, F9 playtest note, F11 ore: all **debug** (F9 can stay on in playtest builds).

### 1f. Words that break the casino rule or the Lexicon (for the GM)
"Multiplier" (Lexicon proposes **ratio**), "cards" / "Click cards" (a card game), "score", "streak" (Lexicon proposes **rhythm**), "Surge 1 in 300" shown as a live meter, "BREACH wave 1/3". The mockups use *ratio* and *rhythm* as **draft** words; the GM decides.

---

## 2. HUD v1

### 2a. Build mode (iso), 6 pieces
1. **Objective line**, top left (level 1). Under it, research progress only while research runs (level 3).
2. **Engine gauge**, top right: the time until the engine goes cold, big ("0:42"). A faint outer ring is the Noise meter: no number.
3. **Trays + stage goal**, beside the gauge: fuel, ore, bars as three rows (2 intake + 1 output, to match Y1; Y2's extra plates add rows). Bars row amber + FULL when full; fuel row frost-blue when low. Then "Wake the next stage 1,240 / 2,000 bars".
4. **One prompt** with its key, bottom centre, then the **hotbar** with icons. A new unlock glows. The item name shows 1.5 s after you pick it.
5. **Carry** bottom left; **Power** only when below 100% or in a blackout.
6. **The world does the rest:** a FULL stamp on a full bar tray, a frost ring on a starving fuel tray, +N floats where bars land, the ghost label at the cursor.

### 2b. The burn at the Stroke Pulpit
F glides the camera in (as locked). The hotbar leaves. One instrument takes the bottom centre:
- **Rev dial**, the same face as the brass dial on the Pulpit: orange = shift window, gold = perfect, red = melt risk, firing-order dots 1-3-4-2 on the big ticks.
- **Shift lights** above it (7: green, amber, red), so you can shift without reading numbers.
- **Ratio** on the left (92 px), with the shift log and Rhythm under it. **Bars if you ship now** on the right (92 px). These are the only two numbers to act on.
- **Fuel** as segments + "dry in 6 s" under the dial. Keys Q / E / F for the first 3 burns only.
- The engine gauge turns ember and counts fuel down. Screen edges glow with the fire tier (today's effect).
- Cards, the combo table, the black box: off this screen (see 1c).
- Where the lever finally stands (L1 above vs the GM's L2 beside the bay) doesn't change this layout.

### 2c. Fight mode (third person)
Crosshair with hit and kill marks; health in segments + dash pips, bottom left; ammo (draft, only if Systems adds it) + Power Stroke charges as brass diamonds, bottom right; objective line dimmed to 55%; the engine mini-gauge top right **only while the engine is being bitten**; markers only on thieves and off-screen Glowplugs; the compass only during a Blow-by.

### 2d. The Blow-by warning (no text, locked rule)
Three beats: **far** (~40 s): the Noise ring is full and glows, a thin haze on the screen edge facing the bank; **near** (~15 s): the haze thickens, the compass shows the smudge in fight mode, and one prompt "H Take up arms"; **here**: raiders step out of the smoke, red diamonds over them and a red edge on that side. Timings are placeholders for Systems; the sound is Sound's.

### 2e. Switching modes
Build → fight (H): the hotbar slides down and fades (0.25 s), the tray rows fold into the gauge, the objective dims to 55%, the fight pieces slide in from the bottom corners. Fight → build: the reverse. Build → burn (F): the hotbar sinks, the instrument rises (0.35 s, with the camera glide). Nothing pops in without a fade.

### 2f. Debug mode (F12)
Everything marked **debug** above goes into one text block at the top left: 14 px mono, green on black, so it never looks like the game. On in team builds by default? **No**: off by default, the team presses F12. The Coder decides how (one `Hud.Debug` flag that the existing labels check is the cheapest).

---

## 3. Text hierarchy v1 (picture: `UI Designer - Text hierarchy v1.png`)
| Level | What | Size at 1080p | Weight, colour | How long |
|---|---|---|---|---|
| 0 | Moment word ("GUSHER!") | 96–120 px | condensed bold, white-heat #FFD98A, ember glow | 0.9–1.6 s; one at a time; max 2 words |
| 1 | Objective line | 30 px | semibold, bone #E6DDC8, brass mark | until done; done = gold tick + slide out 0.6 s |
| 2 | Numbers you act on | 28–40 px (92 px in a burn) | bold, even-width figures; bone / amber #D8A24A / red #E8553C | live; max 5 on screen |
| 2b | Prompt + key | 26 px | semibold + brass key cap | while you stand there; fades 0.3 s |
| 3 | Labels, states | 15 px caps or 18–20 px | medium, bone 70–80% | context only |
| 4 | Tooltips, windows | 17–18 px | regular, #C9CBD1 on a haze plate | hover 0.35 s, or in a window |
| debug | F12 block | 14 px mono | green on black | team only |

- Scale everything with screen height (as today, `Screen.height / 1080`), floor 16 px for the PC1 laptop.
- Hints: 1.5 s + 0.3 s per word, never under 3 s. One message per slot: a new one replaces the old.
- Wording: verb first, engine words, max 8 words above level 4, no sentences above level 4.
- Font: Bahnschrift is the stand-in. Art picks the final face and checks the colours (Style Guide: brass, bone, white-heat, haze).

## 4. Moments list v1 (picture: `UI Designer - Moments list v1.png`)
Four sizes. **S** many per minute: a tick, never words. **M** a few per minute: a level 2 word, a pop. **L** a few per burn: a level 0 word and a small flash. **XL** a few per hour: the screen belongs to it.

| Moment | Size | Screen | Shake (Kick) | Flash |
|---|---|---|---|---|
| Ore picked by hand | S | +1 off the player | 0.03 | — |
| Bars land on the tray | S | +N at the tray, merged 0.3 s; the stage number counts up | — | — |
| Building placed | S | ghost snaps solid, 1.1x pop | — | — |
| New item unlocked | M | slot glows and bounces in | — | slot glow |
| Clean shift | M | CLEAN, needle flash, ratio pops 1.15x | 0.12 | — |
| Perfect shift | M | PERFECT (gold), ring bursts on the dial | 0.2 | dial only |
| Drill twin strike | M | TWIN over the drill | 0.1 | — |
| Raider killed | M | kill X, burst | 0.05 | — |
| Objective done | M | gold tick, slide out, next slides in | — | — |
| Ship | L | bars fly from the dial to the stage number; the ratio shatters into sparks | 0.4 | ember edge 0.3 s |
| Drill SURGE | L | SURGE! over the drill, ore fountain | 0.5 | white-heat 15% |
| GUSHER! | L | GUSHER!, the pillar | 0.25 (fight cap) | white-heat 12% |
| Milestone | L | IRON x2, then a level 3 line | 0.25 | gold edge |
| Power Stroke lands | L | 60 ms hit-stop, beam, ring of kill marks | 0.6 | white-heat 25% |
| Deep Surge | XL | DEEP SURGE 120 px, 120 ms hit-stop, ore rain, the Swell pours in | 1.0 | white-heat 35% |
| The engine wakes a stage | XL | HUD fades, camera rises, THE ENGINE WAKES (2.5 s) | 1.2 | white-heat 40% |
| A side opens | XL | the side's rings light in firing order 1-3-4-2 | 0.8 | white-heat 30% |
| Flame-out, rhythm broken | loss S | small grey word, the gauge dims | 0.05 | — |
| Meltdown | loss XL | red edge, MELTDOWN, HUD flickers, blackout dim | 1.2 | red 30% |

Rules: one level 0 word at a time (bigger replaces smaller); in fight mode it sits at 25% height, never over the crosshair, and shake caps at 0.25; two XL moments within 3 s merge; settings get a shake slider and a flash slider. Systems owns which moments exist and their timing; Art the world effects; Sound the sounds. Shake numbers use today's `IsoCamera.Kick` scale, so the Coder can compare.

---

## 5. Open questions (for the Lead to route)
1. **GM: answered 2026-12-02** (Lexicon, "On-screen words for the HUD", 21a6283; the director confirms on the card): **ratio** (multiplier) OK; **rhythm** (streak) OK, and "STREAK BROKEN" → "RHYTHM BROKEN"; **cards → loads** ("Click a load to feed it", "Racks 2: 6 loads ready"; not "charges", "shots" or "rounds"); **score → bars**; no live "Surge 1 in 300" meter, show a Surge only when it happens (matches audit #12 → debug); fight prompt **"H  To arms"** ("Take up arms" is the fallback). The v1 pictures keep "Take up arms" until v2.
2. **Systems: answered 2026-12-02** (`Systems - Answers for the UI Designer (ammo, Blow-by beats, M1 moments).md`): no ammo in M1; Blow-by far at 30 s (20 s from tier 2), near at 10 s; M1 moments drop Deep Surge and "a side opens", and add hand twin/surge, "Quiet again" and "building destroyed". Goes into HUD v2.
3. **Art: answered 2026-12-02** (`Art - HUD v1 style check.md`): passes, with 5 fixes for v2 (lift dark fills to #3A3F46 / #4C4F57; spiked enemy markers; shift lights as a 1-3-4-2 dot row; no red annotation discs; the FULL stamp and frost ring are now painted world decals). Fonts: Barlow Condensed + Big Shoulders Display Black (OFL), not downloaded yet.
4. **Coder (later, after a lock):** a debug flag for the F12 block, and the burn instrument as a new `HudBurn` layout. No code until the card is answered.

## 6. Draft board card
- **Title:** HUD v1: less on screen
- **Question:** Today 18 pieces fill the screen. HUD v1 keeps 6 in build mode and moves the rest to a debug key (F12). Where should the build-mode HUD live?
- **Options** (picture: `UI Designer - HUD v1 layout options.png`):
  - **A. Four corners (recommended):** objective top left, engine gauge + trays top right, hotbar and one prompt at the bottom. The middle stays clear.
  - **B. One bottom band:** everything in one dashboard strip. Tidy, but your eyes leave the factory.
  - **C. On the engine only:** the engine's dials and tray piles carry it all. Beautiful, but unreadable away from the engine.
- **Also on the card:** the build, burn and fight mockups, the Blow-by beats, the text hierarchy and the moments list, so the director can comment on each.
