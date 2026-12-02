# Grand Mechanist (GM): handover

2026-12-01. Written after the chat was compacted. Nothing committed (the Lead commits).

## Who I am
GM, the team role that owns engine truth, lore and names (the Lexicon). Rules: `reports/Team - how we work.md`. Sign messages "GM:". Never touch code or the current relic files.

## My files (all uncommitted)
- `reports/Mechanist - Lexicon v0.md`: has the director's decisions (Style A+B, the renames).
- `reports/Mechanist - Lore Bible outline.md`
- `reports/Mechanist - Relic accuracy note.md`
- `reports/Mechanist - Research v1.md`
- `reports/Mechanist - God name and edge zone options.md`
- `reports/board/mechanist.json`: open cards hm-god-name (rec. Great Flywheel) and hm-edge-zone (rec. Last Exhaust).
- `reports/Engine - requirements v0.md`: requirements for the Grand Engine redesign; the specs agreed with Art are in section 11b.

## Work in flight: Grand Engine redesign (with the Art Director, local_860ddac3)
- Art grey-boxed 4 options in `ArtSource/Relic/Options/PH_RelicOpt<n>_s0_v01.blend`, renders in `renders/`: 1 Front Crank, 2 Flywheel Throne, 3 Exhaust Spire, 4 Old Iron.
- My truth check is sent. All 4 are OK.
  - The v02 fix: flip the exhaust to +x, away from the camera, and keep the relief doors on −x.
  - Option 2: label the gearbox a marine drop gearbox.
  - Option 3: check that the sockets behind the inward flywheels are visible.
  - Option 4 is an inverted vertical crosshead engine.
  - Art should confirm the 45° arm phasing is in the script.
- I sent truth notes for each option (real / fantasy). My pick: 2 if the god is the Great Flywheel, otherwise 1; 4 is the bold option.
- **Next:** Art writes the eng-* board cards with my truth notes. I check the wording, then tell the Lead the cards are ready.
- Code notes already passed to the Lead:
  - The deck looks 1.4 m tall, but the collider is still 3 m, so the player hits an invisible wall.
  - The x-ray should cut Block only.
  - The crank direction for each arm, and the 45° phasing.

## Update (later on 2026-12-01)
- v02 grey boxes have passed my check. The cards are in `reports/board/eng.json`, which Art owns. I sent 5 wording fixes; I sign off once they're in.
- The director wants the god to be "the Grand Engine" and the player "the Grand Engine Master". My feedback, now with the director:
  - The world itself is the Grand Engine.
  - The relic is its pony/starting engine, working name "the Waking Engine".
  - The Last Exhaust (the director's pick) is the god's final stroke.
  - The relic option I recommend is still Flywheel Throne.
- **Hold all file changes until the director approves.** Then rename the relic slot in the Lexicon and update the Lore Bible.
- The Lead says a new team plan is coming: a milestone task plus a free lane for each department.

## Waiting on the director
- The god's name and the edge-zone name (board cards).
- After that, rename the 67/71 techs in Style A. That is my next big job.

## Update (2026-12-01, after the second compaction)
- God name LOCKED (gm-lore): world = Grand Engine (god), player = Grand Engine Master, base machine = Waking Engine.
- board/mechanist.json now holds 3 cards (old hm-* cards are archived):
  - gm-loop-names (#7): yes / change some. Pictures: the loop-words raid and burn mocks.
  - gm-edge-name (#7): The Choke (rec), Last Exhaust (keep), Ancient Exhaust, Blow-by, Soot Wall. Picture: edge name options.png.
  - gm-environment (#22): A cold desert (rec), B snow tundra, C hot desert. Picture: world cross-section.png. Waiting on Art's v02 paintings before the Lead posts it.
- New file: reports/Mechanist - World environment v0.md. Loop names v0 gained sections 6b (edge options) and 6c (on screen, use wave/lull, never "surge").
- Scripts are in the scratchpad: env.ps1 (diagrams), cards.py (card JSON). They may be lost on reboot.
- Next: add Art's paintings to gm-environment; after the director answers, update the Lexicon and Lore Bible; then rename the 67/71 techs.

## HANDOVER 2026-12-01 (late): GM context near full. Start here.
**Director answers** (Studio - Locked.md, lines 41-48):
- God Engines (many) LOCKED; the base machine = Grand Engine.
- "the Runaway" rejected.
- Edge name: revise (Last Exhaust is the working name).
- Loop names: NEW METHOD.
- Cold world LOCKED (Frostpunk-like OK, peaceful at the end).
- Engine = option 2 Flywheel Throne, but the area around the 4 towers is empty.

**Done this chat (uncommitted):** God Engines knock-ons applied to `Mechanist - Lore whole picture v0.md` and `Mechanist - World environment v0.md`. The Fall is now "the Fall (name open)".

**To do, in order** (Work list #7, #22, #26). Keep turns lean; no progress pings to the Lead.
1. **Knock-ons left:**
   - Relabel the region map and timeline: rerun scratchpad `lore.ps1`, changing "the Waking Engine (draft)" to "the Grand Engine" and "the Grand Ignition" to "the Fall"; add God Engine markers in the Deep.
   - Lexicon (`Mechanist - Lexicon v0.md`): relic slot = Grand Engine, gods = God Engines, the Fall's name open.
   - Scratchpad: C:\Users\User\AppData\Local\Temp\claude\8e4063593a6fe97b\c23a2819-d4d4-4c85-9d3c-4b74cf1ed631\scratchpad (lore.ps1, mock.ps1, env.ps1, who.ps1, cards*.py). It may be gone after a reboot.
2. **#7 names v2.** Rule: a name is finished only with its LORE + GAME FUNCTION + ART/DESIGN IDEA, one panel per name, with a picture. Start with the most-used on-screen names, not all at once.
   - Suggested first batch: Siphon, Knocker, Noise, Power Stroke, Pry bar.
   - Also new options:
     - Fall name, draft ideas: the Redline (ties to the on-screen REDLINE), the Great Stall, the Seizing, the Last Ignition, the Blowout.
     - Edge name, draft ideas: the Cold Smoke, the Pall, the Smother, the Dead Air, the Soot Sea.
   - Cards: gm-loop-names and gm-edge-name in board/mechanist.json get replaced.
3. **#22 environment v2:**
   - (a) Is phase 0 all deep cold, worked by hand, before the engine first gives heat? Check `Systems - Loop v3.md` and `Design - progression and tech tree.md` (tier 0 hand crank). Likely answer: yes. The warm ring starts at zero, and the first ignition melts the frost round the engine: the first big reward moment.
   - (b) Points of interest so the cold desert isn't barren. Ideas: warm craters (fuel), dead small engines (salvage, Old Parts), Ancient shrines (lore plus small boosts), God Engine temples as far landmarks, frozen caravans or wreck fields (caches), coolant springs, Siphon nests, flywheel plazas (fight arenas).
   - (c) Director also asked for the land's before/after art direction: lush trees, water, an engine-driven utopia at the end?
   - Card gm-environment: replace it with a v2 card holding these answers, with pictures from Art.
4. **#26 Flywheel Throne surround** (GM owns, Art helps): grey-box options for the empty area round the 4 towers, on one card with mockups.
   - Draft ideas: lever-box shrines plus a firing-order dial floor; a coolant moat ring; a paved flywheel plaza with script; a grated shaft down to the God Engine under Home (glow); operator catwalks between the towers.
   - Base files: `ArtSource/Relic/Options/PH_RelicOpt2_*_s0_v02.blend` (read only; ask Art for grey boxes).

## Update 2026-12-01: #22 (a) answered
- Systems gave the clock: deep cold by hand only ~0:00-0:02; first ignition = first heat (small ring); ring grows at Automation (~0:40) and tier 1 complete (~2:05), then per side woken. Added as a table in World environment v0 section 3. Next: #22 (b) points of interest.

## Update 2026-12-01 (resume)
- #26: Throne surround v0 (A hoppers, B firing-order floor, C moat, D Deep Grate; rec A+B) + Art brief sent to Lead (13c2ddd). Card eng-throne-surround waits on Art renders.
- #22: POI list in environment v0 section 3b; ring clock in section 3. Card gm-environment v2 waits on Art paintings (POIs + before/after).
- #7: Loop names v2 batch 1 + cards gm-names-v2-1, gm-fall-name, gm-edge-name (74b5109). Picture scripts in scratchpad 581e523d.../names_sheet.py, fall_edge.py.
- Next: Lexicon knock-ons; names batch 2 after the director answers.

## Update 2026-12-01 (later)
- On the board (v46), waiting on the director: eng-throne-pyramid (pick P2), gm-god-engine (R1+R2, Ring), gm-fall-name (Great Silence), eng-scale (1.5x), eng-bar-mechanism (M1 Casting Wheel), gm-kill-reward (K1 Tank burst + Gusher). Docs: Throne surround v0 s5, God Engine look and reveal v0, Playtest 1 engine and rewards v0. Rename list batch 1 sent to Coder via Lead.
- Next when answers come: lock in Lexicon/lore; Sleeper explanation + R2 later; names batch 2.

## Note 2026-12-01: #36 hunter enemy (Systems owns the role; GM names it after)
- Locked direction: the first raid has Siphons (steal) + a new hunter that attacks the Driver, Helldivers-style, before Knockers.
- Draft name ideas to test against the role: Swarf (sharp metal shavings; a cutting swarm), Rasp (a file; they grind), Tappet (named for their ticking), Glowplug (drawn to the Driver's body heat). Lore hook: Siphons want your fuel; the hunters want your heat, the warmest thing outside the engine.
- Wait for Systems' role, then do name + lore + function + look (names rule). #31 engine card stays first.

## Rule reminder (Lead, 2026-12-02)
- **Only the Lead commits.** GM leaves files uncommitted and sends the Lead the paths.

## Update 2026-12-02 (after compaction)
- Locked today: Lips A (twin 2×2 stone basins), Gasket 49 m out, F on the Pulpit only, **bar plates P2 = one 9×2 brass shelf**.
- Done: Trays doc §7 = the **Offering Table** ("bar shelf" on screen): brass top 0.5 m on 4 low round pillars, 3 gutter spouts, 3 inlaid plus marks as future sorting zones. Stairs: GM prefers cut into the face (1 tile in, or flush if step 1 allows); sent to Systems, who sets the numbers with the LD.
- Uncommitted for the Lead: reports/engine-brief/GM - Trays, forecourt and smoke fronts v0.md, GM - Lever position.md, Mechanist - Lexicon v0.md (Pulpit plates), this note.
- Next: Systems' stair numbers → check head room and lore; cracked-engine mend with Systems; Governor crown + north wear with Art in the shape step; a Gasket/Blow-by names card with a picture, if the Lead wants one.

## Rule 9 (Lead, 2026-12-02)
- No cross-department talk or reviews unless the director asks, or the design changes gameplay a lot (like the engine). Report to the Lead only.
- Done before rule 9: Inspection Port v01 OK (power panel stays solid); lever box glyphs v03 OK with the fix that the four-stroke glyph reads clockwise (power bottom right); "too cold" wording OK'd to UI; P2 shelf read to Systems. Uncommitted: GM - Engine details lore list.md (clockwise note), GM - Trays doc §7 GM read, this note.
