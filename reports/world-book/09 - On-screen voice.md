# World Book 9: On-screen voice (words, text tone, icons, in-world instruments)
**UI Designer**, 2026-12-02. Owner UI; helpers GM (words, glyphs) and Art (icons, decals).
Tags: **Locked** / **PROPOSED** / **DRAFT** / **GAP**. Nothing here changes a locked item; everything new is PROPOSED and needs a director card.

Pictures (in `img/`):
- `UI Designer - Ch9 - Two hands and the voice ladder.png`: the two hands, the voice ladder L0-L4, the never-on-screen list.
- `UI Designer - Ch9 - HUD hand options.png`: H1 / H2 / H3 side by side (§5).
- Made by `tools/ui-mockups/wb9.py` with the approved fonts.

## 1. Locked (what this chapter stands on)
| Item | Source, date |
|---|---|
| HUD v1 = A, four corners. Hotbar 8 px from the bottom at 1080p; prompt band fixed at y 918-958; extras behind F12 | ui-hud-v1-final, HUD v1 build spec |
| Hold Alt for labels; the carry number auto-hides | HUD v1 spec |
| Chained-shift feedback ≤ 0.45 s; the newest shift wins | HUD v1 spec |
| RevGauge keeps the Mechanic Lab look (dark panel #1C2026), the one palette exception | director, "same as the Mechanic Lab" |
| The lever box is the Lectern; its needle shows heat; glyphs v04 from the Lexicon | lever box glyphs v04, Lexicon v0 |
| No wave text. Breach reads "Get to / Hold the east seal" and "SEAL CRACKS" | sys-first-raid |
| Prompt "H  To arms". Player words: ratio, rhythm, bars. No live Surge odds | HUD v1 §6, sys-first-raid |
| Blow-by beats: far = Noise ring glows + edge haze; near = "H  To arms"; here = markers | HUD v1 §6 |
| Enemy marker = spiked 4-point star in danger red | Art fix 2, HUD v1 §4 |
| End of a raid: "Quiet again" | HUD v1 §6 |
| "Surge" is on screen only for the hand-mining burst | approved 2026-11-30 |
| Hotbar slots A flat steel; the Rack and the Combo arm are OUT of M1 (11 kinds) | card ui-hotbar-icons-m1, 2026-12-02 |
| Fonts: Barlow Condensed (400/600/700) and Big Shoulders Display Black, OFL 1.1 | director OK, 2026-12-02 |
| Red is for danger only; no casino words; engine words only in player text | Studio - Locked |
| Old and new never mix: Ancient = stone and iron, then dark bronze, circles, timing-mark script; the Master = bolted steel, boxes, no script | Ch 1, truth 3; metal order per the look rule 2026-12-03 |

## 2. Two hands (PROPOSED: how ch 1 truth 3 reaches the screen)
- **The Ancients' hand:** stone and iron, then **dark bronze**, circles, ticks and dots, **no letters**. Brass shows only where hands have worn it bright (look rule 2026-12-03). It lives on the Grand Engine, the Lectern, ruins and carvings. On screen it appears only as dial ticks, the 1-3-4-2 row and codex marks. Glyphs used: Turn-Eye, the Verse, Offering Tally, the Reckoner, Thirst Glass, the Throw (Lexicon v0).
- **The Master's hand:** bolted steel, boxes, **plain stencilled words** (FUEL, ORE, BARS, TRAY 2, SHELF). It is everything he builds and paints: HUD plates, Alt labels, labels in the world.
- **Rule:** the HUD is the Master's hand. It may copy an Ancient *instrument* (a dial, a tick ring) because he copied their machines, but it never writes in their script in place of a word.

## 3. The voice ladder (PROPOSED wording rules; fonts Locked)
| Level | Use | Font and form | Example |
|---|---|---|---|
| L0 moment | Something that happens to the world | Big Shoulders Display Black, CAPS, at most 2 words, 0.9 s | SEAL CRACKS, SURGE! |
| L1 objective | An order the Master gives himself | Barlow 600, sentence case, verb first | Get to the east seal |
| L2 number | A count or a timer | Barlow 700, fixed-width digits, always says what it counts | 0:42 until cold |
| L2b prompt | One action, in the fixed band | Key cap + verb + thing, one at a time | [Hold E] Pry open the east seal |
| L3 label | Plate and Alt labels | Barlow 600; CAPS stencil for plate labels, names keep their case | RESEARCHING Inserters 62% |
| L4 hint | Teaching, only after trouble | Barlow 400, at most two plain sentences | Glowplugs hunt you. When a head glows, dash aside. |

**Tone:** short, plain, said by a working man to himself. No exclamation marks except the locked "SURGE!". No jokes on the HUD. No "you win / you lose". Stress comes from size and colour, never from shouting caps in L1-L4.

## 4. Word lists
**On screen (Locked or already approved):** ratio, rhythm, bars, ship, redline, shift, To arms, SEAL CRACKS, Quiet again, Get to / Hold the east seal, SURGE! (hand-mining only), Siphon, Glowplug, Knocker, the Cold Smoke.
**Codex and tech text only:** Noise (on the HUD it is the ring, with no number), the Ancient plate names, all lore names (the Intake Basins, the Offering Table, the Casting Wheel, age names, rite names). **Lore names never go on Alt labels or tooltips**: those are the Master's hand and use plain words (tray, fuel, ore, shelf, bars, lever).
**Never on screen:** wave, wave 2/3, lull, jackpot, spin, payout, score, cards, odds (live), "RAID! 10 Siphons", raid counts, "!!!". (Picture 1 shows these crossed out.)
**Debug only (F12):** wave number, Noise number, Surge odds, timers that are not player-facing.

## 5. How the HUD belongs to the world (director picked H2, 2026-12-02; texture under revision)
Layout, sizes, colours and the hotbar stay as locked. Only the hand on the plates changes. See `img/UI Designer - Ch9 - HUD hand options.png`.
- **H1 Plain steel (as built today).** The quietest. Nothing on screen says this world; it could be any factory game.
- **Director, card of-ui-hud-hand (2026-12-02): H2, revise** ("can we try it to be more photorealistic texture ?"). H2 v2 shows worn painted steel, stencil overspray, scratches and grime in two strengths; pick v2a worn. Picture: `reports/board/img/UI Designer - H2 v2 worn steel.png` (`tools/ui-mockups/wbh2v2.py`). Rule: wear never touches numbers, bars, key letters or hints.
- **H2 The Master's stencils (picked).** CAPS stencil labels and two rivets on the big plates (never on the hotbar). The engine gauge gets the Ancients' 16-tick ring, because a dial is their instrument copied. Same read speed as H1, and the HUD now reads as something he built.
  - Open sub-question: the objective mark in the picture is the four-stroke glyph (the Throw). That is the one place H2 borrows a glyph as a mark, not a word. If the director reads it as mixing the hands, keep the locked brass diamond instead. Both work.
- **H3 Ancient brass** (historic option name; the Ancient metal is now dark bronze, look rule 2026-12-03). Ancient frames and glyphs in place of words. Strong mood, but it breaks truth 3 (mixes the two hands) and new players must learn the glyphs before they can read the tray rows.
- RevGauge stays in the Lab look under every option.

## 6. Icons (PROPOSED families)
| Family | Hand | Colour | Example |
|---|---|---|---|
| Buildings (hotbar) | Master | steel and bone, flat | the 11 M1 icons, Locked look A |
| Building state | Master | state colours from the Style Guide; cold #9CC8F0 for "no input" | Art state icons v02 (waiting) |
| Enemies | none (a warning) | danger red #E8553C only | the spiked star, Locked |
| Engine and lore | Ancients | dark bronze line art #6E5236 (Art ch7 §3); brass only on rubbed edges and grips | Lectern glyphs v04, codex marks |
| Heat and good moments | either | white-heat #FFD98A, ember #FF7A26 | SURGE!, shift flash |

Rule: red never marks anything that is not danger; Ancient bronze line art never marks a thing the Master built. (HUD brass #D8A24A is the Master's accent: the tick, bars, selection. It is **paint, not the Ancients' metal**: PROPOSED (a), open with Art, see HUD spec §10C.)

## 7. In-world instruments (PROPOSED: the world shows it first)
**Rule:** if the world can show a state clearly, the world shows it and the HUD only echoes it (or stays quiet).
| State | In the world | HUD |
|---|---|---|
| Heat / rev | the Lectern needle and glyph row (Locked) | RevGauge |
| What the engine eats | the Inspection Port shows the fire and the tray | tray plate rows |
| How close the cold is | the frost line on the ground = the build line | timer "until cold" |
| What a machine holds | the shelf pile grows on the shelf | Alt label count only |
| Who owns a thing | stencil decals on the Master's machines | none |
| Raid coming | Noise ring + edge haze (Locked beats) | no text |
| A face is awake | its corner tower lights; the step-3 dots light in firing order (ch 3, DRAFT) | none |

## 8. Codex (PROPOSED)
Each codex entry shows the Ancient glyph next to the Master's plain name (for example the Thirst Glass glyph + "Fuel"). This is the one place the player learns the glyphs, so the HUD never has to teach them.

## 9. GAPs
- **"loads"** is obsolete now that ore cards are gone; it must not come back in objectives. The mockups use "Wake the next stage" instead. **GM confirmed "Wake the next stage" (2026-12-02, ch 11 G3).**
- **"raid"** is not a locked player word. The HUD does not need it (no banner). **GM: "raid" stays a design word (2026-12-02, ch 11 G4).** The codex heading for raid lore is "the Blow-by".
- **RevGauge** is the one palette exception (Lab panel #1C2026). Recorded here so nobody "fixes" it.
- **Glyph objective mark** in H2 (see §5) needs a yes or no.
- **L0 words for meltdown and cracked-to-0%** are not locked (ch 3). No words go on screen until a card picks them.
- **Two danger reds:** world `#FF3B2E` (the Knocker's glow, Art) vs HUD `#E8553C` (all markers, Locked). The GM's ch 5 now records them as two on purpose (2026-12-02).
- ~~**The "can't build here" ghost.**~~ **CLOSED 2026-12-02 (director, card of-ui-wb-hud-items):** dim steel grey with hatching (the director's note: "Ghost dim and grey with hatch is better."), never red; the Gasket footing stays buildable past the frost line. Now in HUD v1 spec §10A.
- ~~**Breach win line.**~~ **CLOSED 2026-12-02 (home decision, via the Office Lead):** the old banner "X SIDE OPEN! BOUNTY: n ore x3! (12-24 ore, x3 at 1 in 10)" (`Fight.cs` WinBreach) was not locked. It becomes the quiet line **"East side open."** (the direction word changes), queued for Coder 1. That fits the ladder: plain sentence case, no odds, no casino words, no "!". The raid end was already right ("Quiet again. Lost: …").
- **First-sight hints and the Glowplug spike flare** (director 2026-12-02: hints wait for the first playtest; **the flare is dropped**: attack tells live on the creature and in sound, see `reports/UI Designer - How Helldivers warns you of an attack.md`). Older note: (from 05a) are still PROPOSED and wait for a card.
