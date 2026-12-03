# The first hour: one script, crank start to ~65 min (Systems lead, v02)
office-Systems, 2026-12-03. **v02 fits the game structure v01** (`Systems - Game structure v01.md`, the director's "revise with the overall progression comments").

> **What changed from v01:**
> - **The whole first hour stays on side 1.** The structure puts 3 tiers on each side, and side 2 opens at ~3 h (T4). So **the ~25 min east breach is gone from hour 1**.
> - **The ~25 beat is now "the warm ring grows"** (GROW): Automation pushes the warm ground out one ring on the same side, reusing the frost roll-out look.
> - **The breach fight and the `new_side` hint move to ~3 h**, where they open side 2, the Drive End.
> - **Nest 1 is the first look at a raid out** ("raid" = the Master goes out; the raids in this hour's table are base raids, director's words 12-03) (go out on foot, burn the Sump, come back). It's the template for raids from side 2.
> - Raid share in hour 1: the structure's ~20% target. Everything else in v01 holds.

v01 note: **PROPOSED, for the director to sign** (gap list item 2). This ties the first hour into one minute-by-minute line: the tutorial steps, hints, first sounds, first-sight moments, the first raid, the first nest, and where the "enemies feel weak" fix gets checked.

**Sources:**
- the build: `tutorial.csv`, `hints.csv`, `knobs.csv`, `EngineCore.cs`;
- `Systems - First hour pacing sheet.md` (card of-sys-first-hour, open);
- `Systems - Jump start.md` (DECIDED A, the crank);
- Locked (12-01, the director's "why enemies feel weak" line);
- the heat = build area row (12-02).

**UI and Sound columns:** filled from their replies (see §5). A cell marked *(Sound)* or *(UI)* means: see that department's list in §5, matched by beat.

**Status per beat:**
- **B** = built (in the build today)
- **S** = spec'd (written and decided or proposed, not built)
- **M** = missing (nobody has written it)

**Anchor:** Automation at **~25 min** (bot runs: 19 / 25 / 36). Times are estimates until bot P1.

---

## 1. The script
| Min | Beat | What the player does / sees | Hint or screen line | Sound | Status |
|---|---|---|---|---|---|
| **0:00** | **Cold open** ★ | The dark God Engine under frost. The Master stands by a spill of coal and ore at the south face. Only the chest and walls can be built. | Tutorial 1: "Gather the spilled coal and ore (0/30)". If 20 s pass with no pickup, the pile glints (no text) | First sounds (D7): *(Sound)* | B (tutorial, glint) · M (cold-open camera, D7 sound) |
| 0:30 | Feed the basins | Coal and ore into the fuel and ore basins | Tutorial 2: "Feed the engine past the line". Hint `add_ore` after 4 s of coal only: "Add ore: coal burns, ore becomes bars" | *(Sound)* | B |
| **~1** | **First ignition** ★ | Hold F at the Pulpit. The rev needle climbs. **The frost rolls back from the south face** (v04 look, ~5 s roll-out, veins thaw). The build area opens (R 50). | Tutorial 3: "Wake the engine: hold F" | First catch and ignition: *(Sound)* | B (ignite) · S (frost roll-out, art-frozen-ground v04) |
| 1–2 | First shifts | Hold Q, press E in the green, ×3 | Tutorial 4. Hint `band` after two early releases: "Hold Q, press E when the needle is in the green" | Shift clunks *(Sound)* | B |
| **~2** | **First ship** ★ | The beam out of the crown; bars slide onto the P2 shelf; the Master walks down for them | Tutorial 5: "Ship the burn, then walk down and pick up the bars" | Ship cue (`Sfx.Ship`, built) | B |
| 2–3 | Mine coal; feed again | Mine 15 coal (twin strikes in time); re-ignite | Tutorial 6–7. **Step 7 reword (S1), UI draft:** "Feed it again. Keep the needle out of the red." | *(Sound)* | B · S (S1 fix: gentler carry for the first 2 ships, `carry_frac_first_ships`, card open) |
| 3–5 | First automation | Drill on coal, belt it in, an inserter by the engine, feed two ores together (combo) | Tutorial 8–11. Hint `mix`: "Mix two ores for a combo" | *(Sound)* | B |
| ~5–6 | **First cold** ★ | ~3.5 min after a ship: frost creeps back, the factory runs at half speed, the strip warns | Hint `cold`: "Cold engine: the field runs at half speed" | The engine's cough *(Sound)* | B (hint) · S (A1 carry-over cold) |
| **~6** | **First raid** ★ | The Cold Smoke bank rolls in (Blow-by look A). **Siphons go for the belts and spills; Glowplugs go for the Master.** ~13 points, 3 waves 14 s apart | Hint `shoot` after 5 s with no fire: "Click to shoot". Hint `dash` on the first pounce: "Dash to the side: [Space]" | Raid warning + raid start *(Sound)* | B (raid, fight numbers v1: pounce tokens, flank dash) |
| **~6–8** | **✔ CHECK: "enemies feel weak"** | Locked (12-01): the first raid needs **two kinds**, one that steals and one that tries to kill you, and **must be a good fight on its own**. Check here: does the Master take hits? Does a raid feel like a swarm? | — | Hit and kill sounds *(Sound)* | B (built), **never checked in play**. Playtest point 1 |
| 7–9 | Relax; first research | 120 s calm. The first picks: belts, inserters, drills (60 s each) | Tutorial 12: "Pick your first research" | Research done *(Sound)* | B |
| 9–16 | Raids every 2–4 min | Raids +3% each; strays after 150 s calm; walls chewed | Hint `wall`: "They chew through walls. Mend it before the next push." | *(Sound)* | B |
| 16–24 | ⚠ **Dead spot D1** | Research waits on gears; no new threat (~8 min) | — | — | S (fix on card of-sys-d1-fillers, open) |
| **~25** | **Automation + the warm ring grows** ★ | Assembler and gears unlock. **The warm ground pushes out one ring on side 1** (GROW): a second frost roll-out from the engine, new veins thaw. No new face opens: the breach waits for side 2 (~3 h) | Ring line: **[L0 word, card pending]** (Systems' meaning: "the warm ground spreads") | Ring growth: reuse the stage step *(Sound, DRAFT rendered 81e3a99)* | B (Automation) · **S (ring push at Automation; today the build breaches a face here, see §2 #8)** |
| 25–35 | Electronics, labs, heat upgrades | The heat upgrade tree opens after Automation | *(UI)* | *(Sound)* | B |
| **~30** (build: ~35) | **First nest + herald Knocker** ★ | A warm crater glowing in the frost, the scrap nest on it, the Knocker standing guard (it waits until you're within 20 m). Raids ×1.2 while it stands | Hint `knocker`: "That one goes for the engine." | Nest spotted *(Sound)* | B (nest at 600 s after Automation) · S (`nest_first_after_s` 300, card open) |
| **~31–36** | **First Power Stroke** ★ | The engine "learns to strike" when the nest is spotted. Aim, rev, shift: the stroke falls from the sky onto the nest | none: UI has no first-sight hints in M1 (UI spec §10A) | Stroke + impact *(Sound)* | B (StrikeCall) · M (the tell: a Sound sting or an in-world look, since there's no hint text in M1) |
| ~32–38 | Clear nest 1 (**the first raid out, in small**) | Leave the warm ground on foot, burn the Sump, come back. It's the template for raids from side 2 (structure v01 §3). 60–90 s assault. Cleared: −20% raid points for the next raids. The crater stays warm (clinker later, tier 3) | *(UI)* | Nest break *(Sound)* | B |
| **~35** (build: ~45) | **Knockers join raids** | Every 2nd raid | — | First Knocker in a raid *(Sound)* | B (10 min after spotting) · S (5 min, card open) |
| **~42** (build: ~50) | **Nest 2 + a Knocker pair** ★ | **No Seizer in side 1** (director 12-03). Two Knockers guard nest 2, plus its Glowplugs. Breaking it pays 20 gears and a heat refill. As it falls, **the missing beats sound far off**: the Seizer is out in the Wilds, unseen | *(UI)* | Far missing beats *(Sound)* | B (nest 2) · **S (`seizer_on_nest` 0, `nest2_guard` 2 Knockers: Seizer arc numbers v01)** |
| **~45–50** | **✔ CHECK 2: "weak" at scale** | 2–3 enemy kinds plus a Knocker pair (no boss in side 1). Does a raid now feel **overwhelming, like Helldivers**? | — | — | Playtest point 2 |
| 50–65 | Labs, Electronics, Optics; nest 3 ~55 | Steady factory growth. **Side 1 only**: tier 2 at ~90–100, Clinker (T3) ~1.5–3 h, side 2 opens at ~3 h | *(UI)* | *(Sound)* | B |
| any | **Meltdown / dark** | Too hot = meltdown, crack, wreck blast. At 0% the engine goes dark | Hint `meltdown`: "Too hot: shift sooner, or feed less coal." The dark line: **[L0 word, card pending]** (UI: the U4 card comes after C1) | Meltdown + dark *(Sound)* | B (meltdown) · **today the dark ends the run (C1)**; failure spec v01 fixes it · S (crank, DECIDED A) |

★ = a storyboard moment (§3).

## 2. Changes in this script that still need a pick
| # | Change | Why | Where it stands |
|---|---|---|---|
| 1 | **Raid 1 stays two kinds** (Siphons + Glowplugs). My first-hour sheet's S2 fix (Siphons only) is **dropped**: it breaks the Locked "why enemies feel weak" line | Locked wins | Done in this script. The card of-sys-first-hour needs that line struck |
| 2 | Gentler carry for the first 2 ships (`carry_frac_first_ships` 0.3) and the step 7 reword | No near-red re-ignite in the tutorial (S1) | Card of-sys-first-hour (open) |
| 3 | `nest_first_after_s` 600 → 300, `nest_every_s` 900 → 600, `knocker_half_after_nest_min` 10 → 5 | Nest 2 (Knocker pair) lands inside hour 1; fills D1 | Card of-sys-first-hour (open) |
| 4 | D1 fillers at 16–24 | Dead spot | Card of-sys-d1-fillers (open) |
| 5 | The "engine learns to strike" tell, on spotting nest 1 | The player is never told they got the strike | **M**: no hint text in M1 (UI §10A), so it needs a Sound sting and/or an in-world look (Art) |
| 6 | The cold-open camera and first sounds (D7) | The first 30 s set the tone | **M**: Sound D7, Art/Coder camera |
| 7 | Middle pacing (×1.5 from column 3) | Doesn't touch hour 1 (columns 0–2 unchanged) | DECIDED; spec at home |
| 8 | **No face breach at Automation.** The first pry bar and the breach of a new face move to T4 (~3 h, side 2). At Automation, the warm ring grows instead | Structure v01: 3 tiers per side | **New (v02)**, with the structure card. Coder: gate the pry bar on `lineshafts` (or T4) and add a ring push at Automation |

## 3. Storyboard moments for Art (8, sent to the Office Lead early)
1. Cold open (0:00) · 2. First ignition and the frost roll-out (~1) · 3. First ship: beam and bars on the shelf (~2) · 4. First cold: frost creeping back (~5–6) · 5. First raid: Cold Smoke bank, Siphons on the belts, Glowplugs on the Master (~6) · 6. The warm ring grows: the second frost roll-out from the engine, side 1 (~25; reuses moment 2's look) · 7. First nest + herald Knocker (~30) · 8. First Power Stroke on the nest (~31–36). Extra: nest 2's Knocker pair (~42). The first Seizer moves to the Wilds (meeting 1, side 2).

## 4. Playtest checks inside the hour
- **~6–8, raid 1:** Locked "weak" line. Pass if the Master takes hits in raid 1 and the player says it's a fight (director's playtest).
- **~45–50:** with a Knocker pair in play (no Seizer), does it feel overwhelming?
- **Bot P1** (first-hour sheet §4): Automation at 22–30; nest 2 < 55, no Seizer spawn in hour 1; no two new threat types within 3 min; no 8+ min stretch with nothing new.

## 5. Lines from UI and Sound
**UI** (source: `wt-ui/reports/explore/UI - First-hour screen lines (for Systems).md`, 12-03):
- **First-sight hints (U2): none in M1** (UI spec §10A). So this script adds no new hint lines. The build's `hints.csv` lines stay as they are.
- **Can't build (U1):** a grey hatched ghost past the frost line (spec'd, locked). The words "Too cold to build" are a draft.
- **Step 7:** "Feed it again. Keep the needle out of the red." (draft). There's also a once-per-save cold line (draft).
- **Step 2:** "basins" stays as it is until the names card is answered.
- **U4 meltdown/cracked:** no drafts yet. The card comes after C1, so use **[L0 word, card pending]**. Never "the Stall" on screen, and no timers or odds on the mend.
- **HUD:** the gauge, Noise ring, trays and objective are always shown. Research shows only while it runs. The hotbar shows in build mode and hides during the rev lock and fights. Carry auto-hides except in tutorial steps 1–3. **Nothing is gated by the minute.**

**Sound** (source: `wt-sound/reports/explore/Sound - First hour beats.md`, 12-03). Status: BUILT = in the build (bc2cba6) · DECIDED = approved file, not in the build · DRAFT · SPEC = written, no clip · NONE = new.

| Beat | Sound | Status |
|---|---|---|
| Cold open | ~2 s silence, then wind through the dead cylinders and an iron creak | SPEC (wind bed DECIDED) |
| Crank (dark relight) | ratchet and groan at −10; a cough per failed catch | **DRAFT rendered** (office/sound 81e3a99) · cough BUILT |
| First catch | catch in 1-3-4-2 | SPEC |
| Ignition | 0 dB, settles to idle −18 in ~4 s | BUILT |
| Ship | bars + steam blow-off at −8 | BUILT |
| Raid warning | wind hush 2–3 s, dust/frost, lanterns, **no horn** (the build's `Sfx.Alarm` should go) | DECIDED |
| Raid start | Blow-by roar, then Siphons | DECIDED |
| Knocker | 3 knocks in 0.6 s, then the charge | DECIDED file, not in the build |
| Nest | wet churn, missing beats; cleared = silence, then a warm crackle | DECIDED · SPEC |
| Power Stroke | intake, then a +2 dB bang (Boom is a stand-in) | SPEC. **This could be the "learns to strike" tell (§2 #5)** |
| Breach (now at ~3 h, side 2) | pry creak and lock snap, one per wave, no horn | **DRAFT rendered** (office/sound 81e3a99) |
| Research done | bolt + steam hiss at −14 | stand-in BUILT |
| Stage gift | an engine-voice step | stand-in BUILT · **DRAFT stage step rendered** (office/sound 81e3a99) |
| **"Weak" fix** | today hit/die are single thin layers. The fix: the DECIDED raider redo, kill = impact + body + debris; armour ping vs weak-spot thud; Seizer hit and death DECIDED | BUILT (thin) · SPEC / DECIDED. **Check at the ~6–8 playtest point** |
| Cracked / meltdown | a crack, the engine missing beats, then going cold | SPEC |
| Mended (catch after dark) | clanks, a cough, then a small 1-3-4-2 catch at −6 | **DRAFT rendered** (office/sound 81e3a99) |

Sound has rendered drafts of the crank, breach, mended and stage-step beats (office/sound 81e3a99), not picked yet.

## 6. GM's words and the codex first-sight triggers
**GM's lines** (source: `wt-gm/reports/explore/GM - First hour words v01.md`; PROPOSED, **UI has the final word**, and UI's "no first-sight hints in M1" rule still applies):
- First cold: "Gone cold. Feed it and wake it again."
- Walls: "Patch it before the next push". It's "Patch", not "Mend", because the engine's mend is **Stitch**. The build's `wall` hint should change.
- Side 2 breach (**moved to ~3 h**, out of hour 1): "East side open." (decided) becomes the side 2 line, then "The [face] is awake. New ground to build on." The face name follows the open-order answer
- The ring grows (~25, new): **[L0 word, card pending]**; meaning "the warm ground spreads"
- Strike tell (§2 #5): "The engine learns to strike." + "At the Pulpit: aim at the Sump, rev, shift."
- Nest: "A Sump. Their fire has burned here for ages." / "Sump cleared." (The nest is named **Sump**, DECIDED.)
- Seizer (**out of hour 1**): "The Seizer. Hit the firebox door." is removed. Meeting 1 lines (GM): "Too big. Not today." Codex: "Not yet." / "The Seizer is still." on the first kill
- Dark: see failure spec v01 §7.

**Codex (Service Book) first-sight triggers** (Systems): each opens one page, once per save, with no text pop-up (it follows UI's rule). The page just lights in the codex.

| # | Moment (GM) | Page | Trigger (the build's event) |
|---|---|---|---|
| 1 | The cold engine | The Grand Engine, asleep | New save: game start |
| 2 | The frost pulling back | Heat is life | First `ignite` |
| 3 | The first beam | The ship | First `ship` |
| 4 | Gone cold | A god that sleeps | First time the engine goes cold (the hint `cold` trigger) |
| 5 | Amber lights in the smoke | The Siphon | First Siphon within 30 m of the Master (`raid_start` + range) |
| 6 | The Glowplug's glow tell | The Glowplug | First Glowplug pounce wind-up seen (the hint `dash` trigger, or the wind-up within 20 m) |
| 7 | The Sump on the frost | The Sump | First nest spotted (`nest_spawn` + the Master within sight range, or its map marker) |
| 8 | The Knocker | The Knocker | First Knocker within 30 m (the hint `knocker` trigger) |
| 9 | The engine learns to strike | The Power Stroke | The strike unlocks (first nest spotted, StrikeCall on) |
| 10 | The Seizer | The Seizer | **Moved out of hour 1:** first sight in the Wilds (meeting 1) |
| 11 | (optional) Ancient stitch rows | (lore find) | Walking within 3 m of the marked engine plate, only if Stitch is picked |

- Telemetry: `codex_open` (page, minute).
