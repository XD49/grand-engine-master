# UI Designer: HUD research (Factorio, Helldivers 2, PS2-era games)

UI Designer, 2026-12-02. Job item 1 from my brief. For each reference HUD, this report sets out what we copy, change or drop for Grand Engine Master.

Picture: `reports/board/img/UI Designer - HUD research sheet.png`. It shows four layout sketches side by side, with Grand Engine Master's v1 final A last. The sketches are drawn as wireframes to show where things sit; they are not copies of any game's art.

The source is my own knowledge of these games. No new web research was done. Exact pixel layouts change between versions, so I only use the patterns, not the measurements.

Systems' design study already covers the mechanics behind these HUDs (F12 information-rich UI, H1 stratagem codes; `Systems - Factorio and Helldivers design study.md`). This report covers only the screen.

## 1. Factorio (the factory half)
| Pattern | What it does | Verdict for us |
|---|---|---|
| **Quickbar at the bottom centre** | Numbered slots with stack counts. A slot can be emptied but keep its item ("ghost"), so the layout stays put. | **Copy (done).** The v1 hotbar sits 8 px from the bottom edge. **Add:** an empty slot keeps a faded icon of its item instead of going blank, so muscle memory survives. |
| **Status icons on the building itself** (no power, no input, output full) | The problem shows where it is, not in a list. | **Copy.** This is our world-decal rule: the FULL stamp and the frost ring. **Next:** the same treatment for an *inserter with nothing to grab* and a *drill with a full buffer* (small Art decals or icons above the building, 1 per building, the worst state wins). |
| **Alt mode** (a key shows what's inside or set on every building) | The detail is hidden until asked for, then it is everywhere at once. | **Change.** One hold key (proposal: **Left Alt**) shows tray counts and building contents as small world labels. Off by default. This lets the top-right tray plate stay small. |
| **Hover info panel** (a full readout of the building under the cursor) | Every number is one hover away. | **Copy** as level 4 tooltips (17–18 px, after 0.35 s). The drill window keeps the honest odds there. |
| **Alerts** (small icons that jump you to the problem) | Off-screen problems in a factory you can't see all of. | **Later.** Milestone 1's factory fits on one screen. When the map grows, add an alert row under the tray plate, at most 3 icons, as icons rather than text. |
| **Research progress always visible** | A small bar keeps the long goal in mind. | **Copy (done).** It is the research line under the objective, shown only while research runs. |
| **Minimap** | Finding your way on a huge map. | **Drop for M1.** The court is one screen wide. Revisit with the big procedural map. |
| **Production statistics windows** | Graphs for the optimiser. | **Window only (later).** It never goes on the HUD. Today's value/min, yield and variety go to F12 debug. |

## 2. Helldivers 2 (the fighting half)
| Pattern | What it does | Verdict for us |
|---|---|---|
| **An almost empty screen in a fight** | The swarm, effects and sound carry the moment, so the HUD keeps out of the way. | **Copy (done).** Fight mode keeps the crosshair, health, Power Stroke bars and the one prompt band. |
| **The call-down list appears only while you hold the call key**, showing each code's arrows | A skill input that is visible when you need it and gone otherwise. | **Copy for the Power Stroke.** While Q is held, a small strip by the crosshair shows the rev dial in miniature, with the shift window. It is not a list, because M1 has one stroke. When more call-downs exist, this becomes a short list of the shapes for each one's rev. |
| **Ammo and grenade counts, bottom right** | Counts you act on, in one corner. | **Change.** No ammo in M1 (Systems), so bottom right shows only the **Power Stroke bars**. |
| **Pings and world markers** | You point at things in the world instead of reading text. | **Copy, limited.** Spiked red markers over raiders, and off-screen edge spikes. No player pings in single player. |
| **Compass strip at the top** | Direction under pressure. | **Copy only during a Blow-by** (as v1 has it). The compass shows the smoke bank's side and then hides. |
| **Mission objective, short, top left** | One line, verb first. | **Copy (done).** The objective line, dimmed to 55% in fights. |
| **Teammate status** | Co-op. | **Drop** (single player). |

## 3. PS2-era games (the look and the restraint)
| Pattern (example) | What it does | Verdict for us |
|---|---|---|
| **The HUD hides when nothing changes** and shows when you take damage or pick something up (Jak and Daxter, Ratchet & Clank) | The screen is the world most of the time. | **Copy for build mode extras.** Carry shows only for 3 s after it changes, or when you are within 20% of the cap. The engine gauge and the objective stay. |
| **Counters that roll up and pop** when you collect (the bolt counter in Ratchet & Clank) | Collecting feels good without a word on screen. | **Copy.** "Bars land on the tray": the stage number rolls up and the +N floats merge every 0.3 s (moments list, size S). |
| **Almost no HUD, and a meter only while it matters** (Shadow of the Colossus: the grip circle only while climbing) | Restraint makes the one meter loud. | **Copy for the Noise ring.** It stays faint until it nears full, then glows (the Blow-by far beat). |
| **A big round tachometer with a shift light** (Gran Turismo) | You read the revs at a glance without reading a number. | **Copy for the burn.** The rev dial, the shift window and the shift lights. The chained-shift rules keep it readable at one shift a second. |
| **Chunky, high-contrast text with a drop shadow, over 3D** | Readable on CRT TVs. | **Copy the spirit.** A condensed bold face (Art's pick: Barlow Condensed and Big Shoulders), a 2 px shadow on every L1–L2 line, and a 16 px floor. This fits the PS2 art style. |
| **Diegetic screens** (instruments in the world) | The HUD becomes part of the machine. | **Copy where it fits.** The brass rev dial on the Pulpit is the same face as the burn HUD dial. Later: the engine gauge as a real gauge on the engine, which the HUD mirrors. |

## 4. What this changes (proposals; I'll make cards only if the Lead wants them)
1. **Faded item icon in an empty hotbar slot** (Factorio). Small; this is for the Coder after HUD v1.
2. **Alt hold key: world labels for trays and buildings** (Factorio alt mode). It needs a picture and a card before any build.
3. **Building state icons:** inserter idle and drill buffer full. These are Art's decals; I would ask via the Lead.
4. **Carry auto-hide** (PS2 pattern). This is a small rule change to HUD v1, for the director's OK.
5. **Power Stroke mini-dial while Q is held** (Helldivers call-down input). It goes into the fight HUD final picture.
6. **Later, with the big map:** an alert row and a minimap. Parked.

## 5. What we never take
- No live odds or chance meters: hidden-casino rule; Factorio-style stats live in windows only.
- No wave counters or mission timers: the locked no-wave-text rule.
- No kill feed or score popups for each kill. In the swarm half the kill X at the crosshair is enough.
