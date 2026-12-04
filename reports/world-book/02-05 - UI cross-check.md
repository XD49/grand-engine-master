# World Book 2-5: UI cross-check
**UI Designer**, 2026-12-02. This checks the GM's chapters 02, 03, 04 and 05 (wt-gm; office/gm 4f444df, f60819d, a37184d, 9e6b2b7) against `Studio - Locked.md`, the HUD v1 build spec and chapter 9 (`09 - On-screen voice.md`).
Tags as in the book. Short answer: **nothing in 2-5 breaks a locked UI rule.** The notes below are about keeping lore names off the HUD, one colour clash and a few things the HUD will need later.

## Ch 02: History and the Ancients
1. **The age names and Ancient names are safe** as long as they stay in the codex. None of them should go on the HUD, in a toast or in a loading line without a card.
2. **"Power" (the age) and "Power Stroke" (the on-screen call-down)** share a word. That's fine in the codex. Just never put the age name next to the call-down on screen.
3. **Service plates (§3, P2-2): how the codex shows them.** The Ancients wrote no letters (Locked, Lectern rule), so a plate can't "say" a sentence. PROPOSED: the codex shows the plate's marks, then the Master's plain reading under it: *"Feed. Turn. Listen. Stop at the mark."* This is the same rule as ch 9 §8 (glyph + plain name). The wording itself passes the L4 tone (short, plain, no shouting).
4. **"Also on our HUD dials" (§3, style C table):** that is true for the Lectern (Locked) and for the PROPOSED H2 tick ring (ch 9 §5). It is **not** true of the HUD as built today (H1). Please tag it "(PROPOSED, ch 9 H2)" until the director picks.
5. Tally walls with no text: good. The world tells the story, not the HUD.

## Ch 03: The Grand Engine
1. **Lore names never go on Alt labels or tooltips** (your ask in §8). Alt labels and tooltips are the Master's hand (ch 9 §2), so they use plain words: **tray, fuel, ore, shelf, bars, lever**. Lore names like the Intake Basins, the Offering Table and the Casting Wheel stay in the **codex only**. Please change "codex and tooltip only" to "codex only".
2. **"Readable words on world boxes = plain HUD words stamped in the player's steel" (§3):** yes. This is the stencil hand in ch 9 (H2 pick). Please cite it.
3. **The Inspection Port's four-stroke glyph is Locked** (art-inspection-port-v01). That backs ch 9 H2's open sub-question (the four-stroke glyph as the objective mark): the player sees that glyph on the engine every run.
4. **The world shows it first, and ch 3 already does this well.** A lit corner tower means a face is awake; the step-3 dots light in firing order; bars pile on the shelf. The HUD doesn't need a "face awake" icon. I'm adding the tower row to ch 9 §7.
5. **GAP for UI: the big moment words for meltdown and cracked-to-0%.** Ch 3 has the 25 s blackout and "all buildings stop", but no L0 word is locked for either one. They must follow the ch 9 ladder (CAPS, at most 2 words, said by the world). I'll bring a card with options when the director wants it. Until then, no words go on screen.
6. **Two "Governors" (your GAP 1):** if either one ever reaches the screen (codex title, boss bar), ch 6 must pick first. Until then, neither goes on screen.
7. The rite names (P3-2) are codex only. Fine.

## Ch 04: Places
1. **Region names on screen (your ask in §8):** not in M1. The M1 map is 240 m, all Home ground, so there is nothing to enter. When regions come, I'll bring a card with options (for example a quiet place card on first entry, or names only on the big map). No fanfare, no "Area discovered!". The minimap and big map are parked until then.
2. **Walls on the Gasket footing are always buildable (P4-1):** the build ghost must read **buildable** on the footing even past the frost line, or the rule is invisible. And because red is for danger only, the "can't build here" ghost uses cold `#9CC8F0`, never red. **GAP:** the HUD v1 spec has no line for the blocked ghost. It goes on my list for the next HUD pass (after the book).
3. **Shrine "a small lasting boost":** that needs a place on the HUD (a small icon by the hotbar? the Alt view?). **GAP**, not in M1. Flag it when the shrine gets a card.
4. **"Surge" in the raid row** ("fog fronts that shift each surge"): fine as design text (ch 1 rule). It is just a reminder that a raid is never called a surge on screen.
5. "Heat = build area = frost line": the frost line *is* the HUD's build line, so there is no separate build-range ring on the HUD. Matches ch 9 §7.

## Ch 05: Creatures and raiders
1. **On-screen word list (your ask in §11):** Siphon, Glowplug, Knocker, nest, "H  To arms", "Quiet again". Please add the locked breach words **"Get to / Hold the east seal"** and **"SEAL CRACKS"**. For the nest, use **"nest"** on screen, not "burrow" (both are in the Locked row; one word on screen).
2. **Colour clash: two danger reds.** Ch 5 §1 says danger red `#FF3B2E` belongs to the Knocker alone (Art, 12-02). But the locked HUD marker for *every* enemy is the spiked star in UI danger red **`#E8553C`** (HUD v1 §4). These don't contradict each other if the rule reads "the Knocker is the only *creature* that glows red; the HUD marker red is a UI colour". The book still has two hex values for "danger red", though. **GAP:** Art and UI agree on one value, or the book says on purpose that the world red `#FF3B2E` and the HUD red `#E8553C` are different. My vote: write it down as two on purpose, and change no locked values.
3. **Knocker charge (PROPOSED, same card as the Glowplug flare in 05a):** one rule for all enemies: **when an enemy commits to an attack on you, its spike flares white-heat and grows 1.3×.** The Glowplug flares on its 0.5 s tell, the Knocker on its charge wind-up. That's one thing to learn, it works off-screen, and red stays danger.
4. **K1 kill reward is visual only:** matches 05a (no "+" numbers).
5. **GAP 7 (banner text in Loop names v2 and the Lexicon):** agreed. The line can live on in the codex as lore ("Siphons come out of the Cold Smoke with their Glowplugs"), never as a banner.
6. **"Raid"** is still not a player word (ch 9 GAP). Nothing in ch 5 needs it on screen.
7. The Governors, Faults and Backdraught are not in the game, so there is nothing to show yet.
