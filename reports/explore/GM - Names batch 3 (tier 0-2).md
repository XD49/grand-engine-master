# GM: names batch 3, tiers 0–2 (ch11 G2 / U6)

Grand Mechanist, 2026-12-03. **PROPOSED**, for the director. Card picture: `reports/board/img/Mechanist - Names batch 3 card v02.png` (script `world-book/img/gm-build-batch3-card-v02.py`; v01 had no Systems answers).

Source: Systems' live list (techs.csv, GameState.BNames, Progress.cs), 12-03. 26 techs plus Hot casting (DECIDED), 9 player-built buildings, 10 items. UI's limits: building ≤11, tech ≤24, codex ≤22, no abbreviations, series numerals OK.

**Result: most names stay.** They are plain factory words in the plain register (hm-style A) and fit the limits. Five renames; one GAP (Rack). UI checked the lengths 12-03: all fit (Test bench 45 of 54 px).

## Renames (PROPOSED)
| Now | GM pick | Other option | Lore | Game | Art |
|---|---|---|---|---|---|
| Lab · tech "Labs" · "Lab speed I" | **Test bench** · "Test benches" · "Bench speed I" | keep Lab | The Master's people learn the god's parts by running copies on a bench and reading the needle | Same building: eats goods, makes keys (research) | A long iron bench, a small test engine clamped on it, a rev needle |
| Circuit (item) | **Coil** | keep Circuit | The spark comes from wound copper; the Master's people wind coils, they do not etch circuits | Same item, same recipe | A copper coil on an iron spool |
| Electronics (tech) | **Coil winding** | keep Electronics | Learning to wind coils by the hundred | Same tech: unlocks coils | — (tech) |

Why: R7 bars modern electronics words unless the tree needs them; "Lab" is a modern word with no engine in it. Coil is the ignition word (it pairs with the Magneto and the spark). Test bench is the engine-shop word for where you learn a part.

## Checked and kept
- **Buildings:** Belt, Inserter, Drill, Chest, Wall, Assembler, Splitter, Big drill, Forge, the Grand Engine. (Inserter: a genre word; "Feeder" would clash with feeding the tray.)
- **Items:** Iron, Copper, Coal, Iron bar, Copper bar, Gear, Lens, Aurite, Cut aurite. Aurite stays the one invented ore word (R7, Loop names v0); the director may still ask for an ore pass (R8).
- **Techs:** Better belts, Better inserters, Better drills, Engine capacity I–III, Automation, Logistics, Refining I–III, Fast smelting I, Fast belts, Deep drilling, Engine tolerance I–III, Fast hands, Optics, Charge forge, Hot casting.

## After Systems' answers (12-03)
| Now | GM pick | Other option | Lore | Game | Art |
|---|---|---|---|---|---|
| Batch queue I | **Deeper tray** (11) | Tray queue | The Master's people cut the tray deeper, so a third batch waits in line | The engine queues 3 batches to smelt, not 2 (`queue1`); no II | Tech icon: a tray with three bars stacked in it |
| Charge sockets II / III | **Charge sockets I / II** (screen only) | keep II / III | — (series) | The 2 sockets you start with stay unnamed; I = 4 charges, II = all 6 | — |

## Flags (not fixed)
- **GAP: Rack** (code: stoking rack, within 2 tiles of the engine, fed by an inserter). Its screen text says "cards in your hand", but ore cards are gone (G3). Contradiction: its job must be set first (Systems/Coder via the Lead), then GM names it. "Cards" must not come back on screen (casino feel). No tech unlocks it yet (Coder).
- **Combo arm** (not built, combos off): "arm" is lore only (names-3). If it comes back, it needs a new name.

## Factorio (director sent v02 back 12-03, card draft v03)
Director: "should we change the name that is the same as factorio". **PROPOSED**, card draft `board/img/Mechanist - Names batch 3 card v03.png` (script `world-book/img/gm-build-batch3-card-v03.py`). Factorio names are from GM's knowledge, not checked against its wiki. UI to check the new lengths in px.

**Same word in Factorio (rename):**
| Now | GM pick | Other option | Lore | Game | Art |
|---|---|---|---|---|---|
| Inserter | **Rocker** · "Better rockers" | Lifter | A rocker arm tips on its pin to open a valve; the Master's rockers tip a part from belt to machine | Same building and tech | A short iron beam on a pivot post, a hook at one end |
| Splitter | **Manifold** | Tee | A manifold splits one flow into every cylinder; this one splits a belt in two | Same building. Risk: Steam lines (tier 3) may want the word later | A ribbed iron box, one way in, two ways out |
| Lab | **Test bench** (as v02) | keep Lab | as v02 | as v02 | as v02 |
| Automation (tech) | **Machine shop** | Fitting shop | The first shop where machines make the parts, not hands | Same tech, same unlocks | Icon: a machine on a shop floor |
| Logistics (tech) | **Belt drives** | Running gear | An engine passes its turn along by belts; they learn to pass goods the same way | Same tech; no clash with tier 4 shafts | Icon: two pulleys and a belt |
| Electronics (tech) | **Coil winding** (as v02) | keep | as v02 | as v02 | as v02 |
| Optics (tech) | **Lens grinding** | Glasswork | Lenses are ground by hand, one at a time | Same tech: unlocks the Lens. "Sight glass" is out (clashes with the Thirst Glass) | Icon: a lens on a grinding wheel |

**Near matches (Factorio uses a longer name; GM pick: keep, plain words read at a glance):** Belt (Transport belt; other: Drive belt), Assembler (Assembling machine; other: Fitter), Chest (Iron chest; other: Crate), Drill and Big drill (Mining drill, Big mining drill; other: Auger, since Bore clashes with bore temples), Gear (Iron gear wheel; other: Cog), Circuit (Electronic circuit; Coil as v02), Wall, Iron, Copper, Coal (plain things).

**Flags:** "Ashmanifold" is an old zone word in the Lexicon (style table); if Manifold is picked, that old word stays retired. Tier 3 "Steam lines" may later want "manifold" for pipes.
