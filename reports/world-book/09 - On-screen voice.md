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
| Old and new never mix: Ancient = brass, circles, timing-mark script; the Master = bolted steel, boxes, no script | Ch 1, truth 3 |

## 2. Two hands (PROPOSED: how ch 1 truth 3 reaches the screen)
- **The Ancients' hand:** brass, circles, ticks and dots, **no letters**. It lives on the Grand Engine, the Lectern, ruins and carvings. On screen it appears only as dial ticks, the 1-3-4-2 row and codex marks. Glyphs used: Turn-Eye, the Verse, Offering Tally, the Reckoner, Thirst Glass, the Throw (Lexicon v0).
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

## 5. How the HUD belongs to the world (PROPOSED, pick H2)
Layout, sizes, colours and the hotbar stay as locked. Only the hand on the plates changes. See `img/UI Designer - Ch9 - HUD hand options.png`.
- **H1 Plain steel (as built today).** The quietest. Nothing on screen says this world; it could be any factory game.
- **H2 The Master's stencils (my pick).** CAPS stencil labels and two rivets on the big plates (never on the hotbar). The engine gauge gets the Ancients' 16-tick ring, because a dial is their instrument copied. Same read speed as H1, and the HUD now reads as something he built.
  - Open sub-question: the objective mark in the picture is the four-stroke glyph (the Throw). That is the one place H2 borrows a glyph as a mark, not a word. If the director reads it as mixing the hands, keep the locked brass diamond instead. Both work.
- **H3 Ancient brass.** Brass frames and glyphs in place of words. Strong mood, but it breaks truth 3 (mixes the two hands) and new players must learn the glyphs before they can read the tray rows.
- RevGauge stays in the Lab look under every option.

## 6. Icons (PROPOSED families)
| Family | Hand | Colour | Example |
|---|---|---|---|
| Buildings (hotbar) | Master | steel and bone, flat | the 11 M1 icons, Locked look A |
| Building state | Master | state colours from the Style Guide; cold #9CC8F0 for "no input" | Art state icons v02 (waiting) |
| Enemies | none (a warning) | danger red #E8553C only | the spiked star, Locked |
| Engine and lore | Ancients | brass #D8A24A line art | Lectern glyphs v04, codex marks |
| Heat and good moments | either | white-heat #FFD98A, ember #FF7A26 | SURGE!, shift flash |

Rule: red never marks anything that is not danger; brass line art never marks a thing the Master built.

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
| A side is awake | its corner tower lights; the step-3 dots light in firing order (ch 3, DRAFT) | none |

## 8. Codex (PROPOSED)
Each codex entry shows the Ancient glyph next to the Master's plain name (for example the Thirst Glass glyph + "Fuel"). This is the one place the player learns the glyphs, so the HUD never has to teach them.

## 9. GAPs
- **"loads"** is obsolete now that ore cards are gone; it must not come back in objectives. The mockups use "Wake the next stage" instead. The GM should confirm the objective wording for feeding the engine.
- **"raid"** is not a locked player word. The HUD does not need it (no banner). If a codex or stats screen needs it, the GM names it or the director approves "raid".
- **RevGauge** is the one palette exception (Lab panel #1C2026). Recorded here so nobody "fixes" it.
- **Glyph objective mark** in H2 (see §5) needs a yes or no.
- **L0 words for meltdown and cracked-to-0%** are not locked (ch 3). No words go on screen until a card picks them.
- **Two danger reds:** world `#FF3B2E` (the Knocker's glow, Art) vs HUD `#E8553C` (all markers, Locked). Proposed: write it down as two on purpose.
- **The "can't build here" ghost** has no line in HUD v1; it must be cold `#9CC8F0`, never red, and the Gasket footing must read buildable past the frost line (ch 4).
- **Breach win line (for ch 11).** The build (`Fight.cs` WinBreach) still shows "X SIDE OPEN! BOUNTY: n ore x3! (12-24 ore, x3 at 1 in 10)" in gold. Against the rules in this chapter: live odds on screen ("x3 at 1 in 10", Locked: no live odds), a casino word ("BOUNTY", "x3!"), shouting caps and "!" outside L0, and more than 2 words at L0. The raid end is already right ("Quiet again. Lost: …", Fight.cs:516). The Office Lead has asked home whether the breach line is locked. If it isn't, the PROPOSED quiet version follows the ladder: L0 "**EAST OPEN**" (2 words, the world's moment), then the ore just drops as a visible pile, with no number and no odds. Options and a mockup go on a card in ch 11.
- **First-sight hints and the Glowplug spike flare** (from 05a) are still PROPOSED and wait for a card.
