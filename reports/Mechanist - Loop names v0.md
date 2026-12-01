# Mechanist: Loop names v0 (task #7)

Grand Mechanist, 2026-12-01. Status: **draft, on the board as card gm-loop-names**. The god name is locked (gm-lore, 2026-12-01).
Covers only the words the Milestone 1 loop shows on screen: build → feed and burn the engine → raid → defend → reward.
Rules used: the locked naming style (plain engine words for the player, mythic words for the Ancients only), no casino words, **clarity beats flavour**.
Source: a sweep of every on-screen string in `GrandEngine/Assets/_Game/Scripts/` (file:line refs below).

**Verdicts:**
- **Keep:** the word is fine as it is.
- **Locked:** the rename was already approved and is waiting for the Coder.
- **Propose:** a new rename for the director.
- **Fix:** a casino word or a clash; it must change.

## 0. Three clashes to settle first
1. **"Strike" means two things.** It is the drill roll (the approved word for a spin) and also the call-down you store by shipping (HudFight.cs:19, StrikeCall.cs). Players will mix them up.
   **Propose:** the call-down becomes a **Power Stroke**, the engine's power sent out as the beam: "POWER STROKE CALLED", "Strokes 2/3". "Strike" stays for the drill roll.
2. **"Charge" means two things.** It is the socketed catalyst and also the breach token ("Breach charges n", HudFight.cs:23).
   **Propose:** the breach token becomes a **Pry bar** (a workshop tool): "Pry bars 1: hold E at a sealed side". "Charge" stays for the catalyst, which is engine-true (a cylinder charge).
3. **"Relic" means two things.** It is the engine in the base, and the permanent unlocks are also called Relics (EngineTree.cs:36).
   **Propose:** the unlocks become **Old Parts**, bought with Cores: "OLD PARTS (3 cores)".

## 1. The engine (depends on the god name)
| Now on screen | Proposed | Verdict | Note |
|---|---|---|---|
| THE GRAND ENGINE / ENGINE / the relic / the chamber | **THE WAKING ENGINE**; "the engine" for short | Locked (gm-lore) | If the god is the Grand Engine, the base machine must never carry the god's name. Use one name everywhere. |
| THE ENGINE GOES DARK | **THE ENGINE STALLS** | Propose | A stall echoes the Fall, and "dark" belonged to the old edge name. |
| Wake it again (ENTER) | Keep | Keep | Fits the Waking Engine. |
| THE ENGINE WAKES - STAGE n | Keep | Keep | |
| Integrity n/n | Keep (option: **Compression**) | Keep | Compression is engine-true (a worn engine loses compression), but Integrity reads faster in a fight. |
| BLACKOUT / MELTDOWN / VENT / BLACK BOX | Keep | Keep / Locked | |
| ignite, burn, rev, shift, ship, REDLINE, FLAMED OUT | Keep | Keep | All real engine words. |
| SHORT / CLEAN / PERFECT / OVER-REV | Keep | Keep | |
| Surge, Deep Surge, Swell, Resonance, spill, hoard | Keep | Locked (2026-11-30) | |

## 2. Buildings
| Now | Proposed | Verdict | Note |
|---|---|---|---|
| Belt, Splitter, Smelter, Drill, Big drill, Assembler, Inserter, Chest, Wall | Keep | Keep | Plain and clear. The Smelter mesh label "Furnace" should match: use Smelter. |
| Forge / "Charge forge" | **Charge forge** everywhere | Keep | One name, not two. |
| Stoking rack | Keep | Keep | Real boiler-room word. |
| Lab | Keep | Keep | Clear. A workshop name such as "Drawing office" adds nothing in the loop. |
| Combo arm | **Blend arm** | Propose | It follows from "combo" becoming **blend** (section 5). |

## 3. Enemies and the raid
Template: an enemy's name says what it does wrong to your engine.
| Now | Proposed | Verdict | Note |
|---|---|---|---|
| Gleaner(s) | **Siphon(s)** | Locked | Code: Fight.cs:127, HudFight.cs:18/45, HudWindows.cs:153, Gleaner.cs:241. |
| Brute(s) | **Knocker(s)** | Propose | Engine knock is the classic deep, heavy damage sound. It knocks walls down. |
| Lantern-bearer (design only, not built) | **Blowlamp** | Propose | Real hot-bulb engines were lit with a blowlamp, and the raised flame is the call for another wave. Kill it mid-raise. |
| Plated / heavy (design only) | **Slagback** (plated), **Seizer** (heaviest) | Propose | Kept for later tiers, so the list is ready. |
| RAID! / RAID | Keep | Keep | Plain and instant. Clarity first. |
| den / burrow (design docs) | **nest** | Propose (director's own word) | One word for every enemy home. Lore: Siphons build nests of scrap over warm craters. |
| BREACH, THE SEAL CRACKS, hold the line, BREACH FAILED | Keep | Keep | |
| Attention n | **Noise n** | Propose | "Your engine's noise draws Siphons" reads at once and is engine-true. "Attention" is the design term for the house edge. |
| Bounty (breach reward) | **Breach bounty** | Locked | |
| Drop pod incoming... n | **Relief Driver in n** | Propose | "Drop pod" is Helldivers' word. A relief driver is a real term for a replacement driver. |
| DOWN / YOU WENT DOWN / spilled | Keep | Keep | |
| Repairing... walk past wrecks | Keep, plus **Mend** for the reward (already in the stage gifts) | Keep | One verb for repair: mend. |
| The player in fight mode | **Driver** | Locked | Not on screen yet; use it when a label is needed. |
| Edge zone | **The Last Exhaust** | Locked | Raid start banner idea: "RAID! 6 Siphons out of the Last Exhaust, south side". |

## 4. Resources and currencies
| Now | Proposed | Verdict | Note |
|---|---|---|---|
| Iron, Copper, Coal, bars, Gear, Circuit | Keep | Keep | Circuit is allowed in the Present register (rule R7). |
| Aurite / Cut aurite | Keep for now | Keep | An invented ore name, the one allowed per family. Revisit with the ore list later. |
| Lens (part) | Keep | Keep | It is a part, not the old key. |
| Embers / Ember shards (research currency) | **Question for the Lead** | Open | The locked renames list "Dark shards → Slag shards" and "Plug/Cam/Crown keys", but the build has neither: its research currency is Embers. Is Embers what "Slag shards" was meant to replace? My view: Embers is a good engine word, so keep it, and use Slag shards only if a second, darker shard exists. |
| Cores | Keep | Keep | Real foundry word (a casting core). |
| Fuel value, Power field | Keep | Keep | |

## 5. Casino words still on screen (must change)
| Now | Proposed |
|---|---|
| "IN THE RED: pays x2. How far can it go?" (HudBurn.cs:290) | "IN THE RED: bars x2. Hold it there?" |
| "pays 20% more" (Shift.cs:34), "more pay" (HudWindows.cs:210) | "yields 20% more", "more yield" |
| "Offer: payouts x2, but every blast x2" (Shift.cs:35) | "Run rich: yield x2, but every blast x2" |
| Cards / hand during a burn (HudBurn.cs:386/420, Hud.cs:115/152, HudWindows.cs:150, Engineer.cs:202/286, HudBuilding.cs:168) | **Stokes** ("Click a stoke to feed it", "Racks 2: 4 stokes ready", "NO COAL ON THE RACK") |
| Combos / COMBOS / DISCOVERED (Combo.cs, HudBurn.cs) | **Blends** (fuel blends: "BLEND: Bronze weave", "DISCOVERED BLEND") |
| Fire streak / Perfect streak / STREAK BROKEN | **Rhythm** ("Perfect rhythm", "RHYTHM BROKEN"). Locked word for streak. |
| "(odds per strike...)" (HudBuilding.cs:194) | "(chance per strike...)". The honest "1 in N" numbers stay. |
| Omen "Blood Moon" | **Red Mist** (a fault omen) |
| Omen "Pact of Ash" | **Rich Mixture** (more power, more risk, which is what running rich really does) |
| Omen, Accept / Refuse | Keep. Omens belong to the Ancients' register. |
| Multiplier / "overdrive" (HudBurn.cs:242) | **ratio** ("ratio x3.2"), as already proposed in the Lexicon |

## 6. For the Systems loop page (#1)
These are the words to use in the loop page, marked **draft** until locked:
- Siphons, Knockers, Blowlamp
- Noise (the raid pressure)
- Driver, Relief Driver
- Power Stroke (the call-down)
- Pry bar (the breach token)
- the Waking Engine (the base machine)
- the Last Exhaust (the edge)
- mend
- breach bounty
- Old Parts / Cores

## 5b. Call-downs and crater fuel (asked by Systems, `Systems - Call-downs and crater fuel.md`)
The family idea: everything the engine **throws** is a stroke, and everything the factory **makes** to be dropped is named after the engine part it acts like. Only the Power Stroke is in Milestone 1; the rest are named now so the list stays one family.
| # | Working name | Proposed | Why it fits |
|---|---|---|---|
| 1 | Power Stroke (airstrike) | **Power Stroke** | Keep. The power stroke is the one that drives an engine. |
| 2 | Supply drop | **Service Crate** | A service is an engine's maintenance: health, a mend kit, a stroke charge. |
| 3 | Turret drop | **Magneto** (or "Magneto turret") | A magneto makes sparks on its own until it runs down. The sentry fires for 45 s, then goes dry. |
| 4 | Wall drop | **Gasket Ring** | A gasket seals a joint: a ring of walls seals a spot. |
| 5 | Barrage | **Firing Order** | A walking line of strokes landing one after another. Suggestion for Systems: 4 strokes landing in the order 1-3-4-2, so the holy sequence is something you see and hear. |
| 6 | Stack breaker | **Long Stroke** | A long-stroke engine hits deeper: the deep strike for tall stack nests and armour. |
| 7 | The Waking Stroke | **The Waking Stroke** | Keep. It's the engine's full blow at the Awakening. If the director drops "Waking Engine", use **Grand Stroke** instead. |
| - | Heat tap (building) | **Crater Bore** | You sink a bore into the god's burst cylinder. It matches style A (bore temples): the player repeats what the Ancients did. "Heat tap" also works if plain is preferred. |
| - | Heat cell (fuel) | **Hot Bulb** | Real hot-bulb engines ran on heat from outside: a glowing bulb that replaces coal. |
| - | "Strike charge I–V" (research) | **Stroke charge I–V** | It follows the Power Stroke. |
Systems doc words to update: Quickgold → **Crude** (locked), "Dark Tide" → **the Backdraught** (draft), "Haul" and "Strain" are fine.

## Pictures for the card
Each picture shows the real build screen on top and the same screen with the new words painted in below. The screenshots are from v7.3, so the top raid shot still says "Jackpot... POT"; the current build already shows Surge and Swell there.
- `reports/board/img/Mechanist - loop words raid.png`: Siphons, the Last Exhaust, Noise, pry bar, Power Strokes, Surge and Swell.
- `reports/board/img/Mechanist - loop words burn.png`: ratio, rhythm, stokes.

## 6b. Edge zone name options (director: "Exhaust" is too common in engine talk)
The clash is real: the Waking Engine has its own exhaust towers, and Systems uses "the exhaust stroke". So "the Exhaust" alone can't mean a place.
| Option | Lore fit | On screen | Short form | Risk |
|---|---|---|---|---|
| **The Last Exhaust** (locked now) | The god's last breath out, which never cleared | "6 Siphons out of the Last Exhaust" | the Last | Still says "exhaust" next to the engine's own exhausts |
| **The Ancient Exhaust** (director's idea) | The Ancients' smoke, older than memory | "Siphons out of the Ancient Exhaust" | the Ancient | "Ancient" is also the people's name, so it reads as "their exhaust", not the god's |
| **The Choke** (recommended) | A **choke** is how you start a cold engine. The god's smoke chokes the world, and the edge is where the cold is deepest: the place you must clear to start the god. | "6 Siphons out of the Choke" | the Choke | Plain and short; nothing else in the game uses it |
| **The Blow-by** | Blow-by is gas that leaks past worn piston rings. The god's burst cylinders still leak smoke at the edge. | "Siphons out of the Blow-by" | the Blow-by | Engine-true but obscure; players won't know the word |
| **The Soot Wall** | Plain: a wall of the god's soot | "Siphons out of the Soot Wall" | the Soot | Clear, but flat; no story in it |
Pick: **The Choke**. It is a real engine word, it says "smoke you can't breathe", and it ties the edge to the cold: a cold engine is started on the choke. If the director wants to keep "Exhaust", **The Last Exhaust** stays (already locked; nothing to change).
Knock-on: the final rush stays **the Backdraught** with any pick.

## 6c. Raid pressure words (from Systems' locked "surges and rests")
If the raid pressure shape ever shows on screen, don't call it a "surge": **Surge** is the locked reward word. On screen use **wave** for the push and **lull** for the rest. Inside design docs, "surge" is fine.

## 7. What the director decides (one card, after the god name)
1. The three clash fixes: Power Stroke, Pry bar, Old Parts.
2. The engine and enemy names: Waking Engine, ENGINE STALLS, Knocker, Blowlamp, Noise, Relief Driver.
3. The casino-word fixes: Stokes, Blends, Rhythm, yield, Run rich, Red Mist, Rich Mixture. These overlap the board card "Casino words in the game's text", owned by the Coder, so merge them into it or hand them to it.

## 8. Director's new naming idea (2026-12-01, card gm-who-is-who, draft)
Director: "Can we have the engine we operate as the grand engine. And the god engines can be 'God engines'."
- Base machine = **the Grand Engine** (the build already says this; one rename fewer). "Waking Engine" retires. The player stays the Grand Engine Master.
- Gods = **God Engines** (GM pick: plural). Giant cold engines across the world, one per holy place. The Grand Engine is their starter.
- The Fall "Grand Ignition" becomes **the Runaway** (a real fault where an engine over-revs itself to destruction), because "Grand" now belongs to your engine.
- **Knock-ons once the director approves** (held until then):
  - Lore whole picture v0: section 1 (god = God Engines, not the whole world), the Fall's name, the Awakening (turn the first God Engine, under Home; the rest are the post-game), and close the "other engines to relight" open question.
  - Region map + timeline pictures: relabel.
  - World environment v0: "the god's coolant" becomes "the God Engines' coolant".
  - Lexicon: relic slot, god, the Fall.
  - Locked line gm-lore needs amending (Lead).
  - Call-down "Waking Stroke" stays (it wakes a God Engine).
